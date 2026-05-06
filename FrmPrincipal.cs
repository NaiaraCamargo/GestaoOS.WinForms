using GestaoOS.WinForms.UI;
using GestaoOS.WinForms.UI.Styles;
using System;
using System.Windows.Forms;

namespace GestaoOS.WinForms
{
    public partial class FrmPrincipal : Form
    {
        public FrmPrincipal()
        {
            InitializeComponent();
            AplicarEstilo();
        }

        private void FrmPrincipal_Load(object sender, EventArgs e)
        {
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            using (var form = new FrmClientes())
            {
                form.ShowDialog(this);
            }
        }

        private void btnServicos_Click(object sender, EventArgs e)
        {
            using (var form = new FrmServicos())
            {
                form.ShowDialog(this);
            }
        }

        private void btnOrdensServico_Click(object sender, EventArgs e)
        {
            using (var form = new FrmOrdensServico())
            {
                form.ShowDialog(this);
            }
        }

        private void btnRelatorioOS_Click(object sender, EventArgs e)
        {
            using (var form = new FrmRelatorioOrdensServico())
            {
                form.ShowDialog(this);
            }
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            var confirmacao = MessageBox.Show(
                "Deseja realmente sair do sistema?",
                "Confirmação",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirmacao == DialogResult.Yes)
                Close();
        }
       
        private void AplicarEstilo()
        {
            Text = "Gestão de Ordens de Serviço";

            AppStyle.AplicarFormulario(this);

            AppStyle.AplicarTitulo(lblTitulo);
            AppStyle.AplicarSubtitulo(lblSubtitulo);

            AppStyle.AplicarGroupBox(grpCadastros);
            AppStyle.AplicarGroupBox(grpOperacoes);
            AppStyle.AplicarGroupBox(grpRelatorios);

            btnClientes.Text = "👥  CLIENTES";
            btnServicos.Text = "💼  SERVIÇOS";
            btnOrdensServico.Text = "📋  ORDENS DE SERVIÇO";
            btnRelatorioOS.Text = "📊  RELATÓRIO DE OS";
            btnSair.Text = "↪  SAIR";

            AppStyle.AplicarBotaoPrimario(btnClientes);
            AppStyle.AplicarBotaoPrimario(btnServicos);
            AppStyle.AplicarBotaoPrimario(btnOrdensServico);
            AppStyle.AplicarBotaoPrimario(btnRelatorioOS);

            AppStyle.AplicarBotaoSecundario(btnSair);
        }
    
    }
}