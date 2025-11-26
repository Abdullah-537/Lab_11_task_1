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
    public partial class CategoryForm : Form
    {
        public CategoryForm()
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

            // Validate CategoryId is a number
            if (!int.TryParse(textBox1.Text, out int categoryId))
            {
                MessageBox.Show("Category ID must be a number!", "Validation Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return;
            }

            try
            {
                using (var context = new LiberaryContext())
                {
                    // Check if CategoryId already exists
                    if (context.Categories.Any(c => c.CategoryId == categoryId))
                    {
                        MessageBox.Show("Category ID already exists! Please use a different ID.",
                                      "Duplicate Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Create new category
                    var category = new Category
                    {
                        CategoryId = categoryId,
                        CategoryName = textBox2.Text.Trim()
                    };

                    // Add to database
                    context.Categories.Add(category);
                    context.SaveChanges();

                    MessageBox.Show($"Category '{category.CategoryName}' added successfully with ID: {category.CategoryId}",
                                  "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Clear textboxes
                    textBox1.Clear();
                    textBox2.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding category: {ex.Message}", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
