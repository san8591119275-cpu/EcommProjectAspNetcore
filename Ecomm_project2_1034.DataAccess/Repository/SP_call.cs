using Dapper;
using Ecomm_project2_1034.DataAccess.Data;
using Ecomm_project2_1034.DataAccess.Repository.IRepository;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

public class SP_call : ISP_call
{
    private readonly ApplicationDbContext _context;
    private static string connectionstring = "";

    public SP_call(ApplicationDbContext context)
    {
        _context = context;
        connectionstring = _context.Database.GetDbConnection().ConnectionString;
    }

    public void Dispose()
    {
        _context.Dispose();
    }

    public void Execute(string procedureName, DynamicParameters param = null)
    {
        using (SqlConnection sqlConnection = new SqlConnection(connectionstring))
        {
            sqlConnection.Open();
            sqlConnection.Execute(procedureName, param, commandType: CommandType.StoredProcedure);
        }
    }

    public IEnumerable<T> List<T>(string procedureName, DynamicParameters param = null)
    {
        using (SqlConnection sqlConnection = new SqlConnection(connectionstring))
        {
            sqlConnection.Open();
            return sqlConnection.Query<T>(procedureName, param, commandType: 
                CommandType.StoredProcedure);
        };
    }

    public Tuple<IEnumerable<T1>, IEnumerable<T2>> List<T1, T2>(string procedureName, 
        DynamicParameters param = null)
    {
        using (SqlConnection sqlConnection = new SqlConnection(connectionstring))
        {
            sqlConnection.Open();
            var result = sqlConnection.QueryMultiple(procedureName, param, 
                commandType: CommandType.StoredProcedure);
            var item1 = result.Read<T1>();
            var item2 = result.Read<T2>();
            if (item1 != null && item2 != null)
            {
                return new Tuple<IEnumerable<T1>, IEnumerable<T2>>(item1, item2);
            }
            return new Tuple<IEnumerable<T1>, IEnumerable<T2>>(new List<T1>(), new List<T2>());
        }
    }

    public T Single<T>(string procedureName, DynamicParameters param = null)
    {
        using (SqlConnection sqlConnection = new SqlConnection(connectionstring))
        {
            sqlConnection.Open();
            return sqlConnection.ExecuteScalar<T>(procedureName, param, commandType: CommandType.StoredProcedure);
        }
    }

    public T OneRecord<T>(string procedureName, DynamicParameters param = null)
    {
        using (SqlConnection sqlConnection = new SqlConnection(connectionstring))
        {
            sqlConnection.Open();
            var value = sqlConnection.Query<T>(procedureName, param, commandType: CommandType.StoredProcedure);
            return value.FirstOrDefault();
        }
    }

    public T GetCoverTypeById<T>(int id)
    {
        using (SqlConnection sqlConnection = new SqlConnection(connectionstring))
        {
            sqlConnection.Open();
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@id", id, DbType.Int32, ParameterDirection.Input);
            return sqlConnection.ExecuteScalar<T>("SP_GetCoverType", parameters, commandType: CommandType.StoredProcedure);
        }
    }
}
