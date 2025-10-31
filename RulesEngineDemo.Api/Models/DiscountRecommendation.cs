namespace RulesEngineDemo.Api.Models;

public sealed record DiscountRecommendation(
    string RuleName,
    decimal DiscountRate,
    string Description);
