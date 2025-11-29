namespace Proyecto_EF_FP_G2
{
    partial class Lista_de_ventas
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
            dgvlistaventas = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            Column6 = new DataGridViewTextBoxColumn();
            Column7 = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvlistaventas).BeginInit();
            SuspendLayout();
            // 
            // dgvlistaventas
            // 
            dgvlistaventas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvlistaventas.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4, Column5, Column6, Column7 });
            dgvlistaventas.Location = new Point(85, 66);
            dgvlistaventas.Name = "dgvlistaventas";
            dgvlistaventas.RowHeadersWidth = 51;
            dgvlistaventas.Size = new Size(803, 489);
            dgvlistaventas.TabIndex = 0;
            // 
            // Column1
            // 
            Column1.HeaderText = "Cliente";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.Width = 150;
            // 
            // Column2
            // 
            Column2.HeaderText = "DNI";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.Width = 125;
            // 
            // Column3
            // 
            Column3.HeaderText = "Fecha";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            Column3.Width = 125;
            // 
            // Column4
            // 
            Column4.HeaderText = "Producto";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            Column4.Width = 150;
            // 
            // Column5
            // 
            Column5.HeaderText = "Precio";
            Column5.MinimumWidth = 6;
            Column5.Name = "Column5";
            Column5.Width = 60;
            // 
            // Column6
            // 
            Column6.HeaderText = "Cantidad";
            Column6.MinimumWidth = 6;
            Column6.Name = "Column6";
            Column6.Width = 80;
            // 
            // Column7
            // 
            Column7.HeaderText = "Total";
            Column7.MinimumWidth = 6;
            Column7.Name = "Column7";
            Column7.Width = 60;
            // 
            // Lista_de_ventas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(981, 624);
            Controls.Add(dgvlistaventas);
            Name = "Lista_de_ventas";
            Text = "Lista_de_ventas";
            ((System.ComponentModel.ISupportInitialize)dgvlistaventas).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvlistaventas;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewTextBoxColumn Column6;
        private DataGridViewTextBoxColumn Column7;
    }
}