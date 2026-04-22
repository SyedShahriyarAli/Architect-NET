using System.Reflection;
using ArchitectNET.Analyzer.Models;

namespace ArchitectNET.Analyzer.Challenges;

/// <summary>
/// Auto-discovers every challenge in this assembly by scanning for public static
/// classes that expose a <c>public static Challenge Create()</c> method.
/// To add a new challenge, simply drop a new ChallengeXX_*.cs file in this folder
/// — no registration step needed anywhere else.
/// </summary>
public static class ChallengeRegistry
{
    private static readonly Lazy<IReadOnlyDictionary<string, Challenge>> _all = new(Discover);

    /// <summary>All challenges keyed by their ID (case-insensitive).</summary>
    public static IReadOnlyDictionary<string, Challenge> All => _all.Value;

    private static IReadOnlyDictionary<string, Challenge> Discover()
    {
        var dict = new Dictionary<string, Challenge>(StringComparer.OrdinalIgnoreCase);

        var challengeTypes = Assembly.GetExecutingAssembly()
            .GetTypes()
            .Where(t => t.IsClass && t.IsAbstract && t.IsSealed // static class
                     && t.Namespace == typeof(ChallengeRegistry).Namespace
                     && t != typeof(ChallengeRegistry));

        foreach (var type in challengeTypes)
        {
            var method = type.GetMethod("Create",
                BindingFlags.Public | BindingFlags.Static,
                binder: null,
                types: Type.EmptyTypes,
                modifiers: null);

            if (method is null || method.ReturnType != typeof(Challenge))
                continue;

            var challenge = (Challenge)method.Invoke(null, null)!;
            dict[challenge.Id] = challenge;
        }

        return dict;
    }
}
