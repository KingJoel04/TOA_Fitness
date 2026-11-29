using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace TOA_Fitness
{
    // Store page.
    // Shows three products loaded from products.csv. For each product the member picks a size,
    // sees the price for that size and can add it to the cart (saved in cart.csv)
    // or go straight to Payment. The Cart button opens the Cart page.
    public partial class Store : Form
    {
        // All products read from products.csv
        List<Product> products = new List<Product>();

        // Product 1 (track suit): the product shown, its chosen size and its position in the list
        Product currentProduct;
        string selectedSize = "";
        int currentIndex = 0;

        // Product 2 (water bottle): the product shown and its chosen size
        Product secondProduct;
        string secondSelectedSize = "";

        // Product 3 (supplement): the product shown and its chosen size
        Product thirdProduct;
        string thirdSelectedSize = "";

        // Path to cart.csv in the running folder (bin\Debug). Every item added to the cart is saved here.
        string FilePath1 = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "cart.csv");

        // Number of items in the cart (shown on the Cart button)
        int cartCount = 0;

        public Store()
        {
            InitializeComponent();
            this.Load += Store_Load;   // run Store_Load when the page opens

            // Connect the size radio buttons of product 1 (track suit: M, L, XL)
            radioButtonSIzeTrackSuitM.Click += SizeRadioButton_Click;
            radioButtonTrackSuitL.Click += SizeRadioButton_Click;
            radioButtonTrackSuitXL.Click += SizeRadioButton_Click;

            // Connect the size radio buttons of product 2 (bottle: 0.5L, 1L)
            radioButtonBottleM2.Click += SecondSizeRadioButton_Click;
            radioButtonL2Bottle.Click += SecondSizeRadioButton_Click;

            // Connect the size radio buttons of product 3 (supplement: 0.5KG, 1KG)
            radioButtonSupM3.Click += ThirdSizeRadioButton_Click;
            radioButtonSupL.Click += ThirdSizeRadioButton_Click;

            // Connect each Add to Cart button to its code
            buttonTrackSuitCart.Click += buttonCart1_Click;
            buttonBottleCart.Click += buttonBottleCart_Click;
            buttonSuppCart.Click += buttonCart3_Click;

            // Refresh the cart count whenever the store is shown again
            // (for example after returning from the Cart page)
            this.VisibleChanged += (s, e) =>
            {
                if (!Visible) return;
                CartManager.Load();                              // re-read cart.csv
                cartCount = CartManager.Count;                   // total number of items
                ButtonCart.Text = "Cart (" + cartCount + ")";
            };
        }

        // ---------- Sidebar ----------

        // Dashboard button: open the Dashboard
        private void buttonDeshBoard_Click(object sender, EventArgs e)
        {
            Dashboard db = new Dashboard();
            db.Show();
            this.Hide();
        }

        // Membership button: open the Membership page
        private void buttonMembership_Click(object sender, EventArgs e)
        {
            Membership ms = new Membership();
            ms.Show();
            this.Hide();
        }

        // ---------- Loading ----------

        // Runs when the Store opens: loads the products from products.csv
        // and sets up the cart count.
        private void Store_Load(object sender, EventArgs e)
        {
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "products.csv");
            if (File.Exists(filePath))
            {
                string[] lines = File.ReadAllLines(filePath);

                // Start at line 1 to skip the header line
                for (int i = 1; i < lines.Length; i++)
                {
                    if (string.IsNullOrWhiteSpace(lines[i])) continue;   // skip blank lines

                    // Each line is: Id, Description, PriceM, PriceL, PriceXL
                    string[] parts = lines[i].Split(',');
                    if (parts.Length < 5) continue;                      // skip incomplete lines

                    Product p = new Product();
                    p.Id = parts[0].Trim();
                    p.Description = parts[1].Trim();
                    p.PriceM = parts[2].Trim();
                    p.PriceL = parts[3].Trim();
                    p.PriceXL = parts[4].Trim();
                    products.Add(p);
                }

                // Show the first three products on the page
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

        // Adds one row to cart.csv and updates the number on the Cart button
        private void AddToCart(string row)
        {
            // Make sure the cart file exists (with its header line)
            if (!File.Exists(FilePath1))
            {
                File.WriteAllText(FilePath1, "ID,Description,Size,Price" + Environment.NewLine);
            }

            File.AppendAllText(FilePath1, row + Environment.NewLine);
            cartCount++;
            ButtonCart.Text = "Cart (" + cartCount + ")";
        }

        // --- PRODUCT 1 (track suit) ---

        // Shows product 1 on the page, with size L selected by default
        private void ShowProduct(int index)
        {
            currentIndex = index;
            currentProduct = products[currentIndex];
            labelTracSuitDescripstin.Text = currentProduct.Description;
            radioButtonTrackSuitL.Checked = true;
            selectedSize = "L";
            labelPriceTracsuit.Text = currentProduct.PriceL;
        }

        // Runs when a size is clicked: remembers the size and updates the price shown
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

        // Shows the next product in the list (or a message if there are no more)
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

        // Shows a summary of product 1 (item, size, price)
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

        // Add to Cart for product 1: saves the item as a row in cart.csv
        private void buttonCart1_Click(object sender, EventArgs e)
        {
            if (currentProduct == null || selectedSize == "")
            {
                MessageBox.Show("Please select a size first.");
                return;
            }

            // Row format: ID,Description,Size,Price
            string row = currentProduct.Id + "," +
                         currentProduct.Description + "," +
                         selectedSize + "," +
                         labelPriceTracsuit.Text;

            AddToCart(row);

            MessageBox.Show("Added to cart:\n" + currentProduct.Description +
                            "\nSize: " + selectedSize +
                            "\nPrice: $" + labelPriceTracsuit.Text);
        }

        // --- PRODUCT 2 (water bottle) ---

        // Shows product 2 on the page, with size 1L selected by default
        private void ShowSecondProduct(Product p)
        {
            secondProduct = p;
            labelBottleDescription.Text = secondProduct.Description;
            radioButtonL2Bottle.Checked = true;
            secondSelectedSize = "1L";
            labelBottlePrice.Text = secondProduct.PriceL;
        }

        // Runs when a bottle size is clicked: remembers the size and updates the price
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

        // Shows a summary of product 2 (item, size, price)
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

        // Add to Cart for product 2: saves the item as a row in cart.csv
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

        // --- PRODUCT 3 (supplement) ---

        // Shows product 3 on the page, with size 0.5KG selected by default
        private void ShowThirdProduct(Product p)
        {
            thirdProduct = p;
            labelSuppDescription.Text = thirdProduct.Description;
            radioButtonSupM3.Checked = true;
            thirdSelectedSize = "0.5KG";
            labelSuppPrice.Text = thirdProduct.PriceM;
        }

        // Runs when a supplement size is clicked: remembers the size and updates the price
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

        // Shows a summary of product 3 (item, size, price)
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

        // Add to Cart for product 3: saves the item as a row in cart.csv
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

        // ---------- Buy Now buttons: go straight to the Payment page ----------

        // Buy Now for product 1
        private void buttonTracsuitBuyNow_Click(object sender, EventArgs e)
        {
            Payment pmnt = new Payment();
            pmnt.Show();
            this.Hide();
        }

        // Buy Now for product 2
        private void buttonBottleBuyNow_Click(object sender, EventArgs e)
        {
            Payment pmnt = new Payment();
            pmnt.Show();
            this.Hide();
        }

        // Buy Now for product 3
        private void buttonSuppBuyNow_Click(object sender, EventArgs e)
        {
            Payment pmnt = new Payment();
            pmnt.Show();
            this.Hide();
        }

        // ---------- More sidebar buttons ----------

        // This sidebar button opens the Profile page
        private void buttonPersonalTraining_Click(object sender, EventArgs e)
        {
            Profile prfl = new Profile();
            prfl.Show();
            this.Hide();
        }

        // Personal Trainer button: open the Personal Trainer page
        private void buttonPersonalTrainer_Click(object sender, EventArgs e)
        {
            PersonalTriner prsltrnr = new PersonalTriner();
            prsltrnr.Show();
            this.Hide();
        }

        // Cart button: open the Cart page (it returns to this page when closed)
        private void ButtonCart_Click(object sender, EventArgs e)
        {
            new CartForm(this).Show();
            this.Hide();
        }
    }
}