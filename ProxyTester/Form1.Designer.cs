namespace ProxyTester
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button btnLoadFile;
        private System.Windows.Forms.Button btnStartTest;
        private System.Windows.Forms.DataGridView dgvResults;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.btnLoadFile = new System.Windows.Forms.Button();
            this.btnStartTest = new System.Windows.Forms.Button();
            this.dgvResults = new System.Windows.Forms.DataGridView();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            // 
            // btnLoadFile
            // 
            this.btnLoadFile.Text = "Загрузить прокси";
            this.btnLoadFile.Location = new System.Drawing.Point(20, 20);
            this.btnLoadFile.Size = new System.Drawing.Size(120, 30);
            this.btnLoadFile.Click += new System.EventHandler(this.btnLoadFile_Click);
            // 
            // btnStartTest
            // 
            this.btnStartTest.Text = "Запустить тест";
            this.btnStartTest.Location = new System.Drawing.Point(160, 20);
            this.btnStartTest.Size = new System.Drawing.Size(120, 30);
            this.btnStartTest.Click += new System.EventHandler(this.btnStartTest_Click);
            // 
            // dgvResults
            // 
            this.dgvResults.Location = new System.Drawing.Point(20, 70);
            this.dgvResults.Size = new System.Drawing.Size(600, 350);
            this.dgvResults.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvResults.Columns.Add("IP", "IP");
            this.dgvResults.Columns.Add("Порт", "Порт");
            this.dgvResults.Columns.Add("Статус", "Статус");
            this.dgvResults.Columns.Add("Время отклика", "Время отклика (мс)");
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(650, 450);
            this.Controls.Add(this.btnLoadFile);
            this.Controls.Add(this.btnStartTest);
            this.Controls.Add(this.dgvResults);
            this.Text = "Local Proxy Tester";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
        }
    }
}
