using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Windows.Forms;
using System.Linq;
using System.Collections.Generic;

namespace AnalysisTool
{
    public partial class AnalysisTool : Form
    { 
        //Change connection string in App.Config file.
        private static string dbName = "LKDbConnection";

        public AnalysisTool()
        {
            InitializeComponent();
            progressBar.Visible = false;
            testConnection.Visible = false; 

            resRecCountTextLabel.Visible = false;
            resFolderPathTextLabel.Visible = false;
            resTableNameTextLabel.Visible = false;
            resRecCountLabel.Visible = false;
            resRecProcessedTextLabel.Visible = false;
            resFilesGenTextLabel.Visible = false;

            pageCountLabel.Visible = false;
            pageCountTextBox.Visible = false; 

        }
        
        //Retrieves ConnectionString
        public static string GetConnectionString()
        {
            return ConfigurationManager.ConnectionStrings[dbName].ConnectionString;
        }
        
        //Generate FileName to write content/text.
        private static string GetFileName(string folderPath, string fileName)
        {
            string finalFileName = fileName;
            int fileNameCounter = 1;
            //Check if the fileName is generated. 
            while (true)
            {
                string filePath = Path.Combine(folderPath, finalFileName+".txt");
                if (File.Exists(filePath))
                {
                    finalFileName = Path.GetFileNameWithoutExtension(fileName) + "_" + fileNameCounter++ + Path.GetExtension(fileName);
                }
                else
                    break;
            }

            return finalFileName + ".txt";
        }
        
