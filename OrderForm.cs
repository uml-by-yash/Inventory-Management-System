using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InventoryManagementSystem
{
    public partial class OrderForm : Form
    {
        private readonly SqlConnection con = new SqlConnection(
            @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\ASUS\Documents\dbMS.mdf;Integrated Security=True;Connect Timeout=30");
        SqlCommand cm = new SqlCommand();
        public OrderForm()
        {
            InitializeComponent();
            LoadOrder();
        }

        
        public void orderForm_Load(object sender, EventArgs e)
        {
            this.Load += new System.EventHandler(this.orderForm_Load);
        }
        public void LoadOrder()
        {
            double total = 0;
            int i = 0;
            dgvOrder.Rows.Clear();

            try
            {
                // 1. Search against textBox1.Text (not the label txtSearch)
                // 2. Used parameterized query @search for safety
                string query = "SELECT O.orderId, O.odate, O.pid, P.pname, O.cid, C.cname, O.qty, O.price, O.total " +
                               "FROM tbOrder AS O " +
                               "LEFT JOIN tbCustomer AS C ON O.cid = C.cid " +
                               "LEFT JOIN tbProduct AS P ON O.pid = P.pId " +
                               "WHERE CONCAT(O.orderId, O.odate, O.pid, P.pname, O.cid, C.cname, O.qty, O.price) LIKE @search";

                if (con.State == ConnectionState.Open)
                    con.Close();

                cm = new SqlCommand(query, con);
                cm.Parameters.AddWithValue("@search", "%" + textBox1.Text.Trim() + "%");

                con.Open();
                var dragActionReader = cm.ExecuteReader();
                while (dragActionReader.Read())
                {
                    i++;
                    total += Convert.ToDouble(dragActionReader[8].ToString());

                    // Correct 0-indexed column mapping matching dgvOrder columns:
                    dgvOrder.Rows.Add(
                        i,
                        dragActionReader[0].ToString(),                                            // Order Id
                        Convert.ToDateTime(dragActionReader[1].ToString()).ToString("dd/MM/yyyy"), // Order Date
                        dragActionReader[2].ToString(),                                            // Product Id
                        dragActionReader[3] == DBNull.Value ? "N/A" : dragActionReader[3].ToString(), // Product Name
                        dragActionReader[4].ToString(),                                            // Customer Id
                        dragActionReader[5] == DBNull.Value ? "N/A" : dragActionReader[5].ToString(), // Customer Name
                        dragActionReader[6].ToString(),                                            // Qty
                        dragActionReader[7].ToString(),                                            // Price
                        dragActionReader[8].ToString()                                             // Total Amount
                    );
                }
                dragActionReader.Close();
                con.Close();

                lblQty.Text = i.ToString();
                lblTotal.Text = total.ToString("#,##0.00");
            }
            catch (Exception ex)
            {
                if (con.State == ConnectionState.Open)
                    con.Close();

                MessageBox.Show("Error loading orders: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void dgvOrder_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex < 0)
                return;

            string colName = dgvOrder.Columns[e.ColumnIndex].Name;

            if (colName == "Delete")
            {

                if (MessageBox.Show("Are you sure you want to delete this order?", "Delete Record", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    con.Open();
                    SqlTransaction transaction = con.BeginTransaction();

                    try
                    {
                        string orderId = dgvOrder.Rows[e.RowIndex].Cells[1].Value.ToString();
                        using (SqlCommand cm = new SqlCommand("DELETE FROM tbOrder WHERE orderid = @orderid", con, transaction))
                        {
                            cm.Parameters.AddWithValue("@orderid", orderId);
                            cm.ExecuteNonQuery();
                        }

                        string pid = dgvOrder.Rows[e.RowIndex].Cells[3].Value.ToString();
                        int qty = Convert.ToInt32(dgvOrder.Rows[e.RowIndex].Cells[7].Value);

                        using (SqlCommand updateStock = new SqlCommand("UPDATE tbProduct SET pqty = pqty + @pqty WHERE pid = @pid", con, transaction))
                        {
                            updateStock.Parameters.AddWithValue("@pqty", qty);
                            updateStock.Parameters.AddWithValue("@pid", pid);

                            if (updateStock.ExecuteNonQuery() != 1)
                            {
                                throw new InvalidOperationException("The Product no longer exists.");
                            }
                        }
                        transaction.Commit();
                        MessageBox.Show("Order has been successfully deleted.");
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        MessageBox.Show("Error:" + ex.Message);
                    }
                    finally
                    {
                        con.Close();
                    }
                    LoadOrder();

                }
                
            }

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            OrderModuleForm moduleForm = new OrderModuleForm();
            moduleForm.btnInsert.Enabled = true;
            moduleForm.ShowDialog();
            LoadOrder();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadOrder();

        }
    }
}



