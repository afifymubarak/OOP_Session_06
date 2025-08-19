using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Session__06.Third_Project
{
    internal abstract class Discount
    {
        public abstract decimal CalculateDiscount(decimal price, int quantity);
        public string Name { get; set; }
    }

    class PercentageDiscount : Discount
    {
        private decimal percentage;

        public PercentageDiscount(decimal percentage)
        {
            this.percentage = percentage;
            this.Name = "Percentage Discount";
        }
        public override decimal CalculateDiscount(decimal price, int quantity)
        {
            return price * quantity * (percentage / 100);
        }
    }

    class FlatDiscount : Discount
    {
        private decimal flatAmount;

        public FlatDiscount(decimal flatAmount)
        {
            this.flatAmount = flatAmount;
            this.Name = "Flat Discount";
        }
        public override decimal CalculateDiscount(decimal price, int quantity)
        {
            return flatAmount * Math.Min(quantity, 1);
        }
    }

    class BuyOneGetOneDiscount : Discount
    {
        public BuyOneGetOneDiscount()
        {
            this.Name = "Buy One Get One Discount";
        }
        public override decimal CalculateDiscount(decimal price, int quantity)
        {
            return (price / 2) * (quantity / 2);
        }
    }
}
