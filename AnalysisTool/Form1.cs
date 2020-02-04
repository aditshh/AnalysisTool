using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Windows.Forms;

namespace AnalysisTool
{
    /*
     * IDE Version : Visual studio 2017
     * 1: Change Connection String in App.Config xml.
     * 2: Do as directed for all comments starting with 'TEMP'
     * NOTE: Default value for batchsize is set to 1000
     *       if no or invalid value is passed.
     *       To change default value search for comment starting with 'Default'
    */

    public partial class AnalysisTool : Form
    {
        private static string connectionStringName = "LKDbConnection";

        //TEMP: Change connection string in App.Config.
        public static string connectionString = ConfigurationManager.ConnectionStrings[connectionStringName].ConnectionString;

        private void InitialComponentVisibility()
        {
            progressBar.Visible = false;
            testConnection.Visible = true;
            resRecCountTextLabel.Visible = false;
            resFolderPathTextLabel.Visible = false;
            resTableNameTextLabel.Visible = false;
            resRecCountLabel.Visible = false;
            resRecProcessedTextLabel.Visible = false;
            resFilesGenTextLabel.Visible = false;
        }

        public AnalysisTool()
        {
            InitializeComponent();
            InitialComponentVisibility();
        }

        // summary:
        //     Gets DataTable with 'where isProcessed=0' records.
        //
        // returns:
        //     DataTable or null, pops up error message in case of exception.
        //
        public DataTable GetUnprocessedData(string tableName, int batchSize)
        {
            DataTable dt = null;
            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    //string SQLQuery = @"SELECT TOP " + counter + " iID, CONVERT(VARCHAR(MAX),CONVERT(VARBINARY(MAX), Original)) AS SourceFile, [FileName] FROM "
                    //                        + tableName + " WHERE isProcessed=0";

                    //TEMP: Change the below query.
                    string SQLQuery = @"SELECT TOP " + batchSize + " EmployeeID, FirstName, Title FROM "
                                                     + tableName + " WHERE isProcessed=0 ORDER BY EmployeeID ASC";
                    var selectCmd = new SqlCommand();
                    selectCmd.CommandText = SQLQuery;
                    selectCmd.CommandType = CommandType.Text;
                    selectCmd.Connection = connection;

                    var selectDataAdapter = new SqlDataAdapter(selectCmd.CommandText, connection);

                    selectDataAdapter.SelectCommand = selectCmd;

                    var dataSet = new DataSet();
                    selectDataAdapter.Fill(dataSet);

                    // Datatable
                    dt = dataSet.Tables[0];
                }
            }
            catch (Exception exx)
            {
                MessageBox.Show("Check Query", "Status", MessageBoxButtons.OK);
                MessageBox.Show(exx.Message, "Status", MessageBoxButtons.OK);
            }
            return dt;
        }

        /// <summary>
        /// Create hl7 files from sourcefiles column in Folder Path.
        /// Update column isProcessed=1 in dbo.tableName.
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="folderPath"></param>
        /// <param name="tableName"></param>
        /// <returns>true if all records updated or false</returns>
        private bool ProcessData(DataTable dt, string folderPath, string tableName)
        {
            int rowCount = dt.Rows.Count;
            int filesGenerated = 0;
            int recordCount = 0;
            if (rowCount > 0)
            {
                progressBar.Visible = true;
                resFilesGenTextLabel.Visible = true;
                resRecProcessedTextLabel.Visible = true;
                progressBar.Value = 0;

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    foreach (DataRow dataRow in dt.Rows)
                    {
                        recordCount++;
                        //string iiD = Convert.ToString(dataRow["iID"]);
                        //string fileContents = Convert.ToString(dataRow["SourceFile"]);
                        //string fileName = Convert.ToString(dataRow["FileName"]);

                        //TEMP: Change value in dataRow[<value>]
                        string iiD = Convert.ToString(dataRow["EmployeeID"]);
                        string fileContents = Convert.ToString(dataRow["Title"]);
                        string fileName = Convert.ToString(dataRow["FirstName"]);

                        //Generate file only if SouceFile column has value
                        if (!String.IsNullOrWhiteSpace(fileContents))
                        {
                            fileName = GetFileName(folderPath, fileName);
                            string filePath = Path.Combine(folderPath, fileName);
                            File.WriteAllText(filePath, fileContents);
                            filesGenerated++;
                        }

                        var updateCmd = new SqlCommand();
                        string updateQuery = "UPDATE " + tablenameTextBox.Text.Trim() + " SET isProcessed=1 WHERE EmployeeID = " + iiD;
                        updateCmd.CommandText = updateQuery;
                        updateCmd.CommandType = CommandType.Text;
                        updateCmd.Connection = connection;
                        updateCmd.ExecuteNonQuery();

                        progressBar.Maximum = Convert.ToInt32(rowCount);
                        progressBar.Value += 1;
                    }
                }

                resFolderPathTextLabel.Visible = true;
                resTableNameTextLabel.Visible = true;
                resFilesGenTextLabel.Visible = true;

                resFolderPathTextLabel.Text = folderPath;
                resTableNameTextLabel.Text = tableName;
                resRecProcessedTextLabel.Text = recordCount.ToString();
                resFilesGenTextLabel.Text = filesGenerated.ToString();
                return true;
            }
            else
            {
                return false;
            }
        }

        //TEMP: Remove all occurances of ".txt" in the GetFileName() method.
        private static string GetFileName(string folderPath, string fileName)
        {
            string finalFileName = fileName;
            int fileNameCounter = 1;

            while (true)
            {
                //TEMP: remove .txt
                string filePath = Path.Combine(folderPath, finalFileName + ".txt");
                if (File.Exists(filePath))
                {
                    finalFileName = Path.GetFileNameWithoutExtension(fileName) + "_" + fileNameCounter++ + Path.GetExtension(fileName);
                }
                else
                    break;
            }
            //TEMP: remove .txt
            return finalFileName + ".txt";
        }

        //generateButton_Click method triggers all other methods.
        private void generateButton_Click(object sender, EventArgs e)
        {
            string folderPath = folderpathTextBox.Text.Trim();
            string tableName = tablenameTextBox.Text.Trim();

            int batchSize;
            int.TryParse(batchSizeTextBox.Text.Trim(), out batchSize);

            //DEFAULT: batchSize = 1000
            batchSize = batchSize == 0 ? 1000 : batchSize;

            if (ValidationMethods.CheckConnection())
            {
                MessageBox.Show("Success", "Test Connection", MessageBoxButtons.OK);
            }
            else
            {
                return;
            }

            //Dont move further until table name and folder path valid.
            if (!(ValidationMethods.ValidFolderPath(folderPath) && ValidationMethods.ValidTableName(tableName)))
            {
                return;
            }
            else
            {
                var dt = GetUnprocessedData(tableName, batchSize);
                if (dt == null)
                {
                    return;
                }
                if (ProcessData(dt, folderPath, tableName))
                {
                    MessageBox.Show("Process Complete", "Status", MessageBoxButtons.OK);
                }
                else
                {
                    MessageBox.Show("No records to be processed.", "Status", MessageBoxButtons.OK);
                }
            }
        }

        private void testConnection_Click(object sender, EventArgs e)
        {
            ValidationMethods.CheckConnection();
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