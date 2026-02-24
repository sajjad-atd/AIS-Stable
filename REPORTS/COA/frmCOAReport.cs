using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;

namespace AIS
{
    public partial class frmCOAReport : Form
    {
        public frmCOAReport()
        {
            InitializeComponent();
        }

        private void frmCOAReport_Load(object sender, EventArgs e)
        {
            HAcc obj = new HAcc();
            HAccBindingSource.DataSource = HAcc.GetObjects(obj.GetAll());
            SAcc obj1 = new SAcc();
            RV.LocalReport.SubreportProcessing += new SubreportProcessingEventHandler(DemoSubreportProcessingEventHandler);
            RV.RefreshReport();
        }
        
        private void DemoSubreportProcessingEventHandler(object sender, SubreportProcessingEventArgs e)
        {
            if (e.ReportPath == "Report2")
            {
                SAcc obj = new SAcc();
                obj.HAccNo = e.Parameters["HAccNo"].Values[0];
                ReportDataSource rdv = new ReportDataSource("SAcc", obj.GetWhere(SAccFields.HAccNo, CND.EQUAL));
                e.DataSources.Add(rdv);
            }
            else if (e.ReportPath == "Report3")
            {
                TAcc obj = new TAcc();
                obj.HAccNo = e.Parameters["HAccNo"].Values[0];
                obj.SAccNo = e.Parameters["SAccNo"].Values[0];
                ReportDataSource rdv = new ReportDataSource("TAcc", obj.GetWhereMulti(TAccFields.HAccNo, TAccFields.AND__, TAccFields.SAccNo));
                e.DataSources.Add(rdv);
            }
        }
    }
}