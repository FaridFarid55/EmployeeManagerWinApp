using Windows_Test.Bl;
using Windows_Test.Ui;

namespace Windows_Test
{
    public partial class Application : Form
    {
        // ===================== State =====================
        int nCurrentEmployee = -1;
        int nCurrentManager = -1;

        int nCountEmployee = 0;
        int nCountManager = 0;

        List<ClsEmployee> listEmployees = new List<ClsEmployee>
        {
            new ClsEmployee{ Id =1 ,Type="Employee", FirstName="Farid", LastName="Farid", Job="Software Engineer", DataOfBerth = DateTime.Now , Gender="Male", Skills = "C#", Password = "1234", EnglishLng = "90", ArabicLng= "100", Status = "Active"},
            new ClsEmployee{ Id =2 ,Type="Employee", FirstName="OMR", LastName="Ali", Job="Team Leader", DataOfBerth = DateTime.Now , Gender="Male", Skills = "C#", Password = "1234", EnglishLng= "90", ArabicLng = "100", Status = "Active"},
            new ClsEmployee{ Id =3 ,Type="Employee", FirstName="MO'MAN", LastName="Ahmed", Job="Team Leader", DataOfBerth = DateTime.Now , Gender="Male", Skills = "C#", Password = "1234", EnglishLng= "60", ArabicLng = "90", Status = "Active"}
        };

        List<ClsManger> listManagers = new List<ClsManger>
        {
            new ClsManger{ Id =1 ,Type="Manager", FirstName="Ahmed", LastName="Farid", Job="Team Leader", DataOfBerth = DateTime.Now , Gender="Male", Skills = "C#", Password = "1234", EnglishLng = "90", ArabicLng= "100", Status = "Active"},
            new ClsManger{ Id =2 ,Type="Manager", FirstName="Mostafa", LastName="Ali", Job="HR", DataOfBerth = DateTime.Now , Gender="Male", Skills = "C#", Password = "1234", EnglishLng= "90", ArabicLng = "100", Status = "Active"},
            new ClsManger{ Id =3 ,Type="Manager", FirstName="Nada", LastName="Sayed", Job="Doctor", DataOfBerth = DateTime.Now , Gender="Female", Skills = "C#", Password = "1234", EnglishLng= "60", ArabicLng = "90", Status = "Active"}
        };

        // ===================== Constructor =====================
        public Application()
        {
            InitializeComponent();
            UpdateCounters();
        }

        // ===================== Helpers =====================
        private int GenerateEmployeeId() =>
            listEmployees.Any() ? listEmployees.Max(x => x.Id) + 1 : 1;

        private int GenerateManagerId() =>
            listManagers.Any() ? listManagers.Max(x => x.Id) + 1 : 1;

        private void UpdateCounters()
        {
            textCounter.Text = $"{nCountEmployee}/{listEmployees.Count}";
            Counte_New.Text = $"{nCountManager}/{listManagers.Count}";
        }

        private void ValidatePercentage(TextBox box, ProgressBar bar)
        {
            if (!byte.TryParse(box.Text, out byte value) || value > 100)
            {
                box.Clear();
                bar.Value = 0;
                box.Focus();
            }
            else bar.Value = value;
        }

        // ===================== Show =====================
        private void show_Click(object sender, EventArgs e)
        {
            if (!ClsUiHelper.MyValidation(Type_Input.Text, "Please enter type"))
                return;

            if (Type_Input.Text == "Employee" && nCurrentEmployee >= 0)
                textReport.Text = listEmployees[nCurrentEmployee].ShowInfo();

            else if (Type_Input.Text == "Manager" && nCurrentManager >= 0)
                textReport_New.Text = listManagers[nCurrentManager].ShowInfo();
        }

