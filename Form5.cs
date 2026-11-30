using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using System.Drawing;

namespace TOA_Fitness
{
    public partial class Store : Form
    {
        List<Product> products = new List<Product>();

        Product currentProduct;
        string selectedSize = "";
        int currentIndex = 0;

        Product secondProduct;
        string secondSelectedSize = "";

        Product thirdProduct;
        string thirdSelectedSize = "";

        string FilePath1 = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "cart.csv");
        int cartCount = 0;

        public Store()
        {
            InitializeComponent();
           
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Normal;
            this.Load += Store_Load;

            radioButtonSIzeTrackSuitM.Click += SizeRadioButton_Click;
            radioButtonTrackSuitL.Click += SizeRadioButton_Click;
            radioButtonTrackSuitXL.Click += SizeRadioButton_Click;

            radioButtonBottleM2.Click += SecondSizeRadioButton_Click;
            radioButtonL2Bottle.Click += SecondSizeRadioButton_Click;

            radioButtonSupM3.Click += ThirdSizeRadioButton_Click;
            radioButtonSupL.Click += ThirdSizeRadioButton_Click;

            buttonTrackSuitCart.Click += buttonCart1_Click;
            buttonBottleCart.Click += buttonBottleCart_Click;
            buttonSuppCart.Click += buttonCart3_Click;

            // Refresh the cart count whenever the store is shown again
            this.VisibleChanged += (s, e) =>
            {
                if (!Visible) return;
                CartManager.Load();
                cartCount = CartManager.Count;
                ButtonCart.Text = "Cart (" + cartCount + ")";
            };
        }

        private void buttonDeshBoard_Click(object sender, EventArgs e)
        {
            Dashboard db = new Dashboard();
            db.Show();
            this.Hide();
        }

        private void buttonMembership_Click(object sender, EventArgs e)
        {
            Membership ms = new Membership();
            ms.Show();
            this.Hide();
        }

        private void Store_Load(object sender, EventArgs e)
        {
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "products.csv");
            if (File.Exists(filePath))
            {
                string[] lines = File.ReadAllLines(filePath);

                for (int i = 1; i < lines.Length; i++)
                {
                    if (string.IsNullOrWhiteSpace(lines[i])) continue;

                    string[] parts = lines[i].Split(',');
                    if (parts.Length < 5) continue;

                    Product p = new Product();
                    p.Id = parts[0].Trim();
                    p.Description = parts[1].Trim();
                    p.PriceM = parts[2].Trim();
                    p.PriceL = parts[3].Trim();
                    p.PriceXL = parts[4].Trim();
                    products.Add(p);
                }

                if (products.Count > 0) ShowProduct(0);
                if (products.Count > 1) ShowSecondProduct(products[1]);
                if (products.Count > 2) ShowThirdProduct(products[2]);
            }
            else
            {
                MessageBox.Show("CSV file not found at: " + filePath);
            }

            // Create cart.csv with header at top if it doesn't exist yet
            if (!File.Exists(FilePath1))
            {
                File.WriteAllText(FilePath1, "ID,Description,Size,Price" + Environment.NewLine);
            }

