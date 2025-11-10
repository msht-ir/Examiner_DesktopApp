namespace eLib.Forms
    {
    public partial class frmExaminer : System.Windows.Forms.Form
        {
        int nAnswered = 0;
        int examDuration = 0;
        public frmExaminer ()
            {
            InitializeComponent ();
            }
        private void frmTest_Load (object sender, EventArgs e)
            {
            Width = 1220;
            Height = 530;
            Text = Student.Name;
            Exam.Training = ((Convert.ToInt32 (Db.DS.Tables["tblExams"].Rows[0][6].ToString ()) & 4) == 4);
            //tblExams: 0ID, 1CourseId, 2ExamTitle, 3ExamDateTime, 4ExamDuration, 5ExamNTests, 6ExamTags
            if (Exam.Training)
                {
                lblTrainingMode.Visible = true;
                }
            else
                {
                lblTrainingMode.Visible = false;
                }
            lblQuestion.Text = "Select a Question ...";
            Testbank.GetExamSheet (Student.Id, Exam.Id);
            int intTag = 0;
            bool boolVisited = false;
            bool boolAnswered = false;
            bool boolBookmarked = false;
            bool boolRevised = false;
            bool boolObjected = false;
            for (int i = 0; i < Db.DS.Tables["tblExamSheets"].Rows.Count; i++)
                {
                intTag = Convert.ToInt32 (Db.DS.Tables["tblExamSheets"].Rows[i][10]);
                boolVisited = ((intTag & 0b00001) == 0b00001) ? true : false;
                boolAnswered = ((intTag & 0b00010) == 0b00010) ? true : false;
                boolBookmarked = ((intTag & 0b00100) == 0b00100) ? true : false;
                boolRevised = ((intTag & 0b01000) == 0b01000) ? true : false;
                boolObjected = ((intTag & 0b10000) == 0b10000) ? true : false;
                grid1.Rows.Add ((i + 1).ToString (), boolVisited, boolAnswered, boolBookmarked, boolRevised, boolObjected);
                }
            progress1.Maximum = Db.DS.Tables["tblExamSheets"].Rows.Count;
            for (int i = 0; i < Db.DS.Tables["tblExamSheets"].Rows.Count; i++)
                {
                if (Convert.ToInt32 (Db.DS.Tables["tblExamSheets"].Rows[i][9]) > 0)
                    {
                    nAnswered++;
                    }
                }
            progress1.Value = nAnswered;
            examDuration = Convert.ToInt32 (Db.DS.Tables["tblExams"].Rows[0][4]) * 60; //(sec)   //tblExam: 0ID, 1CourseId, 2ExamTitle, 3ExamDateTime, 4ExamDuration, 5ExamNTests, 6ExamShuffleOptions, 7IsActive, 8Training            
            lblTime.Text = examDuration.ToString () + "  seconds";
            FormatFormLanguage ();
            Show ();
            Testbank.SetExamStartTag ();
            //show test 1
            grid1.CurrentCell = grid1.Rows[0].Cells[0];
            grid1_CellClick (null, null);
            //start timer
            timer1.Interval = 1000;
            timer1.Enabled = true;
            }
        //grid1
        private void chkTestRTL_CheckedChanged (object sender, EventArgs e)
            {
            if (chkTestRTL.Checked)
                {
                txtTest.RightToLeft = RightToLeft.Yes;
                }
            else
                {
                txtTest.RightToLeft = RightToLeft.No;
                }
            }
        private void grid1_CellClick (object sender, DataGridViewCellEventArgs e)
            {
            int index = Convert.ToInt32 (grid1.SelectedCells[0].RowIndex);
            lblQuestion.Text = "Q  " + (index + 1).ToString ();
            int row = Convert.ToInt32 (grid1.Rows[index].Cells[0].Value.ToString ()) - 1;
            Test.Id = Convert.ToInt32 (Db.DS.Tables["tblExamSheets"].Rows[row][2]);    //0ExamId, 1StudentId, 2TestId, 3Opt1Id, 4Opt2Id, 5Opt3Id, 6Opt4Id, 7Opt5Id, 8Keyx, 9Ans, 10Tags
            Testbank.GetExamTestById (Test.Id);
            Test.Text = Db.DS.Tables["tblTests"].Rows[0][3].ToString ();               //ID, TestText, TestType, CourseId, TopicId, TestRTL, OptionsRTL
            txtTest.Text = Test.Text;
            Test.TestRTL = Convert.ToBoolean (Db.DS.Tables["tblTests"].Rows[0][5]);    //ID, TestText, TestType, CourseId, TopicId, TestRTL, OptionsRTL
            Test.OptionsRTL = Convert.ToBoolean (Db.DS.Tables["tblTests"].Rows[0][6]); //ID, TestText, TestType, CourseId, TopicId, TestRTL, OptionsRTL
            chkTestRTL.Checked = Test.TestRTL;
            chkOptionsRTL.Checked = Test.OptionsRTL;
            //SET visited
            int intTag = Convert.ToInt32 (Db.DS.Tables["tblExamSheets"].Rows[row][10]) | 0b00001;
            Db.DS.Tables["tblExamSheets"].Rows[row][10] = intTag;
            grid1.Rows[row].Cells[1].Value = true;                                       //0:index, 1:visited, 2:answered, 3:bookmarked, 4:revised, 5:objected
            //get and show options
            gridOptions.DataSource = null;
            Db.DS.Tables["tblTestOptions"].Clear ();
            Testbank.GetExamTestOption (Convert.ToInt32 (Db.DS.Tables["tblExamSheets"].Rows[row][3])); //Opt1
            Testbank.GetExamTestOption (Convert.ToInt32 (Db.DS.Tables["tblExamSheets"].Rows[row][4])); //Opt2
            Testbank.GetExamTestOption (Convert.ToInt32 (Db.DS.Tables["tblExamSheets"].Rows[row][5])); //Opt3
            Testbank.GetExamTestOption (Convert.ToInt32 (Db.DS.Tables["tblExamSheets"].Rows[row][6])); //Opt4
            Testbank.GetExamTestOption (Convert.ToInt32 (Db.DS.Tables["tblExamSheets"].Rows[row][7])); //Opt5
            RefreshTestOptionsList ();
            }
        private void grid1_CellDoubleClick (object sender, DataGridViewCellEventArgs e)
            {
            if ((grid1.Rows.Count == 0) || (grid1.SelectedCells[0].RowIndex == -1))
                {
                return;
                }
            else
                {
                int index = Convert.ToInt32 (grid1.SelectedCells[0].RowIndex);
                int row = Convert.ToInt32 (grid1.Rows[index].Cells[0].Value.ToString ()) - 1;
                int intTag = Convert.ToInt32 (Db.DS.Tables["tblExamSheets"].Rows[row][10]);
                //grid1: 0:index, 1:visited, 2:answered, 3:bookmarked, 4:revised, 5:objected
                switch (grid1.SelectedCells[0].ColumnIndex)
                    {
                    case 2:
                            {
                            //clear answer - set: revised
                            if ((intTag & 0b00010) == 0b00010)
                                {
                                intTag &= 0b11101; //remove ans
                                Db.DS.Tables["tblExamSheets"].Rows[row][10] = 0;
                                intTag |= 0b01000; //set revised
                                Db.DS.Tables["tblExamSheets"].Rows[row][10] = intTag;
                                ShowTagsOnGrid1 (row, intTag);
                                nAnswered -= 1;
                                progress1.Value = nAnswered;
                                }
                            break;
                            }
                    case 3:
                            {
                            //bookmark
                            if ((intTag & 0b00100) == 0b00100)
                                {
                                intTag &= 0b11011;
                                }
                            else
                                {
                                intTag |= 0b00100;
                                }
                            Db.DS.Tables["tblExamSheets"].Rows[row][10] = intTag;
                            ShowTagsOnGrid1 (row, intTag);
                            break;
                            }
                    case 5:
                            {
                            //objection
                            if ((intTag & 0b10000) == 0b10000)
                                {
                                intTag &= 0b01111;
                                }
                            else
                                {
                                intTag |= 0b10000;
                                }
                            Db.DS.Tables["tblExamSheets"].Rows[row][10] = intTag;
                            ShowTagsOnGrid1 (row, intTag);
                            break;
                            }
                    }
                }
            }
        //grid2
        private void lblOptions_Click (object sender, EventArgs e)
            {
            if (Exam.Training)
                {
                for (int i = 0; i < gridOptions.Rows.Count; i++)
                    {
                    if (Convert.ToBoolean (gridOptions.Rows[i].Cells[3].Value) == true)
                        {
                        gridOptions.CurrentCell = gridOptions.Rows[i].Cells[2];//col2 is visible
                        break;
                        }
                    }
                }
            }
        private void gridOptions_CellDoubleClick (object sender, DataGridViewCellEventArgs e)
            {
            if ((gridOptions.Rows.Count == 0) || (gridOptions.SelectedCells[0].RowIndex == -1))
                {
                return;
                }
            else
                {
                //tblTestOptions: ID, TestId, OptionText, ISAnswer, ForceLast
                //tblExamSheets: 0ExamId, 1StudentId, 2TestId, 3Opt1Id, 4Opt2Id, 5Opt3Id, 6Opt4Id, 7Opt5Id, 8Keyx, 9Ans, 10Tags
                int index = Convert.ToInt32 (grid1.SelectedCells[0].RowIndex);
                int row = Convert.ToInt32 (grid1.Rows[index].Cells[0].Value.ToString ()) - 1;
                int intTag = Convert.ToInt32 (Db.DS.Tables["tblExamSheets"].Rows[row][10]);
                if ((intTag & 0b00010) != 0b00010)
                    {
                    intTag |= 0b00010;
                    Db.DS.Tables["tblExamSheets"].Rows[row][10] = intTag;
                    ShowTagsOnGrid1 (row, intTag);
                    nAnswered += 1;
                    progress1.Value = nAnswered;
                    }
                //Save Answer to tbl
                Db.DS.Tables["tblExamSheets"].Rows[row][10] = intTag;
                int opt = gridOptions.SelectedCells[0].RowIndex;
                Db.DS.Tables["tblExamSheets"].Rows[row][9] = gridOptions.Rows[opt].Cells[0].Value;
                //AutoAdvance
                if ((chkAutoAdvance.Checked) && index < (grid1.Rows.Count - 1))
                    {
                    index++;
                    grid1.CurrentCell = grid1.Rows[index].Cells[0];
                    grid1_CellClick (null, null);
                    }
                else
                    {
                    switch (Client.Language)
                        {
                        case 0:
                                {
                                MessageBox.Show ("This was the last Question!\n\n\nClick on: Save and Finish ", "eLib.Examiner");
                                break;
                                }
                        case 1:
                                {
                                MessageBox.Show ("اين آخرين سوال آزمون بود\n\n\nذخيره و پايان را کليک کنيد", "eLib.Examiner", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading);
                                break;
                                }
                        }
                    }
                }
            }
        private void chkOptionsRTL_CheckedChanged (object sender, EventArgs e)
            {
            if (chkOptionsRTL.Checked)
                {
                gridOptions.RightToLeft = RightToLeft.Yes;
                }
            else
                {
                gridOptions.RightToLeft = RightToLeft.No;
                }
            }
        //Timer
        private void timer1_Tick (object sender, EventArgs e)
            {
            examDuration -= 1;
            int mins = Convert.ToInt32 (examDuration / 60);
            int secs = examDuration % 60;
            if (examDuration < 1)
                {
                //Time is Over
                timer1.Enabled = false;
                lblTime.Text = "-- : --";
                switch (Client.Language)
                    {
                    case 0:
                            {
                            MessageBox.Show ("Time is over\n\nThank you for participating", "eLib.Examiner:");
                            break;
                            }
                    case 1:
                            {
                            MessageBox.Show ("وقت تمام شد\n\nبا سپاس از شرکت شما در اين آزمون", "eLib.Examiner:", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading);
                            break;
                            }
                    }
                Testbank.SaveExamSheet ();
                DoSaveAndExit ();
                }
            else if (examDuration < 120)
                {
                //Very Scarce Time
                lblTime.ForeColor = Color.FromArgb (255, 0, 00);
                lblTime.Text = "[-- " + mins.ToString ("00") + " : " + secs.ToString ("00") + " --]";
                }
            else if (examDuration < 300)
                {
                //Notice
                lblTime.ForeColor = Color.FromArgb (250, 150, 150);
                lblTime.Text = mins.ToString ("00") + " : " + secs.ToString ("00");
                }
            else
                {
                //Enough Time
                lblTime.Text = mins.ToString ("00") + " : " + secs.ToString ("00");
                }
            }
        //Methods
        private void FormatFormLanguage ()
            {
            switch (Client.Language)
                {
                case 0:
                        {
                        chkTestRTL.Text = "RTL";
                        chkOptionsRTL.Text = "RTL";
                        chkAutoAdvance.Text = "auto advance";
                        lblOptions.Text = "DblClick corretc option";
                        lblTrainingMode.Text = "Training Mode";
                        btnExit.Text = "Finish and Exit";
                        lblQuestion.Text = "Select a Question ...";
                        btnHelp.Text = "Help";
                        break;
                        }
                case 1:
                        {
                        chkTestRTL.Text = "راست";
                        chkOptionsRTL.Text = "راست";
                        chkAutoAdvance.Text = "سوال بعدي : خودکار";
                        lblOptions.Text = "پاسخ صحيح را دبل کليک کنيد";
                        lblTrainingMode.Text = "براي آموزش";
                        btnExit.Text = "پايان و خروج";
                        lblQuestion.Text = "يک سوال از ليست انتخاب کنيد";
                        btnHelp.Text = "کمک";
                        break;
                        }
                }
            }
        private void ShowTagsOnGrid1 (int row, int intTag)
            {
            //Visited-- 0:index, 1:visited, 2:answered, 3:bookmarked, 4:revised, 5:objected
            if ((intTag & 0b00001) == 0b00001)
                {
                grid1.Rows[row].Cells[1].Value = true;
                }
            else
                {
                grid1.Rows[row].Cells[1].Value = false;
                }
            //Answered-- 0:index, 1:visited, 2:answered, 3:bookmarked, 4:revised, 5:objected
            if ((intTag & 0b00010) == 0b00010)
                {
                grid1.Rows[row].Cells[2].Value = true;
                }
            else
                {
                grid1.Rows[row].Cells[2].Value = false;
                }
            //Bookmarked-- 0:index, 1:visited, 2:answered, 3:bookmarked, 4:revised, 5:objected
            if ((intTag & 0b00100) == 0b00100)
                {
                grid1.Rows[row].Cells[3].Value = true;
                }
            else
                {
                grid1.Rows[row].Cells[3].Value = false;
                }
            //Revised-- 0:index, 1:visited, 2:answered, 3:bookmarked, 4:revised, 5:objected
            if ((intTag & 0b01000) == 0b01000)
                {
                grid1.Rows[row].Cells[4].Value = true;
                }
            else
                {
                grid1.Rows[row].Cells[4].Value = false;
                }
            //Objected-- 0:index, 1:visited, 2:answered, 3:bookmarked, 4:revised, 5:objected
            if ((intTag & 0b10000) == 0b10000)
                {
                grid1.Rows[row].Cells[5].Value = true;
                }
            else
                {
                grid1.Rows[row].Cells[5].Value = false;
                }
            }
        private void RefreshTestOptionsList ()
            {
            gridOptions.DataSource = Db.DS.Tables["tblTestOptions"];
            for (int j = 0, loopTo = gridOptions.Columns.Count - 1; j <= loopTo; j++) //disable sort for column_haeders
                {
                gridOptions.Columns[j].SortMode = DataGridViewColumnSortMode.Programmatic;
                }
            //ID, TestId, OptionText, Tags
            gridOptions.Columns[0].Visible = false;   //ID
            gridOptions.Columns[1].Visible = false;   //TestId
            gridOptions.Columns[2].Width = 960;       //OptionText
            gridOptions.Columns[3].Visible = false;   //Tags
            int i = Convert.ToInt32 (grid1.SelectedCells[0].RowIndex);
            int r = Convert.ToInt32 (grid1.Rows[i].Cells[0].Value.ToString ()) - 1;
            int intAns = Convert.ToInt32 (Db.DS.Tables["tblExamSheets"].Rows[r][9]);
            if (intAns != 0)
                {
                for (int k = 0; k < gridOptions.Columns.Count; k++)
                    {
                    if (Convert.ToInt32 (gridOptions.Rows[k].Cells[0].Value) == intAns)
                        {
                        gridOptions.CurrentCell = gridOptions.Rows[k].Cells[2]; //col2 is visible
                        break;
                        }
                    }
                }
            }
        private void DoSaveAndExit ()
            {
            Testbank.SetExamFinishTag ();
            if (!Exam.Training)
                {
                ShowMarks ();
                }
            else
                {
                switch (Client.Language)
                    {
                    case 0:
                            {
                            MessageBox.Show ("Thank you for your participation!\n\nHope eLib.Examiner has served best you.", "eLib.Examiner");
                            break;
                            }
                    case 1:
                            {
                            MessageBox.Show ("با سپاس از شرکت شما در اين آزمون\n\nاميدواريم اين نرم افزار براي شما مفيد بوده باشد ", "eLib.Examiner:", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading);
                            break;
                            }
                    }
                }
            Dispose ();
            Form frm_Cnn = new frmCNN ();
            frm_Cnn.ShowDialog ();
            }
        private void ShowMarks ()
            {
            //show marks for an exam (not for trainiing exams)
            try
                {
                int cntTest = 0;
                int cntAns = 0;
                double mark = 0.0;
                //Testbank.GetStudentExamSheet (examId, Student.Id);
                cntTest = Db.DS.Tables["tblExamSheets"].Rows.Count;
                cntAns = 0;
                //0ExamId, 1StudentId, 2TestId, 3Opt1Id, 4Opt2Id, 5Opt3Id, 6Opt4Id, 7Opt5Id, 8Keyx, 9Ans, 10Tags
                for (int j = 0; j < cntTest; j++)
                    {
                    if (Convert.ToInt32 (Db.DS.Tables["tblExamSheets"].Rows[j][8]) == Convert.ToInt32 (Db.DS.Tables["tblExamSheets"].Rows[j][9]))
                        {
                        cntAns++;
                        }
                    }
                mark = Convert.ToDouble (Convert.ToDouble (cntAns) * 20.0 / Convert.ToDouble (cntTest));
                string str1 = "";
                string str2 = "";
                string str3 = "";
                string str4 = "";
                string str5 = "";
                string str6 = "";
                string str7 = "";
                string str8 = "";
                switch (Client.Language)
                    {
                    case 0:
                            {
                            str1 = "Exam name: ";
                            str2 = "Exam taker name: ";
                            str3 = "Answers: ";
                            str4 = "Mark: ";
                            str5 = "eLib.Examiner: Thank you for your participation!";
                            break;
                            }
                    case 1:
                            {
                            str1 = "تام آزمون: ";
                            str2 = "نام شرکت کننده در آزمون: ";
                            str3 = "تعداد پاسخ هاي صحيح: ";
                            str4 = "نمره: ";
                            str5 = "با تشکر از شما براي شرکت در اين آزمون";
                            break;
                            }
                    }
                string strMark = str1 + Exam.Title;
                strMark += "\n" + str2 + Student.Name;
                strMark += "\n\n" + str3 + cntAns.ToString ("000") + " / " + cntTest.ToString ("000");
                strMark += "\n\n" + str4 + mark.ToString ("00.000");
                if (Client.Language == 0)
                    {
                    MessageBox.Show (strMark, str5, MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    }
                else if (Client.Language == 1)
                    {
                    MessageBox.Show (strMark, str5, MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading);
                    }
                }
            catch (Exception ex)
                {
                MessageBox.Show (ex.ToString ());
                return;
                }
            }
        //exit
        private void btnExit_Click (object sender, EventArgs e)
            {
            Testbank.SaveExamSheet ();
            DialogResult myansw;
            string str1 = "";
            string str2 = "";
            string str3 = "";
            string str4 = "";
            string str5 = "";
            switch (Client.Language)
                {
                case 0:
                        {
                        str1 = "Answers saved."; //not used
                        str2 = "Finish Exam?";
                        str3 = "Sure?";
                        str4 = " tests remained. Continue Exam?";
                        str5 = "Exit exam...!?";
                        break;
                        }
                case 1:
                        {
                        str1 = "پاسخ ها ذخيره شدند"; //not used
                        str2 = "از آزمون خارج مي شويد؟";
                        str3 = "مطمئن هستيد؟";
                        str4 = " تست باقي مانده است، به آزمون ادامه مي دهيد؟";
                        str5 = "از آزمون خارج مي شويد.....!؟";
                        break;
                        }
                }
            if (progress1.Value == progress1.Maximum)
                {
                //myansw = MessageBox.Show (str1 + "\n\n" + str2, "eLib", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                myansw = MessageBox.Show (str2, "eLib", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                if (myansw == DialogResult.Yes)
                    {
                    myansw = MessageBox.Show (str3, "eLib", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                    if (myansw == DialogResult.Yes)
                        {
                        Testbank.SetExamFinishTag ();
                        DoSaveAndExit ();
                        }
                    }
                }
            else
                {
                myansw = MessageBox.Show (str1 + "\n\n" + (progress1.Maximum - progress1.Value).ToString () + "\n\n" + str4, "eLib", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                if (myansw == DialogResult.No)
                    {
                    myansw = MessageBox.Show (str5 + "\n\n" + str3, "eLib", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                    if (myansw == DialogResult.Yes)
                        {
                        Testbank.SetExamFinishTag ();
                        DoSaveAndExit ();
                        }
                    }
                }
            }
        private void btnHelp_Click (object sender, EventArgs e)
            {
            string strGuide = "";
            switch (Client.Language)
                {
                case 0:
                        {
                        strGuide += "1- Select a Test (Table at Right)\n\n";
                        strGuide += "2- Read the Question (TextBox on Top)\n\n";
                        strGuide += "3- Answer by DblClick on 'Correct Option' (Table Below)\n\n";
                        strGuide += "4- At end, Save the Exam (Button of page)\n\n\n\n";
                        strGuide += "The Table at Right:\n";
                        strGuide += "Shows the tests you have visited / answered / bookmarked\n";
                        MessageBox.Show (strGuide, "eLib.Examiner");
                        break;
                        }
                case 1:
                        {
                        strGuide += "1- يک سوال از جدول راست صفحه انتخاب کنيد\n\n";
                        strGuide += "2- سوال را در کادر بالا بخوانيد\n\n";
                        strGuide += "3- روي پاسخ صحيح در جدول پايين دبل کليک کنيد\n\n";
                        strGuide += "4- در پايان، امتحان را با کليک روي دکمه پايين صفحه، ذخيره کنيد \n\n\n\n";
                        strGuide += "جدول راست صفحه\n";
                        strGuide += "نشان دهنده: تست هاي ديده شده / پاسخ داده شده / علامت زده\n";
                        MessageBox.Show (strGuide, "eLib.Examiner", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading);
                        break;
                        }
                }
            }
        }
    }
