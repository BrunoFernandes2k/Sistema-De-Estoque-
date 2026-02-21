namespace SistemaDeEstoque
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.textBoxUsuario = new System.Windows.Forms.TextBox();
            this.Label1Usuario = new System.Windows.Forms.Label();
            this.label2Senha = new System.Windows.Forms.Label();
            this.textBox2Senha = new System.Windows.Forms.TextBox();
            this.button1CriarConta = new System.Windows.Forms.Button();
            this.button2Entrar = new System.Windows.Forms.Button();
            this.labelTextoDestaque = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // textBoxUsuario
            // 
            this.textBoxUsuario.Location = new System.Drawing.Point(299, 180);
            this.textBoxUsuario.Multiline = true;
            this.textBoxUsuario.Name = "textBoxUsuario";
            this.textBoxUsuario.Size = new System.Drawing.Size(156, 21);
            this.textBoxUsuario.TabIndex = 2;
            this.textBoxUsuario.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // Label1Usuario
            // 
            this.Label1Usuario.BackColor = System.Drawing.Color.Transparent;
            this.Label1Usuario.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label1Usuario.ForeColor = System.Drawing.Color.Black;
            this.Label1Usuario.ImageAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.Label1Usuario.Location = new System.Drawing.Point(296, 163);
            this.Label1Usuario.Name = "Label1Usuario";
            this.Label1Usuario.Size = new System.Drawing.Size(68, 14);
            this.Label1Usuario.TabIndex = 3;
            this.Label1Usuario.Text = "USUARIO";
            this.Label1Usuario.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.Label1Usuario.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2Senha
            // 
            this.label2Senha.BackColor = System.Drawing.Color.Transparent;
            this.label2Senha.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2Senha.ForeColor = System.Drawing.Color.Black;
            this.label2Senha.Location = new System.Drawing.Point(298, 226);
            this.label2Senha.Name = "label2Senha";
            this.label2Senha.Size = new System.Drawing.Size(47, 16);
            this.label2Senha.TabIndex = 4;
            this.label2Senha.Text = "Senha";
            this.label2Senha.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label2Senha.Click += new System.EventHandler(this.label2_Click);
            // 
            // textBox2Senha
            // 
            this.textBox2Senha.Location = new System.Drawing.Point(299, 245);
            this.textBox2Senha.Multiline = true;
            this.textBox2Senha.Name = "textBox2Senha";
            this.textBox2Senha.Size = new System.Drawing.Size(156, 21);
            this.textBox2Senha.TabIndex = 6;
            this.textBox2Senha.TextChanged += new System.EventHandler(this.textBox2Senha_TextChanged);
            // 
            // button1CriarConta
            // 
            this.button1CriarConta.BackColor = System.Drawing.Color.Transparent;
            this.button1CriarConta.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.button1CriarConta.Cursor = System.Windows.Forms.Cursors.AppStarting;
            this.button1CriarConta.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1CriarConta.Location = new System.Drawing.Point(370, 301);
            this.button1CriarConta.Name = "button1CriarConta";
            this.button1CriarConta.Size = new System.Drawing.Size(85, 28);
            this.button1CriarConta.TabIndex = 7;
            this.button1CriarConta.Text = "Criar Conta";
            this.button1CriarConta.UseVisualStyleBackColor = false;
            this.button1CriarConta.Click += new System.EventHandler(this.button1CriarConta_Click);
            // 
            // button2Entrar
            // 
            this.button2Entrar.BackColor = System.Drawing.Color.Transparent;
            this.button2Entrar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2Entrar.Location = new System.Drawing.Point(273, 301);
            this.button2Entrar.Name = "button2Entrar";
            this.button2Entrar.Size = new System.Drawing.Size(85, 28);
            this.button2Entrar.TabIndex = 8;
            this.button2Entrar.Text = "Entrar";
            this.button2Entrar.UseVisualStyleBackColor = false;
            this.button2Entrar.Click += new System.EventHandler(this.button2Entrar_Click);
            // 
            // labelTextoDestaque
            // 
            this.labelTextoDestaque.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.labelTextoDestaque.BackColor = System.Drawing.Color.Transparent;
            this.labelTextoDestaque.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.labelTextoDestaque.Font = new System.Drawing.Font("Microsoft Tai Le", 36F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTextoDestaque.Location = new System.Drawing.Point(76, 20);
            this.labelTextoDestaque.Name = "labelTextoDestaque";
            this.labelTextoDestaque.Size = new System.Drawing.Size(680, 130);
            this.labelTextoDestaque.TabIndex = 9;
            this.labelTextoDestaque.Text = "Sistema De Estoque";
            this.labelTextoDestaque.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelTextoDestaque.Click += new System.EventHandler(this.labelTextoDestaque_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(273, 245);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(20, 21);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 10;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(839, 437);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.labelTextoDestaque);
            this.Controls.Add(this.button2Entrar);
            this.Controls.Add(this.button1CriarConta);
            this.Controls.Add(this.textBox2Senha);
            this.Controls.Add(this.label2Senha);
            this.Controls.Add(this.Label1Usuario);
            this.Controls.Add(this.textBoxUsuario);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        public System.Windows.Forms.TextBox textBoxUsuario;
        public System.Windows.Forms.Label Label1Usuario;
        public System.Windows.Forms.Label label2Senha;
        public System.Windows.Forms.TextBox textBox2Senha;
        public System.Windows.Forms.Button button1CriarConta;
        public System.Windows.Forms.Button button2Entrar;
        public System.Windows.Forms.Label labelTextoDestaque;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}

