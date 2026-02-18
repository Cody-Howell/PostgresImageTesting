using Dapper;
using HowlDev.Web.Helpers.DbConnector;

namespace api; 
public class DBService(DbConnector conn) {
    public Task<IEnumerable<int>> GetIdsAsync() =>
        conn.WithConnectionAsync(async conn => {
           string sql = "SELECT id from image;";
           return await conn.QueryAsync<int>(sql); 
        });
}