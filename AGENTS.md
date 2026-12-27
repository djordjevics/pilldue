# Pilldue agent workflow

SDLC entry point for agents. Tracked work is a GitHub issue on Project **PillDue** (`#3`, owner `djordjevics`). Commands live in `.cursor/skills/github-ticket-flow/SKILL.md`. Policy lives in `.cursor/rules/`.

Do not use Jira, Jira transitions, Slack posts, or a `feature/` branch prefix.

## Columns

Project Status is: **Backlog → Ready → In Progress → In Review → Done**.

**In Review** is already on the board. Do not recreate that option.

| When | Status |
|---|---|
| New work that is not Ready | Backlog |
| Title, acceptance criteria, and one-PR size are set | Ready |
| Implementation starts | In Progress |
| `@create-pr` has opened the pull request | In Review |
| Issue closed, or the finishing pull request merged | Done (project workflow) |

Do not mark Done when opening a pull request. `Closes #N` only when every acceptance criterion is met; otherwise `Refs #N`.

Look up field and option ids with `gh project field-list`. Do not invent ids.

## Start work

1. Require a GitHub issue id (`12` or `#12`).
2. If the id is missing and the user said to start implementation, **create the issue first** on the PillDue board, then continue with that number. Do not edit files before the issue exists.
3. If the id is missing and the user did not ask to start implementation, ask for the issue number. Do not edit.
4. Read the issue with `gh issue view`.
5. Move Status to **In Progress**.
6. Isolate the work (below), then implement.

User said `no ticket` or that this is a local experiment: skip the ticket gate.

## Isolation

One issue → one branch → one pull request. Branch names are `<id>-<slug>` (`8-refill-dates`). No `feature/` prefix. PRs target `main`. Do not push commits to `main`.

**Local agents:** one sibling git worktree `PillDue-<id>`. Start on branch `<id>`, rename to `<id>-<slug>` before push. Follow `.cursor/rules/ticket-worktree.mdc`.

**Cloud agents:** work on the cloud VM and its own branch. Still require an issue id, still move the board, still open a PR. Do **not** use the local `PillDue-<id>` worktree path.

## Open the pull request

When implementation is done, run `@create-pr` with the issue id (`.cursor/rules/create-pr.mdc`):

1. Keep the Bugbot gate.
2. Open the PR to `main`.
3. Move the issue to **In Review**.
4. Leave the issue open. Closing it or merging the finishing PR moves the card to Done.

## Review

`@review-pr` plus a PR number follows `.cursor/skills/review-pr/SKILL.md`. Stay read-only until the user chooses findings to post.

## Rules and skills

| Step | Where |
|---|---|
| Product and layout | `.cursor/rules/project-context.mdc` |
| Issues and board | `.cursor/rules/issue-tracking.mdc` |
| `gh` commands | `.cursor/skills/github-ticket-flow/SKILL.md` |
| Worktree | `.cursor/rules/ticket-worktree.mdc` |
| Open PR | `.cursor/rules/create-pr.mdc` |
| Review PR | `.cursor/rules/review-pr.mdc` |
| Rule index | `.cursor/rules/implementation-rules-index.mdc` |
