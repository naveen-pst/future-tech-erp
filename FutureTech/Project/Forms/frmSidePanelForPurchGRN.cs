using System;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;


namespace eTrans.Forms
{
    public partial class frmSidePanelForPurchGRN : Form
    {
        
        //public string Remarks { get; set; }
        
        public frmSidePanelForPurchGRN()
        {
            InitializeComponent();
            //this.StartPosition = FormStartPosition.Manual;
            //this.Location = new Point(0, 0);
        }

         

        private void btnAddRow_Click(object sender, EventArgs e)
        {
            
            this.Close();
        }

        private void frmSidePanelForPurchGRN_Load(object sender, EventArgs e)
        {
            DataTable Table;

            Blink();
            //if (Variabl.PendingDocsForSidePanel == "frmPurchaseIndent")
            //{
                //General.Load_List(lstDocs, "Select PI.IndentId,IF((Select DeptName from Department Where Id=PI.Department)<>'', CONCAT(PI.IndentNo, '/',(Select DeptName from Department Where Id=PI.Department)),PI.IndentNo) as IndentNo from PurchaseIndent PI Where PI.IndentId not in (Select IndentId from PurchPOSub)");
            General.Load_List(lstDocs, "Select P.InvId,P.InvId as DcNo from Purchase P,PurchaseIndent I,PurchPO PO Where P.SCNPurchaseId=0 and P.PONo = PO.PONo and PO.IndentId = I.IndentId and I.CreatedBy = " + Variabl.gUserId + " Order by P.DcNo");
            //}
        }


        //Methods for blinking label
        private void Blink()
        {
            Timer timer = new Timer();
            timer.Interval = 500;
            timer.Enabled = false;

            timer.Start();

            //if (messagesNum > oldMessagesNum)
            timer.Tick += new EventHandler(timer_Tick);
            //else
            //    timer.Tick -= timer_Tick;

        }

        private void timer_Tick(object sender, EventArgs e)
        {
            frmSidePanel chfrm = new frmSidePanel();

            if (lblMessage.ForeColor == Color.Black)
                lblMessage.ForeColor = Color.Red;
            else if (lblMessage.ForeColor == Color.Red)
                lblMessage.ForeColor = Color.RoyalBlue;
            else if (lblMessage.ForeColor == Color.RoyalBlue)
                lblMessage.ForeColor = Color.Purple;
            else if (lblMessage.ForeColor == Color.Purple)
                lblMessage.ForeColor = chfrm.BackColor;
            else if (lblMessage.ForeColor == chfrm.BackColor)
                lblMessage.ForeColor = Color.Black;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            //Variabl.PendingDocsForSidePanel = "frmPurchaseIndent";
            frmSidePanelForPurchGRN_Load(sender, e);
        }
        
        private void lstDocs_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (Convert.ToInt32(lstDocs.SelectedValue) > 0)
            {
                frmPurchaseGRN chFrmPurchaseGRN = new frmPurchaseGRN();
                chFrmPurchaseGRN.MaximizeBox = false;
                chFrmPurchaseGRN.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmPurchaseGRN.StartPosition = FormStartPosition.CenterScreen;
                chFrmPurchaseGRN.MdiParent = this.MdiParent;
                chFrmPurchaseGRN.Show();

                //chFrmPurchaseGRN.ViewFunction(Convert.ToInt32(lstDocs.SelectedValue));
            }
        }

        //End of methods for blinking label
        

        




    }

}

