using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows;

namespace WpfApp1
{
    // DTO simple para bindear y pasar al form de edición
    public class Cliente
    {
        public string idCliente { get; set; }
        public string NombreCompañia { get; set; }
        public string NombreContacto { get; set; }
        public string CargoContacto { get; set; }
        public string Direccion { get; set; }
        public string Ciudad { get; set; }
        public string Pais { get; set; }
        public string Telefono { get; set; }
        public string Fax { get; set; }
    }

    public partial class MainWindow : Window
    {
        private const string _connectionString =
            @"Server=ISMAEL\SQLEXPRESS2017;Database=NeptunoC;User Id=userTecsupC;Password=123456;TrustServerCertificate=True;";
        public MainWindow()
        {
            InitializeComponent();
            Cargar();
        }

        private void Cargar()
        {
            var data = new List<Cliente>();

            using (var con = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("dbo.USP_Clientes_Listar", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                using (var rd = cmd.ExecuteReader(CommandBehavior.CloseConnection))
                {
                    while (rd.Read())
                    {
                        data.Add(new Cliente
                        {
                            idCliente = rd["idCliente"] as string,
                            NombreCompañia = rd["NombreCompañia"] as string,
                            NombreContacto = rd["NombreContacto"] as string,
                            CargoContacto = rd["CargoContacto"] as string,
                            Direccion = rd["Direccion"] as string,
                            Ciudad = rd["Ciudad"] as string,
                            Pais = rd["Pais"] as string,
                            Telefono = rd["Telefono"] as string,
                            Fax = rd["Fax"] as string
                        });
                    }
                }
            }

            dgClientes.ItemsSource = data;
        }

        private void Refrescar_Click(object sender, RoutedEventArgs e) => Cargar();

        private void Nuevo_Click(object sender, RoutedEventArgs e)
        {
            var win = new RegistroClienteWindow(_connectionString);          // modo alta
            if (win.ShowDialog() == true) Cargar();
        }

        private void Editar_Click(object sender, RoutedEventArgs e)
        {
            var seleccionado = dgClientes.SelectedItem as Cliente;
            if (seleccionado == null)
            {
                MessageBox.Show("Selecciona un cliente.");
                return;
            }

            var win = new RegistroClienteWindow(_connectionString, seleccionado); // modo edición
            if (win.ShowDialog() == true) Cargar();
        }

        private void Eliminar_Click(object sender, RoutedEventArgs e)
        {
            var seleccionado = dgClientes.SelectedItem as Cliente;
            if (seleccionado == null)
            {
                MessageBox.Show("Selecciona un cliente.");
                return;
            }

            if (MessageBox.Show($"¿Eliminar {seleccionado.idCliente}?",
                                "Confirmar", MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;

            using (var con = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("dbo.USP_Clientes_Eliminar", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@idCliente", SqlDbType.VarChar, 5) { Value = seleccionado.idCliente });
                con.Open();
                cmd.ExecuteNonQuery(); // ExecuteNonQuery para eliminar
            }

            Cargar();
        }
    }
}
