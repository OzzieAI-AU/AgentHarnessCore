namespace AgentHarnessCore
{

    /// <summary>
    /// A compliance gate that ensures the output formats specific constraints (e.g., JSON).
    /// </summary>
    public class RequiredFormatGate : IGate
    {
        private readonly string _requiredSubstring;

        public RequiredFormatGate(string requiredSubstring)
        {
            _requiredSubstring = requiredSubstring;
        }

        public Task<GateResult> EvaluateAsync(string originalTask, string providerOutput, CancellationToken cancellationToken = default)
        {
            if (!providerOutput.Contains(_requiredSubstring, StringComparison.OrdinalIgnoreCase))
            {
                return Task.FromResult(new GateResult(false, $"Your output is missing the required format or keyword: '{_requiredSubstring}'. Ensure it is included."));
            }

            return Task.FromResult(new GateResult(true, "Format verified."));
        }
    }
}