        // ===================== Add =====================
        private void add_Click(object sender, EventArgs e)
        {
            if (!ClsUiHelper.MyValidation(Type_Input.Text, "Please enter type")) return;
            if (!ClsUiHelper.MyValidation(FirstName_Input.Text, "Please enter first name")) return;

            if (Type_Input.Text == "Employee")
            {
                listEmployees.Add(new ClsEmployee(enType.Employee)
                {
                    Id = GenerateEmployeeId(),
                    Type = "Employee",
                    FirstName = FirstName_Input.Text,
                    LastName = LastName_Input.Text,
                    Password = Password_Input.Text,
                    Job = Job_Input.Text,
                    Status = StatusList.Text,
                    Gender = SelectMal.Checked ? "Male" : "Female",
                    DataOfBerth = BrthDay_DataTime.Value,
                    Skills = ClsUiHelper.GetSkills(SelectLanaguage, SelectCompute, SelectWebDevobor, SelectPorblamSolving),
                    EnglishLng = textEnglish.Text,
                    ArabicLng = textArabice.Text
                });
            }
            else if (Type_Input.Text == "Manager")
            {
                listManagers.Add(new ClsManger(enType.Manger)
                {
                    Id = GenerateManagerId(),
                    Type = "Manager",
                    FirstName = FirstName_Input.Text,
                    LastName = LastName_Input.Text,
                    Password = Password_Input.Text,
                    Job = Job_Input.Text,
                    Status = StatusList.Text,
                    Gender = SelectMal.Checked ? "Male" : "Female",
                    DataOfBerth = BrthDay_DataTime.Value,
                    Skills = ClsUiHelper.GetSkills(SelectLanaguage, SelectCompute, SelectWebDevobor, SelectPorblamSolving),
                    EnglishLng = textEnglish.Text,
                    ArabicLng = textArabice.Text
                });
            }

            MessageBox.Show("Added successfully", "Success");
            ClsUiHelper.CleanForm(this);
            UpdateCounters();
        }

        // ===================== Save =====================
        private void Print_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textReport.Text) &&
                string.IsNullOrWhiteSpace(textReport_New.Text))
            {
                MessageBox.Show("No data to save");
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "Text Files|*.txt"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllText(sfd.FileName,
                    textReport.Text + Environment.NewLine + textReport_New.Text);
            }
        }

        // ===================== Reset =====================
        private void Reset_Click(object sender, EventArgs e)
        {
            ClsUiHelper.CleanForm(this);
            nCurrentEmployee = -1;
            nCurrentManager = -1;
            nCountEmployee = 0;
            nCountManager = 0;
            UpdateCounters();
        }

        // ===================== Language =====================
        private void textEnglish_TextChanged(object sender, EventArgs e) =>
            ValidatePercentage(textEnglish, progressBar_English);

        private void textArabice_TextChanged(object sender, EventArgs e) =>
            ValidatePercentage(textArabice, progressBar_Arabic);

        // ===================== Navigation Employees =====================
        private void Right_Click(object sender, EventArgs e)
        {
            if (nCurrentEmployee < listEmployees.Count - 1)
            {
                nCurrentEmployee++;
                nCountEmployee++;
                textReport.Text = listEmployees[nCurrentEmployee].ShowInfo();
                UpdateCounters();
            }
        }

        private void Left_Click(object sender, EventArgs e)
        {
            if (nCurrentEmployee > 0)
            {
                nCurrentEmployee--;
                nCountEmployee--;
                textReport.Text = listEmployees[nCurrentEmployee].ShowInfo();
                UpdateCounters();
            }
        }

        // ===================== Navigation Managers =====================
        private void Right_New_Click(object sender, EventArgs e)
        {
            if (nCurrentManager < listManagers.Count - 1)
            {
                nCurrentManager++;
                nCountManager++;
                textReport_New.Text = listManagers[nCurrentManager].ShowInfo();
                UpdateCounters();
            }
        }

        private void Left_New_Click(object sender, EventArgs e)
        {
            if (nCurrentManager > 0)
            {
                nCurrentManager--;
                nCountManager--;
                textReport_New.Text = listManagers[nCurrentManager].ShowInfo();
                UpdateCounters();
            }
        }
    }
}
