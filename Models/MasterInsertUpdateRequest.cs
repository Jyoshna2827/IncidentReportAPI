namespace IncidentReportApi.Models;

public class MasterInsertUpdateRequest
{
    public int IRID { get; set; }
    public int InitiatorMEmpID { get; set; }
    public int EmpMEmpID { get; set; }
    public DateTime IncidentDate { get; set; }
    public int IncidentType { get; set; }
    public int CategoryID { get; set; }
    public int IncidentSeverity { get; set; }
    public string IncidentDescription { get; set; } = string.Empty;
    public bool IsHRBPApproval { get; set; }
    public bool IsGHApproval { get; set; }
    public bool IsTHApproval { get; set; }
    public bool IsExpatApproval { get; set; }
    public string EmpJustification { get; set; } = string.Empty;
    public bool IsViolation { get; set; }
    public int ActionType { get; set; }
}
