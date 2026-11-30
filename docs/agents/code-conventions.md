# Code conventions

How production code is shaped in this repo.

## Use cases

Each use case is one class in the application layer:

- Its name ends in `UseCase`, for example `AddOfferingUseCase`.
- It receives the ports it needs through its constructor.
- It has a single public method, `Execute`, which takes the input as plain arguments and returns the outcome.

Do not split a use case into a command object and a handler.

## No hidden meanings

Do not use `null`, an empty value, or a magic value to carry a domain meaning. Give the meaning a name of its own.

For example, a subscription that never ends is not a subscription whose end date is `null`: its term is either "open-ended" or "ends on" a date, and both are named in the code.

How the meaning is named depends on the case; the rule is only that it has a name.
