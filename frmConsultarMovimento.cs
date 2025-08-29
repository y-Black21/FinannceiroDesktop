using DAO;
using DAO.VO;
using FinannceiroDesktop.Class;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FinannceiroDesktop
{
    public partial class frmConsultarMovimento : Form
    {
        public frmConsultarMovimento()
        {
            InitializeComponent();
        }
        #region Eventos 
        private void btnRelatorio_Click(object sender, EventArgs e)
        {
            new frmRelatoriaMovimento(cbTipo.SelectedIndex, dtpInicial.Value.Date, dtpFinal.Value.Date).ShowDialog();
        }

        private void frmConsultarMovimento_Load(object sender, EventArgs e)
        {
            cbTipo.SelectedIndex = 2;
            Util.ConfigurarGrid(grdResultado);

            MostrarLabelsTotal(false);
        }

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            Filtrar();
        }
        private void grdResultado_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if(MessageBox.Show(Util.MSG_EXCLUSAO, Util.TITULO_CONFIRMACAO, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                MovimentoVO objLinhaClicada = (MovimentoVO)grdResultado.CurrentRow.DataBoundItem;

                Excluir(objLinhaClicada.Id);
                Filtrar();
            }
        }
       
        #endregion

        #region Métodos
        private void Excluir(int idMovimento)
        {
            new MovimentoDAO().ExcluirMovimento(idMovimento);
            try
            {
                new MovimentoDAO().ExcluirMovimento(idMovimento);
                MessageBox.Show(Util.MSG_SUCESSO, Util.TITULO_SUCESSO, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch
            {
                MessageBox.Show(Util.MSG_ERRO, Util.TITULO_ERRO, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void MostrarLabelsTotal(bool mostrar)
        {
            if (mostrar )
            {
                lblTotal.Visible = true;
                lblTotalValor.Visible = true;
                btnRelatorio.Visible = true;
            }
            else
            {
                lblTotal.Visible = false;
                lblTotalValor.Visible = false;
                btnRelatorio.Visible = false;
            }
        }
        private void MostrarTotal(decimal total)
        {
            if (total < 0)
            {
                lblTotalValor.ForeColor = Color.Red;
            }
            else
            {
                lblTotalValor.ForeColor = Color.Blue;
            }
            lblTotalValor.Text = total.ToString("C2");
        }
        private void Filtrar()
        {
            List<MovimentoVO> lstResultado = new MovimentoDAO().FiltarMovimento(Util.CodigoLogado, cbTipo.SelectedIndex, dtpInicial.Value.Date, dtpFinal.Value.Date);
            if(lstResultado.Count > 0)
            {
                grdResultado.DataSource = lstResultado;
                grdResultado.Columns["Id"].Visible = false;

                decimal total = 0;

                for (int i = 0; i < lstResultado.Count; i++)
                {
                    if (lstResultado[i].Tipo == "Entrada")
                    {
                        total += lstResultado[i].Valor;
                    }
                    else
                    {
                        total -= lstResultado[i].Valor;
                    }
                }
                MostrarLabelsTotal(true);
                MostrarTotal(total);
            }
            else
            {
                grdResultado.DataSource = null;
                MostrarLabelsTotal(false);
                MessageBox.Show(Util.MSG_NAO_ENCONTRADO, Util.TITULO_PESQUISA, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            
        }


        #endregion

    }
}
