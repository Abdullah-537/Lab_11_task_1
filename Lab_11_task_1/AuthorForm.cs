using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab_11_task_1
{
    public partial class AuthorForm : Form
    {
        public AuthorForm()
        {
            InitializeComponent();
        }

        private void btninsert_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(textBox2.Text))
            {
                MessageBox.Show("Please fill all fields!", "Validation Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validate AuthorId is a number
            if (!int.TryParse(textBox1.Text, out int authorId))
            {
                MessageBox.Show("Author ID must be a number!", "Validation Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return;
            }

            try
            {
                using (var context = new LiberaryContext())
                {
                    // Check if AuthorId already exists
                    if (context.Authors.Any(a => a.AuthorID == authorId))
                    {
                        MessageBox.Show("Author ID already exists! Please use a different ID.",
                                      "Duplicate Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Create new author
                    var author = new Author
                    {
                        AuthorID = authorId,
                        Name = textBox2.Text
                    };

                    // Add to database
                    context.Authors.Add(author);
                    context.SaveChanges();

                    MessageBox.Show($"Author '{author.Name}' added successfully with ID: {author.AuthorID}",
                                  "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Clear textboxes
                    textBox1.Clear();
                    textBox2.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding author: {ex.Message}", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnauthor_no_books_Click(object sender, EventArgs e)
        {
            using (var context = new LiberaryContext())
            {
                var result = (from a in context.Authors
                              join b in context.Books on a.AuthorID equals b.AuthorId into bookGroup
                              select new
                              {
                                  a.Name,
                                  BookCount = bookGroup.Count()
                              }).ToList();  // ← Add this

                DGVauthor.DataSource = result;
            }
        }

        private void btnauthor_book_Click(object sender, EventArgs e)
        {
            var context = new LiberaryContext();
            var results = from a in context.Authors
                          join b in context.Books on a.AuthorID equals b.AuthorId into bookGroup
                          from bg in bookGroup.DefaultIfEmpty()
                          select new
                          {
                              a.Name,
                              BookName = bg == null ? "No Book" : bg.Title
                          };

            DGVauthor.DataSource = results.ToList();
        }
    }
}
