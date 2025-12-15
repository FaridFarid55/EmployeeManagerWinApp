// Ignore Spelling: Cls


using System.Text;

namespace Windows_Test.Bl
{
    public enum enStatus { Single = 1, Married }
    public enum enGender { Mal = 1, Female }
    public enum enType { Employee = 1, Manger }
    public class ClsEmployee
    {
        // Initialize
        private readonly enType _type;
        private string? _password;
        private DateTime _dataOfBerth;

        // Constrictor
        public ClsEmployee()
        {

        }
        public ClsEmployee(enType employee)
        {
            _type = employee;
        }

        // Property 
        public int Id { get; set; }
        public string Type { get; set; } = default!;
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
        public string FullName { get => FirstName + " " + LastName; }   //Read only get only 
        public string Password { set => _password = value; }            // Set Only 
        public string Job { get; set; } = default!;
        public string Status { get; set; } = default!;
        public string Gender { get; set; } = default!;
        public DateTime DataOfBerth { get => _dataOfBerth; set => _dataOfBerth = value; }
        public string Skills { get; set; } = default!;
        public string EnglishLng { get; set; } = default!;
        public string ArabicLng { get; set; } = default!;

        // Method
        public string GetPassword()
        {
            return _password;
        }
        public string ShowInfo()
        {
            //   string   &    StringBuilder
            StringBuilder sb = new StringBuilder();

            sb.Append($" ------------------- your {Type} ----------{Environment.NewLine} ");
            sb.Append($"--------------------------------------------------{Environment.NewLine}");
            sb.Append($"Your Full Name      :  {FullName}  {Environment.NewLine}");
            sb.Append($"Your Job            :  {Job}  {Environment.NewLine}");
            sb.Append($"Your Status         :  {Status}  {Environment.NewLine}");
            sb.Append($"Your Gender         :  {Gender}  {Environment.NewLine}");
            sb.Append($"Your Date of Birth  :  {DataOfBerth}   {Environment.NewLine}");
            sb.Append($"Your Skills         :  {Skills}  {Environment.NewLine}");
            sb.Append($"English             :  {EnglishLng}  {Environment.NewLine}");
            sb.Append($"Arabic              :  {ArabicLng}  {Environment.NewLine}");
            sb.Append($"--------------------------------------------------{Environment.NewLine}");
            sb.Append($"------------------- End -------------------------{Environment.NewLine} ");


            // return result
            return sb.ToString();
        }



    }
}
