namespace sistemaMecanica_DPL
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtLogin2 = new Label();
            txtSenha2 = new Label();
            txtLogin = new TextBox();
            txtSenha = new TextBox();
            btnEntrar = new Button();
            SuspendLayout();
            // 
            // txtLogin2
            // 
            txtLogin2.AutoSize = true;
            txtLogin2.FlatStyle = FlatStyle.System;
            txtLogin2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            txtLogin2.Location = new Point(316, 63);
            txtLogin2.Name = "txtLogin2";
            txtLogin2.Size = new Size(57, 21);
            txtLogin2.TabIndex = 0;
            txtLogin2.Text = "Login:";
            // 
            // txtSenha2
            // 
            txtSenha2.AutoSize = true;
            txtSenha2.FlatStyle = FlatStyle.System;
            txtSenha2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            txtSenha2.Location = new Point(316, 111);
            txtSenha2.Name = "txtSenha2";
            txtSenha2.Size = new Size(61, 21);
            txtSenha2.TabIndex = 1;
            txtSenha2.Text = "Senha:";
            // 
            // txtLogin
            // 
            txtLogin.Location = new Point(379, 61);
            txtLogin.Name = "txtLogin";
            txtLogin.Size = new Size(148, 23);
            txtLogin.TabIndex = 2;
            txtLogin.Text = "Touro Mecanico";
            txtLogin.TextChanged += txtLogin_TextChanged_1;
            // 
            // txtSenha
            // 
            txtSenha.Location = new Point(379, 109);
            txtSenha.Name = "txtSenha";
            txtSenha.Size = new Size(148, 23);
            txtSenha.TabIndex = 3;
            txtSenha.Text = "144";
            // 
            // btnEntrar
            // 
            btnEntrar.Location = new Point(408, 158);
            btnEntrar.Name = "btnEntrar";
            btnEntrar.Size = new Size(73, 34);
            btnEntrar.TabIndex = 4;
            btnEntrar.Text = "Entrar";
            btnEntrar.UseVisualStyleBackColor = true;
            btnEntrar.Click += btnEntrar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightGreen;
            BackgroundImage = Properties.Resources.Touro;
            ClientSize = new Size(800, 403);
            Controls.Add(btnEntrar);
            Controls.Add(txtSenha);
            Controls.Add(txtLogin);
            Controls.Add(txtSenha2);
            Controls.Add(txtLogin2);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label txtLogin2;
        private Label txtSenha2;
        private TextBox txtLogin;
        private TextBox txtSenha;
        private Button btnEntrar;
    }
}
