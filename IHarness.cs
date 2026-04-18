namespace AgentHarnessCore
{

    /// <summary>
    /// The Operating System for the agent. It manages the topology, memory, prompt chains, 
    /// and the execution policies between Providers and Gates.
    /// </summary>
    public interface IHarness
    {
        /// <summary>
        /// Executes a task using the configured providers and gates under a specific architectural strategy.
        /// </summary>
        Task<string> ExecuteAsync(string taskDescription, int maxAttempts = 3, CancellationToken cancellationToken = default);
    }
}