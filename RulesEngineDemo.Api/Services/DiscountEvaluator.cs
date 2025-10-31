using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RulesEngineDemo.Api.Models;
using RulesEngineDemo.Api.Rules;

namespace RulesEngineDemo.Api.Services;

internal static class DiscountEvaluator
{
    internal static async Task<DiscountEvaluationResponse> EvaluateAsync(
        OrderEvaluationRequest request,
        RulesEngine.RulesEngine engine)
    {
        var results = await engine.ExecuteAllRulesAsync(DiscountWorkflow.WorkflowName, request);

        var matched = results
            .Where(r => r.IsSuccess)
            .Select(r => DiscountWorkflow.Describe(r.Rule.RuleName ?? string.Empty))
            .DistinctBy(r => r.RuleName)
            .ToList();

        var applied = matched
            .OrderByDescending(r => r.DiscountRate)
            .FirstOrDefault() ?? DiscountWorkflow.NoMatch;

        return new DiscountEvaluationResponse(
            AppliedDiscountRate: applied.DiscountRate,
            Message: applied.Description,
            MatchedRecommendations: matched.Count > 0 ? matched : new List<DiscountRecommendation> { applied });
    }
}
