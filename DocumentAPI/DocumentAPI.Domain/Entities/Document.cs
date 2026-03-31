using DocumentAPI.Domain.Enums;
using DocumentAPI.Domain.Exceptions;

namespace DocumentAPI.Domain.Entities;

public class Document
{
    private readonly List<DocumentItem> _items = new();

    public Guid Id { get; private set; }
    public string DescriptiveNo { get; private set; } = string.Empty;
    public DocumentKind Kind { get; private set; }
    public DateTime Created { get; private set; }
    public DateTime? LastIntegrated { get; private set; }
    public long RowVersion { get; private set; } = 1;

    public IReadOnlyCollection<DocumentItem> Items => _items.AsReadOnly();

    private Document() { }

    public Document(string descriptiveNo, DocumentKind kind)
    {
        if (string.IsNullOrWhiteSpace(descriptiveNo))
            throw new DescriptiveNoRequiredException();

        Id = Guid.NewGuid();
        DescriptiveNo = descriptiveNo;
        Kind = kind;
        Created = DateTime.UtcNow;
    }

    public void AddItem(string articleName, decimal taxRate, decimal netValue)
    {
        EnsureNotIntegrated();
        ValidateItemValue(netValue, taxRate);

        _items.Add(new DocumentItem(articleName, taxRate, netValue));
    }

    public void UpdateItem(Guid itemId, string articleName, decimal taxRate, decimal netValue)
    {
        EnsureNotIntegrated();
        ValidateItemValue(netValue, taxRate);

        var item = _items.FirstOrDefault(i => i.Id == itemId)
            ?? throw new DocumentItemNotFoundException(itemId);

        item.Update(articleName, taxRate, netValue);
    }

    public void RemoveItem(Guid itemId)
    {
        EnsureNotIntegrated();
        
        var item = _items.FirstOrDefault(i => i.Id == itemId);
        if (item != null)
        {
            _items.Remove(item);
        }
    }

    public void Validate()
    {
        if (!_items.Any())
            throw new DocumentMissingItemsException();
    }

    public void MarkAsIntegrated()
    {
        LastIntegrated = DateTime.UtcNow;
        IncrementVersion();
    }

    public bool IsIntegrated => LastIntegrated.HasValue;

    private void EnsureNotIntegrated()
    {
        if (IsIntegrated)
            throw new DocumentIntegratedException();
    }

    private void ValidateItemValue(decimal netValue, decimal taxRate)
    {
        if (taxRate < 0)
            throw new InvalidTaxRateException();

        if (Kind == DocumentKind.Return && netValue >= 0)
            throw new NegativeNetValueRequiredException();
        
        if ((Kind == DocumentKind.Invoice || Kind == DocumentKind.Receipt) && netValue <= 0)
            throw new PositiveNetValueRequiredException();
    }

    public void IncrementVersion()
    {
        RowVersion++;
    }
}
