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

                AddProduct(record, "Full 500ml", record.FullBottle500MlQuantity,
                    record.FullBottle500MlBatchNumber, record.FullBottle500MlBuyingPrice,
                    record.FullBottle500MlSellingPrice);

                AddProduct(record, "Empty 500ml", record.EmptyBottle500MlQuantity,
                    record.EmptyBottle500MlBatchNumber, record.EmptyBottle500MlBuyingPrice,
                    record.EmptyBottle500MlSellingPrice);

                AddProduct(record, "Full 1 litre", record.FullBottle1LitreQuantity,
                    record.FullBottle1LitreBatchNumber, record.FullBottle1LitreBuyingPrice,
                    record.FullBottle1LitreSellingPrice);

                AddProduct(record, "Empty 1 litre", record.EmptyBottle1LitreQuantity,
                    record.EmptyBottle1LitreBatchNumber, record.EmptyBottle1LitreBuyingPrice,
                    record.EmptyBottle1LitreSellingPrice);

                AddProduct(record, "Full 5 litres", record.FullBottle5LitresQuantity,
                    record.FullBottle5LitresBatchNumber, record.FullBottle5LitresBuyingPrice,
                    record.FullBottle5LitresSellingPrice);

                AddProduct(record, "Empty 5 litres", record.EmptyBottle5LitresQuantity,
                    record.EmptyBottle5LitresBatchNumber, record.EmptyBottle5LitresBuyingPrice,
                    record.EmptyBottle5LitresSellingPrice);

                AddProduct(record, "Full 10 litres", record.FullBottle10LitresQuantity,
                    record.FullBottle10LitresBatchNumber, record.FullBottle10LitresBuyingPrice,
                    record.FullBottle10LitresSellingPrice);

                AddProduct(record, "Empty 10 litres", record.EmptyBottle10LitresQuantity,
                    record.EmptyBottle10LitresBatchNumber, record.EmptyBottle10LitresBuyingPrice,
                    record.EmptyBottle10LitresSellingPrice);

                AddProduct(record, "Full 20 litres", record.FullBottle20LitresQuantity,
                    record.FullBottle20LitresBatchNumber, record.FullBottle20LitresBuyingPrice,
                    record.FullBottle20LitresSellingPrice);

                AddProduct(record, "Empty 20 litres", record.EmptyBottle20LitresQuantity,
                    record.EmptyBottle20LitresBatchNumber, record.EmptyBottle20LitresBuyingPrice,
                    record.EmptyBottle20LitresSellingPrice);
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
                FullBottle500MlBuyingPrice: item.ProductName == "Full 500ml" ? buyingPrice : null,
                FullBottle500MlSellingPrice: item.ProductName == "Full 500ml" ? sellingPrice : null,
                EmptyBottle500MlBuyingPrice: item.ProductName == "Empty 500ml" ? buyingPrice : null,
                EmptyBottle500MlSellingPrice: item.ProductName == "Empty 500ml" ? sellingPrice : null,
                FullBottle1LitreBuyingPrice: item.ProductName == "Full 1 litre" ? buyingPrice : null,
                FullBottle1LitreSellingPrice: item.ProductName == "Full 1 litre" ? sellingPrice : null,
                EmptyBottle1LitreBuyingPrice: item.ProductName == "Empty 1 litre" ? buyingPrice : null,
                EmptyBottle1LitreSellingPrice: item.ProductName == "Empty 1 litre" ? sellingPrice : null,
                FullBottle5LitresBuyingPrice: item.ProductName == "Full 5 litres" ? buyingPrice : null,
                FullBottle5LitresSellingPrice: item.ProductName == "Full 5 litres" ? sellingPrice : null,
                EmptyBottle5LitresBuyingPrice: item.ProductName == "Empty 5 litres" ? buyingPrice : null,
                EmptyBottle5LitresSellingPrice: item.ProductName == "Empty 5 litres" ? sellingPrice : null,
                FullBottle10LitresBuyingPrice: item.ProductName == "Full 10 litres" ? buyingPrice : null,
                FullBottle10LitresSellingPrice: item.ProductName == "Full 10 litres" ? sellingPrice : null,
                EmptyBottle10LitresBuyingPrice: item.ProductName == "Empty 10 litres" ? buyingPrice : null,
                EmptyBottle10LitresSellingPrice: item.ProductName == "Empty 10 litres" ? sellingPrice : null,
                FullBottle20LitresBuyingPrice: item.ProductName == "Full 20 litres" ? buyingPrice : null,
                FullBottle20LitresSellingPrice: item.ProductName == "Full 20 litres" ? sellingPrice : null,
                EmptyBottle20LitresBuyingPrice: item.ProductName == "Empty 20 litres" ? buyingPrice : null,
                EmptyBottle20LitresSellingPrice: item.ProductName == "Empty 20 litres" ? sellingPrice : null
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
