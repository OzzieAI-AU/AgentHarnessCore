# Contributing to OzzieAI.Agentica

First, thank you for helping us build the future of **Harness Engineering**. We are moving the field from "Prompt Engineering" to "Systematic Science," and your contributions are vital.

- **Join the discussion:** [https://forum.ozzieai.com/](https://forum.ozzieai.com/)
- **Project Home:** [https://www.ozzieai.com/](https://www.ozzieai.com/)

---

## ⚖️ Our Engineering Standards

To maintain the integrity of the framework, all contributions must adhere to the **Zero-Placeholder Policy**:

1.  **No TODOs:** Logic must be complete. If a feature is not ready, do not submit it.
2.  **Beautiful Documentation:** Every class and interface must be XML-documented with clear descriptions of its role in the Harness topology.
3.  **Ablation Ready:** Code must be decoupled via interfaces (`IProvider`, `IGate`, `IHarness`) so that performance can be ablated (measured) in isolation.

![Contribution Workflow](Images/img4.png)

---

## 🛠️ Development Guidelines

### 1. Creating New Tools
When implementing `IAgentTool` (like our `FileToolExecutor`), ensure that you provide a comprehensive JSON Schema in `GetToolDefinition()`. This is how the "CPU" (LLM) understands its "Hands" (Tools).

### 2. Building Gates
Gates are the most critical part of safety. If you create a new `IGate`, it should:
- Be as deterministic as possible.
- Provide clear, natural-language feedback in the `GateResult` so the model knows how to fix its mistake in the next iteration.

![Gate Logic Flow](Images/img5.png)

### 3. Implementing A2AP Messages
If you extend the **Agent-to-Agent Protocol**, ensure you inherit from `A2APMessage` and maintain the `CorrelationId` and `SwarmId` throughout the message lifecycle to ensure the mission remains auditable.

---

## 📬 Pull Request Process

1.  **Fork the Repo:** Create a feature branch.
2.  **Synthetic Testing:** All features must be tested using the `SyntheticLlmProvider` to ensure they work without requiring an API key.
3.  **Example Update:** If you add a new `IHarness` pattern, you **must** add a usage example in the `README.md`.
4.  **Review:** Your PR will be reviewed by the OzzieAI core team for adherence to the Harness Engineering philosophy.

![Quality Control](Images/img6.png)

---

## 📜 Code of Conduct
We are building a community of "Harness Engineers." We value logic, precision, and collaborative problem-solving. Be helpful in the [forums](https://forum.ozzieai.com/) and keep the focus on systematic reliability.

Thank you for being part of the **OzzieAI** mission!