        //Connects to Db - create dataset, and generate files. 
        private void ConnectToData(string connectionString, string folderPath, string tableName, int? btchSize, int? pageCount)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    if (ValidationMethods.CheckTableExists(tableName, connection)==true)
                    {
                        //Main Query
                        //string SQLQuery = @"SELECT Trx.iID, CONVERT(VARCHAR(MAX),CONVERT(VARBINARY(MAX), Trx.Original)) AS SourceFile, Trx.[FileName]
                        //           FROM "+ tableName.Trim() + " Trx WHERE isProcessed = 0";

                        //All col shouldnot be null.
                        if (btchSize == 0)
                        {
                            btchSize = null;
                        }
                        //default batch size 100.
                            int counter = btchSize ?? 1000;
                            string _iiD = "EmployeeID";
                            string _fileContents = "Title";
                            string _fileName = "FirstName";
                            string SQLQuery = @"SELECT TOP "+ counter +" EmployeeID, FirstName, Title FROM "
                                                + tableName + " WHERE isProcessed=0 ORDER BY EmployeeID ASC";

                            var selectCmd = new SqlCommand();
                            selectCmd.CommandText = SQLQuery;
                            selectCmd.CommandType = CommandType.Text;
                            selectCmd.Connection = connection;

                            var selectDataAdapter = new SqlDataAdapter(selectCmd.CommandText, connection);

                            selectDataAdapter.SelectCommand = selectCmd;

                            var dataSet = new DataSet();
                            selectDataAdapter.Fill(dataSet);
                            // dataSet;
                            DataTable dt = dataSet.Tables[0];
                            int rowCount = dt.Rows.Count;
                            
                                 

                            int fileCount = 0;
                            int recCount = 0;
                            if (rowCount > 0)
                            {
                                //to set max value for progress bar
                                counter = (counter > rowCount) ? rowCount :counter;
                                progressBar.Visible = true;
                                resFilesGenTextLabel.Visible = true;
                                resRecProcessedTextLabel.Visible = true;
                            
                            foreach (DataRow dataRow in dataSet.Tables[0].Rows)
                                {
                                    recCount++;
                                //string iiD = Convert.ToString(dataRow["iID"]);
                                //string fileContents = Convert.ToString(dataRow["SourceFile"]);
                                //string fileName = Convert.ToString(dataRow["FileName"]);
                                
                                    string iiD = Convert.ToString(dataRow[_iiD]);
                                    string fileContents = Convert.ToString(dataRow[_fileContents]); // Colm SourceFiles in original table
                                    string fileName = Convert.ToString(dataRow[_fileName]);

                                    //Generate file only if file contents has value
                                    if (!string.IsNullOrEmpty(fileContents))
                                    {
                                        fileName = GetFileName(folderPath, fileName);
                                        string filePath = Path.Combine(folderPath, fileName);
                                        File.WriteAllText(filePath, fileContents);
                                        fileCount++;
                                    }
                                    

                                    var updateCmd = new SqlCommand();
                                    string updateQuery = "UPDATE " + tableName + " SET isProcessed=1 WHERE EmployeeID = " + iiD;
                                    updateCmd.CommandText = updateQuery;
                                    updateCmd.CommandType = CommandType.Text;
                                    updateCmd.Connection = connection;
                                    updateCmd.ExecuteNonQuery();
                                    progressBar.Maximum = Convert.ToInt32(counter);
                                    progressBar.Value += 1;

                                }

                                //int remaining = processedCount - counter;
                                resFolderPathTextLabel.Visible = true;
                                resTableNameTextLabel.Visible = true;
                                //resRecCountTextLabel.Visible = true;
                                resFilesGenTextLabel.Visible = true;
                                resFolderPathTextLabel.Text = folderPath;
                                resTableNameTextLabel.Text = tableName;
                               // resRecCountTextLabel.Text = rowCount.ToString();
                                resRecProcessedTextLabel.Text = recCount.ToString();
                                resFilesGenTextLabel.Text = fileCount.ToString();
                                MessageBox.Show("Process completed." , "Status", MessageBoxButtons.OK);

                            //reset all counters
                                dataSet.Clear();
                                counter = 0;
                                fileCount = 0;
                                recCount = 0;
                            }
                            else
                            {
                                if (dt.Select(_fileContents).Count() == 0)
                                {
                                    MessageBox.Show("No records in the col.", "Status", MessageBoxButtons.OK);
                                }
                                else
                                {
                                    MessageBox.Show("Records to be processed is 0.", "Status", MessageBoxButtons.OK);
                                }
                            }
                        }
                    else { return; }
                }
            }
            catch (SqlException exx)
            {
                MessageBox.Show(exx.Message, "Error", MessageBoxButtons.OK);
            }
        }
       

        //generateButton_Click method triggers all other methods. 
        private void generateButton_Click(object sender, EventArgs e)
        {
            
            //Run AnalysisToolLogic
            /* 1. Change folder path
             * 2. Change database name
             * 3. Double check table name in SELECT + UPDATE commands
             * 4. Recompile application & deploy .exe
             * 5. On DB create user LK_dev if not exists and provide db_owner permission*/

            // 1. Change folder path
            string folderPath = folderpathTextBox.Text.Trim();
            string tableName = tablenameTextBox.Text.Trim();
            var connectionString = GetConnectionString();

            ValidationMethods.CheckConnection(connectionString);

            int btchSize;
            int.TryParse(batchSizeTextBox.Text.Trim(),out btchSize);
            int pageCount;
            int.TryParse(pageCountTextBox.Text.Trim(), out pageCount);

            //Dont move further until table name and folder path are true
            if (!(ValidationMethods.ValidFolderPath(folderPath) && ValidationMethods.ValidTableName(tableName)))
            {
                return;
            }
            else
            {
                progressBar.Value = 0;
                resRecCountTextLabel.Visible = false;
                ConnectToData(connectionString, folderPath, tableName, btchSize, pageCount);
            }
            //var connectionString = GetConnectionString();
            //Process(folderPath,tableName);

        }
        
        private void testConnection_Click(object sender, EventArgs e)
        {
            ValidationMethods.CheckConnection(GetConnectionString());
        }
        
        private void pathSelector_Click(object sender, EventArgs e)
        {
            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                folderpathTextBox.Text = folderBrowserDialog1.SelectedPath;
            }
        }
        
    }
}