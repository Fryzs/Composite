using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Composite
{
    public class JewelryItem : IBoxComponent
    {
        private readonly string _name;
        private readonly string _material;
        private readonly decimal _price;
        private readonly double _weight;

        public JewelryItem(string name, string material, decimal price, double weight)
        {
            _name = name;
            _material = material;
            _price = price;
            _weight = weight;
        }

        public string Material => _material;

        public string GetName() => _name;
        public decimal GetPrice() => _price;
        public double GetWeight() => _weight;

        public void Display(int indent, Action<string> writeLine)
        {
            writeLine(new string(' ', indent) +
                      $"• Прикраса: {_name} | Матеріал: {_material} | Ціна: {_price} | Вага: {_weight:0.###}");
        }

        public override string ToString()
            => $"Прикраса: {_name}";
    }
}
