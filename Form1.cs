namespace sistemaMecanica_DPL
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {



        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            if (txtLogin.Text == "Touro Mecanico" && txtSenha.Text == "144")
            {
                Telainicial menu = new Telainicial();
                menu.ShowDialog();

                this.Hide();

            }
        }

        private void txtLogin_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtLogin_TextChanged_1(object sender, EventArgs e)
        {

        }
    }
}
