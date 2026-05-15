namespace TreinoSAEP
{
    partial class F_GerenciarEstoque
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
            txtIdCelular = new TextBox();
            mkdData = new MaskedTextBox();
            txtQuantidade = new TextBox();
            cmbTipo = new ComboBox();
            btnMovimentar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvListar).BeginInit();
            SuspendLayout();
            // 
            // btnListar
            // 
            btnListar.Location = new Point(640, 235);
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
            dgvListar.Location = new Point(0, 300);
            dgvListar.Name = "dgvListar";
            dgvListar.Size = new Size(800, 150);
            dgvListar.TabIndex = 1;
            // 
            // txtIdCelular
            // 
            txtIdCelular.Location = new Point(40, 52);
            txtIdCelular.Name = "txtIdCelular";
            txtIdCelular.PlaceholderText = "Digite o Id";
            txtIdCelular.Size = new Size(100, 23);
            txtIdCelular.TabIndex = 2;
            // 
            // mkdData
            // 
            mkdData.Location = new Point(184, 52);
            mkdData.Mask = "0000/00/00";
            mkdData.Name = "mkdData";
            mkdData.Size = new Size(100, 23);
            mkdData.TabIndex = 3;
            // 
            // txtQuantidade
            // 
            txtQuantidade.Location = new Point(320, 52);
            txtQuantidade.Name = "txtQuantidade";
            txtQuantidade.Size = new Size(100, 23);
            txtQuantidade.TabIndex = 4;
            // 
            // cmbTipo
            // 
            cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipo.FormattingEnabled = true;
            cmbTipo.Items.AddRange(new object[] { "Entrada", "Saída" });
            cmbTipo.Location = new Point(470, 57);
            cmbTipo.Name = "cmbTipo";
            cmbTipo.Size = new Size(121, 23);
            cmbTipo.TabIndex = 5;
            // 
            // btnMovimentar
            // 
            btnMovimentar.Location = new Point(652, 94);
            btnMovimentar.Name = "btnMovimentar";
            btnMovimentar.Size = new Size(91, 23);
            btnMovimentar.TabIndex = 6;
            btnMovimentar.Text = "Movimentar";
            btnMovimentar.UseVisualStyleBackColor = true;
            btnMovimentar.Click += btnMovimentar_Click;
            // 
            // F_GerenciarEstoque
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnMovimentar);
            Controls.Add(cmbTipo);
            Controls.Add(txtQuantidade);
            Controls.Add(mkdData);
            Controls.Add(txtIdCelular);
            Controls.Add(dgvListar);
            Controls.Add(btnListar);
            Name = "F_GerenciarEstoque";
            Text = "F_GerenciarEstoque";
            Load += F_GerenciarEstoque_Load;
            ((System.ComponentModel.ISupportInitialize)dgvListar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnListar;
        private DataGridView dgvListar;
        private TextBox txtIdCelular;
        private MaskedTextBox mkdData;
        private TextBox txtQuantidade;
        private ComboBox cmbTipo;
        private Button btnMovimentar;
    }
}