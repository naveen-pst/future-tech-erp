using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using MySql.Data.MySqlClient;
using System.Windows.Forms;

using eTrans.Modules;

namespace eTrans.ClassImpl
{
    class clsCformPending
    {
        public void SaveGridCformDetails(DataTable tTable, int indx)
        {
            string tQuery = "";
            bool CformValidation = false;
            foreach (DataRow dRow in tTable.Rows)
            {
                switch (indx)
                {
                    case 0: //this is called from Manufacturing
                        if (dRow["CformrefNo"].ToString() != "" || Convert.ToDecimal(dRow["CformAmt"]) > 0)
                            CformValidation = true;

                        tQuery = "UPDATE [DcInv] SET [CformrefNo]='" + dRow["CformrefNo"] + "',[CFormRefDate]='" + dRow["CFormRefDate"] + "',[CformRemarks]= '" + dRow["ReMarks"] + "',[CformAmt]=" + dRow["CformAmt"] + " ,[CformValidation]=" + CformValidation + " where InvNo is not null and invno<> '' and dcinv=False and invno= '" + dRow["invno"] + "'";

                        General.Execute_Query(tQuery);
                        break;

                    case 1 : //this is called from Manufacturing dc cum invoice

                        if (dRow["CformrefNo"].ToString() != "" || Convert.ToDecimal(dRow["CformAmt"]) > 0)
                            CformValidation = true;

                        tQuery = "UPDATE [DcInv] SET [CformrefNo]='" + dRow["CformrefNo"] + "',[CFormRefDate]='" + dRow["CFormRefDate"] + "',[CformRemarks]= '" + dRow["ReMarks"] + "',[CformAmt]=" + dRow["CformAmt"] + " ,[CformValidation]=" + CformValidation + " where InvNo is not null and invno<> '' and dcinv=True and invno= '" + dRow["invno"] + "'";

                        General.Execute_Query(tQuery);
                        break;

                    case 2: //this is called from Manufacturing dc cum invoice

                        if (dRow["CformrefNo"].ToString() != "" || Convert.ToDecimal(dRow["CformAmt"]) > 0)
                            CformValidation = true;

                        tQuery = "UPDATE [Purchase] SET [CformrefNo]='" + dRow["CformrefNo"] + "',[CFormRefDate]='" + dRow["CFormRefDate"] + "',[CformRemarks]= '" + dRow["ReMarks"] + "',[CformAmt]=" + dRow["CformAmt"] + " ,[CformValidation]=" + CformValidation + " where InvNo is not null and invno<> '' and invno= '" + dRow["invno"] + "'";

                        General.Execute_Query(tQuery);
                        break;
        
                }
            }
        }
    }
}
