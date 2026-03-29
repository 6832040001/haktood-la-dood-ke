using System;

namespace ProductApp
{
    public class Product
    {
        // รหัสสินค้าต้องเป็นตัวอ่านอย่างเดียวหลังจากสร้างเสร็จ
        public string Id { get; }

        public string Name { get; set; }

        private decimal _price;
        // ราคาสินค้าห้ามติดลบ (ถ้าต่ำกว่า 0 ให้เซตเป็น 0)
        public decimal Price
        {
            get { return _price; }
            set 
            { 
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

        // Constructor สำหรับรับค่าเริ่มต้นตอนสร้าง Object
        public Product(string id, string name, decimal price, int stock)
        {
            Id = id;
            Name = name;
            Price = price; // ใช้ Property Price เพื่อเช็คเงื่อนไขราคาทันที
            Stock = stock;
        }
    }
}
