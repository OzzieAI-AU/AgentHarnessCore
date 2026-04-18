namespace AgentHarnessCore
{

    /// <summary>
    /// Represents the safety guardrails, evaluators, and verification loops.
    /// Gates enforce the "acceptance gated attempt loop" to narrow the agent's focus,
    /// discipline the model, and ensure reliable completion conditions.
    /// </summary>
    public interface IGate
    {
        /// <summary>
        /// Evaluates the provider's output against specific mathematical, logical, or structural rules.
        /// </summary>
        Task<GateResult> EvaluateAsync(string originalTask, string providerOutput, CancellationToken cancellationToken = default);
    }
}