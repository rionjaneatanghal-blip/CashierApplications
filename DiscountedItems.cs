using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CashierApplications
{
     class DiscountedItem  : Item
    {
        private double item_discount;
        private double discounted_price;
        private double payment;
        private double change;

        
        public DiscountedItem(string name,
                              double price,
                              int quantity,
                              double discount)
            : base(name, price, quantity)
        {
            item_discount = discount;
        }

        public override double getTotal()
        {
          
            double discountValue =
                item_discount * 0.01;

            discounted_price =
                item_price * discountValue;

            
            total_price =
                (item_price - discounted_price)
                * item_quantity;

            return total_price;
        }
        public void setPayment(double amount)
        {
            payment = amount;
        }

       
        public double getChange()
        {
            change =
                payment - total_price;

            return change;
        }
    }
}
    }
}
