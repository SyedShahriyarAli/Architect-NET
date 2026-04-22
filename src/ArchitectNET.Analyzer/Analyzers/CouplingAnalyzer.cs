using ArchitectNET.Analyzer.Models;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace ArchitectNET.Analyzer.Analyzers;

public class CouplingAnalyzer
{
    private const int PenaltyPerInstantiation = -10;
    private const int RewardPerInterfaceInjection = 15;

    public CouplingScoreResult Analyze(string code)
    {
        var tree = CSharpSyntaxTree.ParseText(code);
        var root = tree.GetRoot();

        var violations = DetectDirectInstantiations(root);
        var rewards = DetectInterfaceInjections(root);

        var score = (violations.Count * PenaltyPerInstantiation)
                  + (rewards.Count * RewardPerInterfaceInjection);

        return new CouplingScoreResult
        {
            Score = score,
            DirectInstantiations = violations.Count,
            InterfaceInjections = rewards.Count,
            Violations = violations,
            Rewards = rewards
        };
    }

    private static List<string> DetectDirectInstantiations(Microsoft.CodeAnalysis.SyntaxNode root)
    {
        var results = new List<string>();

        foreach (var method in root.DescendantNodes().OfType<MethodDeclarationSyntax>())
        {
            foreach (var creation in method.DescendantNodes().OfType<ObjectCreationExpressionSyntax>())
            {
                var typeName = creation.Type.ToString();
                if (IsFrameworkType(typeName))
                    continue;

                var line = creation.GetLocation().GetLineSpan().StartLinePosition.Line + 1;
                results.Add($"Direct instantiation of '{typeName}' in '{method.Identifier.Text}' at line {line}");
            }
        }

        return results;
    }

    private static List<string> DetectInterfaceInjections(Microsoft.CodeAnalysis.SyntaxNode root)
    {
        var results = new List<string>();

        foreach (var ctor in root.DescendantNodes().OfType<ConstructorDeclarationSyntax>())
        {
            foreach (var param in ctor.ParameterList.Parameters)
            {
                var typeName = param.Type?.ToString() ?? string.Empty;
                if (!IsInterfaceType(typeName))
                    continue;

                results.Add($"Interface injection: '{typeName}' → '{param.Identifier.Text}' in '{ctor.Identifier.Text}'");
            }
        }

        return results;
    }

    // Heuristic: I followed by uppercase letter (IPaymentService, IRepository, etc.)
    public static bool IsInterfaceType(string typeName) =>
        typeName.Length >= 2 && typeName[0] == 'I' && char.IsUpper(typeName[1]);

    private static readonly HashSet<string> FrameworkTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "List", "Dictionary", "HashSet", "Queue", "Stack", "LinkedList",
        "StringBuilder", "Exception", "ArgumentException", "ArgumentNullException",
        "InvalidOperationException", "NotImplementedException",
        "Task", "CancellationToken", "Object", "Tuple"
    };

    public static bool IsFrameworkType(string typeName)
    {
        // Strip generic args: List<string> → List
        var baseName = typeName.Contains('<') ? typeName[..typeName.IndexOf('<')] : typeName;
        return FrameworkTypes.Contains(baseName);
    }
}
