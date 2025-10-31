namespace RulesEngineDemo.Api.Models;

public sealed record OrderEvaluationRequest(
    string CustomerType,
    decimal OrderTotal,
    bool HasLoyaltySubscription,
    int CompletedOrders);
