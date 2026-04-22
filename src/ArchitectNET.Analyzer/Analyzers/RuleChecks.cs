using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace ArchitectNET.Analyzer.Analyzers;

/// <summary>
/// Reusable, stateless helpers for Roslyn-based rule evaluation.
/// Challenge classes compose these to build their <c>Evaluator</c> lambdas —
/// no central switch in <see cref="ChallengeScorer"/> needed.
/// </summary>
public static class RuleChecks
{
    // ── Class/interface lookup ────────────────────────────────────────────────

    public static ClassDeclarationSyntax? FindClass(string name, SyntaxNode root) =>
        root.DescendantNodes()
            .OfType<ClassDeclarationSyntax>()
            .FirstOrDefault(c => c.Identifier.Text == name);

    // ── DIP checks ───────────────────────────────────────────────────────────

    /// <summary>
    /// Returns true when <paramref name="className"/> has a constructor with a
    /// parameter whose type starts with <paramref name="prefix"/> (e.g. "I") and
    /// whose name contains <paramref name="paramHint"/> (case-insensitive).
    /// </summary>
    public static bool HasInterfaceInjectionInClass(
        string className, SyntaxNode root, string prefix, string paramHint)
    {
        var classDecl = FindClass(className, root);
        if (classDecl is null) return false;

        return classDecl
            .DescendantNodes()
            .OfType<ConstructorDeclarationSyntax>()
            .SelectMany(c => c.ParameterList.Parameters)
            .Any(p =>
            {
                var typeName = p.Type?.ToString() ?? string.Empty;
                var paramName = p.Identifier.Text;
                return typeName.StartsWith(prefix)
                    && char.IsUpper(typeName.ElementAtOrDefault(1))
                    && paramName.Contains(paramHint, StringComparison.OrdinalIgnoreCase);
            });
    }

    /// <summary>
    /// Returns true when ALL constructor parameters of the class with the most
    /// parameters are typed as interfaces (start with "I" + uppercase letter).
    /// </summary>
    public static bool HasAllInterfaceTypedConstructorParams(string className, SyntaxNode root)
    {
        var classDecl = FindClass(className, root);
        if (classDecl is null) return false;

        var ctors = classDecl.DescendantNodes().OfType<ConstructorDeclarationSyntax>().ToList();
        if (ctors.Count == 0) return false;

        var ctor = ctors.OrderByDescending(c => c.ParameterList.Parameters.Count).First();
        if (ctor.ParameterList.Parameters.Count == 0) return false;

        return ctor.ParameterList.Parameters.All(p =>
        {
            var typeName = p.Type?.ToString() ?? string.Empty;
            return typeName.StartsWith("I") && char.IsUpper(typeName.ElementAtOrDefault(1));
        });
    }

    // ── Coupling / instantiation checks ──────────────────────────────────────

    /// <summary>
    /// Returns true when <paramref name="className"/> directly instantiates any
    /// of the <paramref name="targetTypes"/> via <c>new TypeName()</c>.
    /// </summary>
    public static bool HasDirectInstantiationInClass(
        string className, SyntaxNode root, IEnumerable<string> targetTypes)
    {
        var classDecl = FindClass(className, root);
        if (classDecl is null) return false;

        var instantiated = classDecl.DescendantNodes()
            .OfType<ObjectCreationExpressionSyntax>()
            .Select(o => o.Type.ToString())
            .ToHashSet();

        return targetTypes.Any(t => instantiated.Contains(t));
    }

    // ── OCP / branching checks ────────────────────────────────────────────────

    /// <summary>
    /// Returns true when <paramref name="className"/> contains an if/switch
    /// that references <paramref name="keyword"/> (case-insensitive) — signals
    /// an OCP violation by branching on a type discriminator.
    /// </summary>
    public static bool HasBranchingOnKeyword(string className, SyntaxNode root, string keyword)
    {
        var classDecl = FindClass(className, root);
        if (classDecl is null) return false;

        var hasIf = classDecl.DescendantNodes()
            .OfType<IfStatementSyntax>()
            .Any(i => i.ToString().Contains(keyword, StringComparison.OrdinalIgnoreCase));

        var hasSwitch = classDecl.DescendantNodes()
            .OfType<SwitchStatementSyntax>()
            .Any(s => s.Expression.ToString().Contains(keyword, StringComparison.OrdinalIgnoreCase));

        var hasSwitchExpr = classDecl.DescendantNodes()
            .OfType<SwitchExpressionSyntax>()
            .Any(s => s.GoverningExpression.ToString().Contains(keyword, StringComparison.OrdinalIgnoreCase));

        return hasIf || hasSwitch || hasSwitchExpr;
    }

