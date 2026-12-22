# Condition coverage and issue workflow

Use this guide when expanding condition coverage, documenting a suspected defect, or resolving an issue in `RevisionSuggestions`.

## Improve condition coverage

1. Record the baseline for the target project or test filter. Compare coverage before and after with the same build configuration, collector, filter, and source scope. Report the covered and total branch counts for that scope.
2. Exercise both outcomes of each relevant condition where reachable. For short-circuit expressions, include cases where later operands are evaluated and where they are skipped. Choose inputs immediately below, at, and above numerical cutoffs when those inputs can affect the result.
3. Derive expected results from the API contract or an independent reference, such as a closed form, an exact calculation, or a higher-precision reference. Set tolerances that reflect the output format and the numerical regime. Check sign, signed zero, NaN, infinity, and exception behavior where they distinguish outcomes.
4. Run the focused tests. Record the coverage change and any remaining reachable outcomes that lack a test. Explain an unreachable outcome when it affects how the coverage result should be read.
5. Record the measured branch coverage for each investigated function in `RevisionSuggestions/COVERAGE_REPORT.md`. Use a Markdown table in English. Include the `%` sign and use the measurement date in `YYYY-MM-DD` format. Note any remaining uncovered or unreachable outcomes that affect interpretation.

   | Function | Coverage | Note | Date |
   | --- | --- | --- | --- |
   | `<FUNCTION>` | `<percentage>` | `<note>` | `<Date>` |

## Mark a suspected defect

Reproduce the discrepancy with the smallest practical input. Put the exact marker `//TODO CHECK` beside the relevant test case in C# and describe the input, the observed result, and the expected result or contract question. Include an issue ID once assigned. Continue asserting any verified behavior in the same test.

```csharp
//TODO CHECK [0123] At x = <input>, <function> returns <observed>. <Reference> gives <expected>.
```

When the fix is deferred, leave the suspected result as a comment and add the regression assertion when fixing the issue. Keep the actual defect out of the expected values. If the intended behavior still needs confirmation, record the open question in the issue. Check for an existing issue first and add supporting evidence to its document when the finding is another reproduction of the same defect.

## Create the issue document

Create one English Markdown issue for each distinct `//TODO CHECK` finding. Assign the next four-digit, zero-padded ID after the highest ID in use, counting open files and files prefixed with `[Resolved]`. Keep the ID with the issue throughout its lifecycle.

```text
<ISSUE_ID>_<ISSUE_LEVEL>_<FIX_DIFFICULTY>_<FUNCTION>_<english-title>.md
```

Use uppercase letters `A` through `D` for the two ratings. Use the affected API or mathematical function name in English. Join related function names with hyphens and write the title in lowercase with hyphens between words. For example, `0016_B_D_CompareTo_order-nan-consistently-with-infinities.md` describes a level B issue with a difficulty D fix.

Rate the impact and the implementation difficulty independently. For impact, consider how many functions or callers rely on the affected behavior, how common the input is, and what happens when it fails.

| Rating | Issue level | Fix difficulty |
| --- | --- | --- |
| A | Foundational behavior with extensive dependencies or severe consequences for routine inputs. | Algorithm redesign or a coordinated change across several numerical regimes or components. |
| B | Material impact on ordinary inputs or on an important shared path with downstream callers. | Substantial changes to numerical methods, rounding, or scaling that require verification across a wide range. |
| C | A less common input or specialized function with a concrete incorrect result. | A contained repair that needs careful boundary handling or coordination with related paths. |
| D | A narrow edge case with limited impact on other functions or callers. | A straightforward localized change, such as a guard, an ordering change, or an exact comparison. |

Use these sections and link to the test and relevant implementation using relative repository paths. Add source references where they establish the expected result.

```markdown
# <English title>

## Issue details

<Reproduction, observed and expected results, evidence, and source links.>

## Issue level <A–D>

<Rationale based on dependencies, affected inputs, and consequences.>

## Fix difficulty <A–D>

<Rationale based on implementation scope and verification needs.>

## Proposed fix

<Implementation approach and regression cases.>

## Resolution status

Open. <Current findings or remaining work.>
```

## Resolve the issue

Preserve overall execution speed when fixing edge cases. If an edge case produces an unexpected result, handle it with a targeted conditional branch or return `NaN` or infinity as appropriate for the input.

1. Confirm the expected result and reproduce the reported case. Add a regression assertion that reproduces the failure on the prior implementation when practical. Include neighboring inputs and dependent entry points where the fix changes their behavior.
2. Implement the fix. Run the focused regression tests and the full solution test suite. Rebuild referenced libraries before running tests against their updated binaries.
3. After verification passes, remove the corresponding `//TODO CHECK` marker and retain the regression assertions. Update `Resolution status` to `Resolved.` followed by the implemented fix and the verification performed. Refresh the test and implementation links.
4. Prepend the literal `[Resolved]` to the existing filename, with no intervening space. For example, `[Resolved]0016_B_D_CompareTo_order-nan-consistently-with-infinities.md`. If a fix is partial or verification is pending, keep the issue open and record the remaining work.

## Test commands

Run commands from the repository root. The test projects reference compiled DLLs, so build the libraries first. Use the same configuration for baseline and follow-up runs.

```powershell
dotnet build DoubleDouble/DoubleDouble.csproj -c Debug
dotnet build DoubleDoubleTest/DoubleDoubleTest.csproj -c Debug
dotnet test DoubleDoubleTest/DoubleDoubleTest.csproj -c Debug --no-build --collect "XPlat Code Coverage" --results-directory TestResults/coverage-before
# Rebuild after the changes and repeat with TestResults/coverage-after.

dotnet build DoubleDoubleHexcode/DoubleDoubleHexcode.csproj -c Debug
dotnet build DoubleDoubleHexcodeTest/DoubleDoubleHexcodeTest.csproj -c Debug
dotnet test DoubleDouble.sln -c Debug --no-build
```
