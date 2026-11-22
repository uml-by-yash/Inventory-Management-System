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
    public partial class ProductForm : Form
    {
        private readonly SqlConnection con = new SqlConnection(
            @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\ASUS\Documents\dbMS.mdf;Integrated Security=True;Connect Timeout=30");
        SqlCommand cm = new SqlCommand();
        public ProductForm()
        {
            InitializeComponent();
            LoadProduct();
        }
        public void LoadProduct()
        {
            int i = 0;
            dgvProduct.Rows.Clear();
            cm = new SqlCommand("SELECT [pId], [pname], [pqty], [pprice], [pdescription], [pcategory] FROM tbProduct WHERE CONCAT(pname, pqty, pprice, pdescription, pcategory) LIKE @searchTerm", con);
            cm.Parameters.AddWithValue("@searchTerm", "%" + txtSearch.Text + "%");
            con.Open();
            var dragActionReader = cm.ExecuteReader();
            while (dragActionReader.Read())
            {
                i++;
                dgvProduct.Rows.Add(i, dragActionReader[0].ToString(), dragActionReader[1].ToString(), dragActionReader[2].ToString(), dragActionReader[3].ToString(), dragActionReader[4].ToString(), dragActionReader[5].ToString());
            }
            dragActionReader.Close();
            con.Close();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            ProductModuleForm moduleform = new ProductModuleForm();
            moduleform.btnUpdate.Enabled = false;
            moduleform.btnSave.Enabled = true;
            moduleform.ShowDialog();
            LoadProduct();
        }

        private void dgvProduct_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            string colName = dgvProduct.Columns[e.ColumnIndex].Name;
            if (colName == "Edit")
            {
                ProductModuleForm productModuleForm = new ProductModuleForm();
                productModuleForm.lblPid.Text = dgvProduct.Rows[e.RowIndex].Cells[1].Value.ToString();
                productModuleForm.txtPname.Text = dgvProduct.Rows[e.RowIndex].Cells[2].Value.ToString();
                productModuleForm.txtPQty.Text = dgvProduct.Rows[e.RowIndex].Cells[3].Value.ToString();
                productModuleForm.txtPPrice.Text = dgvProduct.Rows[e.RowIndex].Cells[4].Value.ToString();
                productModuleForm.txtPDesc.Text = dgvProduct.Rows[e.RowIndex].Cells[5].Value.ToString();
                productModuleForm.comboCat.Text = dgvProduct.Rows[e.RowIndex].Cells[6].Value.ToString();
                productModuleForm.btnSave.Enabled = false;
                productModuleForm.btnUpdate.Enabled = true;
                productModuleForm.ShowDialog();
            }
            else if (colName == "Delete")
            {
                if (MessageBox.Show("Are you sure you want to delete this product?", "Delete Record", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    cm = new SqlCommand("DELETE FROM tbProduct WHERE pId = @pId", con);
                    cm.Parameters.AddWithValue("@pId", dgvProduct.Rows[e.RowIndex].Cells[1].Value.ToString());
                    con.Open();
                    cm.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("Product has been successfully deleted.");
                }
            }
            LoadProduct();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            LoadProduct();
        }
    }
    
}
