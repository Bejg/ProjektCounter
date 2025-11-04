using Counter.Models;
namespace Counter.Views;

[QueryProperty(nameof(CounterData), "CounterData")]
public partial class CounterPage : ContentPage
{
    private CounterModel counter;
    private CounterView counterView;

    public CounterModel CounterData
    {
        get => counter;
        set
        {
            counter = value;
            Title = counter.Title;
            counterView = new CounterView(counter);
            counterPageContainer.Content = counterView;
        }
    }

    public CounterPage()
    {
        InitializeComponent();
    }

    protected override async void OnDisappearing()
    {
        base.OnDisappearing();
        if (counter != null)
        {
            await App.Database.SaveCounter(counter);
        }
    }

    private async void OnResetClicked(object sender, EventArgs e)
    {
        bool confirm = await DisplayAlert("Reset", $"Zresetować licznik „{counter.Title}” do wartości początkowej?", "Tak", "Nie");
        if (!confirm)
            return;
        counter.Reset();
        await App.Database.SaveCounter(counter);
        counterView.UpdateCounter();
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        bool confirm = await DisplayAlert("Usuń", $"Usunąć licznik '{counter.Title}'?", "Tak", "Nie");
        if (confirm)
        {
            await App.Database.DeleteCounter(counter);
            MessagingCenter.Send(this, "CounterDeletedMessage", counter);
            await Shell.Current.GoToAsync("..", true);
        }
    }
}
