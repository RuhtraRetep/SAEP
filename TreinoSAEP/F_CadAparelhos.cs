using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace TreinoSAEP
{
    public partial class F_CadAparelhos : Form
    {
        string conexao = "Server=localhost;Database=loja_celulares_db;User=root;Password=;";
        string nomeUser;
        public F_CadAparelhos(string nomeParametro)
        {
            InitializeComponent();
			nomeUser = nomeParametro;
        }

        private void Listar()
        {
            dgvListar.Columns.Clear();
            try
            {
                using (MySqlConnection conn = new MySqlConnection(conexao))
                {
                    string queryListar = "Select * From celulares;";
                    conn.Open();
                    MySqlDataAdapter adapter = new MySqlDataAdapter(queryListar, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvListar.DataSource = dt;
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void btnListar_Click(object sender, EventArgs e)
        {
            Listar();
        }

        private void Buscar()
        {
            string queryBuscar = "Select * FROM celulares WHERE idCelular = @id;";

            using (MySqlConnection conn = new MySqlConnection(conexao))
            {
                MySqlCommand cmd = new MySqlCommand(queryBuscar, conn);
                cmd.Parameters.AddWithValue("@id", txtBuscarId.Text.Trim());
                MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvListar.Columns.Clear();
                dgvListar.DataSource = dt;
            }
        }
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            Buscar();
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
			Cadastrar();
        }

		private void Cadastrar()
		{
			using (MySqlConnection conn = new MySqlConnection(conexao))
			{
				conn.Open();
				MySqlTransaction transaction = conn.BeginTransaction();
				try
				{
					int idProduto;
					string idUser;

					string queryIdUser = "Select idUsuario From usuario WHERE nome = @nome";

					string queryId = "Select idCelular From celulares WHERE tipo = @nome";

					string query = "INSERT INTO celulares (tipo,cor,marca,valor,qtd_atual,qtd_minima,comprimento,largura) " +
						"Values(@nome,@cor,@marca,@valor,@qtdAtual, @qtdMinima,@comprimento,@largura);";

					string insert = "INSERT INTO movimentacao (idUsuario, idCelular,tipo, data) " +
						"Values (@idUsuario, @idProduto, @tipo, @qtd);";



					MySqlCommand cmd = new MySqlCommand(query, conn, transaction);
					cmd.Parameters.AddWithValue("@nome", txtTipo.Text.Trim());
					cmd.Parameters.AddWithValue("@cor", txtCor.Text.Trim());
					cmd.Parameters.AddWithValue("@marca", txtMarca.Text.Trim());
					cmd.Parameters.AddWithValue("@valor", txtValor.Text.Trim());
					cmd.Parameters.AddWithValue("@qtdAtual", txtQtdEstoque.Text.Trim());
					cmd.Parameters.AddWithValue("@qtdMinima", txtQtdMinima.Text.Trim());
					cmd.Parameters.AddWithValue("@comprimento", txtComprimento.Text.Trim());
					cmd.Parameters.AddWithValue("@largura", txtLargura.Text.Trim());
					cmd.ExecuteNonQuery();

					MySqlCommand cmd1 = new MySqlCommand(queryId, conn, transaction);
					cmd1.Parameters.AddWithValue("@nome", txtTipo.Text.Trim());
					using (var lerId = cmd1.ExecuteReader())
					{
						if (lerId.Read())
						{
							idProduto = Convert.ToInt32(lerId["idCelular"].ToString());
						}
						else
						{
							transaction.Rollback();
							MessageBox.Show("Produto não encontrado");
							return;
						}
					}

					MySqlCommand cmd2 = new MySqlCommand(queryIdUser, conn, transaction);
					cmd2.Parameters.AddWithValue("@nome", nomeUser);
					using (var lerIdUser = cmd2.ExecuteReader())
					{
						if (lerIdUser.Read())
						{
							idUser = lerIdUser["idUsuario"].ToString();
						}
						else
						{
							transaction.Rollback();
							MessageBox.Show("Erro de usuário");
							return;
						}
					}

					MySqlCommand cmd3 = new MySqlCommand(insert, conn, transaction);
					cmd3.Parameters.AddWithValue("@idUsuario", idUser);
					cmd3.Parameters.AddWithValue("@idProduto", idProduto);
					cmd3.Parameters.AddWithValue("@tipo", "Entrada");
					cmd3.Parameters.AddWithValue("@qtd", txtQtdEstoque.Text);
					cmd3.ExecuteNonQuery();

					transaction.Commit();


				}
				catch (Exception ex)
				{
					transaction.Rollback();
					MessageBox.Show(ex.Message);
					return;
				}
			}

			MessageBox.Show("Produto Cadastrado!!!!");
		}
	}
}
