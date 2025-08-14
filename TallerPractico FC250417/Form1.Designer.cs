namespace TallerPractico_FC250417
{
    partial class Estudiantes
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Estudiantes));
            lblpromedio = new Label();
            dgbestudiantes = new DataGridView();
            btnpromgen = new Button();
            btndest = new Button();
            btnmostrar = new Button();
            btnagregar = new Button();
            txtmateria = new TextBox();
            txtnota = new TextBox();
            txtcarrera = new TextBox();
            txtnombape = new TextBox();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox4 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)dgbestudiantes).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            SuspendLayout();
            // 
            // lblpromedio
            // 
            lblpromedio.AutoSize = true;
            lblpromedio.Font = new Font("Sitka Small", 18F);
            lblpromedio.ForeColor = SystemColors.ControlLightLight;
            lblpromedio.Location = new Point(844, 414);
            lblpromedio.Name = "lblpromedio";
            lblpromedio.Size = new Size(0, 43);
            lblpromedio.TabIndex = 29;
            // 
            // dgbestudiantes
            // 
            dgbestudiantes.BackgroundColor = SystemColors.ControlLightLight;
            dgbestudiantes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgbestudiantes.Location = new Point(21, 396);
            dgbestudiantes.Margin = new Padding(3, 4, 3, 4);
            dgbestudiantes.Name = "dgbestudiantes";
            dgbestudiantes.RowHeadersWidth = 51;
            dgbestudiantes.RowTemplate.Height = 25;
            dgbestudiantes.Size = new Size(768, 372);
            dgbestudiantes.TabIndex = 23;
            dgbestudiantes.CellContentClick += dgbestudiantes_CellContentClick;
            // 
            // btnpromgen
            // 
            btnpromgen.BackColor = SystemColors.ControlLight;
            btnpromgen.Font = new Font("Sitka Small", 9F);
            btnpromgen.Location = new Point(844, 313);
            btnpromgen.Margin = new Padding(3, 4, 3, 4);
            btnpromgen.Name = "btnpromgen";
            btnpromgen.Size = new Size(378, 75);
            btnpromgen.TabIndex = 22;
            btnpromgen.Text = "Mostrar promedio general";
            btnpromgen.UseVisualStyleBackColor = false;
            btnpromgen.Click += btnpromgen_Click;
            // 
            // btndest
            // 
            btndest.BackColor = SystemColors.ControlLight;
            btndest.Font = new Font("Sitka Small", 9F);
            btndest.Location = new Point(844, 212);
            btndest.Margin = new Padding(3, 4, 3, 4);
            btndest.Name = "btndest";
            btndest.Size = new Size(378, 75);
            btndest.TabIndex = 21;
            btndest.Text = "Mostrar estudiantes destacados";
            btndest.UseVisualStyleBackColor = false;
            btndest.Click += btndest_Click;
            // 
            // btnmostrar
            // 
            btnmostrar.BackColor = SystemColors.ControlLight;
            btnmostrar.Font = new Font("Sitka Small", 9F);
            btnmostrar.Location = new Point(844, 112);
            btnmostrar.Margin = new Padding(3, 4, 3, 4);
            btnmostrar.Name = "btnmostrar";
            btnmostrar.Size = new Size(378, 75);
            btnmostrar.TabIndex = 20;
            btnmostrar.Text = "Mostrar estudiantes ";
            btnmostrar.UseVisualStyleBackColor = false;
            btnmostrar.Click += btnmostrar_Click;
            // 
            // btnagregar
            // 
            btnagregar.BackColor = SystemColors.ControlLight;
            btnagregar.Font = new Font("Sitka Small", 9F);
            btnagregar.Location = new Point(844, 20);
            btnagregar.Margin = new Padding(3, 4, 3, 4);
            btnagregar.Name = "btnagregar";
            btnagregar.Size = new Size(378, 75);
            btnagregar.TabIndex = 19;
            btnagregar.Text = "Agregar estudiante";
            btnagregar.UseVisualStyleBackColor = false;
            btnagregar.Click += btnagregar_Click;
            // 
            // txtmateria
            // 
            txtmateria.BorderStyle = BorderStyle.None;
            txtmateria.Font = new Font("Sitka Small", 12F);
            txtmateria.Location = new Point(36, 231);
            txtmateria.Margin = new Padding(3, 4, 3, 4);
            txtmateria.Name = "txtmateria";
            txtmateria.PlaceholderText = "Materia";
            txtmateria.Size = new Size(729, 26);
            txtmateria.TabIndex = 18;
            txtmateria.TextAlign = HorizontalAlignment.Center;
            // 
            // txtnota
            // 
            txtnota.BorderStyle = BorderStyle.None;
            txtnota.Font = new Font("Sitka Small", 12F);
            txtnota.Location = new Point(36, 332);
            txtnota.Margin = new Padding(3, 4, 3, 4);
            txtnota.Name = "txtnota";
            txtnota.PlaceholderText = "Calificacion";
            txtnota.Size = new Size(729, 26);
            txtnota.TabIndex = 17;
            txtnota.TextAlign = HorizontalAlignment.Center;
            // 
            // txtcarrera
            // 
            txtcarrera.BorderStyle = BorderStyle.None;
            txtcarrera.Font = new Font("Sitka Small", 12F);
            txtcarrera.Location = new Point(36, 131);
            txtcarrera.Margin = new Padding(3, 4, 3, 4);
            txtcarrera.Name = "txtcarrera";
            txtcarrera.PlaceholderText = "Carrera Estudiante";
            txtcarrera.Size = new Size(729, 26);
            txtcarrera.TabIndex = 16;
            txtcarrera.TextAlign = HorizontalAlignment.Center;
            // 
            // txtnombape
            // 
            txtnombape.BackColor = Color.White;
            txtnombape.BorderStyle = BorderStyle.None;
            txtnombape.Font = new Font("Sitka Small", 12F);
            txtnombape.ForeColor = SystemColors.MenuText;
            txtnombape.Location = new Point(36, 32);
            txtnombape.Margin = new Padding(3, 4, 3, 4);
            txtnombape.Name = "txtnombape";
            txtnombape.PlaceholderText = "Nombre y apellido";
            txtnombape.Size = new Size(729, 26);
            txtnombape.TabIndex = 15;
            txtnombape.TextAlign = HorizontalAlignment.Center;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(20, 20);
            pictureBox1.Margin = new Padding(3, 4, 3, 4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(769, 61);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 24;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(20, 113);
            pictureBox2.Margin = new Padding(3, 4, 3, 4);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(769, 61);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 25;
            pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(20, 217);
            pictureBox3.Margin = new Padding(3, 4, 3, 4);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(769, 61);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 26;
            pictureBox3.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(20, 313);
            pictureBox4.Margin = new Padding(3, 4, 3, 4);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(769, 61);
            pictureBox4.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox4.TabIndex = 27;
            pictureBox4.TabStop = false;
            // 
            // Estudiantes
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(1259, 782);
            Controls.Add(lblpromedio);
            Controls.Add(dgbestudiantes);
            Controls.Add(btnpromgen);
            Controls.Add(btndest);
            Controls.Add(btnmostrar);
            Controls.Add(btnagregar);
            Controls.Add(txtmateria);
            Controls.Add(txtnota);
            Controls.Add(txtcarrera);
            Controls.Add(txtnombape);
            Controls.Add(pictureBox1);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox3);
            Controls.Add(pictureBox4);
            Name = "Estudiantes";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgbestudiantes).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblpromedio;
        private DataGridView dgbestudiantes;
        private Button btnpromgen;
        private Button btndest;
        private Button btnmostrar;
        private Button btnagregar;
        private TextBox txtmateria;
        private TextBox txtnota;
        private TextBox txtcarrera;
        private TextBox txtnombape;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private PictureBox pictureBox4;
    }
}
