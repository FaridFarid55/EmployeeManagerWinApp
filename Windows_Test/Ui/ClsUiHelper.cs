

namespace Windows_Test.Ui
{
    public static class ClsUiHelper
    {
        public static string GetSkills(params CheckBox[] myCheckSkills)
        {
            string sSkills = string.Empty;
            foreach (CheckBox skills in myCheckSkills)  if (skills.Checked) sSkills += skills.Text + " , ";

            return sSkills;
        }

        public static void CleanForm(Control myControl)
        {
            foreach (Control item in myControl.Controls)
            {
                if (item is TextBox || item is ComboBox) item.Text = string.Empty;
                if (item is CheckBox)  ((CheckBox)item).Checked = false;
                if (item is Panel || item is GroupBox) CleanForm(item);
            }
        }

        public static bool MyValidation(string pormpt, string message)
        {
            if (string.IsNullOrWhiteSpace(pormpt))
            {
                MessageBox.Show($"{message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
              //  pormpt.Focus();
                return false;
            }
            return true;
        }
    }
}
