using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace HoopManager
{
    public partial class Form9 : Form
    {
        string connection = "Server=localhost;Database=gestion_basket;Uid=root;Pwd=;";
        int idSel = 0;
        int idUsuarioLogueado;
        public Form9(int idAdminActual)
        {
            InitializeComponent();
            idUsuarioLogueado = idAdminActual;
            CargarEquipos();
            CargarUsuarios();
            cmbRol.Items.Add("admin");
            cmbRol.Items.Add("entrenador");
        }

        private void Form9_Load(object sender, EventArgs e)
        {

        }

        private void CargarUsuarios()
        {
            using (MySqlConnection conn = new MySqlConnection(connection))
            {
                string sql = "SELECT u.id, u.nombre_usuario, u.password, u.nombre_completo, u.rol, e.nombre AS Equipo FROM usuarios u LEFT JOIN equipos e ON u.id_equipo = e.id";
                MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvUsuarios.DataSource = dt;
                dgvUsuarios.Columns["id"].Visible = false;
            }
        }

        private void CargarEquipos()
        {
            using (MySqlConnection conn = new MySqlConnection(connection))
            {
                MySqlDataAdapter da = new MySqlDataAdapter("SELECT id, nombre FROM equipos", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbEquipo.DataSource = dt;
                cmbEquipo.DisplayMember = "nombre"; cmbEquipo.ValueMember = "id";
                cmbEquipo.SelectedIndex = -1;
            }
        }

       

        
        private void dgvUsuarios_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvUsuarios.Rows[e.RowIndex];

                idSel = Convert.ToInt32(fila.Cells["id"].Value);

                txtUsuario.Text = fila.Cells["nombre_usuario"].Value.ToString();
                txtPassword.Text = fila.Cells["password"].Value.ToString();
                txtNombreCompleto.Text = fila.Cells["nombre_completo"].Value.ToString();
                cmbRol.Text = fila.Cells["rol"].Value.ToString();
                cmbEquipo.Text = fila.Cells["Equipo"].Value.ToString();


                btnEliminar.BackColor = Color.LightCoral;
            }
        }

        private void Limpiar() { idSel = 0; Controls.OfType<TextBox>().ToList().ForEach(t => t.Clear()); CargarUsuarios(); }

        private void btnGuardar_Click_1(object sender, EventArgs e)
        {
            
            if (string.IsNullOrWhiteSpace(txtUsuario.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text) ||
                string.IsNullOrWhiteSpace(txtNombreCompleto.Text) ||
                string.IsNullOrWhiteSpace(cmbRol.Text))
            {
                MessageBox.Show("¡Ojo! Tienes que rellenar el Usuario, la Contraseña, el Nombre y elegir un Rol antes de guardar.", "Campos vacíos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(connection))
            {
                try
                {
                    conn.Open();

                    if (idSel == 0)
                    {
                        string checkSql = "SELECT COUNT(*) FROM usuarios WHERE nombre_usuario = @u";
                        MySqlCommand checkCmd = new MySqlCommand(checkSql, conn);
                        checkCmd.Parameters.AddWithValue("@u", txtUsuario.Text);
                        int existe = Convert.ToInt32(checkCmd.ExecuteScalar());

                        if (existe > 0)
                        {
                            MessageBox.Show("¡Error! El nombre de usuario '" + txtUsuario.Text + "' ya está en uso. Elige otro.", "Usuario duplicado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }

                    string sql = (idSel == 0)
                        ? "INSERT INTO usuarios (nombre_usuario, password, nombre_completo, rol, id_equipo) VALUES (@u, @p, @n, @r, @e)"
                        : "UPDATE usuarios SET nombre_usuario=@u, password=@p, nombre_completo=@n, rol=@r, id_equipo=@e WHERE id=@id";

                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@u", txtUsuario.Text);
                    cmd.Parameters.AddWithValue("@p", txtPassword.Text);
                    cmd.Parameters.AddWithValue("@n", txtNombreCompleto.Text);
                    cmd.Parameters.AddWithValue("@r", cmbRol.Text);

                    object idEq = (cmbRol.Text == "admin" || cmbEquipo.SelectedValue == null) ? DBNull.Value : cmbEquipo.SelectedValue;
                    cmd.Parameters.AddWithValue("@e", idEq);

                    if (idSel != 0) cmd.Parameters.AddWithValue("@id", idSel);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Usuario guardado con éxito.", "Guardado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Limpiar();

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error inesperado: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnEliminar_Click_1(object sender, EventArgs e)
        {
            if (idSel == 0)
            {
                MessageBox.Show("Por favor, selecciona primero un usuario de la tabla haciendo clic en su fila.");
                return;
            }

            if (idSel == idUsuarioLogueado)
            {
                MessageBox.Show("Por seguridad, no puedes eliminar tu propia cuenta de administrador mientras tienes la sesión iniciada.", "Acción denegada", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            DialogResult confirm = MessageBox.Show("¿Seguro que quieres borrar este usuario?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    using (MySqlConnection conn = new MySqlConnection(connection))
                    {
                        conn.Open();
                        string sql = "DELETE FROM usuarios WHERE id = @id";
                        MySqlCommand cmd = new MySqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@id", idSel);

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Usuario eliminado con éxito.");
                    btnEliminar.BackColor = DefaultBackColor;
                    Limpiar();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("No se pudo eliminar: " + ex.Message);
                }
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void dgvUsuarios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvUsuarios.Rows[e.RowIndex];

                if (fila.IsNewRow || fila.Cells["id"].Value == DBNull.Value)
                {
                    return;
                }

                idSel = Convert.ToInt32(fila.Cells["id"].Value);

                txtUsuario.Text = fila.Cells["nombre_usuario"].Value.ToString();
                txtPassword.Text = fila.Cells["password"].Value.ToString();
                txtNombreCompleto.Text = fila.Cells["nombre_completo"].Value.ToString();
                cmbRol.Text = fila.Cells["rol"].Value.ToString();

                string nombreEquipo = fila.Cells["Equipo"].Value.ToString();
                if (string.IsNullOrEmpty(nombreEquipo))
                {
                    cmbEquipo.SelectedIndex = -1;
                }
                else
                {
                    cmbEquipo.Text = nombreEquipo;
                }
            }
        }

        private void cmbRol_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtBusqueda_TextChanged(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = (DataTable)dgvUsuarios.DataSource;
                if (dt != null)
                {
                    dt.DefaultView.RowFilter = string.Format("nombre_usuario LIKE '%{0}%'", txtBusqueda.Text.Replace("'", "''"));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al filtrar: " + ex.Message);
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}
