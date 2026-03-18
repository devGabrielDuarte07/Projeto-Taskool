namespace Taskool
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtBoxUsuario = new System.Windows.Forms.TextBox();
            this.linkTeclado = new System.Windows.Forms.LinkLabel();
            this.label3 = new System.Windows.Forms.Label();
            this.ftUsuario = new System.Windows.Forms.PictureBox();
            this.btnEntrar = new System.Windows.Forms.Button();
            this.linkLabel2 = new System.Windows.Forms.LinkLabel();
            this.lblCapsLock = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.ftUsuario)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(182, 83);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(248, 26);
            this.label1.TabIndex = 0;
            this.label1.Text = "Bem-vindo ao Taskool";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(269, 141);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(57, 17);
            this.label2.TabIndex = 2;
            this.label2.Text = "Usuário";
            // 
            // txtBoxUsuario
            // 
            this.txtBoxUsuario.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBoxUsuario.Location = new System.Drawing.Point(213, 177);
            this.txtBoxUsuario.Name = "txtBoxUsuario";
            this.txtBoxUsuario.Size = new System.Drawing.Size(171, 32);
            this.txtBoxUsuario.TabIndex = 0;
            this.txtBoxUsuario.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtBoxUsuario_KeyDown);
            this.txtBoxUsuario.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtBoxUsuario_KeyUp);
            // 
            // linkTeclado
            // 
            this.linkTeclado.AutoSize = true;
            this.linkTeclado.Location = new System.Drawing.Point(402, 189);
            this.linkTeclado.Name = "linkTeclado";
            this.linkTeclado.Size = new System.Drawing.Size(78, 13);
            this.linkTeclado.TabIndex = 3;
            this.linkTeclado.TabStop = true;
            this.linkTeclado.Text = "Teclado Virtual";
            this.linkTeclado.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkTeclado_LinkClicked);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(269, 271);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(57, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "Credencial";
            // 
            // ftUsuario
            // 
            this.ftUsuario.Image = ((System.Drawing.Image)(resources.GetObject("ftUsuario.Image")));
            this.ftUsuario.InitialImage = ((System.Drawing.Image)(resources.GetObject("ftUsuario.InitialImage")));
            this.ftUsuario.Location = new System.Drawing.Point(246, 287);
            this.ftUsuario.Name = "ftUsuario";
            this.ftUsuario.Size = new System.Drawing.Size(112, 102);
            this.ftUsuario.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.ftUsuario.TabIndex = 6;
            this.ftUsuario.TabStop = false;
            // 
            // btnEntrar
            // 
            this.btnEntrar.Location = new System.Drawing.Point(237, 409);
            this.btnEntrar.Name = "btnEntrar";
            this.btnEntrar.Size = new System.Drawing.Size(137, 32);
            this.btnEntrar.TabIndex = 1;
            this.btnEntrar.Text = "Entrar";
            this.btnEntrar.UseVisualStyleBackColor = true;
            this.btnEntrar.Click += new System.EventHandler(this.btnEntrar_Click);
            this.btnEntrar.Enter += new System.EventHandler(this.btnEntrar_Enter);
            // 
            // linkLabel2
            // 
            this.linkLabel2.AutoSize = true;
            this.linkLabel2.Location = new System.Drawing.Point(269, 483);
            this.linkLabel2.Name = "linkLabel2";
            this.linkLabel2.Size = new System.Drawing.Size(66, 13);
            this.linkLabel2.TabIndex = 4;
            this.linkLabel2.TabStop = true;
            this.linkLabel2.Text = "Cadastrar-se";
            this.linkLabel2.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel2_LinkClicked);
            // 
            // lblCapsLock
            // 
            this.lblCapsLock.AutoSize = true;
            this.lblCapsLock.ForeColor = System.Drawing.Color.Red;
            this.lblCapsLock.Location = new System.Drawing.Point(210, 212);
            this.lblCapsLock.Name = "lblCapsLock";
            this.lblCapsLock.Size = new System.Drawing.Size(116, 13);
            this.lblCapsLock.TabIndex = 7;
            this.lblCapsLock.Text = "CAPS LOCK ATIVADO";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(601, 524);
            this.Controls.Add(this.lblCapsLock);
            this.Controls.Add(this.linkLabel2);
            this.Controls.Add(this.btnEntrar);
            this.Controls.Add(this.ftUsuario);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.linkTeclado);
            this.Controls.Add(this.txtBoxUsuario);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ftUsuario)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtBoxUsuario;
        private System.Windows.Forms.LinkLabel linkTeclado;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.PictureBox ftUsuario;
        private System.Windows.Forms.Button btnEntrar;
        private System.Windows.Forms.LinkLabel linkLabel2;
        private System.Windows.Forms.Label lblCapsLock;
    }
}

