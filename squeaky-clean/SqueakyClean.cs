using System.Globalization;
using System.Text;

public static class Identifier
{
    public static string Clean(string identifier)
    {
        var sb = new StringBuilder(identifier);
        sb.Replace(' ', '_');
        sb.Replace("\0", "CTRL");

        if (identifier.Contains('-'))
        {
            sb.Replace(
                '-',
                char.ToUpper(identifier[identifier.IndexOf('-') + 1], CultureInfo.InvariantCulture)
            );
            sb.Remove(identifier.IndexOf('-') + 1, 1);
        }

        foreach (
            var c in sb.ToString()
                .Where(c =>
                    (!char.IsLetter(c) && c != '_')
                    || (char.IsLower(c) && c is >= '\u0370' and <= '\u03FF')
                )
        )
        {
            sb.Remove(sb.ToString().IndexOf(c), 1);
        }

        return sb.ToString();
    }
}
