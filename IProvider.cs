namespace AgentHarnessCore
{

    /// <summary>
    /// Acts as the raw intelligence or 'CPU' of the agent (e.g., an LLM or specific API).
    /// According to Harness Engineering principles, the provider is powerful but inert without orchestration.
    /// </summary>
    public interface IProvider
    {
        /// <summary>
        /// Generates a textual response based on the given prompt and execution context.
        /// </summary>
        Task<string> GenerateAsync(string prompt, CancellationToken cancellationToken = default);
    }
}