using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace ProductApp;

public partial class Form1 : Form
{
    // เก็บรายการสินค้า
    private List<Product> _products;

    public Form1()
    {
        InitializeComponent();
        _products = new List<Product>();
        
        // กำหนด DataSource ให้กับ DataGridView เพื่อแสดงผล
        dgvProducts.AutoGenerateColumns = true;
    }

    private void btnAddProduct_Click(object sender, EventArgs e)
    {
        try
        {
            // รับค่าจาก TextBox
            string id = txtId.Text;
            string name = txtName.Text;
            
            if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("กรุณากรอกรหัสสินค้าและชื่อสินค้า");
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price))
            {
                MessageBox.Show("กรุณากรอกราคาให้ถูกต้อง");
                return;
            }

            if (!int.TryParse(txtStock.Text, out int stock))
            {
                MessageBox.Show("กรุณากรอกจำนวนสต็อกให้ถูกต้อง");
                return;
            }

            // สร้าง Object Product
            Product newProduct = new Product(id, name, price, stock);

            // เพิ่มเข้า List
            _products.Add(newProduct);

            // รีเฟรช DataGridView
            RefreshDataGrid();

            // เคลียร์ค่าที่กรอก
            txtId.Clear();
            txtName.Clear();
            txtPrice.Clear();
            txtStock.Clear();
            txtId.Focus();
        }
        catch (Exception ex)
        {
            MessageBox.Show("เกิดข้อผิดพลาด: " + ex.Message);
        }
    }

    private void RefreshDataGrid()
    {
        // ยกเลิกการผูกข้อมูลเดิมก่อนผูกใหม่เพื่อรีเฟรช
        dgvProducts.DataSource = null;
        dgvProducts.DataSource = _products;
    }
}
