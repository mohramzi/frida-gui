using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;

namespace FridaGui.Extensions
{
    public static class BinarySerializer
    {
        // Ganti PASSWORD sesuai kebutuhan
        private const string PASSWORD = "Li/\\/\\()P4$$w0rd";

        // ======== CRYPTO (private) ========
        // Container: [MAGIC:int][VER:byte][SALT:16][NONCE:12][CIPHER_LEN:int][CIPHERTEXT:...][TAG:16]
        private const int MAGIC = 0x42494E53; // 'BINS'
        private const byte VERSION = 1;
        private const int SaltSize = 16;
        private const int NonceSize = 12; // AES-GCM standard
        private const int TagSize = 16;   // 128-bit tag
        private const int Pbkdf2Iterations = 200_000;

        public static void Write<T>(string path, T value)
        {
            using var plainMs = new MemoryStream();
            Serialize(typeof(T), value!, plainMs);
            var plaintext = plainMs.ToArray();

            var dir = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
            using var fs = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None);
            WriteEncryptedContainer(fs, plaintext);
        }

        public static T Read<T>(string path) where T : new()
        {
            using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
            var plaintext = ReadEncryptedContainer(fs);
            using var ms = new MemoryStream(plaintext, writable: false);
            return (T)Deserialize(typeof(T), ms)!;
        }

        private static readonly ConcurrentDictionary<Type, PropertyInfo[]> _propsCache = new();

        private static readonly HashSet<Type> _primitiveLike = new()
        {
            typeof(bool), typeof(byte), typeof(sbyte),
            typeof(short), typeof(ushort), typeof(int), typeof(uint),
            typeof(long), typeof(ulong), typeof(float), typeof(double),
            typeof(decimal), typeof(char), typeof(string),
            typeof(DateTime), typeof(Guid)
        };

        private static void Serialize(Type t, object? value, Stream stream)
        {
            using var bw = new BinaryWriter(stream, Encoding.UTF8, leaveOpen: true);
            WriteObject(t, value, bw);
        }

        private static object Deserialize(Type t, Stream stream)
        {
            using var br = new BinaryReader(stream, Encoding.UTF8, leaveOpen: true);
            return ReadObject(t, br);
        }

        private static void WriteObject(Type t, object value, BinaryWriter bw)
        {
            // Null flag untuk reference & Nullable<T>
            if (!t.IsValueType || Nullable.GetUnderlyingType(t) is not null)
            {
                bool hasValue = value is not null;
                bw.Write(hasValue);
                if (!hasValue) return;
            }

            // Nullable<T>
            var nullableUnderlying = Nullable.GetUnderlyingType(t);
            if (nullableUnderlying is not null)
            {
                WriteObject(nullableUnderlying, value!, bw);
                return;
            }

            // Enum
            if (t.IsEnum)
            {
                var underlying = Enum.GetUnderlyingType(t);
                var num = Convert.ChangeType(value, underlying);
                WritePrimitive(underlying, num!, bw);
                return;
            }

            // Primitif
            if (_primitiveLike.Contains(t))
            {
                WritePrimitive(t, value!, bw);
                return;
            }

            // List<T>
            if (IsListOfT(t, out var elemType))
            {
                var list = (IList?)value ?? Array.Empty<object>();
                bw.Write(list!.Count);
                foreach (var item in list)
                    WriteObject(elemType!, item, bw);
                return;
            }

            // Object/DTO nested – properti publik, urut nama (Ordinal) untuk stabilitas
            foreach (var p in GetSerializableProperties(t))
            {
                var v = p.GetValue(value);
                WriteObject(p.PropertyType, v, bw);
            }
        }

        private static void WritePrimitive(Type t, object value, BinaryWriter bw)
        {
            if (t == typeof(bool)) { bw.Write((bool)value); return; }
            if (t == typeof(byte)) { bw.Write((byte)value); return; }
            if (t == typeof(sbyte)) { bw.Write((sbyte)value); return; }
            if (t == typeof(short)) { bw.Write((short)value); return; }
            if (t == typeof(ushort)) { bw.Write((ushort)value); return; }
            if (t == typeof(int)) { bw.Write((int)value); return; }
            if (t == typeof(uint)) { bw.Write((uint)value); return; }
            if (t == typeof(long)) { bw.Write((long)value); return; }
            if (t == typeof(ulong)) { bw.Write((ulong)value); return; }
            if (t == typeof(float)) { bw.Write((float)value); return; }
            if (t == typeof(double)) { bw.Write((double)value); return; }
            if (t == typeof(decimal)) { var bits = decimal.GetBits((decimal)value); foreach (var b in bits) bw.Write(b); return; }
            if (t == typeof(char)) { bw.Write((char)value); return; }
            if (t == typeof(string)) { bw.Write((string)value); return; }
            if (t == typeof(DateTime)) { bw.Write(((DateTime)value).Ticks); return; }
            if (t == typeof(Guid)) { bw.Write(((Guid)value).ToByteArray()); return; }
            throw new NotSupportedException($"Primitive '{t.Name}' belum didukung.");
        }

        private static object ReadObject(Type t, BinaryReader br)
        {
            // Null flag untuk reference & Nullable<T>
            if (!t.IsValueType || Nullable.GetUnderlyingType(t) is not null)
            {
                bool hasValue = br.ReadBoolean();
                if (!hasValue) return null;
            }

