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
            btnCadastrar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvListar).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // btnListar
            // 
            btnListar.Location = new Point(635, 239);
            btnListar.Name = "btnListar";
            btnListar.Size = new Size(75, 23);
            btnListar.TabIndex = 0;
            btnListar.Text = "Listar";
            btnListar.UseVisualStyleBackColor = true;
            btnListar.Click += btnListar_Click;
            // 
            // dgvListar
            // 
            dgvListar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvListar.Dock = DockStyle.Bottom;
            dgvListar.Location = new Point(0, 300);
            dgvListar.Name = "dgvListar";
            dgvListar.Size = new Size(800, 150);
            dgvListar.TabIndex = 1;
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
            panel1.Location = new Point(620, 95);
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
            txtLargura.Location = new Point(42, 62);
            txtLargura.Name = "txtLargura";
            txtLargura.PlaceholderText = "Largura da tela (Centímetro)";
            txtLargura.Size = new Size(156, 23);
            txtLargura.TabIndex = 6;
            // 
            // txtComprimento
            // 
            txtComprimento.Location = new Point(42, 106);
            txtComprimento.Name = "txtComprimento";
            txtComprimento.PlaceholderText = "Comprimento da Tela (Centímetro)";
            txtComprimento.Size = new Size(197, 23);
            txtComprimento.TabIndex = 7;
            // 
            // txtCor
            // 
            txtCor.Location = new Point(42, 153);
            txtCor.Name = "txtCor";
            txtCor.PlaceholderText = "Cor do Aparelho";
            txtCor.Size = new Size(102, 23);
            txtCor.TabIndex = 8;
            // 
            // txtValor
            // 
            txtValor.Location = new Point(290, 62);
            txtValor.Name = "txtValor";
            txtValor.PlaceholderText = "Valor Ex.: 1590.90";
            txtValor.Size = new Size(100, 23);
            txtValor.TabIndex = 9;
            // 
            // txtQtdEstoque
            // 
            txtQtdEstoque.Location = new Point(290, 106);
            txtQtdEstoque.Name = "txtQtdEstoque";
            txtQtdEstoque.PlaceholderText = "Quantidade em Estoque";
            txtQtdEstoque.Size = new Size(133, 23);
            txtQtdEstoque.TabIndex = 10;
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
            txtQtdMinima.Location = new Point(290, 153);
            txtQtdMinima.Name = "txtQtdMinima";
            txtQtdMinima.PlaceholderText = "Quantidade Mínima";
            txtQtdMinima.Size = new Size(117, 23);
            txtQtdMinima.TabIndex = 11;
            // 
            // panel2
            // 
            panel2.Controls.Add(btnCadastrar);
            panel2.Controls.Add(txtTipo);
            panel2.Controls.Add(txtQtdMinima);
            panel2.Controls.Add(txtLargura);
            panel2.Controls.Add(txtQtdEstoque);
            panel2.Controls.Add(txtComprimento);
            panel2.Controls.Add(txtMarca);
            panel2.Controls.Add(txtCor);
            panel2.Controls.Add(txtValor);
            panel2.Location = new Point(87, 42);
            panel2.Name = "panel2";
            panel2.Size = new Size(451, 239);
            panel2.TabIndex = 12;
            // 
            // btnCadastrar
            // 
            btnCadastrar.Location = new Point(202, 197);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(75, 23);
            btnCadastrar.TabIndex = 12;
            btnCadastrar.Text = "Cadastrar";
            btnCadastrar.UseVisualStyleBackColor = true;
            btnCadastrar.Click += btnCadastrar_Click;
            // 
            // F_CadAparelhos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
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
    }
}