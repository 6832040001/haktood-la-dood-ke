namespace ProductApp;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        this.lblId = new System.Windows.Forms.Label();
        this.txtId = new System.Windows.Forms.TextBox();
        this.lblName = new System.Windows.Forms.Label();
        this.txtName = new System.Windows.Forms.TextBox();
        this.lblPrice = new System.Windows.Forms.Label();
        this.txtPrice = new System.Windows.Forms.TextBox();
        this.lblStock = new System.Windows.Forms.Label();
        this.txtStock = new System.Windows.Forms.TextBox();
        this.btnAddProduct = new System.Windows.Forms.Button();
        this.dgvProducts = new System.Windows.Forms.DataGridView();
        ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
        this.SuspendLayout();
        
        // lblId
        this.lblId.AutoSize = true;
        this.lblId.Location = new System.Drawing.Point(20, 20);
        this.lblId.Name = "lblId";
        this.lblId.Size = new System.Drawing.Size(65, 20);
        this.lblId.TabIndex = 0;
        this.lblId.Text = "รหัสสินค้า:";
        
        // txtId
        this.txtId.Location = new System.Drawing.Point(100, 17);
        this.txtId.Name = "txtId";
        this.txtId.Size = new System.Drawing.Size(150, 27);
        this.txtId.TabIndex = 1;
        
        // lblName
        this.lblName.AutoSize = true;
        this.lblName.Location = new System.Drawing.Point(20, 60);
        this.lblName.Name = "lblName";
        this.lblName.Size = new System.Drawing.Size(59, 20);
        this.lblName.TabIndex = 2;
        this.lblName.Text = "ชื่อสินค้า:";
        
        // txtName
        this.txtName.Location = new System.Drawing.Point(100, 57);
        this.txtName.Name = "txtName";
        this.txtName.Size = new System.Drawing.Size(150, 27);
        this.txtName.TabIndex = 3;
        
        // lblPrice
        this.lblPrice.AutoSize = true;
        this.lblPrice.Location = new System.Drawing.Point(20, 100);
        this.lblPrice.Name = "lblPrice";
        this.lblPrice.Size = new System.Drawing.Size(41, 20);
        this.lblPrice.TabIndex = 4;
        this.lblPrice.Text = "ราคา:";
        
        // txtPrice
        this.txtPrice.Location = new System.Drawing.Point(100, 97);
        this.txtPrice.Name = "txtPrice";
        this.txtPrice.Size = new System.Drawing.Size(150, 27);
        this.txtPrice.TabIndex = 5;
        
        // lblStock
        this.lblStock.AutoSize = true;
        this.lblStock.Location = new System.Drawing.Point(20, 140);
        this.lblStock.Name = "lblStock";
        this.lblStock.Size = new System.Drawing.Size(46, 20);
        this.lblStock.TabIndex = 6;
        this.lblStock.Text = "สต็อก:";
        
        // txtStock
        this.txtStock.Location = new System.Drawing.Point(100, 137);
        this.txtStock.Name = "txtStock";
        this.txtStock.Size = new System.Drawing.Size(150, 27);
        this.txtStock.TabIndex = 7;
        
        // btnAddProduct
        this.btnAddProduct.Location = new System.Drawing.Point(100, 180);
        this.btnAddProduct.Name = "btnAddProduct";
        this.btnAddProduct.Size = new System.Drawing.Size(150, 35);
        this.btnAddProduct.TabIndex = 8;
        this.btnAddProduct.Text = "เพิ่มสินค้า";
        this.btnAddProduct.UseVisualStyleBackColor = true;
        this.btnAddProduct.Click += new System.EventHandler(this.btnAddProduct_Click);
        
        // dgvProducts
        this.dgvProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.dgvProducts.Location = new System.Drawing.Point(280, 17);
        this.dgvProducts.Name = "dgvProducts";
        this.dgvProducts.RowHeadersWidth = 51;
        this.dgvProducts.RowTemplate.Height = 29;
        this.dgvProducts.Size = new System.Drawing.Size(500, 300);
        this.dgvProducts.TabIndex = 9;
        
        // Form1
        this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(800, 350);
        this.Controls.Add(this.dgvProducts);
        this.Controls.Add(this.btnAddProduct);
        this.Controls.Add(this.txtStock);
        this.Controls.Add(this.lblStock);
        this.Controls.Add(this.txtPrice);
        this.Controls.Add(this.lblPrice);
        this.Controls.Add(this.txtName);
        this.Controls.Add(this.lblName);
        this.Controls.Add(this.txtId);
        this.Controls.Add(this.lblId);
        this.Name = "Form1";
        this.Text = "ระบบจัดการสินค้า";
        ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Label lblId;
    private System.Windows.Forms.TextBox txtId;
    private System.Windows.Forms.Label lblName;
    private System.Windows.Forms.TextBox txtName;
    private System.Windows.Forms.Label lblPrice;
    private System.Windows.Forms.TextBox txtPrice;
    private System.Windows.Forms.Label lblStock;
    private System.Windows.Forms.TextBox txtStock;
    private System.Windows.Forms.Button btnAddProduct;
    private System.Windows.Forms.DataGridView dgvProducts;
}
