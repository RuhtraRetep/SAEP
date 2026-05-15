namespace TreinoSAEP
{
    partial class F_CadAparelhos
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
            btnListar = new Button();
            dgvListar = new DataGridView();
            txtBuscarId = new TextBox();
            btnBuscar = new Button();
            panel1 = new Panel();
            txtTipo = new TextBox();
            txtLargura = new TextBox();
            txtComprimento = new TextBox();
            txtCor = new TextBox();
            txtValor = new TextBox();
            txtQtdEstoque = new TextBox();
            txtMarca = new TextBox();
            txtQtdMinima = new TextBox();
            panel2 = new Panel();
            btnAlterar = new Button();
            label1 = new Label();
            mkdData = new MaskedTextBox();
            btnCadastrar = new Button();
            panel3 = new Panel();
            txtExcluir = new TextBox();
            btnExcluir = new Button();
            btnVoltar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvListar).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // btnListar
            // 
            btnListar.Location = new Point(1000, 469);
            btnListar.Name = "btnListar";
            btnListar.Size = new Size(75, 23);
            btnListar.TabIndex = 0;
            btnListar.Text = "Listar";
            btnListar.UseVisualStyleBackColor = true;
            btnListar.Click += btnListar_Click;
            // 
            // dgvListar
            // 
            dgvListar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvListar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvListar.Dock = DockStyle.Bottom;
            dgvListar.Location = new Point(0, 519);
            dgvListar.Name = "dgvListar";
            dgvListar.Size = new Size(1126, 150);
            dgvListar.TabIndex = 1;
            dgvListar.CellClick += dgvListar_CellClick;
            // 
            // txtBuscarId
            // 
            txtBuscarId.Anchor = AnchorStyles.Top;
            txtBuscarId.Location = new Point(38, 29);
            txtBuscarId.Name = "txtBuscarId";
            txtBuscarId.PlaceholderText = "Buscar por Id";
            txtBuscarId.Size = new Size(103, 23);
            txtBuscarId.TabIndex = 2;
            // 
            // btnBuscar
            // 
            btnBuscar.Anchor = AnchorStyles.Top;
            btnBuscar.Location = new Point(49, 74);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(75, 23);
            btnBuscar.TabIndex = 3;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ControlDark;
            panel1.Controls.Add(txtBuscarId);
            panel1.Controls.Add(btnBuscar);
            panel1.Location = new Point(69, 155);
            panel1.Name = "panel1";
            panel1.Size = new Size(180, 109);
            panel1.TabIndex = 4;
            // 
            // txtTipo
            // 
            txtTipo.Location = new Point(42, 21);
            txtTipo.Name = "txtTipo";
            txtTipo.PlaceholderText = "Tipo do Aparelho";
            txtTipo.Size = new Size(156, 23);
            txtTipo.TabIndex = 5;
            // 
            // txtLargura
            // 
            txtLargura.Location = new Point(42, 75);
            txtLargura.Name = "txtLargura";
            txtLargura.PlaceholderText = "Largura da tela (Centímetro)";
            txtLargura.Size = new Size(156, 23);
            txtLargura.TabIndex = 6;
            txtLargura.TextChanged += txtLargura_TextChanged;
            // 
            // txtComprimento
            // 
            txtComprimento.Location = new Point(42, 120);
            txtComprimento.Name = "txtComprimento";
            txtComprimento.PlaceholderText = "Comprimento da Tela (Centímetro)";
            txtComprimento.Size = new Size(197, 23);
            txtComprimento.TabIndex = 7;
            txtComprimento.TextChanged += txtComprimento_TextChanged;
            // 
            // txtCor
            // 
            txtCor.Location = new Point(42, 166);
            txtCor.Name = "txtCor";
            txtCor.PlaceholderText = "Cor do Aparelho";
            txtCor.Size = new Size(102, 23);
            txtCor.TabIndex = 8;
            // 
            // txtValor
            // 
            txtValor.Location = new Point(290, 75);
            txtValor.Name = "txtValor";
            txtValor.PlaceholderText = "Valor Ex.: 1590.90";
            txtValor.Size = new Size(100, 23);
            txtValor.TabIndex = 9;
            txtValor.TextChanged += txtValor_TextChanged;
            // 
            // txtQtdEstoque
            // 
            txtQtdEstoque.Location = new Point(290, 120);
            txtQtdEstoque.Name = "txtQtdEstoque";
            txtQtdEstoque.PlaceholderText = "Quantidade em Estoque";
            txtQtdEstoque.Size = new Size(133, 23);
            txtQtdEstoque.TabIndex = 10;
            txtQtdEstoque.TextChanged += txtQtdEstoque_TextChanged;
            // 
            // txtMarca
            // 
            txtMarca.Location = new Point(290, 21);
            txtMarca.Name = "txtMarca";
            txtMarca.PlaceholderText = "Marca do Aparelho";
            txtMarca.Size = new Size(112, 23);
            txtMarca.TabIndex = 9;
            // 
            // txtQtdMinima
            // 
            txtQtdMinima.Location = new Point(290, 165);
            txtQtdMinima.Name = "txtQtdMinima";
            txtQtdMinima.PlaceholderText = "Quantidade Mínima";
            txtQtdMinima.Size = new Size(117, 23);
            txtQtdMinima.TabIndex = 11;
            txtQtdMinima.TextChanged += txtQtdMinima_TextChanged;
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.ControlDark;
            panel2.Controls.Add(btnAlterar);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(mkdData);
            panel2.Controls.Add(btnCadastrar);
            panel2.Controls.Add(txtTipo);
            panel2.Controls.Add(txtQtdMinima);
            panel2.Controls.Add(txtLargura);
            panel2.Controls.Add(txtQtdEstoque);
            panel2.Controls.Add(txtComprimento);
            panel2.Controls.Add(txtMarca);
            panel2.Controls.Add(txtCor);
            panel2.Controls.Add(txtValor);
            panel2.Location = new Point(354, 134);
            panel2.Name = "panel2";
            panel2.Size = new Size(451, 277);
            panel2.TabIndex = 12;
            // 
            // btnAlterar
            // 
            btnAlterar.Enabled = false;
            btnAlterar.Location = new Point(67, 237);
            btnAlterar.Name = "btnAlterar";
            btnAlterar.Size = new Size(75, 23);
            btnAlterar.TabIndex = 15;
            btnAlterar.Text = "Alterar";
            btnAlterar.UseVisualStyleBackColor = true;
            btnAlterar.Click += btnAlterar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(290, 198);
            label1.Name = "label1";
            label1.Size = new Size(97, 15);
            label1.TabIndex = 14;
            label1.Text = "Data de Cadastro";
            // 
            // mkdData
            // 
            mkdData.Location = new Point(290, 216);
            mkdData.Mask = "0000/00/00";
            mkdData.Name = "mkdData";
            mkdData.Size = new Size(117, 23);
            mkdData.TabIndex = 13;
            // 
            // btnCadastrar
            // 
            btnCadastrar.Location = new Point(164, 235);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(75, 23);
            btnCadastrar.TabIndex = 12;
            btnCadastrar.Text = "Cadastrar";
            btnCadastrar.UseVisualStyleBackColor = true;
            btnCadastrar.Click += btnCadastrar_Click;
            // 
            // panel3
            // 
            panel3.BackColor = SystemColors.ControlDark;
            panel3.Controls.Add(txtExcluir);
            panel3.Controls.Add(btnExcluir);
            panel3.Location = new Point(896, 155);
            panel3.Name = "panel3";
            panel3.Size = new Size(180, 109);
            panel3.TabIndex = 5;
            // 
            // txtExcluir
            // 
            txtExcluir.Anchor = AnchorStyles.Top;
            txtExcluir.Location = new Point(41, 29);
            txtExcluir.Name = "txtExcluir";
            txtExcluir.PlaceholderText = "Excluir por Id";
            txtExcluir.Size = new Size(103, 23);
            txtExcluir.TabIndex = 2;
            // 
            // btnExcluir
            // 
            btnExcluir.Anchor = AnchorStyles.Top;
            btnExcluir.Location = new Point(56, 74);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(75, 23);
            btnExcluir.TabIndex = 3;
            btnExcluir.Text = "Excluir";
            btnExcluir.UseVisualStyleBackColor = true;
            btnExcluir.Click += btnExcluir_Click;
            // 
            // btnVoltar
            // 
            btnVoltar.Location = new Point(962, 28);
            btnVoltar.Name = "btnVoltar";
            btnVoltar.Size = new Size(103, 34);
            btnVoltar.TabIndex = 13;
            btnVoltar.Text = "Voltar";
            btnVoltar.UseVisualStyleBackColor = true;
            btnVoltar.Click += btnVoltar_Click;
            // 
            // F_CadAparelhos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1126, 669);
            Controls.Add(btnVoltar);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(dgvListar);
            Controls.Add(btnListar);
            Name = "F_CadAparelhos";
            Text = "F_CadAparelhos";
            ((System.ComponentModel.ISupportInitialize)dgvListar).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button btnListar;
        private DataGridView dgvListar;
        private TextBox txtBuscarId;
        private Button btnBuscar;
        private Panel panel1;
        private TextBox txtTipo;
        private TextBox txtTamanho;
        private TextBox txtComprimento;
        private TextBox txtCor;
        private TextBox txtLargura;
        private TextBox txtValor;
        private TextBox txtQtdEstoque;
        private TextBox txtMarca;
        private TextBox txtQtdMinima;
        private Panel panel2;
        private Button btnCadastrar;
        private MaskedTextBox mkdData;
        private Label label1;
        private Button btnAlterar;
        private Panel panel3;
        private TextBox txtExcluir;
        private Button btnExcluir;
        private Button btnVoltar;
    }
}