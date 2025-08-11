
namespace HabilitadorSistema
{
    partial class frmPrincipal
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPrincipal));
            this.btnHabilitarTerminal = new System.Windows.Forms.Button();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.rbtAzure = new System.Windows.Forms.RadioButton();
            this.rbtLocalTest = new System.Windows.Forms.RadioButton();
            this.rbtSucursales = new System.Windows.Forms.RadioButton();
            this.rbtNicoLan = new System.Windows.Forms.RadioButton();
            this.rbtAzureProd = new System.Windows.Forms.RadioButton();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.lstLog = new System.Windows.Forms.ListBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.lblContrasenia = new System.Windows.Forms.Label();
            this.txtContrasenia = new System.Windows.Forms.TextBox();
            this.chkAdmin = new System.Windows.Forms.CheckBox();
            this.gbxContrasenia = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.statusStrip1.SuspendLayout();
            this.gbxContrasenia.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnHabilitarTerminal
            // 
            this.btnHabilitarTerminal.BackColor = System.Drawing.Color.DimGray;
            this.btnHabilitarTerminal.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHabilitarTerminal.FlatAppearance.BorderColor = System.Drawing.Color.MediumBlue;
            this.btnHabilitarTerminal.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnHabilitarTerminal.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHabilitarTerminal.ForeColor = System.Drawing.Color.White;
            this.btnHabilitarTerminal.Location = new System.Drawing.Point(180, 44);
            this.btnHabilitarTerminal.Name = "btnHabilitarTerminal";
            this.btnHabilitarTerminal.Size = new System.Drawing.Size(115, 55);
            this.btnHabilitarTerminal.TabIndex = 0;
            this.btnHabilitarTerminal.Text = "Habilitar Terminal";
            this.toolTip1.SetToolTip(this.btnHabilitarTerminal, "Habilitar sistema y guardar  datos de la PC");
            this.btnHabilitarTerminal.UseVisualStyleBackColor = false;
            this.btnHabilitarTerminal.Click += new System.EventHandler(this.btnHabilitarTerminal_Click);
            // 
            // rbtAzure
            // 
            this.rbtAzure.AutoSize = true;
            this.rbtAzure.ForeColor = System.Drawing.Color.White;
            this.rbtAzure.Location = new System.Drawing.Point(160, 11);
            this.rbtAzure.Name = "rbtAzure";
            this.rbtAzure.Size = new System.Drawing.Size(52, 17);
            this.rbtAzure.TabIndex = 3;
            this.rbtAzure.Text = "Azure";
            this.toolTip1.SetToolTip(this.rbtAzure, "Debe estar seleccionado para instalar una terminal");
            this.rbtAzure.UseVisualStyleBackColor = true;
            this.rbtAzure.Visible = false;
            // 
            // rbtLocalTest
            // 
            this.rbtLocalTest.AutoSize = true;
            this.rbtLocalTest.ForeColor = System.Drawing.Color.White;
            this.rbtLocalTest.Location = new System.Drawing.Point(301, 11);
            this.rbtLocalTest.Name = "rbtLocalTest";
            this.rbtLocalTest.Size = new System.Drawing.Size(75, 17);
            this.rbtLocalTest.TabIndex = 4;
            this.rbtLocalTest.Text = "Local Test";
            this.toolTip1.SetToolTip(this.rbtLocalTest, "Solo para usar en el puesto del Front End");
            this.rbtLocalTest.UseVisualStyleBackColor = true;
            this.rbtLocalTest.Visible = false;
            // 
            // rbtSucursales
            // 
            this.rbtSucursales.AutoSize = true;
            this.rbtSucursales.ForeColor = System.Drawing.Color.White;
            this.rbtSucursales.Location = new System.Drawing.Point(218, 11);
            this.rbtSucursales.Name = "rbtSucursales";
            this.rbtSucursales.Size = new System.Drawing.Size(77, 17);
            this.rbtSucursales.TabIndex = 6;
            this.rbtSucursales.Text = "Sucursales";
            this.toolTip1.SetToolTip(this.rbtSucursales, "Solo para usar en sucursales");
            this.rbtSucursales.UseVisualStyleBackColor = true;
            this.rbtSucursales.Visible = false;
            // 
            // rbtNicoLan
            // 
            this.rbtNicoLan.AutoSize = true;
            this.rbtNicoLan.ForeColor = System.Drawing.Color.White;
            this.rbtNicoLan.Location = new System.Drawing.Point(382, 11);
            this.rbtNicoLan.Name = "rbtNicoLan";
            this.rbtNicoLan.Size = new System.Drawing.Size(80, 17);
            this.rbtNicoLan.TabIndex = 7;
            this.rbtNicoLan.Text = "Local NLan";
            this.toolTip1.SetToolTip(this.rbtNicoLan, "Solo para usar en el puesto del Front End");
            this.rbtNicoLan.UseVisualStyleBackColor = true;
            this.rbtNicoLan.Visible = false;
            // 
            // rbtAzureProd
            // 
            this.rbtAzureProd.AutoSize = true;
            this.rbtAzureProd.Checked = true;
            this.rbtAzureProd.ForeColor = System.Drawing.Color.White;
            this.rbtAzureProd.Location = new System.Drawing.Point(73, 11);
            this.rbtAzureProd.Name = "rbtAzureProd";
            this.rbtAzureProd.Size = new System.Drawing.Size(77, 17);
            this.rbtAzureProd.TabIndex = 8;
            this.rbtAzureProd.TabStop = true;
            this.rbtAzureProd.Text = "Azure Prod";
            this.toolTip1.SetToolTip(this.rbtAzureProd, "Solo para usar en el puesto del Front End");
            this.rbtAzureProd.UseVisualStyleBackColor = true;
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1});
            this.statusStrip1.Location = new System.Drawing.Point(0, 305);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(474, 22);
            this.statusStrip1.TabIndex = 1;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.BackColor = System.Drawing.SystemColors.Control;
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(106, 17);
            this.toolStripStatusLabel1.Text = "Sistema  ver 1.0.0.3";
            // 
            // lstLog
            // 
            this.lstLog.FormattingEnabled = true;
            this.lstLog.Location = new System.Drawing.Point(12, 108);
            this.lstLog.Name = "lstLog";
            this.lstLog.Size = new System.Drawing.Size(450, 147);
            this.lstLog.TabIndex = 2;
            this.lstLog.SelectedIndexChanged += new System.EventHandler(this.lstLog_SelectedIndexChanged);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(12, 273);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(450, 20);
            this.textBox1.TabIndex = 5;
            // 
            // lblContrasenia
            // 
            this.lblContrasenia.AutoSize = true;
            this.lblContrasenia.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblContrasenia.Location = new System.Drawing.Point(41, 56);
            this.lblContrasenia.Name = "lblContrasenia";
            this.lblContrasenia.Size = new System.Drawing.Size(89, 18);
            this.lblContrasenia.TabIndex = 14;
            this.lblContrasenia.Text = "Contraseña:";
            // 
            // txtContrasenia
            // 
            this.txtContrasenia.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtContrasenia.Location = new System.Drawing.Point(132, 53);
            this.txtContrasenia.Name = "txtContrasenia";
            this.txtContrasenia.PasswordChar = '*';
            this.txtContrasenia.Size = new System.Drawing.Size(155, 24);
            this.txtContrasenia.TabIndex = 13;
            this.txtContrasenia.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtContrasenia_KeyPress);
            // 
            // chkAdmin
            // 
            this.chkAdmin.AutoSize = true;
            this.chkAdmin.ForeColor = System.Drawing.Color.White;
            this.chkAdmin.Location = new System.Drawing.Point(12, 12);
            this.chkAdmin.Name = "chkAdmin";
            this.chkAdmin.Size = new System.Drawing.Size(55, 17);
            this.chkAdmin.TabIndex = 12;
            this.chkAdmin.Text = "Admin";
            this.chkAdmin.UseVisualStyleBackColor = true;
            this.chkAdmin.CheckedChanged += new System.EventHandler(this.chkAdmin_CheckedChanged);
            // 
            // gbxContrasenia
            // 
            this.gbxContrasenia.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.gbxContrasenia.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.gbxContrasenia.Controls.Add(this.label1);
            this.gbxContrasenia.Controls.Add(this.lblContrasenia);
            this.gbxContrasenia.Controls.Add(this.txtContrasenia);
            this.gbxContrasenia.Location = new System.Drawing.Point(73, 123);
            this.gbxContrasenia.Name = "gbxContrasenia";
            this.gbxContrasenia.Size = new System.Drawing.Size(328, 104);
            this.gbxContrasenia.TabIndex = 13;
            this.gbxContrasenia.Visible = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(208, 18);
            this.label1.TabIndex = 15;
            this.label1.Text = "Administrador de sistemas";
            // 
            // frmPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Highlight;
            this.ClientSize = new System.Drawing.Size(474, 327);
            this.Controls.Add(this.gbxContrasenia);
            this.Controls.Add(this.chkAdmin);
            this.Controls.Add(this.rbtAzureProd);
            this.Controls.Add(this.rbtNicoLan);
            this.Controls.Add(this.rbtSucursales);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.rbtLocalTest);
            this.Controls.Add(this.rbtAzure);
            this.Controls.Add(this.lstLog);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.btnHabilitarTerminal);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(342, 217);
            this.Name = "frmPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Registro terminal";
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.gbxContrasenia.ResumeLayout(false);
            this.gbxContrasenia.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnHabilitarTerminal;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.ListBox lstLog;
        private System.Windows.Forms.RadioButton rbtAzure;
        private System.Windows.Forms.RadioButton rbtLocalTest;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.RadioButton rbtSucursales;
        private System.Windows.Forms.RadioButton rbtNicoLan;
        private System.Windows.Forms.RadioButton rbtAzureProd;
        private System.Windows.Forms.Label lblContrasenia;
        private System.Windows.Forms.TextBox txtContrasenia;
        private System.Windows.Forms.CheckBox chkAdmin;
        private System.Windows.Forms.Panel gbxContrasenia;
        private System.Windows.Forms.Label label1;
    }
}

