using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows;

namespace WpfApp1
{
    public partial class RegistroClienteWindow : Window
    {
        private readonly string _cn;
        private readonly bool _editando;

        // ALTA
        public RegistroClienteWindow(string connectionString)
        {
            InitializeComponent();
            _cn = connectionString;
            _editando = false;
            Title = "Registrar Cliente";
        }

        // EDICIÓN
        public RegistroClienteWindow(string connectionString, Cliente existente)
            : this(connectionString)
        {
            _editando = true;
            Title = "Editar Cliente";

            txtId.Text = existente.idCliente;
            txtId.IsReadOnly = true; // PK no editable
            txtCompania.Text = existente.NombreCompañia;
            txtNombre.Text = existente.NombreContacto;
            txtCargo.Text = existente.CargoContacto;
            txtCiudad.Text = existente.Ciudad;
            txtPais.Text = existente.Pais;
            txtTelefono.Text = existente.Telefono;
            // agrega resto si los tienes en el XAML
        }

        private void Guardar_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text) || string.IsNullOrWhiteSpace(txtCompania.Text))
            {
                MessageBox.Show("Id y Compañía son obligatorios.");
                return;
            }

            try
            {
                using (var con = new SqlConnection(_cn))
                using (var cmd = new SqlCommand(_editando ? "dbo.USP_Clientes_Actualizar"
                                                          : "dbo.USP_Clientes_Insertar", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // nombres EXACTOS como en la tabla/SP (incluye la ñ)
                    cmd.Parameters.Add(new SqlParameter("@idCliente", SqlDbType.VarChar, 5) { Value = txtId.Text.Trim() });
                    cmd.Parameters.Add(new SqlParameter("@NombreCompañia", SqlDbType.VarChar, 100) { Value = txtCompania.Text.Trim() });
                    cmd.Parameters.Add(new SqlParameter("@NombreContacto", SqlDbType.VarChar, 100) { Value = (object)NullIfEmpty(txtNombre.Text) ?? DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@CargoContacto", SqlDbType.VarChar, 100) { Value = (object)NullIfEmpty(txtCargo.Text) ?? DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@Direccion", SqlDbType.VarChar, 100) { Value = DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@Ciudad", SqlDbType.VarChar, 100) { Value = (object)NullIfEmpty(txtCiudad.Text) ?? DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@Region", SqlDbType.VarChar, 100) { Value = DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@CodPostal", SqlDbType.VarChar, 100) { Value = DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@Pais", SqlDbType.VarChar, 100) { Value = (object)NullIfEmpty(txtPais.Text) ?? DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@Telefono", SqlDbType.VarChar, 30) { Value = (object)NullIfEmpty(txtTelefono.Text) ?? DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@Fax", SqlDbType.VarChar, 30) { Value = DBNull.Value });

                    con.Open();
                    int filas = cmd.ExecuteNonQuery(); // ExecuteNonQuery para Insert/Update

                    if (filas > 0)
                    {
                        DialogResult = true;
                        Close();
                    }
                    else
                    {
                        MessageBox.Show("No se afectó ningún registro.");
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error SQL: " + ex.Message);
            }
        }

        private static string NullIfEmpty(string s)
        {
            var t = (s ?? string.Empty).Trim();
            return t.Length == 0 ? null : t;
        }
    }
}
