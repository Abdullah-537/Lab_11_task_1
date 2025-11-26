namespace Lab_11_task_1
{
    partial class FormBook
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
            label1 = new Label();
            dataGridView1 = new DataGridView();
            label2 = new Label();
            label3 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            label4 = new Label();
            label5 = new Label();
            CBauthors = new ComboBox();
            cbcategory = new ComboBox();
            btnshow = new Button();
            btninsert = new Button();
            btnshowauthors = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.Desktop;
            label1.Location = new Point(564, 9);
            label1.Name = "label1";
            label1.Size = new Size(152, 30);
            label1.TabIndex = 3;
            label1.Text = "Books Section";
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = Color.FromArgb(189, 195, 199);
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(-2, 362);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(1454, 253);
            dataGridView1.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.Desktop;
            label2.Location = new Point(54, 76);
            label2.Name = "label2";
            label2.Size = new Size(92, 30);
            label2.TabIndex = 5;
            label2.Text = "Book ID";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.Desktop;
            label3.Location = new Point(54, 166);
            label3.Name = "label3";
            label3.Size = new Size(128, 30);
            label3.TabIndex = 6;
            label3.Text = "Book Name";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(54, 109);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(135, 23);
            textBox1.TabIndex = 7;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(54, 199);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(141, 23);
            textBox2.TabIndex = 8;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.Desktop;
            label4.Location = new Point(352, 166);
            label4.Name = "label4";
            label4.Size = new Size(102, 30);
            label4.TabIndex = 9;
            label4.Text = "Category";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.Desktop;
            label5.Location = new Point(352, 76);
            label5.Name = "label5";
            label5.Size = new Size(83, 30);
            label5.TabIndex = 11;
            label5.Text = "Author";
            // 
            // CBauthors
            // 
            CBauthors.FormattingEnabled = true;
            CBauthors.Location = new Point(352, 109);
            CBauthors.Name = "CBauthors";
            CBauthors.Size = new Size(121, 23);
            CBauthors.TabIndex = 12;
            // 
            // cbcategory
            // 
            cbcategory.FormattingEnabled = true;
            cbcategory.Location = new Point(352, 199);
            cbcategory.Name = "cbcategory";
            cbcategory.Size = new Size(121, 23);
            cbcategory.TabIndex = 13;
            // 
            // btnshow
            // 
            btnshow.BackColor = Color.FromArgb(64, 64, 64);
            btnshow.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnshow.ForeColor = Color.White;
            btnshow.Location = new Point(54, 299);
            btnshow.Name = "btnshow";
            btnshow.Size = new Size(128, 57);
            btnshow.TabIndex = 14;
            btnshow.Text = "List Books with Authors";
            btnshow.UseVisualStyleBackColor = false;
            btnshow.Click += btnshow_Click;
            // 
            // btninsert
            // 
            btninsert.BackColor = Color.FromArgb(64, 64, 64);
            btninsert.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btninsert.ForeColor = Color.White;
            btninsert.Location = new Point(537, 299);
            btninsert.Name = "btninsert";
            btninsert.Size = new Size(103, 48);
            btninsert.TabIndex = 15;
            btninsert.Text = "Insert";
            btninsert.UseVisualStyleBackColor = false;
            btninsert.Click += btninsert_Click;
            // 
            // btnshowauthors
            // 
            btnshowauthors.BackColor = Color.FromArgb(64, 64, 64);
            btnshowauthors.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnshowauthors.ForeColor = Color.White;
            btnshowauthors.Location = new Point(336, 299);
            btnshowauthors.Name = "btnshowauthors";
            btnshowauthors.Size = new Size(137, 57);
            btnshowauthors.TabIndex = 16;
            btnshowauthors.Text = "List Books with Categories";
            btnshowauthors.UseVisualStyleBackColor = false;
            btnshowauthors.Click += btnshowauthors_Click;
            // 
            // FormBook
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(189, 195, 199);
            ClientSize = new Size(1455, 614);
            Controls.Add(btnshowauthors);
            Controls.Add(btninsert);
            Controls.Add(btnshow);
            Controls.Add(cbcategory);
            Controls.Add(CBauthors);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(dataGridView1);
            Controls.Add(label1);
            ForeColor = Color.Black;
            Name = "FormBook";
            Text = "FormBook";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DataGridView dataGridView1;
        private Label label2;
        private Label label3;
        private TextBox textBox1;
        private TextBox textBox2;
        private Label label4;
        private Label label5;
        private ComboBox CBauthors;
        private ComboBox cbcategory;
        private Button btnshow;
        private Button btninsert;
        private Button btnshowauthors;
    }
}