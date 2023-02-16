using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Data;
using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;


namespace eTrans.ClassImpl
{
    class clsPartShape
    {
        public void LoadPartMasterDefaults(ComboBox cboPartTypeId)
        {
            try
            {
                MySqlDataAdapter adapter = new MySqlDataAdapter();
                DataTable table = new DataTable();
                string tQuery = "";

                tQuery = "select * from PartType   order by PartType";
                adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
                table = new DataTable();
                adapter.Fill(table);
                cboPartTypeId.DataSource = table;
                cboPartTypeId.DisplayMember = "PartType";
                cboPartTypeId.ValueMember = "Id";
                cboPartTypeId.SelectedIndex = -1;

            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public bool SavePartMaster(clsVPartShape objVPartShape)
        {
            string tQuery = "";

            tQuery = "INSERT INTO PartShape(Id,PShape,PartTypeId,CompanyId) VALUES " +
                " (" + objVPartShape.PartShapeId + ",'" + objVPartShape.PartShape + "','" + objVPartShape.PartTypeId + "', " + Variabl.gCompanyId + " )";

            return (General.Execute_Query(tQuery));
        }

        public bool UpdatePartMaster(clsVPartShape objVPartShape)
        {
            string tQuery = "";
            tQuery = "UPDATE PartShape SET PShape='" + objVPartShape.PartShape +
                "', PartTypeId= " + objVPartShape.PartTypeId + ", CompanyId = " + Variabl.gCompanyId + "  where Id=" + objVPartShape.PartShapeId + " ";
            return (General.Execute_Query(tQuery));
        }

        public bool DeletePartMaster(int PartShapeId)
        {
            string tQuery = "";
            tQuery = "delete from PartShape where Id=" + PartShapeId + "";
            return (General.Execute_Query(tQuery));
        }

        public clsVPartShape GetPartMasterDetails(string tPartShapeId)
        {
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            string tQuery = "";

            tQuery = "select * from PartShape where Id  = " + tPartShapeId + " ";

            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            clsVPartShape objVPartShape = new clsVPartShape();

            objVPartShape.PartShapeId = Convert.ToInt32(table.Rows[0]["Id"].ToString());
            objVPartShape.PartShape = table.Rows[0]["PShape"].ToString();
            objVPartShape.PartTypeId = table.Rows[0]["PartTypeId"].ToString();


            return objVPartShape;
        }

        public bool CountProductDetails()
        {
            string tQuery = "";

            tQuery = "Select Count(*) as tCount from partshape  where CompanyId = " + Variabl.gCompanyId + "";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            if (table.Rows[0]["tCount"].ToString() == "0")
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        public bool GetItemDetails(TextBox txtPartShapeId)
        {
            string tQuery = "";

            tQuery = "Select Count(*) as tCount  from PartShape  where  Id='" + txtPartShapeId.Text + "'";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            if (table.Rows[0]["tCount"].ToString() == "0")
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        
    }
}
