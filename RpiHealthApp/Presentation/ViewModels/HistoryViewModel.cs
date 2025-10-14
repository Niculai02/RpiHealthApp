using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LiveChartsCore;
using LiveChartsCore.ConditionalDraw;
using LiveChartsCore.Defaults;
using LiveChartsCore.Kernel.Events;
using LiveChartsCore.Kernel.Sketches;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Drawing;
using LiveChartsCore.SkiaSharpView.Painting;
using Newtonsoft.Json.Linq;
using RpiHealthApp.Logic.Helpers;
using RpiHealthApp.Logic.Managers;
using RpiHealthApp.Logic.Models;
using RpiHealthApp.Presentation.Pages;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RpiHealthApp.Presentation.ViewModels
{
    public partial class HistoryViewModel : ObservableObject
    {
        private DatabaseService databaseService;

        private List<Records> records;

        [ObservableProperty]
        private List<string> dates = new List<string>();

        [ObservableProperty]
        private string selectedDate = String.Empty;

        private bool isDown = false;

        [ObservableProperty]
        private ISeries[] series = new ISeries[] { };

        [ObservableProperty]
        private Axis[] scrollableAxes = new Axis[] { };

        [ObservableProperty]
        private ISeries[] scrollbarSeries = new ISeries[] { };

        [ObservableProperty]
        private Axis[] invisibleX = new Axis[] { };

        [ObservableProperty]
        private Axis[] invisibleY = new Axis[] { };

        [ObservableProperty]
        private LiveChartsCore.Measure.Margin margin = new LiveChartsCore.Measure.Margin();

        [ObservableProperty]
        private RectangularSection[] thumbs = new RectangularSection[] { };

        [ObservableProperty]
        private int avgHr = 0;

        [ObservableProperty]
        private int avgSpo2 = 0;


        public HistoryViewModel(DatabaseService databaseService)
        {
            this.databaseService = databaseService;
            this.GetDates();
            this.InitializeChart(new List<int>() { 1, 2, 3, 45, 3, 2, 1 });
        }

        [RelayCommand]
        private async Task loadDates() 
        {
            await Task.Run(() =>
            {
                this.Dates = new List<string>();
                var entries = this.databaseService.GetEntries().Result;
                this.records = entries;

                foreach (var entry in entries)
                {
                    this.Dates.Add(entry.DateTime);
                }
            });
        }

        [RelayCommand]
        private async Task seeGraph()
        {

            if(this.SelectedDate != string.Empty)
            {
                Console.WriteLine(this.SelectedDate);

                var recordToDisplay = this.records.Where(x => x.DateTime == this.SelectedDate).LastOrDefault();
                this.AvgHr = recordToDisplay.AverageHeartRate;
                this.AvgSpo2 = recordToDisplay.AverageSpO2;

                var adcValuesToDisplay = Serializer.DeserializeList(recordToDisplay.SerializedValues);

                this.InitializeChart(adcValuesToDisplay);

                await Shell.Current.GoToAsync(nameof(RegularChartPage));
            }
            
        }
        public async void GetDates()
        {
            await this.loadDates();
        }

        [RelayCommand]
        public void ChartUpdated(ChartCommandArgs args)
        {
            var cartesianChart = (ICartesianChartView<SkiaSharpDrawingContext>)args.Chart;

            var x = cartesianChart.XAxes.First();
            var thumb = Thumbs[0];
            thumb.Xi = x.MinLimit;
            thumb.Xj = x.MaxLimit;
        }

        [RelayCommand]
        public void PointerDown(PointerCommandArgs args)
        {
            isDown = true;
        }

        [RelayCommand]
        public void PointerMove(PointerCommandArgs args)
        {
            if (!isDown) return;

            var chart = (ICartesianChartView<SkiaSharpDrawingContext>)args.Chart;
            var positionInData = chart.ScalePixelsToData(args.PointerPosition);

            var thumb = Thumbs[0];
            var currentRange = thumb.Xj - thumb.Xi;

            thumb.Xi = positionInData.X - currentRange / 2;
            thumb.Xj = positionInData.X + currentRange / 2;

            ScrollableAxes[0].MinLimit = thumb.Xi;
            ScrollableAxes[0].MaxLimit = thumb.Xj;
        }

        [RelayCommand]
        public void PointerUp(PointerCommandArgs args)
        {
            isDown = false;
        }

        private void InitializeChart(List<int> adcValues)
        {
            ObservableCollection<ObservablePoint> observableAdcValues = new ObservableCollection<ObservablePoint>();

            for (int i=0; i<adcValues.Count; i++)
            {
                observableAdcValues.Add(new ObservablePoint(i, adcValues[i]));
            }

            Series = new ISeries[]
                {
                    new LineSeries<ObservablePoint>
                    {
                        Values = observableAdcValues,
                        GeometryStroke = null,
                        GeometryFill = null,
                        DataPadding = new(0, 1),
                        Stroke = new SolidColorPaint(0xff903741, 3),
                        Fill = new SolidColorPaint(SKColors.FloralWhite)

                    }
                };

            ScrollbarSeries = new ISeries[]
                {
                    new LineSeries<ObservablePoint>
                    {
                        Values = observableAdcValues,
                        GeometryStroke = null,
                        GeometryFill = null,
                        DataPadding = new(0, 1),
                    }
                };

            ScrollableAxes = new[] { new Axis() };

            Thumbs = new[]
                {
                    new RectangularSection
                        {
                            Fill = new SolidColorPaint(new SKColor(167, 32, 44, 1))
                        }
                };

            InvisibleX = new[] { new Axis { IsVisible = false } };
            InvisibleY = new[] { new Axis { IsVisible = false } };

            var auto = LiveChartsCore.Measure.Margin.Auto;
            Margin = new(100, auto, 50, auto);
        }

    }
}
