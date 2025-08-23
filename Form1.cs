using System.Data.OleDb;
using System.Text;
using System.Windows.Forms;

namespace A01_Calculator
{
    public partial class Form1 : Form
    {
        private bool isNewEntry = true;
        private int originalWidth;
        string operation = "";
        double firstNum = 0;
        string dbPath = @"C:\LOCALDB\Calculator.accdb";
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {
            DisplayDBToTb();
            this.Width = 253;
            originalWidth = this.Width;
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            if (this.Width >= 370)
            {
                this.Width = originalWidth;
            }
            else
            {
                this.Width = 370;
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Load_Key(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            if (isNewEntry)
            {
                txtDisplay.Text = "";
                isNewEntry = false;
            }
            if (btn.Text != "." && txtDisplay.Text == "0")
            {
                txtDisplay.Text = btn.Text;
                txtEquation.Text += btn.Text;
                return;
            }

            int dotCount = txtDisplay.Text.Count(c => c == '.');

            if (dotCount >= 1)
            {
                if (btn.Text != ".")
                {
                    txtDisplay.Text += btn.Text;
                    txtEquation.Text += btn.Text;
                }
            }
            else if (txtDisplay.Text == "" && btn.Text == ".")
            {
                txtDisplay.Text = "0.";
                txtEquation.Text = "0.";
            }
            else
            {
                txtDisplay.Text += btn.Text;
                if (txtDisplay.Text.Contains(".."))
                {
                    txtDisplay.Text = txtDisplay.Text.Replace("..", ".");
                }
                txtEquation.Text += btn.Text;
            }


        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtDisplay.Text = "0";
            isNewEntry = true;

            if (!string.IsNullOrWhiteSpace(operation) && txtEquation.Text.Contains(operation))
            {
                int opIndex = txtEquation.Text.LastIndexOf(operation);
                if (opIndex >= 0)
                {
                    txtEquation.Text = txtEquation.Text.Substring(0, opIndex + operation.Length + 1);
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {

        }

        private void Operator(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            if (double.TryParse(txtDisplay.Text, out firstNum))
            {
                operation = btn.Text;
                isNewEntry = true;
                txtEquation.Text = firstNum.ToString() + " " + operation + " ";
            }
        }

        private void total()
        {
            double secondNum = 0;
            double result = 0;
            if (!double.TryParse(txtDisplay.Text, out secondNum))
            {
                MessageBox.Show("Please enter a valid number.");
            }

            switch (operation)
            {
                case "+":
                    result = firstNum + secondNum;
                    break;
                case "-":
                    result = firstNum - secondNum;
                    break;
                case "*":
                    result = firstNum * secondNum;
                    break;
                case "/":
                    if (secondNum == 0)
                    {
                        MessageBox.Show("Cannot divide by zero.", "Pogi ni jerome");
                        return;
                    }
                    result = firstNum / secondNum;
                    break;
                default:
                    MessageBox.Show("Please select an operation.", "Error");
                    return;
            }
            txtDisplay.Text = result.ToString();
            txtEquation.Text += " = " + result.ToString();
            isNewEntry = true;
            InsertEquationToDatabase(txtEquation.Text);
            DisplayDBToTb();
        }

        private void btnEqual_Click(object sender, EventArgs e)
        {
            total();
        }

        private void InsertEquationToDatabase(string equationText)
        {
            string connStr = $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={dbPath};";
            string InsertQuery = "INSERT INTO tbl_Calculator_History (Equation) VALUES (@equation)";
            using (OleDbConnection conn = new OleDbConnection(connStr))
            {
                try
                {
                    conn.Open();
                    OleDbCommand insertCmd = new OleDbCommand(InsertQuery, conn);
                    insertCmd.Parameters.AddWithValue("@equation", equationText);
                    insertCmd.ExecuteNonQuery();

                    conn.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Enter inserting equation: " + ex.Message);
                }
            }
        }

        private void btnErase_Click(object sender, EventArgs e)
        {
            if (txtDisplay.Text.Length > 0)
            {
                txtDisplay.Text = txtDisplay.Text.Substring(0, txtDisplay.Text.Length - 1);

                if (txtEquation.Text.Length > 0)
                {
                    txtEquation.Text = txtEquation.Text.Substring(0, txtEquation.Text.Length - 1);
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            txtDisplay.Text = "0";
            txtEquation.Clear();
            operation = "";
            firstNum = 0;
            isNewEntry = true;
        }

        private void DisplayDBToTb()
        {
            string dbPath = @"C:\LOCALDB\Calculator.accdb";
            string connStr = $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source ={dbPath}";
            string query = "SELECT Equation FROM tbl_Calculator_History order by ID desc";

            using (OleDbConnection conn = new OleDbConnection(connStr))
            {
                try
                {
                    conn.Open();
                    OleDbCommand cmd = new OleDbCommand(query, conn);
                    OleDbDataReader reader = cmd.ExecuteReader();
                    StringBuilder sb = new StringBuilder();

                    while (reader.Read())
                    {
                        string equation = reader["Equation"].ToString();
                        sb.AppendLine(equation);
                    }

                    txtHistory.Multiline = true;
                    txtHistory.ScrollBars = ScrollBars.Vertical;
                    txtHistory.Text = sb.ToString();
                    reader.Close();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }
    }
}
