using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Composite
{
    public abstract class BoxComposite : IBoxComponent
    {
        protected readonly string _name;
        protected readonly List<IBoxComponent> _children = new List<IBoxComponent>();

        protected BoxComposite(string name)
        {
            _name = name;
        }

        public IReadOnlyList<IBoxComponent> Children => _children;

        public virtual void Add(IBoxComponent component) => _children.Add(component);
        public virtual void Remove(IBoxComponent component) => _children.Remove(component);

        public string GetName() => _name;

        public decimal GetPrice() => _children.Sum(c => c.GetPrice());
        public double GetWeight() => _children.Sum(c => c.GetWeight());

        /// <summary>Рядок-заголовок вузла для текстового подання структури.</summary>
        protected virtual string DisplayHeader() => $"▸ {_name}";

        public void Display(int indent, Action<string> writeLine)
        {
            writeLine(new string(' ', indent) + DisplayHeader() + $" | Сума: {GetPrice()} | Вага: {GetWeight():0.###}");
            foreach (var child in _children)
                child.Display(indent + 2, writeLine);
        }

        public override string ToString() => _name;
    }
}
