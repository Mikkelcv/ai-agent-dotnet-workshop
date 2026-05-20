# Demos

> Post-workshop walkthroughs. Two demos that pick up where Pillar 6 ends and show the next two steps on the Microsoft Agent Framework path.

Where the exercises in [`../exercises/`](../exercises/) are hands-on, individual builds that move the agent forward across the six pillars, the demos in this folder are facilitator-driven walkthroughs that happen *after* the agent is complete. The repo should be on the `end-of-pillar-6` tag before you start D1; D2 picks up from where D1 left off.

## The two demos

| File | What it does | Builds on |
| --- | --- | --- |
| [`d1-01-migrate-to-agent-framework.md`](d1-01-migrate-to-agent-framework.md) | Replaces the hand-written `ChatAgent` loop and `ConversationStore` with `Microsoft.Agents.AI.ChatClientAgent` and `AgentSession`. Same tools, same chat client, roughly half the code. | `end-of-pillar-6` |
| [`d1-02-multi-agent-handoff.md`](d1-02-multi-agent-handoff.md) | Splits the single agent into a `DataAnalyst` and a `MoneyCoach` and wires them with MAF's handoff orchestration. Two specialists share a conversation through declarative handoff rules. | D1.01 |

## Reading order

D1.01 first, then D1.02. D1.01 introduces the MAF abstractions (`AIAgent`, `AgentSession`, the `ChatClientAgent` constructor); D1.02 uses them to build a handoff workflow. The two demos together replace the closing 15-minute MAF graduation lecture from Pillar 6 with a deeper hands-on walkthrough.

## What's deliberately out of scope

- **Group chat orchestration.** MAF's group-chat primitive is interesting but harder to demo than handoff. Mentioned in D2's Additional Resources.
- **Graph workflows.** The production shape for non-trivial multi-agent systems. Out of scope; the handoff pattern in D2 is the smallest useful step in that direction.
- **Checkpointing and durable workflows.** Mentioned in D2's stretch section but not implemented.
- **Cross-agent evaluation.** A multi-agent topology adds new failure modes that single-agent evals don't cover; this is a real topic and not one for these two demos.

## When you'd reach for these

Use D1 the first time you want to take an M.E.AI agent into a multi-agent shape or a workflow that needs checkpointing, approvals, or graph routing. Use D2 the first time you've measured a single-agent ceiling and want to see what splitting responsibilities looks like in practice. Neither is required for a working agent; both are the natural next step once a single agent stops being enough.
