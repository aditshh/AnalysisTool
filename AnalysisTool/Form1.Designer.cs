namespace AnalysisTool
{
    partial class AnalysisTool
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
            this.folderpathLabel = new System.Windows.Forms.Label();
            this.tableLabel = new System.Windows.Forms.Label();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.folderpathTextBox = new System.Windows.Forms.TextBox();
            this.tablenameTextBox = new System.Windows.Forms.TextBox();
            this.generateButton = new System.Windows.Forms.Button();
            this.testConnection = new System.Windows.Forms.Button();
            this.resRecCountLabel = new System.Windows.Forms.Label();
            this.resRecCountTextLabel = new System.Windows.Forms.Label();
            this.batchSizeLabel = new System.Windows.Forms.Label();
            this.batchSizeTextBox = new System.Windows.Forms.TextBox();
            this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
            this.pathSelector = new System.Windows.Forms.Button();
            this.resFilesGenTextLabel = new System.Windows.Forms.Label();
            this.resFileGeneratedLabel = new System.Windows.Forms.Label();
            this.pageCountTextBox = new System.Windows.Forms.TextBox();
            this.pageCountLabel = new System.Windows.Forms.Label();
            this.resFolderPathLabel = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.resFolderPathTextLabel = new System.Windows.Forms.Label();
            this.resTableNameLabel = new System.Windows.Forms.Label();
            this.resTableNameTextLabel = new System.Windows.Forms.Label();
            this.resRecProcessedTextLabel = new System.Windows.Forms.Label();
            this.resRecordProcessedLabel = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // folderpathLabel
            // 
            this.folderpathLabel.AutoSize = true;
            this.folderpathLabel.Location = new System.Drawing.Point(60, 89);
            this.folderpathLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.folderpathLabel.Name = "folderpathLabel";
            this.folderpathLabel.Size = new System.Drawing.Size(99, 20);
            this.folderpathLabel.TabIndex = 0;
            this.folderpathLabel.Text = "Folder Path :";
            // 
            // tableLabel
            // 
            this.tableLabel.AutoSize = true;
            this.tableLabel.Location = new System.Drawing.Point(54, 129);
            this.tableLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.tableLabel.Name = "tableLabel";
            this.tableLabel.Size = new System.Drawing.Size(102, 20);
            this.tableLabel.TabIndex = 1;
            this.tableLabel.Text = "Table Name :";
            // 
            // progressBar
            // 
            this.progressBar.Location = new System.Drawing.Point(123, 497);
            this.progressBar.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(316, 35);
            this.progressBar.TabIndex = 2;
            // 
            // folderpathTextBox
            // 
            this.folderpathTextBox.Location = new System.Drawing.Point(174, 89);
            this.folderpathTextBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.folderpathTextBox.Name = "folderpathTextBox";
            this.folderpathTextBox.Size = new System.Drawing.Size(264, 26);
            this.folderpathTextBox.TabIndex = 1;
            // 
            // tablenameTextBox
            // 
            this.tablenameTextBox.Location = new System.Drawing.Point(174, 129);
            this.tablenameTextBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tablenameTextBox.Name = "tablenameTextBox";
            this.tablenameTextBox.Size = new System.Drawing.Size(264, 26);
            this.tablenameTextBox.TabIndex = 2;
            // 
            // generateButton
            // 
            this.generateButton.Location = new System.Drawing.Point(338, 565);
            this.generateButton.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.generateButton.Name = "generateButton";
            this.generateButton.Size = new System.Drawing.Size(154, 35);
            this.generateButton.TabIndex = 4;
            this.generateButton.Text = "Generate Files";
            this.generateButton.UseVisualStyleBackColor = true;
            this.generateButton.Click += new System.EventHandler(this.generateButton_Click);
            // 
            // testConnection
            // 
            this.testConnection.AutoEllipsis = true;
            this.testConnection.Location = new System.Drawing.Point(34, 565);
            this.testConnection.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.testConnection.Name = "testConnection";
            this.testConnection.Size = new System.Drawing.Size(154, 35);
            this.testConnection.TabIndex = 6;
            this.testConnection.Text = "Test Connection";
            this.testConnection.UseVisualStyleBackColor = true;
            this.testConnection.Click += new System.EventHandler(this.testConnection_Click);
            // 
            // resRecCountLabel
            // 
            this.resRecCountLabel.AutoSize = true;
            this.resRecCountLabel.Location = new System.Drawing.Point(42, 374);
            this.resRecCountLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.resRecCountLabel.Name = "resRecCountLabel";
            this.resRecCountLabel.Size = new System.Drawing.Size(116, 20);
            this.resRecCountLabel.TabIndex = 7;
            this.resRecCountLabel.Text = "Record Count :";
            // 
            // resRecCountTextLabel
            // 
            this.resRecCountTextLabel.AutoSize = true;
            this.resRecCountTextLabel.Location = new System.Drawing.Point(174, 374);
            this.resRecCountTextLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.resRecCountTextLabel.Name = "resRecCountTextLabel";
            this.resRecCountTextLabel.Size = new System.Drawing.Size(133, 20);
            this.resRecCountTextLabel.TabIndex = 8;
            this.resRecCountTextLabel.Text = "resRecCountText";
            // 
            // batchSizeLabel
            // 
            this.batchSizeLabel.AutoSize = true;
            this.batchSizeLabel.Location = new System.Drawing.Point(60, 169);
            this.batchSizeLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.batchSizeLabel.Name = "batchSizeLabel";
            this.batchSizeLabel.Size = new System.Drawing.Size(98, 20);
            this.batchSizeLabel.TabIndex = 9;
            this.batchSizeLabel.Text = "Batch Size : ";
            // 
            // batchSizeTextBox
            // 
            this.batchSizeTextBox.Location = new System.Drawing.Point(174, 169);
            this.batchSizeTextBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.batchSizeTextBox.Name = "batchSizeTextBox";
            this.batchSizeTextBox.Size = new System.Drawing.Size(264, 26);
            this.batchSizeTextBox.TabIndex = 3;
            // 
            // pathSelector
            // 
            this.pathSelector.Location = new System.Drawing.Point(448, 89);
            this.pathSelector.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pathSelector.Name = "pathSelector";
            this.pathSelector.Size = new System.Drawing.Size(44, 31);
            this.pathSelector.TabIndex = 11;
            this.pathSelector.Text = "...";
            this.pathSelector.UseVisualStyleBackColor = true;
            this.pathSelector.Click += new System.EventHandler(this.pathSelector_Click);
            // 
            // resFilesGenTextLabel
            // 
            this.resFilesGenTextLabel.AutoSize = true;
            this.resFilesGenTextLabel.Location = new System.Drawing.Point(174, 408);
            this.resFilesGenTextLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.resFilesGenTextLabel.Name = "resFilesGenTextLabel";
            this.resFilesGenTextLabel.Size = new System.Drawing.Size(171, 20);
            this.resFilesGenTextLabel.TabIndex = 15;
            this.resFilesGenTextLabel.Text = "resFilesGeneratedText";
            // 
            // resFileGeneratedLabel
            // 
            this.resFileGeneratedLabel.AutoSize = true;
            this.resFileGeneratedLabel.Location = new System.Drawing.Point(25, 408);
            this.resFileGeneratedLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.resFileGeneratedLabel.Name = "resFileGeneratedLabel";
            this.resFileGeneratedLabel.Size = new System.Drawing.Size(131, 20);
            this.resFileGeneratedLabel.TabIndex = 14;
            this.resFileGeneratedLabel.Text = "Files Generated :";
            // 
            // pageCountTextBox
            // 
            this.pageCountTextBox.Location = new System.Drawing.Point(174, 209);
            this.pageCountTextBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pageCountTextBox.Name = "pageCountTextBox";
            this.pageCountTextBox.Size = new System.Drawing.Size(264, 26);
            this.pageCountTextBox.TabIndex = 16;
            // 
            // pageCountLabel
            // 
            this.pageCountLabel.AutoSize = true;
            this.pageCountLabel.Location = new System.Drawing.Point(57, 209);
            this.pageCountLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.pageCountLabel.Name = "pageCountLabel";
            this.pageCountLabel.Size = new System.Drawing.Size(101, 20);
            this.pageCountLabel.TabIndex = 17;
            this.pageCountLabel.Text = "Page Count :";
            // 
            // resFolderPathLabel
            // 
            this.resFolderPathLabel.AutoSize = true;
            this.resFolderPathLabel.Location = new System.Drawing.Point(60, 306);
            this.resFolderPathLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.resFolderPathLabel.Name = "resFolderPathLabel";
            this.resFolderPathLabel.Size = new System.Drawing.Size(99, 20);
            this.resFolderPathLabel.TabIndex = 18;
            this.resFolderPathLabel.Text = "Folder Path :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(226, 262);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(63, 20);
            this.label3.TabIndex = 19;
            this.label3.Text = "Results";
            // 
            // resFolderPathTextLabel
            // 
            this.resFolderPathTextLabel.AutoSize = true;
            this.resFolderPathTextLabel.Location = new System.Drawing.Point(174, 306);
            this.resFolderPathTextLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.resFolderPathTextLabel.Name = "resFolderPathTextLabel";
            this.resFolderPathTextLabel.Size = new System.Drawing.Size(139, 20);
            this.resFolderPathTextLabel.TabIndex = 20;
            this.resFolderPathTextLabel.Text = "resFolderPathText";
            // 
            // resTableNameLabel
            // 
            this.resTableNameLabel.AutoSize = true;
            this.resTableNameLabel.Location = new System.Drawing.Point(54, 340);
            this.resTableNameLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.resTableNameLabel.Name = "resTableNameLabel";
            this.resTableNameLabel.Size = new System.Drawing.Size(102, 20);
            this.resTableNameLabel.TabIndex = 21;
            this.resTableNameLabel.Text = "Table Name :";
            // 
            // resTableNameTextLabel
            // 
            this.resTableNameTextLabel.AutoSize = true;
            this.resTableNameTextLabel.Location = new System.Drawing.Point(174, 340);
            this.resTableNameTextLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.resTableNameTextLabel.Name = "resTableNameTextLabel";
            this.resTableNameTextLabel.Size = new System.Drawing.Size(142, 20);
            this.resTableNameTextLabel.TabIndex = 22;
            this.resTableNameTextLabel.Text = "resTableNameText";
            // 
            // resRecProcessedTextLabel
            // 
            this.resRecProcessedTextLabel.AutoSize = true;
            this.resRecProcessedTextLabel.Location = new System.Drawing.Point(174, 445);
            this.resRecProcessedTextLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.resRecProcessedTextLabel.Name = "resRecProcessedTextLabel";
            this.resRecProcessedTextLabel.Size = new System.Drawing.Size(165, 20);
            this.resRecProcessedTextLabel.TabIndex = 24;
            this.resRecProcessedTextLabel.Text = "resRecProcessedText";
            // 
            // resRecordProcessedLabel
            // 
            this.resRecordProcessedLabel.AutoSize = true;
            this.resRecordProcessedLabel.Location = new System.Drawing.Point(6, 445);
            this.resRecordProcessedLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.resRecordProcessedLabel.Name = "resRecordProcessedLabel";
            this.resRecordProcessedLabel.Size = new System.Drawing.Size(156, 20);
            this.resRecordProcessedLabel.TabIndex = 23;
            this.resRecordProcessedLabel.Text = "Records Processed :";
            // 
            // AnalysisTool
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(579, 655);
            this.Controls.Add(this.resRecProcessedTextLabel);
            this.Controls.Add(this.resRecordProcessedLabel);
            this.Controls.Add(this.resTableNameTextLabel);
            this.Controls.Add(this.resTableNameLabel);
            this.Controls.Add(this.resFolderPathTextLabel);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.resFolderPathLabel);
            this.Controls.Add(this.pageCountTextBox);
            this.Controls.Add(this.pageCountLabel);
            this.Controls.Add(this.resFilesGenTextLabel);
            this.Controls.Add(this.resFileGeneratedLabel);
            this.Controls.Add(this.pathSelector);
            this.Controls.Add(this.batchSizeTextBox);
            this.Controls.Add(this.batchSizeLabel);
            this.Controls.Add(this.resRecCountTextLabel);
            this.Controls.Add(this.resRecCountLabel);
            this.Controls.Add(this.testConnection);
            this.Controls.Add(this.generateButton);
            this.Controls.Add(this.tablenameTextBox);
            this.Controls.Add(this.folderpathTextBox);
            this.Controls.Add(this.progressBar);
            this.Controls.Add(this.tableLabel);
            this.Controls.Add(this.folderpathLabel);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "AnalysisTool";
            this.Text = "Analysis Tool";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label folderpathLabel;
        private System.Windows.Forms.Label tableLabel;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.TextBox folderpathTextBox;
        private System.Windows.Forms.TextBox tablenameTextBox;
        private System.Windows.Forms.Button generateButton;
        private System.Windows.Forms.Button testConnection;
        private System.Windows.Forms.Label resRecCountLabel;
        private System.Windows.Forms.Label resRecCountTextLabel;
        private System.Windows.Forms.Label batchSizeLabel;
        private System.Windows.Forms.TextBox batchSizeTextBox;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;
        private System.Windows.Forms.Button pathSelector;
        private System.Windows.Forms.Label resFilesGenTextLabel;
        private System.Windows.Forms.Label resFileGeneratedLabel;
        private System.Windows.Forms.TextBox pageCountTextBox;
        private System.Windows.Forms.Label pageCountLabel;
        private System.Windows.Forms.Label resFolderPathLabel;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label resFolderPathTextLabel;
        private System.Windows.Forms.Label resTableNameLabel;
        private System.Windows.Forms.Label resTableNameTextLabel;
        private System.Windows.Forms.Label resRecProcessedTextLabel;
        private System.Windows.Forms.Label resRecordProcessedLabel;
    }
}

