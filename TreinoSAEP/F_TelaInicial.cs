using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TreinoSAEP
{
    public partial class F_TelaInicial : Form
    {
        string nomeUser = string.Empty;
        public F_TelaInicial(string nomeParametro)
        {
            InitializeComponent();
            nomeUser = nomeParametro;
            label1.Text = "Seja bem-vindo " + nomeUser;
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            F_Login f = new F_Login();
            this.Hide();
            f.Show();
        }

        private void btnCadCel_Click(object sender, EventArgs e)
        {
            F_CadAparelhos f = new F_CadAparelhos(nomeUser);
            this.Hide();
            f.Show();
        }

        private void bntGerenciarEstoque_Click(object sender, EventArgs e)
        {
			F_GerenciarEstoque f = new F_GerenciarEstoque(nomeUser);
			this.Hide();
			f.Show();
		}
    }
}
