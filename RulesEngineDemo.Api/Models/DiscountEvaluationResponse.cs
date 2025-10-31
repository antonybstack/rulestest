using System.Collections.Generic;

namespace RulesEngineDemo.Api.Models;

public sealed record DiscountEvaluationResponse(
    decimal AppliedDiscountRate,
    string Message,
    IReadOnlyCollection<DiscountRecommendation> MatchedRecommendations);
