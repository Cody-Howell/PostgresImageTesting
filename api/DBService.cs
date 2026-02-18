using Dapper;
using HowlDev.Web.Helpers.DbConnector;

namespace api; 
public class DBService(DbConnector conn) {
    public Task<IEnumerable<int>> GetIdsAsync() =>
        conn.WithConnectionAsync(async conn => {
           string sql = "SELECT id from image;";
           return await conn.QueryAsync<int>(sql); 
        });

    public Task<int> SaveImageAsync(string imagePath, byte[] imageData) =>
        conn.WithConnectionAsync(async conn => {
            string sql = "INSERT INTO image (path, image) VALUES (@Path, @Image) RETURNING id;";
            return await conn.QuerySingleAsync<int>(sql, new { Path = imagePath, Image = imageData });
        });

    public Task<byte[]> GetImageAsync(int id) =>
        conn.WithConnectionAsync(async conn => {
            string sql = "SELECT image FROM image WHERE id = @id;";
            return await conn.QuerySingleAsync<byte[]>(sql, new {id});
        });

    public Task<string?> GetImagePathAsync(int id) =>
        conn.WithConnectionAsync(async conn => {
            string sql = "SELECT path FROM image WHERE id = @id;";
            return await conn.QuerySingleOrDefaultAsync<string?>(sql, new {id});
        });
}
