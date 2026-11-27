using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace TOA_Fitness
{
    public class CartItem
    {
        public string Id { get; set; }
        public string Name { get; set; }      // the product description from products.csv
        public string Size { get; set; }      // e.g. "M", "XL", "0.5L"
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public Image Image { get; set; }      // optional product picture
        public decimal LineTotal => Price * Quantity;
    }

    // Reads and writes the same cart.csv the Store page already uses.
    // File format (one row per unit added): ID,Description,Size,Price
    public static class CartManager
    {
        private static readonly string FilePath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "cart.csv");

        // Optional: the Store registers product pictures here, keyed by product ID.
        public static Dictionary<string, Image> Images { get; } = new Dictionary<string, Image>();

        public static List<CartItem> Items { get; } = new List<CartItem>();

        public static decimal Total => Items.Sum(i => i.LineTotal);
        public static int Count => Items.Sum(i => i.Quantity);

        // Rebuild Items from cart.csv (identical ID + size rows become one item with a quantity).
        public static void Load()
        {
            Items.Clear();
            if (!File.Exists(FilePath)) return;

            string[] lines = File.ReadAllLines(FilePath);
            for (int i = 1; i < lines.Length; i++)   // line 0 is the header
            {
                if (string.IsNullOrWhiteSpace(lines[i])) continue;

                string[] parts = lines[i].Split(',');
                if (parts.Length < 4) continue;

                string id = parts[0].Trim();
                string size = parts[parts.Length - 2].Trim();
                decimal price = ParsePrice(parts[parts.Length - 1]);
                // Description is everything in the middle (safe even if it contains commas)
                string name = string.Join(",", parts.Skip(1).Take(parts.Length - 3)).Trim();

                var existing = Items.FirstOrDefault(x => x.Id == id && x.Size == size);
                if (existing != null)
                {
                    existing.Quantity++;
                }
                else
                {
                    Image img;
                    Images.TryGetValue(id, out img);
                    Items.Add(new CartItem
                    {
                        Id = id,
                        Name = name,
                        Size = size,
                        Price = price,
                        Quantity = 1,
                        Image = img
                    });
                }
            }
        }

        // Write Items back to cart.csv in the same format the Store uses.
        public static void Save()
        {
            var sb = new StringBuilder("ID,Description,Size,Price" + Environment.NewLine);
            foreach (var it in Items)
            {
                for (int n = 0; n < it.Quantity; n++)
                {
                    sb.AppendLine(it.Id + "," + it.Name + "," + it.Size + "," +
                                  it.Price.ToString("0.00", CultureInfo.InvariantCulture));
                }
            }
            File.WriteAllText(FilePath, sb.ToString());
        }

        public static void ChangeQuantity(CartItem item, int delta)
        {
            item.Quantity += delta;
            if (item.Quantity <= 0) Items.Remove(item);
            Save();
        }

        public static void Remove(CartItem item)
        {
            Items.Remove(item);
            Save();
        }

        public static void Clear()
        {
            Items.Clear();
            Save();
        }

        private static decimal ParsePrice(string text)
        {
            string cleaned = (text ?? "").Replace("$", "").Trim();
            decimal value;
            return decimal.TryParse(cleaned, NumberStyles.Number, CultureInfo.InvariantCulture, out value)
                ? value : 0m;
        }
    }
}