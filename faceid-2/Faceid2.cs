public class FacialFeatures
{
    public string EyeColor { get; }
    public decimal PhiltrumWidth { get; }

    public FacialFeatures(string eyeColor, decimal philtrumWidth)
    {
        EyeColor = eyeColor;
        PhiltrumWidth = philtrumWidth;
    }

    public override int GetHashCode() => EyeColor.GetHashCode() + PhiltrumWidth.GetHashCode();
}

public class Identity
{
    public string Email { get; }
    public FacialFeatures FacialFeatures { get; }

    public Identity(string email, FacialFeatures facialFeatures)
    {
        Email = email;
        FacialFeatures = facialFeatures;
    }

    public override int GetHashCode() => Email.GetHashCode() + FacialFeatures.GetHashCode();
}

public class Authenticator
{
    private readonly List<int> _identities = [];

    public static bool AreSameFace(FacialFeatures faceA, FacialFeatures faceB) =>
        faceA.GetHashCode().Equals(faceB.GetHashCode());

    public bool IsAdmin(Identity identity) =>
        identity.GetHashCode()
        == "admin@exerc.ism".GetHashCode() + new FacialFeatures("green", 0.9m).GetHashCode();

    public bool Register(Identity identity)
    {
        if (IsRegistered(identity))
            return false;

        _identities.Add(identity.GetHashCode());
        return true;
    }

    public bool IsRegistered(Identity identity) => _identities.Contains(identity.GetHashCode());

    public static bool AreSameObject(Identity identityA, Identity identityB) =>
        identityA.Equals(identityB);
}
