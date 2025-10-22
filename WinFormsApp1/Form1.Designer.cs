namespace WinFormsApp1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            textCedula = new TextBox();
            textNombre = new TextBox();
            textDireccion = new TextBox();
            textTelefono = new TextBox();
            textMail = new TextBox();
            btnGrabarcliente = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            SuspendLayout();
            // 
            // textCedula
            // 
            textCedula.Location = new Point(136, 12);
            textCedula.MaxLength = 10;
            textCedula.Name = "textCedula";
            textCedula.Size = new Size(100, 23);
            textCedula.TabIndex = 0;
            // 
            // textNombre
            // 
            textNombre.Location = new Point(136, 55);
            textNombre.Name = "textNombre";
            textNombre.Size = new Size(189, 23);
            textNombre.TabIndex = 1;
            // 
            // textDireccion
            // 
            textDireccion.Location = new Point(136, 95);
            textDireccion.Name = "textDireccion";
            textDireccion.Size = new Size(189, 23);
            textDireccion.TabIndex = 2;
            // 
            // textTelefono
            // 
            textTelefono.Location = new Point(136, 142);
            textTelefono.Name = "textTelefono";
            textTelefono.Size = new Size(189, 23);
            textTelefono.TabIndex = 3;
            // 
            // textMail
            // 
            textMail.Location = new Point(136, 191);
            textMail.Name = "textMail";
            textMail.Size = new Size(189, 23);
            textMail.TabIndex = 4;
            // 
            // btnGrabarcliente
            // 
            btnGrabarcliente.Location = new Point(122, 274);
            btnGrabarcliente.Name = "btnGrabarcliente";
            btnGrabarcliente.Size = new Size(148, 23);
            btnGrabarcliente.TabIndex = 5;
            btnGrabarcliente.Text = "Grabar Cliente";
            btnGrabarcliente.UseVisualStyleBackColor = true;
            btnGrabarcliente.Click += btnGrabarcliente_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(61, 24);
            label1.Name = "label1";
            label1.Size = new Size(44, 15);
            label1.TabIndex = 6;
            label1.Text = "Cedula";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(61, 58);
            label2.Name = "label2";
            label2.Size = new Size(51, 15);
            label2.TabIndex = 7;
            label2.Text = "Nombre";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(61, 103);
            label3.Name = "label3";
            label3.Size = new Size(57, 15);
            label3.TabIndex = 8;
            label3.Text = "Direccion";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(61, 145);
            label4.Name = "label4";
            label4.Size = new Size(52, 15);
            label4.TabIndex = 9;
            label4.Text = "Telefono";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(75, 194);
            label5.Name = "label5";
            label5.Size = new Size(30, 15);
            label5.TabIndex = 10;
            label5.Text = "Mail";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(398, 424);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnGrabarcliente);
            Controls.Add(textMail);
            Controls.Add(textTelefono);
            Controls.Add(textDireccion);
            Controls.Add(textNombre);
            Controls.Add(textCedula);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterParent;
            Text = "FacturadorISTLC";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox textCedula;
        private TextBox textNombre;
        private TextBox textDireccion;
        private TextBox textTelefono;
        private TextBox textMail;
        private Button btnGrabarcliente;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
    }
}
