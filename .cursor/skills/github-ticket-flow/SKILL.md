---
name: github-ticket-flow
description: Create and update GitHub issues, sub-issues, dependencies, and Project status. Use when the user asks to track work, file a bug or feature, break down a task, plan a release, update a project board, or open a pull request that should reference an issue.
---

# GitHub ticket flow

Policy is `.cursor/rules/issue-tracking.mdc` (issues, one project, status). SDLC entry point is `AGENTS.md`. This skill is the `gh` procedure. Requires GitHub CLI 2.94.0 or later (`gh --version`). Pass `--repo OWNER/REPO` when the current directory is not the target repository. Always pass `--title` and `--body` (or `--body-file`) so `gh` does not open an interactive prompt.

Pilldue uses GitHub Issues and Project **PillDue**. Do not use Jira transitions, Jira MCP, or a `feature/` branch prefix.

## Model

- An issue is one outcome that can ship in one pull request.
- A parent issue is a larger outcome. Sub-issues are its slices. Progress is the sub-issue count.
- `blocked by` means another issue must finish first. Use it for order, not for slices of the same outcome.
- Status lives only in the project Status field: Backlog, Ready, In Progress, In Review, Done.
- Labels name an area (`business`, `data`, `ui`, `docs`). Milestone names a release (`v0.4`). An iteration is a one-week time box.
- Priority, when the project has that field, is Now, Next, or Later.

## PillDue project

| Item | Value |
|---|---|
| Owner | `djordjevics` |
| Number | `3` |
| Title | `PillDue` |
| Repo | `djordjevics/pilldue` |

**In Review** is already a Status option. Do not recreate it.

Look up ids with `gh project field-list` rather than inventing them. Snapshot ids below are valid only when `field-list` still returns them:

| Item | Snapshot id |
|---|---|
| Project | `PVT_kwHOAPtwVc4BeVXe` |
| Status field | `PVTSSF_lAHOAPtwVc4BeVXezhYwZRY` |
| Backlog | `f75ad846` |
| Ready | `6f5d2d1a` |
| In Progress | `47fc9ee4` |
| In Review | `7c00cfc7` |
| Done | `98236657` |

## When to open an issue

Open an issue when the user wants the work tracked, or the change is more than a trivial fix.

When the user says to start implementation and no issue id is given, create a GitHub issue on the PillDue board **before editing files**, then continue with that number.

Leave a rough idea as a draft item on the project. Turn it into an issue only when it can meet Ready.

If the work will take more than one pull request, create a parent and sub-issues before implementation. Each sub-issue must itself fit in one pull request.

## Definition of Ready

An issue is Ready only when all of these are true:

- The title states the outcome.
- The body has acceptance criteria a reviewer can check.
- The work fits in one pull request, or it is a parent whose sub-issues each fit in one pull request.

Otherwise leave it in Backlog.

Titles:

- Use: `Export the report as CSV`
- Avoid: `Add export` or `CSV work`

## Issue body

```markdown
## Outcome
What is true for the user when this is done.

## Acceptance criteria
- [ ] Observable result
- [ ] Edge case or failure behavior

## Notes
Constraints, links, or out of scope.
```

Omit Notes when there is nothing to say.

Set `--type` only when the repository belongs to an organization that has issue types. Use `Bug` for broken behavior, `Feature` for a new outcome, and `Task` for other tracked work. If `gh` reports that the type does not exist, create the issue again without `--type`.

## Commands

Create an issue:

```bash
gh issue create --repo djordjevics/pilldue --title "Export the report as CSV" --type Feature --body-file issue-body.md
```

Write `issue-body.md` first, then delete that temp file after the issue exists. On success, `gh` prints the issue URL. Use that number for later commands.

Add it to PillDue by title:

```bash
gh issue create --repo djordjevics/pilldue --title "Export the report as CSV" --body-file issue-body.md --project "PillDue"
```

If `--project` is unavailable, add the issue after create:

```bash
gh project item-add 3 --owner djordjevics --url https://github.com/djordjevics/pilldue/issues/<id>
```

Create a slice under a parent:

```bash
gh issue create --repo djordjevics/pilldue --title "Stream rows instead of buffering the file" --type Task --parent 12 --body-file issue-body.md
```

Attach existing issues:

```bash
gh issue edit 12 --repo djordjevics/pilldue --add-sub-issue 34,35
gh issue edit 34 --repo djordjevics/pilldue --parent 12
```

Read the issue before editing files:

```bash
gh issue view <id> --repo djordjevics/pilldue --json number,title,body,state
```

Read structure before editing it:

```bash
gh issue view 12 --repo djordjevics/pilldue --json number,title,state,type,parent,subIssues,blockedBy,blocking
```

