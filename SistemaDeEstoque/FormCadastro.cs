using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaDeEstoque
{
    public partial class FormCadastro : Form
    {
        public FormCadastro()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label1UsuarioCadastro_Click(object sender, EventArgs e)
        {

        }

        private void label2Senha_Click(object sender, EventArgs e)
        {
            

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {
           
            textBox4.MaxLength = 11;
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            

        }

        private void textBoxSenha_TextChanged(object sender, EventArgs e)
        {
            textBoxSenha.UseSystemPasswordChar = true;
            textBoxSenha.Multiline = false;
            textBoxSenha.MaxLength = 8;
        }

        private void button1CriarConta_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();  
        }
    }
}
