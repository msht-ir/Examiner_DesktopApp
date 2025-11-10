using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using System.Diagnostics;
using System.Data;
using System.Data.SqlClient;
using Strings = Microsoft.VisualBasic.Strings;
using System.Management;

namespace eLib
    {
    public partial class frmAbout
        {
        public frmAbout ()
            {
            InitializeComponent ();
            }
        private void frmAbout_Load (object sender, EventArgs e)
            {
            cboLanguage.SelectedIndex = 0;
            try
                {
                //Text = "FrontEnd version: " + Client.BuildInfo;
                Text = Student.Name;
                lstExams.Items.Clear ();
                int nExams = Testbank.GetStudentExams (Student.Id);
                lstExams.DataSource = Db.DS.Tables ["tblExams"];
                lstExams.DisplayMember = "ExamTitle";
                lstExams.ValueMember = "ExamId";
                lstExams.SelectedIndex = -1;
                }
            catch (Exception ex)
                {
                MessageBox.Show (ex.ToString ());
                }
            Client.Language = 0;
            ChangeFormLanguage (0);
            }
        private void cboLanguage_SelectedIndexChanged (object sender, EventArgs e)
            {
            Client.Language = (int) cboLanguage.SelectedIndex;
            ChangeFormLanguage (Client.Language);
            }
        private void ChangeFormLanguage (int lang)
            {
            switch (lang)
                {
                case 0:
                        {
                        btnSelect.Text = "Select and Start";
                        Menu_MyRecord.Text = "My Record";
                        lblExit.Text = "Exit";
                        break;
                        }
                case 1:
                        {
                        btnSelect.Text = "انتخاب و شروع";
                        Menu_MyRecord.Text = "سوابق من";
                        lblExit.Text = "خروج";
                        break;
                        }
                }
            }
        private void lstExams_DoubleClick (object sender, EventArgs e)
            {
            btnSelect_Click (null, null);
            }
        private void btnSelect_Click (object sender, EventArgs e)
            {
            if ((lstExams.Items.Count > 0) && (lstExams.SelectedIndex != -1))
                {
                DialogResult myansw = DialogResult.No;
                switch (Client.Language)
                    {
                    case 0:
                            {
                            myansw = MessageBox.Show (lstExams.Text + "\n\n\nREADY ?", "eLib.Examiner:", MessageBoxButtons.YesNo);
                            break;
                            }
                    case 1:
                            {
                            myansw = MessageBox.Show (lstExams.Text + "\n\n\nآماده ايد ?", "eLib.Examiner:", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2, MessageBoxOptions.RtlReading);
                            break;
                            }
                    }

                if (myansw == DialogResult.Yes)
                    {
                    Exam.Id = Convert.ToInt32 (lstExams.SelectedValue);
                    Exam.Title = lstExams.Text;
                    Testbank.GetExamInfoById (Exam.Id);
                    Dispose ();
                    Form frm_Examiner = new Forms.frmExaminer ();
                    frm_Examiner.ShowDialog ();
                    }
                }
            }
        private void Menu_MyRecord_Click (object sender, EventArgs e)
            {
            //Show my Records and Average...
            if (Client.Language == 0)
                {
                lblExit.Text = "Wait...";
                Application.DoEvents ();
                ReportStudentRecords (Student.Id);
                }
            else if (Client.Language == 1)
                {
                lblExit.Text = "صبر کنيد";
                Application.DoEvents ();
                ReportStudentRecords (Student.Id);
                }
            ChangeFormLanguage (Client.Language);
            }
        //methods
        public void ReportStudentRecords (int StudentId)
            {
            using (var CnnSS = new System.Data.SqlClient.SqlConnection (Db.CnnString))
                {
                CnnSS.Open ();
                Db.DS.Tables ["tblExamSheets"].Clear ();
                Db.strSQL = "SELECT est.ExamId, est.StudentId, est.TestId, est.Opt1Id, est.Opt2Id, est.Opt3Id, est.Opt4Id, est.Opt5Id, est.ExamSheetTestKey, est.ExamSheetTestAns, est.ExamSheetTestTags FROM ExamSheetTests est INNER JOIN StudentExams se ON est.ExamId = se.ExamId WHERE (est.StudentId = " + StudentId.ToString () + " AND se.StudentExamTags & 2 = 2) ORDER BY se.ExamId DESC, est.TestId ASC";
                Db.DASS = new System.Data.SqlClient.SqlDataAdapter (Db.strSQL, CnnSS);
                Db.DASS.Fill (Db.DS, "tblExamSheets");
                CnnSS.Close ();
                }
            //Report
            string strHeader = "Exam Sheet- ";
            int cntTest = 0;
            int cntAns = 0;
            double mark = 0.0;
            try
                {
                string filledSheetsName = "elibStudentRecord_" + StudentId.ToString ().Trim () + ".html";
                FileSystem.FileOpen (1, Application.StartupPath + filledSheetsName, OpenMode.Output);
                //header
                Testbank.AddHeader2Report (strHeader); //adds userName to string
                FileSystem.PrintLine (1, "<link href=\"https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/css/bootstrap.min.css\" rel=\"stylesheet\" integrity=\"sha384-1BmE4kWBq78iYhFldvKuhfTAU6auU8tT94WrHftjDbrCEXSU1oBoqyl2QvZ6jIW3\" crossorigin=\"anonymous\">\r\n");
                FileSystem.PrintLine (1, "<center>");
                FileSystem.PrintLine (1, "<div class= \"table-responsive col-md-10\">");
                FileSystem.PrintLine (1, Operators.ConcatenateObject (Operators.ConcatenateObject ("<p style='color:Black; font-family:tahoma; font-size:18px'>", "Student name: " + Student.Name), " "));
                FileSystem.PrintLine (1, "<hr>");
                //[tblExamSheets]: 0:ExamId, 1:StudentId, 2:TestId, 3-7:OptxId, 8:Keyx, 9:Ans, 10:Tags
                cntTest = Db.DS.Tables ["tblExamSheets"].Rows.Count;
                //Calculate Test Mark
                cntAns = 0;
                for (int j = 0; j < cntTest; j++)
                    {
                    if (Convert.ToInt32 (Db.DS.Tables ["tblExamSheets"].Rows [j] [8]) == Convert.ToInt32 (Db.DS.Tables ["tblExamSheets"].Rows [j] [9]))
                        {
                        cntAns++;
                        }
                    }
                mark = Convert.ToDouble (Convert.ToDouble (cntAns) * 20.0 / Convert.ToDouble (cntTest));
                //Progressbar
                progress1.Visible = true;
                progress1.Minimum = 0;
                progress1.Maximum = cntTest;
                progress1.Value = 0;
                //Color options
                int examId = 0;
                int cntr = 0; //internal counter in each exam
                string printColor = "";
                FileSystem.PrintLine (1, "<table class= \"table table-hover\" class= \"table table-hover\" style='font-family:tahoma; font-size:14px; border-collapse:collapse'>");
                for (int i = 0; i < cntTest; i++)
                    {
                    progress1.Value = i + 1;
                    if (Convert.ToInt32 (Db.DS.Tables ["tblExamSheets"].Rows [i] [0]) != examId)
                        {
                        FileSystem.PrintLine (1, "<th style='background-color:#D6EEEE;'><center> ---- EXAM --- </center></th>");
                        cntr = 0;
                        }
                    cntr++;
                    examId = Convert.ToInt32 (Db.DS.Tables ["tblExamSheets"].Rows [i] [0]);
                    Test.Id = Convert.ToInt32 (Db.DS.Tables ["tblExamSheets"].Rows [i] [2]);
                    Testbank.GetExamTestById (Test.Id);
                    //[tblTests]: 0ID, 1TestText, 2TestType, 3CourseId, 4TopicId, 5TestRTL, 6OptionsRTL, 7TestLevel
                    FileSystem.PrintLine (1, "<tr><td>");
                    FileSystem.PrintLine (1, Operators.ConcatenateObject (Operators.ConcatenateObject ("<p style='color:Black; font-family:tahoma; font-size:14px; font-weight:bold;'>", (cntr).ToString () + "- " + Db.DS.Tables ["tblTests"].Rows [0] [1] + " (level:" + Db.DS.Tables ["tblTests"].Rows [0] [5] + ")"), " "));
                    FileSystem.PrintLine (1, "</tr></td>");
                    //options:
                    Test.Type = Convert.ToInt32 (Db.DS.Tables ["tblTests"].Rows [0] [2]);
                    for (int p = 0; p < Test.Type; p++)
                        {
                        Testbank.GetTestOptionById (Convert.ToInt32 (Db.DS.Tables ["tblExamSheets"].Rows [i] [p + 3].ToString ()));
                        //[tblTestOptions]: 0ID, 1TestId, 2OptionText, 3ISAnswer, 4ForceLast
                        printColor = "Black"; //default
                        if (Convert.ToInt32 (Db.DS.Tables ["tblExamSheets"].Rows [i] [9]) == Convert.ToInt32 (Db.DS.Tables ["tblExamSheets"].Rows [i] [p + 3])) //[p+3]-> OptxId
                            {
                            printColor = "Red";
                            }
                        if (Convert.ToInt32 (Db.DS.Tables ["tblExamSheets"].Rows [i] [8]) == Convert.ToInt32 (Db.DS.Tables ["tblExamSheets"].Rows [i] [p + 3])) //[p+3]-> OptxId
                            {
                            printColor = "Blue";
                            }
                        FileSystem.PrintLine (1, "<tr><td>");
                        FileSystem.PrintLine (1, Operators.ConcatenateObject (Operators.ConcatenateObject ("<p style='color:" + printColor + "; font-family:tahoma; font-size:14px'>", " -(" + (p + 1).ToString () + ") " + Db.DS.Tables ["tblTestOptions"].Rows [0] [2]), " "));
                        FileSystem.PrintLine (1, "</tr></td>");
                        }
                    }
                progress1.Visible = false;
                FileSystem.PrintLine (1, "</table>");
                FileSystem.PrintLine (1, "</div>");
                //results
                FileSystem.PrintLine (1, "<hr>");
                FileSystem.PrintLine (1, Operators.ConcatenateObject (Operators.ConcatenateObject ("<p style='color:Blue; font-family:tahoma; font-size:18px'>", "Answers: " + cntAns.ToString ("000")) + " / ", cntTest.ToString ("000")), " </p>");
                FileSystem.PrintLine (1, Operators.ConcatenateObject (Operators.ConcatenateObject ("<p style='color:Blue; font-family:tahoma; font-size:18px'>", "Mark: " + mark.ToString ("00.000")), " </p>"));
                FileSystem.PrintLine (1, "<hr>");
                //footer
                Testbank.AddFooter2Report ();
                FileSystem.FileClose (1);
                Interaction.Shell ("explorer.exe " + Application.StartupPath + filledSheetsName);
                }
            catch (Exception ex)
                {
                progress1.Visible = false;
                MessageBox.Show (ex.ToString ());
                FileSystem.FileClose (1);
                return;
                }
            }
        private void lblExit_Click (object sender, EventArgs e)
            {
            Dispose ();
            Form frm_Cnn = new frmCNN ();
            frm_Cnn.ShowDialog ();
            }
        private void Menu_Exit_Click (object sender, EventArgs e)
            {
            Dispose ();
            Form frm_Cnn = new frmCNN ();
            frm_Cnn.ShowDialog ();
            }
        }
    }