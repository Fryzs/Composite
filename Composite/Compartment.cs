using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Composite
{
    public class Compartment : BoxComposite
    {
        public string Purpose { get; }

        public Compartment(string name, string purpose)
            : base(name)
        {
            Purpose = purpose;
        }

        public override void Display(int indent, Action<string> writeLine)
        {
            writeLine(new string(' ', indent) +
                      $"▣ Відділення: {_name} | Для: {Purpose} | Сума: {GetPrice()} | Вага: {GetWeight():0.###}");

            foreach (var child in _children)
                child.Display(indent + 2, writeLine);
        }
    }
}
