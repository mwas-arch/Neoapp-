using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StoreOperations.Admin.Models;
using StoreOperations.Admin.Services;

namespace StoreOperations.Admin.ViewModels.Dashboard;

public partial class StockReplenishmentViewModel : ObservableObject
{
    private readonly StockReplenishmentService _service;

    public ObservableCollection<StockReplenishmentPriceItemViewModel> PendingItems
        { get; } = new();

    public ObservableCollection<StockReplenishmentPriceItemViewModel> PricedItems
        { get; } = new();

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private string statusMessage = string.Empty;

    public StockReplenishmentViewModel(StockReplenishmentService service)
    {
        _service = service;
    }

    [RelayCommand]
    private async Task LoadRecordsAsync()
    {
        if (IsBusy)
            return;

        try
        {
            IsBusy = true;
            StatusMessage = "Loading replenishment prices...";

            var records = await _service.GetRecordsAsync();

            PendingItems.Clear();
            PricedItems.Clear();

            foreach (var record in records)
            {
                AddProduct(record, "Caps", record.CapsQuantity,
                    record.CapsBatchNumber, record.CapsBuyingPrice,
                    record.CapsSellingPrice);

                AddProduct(record, "Bottled Water", record.BottledWaterQuantity,
                    record.BottledWaterBatchNumber, record.BottledWaterBuyingPrice,
                    record.BottledWaterSellingPrice);

                AddProduct(record, "Empty Bottles", record.EmptyBottlesQuantity,
                    record.EmptyBottlesBatchNumber, record.EmptyBottlesBuyingPrice,
                    record.EmptyBottlesSellingPrice);
            }

            StatusMessage =
                $"{PendingItems.Count} product(s) awaiting prices; " +
                $"{PricedItems.Count} product(s) with saved prices.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Unable to load replenishments: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void AddProduct(
        StockReplenishmentDto record,
        string productName,
        decimal quantity,
        string? batchNumber,
        decimal? buyingPrice,
        decimal? sellingPrice)
    {
        if (quantity <= 0)
            return;

        var item = new StockReplenishmentPriceItemViewModel(
            record.Id,
            record.ShopName,
            record.SubmittedBy,
            record.SubmittedAtUtc,
            productName,
            quantity,
            batchNumber,
            buyingPrice,
            sellingPrice,
            SaveProductPricesAsync);

        if (buyingPrice.HasValue && sellingPrice.HasValue)
            PricedItems.Add(item);
        else
            PendingItems.Add(item);
    }

    private async Task SaveProductPricesAsync(
        StockReplenishmentPriceItemViewModel item)
    {
        if (item.IsSaving)
            return;

        if (!TryParsePrice(item.BuyingPriceText, out var buyingPrice))
        {
            StatusMessage = $"Enter a valid buying price for {item.ProductName}.";
            return;
        }

        if (!TryParsePrice(item.SellingPriceText, out var sellingPrice))
        {
            StatusMessage = $"Enter a valid selling price for {item.ProductName}.";
            return;
        }

        if (buyingPrice < 0 || sellingPrice < 0)
        {
            StatusMessage = "Prices cannot be negative.";
            return;
        }

        try
        {
            item.IsSaving = true;
            StatusMessage = $"Saving prices for {item.ProductName}...";

            var request = new UpdateStockReplenishmentPricesRequest(
                CapsBuyingPrice: item.ProductName == "Caps" ? buyingPrice : null,
                CapsSellingPrice: item.ProductName == "Caps" ? sellingPrice : null,
                BottledWaterBuyingPrice:
                    item.ProductName == "Bottled Water" ? buyingPrice : null,
                BottledWaterSellingPrice:
                    item.ProductName == "Bottled Water" ? sellingPrice : null,
                EmptyBottlesBuyingPrice:
                    item.ProductName == "Empty Bottles" ? buyingPrice : null,
                EmptyBottlesSellingPrice:
                    item.ProductName == "Empty Bottles" ? sellingPrice : null
            );

            // The API updates only prices on the existing replenishment record.
            await _service.SavePricesAsync(item.RecordId, request);

            item.SetSavedPrices(buyingPrice, sellingPrice);

            if (PendingItems.Remove(item))
                PricedItems.Add(item);

            StatusMessage = $"Buying and selling prices saved for {item.ProductName}.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Unable to save prices: {ex.Message}";
        }
        finally
        {
            item.IsSaving = false;
        }
    }

    private static bool TryParsePrice(string value, out decimal price)
    {
        return decimal.TryParse(
            value,
            NumberStyles.Number,
            CultureInfo.CurrentCulture,
            out price);
    }
}

public partial class StockReplenishmentPriceItemViewModel : ObservableObject
{
    private readonly Func<StockReplenishmentPriceItemViewModel, Task> _saveAction;

    public Guid RecordId { get; }
    public string ShopName { get; }
    public string SubmittedBy { get; }
    public DateTime SubmittedAtUtc { get; }
    public string ProductName { get; }
    public decimal Quantity { get; }
    public string? BatchNumber { get; }

    [ObservableProperty]
    private string buyingPriceText = string.Empty;

    [ObservableProperty]
    private string sellingPriceText = string.Empty;

    [ObservableProperty]
    private bool isSaving;

    public string SubmittedAtDisplay =>
        SubmittedAtUtc.ToLocalTime().ToString("dd MMM yyyy, HH:mm");

    public StockReplenishmentPriceItemViewModel(
        Guid recordId,
        string shopName,
        string submittedBy,
        DateTime submittedAtUtc,
        string productName,
        decimal quantity,
        string? batchNumber,
        decimal? buyingPrice,
        decimal? sellingPrice,
        Func<StockReplenishmentPriceItemViewModel, Task> saveAction)
    {
        RecordId = recordId;
        ShopName = shopName;
        SubmittedBy = submittedBy;
        SubmittedAtUtc = submittedAtUtc;
        ProductName = productName;
        Quantity = quantity;
        BatchNumber = batchNumber;
        _saveAction = saveAction;

        SetSavedPrices(buyingPrice, sellingPrice);
    }

    public void SetSavedPrices(decimal? buyingPrice, decimal? sellingPrice)
    {
        BuyingPriceText = buyingPrice?.ToString(CultureInfo.CurrentCulture)
            ?? string.Empty;

        SellingPriceText = sellingPrice?.ToString(CultureInfo.CurrentCulture)
            ?? string.Empty;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        await _saveAction(this);
    }
}
