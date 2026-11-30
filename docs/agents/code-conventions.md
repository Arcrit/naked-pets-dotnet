# Code conventions

How production code is shaped in this repo.

## Use cases

Each use case is one class in the application layer:

- Its name ends in `UseCase`.
- It receives the ports it needs through its constructor.
- It has a single public method, `Execute`, which takes one command and returns the outcome.

The command is a class of its own, named after the use case and ending in `Command`. It carries the input of the use case and has no behaviour.

There is no separate handler class: the use case class handles its own command.

## No hidden meanings

Do not use `null`, an empty value, or a magic value to carry a domain meaning. Give the meaning a name of its own.

For example, a subscription that never ends is not a subscription whose end date is `null`: its term is either "open-ended" or "ends on" a date, and both are named in the code.

How the meaning is named depends on the case; the rule is only that it has a name.

## Glossary terms in code

A type that is a term in `GLOSSARY.md` carries that term's definition as its summary comment, word for word, without the bold markers. When a definition changes in the glossary, change the summary with it.
