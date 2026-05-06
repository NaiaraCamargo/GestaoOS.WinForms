namespace GestaoOS.WinForms.UI
{
    partial class FrmOrdemServicoEditar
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
            this.grpDadosOS = new System.Windows.Forms.GroupBox();
            this.txtValorTotal = new System.Windows.Forms.TextBox();
            this.txtObservacao = new System.Windows.Forms.TextBox();
            this.cboStatus = new System.Windows.Forms.ComboBox();
            this.dtpDataConclusao = new System.Windows.Forms.DateTimePicker();
            this.dtpDataAbertura = new System.Windows.Forms.DateTimePicker();
            this.cboCliente = new System.Windows.Forms.ComboBox();
            this.txtVersao = new System.Windows.Forms.TextBox();
            this.lblVersao = new System.Windows.Forms.Label();
            this.lblValorTotal = new System.Windows.Forms.Label();
            this.lblObservacao = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblDataConclusao = new System.Windows.Forms.Label();
            this.lblDataAbertura = new System.Windows.Forms.Label();
            this.lblCliente = new System.Windows.Forms.Label();
            this.txtId = new System.Windows.Forms.TextBox();
            this.grpItens = new System.Windows.Forms.GroupBox();
            this.nudQuantidade = new System.Windows.Forms.NumericUpDown();
            this.txtValorTotalItem = new System.Windows.Forms.TextBox();
            this.txtPercentualImposto = new System.Windows.Forms.TextBox();
            this.txtValorUnitario = new System.Windows.Forms.TextBox();
            this.cboServico = new System.Windows.Forms.ComboBox();
            this.btnRemoverItem = new System.Windows.Forms.Button();
            this.btnAdicionarItem = new System.Windows.Forms.Button();
            this.dgvItens = new System.Windows.Forms.DataGridView();
            this.lblValorTotalItem = new System.Windows.Forms.Label();
            this.lblPercentualImposto = new System.Windows.Forms.Label();
            this.lblValorUnitario = new System.Windows.Forms.Label();
            this.lblQuantidade = new System.Windows.Forms.Label();
            this.lblServico = new System.Windows.Forms.Label();
            this.btnSalvar = new System.Windows.Forms.Button();
            this.btnFechar = new System.Windows.Forms.Button();
            this.grpDadosOS.SuspendLayout();
            this.grpItens.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantidade)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItens)).BeginInit();
            this.SuspendLayout();
            // 
            // grpDadosOS
            // 
            this.grpDadosOS.Controls.Add(this.txtValorTotal);
            this.grpDadosOS.Controls.Add(this.txtObservacao);
            this.grpDadosOS.Controls.Add(this.cboStatus);
            this.grpDadosOS.Controls.Add(this.dtpDataConclusao);
            this.grpDadosOS.Controls.Add(this.dtpDataAbertura);
            this.grpDadosOS.Controls.Add(this.cboCliente);
            this.grpDadosOS.Controls.Add(this.txtVersao);
            this.grpDadosOS.Controls.Add(this.lblVersao);
            this.grpDadosOS.Controls.Add(this.lblValorTotal);
            this.grpDadosOS.Controls.Add(this.lblObservacao);
            this.grpDadosOS.Controls.Add(this.lblStatus);
            this.grpDadosOS.Controls.Add(this.lblDataConclusao);
            this.grpDadosOS.Controls.Add(this.lblDataAbertura);
            this.grpDadosOS.Controls.Add(this.lblCliente);
            this.grpDadosOS.Controls.Add(this.txtId);
            this.grpDadosOS.Location = new System.Drawing.Point(67, 26);
            this.grpDadosOS.Name = "grpDadosOS";
            this.grpDadosOS.Size = new System.Drawing.Size(722, 229);
            this.grpDadosOS.TabIndex = 0;
            this.grpDadosOS.TabStop = false;
            this.grpDadosOS.Text = "Dados da Ordem de Serviço";
            // 
            // txtValorTotal
            // 
            this.txtValorTotal.Location = new System.Drawing.Point(94, 185);
            this.txtValorTotal.Name = "txtValorTotal";
            this.txtValorTotal.ReadOnly = true;
            this.txtValorTotal.Size = new System.Drawing.Size(100, 20);
            this.txtValorTotal.TabIndex = 14;
            // 
            // txtObservacao
            // 
            this.txtObservacao.Location = new System.Drawing.Point(104, 102);
            this.txtObservacao.Multiline = true;
            this.txtObservacao.Name = "txtObservacao";
            this.txtObservacao.Size = new System.Drawing.Size(585, 64);
            this.txtObservacao.TabIndex = 13;
            // 
            // cboStatus
            // 
            this.cboStatus.FormattingEnabled = true;
            this.cboStatus.Location = new System.Drawing.Point(568, 68);
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.Size = new System.Drawing.Size(121, 21);
            this.cboStatus.TabIndex = 12;
            this.cboStatus.SelectedIndexChanged += new System.EventHandler(this.cboStatus_SelectedIndexChanged);
            // 
            // dtpDataConclusao
            // 
            this.dtpDataConclusao.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDataConclusao.Location = new System.Drawing.Point(356, 67);
            this.dtpDataConclusao.Name = "dtpDataConclusao";
            this.dtpDataConclusao.ShowCheckBox = true;
            this.dtpDataConclusao.Size = new System.Drawing.Size(118, 20);
            this.dtpDataConclusao.TabIndex = 11;
            // 
            // dtpDataAbertura
            // 
            this.dtpDataAbertura.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDataAbertura.Location = new System.Drawing.Point(94, 66);
            this.dtpDataAbertura.Name = "dtpDataAbertura";
            this.dtpDataAbertura.ShowCheckBox = true;
            this.dtpDataAbertura.Size = new System.Drawing.Size(144, 20);
            this.dtpDataAbertura.TabIndex = 10;
            // 
            // cboCliente
            // 
            this.cboCliente.FormattingEnabled = true;
            this.cboCliente.Location = new System.Drawing.Point(60, 28);
            this.cboCliente.Name = "cboCliente";
            this.cboCliente.Size = new System.Drawing.Size(480, 21);
            this.cboCliente.TabIndex = 9;
            // 
            // txtVersao
            // 
            this.txtVersao.Location = new System.Drawing.Point(589, 188);
            this.txtVersao.Name = "txtVersao";
            this.txtVersao.ReadOnly = true;
            this.txtVersao.Size = new System.Drawing.Size(100, 20);
            this.txtVersao.TabIndex = 8;
            // 
            // lblVersao
            // 
            this.lblVersao.AutoSize = true;
            this.lblVersao.Location = new System.Drawing.Point(543, 191);
            this.lblVersao.Name = "lblVersao";
            this.lblVersao.Size = new System.Drawing.Size(40, 13);
            this.lblVersao.TabIndex = 7;
            this.lblVersao.Text = "Versão";
            // 
            // lblValorTotal
            // 
            this.lblValorTotal.AutoSize = true;
            this.lblValorTotal.Location = new System.Drawing.Point(12, 188);
            this.lblValorTotal.Name = "lblValorTotal";
            this.lblValorTotal.Size = new System.Drawing.Size(61, 13);
            this.lblValorTotal.TabIndex = 6;
            this.lblValorTotal.Text = "Valor Total:";
            // 
            // lblObservacao
            // 
            this.lblObservacao.AutoSize = true;
            this.lblObservacao.Location = new System.Drawing.Point(12, 120);
            this.lblObservacao.Name = "lblObservacao";
            this.lblObservacao.Size = new System.Drawing.Size(68, 13);
            this.lblObservacao.TabIndex = 5;
            this.lblObservacao.Text = "Observação:";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(516, 71);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(40, 13);
            this.lblStatus.TabIndex = 4;
            this.lblStatus.Text = "Status:";
            // 
            // lblDataConclusao
            // 
            this.lblDataConclusao.AutoSize = true;
            this.lblDataConclusao.Location = new System.Drawing.Point(264, 71);
            this.lblDataConclusao.Name = "lblDataConclusao";
            this.lblDataConclusao.Size = new System.Drawing.Size(86, 13);
            this.lblDataConclusao.TabIndex = 3;
            this.lblDataConclusao.Text = "Data Conclusão:";
            // 
            // lblDataAbertura
            // 
            this.lblDataAbertura.AutoSize = true;
            this.lblDataAbertura.Location = new System.Drawing.Point(12, 67);
            this.lblDataAbertura.Name = "lblDataAbertura";
            this.lblDataAbertura.Size = new System.Drawing.Size(76, 13);
            this.lblDataAbertura.TabIndex = 2;
            this.lblDataAbertura.Text = "Data Abertura:";
            // 
            // lblCliente
            // 
            this.lblCliente.AutoSize = true;
            this.lblCliente.Location = new System.Drawing.Point(12, 31);
            this.lblCliente.Name = "lblCliente";
            this.lblCliente.Size = new System.Drawing.Size(42, 13);
            this.lblCliente.TabIndex = 1;
            this.lblCliente.Text = "Cliente:";
            // 
            // txtId
            // 
            this.txtId.Location = new System.Drawing.Point(621, 19);
            this.txtId.Name = "txtId";
            this.txtId.Size = new System.Drawing.Size(10, 20);
            this.txtId.TabIndex = 0;
            this.txtId.Visible = false;
            // 
            // grpItens
            // 
            this.grpItens.Controls.Add(this.nudQuantidade);
            this.grpItens.Controls.Add(this.txtValorTotalItem);
            this.grpItens.Controls.Add(this.txtPercentualImposto);
            this.grpItens.Controls.Add(this.txtValorUnitario);
            this.grpItens.Controls.Add(this.cboServico);
            this.grpItens.Controls.Add(this.btnRemoverItem);
            this.grpItens.Controls.Add(this.btnAdicionarItem);
            this.grpItens.Controls.Add(this.dgvItens);
            this.grpItens.Controls.Add(this.lblValorTotalItem);
            this.grpItens.Controls.Add(this.lblPercentualImposto);
            this.grpItens.Controls.Add(this.lblValorUnitario);
            this.grpItens.Controls.Add(this.lblQuantidade);
            this.grpItens.Controls.Add(this.lblServico);
            this.grpItens.Location = new System.Drawing.Point(29, 281);
            this.grpItens.Name = "grpItens";
            this.grpItens.Size = new System.Drawing.Size(843, 289);
            this.grpItens.TabIndex = 1;
            this.grpItens.TabStop = false;
            this.grpItens.Text = "Itens da Ordem de Serviço";
            // 
            // nudQuantidade
            // 
            this.nudQuantidade.Location = new System.Drawing.Point(80, 72);
            this.nudQuantidade.Name = "nudQuantidade";
            this.nudQuantidade.Size = new System.Drawing.Size(120, 20);
            this.nudQuantidade.TabIndex = 12;
            this.nudQuantidade.ValueChanged += new System.EventHandler(this.nudQuantidade_ValueChanged);
            // 
            // txtValorTotalItem
            // 
            this.txtValorTotalItem.Location = new System.Drawing.Point(73, 180);
            this.txtValorTotalItem.Name = "txtValorTotalItem";
            this.txtValorTotalItem.ReadOnly = true;
            this.txtValorTotalItem.Size = new System.Drawing.Size(293, 20);
            this.txtValorTotalItem.TabIndex = 11;
            // 
            // txtPercentualImposto
            // 
            this.txtPercentualImposto.Location = new System.Drawing.Point(74, 143);
            this.txtPercentualImposto.Name = "txtPercentualImposto";
            this.txtPercentualImposto.ReadOnly = true;
            this.txtPercentualImposto.Size = new System.Drawing.Size(293, 20);
            this.txtPercentualImposto.TabIndex = 10;
            // 
            // txtValorUnitario
            // 
            this.txtValorUnitario.Location = new System.Drawing.Point(88, 105);
            this.txtValorUnitario.Name = "txtValorUnitario";
            this.txtValorUnitario.ReadOnly = true;
            this.txtValorUnitario.Size = new System.Drawing.Size(282, 20);
            this.txtValorUnitario.TabIndex = 9;
            // 
            // cboServico
            // 
            this.cboServico.FormattingEnabled = true;
            this.cboServico.Location = new System.Drawing.Point(61, 36);
            this.cboServico.Name = "cboServico";
            this.cboServico.Size = new System.Drawing.Size(293, 21);
            this.cboServico.TabIndex = 8;
            this.cboServico.SelectedIndexChanged += new System.EventHandler(this.cboServico_SelectedIndexChanged);
            // 
            // btnRemoverItem
            // 
            this.btnRemoverItem.Location = new System.Drawing.Point(242, 235);
            this.btnRemoverItem.Name = "btnRemoverItem";
            this.btnRemoverItem.Size = new System.Drawing.Size(128, 23);
            this.btnRemoverItem.TabIndex = 7;
            this.btnRemoverItem.Text = "REMOVER ITEM";
            this.btnRemoverItem.UseVisualStyleBackColor = true;
            this.btnRemoverItem.Click += new System.EventHandler(this.btnRemoverItem_Click);
            // 
            // btnAdicionarItem
            // 
            this.btnAdicionarItem.Location = new System.Drawing.Point(79, 235);
            this.btnAdicionarItem.Name = "btnAdicionarItem";
            this.btnAdicionarItem.Size = new System.Drawing.Size(128, 23);
            this.btnAdicionarItem.TabIndex = 6;
            this.btnAdicionarItem.Text = "ADICIONAR ITEM";
            this.btnAdicionarItem.UseVisualStyleBackColor = true;
            this.btnAdicionarItem.Click += new System.EventHandler(this.btnAdicionarItem_Click);
            // 
            // dgvItens
            // 
            this.dgvItens.AllowUserToAddRows = false;
            this.dgvItens.AllowUserToDeleteRows = false;
            this.dgvItens.AllowUserToResizeRows = false;
            this.dgvItens.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvItens.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvItens.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvItens.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.dgvItens.Location = new System.Drawing.Point(392, 19);
            this.dgvItens.MultiSelect = false;
            this.dgvItens.Name = "dgvItens";
            this.dgvItens.ReadOnly = true;
            this.dgvItens.RowHeadersVisible = false;
            this.dgvItens.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvItens.Size = new System.Drawing.Size(431, 239);
            this.dgvItens.TabIndex = 5;
            // 
            // lblValorTotalItem
            // 
            this.lblValorTotalItem.AutoSize = true;
            this.lblValorTotalItem.Location = new System.Drawing.Point(12, 183);
            this.lblValorTotalItem.Name = "lblValorTotalItem";
            this.lblValorTotalItem.Size = new System.Drawing.Size(57, 13);
            this.lblValorTotalItem.TabIndex = 4;
            this.lblValorTotalItem.Text = "Total Item:";
            // 
            // lblPercentualImposto
            // 
            this.lblPercentualImposto.AutoSize = true;
            this.lblPercentualImposto.Location = new System.Drawing.Point(12, 146);
            this.lblPercentualImposto.Name = "lblPercentualImposto";
            this.lblPercentualImposto.Size = new System.Drawing.Size(58, 13);
            this.lblPercentualImposto.TabIndex = 3;
            this.lblPercentualImposto.Text = "Imposto %:";
            // 
            // lblValorUnitario
            // 
            this.lblValorUnitario.AutoSize = true;
            this.lblValorUnitario.Location = new System.Drawing.Point(12, 108);
            this.lblValorUnitario.Name = "lblValorUnitario";
            this.lblValorUnitario.Size = new System.Drawing.Size(73, 13);
            this.lblValorUnitario.TabIndex = 2;
            this.lblValorUnitario.Text = "Valor Unitário:";
            // 
            // lblQuantidade
            // 
            this.lblQuantidade.AutoSize = true;
            this.lblQuantidade.Location = new System.Drawing.Point(12, 74);
            this.lblQuantidade.Name = "lblQuantidade";
            this.lblQuantidade.Size = new System.Drawing.Size(65, 13);
            this.lblQuantidade.TabIndex = 1;
            this.lblQuantidade.Text = "Quantidade:";
            // 
            // lblServico
            // 
            this.lblServico.AutoSize = true;
            this.lblServico.Location = new System.Drawing.Point(12, 39);
            this.lblServico.Name = "lblServico";
            this.lblServico.Size = new System.Drawing.Size(46, 13);
            this.lblServico.TabIndex = 0;
            this.lblServico.Text = "Serviço:";
            // 
            // btnSalvar
            // 
            this.btnSalvar.Location = new System.Drawing.Point(683, 587);
            this.btnSalvar.Name = "btnSalvar";
            this.btnSalvar.Size = new System.Drawing.Size(85, 23);
            this.btnSalvar.TabIndex = 2;
            this.btnSalvar.Text = "SALVAR";
            this.btnSalvar.UseVisualStyleBackColor = true;
            this.btnSalvar.Click += new System.EventHandler(this.btnSalvar_Click);
            // 
            // btnFechar
            // 
            this.btnFechar.Location = new System.Drawing.Point(787, 587);
            this.btnFechar.Name = "btnFechar";
            this.btnFechar.Size = new System.Drawing.Size(85, 23);
            this.btnFechar.TabIndex = 3;
            this.btnFechar.Text = "FECHAR";
            this.btnFechar.UseVisualStyleBackColor = true;
            this.btnFechar.Click += new System.EventHandler(this.btnFechar_Click);
            // 
            // FrmOrdemServicoEditar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(916, 632);
            this.Controls.Add(this.btnFechar);
            this.Controls.Add(this.btnSalvar);
            this.Controls.Add(this.grpItens);
            this.Controls.Add(this.grpDadosOS);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmOrdemServicoEditar";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Ordem de Serviço";
            this.Load += new System.EventHandler(this.FrmOrdemServicoEditar_Load);
            this.grpDadosOS.ResumeLayout(false);
            this.grpDadosOS.PerformLayout();
            this.grpItens.ResumeLayout(false);
            this.grpItens.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantidade)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItens)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpDadosOS;
        private System.Windows.Forms.Label lblVersao;
        private System.Windows.Forms.Label lblValorTotal;
        private System.Windows.Forms.Label lblObservacao;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblDataConclusao;
        private System.Windows.Forms.Label lblDataAbertura;
        private System.Windows.Forms.Label lblCliente;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.TextBox txtValorTotal;
        private System.Windows.Forms.TextBox txtObservacao;
        private System.Windows.Forms.ComboBox cboStatus;
        private System.Windows.Forms.DateTimePicker dtpDataConclusao;
        private System.Windows.Forms.DateTimePicker dtpDataAbertura;
        private System.Windows.Forms.ComboBox cboCliente;
        private System.Windows.Forms.TextBox txtVersao;
        private System.Windows.Forms.GroupBox grpItens;
        private System.Windows.Forms.NumericUpDown nudQuantidade;
        private System.Windows.Forms.TextBox txtValorTotalItem;
        private System.Windows.Forms.TextBox txtPercentualImposto;
        private System.Windows.Forms.TextBox txtValorUnitario;
        private System.Windows.Forms.ComboBox cboServico;
        private System.Windows.Forms.Button btnRemoverItem;
        private System.Windows.Forms.Button btnAdicionarItem;
        private System.Windows.Forms.DataGridView dgvItens;
        private System.Windows.Forms.Label lblValorTotalItem;
        private System.Windows.Forms.Label lblPercentualImposto;
        private System.Windows.Forms.Label lblValorUnitario;
        private System.Windows.Forms.Label lblQuantidade;
        private System.Windows.Forms.Label lblServico;
        private System.Windows.Forms.Button btnSalvar;
        private System.Windows.Forms.Button btnFechar;
    }
}