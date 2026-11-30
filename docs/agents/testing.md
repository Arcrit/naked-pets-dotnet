# Testing

How tests are written in this repo.

## Arrange, Act, Assert

Separate the three blocks of every test with a comment on its own line:

- `// Arrange`: set up what the test needs.
- `// Act`: the one call under test.
- `// Assert`: check the outcome.

Leave a block's comment out only when the block is empty.

## Red, green, commit, refactor

Work one test at a time, in small commits:

1. Write one failing test. Run it and see it fail.
2. Write only enough code to make it pass.
3. Run the tests with the coverage check, then the mutation tests, and report the mutation score. If the score is below 100%, do not commit: show the surviving mutants and agree with the user how to deal with them, then run them again.
4. At 100%, propose the commit message, wait for the user's approval, and commit.
5. Review the code you just wrote and tell the user what you would refactor and what you would leave, with reasons.
6. Wait for the user's review. Take the approved refactorings one at a time: do one, then repeat steps 3 and 4 for it before starting the next.
7. Check the ticket's acceptance criteria against what is now committed. Tell the user which ones are met, and tick them on the ticket once the user agrees.
8. Stop and hand back to the user. Say which test you would write next and why, and wait. Start it only when the user says so; there may be other work to do first.

Never write two tests in one step. Never start a test the user has not asked for.
