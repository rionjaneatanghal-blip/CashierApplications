using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CashierApplications
{
    public partial class Form1 : Form
    {
        double totalAmount = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // INPUTS
            double price = Convert.ToDouble(txtPrice.Text);

            int quantity = Convert.ToInt32(txtQuantity.Text);

            double discount =
                Convert.ToDouble(txtDiscount.Text);

            
            double discountValue = discount * 0.01;

            double discountedPrice =
                price - (price * discountValue);

            
            totalAmount = discountedPrice * quantity;

          
            txtTotalAmount.Text =
                totalAmount.ToString("0.00");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            double payment =
              Convert.ToDouble(txtPayment.Text);

            double change = payment - totalAmount;

            txtChange.Text =
                change.ToString("0.00");
        }
    }
}