            var nullableUnderlying = Nullable.GetUnderlyingType(t);
            if (nullableUnderlying is not null)
                return ReadObject(nullableUnderlying, br);

            if (t.IsEnum)
            {
                var underlying = Enum.GetUnderlyingType(t);
                var num = ReadPrimitive(underlying, br);
                return Enum.ToObject(t, num!);
            }

            if (_primitiveLike.Contains(t))
                return ReadPrimitive(t, br);

            if (IsListOfT(t, out var elemType))
            {
                int count = br.ReadInt32();
                var list = (IList)Activator.CreateInstance(t)!;
                for (int i = 0; i < count; i++)
                    list.Add(ReadObject(elemType!, br));
                return list;
            }

            var obj = Activator.CreateInstance(t)!;
            foreach (var p in GetSerializableProperties(t))
            {
                var val = ReadObject(p.PropertyType, br);
                p.SetValue(obj, val);
            }
            return obj;
        }

        private static object ReadPrimitive(Type t, BinaryReader br)
        {
            if (t == typeof(bool)) return br.ReadBoolean();
            if (t == typeof(byte)) return br.ReadByte();
            if (t == typeof(sbyte)) return br.ReadSByte();
            if (t == typeof(short)) return br.ReadInt16();
            if (t == typeof(ushort)) return br.ReadUInt16();
            if (t == typeof(int)) return br.ReadInt32();
            if (t == typeof(uint)) return br.ReadUInt32();
            if (t == typeof(long)) return br.ReadInt64();
            if (t == typeof(ulong)) return br.ReadUInt64();
            if (t == typeof(float)) return br.ReadSingle();
            if (t == typeof(double)) return br.ReadDouble();
            if (t == typeof(decimal)) { var bits = new int[4]; for (int i = 0; i < 4; i++) bits[i] = br.ReadInt32(); return new decimal(bits); }
            if (t == typeof(char)) return br.ReadChar();
            if (t == typeof(string)) return br.ReadString();
            if (t == typeof(DateTime)) return new DateTime(br.ReadInt64(), DateTimeKind.Unspecified);
            if (t == typeof(Guid)) { var b = br.ReadBytes(16); return new Guid(b); }
            throw new NotSupportedException($"Primitive '{t.Name}' belum didukung.");
        }

        private static PropertyInfo[] GetSerializableProperties(Type t)
        {
            return _propsCache.GetOrAdd(t, static tt =>
                tt.GetProperties(BindingFlags.Instance | BindingFlags.Public)
                  .Where(p => p.CanRead && p.CanWrite && p.GetIndexParameters().Length == 0)
                  .OrderBy(p => p.Name, StringComparer.Ordinal) // stabil tanpa atribut
                  .ToArray()
            );
        }

        private static bool IsListOfT(Type t, out Type elementType)
        {
            elementType = null;
            if (!t.IsGenericType) return false;
            if (t.GetGenericTypeDefinition() != typeof(List<>)) return false;
            elementType = t.GetGenericArguments()[0];
            return true;
        }

        private static void WriteEncryptedContainer(Stream stream, byte[] plaintext)
        {
            Span<byte> salt = stackalloc byte[SaltSize];
            RandomNumberGenerator.Fill(salt);
            var key = DeriveKey(PASSWORD, salt.ToArray());

            Span<byte> nonce = stackalloc byte[NonceSize];
            RandomNumberGenerator.Fill(nonce);

            var ciphertext = new byte[plaintext.Length];
            var tag = new byte[TagSize];

            // .NET 8/9: gunakan ctor AesGcm dengan tag size agar tidak obsolete
            using (var aes = new AesGcm(key, TagSize))
            {
                aes.Encrypt(nonce, plaintext, ciphertext, tag);
            }

            using var bw = new BinaryWriter(stream, Encoding.UTF8, leaveOpen: true);
            bw.Write(MAGIC);
            bw.Write(VERSION);
            bw.Write(salt.ToArray());
            bw.Write(nonce.ToArray());
            bw.Write(ciphertext.Length);
            bw.Write(ciphertext);
            bw.Write(tag);
        }

        private static byte[] ReadEncryptedContainer(Stream stream)
        {
            using var br = new BinaryReader(stream, Encoding.UTF8, leaveOpen: true);

            int magic = br.ReadInt32();
            if (magic != MAGIC) throw new InvalidDataException("Magic header tidak cocok.");
            byte ver = br.ReadByte();
            if (ver != VERSION) throw new NotSupportedException($"Versi file {ver} tidak didukung.");

            var salt = br.ReadBytes(SaltSize);
            var nonce = br.ReadBytes(NonceSize);
            int cipherLen = br.ReadInt32();
            if (cipherLen < 0 || cipherLen > (stream.Length - stream.Position - TagSize))
                throw new InvalidDataException("Panjang cipher tidak valid.");
            var ciphertext = br.ReadBytes(cipherLen);
            var tag = br.ReadBytes(TagSize);

            var key = DeriveKey(PASSWORD, salt);
            var plaintext = new byte[cipherLen];

            using (var aes = new AesGcm(key, TagSize))
            {
                // akan throw CryptographicException jika tag salah / file rusak
                aes.Decrypt(nonce, ciphertext, tag, plaintext);
            }
            return plaintext;
        }

        private static byte[] DeriveKey(string password, byte[] salt) =>
            Rfc2898DeriveBytes.Pbkdf2(password, salt, Pbkdf2Iterations, HashAlgorithmName.SHA256, 32); // 256-bit key
    }
}