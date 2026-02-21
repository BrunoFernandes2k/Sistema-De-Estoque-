namespace SistemaDeEstoque
{
    partial class FormCadastro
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
            this.label1UsuarioCadastro = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label2Senha = new System.Windows.Forms.Label();
            this.label3Email = new System.Windows.Forms.Label();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.label4CPF = new System.Windows.Forms.Label();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.button1CriarConta = new System.Windows.Forms.Button();
            this.textBoxSenha = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label1UsuarioCadastro
            // 
            this.label1UsuarioCadastro.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label1UsuarioCadastro.AutoSize = true;
            this.label1UsuarioCadastro.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1UsuarioCadastro.Location = new System.Drawing.Point(12, 47);
            this.label1UsuarioCadastro.Name = "label1UsuarioCadastro";
            this.label1UsuarioCadastro.Size = new System.Drawing.Size(57, 15);
            this.label1UsuarioCadastro.TabIndex = 0;
            this.label1UsuarioCadastro.Text = "Usuário";
            this.label1UsuarioCadastro.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label1UsuarioCadastro.Click += new System.EventHandler(this.label1UsuarioCadastro_Click);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(15, 66);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(128, 20);
            this.textBox1.TabIndex = 1;
            // 
            // label2Senha
            // 
            this.label2Senha.AutoSize = true;
            this.label2Senha.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2Senha.Location = new System.Drawing.Point(15, 93);
            this.label2Senha.Name = "label2Senha";
            this.label2Senha.Size = new System.Drawing.Size(51, 16);
            this.label2Senha.TabIndex = 2;
            this.label2Senha.Text = "Senha";
            this.label2Senha.Click += new System.EventHandler(this.label2Senha_Click);
            // 
            // label3Email
            // 
            this.label3Email.AutoSize = true;
            this.label3Email.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3Email.Location = new System.Drawing.Point(18, 140);
            this.label3Email.Name = "label3Email";
            this.label3Email.Size = new System.Drawing.Size(46, 16);
            this.label3Email.TabIndex = 5;
            this.label3Email.Text = "Email";
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(18, 160);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(125, 20);
            this.textBox3.TabIndex = 6;
            // 
            // label4CPF
            // 
            this.label4CPF.AutoSize = true;
            this.label4CPF.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4CPF.Location = new System.Drawing.Point(18, 195);
            this.label4CPF.Name = "label4CPF";
            this.label4CPF.Size = new System.Drawing.Size(36, 16);
            this.label4CPF.TabIndex = 7;
            this.label4CPF.Text = "CPF";
            // 
            // textBox4
            // 
            this.textBox4.Location = new System.Drawing.Point(18, 214);
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new System.Drawing.Size(128, 20);
            this.textBox4.TabIndex = 8;
            this.textBox4.TextChanged += new System.EventHandler(this.textBox4_TextChanged);
            // 
            // button1CriarConta
            // 
            this.button1CriarConta.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1CriarConta.Location = new System.Drawing.Point(21, 266);
            this.button1CriarConta.Name = "button1CriarConta";
            this.button1CriarConta.Size = new System.Drawing.Size(105, 23);
            this.button1CriarConta.TabIndex = 9;
            this.button1CriarConta.Text = "Criar Conta";
            this.button1CriarConta.UseVisualStyleBackColor = true;
            this.button1CriarConta.Click += new System.EventHandler(this.button1CriarConta_Click);
            // 
            // textBoxSenha
            // 
            this.textBoxSenha.Location = new System.Drawing.Point(15, 113);
            this.textBoxSenha.Name = "textBoxSenha";
            this.textBoxSenha.Size = new System.Drawing.Size(128, 20);
            this.textBoxSenha.TabIndex = 10;
            this.textBoxSenha.TextChanged += new System.EventHandler(this.textBoxSenha_TextChanged);
            // 
            // FormCadastro
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.textBoxSenha);
            this.Controls.Add(this.button1CriarConta);
            this.Controls.Add(this.textBox4);
            this.Controls.Add(this.label4CPF);
            this.Controls.Add(this.textBox3);
            this.Controls.Add(this.label3Email);
            this.Controls.Add(this.label2Senha);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label1UsuarioCadastro);
            this.Name = "FormCadastro";
            this.Text = "FormCadastro";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.Label label1UsuarioCadastro;
        private System.Windows.Forms.TextBox textBox1;
        public System.Windows.Forms.Label label2Senha;
        public System.Windows.Forms.Label label3Email;
        private System.Windows.Forms.TextBox textBox3;
        public System.Windows.Forms.Label label4CPF;
        private System.Windows.Forms.TextBox textBox4;
        public System.Windows.Forms.Button button1CriarConta;
        public System.Windows.Forms.TextBox textBoxSenha;
    }
}