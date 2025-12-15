namespace Windows_Test
{
    public partial class login : Form
    {
        public login()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (!checkBox1.Checked)
                textBox2.PasswordChar = '\0';
            else
                textBox2.PasswordChar = '*';
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            do
            {
                // Initialize
                string sUserName = textBox1.Text.ToLower();
                string sPassword = textBox2.Text;
                Home home = new Home(sUserName);

                // check UserName and password
                if (!((sUserName == "farid" && sPassword == "1111") ||
                    (sUserName == "ahmed" && sPassword == "2222") ||
                    (sUserName == "slahe" && sPassword == "3333")))
                {
                    label2.Text = "Invalid Date";
                    textBox1.Clear();
                    textBox2.Clear();
                }
                else
                {
                    this.Hide();
                    home.Show();
                }
            } while (string.IsNullOrEmpty(label2.Text));

        }

        private void login_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            string Name = textBox1.Text;
        }
    }
}
