using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System;
using System.Collections.Generic;
using System.Data.Entity.Migrations;
using System.Linq;
using System.Text;
using System.Windows;

namespace gg.Windows
{
    /// <summary>
    /// Логика взаимодействия для ProductOrderWindow.xaml
    /// </summary>
    public partial class ProductOrderWindow : Window
    {
        private bool _isShowingProduct = true;

        private string[] sortings = new string[]
        {
            "По умолчанию",
            "По убыванию",
            "По возрастанию"
        };

        private string[] filterts = new string[]
        {
            "Все диапазоны",
            "0 - 10,99",
            "11 - 14,99",
            "15 и более"
        };
        public ProductOrderWindow()
        {
            InitializeComponent();
            LoadProducts();
        }

        public ProductOrderWindow(User user)
        {
            InitializeComponent();
            LoadProducts();
            LoadOrders();
            LoadUI();
            LoadComboboxes();
        }

        private void LoadComboboxes()
        {
            cmbSort.ItemsSource = sortings;
            cmbSort.SelectedIndex = 0;
            
            cmbFilter.ItemsSource = filterts;
            cmbFilter.SelectedIndex = 0;
        }

        private void LoadUI()
        {
            svOrders.Visibility = Visibility.Collapsed;

            var user = Core._currentUser;

            tbFullName.Text = user.fullName;

            if(user.roleId == 3)
            {
                return;
            }

            spAdminPanel.Visibility = Visibility.Visible;

            if(user.roleId == 1)
            {
                btnCreate.Visibility = Visibility.Visible;
            }
        }

        private void LoadOrders()
        {
            icOrders.ItemsSource = Core.GetContext().Order.ToList();
        }

        private void LoadProducts()
        {
            icProducts.ItemsSource = Core.GetContext().Product.ToList();
        }

        

        private void btnCreate_Click(object sender, RoutedEventArgs e)
        {
            if (Core._currentUser.roleId != 1)
            {
                return;
            }

            if (_isShowingProduct == true)
            {
                new AddEditProductWindow(null).Show();
                Close();
            }
            else
            {
                new AddEditOrderWindow(null).Show();
                Close();
            }
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            if(MessageHelper.ShowWarning("Вы уверены, что хотите выйти?") == MessageBoxResult.OK)
            {
                Core._currentUser = null;
                new MainWindow().Show();
                Close();
            }
        }

      

        private void btnOrders_Click(object sender, RoutedEventArgs e)
        {
            if(_isShowingProduct == true)
            {
                _isShowingProduct = false;
                svProducts.Visibility = Visibility.Collapsed;
                svOrders.Visibility = Visibility.Visible;
            }
        }

        private void btnProducts_Click(object sender, RoutedEventArgs e)
        {
            if (_isShowingProduct == false)
            {
                _isShowingProduct = true;
                svOrders.Visibility = Visibility.Collapsed;
                svProducts.Visibility = Visibility.Visible;
            }
        }

        private void tbSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateProducts();
        }

        private void cmbSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateProducts();
        }

        private void cmbFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateProducts();
        }

        private void UpdateProducts()
        {
            List<Product> products = Core.GetContext().Product.ToList();

            if (!string.IsNullOrWhiteSpace(tbSearch.Text))
            {
                products = products.Where(
                    p => p.name.ToLower().Contains(tbSearch.Text.ToLower())
                    || p.Category.name.ToLower().Contains(tbSearch.Text.ToLower())
                    || p.Dealer.name.ToLower().Contains(tbSearch.Text.ToLower())
                    || p.Producer.name.ToLower().Contains(tbSearch.Text.ToLower())
                    || p.MeasureUnit.name.ToLower().Contains(tbSearch.Text.ToLower())
                    || p.description.ToLower().Contains(tbSearch.Text.ToLower())
                    || p.articul.ToLower().Contains(tbSearch.Text.ToLower())
                    ).ToList(); 
            }

            if(cmbFilter.SelectedIndex != 0)
            {
                switch(cmbFilter.SelectedIndex)
                {
                    case 1:
                        products = products.Where(p => p.discount < 11).ToList();
                        break;
                    case 2:
                        products = products.Where(p => p.discount >= 11 && p.discount < 15).ToList();
                        break;
                    case 3:
                        products = products.Where(p => p.discount >= 15).ToList();
                        break;
                    default:
                        break;
                }
            }

            if (cmbSort.SelectedIndex != 0)
            {
                switch (cmbSort.SelectedIndex)
                {
                    case 1:
                        products = products.OrderByDescending(p => p.stock).ToList();
                        break;
                    case 2:
                        products = products.OrderBy(p => p.stock).ToList();
                        break;
                    default:
                        break;
                }
            }
            icProducts.ItemsSource = products;
        }

        private void Border_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (Core._currentUser.roleId != 1)
            {
                return;
            }

            if (MessageHelper.ShowWarning("Вы уверены, что хотите удалить выбранную запись?") != MessageBoxResult.OK)
            {
                return;
            }

            if (_isShowingProduct == true)
            {
                int id = (int)(sender as Border).Tag;
                var product = Core.GetContext().Product.Find(id);

                if(product != null)
                {
                    var isOrdered = Core.GetContext().ProductInOrder.FirstOrDefault(p => p.productId == product.id && p.Order.statusId != 1);

                    if(isOrdered != null)
                    {
                        MessageHelper.ShowInfo("Товар не может быть удален, так как есть в заказе");
                        return;
                    }

                    try
                    {
                        Core.GetContext().Product.Remove(product);
                        Core.GetContext().SaveChanges();
                        UpdateProducts();
                    }
                    catch (Exception ex)
                    {
                        MessageHelper.ShowError(ex.Message);
                    }
                }
            }
            else
            {
                int id = (int)(sender as Border).Tag;
                var order = Core.GetContext().Order.Find(id);

                if (order != null)
                {
                    try
                    {
                        Core.GetContext().Order.Remove(order);
                        Core.GetContext().SaveChanges();
                        LoadOrders();
                    }
                    catch (Exception ex)
                    {
                        MessageHelper.ShowError(ex.Message);
                    }
                }
            }
        }

        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (Core._currentUser.roleId != 1)
            {
                return;
            }

            if (_isShowingProduct == true)
            {
                int id = (int)(sender as Border).Tag;

                new AddEditProductWindow(id).Show();
                Close();
            }
            else
            {
                int id = (int)(sender as Border).Tag;

                new AddEditOrderWindow(id).Show();
                Close();
            }
        }
    }
}
