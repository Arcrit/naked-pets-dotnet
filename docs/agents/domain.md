# Domain Docs

How the engineering skills should consume this repo's domain documentation.

## Before exploring, read these

- `GLOSSARY.md` at the repo root, or `GLOSSARY-MAP.md` if present (then read the relevant context glossary).
- Relevant ADRs in `docs/adr/`; in a multi-context repo, also check `src/<context>/docs/adr/`.

If these files don't exist, proceed silently. Don't suggest creating them upfront; `/domain-modeling` creates them when terms or decisions are resolved.

## File structure

This is a single-context repo: root `GLOSSARY.md` and `docs/adr/`.

## Use the glossary's vocabulary

Use glossary terms in issue titles, refactor proposals, hypotheses, and test names. If the concept you need isn't in the glossary yet, see **Propose new concepts to the business** below.

## Propose new concepts to the business

When the code needs a name for a business concept that is not in `GLOSSARY.md`, do not name it silently. Stop and put the concept to the user, who speaks for the business: say what you found, propose a term with its definition, and ask whether the business accepts it.

- If the term is accepted, add it to the glossary and use it in the code.
- If the business has another word for it, use that word.
- If the business rejects it without another word, something is misunderstood. Clear that up before writing more code.

A business concept that exists only in the code is hidden from the business.

## Flag ADR conflicts

If a proposal contradicts an existing ADR, surface the conflict explicitly rather than silently overriding it.
