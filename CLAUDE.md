# Snack Shack Robbery

## Git: finished work goes to main
- When a feature or fix is finished, commit it and push it to `main` straight away, without asking again. If it was made on a branch, merge that branch into `main` and push.
- Finished means: Unity compiles with no errors, and the change was tried in Play mode (or the final message says plainly what could not be tested).
- Never push half-done or broken work. Keep it local until it works.
- Pull first (`git pull --no-rebase`), because the build robot also commits version bumps to `main`. Never force-push.
- One commit per feature where practical, with a message that says what changed.
- Look through `git status` before committing. No passwords, tokens or keys, and no temporary files.
