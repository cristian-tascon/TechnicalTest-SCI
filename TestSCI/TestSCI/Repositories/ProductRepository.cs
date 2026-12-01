using Microsoft.Data.SqlClient;
using System.Data;
using TestSCI.Models;
namespace TestSCI.Repositories
{
    public sealed class ProductRepository : IProductRepository
    {

        private readonly string _connectionString;

        public ProductRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("The connection string is missing. 'DefaultConnection'.");
        }

        public async Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken ct = default)
        {
            await using var connection = new SqlConnection(_connectionString);
            await using var command = CreateCommand(connection, "dbo.usp_Product_GetAll");
            await connection.OpenAsync(ct);

            var products = new List<Product>();
            await using var reader = await command.ExecuteReaderAsync(ct);
            while (await reader.ReadAsync(ct))
            {
                products.Add(MapProduct(reader));
            }
            return products;
        }

        public async Task<Product?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            await using var connection = new SqlConnection(_connectionString);
            await using var command = CreateCommand(connection, "dbo.usp_Product_GetById");
            command.Parameters.Add(new SqlParameter("@Id", SqlDbType.Int) { Value = id });
            await connection.OpenAsync(ct);

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await reader.ReadAsync(ct) ? MapProduct(reader) : null;
        }

        public async Task<int> CreateAsync(Product product, CancellationToken ct = default)
        {
            await using var connection = new SqlConnection(_connectionString);
            await using var command = CreateCommand(connection, "dbo.usp_Product_Create");
            AddProductParameters(command, product);
            await connection.OpenAsync(ct);

            var newId = await command.ExecuteScalarAsync(ct);
            return Convert.ToInt32(newId);
        }

        public async Task<bool> UpdateAsync(Product product, CancellationToken ct = default)
        {
            await using var connection = new SqlConnection(_connectionString);
            await using var command = CreateCommand(connection, "dbo.usp_Product_Update");
            command.Parameters.Add(new SqlParameter("@Id", SqlDbType.Int) { Value = product.Id });
            AddProductParameters(command, product);
            await connection.OpenAsync(ct);

            var affected = await command.ExecuteScalarAsync(ct);
            return Convert.ToInt32(affected) > 0;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            await using var connection = new SqlConnection(_connectionString);
            await using var command = CreateCommand(connection, "dbo.usp_Product_Delete");
            command.Parameters.Add(new SqlParameter("@Id", SqlDbType.Int) { Value = id });
            await connection.OpenAsync(ct);

            var affected = await command.ExecuteScalarAsync(ct);
            return Convert.ToInt32(affected) > 0;
        }


        //HELPERS PRIVADOS

        private static SqlCommand CreateCommand(SqlConnection connection, string procedureName) =>
        new(procedureName, connection) { CommandType = CommandType.StoredProcedure };

        private static void AddProductParameters(SqlCommand command, Product product)
        {
            command.Parameters.Add(new SqlParameter("@Name", SqlDbType.NVarChar, 100) { Value = product.Name });
            command.Parameters.Add(new SqlParameter("@Description", SqlDbType.NVarChar, 500)
            {
                Value = (object?)product.Description ?? DBNull.Value
            });
            command.Parameters.Add(new SqlParameter("@Price", SqlDbType.Decimal)
            {
                Precision = 18,
                Scale = 2,
                Value = product.Price
            });
        }

        private static Product MapProduct(SqlDataReader reader) => new()
        {
            Id = reader.GetInt32(reader.GetOrdinal("Id")),
            Name = reader.GetString(reader.GetOrdinal("Name")),
            Description = reader.IsDBNull(reader.GetOrdinal("Description"))
                ? null
                : reader.GetString(reader.GetOrdinal("Description")),
            Price = reader.GetDecimal(reader.GetOrdinal("Price")),
            CreatedDate = reader.GetDateTime(reader.GetOrdinal("CreatedDate"))
        };

    }
}
