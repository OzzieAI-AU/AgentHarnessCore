namespace AgentHarnessCore
{

    /// <summary>
    /// The fundamental interface for all tools/plugins in the Agentica ecosystem.
    /// This matches the implementation of your FileToolExecutor.
    /// </summary>
    public interface IAgentTool
    {
        string Name { get; }
        string Description { get; }
        object GetToolDefinition();
        Task<string> ExecuteAsync(string jsonArguments);
    }
}