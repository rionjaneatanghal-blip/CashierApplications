
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;

namespace CashierApplications
{
    public partial class frmPurchaseDiscountedItem : Form
    {
        double totalAmount = 0;
        public frmPurchaseDiscountedItem()
        {
            InitializeComponent();
        }


        private void button1_Click(object sender, EventArgs e)
        {
            string itemName = txtItem.Text;

            double price =
                Convert.ToDouble(txtPrice.Text);

            int quantity =
                Convert.ToInt32(txtQuantity.Text);

            double discount =
                Convert.ToDouble(txtDiscount.Text);


            DiscountedItem item =
                new DiscountedItem(
                    itemName,
                    price,
                    quantity,
                    discount);


            totalAmount = item.getTotal();


            txtTotalAmount.Text =
                totalAmount.ToString("0.00");
        }
        private void button2_Click(object sender, EventArgs e)
        {
            string itemName = txtItem.Text;

            double price =
                Convert.ToDouble(txtPrice.Text);

            int quantity =
                Convert.ToInt32(txtQuantity.Text);

            double discount =
                Convert.ToDouble(txtDiscount.Text);


            DiscountedItem item =
               new DiscountedItem(
                   itemName,
                   price,
                   quantity,
                   discount);

           
            item.getTotal();

          
            double payment =
                Convert.ToDouble(txtPayment.Text);

            
            item.setPayment(payment);

            
            txtChange.Text =
                item.getChange().ToString("0.00");
        }
    }
}




