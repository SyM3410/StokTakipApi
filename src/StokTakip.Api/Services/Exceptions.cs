namespace StokTakip.Api.Services;

// Kayıt bulunamadığında fırlatılır -> 404
public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message) { }
}

// İş kuralı ihlal edildiğinde fırlatılır (ör. stok eksiye düşemez) -> 409
public class BusinessRuleException : Exception
{
    public BusinessRuleException(string message) : base(message) { }
}
