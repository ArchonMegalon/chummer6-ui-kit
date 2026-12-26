using System.Collections.ObjectModel;
using System.Text;
using Chummer.Ui.Kit.Tokens;

namespace Chummer.Ui.Kit.Theming;

public sealed class ThemeCompiler
{
    public CompiledTheme Compile(ThemeDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition);

        var resolved = new SortedDictionary<string, string>(
            definition.Canon.Tokens.ToDictionary(pair => pair.Key, pair => pair.Value, StringComparer.Ordinal),
            StringComparer.Ordinal);

        var overrides = new HashSet<string>(StringComparer.Ordinal);
        foreach (var pair in definition.Overrides)
        {
            string key = TokenCanon.NormalizeKey(pair.Key);
            if (!resolved.ContainsKey(key))
            {
                throw new InvalidOperationException($"Unknown token override '{pair.Key}'.");
            }

            if (!overrides.Add(key))
            {
                throw new InvalidOperationException($"Duplicate token override '{key}'.");
            }

            resolved[key] = TokenCanon.NormalizeValue(pair.Value);
        }

        var css = new StringBuilder();
        css.Append(":root[data-theme=\"");
        css.Append(definition.Name);
        css.AppendLine("\"] {");

        var cssNames = new HashSet<string>(StringComparer.Ordinal);
        foreach (var pair in resolved)
        {
            string name = pair.Key.Replace('.', '-');
            if (!cssNames.Add(name))
            {
                throw new InvalidOperationException($"Multiple tokens resolve to CSS variable '--{name}'.");
            }

            css.Append("  --");
            css.Append(name);
            css.Append(": ");
            css.Append(pair.Value);
            css.AppendLine(";");
        }

        css.Append('}');

        return new CompiledTheme(
            definition.Name,
            new ReadOnlyDictionary<string, string>(new Dictionary<string, string>(resolved, StringComparer.Ordinal)),
            css.ToString());
    }
}
