namespace BookSystem.Domain;

/// <summary>
/// كود الصنف. بيتطبع (Trim) ويتحول لحروف كبيرة عشان المقارنة متبقاش حساسة لحالة الحروف،
/// والطول من 2 لـ50، والحروف والأرقام و - و _ بس.
/// </summary>
public readonly record struct ProductCode : IComparable<ProductCode>
{
    public const int MinLength = 2;
    public const int MaxLength = 50;

    public string Value { get; }

    private ProductCode(string value) => Value = value;

    public static ProductCode Create(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            throw new DomainException("كود الصنف مطلوب.");
        }

        string trimmed = raw.Trim();

        if (trimmed.Length < MinLength || trimmed.Length > MaxLength)
        {
            throw new DomainException($"كود الصنف لازم يكون بين {MinLength} و {MaxLength} حرف.");
        }

        foreach (char character in trimmed)
        {
            if (!char.IsLetterOrDigit(character) && character != '-' && character != '_')
            {
                throw new DomainException("كود الصنف بيقبل حروف وأرقام و - و _ بس.");
            }
        }

        return new ProductCode(trimmed.ToUpperInvariant());
    }

    public int CompareTo(ProductCode other) => string.CompareOrdinal(Value, other.Value);

    public override string ToString() => Value;
}
