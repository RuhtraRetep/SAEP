using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Google.Protobuf.WellKnownTypes;
using MySql.Data.MySqlClient;

namespace TreinoSAEP
{
    public partial class F_CadAparelhos : Form
    {
        string conexao = "Server=localhost;Database=loja_celulares_db;User=root;Password=;";
        string nomeUser;
        int id;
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

                    string insert = "INSERT INTO movimentacao (idUsuario, idCelular,tipo, quantidade, data) " +
                        "Values (@idUsuario, @idProduto, @tipo, @qtd, @data);";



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
                    cmd3.Parameters.AddWithValue("@data", mkdData.Text);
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

        private void dgvListar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow linha = dgvListar.Rows[e.RowIndex];
                id = Convert.ToInt32(linha.Cells["idCelular"].Value?.ToString());
                string tipo = linha.Cells["tipo"].Value?.ToString();
                string cor = linha.Cells["cor"].Value?.ToString();
                string marca = linha.Cells["marca"].Value?.ToString();
                string valor = linha.Cells["valor"].Value?.ToString();
                string qtd_minima = linha.Cells["qtd_minima"].Value?.ToString();
                string comprimento = linha.Cells["comprimento"].Value?.ToString();
                string largura = linha.Cells["largura"].Value?.ToString();

                txtTipo.Text = tipo;
                txtCor.Text = cor;
                txtMarca.Text = marca;
                txtValor.Text = valor;
                txtQtdMinima.Text = qtd_minima;
                txtComprimento.Text = comprimento;
                txtLargura.Text = largura;

                label1.Visible = false;
                mkdData.Visible = false;
                txtQtdEstoque.Visible = false;
                btnCadastrar.Enabled = false;
                btnAlterar.Enabled = true;
            }

        }

        private void Alterar()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(conexao))
                {
                    string query = "UPDATE celulares SET tipo = @tipo, cor = @cor, marca = @marca," +
                        "valor = @valor, qtd_minima = @qtd_minima," +
                        "comprimento = @comprimento, largura = @largura WHERE idCelular = @id";
                    conn.Open();

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@tipo", txtTipo.Text.Trim());
                    cmd.Parameters.AddWithValue("@cor", txtCor.Text.Trim());
                    cmd.Parameters.AddWithValue("@marca", txtMarca.Text.Trim());
                    cmd.Parameters.AddWithValue("@valor", txtValor.Text.Trim());
                    cmd.Parameters.AddWithValue("@qtd_minima", txtQtdMinima.Text.Trim());
                    cmd.Parameters.AddWithValue("@comprimento", txtComprimento.Text.Trim());
                    cmd.Parameters.AddWithValue("@largura", txtLargura.Text.Trim());
                    cmd.Parameters.AddWithValue("@id", id);

                    cmd.ExecuteNonQuery();

                }

                MessageBox.Show("Alterações feita com sucesso");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Algum erro na hora de alterar " + ex.Message);
            }

        }

        private void btnAlterar_Click(object sender, EventArgs e)
        {
            if (btnAlterar.Enabled)
            {
                Alterar();
                btnAlterar.Enabled = false;
                btnCadastrar.Enabled = true;
                label1.Visible = true;
                mkdData.Visible = true;
                txtQtdEstoque.Visible = true;

                txtTipo.Text = string.Empty;
                txtCor.Text = string.Empty;
                txtMarca.Text = string.Empty;
                txtValor.Text = string.Empty;
                txtQtdEstoque.Text = string.Empty;
                txtQtdMinima.Text = string.Empty;
                txtComprimento.Text = string.Empty;
                txtLargura.Text = string.Empty;

                Listar();
            }
        }

        private void Excluir()
        {

            try
            {
                using (MySqlConnection conn = new MySqlConnection(conexao))
                {
                    conn.Open();
                    using (MySqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            string queryFilho = "DELETE FROM movimentacao WHERE idCelular = @id";
                            using (MySqlCommand cmd1 = new MySqlCommand(queryFilho, conn, transaction))
                            {
                                cmd1.Parameters.AddWithValue("id", txtExcluir.Text.Trim());
                                cmd1.ExecuteNonQuery();
                            }

                            string queryPai = "DELETE FROM celulares WHERE idCelular = @id";
                            using (MySqlCommand cmd = new MySqlCommand(queryPai, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("id", txtExcluir.Text.Trim());
                                cmd.ExecuteNonQuery();
                            }
                            transaction.Commit();
                            MessageBox.Show("Produto Excluído");
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            MessageBox.Show(ex.Message);
                        }


                    }

                }
            }

            catch (Exception papagaio)
            {
                MessageBox.Show("Deu erro na hora de excluir " + papagaio.Message);
            }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            Excluir();
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            F_TelaInicial f = new F_TelaInicial(nomeUser);
            this.Hide();
            f.Show();

        }

        private void txtLargura_TextChanged(object sender, EventArgs e)
        {
            if (!int.TryParse(txtLargura.Text, out int resultado))
            {
                txtLargura.Text = "";
                txtLargura.Focus();
            }
        }

        private void txtComprimento_TextChanged(object sender, EventArgs e)
        {
            if (!int.TryParse(txtComprimento.Text, out int resultado))
            {
                txtComprimento.Text = "";
                txtComprimento.Focus();
            }
        }

        private void txtValor_TextChanged(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtValor.Text, out decimal resultado) || txtValor.Text.Contains(","))
            {
                txtValor.Text = "";
                txtValor.Focus();
            }
        }

        private void txtQtdEstoque_TextChanged(object sender, EventArgs e)
        {
            if (!int.TryParse(txtQtdEstoque.Text, out int resultado))
            {
                txtQtdEstoque.Text = "";
				txtQtdEstoque.Focus();
            }
        }

        private void txtQtdMinima_TextChanged(object sender, EventArgs e)
        {
			if (!int.TryParse(txtQtdMinima.Text, out int resultado))
			{
				txtQtdMinima.Text = "";
				txtQtdMinima.Focus();
			}
		}
    }
}
