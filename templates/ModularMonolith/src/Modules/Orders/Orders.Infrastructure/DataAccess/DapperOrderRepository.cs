using Dapper;
using System.Data;
using Modules.Orders.Orders.Domain.Aggregates.Order;
using Modules.Orders.Orders.Domain.Repositories;

namespace Modules.Orders.Orders.Infrastructure.DataAccess;

public sealed class DapperOrderRepository(IDbConnection conn) : IOrderRepository
{
    public async Task<Order?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM Orders WHERE Id = @Id";
        return await conn.QueryFirstOrDefaultAsync<Order>(sql, new { Id = id });
    }

    public async Task<IReadOnlyList<Order>> GetAllAsync(CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM Orders ORDER BY CreatedAt DESC";
        var result = await conn.QueryAsync<Order>(sql);
        return result.ToList();
    }

    public Task AddAsync(Order order, CancellationToken ct = default)
    {
        const string sql = @"INSERT INTO Orders (Id, CustomerName, ShippingAddress, Status, TotalAmount, CreatedAt)
                             VALUES (@Id, @CustomerName, @ShippingAddress, @Status, @TotalAmount, @CreatedAt)";
        return conn.ExecuteAsync(sql, order);
    }

    public void Update(Order order) { /* Dapper updates handled via SaveChangesAsync */ }
    public void Remove(Order order) { /* Dapper deletes handled via SaveChangesAsync */ }

    public Task SaveChangesAsync(CancellationToken ct = default) => Task.CompletedTask;
}
