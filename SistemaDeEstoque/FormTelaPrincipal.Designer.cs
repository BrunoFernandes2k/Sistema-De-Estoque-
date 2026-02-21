namespace SistemaDeEstoque
{
    partial class FormTelaPrincipal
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormTelaPrincipal));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.menuStrip2 = new System.Windows.Forms.MenuStrip();
            this.MenuClienteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.MnovoClienteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuListarClienteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.MeditarClienteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.excluirClienteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.buscarClienteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.produtoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuProdutoNovo = new System.Windows.Forms.ToolStripMenuItem();
            this.menuListarProduto = new System.Windows.Forms.ToolStripMenuItem();
            this.menuProdutoEntrada = new System.Windows.Forms.ToolStripMenuItem();
            this.menuProdutoSaida = new System.Windows.Forms.ToolStripMenuItem();
            this.menuProdutoExcluir = new System.Windows.Forms.ToolStripMenuItem();
            this.tlpCards = new System.Windows.Forms.TableLayoutPanel();
            this.pnlCardsProdutos = new System.Windows.Forms.Panel();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.lblProdutosValor = new System.Windows.Forms.Label();
            this.lblProdutosTitulo = new System.Windows.Forms.Label();
            this.pnlCardsClientes = new System.Windows.Forms.Panel();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.lblClientesTitulo = new System.Windows.Forms.Label();
            this.lblClientesValor = new System.Windows.Forms.Label();
            this.pnlCardEntradas = new System.Windows.Forms.Panel();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.lblEntradasValor = new System.Windows.Forms.Label();
            this.lblEntradasTitulo = new System.Windows.Forms.Label();
            this.pnlCardSaidas = new System.Windows.Forms.Panel();
            this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            this.lblSaidasValor = new System.Windows.Forms.Label();
            this.lblSaidasTitulo = new System.Windows.Forms.Label();
            this.dgvMovimentacoes = new System.Windows.Forms.DataGridView();
            this.colData = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTipo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colProduto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQuantidade = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUsuario = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblUltimasMov = new System.Windows.Forms.Label();
            this.pnlDashboard = new System.Windows.Forms.Panel();
            this.pnlConteudo = new System.Windows.Forms.Panel();
            this.menuStrip2.SuspendLayout();
            this.tlpCards.SuspendLayout();
            this.pnlCardsProdutos.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.pnlCardsClientes.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.pnlCardEntradas.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.pnlCardSaidas.SuspendLayout();
            this.tableLayoutPanel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMovimentacoes)).BeginInit();
            this.pnlDashboard.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip2
            // 
            this.menuStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MenuClienteToolStripMenuItem,
            this.produtoToolStripMenuItem});
            this.menuStrip2.Location = new System.Drawing.Point(0, 0);
            this.menuStrip2.Name = "menuStrip2";
            this.menuStrip2.Size = new System.Drawing.Size(1287, 24);
            this.menuStrip2.TabIndex = 0;
            this.menuStrip2.Text = "menuStrip2";
            // 
            // MenuClienteToolStripMenuItem
            // 
            this.MenuClienteToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MnovoClienteToolStripMenuItem,
            this.MenuListarClienteToolStripMenuItem,
            this.MeditarClienteToolStripMenuItem,
            this.excluirClienteToolStripMenuItem,
            this.buscarClienteToolStripMenuItem});
            this.MenuClienteToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("MenuClienteToolStripMenuItem.Image")));
            this.MenuClienteToolStripMenuItem.Name = "MenuClienteToolStripMenuItem";
            this.MenuClienteToolStripMenuItem.Size = new System.Drawing.Size(72, 20);
            this.MenuClienteToolStripMenuItem.Text = "Cliente";
            this.MenuClienteToolStripMenuItem.Click += new System.EventHandler(this.MenuClienteToolStripMenuItem_Click);
            // 
            // MnovoClienteToolStripMenuItem
            // 
            this.MnovoClienteToolStripMenuItem.Name = "MnovoClienteToolStripMenuItem";
            this.MnovoClienteToolStripMenuItem.Size = new System.Drawing.Size(149, 22);
            this.MnovoClienteToolStripMenuItem.Text = "Novo Cliente";
            // 
            // MenuListarClienteToolStripMenuItem
            // 
            this.MenuListarClienteToolStripMenuItem.Name = "MenuListarClienteToolStripMenuItem";
            this.MenuListarClienteToolStripMenuItem.Size = new System.Drawing.Size(149, 22);
            this.MenuListarClienteToolStripMenuItem.Text = "Listar Cliente";
            // 
            // MeditarClienteToolStripMenuItem
            // 
            this.MeditarClienteToolStripMenuItem.Name = "MeditarClienteToolStripMenuItem";
            this.MeditarClienteToolStripMenuItem.Size = new System.Drawing.Size(149, 22);
            this.MeditarClienteToolStripMenuItem.Text = "Editar Cliente";
            this.MeditarClienteToolStripMenuItem.Click += new System.EventHandler(this.MeditarClienteToolStripMenuItem_Click);
            // 
            // excluirClienteToolStripMenuItem
            // 
            this.excluirClienteToolStripMenuItem.Name = "excluirClienteToolStripMenuItem";
            this.excluirClienteToolStripMenuItem.Size = new System.Drawing.Size(149, 22);
            this.excluirClienteToolStripMenuItem.Text = "Excluir Cliente";
            this.excluirClienteToolStripMenuItem.Click += new System.EventHandler(this.excluirClienteToolStripMenuItem_Click);
            // 
            // buscarClienteToolStripMenuItem
            // 
            this.buscarClienteToolStripMenuItem.Name = "buscarClienteToolStripMenuItem";
            this.buscarClienteToolStripMenuItem.Size = new System.Drawing.Size(149, 22);
            this.buscarClienteToolStripMenuItem.Text = "Buscar Cliente";
            // 
            // produtoToolStripMenuItem
            // 
            this.produtoToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuProdutoNovo,
            this.menuListarProduto,
            this.menuProdutoEntrada,
            this.menuProdutoSaida,
            this.menuProdutoExcluir});
            this.produtoToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("produtoToolStripMenuItem.Image")));
            this.produtoToolStripMenuItem.Name = "produtoToolStripMenuItem";
            this.produtoToolStripMenuItem.Size = new System.Drawing.Size(78, 20);
            this.produtoToolStripMenuItem.Text = "Produto";
            this.produtoToolStripMenuItem.Click += new System.EventHandler(this.produtoToolStripMenuItem_Click);
            // 
            // menuProdutoNovo
            // 
            this.menuProdutoNovo.Name = "menuProdutoNovo";
            this.menuProdutoNovo.Size = new System.Drawing.Size(175, 22);
            this.menuProdutoNovo.Text = "Novo Produto";
            this.menuProdutoNovo.Click += new System.EventHandler(this.menuProdutoNovo_Click);
            // 
            // menuListarProduto
            // 
            this.menuListarProduto.Name = "menuListarProduto";
            this.menuListarProduto.Size = new System.Drawing.Size(175, 22);
            this.menuListarProduto.Text = "Listar Produtos";
            this.menuListarProduto.Click += new System.EventHandler(this.menuListarProduto_Click);
            // 
            // menuProdutoEntrada
            // 
            this.menuProdutoEntrada.Name = "menuProdutoEntrada";
            this.menuProdutoEntrada.Size = new System.Drawing.Size(175, 22);
            this.menuProdutoEntrada.Text = "Entrada de Estoque";
            // 
            // menuProdutoSaida
            // 
            this.menuProdutoSaida.Name = "menuProdutoSaida";
            this.menuProdutoSaida.Size = new System.Drawing.Size(175, 22);
            this.menuProdutoSaida.Text = "Saída de Estoque";
            this.menuProdutoSaida.Click += new System.EventHandler(this.saídaDeEstoqueToolStripMenuItem_Click);
            // 
            // menuProdutoExcluir
            // 
            this.menuProdutoExcluir.Name = "menuProdutoExcluir";
            this.menuProdutoExcluir.Size = new System.Drawing.Size(175, 22);
            this.menuProdutoExcluir.Text = "Excluir Produto";
            this.menuProdutoExcluir.Click += new System.EventHandler(this.menuProdutoExcluir_Click);
            // 
            // tlpCards
            // 
            this.tlpCards.AutoSize = true;
            this.tlpCards.ColumnCount = 4;
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpCards.Controls.Add(this.pnlCardsProdutos, 0, 0);
            this.tlpCards.Controls.Add(this.pnlCardsClientes, 1, 0);
            this.tlpCards.Controls.Add(this.pnlCardEntradas, 2, 0);
            this.tlpCards.Controls.Add(this.pnlCardSaidas, 3, 0);
            this.tlpCards.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpCards.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tlpCards.Location = new System.Drawing.Point(0, 13);
            this.tlpCards.Name = "tlpCards";
            this.tlpCards.RowCount = 1;
            this.tlpCards.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCards.Size = new System.Drawing.Size(1287, 120);
            this.tlpCards.TabIndex = 1;
            // 
            // pnlCardsProdutos
            // 
            this.pnlCardsProdutos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardsProdutos.Controls.Add(this.tableLayoutPanel1);
            this.pnlCardsProdutos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCardsProdutos.Location = new System.Drawing.Point(10, 10);
            this.pnlCardsProdutos.Margin = new System.Windows.Forms.Padding(10);
            this.pnlCardsProdutos.Name = "pnlCardsProdutos";
            this.pnlCardsProdutos.Size = new System.Drawing.Size(301, 100);
            this.pnlCardsProdutos.TabIndex = 0;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.lblProdutosValor, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.lblProdutosTitulo, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(299, 98);
            this.tableLayoutPanel1.TabIndex = 2;
            // 
            // lblProdutosValor
            // 
            this.lblProdutosValor.AutoSize = true;
            this.lblProdutosValor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblProdutosValor.Font = new System.Drawing.Font("THE BOLD FONT (FREE VERSION)", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProdutosValor.Location = new System.Drawing.Point(3, 49);
            this.lblProdutosValor.Name = "lblProdutosValor";
            this.lblProdutosValor.Size = new System.Drawing.Size(293, 49);
            this.lblProdutosValor.TabIndex = 1;
            this.lblProdutosValor.Text = "0";
            this.lblProdutosValor.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblProdutosTitulo
            // 
            this.lblProdutosTitulo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblProdutosTitulo.Font = new System.Drawing.Font("THE BOLD FONT (FREE VERSION)", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProdutosTitulo.Location = new System.Drawing.Point(3, 0);
            this.lblProdutosTitulo.Name = "lblProdutosTitulo";
            this.lblProdutosTitulo.Size = new System.Drawing.Size(293, 49);
            this.lblProdutosTitulo.TabIndex = 0;
            this.lblProdutosTitulo.Text = "Produtos";
            this.lblProdutosTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlCardsClientes
            // 
            this.pnlCardsClientes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardsClientes.Controls.Add(this.tableLayoutPanel2);
            this.pnlCardsClientes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCardsClientes.Location = new System.Drawing.Point(331, 10);
            this.pnlCardsClientes.Margin = new System.Windows.Forms.Padding(10);
            this.pnlCardsClientes.Name = "pnlCardsClientes";
            this.pnlCardsClientes.Size = new System.Drawing.Size(301, 100);
            this.pnlCardsClientes.TabIndex = 1;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 1;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Controls.Add(this.lblClientesTitulo, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.lblClientesValor, 0, 1);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.Padding = new System.Windows.Forms.Padding(10);
            this.tableLayoutPanel2.RowCount = 2;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(299, 98);
            this.tableLayoutPanel2.TabIndex = 3;
            // 
            // lblClientesTitulo
            // 
            this.lblClientesTitulo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblClientesTitulo.Font = new System.Drawing.Font("THE BOLD FONT (FREE VERSION)", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblClientesTitulo.Location = new System.Drawing.Point(13, 10);
            this.lblClientesTitulo.Name = "lblClientesTitulo";
            this.lblClientesTitulo.Size = new System.Drawing.Size(273, 39);
            this.lblClientesTitulo.TabIndex = 1;
            this.lblClientesTitulo.Text = "Clientes";
            this.lblClientesTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblClientesValor
            // 
            this.lblClientesValor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblClientesValor.Font = new System.Drawing.Font("THE BOLD FONT (FREE VERSION)", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblClientesValor.Location = new System.Drawing.Point(13, 49);
            this.lblClientesValor.Name = "lblClientesValor";
            this.lblClientesValor.Size = new System.Drawing.Size(273, 39);
            this.lblClientesValor.TabIndex = 2;
            this.lblClientesValor.Text = "0";
            this.lblClientesValor.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlCardEntradas
            // 
            this.pnlCardEntradas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardEntradas.Controls.Add(this.tableLayoutPanel3);
            this.pnlCardEntradas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCardEntradas.Location = new System.Drawing.Point(652, 10);
            this.pnlCardEntradas.Margin = new System.Windows.Forms.Padding(10);
            this.pnlCardEntradas.Name = "pnlCardEntradas";
            this.pnlCardEntradas.Size = new System.Drawing.Size(301, 100);
            this.pnlCardEntradas.TabIndex = 2;
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 1;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.Controls.Add(this.lblEntradasValor, 0, 1);
            this.tableLayoutPanel3.Controls.Add(this.lblEntradasTitulo, 0, 0);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.Padding = new System.Windows.Forms.Padding(10);
            this.tableLayoutPanel3.RowCount = 2;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(299, 98);
            this.tableLayoutPanel3.TabIndex = 2;
            // 
            // lblEntradasValor
            // 
            this.lblEntradasValor.AutoSize = true;
            this.lblEntradasValor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEntradasValor.Font = new System.Drawing.Font("THE BOLD FONT (FREE VERSION)", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEntradasValor.Location = new System.Drawing.Point(13, 49);
            this.lblEntradasValor.Name = "lblEntradasValor";
            this.lblEntradasValor.Size = new System.Drawing.Size(273, 39);
            this.lblEntradasValor.TabIndex = 1;
            this.lblEntradasValor.Text = "0";
            this.lblEntradasValor.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblEntradasTitulo
            // 
            this.lblEntradasTitulo.AutoSize = true;
            this.lblEntradasTitulo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEntradasTitulo.Font = new System.Drawing.Font("THE BOLD FONT (FREE VERSION)", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEntradasTitulo.Location = new System.Drawing.Point(13, 10);
            this.lblEntradasTitulo.Name = "lblEntradasTitulo";
            this.lblEntradasTitulo.Size = new System.Drawing.Size(273, 39);
            this.lblEntradasTitulo.TabIndex = 0;
            this.lblEntradasTitulo.Text = "Entradas";
            this.lblEntradasTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlCardSaidas
            // 
            this.pnlCardSaidas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardSaidas.Controls.Add(this.tableLayoutPanel4);
            this.pnlCardSaidas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCardSaidas.Location = new System.Drawing.Point(973, 10);
            this.pnlCardSaidas.Margin = new System.Windows.Forms.Padding(10);
            this.pnlCardSaidas.Name = "pnlCardSaidas";
            this.pnlCardSaidas.Size = new System.Drawing.Size(304, 100);
            this.pnlCardSaidas.TabIndex = 3;
            // 
            // tableLayoutPanel4
            // 
            this.tableLayoutPanel4.ColumnCount = 1;
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel4.Controls.Add(this.lblSaidasValor, 0, 1);
            this.tableLayoutPanel4.Controls.Add(this.lblSaidasTitulo, 0, 0);
            this.tableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel4.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel4.Name = "tableLayoutPanel4";
            this.tableLayoutPanel4.Padding = new System.Windows.Forms.Padding(10);
            this.tableLayoutPanel4.RowCount = 2;
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel4.Size = new System.Drawing.Size(302, 98);
            this.tableLayoutPanel4.TabIndex = 3;
            // 
            // lblSaidasValor
            // 
            this.lblSaidasValor.AutoSize = true;
            this.lblSaidasValor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSaidasValor.Font = new System.Drawing.Font("THE BOLD FONT (FREE VERSION)", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSaidasValor.Location = new System.Drawing.Point(13, 49);
            this.lblSaidasValor.Name = "lblSaidasValor";
            this.lblSaidasValor.Size = new System.Drawing.Size(276, 39);
            this.lblSaidasValor.TabIndex = 2;
            this.lblSaidasValor.Text = "0";
            this.lblSaidasValor.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSaidasTitulo
            // 
            this.lblSaidasTitulo.AutoSize = true;
            this.lblSaidasTitulo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSaidasTitulo.Font = new System.Drawing.Font("THE BOLD FONT (FREE VERSION)", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSaidasTitulo.Location = new System.Drawing.Point(13, 10);
            this.lblSaidasTitulo.Name = "lblSaidasTitulo";
            this.lblSaidasTitulo.Size = new System.Drawing.Size(276, 39);
            this.lblSaidasTitulo.TabIndex = 0;
            this.lblSaidasTitulo.Text = "Saidas";
            this.lblSaidasTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dgvMovimentacoes
            // 
            this.dgvMovimentacoes.AllowUserToAddRows = false;
            this.dgvMovimentacoes.AllowUserToDeleteRows = false;
            this.dgvMovimentacoes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.LightGray;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvMovimentacoes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvMovimentacoes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMovimentacoes.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colData,
            this.colTipo,
            this.colProduto,
            this.colQuantidade,
            this.colUsuario});
            this.dgvMovimentacoes.EnableHeadersVisualStyles = false;
            this.dgvMovimentacoes.Location = new System.Drawing.Point(10, 169);
            this.dgvMovimentacoes.MultiSelect = false;
            this.dgvMovimentacoes.Name = "dgvMovimentacoes";
            this.dgvMovimentacoes.ReadOnly = true;
            this.dgvMovimentacoes.RowHeadersVisible = false;
            this.dgvMovimentacoes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMovimentacoes.Size = new System.Drawing.Size(1263, 449);
            this.dgvMovimentacoes.TabIndex = 3;
            // 
            // colData
            // 
            this.colData.HeaderText = "Data";
            this.colData.Name = "colData";
            this.colData.ReadOnly = true;
            // 
            // colTipo
            // 
            this.colTipo.HeaderText = "tipo";
            this.colTipo.Name = "colTipo";
            this.colTipo.ReadOnly = true;
            // 
            // colProduto
            // 
            this.colProduto.HeaderText = "Produto";
            this.colProduto.Name = "colProduto";
            this.colProduto.ReadOnly = true;
            // 
            // colQuantidade
            // 
            this.colQuantidade.HeaderText = "Quantidade";
            this.colQuantidade.Name = "colQuantidade";
            this.colQuantidade.ReadOnly = true;
            // 
            // colUsuario
            // 
            this.colUsuario.HeaderText = "Usuário";
            this.colUsuario.Name = "colUsuario";
            this.colUsuario.ReadOnly = true;
            // 
            // lblUltimasMov
            // 
            this.lblUltimasMov.AutoSize = true;
            this.lblUltimasMov.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblUltimasMov.Location = new System.Drawing.Point(0, 0);
            this.lblUltimasMov.MaximumSize = new System.Drawing.Size(0, 30);
            this.lblUltimasMov.Name = "lblUltimasMov";
            this.lblUltimasMov.Size = new System.Drawing.Size(121, 13);
            this.lblUltimasMov.TabIndex = 4;
            this.lblUltimasMov.Text = "Últimas movimentações:";
            // 
            // pnlDashboard
            // 
            this.pnlDashboard.Controls.Add(this.tlpCards);
            this.pnlDashboard.Controls.Add(this.lblUltimasMov);
            this.pnlDashboard.Controls.Add(this.dgvMovimentacoes);
            this.pnlDashboard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDashboard.Location = new System.Drawing.Point(0, 0);
            this.pnlDashboard.Name = "pnlDashboard";
            this.pnlDashboard.Size = new System.Drawing.Size(1287, 630);
            this.pnlDashboard.TabIndex = 0;
            // 
            // pnlConteudo
            // 
            this.pnlConteudo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlConteudo.Location = new System.Drawing.Point(0, 0);
            this.pnlConteudo.Name = "pnlConteudo";
            this.pnlConteudo.Size = new System.Drawing.Size(1287, 630);
            this.pnlConteudo.TabIndex = 5;
            this.pnlConteudo.Visible = false;
            // 
            // FormTelaPrincipal
            // 
            this.ClientSize = new System.Drawing.Size(1287, 630);
            this.Controls.Add(this.menuStrip2);
            this.Controls.Add(this.pnlDashboard);
            this.Controls.Add(this.pnlConteudo);
            this.MainMenuStrip = this.menuStrip2;
            this.Name = "FormTelaPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.FormTelaPrincipal_Load_1);
            this.menuStrip2.ResumeLayout(false);
            this.menuStrip2.PerformLayout();
            this.tlpCards.ResumeLayout(false);
            this.pnlCardsProdutos.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.pnlCardsClientes.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.pnlCardEntradas.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tableLayoutPanel3.PerformLayout();
            this.pnlCardSaidas.ResumeLayout(false);
            this.tableLayoutPanel4.ResumeLayout(false);
            this.tableLayoutPanel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMovimentacoes)).EndInit();
            this.pnlDashboard.ResumeLayout(false);
            this.pnlDashboard.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem MenuProdutoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem MenuprodutoToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem MenunovoClienteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem listarClientesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem MenueditarClienteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem MenuexcluirClienteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem MenubuscarClienteToolStripMenuItem;
        private System.Windows.Forms.MenuStrip menuStrip2;
        private System.Windows.Forms.ToolStripMenuItem MenuClienteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem produtoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem MnovoClienteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem MenuListarClienteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem MeditarClienteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem excluirClienteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem buscarClienteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem menuProdutoNovo;
        private System.Windows.Forms.ToolStripMenuItem menuListarProduto;
        private System.Windows.Forms.ToolStripMenuItem menuProdutoEntrada;
        private System.Windows.Forms.ToolStripMenuItem menuProdutoSaida;
        private System.Windows.Forms.ToolStripMenuItem menuProdutoExcluir;
        private System.Windows.Forms.TableLayoutPanel tlpCards;
        private System.Windows.Forms.Panel pnlCardsClientes;
        private System.Windows.Forms.Panel pnlCardEntradas;
        private System.Windows.Forms.Panel pnlCardSaidas;
        private System.Windows.Forms.Label lblClientesTitulo;
        private System.Windows.Forms.Label lblEntradasTitulo;
        private System.Windows.Forms.Label lblSaidasTitulo;
        private System.Windows.Forms.Label lblClientesValor;
        private System.Windows.Forms.Label lblEntradasValor;
        private System.Windows.Forms.Label lblSaidasValor;
        private System.Windows.Forms.DataGridView dgvMovimentacoes;
        private System.Windows.Forms.Label lblUltimasMov;
        private System.Windows.Forms.Panel pnlCardsProdutos;
        private System.Windows.Forms.Label lblProdutosTitulo;
        private System.Windows.Forms.Label lblProdutosValor;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        private System.Windows.Forms.DataGridViewTextBoxColumn colData;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTipo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProduto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQuantidade;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUsuario;
        private System.Windows.Forms.Panel pnlDashboard;
        private System.Windows.Forms.Panel pnlConteudo;
    }
}