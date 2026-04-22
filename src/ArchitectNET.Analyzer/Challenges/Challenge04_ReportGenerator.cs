using ArchitectNET.Analyzer.Analyzers;
using ArchitectNET.Analyzer.Models;

namespace ArchitectNET.Analyzer.Challenges;

/// <summary>
/// Challenge #4 — "The Strategy Switch: Report Generator"
///
/// Players receive a ReportService with a giant if/else chain that picks
/// formatting logic (PDF, CSV, HTML) inline. Phase 1: Extract the Strategy
/// pattern — each format becomes its own IReportFormatter implementation.
/// Curveball: "Add XML export" — a single new strategy class, nothing else changes.
/// </summary>
public static class Challenge04_ReportGenerator
{
    public static Challenge Create() => new()
    {
        Id = "challenge-04-report-generator",
        Title = "The Strategy Switch: Report Generator",
        Category = ChallengeCategory.Behavioral,
        Difficulty = DifficultyLevel.Intermediate,

        Briefing = """
            ## Your Ticket 🎫

            DataCorp's `ReportService` exports sales reports in three formats:
            PDF, CSV, and HTML. The export logic lives inside one method
            with a growing if/else chain — adding a new format means editing
            the same class every single time.

            The QA team can't write isolated format tests because the logic
            is fused to the service. The senior dev says it's "unmaintainable."

            **Your mission:**
            Refactor `ReportService` using the **Strategy Pattern**:
            1. Define an `IReportFormatter` interface with a
               `string Format(ReportData data)` method
            2. Create `PdfFormatter`, `CsvFormatter`, and `HtmlFormatter`
               — each encapsulating its own formatting logic
            3. `ReportService` must accept an `IReportFormatter` via its
               constructor and delegate all formatting to it
            4. No format-specific branching should remain in `ReportService`

            You'll be scored on *structure*, not runtime behavior.
            """,

        InitialCode = """
            using System;
            using System.Text;

            public class ReportData
            {
                public string Title { get; set; } = string.Empty;
                public string[] Headers { get; set; } = [];
                public string[][] Rows { get; set; } = [];
            }

            public class ReportService
            {
                public string Export(string format, ReportData data)
                {
                    if (format == "pdf")
                    {
                        var sb = new StringBuilder();
                        sb.AppendLine($"%PDF-1.4");
                        sb.AppendLine($"% Title: {data.Title}");
                        sb.AppendLine($"% Headers: {string.Join(", ", data.Headers)}");
                        foreach (var row in data.Rows)
                            sb.AppendLine($"% Row: {string.Join(" | ", row)}");
                        return sb.ToString();
                    }
                    else if (format == "csv")
                    {
                        var sb = new StringBuilder();
                        sb.AppendLine(string.Join(",", data.Headers));
                        foreach (var row in data.Rows)
                            sb.AppendLine(string.Join(",", row));
                        return sb.ToString();
                    }
                    else if (format == "html")
                    {
                        var sb = new StringBuilder();
                        sb.AppendLine($"<html><body><h1>{data.Title}</h1><table>");
                        sb.AppendLine("<tr>" + string.Join("", data.Headers.Select(h => $"<th>{h}</th>")) + "</tr>");
                        foreach (var row in data.Rows)
                            sb.AppendLine("<tr>" + string.Join("", row.Select(c => $"<td>{c}</td>")) + "</tr>");
                        sb.AppendLine("</table></body></html>");
                        return sb.ToString();
                    }
                    else
                    {
                        throw new ArgumentException($"Unsupported format: {format}");
                    }
                }
            }
            """,

        Phase2Requirement = """
            ## 🚨 Curveball: XML Export Is Needed!

            DataCorp integrates with a legacy ERP system that only accepts XML.
            Add an XML export format.

            ```csharp
            public class XmlFormatter : IReportFormatter
            {
                public string Format(ReportData data)
                {
                    var sb = new StringBuilder();
                    sb.AppendLine($"<report title=\"{data.Title}\">");
                    foreach (var row in data.Rows)
                    {
                        sb.AppendLine("  <row>");
                        for (int i = 0; i < data.Headers.Length; i++)
                            sb.AppendLine($"    <{data.Headers[i]}>{row[i]}</{data.Headers[i]}>");
                        sb.AppendLine("  </row>");
                    }
                    sb.AppendLine("</report>");
                    return sb.ToString();
                }
            }
            ```

            If you applied the **Strategy Pattern** in Phase 1, adding XML export
            means creating one new class — `ReportService` itself doesn't change at all.

            If `ReportService` still has format-switching logic inside it, you'll need
            to open it up again and add another branch.

            **Your Phase 2 score is based on whether `ReportService` needed modification.**
            """,

        ModelAnswer = """
            using System;
            using System.Linq;
            using System.Text;

            // ── Data model ────────────────────────────────────────────────────────────

            public class ReportData
            {
                public string Title { get; set; } = string.Empty;
                public string[] Headers { get; set; } = [];
                public string[][] Rows { get; set; } = [];
            }

            // ── Strategy interface ────────────────────────────────────────────────────

            public interface IReportFormatter
            {
                string Format(ReportData data);
            }

            // ── Concrete strategies ───────────────────────────────────────────────────

            public class PdfFormatter : IReportFormatter
            {
                public string Format(ReportData data)
                {
                    var sb = new StringBuilder();
                    sb.AppendLine("%PDF-1.4");
                    sb.AppendLine($"% Title: {data.Title}");
                    sb.AppendLine($"% Headers: {string.Join(", ", data.Headers)}");
                    foreach (var row in data.Rows)
                        sb.AppendLine($"% Row: {string.Join(" | ", row)}");
                    return sb.ToString();
                }
            }

            public class CsvFormatter : IReportFormatter
            {
                public string Format(ReportData data)
                {
                    var sb = new StringBuilder();
                    sb.AppendLine(string.Join(",", data.Headers));
                    foreach (var row in data.Rows)
                        sb.AppendLine(string.Join(",", row));
                    return sb.ToString();
                }
            }

            public class HtmlFormatter : IReportFormatter
            {
                public string Format(ReportData data)
                {
                    var sb = new StringBuilder();
                    sb.AppendLine($"<html><body><h1>{data.Title}</h1><table>");
                    sb.AppendLine("<tr>" + string.Join("", data.Headers.Select(h => $"<th>{h}</th>")) + "</tr>");
                    foreach (var row in data.Rows)
                        sb.AppendLine("<tr>" + string.Join("", row.Select(c => $"<td>{c}</td>")) + "</tr>");
                    sb.AppendLine("</table></body></html>");
                    return sb.ToString();
                }
            }

            // Phase 2: only THIS class is added — ReportService never changes
            public class XmlFormatter : IReportFormatter
            {
                public string Format(ReportData data)
                {
                    var sb = new StringBuilder();
                    sb.AppendLine($"<report title=\"{data.Title}\">");
                    foreach (var row in data.Rows)
                    {
                        sb.AppendLine("  <row>");
                        for (int i = 0; i < data.Headers.Length; i++)
                            sb.AppendLine($"    <{data.Headers[i]}>{row[i]}</{data.Headers[i]}>");
                        sb.AppendLine("  </row>");
                    }
                    sb.AppendLine("</report>");
                    return sb.ToString();
                }
            }

            // ── Context: no format knowledge ──────────────────────────────────────────

            public class ReportService
            {
                private readonly IReportFormatter _formatter;

                public ReportService(IReportFormatter formatter)
                {
                    _formatter = formatter;
                }

                public string Export(ReportData data) => _formatter.Format(data);
            }
            """,

        ScoringRules =
        [
            new AnalyzerRule
            {
                RuleId = "STRATEGY-001",
                Description = "IReportFormatter interface exists with a Format method",
                PointValue = 20,
                Severity = AnalyzerSeverity.Error,
                Evaluator = root => RuleChecks.HasInterfaceWithMethod("IReportFormatter", "Format", root)
            },
            new AnalyzerRule
            {
                RuleId = "STRATEGY-002",
                Description = "ReportService accepts IReportFormatter via constructor injection",
                PointValue = 25,
                Severity = AnalyzerSeverity.Error,
                Evaluator = root => RuleChecks.HasInterfaceInjectionInClass("ReportService", root, prefix: "I", paramHint: "formatter")
            },
            new AnalyzerRule
            {
                RuleId = "STRATEGY-003",
                Description = "No format branching (if/switch on format string) inside ReportService",
                PointValue = 20,
                Severity = AnalyzerSeverity.Error,
                Evaluator = root => !RuleChecks.HasBranchingOnKeyword("ReportService", root, "format")
            },
            new AnalyzerRule
            {
                RuleId = "STRATEGY-004",
                Description = "Concrete formatters implement IReportFormatter",
                PointValue = 15,
                Severity = AnalyzerSeverity.Warning,
                Evaluator = root => RuleChecks.HasConcreteClassesImplementingInterface(
                    "IReportFormatter", root, ["PdfFormatter", "CsvFormatter", "HtmlFormatter"])
            },
            new AnalyzerRule
            {
                RuleId = "SRP-001",
                Description = "ReportService has a single public method (Export)",
                PointValue = 10,
                Severity = AnalyzerSeverity.Info,
                Evaluator = root => RuleChecks.HasSinglePublicMethod("ReportService", root)
            },
            new AnalyzerRule
            {
                RuleId = "COUP-001",
                Description = "Penalty: direct 'new PdfFormatter/CsvFormatter/HtmlFormatter' inside ReportService",
                PointValue = -15,
                Severity = AnalyzerSeverity.Error,
                Evaluator = root => RuleChecks.HasDirectInstantiationInClass(
                    "ReportService", root, ["PdfFormatter", "CsvFormatter", "HtmlFormatter", "XmlFormatter"])
            },
            new AnalyzerRule
            {
                RuleId = "OCP-001",
                Description = "Formatting logic is fully encapsulated in separate classes (not inlined in ReportService)",
                PointValue = 10,
                Severity = AnalyzerSeverity.Warning,
                Evaluator = root => RuleChecks.HasSeparateClassWithLiterals(
                    root, "ReportService", "%PDF", "<html>", "csv", "xml")
            },
        ]
    };
}
