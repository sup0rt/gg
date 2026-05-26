using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gg
{
    internal class Core
    {
        public static User _currentUser;

        private static Entities _currentContext;

        public static Entities GetContext()
        {
            if(_currentContext == null)
            {
                _currentContext = new Entities();
            }

            return _currentContext;
        }
    }

    public partial class PickUpPoint
    {
        public string address => "г. " + city + ", ул. " + street + ", д. " + building;
    }

    public partial class Product
    {
        public bool hasDesc => discount > 0;

        public bool isBigDesc => discount >= 15;


        private decimal discPerc => (decimal)discount / 100;

        private decimal discSum => (decimal)price * discPerc;

        public decimal newPrice => (decimal)price - discSum;

        public bool notInStock => stock < 1;
    }

    public partial class User
    {
        public string fullName => firstName + " " + middleName + " " + lastName;
    }


    public partial class Order
    {
        private string GetProductsInOreder()
        {
            StringBuilder products = new StringBuilder();
            List<ProductInOrder> productsInOrder = Core.GetContext().ProductInOrder.Where(pio => pio.orderId == id).ToList();

            foreach (var item in productsInOrder)
            {
                products.AppendLine(item.Product.articul + ", " + item.quantity.ToString() + ", ");
            }

            products.Remove(products.Length - 2, 2);

            return products.ToString();
        }

        public string articul => GetProductsInOreder();
    }
}
