using WinFormsApp1.Backend;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Create an instance of your backend
            var backend = new DataProcessor();

            // Get the result from the backend
            string result = backend.GetMessage("Hello from GUI!");

            // Show it on the GUI
            MessageBox.Show(result);
        }
    }
}
