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
    public partial class frmSidePanelForIndents : Form
    {
        
        //public string Remarks { get; set; }
        
        public frmSidePanelForIndents()
        {
            InitializeComponent();
            //this.StartPosition = FormStartPosition.Manual;
            //this.Location = new Point(0, 0);
        }

         

        private void btnAddRow_Click(object sender, EventArgs e)
        {
            
            this.Close();
        }

        private void frmSidePanel_Load(object sender, EventArgs e)
        {
            DataTable Table;

            Blink();
            //if (Variabl.PendingDocsForSidePanel == "frmPurchaseIndent")
            //{
                General.Load_List(lstDocs, "Select PI.IndentId," + 
                    "IF((Select DeptName from Department Where Id=PI.Department)<>'', CONCAT(PI.IndentNo, '/',(Select DeptName from Department Where Id=PI.Department)),PI.IndentNo) as IndentNo " + 
                    " from PurchaseIndent PI Where PI.ForwardToPurchase=1 and PI.IndentId not in (Select IndentId from PurchPOSub)");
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
            frmSidePanel_Load(sender, e);
        }

        private void lstDocs_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (Convert.ToInt32(lstDocs.SelectedValue) > 0)
            {
                frmPurchaseIndent chFrmPurchaseIndent = new frmPurchaseIndent();
                chFrmPurchaseIndent.MaximizeBox = false;
                chFrmPurchaseIndent.FormBorderStyle = FormBorderStyle.FixedDialog;
                chFrmPurchaseIndent.StartPosition = FormStartPosition.CenterScreen;
                chFrmPurchaseIndent.MdiParent = this.MdiParent;
                chFrmPurchaseIndent.Show();
                
                chFrmPurchaseIndent.ViewFunction(Convert.ToInt32(lstDocs.SelectedValue));
            }
        }

        

        //End of methods for blinking label
        

        




    }

}

