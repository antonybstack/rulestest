using System.Collections.Generic;
using RulesEngine.Models;
using RulesEngineDemo.Api.Models;

namespace RulesEngineDemo.Api.Rules;

internal static class DiscountWorkflow
{
    internal const string WorkflowName = "order-discount";

    private static readonly IReadOnlyDictionary<string, DiscountRecommendation> Recommendations =
        new Dictionary<string, DiscountRecommendation>
        {
            ["VipHighValueOrder"] = new("VipHighValueOrder", 0.20m, "VIP customers with orders over $500 receive a 20% discount."),
            ["HighValueOrder"] = new("HighValueOrder", 0.10m, "Any order above $1,000 earns a 10% discount."),
            ["LoyalSubscriber"] = new("LoyalSubscriber", 0.05m, "Loyalty subscribers with 5+ completed orders get a 5% discount."),
        };

    private static readonly DiscountRecommendation NoMatchRecommendation =
        new("NoDiscount", 0m, "No discount rules matched; standard pricing applies.");

    internal static DiscountRecommendation NoMatch => NoMatchRecommendation;

    internal static Workflow[] Build() =>
    [
        new Workflow
        {
            WorkflowName = WorkflowName,
            Rules = new List<Rule>
            {
                new()
                {
                    RuleName = "VipHighValueOrder",
                    Expression = "input1.CustomerType == \"VIP\" && input1.OrderTotal >= 500"
                },
                new()
                {
                    RuleName = "HighValueOrder",
                    Expression = "input1.OrderTotal >= 1000"
                },
                new()
                {
                    RuleName = "LoyalSubscriber",
                    Expression = "input1.HasLoyaltySubscription && input1.CompletedOrders >= 5"
                }
            }
        }
    ];

    internal static DiscountRecommendation Describe(string ruleName) =>
        Recommendations.TryGetValue(ruleName, out var recommendation)
            ? recommendation
            : NoMatchRecommendation;
}
