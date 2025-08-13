using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PizzaBuilder
{
    public class Order 
    {
        public Customer Customer
        {
            get
            {
                return Customer;
            }
            set
            {
                Customer = value;
            }
        }
        public Pizza Pizza
        {
            get
            {
                return Pizza;
            }
            set
            {
                Pizza = value;
            }
        }
        public DateTime OrderDate
        {
            get
            {
                return OrderDate;
            }
            set
            {
                OrderDate = value;
            }
        }
        public decimal Tip
        {
            get
            {
                return Tip;
            }
            set
            {
                Tip = value;
            }
        }

        public Order(Customer customer, Pizza pizza, decimal tip, DateTime orderDate)
        {
            Customer = customer;
            Pizza = pizza;
            Tip = tip;
            OrderDate = orderDate;
        }

        public String toString()
        {
            return "Customer: " + Customer + "Pizza" + Pizza + "tip: " + Tip + "Date: " + OrderDate;
        }
    }

}
