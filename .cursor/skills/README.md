# Project skills

Project-scoped Cursor skills live in this directory. Each skill is a folder with a `SKILL.md` file:

```
.cursor/skills/
  example-skill/
    SKILL.md
```

SDLC entry point for agents: [AGENTS.md](../../AGENTS.md).

## github-ticket-flow

`gh` commands for issues, sub-issues, and PillDue project Status (Backlog, Ready, In Progress, In Review, Done). Look up field ids with `gh project field-list`. The working rules are in `.cursor/rules/issue-tracking.mdc`. See [github-ticket-flow/SKILL.md](github-ticket-flow/SKILL.md).

## review-pr

Standards review of a pull request. The user invokes it with `@review-pr` and a PR number. The review stays read-only until the user chooses findings to post. See [review-pr/SKILL.md](review-pr/SKILL.md).
