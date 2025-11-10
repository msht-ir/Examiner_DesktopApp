using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.Win32;
using System.Data;
using System.Diagnostics;
using static System.ComponentModel.Design.ObjectSelectorEditor;

namespace eLib
    {
    public partial class frmCNN
        {
        //private int entryStatus = 0;
        private int LoginFails = 0;
        string strConnectionName = "";
        string strConnectionAddress = "";
        string strConnectionInitialCatalog = "";
        string strConnectionUsername = "";
        string strConnectionPassword = "";
        string strDriveSerialNumber = "";
        public frmCNN ()
            {
            InitializeComponent ();
            }
        private void frmCNN_Load (object sender, EventArgs e)
            {
            Width = 555;
            Height = 405;
            string ServerName = Environment.MachineName;
            var RegistryView = Microsoft.Win32.RegistryView.Registry64;
            //clean hdd 
            Client.DeleteHtmlFiles ();
            //get SN -> ClientSN        
            Client.GetClientSN ();
            //get instance info            
            using (var hklm = RegistryKey.OpenBaseKey (RegistryHive.LocalMachine, RegistryView))
                {
                try
                    {
                    var instanceKey = hklm.OpenSubKey (@"SOFTWARE\Microsoft\Microsoft SQL Server\Instance Names\SQL", false);
                    Db.InstanceNumber = 0;
                    foreach (string instanceName in instanceKey.GetValueNames ())
                        {
                        Db.InstanceNumber = Db.InstanceNumber + 1;
                        Db.ServerName = ServerName;
                        Db.InstanceName = instanceName;
                        break;
                        }
                    }
                catch (Exception ex)
                    {
                    //MessageBox.Shoe(ex.ToString())
                    }
                }
            if (string.IsNullOrEmpty (Db.InstanceName))
                {
                Db.InstanceName = "SQLEXPRESS";
                }
            UsernameTextBox.Visible = false;
            PasswordTextBox.Visible = false;
            btnLogin.Visible = false;
            Db.DS.Tables ["tblConnections"].Clear ();
            GridCNN.DataSource = Db.DS.Tables ["tblConnections"];
            CnnFileRead ();
            switch (Client.Language)
                {
                case 0:
                        {
                        lblExit.Text = "Exit";
                        break;
                        }
                case 1:
                        {
                        lblExit.Text = "خروج";
                        break;
                        }
                }
            }
        //GridCNN
        private void FormatGridCnn ()
            {
            GridCNN.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            //GridCNN.Columns [0].Width = 40;
            //GridCNN.Columns [1].Width = 40;
            //GridCNN.Columns [2].Width = 80;
            //GridCNN.Columns [3].Width = 120;
            //GridCNN.Columns [4].Width = 120;
            //GridCNN.Columns [5].Width = 30;
            GridCNN.Columns [0].Width = 500;         // cnn name
            GridCNN.Columns [1].Visible = false;     // cnn address
            GridCNN.Columns [2].Visible = false;     // cnn initcat
            GridCNN.Columns [3].Visible = false;     // cnn usr
            GridCNN.Columns [4].Visible = false;     // cnn pwd
            GridCNN.Columns [5].Visible = false;     // hdd sn
            //Disable sort for column_haeders
            for (int i = 0, loopTo = GridCNN.Columns.Count - 1; i <= loopTo; i++)
                {
                GridCNN.Columns [i].SortMode = DataGridViewColumnSortMode.Programmatic;
                }
            GridCNN.Refresh ();
            }
        private void GridCNN_Click (object sender, EventArgs e)
            {
            UsernameTextBox.Text = "";
            UsernameTextBox.Visible = false;
            PasswordTextBox.Text = "";
            PasswordTextBox.Visible = false;
            btnLogin.Visible = false;
            }
        private void GridCNN_KeyDown (object sender, KeyEventArgs e)
            {
            switch ((int) e.KeyCode)
                {
                case 13: //enter
                case 39: //right arrow
                        {
                        Menu_Login_Click (null, null);
                        e.SuppressKeyPress = true;
                        break;
                        }
                }
            }
        private void GridCNN_CellDoubleClick (object sender, DataGridViewCellEventArgs e)
            {
            Menu_Login_Click (sender, e);
            }
        private void GridCNN_DragEnter (object sender, DragEventArgs e)
            {
            if (e.Data.GetDataPresent (DataFormats.FileDrop))
                {
                e.Effect = DragDropEffects.Copy;
                }
            }
        private void GridCNN_DragDrop (object sender, DragEventArgs e)
            {
            string [] strFiles = (string []) e.Data.GetData (DataFormats.FileDrop, false);
            eLibFile.strFilex = strFiles [0];
            FileInfo MyFile = new FileInfo (strFiles [0]);
            //if (MyFile.Extension.ToLower () == ".txt")  //if (MyFile.Name.ToLower () == "examinercnn")
            FileSystem.FileClose ();
            FileSystem.FileOpen (1, eLibFile.strFilex, OpenMode.Input);
            while (!FileSystem.EOF (1))
                {
                string strLine = FileSystem.LineInput (1);
                if (Security.Decode (strLine) == ("eLibcnn"))
                    {
                    FileSystem.FileClose ();
                    FileSystem.FileCopy (eLibFile.strFilex, Application.StartupPath + "examinercnn");
                    CnnFileRead ();
                    e.Effect = DragDropEffects.None;
                    return;
                    }
                }
            FileSystem.FileClose ();
            }
        //TextBox
        private void UsernameTextBox_TextChanged (object sender, EventArgs e)
            {
            if (Strings.Right (UsernameTextBox.Text, 1) == " ")
                {
                UsernameTextBox.Text = UsernameTextBox.Text.Trim ();
                UsernameTextBox.SelectionStart = UsernameTextBox.Text.Length;
                }
            if (string.IsNullOrEmpty (Strings.Trim (UsernameTextBox.Text)))
                {
                UsernameTextBox.Text = "Username";
                UsernameTextBox.SelectionStart = 0;
                UsernameTextBox.SelectionLength = UsernameTextBox.TextLength;
                }
            else if (UsernameTextBox.Text == "Username")
                {
                UsernameTextBox.SelectionStart = 0;
                UsernameTextBox.SelectionLength = UsernameTextBox.TextLength;
                }
            }
        private void UsernameTextBox_KeyDown (object sender, KeyEventArgs e)
            {
            switch ((int) e.KeyCode)
                {
                case 37: //left
                case 39: //right
                        {
                        if (UsernameTextBox.Text == "Username")
                            {
                            UsernameTextBox.SelectionStart = 0;
                            UsernameTextBox.SelectionLength = UsernameTextBox.TextLength;
                            e.SuppressKeyPress = true;
                            return;
                            }
                        break;
                        }
                case 40: //down
                case 13: //enter
                        {
                        if (UsernameTextBox.Text != "Username")
                            {
                            PasswordTextBox.Visible = true;
                            PasswordTextBox.Text = "Password";
                            PasswordTextBox.PasswordChar = '\0';
                            PasswordTextBox.SelectionStart = 0;
                            PasswordTextBox.SelectionLength = PasswordTextBox.TextLength;
                            PasswordTextBox.Focus ();
                            e.SuppressKeyPress = true;
                            }
                        break;
                        }
                case 38: //up
                case 27: //escape
                        {
                        if ((UsernameTextBox.Text == "") || (UsernameTextBox.Text == "Username"))
                            {
                            GridCNN.Focus ();
                            GridCNN_Click (null, null);
                            e.SuppressKeyPress = true;
                            }
                        else
                            {
                            UsernameTextBox.Text = "";
                            e.SuppressKeyPress = true;
                            }
                        break;
                        }
                }
            }
        private void PasswordTextBox_TextChanged (object sender, EventArgs e)
            {
            if (Strings.Right (PasswordTextBox.Text, 1) == " ")
                {
                PasswordTextBox.Text = PasswordTextBox.Text.Trim ();
                PasswordTextBox.SelectionStart = PasswordTextBox.Text.Length;
                }
            if (string.IsNullOrEmpty (Strings.Trim (PasswordTextBox.Text)))
                {
                btnLogin.Visible = false;
                PasswordTextBox.Text = "Password";
                PasswordTextBox.SelectionStart = 0;
                PasswordTextBox.SelectionLength = PasswordTextBox.TextLength;
                PasswordTextBox.PasswordChar = '\0';
                return;
                }
            else
                {
                btnLogin.Visible = true;
                PasswordTextBox.PasswordChar = Convert.ToChar ("-");
                }
            }
        private void PasswordTextBox_KeyDown (object sender, KeyEventArgs e)
            {
            switch ((int) e.KeyCode)
                {
                case 37: //left
                case 39: //right
                case 40: //down
                        {
                        if (PasswordTextBox.Text == "Password")
                            {
                            PasswordTextBox.SelectionStart = 0;
                            PasswordTextBox.SelectionLength = PasswordTextBox.TextLength;
                            e.SuppressKeyPress = true;
                            return;
                            }
                        break;
                        }
                case 13: //enter: LOGIN
                        {
                        btnLogin_Click (null, null);
                        e.SuppressKeyPress = true;
                        break;
                        }
                case 38: //up
                case 27: //escape
                        {
                        if ((PasswordTextBox.Text == "") || (PasswordTextBox.Text == "Password"))
                            {
                            btnLogin.Visible = false;
                            PasswordTextBox.Visible = false;
                            UsernameTextBox.Focus ();
                            }
                        else
                            {
                            PasswordTextBox.Text = "";
                            e.SuppressKeyPress = true;
                            }
                        break;
                        }
                }
            }
        private void btnLogin_Click (object sender, EventArgs e)
            {
            PasswordTextBox.Focus ();
            if (PasswordTextBox.Text != "Password")
                {
                Student.Name = UsernameTextBox.Text.Trim ();
                Student.Pass = PasswordTextBox.Text.Trim ();
                try
                    {
                    Login (Student.Name, Student.Pass);
                    }
                catch (Exception ex)
                    {
                    MessageBox.Show (ex.ToString ());
                    }
                }

            }
        //MENU
        private void Menu_Login_Click (object sender, EventArgs e)
            {
            if (GridCNN.RowCount < 1)
                return;
            int r = GridCNN.SelectedCells [0].RowIndex;    // count from 0
            int c = GridCNN.SelectedCells [0].ColumnIndex; // count from 0
            if (r < 0 | c < 0)
                return;
            switch (Strings.Trim (Conversions.ToString (GridCNN [0, r].Value)))
                {
                case "Local Server: Lib A":
                        {
                        Db.BackEnd = Strings.Trim (Conversions.ToString (GridCNN [1, r].Value)) + ";";
                        break;
                        }
                case "Local Server: Lib B":
                        {
                        Db.BackEnd = Strings.Trim (Conversions.ToString (GridCNN [1, r].Value)) + ";";
                        break;
                        }
                default:
                        {
                        Db.BackEnd = "Data Source=" + Strings.Trim (Conversions.ToString (GridCNN [1, r].Value)) + ";";
                        Db.BackEnd += "Initial Catalog=" + Strings.Trim (Conversions.ToString (GridCNN [2, r].Value)) + ";";
                        Db.BackEnd += "User ID=" + Strings.Trim (Conversions.ToString (GridCNN [3, r].Value)) + ";";
                        Db.BackEnd += "Password=" + Strings.Trim (Conversions.ToString (GridCNN [4, r].Value)) + ";";
                        break;
                        }
                }
            Db.Server2Connect = Strings.Trim (Conversions.ToString (GridCNN [0, r].Value));
            Db.ServerUid = Strings.Trim (Conversions.ToString (GridCNN [2, r].Value));      //in hidden col
            Db.ServerPwd = Strings.Trim (Conversions.ToString (GridCNN [3, r].Value));      //in hidden col
            //Db.ServerPwd = Strings.Trim (Conversions.ToString (GridCNN [3, r].Value));    //in hidden col
            if (string.IsNullOrEmpty (Db.Server2Connect))
                return;
            //MessageBox.Show (Db.BackEnd);
            int cnnResult = Db.ConnectTo (Db.BackEnd);
            try
                {
                switch (cnnResult)
                    {
                    case 0:
                            {
                            //did not connect to a database
                            //ReadCnnList ();
                            return;
                            }
                    case 1:
                            {
                            //connection was successful
                            Db.ReadStudentExams ();
                            //Default
                            UsernameTextBox.Visible = true;
                            UsernameTextBox.Text = "Username";
                            UsernameTextBox.SelectionStart = 0;
                            UsernameTextBox.SelectionLength = UsernameTextBox.TextLength;
                            UsernameTextBox.Focus ();
                            break;
                            }
                    }
                }
            catch (Exception ex)
                {
                MessageBox.Show (ex.ToString ());
                }
            }
        private void Menu_DeleteCnn_Click (object sender, EventArgs e)
            {
            Db.DS.Tables ["tblConnections"].Clear ();
            //delete eLibcnn file
            try
                {
                string strDirx = Application.StartupPath;
                foreach (var strFilex in Directory.GetFiles (strDirx, "eLibcnn"))
                    File.Delete (strFilex);
                }
            catch
                {
                }
            }
        private void Menu_Guide_Click (object sender, EventArgs e)
            {
            try
                {
                var pWeb = new Process ();
                pWeb.StartInfo.UseShellExecute = true;
                pWeb.StartInfo.FileName = "microsoft-edge:http://msht.ir";
                pWeb.Start ();
                }
            catch (Exception ex)
                {
                MessageBox.Show ("Error: Edge browser not initialized!\n\nvisit   http://www.msht.ir", "EDGE not found!", MessageBoxButtons.OK);
                }
            }
        //Methods
        private void CnnFileRead ()
            {
            GridCNN.DataSource = null;
            Db.DS.Tables ["tblConnections"].Clear ();
            //1:LOCAL DBs
            if (File.Exists (Client.eLibDataPath + "eLibA.mdf"))
                {
                if (Db.CopyAndAttachLocalDB ("eLibA") == true)
                    {
                    if (Db.CheckDBAttached2SqlServerExpress ("eLibA") == true)
                        {
                        strConnectionName = "Local Server: Lib A";
                        strConnectionAddress = @"Server=.\SQLEXPRESS; Initial Catalog=eLibA; Integrated Security = SSPI;";
                        strConnectionInitialCatalog = "-";
                        strConnectionUsername = "-";
                        strConnectionPassword = "-";
                        strDriveSerialNumber = "-";
                        Db.DS.Tables ["tblConnections"].Rows.Add (strConnectionName, strConnectionAddress, strConnectionInitialCatalog, strConnectionUsername, strConnectionPassword, strDriveSerialNumber);
                        }
                    }
                }
            if (File.Exists (Client.eLibDataPath + "eLibB.mdf"))
                {
                if (Db.CopyAndAttachLocalDB ("eLibB") == true)
                    {
                    if (Db.CheckDBAttached2SqlServerExpress ("eLibB") == true)
                        {
                        strConnectionName = "Local Server: Lib B";
                        strConnectionAddress = @"Server=.\SQLEXPRESS; Initial Catalog=eLibB; Integrated Security = SSPI;";
                        strConnectionInitialCatalog = "-";
                        strConnectionUsername = "-";
                        strConnectionPassword = "-";
                        strDriveSerialNumber = "-";
                        Db.DS.Tables ["tblConnections"].Rows.Add (strConnectionName, strConnectionAddress, strConnectionInitialCatalog, strConnectionUsername, strConnectionPassword, strDriveSerialNumber);
                        }
                    }
                }
            //2:READ eLibcnn file
            try
                {
                FileSystem.FileClose ();
                //if file eLibcnn exists...
                FileSystem.FileOpen (1, eLibFile.cnnFilename, OpenMode.Input);
                //notice: eLibcnn is encripted
                while (!FileSystem.EOF (1))
                    {
                    string strLine = FileSystem.LineInput (1);
                    if (Security.Decode (strLine) == "eLibcnn")
                        {
                        strLine = FileSystem.LineInput (1);
                        strConnectionName = Security.Decode (strLine);              //1 decode: cnnName show in grid
                        strLine = FileSystem.LineInput (1);
                        strConnectionAddress = Security.Decode (strLine);           //2 decode: cnnAddr hidden
                        strLine = FileSystem.LineInput (1);
                        strConnectionInitialCatalog = Security.Decode (strLine);    //3 decode: cnnInitcat
                        strLine = FileSystem.LineInput (1);
                        strConnectionUsername = Security.Decode (strLine);          //4 decode: cnnUser hidden
                        strLine = FileSystem.LineInput (1);
                        strConnectionPassword = Security.Decode (strLine);          //5 decode: cnnPass hidden
                        strLine = FileSystem.LineInput (1);
                        strDriveSerialNumber = Security.Decode (strLine);           //6 decode: clientSN hidden
                        Db.DS.Tables ["tblConnections"].Rows.Add (strConnectionName, strConnectionAddress, strConnectionInitialCatalog, strConnectionUsername, strConnectionPassword, strDriveSerialNumber);
                        }
                    }
                //FileSystem.FileClose ();
                }
            catch (Exception ex)
                {
                //MessageBox.Show (ex.ToString ());
                }
            FileSystem.FileClose ();
            GridCNN.DataSource = Db.DS.Tables ["tblConnections"];
            FormatGridCnn ();
            }
        private void Login (string strUser, string strPass)
            {
            //this method cannot be static, because it modifies the passwordtextbox 
            //StudentExams: 0se.StudentExamId, 1se.StudentId, 2se.ExamId, 3s.StudentName, 4s.StudentPass, 5se.StartDateTime, 6se.FinishDateTime, 7se.StudentExamTags
            for (int i = 0; i < (Db.DS.Tables ["tblStudentExams"].Rows.Count); i++)
                {
                if ((Db.DS.Tables ["tblStudentExams"].Rows [i] [3].ToString () == strUser) && (Db.DS.Tables ["tblStudentExams"].Rows [i] [4].ToString ()) == strPass)
                    {
                    Student.Id = Convert.ToInt32 (Db.DS.Tables ["tblStudentExams"].Rows [i] [1]);
                    Student.Name = Db.DS.Tables ["tblStudentExams"].Rows [i] [3].ToString ();
                    Student.Pass = Db.DS.Tables ["tblStudentExams"].Rows [i] [4].ToString ();
                    Student.StartDateTime = Db.DS.Tables ["tblStudentExams"].Rows [i] [5].ToString();
                    Student.FinishDateTime = Db.DS.Tables ["tblStudentExams"].Rows [i] [6].ToString ();
                    Student.Tags = Convert.ToInt32 (Db.DS.Tables ["tblStudentExams"].Rows [i] [7]);
                    StartExaminer ();
                    break;
                    }
                }
            LoginFails++;
            MessageBox.Show ("\n" + Student.Name + " has no active exams\n", "eLib.Examiner.Login              try " + LoginFails.ToString () + "of 3", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            if (LoginFails >= 3)
                {
                Menu_Exit_Click (null, null);
                }
            PasswordTextBox.Text = "";
            }
        public void StartExaminer ()
            {
            try
                {
                Dispose ();
                Form frm_SelectExam = new frmAbout ();
                frm_SelectExam.ShowDialog ();
                }
            catch (Exception ex)
                {
                MessageBox.Show (ex.ToString ());
                }
            }
        //EXIT
        private void lblExit_Click (object sender, EventArgs e)
            {
            Menu_Exit_Click (null, null);
            }
        private void Menu_Exit_Click (object sender, EventArgs e)
            {
            Db.CnnSS.Close ();
            Db.CnnSS.Dispose ();
            Db.CnnSS = null;
            Application.Exit ();
            Environment.Exit (0);
            }
        }
    }