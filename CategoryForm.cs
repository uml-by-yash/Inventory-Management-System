using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InventoryManagementSystem
{
    public partial class CategoryForm : Form
    {
        private readonly SqlConnection con = new SqlConnection(
            @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\ASUS\Documents\dbMS.mdf;Integrated Security=True;Connect Timeout=30");
        SqlCommand cm = new SqlCommand();
        public CategoryForm()
        {
            InitializeComponent();
            LoadCategory();
        }
        public void LoadCategory()
        {
            int i = 0;
            dgvCategory.Rows.Clear();
            cm = new SqlCommand("SELECT catId, catName FROM tbCategory", con);
            con.Open();
            var dragActionReader = cm.ExecuteReader();
            while (dragActionReader.Read())
            {
                i++;
                dgvCategory.Rows.Add(i, dragActionReader[0].ToString(), dragActionReader[1].ToString());
            }
            dragActionReader.Close();
            con.Close();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            CategoryModuleForm moduleform = new CategoryModuleForm();
            moduleform.btnUpdate.Enabled = false;
            moduleform.btnSave.Enabled = true;
            moduleform.ShowDialog();
            LoadCategory();
        }

        private void dgvCategory_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            string colName = dgvCategory.Columns[e.ColumnIndex].Name;
            if (colName == "Edit")
            {
                CategoryModuleForm moduleForm = new CategoryModuleForm();
                moduleForm.txtCatName.Text = dgvCategory.Rows[e.RowIndex].Cells[2].Value.ToString();
                moduleForm.lblCatId.Text = dgvCategory.Rows[e.RowIndex].Cells[1].Value.ToString();
                moduleForm.btnSave.Enabled = false;
                moduleForm.btnUpdate.Enabled = true;
                moduleForm.ShowDialog();
            }
            else if (colName == "Delete")
            {
                if (MessageBox.Show("Are you sure you want to delete this category?", "Delete Record", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    cm = new SqlCommand("DELETE FROM tbCategory WHERE catId LIKE '" + dgvCategory.Rows[e.RowIndex].Cells[1].Value.ToString() + "'", con);
                    con.Open();
                    cm.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("Category has been successfully deleted.");
                }
            }
            LoadCategory();
        }
    }
}
