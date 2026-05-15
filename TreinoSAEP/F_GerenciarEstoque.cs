using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Transactions;
using System.Windows.Forms;
using Microsoft.VisualBasic.ApplicationServices;
using MySql.Data.MySqlClient;
using Org.BouncyCastle.Asn1.Pkcs;

namespace TreinoSAEP
{
	public partial class F_GerenciarEstoque : Form
	{
		string conexao = "Server=localhost;Database=loja_celulares_db;User=root;Password=;";
		string nomeUser;
		int idUser;
		public F_GerenciarEstoque(string nomeParametro)
		{
			InitializeComponent();
			nomeUser = nomeParametro;

		}

		private void Aviso()
		{
			using (MySqlConnection conn = new MySqlConnection(conexao))
			{
				conn.Open();
				string query = "Select * From celulares";
				MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
				DataTable dt = new DataTable();
				adapter.Fill(dt);

				foreach (DataRow linha in dt.Rows)
				{
					int qtdMinima = Convert.ToInt32(linha["qtd_minima"]);
					int qtdAtual = Convert.ToInt32(linha["qtd_atual"]);
					if (qtdMinima >= qtdAtual)
					{
						MessageBox.Show("Alguns produtos alcançaram a quantidade mínima");
						return;
					}
				}
			}
		}


		private void Listar()
		{
			dgvListar.Columns.Clear();
			try
			{
				using (MySqlConnection conn = new MySqlConnection(conexao))
				{
					string queryListar = "Select * From celulares ORDER BY tipo ASC;";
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
			Aviso();
		}

		private void btnMovimentar_Click(object sender, EventArgs e)
		{
			Movimentar();
		}

		private void Movimentar()
		{
			char operador = 's';

			if (cmbTipo.Text == "Entrada")
			{
				operador = '+';
			}
			else if (cmbTipo.Text == "Saída")
			{
				operador = '-';
			}
			else
			{
				MessageBox.Show("Escolha o tipo da movimentação");
				return;
			}

			if (operador == '-')
			{
				using (MySqlConnection conn = new MySqlConnection(conexao))
				{
					string query = "Select qtd_atual FROM celulares WHERE idCelular = @id;";
					conn.Open();
					using (MySqlCommand cmd = new MySqlCommand(query, conn))
					{
						cmd.Parameters.AddWithValue("@id", txtIdCelular.Text.Trim());
						using (var ler = cmd.ExecuteReader())
						{
							if (ler.Read())
							{
								int qtd_atual = Convert.ToInt32(ler["qtd_atual"].ToString());

								if (Convert.ToInt32(txtQuantidade.Text) > qtd_atual)
								{
									MessageBox.Show("Não tem essa quantidade em estoque");
									return;
								}
							}

							else
							{
								MessageBox.Show("Deu pau, em verificar a quantidade para retirar");
							}
						}
					}
				}
			}
			using (MySqlConnection conn = new MySqlConnection(conexao))
			{
				conn.Open();
				using (MySqlTransaction transaction = conn.BeginTransaction())
				{
					try
					{

						string queryIdUser = "Select idUsuario From usuario WHERE nome = @nome";

						string queryMovimentacao = "INSERT INTO movimentacao (idUsuario, idCelular,tipo, quantidade, data) " +
							"Values (@idUsuario, @idProduto, @tipo, @qtd, @data);";

						string queryAtualizar = $"UPDATE celulares SET qtd_atual = qtd_atual {operador} @qtd_atual WHERE idCelular = @id;";



						using (MySqlCommand cmdUser = new MySqlCommand(queryIdUser, conn, transaction))
						{
							cmdUser.Parameters.AddWithValue("@nome", nomeUser);
							using (var lerIdUser = cmdUser.ExecuteReader())
							{
								if (lerIdUser.Read())
								{
									idUser = Convert.ToInt32(lerIdUser["idUsuario"].ToString());
								}
								else
								{
									transaction.Rollback();
									MessageBox.Show("Erro de usuário");
									return;
								}
							}

							if (operador == '+')
							{
								using (MySqlCommand cmdMovimentacao = new MySqlCommand(queryMovimentacao, conn, transaction))
								{
									cmdMovimentacao.Parameters.AddWithValue("@idUsuario", idUser);
									cmdMovimentacao.Parameters.AddWithValue("@idProduto", txtIdCelular.Text.Trim());
									cmdMovimentacao.Parameters.AddWithValue("@tipo", "Entrada");
									cmdMovimentacao.Parameters.AddWithValue("@qtd", txtQuantidade.Text.Trim());
									cmdMovimentacao.Parameters.AddWithValue("@data", mkdData.Text.Trim());
									cmdMovimentacao.ExecuteNonQuery();
								}
							}

							else
							{
								using (MySqlCommand cmdMovimentacao = new MySqlCommand(queryMovimentacao, conn, transaction))
								{
									cmdMovimentacao.Parameters.AddWithValue("@idUsuario", idUser);
									cmdMovimentacao.Parameters.AddWithValue("@idProduto", txtIdCelular.Text.Trim());
									cmdMovimentacao.Parameters.AddWithValue("@tipo", "Saída");
									cmdMovimentacao.Parameters.AddWithValue("@qtd", txtQuantidade.Text.Trim());
									cmdMovimentacao.Parameters.AddWithValue("@data", mkdData.Text.Trim());
									cmdMovimentacao.ExecuteNonQuery();
								}
							}

							using (MySqlCommand cmdAtualizar = new MySqlCommand(queryAtualizar, conn, transaction))
							{
								cmdAtualizar.Parameters.AddWithValue("@qtd_atual", txtQuantidade.Text.Trim());
								cmdAtualizar.Parameters.AddWithValue("@id", txtIdCelular.Text.Trim());
								cmdAtualizar.ExecuteNonQuery();
							}

							transaction.Commit();

							MessageBox.Show("Movimentação feita");
						}
					}
					catch (Exception ex)
					{
						transaction.Rollback();
						MessageBox.Show(ex.Message);
					}

				}

			}
		}

		private void F_GerenciarEstoque_Load(object sender, EventArgs e)
		{
			Aviso();
		}
	}
}