            // Count existing rows (skip line 0 header)
            string[] cartLines = File.ReadAllLines(FilePath1);
            cartCount = 0;
            for (int i = 1; i < cartLines.Length; i++)
            {
                if (!string.IsNullOrWhiteSpace(cartLines[i]))
                {
                    cartCount++;
                }
            }
            ButtonCart.Text = "Cart (" + cartCount + ")";
        }

        private void AddToCart(string row)
        {
            if (!File.Exists(FilePath1))
            {
                File.WriteAllText(FilePath1, "ID,Description,Size,Price" + Environment.NewLine);
            }

            File.AppendAllText(FilePath1, row + Environment.NewLine);
            cartCount++;
            ButtonCart.Text = "Cart (" + cartCount + ")";
        }

        // --- PRODUCT 1 ---
        private void ShowProduct(int index)
        {
            currentIndex = index;
            currentProduct = products[currentIndex];
            labelTracSuitDescripstin.Text = currentProduct.Description;
            radioButtonTrackSuitL.Checked = true;
            selectedSize = "L";
            labelPriceTracsuit.Text = currentProduct.PriceL;
        }

        private void SizeRadioButton_Click(object sender, EventArgs e)
        {
            if (currentProduct == null) return;

            if (radioButtonSIzeTrackSuitM.Checked)
            {
                selectedSize = "M";
                labelPriceTracsuit.Text = currentProduct.PriceM;
            }
            else if (radioButtonTrackSuitL.Checked)
            {
                selectedSize = "L";
                labelPriceTracsuit.Text = currentProduct.PriceL;
            }
            else if (radioButtonTrackSuitXL.Checked)
            {
                selectedSize = "XL";
                labelPriceTracsuit.Text = currentProduct.PriceXL;
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (currentIndex < products.Count - 1)
            {
                ShowProduct(currentIndex + 1);
            }
            else
            {
                MessageBox.Show("No more products.");
            }
        }

        private void btnBuyNow_Click(object sender, EventArgs e)
        {
            if (currentProduct == null || selectedSize == "")
            {
                MessageBox.Show("Please select a size first.");
                return;
            }

            MessageBox.Show("Item: " + currentProduct.Description +
                            "\nSize: " + selectedSize +
                            "\nPrice: $" + labelPriceTracsuit.Text);
        }

        private void buttonCart1_Click(object sender, EventArgs e)
        {
            if (currentProduct == null || selectedSize == "")
            {
                MessageBox.Show("Please select a size first.");
                return;
            }

            string row = currentProduct.Id + "," +
                         currentProduct.Description + "," +
                         selectedSize + "," +
                         labelPriceTracsuit.Text;

            AddToCart(row);

            MessageBox.Show("Added to cart:\n" + currentProduct.Description +
                            "\nSize: " + selectedSize +
                            "\nPrice: $" + labelPriceTracsuit.Text);
        }

        // --- PRODUCT 2 ---
        private void ShowSecondProduct(Product p)
        {
            secondProduct = p;
            labelBottleDescription.Text = secondProduct.Description;
            radioButtonL2Bottle.Checked = true;
            secondSelectedSize = "1L";
            labelBottlePrice.Text = secondProduct.PriceL;
        }

        private void SecondSizeRadioButton_Click(object sender, EventArgs e)
        {
            if (secondProduct == null) return;

            if (radioButtonBottleM2.Checked)
            {
                secondSelectedSize = "0.5L";
                labelBottlePrice.Text = secondProduct.PriceM;
            }
            else if (radioButtonL2Bottle.Checked)
            {
                secondSelectedSize = "1L";
                labelBottlePrice.Text = secondProduct.PriceL;
            }
        }

        private void btnSecondBuyNow_Click(object sender, EventArgs e)
        {
            if (secondProduct == null || secondSelectedSize == "")
            {
                MessageBox.Show("Please select a size first.");
                return;
            }

            MessageBox.Show("Item: " + secondProduct.Description +
                            "\nSize: " + secondSelectedSize +
                            "\nPrice: $" + labelBottlePrice.Text);
        }

        private void buttonBottleCart_Click(object sender, EventArgs e)
        {
            if (secondProduct == null || secondSelectedSize == "")
            {
                MessageBox.Show("Please select a size first.");
                return;
            }

            string row = secondProduct.Id + "," +
                         secondProduct.Description + "," +
                         secondSelectedSize + "," +
                         labelBottlePrice.Text;

            AddToCart(row);

            MessageBox.Show("Added to cart:\n" + secondProduct.Description +
                            "\nSize: " + secondSelectedSize +
                            "\nPrice: $" + labelBottlePrice.Text);
        }

        // --- PRODUCT 3 ---
        private void ShowThirdProduct(Product p)
        {
            thirdProduct = p;
            labelSuppDescription.Text = thirdProduct.Description;
            radioButtonSupM3.Checked = true;
            thirdSelectedSize = "0.5KG";
            labelSuppPrice.Text = thirdProduct.PriceM;
        }

        private void ThirdSizeRadioButton_Click(object sender, EventArgs e)
        {
            if (thirdProduct == null) return;

            if (radioButtonSupM3.Checked)
            {
                thirdSelectedSize = "0.5KG";
                labelSuppPrice.Text = thirdProduct.PriceM;
            }
            else if (radioButtonSupL.Checked)
            {
                thirdSelectedSize = "1KG";
                labelSuppPrice.Text = thirdProduct.PriceL;
            }
        }

        private void btnThirdBuyNow_Click(object sender, EventArgs e)
        {
            if (thirdProduct == null || thirdSelectedSize == "")
            {
                MessageBox.Show("Please select a size first.");
                return;
            }

            MessageBox.Show("Item: " + thirdProduct.Description +
                            "\nSize: " + thirdSelectedSize +
                            "\nPrice: $" + labelSuppPrice.Text);
        }

        private void buttonCart3_Click(object sender, EventArgs e)
        {
            if (thirdProduct == null || thirdSelectedSize == "")
            {
                MessageBox.Show("Please select a size first.");
                return;
            }

            string row = thirdProduct.Id + "," +
                         thirdProduct.Description + "," +
                         thirdSelectedSize + "," +
                         labelSuppPrice.Text;

            AddToCart(row);

            MessageBox.Show("Added to cart:\n" + thirdProduct.Description +
                            "\nSize: " + thirdSelectedSize +
                            "\nPrice: $" + labelSuppPrice.Text);
        }

        private void buttonTracsuitBuyNow_Click(object sender, EventArgs e)
        {
            Payment pmnt = new Payment();
            pmnt.Show();
            this.Hide();
        }

        private void buttonBottleBuyNow_Click(object sender, EventArgs e)
        {
            Payment pmnt = new Payment();
            pmnt.Show();
            this.Hide();
        }

        private void buttonSuppBuyNow_Click(object sender, EventArgs e)
        {
            Payment pmnt = new Payment();
            pmnt.Show();
            this.Hide();
        }

        private void buttonPersonalTraining_Click(object sender, EventArgs e)
        {
            Profile prfl = new Profile();
            prfl.Show();
            this.Hide();
        }

        private void buttonPersonalTrainer_Click(object sender, EventArgs e)
        {
            PersonalTriner prsltrnr = new PersonalTriner();
            prsltrnr.Show();
            this.Hide();
        }

        private void ButtonCart_Click(object sender, EventArgs e)
        {
            new CartForm(this).Show();
            this.Hide();
        }

        private void labelHeading_Click(object sender, EventArgs e)
        {

        }

        private void Store_Load_1(object sender, EventArgs e)
        {

        }
    }
}