    // ── SRP checks ────────────────────────────────────────────────────────────

    /// <summary>Returns true when <paramref name="className"/> exposes exactly one public method.</summary>
    public static bool HasSinglePublicMethod(string className, SyntaxNode root)
    {
        var classDecl = FindClass(className, root);
        if (classDecl is null) return false;

        return classDecl.Members
            .OfType<MethodDeclarationSyntax>()
            .Count(m => m.Modifiers.Any(mod => mod.Text == "public")) == 1;
    }

    /// <summary>Returns true when <paramref name="className"/> contains throw/if validation patterns.</summary>
    public static bool HasValidationLogicInClass(string className, SyntaxNode root)
    {
        var classDecl = FindClass(className, root);
        if (classDecl is null) return false;

        var hasThrow = classDecl.DescendantNodes().OfType<ThrowStatementSyntax>().Any();
        var hasArgCheck = classDecl.DescendantNodes()
            .OfType<IfStatementSyntax>()
            .Any(i => i.ToString().Contains("IsNullOrWhiteSpace", StringComparison.OrdinalIgnoreCase)
                   || i.ToString().Contains("quantity", StringComparison.OrdinalIgnoreCase));
        return hasThrow || hasArgCheck;
    }

    /// <summary>Returns true when <paramref name="className"/> contains multiplication or division.</summary>
    public static bool HasArithmeticInClass(string className, SyntaxNode root)
    {
        var classDecl = FindClass(className, root);
        if (classDecl is null) return false;

        return classDecl.DescendantNodes()
            .OfType<BinaryExpressionSyntax>()
            .Any(b => b.Kind() is SyntaxKind.MultiplyExpression or SyntaxKind.DivideExpression);
    }

    /// <summary>
    /// Returns true when a class OTHER than <paramref name="excludeClass"/> contains
    /// a string literal matching any of <paramref name="keywords"/>.
    /// </summary>
    public static bool HasSeparateClassWithLiterals(
        SyntaxNode root, string excludeClass, params string[] keywords)
    {
        return root.DescendantNodes()
            .OfType<ClassDeclarationSyntax>()
            .Where(c => c.Identifier.Text != excludeClass)
            .Any(c => c.DescendantNodes()
                .OfType<LiteralExpressionSyntax>()
                .Any(l => keywords.Any(k =>
                    l.ToString().Contains(k, StringComparison.OrdinalIgnoreCase))));
    }

    // ── Pattern / Factory checks ──────────────────────────────────────────────

    /// <summary>Returns true when an interface with the given name declares a method with the given name.</summary>
    public static bool HasInterfaceWithMethod(string interfaceName, string methodName, SyntaxNode root)
    {
        return root.DescendantNodes()
            .OfType<InterfaceDeclarationSyntax>()
            .Any(i => i.Identifier.Text == interfaceName
                   && i.Members.OfType<MethodDeclarationSyntax>()
                        .Any(m => m.Identifier.Text == methodName));
    }

    /// <summary>
    /// Returns true when a static class named <paramref name="factoryName"/> exposes
    /// a static method named <paramref name="methodName"/> returning <paramref name="returnTypeName"/>.
    /// </summary>
    public static bool HasFactoryClass(
        string factoryName, string methodName, string returnTypeName, SyntaxNode root)
    {
        var factoryClass = root.DescendantNodes()
            .OfType<ClassDeclarationSyntax>()
            .FirstOrDefault(c => c.Identifier.Text == factoryName);

        if (factoryClass is null) return false;

        return factoryClass.Members
            .OfType<MethodDeclarationSyntax>()
            .Any(m => m.Identifier.Text == methodName
                   && m.Modifiers.Any(mod => mod.Text == "static")
                   && m.ReturnType.ToString() == returnTypeName);
    }

