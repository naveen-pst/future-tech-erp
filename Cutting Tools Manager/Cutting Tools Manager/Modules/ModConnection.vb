Imports MySql.Data.MySqlClient
Imports System

Namespace Modules
    Friend Class ModConnection
        
        ' Methods
        Public Sub DBStartCloseConnection()
            ModConnection.DBStartoCon.Close()
        End Sub

        Public Sub DBStartOpenConnection()
            Dim connectionString As String = "server=localhost;database=future_tech_db_start;UID=root;password=root;integrated security=true"
            'Dim connectionString As String = "server=192.168.1.85;database=future_tech_db_start;UID=root;password=root;integrated security=true"
            ModConnection.DBStartoCon = New MySqlConnection(connectionString)
            ModConnection.DBStartoCon.Open()
        End Sub

        Public Sub GeneralCloseConnection()
            ModConnection.GeneraloCon.Close()
        End Sub

        Public Sub GeneralOpenConnection()
            Dim connectionString As String = "server=localhost;database=future_tech_erp;UID=root;password=root;integrated security=true;Convert Zero Datetime=True"
            'Dim connectionString As String = "server=192.168.1.85;database=future_tech_erp;UID=root;password=root;integrated security=true;Convert Zero Datetime=True"
            'Dim connectionString As String = "server=192.168.1.85;database=future_tech_erp_testing;UID=root;password=root;integrated security=true;Convert Zero Datetime=True"
            ModConnection.GeneraloCon = New MySqlConnection(connectionString)
            ModConnection.GeneraloCon.Open()
        End Sub


        ' Fields
        Public Shared DBStartoCon As MySqlConnection = Nothing
        Public Shared GeneraloCon As MySqlConnection = Nothing
    End Class
End Namespace

