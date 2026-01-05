using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using WinFormsApp1.Backend;

namespace WinFormsApp1.GUI
{
    public partial class ReviewForm : Form
    {
        private Product product;
        private Customer customer;
        private ComboBox cmbRating;
        private TextBox txtReview;
        private Button btnSubmit, btnCancel;
        private DataGridView dgvReviews;
        
        public ReviewForm(Product selectedProduct, Customer currentCustomer = null)
        {
            product = selectedProduct;
            customer = currentCustomer;
            InitializeComponent();
            LoadExistingReviews();
        }
        
        private void InitializeComponent()
        {
            this.Size = new Size(600, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Text = "Rate & Review Product";
            
            var lblTitle = new Label
            {
                Text = $"📝 Review: {product.Name}",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Size = new Size(550, 30),
                Location = new Point(25, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };
            
            var lblCurrentRating = new Label
            {
                Text = $"⭐ Current Rating: {product.Rating:F1}/5 ({product.ReviewCount} reviews)",
                Size = new Size(300, 20),
                Location = new Point(25, 60),
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            
            if (customer != null)
            {
                var lblRating = new Label { Text = "Your Rating:", Size = new Size(100, 20), Location = new Point(25, 100) };
                cmbRating = new ComboBox 
                { 
                    Size = new Size(150, 25), 
                    Location = new Point(25, 125),
                    DropDownStyle = ComboBoxStyle.DropDownList
                };
                cmbRating.Items.AddRange(new[] { "⭐ 1 - Poor", "⭐⭐ 2 - Fair", "⭐⭐⭐ 3 - Good", "⭐⭐⭐⭐ 4 - Very Good", "⭐⭐⭐⭐⭐ 5 - Excellent" });
                
                var lblReview = new Label { Text = "Your Review:", Size = new Size(100, 20), Location = new Point(200, 100) };
                txtReview = new TextBox 
                { 
                    Size = new Size(350, 50), 
                    Location = new Point(200, 125),
                    Multiline = true,
                    ScrollBars = ScrollBars.Vertical,
                    PlaceholderText = "Share your experience with this product..."
                };
                
                btnSubmit = new Button
                {
                    Text = "✅ SUBMIT REVIEW",
                    Size = new Size(140, 35),
                    Location = new Point(25, 190),
                    BackColor = Color.FromArgb(46, 204, 113),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat
                };
                btnSubmit.Click += BtnSubmit_Click;
                
                this.Controls.AddRange(new Control[] { lblRating, cmbRating, lblReview, txtReview, btnSubmit });
            }
            
            btnCancel = new Button
            {
                Text = "❌ CLOSE",
                Size = new Size(100, 35),
                Location = new Point(customer != null ? 180 : 25, 190),
                BackColor = Color.Gray,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnCancel.Click += (s, e) => this.DialogResult = DialogResult.Cancel;
            
            // Reviews display
            var lblExistingReviews = new Label
            {
                Text = "📋 Customer Reviews:",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Size = new Size(200, 25),
                Location = new Point(25, 240)
            };
            
            dgvReviews = new DataGridView
            {
                Size = new Size(550, 200),
                Location = new Point(25, 270),
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            
            this.Controls.AddRange(new Control[] {
                lblTitle, lblCurrentRating, btnCancel, lblExistingReviews, dgvReviews
            });
        }
        
        private void LoadExistingReviews()
        {
            var reviews = StoreEngine.GetProductReviews(product.Id);
            dgvReviews.DataSource = reviews.Select(r => new
            {
                Customer = r.CustomerUsername,
                Rating = new string('⭐', r.Rating),
                Comment = r.Comment,
                Date = r.ReviewDate.ToString("yyyy-MM-dd")
            }).ToList();
        }
        
        private void BtnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbRating.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select a rating.", "Validation Error");
                    return;
                }
                
                var rating = cmbRating.SelectedIndex + 1;
                var comment = txtReview.Text.Trim();
                
                var review = new Review
                {
                    ProductId = product.Id,
                    CustomerUsername = customer.Username,
                    Rating = rating,
                    Comment = comment
                };
                
                if (StoreEngine.AddReview(review))
                {
                    MessageBox.Show("Thank you for your review!", "Success");
                    LoadExistingReviews();
                    this.DialogResult = DialogResult.OK;
                }
                else
                {
                    MessageBox.Show("Failed to submit review.", "Error");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error submitting review: {ex.Message}", "Error");
            }
        }
    }
}