using System.ComponentModel;

namespace MealsOnWheels.Shared.CommonHelper
{
    public static class AppConstants
    {
        public static class ApiHeaders
        {
            public const string CompanyId = "CompanyId";
            public const string ChannelId = "ChannelId";
            public const string ApiKey = "Api-Key";
            public const string ApiClient = "Api-Client";
            public const string UserId = "UserId";
            public const string Authorization = "Authorization";
            public const string ClientId = "clientId";
        }

        public static class NumberConstants
        {
            public const int Zero = 0;
            public const int One = 1;
            public const int Two = 2;
        }

        public static class DateConstants
        {
            public const string DateFormat = "yyyy-MM-dd";
            public const string DateTimeFormat = "yyyy-MM-dd HH:mm:ss";
            public const string TimeFormat = "HH:mm:ss";
        }

        public enum Column
        {
            [Description("TOTAL")]
            TotalCaps,
            [Description("Total")]
            Total,
            [Description("TOTAL_new")]
            TotalNew,
            [Description("MN")]
            Main,
            [Description("DS")]
            Dessert,
            [Description("FDS")]
            FrozenDessert,
            [Description("FMN")]
            FrozenMain
        }
    }
}