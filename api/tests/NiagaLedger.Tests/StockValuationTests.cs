using NiagaLedger.Api.Common;
using NiagaLedger.Api.Domain;

namespace NiagaLedger.Tests;

public class StockValuationTests
{
    [Fact]
    public void Cost_uses_the_average_of_all_purchases()
    {
        // 10 x 50.000 + 5 x 65.000 = 825.000 for 15 units, so 55.000 each
        Assert.Equal(385_000m, StockValuation.CostOfIssue(7, 15, 825_000));
    }

    [Fact]
    public void Selling_the_last_units_leaves_no_rounding_value()
    {
        var quantity = 3;
        var value = 100m;

        while (quantity > 0)
            value -= StockValuation.CostOfIssue(1, quantity--, value);

        Assert.Equal(0m, value);
    }

    [Fact]
    public void Cannot_sell_more_than_the_stock() =>
        Assert.Throws<BusinessRuleException>(() => StockValuation.CostOfIssue(4, 3, 100));
}
