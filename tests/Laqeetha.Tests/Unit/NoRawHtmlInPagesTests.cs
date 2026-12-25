using System.Text.RegularExpressions;

namespace Laqeetha.Tests.Unit;

// NFR-04 (pages): API data is put on the page as text only (textContent), never as HTML.
// This test reads every script in wwwroot/js and every Razor view, and fails if one of them uses a way
// of inserting raw HTML. Comments are removed first, so a comment that mentions a word is not counted.
public class NoRawHtmlInPagesTests
{
    private static readonly string[] RawHtmlWords =
    {
        "innerHTML", "outerHTML", "insertAdjacentHTML", "document.write", "Html.Raw"
    };

    [Fact]
    public void ScriptsAndViews_NeverInsertRawHtml()
    {
        var web = Path.Combine(FindRepositoryRoot(), "src", "Laqeetha.Web");
        var scripts = Directory.GetFiles(Path.Combine(web, "wwwroot", "js"), "*.js");
        var views = Directory.GetFiles(Path.Combine(web, "Views"), "*.cshtml", SearchOption.AllDirectories);
        Assert.NotEmpty(scripts);
        Assert.NotEmpty(views);

        var problems = new List<string>();
        foreach (var file in scripts.Concat(views))
        {
            var code = RemoveComments(File.ReadAllText(file));
            foreach (var word in FindRawHtmlWords(code))
            {
                problems.Add($"{Path.GetRelativePath(web, file)} uses {word}");
            }
        }

        Assert.True(problems.Count == 0, "Raw HTML insertion found: " + string.Join("; ", problems));
    }

    // Shows that the check really finds a raw HTML insertion and ignores the same words inside comments.
    [Theory]
    [InlineData("row.innerHTML = item.itemName;", true)]
    [InlineData("cell.outerHTML = text;", true)]
    [InlineData("list.insertAdjacentHTML('beforeend', html);", true)]
    [InlineData("document.write(name);", true)]
    [InlineData("<p>@Html.Raw(Model.Name)</p>", true)]
    [InlineData("<a href=\"https://example.com\">x</a> @Html.Raw(Model)", true)]
    [InlineData("cell.textContent = item.itemName; // never innerHTML", false)]
    [InlineData("/* innerHTML would be unsafe */ cell.textContent = text;", false)]
    [InlineData("@* Html.Raw is not used here *@ <p>@Model.Name</p>", false)]
    [InlineData("<!-- document.write --> <p>text</p>", false)]
    [InlineData("<a href=\"https://example.com\">link</a>", false)]
    public void Check_FindsRawHtml_AndIgnoresComments(string code, bool expectedToBeFound)
    {
        var found = FindRawHtmlWords(RemoveComments(code)).Any();

        Assert.Equal(expectedToBeFound, found);
    }

    private static IEnumerable<string> FindRawHtmlWords(string code)
    {
        return RawHtmlWords.Where(word => code.Contains(word, StringComparison.Ordinal));
    }

    // Removes /* ... */, @* ... *@ and <!-- ... --> blocks, and // line comments.
    // A // right after ':' is kept because it is part of a URL such as https://.
    private static string RemoveComments(string code)
    {
        code = Regex.Replace(code, @"/\*.*?\*/", string.Empty, RegexOptions.Singleline);
        code = Regex.Replace(code, @"@\*.*?\*@", string.Empty, RegexOptions.Singleline);
        code = Regex.Replace(code, @"<!--.*?-->", string.Empty, RegexOptions.Singleline);
        code = Regex.Replace(code, @"(?<!:)//.*", string.Empty);
        return code;
    }

    // The folder that contains Laqeetha.slnx (the test runs from tests/Laqeetha.Tests/bin/...).
    private static string FindRepositoryRoot()
    {
        var folder = new DirectoryInfo(AppContext.BaseDirectory);
        while (folder != null && !File.Exists(Path.Combine(folder.FullName, "Laqeetha.slnx")))
        {
            folder = folder.Parent;
        }

        return folder?.FullName ?? throw new InvalidOperationException("Laqeetha.slnx was not found.");
    }
}
