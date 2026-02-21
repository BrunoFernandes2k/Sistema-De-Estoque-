using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaDeEstoque
{
    public partial class Form1 : Form
    {


        bool senhaVisivel = false;
        public Form1()
        {
            InitializeComponent();
            
            
        }

        private void label1_Click(object sender, EventArgs e)
        {
            textBoxUsuario.BorderStyle = BorderStyle.None;
            textBoxUsuario.BackColor = this.BackColor;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1CriarConta_Click(object sender, EventArgs e)
        {

        }

        private void textBox2Senha_TextChanged(object sender, EventArgs e)
        {
            textBox2Senha.UseSystemPasswordChar = true;
           
            textBox2Senha.Multiline = false;
            textBox2Senha.MaxLength = 8;
     
        }

        private void button1CriarConta_Click(object sender, EventArgs e)
        {
            using (var cadastro = new FormCadastro())
            {
                if (cadastro.ShowDialog() == DialogResult.OK)
                {
                    MessageBox.Show(this,
                    "Conta criada com sucesso!",
                    "Sucesso",
                     MessageBoxButtons.OK,
                     MessageBoxIcon.Information);
                }

            }
        }

        private void button2Entrar_Click(object sender, EventArgs e)
        {
            FormTelaPrincipal telaPrincipal = new FormTelaPrincipal();

            telaPrincipal.FormClosed += (s, args) => this.Close();
            telaPrincipal.Show();

            this.Hide();
        }

        private void labelTextoDestaque_Click(object sender, EventArgs e)
        {
            labelTextoDestaque.BackColor = Color.Transparent;
            labelTextoDestaque.BorderStyle = BorderStyle.None;
            labelTextoDestaque.AutoSize = true;

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            senhaVisivel = !senhaVisivel;
            textBox2Senha.UseSystemPasswordChar = !senhaVisivel;
        }
    }
}
