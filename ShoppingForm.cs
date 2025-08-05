using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;
using System.IO;

namespace InternationalOnlineShoppingCart__
{
    public partial class ShoppingForm : Form
    {
        List<Product> productList = new List<Product>();

        Dictionary<string, double> exchangeRates = new Dictionary<string, double>()
{
    { "USD", 110 },
    { "EUR", 120 },
    { "GBP", 135 },
    { "BDT", 1 }
};

      

        public ShoppingForm()
        {
            InitializeComponent();
            dgvProducts.AutoGenerateColumns = false;

            
        }

        private void RefreshProductList()
        {
            dgvProducts.DataSource = null;
            dgvProducts.DataSource = productList;
        }


        private void ShoppingForm_Load(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtProductName.Text) ||
                !double.TryParse(txtPrice.Text, out double price) || price <= 0 ||
                !int.TryParse(txtQuantity.Text, out int quantity) || quantity <= 0 ||
                cmbCurrency.SelectedItem == null)
            {
                MessageBox.Show("Please enter valid product details.");
                return;
            }

            string currency = cmbCurrency.SelectedItem.ToString();
            double unitPriceInBDT = price * exchangeRates[currency];

            Product p = new Product
            {
                Name = txtProductName.Text,
                Price = price,
                Quantity = quantity,
                Currency = currency,
                PriceInBDT = unitPriceInBDT * quantity
            };


            productList.Add(p);
            RefreshProductList();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow != null)
            {
                productList.RemoveAt(dgvProducts.CurrentRow.Index);
                RefreshProductList();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string json = JsonConvert.SerializeObject(productList, Formatting.Indented);
            File.WriteAllText("products.json", json);
            
            MessageBox.Show("✅ Your shopping list was saved successfully!", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            if (File.Exists("products.json"))
            {
                string json = File.ReadAllText("products.json");
                productList = JsonConvert.DeserializeObject<List<Product>>(json);
                RefreshProductList();
                MessageBox.Show("📂 Your shopping list was loaded successfully!", "Loaded", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
        }

        private void btnViewSummary_Click(object sender, EventArgs e)
        {
            SummaryForm sf = new SummaryForm(productList);
            sf.Show();
            this.Hide();
        }
    }
}
