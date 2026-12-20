public struct CurrencyAmount
{
    private readonly decimal _amount;
    private readonly string _currency;

    public CurrencyAmount(decimal amount, string currency)
    {
        _amount = amount;
        _currency = currency;
    }

    // TODO: implement equality operators
    public static bool operator ==(CurrencyAmount left, CurrencyAmount right) =>
        left._currency == right._currency
            ? left._amount == right._amount
            : throw new ArgumentException();

    public static bool operator !=(CurrencyAmount left, CurrencyAmount right) =>
        left._currency == right._currency
            ? left._amount != right._amount
            : throw new ArgumentException();

    // TODO: implement comparison operators
    public static bool operator >(CurrencyAmount left, CurrencyAmount right) =>
        left._currency == right._currency
            ? left._amount > right._amount
            : throw new ArgumentException();

    public static bool operator <(CurrencyAmount left, CurrencyAmount right) =>
        left._currency == right._currency
            ? left._amount < right._amount
            : throw new ArgumentException();

    // TODO: implement arithmetic operators
    public static CurrencyAmount operator +(CurrencyAmount left, CurrencyAmount right) =>
        left._currency == right._currency
            ? new(left._amount + right._amount, left._currency)
            : throw new ArgumentException();

    public static CurrencyAmount operator -(CurrencyAmount left, CurrencyAmount right) =>
        left._currency == right._currency
            ? new(left._amount - right._amount, left._currency)
            : throw new ArgumentException();

    public static CurrencyAmount operator *(CurrencyAmount amount, decimal num) =>
        new(amount._amount * num, amount._currency);

    public static CurrencyAmount operator /(CurrencyAmount amount, decimal num) =>
        new(amount._amount / num, amount._currency);

    // TODO: implement type conversion operators
    public static explicit operator double(CurrencyAmount amount) => (double)amount._amount;

    public static implicit operator decimal(CurrencyAmount amount) => amount._amount;
}
