namespace AgentHarnessCore
{

    /// <summary>
    /// Represents the evaluation result from a verification Gate.
    /// </summary>
    /// <param name="IsPassed">True if the output meets the gate's strict criteria.</param>
    /// <param name="Feedback">Constructive feedback passed back to the provider on failure.</param>
    public record GateResult(bool IsPassed, string Feedback);
}