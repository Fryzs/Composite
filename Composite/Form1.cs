namespace Composite
{
    public partial class Form1 : Form
    {
        private JewelryBox _root;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cbType.Items.Clear();
            cbType.Items.AddRange(new object[] { "Відділення", "Секція", "Прикраса" });
            cbType.SelectedIndex = 0; 

            _root = new JewelryBox("Шкатулка №1", "дерево", true);

            var compRings = new Compartment("Відділення A", "кільця");
            compRings.Add(new JewelryItem("Кільце", "золото", 12000m, 3.2));

            var compEarrings = new Compartment("Відділення B", "сережки");
            var sec1 = new Section("Секція 1", 10);
            sec1.Add(new JewelryItem("Сережки-гвоздики", "срібло", 950m, 1.4));

            compEarrings.Add(sec1);

            _root.Add(compRings);
            _root.Add(compEarrings);

            RenderTree();
            UpdateTotalsAndText();
        }


        private void RenderTree()
        {
            tv.Nodes.Clear();

            var rootNode = CreateNode(_root);
            tv.Nodes.Add(rootNode);

            rootNode.Expand();
            tv.SelectedNode = rootNode;
        }
        private TreeNode CreateNode(IBoxComponent component)
        {
            var node = new TreeNode(GetNodeText(component));
            node.Tag = component;

            if (component is BoxComposite composite)
            {
                foreach (var child in composite.Children)
                    node.Nodes.Add(CreateNode(child));
            }

            return node;
        }
        private string GetNodeText(IBoxComponent c)
        {
            if (c is JewelryBox box)
                return $"Шкатулка: {box.GetName()}";
            if (c is Compartment comp)
                return $"Відділення: {comp.GetName()}";
            if (c is Section sec)
                return $"Секція: {sec.GetName()}";
            if (c is JewelryItem item)
                return $"Прикраса: {item.GetName()}";

            return c.GetName();
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (tv.SelectedNode == null)
            {
                MessageBox.Show("Оберіть вузол у дереві.");
                return;
            }

            var selected = tv.SelectedNode.Tag as IBoxComponent;

            if (selected is not BoxComposite targetComposite)
            {
                MessageBox.Show("Додавати можна лише у шкатулку/відділення/секцію (не в прикрасу).");
                return;
            }

            string type = cbType.SelectedItem?.ToString() ?? "Прикраса";
            string name = (txtName.Text ?? "").Trim();
            string extra = (txtMaterialOrPurpose.Text ?? "").Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Введіть назву.");
                return;
            }

            IBoxComponent newComponent;

            if (type == "Відділення")
            {
                if (string.IsNullOrWhiteSpace(extra)) extra = "загальне";
                newComponent = new Compartment(name, extra);
            }
            else if (type == "Секція")
            {
                int cap = (int)nudCapacity.Value;
                newComponent = new Section(name, cap);
            }
            else // Прикраса
            {
                if (string.IsNullOrWhiteSpace(extra)) extra = "невідомо";
                decimal price = nudPrice.Value;
                double weight = (double)nudWeight.Value;
                newComponent = new JewelryItem(name, extra, price, weight);
            }

            targetComposite.Add(newComponent);

            // перерендер
            RenderTree();
            UpdateTotalsAndText();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (tv.SelectedNode == null) return;

            // Не видаляємо root
            if (tv.SelectedNode.Parent == null)
            {
                MessageBox.Show("Шкатулку (корінь) видаляти не можна.");
                return;
            }

            var node = tv.SelectedNode;
            var parentNode = node.Parent;

            var parentComp = parentNode.Tag as BoxComposite;
            var currentComp = node.Tag as IBoxComponent;

            if (parentComp == null || currentComp == null) return;

            parentComp.Remove(currentComp);

            RenderTree();
            UpdateTotalsAndText();
        }

        private void tv_AfterSelect(object sender, TreeViewEventArgs e)
        {
            lblTotals.Text = $"Разом у шкатулці: Ціна = {_root.GetPrice()} | Вага = {_root.GetWeight():0.###}";

            txtStructure.Clear();
            _root.Display(0, line => txtStructure.AppendText(line + Environment.NewLine));

        }

        private void btnRefreshText_Click(object sender, EventArgs e)
        {
            lblTotals.Text = $"Разом у шкатулці: Ціна = {_root.GetPrice()} | Вага = {_root.GetWeight():0.###}";

            txtStructure.Clear();
            _root.Display(0, line => txtStructure.AppendText(line + Environment.NewLine));

        }

        private void cbType_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool isJewelry = cbType.SelectedItem?.ToString() == "Прикраса";
            bool isSection = cbType.SelectedItem?.ToString() == "Секція";

            nudPrice.Enabled = isJewelry;
            nudWeight.Enabled = isJewelry;
            txtMaterialOrPurpose.Enabled = true; 
            nudCapacity.Enabled = isSection;
        }
        private void UpdateTotalsAndText()
        {
            lblTotals.Text = $"Разом у шкатулці: Ціна = {_root.GetPrice()} | Вага = {_root.GetWeight():0.###}";

            txtStructure.Clear();
            _root.Display(0, line => txtStructure.AppendText(line + Environment.NewLine));
        }
    }

}
