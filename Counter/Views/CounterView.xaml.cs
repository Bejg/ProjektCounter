using Counter.Models;

namespace Counter.Views;

public partial class CounterView : ContentView
{
    private CounterModel counter;

    public CounterView(CounterModel counter)
    {
        InitializeComponent();
        this.counter = counter;

        try
        {
            CounterLabel.BackgroundColor = Color.FromArgb(counter.Color);
        }
        catch
        {
            CounterLabel.BackgroundColor = Colors.Gray;
        }

        UpdateCounter();
    }

    private void OnAddClicked(object sender, EventArgs e)
    {
        counter.Value++;
        UpdateCounter();
    }

    private void OnSubtractClicked(object sender, EventArgs e)
    {
        counter.Value--;
        UpdateCounter();
    }

    public void UpdateCounter()
    {
        CounterLabel.Text = counter.Value.ToString();
    }
}
