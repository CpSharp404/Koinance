using SecondWPFProject.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace SecondWPFProject
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public ObservableCollection<CoinData> Coins { get; set; } = new();
        public ICollectionView CoinsView { get; set; }
        private Func<CoinData, bool> _categoryFilter = c => true;

        public MainWindow()
        {
            CoinsView = CollectionViewSource.GetDefaultView(Coins);
            InitializeComponent();
            Loaded += MainWindow_Loaded;
            this.DataContext = this;

        }
        private void AllButton_Checked(object sender, RoutedEventArgs e) => ShowAll();
        private void GainersButton_Checked(object sender, RoutedEventArgs e) => ShowGainers();
        private void LosersButton_Checked(object sender, RoutedEventArgs e) => ShowLosers();
        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilter();
        }
        private void ShowAll()
        {
            _categoryFilter = c => true;
            CoinsView.SortDescriptions.Clear();
            CoinsView.SortDescriptions.Add(new SortDescription("Volume", ListSortDirection.Descending));
            ApplyFilter();
        }

        private void ShowGainers()
        {
            _categoryFilter = c => c.PriceChange > 0;
            CoinsView.SortDescriptions.Clear();
            CoinsView.SortDescriptions.Add(new SortDescription("PriceChange", ListSortDirection.Descending));
            ApplyFilter();
        }

        private void ShowLosers()
        {
            _categoryFilter = c => c.PriceChange < 0;
            CoinsView.SortDescriptions.Clear();
            CoinsView.SortDescriptions.Add(new SortDescription("PriceChange", ListSortDirection.Ascending));
            ApplyFilter();
        }
        private void ApplyFilter()
        {
            string searchText = SearchBox.Text.Trim();

            CoinsView.Filter = item =>
            {
                CoinData coin = (CoinData)item;
                bool matchesCategory = _categoryFilter(coin);
                bool matchesSearch = string.IsNullOrEmpty(searchText) ||
                                      (coin.Symbol != null && coin.Symbol.Contains(searchText, StringComparison.OrdinalIgnoreCase));
                return matchesCategory && matchesSearch;
            };
        }

        private void Background_MouseDown(object sender, MouseButtonEventArgs e)
        {
            Keyboard.ClearFocus();
        }
        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            BinanceWSService socketService = new BinanceWSService();
            BinanceService service = new BinanceService();
            List<CoinData> coinList = await service.GetData();

            foreach (var coin in coinList)
            {
                Coins.Add(coin);
            }

            await socketService.ConnectToWSS(Coins);
        }
    }
}