using System.Data;
using Dapper;
using Orders.Application.Abstractions;
using Orders.Domain.Aggregates.Order;

namespace Orders.Infrastructure.DataAccess;

public class DapperOrderRepository(IDbConnection connection) : IOrderRepository
{
    public async Task<Order?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM Orders WHERE Id = @Id";
        return await connection.QueryFirstOrDefaultAsync<Order>(sql, new { Id = id });
    }

    public Task AddAsync(Order order, CancellationToken ct = default)
    {
        const string sql = @"INSERT INTO Orders (Id, CustomerId, OrderDate, Status)
                             VALUES (@Id, @CustomerId, @OrderDate, @Status)";
        return connection.ExecuteAsync(sql, order);
    }

    public void Update(Order order)
    {
        const string sql = "UPDATE Orders SET Status = @Status WHERE Id = @Id";
        connection.Execute(sql, new { order.Status, order.Id });
    }

    public void Remove(Order order)
    {
        const string sql = "DELETE FROM Orders WHERE Id = @Id";
        connection.Execute(sql, new { order.Id });
    }

    public Task<int> SaveChangesAsync(CancellationToken ct = default) =>
        Task.FromResult(0); // Dapper uses immediate execution

    public async Task<(List<Order> Items, int TotalCount)> GetPagedAsync(
        int page, int pageSize, string? status = null, CancellationToken ct = default)
    {
        var whereClause = string.IsNullOrWhiteSpace(status) ? "" : "WHERE Status = @Status";
        var countSql = $"SELECT COUNT(*) FROM Orders {whereClause}";
        var dataSql = $@"SELECT * FROM Orders {whereClause}
                         ORDER BY OrderDate DESC
                         OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";

        var totalCount = await connection.ExecuteScalarAsync<int>(countSql, new { Status = status });
        var items = (await connection.QueryAsync<Order>(dataSql,
            new { Status = status, Offset = (page - 1) * pageSize, PageSize = pageSize })).ToList();

        return (items, totalCount);
    }
}
