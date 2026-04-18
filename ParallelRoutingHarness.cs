namespace AgentHarnessCore
{

    /// <summary>
    /// Implements the "Parallelization" pattern.
    /// Executes multiple providers concurrently and returns the fastest output that successfully passes all gates.
    /// </summary>
    public class ParallelRoutingHarness : IHarness
    {
        private readonly IEnumerable<IProvider> _providers;
        private readonly IEnumerable<IGate> _gates;

        public ParallelRoutingHarness(IEnumerable<IProvider> providers, IEnumerable<IGate> gates)
        {
            _providers = providers ?? throw new ArgumentNullException(nameof(providers));
            _gates = gates ?? throw new ArgumentNullException(nameof(gates));
        }

        public async Task<string> ExecuteAsync(string taskDescription, int maxAttempts = 1, CancellationToken cancellationToken = default)
        {
            var tasks = _providers.Select(provider => RunSingleProviderAsync(provider, taskDescription, cancellationToken));

            // Using Task.WhenAny to grab the first successfully verified response.
            var completedTasks = tasks.ToList();
            while (completedTasks.Count > 0)
            {
                var finishedTask = await Task.WhenAny(completedTasks);
                completedTasks.Remove(finishedTask);

                if (finishedTask.Status == TaskStatus.RanToCompletion && finishedTask.Result != null)
                {
                    return finishedTask.Result;
                }
            }

            throw new InvalidOperationException("All parallel providers failed to produce gate-verified output.");
        }

        private async Task<string> RunSingleProviderAsync(IProvider provider, string task, CancellationToken token)
        {
            var output = await provider.GenerateAsync(task, token);
            foreach (var gate in _gates)
            {
                var result = await gate.EvaluateAsync(task, output, token);
                if (!result.IsPassed) return null; // Fails silently, dropping out of the race
            }
            return output;
        }
    }
}