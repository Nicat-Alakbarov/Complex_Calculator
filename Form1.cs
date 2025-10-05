namespace Complex_Calculator
{
    public partial class Form1 : Form
    {
        Double result = 0;
        string operation = "";
        bool operation_pressed = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void button_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            if (results.Text == "0" || operation_pressed) results.Clear();
            if (button.Text == ".")
            {
                if (!results.Text.Contains("."))
                    results.Text += button.Text;
            }
            else
            {
                results.Text += button.Text;
            }
            operation_pressed = false;
        }

        private void Operator_click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            if (!operation_pressed && operation != "")
            {
                Equals_click(sender, e);
            }
            result = Double.Parse(results.Text);
            operation = button.Text;
            information.Text = result + " " + operation + " ";
            operation_pressed = true;
        }

        private void Equals_click(object sender, EventArgs e)
        {
            switch (operation)
            {
                case "+":
                    result += Double.Parse(results.Text);
                    break;

                case "-":
                    result -= Double.Parse(results.Text);
                    break;

                case "*":
                    result *= Double.Parse(results.Text);
                    break;

                case "/":
                    if (results.Text == "0")
                    {
                        MessageBox.Show("Cannot divide by zero", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    ;
                    result /= Double.Parse(results.Text);
                    break;

                case "sqrt":
                    result = Math.Sqrt(Double.Parse(results.Text));
                    break;

                case "%":
                    result = Double.Parse(results.Text) / 100;
                    break;

                default:
                    break;
            }
            if (operation == "%" || operation == "sqrt")
            {
                information.Text += " = ";
            }
            else if (operation != "")
            {
                information.Text += results.Text + " = ";
            }

            results.Text = result.ToString();
            operation_pressed = true;
            operation = "";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            results.Text = "0";
            information.Text = "";
            result = 0;
            operation = "";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            results.Text = "0";
        }
    }
}
