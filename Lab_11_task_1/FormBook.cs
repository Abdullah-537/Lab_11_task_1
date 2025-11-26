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
    public partial class FormBook : Form
    {
        public FormBook()
        {
            InitializeComponent();
            using (var context = new LiberaryContext())
            {
                // Load Authors
                var authors = context.Authors.OrderBy(a => a.AuthorID).ToList();
                CBauthors.Items.Clear();

                foreach (var author in authors)
                {
                    while (CBauthors.Items.Count < author.AuthorID)
                    {
                        CBauthors.Items.Add("");  // Fill gaps with empty strings
                    }
                    CBauthors.Items.Insert(author.AuthorID, author.Name);
                }

                // Load Categories (SAME PATTERN)
                var categories = context.Categories.OrderBy(c => c.CategoryId).ToList();
                cbcategory.Items.Clear();

                foreach (var category in categories)
                {
                    while (cbcategory.Items.Count < category.CategoryId)
                    {
                        cbcategory.Items.Add("");  // Fill gaps with empty strings
                    }
                    cbcategory.Items.Insert(category.CategoryId, category.CategoryName);
                }
            }   
        }


        private void btnshow_Click(object sender, EventArgs e)
        {
            using (var context = new LiberaryContext())
            {
                var result = from b in context.Books
                             join a in context.Authors on b.AuthorId equals a.AuthorID
                             join c in context.Categories on b.CategoryId equals c.CategoryId
                             select new
                             {
                                 b.Title,
                                 Author = a.Name,
                             };

                dataGridView1.DataSource = result.ToList();
            }
        }


        private void btnshows_Click(object sender, EventArgs e)
        {
            using (var context = new LiberaryContext())
            {
                var result = from b in context.Books
                             join c in context.Authors on b.AuthorId equals c.AuthorID
                             select new
                             {
                                 b.Title,
                                 c.Name

                             };

                dataGridView1.DataSource = result.ToList();
            }
        }

        private void btnshowauthors_Click(object sender, EventArgs e)
        {
            using (var context = new LiberaryContext())
            {
                var result = from b in context.Books
                             join c in context.Categories on b.CategoryId equals c.CategoryId
                             select new
                             {
                                 b.Title,
                                 c.CategoryName
                             };

                dataGridView1.DataSource = result.ToList();
            }
        }

        private void btninsert_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(textBox2.Text) || cbcategory.SelectedIndex == -1 || CBauthors.SelectedIndex == -1)
            {
                MessageBox.Show("Please fill all the fields", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!int.TryParse(textBox1.Text, out int bookId))
            {
                MessageBox.Show("Book ID must be a number!", "Validation Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var context = new LiberaryContext())
                {
                    // Check if BookId already exists
                    if (context.Books.Any(b => b.BookID == bookId))
                    {
                        MessageBox.Show("Book ID already exists! Please use a different ID.",
                                      "Duplicate Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var book = new Book
                    {
                        BookID = bookId,  // Manually set BookId
                        Title = textBox2.Text,
                        CategoryId = cbcategory.SelectedIndex,
                        AuthorId = CBauthors.SelectedIndex
                    };

                    context.Books.Add(book);
                    context.SaveChanges();

                    MessageBox.Show($"Book '{book.Title}' added with ID: {book.BookID}",
                                  "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    textBox1.Clear();
                    textBox2.Clear();
                    cbcategory.SelectedIndex = -1;
                    CBauthors.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

}
    
