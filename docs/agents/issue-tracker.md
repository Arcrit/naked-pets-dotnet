# Issue tracker: GitHub

Issues and specs for this repo live as GitHub issues. Use the `gh` CLI for all operations.

## Conventions

- **Create an issue**: `gh issue create --title "..." --body "..."`. For multiline bodies, use a temporary body file with `--body-file`.
- **Read an issue**: `gh issue view <number> --json number,title,body,labels,comments`.
- **List issues**: `gh issue list --state open --json number,title,body,labels,comments --jq '[.[] | {number, title, body, labels: [.labels[].name], comments: [.comments[].body]}]'`, with appropriate `--label` and `--state` filters.
- **Make an issue a sub-issue of a parent**: `gh issue create --parent <parent> ...`, or `gh issue edit <parent> --add-sub-issue <child>`. If sub-issues aren't available, put `Part of #<parent>` at the top of the child body.
- **Blocking**: use GitHub's native issue dependencies: `gh issue create --blocked-by <n>,<n> ...` or `gh issue edit <child> --add-blocked-by <blocker>`. If unavailable, put `Blocked by: #<n>, #<n>` at the top of the child body. A ticket is unblocked when every blocker is closed.
- **Count open blockers**: `gh api repos/<owner>/<repo>/issues/<n> --jq .issue_dependencies_summary.blocked_by`; zero means startable. If using `gh issue view <n> --json blockedBy`, count only blockers whose state is `OPEN`.
- **Comment**: `gh issue comment <number> --body "..."`.
- **Apply/remove labels**: `gh issue edit <number> --add-label "..."` / `--remove-label "..."`.
- **Close**: comment with the explanation, then run `gh issue close <number>`.

Infer the repo from `git remote -v`; `gh` does this automatically from this clone. Before the first issue creation in a session, verify the target with `gh repo view --json nameWithOwner`. File issues only in the user's own repo, not `mattpocock/skills`.

## Ticket status lifecycle

- **Start work**: before making implementation changes for a ticket, set its status to `In progress`. Keep it there across individual TDD slices; completing one slice does not complete the ticket.
- **Finish work**: after all acceptance criteria and required checks pass, set the status to `Done`, comment with the resolution, close the issue, and verify its status is `Done`.
- Update only the ticket being worked. A readiness label such as `ready-for-agent` does not mean work has started.
- `gh issue edit` does not set issue status. Use GraphQL: get the issue ID with `gh issue view <number> --json id --jq .id`, then look up the status ID:

  ```powershell
  gh api graphql -f query='query { repository(owner:"<owner>", name:"<repo>") { planningStatuses(first:20) { nodes { id name } } } }' --jq '.data.repository.planningStatuses.nodes[] | select(.name == "In progress" or .name == "Done") | "\(.name)\t\(.id)"'
  ```

  Call `setIssueStatus` with the issue ID and the ID matching the target status:

  ```powershell
  gh api graphql -f query='mutation { setIssueStatus(input:{issueId:"<ISSUE_ID>", statusId:"<STATUS_ID>"}) { issue { number status { name } } } }'
  ```

  Use the returned status name to verify the update. If GitHub access or the update fails, report that instead of treating the transition as complete.

## Pull requests as a triage surface

**PRs as a request surface: no.** Keep this off unless the repo later decides to triage external PRs like feature requests.

## When a skill says "publish to the issue tracker"

Create a GitHub issue. When it says "fetch the relevant ticket," read it with `gh issue view`.

## Wayfinding operations

Used by `/wayfinder`: keep the map in one issue labelled `wayfinder:map`; link child tickets as sub-issues where supported, otherwise use a task list and `Part of #<map>`. Use native issue dependencies for blockers. Claim a ticket with `gh issue edit <n> --add-assignee @me`; resolve it by commenting, closing, and adding a context pointer to the map's Decisions-so-far.
