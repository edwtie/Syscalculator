#nullable enable
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using Tiedragon.NodSystem.Core;

namespace Syscalculator.UI.WinForms;

internal sealed record FormulaCardPackageGenerationResult(string OutputFolder, int CardCount);

internal static class FormulaCardPackageGenerator
{
    private const string FormulaIndexPackageTemplate = """
<h1>{{title}}</h1>
<p>{{intro}}</p>
<table>
  <thead><tr><th>{{column_formula}}</th><th>{{column_category}}</th><th>{{column_tags}}</th><th>{{column_description}}</th></tr></thead>
  <tbody>
{{rows}}  </tbody>
</table>
""";

    private const string FormulaCardPackageTemplate = """
<h1>{{title}}</h1>
<div class="notice">{{tags}}</div>
<p>{{description}}</p>

<h2>{{section_formula}}</h2>
<p><code>{{formula_text}}</code></p>
<div class="formula">{{mathml_card}}</div>

<h2>{{section_text}}</h2>
<pre>{{plain_text}}</pre>

<h2>{{section_latex}}</h2>
<pre>{{latex}}</pre>

<h2>{{section_mathml}}</h2>
<pre>{{mathml_pre}}</pre>

<h2>{{section_example_nod}}</h2>
<pre>{{example_nod}}</pre>
""";

    public static FormulaCardPackageGenerationResult Generate(string packageSourceFolder, string? languageFile)
    {
        var sourceFolder = Path.GetFullPath(packageSourceFolder);
        var formulaFolder = Path.Combine(sourceFolder, "formula");
        Directory.CreateDirectory(formulaFolder);

        var languageMap = !string.IsNullOrWhiteSpace(languageFile)
            ? ReadLanguageMap(Path.GetFullPath(languageFile))
            : new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        var cards = FormulaCardCatalog.GetDefaultCards()
            .Select(card => LocalizeFormulaCard(card, languageMap))
            .ToArray();

        File.WriteAllText(
            Path.Combine(formulaFolder, "index.html"),
            BuildFormulaIndexHtml(cards, languageMap, FormulaIndexPackageTemplate),
            new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));

        foreach (var card in cards.OrderBy(card => card.Title, StringComparer.CurrentCultureIgnoreCase))
        {
            MathMlParser.Parse(card.Source.MathMl);
            var relativePath = BuildFormulaCardPackagePath(card.Source);
            var outputPath = Path.Combine(formulaFolder, relativePath.Replace('/', Path.DirectorySeparatorChar));
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);
            File.WriteAllText(
                outputPath,
                BuildFormulaCardHtml(card, languageMap, FormulaCardPackageTemplate),
                new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
        }

