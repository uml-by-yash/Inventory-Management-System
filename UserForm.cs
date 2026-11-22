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
    public partial class UserForm : Form
    {
        private readonly SqlConnection con = new SqlConnection(
            @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\ASUS\Documents\dbMS.mdf;Integrated Security=True;Connect Timeout=30");
        SqlCommand cm = new SqlCommand();
        public UserForm()
        {
            InitializeComponent();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            LoadUser();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public void LoadUser()
        {
            int i = 0;
            dgvUser.Rows.Clear();
            cm = new SqlCommand("SELECT [User Name], [Full Name], [Password], [Phone] FROM tbUser", con);
            con.Open();
            var dragActionReader = cm.ExecuteReader();
            while (dragActionReader.Read())
            {
                i++;
                dgvUser.Rows.Add(i,dragActionReader[0].ToString(), dragActionReader[1].ToString(), dragActionReader[2].ToString(), dragActionReader[3].ToString());
            }
            dragActionReader.Close();
            con.Close();
        }
        private void dgvUser_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            string colName = dgvUser.Columns[e.ColumnIndex].Name;
            if (colName == "Edit")
            {
                UserModuleForm userModuleForm = new UserModuleForm();
                userModuleForm.txtUserName.Text = dgvUser.Rows[e.RowIndex].Cells[1].Value.ToString();
                userModuleForm.txtPass.Text = dgvUser.Rows[e.RowIndex].Cells[3].Value.ToString();
                userModuleForm.textRePass.Text = userModuleForm.txtPass.Text;
                userModuleForm.txtFullName.Text= dgvUser.Rows[e.RowIndex].Cells[2].Value.ToString();
                userModuleForm.txtPhone.Text = dgvUser.Rows[e.RowIndex].Cells[4].Value.ToString();
                userModuleForm.btnSave.Enabled = false;
                userModuleForm.btnUpdate.Enabled = true;
                userModuleForm.txtUserName.Enabled = true;
                userModuleForm.OriginalUserName = dgvUser.Rows[e.RowIndex].Cells[1].Value.ToString(); userModuleForm.txtPass.Enabled = false;
                userModuleForm.ShowDialog();
            }
            else if (colName == "Delete")
            {
                if (MessageBox.Show("Are you sure you want to delete this user?", "Delete Record", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    cm = new SqlCommand("DELETE FROM tbUser WHERE phone LIKE '" + dgvUser.Rows[e.RowIndex].Cells[4].Value.ToString() +"'", con);
                    con.Open();
                    cm.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("User has been successfully deleted.");
                }
            }
            LoadUser();
        }

        private void customerButton1_Click(object sender, EventArgs e)
        {
            UserModuleForm userModuleForm = new UserModuleForm();
            userModuleForm.btnSave.Enabled = true;
            userModuleForm.btnUpdate.Enabled = false;
            userModuleForm.ShowDialog();
            LoadUser();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
