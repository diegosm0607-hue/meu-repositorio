using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaMecanica_MNR
{
    public partial class CadCliente : Form
    {
        public CadCliente()
        {
            InitializeComponent();
        }

        private void CadCliente_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                MessageBox.Show("O campo nome é obrigatório!", " Validação", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNome.Focus();
                return;
            }




            if (string.IsNullOrWhiteSpace(txtCodigo.Text))
            {
                MessageBox.Show("O campo nome é obrigatório!", " Validação", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtCodigo.Focus();
                return;
            }




            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                MessageBox.Show("O campo nome é obrigatório!", " Validação", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNome.Focus();
                return;
            }




            if (string.IsNullOrWhiteSpace(txtTelefone.Text))
            {
                MessageBox.Show("O campo nome é obrigatório!", " Validação", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTelefone.Focus();
                return;
            }





            if (string.IsNullOrWhiteSpace(txtCep.Text))
            {
                MessageBox.Show("O campo nome é obrigatório!", " Validação", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtCep.Focus();
                return;
            }



            if (string.IsNullOrWhiteSpace(txtRua.Text))
            {
                MessageBox.Show("O campo nome é obrigatório!", " Validação", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtRua.Focus();
                return;
            }



            if (string.IsNullOrWhiteSpace(txtN.Text))
            {
                MessageBox.Show("O campo nome é obrigatório!", " Validação", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtN.Focus();
                return;
            }




            if (string.IsNullOrWhiteSpace(txtComplemento.Text))
            {
                MessageBox.Show("O campo nome é obrigatório!", " Validação", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtComplemento.Focus();
                return;
            }




            if (string.IsNullOrWhiteSpace(txtBairro.Text))
            {
                MessageBox.Show("O campo nome é obrigatório!", " Validação", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtBairro.Focus();
                return;
            }




            if (string.IsNullOrWhiteSpace(txtCidade.Text))
            {
                MessageBox.Show("O campo nome é obrigatório!", " Validação", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtCidade.Focus();
                return;
            }




            if (string.IsNullOrWhiteSpace(txtPais.Text))
            {
                MessageBox.Show("O campo nome é obrigatório!", " Validação", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPais.Focus();
                return;
            }


            if (!btnMasculino.Checked && !btnFeminino.Checked && btnOutro.Checked)
            {
                MessageBox.Show("Selecione uma opção de gênero!", " Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
               
            }

            if (cbEstado.SelectedIndex == -1 || string.IsNullOrWhiteSpace(cbEstado.Text))
            {
                MessageBox.Show("selecione um estado", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
    }

}
