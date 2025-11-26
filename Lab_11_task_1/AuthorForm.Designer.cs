namespace Lab_11_task_1
{
    partial class AuthorForm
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
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            label3 = new Label();
            label2 = new Label();
            btnauthor_no_books = new Button();
            btnauthor_book = new Button();
            btninsert = new Button();
            DGVauthor = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)DGVauthor).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.Desktop;
            label1.Location = new Point(574, 9);
            label1.Name = "label1";
            label1.Size = new Size(171, 30);
            label1.TabIndex = 4;
            label1.Text = "Authors Section";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(12, 178);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(141, 23);
            textBox2.TabIndex = 12;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(12, 88);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(135, 23);
            textBox1.TabIndex = 11;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.Desktop;
            label3.Location = new Point(12, 145);
            label3.Name = "label3";
            label3.Size = new Size(147, 30);
            label3.TabIndex = 10;
            label3.Text = "Author Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.Desktop;
            label2.Location = new Point(12, 55);
            label2.Name = "label2";
            label2.Size = new Size(111, 30);
            label2.TabIndex = 9;
            label2.Text = "Author ID";
            // 
            // btnauthor_no_books
            // 
            btnauthor_no_books.BackColor = Color.FromArgb(64, 64, 64);
            btnauthor_no_books.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnauthor_no_books.ForeColor = Color.White;
            btnauthor_no_books.Location = new Point(12, 300);
            btnauthor_no_books.Name = "btnauthor_no_books";
            btnauthor_no_books.Size = new Size(186, 57);
            btnauthor_no_books.TabIndex = 15;
            btnauthor_no_books.Text = "List Authors with No of Books";
            btnauthor_no_books.UseVisualStyleBackColor = false;
            btnauthor_no_books.Click += btnauthor_no_books_Click;
            // 
            // btnauthor_book
            // 
            btnauthor_book.BackColor = Color.FromArgb(64, 64, 64);
            btnauthor_book.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnauthor_book.ForeColor = Color.White;
            btnauthor_book.Location = new Point(255, 300);
            btnauthor_book.Name = "btnauthor_book";
            btnauthor_book.Size = new Size(186, 57);
            btnauthor_book.TabIndex = 16;
            btnauthor_book.Text = "List Authors with  Books";
            btnauthor_book.UseVisualStyleBackColor = false;
            btnauthor_book.Click += btnauthor_book_Click;
            // 
            // btninsert
            // 
            btninsert.BackColor = Color.FromArgb(64, 64, 64);
            btninsert.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btninsert.ForeColor = Color.White;
            btninsert.Location = new Point(525, 300);
            btninsert.Name = "btninsert";
            btninsert.Size = new Size(186, 57);
            btninsert.TabIndex = 17;
            btninsert.Text = "Insert";
            btninsert.UseVisualStyleBackColor = false;
            btninsert.Click += btninsert_Click;
            // 
            // DGVauthor
            // 
            DGVauthor.BackgroundColor = Color.FromArgb(189, 195, 199);
            DGVauthor.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DGVauthor.Location = new Point(3, 393);
            DGVauthor.Name = "DGVauthor";
            DGVauthor.Size = new Size(1454, 253);
            DGVauthor.TabIndex = 18;
            // 
            // AuthorForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(189, 195, 199);
            ClientSize = new Size(1452, 642);
            Controls.Add(DGVauthor);
            Controls.Add(btninsert);
            Controls.Add(btnauthor_book);
            Controls.Add(btnauthor_no_books);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "AuthorForm";
            Text = "AuthorForm";
            ((System.ComponentModel.ISupportInitialize)DGVauthor).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox textBox2;
        private TextBox textBox1;
        private Label label3;
        private Label label2;
        private Button btnauthor_no_books;
        private Button btnauthor_book;
        private Button btninsert;
        private DataGridView DGVauthor;
    }
}