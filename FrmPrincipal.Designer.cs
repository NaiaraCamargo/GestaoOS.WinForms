namespace GestaoOS.WinForms
{
    partial class FrmPrincipal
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
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.grpCadastros = new System.Windows.Forms.GroupBox();
            this.btnServicos = new System.Windows.Forms.Button();
            this.btnClientes = new System.Windows.Forms.Button();
            this.grpOperacoes = new System.Windows.Forms.GroupBox();
            this.btnOrdensServico = new System.Windows.Forms.Button();
            this.grpRelatorios = new System.Windows.Forms.GroupBox();
            this.btnRelatorioOS = new System.Windows.Forms.Button();
            this.btnSair = new System.Windows.Forms.Button();
            this.grpCadastros.SuspendLayout();
            this.grpOperacoes.SuspendLayout();
            this.grpRelatorios.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Location = new System.Drawing.Point(176, 55);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(202, 13);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Sistema de Gestão de Ordens de Serviço";
            this.lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Location = new System.Drawing.Point(224, 77);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(246, 13);
            this.lblSubtitulo.TabIndex = 1;
            this.lblSubtitulo.Text = "Controle financeiro, auditoria e relatórios gerenciais";
            this.lblSubtitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpCadastros
            // 
            this.grpCadastros.Controls.Add(this.btnServicos);
            this.grpCadastros.Controls.Add(this.btnClientes);
            this.grpCadastros.Location = new System.Drawing.Point(65, 133);
            this.grpCadastros.Name = "grpCadastros";
            this.grpCadastros.Size = new System.Drawing.Size(580, 105);
            this.grpCadastros.TabIndex = 2;
            this.grpCadastros.TabStop = false;
            this.grpCadastros.Text = "Cadastros";
            // 
            // btnServicos
            // 
            this.btnServicos.Location = new System.Drawing.Point(343, 35);
            this.btnServicos.Name = "btnServicos";
            this.btnServicos.Size = new System.Drawing.Size(160, 40);
            this.btnServicos.TabIndex = 1;
            this.btnServicos.Text = "SERVIÇOS";
            this.btnServicos.UseVisualStyleBackColor = true;
            this.btnServicos.Click += new System.EventHandler(this.btnServicos_Click);
            // 
            // btnClientes
            // 
            this.btnClientes.Location = new System.Drawing.Point(75, 35);
            this.btnClientes.Name = "btnClientes";
            this.btnClientes.Size = new System.Drawing.Size(160, 40);
            this.btnClientes.TabIndex = 0;
            this.btnClientes.Text = "CLIENTES";
            this.btnClientes.UseVisualStyleBackColor = true;
            this.btnClientes.Click += new System.EventHandler(this.btnClientes_Click);
            // 
            // grpOperacoes
            // 
            this.grpOperacoes.Controls.Add(this.btnOrdensServico);
            this.grpOperacoes.Location = new System.Drawing.Point(65, 252);
            this.grpOperacoes.Name = "grpOperacoes";
            this.grpOperacoes.Size = new System.Drawing.Size(580, 105);
            this.grpOperacoes.TabIndex = 3;
            this.grpOperacoes.TabStop = false;
            this.grpOperacoes.Text = "Operações";
            // 
            // btnOrdensServico
            // 
            this.btnOrdensServico.Location = new System.Drawing.Point(171, 38);
            this.btnOrdensServico.Name = "btnOrdensServico";
            this.btnOrdensServico.Size = new System.Drawing.Size(220, 40);
            this.btnOrdensServico.TabIndex = 0;
            this.btnOrdensServico.Text = "ORDENS DE SERVIÇO";
            this.btnOrdensServico.UseVisualStyleBackColor = true;
            this.btnOrdensServico.Click += new System.EventHandler(this.btnOrdensServico_Click);
            // 
            // grpRelatorios
            // 
            this.grpRelatorios.Controls.Add(this.btnRelatorioOS);
            this.grpRelatorios.Location = new System.Drawing.Point(65, 368);
            this.grpRelatorios.Name = "grpRelatorios";
            this.grpRelatorios.Size = new System.Drawing.Size(580, 105);
            this.grpRelatorios.TabIndex = 4;
            this.grpRelatorios.TabStop = false;
            this.grpRelatorios.Text = "Relatórios";
            // 
            // btnRelatorioOS
            // 
            this.btnRelatorioOS.Location = new System.Drawing.Point(171, 34);
            this.btnRelatorioOS.Name = "btnRelatorioOS";
            this.btnRelatorioOS.Size = new System.Drawing.Size(220, 40);
            this.btnRelatorioOS.TabIndex = 0;
            this.btnRelatorioOS.Text = "RELATÓRIO DE OS";
            this.btnRelatorioOS.UseVisualStyleBackColor = true;
            this.btnRelatorioOS.Click += new System.EventHandler(this.btnRelatorioOS_Click);
            // 
            // btnSair
            // 
            this.btnSair.Location = new System.Drawing.Point(551, 513);
            this.btnSair.Name = "btnSair";
            this.btnSair.Size = new System.Drawing.Size(120, 38);
            this.btnSair.TabIndex = 5;
            this.btnSair.Text = "Sair";
            this.btnSair.UseVisualStyleBackColor = true;
            this.btnSair.Click += new System.EventHandler(this.btnSair_Click);
            // 
            // FrmPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(720, 584);
            this.Controls.Add(this.btnSair);
            this.Controls.Add(this.grpRelatorios);
            this.Controls.Add(this.grpOperacoes);
            this.Controls.Add(this.grpCadastros);
            this.Controls.Add(this.lblSubtitulo);
            this.Controls.Add(this.lblTitulo);
            this.Name = "FrmPrincipal";
            this.Text = "Gestão de Ordens de Serviço";
            this.Load += new System.EventHandler(this.FrmPrincipal_Load);
            this.grpCadastros.ResumeLayout(false);
            this.grpOperacoes.ResumeLayout(false);
            this.grpRelatorios.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.GroupBox grpCadastros;
        private System.Windows.Forms.Button btnServicos;
        private System.Windows.Forms.Button btnClientes;
        private System.Windows.Forms.GroupBox grpOperacoes;
        private System.Windows.Forms.Button btnOrdensServico;
        private System.Windows.Forms.GroupBox grpRelatorios;
        private System.Windows.Forms.Button btnRelatorioOS;
        private System.Windows.Forms.Button btnSair;
    }
}

