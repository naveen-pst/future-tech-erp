using System;
 
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;

using MySql.Data.MySqlClient;
using System.Configuration;


namespace eTrans.Modules
{
    class ModConnection
    { 
        static public MySqlConnection  DBStartoCon = null;
        static public MySqlConnection GeneraloCon = null;

        public void DBStartOpenConnection()
        {
            try
            {
                //string DBStartConnectionString = @"Provider=Microsoft.Jet.MySql.4.0;Data Source=" + System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\DataBase\\DBStart.mdb;Jet MySql:Database Password=Prayukti@#$SWTechPST";
                //DBStartoCon = new MySqlConnection(DBStartConnectionString);
                //DBStartoCon.Open();

                //string connectionString = "server=localhost;database=future_tech_db_start;UID=root;password=sms;integrated security=true"; //Prayukti Jagannath laptop
                //string connectionString = "server=192.168.1.85;database=future_tech_db_start;UID=root;password=root;integrated security=true";  //Future Tech ERP System
                string connectionString = "server=localhost;database=future_tech_db_start;UID=root;password=root;integrated security=true";

                ModConnection.DBStartoCon = new MySqlConnection(connectionString);
                ModConnection.DBStartoCon.Open();

                //string tQuery = "GRANT ALL PRIVILEGES ON *.* TO 'root'@'%' IDENTIFIED BY 'root' WITH GRANT OPTION;FLUSH PRIVILEGES";
                //MySqlCommand cmdSQL = new MySqlCommand();
                //cmdSQL = new MySqlCommand(tQuery, ModConnection.DBStartoCon);
                //cmdSQL.ExecuteNonQuery();
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
                return;
            }
           
        } 

        public void GeneralOpenConnection()
        {
            //string GeneralConnectionString = @"Provider=Microsoft.Jet.MySql.4.0;Data Source=" + System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\DataBase\\eTrans-" + Variabl.gFinacialyear + ".mdb;Jet MySql:Database Password=Prayukti@#$SWTechPST";
            //GeneraloCon = new MySqlConnection(GeneralConnectionString);
            //GeneraloCon.Open();

            //string connectionString = "server=localhost;database=future_tech_erp;UID=root;password=sms;integrated security=true;Convert Zero Datetime=True;ConnectionReset=True"; //Prayukti Jagannath Laptop
            //string connectionString = "server=192.168.1.85;database=future_tech_erp;UID=root;password=root;integrated security=true;Convert Zero Datetime=True"; //Future Tech ERP System
            //string connectionString = "server=localhost;database=future_tech_erp;UID=root;password=root;integrated security=true;Convert Zero Datetime=True";
            string connectionString = "server=192.168.1.85;database=test-ft;UID=root;password=root;integrated security=true;Convert Zero Datetime=True"; //Future Tech ERP System Testing DB
            //string connectionString = "server=localhost;database=test-ft;UID=root;password=root;integrated security=true;Convert Zero Datetime=True"; //Local System Testing DB

            ModConnection.GeneraloCon = new MySqlConnection(connectionString);
            ModConnection.GeneraloCon.Open();
        }

        public void DBStartCloseConnection()
        {
            DBStartoCon.Close();
        }

        public void GeneralCloseConnection()
        {
            GeneraloCon.Close();
        }
    }
}




