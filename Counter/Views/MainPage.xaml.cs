using Counter.Models;
using Counter.Views;
using System.Collections.ObjectModel;
using System.Diagnostics.Metrics;

namespace Counter
{
    public partial class MainPage : ContentPage
    {

        private ObservableCollection<CounterModel> counters = new();
        public MainPage()
        {
            InitializeComponent();
            LoadCounters();
            MessagingCenter.Subscribe<AddFormPage, CounterModel>(this, "CounterAdded", async (sender, newCounter) =>
            {
                counters.Add(newCounter);
                await Shell.Current.GoToAsync(nameof(CounterPage), true, new Dictionary<string, object>
                {
                    { "CounterData", newCounter }
                });
            });
            MessagingCenter.Subscribe<CounterPage, CounterModel>(this, "CounterDeletedMessage", (sender, deletedCounter) =>
            {
                counters.Remove(deletedCounter);
            });
        }

        private async void OnCounterSelected(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is CounterModel selectedCounter)
            {
                await Shell.Current.GoToAsync(nameof(CounterPage), true, new Dictionary<string, object>
                {
                    { "CounterData", selectedCounter }
                });

                ((CollectionView)sender).SelectedItem = null;
            }
        }

        private async void OnAddCounterClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(AddFormPage), true);
        }

        private async void LoadCounters()
        {
            var countersFromDb = await App.Database.GetCounters();
            foreach (var counter in countersFromDb)
            {
                counters.Add(counter);
            }

            CounterList.ItemsSource = counters;
        }
    }
}
