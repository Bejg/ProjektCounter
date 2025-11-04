namespace Counter.Views;
using Counter.Models;

public partial class AddFormPage : ContentPage
{
    private string selectedColor;
    public AddFormPage()
	{
		InitializeComponent();
        var colors = new List<ColorItem>
        {
            new() { Name = "Szary", Hex = "#808080" },
            new() { Name = "Czerwony", Hex = "#FF0000" },
            new() { Name = "Zielony", Hex = "#00FF00" },
            new() { Name = "Niebieski", Hex = "#0000FF" },
            new() { Name = "Zolty", Hex = "#FFFF00" },
            new() { Name = "Fioletowy", Hex = "#800080" }
        };

        ColorPicker.ItemsSource = colors;
        ColorPicker.ItemDisplayBinding = new Binding("Name");
        ColorPicker.SelectedItem = colors[0];
        selectedColor = colors[0].Hex;
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        string title = TitleEntry.Text?.Trim();
        string valueText = ValueEntry.Text?.Trim();

        if (string.IsNullOrEmpty(title))
        {
            await DisplayAlert("Błąd", "Podaj nazwę licznika.", "OK");
            return;
        }

        if (!int.TryParse(valueText, out int value))
        {
            value = 0;
        }

        var newCounter = new CounterModel
        {
            Title = title,
            Value = value,
            Color = selectedColor
        };
        await App.Database.SaveCounter(newCounter);
        await Shell.Current.GoToAsync("..", true);
        MessagingCenter.Send(this, "CounterAdded", newCounter);
    }

    private void OnColorPickerChanged(object sender, EventArgs e)
    {
        if (ColorPicker.SelectedItem is ColorItem selected)
        {
            selectedColor = selected.Hex;
            HexEntry.Text = selectedColor;
            UpdateColorPreview();
        }
    }

    private void OnHexEntryChanged(object sender, TextChangedEventArgs e)
    {
        if (!string.IsNullOrEmpty(HexEntry.Text) && HexEntry.Text.StartsWith("#") &&
        (HexEntry.Text.Length == 7 || HexEntry.Text.Length == 9))
        {
            selectedColor = HexEntry.Text;
            UpdateColorPreview();

            var match = ((List<ColorItem>)ColorPicker.ItemsSource).FirstOrDefault(c => c.Hex.Equals(selectedColor, StringComparison.OrdinalIgnoreCase));

            if (match != null)
            {
                ColorPicker.SelectedItem = match;
            }
            else
            {
                ColorPicker.SelectedItem = null;
            }
        }
    }

    private void UpdateColorPreview()
    {
        try
        {
            ColorPreview.BackgroundColor = Color.FromArgb(selectedColor);
        }
        catch
        {
            ColorPreview.BackgroundColor = Colors.Gray;
        }
    }
}