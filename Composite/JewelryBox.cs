using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Composite
{
    public class JewelryBox : BoxComposite
    {
        public string BoxMaterial { get; }
        public bool HasLock { get; }

        public JewelryBox(string name, string boxMaterial, bool hasLock)
            : base(name)
        {
            BoxMaterial = boxMaterial;
            HasLock = hasLock;
        }

        public override void Display(int indent, Action<string> writeLine)
        {
            writeLine(new string(' ', indent) +
                      $"◆ Шкатулка: {_name} | Матеріал: {BoxMaterial} | Замок: {(HasLock ? "так" : "ні")} " +
                      $"| Сума: {GetPrice()} | Вага: {GetWeight():0.###}");

            foreach (var child in _children)
                child.Display(indent + 2, writeLine);
        }
    }

}
