using BTCN.Services.Statistics;
using BTCN.ViewModels;
using Microsoft.UI.Xaml.Controls;
using System.Collections.Specialized;
using System.Linq;

namespace BTCN.Views.Controls
{
    public sealed partial class DashboardView : UserControl
    {
        public DashboardViewModel ViewModel { get; }

        public DashboardView()
        {
            InitializeComponent();
            ViewModel = App.GetService<DashboardViewModel>();
            DataContext = ViewModel;
            
            // Subscribe to collection changes
            ViewModel.ShapeTypeStatistics.CollectionChanged += ShapeTypeStatistics_CollectionChanged;
            ViewModel.PopularTemplates.CollectionChanged += PopularTemplates_CollectionChanged;
            
            // Auto-load data when control becomes visible
            Loaded += DashboardView_Loaded;
        }

        private async void DashboardView_Loaded(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            // Load statistics when view becomes visible
            await ViewModel.LoadStatisticsCommand.ExecuteAsync(null);
        }

        private void ShapeTypeStatistics_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            // Update pie chart when data changes
            UpdateShapePieChart();
        }

        private void PopularTemplates_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            // Update bar chart when data changes
            UpdateTemplateBarChart();
        }

        private void UpdateShapePieChart()
        {
            if (ViewModel.ShapeTypeStatistics.Any())
            {
                var chartData = ViewModel.ShapeTypeStatistics
                    .Select(s => new ChartDataItem
                    {
                        Label = s.ShapeType,
                        Value = s.Count
                    })
                    .ToList();

                ShapePieChart.SetData(chartData);
            }
        }

        private void UpdateTemplateBarChart()
        {
            if (ViewModel.PopularTemplates.Any())
            {
                var chartData = ViewModel.PopularTemplates
                    .Select(t => new ChartDataItem
                    {
                        Label = t.TemplateName,
                        Value = t.UsageCount
                    })
                    .ToList();

                TemplateBarChart.SetData(chartData);
            }
        }
    }
}

