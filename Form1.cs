using MySql.Data.MySqlClient;
using System.Data;
namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string conexao = "server=localhost;user=root; password =;database = escola";
            MySqlConnection con = new MySqlConnection(conexao);

            string sql = "INSERT INTO alunos (nome_aluno, email)" + "Values (@nome_aluno, @email)";

            MySqlCommand cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@nome_aluno", txtNome.Text);
            cmd.Parameters.AddWithValue("@email", txtEmail.Text);


            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Cadastro Feito com sucesso!");



        }



        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            void carregarAlunos()
            {
                string conexao = "server=localhost;user=root;password=;database=escola";
                MySqlConnection con = new MySqlConnection(conexao);

                try
                {
                    con.Open();

                    string sql = "SELECT * FROM alunos";

                    MySqlDataAdapter da = new MySqlDataAdapter(sql, con);

                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvAlunos.DataSource = dt;

                    con.Close();
                }
                catch (Exception erro)
                {
                    MessageBox.Show("Erro: " + erro.Message);
                }
            }
        }
    }
}