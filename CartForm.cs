using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace TOA_Fitness
{
    // Built entirely in code: no Designer needed.
    public class CartForm : Form
    {
        private readonly Form _previous;   // the store page to return to
        private bool _goingToPayment;
        private FlowLayoutPanel flpItems;
        private Label lblCount, lblItemsValue, lblSubtotalValue, lblTotalValue;
        private Button btnBuy, btnContinue;

        // ---------- Palette (matches the rest of the app) ----------
        private static readonly Color Navy = Color.FromArgb(0, 0, 30);
        private static readonly Color Card = Color.FromArgb(27, 30, 34);
        private static readonly Color CardHover = Color.FromArgb(38, 42, 48);
        private static readonly Color Border = Color.FromArgb(45, 50, 58);
        private static readonly Color Accent = Color.FromArgb(0, 122, 204);
        private static readonly Color AccentHover = Color.FromArgb(28, 151, 234);
        private static readonly Color Muted = Color.FromArgb(150, 155, 165);
        private static readonly Color Danger = Color.FromArgb(200, 60, 60);

        public CartForm(Form previous)
        {
            _previous = previous;

            Text = "Cart";
            BackColor = Navy;
            ForeColor = Color.White;
            DoubleBuffered = true;

            if (previous != null)
            {
                StartPosition = FormStartPosition.Manual;
                Location = previous.Location;
                Size = previous.Size;
            }
            else
            {
                StartPosition = FormStartPosition.CenterScreen;
                Size = new Size(1100, 700);
            }
            MinimumSize = new Size(900, 560);

            BuildUi();
            CartManager.Load();   // read cart.csv
            LoadCart();

            // Closing the cart (Continue Shopping or the X) brings the store back.
            FormClosed += (s, e) =>
            {
                if (!_goingToPayment && _previous != null && !_previous.IsDisposed)
                    _previous.Show();
            };
        }

        // =====================================================
        //  LAYOUT
        // =====================================================
        private void BuildUi()
        {
            // Fill control first, then the edge-docked ones.
            flpItems = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                BackColor = Navy,
                Padding = new Padding(30, 14, 10, 20)
            };
            flpItems.Resize += (s, e) => ResizeRows();
            Controls.Add(flpItems);

            // Right: order summary
            var host = new Panel
            {
                Dock = DockStyle.Right,
                Width = 370,
                BackColor = Navy,
                Padding = new Padding(10, 14, 30, 30)
            };
            Controls.Add(host);

            var summary = new Panel { Dock = DockStyle.Fill, BackColor = Card };
            MakeRounded(summary, 14);
            host.Controls.Add(summary);
            BuildSummary(summary);

            // Top: header
            var header = new Panel { Dock = DockStyle.Top, Height = 100, BackColor = Navy };
            Controls.Add(header);

            header.Controls.Add(new Label
            {
                Text = "Your Cart",
                Font = new Font("Georgia", 26f, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(30, 14)
            });
            lblCount = new Label
            {
                ForeColor = Muted,
                Font = new Font("Segoe UI", 11f),
                AutoSize = true,
                Location = new Point(34, 64)
            };
            header.Controls.Add(lblCount);
            header.Controls.Add(new Panel { Dock = DockStyle.Bottom, Height = 1, BackColor = Border });
        }

        private void BuildSummary(Panel p)
        {
            p.Controls.Add(new Label
            {
                Text = "Order Summary",
                Font = new Font("Segoe UI", 15f, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(24, 24)
            });

            lblItemsValue = SummaryRow(p, "Items", 84, false);
            lblSubtotalValue = SummaryRow(p, "Subtotal", 118, false);

            p.Controls.Add(new Panel
            {
                BackColor = Border,
                Height = 1,
                Width = 282,
                Location = new Point(24, 158),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            });

            lblTotalValue = SummaryRow(p, "Total", 174, true);

            btnBuy = StyledButton("Buy Now", Accent, AccentHover);
            btnBuy.SetBounds(24, 240, 282, 50);
            btnBuy.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnBuy.Font = new Font("Segoe UI", 12f, FontStyle.Bold);
            btnBuy.Click += BtnBuy_Click;
            p.Controls.Add(btnBuy);

            btnContinue = StyledButton("Continue Shopping", Card, CardHover);
            btnContinue.SetBounds(24, 302, 282, 46);
            btnContinue.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnContinue.FlatAppearance.BorderSize = 1;
            btnContinue.FlatAppearance.BorderColor = Border;
            btnContinue.Click += (s, e) => Close();
            p.Controls.Add(btnContinue);
        }

        private Label SummaryRow(Panel p, string text, int y, bool big)
        {
            var font = new Font("Segoe UI", big ? 14f : 11f, big ? FontStyle.Bold : FontStyle.Regular);

            p.Controls.Add(new Label
            {
                Text = text,
                Font = font,
                ForeColor = big ? Color.White : Muted,
                AutoSize = true,
                Location = new Point(24, y)
            });

            var value = new Label
            {
                Font = font,
                ForeColor = Color.White,
                AutoSize = false,
                Size = new Size(150, big ? 28 : 24),
                Location = new Point(156, y),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            p.Controls.Add(value);
            return value;
        }

        // =====================================================
        //  CART CONTENT
        // =====================================================
        private int RowWidth =>
            Math.Max(520, flpItems.ClientSize.Width - flpItems.Padding.Horizontal - SystemInformation.VerticalScrollBarWidth);

        private void ResizeRows()
        {
            int w = RowWidth;
            foreach (Control c in flpItems.Controls)
                c.Width = w;
        }

        private void LoadCart()
        {
            flpItems.SuspendLayout();
            flpItems.Controls.Clear();

            if (CartManager.Items.Count == 0)
                flpItems.Controls.Add(BuildEmptyState());
            else
                foreach (var item in CartManager.Items.ToList())
                    flpItems.Controls.Add(BuildRow(item));

            int count = CartManager.Items.Sum(i => i.Quantity);
            lblCount.Text = count == 0 ? "No items" : count == 1 ? "1 item" : $"{count} items";
            lblItemsValue.Text = count.ToString();
            lblSubtotalValue.Text = $"${CartManager.Total:0.00}";
            lblTotalValue.Text = $"${CartManager.Total:0.00}";

            btnBuy.Enabled = count > 0;
            btnBuy.BackColor = btnBuy.Enabled ? Accent : Color.FromArgb(55, 60, 68);

            ResizeRows();
            flpItems.ResumeLayout();
        }

        private Panel BuildEmptyState()
        {
            var empty = new Panel
            {
                Size = new Size(RowWidth, 220),
                BackColor = Card,
                Margin = new Padding(0, 0, 0, 12)
            };
            MakeRounded(empty, 14);

            // Last added docks at the top, so add the subtitle first.
            empty.Controls.Add(new Label
            {
                Text = "Browse the store and add something you like.",
                Dock = DockStyle.Top,
                Height = 60,
                TextAlign = ContentAlignment.TopCenter,
                Font = new Font("Segoe UI", 11f),
                ForeColor = Muted
            });
            empty.Controls.Add(new Label
            {
                Text = "Your cart is empty",
                Dock = DockStyle.Top,
                Height = 120,
                TextAlign = ContentAlignment.BottomCenter,
                Font = new Font("Segoe UI", 18f, FontStyle.Bold),
                ForeColor = Color.White
            });
            return empty;
        }

        private Panel BuildRow(CartItem item)
        {
            int w = RowWidth;
            var row = new Panel
            {
                Size = new Size(w, 84),
                BackColor = Card,
                Margin = new Padding(0, 0, 0, 12)
            };
            MakeRounded(row, 12);

            // Product picture (falls back to the first letter if there is none)
            Control thumb;
            if (item.Image != null)
            {
                thumb = new PictureBox
                {
                    Image = item.Image,
                    SizeMode = PictureBoxSizeMode.Zoom,
                    BackColor = Color.White,
                    Size = new Size(52, 52),
                    Location = new Point(16, 16)
                };
            }
            else
            {
                thumb = new Label
                {
                    Text = string.IsNullOrEmpty(item.Name) ? "?" : item.Name.Substring(0, 1).ToUpper(),
                    Size = new Size(52, 52),
                    Location = new Point(16, 16),
                    BackColor = Accent,
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 18f, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleCenter
                };
            }
            MakeRounded(thumb, 12);
            row.Controls.Add(thumb);

            // Name + unit price
            row.Controls.Add(new Label
            {
                Text = item.Name,
                Location = new Point(82, 16),
                Size = new Size(Math.Max(100, w - 390), 26),
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                ForeColor = Color.White,
                AutoEllipsis = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            });
            row.Controls.Add(new Label
            {
                Text = (string.IsNullOrEmpty(item.Size) ? "" : $"Size {item.Size}  \u00B7  ") + $"${item.Price:0.00} each",
                Location = new Point(82, 46),
                AutoSize = true,
                Font = new Font("Segoe UI", 10f),
                ForeColor = Muted
            });

            // Quantity stepper
            var stepper = new Panel
            {
                Size = new Size(112, 36),
                Location = new Point(w - 292, 24),
                BackColor = Navy,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            MakeRounded(stepper, 8);

            var btnMinus = StepButton("\u2212", 2);
            btnMinus.Click += (s, e) => { CartManager.ChangeQuantity(item, -1); LoadCart(); };
            var lblQty = new Label
            {
                Text = item.Quantity.ToString(),
                Location = new Point(34, 0),
                Size = new Size(44, 36),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = Color.White
            };
            var btnPlus = StepButton("+", 80);
            btnPlus.Click += (s, e) => { CartManager.ChangeQuantity(item, 1); LoadCart(); };

            stepper.Controls.Add(btnMinus);
            stepper.Controls.Add(lblQty);
            stepper.Controls.Add(btnPlus);
            row.Controls.Add(stepper);

            // Line total
            row.Controls.Add(new Label
            {
                Text = $"${item.LineTotal:0.00}",
                Location = new Point(w - 164, 24),
                Size = new Size(100, 36),
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = Color.White,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            });

            // Remove
            var btnRemove = new Button
            {
                Text = "\u2715",
                Size = new Size(36, 36),
                Location = new Point(w - 52, 24),
                FlatStyle = FlatStyle.Flat,
                BackColor = Card,
                ForeColor = Muted,
                Font = new Font("Segoe UI Symbol", 10f),
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                UseVisualStyleBackColor = false
            };
            btnRemove.FlatAppearance.BorderSize = 0;
            btnRemove.FlatAppearance.MouseOverBackColor = Danger;
            btnRemove.FlatAppearance.MouseDownBackColor = Danger;
            btnRemove.MouseEnter += (s, e) => btnRemove.ForeColor = Color.White;
            btnRemove.MouseLeave += (s, e) => btnRemove.ForeColor = Muted;
            btnRemove.Click += (s, e) => { CartManager.Remove(item); LoadCart(); };
            MakeRounded(btnRemove, 8);
            row.Controls.Add(btnRemove);

            return row;
        }

        // =====================================================
        //  BUY
        // =====================================================
        private void BtnBuy_Click(object sender, EventArgs e)
        {
            if (CartManager.Items.Count == 0) return;

            // Go to the payment page. Don't bring the store back when this cart closes.
            _goingToPayment = true;
            new Payment().Show();
            Close();
        }

        // =====================================================
        //  STYLE HELPERS
        // =====================================================
        private Button StyledButton(string text, Color back, Color hover)
        {
            var b = new Button
            {
                Text = text,
                FlatStyle = FlatStyle.Flat,
                BackColor = back,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = hover;
            b.FlatAppearance.MouseDownBackColor = hover;
            MakeRounded(b, 10);
            return b;
        }

        private Button StepButton(string text, int x)
        {
            var b = new Button
            {
                Text = text,
                Size = new Size(30, 32),
                Location = new Point(x, 2),
                FlatStyle = FlatStyle.Flat,
                BackColor = Navy,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = Border;
            b.FlatAppearance.MouseDownBackColor = Border;
            MakeRounded(b, 6);
            return b;
        }

        // Rounded corners via the control's Region.
        private static void MakeRounded(Control c, int radius)
        {
            ApplyRound(c, radius);
            c.Resize += (s, e) => ApplyRound(c, radius);
        }

        private static void ApplyRound(Control c, int radius)
        {
            int d = radius * 2;
            if (c.Width < d || c.Height < d) return;

            var path = new GraphicsPath();
            path.AddArc(0, 0, d, d, 180, 90);
            path.AddArc(c.Width - d, 0, d, d, 270, 90);
            path.AddArc(c.Width - d, c.Height - d, d, d, 0, 90);
            path.AddArc(0, c.Height - d, d, d, 90, 90);
            path.CloseFigure();
            c.Region = new Region(path);
        }
    }
}