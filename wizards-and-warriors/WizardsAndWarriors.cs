abstract class Character
{
    public string CharacterType { get; }
    public bool IsVulnerable;

    protected Character(string characterType) => CharacterType = characterType;

    public abstract int DamagePoints(Character target);

    public virtual bool Vulnerable() => IsVulnerable;

    public override string ToString() => $"Character is a {CharacterType}";
}

class Warrior : Character
{
    public Warrior()
        : base("Warrior") { }

    public override int DamagePoints(Character target) => target.IsVulnerable ? 10 : 6;
}

class Wizard : Character
{
    private bool _isSpellPrepared;

    public Wizard()
        : base("Wizard") => IsVulnerable = true;

    public override int DamagePoints(Character target) => _isSpellPrepared ? 12 : 3;

    public void PrepareSpell()
    {
        _isSpellPrepared = true;
        IsVulnerable = false;
    }
}
