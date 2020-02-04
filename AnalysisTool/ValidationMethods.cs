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
   class ValidationMethods 
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="folderPath">Validate value in Folder Path textbox.</param>
        /// <returns>false if directory do not exsists and isNull else true</returns>
        public static bool ValidFolderPath(string folderPath)
        {
            if (String.IsNullOrWhiteSpace(folderPath))
            {
                MessageBox.Show("Folder Path is required.", "Error", MessageBoxButtons.OK);
                return false;
            }
            else if (!Directory.Exists(folderPath))
            {
                MessageBox.Show("Invalid directory.", "Error", MessageBoxButtons.OK);
                return false;
            }
            else
            {
                return true;
            }
        }
        
        /// <summary>
        /// Check table Name textbox and valid if it exists. 
        /// </summary>
        /// <param name="tableName">database table</param>
        /// <returns>true if table exists, else false.</returns>
        public static bool ValidTableName(string tableName)
        {
            if (String.IsNullOrWhiteSpace(tableName))
            {
                MessageBox.Show("Table Name is required.", "Error", MessageBoxButtons.OK);
                return false;
            }
            else if (!CheckTableExists(tableName))
            {
                return false;
            }
            else return true;
            
        }

        /// <summary>
        /// Check for mentioned table exists in db.
        /// </summary>
        /// <param name="tableName">Table Name</param>
        /// <returns>true if table exists in db or </returns>
        public static bool CheckTableExists(string tableName)
        {
            try
            {
                using (SqlConnection c = new SqlConnection(AnalysisTool.connectionString))
                {
                    c.Open();
                    string cmdText = @"IF EXISTS(SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES 
                                WHERE TABLE_NAME = '" + tableName + "') SELECT 1 ELSE SELECT 0";
                    SqlCommand cmd = new SqlCommand(cmdText, c);
                    int x = Convert.ToInt32(cmd.ExecuteScalar());
                    if (x == 0)
                    {
                        MessageBox.Show("Table does not exist in the database.", "Error", MessageBoxButtons.OK);
                        return false;
                    }
                    else return true;
                }
            }
            catch (Exception exx)
            {
                MessageBox.Show(exx.Message, "Error", MessageBoxButtons.OK);
                return false;
            }
        }
        
        //return true if success or false.
        public static bool CheckConnection()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(AnalysisTool.connectionString))
                {
                    connection.Open();
                }
                return true;
            }
            catch (Exception ex)
            {
                if (ex is SqlException)
                {
                    MessageBox.Show("Unable to make a connection", "Test Connection", MessageBoxButtons.OK);
                    return false;
                }
                else
                {
                    MessageBox.Show(ex.Message, "Test Connection", MessageBoxButtons.OK);
                    return false;
                }
            }
        }

    }
    
}
