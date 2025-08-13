using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

    namespace PizzaBuilder
    {
        public partial class Form2 : Form
        {
        public Pizza Pizza;
        public Customer Customer;
        public Order Order;

            public static Form2 instance;
            public Label lab1;
            public Label lab2;
            public Label lab3;
            public Label lab4;
            public Label lab5;
            public Label lab6;
            public Label lab7;
            public Label lab8;
            public Label lab9;
            public Label lab10;
            public Label lab11;
            public Label lab12;

            public Form2()
            {
                InitializeComponent();
                instance = this;
            lab1 = label1;
            lab2 = label2;
            lab3 = label3;
            lab4 = label4;
            lab5 = label5;
            lab6 = label6;
            lab7 = label7;
            lab8 = label8;
            lab9 = label9;
            lab10 = label10;
            lab11 = label11;
            lab12 = label12;
            }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            PizzaBuilder.instance.tb1.Text = "No Name";
            PizzaBuilder.instance.tb2.Text = "No Number";
            PizzaBuilder.instance.tb3.Text = "No City";
            PizzaBuilder.instance.tb4.Text = "No State";
            PizzaBuilder.instance.tb5.Text = "No Zip Code";
        }

        private void lblPizza_Click(object sender, EventArgs e)
        {
            PizzaBuilder Pizza = new PizzaBuilder();
            String food = Pizza.ToString();
            label6.Text = food;
        }
    }
}
