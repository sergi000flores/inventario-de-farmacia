namespace programa_4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Simple product record
        record Product(int Id, string Name, int Quantity, decimal Price)
        {
            public override string ToString() => $"{Id}: {Name} - {Quantity} pcs @ {Price:C}";
        }

        interface IStorage
        {
            void Add(Product p);
            Product? Get(int id);
            IEnumerable<Product> ListAll();
            void Clear();
        }

        // Sequential storage: list appended to file (simulated in-memory)
        class SequentialStorage : IStorage
        {
            private readonly List<Product> _list = new();
            public void Add(Product p) => _list.Add(p);
            public Product? Get(int id) => _list.FirstOrDefault(x => x.Id == id);
            public IEnumerable<Product> ListAll() => _list.ToList();
            public void Clear() => _list.Clear();
        }

        // Indexed storage: maintains an index (dictionary) mapping id to position
        class IndexedStorage : IStorage
        {
            private readonly List<Product> _list = new();
            private readonly Dictionary<int, int> _index = new();
            public void Add(Product p)
            {
                _index[p.Id] = _list.Count;
                _list.Add(p);
            }
            public Product? Get(int id)
            {
                if (_index.TryGetValue(id, out var pos)) return _list[pos];
                return null;
            }
            public IEnumerable<Product> ListAll() => _list.ToList();
            public void Clear() { _list.Clear(); _index.Clear(); }
        }

        // Direct (hash) storage: place based on hash (simulate direct access)
        class DirectStorage : IStorage
        {
            private readonly Dictionary<int, Product> _table = new();
            public void Add(Product p) => _table[p.Id] = p;
            public Product? Get(int id) => _table.TryGetValue(id, out var p) ? p : null;
            public IEnumerable<Product> ListAll() => _table.Values.ToList();
            public void Clear() => _table.Clear();
        }

        private IStorage _storage;

        private void Form1_Load(object sender, EventArgs e)
        {
            // default to sequential
            _storage = new SequentialStorage();
            comboBoxStorage.SelectedIndex = 0;
        }

        private void comboBoxStorage_SelectedIndexChanged(object sender, EventArgs e)
        {
            var prev = _storage?.ListAll() ?? Enumerable.Empty<Product>();
            switch (comboBoxStorage.SelectedIndex)
            {
                case 0: _storage = new SequentialStorage(); break;
                case 1: _storage = new IndexedStorage(); break;
                case 2: _storage = new DirectStorage(); break;
                default: _storage = new SequentialStorage(); break;
            }
            // re-add existing records into new storage
            foreach (var p in prev) _storage.Add(p);
            listBoxOutput.Items.Clear();
            listBoxOutput.Items.Add($"Switched to: {comboBoxStorage.SelectedItem}");
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBoxId.Text, out var id)) { MessageBox.Show("Invalid Id"); return; }
            if (string.IsNullOrWhiteSpace(textBoxName.Text)) { MessageBox.Show("Invalid Name"); return; }
            if (!int.TryParse(textBoxQty.Text, out var qty)) { MessageBox.Show("Invalid Quantity"); return; }
            if (!decimal.TryParse(textBoxPrice.Text, out var price)) { MessageBox.Show("Invalid Price"); return; }

            var p = new Product(id, textBoxName.Text.Trim(), qty, price);
            _storage.Add(p);
            listBoxOutput.Items.Add($"Added: {p}");
        }

        private void buttonGet_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBoxId.Text, out var id)) { MessageBox.Show("Invalid Id"); return; }
            var p = _storage.Get(id);
            if (p is null) listBoxOutput.Items.Add($"Not found: {id}");
            else listBoxOutput.Items.Add($"Found: {p}");
        }

        private void buttonList_Click(object sender, EventArgs e)
        {
            listBoxOutput.Items.Add("-- Listing All --");
            foreach (var p in _storage.ListAll()) listBoxOutput.Items.Add(p.ToString());
        }

        private void labelQty_Click(object sender, EventArgs e)
        {

        }
    }
}
