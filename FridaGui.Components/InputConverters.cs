using System.Collections;
using System.ComponentModel;
using System.Reflection;
using System.Text.RegularExpressions;

namespace FridaGui.Extensions
{
    public static class InputConverters
    {
        private const BindingFlags BINDING_FLAGS = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.IgnoreCase | BindingFlags.Instance;

        [ToolboxItem(false)]
        private sealed class HiddenValueControl : Control
        {
            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public object Value { get; set; }

            public HiddenValueControl()
            {
                Visible = false;
                Size = new Size(0, 0);
                TabStop = false;
                Dock = DockStyle.None;
            }
        }


        /// <summary>
        /// Returns boolean. Checks if type is numeric type.
        /// </summary>
        /// <param name="type">Type to check.</param>
        /// <returns>True if numeric and false if not.</returns>
        public static bool IsNumericType(this Type type)
        {
            if (type == null)
            {
                return false;
            }

            switch (Type.GetTypeCode(type))
            {
                case TypeCode.Byte:
                case TypeCode.Decimal:
                case TypeCode.Double:
                case TypeCode.Int16:
                case TypeCode.Int32:
                case TypeCode.Int64:
                case TypeCode.SByte:
                case TypeCode.Single:
                case TypeCode.UInt16:
                case TypeCode.UInt32:
                case TypeCode.UInt64:
                    return true;
                case TypeCode.Object:
                    if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>))
                    {
                        return Nullable.GetUnderlyingType(type).IsNumericType();
                    }
                    return false;
            }
            return false;
        }

        public static void ToControl<T>(this T TEntity, Control parent) where T : class
        {
            var bindingFlag = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.IgnoreCase | BindingFlags.Instance;

            List<Control> controls = parent.GetAllControls();
            foreach (PropertyInfo info in TEntity.GetType().GetProperties(bindingFlag))
            {
                if (!info.CanRead)
                    continue;

                var propName = info.Name.Change();
                var attr = info.GetCustomAttribute<PropertyTagNameAttribute>(true);
                var attrName = attr?.GetType().GetProperty("Name", bindingFlag)?.GetValue(attr).Change();

                // Find all controls that match the property's tag name
                var matchingControls = controls.Where(c =>
                {
                    var tagValue = c.Tag.Change();
                    return tagValue != null && (tagValue == propName || tagValue == attrName);
                }).ToList();


                if (matchingControls.Any())
                {
                    // If matching controls are found, set their values
                    foreach (var control in matchingControls)
                    {
                        Type propertyType = Nullable.GetUnderlyingType(info.PropertyType) ?? info.PropertyType;
                        object value = info.GetValue(TEntity, null);
                        if (value != null)
                        {
                            value = Convert.ChangeType(value, propertyType);
                        }

                        SetControlValue(control, value, info.Name, propertyType);
                    }
                }
                else
                {
                    // If no control is found for this property, create a hidden one
                    object value = info.GetValue(TEntity, null);
                    if (value != null)
                    {
                        var hiddenControl = new HiddenValueControl
                        {
                            Tag = info.Name, // Use original property name for the tag
                            Value = value
                        };
                        parent.Controls.Add(hiddenControl);
                    }
                }
            }
        }

        public static T ToEntity<T>(this Control parent) where T : class
        {
            var bindingFlag = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.IgnoreCase | BindingFlags.Instance;

            T entity = Activator.CreateInstance<T>();
            List<Control> controls = parent.GetAllControls();
            foreach (PropertyInfo property in entity.GetType().GetProperties())
            {
                if (!property.CanWrite)
                    continue;

                foreach (Control control in controls)
                {
                    var attr = property.GetCustomAttribute<PropertyTagNameAttribute>(true);
                    var attrName = attr?.GetType().GetProperty("Name", bindingFlag)?.GetValue(attr).Change();
                    var tagValue = control.Tag.Change();
                    var valid = (attrName == tagValue || property.Name.Change() == tagValue) && tagValue != null;

                    if (valid)
                    {
                        if (controls.Where(w => w.Tag == control.Tag).Count() > 1 &&
                            property.GetValue(entity, null) != null)
                            continue;

                        var value = GetControlValue(control, property);
                        if (!Equals(value, DBNull.Value))
                        {
                            Type propertyType = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;
                            value = GetExactValue(value, propertyType);

                            if (value != null)
                                property.SetValue(entity, value, null);
                        }
                    }
                }
            }
            return entity;
        }

        private static object GetExactValue(object value, Type type)
        {
            var strValue = Convert.ToString(value);

            if (type == typeof(TimeSpan))
            {
                if (strValue.Contains(":"))
                {
                    value = TimeSpan.Parse(value.ToString());
                }
            }

            if (IsNumericType(type) && string.IsNullOrWhiteSpace(strValue))
            {
                value = 0;
            }

            if (IsNumericType(type))
            {
                strValue = Regex.Replace(strValue, "[^0-9]", "");
                if (string.IsNullOrWhiteSpace(strValue))
                    value = 0;
                else
                    value = Convert.ToInt32(strValue);
            }

            value = value == null ? null : Convert.ChangeType(value, type);
            return value;
        }

        private static string Change(this object value)
        {
            var s = Convert.ToString(value);
            if (string.IsNullOrWhiteSpace(s))
                return null;

            return s.Replace(" ", "").Trim().ToLower();
        }

        private static T TryParse<T>(this object value) where T : Type
        {
            TypeConverter converter = TypeDescriptor.GetConverter(typeof(T));
            return (T)converter.ConvertTo(value, typeof(T).GetType());
        }

        //Loops all controls based on specified type
        private static List<T> GetAllControlsOfType<T>(this Control parent) where T : Control
        {
            List<T> result = new List<T>();
            foreach (Control control in parent.Controls)
            {
                if (control is T)
                {
                    result.Add((T)control);
                }
                if (control.Controls.Count > 0)
                {
                    result.AddRange(control.GetAllControlsOfType<T>());
                }
            }
            return result;
        }

        //Loops all controls
        private static List<Control> GetAllControls(this Control parent)
        {
            List<Control> result = new List<Control>();
            foreach (Control control in parent.Controls)
            {
                result.Add(control);
                if (control.Controls.Count > 0)
                {
                    result.AddRange(control.GetAllControls());
                }
            }
            return result;
        }

        //Get value or text of controls
        private static object GetControlValue(Control control, PropertyInfo propertyInfo)
        {
            Type type = control.GetType();
            object value = null;
            Type propertyType = Nullable.GetUnderlyingType(propertyInfo.PropertyType) ?? propertyInfo.PropertyType;

            if (type.Name == "ComboBox")
            {
                ComboBox ddl = control as ComboBox;
                if (ddl.DataSource != null && ddl.SelectedIndex > -1)
                    return ddl.SelectedValue;

                if (ddl.Items.Count > 0 && ddl.SelectedIndex > -1)
                    return ddl.SelectedItem;
            }
            else if (type.Name == "ComboBoxEx")
            {
                var items = type.GetProperty("Items").GetValue(control, null);
                var children = (IList)items;
                var text = type.GetProperty("Text").GetValue(control, null);

                if (string.IsNullOrWhiteSpace(Convert.ToString(text)))
                    return null;

                foreach (var child in children)
                {
                    var childType = child.GetType();
                    if (!childType.GetProperties().Any(x => x.Name == "Text") &&
                       !childType.GetProperties().Any(x => x.Name == "Value"))
                    {
                        continue;
                    }
                    var childText = childType.GetProperty("Text").GetValue(child, null);
                    if (Convert.ToString(childText).ToLower() == Convert.ToString(text).ToLower())
                    {
                        return childType.GetProperty("Value").GetValue(child, null);
                    }
                }
            }
            else if (type.Name == "RadioButton" || type.Name == "CheckBoxX")
            {
                if (type.Name == "RadioButton")
                {
                    var isChecked = (control as RadioButton).Checked;
                    if (isChecked)
                    {
                        if (propertyType == typeof(string))
                            return (control as RadioButton).Text;

                        if (propertyType == typeof(bool))
                            return true;

                        if (propertyType.IsNumericType())
                            return 1;
                    }
                    else
                    {
                        if (propertyType == typeof(string))
                            return null;

                        if (propertyType == typeof(bool))
                            return false;

                        if (propertyType.IsNumericType())
                            return 0;
                    }
                }
                else
                {
                    var chkbox = type.GetProperty("CheckBoxStyle").GetValue(control, null).ToString();
                    if (chkbox.Contains("RadioButton"))
                    {
                        var isChecked = Convert.ToBoolean(type.GetProperty("Checked").GetValue(control, null));
                        if (isChecked)
                        {
                            if (propertyType == typeof(string))
                                return type.GetProperty("Text").GetValue(control, null);

                            if (propertyType == typeof(bool))
                                return true;

                            if (propertyType.IsNumericType())
                                return 1;
                        }
                        else
                        {
                            if (propertyType == typeof(string))
                                return null;

                            if (propertyType == typeof(bool))
                                return false;

                            if (propertyType.IsNumericType())
                                return 0;
                        }
                    }
                    else
                    {
                        value = GetCheckboxValue(control.Parent, propertyInfo);
                        //string val = Convert.ToString(value).ToLower();
                        //if (val == "true" || val == "false")
                        //    value = Convert.ToBoolean(val);
                        return value;
                    }
                }
            }
            else if (type.Name == "CheckBox")
            {
                if (propertyType == typeof(bool))
                {
                    return (control as CheckBox).Checked;
                }
                else
                {
                    return (control as CheckBox).Text;
                }
            }
            //else if (type.GetProperties().Any(x => x.Name == "Checked"))
            //{
            //    value = type.GetProperty("Checked").GetValue(control, null);
            //}
            else if (type.GetProperties().Any(x => x.Name == "Value"))
            {
                value = type.GetProperty("Value").GetValue(control, null);
            }
            else if (type.GetProperties().Any(x => x.Name == "Text"))
            {
                value = type.GetProperty("Text").GetValue(control, null);
            }

            return value;
        }

        private static void SetControlValue(Control control, object value, string tagName, Type propertyType)
        {
            if (value == null)
                return;

            Type type = control.GetType();
            if (type.Name == "ComboBox")
            {
                ComboBox ddl = control as ComboBox;
                if (ddl.DataSource != null)
                {
                    ddl.SelectedValue = value;

                    if (ddl.SelectedValue == null)
                    {
                        var sources = ddl.DataSource as IList;
                        var valid = sources[0].GetType().GetProperties().Any(x => x.Name == "Text");
                        if (!valid)
                            goto jump;

                        Type tpsource = sources[0].GetType().GetProperty("Value").GetValue(sources[0], null).GetType();
                        value = Convert.ChangeType(value, tpsource);
                        ddl.SelectedValue = value;

                        if (ddl.SelectedValue == null)
                        {
                            foreach (var source in ddl.DataSource as IList)
                            {
                                var tsource = Convert.ToString(source.GetType().GetProperty("Text").GetValue(source, null));
                                var vsource = Convert.ToString(source.GetType().GetProperty("Value").GetValue(source, null));

                                if (vsource.Equals(value.ToString(), StringComparison.OrdinalIgnoreCase))
                                {
                                    ddl.SelectedIndex = ddl.FindStringExact(tsource);
                                    return;
                                }
                            }
                            return;
                        }
                    }
                    return;
                }

            jump:
                if (ddl.Items.Count > 0)
                    ddl.SelectedItem = value;
            }
            else if (type.Name == "ComboBoxEx")
            {
                var hasItemsProperty = type.GetProperties().Any(x => x.Name == "Items");
                if (!hasItemsProperty)
                    return;

                var items = type.GetProperty("Items").GetValue(control, null);
                var children = (IList)items;
                foreach (var child in children)
                {
                    var hasValueProperty = child.GetType().GetProperties().Any(x => x.Name.ToLower() == "value");
                    if (!hasValueProperty)
                        continue;

                    var childValue = child.GetType().GetProperty("Value").GetValue(child, null);
                    if (Convert.ToString(childValue).ToLower() == Convert.ToString(value).ToLower())
                    {
                        type.GetProperty("SelectedItem").SetValue(control, child, null);
                        return;
                    }
                }
            }
            else if (type.Name == "CheckBox")
            {
                SetCheckBoxValue(control.Parent, tagName, value, propertyType);
            }
            else if (type.Name == "RadioButton" || type.Name == "CheckBoxX")
            {
                if (type.Name == "RadioButton")
                {
                    var text = (control as RadioButton).Text;// type.GetProperty("Text").GetValue(control, null);
                    if (Convert.ToString(value).ToLower() == Convert.ToString(text).ToLower())
                    {
                        //yang lain uncheck dulu
                        //UncheckRadioButton(control);
                        (control as RadioButton).Checked = true;//type.GetProperty("Checked").SetValue(control, true, null);
                    }
                }
                else
                {
                    var chkbox = type.GetProperty("CheckBoxStyle").GetValue(control, null).ToString();
                    if (chkbox.Contains("RadioButton"))
                    {
                        var text = type.GetProperty("Text").GetValue(control, null);
                        if (Convert.ToString(value).ToLower() == Convert.ToString(text).ToLower())
                        {
                            //uncheck yang lain
                            //UncheckRadioButton(control);
                            type.GetProperty("Checked").SetValue(control, true, null);
                        }
                    }
                    else
                    {
                        SetCheckBoxValue(control.Parent, tagName, value, propertyType);
                    }
                }
            }
            else if (type.GetProperties().Any(x => x.Name == "Value"))
            {
                var proptype = type.GetProperty("Value").PropertyType;
                var valtype = value.GetType();
                object xvalue = new object();
                if (proptype != valtype)
                {
                    xvalue = Convert.ChangeType(value, proptype);
                }
                else
                {
                    xvalue = value;
                }
                type.GetProperty("Value").SetValue(control, xvalue, null);
            }
            else if (type.GetProperties().Any(x => x.Name == "Text"))
            {
                type.GetProperty("Text").SetValue(control, Convert.ToString(value), null);
            }
        }

        private static void UncheckRadioButton(Control control)
        {
            foreach (var ct in control.Parent.Controls)
            {
                if (ct is RadioButton)
                {
                    (ct as RadioButton).Checked = false;
                }
                else
                {
                    var type = ct.GetType();
                    if (type.Name.Contains("CheckBoxX"))
                    {
                        var radio = type.GetProperty("CheckBoxStyle").GetValue(ct, null).ToString();
                        if (radio.Contains("RadioButton"))
                        {
                            type.GetProperty("Checked").SetValue(ct, false, null);
                        }
                    }
                }
            }
        }

        private static object GetCheckboxValue(Control parent, PropertyInfo propertyInfo)
        {
            var tagName = propertyInfo.Name.ToLower().Trim();
            Type propertyType = Nullable.GetUnderlyingType(propertyInfo.PropertyType) ?? propertyInfo.PropertyType;

            var checkboxes = parent.Controls.OfType<Control>()
                .Where(x => Convert.ToString(x.Tag).ToLower() == tagName.ToLower() &&
                (x.GetType().Name == "CheckBox" || x.GetType().Name == "CheckBoxX"))
                .ToList();

            if (propertyType == typeof(bool))
            {
                var control = checkboxes.FirstOrDefault();
                bool value = Convert.ToBoolean(control.GetType().GetProperty("Checked").GetValue(control, null));
                return value;
            }

            if (propertyType.IsNumericType())
            {
                var control = checkboxes.FirstOrDefault();
                bool check = Convert.ToBoolean(control.GetType().GetProperty("Checked").GetValue(control, null));
                return check ? 1 : 0;
            }

            if (propertyType == typeof(string))
            {
                //var values = checkboxes.Where(x =>
                //x.GetType().Name == "CheckBox" || 
                //(x.GetType().Name == "CheckBoxX" && x.GetType().GetProperty("CheckBoxStyle").GetValue(x, null).ToString() == "CheckBox") &&
                //Convert.ToBoolean(x.GetType().GetProperty("Checked").GetValue(x, null)) == true)
                //.Select(x => x.Text).ToArray();
                //return string.Join(",", values);
                var list = new List<string>();
                foreach (var control in checkboxes)
                {
                    var type = control.GetType();
                    if (type.Name == "CheckBox")
                    {
                        var chkbox = control as CheckBox;
                        var tag = Convert.ToString(chkbox.Tag).ToLower();
                        if (tag == tagName && chkbox.Checked)
                        {
                            list.Add(chkbox.Text);
                        }
                    }

                    if (type.Name == "CheckBoxX")
                    {
                        var chkbox = type.GetProperty("CheckBoxStyle").GetValue(control, null).ToString();
                        if (chkbox.Contains("CheckBox"))
                        {
                            var ischeck = Convert.ToBoolean(type.GetProperty("Checked").GetValue(control, null));
                            var tag = Convert.ToString(type.GetProperty("Tag").GetValue(control, null)).ToLower();
                            var text = Convert.ToString(type.GetProperty("Text").GetValue(control, null));
                            if (tag == tagName && ischeck)
                            {
                                list.Add(text);
                            }
                        }
                    }
                }

                return string.Join(",", list.ToArray());
            }

            return null;
        }

        private static void SetCheckBoxValue(Control parent, string tagName, object value, Type propertyType)
        {
            var strValue = Convert.ToString(value).ToLower();

            tagName = tagName.Trim().ToLower();
            var checkboxes = parent.Controls.OfType<Control>()
                .Where(x => Convert.ToString(x.Tag).ToLower() == tagName.ToLower() &&
                (x.GetType().Name == "CheckBox" || (x.GetType().Name == "CheckBoxX" && x.GetType().GetProperty("CheckBoxStyle").GetValue(x, null).ToString() == "CheckBox")))
                .ToList();

            if (propertyType == typeof(bool) && bool.TryParse(strValue, out bool testBool))
            {
                checkboxes.ForEach((x) =>
                {
                    if (value == null)
                        value = false;

                    x.GetType().GetProperty("Checked").SetValue(x, Convert.ToBoolean(value), null);
                });

                return;
            }

            if (propertyType.IsNumericType() && int.TryParse(strValue, out int testint))
            {
                checkboxes.ForEach((x) =>
                {
                    if (strValue == "0")
                        x.GetType().GetProperty("Checked").SetValue(x, false, null);
                    else
                        x.GetType().GetProperty("Checked").SetValue(x, true, null);
                });

                return;
            }

            if (propertyType == typeof(string))
            {
                checkboxes.ForEach(x => x.GetType().GetProperty("Checked").SetValue(x, false, null));

                var values = strValue.Split(',');
                foreach (var ctrl in checkboxes)
                {
                    Type type = ctrl.GetType();

                    var text = Convert.ToString(type.GetProperty("Text").GetValue(ctrl, null)).ToLower();

                    if (values.Contains(text))
                    {
                        type.GetProperty("Checked").SetValue(ctrl, true, null);
                    }
                }
            }
        }
    }

    [AttributeUsage(AttributeTargets.Property)]
    public class PropertyTagNameAttribute : Attribute
    {
        public PropertyTagNameAttribute(string name)
        {
            Name = name;
        }
        public string Name { get; set; }
    }

}
