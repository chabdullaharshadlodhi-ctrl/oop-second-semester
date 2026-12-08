using HospitalManagement.Model;
using HospitalManagement.Services;



namespace desktop_v1
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private void btnSignIn_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (username == "" || password == "")
            {
                MessageBox.Show("Please enter both username and password.", "Missing Input",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MUser user = UserService.signIn(username, password);

            if (user == null)
            {
                MessageBox.Show("Incorrect username or password.", "Login Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }

            if (user.isAdmin())
            {
                AdminForm adminForm = new AdminForm();
                this.Hide();
                adminForm.ShowDialog();
                txtPassword.Clear();
                this.Show();
            }
            else if (user.role == "Patient")
            {
                PatientForm patientForm = new PatientForm(user);
                this.Hide();
                patientForm.ShowDialog();
                txtPassword.Clear();
                this.Show();
            }
            else
            {
                MessageBox.Show("Unknown role.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnSignUp_Click(object sender, EventArgs e)
        {
            SignUpForm signUpForm = new SignUpForm();
            this.Hide();
            signUpForm.ShowDialog();
            this.Show();
        }
    }
}