    /// <summary>
    /// Returns true when ALL classes in <paramref name="classNames"/> declare
    /// <paramref name="interfaceName"/> in their base list.
    /// </summary>
    public static bool HasConcreteClassesImplementingInterface(
        string interfaceName, SyntaxNode root, IEnumerable<string> classNames)
    {
        var classSet = classNames.ToHashSet();
        var implementors = root.DescendantNodes()
            .OfType<ClassDeclarationSyntax>()
            .Where(c => classSet.Contains(c.Identifier.Text))
            .Where(c => c.BaseList?.Types.Any(t => t.ToString() == interfaceName) == true)
            .Select(c => c.Identifier.Text)
            .ToHashSet();

        return classSet.IsSubsetOf(implementors);
    }

    // ── Builder pattern checks ────────────────────────────────────────────────────

    /// <summary>
    /// Returns true when any class in the tree has a name containing
    /// <paramref name="nameFragment"/> (e.g. "Builder").
    /// </summary>
    public static bool HasClassMatchingPattern(SyntaxNode root, string nameFragment)
    {
        return root.DescendantNodes()
            .OfType<ClassDeclarationSyntax>()
            .Any(c => c.Identifier.Text.Contains(nameFragment, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Returns true when any Builder-like class has a method named "Build"
    /// whose return type matches <paramref name="returnTypeName"/>.
    /// </summary>
    public static bool HasBuilderBuildMethod(SyntaxNode root, string returnTypeName)
    {
        return root.DescendantNodes()
            .OfType<ClassDeclarationSyntax>()
            .Where(c => c.Identifier.Text.Contains("Builder", StringComparison.OrdinalIgnoreCase))
            .SelectMany(c => c.Members.OfType<MethodDeclarationSyntax>())
            .Any(m => m.Identifier.Text == "Build"
                   && m.ReturnType.ToString() == returnTypeName);
    }

    /// <summary>
    /// Returns true when any class has 2+ methods that return their own class
    /// type — the hallmark of a fluent builder (methods returning `this`).
    /// We approximate by looking for methods whose return type matches the
    /// declaring class name.
    /// </summary>
    public static bool HasFluentBuilderMethods(SyntaxNode root)
    {
        foreach (var classDecl in root.DescendantNodes().OfType<ClassDeclarationSyntax>())
        {
            var className = classDecl.Identifier.Text;
            var fluentCount = classDecl.Members
                .OfType<MethodDeclarationSyntax>()
                .Count(m => m.ReturnType.ToString() == className);

            if (fluentCount >= 2) return true;
        }
        return false;
    }

    /// <summary>
    /// Returns true when <paramref name="className"/> has NO properties with
    /// a <c>public set;</c> accessor — i.e. the product is immutable post-build.
    /// </summary>
    public static bool HasNoPublicSetters(string className, SyntaxNode root)
    {
        var classDecl = FindClass(className, root);
        if (classDecl is null) return false;

        return !classDecl.Members
            .OfType<PropertyDeclarationSyntax>()
            .Any(p => p.AccessorList?.Accessors
                .Any(a => a.Kind() == SyntaxKind.SetAccessorDeclaration
                       && (a.Modifiers.Count == 0 || a.Modifiers.Any(m => m.Text == "public"))) == true);
    }

    /// <summary>
    /// Returns true when <paramref name="className"/> HAS at least one property
    /// with a public setter — used as a penalty check.
    /// </summary>
    public static bool HasPublicSetters(string className, SyntaxNode root) =>
        !HasNoPublicSetters(className, root);

    /// <summary>
    /// Returns true when <paramref name="className"/> contains simple assignment
    /// expressions (object.Property = value) targeting any of <paramref name="propertyNames"/>.
    /// Detects post-construction property mutation instead of builder usage.
    /// </summary>
    public static bool HasDirectPropertyAssignmentInClass(
        string className, SyntaxNode root, IEnumerable<string> propertyNames)
    {
        var classDecl = FindClass(className, root);
        if (classDecl is null) return false;

        var propSet = propertyNames.ToHashSet();

        return classDecl.DescendantNodes()
            .OfType<AssignmentExpressionSyntax>()
            .Any(a =>
            {
                // Match: someVar.PropertyName = ...
                if (a.Left is MemberAccessExpressionSyntax memberAccess)
                    return propSet.Contains(memberAccess.Name.Identifier.Text);
                return false;
            });
    }
}
