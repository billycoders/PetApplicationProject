using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PizzaBuilder
{
    public class Customer
    {

        private String name;
        private String phoneNum;
        private String city;
        private String state;
        private String zipCode;
        public string Name
        {
            get
            {
                return name;
            }
            set
            {
                name = value;
            }
        }
        public string PhoneNum
        {
            get
            {
                return phoneNum;
            }
            set
            {
                phoneNum = value;
            }
        }
        public string City
        {
            get
            {
                return city;
            }
            set
            {
                city = value;
            }
        }
        public string State
        {
            get
            {
                return state;
            }
            set
            {
                state = value;
            }
        }
        public string ZipCode
        {
            get 
            { 
            return zipCode;
            }
            set
            {
                zipCode = value;
            }
        }

        public Customer(string name, string phoneNum, string city, string state, string zipCode)
        {
            this.Name = name;
            this.PhoneNum = phoneNum;
            this.City = city;
            this.State = state;
            this.ZipCode = zipCode;
        }

        public static Customer GatherCustomerInfo(TextBox txtName, TextBox txtPhone, TextBox txtCity, TextBox txtState, TextBox txtZip)
        {
            string name = txtName.Text;
            string phoneNum = txtPhone.Text;
            string city = txtCity.Text;
            string state = txtState.Text;
            string zipCode = txtZip.Text;

            return new Customer(name, phoneNum, city, state, zipCode);
        }

        public String toString()
        {
            return "Name: " + Name + "\n Phone Number: " + PhoneNum + "City: " + City + "State: " + State + "Zip Code: " + ZipCode;
        }
    }

}
