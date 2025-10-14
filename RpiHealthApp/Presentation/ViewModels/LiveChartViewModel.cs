using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LiveChartsCore;
using LiveChartsCore.Defaults;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using RpiHealthApp.Logic.Managers;
using RpiHealthApp.Presentation.Pages;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.Serialization;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace RpiHealthApp.Presentation.ViewModels
{
    public partial class LiveChartViewModel : ObservableObject
    {
        private DataCollecterService dataCollecterService;
        private readonly List<DateTimePoint> values = new();
        private readonly DateTimeAxis customAxis;

        public ObservableCollection<ISeries> Series { get; set; }
        public Axis[] XAxes { get; set; }
        public object Sync { get; } = new object();

        [ObservableProperty]
        private int heartRate = 0;
        
        [ObservableProperty]
        private int spo2 = 0;

        public LiveChartViewModel(DataCollecterService dataCollecterService) 
        {
            this.dataCollecterService = dataCollecterService;

            Series = new ObservableCollection<ISeries>()
            {
                new LineSeries<DateTimePoint>
                    {
                        Values = values,
                        GeometryFill = null,
                        GeometryStroke = null,
                        Stroke = new SolidColorPaint(0xff903741, 3),
                        Fill = new SolidColorPaint(SKColors.FloralWhite)
                    }
            };

            customAxis = new DateTimeAxis(TimeSpan.FromSeconds(1), Formatter)
            {
                CustomSeparators = GetSeparators(),
                AnimationsSpeed = TimeSpan.FromMilliseconds(0),
                SeparatorsPaint = new SolidColorPaint(SKColors.Black.WithAlpha(100))
            };

            XAxes = new Axis[] {customAxis};

            this.attachToEvents();
        }

        [RelayCommand]
        private void startMonitoring()
        {
            this.dataCollecterService.StartSendingData();
        }

        [RelayCommand]
        private async Task stopMonitoring()
        {
            this.dataCollecterService.StopSendingData();

        }

        private void attachToEvents()
        {
            this.dataCollecterService.NewData += DataCollecterService_NewData;
        }

        private void DisplayData(List<int> data)
        {
            lock (Sync)
            {
                foreach (int adc in data)
                {
                    values.Add(new DateTimePoint(DateTime.Now, adc));
                }

                if (values.Count > 160)
                {
                    values.RemoveRange(0, 10);
                }
                customAxis.CustomSeparators = GetSeparators();
            }
        }

        private async void DataCollecterService_NewData(object? sender, List<int> e)
        {
            //de vz cum merge si scos async si await
            await Task.Run(() =>
            {
                this.HeartRate = e[0];
                this.Spo2 = e[1];
                for(int i=0; i<9; i++)
                {
                    System.Threading.Thread.Sleep(100);
                    values.Add(new DateTimePoint(DateTime.Now, e[4 * i + 2]));
                    values.Add(new DateTimePoint(DateTime.Now, e[4 * i + 3]));
                    values.Add(new DateTimePoint(DateTime.Now, e[4 * i + 4]));
                    values.Add(new DateTimePoint(DateTime.Now, e[4 * i + 5]));
                }

                if (values.Count > 160)
                {
                    //values = values.TakeLast(160);
                    values.RemoveRange(0, values.Count - 160);
                }
                customAxis.CustomSeparators = GetSeparators();
            });
        }

        private double[] GetSeparators()
        {
            var now = DateTime.Now;

            return new double[]
            {
            now.Ticks
            };
        }

        private static string Formatter(DateTime date)
        {
            var secsAgo = (DateTime.Now - date).TotalSeconds;

            return secsAgo < 1
                ? "now"
                : $"{secsAgo:N0}s ago";
        }
    }
}
