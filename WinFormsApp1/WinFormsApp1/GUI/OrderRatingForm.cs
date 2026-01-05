using System;
using System.Drawing;
using System.Windows.Forms;
using WinFormsApp1.Backend;

namespace WinFormsApp1.GUI
{
    public partial class OrderRatingForm : Form
    {
        private Order order;
        private Customer customer;
        private ComboBox cmbRating;
        private TextBox txtMessage;
        private Button btnSubmit, btnCancel;
        
        public OrderRatingForm(Order selectedOrder, Customer currentCustomer)
        {
            order = selectedOrder;
            customer = currentCustomer;
            InitializeComponent();
        }
        
        private void InitializeComponent()
        {
            this.Size = new Size(450, 400);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Text = $"Rate Order #{order.Id}";
            this.BackColor = Color.White;
            
            var lblTitle = new Label
            {
                Text = $"Rate Your Order Experience",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Size = new Size(400, 30),
                Location = new Point(25, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };
            
            var lblOrderInfo = new Label
            {
                Text = $"Order #{order.Id} - {order.OrderDate:yyyy-MM-dd} - {order.TotalAmount:C}",
                Font = new Font("Segoe UI", 10),
                Size = new Size(400, 20),
                Location = new Point(25, 60),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.Gray
            };
            
            var lblRating = new Label
            {
                Text = "Overall Rating:",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Size = new Size(120, 25),
                Location = new Point(50, 100)
            };
            
            cmbRating = new ComboBox
            {
                Size = new Size(200, 25),
                Location = new Point(180, 100),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbRating.Items.AddRange(new[] { 
                "⭐ 1 - Very Poor", 
                "⭐⭐ 2 - Poor", 
                "⭐⭐⭐ 3 - Average", 
                "⭐⭐⭐⭐ 4 - Good", 
                "⭐⭐⭐⭐⭐ 5 - Excellent" 
            });
            
            var lblMessage = new Label
            {
                Text = "Your Feedback (Optional):",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Size = new Size(200, 25),
                Location = new Point(50, 150)
            };
            
            txtMessage = new TextBox
            {
                Size = new Size(330, 120),
                Location = new Point(50, 180),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                PlaceholderText = "Share your experience with this order..."
            };
            
            btnSubmit = new Button
            {
                Text = "SUBMIT RATING",
                Size = new Size(130, 40),
                Location = new Point(100, 320),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnSubmit.FlatAppearance.BorderSize = 0;
            btnSubmit.Click += BtnSubmit_Click;
            
            btnCancel = new Button
            {
                Text = "CANCEL",
                Size = new Size(100, 40),
                Location = new Point(250, 320),
                BackColor = Color.Gray,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => this.Close();
            
            this.Controls.AddRange(new Control[] {
                lblTitle, lblOrderInfo, lblRating, cmbRating,
                lblMessage, txtMessage, btnSubmit, btnCancel
            });
        }
        
        private void BtnSubmit_Click(object? sender, EventArgs e)
        {
            try
            {
                if (cmbRating.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select a rating.", "Rating Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                int rating = cmbRating.SelectedIndex + 1; // Convert to 1-5 scale
                string message = txtMessage.Text.Trim();
                
                // Create order review and save to database
                var orderReview = new OrderReview
                {
                    OrderId = order.Id,
                    CustomerUsername = customer.Username,
                    Rating = rating,
                    Message = message,
                    ReviewDate = DateTime.Now
                };
                
                if (StoreEngine.AddOrderReview(orderReview))
                {
                    MessageBox.Show($"Thank you for your feedback!\\n\\nRating: {rating}/5 stars\\nYour feedback helps us improve our service.", 
                        "Feedback Submitted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("This order has already been reviewed or there was an error saving your review.", 
                        "Review Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error submitting feedback: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
    
    // Simple class to hold order feedback data
    public class OrderFeedback
    {
        public int OrderId { get; set; }
        public string CustomerUsername { get; set; } = string.Empty;
        public int Rating { get; set; }
        public string Message { get; set; } = string.Empty;
        public DateTime FeedbackDate { get; set; }
    }
}