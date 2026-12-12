static class Badge
{
    public static string Print(int? id, string name, string? department) =>
        id is null
            ? $"{name} - {department?.ToUpperInvariant() ?? "OWNER"}"
            : $"[{id}] - {name} - {department?.ToUpperInvariant() ?? "OWNER"}";
}
