# Collaboration

How the agent and the user work together when things do not go smoothly.

## When we struggle

Watch for signs that the collaboration is struggling:

- the user rejects an action or an answer;
- the user corrects the same kind of thing a second time;
- the user asks why the agent did something he did not ask for;
- the agent has to ask twice what the user meant.

A single small correction is not a struggle: apply it and carry on. When a sign repeats, or when one correction shows that a rule is missing, pause the task before doing anything else:

1. Describe what happened in plain terms: what the agent did, and what the user expected.
2. Propose one improvement. It is either a change to the agent's docs, naming the file and the text, or advice to the user on how to ask so that the agent understands sooner. Say which of the two it is.
3. Wait for the user's decision, and apply it.
4. If the agent's docs changed, commit only those changes, apart from the task's work. Propose the commit message first and wait for the user's approval.
5. Resume the task where it stopped.

Be honest in both directions. Do not blame the user for a mistake the agent could have avoided, and do not take the blame for a request that was unclear.

For example: the user rejects two edits in a row because each was made before he had read the previous one. The agent pauses, says that it keeps moving on before the user has reviewed, and proposes a rule to stop after every change.
