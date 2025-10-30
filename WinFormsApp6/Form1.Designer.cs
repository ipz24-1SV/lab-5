namespace WinFormsApp6
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            btnGenerate = new Button();
            btnSort = new Button();
            btnSearch = new Button();
            txtKey = new TextBox();
            rtbArray = new TextBox();
            lblResult = new Label();
            lblBinaryCount = new Label();
            lblSequentialCount = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.Location = new Point(10, 10);
            label1.Name = "label1";
            label1.Size = new Size(147, 15);
            label1.TabIndex = 0;
            label1.Text = "Лабораторна робота №5";
            // 
            // btnGenerate
            // 
            btnGenerate.Location = new Point(10, 50);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(150, 30);
            btnGenerate.TabIndex = 1;
            btnGenerate.Text = "Генерувати масив";
            btnGenerate.UseVisualStyleBackColor = true;
            btnGenerate.Click += btnGenerate_Click;
            // 
            // btnSort
            // 
            btnSort.Location = new Point(170, 50);
            btnSort.Name = "btnSort";
            btnSort.Size = new Size(150, 30);
            btnSort.TabIndex = 1;
            btnSort.Text = "Сортувати (вибором)";
            btnSort.UseVisualStyleBackColor = true;
            btnSort.Click += btnSort_Click;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(330, 50);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(150, 30);
            btnSearch.TabIndex = 1;
            btnSearch.Text = "Пошук";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // txtKey
            // 
            txtKey.Location = new Point(10, 90);
            txtKey.Name = "txtKey";
            txtKey.PlaceholderText = "Введіть ключ";
            txtKey.Size = new Size(150, 23);
            txtKey.TabIndex = 2;
            txtKey.TextChanged += txtKey_TextChanged;
            // 
            // rtbArray
            // 
            rtbArray.Location = new Point(10, 120);
            rtbArray.Multiline = true;
            rtbArray.Name = "rtbArray";
            rtbArray.ReadOnly = true;
            rtbArray.ScrollBars = ScrollBars.Vertical;
            rtbArray.Size = new Size(470, 150);
            rtbArray.TabIndex = 3;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new Point(10, 280);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(63, 15);
            lblResult.TabIndex = 4;
            lblResult.Text = "Результат:";
            // 
            // lblBinaryCount
            // 
            lblBinaryCount.AutoSize = true;
            lblBinaryCount.Location = new Point(10, 310);
            lblBinaryCount.Name = "lblBinaryCount";
            lblBinaryCount.Size = new Size(12, 15);
            lblBinaryCount.TabIndex = 5;
            lblBinaryCount.Text = "-";
            // 
            // lblSequentialCount
            // 
            lblSequentialCount.AutoSize = true;
            lblSequentialCount.Location = new Point(10, 340);
            lblSequentialCount.Name = "lblSequentialCount";
            lblSequentialCount.Size = new Size(12, 15);
            lblSequentialCount.TabIndex = 5;
            lblSequentialCount.Text = "-";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(484, 361);
            Controls.Add(lblSequentialCount);
            Controls.Add(lblBinaryCount);
            Controls.Add(lblResult);
            Controls.Add(rtbArray);
            Controls.Add(txtKey);
            Controls.Add(btnSearch);
            Controls.Add(btnSort);
            Controls.Add(btnGenerate);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Сортування та пошук";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnGenerate;
        private Button btnSort;
        private Button btnSearch;
        private TextBox txtKey;
        private TextBox rtbArray;
        private Label lblResult;
        private Label lblBinaryCount;
        private Label lblSequentialCount;
    }
}
