
namespace ProyectoTallerBD
{
    partial class fmPrincipal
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fmPrincipal));
            this.panTitulo = new System.Windows.Forms.Panel();
            this.pbRestaurar = new System.Windows.Forms.PictureBox();
            this.pbMin = new System.Windows.Forms.PictureBox();
            this.pbMax = new System.Windows.Forms.PictureBox();
            this.pbCerrar = new System.Windows.Forms.PictureBox();
            this.panelMenu = new System.Windows.Forms.Panel();
            this.btLogg = new System.Windows.Forms.Button();
            this.subMenuConsulta = new System.Windows.Forms.Panel();
            this.csEmpleado = new System.Windows.Forms.Button();
            this.btConsulta = new System.Windows.Forms.Button();
            this.subMenuCambio = new System.Windows.Forms.Panel();
            this.cbPuesto = new System.Windows.Forms.Button();
            this.cbDepto = new System.Windows.Forms.Button();
            this.cbEmpleado = new System.Windows.Forms.Button();
            this.btCambio = new System.Windows.Forms.Button();
            this.subMenuBajas = new System.Windows.Forms.Panel();
            this.bjPuesto = new System.Windows.Forms.Button();
            this.bjDepto = new System.Windows.Forms.Button();
            this.bjEmpleado = new System.Windows.Forms.Button();
            this.btBaja = new System.Windows.Forms.Button();
            this.subMenuAltas = new System.Windows.Forms.Panel();
            this.atPuesto = new System.Windows.Forms.Button();
            this.atDepartamento = new System.Windows.Forms.Button();
            this.atEmpleado = new System.Windows.Forms.Button();
            this.btAlta = new System.Windows.Forms.Button();
            this.panelImagen = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panGeneral = new System.Windows.Forms.Panel();
            this.csPuesto = new System.Windows.Forms.Button();
            this.csDepto = new System.Windows.Forms.Button();
            this.panTitulo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbRestaurar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbMin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbMax)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbCerrar)).BeginInit();
            this.panelMenu.SuspendLayout();
            this.subMenuConsulta.SuspendLayout();
            this.subMenuCambio.SuspendLayout();
            this.subMenuBajas.SuspendLayout();
            this.subMenuAltas.SuspendLayout();
            this.panelImagen.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panTitulo
            // 
            this.panTitulo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(8)))), ((int)(((byte)(25)))));
            this.panTitulo.Controls.Add(this.pbRestaurar);
            this.panTitulo.Controls.Add(this.pbMin);
            this.panTitulo.Controls.Add(this.pbMax);
            this.panTitulo.Controls.Add(this.pbCerrar);
            this.panTitulo.Dock = System.Windows.Forms.DockStyle.Top;
            this.panTitulo.Location = new System.Drawing.Point(0, 0);
            this.panTitulo.Name = "panTitulo";
            this.panTitulo.Size = new System.Drawing.Size(1300, 35);
            this.panTitulo.TabIndex = 0;
            this.panTitulo.MouseDown += new System.Windows.Forms.MouseEventHandler(this.panTitulo_MouseDown);
            // 
            // pbRestaurar
            // 
            this.pbRestaurar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pbRestaurar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbRestaurar.Image = ((System.Drawing.Image)(resources.GetObject("pbRestaurar.Image")));
            this.pbRestaurar.Location = new System.Drawing.Point(1232, 4);
            this.pbRestaurar.Name = "pbRestaurar";
            this.pbRestaurar.Size = new System.Drawing.Size(25, 25);
            this.pbRestaurar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbRestaurar.TabIndex = 3;
            this.pbRestaurar.TabStop = false;
            this.pbRestaurar.Visible = false;
            this.pbRestaurar.Click += new System.EventHandler(this.pbRestaurar_Click);
            // 
            // pbMin
            // 
            this.pbMin.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pbMin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbMin.Image = ((System.Drawing.Image)(resources.GetObject("pbMin.Image")));
            this.pbMin.Location = new System.Drawing.Point(1201, 4);
            this.pbMin.Name = "pbMin";
            this.pbMin.Size = new System.Drawing.Size(25, 25);
            this.pbMin.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbMin.TabIndex = 2;
            this.pbMin.TabStop = false;
            this.pbMin.Click += new System.EventHandler(this.pbMin_Click);
            // 
            // pbMax
            // 
            this.pbMax.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pbMax.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbMax.Image = global::ProyectoTallerBD.Properties.Resources.Rest;
            this.pbMax.Location = new System.Drawing.Point(1232, 4);
            this.pbMax.Name = "pbMax";
            this.pbMax.Size = new System.Drawing.Size(25, 25);
            this.pbMax.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbMax.TabIndex = 1;
            this.pbMax.TabStop = false;
            this.pbMax.Click += new System.EventHandler(this.pbMax_Click);
            // 
            // pbCerrar
            // 
            this.pbCerrar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pbCerrar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbCerrar.Image = ((System.Drawing.Image)(resources.GetObject("pbCerrar.Image")));
            this.pbCerrar.Location = new System.Drawing.Point(1263, 4);
            this.pbCerrar.Name = "pbCerrar";
            this.pbCerrar.Size = new System.Drawing.Size(25, 25);
            this.pbCerrar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbCerrar.TabIndex = 0;
            this.pbCerrar.TabStop = false;
            this.pbCerrar.Click += new System.EventHandler(this.pbCerrar_Click);
            // 
            // panelMenu
            // 
            this.panelMenu.AutoScroll = true;
            this.panelMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(24)))), ((int)(((byte)(50)))));
            this.panelMenu.Controls.Add(this.btLogg);
            this.panelMenu.Controls.Add(this.subMenuConsulta);
            this.panelMenu.Controls.Add(this.btConsulta);
            this.panelMenu.Controls.Add(this.subMenuCambio);
            this.panelMenu.Controls.Add(this.btCambio);
            this.panelMenu.Controls.Add(this.subMenuBajas);
            this.panelMenu.Controls.Add(this.btBaja);
            this.panelMenu.Controls.Add(this.subMenuAltas);
            this.panelMenu.Controls.Add(this.btAlta);
            this.panelMenu.Controls.Add(this.panelImagen);
            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelMenu.Location = new System.Drawing.Point(0, 35);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(220, 615);
            this.panelMenu.TabIndex = 4;
            // 
            // btLogg
            // 
            this.btLogg.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(24)))), ((int)(((byte)(50)))));
            this.btLogg.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btLogg.Dock = System.Windows.Forms.DockStyle.Top;
            this.btLogg.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(26)))), ((int)(((byte)(78)))));
            this.btLogg.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btLogg.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btLogg.ForeColor = System.Drawing.Color.White;
            this.btLogg.Image = global::ProyectoTallerBD.Properties.Resources.Logg;
            this.btLogg.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btLogg.Location = new System.Drawing.Point(0, 622);
            this.btLogg.Name = "btLogg";
            this.btLogg.Size = new System.Drawing.Size(203, 40);
            this.btLogg.TabIndex = 7;
            this.btLogg.Text = "LogOut";
            this.btLogg.UseMnemonic = false;
            this.btLogg.UseVisualStyleBackColor = false;
            this.btLogg.Click += new System.EventHandler(this.btLogg_Click);
            // 
            // subMenuConsulta
            // 
            this.subMenuConsulta.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.subMenuConsulta.Controls.Add(this.csPuesto);
            this.subMenuConsulta.Controls.Add(this.csDepto);
            this.subMenuConsulta.Controls.Add(this.csEmpleado);
            this.subMenuConsulta.Dock = System.Windows.Forms.DockStyle.Top;
            this.subMenuConsulta.Location = new System.Drawing.Point(0, 528);
            this.subMenuConsulta.Name = "subMenuConsulta";
            this.subMenuConsulta.Size = new System.Drawing.Size(203, 94);
            this.subMenuConsulta.TabIndex = 6;
            // 
            // csEmpleado
            // 
            this.csEmpleado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.csEmpleado.Dock = System.Windows.Forms.DockStyle.Top;
            this.csEmpleado.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(10)))), ((int)(((byte)(50)))));
            this.csEmpleado.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.csEmpleado.ForeColor = System.Drawing.Color.White;
            this.csEmpleado.Location = new System.Drawing.Point(0, 0);
            this.csEmpleado.Name = "csEmpleado";
            this.csEmpleado.Padding = new System.Windows.Forms.Padding(35, 0, 0, 0);
            this.csEmpleado.Size = new System.Drawing.Size(203, 34);
            this.csEmpleado.TabIndex = 1;
            this.csEmpleado.Text = "Empleado";
            this.csEmpleado.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.csEmpleado.UseVisualStyleBackColor = false;
            this.csEmpleado.Click += new System.EventHandler(this.csEmpleado_Click);
            // 
            // btConsulta
            // 
            this.btConsulta.Dock = System.Windows.Forms.DockStyle.Top;
            this.btConsulta.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(26)))), ((int)(((byte)(78)))));
            this.btConsulta.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btConsulta.ForeColor = System.Drawing.Color.White;
            this.btConsulta.Image = global::ProyectoTallerBD.Properties.Resources.consulta3;
            this.btConsulta.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btConsulta.Location = new System.Drawing.Point(0, 488);
            this.btConsulta.Name = "btConsulta";
            this.btConsulta.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btConsulta.Size = new System.Drawing.Size(203, 40);
            this.btConsulta.TabIndex = 5;
            this.btConsulta.Text = "Consulta";
            this.btConsulta.UseVisualStyleBackColor = true;
            this.btConsulta.Click += new System.EventHandler(this.btConsulta_Click);
            // 
            // subMenuCambio
            // 
            this.subMenuCambio.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.subMenuCambio.Controls.Add(this.cbPuesto);
            this.subMenuCambio.Controls.Add(this.cbDepto);
            this.subMenuCambio.Controls.Add(this.cbEmpleado);
            this.subMenuCambio.Dock = System.Windows.Forms.DockStyle.Top;
            this.subMenuCambio.Location = new System.Drawing.Point(0, 401);
            this.subMenuCambio.Name = "subMenuCambio";
            this.subMenuCambio.Size = new System.Drawing.Size(203, 87);
            this.subMenuCambio.TabIndex = 4;
            // 
            // cbPuesto
            // 
            this.cbPuesto.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.cbPuesto.Dock = System.Windows.Forms.DockStyle.Top;
            this.cbPuesto.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(10)))), ((int)(((byte)(50)))));
            this.cbPuesto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbPuesto.ForeColor = System.Drawing.Color.White;
            this.cbPuesto.Location = new System.Drawing.Point(0, 60);
            this.cbPuesto.Name = "cbPuesto";
            this.cbPuesto.Padding = new System.Windows.Forms.Padding(35, 0, 0, 0);
            this.cbPuesto.Size = new System.Drawing.Size(203, 30);
            this.cbPuesto.TabIndex = 3;
            this.cbPuesto.Text = "Puesto";
            this.cbPuesto.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.cbPuesto.UseVisualStyleBackColor = false;
            this.cbPuesto.Click += new System.EventHandler(this.cbPuesto_Click);
            // 
            // cbDepto
            // 
            this.cbDepto.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.cbDepto.Dock = System.Windows.Forms.DockStyle.Top;
            this.cbDepto.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(10)))), ((int)(((byte)(50)))));
            this.cbDepto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbDepto.ForeColor = System.Drawing.Color.White;
            this.cbDepto.Location = new System.Drawing.Point(0, 30);
            this.cbDepto.Name = "cbDepto";
            this.cbDepto.Padding = new System.Windows.Forms.Padding(35, 0, 0, 0);
            this.cbDepto.Size = new System.Drawing.Size(203, 30);
            this.cbDepto.TabIndex = 2;
            this.cbDepto.Text = "Departamento";
            this.cbDepto.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.cbDepto.UseVisualStyleBackColor = false;
            this.cbDepto.Click += new System.EventHandler(this.cbDepto_Click);
            // 
            // cbEmpleado
            // 
            this.cbEmpleado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.cbEmpleado.Dock = System.Windows.Forms.DockStyle.Top;
            this.cbEmpleado.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(10)))), ((int)(((byte)(50)))));
            this.cbEmpleado.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbEmpleado.ForeColor = System.Drawing.Color.White;
            this.cbEmpleado.Location = new System.Drawing.Point(0, 0);
            this.cbEmpleado.Name = "cbEmpleado";
            this.cbEmpleado.Padding = new System.Windows.Forms.Padding(35, 0, 0, 0);
            this.cbEmpleado.Size = new System.Drawing.Size(203, 30);
            this.cbEmpleado.TabIndex = 1;
            this.cbEmpleado.Text = "Empleado";
            this.cbEmpleado.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.cbEmpleado.UseVisualStyleBackColor = false;
            this.cbEmpleado.Click += new System.EventHandler(this.cbEmpleado_Click);
            // 
            // btCambio
            // 
            this.btCambio.Dock = System.Windows.Forms.DockStyle.Top;
            this.btCambio.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(26)))), ((int)(((byte)(78)))));
            this.btCambio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btCambio.ForeColor = System.Drawing.Color.White;
            this.btCambio.Image = global::ProyectoTallerBD.Properties.Resources.cambio21;
            this.btCambio.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btCambio.Location = new System.Drawing.Point(0, 361);
            this.btCambio.Name = "btCambio";
            this.btCambio.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btCambio.Size = new System.Drawing.Size(203, 40);
            this.btCambio.TabIndex = 3;
            this.btCambio.Text = " Cambio";
            this.btCambio.UseVisualStyleBackColor = true;
            this.btCambio.Click += new System.EventHandler(this.btCambio_Click);
            // 
            // subMenuBajas
            // 
            this.subMenuBajas.Controls.Add(this.bjPuesto);
            this.subMenuBajas.Controls.Add(this.bjDepto);
            this.subMenuBajas.Controls.Add(this.bjEmpleado);
            this.subMenuBajas.Dock = System.Windows.Forms.DockStyle.Top;
            this.subMenuBajas.Location = new System.Drawing.Point(0, 268);
            this.subMenuBajas.Name = "subMenuBajas";
            this.subMenuBajas.Size = new System.Drawing.Size(203, 93);
            this.subMenuBajas.TabIndex = 1;
            // 
            // bjPuesto
            // 
            this.bjPuesto.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.bjPuesto.Dock = System.Windows.Forms.DockStyle.Top;
            this.bjPuesto.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(10)))), ((int)(((byte)(50)))));
            this.bjPuesto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bjPuesto.ForeColor = System.Drawing.Color.White;
            this.bjPuesto.Location = new System.Drawing.Point(0, 60);
            this.bjPuesto.Name = "bjPuesto";
            this.bjPuesto.Padding = new System.Windows.Forms.Padding(35, 0, 0, 0);
            this.bjPuesto.Size = new System.Drawing.Size(203, 33);
            this.bjPuesto.TabIndex = 4;
            this.bjPuesto.Text = "Puesto";
            this.bjPuesto.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.bjPuesto.UseVisualStyleBackColor = false;
            this.bjPuesto.Click += new System.EventHandler(this.bjPuesto_Click);
            // 
            // bjDepto
            // 
            this.bjDepto.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.bjDepto.Dock = System.Windows.Forms.DockStyle.Top;
            this.bjDepto.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(10)))), ((int)(((byte)(50)))));
            this.bjDepto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bjDepto.ForeColor = System.Drawing.Color.White;
            this.bjDepto.Location = new System.Drawing.Point(0, 30);
            this.bjDepto.Name = "bjDepto";
            this.bjDepto.Padding = new System.Windows.Forms.Padding(35, 0, 0, 0);
            this.bjDepto.Size = new System.Drawing.Size(203, 30);
            this.bjDepto.TabIndex = 3;
            this.bjDepto.Text = "Departamento";
            this.bjDepto.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.bjDepto.UseVisualStyleBackColor = false;
            this.bjDepto.Click += new System.EventHandler(this.bjDepto_Click);
            // 
            // bjEmpleado
            // 
            this.bjEmpleado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.bjEmpleado.Dock = System.Windows.Forms.DockStyle.Top;
            this.bjEmpleado.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(10)))), ((int)(((byte)(50)))));
            this.bjEmpleado.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bjEmpleado.ForeColor = System.Drawing.Color.White;
            this.bjEmpleado.Location = new System.Drawing.Point(0, 0);
            this.bjEmpleado.Name = "bjEmpleado";
            this.bjEmpleado.Padding = new System.Windows.Forms.Padding(35, 0, 0, 0);
            this.bjEmpleado.Size = new System.Drawing.Size(203, 30);
            this.bjEmpleado.TabIndex = 2;
            this.bjEmpleado.Text = "Empleado";
            this.bjEmpleado.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.bjEmpleado.UseVisualStyleBackColor = false;
            this.bjEmpleado.Click += new System.EventHandler(this.bjEmpleado_Click);
            // 
            // btBaja
            // 
            this.btBaja.Dock = System.Windows.Forms.DockStyle.Top;
            this.btBaja.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(26)))), ((int)(((byte)(78)))));
            this.btBaja.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btBaja.ForeColor = System.Drawing.Color.White;
            this.btBaja.Image = ((System.Drawing.Image)(resources.GetObject("btBaja.Image")));
            this.btBaja.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btBaja.Location = new System.Drawing.Point(0, 228);
            this.btBaja.Name = "btBaja";
            this.btBaja.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btBaja.Size = new System.Drawing.Size(203, 40);
            this.btBaja.TabIndex = 2;
            this.btBaja.Text = "Baja";
            this.btBaja.UseVisualStyleBackColor = true;
            this.btBaja.Click += new System.EventHandler(this.btBaja_Click);
            // 
            // subMenuAltas
            // 
            this.subMenuAltas.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.subMenuAltas.Controls.Add(this.atPuesto);
            this.subMenuAltas.Controls.Add(this.atDepartamento);
            this.subMenuAltas.Controls.Add(this.atEmpleado);
            this.subMenuAltas.Dock = System.Windows.Forms.DockStyle.Top;
            this.subMenuAltas.Location = new System.Drawing.Point(0, 140);
            this.subMenuAltas.Name = "subMenuAltas";
            this.subMenuAltas.Size = new System.Drawing.Size(203, 88);
            this.subMenuAltas.TabIndex = 1;
            // 
            // atPuesto
            // 
            this.atPuesto.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.atPuesto.Dock = System.Windows.Forms.DockStyle.Top;
            this.atPuesto.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(10)))), ((int)(((byte)(50)))));
            this.atPuesto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.atPuesto.ForeColor = System.Drawing.Color.White;
            this.atPuesto.Location = new System.Drawing.Point(0, 60);
            this.atPuesto.Name = "atPuesto";
            this.atPuesto.Padding = new System.Windows.Forms.Padding(35, 0, 0, 0);
            this.atPuesto.Size = new System.Drawing.Size(203, 30);
            this.atPuesto.TabIndex = 3;
            this.atPuesto.Text = "Puesto";
            this.atPuesto.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.atPuesto.UseVisualStyleBackColor = false;
            this.atPuesto.Click += new System.EventHandler(this.atPuesto_Click);
            // 
            // atDepartamento
            // 
            this.atDepartamento.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.atDepartamento.Dock = System.Windows.Forms.DockStyle.Top;
            this.atDepartamento.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(10)))), ((int)(((byte)(50)))));
            this.atDepartamento.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.atDepartamento.ForeColor = System.Drawing.Color.White;
            this.atDepartamento.Location = new System.Drawing.Point(0, 30);
            this.atDepartamento.Name = "atDepartamento";
            this.atDepartamento.Padding = new System.Windows.Forms.Padding(35, 0, 0, 0);
            this.atDepartamento.Size = new System.Drawing.Size(203, 30);
            this.atDepartamento.TabIndex = 2;
            this.atDepartamento.Text = "Departamento";
            this.atDepartamento.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.atDepartamento.UseVisualStyleBackColor = false;
            this.atDepartamento.Click += new System.EventHandler(this.atDepartamento_Click);
            // 
            // atEmpleado
            // 
            this.atEmpleado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.atEmpleado.Dock = System.Windows.Forms.DockStyle.Top;
            this.atEmpleado.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(10)))), ((int)(((byte)(50)))));
            this.atEmpleado.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.atEmpleado.ForeColor = System.Drawing.Color.White;
            this.atEmpleado.Location = new System.Drawing.Point(0, 0);
            this.atEmpleado.Name = "atEmpleado";
            this.atEmpleado.Padding = new System.Windows.Forms.Padding(35, 0, 0, 0);
            this.atEmpleado.Size = new System.Drawing.Size(203, 30);
            this.atEmpleado.TabIndex = 1;
            this.atEmpleado.Text = "Empleado";
            this.atEmpleado.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.atEmpleado.UseVisualStyleBackColor = false;
            this.atEmpleado.Click += new System.EventHandler(this.atEmpleado_Click);
            // 
            // btAlta
            // 
            this.btAlta.Dock = System.Windows.Forms.DockStyle.Top;
            this.btAlta.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(26)))), ((int)(((byte)(78)))));
            this.btAlta.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btAlta.ForeColor = System.Drawing.Color.White;
            this.btAlta.Image = ((System.Drawing.Image)(resources.GetObject("btAlta.Image")));
            this.btAlta.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btAlta.Location = new System.Drawing.Point(0, 100);
            this.btAlta.Name = "btAlta";
            this.btAlta.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btAlta.Size = new System.Drawing.Size(203, 40);
            this.btAlta.TabIndex = 1;
            this.btAlta.Text = "Alta";
            this.btAlta.UseVisualStyleBackColor = true;
            this.btAlta.Click += new System.EventHandler(this.btAlta_Click);
            // 
            // panelImagen
            // 
            this.panelImagen.Controls.Add(this.pictureBox1);
            this.panelImagen.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelImagen.Location = new System.Drawing.Point(0, 0);
            this.panelImagen.Name = "panelImagen";
            this.panelImagen.Size = new System.Drawing.Size(203, 100);
            this.panelImagen.TabIndex = 1;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Cursor = System.Windows.Forms.Cursors.Default;
            this.pictureBox1.Enabled = false;
            this.pictureBox1.Image = global::ProyectoTallerBD.Properties.Resources.Logo2;
            this.pictureBox1.Location = new System.Drawing.Point(47, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(122, 114);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // panGeneral
            // 
            this.panGeneral.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(16)))), ((int)(((byte)(25)))));
            this.panGeneral.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panGeneral.Location = new System.Drawing.Point(220, 35);
            this.panGeneral.Name = "panGeneral";
            this.panGeneral.Size = new System.Drawing.Size(1080, 615);
            this.panGeneral.TabIndex = 5;
            // 
            // csPuesto
            // 
            this.csPuesto.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.csPuesto.Dock = System.Windows.Forms.DockStyle.Top;
            this.csPuesto.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(10)))), ((int)(((byte)(50)))));
            this.csPuesto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.csPuesto.ForeColor = System.Drawing.Color.White;
            this.csPuesto.Location = new System.Drawing.Point(0, 64);
            this.csPuesto.Name = "csPuesto";
            this.csPuesto.Padding = new System.Windows.Forms.Padding(35, 0, 0, 0);
            this.csPuesto.Size = new System.Drawing.Size(203, 30);
            this.csPuesto.TabIndex = 5;
            this.csPuesto.Text = "Puesto";
            this.csPuesto.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.csPuesto.UseVisualStyleBackColor = false;
            this.csPuesto.Click += new System.EventHandler(this.csPuesto_Click);
            // 
            // csDepto
            // 
            this.csDepto.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.csDepto.Dock = System.Windows.Forms.DockStyle.Top;
            this.csDepto.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(10)))), ((int)(((byte)(50)))));
            this.csDepto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.csDepto.ForeColor = System.Drawing.Color.White;
            this.csDepto.Location = new System.Drawing.Point(0, 34);
            this.csDepto.Name = "csDepto";
            this.csDepto.Padding = new System.Windows.Forms.Padding(35, 0, 0, 0);
            this.csDepto.Size = new System.Drawing.Size(203, 30);
            this.csDepto.TabIndex = 4;
            this.csDepto.Text = "Departamento";
            this.csDepto.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.csDepto.UseVisualStyleBackColor = false;
            this.csDepto.Click += new System.EventHandler(this.csDepto_Click);
            // 
            // fmPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1300, 650);
            this.Controls.Add(this.panGeneral);
            this.Controls.Add(this.panelMenu);
            this.Controls.Add(this.panTitulo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "fmPrincipal";
            this.Text = "fmPrincipal";
            this.panTitulo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbRestaurar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbMin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbMax)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbCerrar)).EndInit();
            this.panelMenu.ResumeLayout(false);
            this.subMenuConsulta.ResumeLayout(false);
            this.subMenuCambio.ResumeLayout(false);
            this.subMenuBajas.ResumeLayout(false);
            this.subMenuAltas.ResumeLayout(false);
            this.panelImagen.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.PictureBox pbCerrar;
        private System.Windows.Forms.PictureBox pbMax;
        private System.Windows.Forms.PictureBox pbMin;
        private System.Windows.Forms.PictureBox pbRestaurar;
        private System.Windows.Forms.Panel panTitulo;
        private System.Windows.Forms.Panel panelMenu;
        private System.Windows.Forms.Button btLogg;
        private System.Windows.Forms.Panel subMenuConsulta;
        private System.Windows.Forms.Button csEmpleado;
        private System.Windows.Forms.Button btConsulta;
        private System.Windows.Forms.Panel subMenuCambio;
        private System.Windows.Forms.Button cbPuesto;
        private System.Windows.Forms.Button cbDepto;
        private System.Windows.Forms.Button cbEmpleado;
        private System.Windows.Forms.Button btCambio;
        private System.Windows.Forms.Panel subMenuBajas;
        private System.Windows.Forms.Button bjPuesto;
        private System.Windows.Forms.Button bjDepto;
        private System.Windows.Forms.Button bjEmpleado;
        private System.Windows.Forms.Button btBaja;
        private System.Windows.Forms.Panel subMenuAltas;
        private System.Windows.Forms.Button atPuesto;
        private System.Windows.Forms.Button atDepartamento;
        private System.Windows.Forms.Button atEmpleado;
        private System.Windows.Forms.Button btAlta;
        private System.Windows.Forms.Panel panelImagen;
        private System.Windows.Forms.PictureBox pictureBox1;
        //private DepartamentoDataSet departamentoDataSet;
        private System.Windows.Forms.Panel panGeneral;
        private System.Windows.Forms.Button csPuesto;
        private System.Windows.Forms.Button csDepto;
    }
}