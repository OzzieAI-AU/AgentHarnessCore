# OzzieAI.Agentica: The Harness Engineering Framework

![Framework Architecture](Images/img1.png)

## 🚀 Overview
**OzzieAI.Agentica** is a high-performance C# library designed to implement the next generation of AI Agent orchestration: **Harness Engineering**. 

As detailed in the seminal research ["Rethinking AI Agents: The Rise of Harness Engineering"](https://www.youtube.com/watch?v=Xxuxg8PcBvc), the raw model is no longer the bottleneck—the **Harness** is the differentiator. This library provides the "Operating System" required to turn unpredictable Large Language Models into deterministic, reliable, and collaborative workforce units.

- **Official Website:** [https://www.ozzieai.com/](https://www.ozzieai.com/)
- **Community Forum:** [https://forum.ozzieai.com/](https://forum.ozzieai.com/)

---

## 🧠 How It Works: The "Agent OS" Philosophy

In this framework, an Agent is not just a prompt. An Agent is **Model + Harness**. 

### The Three Core Pillars:

1.  **The Provider (`IProvider`):** The "CPU." This is the raw intelligence (LLM). It is powerful but inert without a harness.
2.  **The Gate (`IGate`):** The "Verifier." These are deterministic C# verification loops that check for structural integrity, safety, and correctness.
3.  **The Harness (`IHarness`):** The "Operating System." It manages the topology of calls, handles self-correction loops, and routes data between the CPU and the disk (Tools).

![Harness vs Raw LLM](Images/img2.png)

---

## 🛠️ Key Components & Patterns

### 1. Evaluator-Optimizer Loop
This pattern implements an **acceptance-gated attempt loop**. If a provider generates a response that fails a `MaxLengthGate` or `RequiredFormatGate`, the Harness intercepts the failure, appends the C# feedback to the context, and forces the model to self-correct.

### 2. Parallel Routing
For high-performance tasks, the Harness can race multiple `IProvider` instances simultaneously. The first response to pass all `IGate` verifications is returned, while the others are cancelled, buying you speed through token-parallelism.

### 3. A2AP: Agent-to-Agent Protocol
The framework utilizes **A2AP** to allow disparate agents to communicate via a typed, mission-critical protocol.
- **Boss:** Deploys the Swarm.
- **Manager:** Orchestrates the Task List.
- **Worker:** Executes the specialized work using a local Harness.

---

## 💡 Combining Harness Engineering with A2AP

The real power of this library is realized when **Harnesses** are used at the "Leaf" (Worker) level of an **A2AP Swarm**.

![Swarm Topology](Images/img3.png)

**The Logic Flow:**
1.  A **Boss Agent** receives a high-level goal and generates an `A2AP.SwarmDeploymentPlan`.
2.  A **Manager Agent** instantiates **Worker Agents** and sends them `TaskAssignmentMessages`.
3.  Each **Worker Agent** contains a **Harness**. When the Worker processes a task, it doesn't just call the LLM once. It enters a local `EvaluatorOptimizerHarness` loop.
4.  The Worker ensures the output is **Gate-Verified** before ever sending the `ResultSubmissionMessage` back to the Manager.

**Result:** You achieve "Recursive Reliability"—the swarm is reliable because every individual worker is mathematically constrained by its local harness.

---

## 💻 Usage Example

'```csharp
// Define your OS (Harness)
var harness = new EvaluatorOptimizerHarness(
    new SyntheticLlmProvider("Claude-3.5-Sonnet"), 
    new List<IGate> { new MaxLengthGate(100) }
);

// Execute with self-healing capabilities
string approvedResult = await harness.ExecuteAsync("Generate a summary of A2AP.");
'```

---

© 2026 OzzieAI. All rights reserved. Built for the era of systematic AI science.