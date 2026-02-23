namespace MealsOnWheels.Data.Models.Report
{
    public class ReportModel
    {
        public AuditExcelModel auditExcelData { get; set; } = null!;
        public List<AuditControlModelExcelData> auditControlExcelData { get; set; } = null!;
    }
    public class AuditExcelModel
    {
        public int AuditId { get; set; }
        public string AuditType { get; set; } = null!;
        public string ClientName { get; set; } = null!;
        public string Industry { get; set; } = null!;
        public string Audit { get; set; } = null!;
        public string ReviewPeriod { get; set; } = null!;
        public DateTime? AuditStartDate { get; set; }
        public DateTime? AuditEndDate { get; set; }
        public string AuditStatus { get; set; } = null!;
        public string AuditorManager { get; set; } = null!;        
        public string AuditeeManager { get; set; } = null!;        
        public string TodToe { get; set; } = null!;
        public string AuditScope { get; set; } = null!;
    }

    public class AuditControlModelExcelData
    {
        public string ControlDomain { get; set; } = null!;
        public string ControlName { get; set; } = null!;
        public string GlobalPolicyReference { get; set; } = null!;
        public string ControlNumber { get; set; } = null!;
        public string ControlDescription { get; set; } = null!;
        public string ControlStatus { get; set; } = null!;
        public string AuditorTeamManager { get; set; } = null!;
        public List<AuditSubcontrolModelExcelData> auditSubControlExcelData = null!;
    }

    public class AuditSubcontrolModelExcelData
    {
        public string SubControlNumber { get; set; } = null!;
        public string SubControlDescription { get; set; } = null!;
        public string SubControlStatus { get; set; } = null!;
        public string ReviewFinding { get; set; } = null!;
        public string AuditeeTeamManager { get; set; } = null!;
        public List<AuditRtpModelExcelData> auditRtpExcelData = null!;
    }

    public class AuditRtpModelExcelData
    {        
        public string AuditTeamAction { get; set; } = null!;
        public int Priority { get; set; } 
        public string RcaSummary { get; set; } = null!;
        public string RTPAction { get; set; } = null!;
        public DateTime? ClosureDate { get; set; }
        public string ReviewFinding { get; set; } = null!;
    }
}
