# World.GOV.Analyzers

An optional C# analyzer for fictional World.GOV administrative reviews. It reports an informational diagnostic in deliberately marked code. Its administrative interpretation is satire and carries no code-quality or security assessment.

| Rule | Category | Default |
|---|---|---|
| [GOV9001](#gov9001) | `World.GOV.Satire` | Info |

## GOV9001

**Code pattern** · An explicitly marked C# method returning `bool` directly returns the literal `true`. The diagnostic points to that token. Block and expression bodies both count, including parenthesized literals. Returns owned by local functions and lambdas, generated code, constants, call results and computed expressions are outside the rule's scope.

**Fictional interpretation** · Method appears to resolve a problem without administrative review.

Define this marker once in the project where you want to use it. Apply it only to fictional review methods.

```csharp
namespace World.GOV.Satire
{
    [System.AttributeUsage(System.AttributeTargets.Method, Inherited = false)]
    internal sealed class AdministrativeReviewAttribute : System.Attribute { }
}
```

```csharp
[World.GOV.Satire.AdministrativeReview]
internal static bool ResolveApplication() => true;
```

The compiler resolves the marker by symbol identity in the consumer assembly. The marker has no runtime behavior. The analyzer provides no code fix and performs no edits, network requests or telemetry.

## Pack locally

From the repository root with the .NET SDK selected by `global.json`, restore the source project and pack into the ignored local feed. For offline source builds, populate the NuGet dependency cache in advance.

```powershell
dotnet restore src/World.GOV.Analyzers
dotnet pack src/World.GOV.Analyzers -c Release --no-restore -o .artifacts/analyzer-feed
```

The package contains the C# analyzer DLL, MIT license, this README and the sample under `samples/World.GOV.Analyzers.Sample/`. It requires no NuGet dependencies for consumers.

## Install from a local feed

Add the following to a C# project that should run the rule. Restore it using the absolute path to the folder containing the package. Projects with other dependencies also need access to those packages through their usual sources or a populated cache.

```xml
<ItemGroup>
  <PackageReference Include="World.GOV.Analyzers" Version="0.1.0" PrivateAssets="all" IncludeAssets="analyzers" />
</ItemGroup>
```

To try the sample from a repository checkout, run the following commands. The first uses only the local feed. The second emits an informational result in the compiler's SARIF log even when the console shows zero warnings.

```powershell
dotnet restore samples/World.GOV.Analyzers.Sample --source .artifacts/analyzer-feed
dotnet build samples/World.GOV.Analyzers.Sample --no-restore '-p:ErrorLog=analyzer.sarif%2cversion=2.1'
```

The sample targets .NET 10. The analyzer assembly targets `netstandard2.0` and uses Roslyn 4.11 APIs. See the [implementation report](https://github.com/Razorsixfive/World.GOV/blob/main/docs/specifications/revision-4.10-implementation.md) for verified compiler hosts.

## Configure or suppress

Use the standard C# analyzer severity settings. For example, show it as a build warning in selected files.

```ini
[*.cs]
dotnet_diagnostic.GOV9001.severity = warning
```

Use `none` to disable it for matching files. Suppress individual cases with the normal C# pragma.

```csharp
#pragma warning disable GOV9001
[World.GOV.Satire.AdministrativeReview]
internal static bool ResolveExemptApplication() => true;
#pragma warning restore GOV9001
```

World.GOV historical diagnostics and government simulation findings are authored or generated fictional records. This package provides only the optional compiler diagnostic.
