using DAO;
using DAO.VO;
using FinannceiroDesktop.Class;
using Microsoft.Reporting.WinForms;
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
    public partial class frmRelatoriaMovimento : Form
    {
        DateTime dtIncial, dtFinal;
        int tipo;
        public frmRelatoriaMovimento(int pTipo, DateTime pDataIncial, DateTime pDataFinal)
        {
            tipo = pTipo;
            dtIncial = pDataIncial;
            dtFinal = pDataFinal;

            InitializeComponent();
        }

        private void frmRelatoriaMovimento_Load(object sender, EventArgs e)
        {
            CarregarDados();
        }
        private void CarregarDados()
        {
            string CaminhoRDLC = "RDLC2/Movimento.rdlc";
            List<MovimentoVO> lstConsulta = new MovimentoDAO().FiltarMovimento(Util.CodigoLogado, tipo, dtIncial, dtFinal).ToList();

            //Limpa os dados anteriores
            reportViewerMovimento.LocalReport.DataSources.Clear();
            //Add a lista ao ReportView do movimento
            ReportDataSource rds = new ReportDataSource("DataSetMovimento", lstConsulta);
            reportViewerMovimento.LocalReport.DataSources.Add(rds);

            //Apontar qual arquivo está configurado o Layout
            reportViewerMovimento.LocalReport.ReportPath = CaminhoRDLC;

            string titulo = $"Movimentos realizados entre {dtIncial.ToShortDateString()} até {dtFinal.ToShortDateString()}";

            List<ReportParameter> parametros = new List<ReportParameter>();
            parametros.Add(new ReportParameter("Titulo", titulo));
            reportViewerMovimento.LocalReport.SetParameters(parametros);

            reportViewerMovimento.RefreshReport();
        }
    }
}
