using NiagaLedger.Api.Common;

namespace NiagaLedger.Api.Domain;

/// <summary>Moving weighted average cost.</summary>
public static class StockValuation
{
    /// <summary>
    /// Cost of goods leaving the stock. The last units take the whole remaining value, so an
    /// empty stock is always worth exactly zero.
    /// </summary>
    public static decimal CostOfIssue(int quantity, int stockQuantity, decimal stockValue)
    {
        if (quantity <= 0)
            throw new BusinessRuleException("Jumlah barang harus lebih dari nol.");

        if (quantity > stockQuantity)
            throw new BusinessRuleException(
                $"Stok tidak cukup. Tersedia {stockQuantity}, diminta {quantity}.");

        return quantity == stockQuantity
            ? stockValue
            : Money.Round(stockValue * quantity / stockQuantity);
    }
}
