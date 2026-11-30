# Commits

How commits are made in this repo.

## One change per commit

A commit holds one logical change. If the subject line needs "and" to describe it, split it into separate commits.

## The message

1. Separate the subject from the body with a blank line.
2. Limit the subject line to 50 characters.
3. Capitalize the subject line.
4. Do not end the subject line with a period.
5. Use the imperative mood in the subject line.
6. Wrap the body at 72 characters.
7. Use the body to explain what changed and why, not how. Write it for a reader who was not in the conversation.

A body is optional when the subject says everything.

## Link to the ticket

When the commit relates to a ticket, end the message with a line `Refs #<number>`, placed before any `Co-authored-by` line. Leave it out when no ticket relates to the commit.

## Approval

Never commit without the user's approval of the exact message. Show the message together with the list of files it covers, and wait.
