using System;
using System.Data.Entity.Migrations;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Media.Imaging;

namespace gg.Windows
{
    /// <summary>
    /// Логика взаимодействия для AddEditProductWindow.xaml
    /// </summary>
    public partial class AddEditProductWindow : Window
    {
        private bool _isEditing;

        private Product _product;
        public AddEditProductWindow(int? id)
        {
            InitializeComponent();
            
            if(id == null)
            {
                _isEditing = false;
            }
            else
            {
                _isEditing = true;
                _product = Core.GetContext().Product.Find(id);
            }

            LoadData();
        }

        private void LoadData()
        {
            cmbDealer.ItemsSource = Core.GetContext().Dealer.ToList();
            cmbDealer.SelectedIndex = 0;
            cmbProducer.ItemsSource = Core.GetContext().Producer.ToList();
            cmbProducer.SelectedIndex = 0;
            cmbCategory.ItemsSource = Core.GetContext().Category.ToList();
            cmbCategory.SelectedIndex = 0;
            cmbUnit.ItemsSource = Core.GetContext().MeasureUnit.ToList();
            cmbUnit.SelectedIndex = 0;

            imgPhoto.Source = new BitmapImage(new Uri("/Photos/picture.png", UriKind.Relative));

            if (_isEditing)
            {
                FillInData();
            }
        }

        private void FillInData()
        {
            tbPhoto.Text = _product.photo;
            tbName.Text = _product.name;
            tbDescription.Text = _product.description;
            tbPrice.Text = _product.price.ToString();
            tbStock.Text = _product.stock.ToString();
            tbDiscount.Text = _product.discount.ToString();

            cmbDealer.SelectedValue = _product.dealerId;
            cmbProducer.SelectedValue = _product.producerId;
            cmbCategory.SelectedValue = _product.categoryId;
            cmbUnit.SelectedValue = _product.unitId;

            if(!string.IsNullOrEmpty(_product.photo))
            {
                imgPhoto.Source = new BitmapImage(new Uri(_product.photo, UriKind.Relative));
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            new ProductOrderWindow(Core._currentUser).Show();
            Close();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInput())
            {
                return;
            }

            if (_isEditing)
            {
                UpdateProduct();
            }
            else
            {
                CreateProduct();
            }
        }

        private bool ValidateInput()
        {
            StringBuilder errors = new StringBuilder();


            if (string.IsNullOrWhiteSpace(tbPhoto.Text))
            {
                errors.AppendLine("Не заполнено поле пути к фото");
            }

            if (string.IsNullOrWhiteSpace(tbName.Text))
            {
                errors.AppendLine("Не заполнено поле наименования");
            }

            if (string.IsNullOrWhiteSpace(tbPrice.Text)
                || !decimal.TryParse(tbPrice.Text, out decimal priceDec)
                || priceDec <= 0)
            {
                errors.AppendLine("Не заполнено поле цены");
            }

            if (string.IsNullOrWhiteSpace(tbStock.Text)
                || !int.TryParse(tbStock.Text, out int stockInt)
                || stockInt <= 0)
            {
                errors.AppendLine("Не заполнено поле остатка");
            }

            if (string.IsNullOrWhiteSpace(tbDiscount.Text)
                || !int.TryParse(tbDiscount.Text, out int discInt))
            {
                errors.AppendLine("Не заполнено поле скидки");
            }

            if(errors.Length > 0)
            {
                MessageHelper.ShowError(errors.ToString());
                return false;
            }

            return true;
        }

        private void UpdateProduct()
        {
            _product.photo = tbPhoto.Text;
            _product.name = tbName.Text;
            _product.description = tbDescription.Text;
            _product.price = Convert.ToDecimal(tbPrice.Text);
            _product.stock = Convert.ToInt32(tbStock.Text);
            _product.discount = Convert.ToInt32(tbDiscount.Text);
            _product.dealerId = (int)cmbDealer.SelectedValue;
            _product.producerId = (int)cmbProducer.SelectedValue;
            _product.categoryId = (int)cmbCategory.SelectedValue;
            _product.unitId = (int)cmbUnit.SelectedValue;

            try
            {
                Core.GetContext().Product.AddOrUpdate(_product);
                Core.GetContext().SaveChanges();
                new ProductOrderWindow(Core._currentUser).Show();
                Close();
                MessageHelper.ShowInfo("Успешно обновлено");  
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError(ex.ToString());
            }
        }

        private void CreateProduct()
        {
            Product newProduct = new Product();

            newProduct.photo = tbPhoto.Text;
            newProduct.name = tbName.Text;
            newProduct.description = tbDescription.Text;
            newProduct.price = Convert.ToDecimal(tbPrice.Text);
            newProduct.stock = Convert.ToInt32(tbStock.Text);
            newProduct.discount = Convert.ToInt32(tbDiscount.Text);
            newProduct.dealerId = (int)cmbDealer.SelectedValue;
            newProduct.producerId = (int)cmbProducer.SelectedValue;
            newProduct.categoryId = (int)cmbCategory.SelectedValue;
            newProduct.unitId = (int)cmbUnit.SelectedValue;

            try
            {
                Core.GetContext().Product.AddOrUpdate(newProduct);
                Core.GetContext().SaveChanges();
                new ProductOrderWindow(Core._currentUser).Show();
                MessageHelper.ShowInfo("Успешно добавлено");
                Close();
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError(ex.ToString());
            }
        }
    }
}
