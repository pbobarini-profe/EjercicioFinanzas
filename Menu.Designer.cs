
namespace EjercicioClinica
{
    partial class Menu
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnTipoComprobante = new System.Windows.Forms.Button();
            this.btnComprobante = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnComprobante);
            this.panel1.Controls.Add(this.btnTipoComprobante);
            this.panel1.Location = new System.Drawing.Point(12, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(257, 105);
            this.panel1.TabIndex = 0;
            // 
            // btnTipoComprobante
            // 
            this.btnTipoComprobante.Location = new System.Drawing.Point(3, 3);
            this.btnTipoComprobante.Name = "btnTipoComprobante";
            this.btnTipoComprobante.Size = new System.Drawing.Size(125, 94);
            this.btnTipoComprobante.TabIndex = 0;
            this.btnTipoComprobante.Text = "TipoComprobante";
            this.btnTipoComprobante.UseVisualStyleBackColor = true;
            this.btnTipoComprobante.Click += new System.EventHandler(this.btnTipoComprobante_Click);
            // 
            // btnComprobante
            // 
            this.btnComprobante.Location = new System.Drawing.Point(134, 3);
            this.btnComprobante.Name = "btnComprobante";
            this.btnComprobante.Size = new System.Drawing.Size(120, 94);
            this.btnComprobante.TabIndex = 1;
            this.btnComprobante.Text = "Comprobante";
            this.btnComprobante.UseVisualStyleBackColor = true;
            this.btnComprobante.Click += new System.EventHandler(this.btnComprobante_Click);
            // 
            // Menu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(281, 129);
            this.Controls.Add(this.panel1);
            this.Name = "Menu";
            this.Text = "Form1";
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnComprobante;
        private System.Windows.Forms.Button btnTipoComprobante;
    }
}

