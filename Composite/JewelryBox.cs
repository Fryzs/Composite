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

        protected override string DisplayHeader() =>
            $"◆ Шкатулка: {_name} | Матеріал: {BoxMaterial} | Замок: {(HasLock ? "так" : "ні")}";
    }

}
