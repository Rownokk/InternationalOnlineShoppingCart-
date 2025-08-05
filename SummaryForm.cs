using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InternationalOnlineShoppingCart__
{
    public partial class SummaryForm : Form
    {
        List<Product> products;

        public SummaryForm(List<Product> list)
        {
            InitializeComponent();
            products = list;
            ShowSummary();
        }

        private void ShowSummary()
        {
            double total = products.Sum(p => p.PriceInBDT);
            double tax = total * 0.05;
            double shipping = 100;
            double grand = total + tax + shipping;


            lblTotal.Text = $"🧾 Order Summary:\n" +
                $"------------------------------\n" +
                $"Subtotal        : {total:F2} BDT\n" +
                $"Tax (5%)        : {tax:F2} BDT\n" +
                $"Shipping Fee    : {shipping:F2} BDT\n" +
                $"------------------------------\n" +
                $"Grand Total     : {grand:F2} BDT";

        }
        private void btnBack_Click(object sender, EventArgs e)
        {
            ShoppingForm sf = new ShoppingForm();
            sf.Show();
            this.Hide();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            LoginForm lf = new LoginForm();
            lf.Show();
            this.Hide();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
