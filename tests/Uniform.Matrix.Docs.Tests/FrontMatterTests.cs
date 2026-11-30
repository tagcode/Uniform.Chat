namespace Uniform.Matrix.Docs.Tests;

using System.Text.RegularExpressions;

/// <summary>Every article of the documentation sites has a <c>title</c> equal to its heading, and a <c>uid</c> ending in <c>.Article</c>, unique within its site; text that articles only include, without front matter, is not an article.</summary>
public partial class FrontMatterTests
{
    /// <summary>The sites, from the repository root: the developer site, and the user guides' site.</summary>
    public static TheoryData<string> Sites => ["docs", "user-docs"];

    /// <summary>Each article of the site has front matter that follows the rules.</summary>
    [Theory]
    [MemberData(nameof(Sites))]
    public void CheckArticles(string site)
    {
        // Arrange: Markdown files of the site, without generated ones
        string root = Path.Combine(Repository.Root, site);
        List<string> articles = [.. Directory.EnumerateFiles(root, "*.md", SearchOption.AllDirectories).Where(f => !f.Contains($"{Path.DirectorySeparatorChar}_site{Path.DirectorySeparatorChar}") && !f.Contains($"{Path.DirectorySeparatorChar}api{Path.DirectorySeparatorChar}"))];

        // Act: problems of each article; included text without front matter is no article
        HashSet<string> included = [.. articles.SelectMany(a => IncludePattern().Matches(File.ReadAllText(a)).Select(m => Path.GetFullPath(Path.Combine(Path.GetDirectoryName(a)!, m.Groups[1].Value))))];
        List<string> problems = [];
        Dictionary<string, string> uids = [];
        foreach (string article in articles)
        {
            string name = Path.GetRelativePath(Repository.Root, article);
            string text = File.ReadAllText(article);
            IReadOnlyDictionary<string, string> header = Repository.FrontMatter(text);
            if (header.Count == 0 && included.Contains(Path.GetFullPath(article))) continue;
            if (!header.TryGetValue("uid", out string? uid) || !header.TryGetValue("title", out string? title))
            {
                problems.Add($"{name}: no uid or title");
                continue;
            }
            if (!uid.EndsWith(".Article", StringComparison.Ordinal)) problems.Add($"{name}: uid {uid} does not end in .Article");
            if (!uids.TryAdd(uid, name)) problems.Add($"{name}: uid {uid} is also in {uids[uid]}");
            string? heading = Repository.Heading(text) ?? IncludedHeading(article, text);
            if (heading != title) problems.Add($"{name}: title \"{title}\" is not the heading \"{heading}\"");
        }

        // Assert
        Assert.NotEmpty(articles);
        Assert.True(problems.Count == 0, string.Join(Environment.NewLine, problems));
    }

    /// <summary>Return the heading of the file an article only includes, as the Android guide's pages do, or null.</summary>
    private static string? IncludedHeading(string article, string text)
    {
        // The included file, relative to the article
        Match include = IncludePattern().Match(text);
        if (!include.Success) return null;
        // Return its heading
        return Repository.Heading(File.ReadAllText(Path.GetFullPath(Path.Combine(Path.GetDirectoryName(article)!, include.Groups[1].Value))));
    }

    /// <summary>A DocFX include of another Markdown file.</summary>
    [GeneratedRegex(@"\[!include\[[^\]]*\]\(([^)]+)\)\]")]
    private static partial Regex IncludePattern();
}
