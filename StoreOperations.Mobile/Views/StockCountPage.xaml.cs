using System.Globalization;
using Microsoft.Extensions.DependencyInjection;
using StoreOperations.Mobile.Models.Submissions;
using StoreOperations.Mobile.Services;

namespace StoreOperations.Mobile.Views;

public partial class StockCountPage : ContentPage
{
    private readonly DailySubmissionDraft _draft;
    private readonly StockCountSubmissionService _stockCountService;

    private bool _isSubmitting;
    private string _selectedCategory = "Caps";

    private readonly Dictionary<string, string> _quantities = new()
    {
        ["Caps"] = "",
        ["FullBottle500Ml"] = "",
        ["EmptyBottle500Ml"] = "",
        ["FullBottle1Litre"] = "",
        ["EmptyBottle1Litre"] = "",
        ["FullBottle5Litres"] = "",
        ["EmptyBottle5Litres"] = "",
        ["FullBottle10Litres"] = "",
        ["EmptyBottle10Litres"] = "",
        ["FullBottle20Litres"] = "",
        ["EmptyBottle20Litres"] = ""
    };

    private readonly Dictionary<string, Button> _tabs;

    private readonly Dictionary<string, string> _titles = new()
    {
        ["Caps"] = "Caps Count",
        ["FullBottle500Ml"] = "500 ml Full Bottles Count",
        ["EmptyBottle500Ml"] = "500 ml Empty Bottles Count",
        ["FullBottle1Litre"] = "1 Litre Full Bottles Count",
        ["EmptyBottle1Litre"] = "1 Litre Empty Bottles Count",
        ["FullBottle5Litres"] = "5 Litres Full Bottles Count",
        ["EmptyBottle5Litres"] = "5 Litres Empty Bottles Count",
        ["FullBottle10Litres"] = "10 Litres Full Bottles Count",
        ["EmptyBottle10Litres"] = "10 Litres Empty Bottles Count",
        ["FullBottle20Litres"] = "20 Litres Full Bottles Count",
        ["EmptyBottle20Litres"] = "20 Litres Empty Bottles Count"
    };

    public StockCountPage()
    {
        InitializeComponent();

        var services = Application.Current?
            .Handler?
            .MauiContext?
            .Services
            ?? throw new InvalidOperationException(
                "Application services are not available.");

        _draft = services.GetRequiredService<DailySubmissionDraft>();

        _stockCountService =
            services.GetRequiredService<StockCountSubmissionService>();

        _tabs = new Dictionary<string, Button>
        {
            ["Caps"] = CapsTab,
            ["FullBottle500Ml"] = Full500Tab,
            ["EmptyBottle500Ml"] = Empty500Tab,
            ["FullBottle1Litre"] = Full1LTab,
            ["EmptyBottle1Litre"] = Empty1LTab,
            ["FullBottle5Litres"] = Full5LTab,
            ["EmptyBottle5Litres"] = Empty5LTab,
            ["FullBottle10Litres"] = Full10LTab,
            ["EmptyBottle10Litres"] = Empty10LTab,
            ["FullBottle20Litres"] = Full20LTab,
            ["EmptyBottle20Litres"] = Empty20LTab
        };

        ShowTab("Caps");
    }

    private void ShowTab(string category)
    {
        _quantities[_selectedCategory] = QuantityEntry.Text ?? "";

        _selectedCategory = category;

        CategoryTitleLabel.Text = _titles[category];
        QuantityEntry.Text = _quantities[category];

        foreach (var item in _tabs)
            SetTabStyle(item.Value, item.Key == category);

        UpdateNextButton();
    }

    private static void SetTabStyle(Button button, bool selected)
    {
        button.BackgroundColor = selected
            ? Color.FromArgb("#2457C5")
            : Color.FromArgb("#E0E4EC");

        button.TextColor = selected
            ? Colors.White
            : Color.FromArgb("#172033");
    }

    private void OnCapsTabClicked(object? sender, EventArgs e)
        => ShowTab("Caps");

    private void OnFull500TabClicked(object? sender, EventArgs e)
        => ShowTab("FullBottle500Ml");

    private void OnEmpty500TabClicked(object? sender, EventArgs e)
        => ShowTab("EmptyBottle500Ml");

    private void OnFull1LTabClicked(object? sender, EventArgs e)
        => ShowTab("FullBottle1Litre");

