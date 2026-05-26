using System;
using System.Collections.Generic;
using System.Data.Entity.Migrations;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Documents;
using System.Xml.Linq;

namespace gg.Windows
{
    /// <summary>
    /// Логика взаимодействия для AddEditOrderWindow.xaml
    /// </summary>
    public partial class AddEditOrderWindow : Window
    {
        private bool _isEditing;

        private Order _order;
        public AddEditOrderWindow(int? id)
        {
            InitializeComponent();

            if (id == null)
            {
                _isEditing = false;
            }
            else
            {
                _isEditing = true;
                _order = Core.GetContext().Order.Find(id);
            }

            LoadData();
        }

        private void LoadData()
        {
            cmbPickUpPoint.ItemsSource = Core.GetContext().PickUpPoint.ToList();
            cmbPickUpPoint.SelectedIndex = 0;
            cmbStatus.ItemsSource = Core.GetContext().Status.ToList();
            cmbStatus.SelectedIndex = 0;
            cmbUser.ItemsSource = Core.GetContext().User.ToList();
            cmbUser.SelectedIndex = 0;

            dpCreation.SelectedDate = DateTime.Now;
            dpDelivery.SelectedDate = DateTime.Now.AddDays(7);

            if (_isEditing)
            {
                FillInData();
            }
        }

        private void FillInData()
        {
            tbArticul.Text = _order.articul;
            dpCreation.SelectedDate = _order.creationDate;
            dpDelivery.SelectedDate = _order.deliveryDate;

            cmbPickUpPoint.SelectedValue = _order.pickUpPointId;
            cmbStatus.SelectedValue = _order.statusId;
            cmbUser.SelectedValue = _order.userId;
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


            if (string.IsNullOrWhiteSpace(tbArticul.Text))
            {
                errors.AppendLine("Не заполнено поле пути к фото");
            }

            if (errors.Length > 0)
            {
                MessageHelper.ShowError(errors.ToString());
                return false;
            }

            return true;
        }

        private void UpdateProduct()
        {
            _order.creationDate = dpCreation.SelectedDate;
            _order.deliveryDate = dpDelivery.SelectedDate;
            _order.pickUpPointId = (int)cmbPickUpPoint.SelectedValue;
            _order.statusId = (int)cmbStatus.SelectedValue;
            _order.userId = (int)cmbUser.SelectedValue;

            try
            {
                Core.GetContext().Order.AddOrUpdate(_order);
                Core.GetContext().SaveChanges();
                AddOrUpdateProducts(_order.id);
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
            Order newOrder = new Order();

            newOrder.creationDate = dpCreation.SelectedDate;
            newOrder.deliveryDate = dpDelivery.SelectedDate;
            newOrder.pickUpPointId = (int)cmbPickUpPoint.SelectedValue;
            newOrder.statusId = (int)cmbStatus.SelectedValue;
            newOrder.userId = (int)cmbUser.SelectedValue;

            try
            {
                Core.GetContext().Order.AddOrUpdate(newOrder);
                Core.GetContext().SaveChanges();
                AddOrUpdateProducts(newOrder.id);
                new ProductOrderWindow(Core._currentUser).Show();
                MessageHelper.ShowInfo("Успешно добавлено");
                Close();
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError(ex.ToString());
            }
        }

         private void AddOrUpdateProducts(int id)
            {
            string articul = tbArticul.Text;
            List<string> articulsList = new List<string>();
            List<int> quanities = new List<int>();
            List<Product> products = new List<Product>();

            ClearProductsInOrder(id);

            articul = articul.Trim();
            articul = articul.Replace(" ", "");
            articul = articul.Replace("\r\n", ",");
            articul = articul.Replace("\n", ",");
            string[] data = articul.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

            for (int i=0; i<data.Length; i++)
            {
                if(i%2 == 0)
                {
                    articulsList.Add(data[i]);
                }
                else
                {
                    quanities.Add(Convert.ToInt32(data[i]));
                }
            }

            int counter = 0;
            foreach(string item  in articulsList)
            {
                var product = Core.GetContext().Product.FirstOrDefault(p => p.articul == item);

                if(product != null)
                {
                    ProductInOrder pIo = new ProductInOrder();

                    pIo.orderId = id;
                    pIo.productId = product.id;
                    pIo.quantity = quanities[counter];

                    try
                    {
                        Core.GetContext().ProductInOrder.AddOrUpdate(pIo);
                    }
                    catch(Exception ex)
                    {
                        MessageHelper.ShowError(ex.ToString());
                    }
                }
                counter++;
            }

            try
            {
                Core.GetContext().SaveChanges();
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError(ex.ToString());
            }
        }

        private void ClearProductsInOrder(int id)
        {
            List<ProductInOrder> PiOs = Core.GetContext().ProductInOrder.ToList();

            foreach(ProductInOrder Pi in PiOs)
            {
                if(Pi.orderId == id)
                {
                    Core.GetContext().ProductInOrder.Remove(Pi);
                }
            }

            try
            {
                Core.GetContext().SaveChanges();
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError(ex.ToString());
            }
        }
    }
}
