using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;
using Org.BouncyCastle.Asn1.Ocsp;

namespace Pagina_web.Pages
{
    public class PrivacyModel : PageModel
    {
        string connectionString = "server=127.0.0.1;port=3306;database=familia;uid=root;password=cisco123;";

        public List<string> ListaGenero { get; set; } = new List<string>();

        [BindProperty]
        public string Mensaje { get; set; } = "";

        private readonly ILogger<PrivacyModel> _logger;

        public PrivacyModel(ILogger<PrivacyModel> logger)
        {
            _logger = logger;
        }
        public void OnPost()
        {


            string query = "INSERT INTO trabajadores (nombre, apellido, telefono, correo, direccion)" + "VALUES (@nombre, @apellido, @telefono, @correo, @direccion)";

            string nombre = Request.Form["nombre"]!;
            string apellido = Request.Form["apellido"]!;
            string telefono = Request.Form["telefono"]!;
            string correo = Request.Form["correo"]!;
            string direccion = Request.Form["direccion"]!;

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {

                    command.Parameters.AddWithValue("@nombre", nombre);
                    command.Parameters.AddWithValue("@apellido", apellido);
                    command.Parameters.AddWithValue("@telefono", telefono);
                    command.Parameters.AddWithValue("@correo", correo);
                    command.Parameters.AddWithValue("@direccion", direccion);

                    try
                    {
                        connection.Open();
                        int filasafectadas = command.ExecuteNonQuery();

                        if (filasafectadas > 0)
                        {
                            Mensaje = "Resgitro completado";
                        }
                    }
                    catch (Exception ex)
                    {
                        Mensaje = ex.Message;
                    }
                }
            }
        }
        public void OnGet()
        {
            using (MySqlConnection conection = new MySqlConnection(connectionString))
            {

                string query = "SELECT genero FROM genero";

                conection.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conection))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        ListaGenero.Add(reader.GetString("genero"));
                    }

                }

            }

        }

    }
}
  



