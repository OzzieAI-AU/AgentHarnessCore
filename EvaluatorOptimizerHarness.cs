/// <summary>
/// Reference: Rethinking AI Agents: The Rise of Harness Engineering
/// URL: https://www.youtube.com/watch?v=Xxuxg8PcBvc
/// 
/// Harness Engineering represents the "Operating System" layer around LLMs. 
/// This library formalizes the execution contracts between Raw Models (Providers), 
/// Verification Logic (Gates), and the topological structures that bind them (Harnesses).
/// </summary>
namespace AgentHarnessCore
{


    using System;
    using System.Text;
    using System.Threading;
    using System.Threading.Tasks;
    using System.Collections.Generic;


    /// <summary>
    /// Implements the "Evaluator-Optimizer" loop pattern. 
    /// It queries the provider, passes the output through all gates, and if any gate fails, 
    /// it dynamically rewrites the prompt with the failure feedback and retries.
    /// </summary>
    public class EvaluatorOptimizerHarness : IHarness
    {

        private readonly IProvider _provider;
        private readonly IEnumerable<IGate> _gates;

        public EvaluatorOptimizerHarness(IProvider provider, IEnumerable<IGate> gates)
        {
            _provider = provider ?? throw new ArgumentNullException(nameof(provider));
            _gates = gates ?? throw new ArgumentNullException(nameof(gates));
        }

        public async Task<string> ExecuteAsync(string taskDescription, int maxAttempts = 3, CancellationToken cancellationToken = default)
        {
            string currentPrompt = taskDescription;
            string lastOutput = string.Empty;

            for (int attempt = 1; attempt <= maxAttempts; attempt++)
            {
                cancellationToken.ThrowIfCancellationRequested();

                // 1. Generation Phase (Delegation)
                lastOutput = await _provider.GenerateAsync(currentPrompt, cancellationToken);

                // 2. Verification Phase (Gates)
                bool allPassed = true;
                var feedbackBuilder = new StringBuilder();

                foreach (var gate in _gates)
                {
                    var gateResult = await gate.EvaluateAsync(taskDescription, lastOutput, cancellationToken);
                    if (!gateResult.IsPassed)
                    {
                        allPassed = false;
                        feedbackBuilder.AppendLine($"- Gate Feedback: {gateResult.Feedback}");
                    }
                }

                // 3. Completion Condition
                if (allPassed)
                {
                    return lastOutput;
                }

                // 4. Narrowing the loop with dynamic optimization
                currentPrompt = $"{taskDescription}\n\n[SYSTEM: Your previous attempt failed. Consider the following feedback and correct your output:]\n{feedbackBuilder}";
            }

            throw new InvalidOperationException($"Harness Exhaustion: Failed to pass gates after {maxAttempts} attempts. Last output: {lastOutput}");
        }
    }
}