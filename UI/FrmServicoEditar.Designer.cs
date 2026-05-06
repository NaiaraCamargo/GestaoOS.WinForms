namespace GestaoOS.WinForms.UI
{
    partial class FrmServicoEditar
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
            this.grpDadosServico = new System.Windows.Forms.GroupBox();
            this.txtId = new System.Windows.Forms.TextBox();
            this.txtPercentualImposto = new System.Windows.Forms.TextBox();
            this.txtValorBase = new System.Windows.Forms.TextBox();
            this.txtNome = new System.Windows.Forms.TextBox();
            this.chkAtivo = new System.Windows.Forms.CheckBox();
            this.lblPercentualImposto = new System.Windows.Forms.Label();
            this.lblValorBase = new System.Windows.Forms.Label();
            this.lblNome = new System.Windows.Forms.Label();
            this.btnSalvar = new System.Windows.Forms.Button();
            this.btnFechar = new System.Windows.Forms.Button();
            this.grpDadosServico.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpDadosServico
            // 
            this.grpDadosServico.Controls.Add(this.txtId);
            this.grpDadosServico.Controls.Add(this.txtPercentualImposto);
            this.grpDadosServico.Controls.Add(this.txtValorBase);
            this.grpDadosServico.Controls.Add(this.txtNome);
            this.grpDadosServico.Controls.Add(this.chkAtivo);
            this.grpDadosServico.Controls.Add(this.lblPercentualImposto);
            this.grpDadosServico.Controls.Add(this.lblValorBase);
            this.grpDadosServico.Controls.Add(this.lblNome);
            this.grpDadosServico.Location = new System.Drawing.Point(29, 25);
            this.grpDadosServico.Name = "grpDadosServico";
            this.grpDadosServico.Size = new System.Drawing.Size(364, 161);
            this.grpDadosServico.TabIndex = 0;
            this.grpDadosServico.TabStop = false;
            this.grpDadosServico.Text = "Dados do Serviço";
            // 
            // txtId
            // 
            this.txtId.Location = new System.Drawing.Point(337, 19);
            this.txtId.Name = "txtId";
            this.txtId.Size = new System.Drawing.Size(10, 20);
            this.txtId.TabIndex = 7;
            this.txtId.Visible = false;
            // 
            // txtPercentualImposto
            // 
            this.txtPercentualImposto.Location = new System.Drawing.Point(119, 83);
            this.txtPercentualImposto.Name = "txtPercentualImposto";
            this.txtPercentualImposto.Size = new System.Drawing.Size(100, 20);
            this.txtPercentualImposto.TabIndex = 6;
            // 
            // txtValorBase
            // 
            this.txtValorBase.Location = new System.Drawing.Point(78, 55);
            this.txtValorBase.Name = "txtValorBase";
            this.txtValorBase.Size = new System.Drawing.Size(100, 20);
            this.txtValorBase.TabIndex = 5;
            // 
            // txtNome
            // 
            this.txtNome.Location = new System.Drawing.Point(56, 24);
            this.txtNome.Name = "txtNome";
            this.txtNome.Size = new System.Drawing.Size(225, 20);
            this.txtNome.TabIndex = 4;
            // 
            // chkAtivo
            // 
            this.chkAtivo.AutoSize = true;
            this.chkAtivo.Location = new System.Drawing.Point(12, 116);
            this.chkAtivo.Name = "chkAtivo";
            this.chkAtivo.Size = new System.Drawing.Size(50, 17);
            this.chkAtivo.TabIndex = 3;
            this.chkAtivo.Text = "Ativo";
            this.chkAtivo.UseVisualStyleBackColor = true;
            // 
            // lblPercentualImposto
            // 
            this.lblPercentualImposto.AutoSize = true;
            this.lblPercentualImposto.Location = new System.Drawing.Point(12, 86);
            this.lblPercentualImposto.Name = "lblPercentualImposto";
            this.lblPercentualImposto.Size = new System.Drawing.Size(101, 13);
            this.lblPercentualImposto.TabIndex = 2;
            this.lblPercentualImposto.Text = "Percentual Imposto:";
            // 
            // lblValorBase
            // 
            this.lblValorBase.AutoSize = true;
            this.lblValorBase.Location = new System.Drawing.Point(12, 58);
            this.lblValorBase.Name = "lblValorBase";
            this.lblValorBase.Size = new System.Drawing.Size(61, 13);
            this.lblValorBase.TabIndex = 1;
            this.lblValorBase.Text = "Valor Base:";
            // 
            // lblNome
            // 
            this.lblNome.AutoSize = true;
            this.lblNome.Location = new System.Drawing.Point(12, 27);
            this.lblNome.Name = "lblNome";
            this.lblNome.Size = new System.Drawing.Size(38, 13);
            this.lblNome.TabIndex = 0;
            this.lblNome.Text = "Nome:";
            // 
            // btnSalvar
            // 
            this.btnSalvar.Location = new System.Drawing.Point(208, 201);
            this.btnSalvar.Name = "btnSalvar";
            this.btnSalvar.Size = new System.Drawing.Size(85, 23);
            this.btnSalvar.TabIndex = 2;
            this.btnSalvar.Text = "SALVAR";
            this.btnSalvar.UseVisualStyleBackColor = true;
            this.btnSalvar.Click += new System.EventHandler(this.btnSalvar_Click);
            // 
            // btnFechar
            // 
            this.btnFechar.Location = new System.Drawing.Point(308, 201);
            this.btnFechar.Name = "btnFechar";
            this.btnFechar.Size = new System.Drawing.Size(85, 23);
            this.btnFechar.TabIndex = 6;
            this.btnFechar.Text = "FECHAR";
            this.btnFechar.UseVisualStyleBackColor = true;
            this.btnFechar.Click += new System.EventHandler(this.btnFechar_Click);
            // 
            // FrmServicoEditar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(424, 258);
            this.Controls.Add(this.btnFechar);
            this.Controls.Add(this.btnSalvar);
            this.Controls.Add(this.grpDadosServico);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MinimizeBox = false;
            this.Name = "FrmServicoEditar";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cadastro de Serviços";
            this.Load += new System.EventHandler(this.FrmServicoEditar_Load);
            this.grpDadosServico.ResumeLayout(false);
            this.grpDadosServico.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpDadosServico;
        private System.Windows.Forms.TextBox txtPercentualImposto;
        private System.Windows.Forms.TextBox txtValorBase;
        private System.Windows.Forms.TextBox txtNome;
        private System.Windows.Forms.CheckBox chkAtivo;
        private System.Windows.Forms.Label lblPercentualImposto;
        private System.Windows.Forms.Label lblValorBase;
        private System.Windows.Forms.Label lblNome;
        private System.Windows.Forms.Button btnSalvar;
        private System.Windows.Forms.Button btnFechar;
        private System.Windows.Forms.TextBox txtId;
    }
}