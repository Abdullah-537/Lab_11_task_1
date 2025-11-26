namespace Lab_11_task_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

        }

        private void categoryToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void booksToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormBook bookform = new FormBook();
            bookform.Show();
        }

        private void authorsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AuthorForm formauthor = new AuthorForm();
            formauthor.Show();
        }

        private void categoryToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            CategoryForm formcategory = new CategoryForm();
            formcategory.Show();
        }
    }
}
