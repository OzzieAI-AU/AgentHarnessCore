namespace AgentHarnessCore
{

    using AgentHarnessCore;


    internal class Examples
    {


        public async Task RunEscalationExample()
        {

            var fastModel = new SyntheticLlmProvider("Llama-3-8B (Cheap)");
            var smartModel = new SyntheticLlmProvider("GPT-4 (Expensive)");

            var strictGates = new List<IGate>
            {
                new RequiredFormatGate("JSON"),
                new MaxLengthGate(500)
            };

            var costSaverHarness = new EscalationHarness(fastModel, smartModel, strictGates);

            Console.WriteLine("Initiating Cost-Saver Escalation Workflow...");
            // The fast model will try. If it misses the JSON requirement or is too long, 
            // the harness automatically fails over to the smart model.
            string finalResult = await costSaverHarness.ExecuteAsync("Extract the invoice data into valid JSON.");

            Console.WriteLine($"\n=== Execution Result ===");
            Console.WriteLine(finalResult);
        }

        public async Task RunParallelRaceExample()
        {
            // Multiple models / temperatures 
            var providers = new List<IProvider>
            {
                new SyntheticLlmProvider("Model-A-Fast"),
                new SyntheticLlmProvider("Model-B-Precise"),
                new SyntheticLlmProvider("Model-C-Creative")
            };

            var singleGate = new List<IGate> { new MaxLengthGate(200) };

            var parallelHarness = new ParallelRoutingHarness(providers, singleGate);

            Console.WriteLine("Initiating Parallel Multi-Agent Race...");
            string winnerResult = await parallelHarness.ExecuteAsync("Solve the architectural problem.");

            Console.WriteLine($"\n=== Winner Output ===");
            Console.WriteLine(winnerResult);
        }

        public async Task RunPipelineExample()
        {
            // We can use the same model, but instantiate it to act in different roles
            var planningAgent = new SyntheticLlmProvider("Claude-3.5-Sonnet (Planner Role)");
            var executionAgent = new SyntheticLlmProvider("Claude-3.5-Sonnet (Execution Role)");

            var pipelineHarness = new SequentialPipelineHarness(planningAgent, executionAgent);

            Console.WriteLine("Initiating Planner-Generator Pipeline...");

            string finalResult = await pipelineHarness.ExecuteAsync("Write a comprehensive marketing strategy for a new coffee brand.");

            Console.WriteLine($"\n=== Final Pipeline Result ===");
            Console.WriteLine(finalResult);
        }
    }

    /// <summary>
    /// Attempts the task with a primary (usually cheaper) provider. 
    /// If it fails the gates, it escalates to a fallback (smarter/more expensive) provider.
    /// </summary>
    public class EscalationHarness : IHarness
    {

        private readonly IProvider _cheapProvider;
        private readonly IProvider _expensiveProvider;
        private readonly IEnumerable<IGate> _gates;

        public EscalationHarness(IProvider cheapProvider, IProvider expensiveProvider, IEnumerable<IGate> gates)
        {
            _cheapProvider = cheapProvider;
            _expensiveProvider = expensiveProvider;
            _gates = gates;
        }

        public async Task<string> ExecuteAsync(string taskDescription, int maxAttempts = 1, CancellationToken cancellationToken = default)
        {
            // Step 1: Try the cheap provider
            string output = await _cheapProvider.GenerateAsync(taskDescription, cancellationToken);
            if (await PassesAllGates(taskDescription, output, cancellationToken))
            {
                return $"[SUCCESS VIA FAST MODEL]\n{output}";
            }

            // Step 2: Escalate to the expensive provider on failure
            output = await _expensiveProvider.GenerateAsync(taskDescription, cancellationToken);
            if (await PassesAllGates(taskDescription, output, cancellationToken))
            {
                return $"[SUCCESS VIA ESCALATION MODEL]\n{output}";
            }

            throw new InvalidOperationException("Both the primary and fallback providers failed the verification gates.");
        }

        private async Task<bool> PassesAllGates(string task, string output, CancellationToken token)
        {
            foreach (var gate in _gates)
            {
                var result = await gate.EvaluateAsync(task, output, token);
                if (!result.IsPassed) return false;
            }
            return true;
        }
    }

    /// <summary>
    /// Executes a sequence of providers, where the output of the previous provider 
    /// becomes the input (or context) for the next provider.
    /// </summary>
    public class SequentialPipelineHarness : IHarness
    {

        private readonly IProvider _planner;
        private readonly IProvider _generator;

        public SequentialPipelineHarness(IProvider planner, IProvider generator)
        {
            _planner = planner;
            _generator = generator;
        }

        public async Task<string> ExecuteAsync(string taskDescription, int maxAttempts = 1, CancellationToken cancellationToken = default)
        {
            // Step 1: Planning Phase
            string planningPrompt = $"You are a senior architect. Create a bulleted plan for the following task: {taskDescription}";
            string plan = await _planner.GenerateAsync(planningPrompt, cancellationToken);

            // Step 2: Generation Phase (Feeding the plan to the next agent)
            string generationPrompt = $"You are an execution agent. Follow this plan strictly to complete the task.\n\nPLAN:\n{plan}\n\nTASK:\n{taskDescription}";
            string finalOutput = await _generator.GenerateAsync(generationPrompt, cancellationToken);

            // Note: You could wrap Gates around each step here for even more rigor!
            return $"--- PLAN CREATED ---\n{plan}\n\n--- FINAL OUTPUT ---\n{finalOutput}";
        }
    }

    /// <summary>
    /// A robust synthetic provider used for testing Harness configurations offline. 
    /// It simulates different LLM behaviors, network latencies, formatting failures, 
    /// and self-correction capabilities to rigorously test your Gates and Harness logic.
    /// </summary>
    public class SyntheticLlmProvider : IProvider
    {

        /// <summary>
        /// The identifier for this synthetic model (e.g., "Claude-3.5-Sonnet" or "Llama-3-8B").
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Simulates the time it takes for the model to generate a response (Time To First Token + Generation).
        /// Crucial for testing Parallel Routing Harnesses.
        /// </summary>
        public int SimulatedLatencyMs { get; }

        /// <summary>
        /// Determines if the model is capable of passing complex gates or understanding feedback.
        /// Use 'false' to simulate cheap/fast models that need to be escalated.
        /// </summary>
        public bool IsAdvancedModel { get; }

        public SyntheticLlmProvider(string name, int simulatedLatencyMs = 500, bool isAdvancedModel = true)
        {
            Name = name;
            SimulatedLatencyMs = simulatedLatencyMs;
            IsAdvancedModel = isAdvancedModel;
        }

        public async Task<string> GenerateAsync(string prompt, CancellationToken cancellationToken = default)
        {
            // 1. Simulate network and generation latency
            await Task.Delay(SimulatedLatencyMs, cancellationToken);

            // 2. Scenario: Evaluator-Optimizer Feedback Loop
            // If the Harness caught a Gate failure and appended feedback to the prompt
            if (prompt.Contains("Consider the following feedback", StringComparison.OrdinalIgnoreCase))
            {
                if (IsAdvancedModel)
                {
                    return $"[{Name}] Apologies for the previous error. Here is the concise, corrected response. [VERIFIED]";
                }
                else
                {
                    // A "cheap" model might fail to understand the feedback and still break the rules
                    return $"[{Name}] I tried to fix it but I am a basic model and my output is still way too long and lacks the keyword.";
                }
            }

            // 3. Scenario: Sequential Pipeline (Planner Role)
            if (prompt.Contains("bulleted plan", StringComparison.OrdinalIgnoreCase))
            {
                return $"[{Name}] Plan Outline:\n- Phase 1: Context Gathering\n- Phase 2: Execution Engine\n- Phase 3: Verification";
            }

            // 4. Scenario: Sequential Pipeline (Generator Role)
            if (prompt.Contains("Follow this plan strictly", StringComparison.OrdinalIgnoreCase))
            {
                return $"[{Name}] Executing the plan parameters. Context gathered successfully. Execution engine online. Verification complete.";
            }

            // 5. Scenario: Escalation Harness (JSON formatting constraint)
            if (prompt.Contains("JSON", StringComparison.OrdinalIgnoreCase))
            {
                if (IsAdvancedModel)
                {
                    // Passes the RequiredFormatGate("JSON")
                    return "{\n  \"status\": \"success\",\n  \"data\": \"Invoice extracted\"\n}";
                }
                else
                {
                    // Fails the RequiredFormatGate("JSON") so the Harness can trigger a fallback
                    return $"[{Name}] Here is the data you asked for: Invoice extracted successfully. Wait, I forgot to format this as JSON.";
                }
            }

            // 6. Default Scenario: The "Oneshot" Failure
            // Intentionally returns a verbose response to trigger MaxLengthGate failures on the first try.
            return $"[{Name}] Here is a very lengthy and detailed explanation of the topic you requested. " +
                   "It goes on for quite a while to ensure that any structural validation gates checking for " +
                   "extreme verbosity will correctly trigger, flag this response as invalid, and initiate the feedback loop. " +
                   "Harness engineering requires testing these exact failure modes gracefully!";
        }
    }
}