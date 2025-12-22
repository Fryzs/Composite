using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Composite
{
    public class Section : BoxComposite
    {
        public int Capacity { get; }

        public Section(string name, int capacity)
            : base(name)
        {
            Capacity = capacity;
        }

        public override void Display(int indent, Action<string> writeLine)
        {
            writeLine(new string(' ', indent) +
                      $"▦ Секція: {_name} | Місткість: {Capacity} | Сума: {GetPrice()} | Вага: {GetWeight():0.###}");

            foreach (var child in _children)
                child.Display(indent + 2, writeLine);
        }
    }
}
