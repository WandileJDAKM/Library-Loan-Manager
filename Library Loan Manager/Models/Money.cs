namespace Library_Loan_Manager.Models
{
    public readonly struct Money : IComparable<Money>, IEquatable<Money>
    {
        public decimal Amount { get; }
        public Money(decimal amount) => Amount = Math.Round(amount, 2);

        public static Money Zero => new(0);

        public static Money operator +(Money a, Money b) => new(a.Amount + b.Amount);
        public static Money operator -(Money a, Money b) => new(a.Amount - b.Amount);
        public static Money operator *(Money a, Money b) => new(a.Amount * b.Amount);
        public static Money operator *(Money a, decimal times) => new(a.Amount * times);

        public static bool operator ==(Money a, Money b) => a.Amount == b.Amount;
        public static bool operator !=(Money a, Money b) => !(a == b);
        public static bool operator >(Money a, Money b) => a.Amount > b.Amount;
        public static bool operator <(Money a, Money b) => a.Amount < b.Amount;

        public int CompareTo(Money other) => Amount.CompareTo(other.Amount);
        public bool Equals(Money other) => this == other;
        public override bool Equals(object? obj) => obj is Money m && Equals(m);
        public override int GetHashCode() => Amount.GetHashCode();
        public override string ToString() => $"R {Amount:N2}";
    }
}
