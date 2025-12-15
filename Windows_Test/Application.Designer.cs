
namespace Windows_Test
{
    partial class Application
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Application));
            BaseRepet = new GroupBox();
            textReport_New = new TextBox();
            panel3 = new Panel();
            Counte_New = new Label();
            label4 = new Label();
            Right_All_New = new Button();
            Right_New = new Button();
            Left_New = new Button();
            Left_All_New = new Button();
            panel2 = new Panel();
            Hash = new Label();
            textCounter = new Label();
            label3 = new Label();
            Right_All = new Button();
            Right = new Button();
            Left = new Button();
            Left_All = new Button();
            textReport = new TextBox();
            Print = new Button();
            Perview = new Button();
            PageSetup = new Button();
            panel1 = new Panel();
            Reset = new Button();
            Gender = new GroupBox();
            SelectFamale = new RadioButton();
            SelectMal = new RadioButton();
            add = new Button();
            show = new Button();
            StatusList = new ComboBox();
            Status = new Label();
            textBox6 = new TextBox();
            Password_Input = new Label();
            Job_Input = new TextBox();
            Job = new Label();
            LastName_Input = new TextBox();
            LastName = new Label();
            Type_Input = new ComboBox();
            Type = new Label();
            label7 = new Label();
            label6 = new Label();
            progressBar_Arabic = new ProgressBar();
            progressBar_English = new ProgressBar();
            textArabice = new TextBox();
            Arabic = new Label();
            textEnglish = new TextBox();
            English = new Label();
            Skils = new GroupBox();
            SelectCompute = new CheckBox();
            SelectLanaguage = new CheckBox();
            SelectWebDevobor = new CheckBox();
            SelectPorblamSolving = new CheckBox();
            BrthDay_DataTime = new DateTimePicker();
            BrthDay = new Label();
            FirstName_Input = new TextBox();
            FirstNam = new Label();
            BaseRepet.SuspendLayout();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            panel1.SuspendLayout();
            Gender.SuspendLayout();
            Skils.SuspendLayout();
            SuspendLayout();
            // 
            // BaseRepet
            // 
            BaseRepet.BackColor = Color.Transparent;
            BaseRepet.Controls.Add(textReport_New);
            BaseRepet.Controls.Add(panel3);
            BaseRepet.Controls.Add(panel2);
            BaseRepet.Controls.Add(textReport);
            BaseRepet.Controls.Add(Print);
            BaseRepet.Controls.Add(Perview);
            BaseRepet.Controls.Add(PageSetup);
            BaseRepet.Font = new Font("Trebuchet MS", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BaseRepet.ForeColor = SystemColors.ButtonFace;
            BaseRepet.Location = new Point(376, 11);
            BaseRepet.Name = "BaseRepet";
            BaseRepet.Size = new Size(383, 602);
            BaseRepet.TabIndex = 30;
            BaseRepet.TabStop = false;
            BaseRepet.Text = "Report";
            // 
            // textReport_New
            // 
            textReport_New.BackColor = Color.SlateBlue;
            textReport_New.BorderStyle = BorderStyle.None;
            textReport_New.Font = new Font("Trebuchet MS", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textReport_New.Location = new Point(24, 219);
            textReport_New.Multiline = true;
            textReport_New.Name = "textReport_New";
            textReport_New.Size = new Size(339, 184);
            textReport_New.TabIndex = 37;
            // 
            // panel3
            // 
            panel3.Controls.Add(Counte_New);
            panel3.Controls.Add(label4);
            panel3.Controls.Add(Right_All_New);
            panel3.Controls.Add(Right_New);
            panel3.Controls.Add(Left_New);
            panel3.Controls.Add(Left_All_New);
            panel3.Location = new Point(24, 539);
            panel3.Name = "panel3";
            panel3.Size = new Size(325, 56);
            panel3.TabIndex = 36;
            // 
            // Counte_New
            // 
            Counte_New.AutoSize = true;
            Counte_New.BackColor = Color.Transparent;
            Counte_New.ForeColor = Color.SlateBlue;
            Counte_New.Location = new Point(146, 23);
            Counte_New.Name = "Counte_New";
            Counte_New.Size = new Size(0, 20);
            Counte_New.TabIndex = 54;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Trebuchet MS", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.SlateBlue;
            label4.Location = new Point(20, -1);
            label4.Name = "label4";
            label4.Size = new Size(138, 20);
            label4.TabIndex = 53;
            label4.Text = "Manger Controlr : ";
            // 
            // Right_All_New
            // 
            Right_All_New.BackColor = Color.SlateBlue;
            Right_All_New.Font = new Font("Trebuchet MS", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Right_All_New.ForeColor = SystemColors.ActiveCaptionText;
            Right_All_New.Location = new Point(275, 23);
            Right_All_New.Name = "Right_All_New";
            Right_All_New.Size = new Size(34, 23);
            Right_All_New.TabIndex = 39;
            Right_All_New.Text = ">|";
            Right_All_New.UseVisualStyleBackColor = false;
            Right_All_New.Click += Right_All_New_Click;
            // 
            // Right_New
            // 
            Right_New.BackColor = Color.SlateBlue;
            Right_New.Font = new Font("Trebuchet MS", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Right_New.ForeColor = SystemColors.ActiveCaptionText;
            Right_New.Location = new Point(214, 20);
            Right_New.Name = "Right_New";
            Right_New.Size = new Size(34, 23);
            Right_New.TabIndex = 38;
            Right_New.Text = ">";
            Right_New.UseVisualStyleBackColor = false;
            Right_New.Click += Right_New_Click;
            // 
            // Left_New
            // 
            Left_New.BackColor = Color.SlateBlue;
            Left_New.Font = new Font("Trebuchet MS", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Left_New.ForeColor = SystemColors.ActiveCaptionText;
            Left_New.Location = new Point(77, 20);
            Left_New.Name = "Left_New";
            Left_New.Size = new Size(34, 23);
            Left_New.TabIndex = 37;
            Left_New.Text = "<";
            Left_New.UseVisualStyleBackColor = false;
            Left_New.Click += Left_New_Click;
            // 
            // Left_All_New
            // 
            Left_All_New.BackColor = Color.SlateBlue;
            Left_All_New.Font = new Font("Trebuchet MS", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Left_All_New.ForeColor = SystemColors.ActiveCaptionText;
            Left_All_New.Location = new Point(21, 23);
            Left_All_New.Name = "Left_All_New";
            Left_All_New.Size = new Size(34, 23);
            Left_All_New.TabIndex = 36;
            Left_All_New.Text = "|<";
            Left_All_New.UseVisualStyleBackColor = false;
            Left_All_New.Click += Left_All_New_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(Hash);
            panel2.Controls.Add(textCounter);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(Right_All);
            panel2.Controls.Add(Right);
            panel2.Controls.Add(Left);
            panel2.Controls.Add(Left_All);
            panel2.Location = new Point(24, 462);
            panel2.Name = "panel2";
            panel2.Size = new Size(325, 71);
            panel2.TabIndex = 35;
            // 
            // Hash
            // 
            Hash.AutoSize = true;
            Hash.BackColor = Color.Transparent;
            Hash.Font = new Font("Trebuchet MS", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Hash.ForeColor = Color.SlateBlue;
            Hash.Location = new Point(14, 54);
            Hash.Name = "Hash";
            Hash.Size = new Size(14, 20);
            Hash.TabIndex = 53;
            Hash.Text = " ";
            // 
            // textCounter
            // 
            textCounter.AutoSize = true;
            textCounter.BackColor = Color.Transparent;
            textCounter.ForeColor = Color.SlateBlue;
            textCounter.Location = new Point(146, 26);
            textCounter.Name = "textCounter";
            textCounter.Size = new Size(0, 20);
            textCounter.TabIndex = 41;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Trebuchet MS", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.SlateBlue;
            label3.Location = new Point(14, 0);
            label3.Name = "label3";
            label3.Size = new Size(155, 20);
            label3.TabIndex = 52;
            label3.Text = "Employee Controlr : ";
            // 
            // Right_All
            // 
            Right_All.BackColor = Color.SlateBlue;
            Right_All.Font = new Font("Trebuchet MS", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Right_All.ForeColor = SystemColors.ActiveCaptionText;
            Right_All.Location = new Point(275, 23);
            Right_All.Name = "Right_All";
            Right_All.Size = new Size(34, 23);
            Right_All.TabIndex = 39;
            Right_All.Text = ">|";
            Right_All.UseVisualStyleBackColor = false;
            Right_All.Click += Right_All_Click;
            // 
            // Right
            // 
            Right.BackColor = Color.SlateBlue;
            Right.Font = new Font("Trebuchet MS", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Right.ForeColor = SystemColors.ActiveCaptionText;
            Right.Location = new Point(214, 20);
            Right.Name = "Right";
            Right.Size = new Size(34, 23);
            Right.TabIndex = 38;
            Right.Text = ">";
            Right.UseVisualStyleBackColor = false;
            Right.Click += Right_Click;
            // 
            // Left
            // 
            Left.BackColor = Color.SlateBlue;
            Left.Font = new Font("Trebuchet MS", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Left.ForeColor = SystemColors.ActiveCaptionText;
            Left.Location = new Point(77, 20);
            Left.Name = "Left";
            Left.Size = new Size(34, 23);
            Left.TabIndex = 37;
            Left.Text = "<";
            Left.UseVisualStyleBackColor = false;
            Left.Click += Left_Click;
            // 
            // Left_All
            // 
            Left_All.BackColor = Color.SlateBlue;
            Left_All.Font = new Font("Trebuchet MS", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Left_All.ForeColor = SystemColors.ActiveCaptionText;
            Left_All.Location = new Point(21, 23);
            Left_All.Name = "Left_All";
            Left_All.Size = new Size(34, 23);
            Left_All.TabIndex = 36;
            Left_All.Text = "|<";
            Left_All.UseVisualStyleBackColor = false;
            Left_All.Click += Left_All_Click;
            // 
            // textReport
            // 
            textReport.BackColor = Color.SlateBlue;
            textReport.BorderStyle = BorderStyle.FixedSingle;
            textReport.Font = new Font("Trebuchet MS", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textReport.Location = new Point(24, 24);
            textReport.Multiline = true;
            textReport.Name = "textReport";
            textReport.Size = new Size(339, 370);
            textReport.TabIndex = 34;
            // 
            // Print
            // 
            Print.BackColor = Color.SlateBlue;
            Print.FlatAppearance.BorderSize = 0;
            Print.FlatStyle = FlatStyle.Flat;
            Print.ForeColor = SystemColors.ActiveCaptionText;
            Print.Location = new Point(261, 413);
            Print.Name = "Print";
            Print.Size = new Size(102, 31);
            Print.TabIndex = 3;
            Print.Text = "Print";
            Print.UseVisualStyleBackColor = false;
            Print.Click += Print_Click;
            // 
            // Perview
            // 
            Perview.BackColor = Color.SlateBlue;
            Perview.FlatAppearance.BorderSize = 0;
            Perview.FlatStyle = FlatStyle.Flat;
            Perview.ForeColor = SystemColors.ActiveCaptionText;
            Perview.Location = new Point(141, 413);
            Perview.Name = "Perview";
            Perview.Size = new Size(102, 31);
            Perview.TabIndex = 2;
            Perview.Text = "Perview";
            Perview.UseVisualStyleBackColor = false;
            // 
            // PageSetup
            // 
            PageSetup.BackColor = Color.SlateBlue;
            PageSetup.FlatAppearance.BorderSize = 0;
            PageSetup.FlatStyle = FlatStyle.Flat;
            PageSetup.ForeColor = SystemColors.ActiveCaptionText;
            PageSetup.Location = new Point(24, 415);
            PageSetup.Name = "PageSetup";
            PageSetup.Size = new Size(102, 31);
            PageSetup.TabIndex = 1;
            PageSetup.Text = "Page Setup";
            PageSetup.UseVisualStyleBackColor = false;
            PageSetup.Click += PageSetup_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Transparent;
            panel1.Controls.Add(Reset);
            panel1.Controls.Add(Gender);
            panel1.Controls.Add(add);
            panel1.Controls.Add(show);
            panel1.Controls.Add(StatusList);
            panel1.Controls.Add(Status);
            panel1.Controls.Add(textBox6);
            panel1.Controls.Add(Password_Input);
            panel1.Controls.Add(Job_Input);
            panel1.Controls.Add(Job);
            panel1.Controls.Add(LastName_Input);
            panel1.Controls.Add(LastName);
            panel1.Controls.Add(Type_Input);
            panel1.Controls.Add(Type);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(progressBar_Arabic);
            panel1.Controls.Add(progressBar_English);
            panel1.Controls.Add(textArabice);
            panel1.Controls.Add(Arabic);
            panel1.Controls.Add(textEnglish);
            panel1.Controls.Add(English);
            panel1.Controls.Add(Skils);
            panel1.Controls.Add(BrthDay_DataTime);
            panel1.Controls.Add(BrthDay);
            panel1.Controls.Add(FirstName_Input);
            panel1.Controls.Add(FirstNam);
            panel1.Location = new Point(-7, -14);
            panel1.Name = "panel1";
            panel1.Size = new Size(377, 627);
            panel1.TabIndex = 31;
            // 
            // Reset
            // 
            Reset.BackColor = Color.SlateBlue;
            Reset.FlatAppearance.BorderSize = 0;
            Reset.FlatStyle = FlatStyle.Flat;
            Reset.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Reset.ForeColor = SystemColors.ActiveCaptionText;
            Reset.Location = new Point(263, 564);
            Reset.Name = "Reset";
            Reset.Size = new Size(102, 31);
            Reset.TabIndex = 34;
            Reset.Text = "Reset";
            Reset.UseVisualStyleBackColor = false;
            Reset.Click += Reset_Click;
            // 
            // Gender
            // 
            Gender.BackColor = Color.Transparent;
            Gender.Controls.Add(SelectFamale);
            Gender.Controls.Add(SelectMal);
            Gender.Font = new Font("Trebuchet MS", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Gender.ForeColor = SystemColors.ButtonFace;
            Gender.Location = new Point(32, 224);
            Gender.Name = "Gender";
            Gender.Size = new Size(301, 59);
            Gender.TabIndex = 53;
            Gender.TabStop = false;
            Gender.Text = "Gender :";
            // 
            // SelectFamale
            // 
            SelectFamale.AutoSize = true;
            SelectFamale.Location = new Point(159, 29);
            SelectFamale.Name = "SelectFamale";
            SelectFamale.Size = new Size(78, 24);
            SelectFamale.TabIndex = 1;
            SelectFamale.Text = "Female";
            SelectFamale.UseVisualStyleBackColor = true;
            // 
            // SelectMal
            // 
            SelectMal.AutoSize = true;
            SelectMal.Checked = true;
            SelectMal.Location = new Point(34, 29);
            SelectMal.Name = "SelectMal";
            SelectMal.Size = new Size(60, 24);
            SelectMal.TabIndex = 0;
            SelectMal.TabStop = true;
            SelectMal.Text = "Male";
            SelectMal.UseVisualStyleBackColor = true;
            // 
            // add
            // 
            add.BackColor = Color.SlateBlue;
            add.FlatAppearance.BorderSize = 0;
            add.FlatStyle = FlatStyle.Flat;
            add.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            add.ForeColor = SystemColors.ActiveCaptionText;
            add.Location = new Point(144, 564);
            add.Name = "add";
            add.Size = new Size(102, 31);
            add.TabIndex = 33;
            add.Text = "add";
            add.UseVisualStyleBackColor = false;
            add.Click += add_Click;
            // 
            // show
            // 
            show.BackColor = Color.SlateBlue;
            show.FlatAppearance.BorderSize = 0;
            show.FlatStyle = FlatStyle.Flat;
            show.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            show.ForeColor = SystemColors.ActiveCaptionText;
            show.Location = new Point(26, 564);
            show.Name = "show";
            show.Size = new Size(102, 31);
            show.TabIndex = 32;
            show.Text = "Show";
            show.UseVisualStyleBackColor = false;
            show.Click += show_Click;
            // 
            // StatusList
            // 
            StatusList.FormattingEnabled = true;
            StatusList.Items.AddRange(new object[] { "Marrid", "Singl" });
            StatusList.Location = new Point(137, 195);
            StatusList.Name = "StatusList";
            StatusList.Size = new Size(200, 23);
            StatusList.Sorted = true;
            StatusList.TabIndex = 52;
            StatusList.Text = "Singl";
            // 
            // Status
            // 
            Status.AutoSize = true;
            Status.BackColor = Color.Transparent;
            Status.Font = new Font("Trebuchet MS", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Status.Location = new Point(33, 194);
            Status.Name = "Status";
            Status.Size = new Size(103, 20);
            Status.TabIndex = 51;
            Status.Text = "Status       :  ";
            // 
            // textBox6
            // 
            textBox6.BackColor = SystemColors.InactiveBorder;
            textBox6.BorderStyle = BorderStyle.FixedSingle;
            textBox6.Location = new Point(140, 125);
            textBox6.Multiline = true;
            textBox6.Name = "textBox6";
            textBox6.PasswordChar = '*';
            textBox6.Size = new Size(200, 20);
            textBox6.TabIndex = 50;
            // 
            // Password_Input
            // 
            Password_Input.AutoSize = true;
            Password_Input.BackColor = Color.Transparent;
            Password_Input.Font = new Font("Trebuchet MS", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Password_Input.Location = new Point(36, 125);
            Password_Input.Name = "Password_Input";
            Password_Input.Size = new Size(98, 20);
            Password_Input.TabIndex = 49;
            Password_Input.Text = "Password   : ";
            // 
            // Job_Input
            // 
            Job_Input.BackColor = SystemColors.InactiveBorder;
            Job_Input.BorderStyle = BorderStyle.FixedSingle;
            Job_Input.Location = new Point(140, 160);
            Job_Input.Multiline = true;
            Job_Input.Name = "Job_Input";
            Job_Input.Size = new Size(200, 20);
            Job_Input.TabIndex = 48;
            // 
            // Job
            // 
            Job.AutoSize = true;
            Job.BackColor = Color.Transparent;
            Job.Font = new Font("Trebuchet MS", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Job.Location = new Point(36, 158);
            Job.Name = "Job";
            Job.Size = new Size(95, 20);
            Job.TabIndex = 47;
            Job.Text = "Job           :";
            // 
            // LastName_Input
            // 
            LastName_Input.BackColor = SystemColors.InactiveBorder;
            LastName_Input.BorderStyle = BorderStyle.FixedSingle;
            LastName_Input.Location = new Point(140, 99);
            LastName_Input.Multiline = true;
            LastName_Input.Name = "LastName_Input";
            LastName_Input.Size = new Size(200, 20);
            LastName_Input.TabIndex = 33;
            // 
            // LastName
            // 
            LastName.AutoSize = true;
            LastName.BackColor = Color.Transparent;
            LastName.Font = new Font("Trebuchet MS", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LastName.Location = new Point(36, 99);
            LastName.Name = "LastName";
            LastName.Size = new Size(98, 20);
            LastName.TabIndex = 32;
            LastName.Text = "LastName  : ";
            // 
            // Type_Input
            // 
            Type_Input.FormattingEnabled = true;
            Type_Input.Items.AddRange(new object[] { "Employee", "Manger" });
            Type_Input.Location = new Point(140, 26);
            Type_Input.Name = "Type_Input";
            Type_Input.Size = new Size(200, 23);
            Type_Input.TabIndex = 46;
            Type_Input.Text = "Employee";
            // 
            // Type
            // 
            Type.AutoSize = true;
            Type.BackColor = Color.Transparent;
            Type.Font = new Font("Trebuchet MS", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Type.Location = new Point(39, 25);
            Type.Name = "Type";
            Type.Size = new Size(94, 20);
            Type.TabIndex = 45;
            Type.Text = "Type        : ";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.Font = new Font("Trebuchet MS", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(176, 509);
            label7.Name = "label7";
            label7.Size = new Size(18, 18);
            label7.TabIndex = 44;
            label7.Text = "%";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Trebuchet MS", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(176, 476);
            label6.Name = "label6";
            label6.Size = new Size(18, 18);
            label6.TabIndex = 43;
            label6.Text = "%";
            // 
            // progressBar_Arabic
            // 
            progressBar_Arabic.Location = new Point(199, 504);
            progressBar_Arabic.Name = "progressBar_Arabic";
            progressBar_Arabic.Size = new Size(138, 23);
            progressBar_Arabic.TabIndex = 42;
            // 
            // progressBar_English
            // 
            progressBar_English.BackColor = SystemColors.ActiveCaptionText;
            progressBar_English.Location = new Point(199, 473);
            progressBar_English.Name = "progressBar_English";
            progressBar_English.Size = new Size(138, 23);
            progressBar_English.TabIndex = 41;
            // 
            // textArabice
            // 
            textArabice.BackColor = SystemColors.InactiveBorder;
            textArabice.BorderStyle = BorderStyle.FixedSingle;
            textArabice.Location = new Point(140, 504);
            textArabice.Multiline = true;
            textArabice.Name = "textArabice";
            textArabice.Size = new Size(30, 20);
            textArabice.TabIndex = 40;
            textArabice.TextChanged += textArabice_TextChanged;
            textArabice.KeyPress += textArabice_KeyPress;
            // 
            // Arabic
            // 
            Arabic.AutoSize = true;
            Arabic.BackColor = Color.Transparent;
            Arabic.Font = new Font("Trebuchet MS", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Arabic.Location = new Point(36, 504);
            Arabic.Name = "Arabic";
            Arabic.Size = new Size(85, 20);
            Arabic.TabIndex = 39;
            Arabic.Text = "Arabic     :";
            // 
            // textEnglish
            // 
            textEnglish.BackColor = SystemColors.InactiveBorder;
            textEnglish.BorderStyle = BorderStyle.FixedSingle;
            textEnglish.Location = new Point(140, 474);
            textEnglish.Multiline = true;
            textEnglish.Name = "textEnglish";
            textEnglish.Size = new Size(30, 20);
            textEnglish.TabIndex = 38;
            textEnglish.TextChanged += textEnglish_TextChanged;
            textEnglish.KeyPress += textEnglish_KeyPress;
            // 
            // English
            // 
            English.AutoSize = true;
            English.BackColor = Color.Transparent;
            English.Font = new Font("Trebuchet MS", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            English.Location = new Point(36, 474);
            English.Name = "English";
            English.Size = new Size(84, 20);
            English.TabIndex = 37;
            English.Text = "English    :";
            // 
            // Skils
            // 
            Skils.BackColor = Color.Transparent;
            Skils.Controls.Add(SelectCompute);
            Skils.Controls.Add(SelectLanaguage);
            Skils.Controls.Add(SelectWebDevobor);
            Skils.Controls.Add(SelectPorblamSolving);
            Skils.Font = new Font("Trebuchet MS", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Skils.ForeColor = SystemColors.ButtonFace;
            Skils.Location = new Point(36, 350);
            Skils.Name = "Skils";
            Skils.Size = new Size(301, 96);
            Skils.TabIndex = 36;
            Skils.TabStop = false;
            Skils.Text = "Skills : ";
            // 
            // SelectCompute
            // 
            SelectCompute.AutoSize = true;
            SelectCompute.Location = new Point(152, 26);
            SelectCompute.Name = "SelectCompute";
            SelectCompute.Size = new Size(97, 24);
            SelectCompute.TabIndex = 5;
            SelectCompute.Text = "Computer";
            SelectCompute.UseVisualStyleBackColor = true;
            // 
            // SelectLanaguage
            // 
            SelectLanaguage.AutoSize = true;
            SelectLanaguage.Location = new Point(21, 26);
            SelectLanaguage.Name = "SelectLanaguage";
            SelectLanaguage.Size = new Size(103, 24);
            SelectLanaguage.TabIndex = 4;
            SelectLanaguage.Text = "Lanaguage";
            SelectLanaguage.UseVisualStyleBackColor = true;
            // 
            // SelectWebDevobor
            // 
            SelectWebDevobor.AutoSize = true;
            SelectWebDevobor.Location = new Point(21, 56);
            SelectWebDevobor.Name = "SelectWebDevobor";
            SelectWebDevobor.Size = new Size(123, 24);
            SelectWebDevobor.TabIndex = 3;
            SelectWebDevobor.Text = "Web devebor";
            SelectWebDevobor.UseVisualStyleBackColor = true;
            // 
            // SelectPorblamSolving
            // 
            SelectPorblamSolving.AutoSize = true;
            SelectPorblamSolving.Location = new Point(150, 56);
            SelectPorblamSolving.Name = "SelectPorblamSolving";
            SelectPorblamSolving.Size = new Size(139, 24);
            SelectPorblamSolving.TabIndex = 2;
            SelectPorblamSolving.Text = "Porblam Solving";
            SelectPorblamSolving.TextAlign = ContentAlignment.MiddleRight;
            SelectPorblamSolving.UseVisualStyleBackColor = true;
            // 
            // BrthDay_DataTime
            // 
            BrthDay_DataTime.Location = new Point(137, 310);
            BrthDay_DataTime.Name = "BrthDay_DataTime";
            BrthDay_DataTime.Size = new Size(200, 23);
            BrthDay_DataTime.TabIndex = 32;
            // 
            // BrthDay
            // 
            BrthDay.AutoSize = true;
            BrthDay.BackColor = Color.Transparent;
            BrthDay.Font = new Font("Trebuchet MS", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BrthDay.Location = new Point(32, 310);
            BrthDay.Name = "BrthDay";
            BrthDay.Size = new Size(100, 20);
            BrthDay.TabIndex = 31;
            BrthDay.Text = "Brith Day   : ";
            // 
            // FirstName_Input
            // 
            FirstName_Input.BackColor = SystemColors.InactiveBorder;
            FirstName_Input.BorderStyle = BorderStyle.FixedSingle;
            FirstName_Input.Location = new Point(140, 64);
            FirstName_Input.Multiline = true;
            FirstName_Input.Name = "FirstName_Input";
            FirstName_Input.Size = new Size(200, 20);
            FirstName_Input.TabIndex = 30;
            // 
            // FirstNam
            // 
            FirstNam.AutoSize = true;
            FirstNam.BackColor = Color.Transparent;
            FirstNam.Font = new Font("Trebuchet MS", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            FirstNam.Location = new Point(39, 64);
            FirstNam.Name = "FirstNam";
            FirstNam.Size = new Size(97, 20);
            FirstNam.TabIndex = 29;
            FirstNam.Text = "FirstNam   : ";
            // 
            // Application
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlText;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(786, 620);
            Controls.Add(panel1);
            Controls.Add(BaseRepet);
            ForeColor = SystemColors.ControlLightLight;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            ImeMode = ImeMode.Disable;
            Name = "Application";
            BaseRepet.ResumeLayout(false);
            BaseRepet.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            Gender.ResumeLayout(false);
            Gender.PerformLayout();
            Skils.ResumeLayout(false);
            Skils.PerformLayout();
            ResumeLayout(false);
        }


        #endregion
        private GroupBox groupBox3;
        private Button PageSetup;
        private Button Print;
        private Button Perview;
        private Panel panel1;
        private Label label7;
        private Label label6;
        private ProgressBar progressBar_Arabic;
        internal ProgressBar progressBar_English;
        private TextBox textArabice;
        private Label Arabic;
        private TextBox textEnglish;
        private Label English;
        private GroupBox Skils;
        public CheckBox SelectCompute;
        public CheckBox SelectLanaguage;
        public CheckBox SelectWebDevobor;
        public CheckBox SelectPorblamSolving;
        private DateTimePicker BrthDay_DataTime;
        private Label BrthDay;
        private TextBox FirstName_Input;
        private Label FirstNam;
        private ComboBox Type_Input;
        private Label Type;
        private TextBox LastName_Input;
        private Label LastName;
        private TextBox textBox6;
        private Label Password_Input;
        private TextBox Job_Input;
        private Label Job;
        private ComboBox StatusList;
        private Label Status;
        private GroupBox Gender;
        private RadioButton SelectFamale;
        private RadioButton SelectMal;
        private Button Reset;
        private Button add;
        private Button show;
        private GroupBox BaseRepet;
        private TextBox textReport;
        private Panel panel2;
        private Button Left_All;
        private Button Right_All;
        private Button Right;
        private Button Left;
        private Label textCounter;
        private Panel panel3;
        private Button Right_All_New;
        private Button Right_New;
        private Button Left_New;
        private Button Left_All_New;
        private Label label3;
        private Label label4;
        private Label Hash;
        private Label Counte_New;
        private TextBox textReport_New;
    }
}