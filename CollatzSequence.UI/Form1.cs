namespace CollatzSequence.UI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private async void buttonCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                string input = textBoxInput.Text.Trim();

                buttonCalculate.Enabled = false;
                buttonClear.Enabled = false;

                CollatzSequence.Core.CollatzResult result = await Task.Run(() => CollatzSequence.Core.CollatzCalculator.Calculate(input));

                textBoxResultEven.Text = result.Operations2k.ToString();
                textBoxResultOdd.Text = result.Operations3k1.ToString();
                textBoxResultMax.Text = result.MaximumMember.ToString();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Invalid input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                buttonCalculate.Enabled = true;
                buttonClear.Enabled = true;
            }
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            textBoxInput.Text = string.Empty;
            textBoxResultEven.Text = string.Empty;
            textBoxResultOdd.Text = string.Empty;
            textBoxResultMax.Text = string.Empty;
        }
    }
}