    private void OnEmpty1LTabClicked(object? sender, EventArgs e)
        => ShowTab("EmptyBottle1Litre");

    private void OnFull5LTabClicked(object? sender, EventArgs e)
        => ShowTab("FullBottle5Litres");

    private void OnEmpty5LTabClicked(object? sender, EventArgs e)
        => ShowTab("EmptyBottle5Litres");

    private void OnFull10LTabClicked(object? sender, EventArgs e)
        => ShowTab("FullBottle10Litres");

    private void OnEmpty10LTabClicked(object? sender, EventArgs e)
        => ShowTab("EmptyBottle10Litres");

    private void OnFull20LTabClicked(object? sender, EventArgs e)
        => ShowTab("FullBottle20Litres");

    private void OnEmpty20LTabClicked(object? sender, EventArgs e)
        => ShowTab("EmptyBottle20Litres");

    private bool IsValidQuantity(string? value)
    {
        return decimal.TryParse(
                   value,
                   NumberStyles.Number,
                   CultureInfo.CurrentCulture,
                   out var quantity)
               && quantity >= 0
               && decimal.Round(quantity, 3) == quantity;
    }

    private bool IsAllStockCompleted()
    {
        _quantities[_selectedCategory] = QuantityEntry.Text ?? "";

        return _quantities.Values.All(IsValidQuantity);
    }

    private void UpdateNextButton()
    {
        NextButton.IsVisible = IsAllStockCompleted();
    }

    private async void OnNextClicked(object? sender, EventArgs e)
    {
        if (_isSubmitting)
            return;

        if (!_draft.ShopId.HasValue ||
            _draft.ShopId.Value == Guid.Empty)
        {
            await DisplayAlertAsync(
                "Shop Required",
                "No shop has been selected. Please select a shop first.",
                "OK");
            return;
        }

        if (!IsAllStockCompleted())
        {
            await DisplayAlertAsync(
                "Incomplete Stock Count",
                "Please enter a valid quantity for all eleven stock categories. Use zero where there is no stock.",
                "OK");
            return;
        }

        decimal Read(string key) =>
            decimal.Parse(
                _quantities[key],
                NumberStyles.Number,
                CultureInfo.CurrentCulture);

        var request = new StockCountSubmissionRequest
        {
            ShopId = _draft.ShopId.Value,
            CapsQuantity = Read("Caps"),

            FullBottle500MlQuantity = Read("FullBottle500Ml"),
            EmptyBottle500MlQuantity = Read("EmptyBottle500Ml"),

            FullBottle1LitreQuantity = Read("FullBottle1Litre"),
            EmptyBottle1LitreQuantity = Read("EmptyBottle1Litre"),

            FullBottle5LitresQuantity = Read("FullBottle5Litres"),
            EmptyBottle5LitresQuantity = Read("EmptyBottle5Litres"),

            FullBottle10LitresQuantity = Read("FullBottle10Litres"),
            EmptyBottle10LitresQuantity = Read("EmptyBottle10Litres"),

            FullBottle20LitresQuantity = Read("FullBottle20Litres"),
            EmptyBottle20LitresQuantity = Read("EmptyBottle20Litres")
        };

        try
        {
            _isSubmitting = true;
            NextButton.IsEnabled = false;
            NextButton.Text = "Submitting...";

            await _stockCountService.SubmitAsync(request);

            await DisplayAlertAsync(
                "Submission Successful",
                "The physical stock count has been recorded successfully.",
                "OK");

            await Shell.Current.GoToAsync("..");
        }
        catch (InvalidOperationException ex)
        {
            await DisplayAlertAsync(
                "Submission Failed",
                ex.Message,
                "OK");
        }
        catch (HttpRequestException)
        {
            await DisplayAlertAsync(
                "Connection Error",
                "Could not connect to the server. Check your connection and try again.",
                "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Error",
                $"An unexpected error occurred: {ex.Message}",
                "OK");
        }
        finally
        {
            _isSubmitting = false;
            NextButton.IsEnabled = true;
            NextButton.Text = "Submit Stock Count";
            UpdateNextButton();
        }
    }

    private void OnStockInputChanged(
        object? sender,
        TextChangedEventArgs e)
    {
        _quantities[_selectedCategory] = e.NewTextValue ?? "";
        UpdateNextButton();
    }
}
