namespace IncidentReportApi.Models;

public class ViolationHistory
{
    public string WFID { get; set; }=string.Empty;
    public DateTime IncidentDate { get; set; }
    public string Category { get; set; } = string.Empty;
    public string WFStatus { get; set; } = string.Empty;
    public string InstanceID { get; set; }=string.Empty;
}
