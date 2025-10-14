using Shiny;
using Shiny.BluetoothLE;
using System.Diagnostics;
using System.Reactive.Linq;
using System.Threading;

namespace RpiHealthApp
{
    public partial class App : Application
    {
        private IBleManager bleManager;
        public App(IBleManager bleManager)
        {
            InitializeComponent();
            this.bleManager = bleManager;
            MainPage = new AppShell();
        }

        protected override async void OnStart()
        {
            var access = await bleManager.RequestAccess();
            if (access != AccessState.Available)
            {
                Console.WriteLine(
                    "BLE Access not available, please check your permissions and try again.");
            }

            var status = await Permissions.RequestAsync<Permissions.StorageRead>();
            Console.WriteLine($"Status read: {status}");
            var status2 = await Permissions.RequestAsync<Permissions.StorageWrite>();
            Console.WriteLine($"Status write: {status2}");
        }

    }
}
