using GestaoOS.WinForms.Entities;
using GestaoOS.WinForms.Exceptions;
using GestaoOS.WinForms.Infra;
using GestaoOS.WinForms.Services;
using GestaoOS.WinForms.UI.Styles;
using Npgsql;
using System;
using System.Globalization;
using System.Windows.Forms;

namespace GestaoOS.WinForms.UI
{
    public partial class FrmServicoEditar : Form
    {
        private readonly int? _servicoId;
        private readonly ServicoService _servicoService;

        public FrmServicoEditar()
        {
            InitializeComponent();

            _servicoId = null;
            _servicoService = new ServicoService();

            AplicarEstilo();
        }

        public FrmServicoEditar(int servicoId)
        {
            InitializeComponent();

            _servicoId = servicoId;
            _servicoService = new ServicoService();

            AplicarEstilo();
        }

        private void FrmServicoEditar_Load(object sender, EventArgs e)
        {
            ConfigurarTela();

            if (_servicoId.HasValue)
                CarregarServico(_servicoId.Value);
            else
                NovoServico();
        }

        private void ConfigurarTela()
        {
            txtId.Visible = false;
        }

        private void NovoServico()
        {
            txtId.Clear();
            txtNome.Clear();
            txtValorBase.Clear();
            txtPercentualImposto.Clear();

            chkAtivo.Checked = true;

            txtNome.Focus();
        }

        private void CarregarServico(int id)
        {
            try
            {
                var servico = _servicoService.ObterPorId(id);

                if (servico == null)
                {
                    MessageBox.Show(
                        "Serviço não encontrado.",
                        "Atenção",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    Close();
                    return;
                }

                txtId.Text = servico.Id.ToString();
                txtNome.Text = servico.Nome;
                txtValorBase.Text = servico.ValorBase.ToString("N2");
                txtPercentualImposto.Text = servico.PercentualImposto.ToString("N2");
                chkAtivo.Checked = servico.Ativo;
            }
            catch (Exception ex)
            {
                AppLogger.Error(ex);

                MessageBox.Show(
                    "Erro ao carregar serviço.",
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                Close();
            }
        }

        private Servico MontarServicoDaTela()
        {
            return new Servico
            {
                Id = string.IsNullOrWhiteSpace(txtId.Text) ? 0 : Convert.ToInt32(txtId.Text),
                Nome = txtNome.Text.Trim(),
                ValorBase = ConverterDecimal(txtValorBase.Text),
                PercentualImposto = ConverterDecimal(txtPercentualImposto.Text),
                Ativo = chkAtivo.Checked
            };
        }

        private decimal ConverterDecimal(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
                return 0;

            valor = valor
                .Replace("R$", "")
                .Replace("%", "")
                .Trim();

            decimal resultado;

            if (decimal.TryParse(valor, NumberStyles.Number, new CultureInfo("pt-BR"), out resultado))
                return resultado;

            if (decimal.TryParse(valor, NumberStyles.Number, CultureInfo.InvariantCulture, out resultado))
                return resultado;

            throw new RegraNegocioException("Informe um valor numérico válido.");
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                var servico = MontarServicoDaTela();

                _servicoService.Salvar(servico);

                MessageBox.Show(
                    "Serviço salvo com sucesso.",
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
                    "Ocorreu um erro inesperado ao salvar o serviço.",
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void AplicarEstilo()
        {
            Text = "Cadastro de Serviço";

            AppStyle.AplicarFormulario(this);

            AppStyle.AplicarGroupBox(grpDadosServico);

            AppStyle.AplicarLabel(lblNome);
            AppStyle.AplicarLabel(lblValorBase);
            AppStyle.AplicarLabel(lblPercentualImposto);

            AppStyle.AplicarTextBox(txtNome);
            AppStyle.AplicarTextBox(txtValorBase);
            AppStyle.AplicarTextBox(txtPercentualImposto);

            btnSalvar.Text = "SALVAR";
            btnFechar.Text = "FECHAR";

            AppStyle.AplicarBotaoPrimario(btnSalvar);
            AppStyle.AplicarBotaoSecundario(btnFechar);
        }
    }
}