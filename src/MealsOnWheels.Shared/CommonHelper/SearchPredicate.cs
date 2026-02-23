using MealsOnWheels.Shared.DTO.Pagination;

namespace MealsOnWheels.Shared.CommonHelper
{
    public static class SearchPredicate
    {
        public static class AuditSearch
        {
            public const string AUDITTYPEID = "audittypeid";
            public const string TEMPLATEID = "templateid";
            public const string STATUSID = "statusid";
            public const string REVIEWSTARTMONTH = "reviewstartmonth";
            public const string REVIEWENDMONTH = "reviewendmonth";
            public const string AUDITSTARTDATE = "auditstartdate";
            public const string AUDITENDDATE = "auditenddate";

        }
        public static List<SearchParameterDto> GetAuditSearchPredicate(List<SearchParameterDto>? searchPredicate)
        {
            List<SearchParameterDto> searchParameterDtos = new List<SearchParameterDto>();
            if (searchPredicate?.Count > 0)
            {
                foreach (SearchParameterDto pred in searchPredicate)
                {
                    switch (pred.PropertyName.ToLower())
                    {
                        case AuditSearch.AUDITTYPEID:
                            searchParameterDtos.Add(pred);
                            break;
                        case AuditSearch.TEMPLATEID:
                            searchParameterDtos.Add(pred);
                            break;
                        case AuditSearch.STATUSID:
                            searchParameterDtos.Add(pred);
                            break;
                        case AuditSearch.REVIEWSTARTMONTH:
                            searchParameterDtos.Add(pred);
                            break;
                        case AuditSearch.REVIEWENDMONTH:
                            searchParameterDtos.Add(pred);
                            break;
                        case AuditSearch.AUDITSTARTDATE:
                            searchParameterDtos.Add(pred);
                            break;
                        case AuditSearch.AUDITENDDATE:
                            searchParameterDtos.Add(pred);
                            break;
                    }
                }
            }
            return searchParameterDtos;
        }

        public static class TemplateSearch
        {
            public const string USERID = "createdby";
            public const string CREATEDBYNAME = "createdbyname";
            public const string ISACTIVE = "isactive";
            public const string CREATEDON = "createdon";

        }

        public static class NotificationSearch
        {
            public const string USERID = "receiverid";
            public const string ISACTIVE = "isactive";

        }


        public static List<SearchParameterDto> GetTemplateSearchPredicate(List<SearchParameterDto>? searchPredicate)
        {
            List<SearchParameterDto> searchParameterDtos = new List<SearchParameterDto>();
            if (searchPredicate?.Count > 0)
            {
                foreach (SearchParameterDto pred in searchPredicate)
                {
                    switch (pred.PropertyName.ToLower())
                    {
                        case TemplateSearch.USERID:
                            searchParameterDtos.Add(pred);
                            break;
                        case TemplateSearch.ISACTIVE:
                            searchParameterDtos.Add(pred);
                            break;
                        case TemplateSearch.CREATEDON:
                            searchParameterDtos.Add(pred);
                            break;
                        case TemplateSearch.CREATEDBYNAME:
                            searchParameterDtos.Add(pred);
                            break;
                    }
                }
            }
            return searchParameterDtos;
        }

        public static List<SearchParameterDto> GetNotificationSearchPredicate(List<SearchParameterDto>? searchPredicate)
        {
            List<SearchParameterDto> searchParameterDtos = new List<SearchParameterDto>();
            if (searchPredicate?.Count > 0)
            {
                foreach (SearchParameterDto pred in searchPredicate)
                {
                    switch (pred.PropertyName.ToLower())
                    {
                        case NotificationSearch.USERID:
                            searchParameterDtos.Add(pred);
                            break;
                        case NotificationSearch.ISACTIVE:
                            searchParameterDtos.Add(pred);
                            break;
                    }
                }
            }
            return searchParameterDtos;
        }
    }
}
