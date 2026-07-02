using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SQLite; 

namespace AppA1
{
    public partial class Form1 : Form
    {
        private string connStrA = @"Data Source=D:\Tích hợp hệ thống\AppA.db;Version=3;";
        private string connStrB = @"Data Source=D:\Tích hợp hệ thống\AppB.db;Version=3;";

        public Form1()
        {
            InitializeComponent();
        }

        private void btnThemsp_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTensp.Text) || string.IsNullOrEmpty(txtGiasp.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Tên và Giá sản phẩm!");
                return;
            }

            try
            {
                using (SQLiteConnection conn = new SQLiteConnection(connStrA))
                {
                    conn.Open();
                    string query = "INSERT INTO ProductsA (Name, Price) VALUES (@name, @price)";
                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", txtTensp.Text);
                        cmd.Parameters.AddWithValue("@price", Convert.ToDecimal(txtGiasp.Text));
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Thêm sản phẩm vào AppA thành công!");
                txtTensp.Clear(); // Xóa chữ ô tên sau khi thêm xong
                txtGiasp.Clear(); // Xóa chữ ô giá sau khi thêm xong
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm dữ liệu vào AppA: " + ex.Message);
            }
        }

        private void btnDBsp_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dtA = new DataTable();

               
                using (SQLiteConnection connA = new SQLiteConnection(connStrA))
                {
                    connA.Open();
                    string selectQuery = "SELECT Id, Name, Price FROM ProductsA";
                    using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(selectQuery, connA))
                    {
                        adapter.Fill(dtA);
                    }
                }

                if (dtA.Rows.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu nào ở AppA để đồng bộ!");
                    return;
                }

               
                using (SQLiteConnection connB = new SQLiteConnection(connStrB))
                {
                    connB.Open();

                    
                    string deleteQuery = "DELETE FROM ProductsB";
                    using (SQLiteCommand cmdDel = new SQLiteCommand(deleteQuery, connB))
                    {
                        cmdDel.ExecuteNonQuery();
                    }

                    
                    foreach (DataRow row in dtA.Rows)
                    {
                        string insertQuery = "INSERT INTO ProductsB (Id, Name, Price) VALUES (@id, @name, @price)";
                        using (SQLiteCommand cmdIns = new SQLiteCommand(insertQuery, connB))
                        {
                            cmdIns.Parameters.AddWithValue("@id", row["Id"]);
                            cmdIns.Parameters.AddWithValue("@name", row["Name"]);
                            cmdIns.Parameters.AddWithValue("@price", row["Price"]);
                            cmdIns.ExecuteNonQuery();
                        }
                    }
                }

                MessageBox.Show("Đồng bộ dữ liệu sang AppB thành công tốt đẹp!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đồng bộ dữ liệu: " + ex.Message);
            }
        }
    }
}
        
    



