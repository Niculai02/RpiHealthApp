using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RpiHealthApp.Logic.Managers
{
    public class DataCollecterService
    {
        private RpiDevice rpiDevice;

        public event EventHandler<List<int>> NewData;

        public DataCollecterService(RpiDevice rpiDevice) 
        {
            this.rpiDevice = rpiDevice;
            this.attachToEvents();
        }

        public void StartSendingData()
        {
            this.rpiDevice.FindCharacteristicAndSubscribe();
        }

        public void StopSendingData()
        {
            this.rpiDevice.Unsubscribe();
        }

        private void attachToEvents()
        {
            this.rpiDevice.NewData += RpiDevice_NewData;
        }

        private void RpiDevice_NewData(object? sender, List<int> e)
        {
            this.NewData.Invoke(this, e);
        }
    }
}
