using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Forms;

namespace InventoryManagementSystem
{
    public partial class OrderModuleForm : Form
    {
        private readonly SqlConnection con = new SqlConnection(
            @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\ASUS\Documents\dbMS.mdf;Integrated Security=True;Connect Timeout=30");
        SqlCommand cm = new SqlCommand();
        SqlDataReader dr;
        public OrderModuleForm()
        {
            InitializeComponent();
            LoadCustomer();
            LoadProduct();
        }

        private void pictureBoxClose_Click(object sender, EventArgs e)
        {
            this.Dispose();
            
        }
        public void LoadCustomer()
        {
            int i = 0;
            dgvCustomer.Rows.Clear();
            cm = new SqlCommand("SELECT cid,cname FROM tbCustomer WHERE CONCAT(cid,cname) LIKE @searchTerm", con);
            cm.Parameters.AddWithValue("@searchTerm", "%" + txtSearchCust.Text + "%");
            con.Open();
            var dragActionReader = cm.ExecuteReader();
            while (dragActionReader.Read())
            {
                i++;
                dgvCustomer.Rows.Add(i, dragActionReader[0].ToString(), dragActionReader[1].ToString());
            }
            dragActionReader.Close();
            con.Close();
        }
        public void LoadProduct()
        {
            int i = 0;
            dgvProduct.Rows.Clear();
            cm = new SqlCommand("SELECT [pId], [pname], [pqty], [pprice], [pdescription], [pcategory] FROM tbProduct WHERE CONCAT(pname, pqty, pprice, pdescription, pcategory) LIKE @searchTerm", con);
            cm.Parameters.AddWithValue("@searchTerm", "%" + txtSearchProd.Text + "%");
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
        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void txtSearchCust_TextChanged(object sender, EventArgs e)
        {
            LoadCustomer();
        }

        private void txtSearchProd_TextChanged(object sender, EventArgs e)
        {
            LoadProduct();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dgvCustomer_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtCid.Text = dgvCustomer.Rows[e.RowIndex].Cells[1].Value?.ToString();
                txtCName.Text = dgvCustomer.Rows[e.RowIndex].Cells[2].Value?.ToString();
            }
        }
        int qty = 0;
        private void dgvProduct_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtPid.Text = dgvProduct.Rows[e.RowIndex].Cells[1].Value.ToString();
                txtPName.Text = dgvProduct.Rows[e.RowIndex].Cells[2].Value.ToString();
                qty = Convert.ToInt32(dgvProduct.Rows[e.RowIndex].Cells[3].Value);
                txtPrice.Text = dgvProduct.Rows[e.RowIndex].Cells[4].Value?.ToString();
                txtTotal.Clear();
                UDQty.Value = 0;
            }
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPrice.Text))
                return;

            if (UDQty.Value > qty)
            {
                MessageBox.Show("Only " + qty + " item(s) are in stock. The quantity has been reset to " + qty + ".", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                UDQty.Value = 0;
                return;
            }
            
            if (decimal.TryParse(txtPrice.Text, out decimal price))
            {
                decimal total = UDQty.Value * price;
                txtTotal.Text = total.ToString("F2");
            }
        }
        private void btnInsert_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtCid.Text))
                {
                    MessageBox.Show("Please select customer!.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtPid.Text))
                {
                    MessageBox.Show("Please select product!.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (UDQty.Value <= 0)
                {
                    MessageBox.Show("Please select a quantity greater than zero.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (MessageBox.Show("Are you sure you want to insert this order?", "Saving Record", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    con.Open();
                    using (SqlTransaction transaction = con.BeginTransaction())
                    {
                        try
                        {
                            using (SqlCommand insertOrder = new SqlCommand("INSERT INTO tbOrder([odate],[pid],[cid],[qty],[price],[total]) VALUES(@odate, @pid, @cid, @qty, @price, @total)", con, transaction))
                            {
                                insertOrder.Parameters.AddWithValue("@odate", dtOrder.Value);
                                insertOrder.Parameters.AddWithValue("@pid", Convert.ToInt32(txtPid.Text));
                                insertOrder.Parameters.AddWithValue("@cid", Convert.ToInt32(txtCid.Text));
                                insertOrder.Parameters.AddWithValue("@qty", Convert.ToInt32(UDQty.Value));
                                insertOrder.Parameters.AddWithValue("@price", Convert.ToDecimal(txtPrice.Text));
                                insertOrder.Parameters.AddWithValue("@total", Convert.ToDecimal(txtTotal.Text));
                                insertOrder.ExecuteNonQuery();
                            }

                            using (SqlCommand updateStock = new SqlCommand("UPDATE tbProduct SET [pqty] = [pqty] - @qty WHERE [pId] = @pId AND [pqty] >= @qty", con, transaction))
                            {
                                updateStock.Parameters.AddWithValue("@qty", Convert.ToInt32(UDQty.Value));
                                updateStock.Parameters.AddWithValue("@pId", Convert.ToInt32(txtPid.Text));
                                if (updateStock.ExecuteNonQuery() != 1)
                                {
                                    throw new InvalidOperationException("The product stock is insufficient or the product no longer exists. No order was saved.");
                                }
                            }

                            transaction.Commit();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                    con.Close();

                    MessageBox.Show("Order has been successfully inserted.");
                    DialogResult = DialogResult.OK;
                    Close();
                }
            }
            catch (Exception ex)
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
                MessageBox.Show(ex.Message);
            }
        }

        public void clear()
        {
            txtCid.Clear();
            txtCName.Clear();

            txtPid.Clear();
            txtPName.Clear();

            txtPrice.Clear();
            UDQty.Value = 1;
            txtTotal.Clear();
            dtOrder.Value = DateTime.Now;

        }

        private void btninsert_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCid.Text))
            {
                MessageBox.Show("Customer ID is required.");
                return;
            }
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            clear();
            btnInsert.Enabled = true;

        }
    }
}
