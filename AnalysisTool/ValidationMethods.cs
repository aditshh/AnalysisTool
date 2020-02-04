using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
//using System.Windows.Forms;

namespace AnalysisTool
{
    
   class ValidationMethods : AnalysisTool
    {
        public static bool ValidFolderPath(string folderPath)
        {

            //string folderPath = folderpathTextBox.Text.Trim();

            string folderPathErr = "Folder Path is required.";
            string folderDirErr = "Invalid directory.";
            if (string.IsNullOrEmpty(folderPath))
            {
                MessageBox.Show(folderPathErr, "Error", MessageBoxButtons.OK);
                return false;
            }
            else if (!Directory.Exists(folderPath))
            {
                MessageBox.Show(folderDirErr, "Error", MessageBoxButtons.OK);
                return false;
            }
            else
            {
                return true;
            }
        }
        //get true or false.
        public static bool ValidTableName(string tableName)
        {
            string tableNameErr = "Table Name is required.";
            if (string.IsNullOrEmpty(tableName))
            {
                MessageBox.Show(tableNameErr, "Error", MessageBoxButtons.OK);
                return false;
            }
            else return true;
        }

        public static bool GetBatchSize()
        {

            return true;
        }

        public static bool CheckTableExists(string tableName, SqlConnection c)
        {
            string tableNameNotFoundErr = "Table does not exist in the database.";

            string cmdText = @"IF EXISTS(SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES 
                                WHERE TABLE_NAME = '" + tableName + "') SELECT 1 ELSE SELECT 0";
            SqlCommand cmd = new SqlCommand(cmdText, c);
            int x = Convert.ToInt32(cmd.ExecuteScalar());
            
            if (x == 0)
            {
                MessageBox.Show(tableNameNotFoundErr, "Error", MessageBoxButtons.OK);
                return false;
            }
            else return true;

        }

        public static void CheckConnection(string connectionString)
        {
            try
            {
                SqlConnection connection = new SqlConnection(connectionString);
                connection.Open();
                MessageBox.Show("Success", "Test Connection", MessageBoxButtons.OK);
                
            }
            catch (Exception ex)
            {
                if (ex is SqlException)
                {
                    MessageBox.Show("Unable to make a connection", "Test Connection", MessageBoxButtons.OK);
                }
                else
                {
                    MessageBox.Show(ex.Message, "Test Connection", MessageBoxButtons.OK);
                }
            }
        }


    }
    
}
