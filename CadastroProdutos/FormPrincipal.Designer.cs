namespace CadastroProdutos
{
    partial class FormPrincipal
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
            txtNome = new TextBox();
            txtCep = new TextBox();
            txtQuantidade = new TextBox();
            txtPreco = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtLogradouro = new TextBox();
            txtBairro = new TextBox();
            txtCidade = new TextBox();
            txtEstado = new TextBox();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            gridViewProduto = new DataGridView();
            btnBuscarCep = new Button();
            btnCadastrar = new Button();
            ((System.ComponentModel.ISupportInitialize)gridViewProduto).BeginInit();
            SuspendLayout();
            // 
            // txtNome
            // 
            txtNome.Location = new Point(274, 55);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(200, 39);
            txtNome.TabIndex = 0;
            // 
            // txtCep
            // 
            txtCep.Location = new Point(274, 331);
            txtCep.Name = "txtCep";
            txtCep.Size = new Size(200, 39);
            txtCep.TabIndex = 1;
            // 
            // txtQuantidade
            // 
            txtQuantidade.Location = new Point(274, 240);
            txtQuantidade.Name = "txtQuantidade";
            txtQuantidade.Size = new Size(200, 39);
            txtQuantidade.TabIndex = 2;
            // 
            // txtPreco
            // 
            txtPreco.Location = new Point(274, 152);
            txtPreco.Name = "txtPreco";
            txtPreco.Size = new Size(200, 39);
            txtPreco.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(128, 58);
            label1.Name = "label1";
            label1.Size = new Size(80, 32);
            label1.TabIndex = 4;
            label1.Text = "Nome";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(128, 152);
            label2.Name = "label2";
            label2.Size = new Size(73, 32);
            label2.TabIndex = 5;
            label2.Text = "Preço";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(105, 247);
            label3.Name = "label3";
            label3.Size = new Size(139, 32);
            label3.TabIndex = 6;
            label3.Text = "Quantidade";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(60, 338);
            label4.Name = "label4";
            label4.Size = new Size(184, 32);
            label4.TabIndex = 7;
            label4.Text = "Cep Fornecedor";
            // 
            // txtLogradouro
            // 
            txtLogradouro.Location = new Point(274, 423);
            txtLogradouro.Name = "txtLogradouro";
            txtLogradouro.ReadOnly = true;
            txtLogradouro.Size = new Size(200, 39);
            txtLogradouro.TabIndex = 8;
            // 
            // txtBairro
            // 
            txtBairro.Location = new Point(274, 510);
            txtBairro.Name = "txtBairro";
            txtBairro.ReadOnly = true;
            txtBairro.Size = new Size(200, 39);
            txtBairro.TabIndex = 9;
            // 
            // txtCidade
            // 
            txtCidade.Location = new Point(274, 600);
            txtCidade.Name = "txtCidade";
            txtCidade.ReadOnly = true;
            txtCidade.Size = new Size(200, 39);
            txtCidade.TabIndex = 10;
            // 
            // txtEstado
            // 
            txtEstado.Location = new Point(274, 688);
            txtEstado.Name = "txtEstado";
            txtEstado.ReadOnly = true;
            txtEstado.Size = new Size(200, 39);
            txtEstado.TabIndex = 11;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(94, 430);
            label5.Name = "label5";
            label5.Size = new Size(137, 32);
            label5.TabIndex = 12;
            label5.Text = "Logradouro";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(128, 517);
            label6.Name = "label6";
            label6.Size = new Size(76, 32);
            label6.TabIndex = 13;
            label6.Text = "Bairro";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(126, 607);
            label7.Name = "label7";
            label7.Size = new Size(88, 32);
            label7.TabIndex = 14;
            label7.Text = "Cidade";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(128, 695);
            label8.Name = "label8";
            label8.Size = new Size(84, 32);
            label8.TabIndex = 15;
            label8.Text = "Estado";
            // 
            // gridViewProduto
            // 
            gridViewProduto.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridViewProduto.Location = new Point(715, 107);
            gridViewProduto.Name = "gridViewProduto";
            gridViewProduto.RowHeadersWidth = 82;
            gridViewProduto.Size = new Size(785, 416);
            gridViewProduto.TabIndex = 16;
            // 
            // btnBuscarCep
            // 
            btnBuscarCep.Location = new Point(284, 769);
            btnBuscarCep.Name = "btnBuscarCep";
            btnBuscarCep.Size = new Size(150, 46);
            btnBuscarCep.TabIndex = 17;
            btnBuscarCep.Text = "Buscar CEP";
            btnBuscarCep.UseVisualStyleBackColor = true;
            btnBuscarCep.Click += btnBuscarCep_Click;
            // 
            // btnCadastrar
            // 
            btnCadastrar.Location = new Point(1048, 561);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(150, 46);
            btnCadastrar.TabIndex = 18;
            btnCadastrar.Text = "Cadastrar Produto";
            btnCadastrar.UseVisualStyleBackColor = true;
            btnCadastrar.Click += btnCadastrar_Click;
            // 
            // FormPrincipal
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1546, 872);
            Controls.Add(btnCadastrar);
            Controls.Add(btnBuscarCep);
            Controls.Add(gridViewProduto);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(txtEstado);
            Controls.Add(txtCidade);
            Controls.Add(txtBairro);
            Controls.Add(txtLogradouro);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtPreco);
            Controls.Add(txtQuantidade);
            Controls.Add(txtCep);
            Controls.Add(txtNome);
            Name = "FormPrincipal";
            Text = "Form1";
            Load += FormPrincipal_Load;
            ((System.ComponentModel.ISupportInitialize)gridViewProduto).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNome;
        private TextBox txtCep;
        private TextBox txtQuantidade;
        private TextBox txtPreco;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtLogradouro;
        private TextBox txtBairro;
        private TextBox txtCidade;
        private TextBox txtEstado;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private DataGridView gridViewProduto;
        private Button btnBuscarCep;
        private Button btnCadastrar;
    }
}