        return new FormulaCardPackageGenerationResult(formulaFolder, cards.Length);
    }

    private static Dictionary<string, string> ReadLanguageMap(string languageFile)
    {
        var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        if (!File.Exists(languageFile))
            return map;

        foreach (var rawLine in File.ReadAllLines(languageFile, Encoding.UTF8))
        {
            var line = rawLine.Trim();
            if (line.Length == 0 || line.StartsWith('#') || line.StartsWith(';'))
                continue;

            var separator = line.IndexOf('=');
            if (separator <= 0)
                continue;

            var key = line[..separator].Trim();
            var value = line[(separator + 1)..].Trim();
            if (key.Length == 0)
                continue;

            map[key] = DecodeLanguageValue(value);
        }

        return map;
    }

    private static string DecodeLanguageValue(string value)
    {
        return value
            .Replace("\\r\\n", "\n", StringComparison.Ordinal)
            .Replace("\\n", "\n", StringComparison.Ordinal)
            .Replace("\\t", "\t", StringComparison.Ordinal);
    }

    private static LocalizedFormulaCard LocalizeFormulaCard(FormulaCard card, IReadOnlyDictionary<string, string> languageMap)
    {
        var key = "formula_card.card." + card.Id + ".";
        return new LocalizedFormulaCard(
            card,
            T(languageMap, key + "title", card.Title),
            T(languageMap, key + "formula_text", card.Formula),
            T(languageMap, key + "plain_text", card.PlainText),
            SplitFormulaTags(T(languageMap, key + "tags", string.Join("|", card.LevelTags))),
            T(languageMap, key + "description", card.Description),
            T(languageMap, key + "example_nod", card.ExampleNod));
    }

    private static IReadOnlyList<string> SplitFormulaTags(string value)
    {
        return value
            .Split(['|', ','], StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .ToArray();
    }

    private static string T(IReadOnlyDictionary<string, string> languageMap, string key, string fallback)
    {
        return languageMap.TryGetValue(key, out var value) && !string.IsNullOrWhiteSpace(value)
            ? value
            : fallback;
    }

    private static string BuildFormulaIndexHtml(IReadOnlyList<LocalizedFormulaCard> cards, IReadOnlyDictionary<string, string> languageMap, string template)
    {
        var rows = new StringBuilder();
        foreach (var card in cards.OrderBy(card => card.Title, StringComparer.CurrentCultureIgnoreCase))
        {
            rows.Append("    <tr><td><a href=\"")
                .Append(Html(BuildFormulaCardPackagePath(card.Source)))
                .Append("\">")
                .Append(Html(card.Title))
                .Append("</a></td><td>")
                .Append(Html(FriendlyFormulaCategory(BuildFormulaCardCategory(card.Source))))
                .Append("</td><td>")
                .Append(Html(string.Join(", ", card.Tags)))
                .Append("</td><td>")
                .Append(Html(card.Description))
                .Append("</td></tr>")
                .AppendLine();
        }

        return ApplyTemplate(template, new Dictionary<string, string?>
        {
            ["title"] = Html(T(languageMap, "formula_card.index.title", "Formulekaart")),
            ["intro"] = Html(T(languageMap, "formula_card.index.intro", "De formulekaart bundelt wiskundige basisregels, MathML, LaTeX en voorbeeld-NOD voor gebruik in Syscalculator.")),
            ["column_formula"] = Html(T(languageMap, "formula_card.index.column.formula", "Formule")),
            ["column_category"] = Html(T(languageMap, "formula_card.index.column.category", "Categorie")),
            ["column_tags"] = Html(T(languageMap, "formula_card.index.column.tags", "Tags")),
            ["column_description"] = Html(T(languageMap, "formula_card.index.column.description", "Uitleg")),
            ["rows"] = rows.ToString()
        });
    }

    private static string BuildFormulaCardHtml(LocalizedFormulaCard card, IReadOnlyDictionary<string, string> languageMap, string template)
    {
        return ApplyTemplate(template, new Dictionary<string, string?>
        {
            ["title"] = Html(card.Title),
            ["tags"] = Html(string.Join(", ", card.Tags)),
            ["description"] = RenderFormulaCardDescription(card.Description),
            ["section_formula"] = Html(T(languageMap, "formula_card.section.formula", "Formule")),
            ["formula_text"] = Html(card.FormulaText),
            ["mathml_card"] = card.Source.MathMl,
            ["section_text"] = Html(T(languageMap, "formula_card.section.text", "Tekst")),
            ["plain_text"] = Html(card.PlainText),
            ["section_latex"] = Html(T(languageMap, "formula_card.section.latex", "LaTeX")),
            ["latex"] = Html(card.Source.Latex),
            ["section_mathml"] = Html(T(languageMap, "formula_card.section.mathml", "MathML")),
            ["mathml_pre"] = Html(card.Source.MathMl),
            ["section_example_nod"] = Html(T(languageMap, "formula_card.section.example_nod", "Voorbeeld-NOD")),
            ["example_nod"] = Html(card.ExampleNod)
        });
    }

    private static string ApplyTemplate(string template, IReadOnlyDictionary<string, string?> values)
    {
        var result = template;
        foreach (var (key, value) in values)
            result = result.Replace("{{" + key + "}}", value ?? "", StringComparison.Ordinal);

        return result;
    }

    private static string BuildFormulaCardPackagePath(FormulaCard card)
    {
        return BuildFormulaCardCategory(card) + "/" + card.Id + ".html";
    }

    private static string BuildFormulaCardCategory(FormulaCard card)
    {
        var tags = card.LevelTags;
        if (tags.Any(tag => tag.Equals("Statistiek", StringComparison.OrdinalIgnoreCase)))
            return "statistiek";
        if (tags.Any(tag => tag.Equals("Kansrekening", StringComparison.OrdinalIgnoreCase)))
            return "kansrekening";
        if (tags.Any(tag => tag.Equals("Goniometrie", StringComparison.OrdinalIgnoreCase)))
            return "goniometrie";
        if (tags.Any(tag => tag.Contains("Meetkunde", StringComparison.OrdinalIgnoreCase) ||
                            tag.Equals("2D", StringComparison.OrdinalIgnoreCase) ||
                            tag.Equals("3D", StringComparison.OrdinalIgnoreCase)))
            return "meetkunde";
        if (tags.Any(tag => tag.Contains("Analyse", StringComparison.OrdinalIgnoreCase) ||
                            tag.Contains("Different", StringComparison.OrdinalIgnoreCase) ||
                            tag.Contains("Integra", StringComparison.OrdinalIgnoreCase)))
            return "analyse";
        if (tags.Any(tag => tag.Equals("Algebra", StringComparison.OrdinalIgnoreCase)))
            return "algebra";

        return "basis";
    }

    private static string FriendlyFormulaCategory(string category)
    {
        return category switch
        {
            "analyse" => "Analyse",
            "algebra" => "Algebra",
            "basis" => "Basis",
            "goniometrie" => "Goniometrie",
            "kansrekening" => "Kansrekening",
            "meetkunde" => "Meetkunde",
            "statistiek" => "Statistiek",
            _ => category
        };
    }

    private static string RenderFormulaCardDescription(string description)
    {
        var html = Html(description);
        foreach (var command in new[] { "length", "distance", "dot", "angle", "angled", "cross", "det", "trace", "mget", "vec" })
        {
            html = Regex.Replace(
                html,
                @"\b" + Regex.Escape(command) + @"\b",
                "<a class=\"cmd-link\" href=\"nodpage:cmd:" + command + "\"><code>" + command + "</code></a>",
                RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        }

        return html;
    }

    private static string Html(string value)
    {
        return WebUtility.HtmlEncode(value);
    }

    private sealed record LocalizedFormulaCard(
        FormulaCard Source,
        string Title,
        string FormulaText,
        string PlainText,
        IReadOnlyList<string> Tags,
        string Description,
        string ExampleNod);
}
