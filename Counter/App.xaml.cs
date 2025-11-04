using Counter.Data;

namespace Counter
{
    public partial class App : Application
    {
        public static TxtDatabase Database { get; private set; }
        public App()
        {
            InitializeComponent();
            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "counters.txt");
            Database = new TxtDatabase(dbPath);
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}