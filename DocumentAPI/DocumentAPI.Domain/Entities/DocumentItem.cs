using DocumentAPI.Domain.Exceptions;

namespace DocumentAPI.Domain.Entities;

public class DocumentItem
{
    public Guid Id { get; private set; }
    public string ArticleName { get; private set; } = string.Empty;
    public decimal TaxRate { get; private set; }
    public decimal NetValue { get; private set; }

    private DocumentItem() { }

    public DocumentItem(string articleName, decimal taxRate, decimal netValue)
    {
        if (string.IsNullOrWhiteSpace(articleName))
            throw new DocumentItemEmptyNameException();

        Id = Guid.NewGuid();
        ArticleName = articleName;
        TaxRate = taxRate;
        NetValue = netValue;
    }

    internal void Update(string articleName, decimal taxRate, decimal netValue)
    {
        ArticleName = articleName;
        TaxRate = taxRate;
        NetValue = netValue;
    }
}
