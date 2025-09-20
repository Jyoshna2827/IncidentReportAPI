namespace IncidentReportApi.Models;
public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public T? Data { get; set; }

    public static ApiResponse<T> Ok(T data,string? msg=null) =>
        new(){Success=true,Message=msg,Data=data};
    public static ApiResponse<T> Fail(string msg)=>
        new(){Success=false,Message=msg};
}
