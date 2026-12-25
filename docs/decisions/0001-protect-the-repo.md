# 0001: Protect the repo before writing code

Anyone can see this repo, so its protections come before its code.

| Protection | Why |
|---|---|
| Changes reach `main` only by pull request | Nothing lands without a chance to review it |
| **Build and test** and **Secret scan** must pass | Broken code and leaked keys stay out of `main` |
| No force pushes, and `main` can't be deleted | Nobody can wipe the history |
| Secret scan on the laptop, in GitHub Actions and by GitHub itself | A key is easiest to deal with before it is public |
| Package alerts | GitHub sends a warning when a library has a known security fault |
| GitHub Actions pinned to a full commit | A version tag can be moved to different code; a commit can't |

## Good to know

- The test check also fails when it finds no tests, so deleting them all can't turn it green.
- Merging is always done by hand. GitHub isn't set to require an approval, because it doesn't let the person who opens a pull request approve it.
