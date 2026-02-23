using System.Globalization;

namespace MealsOnWheels.Data.Extensions
{
    public static class ExtensionMethods
    {
        public static string ToStringOrEmpty(this Object value)
        {
            string returnValue = string.Empty;
            if (value != null)
            {
                returnValue = value.ToString() ?? "";
            }
            return returnValue;
        }

        public static string ToLowerCase(this string str)
        {
            if (!string.IsNullOrWhiteSpace(str))
            {
                str = str.ToLower();
            }
            return str;
        }

        public static bool In(this string str, string[] values)
        {
            if (!string.IsNullOrWhiteSpace(str) && values != null && values.Length > 0)
            {
                return values.Contains(str, StringComparer.InvariantCultureIgnoreCase);
            }
            return false;
        }

        public static string GetFormattedDate(DateTime datetime, string format)
        {
            try
            {
                if (datetime != default)
                {
                    return datetime.ToString(format, CultureInfo.InvariantCulture);
                }
                return "";
            }
            catch (Exception)
            {
                return "";
            }
        }

        public static double? ToDoubleOrNull(this string str)
        {
            if (!string.IsNullOrWhiteSpace(str) && IsDigitsOnly(str))
            {
                return Convert.ToDouble(str);
            }
            return null;
        }

        public static int? ToIntOrNull(this string str)
        {
            if (!string.IsNullOrWhiteSpace(str) && IsDigitsOnly(str))//str.All(char.IsDigit)
            {
                return int.Parse(str, CultureInfo.InvariantCulture);
            }
            return null;
        }

        public static bool IsDigitsOnly(string str)
        {
            foreach (char c in str)
            {
                if (c < '0' || c > '9')
                    return false;
            }
            return true;
        }
    }
}