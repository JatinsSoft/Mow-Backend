using Newtonsoft.Json;
using System.ComponentModel;
using System.IO.Compression;
using System.Text;
using System.Text.Json;
using JsonExceptionObj = System.Text.Json.JsonException;

namespace MealsOnWheels.Shared.CommonHelper
{
    public static class MethodHelper
    {
        public static string FormatException(Exception ex, string errorSource = "Q3 Error", string correlationId = "")
        {
            if (ex != null)
            {
                return $"|ErrorSource: {errorSource} | CorrelationId: {correlationId} |Message: {ex.Message}|Exception: {ex}|Stack Trace: {ex.StackTrace}";
            }
            return string.Empty;
        }

        public static T? Convert<T>(this string input)
        {
            try
            {
                var converter = TypeDescriptor.GetConverter(typeof(T));
                if (converter != null)
                {
                    return (T?)converter.ConvertFromString(input);
                }
                return default(T);
            }
            catch (NotSupportedException)
            {
                return default(T);
            }
        }

        public static string FromObjectToJsonString<T>(T fromObject)
        {
            return JsonConvert.SerializeObject(fromObject);
        }

        public static T? FromJsonStringToObject<T>(string fromString)
        {
            if (!string.IsNullOrWhiteSpace(fromString))
            {
                return JsonConvert.DeserializeObject<T>(fromString);
            }
            return default;
        }

        public static string Zip(string stringToBeZipped)
        {
            var bytes = Encoding.UTF8.GetBytes(stringToBeZipped);

            using (var msi = new MemoryStream(bytes))
            using (var mso = new MemoryStream())
            {
                using (var gs = new GZipStream(mso, CompressionMode.Compress))
                {
                    CopyTo(msi, gs);
                }

                return System.Convert.ToBase64String(mso.ToArray());
            }
        }

        public static string Unzip(string stringToBeUnZipped)
        {
            try
            {
                byte[] bytes = System.Convert.FromBase64String(stringToBeUnZipped);
                using (var msi = new MemoryStream(bytes))
                using (var mso = new MemoryStream())
                {
                    using (var gs = new GZipStream(msi, CompressionMode.Decompress))
                    {
                        CopyTo(gs, mso);
                    }
                    return Encoding.UTF8.GetString(mso.ToArray());
                }
            }
            catch (Exception)
            {
                return string.Empty;
            }

        }

        private static void CopyTo(Stream src, Stream dest)
        {
            byte[] bytes = new byte[4096];

            int byteCount;

            while ((byteCount = src.Read(bytes, 0, bytes.Length)) != 0)
            {
                dest.Write(bytes, 0, byteCount);
            }
        }

        public static bool IsJson(this string StringValue)
        {
            if (StringValue == null)
                return false;
            try
            {
                using var jsonDoc = JsonDocument.Parse(StringValue);
                return true;
            }
            catch (JsonExceptionObj)
            {
                return false;
            }
        }
        public static bool ? IsBewteenTwoDates(this DateTime dt, DateTime start, DateTime end)
        {
            var result = dt >= start && dt <= end;
            if (!result)
            {
                return null;
            }
            return result;
        }
        public static string ToCustomDateFormat(this DateTime date)
        {
            return date.ToString("dd-MM-yyyy");
        }
    }
}