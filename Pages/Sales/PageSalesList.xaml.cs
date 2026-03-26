using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.ComponentModel;
using System.Windows.Media;

namespace intfc.Pages.Sales
{
    public class T_СompletedPurchasesListWithTotal
    {
        public int PK_Purchase_ID { get; set; }
        public bool Extended_Warranty { get; set; }
        public DateTime Date_Of_Purchase { get; set; }
        public string StatusName { get; set; }
        public int PositionsCount { get; set; }
        public decimal TotalAmount { get; set; }
    }

    public partial class PageSalesList : Page
    {
        private List<T_СompletedPurchasesListWithTotal> _allPurchases;
        private ICollectionView _view;
        private int _currentSortIndex = 0;

        public PageSalesList()
        {
            InitializeComponent();
            Loaded += PageSalesList_Loaded;
        }

        private void PageSalesList_Loaded(object sender, RoutedEventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                var dbContext = Classes.ClassContext.GetContext();

                var rawData = (from completedPurchase in dbContext.T_СompletedPurchasesList
                               join purchaseProduct in dbContext.T_Purche_Products
                                   on completedPurchase.PK_Purchase_ID equals purchaseProduct.FK_Purche
                               join product in dbContext.T_ProductList
                                   on purchaseProduct.FK_Purche_Product equals product.PK_Product_ID
                               join status in dbContext.T_PurcheStatus
                                   on completedPurchase.FK_Rurche_Status equals status.PK_Status_ID
                               select new
                               {
                                   completedPurchase.PK_Purchase_ID,
                                   completedPurchase.Extended_Warranty,
                                   completedPurchase.Date_Of_Purchase,
                                   status.Status_Name,
                                   Price = product.Price,
                                   Quantity = purchaseProduct.Quantity
                               }).ToList();

                _allPurchases = rawData
                    .GroupBy(x => new
                    {
                        x.PK_Purchase_ID,
                        x.Extended_Warranty,
                        x.Date_Of_Purchase,
                        x.Status_Name
                    })
                    .Select(g => new T_СompletedPurchasesListWithTotal
                    {
                        PK_Purchase_ID = g.Key.PK_Purchase_ID,
                        Extended_Warranty = g.Key.Extended_Warranty,
                        Date_Of_Purchase = g.Key.Date_Of_Purchase,
                        StatusName = g.Key.Status_Name,
                        TotalAmount = g.Sum(x => (x.Price ?? 0m) * (decimal)(x.Quantity ?? 0)),
                        PositionsCount = g.Count()
                    })
                    .ToList();

                _view = CollectionViewSource.GetDefaultView(_allPurchases);
                _view.Filter = PurchaseFilter;

                LV.ItemsSource = _view;

                if (sortComboBox != null)
                    SortComboBox_SelectionChanged(sortComboBox, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool PurchaseFilter(object item)
        {
            string searchText = GetCleanSearchText();
            if (string.IsNullOrWhiteSpace(searchText))
                return true;

            var purchase = item as T_СompletedPurchasesListWithTotal;
            if (purchase == null) return false;

            return purchase.PK_Purchase_ID.ToString().IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                   purchase.Extended_Warranty.ToString().IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                   purchase.Date_Of_Purchase.ToString("dd.MM.yyyy").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                   (purchase.StatusName != null && purchase.StatusName.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0) ||
                   purchase.PositionsCount.ToString().IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                   purchase.TotalAmount.ToString("N0").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private string GetCleanSearchText()
        {
            if (searchTextBox == null || searchTextBox.Text == "Поиск...")
                return "";
            return searchTextBox.Text.Trim();
        }

        private void SearchTextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            TextBox textBox = sender as TextBox;
            if (textBox != null && textBox.Text == "Поиск...")
            {
                textBox.Text = "";
                textBox.Foreground = Brushes.Black;
            }
        }

        private void SearchTextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            TextBox textBox = sender as TextBox;
            if (textBox != null && string.IsNullOrWhiteSpace(textBox.Text))
            {
                textBox.Text = "Поиск...";
                textBox.Foreground = Brushes.Gray;
            }
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            TextBox textBox = sender as TextBox;
            if (textBox == null) return;

            if (textBox.Text != "Поиск...")
            {
                textBox.Foreground = Brushes.Black;
            }

            _view?.Refresh();
        }

        private void SortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ComboBox comboBox = sender as ComboBox;
            if (comboBox == null || _view == null) return;

            int newSortIndex = comboBox.SelectedIndex;
            if (newSortIndex == _currentSortIndex)
                return;

            _currentSortIndex = newSortIndex;
            _view.SortDescriptions.Clear();

            switch (newSortIndex)
            {
                case 0:
                    _view.SortDescriptions.Add(new SortDescription("Date_Of_Purchase", ListSortDirection.Descending));
                    break;
                case 1:
                    _view.SortDescriptions.Add(new SortDescription("PK_Purchase_ID", ListSortDirection.Descending));
                    break;
                case 2:
                    _view.SortDescriptions.Add(new SortDescription("TotalAmount", ListSortDirection.Descending));
                    break;
                case 3:
                    _view.SortDescriptions.Add(new SortDescription("PositionsCount", ListSortDirection.Descending));
                    break;
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Classes.AppFrame.frameMain.Navigate(new Pages.Sales.PageSales());
        }
    }
}