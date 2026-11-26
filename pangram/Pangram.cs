public static class Pangram
{
    public static bool IsPangram(string input)
    {
        HashSet<char> set =
        [
            .. input
                .ToLowerInvariant()
                .Where(c => !c.ToString().IsWhiteSpace() && !int.TryParse(c.ToString(), out _)),
        ];

        return set.Count >= 26;
    }
}
