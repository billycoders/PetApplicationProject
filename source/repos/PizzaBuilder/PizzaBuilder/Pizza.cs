using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PizzaBuilder
{
    public class Pizza
{
    public string Size { get; set; }
    public string CrustType { get; set; }
    public string Sauce { get; set; }
    public List<string> Toppings { get; set; }
    public List<string> PremiumAdditions { get; set; }

    public Pizza(string size, string crustType, string sauce, List<string> toppings, List<string> premiumAdditions)
    {
        Size = size;
        CrustType = crustType;
        Sauce = sauce;
        Toppings = toppings;
        PremiumAdditions = premiumAdditions;
    }


        public decimal CalculateCost()
    {
        decimal baseCost = 0;

        // Cost based on pizza size
        switch (Size)
        {
            case "Small":
                baseCost += 8.00m;
                break;
            case "Medium":
                baseCost += 10.00m;
                break;
            case "Large":
                baseCost += 12.00m;
                break;
            case "Extra-Large":
                baseCost += 14.00m;
                break;
        }

        // Additional cost based on crust type
        switch (CrustType)
        {
            case "Regular":
                baseCost += 0.00m; // No extra cost
                break;
            case "Stuffed":
                baseCost += 2.00m;
                break;
            case "Deep Dish":
                baseCost += 3.00m;
                break;
            case "Thin":
                baseCost += 1.00m;
                break;
        }
        // Cost based on sauce (typically no additional cost, but could add if desired)
        // You can also customize costs for different sauces if needed
        switch (Sauce)
        {
            case "Tomato":
            case "White":
            case "Pesto":
                break; // No additional cost for standard sauces
            // Add any special sauces here with costs if needed
        }

        // Toppings cost (let's say $0.50 each)
        baseCost += Toppings.Count * 0.50m;

        // Premium additions cost (e.g., extra cheese or meat at $1.00 each)
        baseCost += PremiumAdditions.Count * 1.00m;

        return baseCost;

    }
        public string toString()
        {
            return "\n Size: " + Size + "\n Crust" + CrustType + "\n Sauce: " + Sauce;
        }
    }

}

