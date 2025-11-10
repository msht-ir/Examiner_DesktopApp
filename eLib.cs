using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Management;
using Strings = Microsoft.VisualBasic.Strings;

namespace eLib
    {
    static class Module1
        {
        //TABLES
        public static DataTable tblConnections = new DataTable ();
        [STAThread]
        public static void Main ()
            {
            Application.EnableVisualStyles ();
            Client.CreateTables ();
            Form frm_Cnn = new frmCNN ();
            frm_Cnn.ShowDialog ();
            }
        }
    static class Security
        {
        private static Random Rndx = new Random ();
        public static string Decode (string strCode)
            {
            string DecodeRet = default;
            string R_Code = strCode;
            int tableId = 0;
            int Addn = 0;
            int Coeff = 0;
            string hexData = "";
            int decData = 0;
            string strSN = "";
            try
                {
                tableId = Convert.ToInt32 (Strings.Left (R_Code, 1));
                if (tableId > 5)
                    {
                    tableId -= 5;
                    }
                Addn = Strings.Asc (Strings.Mid (R_Code, 2, 1));
                for (int x = 32; x <= 126; x++)
                    {
                    if (Convert.ToInt32 (Db.DS.Tables ["tblSecurityCodes"].Rows [x - 32] [tableId]) == Addn) // items: 0:Ascii, 1-5:Tab1-5, 6:Coeff
                        {
                        Coeff = Convert.ToInt32 (Db.DS.Tables ["tblSecurityCodes"].Rows [x - 32] [6]); // items: 0:Ascii, 1-5:Tab1-5, 6:Coeff
                        break;
                        }
                    }
                R_Code = Strings.Mid (R_Code, 2 + Coeff + 1); //Part-Prefix Removed
                //begin parsing Part-Data
                while (Strings.Len (R_Code) > 7)
                    {
                    //For Each one Char In SN:
                    //Remove the leading null-chars
                    tableId = Convert.ToInt32 (Strings.Left (R_Code, 1));
                    if (tableId > 5)
                        {
                        tableId -= 5;
                        }
                    Addn = Strings.Asc (Strings.Mid (R_Code, 2, 1));
                    for (int x = 32; x <= 126; x++)
                        {
                        if (Convert.ToInt32 (Db.DS.Tables ["tblSecurityCodes"].Rows [x - 32] [tableId]) == Addn) // items: 0:Ascii, 1-5:Tab1-5, 6:Coeff
                            {
                            Coeff = Convert.ToInt32 (Db.DS.Tables ["tblSecurityCodes"].Rows [x - 32] [6]); // items: 0:Ascii, 1-5:Tab1-5, 6:Coeff
                            break;
                            }
                        }
                    R_Code = Strings.Mid (R_Code, 2 + Coeff + 1);
                    //leading null-chars removed, OK
                    tableId = Convert.ToInt32 (Strings.Left (R_Code, 1)); //table-id of the data
                    if (tableId > 5)
                        {
                        tableId -= 5;
                        }
                    hexData = Strings.Mid (R_Code, 2, 2);
                    if (tableId % 2 != 0) //tableId is odd
                        {
                        hexData = Strings.Mid (hexData, 2, 1) + Strings.Mid (hexData, 1, 1); //re-invert
                        }
                    decData = Convert.ToInt32 (hexData, 16); //decData = Conversions.ToInteger ("&H" + hexData);
                    for (int x = 32; x <= 126; x++)
                        {
                        if (Convert.ToInt32 (Db.DS.Tables ["tblSecurityCodes"].Rows [x - 32] [tableId]) == decData) //items: 0:Ascii, 1-5:Tab1-5, 6:Coeff
                            {
                            strSN = strSN + Strings.Chr (Conversions.ToInteger (Db.DS.Tables ["tblSecurityCodes"].Rows [x - 32] [0])); //items: 0:Ascii, 1-5:Tab1-5, 6:Coeff
                            break;
                            }
                        }
                    R_Code = Strings.Mid (R_Code, 4);
                    }
                DecodeRet = strSN;
                }
            catch (Exception ex)
                {
                DecodeRet = "";
                //MessageBox.Show ("RCode:\n" + R_Code + "\nError in Eccoding:\n" + ex.ToString ());
                }
            return DecodeRet;
            }
        }
    static class Client
        {
        public static string Name;
        public static string SerialNumber;
        public static string BuildInfo = "Build 2025May01";
        public static string SavedSN = "";
        public static string DriveSN = "";
        public static string InferredSN = "";
        public static string StoredKey = "";
        public static string ActivationKey = "";
        public static int nRequests = 0;
        public static bool KeyIsValid = false;
        public static string eLibDataPath = Environment.GetFolderPath (Environment.SpecialFolder.CommonDocuments) + @"\";
        public static int Language = 0; //{0:En, 1:Fa}
        public static void CreateTables ()
            {
            Db.DS.Tables.Add ("tblConnections");
            Db.DS.Tables ["tblConnections"].Columns.Add ("Library", typeof (string));
            Db.DS.Tables ["tblConnections"].Columns.Add ("Address", typeof (string));
            Db.DS.Tables ["tblConnections"].Columns.Add ("initcat", typeof (string));
            Db.DS.Tables ["tblConnections"].Columns.Add ("uid", typeof (string));
            Db.DS.Tables ["tblConnections"].Columns.Add ("pwd", typeof (string));
            Db.DS.Tables ["tblConnections"].Columns.Add ("SN", typeof (string));
            Db.DS.Tables.Add ("tblSettings");
            //Settings usrs
            Db.DS.Tables.Add ("tblusrs");
            //tblExams
            Db.DS.Tables.Add ("tblCourses");
            Db.DS.Tables.Add ("tblCourseTopics");
            Db.DS.Tables.Add ("tblTests");
            Db.DS.Tables.Add ("tblTestOptions");
            Db.DS.Tables.Add ("tblExams");
            Db.DS.Tables.Add ("tblExamComposition");
            Db.DS.Tables.Add ("tblExamTests");
            Db.DS.Tables.Add ("tblEntries");
            Db.DS.Tables.Add ("tblEntryStudents"); //not used ?
            Db.DS.Tables.Add ("tblStudentExams");
            Db.DS.Tables.Add ("tblExamSheets");
            //security
            Db.DS.Tables.Add ("tblSecurityCodes");
            Db.DS.Tables ["tblSecurityCodes"].Columns.Add ("Ascii_Code", typeof (int));
            Db.DS.Tables ["tblSecurityCodes"].Columns.Add ("Alt1", typeof (int));
            Db.DS.Tables ["tblSecurityCodes"].Columns.Add ("Alt2", typeof (int));
            Db.DS.Tables ["tblSecurityCodes"].Columns.Add ("Alt3", typeof (int));
            Db.DS.Tables ["tblSecurityCodes"].Columns.Add ("Alt4", typeof (int));
            Db.DS.Tables ["tblSecurityCodes"].Columns.Add ("Alt5", typeof (int));
            Db.DS.Tables ["tblSecurityCodes"].Columns.Add ("Coeff", typeof (int));
            //rows
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (32, 85, 32, 45, 64, 54, 3);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (33, 104, 53, 57, 90, 67, 1);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (34, 93, 89, 84, 91, 86, 2);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (35, 123, 90, 85, 116, 77, 3);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (36, 77, 91, 56, 120, 123, 4);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (37, 59, 116, 77, 70, 42, 1);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (38, 49, 120, 78, 66, 85, 2);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (39, 65, 121, 102, 71, 119, 3);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (40, 66, 54, 103, 110, 104, 4);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (41, 101, 87, 104, 122, 93, 1);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (42, 46, 88, 47, 123, 114, 2);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (43, 110, 67, 93, 86, 65, 1);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (44, 109, 103, 60, 50, 80, 2);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (45, 94, 101, 121, 125, 37, 4);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (46, 62, 46, 65, 96, 52, 1);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (47, 34, 73, 99, 63, 33, 2);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (48, 111, 72, 100, 107, 125, 3);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (49, 79, 63, 61, 88, 38, 3);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (50, 98, 124, 82, 117, 74, 4);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (51, 32, 75, 58, 55, 105, 1);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (52, 45, 37, 83, 93, 97, 2);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (53, 73, 102, 59, 126, 98, 3);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (54, 41, 114, 55, 92, 32, 4);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (55, 53, 50, 113, 56, 45, 1);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (56, 89, 115, 39, 94, 35, 2);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (57, 126, 106, 123, 98, 91, 4);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (58, 61, 122, 42, 32, 116, 1);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (59, 43, 123, 62, 45, 120, 2);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (60, 124, 42, 34, 35, 70, 3);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (61, 96, 39, 111, 57, 50, 1);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (62, 64, 109, 72, 84, 51, 2);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (63, 99, 41, 73, 85, 112, 3);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (64, 90, 64, 74, 119, 57, 4);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (65, 95, 40, 89, 87, 107, 2);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (66, 40, 47, 118, 76, 111, 3);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (67, 55, 45, 107, 111, 109, 2);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (68, 103, 35, 76, 72, 73, 3);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (69, 83, 74, 110, 105, 99, 2);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (70, 56, 105, 101, 97, 90, 3);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (71, 80, 66, 92, 67, 39, 4);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (72, 36, 108, 53, 54, 92, 1);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (73, 76, 81, 125, 82, 48, 3);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (74, 100, 43, 96, 62, 106, 4);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (75, 117, 44, 63, 34, 60, 1);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (76, 35, 51, 40, 108, 36, 3);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (77, 106, 112, 41, 114, 95, 4);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (78, 60, 57, 64, 115, 79, 1);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (79, 47, 62, 90, 36, 61, 4);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (80, 114, 33, 35, 60, 87, 4);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (81, 72, 111, 122, 38, 96, 4);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (82, 81, 110, 46, 41, 64, 1);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (83, 122, 86, 94, 118, 66, 2);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (84, 58, 118, 108, 68, 71, 3);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (85, 97, 68, 114, 69, 110, 4);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (86, 113, 69, 115, 44, 122, 1);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (87, 39, 70, 50, 121, 40, 2);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (88, 68, 71, 51, 65, 101, 3);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (89, 119, 52, 112, 99, 46, 4);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (90, 48, 94, 91, 95, 43, 1);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (91, 51, 77, 116, 79, 82, 2);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (92, 121, 65, 126, 46, 44, 3);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (93, 87, 80, 33, 43, 47, 2);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (94, 91, 60, 105, 77, 118, 1);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (95, 116, 61, 124, 78, 84, 2);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (96, 120, 82, 75, 104, 58, 3);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (97, 70, 83, 37, 58, 78, 4);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (98, 107, 58, 54, 59, 113, 1);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (99, 38, 59, 87, 49, 55, 2);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (100, 74, 49, 88, 113, 59, 3);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (101, 105, 113, 117, 39, 121, 4);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (102, 69, 55, 49, 40, 68, 1);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (103, 44, 56, 119, 101, 69, 2);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (104, 112, 78, 120, 80, 63, 3);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (105, 57, 84, 66, 102, 94, 4);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (106, 92, 48, 68, 75, 72, 4);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (107, 71, 92, 69, 37, 81, 1);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (108, 102, 126, 70, 52, 83, 2);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (109, 115, 125, 71, 53, 56, 3);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (110, 50, 93, 52, 89, 126, 4);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (111, 67, 117, 48, 42, 108, 3);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (112, 33, 85, 109, 51, 102, 3);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (113, 125, 119, 38, 112, 115, 4);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (114, 118, 76, 79, 124, 49, 3);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (115, 88, 97, 80, 47, 103, 4);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (116, 75, 98, 81, 48, 100, 1);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (117, 82, 99, 43, 106, 76, 2);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (118, 54, 79, 106, 61, 124, 1);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (119, 108, 34, 36, 109, 88, 1);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (120, 86, 107, 95, 73, 117, 2);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (121, 37, 36, 97, 81, 41, 4);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (122, 52, 95, 98, 83, 53, 1);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (123, 42, 96, 32, 74, 89, 2);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (124, 63, 100, 44, 33, 75, 3);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (125, 84, 38, 67, 103, 62, 1);
            Db.DS.Tables ["tblSecurityCodes"].Rows.Add (126, 78, 104, 86, 100, 34, 2);
            }
        public static void GetClientSN ()
            {
            //using management object and Using Win32_LogicalDisk To Obtain Disk Properties
            var oHD = new ManagementObject ("Win32_LogicalDisk.DeviceID=\"C:\"");
            oHD.Get (); // Get Info
            DriveSN = Microsoft.VisualBasic.Strings.Trim (oHD ["VolumeSerialNumber"].ToString ());
            }
        //URLs
        public static void OpenURL (object StrURL)
            {
            try
                {
                var pWeb = new Process ();
                pWeb.StartInfo.UseShellExecute = true;
                pWeb.StartInfo.FileName = Conversions.ToString (Operators.ConcatenateObject ("microsoft-edge:", StrURL));
                pWeb.Start ();
                }
            catch (Exception ex)
                {
                MessageBox.Show ("Edge Internet browser not found!", "eLib", MessageBoxButtons.OK);
                }
            }
        public static void DeleteHtmlFiles ()
            {
            string strDirx = Application.StartupPath;
            try
                {
                foreach (var strFilex in Directory.GetFiles (strDirx, "*.html"))
                    File.Delete (strFilex);
                }
            //Alternative Code:
            //My.Computer.FileSystem.DeleteFile(Application.StartupPath & "eLibReport.html", FileIO.UIOption.OnlyErrorDialogs, FileIO.RecycleOption.SendToRecycleBin, FileIO.UICancelOption.ThrowException)
            //My.Computer.FileSystem.DeleteFile(Application.StartupPath & "eLibCollect.html", FileIO.UIOption.OnlyErrorDialogs, FileIO.RecycleOption.SendToRecycleBin, FileIO.UICancelOption.ThrowException)
            catch (Exception ex)
                {
                }
            }
        }
    public class Db
        {
        public static string CurrentDbVersion = "";
        //cnn
        public static string CnnString = "";
        public static string Server2Connect = "";
        public static SqlConnection CnnSS = new SqlConnection ();
        public static SqlCommand CmdSS = new SqlCommand ();
        public static SqlDataAdapter DASS = new SqlDataAdapter ();
        //server
        public static string ServerType = "";
        public static string ServerName = "";
        public static string InstanceName = "";
        public static int InstanceNumber = 0;
        //DS
        public static DataSet DS = new DataSet ();
        public static string BackEnd = "";
        public static string ServerUid = "";
        public static string ServerPwd = "";
        public static string strSQL = "";
        public static bool CopyAndAttachLocalDB (string strCatalog)
            {
            try
                {
                //copy
                if (!File.Exists (Client.eLibDataPath + strCatalog + ".mdf"))
                    {
                    //My.MyProject.Computer.FileSystem.CopyFile (Application.StartupPath + @"DBs\" + strCatalog + ".mdf", Client.eLibDataPath + strCatalog + ".mdf", Microsoft.VisualBasic.FileIO.UIOption.AllDialogs, Microsoft.VisualBasic.FileIO.UICancelOption.ThrowException);
                    }
                if (!File.Exists (Client.eLibDataPath + strCatalog + "_log.ldf"))
                    {
                    //My.MyProject.Computer.FileSystem.CopyFile (Application.StartupPath + @"DBs\" + strCatalog + "_log.ldf", Client.eLibDataPath + strCatalog + "_log.ldf", Microsoft.VisualBasic.FileIO.UIOption.AllDialogs, Microsoft.VisualBasic.FileIO.UICancelOption.ThrowException);
                    }
                //attach
                var conn1 = new SqlConnection (@"Data Source=.\" + Db.InstanceName + "; AttachDbFilename=" + Client.eLibDataPath + strCatalog + ".mdf" + "; Database=" + strCatalog + "; Integrated Security=SSPI");
                if (conn1.State == ConnectionState.Closed)
                    conn1.Open ();
                var cmd1 = new SqlCommand ("SELECT * FROM usrs", conn1);
                var da1 = new SqlDataAdapter ();
                da1.SelectCommand = cmd1;
                cmd1.Dispose ();
                conn1.Close ();
                conn1.Dispose ();
                return true;
                }
            catch (Exception ex)
                {
                //MessageBox.Show (ex.ToString ());
                return false;
                }
            }
        public static bool CheckDBAttached2SqlServerExpress (string strCatalog)
            {
            using (var DBConn = new SqlConnection (@"Server=.\" + Db.InstanceName + "; Initial Catalog=" + strCatalog + "; Integrated Security = SSPI;"))
                {
                try
                    {
                    DBConn.Open ();
                    var DBCmd = new SqlCommand ("Select * From usrs", DBConn);
                    int rows = DBCmd.ExecuteNonQuery ();
                    DBConn.Close ();
                    return true;
                    }
                catch (Exception ex)
                    {
                    DBConn.Close ();
                    return false;
                    }
                }
            }
        public static int ConnectTo (string Server2Connect)
            {
            int Connect2DatabaseRet = default;
            try
                {
                Db.CnnString = Db.BackEnd;
                Db.CnnSS = new SqlConnection (Db.CnnString);
                Db.CnnSS.Open ();
                Connect2DatabaseRet = 1;
                }
            catch (Exception ex)
                {
                DialogResult myansw = (DialogResult) MessageBox.Show ("eLib did not connect to the selected database\r\n \r\n Show details?", "Error connecting to the database", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button2);
                if ((int) myansw == (int) Constants.vbYes)
                    MessageBox.Show (ex.ToString ());
                Connect2DatabaseRet = 0;
                }
            return Connect2DatabaseRet;
            }
        public static void ReadStudentExams ()
            {
            Db.DS.Tables ["tblStudentExams"].Clear ();
            using (var CnnSS = new System.Data.SqlClient.SqlConnection (Db.CnnString))
                {
                CnnSS.Open ();
                //Users 
                Db.DASS = new System.Data.SqlClient.SqlDataAdapter ("SELECT se.StudentExamId, se.StudentId, se.ExamId, s.StudentName, s.StudentPass, se.StartDateTime, se.FinishDateTime, se.StudentExamTags FROM Students s INNER JOIN StudentExams se ON se.StudentId = s.StudentId INNER JOIN Exams e ON se.ExamId = e.ExamId WHERE (e.ExamTags & 1) = 1", CnnSS); // WHERE Exams.IsActive = 1 AND Finished = 0 
                Db.DASS.Fill (Db.DS, "tblStudentExams");
                Db.DASS = new System.Data.SqlClient.SqlDataAdapter ("SELECT ExamId, CourseId, ExamTitle, ExamDateTime, ExamDuration, ExamNTests, ExamTags FROM Exams WHERE (ExamTags & 1) = 1", CnnSS);
                Db.DASS.Fill (Db.DS, "tblExams");
                CnnSS.Close ();
                }
            }
        //methods for wipeOutData
        public static void CloseDbAndExitTheApp ()
            {
            Db.CnnSS.Close ();
            Db.CnnSS.Dispose ();
            Db.CnnSS = null;
            Application.Exit ();
            Environment.Exit (0);
            }
        }
    public static class eLibFile
        {
        public static string cnnFilename = Application.StartupPath + "examinercnn";
        public static string Filename = "";
        public static string Extension = "";
        public static string DestinationFolder = "";
        public static string strFilex; //for import a ref
        }
    public static class User
        {
        public static int Id = 0;
        public static string Name = "";
        public static string Pass = "";
        }
    public static class Exam
        {
        public static int Id;
        public static int Index;
        public static string Title;
        public static string DateTime;
        public static int Duration;
        public static int nTests;
        public static int Variants;
        public static bool ShuffleOptions;
        public static bool IsActive;
        public static bool Training;

        }
    public static class Test
        {
        public static int Id;
        public static int Index;
        public static string Text;
        public static int Type;
        public static int TopicId;
        public static bool TestRTL;
        public static bool OptionsRTL;
        }
    public static class Student
        {
        public static int Id;
        public static string Name;
        public static string Pass;
        public static string StartDateTime;
        public static string FinishDateTime;
        public static int Tags;
        }
    public static class Testbank
        {
        public static int GetStudentExams (int StudentId)
            {
            Db.DS.Tables ["tblExams"].Clear ();
            using (var CnnSS = new System.Data.SqlClient.SqlConnection (Db.CnnString))
                {
                CnnSS.Open ();
                Db.DASS = new System.Data.SqlClient.SqlDataAdapter ("SELECT e.ExamId, e.CourseId, e.ExamTitle, e.ExamDateTime, e.ExamDuration, e.ExamNTests, e.ExamTags FROM Exams e INNER JOIN StudentExams se ON e.ExamId = se.ExamId WHERE StudentId =" + StudentId.ToString () + " AND se.StudentExamTags & 2 = 0 AND e.ExamTags & 1 = 1", CnnSS);
                Db.DASS.Fill (Db.DS, "tblExams");
                CnnSS.Close ();
                }

            return Db.DS.Tables ["tblExams"].Rows.Count;
            }
        public static void GetExamInfoById (int examId)
            {
            Db.DS.Tables ["tblExams"].Clear ();
            using (var CnnSS = new System.Data.SqlClient.SqlConnection (Db.CnnString))
                {
                CnnSS.Open ();
                Db.DASS = new System.Data.SqlClient.SqlDataAdapter ("SELECT ExamId, CourseId, ExamTitle, ExamDateTime, ExamDuration, ExamNTests, ExamTags FROM Exams WHERE ExamId=" + examId.ToString (), CnnSS);
                Db.DASS.Fill (Db.DS, "tblExams");
                CnnSS.Close ();
                }
            }
        public static void GetExamSheet (int StudentId, int examId)
            {
            Db.DS.Tables ["tblExamSheets"].Clear ();
            Db.strSQL = "SELECT ExamId, StudentId, TestId, Opt1Id, Opt2Id, Opt3Id, Opt4Id, Opt5Id, ExamSheetTestKey, ExamSheetTestAns, ExamSheetTestTags FROM ExamSheetTests WHERE StudentId = " + StudentId.ToString () + " AND ExamId = " + examId.ToString () + " ORDER BY ExamId";
            using (var CnnSS = new System.Data.SqlClient.SqlConnection (Db.CnnString))
                {
                CnnSS.Open ();
                Db.DASS = new System.Data.SqlClient.SqlDataAdapter (Db.strSQL, CnnSS);
                Db.DASS.Fill (Db.DS, "tblExamSheets");
                CnnSS.Close ();
                }
            }
        public static void GetExamTestById (int examtestid)
            {
            Db.DS.Tables ["tblTests"].Clear ();
            Db.strSQL = "SELECT TestId, CourseId, TopicId, TestTitle, TestType, TestLevel, TestTags FROM Tests WHERE TEstId = " + examtestid.ToString ();
            using (var CnnSS = new System.Data.SqlClient.SqlConnection (Db.CnnString))
                {
                CnnSS.Open ();
                Db.DASS = new System.Data.SqlClient.SqlDataAdapter (Db.strSQL, CnnSS);
                Db.DASS.Fill (Db.DS, "tblTests");
                CnnSS.Close ();
                }
            }
        public static void GetExamTestOption (int examTestOptionId)
            {
            Db.strSQL = "SELECT TestOptionId, TestId, TestOptionTitle, TestOptionTags FROM TestOptions WHERE TestOptionId = " + examTestOptionId.ToString ();
            using (var CnnSS = new System.Data.SqlClient.SqlConnection (Db.CnnString))
                {
                CnnSS.Open ();
                Db.DASS = new System.Data.SqlClient.SqlDataAdapter (Db.strSQL, CnnSS);
                Db.DASS.Fill (Db.DS, "tblTestOptions");
                CnnSS.Close ();
                }
            }
        //save-update
        public static void SaveExamSheet ()
            {
            try
                {
                using (var CnnSS = new System.Data.SqlClient.SqlConnection (Db.CnnString))
                    {
                    int c = 0;
                    CnnSS.Open ();
                    for (int i = 0; i < Db.DS.Tables ["tblExamSheets"].Rows.Count; i++)
                        {
                        Db.strSQL = "UPDATE ExamSheets SET Ans=@ans, Tags=@tags WHERE ExamId=@examid AND StudentId=@Studentid AND TestId=@testid";
                        var cmd = new System.Data.SqlClient.SqlCommand (Db.strSQL, CnnSS);
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue ("@ans", Db.DS.Tables ["tblExamSheets"].Rows [i] [9].ToString ());
                        cmd.Parameters.AddWithValue ("@tags", Db.DS.Tables ["tblExamSheets"].Rows [i] [10].ToString ());
                        cmd.Parameters.AddWithValue ("@examid", Db.DS.Tables ["tblExamSheets"].Rows [i] [0].ToString ());
                        cmd.Parameters.AddWithValue ("@Studentid", Db.DS.Tables ["tblExamSheets"].Rows [i] [1].ToString ());
                        cmd.Parameters.AddWithValue ("@testid", Db.DS.Tables ["tblExamSheets"].Rows [i] [2].ToString ());
                        c = cmd.ExecuteNonQuery ();
                        }
                    CnnSS.Close ();
                    }
                }
            catch (Exception ex)
                {
                MessageBox.Show (ex.ToString ());
                }
            }
        public static void SetExamStartTag ()
            {
            try
                {
                using (var CnnSS = new System.Data.SqlClient.SqlConnection (Db.CnnString))
                    {
                    int c = 0;
                    CnnSS.Open ();
                    Db.strSQL = "UPDATE StudentExams SET StudentExamTags=StudentExamTags | 1, StartDateTime=@datetime WHERE StudentId=@Studentid AND ExamId=@examid";
                    var cmd = new System.Data.SqlClient.SqlCommand (Db.strSQL, CnnSS);
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue ("@datetime", DateTime.Now.ToString ("yyyy-MM-dd . HH-mm"));
                    cmd.Parameters.AddWithValue ("@Studentid", Student.Id.ToString ());
                    cmd.Parameters.AddWithValue ("@examid", Exam.Id.ToString ());
                    c = cmd.ExecuteNonQuery ();
                    CnnSS.Close ();
                    }
                }
            catch (Exception ex)
                {
                MessageBox.Show (ex.ToString ());
                }
            }
        public static void SetExamFinishTag ()
            {
            try
                {
                using (var CnnSS = new System.Data.SqlClient.SqlConnection (Db.CnnString))
                    {
                    int c = 0;
                    CnnSS.Open ();
                    Db.strSQL = "UPDATE StudentExams SET StudentExamTags=StudentExamTags | 2 , FinishDateTime=@datetime WHERE StudentId=@Studentid AND ExamId=@examid";
                    var cmd = new System.Data.SqlClient.SqlCommand (Db.strSQL, CnnSS);
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue ("@datetime", DateTime.Now.ToString ("yyyy-MM-dd . HH-mm"));
                    cmd.Parameters.AddWithValue ("@Studentid", Student.Id.ToString ());
                    cmd.Parameters.AddWithValue ("@examid", Exam.Id.ToString ());
                    c = cmd.ExecuteNonQuery ();
                    CnnSS.Close ();
                    }
                }
            catch (Exception ex)
                {
                MessageBox.Show (ex.ToString ());
                }
            }
        public static void GetTestOptionById (int optionid)
            {
            Db.DS.Tables ["tblTestOptions"].Clear ();
            Db.strSQL = "Select TestOptionId TestId, TestOptionTitle, TestOptionTags FROM TestOptions WHERE TestOptionId = " + optionid.ToString ();
            using (var CnnSS = new System.Data.SqlClient.SqlConnection (Db.CnnString))
                {
                CnnSS.Open ();
                Db.DASS = new System.Data.SqlClient.SqlDataAdapter (Db.strSQL, CnnSS);
                Db.DASS.Fill (Db.DS, "tblTestOptions");
                CnnSS.Close ();
                }
            }
        public static void AddHeader2Report (string strTitle)
            {
            FileSystem.PrintLine (1, "<head><title>eLib Report</title><style>table, th, td {border: 1px solid;}</style></head>");
            FileSystem.PrintLine (1, "<body>");
            FileSystem.PrintLine (1, "<p style='color:Black; font-family:tahoma; font-size:12px; text-align: center'>[" + DateTime.Now.ToString ("yyyy.MM.dd - HH:mm") + "]</p>");
            //FileSystem.PrintLine (1, "<p style='color:Black; font-family:tahoma; font-size:12px; text-align: center'>eLib - " + strTitle + " " + User.Name + "</p>");
            //FileSystem.PrintLine (1, "<p style='color:Black; font-family:tahoma; font-size:12px; text-align: center'>DB Type: " + Report.Caption + " - BackEnd: " + Db.CurrentDbVersion + "</p>");
            FileSystem.PrintLine (1, "<hr>");
            }
        public static void AddFooter2Report ()
            {
            FileSystem.PrintLine (1, "<p style='font-family:tahoma; font-size:12px'></p><br>");
            FileSystem.PrintLine (1, "<style>table, th,td {border: 1px solid;} .button {border: none;color: black;padding: 5px 20px;Text-align: center;Text-decoration: none;display: inline-block;font-family:Tahoma;Font-Size: 12px;margin: 10px 5px;cursor: pointer;}.button1 {background-Color: lightsilver; border-radius: 4px;}.button2 {background-Color: lightgreen; border-radius: 4px;}.button3 {background-Color: salmon; border-radius: 4px;}</style>");
            string Footerx = "<a href=\"http://msht.ir/app_eLib/eLib_00.html\">eLib</a> Desktop App <a href=\"http://msht.ir\">[ www.msht.ir ]</a> , Faculty of Science, <a href=\"https://sku.ac.ir\">SKU</a>. Developer: <a href=\"https://sku.ac.ir/en/DepartmentGroup/ProfessorForm.aspx?ID=143\">Dr. Majid Sharifi-Tehrani</a> (1400-1403 / 2021-2025)";
            string Footer = "<p style='font-family:tahoma; font-size:10px; text-align: center'>" + Footerx + "<hr> <button class=\"button button1\" onclick=\"location.href='http://msht.ir/app_eLib/eLib_00.html';\">eLib guide</button> <button class=\"button button1\" onclick=\"location.href='http://msht.ir';\">website</button> <button class=\"button button1\" onclick=\"location.href='https://sku.ac.ir/en/DepartmentGroup/ProfessorForm.aspx?ID=143';\">about author</button>  <button class=\"button button3\" onclick=\"self.close();\">close</button> <hr></p>";
            FileSystem.PrintLine (1, Footer);
            FileSystem.PrintLine (1, "</body></html>");
            }
        }
    internal class Report
        {
        public static int Settings = 0x3;   //&H2C = &B000000011 = 3 
        public static string Caption = "";
        public static string Header = "eLib Desktop App [ www.msht.ir ],  by: Dr. Majid Sharifi-Tehrani, Faculty of Science (SKU), 2024";
        public static string Footer = "eLib Desktop App [ www.msht.ir ],  by: Dr. Majid Sharifi-Tehrani, Faculty of Science (SKU), 2024";
        }

    }
