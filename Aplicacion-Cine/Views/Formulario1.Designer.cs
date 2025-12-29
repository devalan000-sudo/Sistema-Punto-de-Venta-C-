namespace Aplicacion_Cine.Views
{
    partial class Formulario1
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
            cmbPeliculas = new ComboBox();
            pnlAsientos = new FlowLayoutPanel();
            lblTotal = new Label();
            btnConfirmar = new Button();
            cmbTipoCliente = new ComboBox();
            cmbTipoSala = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            SuspendLayout();
            // 
            // cmbPeliculas
            // 
            cmbPeliculas.BackColor = SystemColors.ControlLightLight;
            cmbPeliculas.DisplayMember = "cmbPeliculas";
            cmbPeliculas.ForeColor = SystemColors.InfoText;
            cmbPeliculas.FormattingEnabled = true;
            cmbPeliculas.Location = new Point(0, 0);
            cmbPeliculas.Name = "cmbPeliculas";
            cmbPeliculas.Size = new Size(151, 28);
            cmbPeliculas.TabIndex = 0;
            cmbPeliculas.Text = "Peliculas";
            cmbPeliculas.ValueMember = "cmbPeliculas";
            cmbPeliculas.SelectedIndexChanged += cmbPeliculas_SelectedIndexChanged;
            // 
            // pnlAsientos
            // 
            pnlAsientos.Location = new Point(176, 65);
            pnlAsientos.Name = "pnlAsientos";
            pnlAsientos.Size = new Size(780, 379);
            pnlAsientos.TabIndex = 1;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.BackColor = SystemColors.ActiveCaption;
            lblTotal.ForeColor = SystemColors.InfoText;
            lblTotal.Location = new Point(583, 494);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(84, 20);
            lblTotal.TabIndex = 2;
            lblTotal.Text = "Total: $0.00";
            // 
            // btnConfirmar
            // 
            btnConfirmar.Location = new Point(725, 490);
            btnConfirmar.Name = "btnConfirmar";
            btnConfirmar.Size = new Size(167, 29);
            btnConfirmar.TabIndex = 3;
            btnConfirmar.Text = "Confirmar Compra";
            btnConfirmar.UseVisualStyleBackColor = true;
            btnConfirmar.Click += btnConfirmar_Click;
            // 
            // cmbTipoCliente
            // 
            cmbTipoCliente.FormattingEnabled = true;
            cmbTipoCliente.Items.AddRange(new object[] { "Adulto", "Niño(30%)", "Estudiante(15%)" });
            cmbTipoCliente.Location = new Point(21, 203);
            cmbTipoCliente.Name = "cmbTipoCliente";
            cmbTipoCliente.Size = new Size(119, 28);
            cmbTipoCliente.TabIndex = 4;
            cmbTipoCliente.Text = "Cliente";
            // 
            // cmbTipoSala
            // 
            cmbTipoSala.FormattingEnabled = true;
            cmbTipoSala.Items.AddRange(new object[] { "2D", "3D", "IMAX" });
            cmbTipoSala.Location = new Point(21, 281);
            cmbTipoSala.Name = "cmbTipoSala";
            cmbTipoSala.Size = new Size(119, 28);
            cmbTipoSala.TabIndex = 5;
            cmbTipoSala.Text = "Sala";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Poppins", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(520, 23);
            label1.Name = "label1";
            label1.Size = new Size(138, 26);
            label1.TabIndex = 6;
            label1.Text = "Pantalla Sistema";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(1038, 109);
            label2.Name = "label2";
            label2.Size = new Size(81, 20);
            label2.TabIndex = 7;
            label2.Text = "Disponible";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(1038, 183);
            label3.Name = "label3";
            label3.Size = new Size(70, 20);
            label3.TabIndex = 8;
            label3.Text = "Ocupado";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(1038, 255);
            label4.Name = "label4";
            label4.Size = new Size(98, 20);
            label4.TabIndex = 9;
            label4.Text = "Seleccionado";
            // 
            // button1
            // 
            button1.BackColor = Color.LimeGreen;
            button1.Location = new Point(1002, 104);
            button1.Name = "button1";
            button1.Size = new Size(30, 25);
            button1.TabIndex = 10;
            button1.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            button2.BackColor = Color.Red;
            button2.Location = new Point(1002, 181);
            button2.Name = "button2";
            button2.Size = new Size(30, 25);
            button2.TabIndex = 11;
            button2.UseVisualStyleBackColor = false;
            // 
            // button3
            // 
            button3.BackColor = Color.Yellow;
            button3.Location = new Point(1002, 253);
            button3.Name = "button3";
            button3.Size = new Size(30, 25);
            button3.TabIndex = 12;
            button3.UseVisualStyleBackColor = false;
            // 
            // Formulario1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1159, 594);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(cmbTipoSala);
            Controls.Add(cmbTipoCliente);
            Controls.Add(btnConfirmar);
            Controls.Add(lblTotal);
            Controls.Add(pnlAsientos);
            Controls.Add(cmbPeliculas);
            Name = "Formulario1";
            Text = "Peliculas";
            Load += Formulario1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbPeliculas;
        private FlowLayoutPanel pnlAsientos;
        private Label lblTotal;
        private Button btnConfirmar;
        private ComboBox cmbTipoCliente;
        private ComboBox cmbTipoSala;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button button1;
        private Button button2;
        private Button button3;
    }
}