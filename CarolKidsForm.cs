using System;
using System.Windows.Forms;

namespace CarolKids
{
    public partial class CarolKidsForm : System.Windows.Forms.Form
    {
        double resultValue = 0;
        string operationPerformed = "";
        bool isOperationPerformed = false;

        public CarolKidsForm()
        {
            InitializeComponent();
        }

        private void button_Click(object sender, EventArgs e)
        {
            if ((txtDisplay.Text == "0") || (isOperationPerformed))
                txtDisplay.Clear();

            isOperationPerformed = false;
            Button button = (Button)sender;
            if (button.Text == ".")
            {
                if (!txtDisplay.Text.Contains("."))
                    txtDisplay.Text += button.Text;
            }
            else
                txtDisplay.Text += button.Text;
        }

        private void operator_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            resultValue = Double.Parse(txtDisplay.Text);
            operationPerformed = button.Text;
            isOperationPerformed = true;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtDisplay.Text = "0";
            resultValue = 0;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (txtDisplay.Text.Length > 0)
                txtDisplay.Text = txtDisplay.Text.Remove(txtDisplay.Text.Length - 1);
            if (txtDisplay.Text == "")
                txtDisplay.Text = "0";
        }

        private void btnEquals_Click(object sender, EventArgs e)
        {
            double secondValue = Double.Parse(txtDisplay.Text);
            switch (operationPerformed)
            {
                case "+": txtDisplay.Text = (resultValue + secondValue).ToString(); break;
                case "-": txtDisplay.Text = (resultValue - secondValue).ToString(); break;
                case "*": txtDisplay.Text = (resultValue * secondValue).ToString(); break;
                case "/": txtDisplay.Text = (secondValue != 0) ? (resultValue / secondValue).ToString() : "Error"; break;
            }
            isOperationPerformed = true;
        }
    }
}