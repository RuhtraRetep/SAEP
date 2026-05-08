namespace TreinoSAEP
{
    partial class F_TelaInicial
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
            label1 = new Label();
            btnVoltar = new Button();
            btnCadCel = new Button();
            bntGerenciarEstoque = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(352, 33);
            label1.Name = "label1";
            label1.Size = new Size(38, 15);
            label1.TabIndex = 0;
            label1.Text = "label1";
            // 
            // btnVoltar
            // 
            btnVoltar.Location = new Point(689, 32);
            btnVoltar.Name = "btnVoltar";
            btnVoltar.Size = new Size(75, 23);
            btnVoltar.TabIndex = 1;
            btnVoltar.Text = "Voltar";
            btnVoltar.UseVisualStyleBackColor = true;
            btnVoltar.Click += btnVoltar_Click;
            // 
            // btnCadCel
            // 
            btnCadCel.Location = new Point(198, 172);
            btnCadCel.Name = "btnCadCel";
            btnCadCel.Size = new Size(145, 118);
            btnCadCel.TabIndex = 2;
            btnCadCel.Text = "Cadastrar Aparelhos";
            btnCadCel.UseVisualStyleBackColor = true;
            btnCadCel.Click += btnCadCel_Click;
            // 
            // bntGerenciarEstoque
            // 
            bntGerenciarEstoque.Location = new Point(432, 172);
            bntGerenciarEstoque.Name = "bntGerenciarEstoque";
            bntGerenciarEstoque.Size = new Size(145, 118);
            bntGerenciarEstoque.TabIndex = 2;
            bntGerenciarEstoque.Text = "Gerenciar Estoque";
            bntGerenciarEstoque.UseVisualStyleBackColor = true;
            bntGerenciarEstoque.Click += bntGerenciarEstoque_Click;
            // 
            // F_TelaInicial
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(bntGerenciarEstoque);
            Controls.Add(btnCadCel);
            Controls.Add(btnVoltar);
            Controls.Add(label1);
            Name = "F_TelaInicial";
            Text = "F_TelaInicial";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnVoltar;
        private Button btnCadCel;
        private Button bntGerenciarEstoque;
    }
}