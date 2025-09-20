using System.Data;
using Microsoft.Data.SqlClient;
using IncidentReportApi.Models;
using Microsoft.Extensions.Configuration;


namespace IncidentReportApi.Repositories;

public class IncidentRepository : IIncidentRepository
{
    private readonly string _conn;
    public IncidentRepository(IConfiguration cfg)
    {
        _conn = cfg.GetConnectionString("DefaultConnection")!;
    }

    public async Task<IEnumerable<Category>> GetCategoriesAsync()
    {
        var list = new List<Category>();
        using var con = new SqlConnection(_conn);
        using var cmd = new SqlCommand("IncidentReport_GetCategories", con);
        cmd.CommandType = CommandType.StoredProcedure;
        await con.OpenAsync();
        using var rdr = await cmd.ExecuteReaderAsync();
        while (await rdr.ReadAsync())
        {
            list.Add(new Category
            {
                IRCID = rdr.GetInt32(rdr.GetOrdinal("IRCID")),
                CategoryName = rdr.GetString(rdr.GetOrdinal("Category"))
            });
        }
        return list;
    }
public async Task<bool> IsAuthorisedAsync(int mEmpId)
{
    using var con = new SqlConnection(_conn);
    using var cmd = new SqlCommand("GetEmployeeDetailsByEID", con);
    cmd.CommandType = CommandType.StoredProcedure;
    cmd.Parameters.AddWithValue("@EmpID", mEmpId);

    await con.OpenAsync();
    using var rdr = await cmd.ExecuteReaderAsync();
    return await rdr.ReadAsync(); 
}
    public async Task<IEnumerable<ViolationHistory>> GetViolationHistoryAsync(int mEmpId)
{
    var list = new List<ViolationHistory>();
    using var con = new SqlConnection(_conn);
    using var cmd = new SqlCommand("IncidentReport_GetViolationHistory", con);
    cmd.CommandType = CommandType.StoredProcedure;
    cmd.Parameters.AddWithValue("@MEmpID", mEmpId);

    await con.OpenAsync();
    using var rdr = await cmd.ExecuteReaderAsync();
    while (await rdr.ReadAsync())
    {
        list.Add(new ViolationHistory
        {
            
            WFID = rdr.GetString(rdr.GetOrdinal("WFID")),
            IncidentDate = rdr.GetDateTime(rdr.GetOrdinal("IncidentDate")),
            Category = rdr.GetString(rdr.GetOrdinal("Category")),
            WFStatus = rdr.GetString(rdr.GetOrdinal("WFStatus")),
            InstanceID = rdr.GetString(rdr.GetOrdinal("InstanceID"))
        });
    }
    return list;
}

    public async Task<IncidentData?> GetDataByIRIDAsync(int irid)
    {
        using var con = new SqlConnection(_conn);
        using var cmd = new SqlCommand("IncidentReport_GetDataByIRID", con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@IRID", irid);
        await con.OpenAsync();
        using var rdr = await cmd.ExecuteReaderAsync();
        if (!await rdr.ReadAsync()) return null;

        return new IncidentData
        {
            IRID = rdr.GetInt32(rdr.GetOrdinal("IRID")),
            InitiatorMEmpID = rdr.GetInt32(rdr.GetOrdinal("InitiatorMEmpID")),
            EmpMEmpID = rdr.GetInt32(rdr.GetOrdinal("EmpMEmpID")),
            IncidentDate = rdr.GetDateTime(rdr.GetOrdinal("IncidentDate")),
            IncidentType = rdr.GetInt32(rdr.GetOrdinal("IncidentType")),
            CategoryID = rdr.GetInt32(rdr.GetOrdinal("CategoryID")),
            IncidentSeverity = rdr.GetInt32(rdr.GetOrdinal("IncidentSeverity")),
            IncidentDescription = rdr["IncidentDescription"].ToString() ?? "",
            IsHRBPApproval = Convert.ToBoolean(rdr["IsHRBPApproval"]),
            IsGHApproval = Convert.ToBoolean(rdr["IsGHApproval"]),
            IsTHApproval = Convert.ToBoolean(rdr["IsTHApproval"]),
            IsExpatApproval = Convert.ToBoolean(rdr["IsExpatApproval"]),
            EmpJustification = rdr["EmpJustification"].ToString() ?? "",
            IsViolation = Convert.ToBoolean(rdr["IsViolation"]),
            ActionType = rdr.GetInt32(rdr.GetOrdinal("ActionType"))
        };
    }

    public async Task<int> MasterInsertUpdateAsync(MasterInsertUpdateRequest r)
    {
        using var con = new SqlConnection(_conn);
        using var cmd = new SqlCommand("IncidentReport_Master_InsertUpdate", con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@IRID", r.IRID);
        cmd.Parameters.AddWithValue("@InitiatorMEmpID", r.InitiatorMEmpID);
        cmd.Parameters.AddWithValue("@EmpMEmpID", r.EmpMEmpID);
        cmd.Parameters.AddWithValue("@IncidentDate", r.IncidentDate);
        cmd.Parameters.AddWithValue("@IncidentType", r.IncidentType);
        cmd.Parameters.AddWithValue("@CategoryID", r.CategoryID);
        cmd.Parameters.AddWithValue("@IncidentSeverity", r.IncidentSeverity);
        cmd.Parameters.AddWithValue("@IncidentDescription", r.IncidentDescription ?? "");
        cmd.Parameters.AddWithValue("@IsHRBPApproval", r.IsHRBPApproval);
        cmd.Parameters.AddWithValue("@IsGHApproval", r.IsGHApproval);
        cmd.Parameters.AddWithValue("@IsTHApproval", r.IsTHApproval);
        cmd.Parameters.AddWithValue("@IsExpatApproval", r.IsExpatApproval);
        cmd.Parameters.AddWithValue("@EmpJustification", r.EmpJustification ?? "");
        cmd.Parameters.AddWithValue("@IsViolation", r.IsViolation);
        cmd.Parameters.AddWithValue("@ActionType", r.ActionType);

        await con.OpenAsync();
        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }
}
