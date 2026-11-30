# Domain Docs

How the engineering skills should consume this repo's domain documentation.

## Before exploring, read these

- `GLOSSARY.md` at the repo root, or `GLOSSARY-MAP.md` if present (then read the relevant context glossary).
- Relevant ADRs in `docs/adr/`; in a multi-context repo, also check `src/<context>/docs/adr/`.

If these files don't exist, proceed silently. Don't suggest creating them upfront; `/domain-modeling` creates them when terms or decisions are resolved.

## File structure

This is a single-context repo: root `GLOSSARY.md` and `docs/adr/`.

## Use the glossary's vocabulary

Use glossary terms in issue titles, refactor proposals, hypotheses, and test names. If a needed concept isn't defined, note the gap for `/domain-modeling` rather than inventing terminology.

## Flag ADR conflicts

If a proposal contradicts an existing ADR, surface the conflict explicitly rather than silently overriding it.
