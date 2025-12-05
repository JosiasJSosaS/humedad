namespace humedad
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            numTiempo = new NumericUpDown();
            btnStart = new Button();
            btnStop = new Button();
            numMinimo = new NumericUpDown();
            numMaximo = new NumericUpDown();
            btnEnviar = new Button();
            label1 = new Label();
            label2 = new Label();
            lblMaximo = new Label();
            label3 = new Label();
            TooltipControls = new ToolTip(components);
            menuStrip1 = new MenuStrip();
            archivoToolStripMenuItem = new ToolStripMenuItem();
            salirToolStripMenuItem = new ToolStripMenuItem();
            acercaDeToolStripMenuItem = new ToolStripMenuItem();
            pictureBox1 = new PictureBox();
            dataGridView1 = new DataGridView();
            colHumedadSuelo = new DataGridViewTextBoxColumn();
            colHumedadAmbiente = new DataGridViewTextBoxColumn();
            colSensacionTermica = new DataGridViewTextBoxColumn();
            colTemperatura = new DataGridViewTextBoxColumn();
            colHora = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)numTiempo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numMinimo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numMaximo).BeginInit();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // numTiempo
            // 
            numTiempo.Location = new Point(51, 177);
            numTiempo.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numTiempo.Name = "numTiempo";
            numTiempo.Size = new Size(199, 27);
            numTiempo.TabIndex = 0;
            TooltipControls.SetToolTip(numTiempo, "Tiempo en minutos que se activara forzosamente la bomba");
            numTiempo.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnStart
            // 
            btnStart.BackColor = Color.Lime;
            btnStart.Location = new Point(51, 210);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(94, 29);
            btnStart.TabIndex = 1;
            btnStart.Text = "Start";
            TooltipControls.SetToolTip(btnStart, "Activar forzosamente la bomba");
            btnStart.UseVisualStyleBackColor = false;
            btnStart.Click += btnStart_Click;
            // 
            // btnStop
            // 
            btnStop.BackColor = Color.Red;
            btnStop.ForeColor = SystemColors.ControlText;
            btnStop.Location = new Point(156, 210);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(94, 29);
            btnStop.TabIndex = 2;
            btnStop.Text = "Stop";
            TooltipControls.SetToolTip(btnStop, "Detener forzosamente la bomba");
            btnStop.UseVisualStyleBackColor = false;
            btnStop.Click += btnStop_Click;
            // 
            // numMinimo
            // 
            numMinimo.Location = new Point(51, 317);
            numMinimo.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
            numMinimo.Name = "numMinimo";
            numMinimo.Size = new Size(94, 27);
            numMinimo.TabIndex = 3;
            TooltipControls.SetToolTip(numMinimo, "Cantidad minima de humedad (%) que desactivara la bomba");
            // 
            // numMaximo
            // 
            numMaximo.Location = new Point(156, 317);
            numMaximo.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numMaximo.Name = "numMaximo";
            numMaximo.Size = new Size(94, 27);
            numMaximo.TabIndex = 4;
            TooltipControls.SetToolTip(numMaximo, "Cantidad maxima de humedad (%) que desactivara la bomba");
            numMaximo.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnEnviar
            // 
            btnEnviar.Location = new Point(55, 367);
            btnEnviar.Name = "btnEnviar";
            btnEnviar.Size = new Size(195, 43);
            btnEnviar.TabIndex = 5;
            btnEnviar.Text = "Enviar";
            TooltipControls.SetToolTip(btnEnviar, "Enviar rango de humedad para la bomba");
            btnEnviar.UseVisualStyleBackColor = true;
            btnEnviar.Click += btnEnviar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(49, 260);
            label1.Name = "label1";
            label1.Size = new Size(201, 20);
            label1.TabIndex = 6;
            label1.Text = "Rango de humedad deseado";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(55, 294);
            label2.Name = "label2";
            label2.Size = new Size(60, 20);
            label2.TabIndex = 7;
            label2.Text = "Mínimo";
            // 
            // lblMaximo
            // 
            lblMaximo.AutoSize = true;
            lblMaximo.Location = new Point(156, 294);
            lblMaximo.Name = "lblMaximo";
            lblMaximo.Size = new Size(63, 20);
            lblMaximo.TabIndex = 8;
            lblMaximo.Text = "Máximo";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(71, 127);
            label3.Name = "label3";
            label3.Size = new Size(60, 20);
            label3.TabIndex = 9;
            label3.Text = "Tiempo";
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { archivoToolStripMenuItem, acercaDeToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(982, 28);
            menuStrip1.TabIndex = 19;
            menuStrip1.Text = "menuStrip1";
            // 
            // archivoToolStripMenuItem
            // 
            archivoToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { salirToolStripMenuItem });
            archivoToolStripMenuItem.Name = "archivoToolStripMenuItem";
            archivoToolStripMenuItem.Size = new Size(73, 24);
            archivoToolStripMenuItem.Text = "Archivo";
            // 
            // salirToolStripMenuItem
            // 
            salirToolStripMenuItem.Name = "salirToolStripMenuItem";
            salirToolStripMenuItem.ShortcutKeys = Keys.Alt | Keys.F4;
            salirToolStripMenuItem.Size = new Size(174, 26);
            salirToolStripMenuItem.Text = "Salir";
            salirToolStripMenuItem.Click += salirToolStripMenuItem_Click;
            // 
            // acercaDeToolStripMenuItem
            // 
            acercaDeToolStripMenuItem.Name = "acercaDeToolStripMenuItem";
            acercaDeToolStripMenuItem.Size = new Size(98, 24);
            acercaDeToolStripMenuItem.Text = "Acerca de...";
            acercaDeToolStripMenuItem.Click += acercaDeToolStripMenuItem_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(12, 31);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(958, 123);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 20;
            pictureBox1.TabStop = false;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AllowUserToResizeColumns = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.BorderStyle = BorderStyle.Fixed3D;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { colHumedadSuelo, colHumedadAmbiente, colSensacionTermica, colTemperatura, colHora });
            dataGridView1.Location = new Point(303, 189);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.ScrollBars = ScrollBars.None;
            dataGridView1.Size = new Size(626, 212);
            dataGridView1.TabIndex = 21;
            // 
            // colHumedadSuelo
            // 
            colHumedadSuelo.HeaderText = "Humedad del Suelo";
            colHumedadSuelo.MinimumWidth = 6;
            colHumedadSuelo.Name = "colHumedadSuelo";
            colHumedadSuelo.ReadOnly = true;
            colHumedadSuelo.Width = 125;
            // 
            // colHumedadAmbiente
            // 
            colHumedadAmbiente.HeaderText = "Humedad del Ambiente";
            colHumedadAmbiente.MinimumWidth = 6;
            colHumedadAmbiente.Name = "colHumedadAmbiente";
            colHumedadAmbiente.ReadOnly = true;
            colHumedadAmbiente.Width = 125;
            // 
            // colSensacionTermica
            // 
            colSensacionTermica.HeaderText = "Sensacion Termica";
            colSensacionTermica.MinimumWidth = 6;
            colSensacionTermica.Name = "colSensacionTermica";
            colSensacionTermica.ReadOnly = true;
            colSensacionTermica.Width = 125;
            // 
            // colTemperatura
            // 
            colTemperatura.HeaderText = "Temperatura";
            colTemperatura.MinimumWidth = 6;
            colTemperatura.Name = "colTemperatura";
            colTemperatura.ReadOnly = true;
            colTemperatura.Width = 125;
            // 
            // colHora
            // 
            colHora.HeaderText = "Hora";
            colHora.MinimumWidth = 6;
            colHora.Name = "colHora";
            colHora.ReadOnly = true;
            colHora.Width = 125;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(982, 453);
            Controls.Add(dataGridView1);
            Controls.Add(pictureBox1);
            Controls.Add(label3);
            Controls.Add(lblMaximo);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnEnviar);
            Controls.Add(numMaximo);
            Controls.Add(numMinimo);
            Controls.Add(btnStop);
            Controls.Add(btnStart);
            Controls.Add(numTiempo);
            Controls.Add(menuStrip1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = menuStrip1;
            MaximizeBox = false;
            Name = "Form1";
            Text = "Control de Bomba";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)numTiempo).EndInit();
            ((System.ComponentModel.ISupportInitialize)numMinimo).EndInit();
            ((System.ComponentModel.ISupportInitialize)numMaximo).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private NumericUpDown numTiempo;
        private Button btnStart;
        private Button btnStop;
        private NumericUpDown numMinimo;
        private NumericUpDown numMaximo;
        private Button btnEnviar;
        private Label label1;
        private Label label2;
        private Label lblMaximo;
        private Label label3;
        private ToolTip TooltipControls;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem archivoToolStripMenuItem;
        private ToolStripMenuItem salirToolStripMenuItem;
        private ToolStripMenuItem acercaDeToolStripMenuItem;
        private PictureBox pictureBox1;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn colHumedadSuelo;
        private DataGridViewTextBoxColumn colHumedadAmbiente;
        private DataGridViewTextBoxColumn colSensacionTermica;
        private DataGridViewTextBoxColumn colTemperatura;
        private DataGridViewTextBoxColumn colHora;
    }
}
