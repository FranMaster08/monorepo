using Bank.Transaction.Api.Domain.Entities.Transaction;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;

namespace Bank.Transaction.Api.Application.database;

public interface IDatabaseService
{
    DbSet<TransactionEntity> Transaction { get; set; }
    Task<bool> SaveAsync(CancellationToken cancellationToken = default);
} 
