using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace InventoryManagementSystem
{
    public partial class CustomerForm : Form
    {
        private readonly SqlConnection con = new SqlConnection(
            @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\ASUS\Documents\dbMS.mdf;Integrated Security=True;Connect Timeout=30");
        SqlCommand cm = new SqlCommand();
        public CustomerForm()
        {
            InitializeComponent();
            Load += CustomerForm_Load;
            dgvCustomer.CellContentClick += dgvCustomer_CellContentClick;
        }

        private void CustomerForm_Load(object sender, EventArgs e)
        {
            LoadCustomer();
        }

        public void LoadCustomer()
        {
            int i = 0;
            dgvCustomer.Rows.Clear();
            cm = new SqlCommand("SELECT * FROM tbCustomer", con);
            con.Open();
            var dragActionReader = cm.ExecuteReader();
            while (dragActionReader.Read())
            {
                i++;
                dgvCustomer.Rows.Add(i, dragActionReader[0].ToString(), dragActionReader[1].ToString(), dragActionReader[2].ToString());
            }
            dragActionReader.Close();
            con.Close();
        }

        private void customerButton1_Click(object sender, EventArgs e)
        {
            CustomerModuleForm moduleform = new CustomerModuleForm();
            moduleform.btnUpdate.Enabled = false;
            moduleform.btnSave.Enabled = true;
            moduleform.ShowDialog();
            LoadCustomer();
        }
        private void dgvCustomer_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            string colName = dgvCustomer.Columns[e.ColumnIndex].Name;
            if (colName == "Edit")
            {
                CustomerModuleForm moduleForm = new CustomerModuleForm();
                moduleForm.LoadCustomerDetails(
                    dgvCustomer.Rows[e.RowIndex].Cells[1].Value.ToString(),
                    dgvCustomer.Rows[e.RowIndex].Cells[2].Value.ToString(),
                    dgvCustomer.Rows[e.RowIndex].Cells[3].Value.ToString());
                moduleForm.btnSave.Enabled = false;
                moduleForm.btnUpdate.Enabled = true;
                moduleForm.ShowDialog();
            }
            else if (colName == "Delete")
            {
                if (MessageBox.Show("Are you sure you want to delete this user?", "Delete Record", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    cm = new SqlCommand("DELETE FROM tbCustomer WHERE cid LIKE '" + dgvCustomer.Rows[e.RowIndex].Cells[1].Value.ToString() + "'", con);
                    con.Open();
                    cm.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("Customer has been successfully deleted.");
                }
            }
            LoadCustomer();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dgvCustomer_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
