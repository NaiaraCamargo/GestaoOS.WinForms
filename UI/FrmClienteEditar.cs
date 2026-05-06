using GestaoOS.WinForms.Entities;
using GestaoOS.WinForms.Exceptions;
using GestaoOS.WinForms.Infra;
using GestaoOS.WinForms.Services;
using GestaoOS.WinForms.Utils;
using GestaoOS.WinForms.UI.Styles;
using Npgsql;
using System;
using System.Windows.Forms;

namespace GestaoOS.WinForms.UI
{
    public partial class FrmClienteEditar : Form
    {
        private readonly int? _clienteId;
        private readonly ClienteService _clienteService;

        public FrmClienteEditar()
        {
            InitializeComponent();

            _clienteId = null;
            _clienteService = new ClienteService();

            AplicarEstilo();
        }

        public FrmClienteEditar(int clienteId)
        {
            InitializeComponent();

            _clienteId = clienteId;
            _clienteService = new ClienteService();

            AplicarEstilo();
        }

        private void FrmClienteEditar_Load(object sender, EventArgs e)
        {
            ConfigurarTela();

            if (_clienteId.HasValue)
                CarregarCliente(_clienteId.Value);
            else
                NovoCliente();
        }

        private void ConfigurarTela()
        {
            txtId.Visible = false;
            txtDataCadastro.ReadOnly = true;

            cboTipo.Items.Clear();
            cboTipo.Items.Add("Física");
            cboTipo.Items.Add("Jurídica");
            cboTipo.DropDownStyle = ComboBoxStyle.DropDownList;

            txtDocumento.TextMaskFormat = MaskFormat.IncludeLiterals;

            txtTelefone.Mask = "(00) 00000-0000";
            txtTelefone.TextMaskFormat = MaskFormat.IncludeLiterals;
        }

        private void NovoCliente()
        {
            txtId.Clear();
            txtNome.Clear();
            txtDocumento.Clear();
            txtEmail.Clear();
            txtTelefone.Clear();

            cboTipo.SelectedIndex = -1;

            chkAtivo.Checked = true;
            txtDataCadastro.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm");

            txtNome.Focus();
        }

        private void CarregarCliente(int id)
        {
            try
            {
                var cliente = _clienteService.ObterPorId(id);

                if (cliente == null)
                {
                    MessageBox.Show(
                        "Cliente não encontrado.",
                        "Atenção",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    Close();
                    return;
                }

                txtId.Text = cliente.Id.ToString();
                txtNome.Text = cliente.Nome;

                cboTipo.SelectedItem = cliente.Tipo;
                AplicarMascaraDocumento();

                txtDocumento.Text = cliente.Documento;
                txtEmail.Text = cliente.Email;
                txtTelefone.Text = cliente.Telefone;
                txtDataCadastro.Text = cliente.DataCadastro.ToString("dd/MM/yyyy HH:mm");
                chkAtivo.Checked = cliente.Ativo;
            }
            catch (Exception ex)
            {
                AppLogger.Error(ex);

                MessageBox.Show(
                    "Erro ao carregar cliente.",
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                Close();
            }
        }

        private void cboTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            AplicarMascaraDocumento();
        }

        private void AplicarMascaraDocumento()
        {
            var documentoAtual = ValidationUtils.SomenteNumeros(txtDocumento.Text);

            txtDocumento.Clear();

            if (cboTipo.SelectedItem == null)
            {
                txtDocumento.Mask = "";
                return;
            }

            txtDocumento.Culture = System.Globalization.CultureInfo.InvariantCulture;

            var tipo = cboTipo.SelectedItem.ToString();

            if (tipo == "Física")
                txtDocumento.Mask = "000.000.000-00";
            else if (tipo == "Jurídica")
                txtDocumento.Mask = "00.000.000/0000-00";

            txtDocumento.Text = documentoAtual;
        }

        private Cliente MontarClienteDaTela()
        {
            return new Cliente
            {
                Id = string.IsNullOrWhiteSpace(txtId.Text) ? 0 : Convert.ToInt32(txtId.Text),
                Nome = txtNome.Text.Trim(),
                Documento = ValidationUtils.SomenteNumeros(txtDocumento.Text),
                Tipo = cboTipo.SelectedItem == null ? null : cboTipo.SelectedItem.ToString(),
                Email = txtEmail.Text.Trim(),
                Telefone = txtTelefone.MaskCompleted ? txtTelefone.Text.Trim() : null,
                Ativo = chkAtivo.Checked
            };
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                if (TelefonePreenchidoParcialmente())
                {
                    MessageBox.Show(
                        "Informe o telefone completo no formato (DD) 99999-9999.",
                        "Atenção",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    txtTelefone.Focus();
                    return;
                }

                var cliente = MontarClienteDaTela();

                _clienteService.Salvar(cliente);

                MessageBox.Show(
                    "Cliente salvo com sucesso.",
                    "Sucesso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                Close();
            }
            catch (RegraNegocioException ex)
            {
                MessageBox.Show(ex.Message, "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (PostgresException ex)
            {
                AppLogger.Error(ex);

                MessageBox.Show(
                    DatabaseExceptionHandler.ObterMensagemAmigavel(ex),
                    "Erro no banco de dados",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            catch (Exception ex)
            {
                AppLogger.Error(ex);

                MessageBox.Show(
                    "Ocorreu um erro inesperado ao salvar o cliente.",
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private bool TelefonePreenchidoParcialmente()
        {
            var numeros = ValidationUtils.SomenteNumeros(txtTelefone.Text);
            return numeros.Length > 0 && numeros.Length < 11;
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void AplicarEstilo()
        {
            Text = "Cadastro de Cliente";

            AppStyle.AplicarFormulario(this);

            AppStyle.AplicarGroupBox(grpDadosCliente);

            AppStyle.AplicarLabel(lblNome);
            AppStyle.AplicarLabel(lblTipo);
            AppStyle.AplicarLabel(lblDocumento);
            AppStyle.AplicarLabel(lblEmail);
            AppStyle.AplicarLabel(lblTelefone);
            AppStyle.AplicarLabel(lblDataCadastro);

            AppStyle.AplicarTextBox(txtNome);
            AppStyle.AplicarMaskedTextBox(txtDocumento);
            AppStyle.AplicarComboBox(cboTipo);
            AppStyle.AplicarTextBox(txtEmail);
            AppStyle.AplicarMaskedTextBox(txtTelefone);
            AppStyle.AplicarTextBox(txtDataCadastro);

            btnSalvar.Text = "SALVAR";
            btnFechar.Text = "FECHAR";

            AppStyle.AplicarBotaoPrimario(btnSalvar);
            AppStyle.AplicarBotaoSecundario(btnFechar);
        }
    }
}