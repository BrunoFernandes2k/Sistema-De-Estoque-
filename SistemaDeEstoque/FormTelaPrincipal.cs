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
    public partial class FormTelaPrincipal : Form
    {
        public FormTelaPrincipal()
        {
            InitializeComponent();
        }


        private void MenuClienteToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void produtoToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void MeditarClienteToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void excluirClienteToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void menuProdutoNovo_Click(object sender, EventArgs e)
        {
            
        }

        private void menuListarProduto_Click(object sender, EventArgs e)
        {

        }

        private void saídaDeEstoqueToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void menuProdutoExcluir_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lblUltimasMov_Click(object sender, EventArgs e)
        {

        }
        private void lblProdutosTitulo_Click(object sender, EventArgs e)
        {

        }

        private void FormTelaPrincipal_Load_1(object sender, EventArgs e)
        {
            //Teste de dados tabela
            dgvMovimentacoes.Rows.Add("17/02/2026", "Entrada", "Mouse", "10", "Admin");
            dgvMovimentacoes.Rows.Add("17/02/2026", "Saída", "Teclado", "2", "Admin");

            //teste de Cards
            lblProdutosValor.Text = "128";
            lblClientesValor.Text = "54";
            lblEntradasValor.Text = "12";
            lblSaidasValor.Text = "7";





            pnlCardsProdutos.Cursor = Cursors.Hand;
            pnlCardsProdutos.Click += AbrirProdutos;

            lblProdutosTitulo.Cursor = Cursors.Hand;
            lblProdutosTitulo.Click += AbrirProdutos;

            lblProdutosValor.Cursor = Cursors.Hand;
            lblProdutosValor.Click += AbrirProdutos;
        }

        private void AbrirProdutos(object sender, EventArgs e)
        {
            pnlDashboard.Visible = false;
            pnlConteudo.Visible = true;
            AbrirTela(new FormProdutos());
        }
        private void AbrirTela(Form tela)
        {
            pnlConteudo.Controls.Clear();

            tela.TopLevel = false;
            tela.FormBorderStyle = FormBorderStyle.None;
            tela.Dock = DockStyle.Fill;

            pnlConteudo.Controls.Add(tela);
            tela.Show();
        }
        
    }
}
