using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace ProductManager
{
    public partial class Form1 : Form
    {
        private List<Product> _products;
        private BindingSource _bindingSource;

        public Form1()
        {
            InitializeComponent();
            _products = new List<Product>();
            _bindingSource = new BindingSource();
            
            // เชื่อมต่อ List เข้ากับ DataGridView
            _bindingSource.DataSource = _products;
            dataGridView1.DataSource = _bindingSource;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                // ดึงค่าจาก TextBox
                string id = txtId.Text;
                string name = txtName.Text;
                decimal price = 0;
                int stock = 0;

                // ตรวจสอบความถูกต้องเบื้องต้นก่อน
                if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(name))
                {
                    MessageBox.Show("กรุณากรอกรหัสสินค้าและชื่อสินค้า", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(txtPrice.Text, out price))
                {
                    MessageBox.Show("ราคาสินค้าต้องเป็นตัวเลข", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(txtStock.Text, out stock))
                {
                    MessageBox.Show("จำนวนสินค้าต้องเป็นตัวเลขจำนวนเต็ม", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 1. สร้าง Object จากคลาส Product
                Product newProduct = new Product(id, name, price, stock);

                // 2. เก็บไว้ใน List<Product>
                _products.Add(newProduct);
                
                // รีเฟรช DataGridView ให้แสดงข้อมูลล่าสุด
                _bindingSource.ResetBindings(false);

                // ล้างค่าในหน้าจอหลังเพิ่มเสร็จ
                txtId.Clear();
                txtName.Clear();
                txtPrice.Clear();
                txtStock.Clear();
                txtId.Focus();
                
                MessageBox.Show("เพิ่มสินค้าเรียบร้อยแล้ว", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("เกิดข้อผิดพลาด: " + ex.Message, "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
