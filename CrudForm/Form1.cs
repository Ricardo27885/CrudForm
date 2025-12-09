using CrudForm.DBcontext;
using Dapper;

namespace CrudForm;

public partial class Form1 : Form
{
    private readonly DbContext _context;
    public Form1(DbContext context)
    {
        InitializeComponent();
        txtID.Enabled = false;
        _context = context;

    }
    private void Form1_Load(object sender, EventArgs e)
    {
        Loadata();
    }

    private void btnGuardar_Click(object sender, EventArgs e)
    {

        if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtEmail.Text))
        {
            MessageBox.Show("Por favor, complete todos los campos.");
            return;
        }

        if (string.IsNullOrWhiteSpace(txtID.Text))
        {

            var sql = @"INSERT INTO Clientes (Nombre, Email, Pais) VALUES (@Nombre, @Email, @Pais);";
            var cliente = new Models.Cliente
            {
                Nombre = txtNombre.Text,
                Email = txtEmail.Text,
                Pais = txtPais.Text
            };

            using var conn = _context.CreateConnection();
            var save = conn.Execute(sql, cliente);
            MessageBox.Show("Cliente guardado con éxito.");
            Loadata();
            ClearFields();



        }
        else
        {

            var sql = @"UPDATE Clientes SET Nombre = @Nombre, Email = @Email, Pais = @Pais WHERE IdCliente = @IdCliente;";
            var cliente = new Models.Cliente
            {
                IdCliente = int.Parse(txtID.Text),
                Nombre = txtNombre.Text,
                Email = txtEmail.Text,
                Pais = txtPais.Text
            };

            using var conn = _context.CreateConnection();
            var update = conn.Execute(sql, cliente);
            Loadata();
            ClearFields();
        }
    }

    void Loadata()
    {
        var sql = "SELECT * FROM Clientes;";
        using var conn = _context.CreateConnection();
        var clientes = conn.Query<Models.Cliente>(sql).ToList();
        dgvLista.DataSource = clientes;
    }

    private void dgvLista_DoubleClick(object sender, EventArgs e)
    {

        if (dgvLista.CurrentRow.Index != 1)
        {
            Models.Cliente cliente = (Models.Cliente)dgvLista.CurrentRow.DataBoundItem;
            txtID.Text = cliente.IdCliente.ToString();
            txtNombre.Text = cliente.Nombre;
            txtEmail.Text = cliente.Email;
            txtPais.Text = cliente.Pais;
            btnGuardar.Text = "Actualizar";
        }
     
    }

    private void btnEliminar_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(txtID.Text))
        {
            MessageBox.Show("Seleccione algo para eliminar");
            return;
        }

        var sql = "DELETE FROM Clientes WHERE IdCliente = @IdCliente;";
        using var conn = _context.CreateConnection();
        var delete = conn.Execute(sql, new { IdCliente = int.Parse(txtID.Text) });
        Loadata();
        ClearFields();
    }

    private void btnCancelar_Click(object sender, EventArgs e)
    {
        ClearFields();
    }

    void ClearFields()
    {
        txtID.Clear();
        txtNombre.Clear();
        txtEmail.Clear();
        txtPais.Clear();
        btnGuardar.Text = "Guardar";
    }
}
