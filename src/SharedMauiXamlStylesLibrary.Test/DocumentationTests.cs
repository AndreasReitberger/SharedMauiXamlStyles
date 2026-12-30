using AndreasReitberger.Shared.Test.Helpers;
using System.Text.RegularExpressions;

namespace AndreasReitberger.Shared.Test;

/// <summary>
/// Compares docs/style-keys.md with the styles of the themes.
/// </summary>
public class DocumentationTests
{
    [Test]
    public void StyleKeysMatchTheThemes()
    {
        string file = Path.Combine(TestContext.CurrentContext.TestDirectory, "style-keys.md");
        string[] documented =
        [
            .. from Match row in Regex.Matches(File.ReadAllText(file), @"^\| `(?<key>[^`]+)` *\| (?<type>\w+)", RegexOptions.Multiline)
               select $"{row.Groups["key"]} ({row.Groups["type"]})"
        ];
        string[] styles =
        [
            .. from style in TestThemes.Resources<Style>(TestThemes.UseAll().Resources)
               where !style.Key.Contains(style.Value.TargetType.FullName!) // implicit styles
               select $"{style.Key} ({style.Value.TargetType.Name})"
        ];
        using (Assert.EnterMultipleScope())
        {
            Assert.That(styles.Except(documented), Is.Empty, "not documented");
            Assert.That(documented.Except(styles), Is.Empty, "documented, but not part of the themes");
        }
    }
}
