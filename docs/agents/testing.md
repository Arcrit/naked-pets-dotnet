# Testing

How tests are written in this repo.

## Arrange, Act, Assert

Separate the three blocks of every test with a comment on its own line:

- `// Arrange`: set up what the test needs.
- `// Act`: the one call under test.
- `// Assert`: check the outcome.

Leave a block's comment out only when the block is empty.

## Red, green, review, commit

Work one test at a time, and end every cycle with a small commit:

1. Write one failing test. Run it and see it fail.
2. Write only enough code to make it pass.
3. Stop. Review the code you just wrote and tell the user what you would refactor and what you would leave, with reasons.
4. Wait for the user's review. Do the refactorings the user approves, keeping the tests green.
5. Run the tests with the coverage check, then the mutation tests, and report the mutation score.
6. If the score is below 100%, do not commit. Show the surviving mutants and agree with the user how to deal with them, then return to step 5.
7. At 100%, propose the commit message and wait for the user's approval.
8. Commit with the approved message.
9. Check the ticket's acceptance criteria against what is now committed. Tell the user which ones are met, and tick them on the ticket once the user agrees.
10. Only then write the next test.

Never write two tests in one step. Never start the next test before the cycle is committed and the ticket is updated.
