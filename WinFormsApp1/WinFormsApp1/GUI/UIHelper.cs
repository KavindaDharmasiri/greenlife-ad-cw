using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace WinFormsApp1.GUI
{
    public static class UIHelper
    {
        // Modern Color Palette
        public static readonly Color PrimaryBlue = Color.FromArgb(52, 152, 219);
        public static readonly Color PrimaryGreen = Color.FromArgb(46, 204, 113);
        public static readonly Color PrimaryRed = Color.FromArgb(231, 76, 60);
        public static readonly Color PrimaryOrange = Color.FromArgb(230, 126, 34);
        public static readonly Color PrimaryPurple = Color.FromArgb(155, 89, 182);
        public static readonly Color DarkGray = Color.FromArgb(52, 73, 94);
        public static readonly Color LightGray = Color.FromArgb(236, 240, 241);
        public static readonly Color White = Color.White;
        public static readonly Color TextDark = Color.FromArgb(44, 62, 80);
        
        // Create modern button with hover effects
        public static Button CreateModernButton(string text, Color bgColor, Point location, Size size)
        {
            var button = new Button
            {
                Text = text,
                Size = size,
                Location = location,
                BackColor = bgColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.BorderColor = bgColor;
            
            // Add hover effects
            var originalColor = bgColor;
            var hoverColor = ControlPaint.Light(bgColor, 0.2f);
            
            button.MouseEnter += (s, e) => {
                button.BackColor = hoverColor;
                button.FlatAppearance.BorderColor = hoverColor;
            };
            
            button.MouseLeave += (s, e) => {
                button.BackColor = originalColor;
                button.FlatAppearance.BorderColor = originalColor;
            };
            
            return button;
        }
        
        // Create modern text box
        public static TextBox CreateModernTextBox(Point location, Size size, string placeholder = "")
        {
            var textBox = new TextBox
            {
                Size = size,
                Location = location,
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = LightGray,
                ForeColor = TextDark
            };
            
            if (!string.IsNullOrEmpty(placeholder))
            {
                textBox.Text = placeholder;
                textBox.ForeColor = Color.Gray;
                
                textBox.Enter += (s, e) => {
                    if (textBox.Text == placeholder)
                    {
                        textBox.Text = "";
                        textBox.ForeColor = TextDark;
                    }
                };
                
                textBox.Leave += (s, e) => {
                    if (string.IsNullOrWhiteSpace(textBox.Text))
                    {
                        textBox.Text = placeholder;
                        textBox.ForeColor = Color.Gray;
                    }
                };
            }
            
            return textBox;
        }
        
        // Create modern label
        public static Label CreateModernLabel(string text, Point location, Font font = null, Color? color = null)
        {
            return new Label
            {
                Text = text,
                Location = location,
                Font = font ?? new Font("Segoe UI", 10),
                ForeColor = color ?? TextDark,
                AutoSize = true,
                BackColor = Color.Transparent
            };
        }
        
        // Create card panel with shadow
        public static Panel CreateCardPanel(Point location, Size size, Color? bgColor = null)
        {
            var panel = new Panel
            {
                Location = location,
                Size = size,
                BackColor = bgColor ?? White,
                BorderStyle = BorderStyle.None
            };
            
            panel.Paint += (s, e) => {
                // Draw shadow
                using (var shadowBrush = new SolidBrush(Color.FromArgb(30, 0, 0, 0)))
                {
                    e.Graphics.FillRectangle(shadowBrush, 3, 3, panel.Width - 3, panel.Height - 3);
                }
                
                // Draw border
                using (var borderPen = new Pen(Color.FromArgb(200, 200, 200), 1))
                {
                    e.Graphics.DrawRectangle(borderPen, 0, 0, panel.Width - 1, panel.Height - 1);
                }
            };
            
            return panel;
        }
        
        // Create modern DataGridView
        public static DataGridView CreateModernDataGridView(Point location, Size size)
        {
            var dgv = new DataGridView
            {
                Location = location,
                Size = size,
                BackgroundColor = White,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = White,
                    ForeColor = TextDark,
                    SelectionBackColor = PrimaryBlue,
                    SelectionForeColor = White,
                    Font = new Font("Segoe UI", 9)
                },
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = DarkGray,
                    ForeColor = White,
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    Alignment = DataGridViewContentAlignment.MiddleLeft
                },
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                RowHeadersVisible = false,
                EnableHeadersVisualStyles = false
            };
            
            return dgv;
        }
        
        // Simple icons using text symbols
        public static class Icons
        {
            public const string Dashboard = "📊";
            public const string Products = "📦";
            public const string Customers = "👥";
            public const string Orders = "📋";
            public const string Reports = "📈";
            public const string Settings = "⚙️";
            public const string Search = "🔍";
            public const string Cart = "🛒";
            public const string User = "👤";
            public const string Logout = "🚪";
            public const string Add = "➕";
            public const string Edit = "✏️";
            public const string Delete = "🗑️";
            public const string Save = "💾";
            public const string Cancel = "❌";
            public const string Star = "⭐";
            public const string Discount = "🏷️";
            public const string Money = "💰";
        }
        
        // Add fade in animation
        public static void FadeIn(Control control, int duration = 300)
        {
            var timer = new System.Windows.Forms.Timer { Interval = 10 };
            double opacity = 0;
            var increment = 1.0 / (duration / 10);
            
            timer.Tick += (s, e) => {
                opacity += increment;
                if (opacity >= 1)
                {
                    opacity = 1;
                    timer.Stop();
                    timer.Dispose();
                }
                
                // Simple fade effect by changing background color alpha
                if (control is Form form)
                {
                    form.Opacity = opacity;
                }
            };
            
            timer.Start();
        }
    }
}