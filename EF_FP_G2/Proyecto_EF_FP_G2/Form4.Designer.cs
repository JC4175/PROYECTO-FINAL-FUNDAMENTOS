namespace Proyecto_EF_FP_G2
{
    partial class Form4
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnventa = new Button();
            btnagregarp = new Button();
            groupBox1 = new GroupBox();
            button1 = new Button();
            txtncventa = new TextBox();
            label2 = new Label();
            txtdniventa = new TextBox();
            label1 = new Label();
            groupBox2 = new GroupBox();
            brnbuscapventa = new Button();
            txtcantpventa = new TextBox();
            label8 = new Label();
            label7 = new Label();
            txtstockpventa = new TextBox();
            txtprecioventa = new TextBox();
            label6 = new Label();
            label5 = new Label();
            txtpventa = new TextBox();
            txtcodventa = new TextBox();
            label3 = new Label();
            dgvventa = new DataGridView();
            Producto = new DataGridViewTextBoxColumn();
            Column1 = new DataGridViewTextBoxColumn();
            Cantidad = new DataGridViewTextBoxColumn();
            SubTotal = new DataGridViewTextBoxColumn();
            label4 = new Label();
            label9 = new Label();
            txtgastado = new TextBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvventa).BeginInit();
            SuspendLayout();
            // 
            // btnventa
            // 
            btnventa.Location = new Point(711, 392);
            btnventa.Name = "btnventa";
            btnventa.Size = new Size(174, 29);
            btnventa.TabIndex = 5;
            btnventa.Text = "GENERAR VENTA";
            btnventa.UseVisualStyleBackColor = true;
            btnventa.Click += btnventa_Click;
            // 
            // btnagregarp
            // 
            btnagregarp.Location = new Point(299, 110);
            btnagregarp.Name = "btnagregarp";
            btnagregarp.Size = new Size(184, 29);
            btnagregarp.TabIndex = 8;
            btnagregarp.Text = "AGREGAR PRODUCTO";
            btnagregarp.UseVisualStyleBackColor = true;
            btnagregarp.Click += btnagregarp_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(txtncventa);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtdniventa);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(13, 18);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(515, 141);
            groupBox1.TabIndex = 9;
            groupBox1.TabStop = false;
            groupBox1.Text = "Cliente";
            // 
            // button1
            // 
            button1.Location = new Point(385, 40);
            button1.Name = "button1";
            button1.Size = new Size(100, 64);
            button1.TabIndex = 4;
            button1.Text = "BUSCAR";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // txtncventa
            // 
            txtncventa.Location = new Point(115, 77);
            txtncventa.Name = "txtncventa";
            txtncventa.Size = new Size(214, 27);
            txtncventa.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(9, 77);
            label2.Name = "label2";
            label2.Size = new Size(64, 20);
            label2.TabIndex = 2;
            label2.Text = "Nombre";
            // 
            // txtdniventa
            // 
            txtdniventa.Location = new Point(115, 40);
            txtdniventa.Name = "txtdniventa";
            txtdniventa.Size = new Size(214, 27);
            txtdniventa.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(9, 40);
            label1.Name = "label1";
            label1.Size = new Size(35, 20);
            label1.TabIndex = 0;
            label1.Text = "DNI";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(brnbuscapventa);
            groupBox2.Controls.Add(txtcantpventa);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(btnagregarp);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(txtstockpventa);
            groupBox2.Controls.Add(txtprecioventa);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(txtpventa);
            groupBox2.Controls.Add(txtcodventa);
            groupBox2.Controls.Add(label3);
            groupBox2.Location = new Point(15, 181);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(513, 159);
            groupBox2.TabIndex = 10;
            groupBox2.TabStop = false;
            groupBox2.Text = "Productos";
            // 
            // brnbuscapventa
            // 
            brnbuscapventa.Location = new Point(15, 110);
            brnbuscapventa.Name = "brnbuscapventa";
            brnbuscapventa.Size = new Size(94, 29);
            brnbuscapventa.TabIndex = 10;
            brnbuscapventa.Text = "BUSCAR";
            brnbuscapventa.UseVisualStyleBackColor = true;
            brnbuscapventa.Click += brnbuscapventa_Click;
            // 
            // txtcantpventa
            // 
            txtcantpventa.Location = new Point(388, 67);
            txtcantpventa.Name = "txtcantpventa";
            txtcantpventa.Size = new Size(86, 27);
            txtcantpventa.TabIndex = 9;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(388, 36);
            label8.Name = "label8";
            label8.Size = new Size(69, 20);
            label8.TabIndex = 8;
            label8.Text = "Cantidad";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(317, 36);
            label7.Name = "label7";
            label7.Size = new Size(45, 20);
            label7.TabIndex = 7;
            label7.Text = "Stock";
            // 
            // txtstockpventa
            // 
            txtstockpventa.Location = new Point(317, 67);
            txtstockpventa.Name = "txtstockpventa";
            txtstockpventa.Size = new Size(65, 27);
            txtstockpventa.TabIndex = 6;
            // 
            // txtprecioventa
            // 
            txtprecioventa.Location = new Point(249, 67);
            txtprecioventa.Name = "txtprecioventa";
            txtprecioventa.Size = new Size(62, 27);
            txtprecioventa.TabIndex = 5;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(249, 36);
            label6.Name = "label6";
            label6.Size = new Size(50, 20);
            label6.TabIndex = 4;
            label6.Text = "Precio";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(87, 33);
            label5.Name = "label5";
            label5.Size = new Size(69, 20);
            label5.TabIndex = 3;
            label5.Text = "Producto";
            // 
            // txtpventa
            // 
            txtpventa.Location = new Point(87, 67);
            txtpventa.Name = "txtpventa";
            txtpventa.Size = new Size(156, 27);
            txtpventa.TabIndex = 2;
            // 
            // txtcodventa
            // 
            txtcodventa.Location = new Point(15, 67);
            txtcodventa.Name = "txtcodventa";
            txtcodventa.Size = new Size(66, 27);
            txtcodventa.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(15, 33);
            label3.Name = "label3";
            label3.Size = new Size(58, 20);
            label3.TabIndex = 0;
            label3.Text = "Codigo";
            // 
            // dgvventa
            // 
            dgvventa.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvventa.Columns.AddRange(new DataGridViewColumn[] { Producto, Column1, Cantidad, SubTotal });
            dgvventa.Location = new Point(552, 30);
            dgvventa.Name = "dgvventa";
            dgvventa.RowHeadersWidth = 51;
            dgvventa.Size = new Size(554, 310);
            dgvventa.TabIndex = 11;
            // 
            // Producto
            // 
            Producto.HeaderText = "Producto";
            Producto.MinimumWidth = 6;
            Producto.Name = "Producto";
            Producto.Width = 125;
            // 
            // Column1
            // 
            Column1.HeaderText = "Precio";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.Width = 125;
            // 
            // Cantidad
            // 
            Cantidad.HeaderText = "Cantidad";
            Cantidad.MinimumWidth = 6;
            Cantidad.Name = "Cantidad";
            Cantidad.Width = 125;
            // 
            // SubTotal
            // 
            SubTotal.HeaderText = "Subtotal";
            SubTotal.MinimumWidth = 6;
            SubTotal.Name = "SubTotal";
            SubTotal.Width = 125;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(22, 404);
            label4.Name = "label4";
            label4.Size = new Size(459, 20);
            label4.TabIndex = 12;
            label4.Text = "Usar los botones \"BUSCAR\" para ver los datos de cliente o producto";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(825, 353);
            label9.Name = "label9";
            label9.Size = new Size(121, 20);
            label9.TabIndex = 13;
            label9.Text = "TOTAL GASTADO";
            // 
            // txtgastado
            // 
            txtgastado.Location = new Point(962, 346);
            txtgastado.Name = "txtgastado";
            txtgastado.Size = new Size(125, 27);
            txtgastado.TabIndex = 14;
            // 
            // Form4
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1119, 433);
            Controls.Add(txtgastado);
            Controls.Add(label9);
            Controls.Add(label4);
            Controls.Add(dgvventa);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(btnventa);
            Name = "Form4";
            Text = "VENTA";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvventa).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnventa;
        private Button btnagregarp;
        private GroupBox groupBox1;
        private Label label1;
        private TextBox txtncventa;
        private Label label2;
        private TextBox txtdniventa;
        private Button button1;
        private GroupBox groupBox2;
        private TextBox txtprecioventa;
        private Label label6;
        private Label label5;
        private TextBox txtpventa;
        private TextBox txtcodventa;
        private Label label3;
        private Button brnbuscapventa;
        private TextBox txtcantpventa;
        private Label label8;
        private Label label7;
        private TextBox txtstockpventa;
        private DataGridView dgvventa;
        private Label label4;
        private Label label9;
        private TextBox txtgastado;
        private DataGridViewTextBoxColumn Producto;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Cantidad;
        private DataGridViewTextBoxColumn SubTotal;
    }
}