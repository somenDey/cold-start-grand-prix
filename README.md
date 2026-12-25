# Cold Start Grand Prix

The same small program, written in several languages, races on AWS Lambda.

## Working on it

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0), [Gitleaks](https://github.com/gitleaks/gitleaks) and [pre-commit](https://pre-commit.com).

Once per clone, turn on the checks that run before every commit:

```powershell
pre-commit install
```

Build and test:

```powershell
dotnet build
dotnet test
```

Every change reaches `main` through a pull request with passing checks. [This note](docs/decisions/0001-protect-the-repo.md) explains why.
