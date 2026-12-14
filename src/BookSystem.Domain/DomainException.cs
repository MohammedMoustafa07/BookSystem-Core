namespace BookSystem.Domain;

/// <summary>خطأ في قاعدة عمل، مش خطأ تقني. بيتعرض للمستخدم برسالة مفهومة.</summary>
public sealed class DomainException : Exception
{
    public DomainException(string message) : base(message)
    {
    }
}