## Dependencies

Add `blocked by` when this issue cannot start until another issue is done:

```bash
gh issue edit 34 --repo djordjevics/pilldue --add-blocked-by 18
```

Remove a relationship that is no longer true:

```bash
gh issue edit 34 --repo djordjevics/pilldue --remove-blocked-by 18
```

A parent/sub-issue link and a blocked-by link answer different questions. Use both on the same pair only when the slice also cannot start yet.

## Status

Agents move Status like this:

- New issue that is not Ready: Backlog
- Acceptance criteria written and sized to one pull request: Ready
- The user asks to start it, or implementation starts: In Progress
- `@create-pr` has opened the pull request: In Review
- Issue closed, or the finishing pull request merged: Done (project workflow)

Keep one or two issues In Progress. If an In Progress issue no longer fits in one pull request, stop and split it into sub-issues before writing more code.

Do not set Done in the same step as opening a pull request. A merged pull request that fully finishes the issue closes it, and the project workflow sets Done. Closing the issue also moves the card to Done.

Look up ids with `gh project field-list` and `gh project item-list`. Do not invent field ids. If those commands fail for lack of the `project` scope, run `gh auth refresh -s project` and retry once.

Look up Status options:

```bash
gh project field-list 3 --owner djordjevics --format json
```

Confirm the In Review option id from that output. Use `7c00cfc7` only if the list still shows that id for In Review.

Find the project item for an issue:

```bash
gh project item-list 3 --owner djordjevics --format json --limit 200
```

Move Status by option name (preferred):

```bash
gh project item-edit 3 --owner djordjevics --url https://github.com/djordjevics/pilldue/issues/<id> --field "Status" --value "In Progress"
```

```bash
gh project item-edit 3 --owner djordjevics --url https://github.com/djordjevics/pilldue/issues/<id> --field "Status" --value "In Review"
```

Move Status by looked-up ids when the name form is unavailable:

```bash
gh project item-edit --id <ITEM_ID> --project-id <PROJECT_ID> --field-id <STATUS_FIELD_ID> --single-select-option-id <OPTION_ID>
```

Use the project id, Status field id, and option id from `field-list` / `item-list`. Snapshot values, only if still valid: project `PVT_kwHOAPtwVc4BeVXe`, Status field `PVTSSF_lAHOAPtwVc4BeVXezhYwZRY`, In Progress `47fc9ee4`, In Review `7c00cfc7`.

Change a project Status field when implementation starts, when `@create-pr` opens the pull request, when the user asks, or when you created the issue and the board would otherwise show the wrong column.

## Pull requests

In the pull request body:

- Use `Closes #34` when the change meets every acceptance criterion on that issue.
- Use `Refs #34` when the change is only part of the issue, and leave the issue open.

One issue should close from one pull request. A parent issue closes after its sub-issues are done, not from a pull request that lands only one slice.

After the PR exists, move Status to In Review. Do not mark Done on PR open.

## Project setup

Do this only when the user asks to set up tracking, and the repo does not already have a project.

- Create one project for the repo. If a project already tracks it, use that one.
- Status options, in order: Backlog, Ready, In Progress, In Review, Done.
- Turn on these built-in workflows only:
  - Auto-add items matching `is:issue` from this repository
  - Item added to project → Status Backlog
  - Item closed → Status Done
  - Pull request merged → Status Done
  - Archive Done items after they are no longer current
- Leave Backlog → Ready, Ready → In Progress, and In Progress → In Review as manual moves. `@create-pr` sets In Review.
- Add a Priority field (Now, Next, Later) and a one-week iteration field only if the user wants scheduling.

Confirm the setup with a disposable issue: it appears as Backlog, and closing it moves it to Done. Then close or delete that issue.

If PillDue already exists, do not recreate Status options. In Review is already on that board.

## Cloud agents

A cloud agent works on its own VM and branch. It still needs an issue id, still moves the board with the commands above, and still opens a PR to `main`. It does not use the local `PillDue-<id>` worktree path.

## Report back

After you create or change tickets, reply with:

- Issue number, title, URL, and type
- Parent number for any sub-issue
- Blocked-by links
- Status you set, or that the board workflow will set it
- The pull request line you used (`Closes #N` or `Refs #N`) when you opened a pull request

## Boundaries

- Keep status out of labels, title prefixes, and milestone names.
- Create a milestone only for a release the user named.
- Skip story points and a second priority label.
- Skip a second project card for the pull request when the issue is already on the board.
- Leave unmet acceptance criteria open. Do not use a closing keyword for a partial fix.
- Do not use Jira transitions or Jira MCP for this repo.
