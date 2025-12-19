namespace QuotationService.Application.Exceptions;

public class QuotationNotFoundException : Exception
{
    public QuotationNotFoundException(string id)
        : base($"Quotation with id {id} not found")
    {
    }
}