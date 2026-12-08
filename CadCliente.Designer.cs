namespace SistemaMecanica_MNR
{
    partial class CadCliente
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CadCliente));
            label1 = new Label();
            txtCodigo = new TextBox();
            btnMasculino = new RadioButton();
            cbEstado = new ComboBox();
            txtNome = new TextBox();
            label2 = new Label();
            label3 = new Label();
            dtpData = new DateTimePicker();
            txtTelefone = new TextBox();
            label4 = new Label();
            txtEmail = new TextBox();
            label5 = new Label();
            label6 = new Label();
            btnFeminino = new RadioButton();
            label7 = new Label();
            txtCep = new TextBox();
            txtRua = new TextBox();
            label8 = new Label();
            txtN = new TextBox();
            label9 = new Label();
            txtBairro = new TextBox();
            label10 = new Label();
            txtCidade = new TextBox();
            label11 = new Label();
            label12 = new Label();
            txtPais = new TextBox();
            label13 = new Label();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            btnOutro = new RadioButton();
            label14 = new Label();
            txtComplemento = new TextBox();
            label15 = new Label();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(22, 86);
            label1.Name = "label1";
            label1.Size = new Size(49, 15);
            label1.TabIndex = 0;
            label1.Text = "Código:";
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(77, 83);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(100, 23);
            txtCodigo.TabIndex = 1;
            txtCodigo.TextChanged += txtCodigo_TextChanged;
            // 
            // btnMasculino
            // 
            btnMasculino.AutoSize = true;
            btnMasculino.Location = new Point(74, 230);
            btnMasculino.Name = "btnMasculino";
            btnMasculino.Size = new Size(80, 19);
            btnMasculino.TabIndex = 2;
            btnMasculino.TabStop = true;
            btnMasculino.Text = "Masculino";
            btnMasculino.UseVisualStyleBackColor = true;
            // 
            // cbEstado
            // 
            cbEstado.FormattingEnabled = true;
            cbEstado.Items.AddRange(new object[] { "Acre", "", "Alagoas", "", "Amapá", "", "Amazonas", "", "Bahia", "", "Ceará", "", "Distrito Federal", "", "Espírito Santo", "", "Goiás", "", "Maranhão", "", "Mato Grosso", "", "Mato Grosso do Sul", "", "Minas Gerais", "", "Pará", "", "Paraíba", "", "Paraná", "", "Pernambuco", "", "Piauí", "", "Rio de Janeiro", "", "Rio Grande do Norte", "", "Rio Grande do Sul", "", "Rondônia", "", "Roraima", "", "Santa Catarina", "", "São Paulo", "", "Sergipe", "", "Tocantins" });
            cbEstado.Location = new Point(517, 231);
            cbEstado.Name = "cbEstado";
            cbEstado.Size = new Size(115, 23);
            cbEstado.TabIndex = 3;
            // 
            // txtNome
            // 
            txtNome.Location = new Point(71, 112);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(371, 23);
            txtNome.TabIndex = 5;
            txtNome.TextChanged += txtNome_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(22, 115);
            label2.Name = "label2";
            label2.Size = new Size(43, 15);
            label2.TabIndex = 4;
            label2.Text = "Nome:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(22, 147);
            label3.Name = "label3";
            label3.Size = new Size(115, 15);
            label3.TabIndex = 6;
            label3.Text = "Data de nascimento:";
            // 
            // dtpData
            // 
            dtpData.Location = new Point(142, 142);
            dtpData.Name = "dtpData";
            dtpData.Size = new Size(200, 23);
            dtpData.TabIndex = 7;
            // 
            // txtTelefone
            // 
            txtTelefone.Location = new Point(83, 170);
            txtTelefone.Name = "txtTelefone";
            txtTelefone.Size = new Size(100, 23);
            txtTelefone.TabIndex = 9;
            txtTelefone.TextChanged += txtTelefone_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(22, 173);
            label4.Name = "label4";
            label4.Size = new Size(55, 15);
            label4.TabIndex = 8;
            label4.Text = "Telefone:";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(72, 197);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(270, 23);
            txtEmail.TabIndex = 11;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(22, 202);
            label5.Name = "label5";
            label5.Size = new Size(44, 15);
            label5.TabIndex = 10;
            label5.Text = "E-mail:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(22, 232);
            label6.Name = "label6";
            label6.Size = new Size(48, 15);
            label6.TabIndex = 12;
            label6.Text = "Gênero:";
            // 
            // btnFeminino
            // 
            btnFeminino.AutoSize = true;
            btnFeminino.Location = new Point(74, 259);
            btnFeminino.Name = "btnFeminino";
            btnFeminino.Size = new Size(75, 19);
            btnFeminino.TabIndex = 13;
            btnFeminino.TabStop = true;
            btnFeminino.Text = "Feminino";
            btnFeminino.UseVisualStyleBackColor = true;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(473, 89);
            label7.Name = "label7";
            label7.Size = new Size(31, 15);
            label7.TabIndex = 14;
            label7.Text = "CEP:";
            // 
            // txtCep
            // 
            txtCep.Location = new Point(517, 86);
            txtCep.Name = "txtCep";
            txtCep.Size = new Size(100, 23);
            txtCep.TabIndex = 15;
            txtCep.TextChanged += txtCep_TextChanged;
            // 
            // txtRua
            // 
            txtRua.Location = new Point(516, 115);
            txtRua.Name = "txtRua";
            txtRua.Size = new Size(348, 23);
            txtRua.TabIndex = 17;
            txtRua.TextChanged += txtRua_TextChanged;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(472, 118);
            label8.Name = "label8";
            label8.Size = new Size(30, 15);
            label8.TabIndex = 16;
            label8.Text = "Rua:";
            // 
            // txtN
            // 
            txtN.Location = new Point(517, 144);
            txtN.Name = "txtN";
            txtN.Size = new Size(44, 23);
            txtN.TabIndex = 19;
            txtN.TextChanged += txtN_TextChanged;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(473, 147);
            label9.Name = "label9";
            label9.Size = new Size(24, 15);
            label9.TabIndex = 18;
            label9.Text = "Nº:";
            // 
            // txtBairro
            // 
            txtBairro.Location = new Point(516, 173);
            txtBairro.Name = "txtBairro";
            txtBairro.Size = new Size(167, 23);
            txtBairro.TabIndex = 21;
            txtBairro.TextChanged += txtBairro_TextChanged;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(472, 176);
            label10.Name = "label10";
            label10.Size = new Size(41, 15);
            label10.TabIndex = 20;
            label10.Text = "Bairro:";
            // 
            // txtCidade
            // 
            txtCidade.Location = new Point(517, 202);
            txtCidade.Name = "txtCidade";
            txtCidade.Size = new Size(221, 23);
            txtCidade.TabIndex = 23;
            txtCidade.TextChanged += txtCidade_TextChanged;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(464, 205);
            label11.Name = "label11";
            label11.Size = new Size(47, 15);
            label11.TabIndex = 22;
            label11.Text = "Cidade:";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(466, 234);
            label12.Name = "label12";
            label12.Size = new Size(45, 15);
            label12.TabIndex = 24;
            label12.Text = "Estado:";
            // 
            // txtPais
            // 
            txtPais.Location = new Point(517, 260);
            txtPais.Name = "txtPais";
            txtPais.Size = new Size(100, 23);
            txtPais.TabIndex = 26;
            txtPais.TextChanged += txtPais_TextChanged;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(473, 263);
            label13.Name = "label13";
            label13.Size = new Size(31, 15);
            label13.TabIndex = 25;
            label13.Text = "País:";
            // 
            // button1
            // 
            button1.BackColor = Color.PaleGreen;
            button1.Location = new Point(363, 334);
            button1.Name = "button1";
            button1.Size = new Size(134, 44);
            button1.TabIndex = 27;
            button1.Text = "Cadastrar";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.LightYellow;
            button2.Location = new Point(12, 334);
            button2.Name = "button2";
            button2.Size = new Size(134, 44);
            button2.TabIndex = 28;
            button2.Text = "Limpar";
            button2.UseVisualStyleBackColor = false;
            // 
            // button3
            // 
            button3.BackColor = Color.Salmon;
            button3.Location = new Point(730, 334);
            button3.Name = "button3";
            button3.Size = new Size(134, 44);
            button3.TabIndex = 29;
            button3.Text = "Cancelar";
            button3.UseVisualStyleBackColor = false;
            // 
            // btnOutro
            // 
            btnOutro.AutoSize = true;
            btnOutro.Location = new Point(74, 286);
            btnOutro.Name = "btnOutro";
            btnOutro.Size = new Size(56, 19);
            btnOutro.TabIndex = 30;
            btnOutro.TabStop = true;
            btnOutro.Text = "Outro";
            btnOutro.UseVisualStyleBackColor = true;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label14.Location = new Point(317, 9);
            label14.Name = "label14";
            label14.Size = new Size(244, 32);
            label14.TabIndex = 31;
            label14.Text = "Cadastro de clientes";
            // 
            // txtComplemento
            // 
            txtComplemento.Location = new Point(676, 145);
            txtComplemento.Name = "txtComplemento";
            txtComplemento.Size = new Size(188, 23);
            txtComplemento.TabIndex = 33;
            txtComplemento.TextChanged += txtComplemento_TextChanged;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(583, 147);
            label15.Name = "label15";
            label15.Size = new Size(87, 15);
            label15.TabIndex = 32;
            label15.Text = "Complemento:";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(709, 9);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(155, 92);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 34;
            pictureBox1.TabStop = false;
            // 
            // CadCliente
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Thistle;
            ClientSize = new Size(876, 386);
            Controls.Add(pictureBox1);
            Controls.Add(txtComplemento);
            Controls.Add(label15);
            Controls.Add(label14);
            Controls.Add(btnOutro);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(txtPais);
            Controls.Add(label13);
            Controls.Add(label12);
            Controls.Add(txtCidade);
            Controls.Add(label11);
            Controls.Add(txtBairro);
            Controls.Add(label10);
            Controls.Add(txtN);
            Controls.Add(label9);
            Controls.Add(txtRua);
            Controls.Add(label8);
            Controls.Add(txtCep);
            Controls.Add(label7);
            Controls.Add(btnFeminino);
            Controls.Add(label6);
            Controls.Add(txtEmail);
            Controls.Add(label5);
            Controls.Add(txtTelefone);
            Controls.Add(label4);
            Controls.Add(dtpData);
            Controls.Add(label3);
            Controls.Add(txtNome);
            Controls.Add(label2);
            Controls.Add(cbEstado);
            Controls.Add(btnMasculino);
            Controls.Add(txtCodigo);
            Controls.Add(label1);
            Name = "CadCliente";
            Text = "CadCliente";
            Load += CadCliente_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtCodigo;
        private RadioButton btnMasculino;
        private ComboBox cbEstado;
        private TextBox txtNome;
        private Label label2;
        private Label label3;
        private DateTimePicker dtpData;
        private TextBox txtTelefone;
        private Label label4;
        private TextBox txtEmail;
        private Label label5;
        private Label label6;
        private RadioButton btnFeminino;
        private Label label7;
        private TextBox txtCep;
        private TextBox txtRua;
        private Label label8;
        private TextBox txtN;
        private Label label9;
        private TextBox txtBairro;
        private Label label10;
        private TextBox txtCidade;
        private Label label11;
        private Label label12;
        private TextBox txtPais;
        private Label label13;
        private Button button1;
        private Button button2;
        private Button button3;
        private RadioButton btnOutro;
        private Label label14;
        private TextBox txtComplemento;
        private Label label15;
        private PictureBox pictureBox1;
    }
}