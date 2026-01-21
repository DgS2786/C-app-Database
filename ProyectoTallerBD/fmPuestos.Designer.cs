
namespace ProyectoTallerBD
{
    partial class fmPuestos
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
            this.components = new System.ComponentModel.Container();
            this.ocultar4 = new System.Windows.Forms.Panel();
            this.cmPuestoSelec = new System.Windows.Forms.ComboBox();
            this.puestoBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.empresaDataSet = new ProyectoTallerBD.empresaDataSet();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.ocultar3 = new System.Windows.Forms.Panel();
            this.Valida = new System.Windows.Forms.Button();
            this.ocultar5 = new System.Windows.Forms.Panel();
            this.tbnomPuest = new System.Windows.Forms.TextBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.Actualizar = new System.Windows.Forms.Button();
            this.Añadir1 = new System.Windows.Forms.Button();
            this.borra2 = new System.Windows.Forms.Button();
            this.btTerminado = new System.Windows.Forms.Button();
            this.ocultar2 = new System.Windows.Forms.Panel();
            this.pictureBox15 = new System.Windows.Forms.PictureBox();
            this.pictureBox16 = new System.Windows.Forms.PictureBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.pictureBox7 = new System.Windows.Forms.PictureBox();
            this.pictureBox8 = new System.Windows.Forms.PictureBox();
            this.label2 = new System.Windows.Forms.Label();
            this.ocultar1 = new System.Windows.Forms.Panel();
            this.numID = new System.Windows.Forms.NumericUpDown();
            this.pictureBox23 = new System.Windows.Forms.PictureBox();
            this.pictureBox24 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cmPuesto = new System.Windows.Forms.ComboBox();
            this.puestoTableAdapter = new ProyectoTallerBD.empresaDataSetTableAdapters.puestoTableAdapter();
            this.btConsulta = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.puestoBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.empresaDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox15)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox16)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numID)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox23)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox24)).BeginInit();
            this.SuspendLayout();
            // 
            // ocultar4
            // 
            this.ocultar4.Location = new System.Drawing.Point(7, 279);
            this.ocultar4.Name = "ocultar4";
            this.ocultar4.Size = new System.Drawing.Size(295, 66);
            this.ocultar4.TabIndex = 125;
            this.ocultar4.Visible = false;
            // 
            // cmPuestoSelec
            // 
            this.cmPuestoSelec.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(32)))), ((int)(((byte)(49)))));
            this.cmPuestoSelec.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cmPuestoSelec.DataSource = this.puestoBindingSource;
            this.cmPuestoSelec.DisplayMember = "nomPuesto";
            this.cmPuestoSelec.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmPuestoSelec.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmPuestoSelec.ForeColor = System.Drawing.SystemColors.Info;
            this.cmPuestoSelec.FormattingEnabled = true;
            this.cmPuestoSelec.Location = new System.Drawing.Point(24, 310);
            this.cmPuestoSelec.Name = "cmPuestoSelec";
            this.cmPuestoSelec.Size = new System.Drawing.Size(258, 32);
            this.cmPuestoSelec.TabIndex = 132;
            this.cmPuestoSelec.ValueMember = "nomPuesto";
            // 
            // puestoBindingSource
            // 
            this.puestoBindingSource.DataMember = "puesto";
            this.puestoBindingSource.DataSource = this.empresaDataSet;
            // 
            // empresaDataSet
            // 
            this.empresaDataSet.DataSetName = "empresaDataSet";
            this.empresaDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // pictureBox3
            // 
            this.pictureBox3.BackColor = System.Drawing.Color.White;
            this.pictureBox3.Location = new System.Drawing.Point(24, 310);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(258, 32);
            this.pictureBox3.TabIndex = 133;
            this.pictureBox3.TabStop = false;
            // 
            // pictureBox4
            // 
            this.pictureBox4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(64)))), ((int)(((byte)(99)))));
            this.pictureBox4.Location = new System.Drawing.Point(21, 307);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(264, 38);
            this.pictureBox4.TabIndex = 134;
            this.pictureBox4.TabStop = false;
            // 
            // ocultar3
            // 
            this.ocultar3.Location = new System.Drawing.Point(12, 141);
            this.ocultar3.Name = "ocultar3";
            this.ocultar3.Size = new System.Drawing.Size(290, 70);
            this.ocultar3.TabIndex = 119;
            this.ocultar3.Visible = false;
            // 
            // Valida
            // 
            this.Valida.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(32)))), ((int)(((byte)(49)))));
            this.Valida.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Valida.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(64)))), ((int)(((byte)(99)))));
            this.Valida.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Valida.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Valida.ForeColor = System.Drawing.SystemColors.Window;
            this.Valida.Location = new System.Drawing.Point(655, 68);
            this.Valida.Name = "Valida";
            this.Valida.Size = new System.Drawing.Size(187, 32);
            this.Valida.TabIndex = 131;
            this.Valida.Text = "Validar";
            this.Valida.UseVisualStyleBackColor = false;
            this.Valida.Click += new System.EventHandler(this.Valida_Click_1);
            // 
            // ocultar5
            // 
            this.ocultar5.Location = new System.Drawing.Point(346, 285);
            this.ocultar5.Name = "ocultar5";
            this.ocultar5.Size = new System.Drawing.Size(295, 66);
            this.ocultar5.TabIndex = 126;
            this.ocultar5.Visible = false;
            // 
            // tbnomPuest
            // 
            this.tbnomPuest.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(32)))), ((int)(((byte)(49)))));
            this.tbnomPuest.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbnomPuest.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbnomPuest.ForeColor = System.Drawing.Color.White;
            this.tbnomPuest.Location = new System.Drawing.Point(364, 312);
            this.tbnomPuest.Name = "tbnomPuest";
            this.tbnomPuest.Size = new System.Drawing.Size(258, 22);
            this.tbnomPuest.TabIndex = 128;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.White;
            this.pictureBox1.Location = new System.Drawing.Point(364, 312);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(258, 22);
            this.pictureBox1.TabIndex = 129;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(64)))), ((int)(((byte)(99)))));
            this.pictureBox2.Location = new System.Drawing.Point(362, 310);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(262, 26);
            this.pictureBox2.TabIndex = 130;
            this.pictureBox2.TabStop = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(16)))), ((int)(((byte)(25)))));
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(342, 285);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(140, 24);
            this.label3.TabIndex = 127;
            this.label3.Text = "Nuevo Nombre";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(16)))), ((int)(((byte)(25)))));
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(17, 278);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(168, 24);
            this.label4.TabIndex = 124;
            this.label4.Text = "Seleccione Puesto";
            // 
            // Actualizar
            // 
            this.Actualizar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(32)))), ((int)(((byte)(49)))));
            this.Actualizar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Actualizar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(64)))), ((int)(((byte)(99)))));
            this.Actualizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Actualizar.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Actualizar.ForeColor = System.Drawing.SystemColors.Window;
            this.Actualizar.Location = new System.Drawing.Point(666, 292);
            this.Actualizar.Name = "Actualizar";
            this.Actualizar.Size = new System.Drawing.Size(164, 36);
            this.Actualizar.TabIndex = 123;
            this.Actualizar.Text = "Actualizar";
            this.Actualizar.UseVisualStyleBackColor = false;
            this.Actualizar.Click += new System.EventHandler(this.Actualizar_Click_1);
            // 
            // Añadir1
            // 
            this.Añadir1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(32)))), ((int)(((byte)(49)))));
            this.Añadir1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Añadir1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(64)))), ((int)(((byte)(99)))));
            this.Añadir1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Añadir1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Añadir1.ForeColor = System.Drawing.SystemColors.Window;
            this.Añadir1.Location = new System.Drawing.Point(655, 21);
            this.Añadir1.Name = "Añadir1";
            this.Añadir1.Size = new System.Drawing.Size(187, 32);
            this.Añadir1.TabIndex = 122;
            this.Añadir1.Text = "Añadir";
            this.Añadir1.UseVisualStyleBackColor = false;
            this.Añadir1.Click += new System.EventHandler(this.Añadir1_Click_1);
            // 
            // borra2
            // 
            this.borra2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(32)))), ((int)(((byte)(49)))));
            this.borra2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.borra2.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(64)))), ((int)(((byte)(99)))));
            this.borra2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.borra2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.borra2.ForeColor = System.Drawing.SystemColors.Window;
            this.borra2.Location = new System.Drawing.Point(346, 157);
            this.borra2.Name = "borra2";
            this.borra2.Size = new System.Drawing.Size(257, 36);
            this.borra2.TabIndex = 121;
            this.borra2.Text = "Borrar";
            this.borra2.UseVisualStyleBackColor = false;
            this.borra2.Click += new System.EventHandler(this.borra2_Click_1);
            // 
            // btTerminado
            // 
            this.btTerminado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(32)))), ((int)(((byte)(49)))));
            this.btTerminado.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btTerminado.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(64)))), ((int)(((byte)(99)))));
            this.btTerminado.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btTerminado.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btTerminado.ForeColor = System.Drawing.SystemColors.Window;
            this.btTerminado.Location = new System.Drawing.Point(12, 437);
            this.btTerminado.Name = "btTerminado";
            this.btTerminado.Size = new System.Drawing.Size(485, 36);
            this.btTerminado.TabIndex = 120;
            this.btTerminado.Text = "Cerrar Ventana";
            this.btTerminado.UseVisualStyleBackColor = false;
            this.btTerminado.Click += new System.EventHandler(this.btTerminado_Click);
            // 
            // ocultar2
            // 
            this.ocultar2.Location = new System.Drawing.Point(329, 27);
            this.ocultar2.Name = "ocultar2";
            this.ocultar2.Size = new System.Drawing.Size(295, 66);
            this.ocultar2.TabIndex = 111;
            this.ocultar2.Visible = false;
            // 
            // pictureBox15
            // 
            this.pictureBox15.BackColor = System.Drawing.Color.White;
            this.pictureBox15.Location = new System.Drawing.Point(21, 176);
            this.pictureBox15.Name = "pictureBox15";
            this.pictureBox15.Size = new System.Drawing.Size(258, 32);
            this.pictureBox15.TabIndex = 117;
            this.pictureBox15.TabStop = false;
            // 
            // pictureBox16
            // 
            this.pictureBox16.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(64)))), ((int)(((byte)(99)))));
            this.pictureBox16.Location = new System.Drawing.Point(18, 173);
            this.pictureBox16.Name = "pictureBox16";
            this.pictureBox16.Size = new System.Drawing.Size(264, 38);
            this.pictureBox16.TabIndex = 118;
            this.pictureBox16.TabStop = false;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(16)))), ((int)(((byte)(25)))));
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.White;
            this.label10.Location = new System.Drawing.Point(17, 138);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(68, 24);
            this.label10.TabIndex = 116;
            this.label10.Text = "Puesto";
            // 
            // txtNombre
            // 
            this.txtNombre.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(32)))), ((int)(((byte)(49)))));
            this.txtNombre.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtNombre.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNombre.ForeColor = System.Drawing.Color.White;
            this.txtNombre.Location = new System.Drawing.Point(364, 60);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(258, 22);
            this.txtNombre.TabIndex = 112;
            // 
            // pictureBox7
            // 
            this.pictureBox7.BackColor = System.Drawing.Color.White;
            this.pictureBox7.Location = new System.Drawing.Point(364, 60);
            this.pictureBox7.Name = "pictureBox7";
            this.pictureBox7.Size = new System.Drawing.Size(258, 22);
            this.pictureBox7.TabIndex = 113;
            this.pictureBox7.TabStop = false;
            // 
            // pictureBox8
            // 
            this.pictureBox8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(64)))), ((int)(((byte)(99)))));
            this.pictureBox8.Location = new System.Drawing.Point(362, 58);
            this.pictureBox8.Name = "pictureBox8";
            this.pictureBox8.Size = new System.Drawing.Size(262, 26);
            this.pictureBox8.TabIndex = 114;
            this.pictureBox8.TabStop = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(16)))), ((int)(((byte)(25)))));
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(342, 33);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(79, 24);
            this.label2.TabIndex = 110;
            this.label2.Text = "Nombre";
            // 
            // ocultar1
            // 
            this.ocultar1.Location = new System.Drawing.Point(12, 27);
            this.ocultar1.Name = "ocultar1";
            this.ocultar1.Size = new System.Drawing.Size(295, 66);
            this.ocultar1.TabIndex = 109;
            this.ocultar1.Visible = false;
            this.ocultar1.Paint += new System.Windows.Forms.PaintEventHandler(this.ocultar1_Paint);
            // 
            // numID
            // 
            this.numID.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(32)))), ((int)(((byte)(49)))));
            this.numID.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.numID.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numID.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.numID.Location = new System.Drawing.Point(36, 61);
            this.numID.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numID.Name = "numID";
            this.numID.Size = new System.Drawing.Size(258, 25);
            this.numID.TabIndex = 106;
            this.numID.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // pictureBox23
            // 
            this.pictureBox23.BackColor = System.Drawing.Color.White;
            this.pictureBox23.Location = new System.Drawing.Point(36, 61);
            this.pictureBox23.Name = "pictureBox23";
            this.pictureBox23.Size = new System.Drawing.Size(258, 25);
            this.pictureBox23.TabIndex = 107;
            this.pictureBox23.TabStop = false;
            // 
            // pictureBox24
            // 
            this.pictureBox24.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(64)))), ((int)(((byte)(99)))));
            this.pictureBox24.Location = new System.Drawing.Point(34, 59);
            this.pictureBox24.Name = "pictureBox24";
            this.pictureBox24.Size = new System.Drawing.Size(262, 29);
            this.pictureBox24.TabIndex = 108;
            this.pictureBox24.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(16)))), ((int)(((byte)(25)))));
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(17, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(112, 24);
            this.label1.TabIndex = 105;
            this.label1.Text = "ID dePuesto";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // cmPuesto
            // 
            this.cmPuesto.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(32)))), ((int)(((byte)(49)))));
            this.cmPuesto.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cmPuesto.DataSource = this.puestoBindingSource;
            this.cmPuesto.DisplayMember = "nomPuesto";
            this.cmPuesto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmPuesto.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmPuesto.ForeColor = System.Drawing.SystemColors.Info;
            this.cmPuesto.FormattingEnabled = true;
            this.cmPuesto.Location = new System.Drawing.Point(21, 176);
            this.cmPuesto.Name = "cmPuesto";
            this.cmPuesto.Size = new System.Drawing.Size(258, 32);
            this.cmPuesto.TabIndex = 115;
            this.cmPuesto.ValueMember = "nomPuesto";
            // 
            // puestoTableAdapter
            // 
            this.puestoTableAdapter.ClearBeforeFill = true;
            // 
            // btConsulta
            // 
            this.btConsulta.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(32)))), ((int)(((byte)(49)))));
            this.btConsulta.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btConsulta.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(64)))), ((int)(((byte)(99)))));
            this.btConsulta.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btConsulta.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btConsulta.ForeColor = System.Drawing.SystemColors.Window;
            this.btConsulta.Location = new System.Drawing.Point(655, 116);
            this.btConsulta.Name = "btConsulta";
            this.btConsulta.Size = new System.Drawing.Size(187, 32);
            this.btConsulta.TabIndex = 135;
            this.btConsulta.Text = "Buscar";
            this.btConsulta.UseVisualStyleBackColor = false;
            this.btConsulta.Visible = false;
            this.btConsulta.Click += new System.EventHandler(this.btConsulta_Click);
            // 
            // fmPuestos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(16)))), ((int)(((byte)(25)))));
            this.ClientSize = new System.Drawing.Size(858, 485);
            this.Controls.Add(this.btConsulta);
            this.Controls.Add(this.ocultar4);
            this.Controls.Add(this.ocultar5);
            this.Controls.Add(this.cmPuestoSelec);
            this.Controls.Add(this.pictureBox3);
            this.Controls.Add(this.pictureBox4);
            this.Controls.Add(this.ocultar3);
            this.Controls.Add(this.Valida);
            this.Controls.Add(this.tbnomPuest);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.Actualizar);
            this.Controls.Add(this.Añadir1);
            this.Controls.Add(this.borra2);
            this.Controls.Add(this.btTerminado);
            this.Controls.Add(this.ocultar2);
            this.Controls.Add(this.cmPuesto);
            this.Controls.Add(this.pictureBox15);
            this.Controls.Add(this.pictureBox16);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.pictureBox7);
            this.Controls.Add(this.pictureBox8);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.ocultar1);
            this.Controls.Add(this.numID);
            this.Controls.Add(this.pictureBox23);
            this.Controls.Add(this.pictureBox24);
            this.Controls.Add(this.label1);
            this.ForeColor = System.Drawing.Color.White;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "fmPuestos";
            this.Text = "Form2";
            this.Load += new System.EventHandler(this.fmPuestos_Load);
            ((System.ComponentModel.ISupportInitialize)(this.puestoBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.empresaDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox15)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox16)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numID)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox23)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox24)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel ocultar4;
        private System.Windows.Forms.ComboBox cmPuestoSelec;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.Panel ocultar3;
        private System.Windows.Forms.Button Valida;
        private System.Windows.Forms.Panel ocultar5;
        private System.Windows.Forms.TextBox tbnomPuest;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button Actualizar;
        private System.Windows.Forms.Button Añadir1;
        private System.Windows.Forms.Button borra2;
        private System.Windows.Forms.Button btTerminado;
        private System.Windows.Forms.Panel ocultar2;
        private System.Windows.Forms.PictureBox pictureBox15;
        private System.Windows.Forms.PictureBox pictureBox16;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.PictureBox pictureBox7;
        private System.Windows.Forms.PictureBox pictureBox8;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel ocultar1;
        private System.Windows.Forms.NumericUpDown numID;
        private System.Windows.Forms.PictureBox pictureBox23;
        private System.Windows.Forms.PictureBox pictureBox24;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmPuesto;
        private empresaDataSet empresaDataSet;
        private System.Windows.Forms.BindingSource puestoBindingSource;
        private empresaDataSetTableAdapters.puestoTableAdapter puestoTableAdapter;
        private System.Windows.Forms.Button btConsulta;
    }
}