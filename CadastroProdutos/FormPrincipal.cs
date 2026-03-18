using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Windows.Forms;



namespace CadastroProdutos
{
    public partial class FormPrincipal : Form
    {

        private List<Produto> produtos = new List<Produto>();
        private readonly string caminhoArquivo = "produtos.json";



        public FormPrincipal()
        {
            InitializeComponent();
            CarregarDados();
        }

        private void SalvarDados()
        {
            string json = JsonSerializer.Serialize(produtos);
            File.WriteAllText(caminhoArquivo, json);
        }

        private void CarregarDados()
        {
            if (!File.Exists(caminhoArquivo))
                return;

            string json = File.ReadAllText(caminhoArquivo);
            produtos = JsonSerializer.Deserialize<List<Produto>>(json);

            gridViewProduto.DataSource = null;
            gridViewProduto.DataSource = produtos;
        }

        private async void btnBuscarCep_Click(object sender, EventArgs e)
        {
            string cep = txtCep.Text.Replace("-", "").Replace(" ", "");

            if (cep.Length != 8)
            {
                MessageBox.Show("CEP deve conter exatamente 8 dígitos.");
                return;
            }

            HttpClient http = new HttpClient();
            string url = "https://viacep.com.br/ws/" + cep + "/json/";
            string json = await http.GetStringAsync(url);

            if (json.Contains("\"erro\""))
            {
                MessageBox.Show("CEP não encontrado.");
                return;
            }

            Endereco endereco = JsonSerializer.Deserialize<Endereco>(json);

            txtLogradouro.Text = endereco.Logradouro;
            txtBairro.Text = endereco.Bairro;
            txtCidade.Text = endereco.Cidade;
            txtEstado.Text = endereco.Estado;
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            if (txtNome.Text == "")
            {
                MessageBox.Show("Nome é obrigatório.");
                return;
            }

            if (!decimal.TryParse(txtPreco.Text, out decimal preco) || preco <= 0)
            {
                MessageBox.Show("Preço inválido.");
                return;
            }

            if (!int.TryParse(txtQuantidade.Text, out int quantidade) || quantidade <= 0)
            {
                MessageBox.Show("Quantidade inválida.");
                return;
            }

            if (txtCidade.Text == "")
            {
                MessageBox.Show("Busque um CEP antes de cadastrar.");
                return;
            }

            Produto produto = new Produto();
            produto.Nome = txtNome.Text;
            produto.Preco = preco;
            produto.Quantidade = quantidade;
            produto.CepFornecedor = txtCep.Text;
            produto.Logradouro = txtLogradouro.Text;
            produto.Bairro = txtBairro.Text;
            produto.Cidade = txtCidade.Text;
            produto.Estado = txtEstado.Text;

            produtos.Add(produto);
            SalvarDados();

            gridViewProduto.DataSource = null;
            gridViewProduto.DataSource = produtos;

            txtNome.Text = "";
            txtPreco.Text = "";
            txtQuantidade.Text = "";
            txtCep.Text = "";
            txtLogradouro.Text = "";
            txtBairro.Text = "";
            txtCidade.Text = "";
            txtEstado.Text = "";

            MessageBox.Show("Produto cadastrado com sucesso!");
        }

        private void FormPrincipal_Load(object sender, EventArgs e)
        {
            CarregarDados();
        }
    }
}
