using System;

namespace Bank.Transaction.Api.Domain.Entities.Transaction;

public class TransactionEntity
{
    public int Id { get; set; }
    public string CorrelationId { get; set; } = string.Empty;
    public DateTime TransactionDate { get; set; }
    public string CurrentState { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string SourceAccount { get; set; } = string.Empty;
    public string DestinationAccount { get; set; } = string.Empty;
    public int CustomerId { get; set; }
}
