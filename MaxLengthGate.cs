namespace AgentHarnessCore
{

    /// <summary>
    /// A structural gate that prevents the agent from generating overly verbose text.
    /// </summary>
    public class MaxLengthGate : IGate
    {
        private readonly int _maxLength;

        public MaxLengthGate(int maxLength)
        {
            _maxLength = maxLength;
        }

        public Task<GateResult> EvaluateAsync(string originalTask, string providerOutput, CancellationToken cancellationToken = default)
        {
            if (providerOutput.Length > _maxLength)
            {
                return Task.FromResult(new GateResult(false, $"Output length is {providerOutput.Length}. It must be strictly under {_maxLength} characters. Be concise."));
            }

            return Task.FromResult(new GateResult(true, "Length valid."));
        }
    }
}