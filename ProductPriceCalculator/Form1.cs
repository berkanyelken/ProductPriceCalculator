using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProductPriceCalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        
        
        {
            System.Diagnostics.Process.Start(
                new System.Diagnostics.ProcessStartInfo
                {
                    FileName = "https://www.linkedin.com/in/berkanyelken/",
                    UseShellExecute = true
                }
            );
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // 1) Ürün adı kontrolü
            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                MessageBox.Show("Please enter the product name.");
                txtProductName.Focus();
                return;
            }
            // 2) Fiyat kontrolü
            if (string.IsNullOrWhiteSpace(txtProductPrice.Text))
            {
                MessageBox.Show("Please enter the product price.");
                txtProductPrice.Focus();
                return;
            }
            // 3) Vergi seçimi kontrolü
            if (!rdbVat8.Checked && !rdbVat18.Checked)
            {
                MessageBox.Show("Please select a VAT rate (%8 or %18).");
                return;
            }
            string productName = txtProductName.Text;
            double price = Convert.ToDouble(txtProductPrice.Text);
            double vatRate = 0;
            string vatText = "";
            if (rdbVat8.Checked)
            {
                vatRate = 0.08;
                vatText = "%8 VAT";
            }
            else if (rdbVat18.Checked)
            {
                vatRate = 0.18;
                vatText = "%18 VAT";
            }
            double vatAmount = price * vatRate;
            double totalPrice = price + vatAmount;

            lstResults.Items.Add(productName + " | " +"Price: " + price +" | " 
                + vatText + " | VAT: " + vatAmount + " | Total: " + totalPrice);
        }

        private void txtProductName_TextChanged(object sender, EventArgs e)
        {

        }

        private void lstResults_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void txtProductPrice_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }



        private void txtProductPrice_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.V)
            {
                e.SuppressKeyPress = true;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            txtProductPrice.ShortcutsEnabled = false;
        }
    }
}


