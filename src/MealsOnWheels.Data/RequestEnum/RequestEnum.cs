using System.ComponentModel;


namespace MealsOnWheels.Data.RequestEnum
{
    public static class RequestEnum
    {
        public static string GetDescription<T>(this T enumValue)
        {
            var fieldInfo = enumValue?.GetType()?.GetField(enumValue.ToString() ?? "");

            if (fieldInfo != null)
            {
                var descriptionAttributes = (DescriptionAttribute[])fieldInfo.GetCustomAttributes(typeof(DescriptionAttribute), false);

                if (descriptionAttributes != null && descriptionAttributes.Length > 0)
                {
                    return descriptionAttributes[0].Description;
                }
            }

            return string.Empty;
        }


        public enum StatusType
        {
            [Description("Active")]
            ActiveStatus,
            [Description("Inactive")]
            InActiveStatus
        }
        public enum ResponseMessages
        {
            [Description("Success")]
            Success,
            [Description("Failed")]
            Failed,
            [Description("No Data Found")]
            NoDataFound,
            [Description("Invalid Request")]
            InvalidRequest,
            [Description("Invalid User")]
            InvalidUser,
            [Description("Invalid Token")]
            InvalidToken,
            [Description("Token Expired")]
            TokenExpired,
            [Description("Unauthorized Access")]
            UnauthorizedAccess,
            [Description("Feedback save successfully")]
            
            FeedbackSave,
            [Description("Call logs save successfully")]
            CallLogSave,
            [Description("Call logs deleted successfully")]
            CallLogDeleted,
            [Description("Feedback deleted successfully")]
            FeedbackDeleted,
            [Description("Feedback not found")]
            FeedbackNotFound,
            [Description("Oracle ID already exists")]
            OracleId,
<<<<<<< HEAD
            [Description("Email ID already exists")]
            EmailId
=======
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
        }

        public enum MealShortName
        {
            [Description("std")]
            StandardMeal,
            [Description("sds")]
            StandardDessert,
            [Description("sm")]
            SpecialMeal,
            [Description("sd")]
            SpecialDessert,
            [Description("fsm")]
            FrozenSpecialMeal,
            [Description("fsd")]
            FrozenSpecialDessert
        }
        public enum DateFormat
        {
            [Description("dd MMMM yy, dddd")]
            DdMmmYyDddd,
        }
        public enum CommonEnums
        {
            RecentClientsCount = 12
        }
    }
}
