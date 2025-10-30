using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MundoTech_JuliaLima.Models;
using MySql.Data.MySqlClient;

namespace MundoTech_JuliaLima.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult InserirDados()
        {
            return View();
        }

        [HttpPost]
        public IActionResult InserirDados(string nome, string sobrenome, int idade, string cpf, string numeroCartao, string validadeCartao, int cvv, int numeroCasa, string bairro)
        {
            if (string.IsNullOrEmpty(nome) || string.IsNullOrEmpty(sobrenome))
            {
                ViewData["Message"] = "Os campos não podem estar vazios. ";
                return View();
            }

            string connectionString = "Server=localhost;Database=MundoTech;Uid=root;Pwd=123456;";
            string query = "INSERT INTO dadosPessoais (nome, sobrenome, idade, cpf, numeroCartao, validadeCartao, cvv, numeroCasa, bairro) VALUES (@nome, @sobrenome, @idade, @cpf, @numeroCartao, @validadeCartao, @cvv, @numeroCasa, @bairro);";
            try
            {
                using var connection = new MySqlConnection(connectionString);
                using var command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@nome", nome);
                command.Parameters.AddWithValue("@sobrenome", sobrenome);
                command.Parameters.AddWithValue("@idade", idade);
                command.Parameters.AddWithValue("@cpf", cpf);
                command.Parameters.AddWithValue("@numeroCartao", numeroCartao);
                command.Parameters.AddWithValue("@validadeCartao", validadeCartao);
                command.Parameters.AddWithValue("@cvv", cvv);
                command.Parameters.AddWithValue("@numeroCasa", numeroCasa);
                command.Parameters.AddWithValue("@bairro", bairro);

                connection.Open();
                int linhasAfetadas = command.ExecuteNonQuery();

                ViewData["Message"] = linhasAfetadas > 0
                    ? "Dados inseridos com sucesso!"
                    : "Ocorreu um erro e os seus dados não foram inseridos.";
            }

            catch (MySqlException ex)
            {
                ViewData["Message"] = $"ERRO de banco de dados: {ex.Message}";

            }
            return View();
        }
        public IActionResult Pagamento()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Pagamento(int id)
        {
            string connectionString = "Server=localhost;Database=MundoTech;Uid=root;Pwd=123456;";
            string query = "SELECT * FROM dadosPessoais WHERE id = @id;";

            try
            {
                using var connection = new MySqlConnection(connectionString);
                using var command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@id", id);

                connection.Open();
                using var reader = command.ExecuteReader();

                if (reader.Read())
                {
                    ViewData["Message"] = "Cpf encontrado!";
                    ViewData["CpfEncontrado"] = reader["cpf"].ToString();
                    ViewData["Message"] = "Numero do cartão encontrado!";
                    ViewData["NumeroCartaoEncontrado"] = reader["numeroCartao"].ToString();
                    ViewData["Message"] = "Validade do cartão encontrado!";
                    ViewData["ValidadeCartaoEncontrado"] = reader["validadeCartao"].ToString();
                    ViewData["Message"] = "CVV encontrado!";
                    ViewData["CvvEncontrado"] = reader["cvv"].ToString();
                }
                else
                {
                    ViewData["Message"] = "Dados não encontrados.";
                }
            }

            catch (MySqlException ex)
            {
                ViewData["Message"] = $"ERRO de banco de dados: {ex.Message}";
            }

            return View();
        }
        public IActionResult Atualizar()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Atualizar(int id, string nome, string sobrenome, int idade, string cpf,
                                       string numeroCartao, string validadeCartao, int cvv,
                                       int numeroCasa, string bairro)
        {
            if (string.IsNullOrEmpty(nome) || string.IsNullOrEmpty(sobrenome))
            {
                ViewData["Message"] = "Os dados não podem estar vazios.";
                return View();
            }

            string connectionString = "Server=localhost;Database=MundoTech;Uid=root;Pwd=123456;";
            string query = @"UPDATE dadosPessoais 
                     SET nome = @nome, sobrenome = @sobrenome, idade = @idade, cpf = @cpf,
                         numeroCartao = @numeroCartao, validadeCartao = @validadeCartao, 
                         cvv = @cvv, numeroCasa = @numeroCasa, bairro = @bairro
                     WHERE id = @id";

            try
            {
                using var connection = new MySqlConnection(connectionString);
                using var command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@id", id);
                command.Parameters.AddWithValue("@nome", nome);
                command.Parameters.AddWithValue("@sobrenome", sobrenome);
                command.Parameters.AddWithValue("@idade", idade);
                command.Parameters.AddWithValue("@cpf", cpf);
                command.Parameters.AddWithValue("@numeroCartao", numeroCartao);
                command.Parameters.AddWithValue("@validadeCartao", validadeCartao);
                command.Parameters.AddWithValue("@cvv", cvv);
                command.Parameters.AddWithValue("@numeroCasa", numeroCasa);
                command.Parameters.AddWithValue("@bairro", bairro);

                connection.Open();
                int linhasAfetadas = command.ExecuteNonQuery();

                ViewData["Message"] = linhasAfetadas > 0
                    ? "Dados atualizados com sucesso!"
                    : "Nenhum registro encontrado para atualizar.";
            }
            catch (MySqlException ex)
            {
                ViewData["Message"] = $"ERRO de banco de dados: {ex.Message}";
            }

            return View();
        }
        public IActionResult Excluir()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Excluir(int id)
        {
            string connectionString = "Server=localhost;Database=MundoTech;Uid=root;Pwd=123456;";
            string query = "DELETE FROM dadosPessoais WHERE id = @id";

            try
            {
                using var connection = new MySqlConnection(connectionString);
                using var command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@id", id);

                connection.Open();
                int LinhasAfetadas = command.ExecuteNonQuery();


                ViewData["Message"] = LinhasAfetadas > 0
                ? " Os dados foram deletados com sucesso!"
                : "Ocorreu um erro e os dados não foram deletado";
            }
            catch (MySqlException ex)
            {
                ViewData["Message"] = $"ERRO de banco de dados: {ex.Message}";
            }
            return View();
        }
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
