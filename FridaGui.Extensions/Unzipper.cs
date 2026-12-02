using System;
using System.IO;
using System.Linq;
using System.Reflection;
using SharpCompress.Archives;
using SharpCompress.Common;
using SharpCompress.Compressors.Xz;
using SharpCompress.Readers;

namespace FridaGui.Extensions.Commands
{
    public class Unzipper
    {
        public static string UnzipToFile(string zipFilePath, string outputFileName)
        {
            string exePath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? AppContext.BaseDirectory;
            zipFilePath = Path.IsPathRooted(zipFilePath) ? zipFilePath : Path.Combine(exePath, zipFilePath);

            if (!File.Exists(zipFilePath))
                throw new FileNotFoundException($"Archive file not found: {zipFilePath}", nameof(zipFilePath));

            string directory = Path.GetDirectoryName(zipFilePath) ?? ".";
            string outputPath = Path.IsPathRooted(outputFileName)
                ? outputFileName
                : Path.Combine(directory, outputFileName);

            try
            {
                // Handle standalone .xz files (e.g., frida-server-xx.x.x-android-arm64.xz)
                if (zipFilePath.EndsWith(".xz", StringComparison.OrdinalIgnoreCase) &&
                    !zipFilePath.EndsWith(".tar.xz", StringComparison.OrdinalIgnoreCase))
                {
                    using (var inputStream = File.OpenRead(zipFilePath))
                    using (var xzStream = new XZStream(inputStream))
                    using (var outputStream = File.Create(outputPath))
                    {
                        xzStream.CopyTo(outputStream);
                    }
                    return outputPath;
                }

                // Handle standard archives (ZIP, 7z, RAR, TAR, GZ, etc.)
                using (var stream = File.OpenRead(zipFilePath))
                using (var reader = ReaderFactory.OpenReader(stream))
                {
                    while (reader.MoveToNextEntry())
                    {
                        if (!reader.Entry.IsDirectory)
                        {
                            using (var entryStream = reader.OpenEntryStream())
                            using (var outputStream = File.Create(outputPath))
                            {
                                entryStream.CopyTo(outputStream);
                            }
                            return outputPath; // Extract the first file entry found
                        }
                    }
                }

                throw new InvalidOperationException("The archive does not contain any files to extract.");
            }
            catch (Exception ex)
            {
                if (File.Exists(outputPath))
                    File.Delete(outputPath);

                throw new InvalidOperationException($"Failed to extract file '{zipFilePath}': {ex.Message}", ex);
            }
        }

        public static string UnzipToFolder(string zipFilePath, string destinationFolderName)
        {
            string exePath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? AppContext.BaseDirectory;
            zipFilePath = Path.IsPathRooted(zipFilePath) ? zipFilePath : Path.Combine(exePath, zipFilePath);

            if (!File.Exists(zipFilePath))
                throw new FileNotFoundException($"Archive file not found: {zipFilePath}", nameof(zipFilePath));

            string zipDir = Path.GetDirectoryName(zipFilePath) ?? ".";
            string outputDir = Path.IsPathRooted(destinationFolderName)
                ? destinationFolderName
                : Path.Combine(zipDir, destinationFolderName);

            if (!Directory.Exists(outputDir))
                Directory.CreateDirectory(outputDir);

            try
            {
                var options = new ExtractionOptions
                {
                    ExtractFullPath = true,
                    Overwrite = true
                };

                // Automatically detects ZIP, 7z, RAR (RAR4 & RAR5), TAR, GZIP, etc.
                using (var archive = ArchiveFactory.OpenArchive(zipFilePath))
                {
                    foreach (var entry in archive.Entries.Where(e => !e.IsDirectory))
                    {
                        entry.WriteToDirectory(outputDir, options);
                    }
                }

                return outputDir;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to extract archive to folder '{outputDir}': {ex.Message}", ex);
            }
        }
    }
}
