namespace WinFormsApp1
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
            btnCadastro = new Button();
            txtEmail = new TextBox();
            txtNome = new TextBox();
            Aluno = new Label();
            label2 = new Label();
            label3 = new Label();
            txtCurso = new TextBox();
            dgvAlunos = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvAlunos).BeginInit();
            SuspendLayout();
            // 
            // btnCadastro
            // 
            btnCadastro.AccessibleName = "btnCadastro";
            btnCadastro.Location = new Point(43, 169);
            btnCadastro.Name = "btnCadastro";
            btnCadastro.Size = new Size(75, 23);
            btnCadastro.TabIndex = 0;
            btnCadastro.Text = "Cadastrar";
            btnCadastro.UseVisualStyleBackColor = true;
            btnCadastro.Click += button1_Click;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(112, 71);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(100, 23);
            txtEmail.TabIndex = 1;
            // 
            // txtNome
            // 
            txtNome.Location = new Point(112, 23);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(100, 23);
            txtNome.TabIndex = 2;
            // 
            // Aluno
            // 
            Aluno.AccessibleName = "lblAluno";
            Aluno.AutoSize = true;
            Aluno.Location = new Point(12, 79);
            Aluno.Name = "Aluno";
            Aluno.Size = new Size(41, 15);
            Aluno.TabIndex = 3;
            Aluno.Text = "E-mail";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 31);
            label2.Name = "label2";
            label2.Size = new Size(92, 15);
            label2.TabIndex = 4;
            label2.Text = "Nome do Aluno";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 120);
            label3.Name = "label3";
            label3.Size = new Size(38, 15);
            label3.TabIndex = 5;
            label3.Text = "Curso";
            // 
            // txtCurso
            // 
            txtCurso.Location = new Point(112, 112);
            txtCurso.Name = "txtCurso";
            txtCurso.Size = new Size(100, 23);
            txtCurso.TabIndex = 6;
            // 
            // dgvAlunos
            // 
            dgvAlunos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAlunos.Location = new Point(-9, 218);
            dgvAlunos.Name = "dgvAlunos";
            dgvAlunos.Size = new Size(736, 153);
            dgvAlunos.TabIndex = 7;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvAlunos);
            Controls.Add(txtCurso);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(Aluno);
            Controls.Add(txtNome);
            Controls.Add(txtEmail);
            Controls.Add(btnCadastro);
            Name = "Form1";
            Text = "C";
            ((System.ComponentModel.ISupportInitialize)dgvAlunos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCadastro;
        private TextBox txtEmail;
        private TextBox txtNome;
        private Label Aluno;
        private Label label2;
        private Label label3;
        private TextBox txtCurso;
        private DataGridView dgvAlunos;
    }
}
