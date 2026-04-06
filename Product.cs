using System;

namespace ProductManager
{
    public class Product
    {
        // 1. รหัสสินค้าต้องเป็นตัวอ่านอย่างเดียวหลังจากสร้างเสร็จ
        public string Id { get; private set; }
        
        public string Name { get; set; }
        
        private decimal _price;
        public decimal Price
        {
            get { return _price; }
            set 
            { 
                // 2. ถ้าราคาติดลบให้เซตเป็น 0
                if (value < 0)
                {
                    _price = 0;
                }
                else
                {
                    _price = value;
                }
            }
        }
        
        public int Stock { get; set; }

        // 3. Constructor: สำหรับรับค่าเริ่มต้นตอนสร้าง Object
        public Product(string id, string name, decimal price, int stock)
        {
            Id = id;
            Name = name;
            Price = price; // ใช้ Property เพื่อให้รันเงื่อนไขเช็คติดลบ
            Stock = stock;
        }
    }
}
