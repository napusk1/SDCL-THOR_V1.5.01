
Imports System.Data.SqlClient
Imports System.IO
Imports System.Windows


Partial Class UCMA_generateScript
    Inherits System.Web.UI.Page
    Private primaryKey, Insertqry As String, TableName As String = ""
    Dim oUser As New Employee

    Public Sub New()
    End Sub

    Public Sub Run(ByVal cnString As String)
        Dim insqry As String, IDValues As String = ""
        Dim i As Integer = 0
        Dim myReader As SqlDataReader
        Dim mySqlConnection As SqlConnection = New SqlConnection()
        Dim mySqlCommand As SqlCommand = New SqlCommand()
        Dim msqlCommand As SqlCommand = New SqlCommand()
        Dim cnnString As String = ConfigurationManager.ConnectionStrings("AppConnectionString").ConnectionString

        Dim dt As System.Data.DataTable = clsCommand.SQL_exec("SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES")

        For z As Integer = 0 To dt.Rows.Count - 1
            mySqlConnection = New SqlConnection(cnnString)
            mySqlCommand = New SqlCommand("select * from " & dt.Rows(z).Item("TABLE_NAME"), mySqlConnection)

            TableName = dt.Rows(z).Item("TABLE_NAME")
            insqry = ""
            mySqlConnection.Open()
            myReader = mySqlCommand.ExecuteReader()

            If myReader IsNot Nothing Then
                While myReader.Read()
                    i = i + 1
                    insqry = ""
                    Dim celldata As String = "", coulmenName As String = ""

                    For j As Integer = 0 To myReader.FieldCount - 1

                        If j > 0 Then

                            If True Then
                                coulmenName += "," & myReader.GetName(j).ToString()
                                celldata += ",'" & myReader(j).ToString() & "'"
                            End If
                        Else
                            coulmenName += myReader.GetName(j).ToString()
                            celldata += "'" & myReader(j).ToString() & "'"
                        End If

                        If primaryKey = myReader.GetName(j).ToString() Then
                            IDValues = myReader(j).ToString()
                        End If

                        If IDValues IsNot Nothing Then
                            insqry = InsertQuery(coulmenName, celldata, TableName)
                        End If
                    Next

                    WriteScripts(TableName, insqry, IDValues, primaryKey, i)
                End While
                'MessageBox.Show("Total number of record in database are=" & i)
            End If
            i = 0
        Next

    End Sub

    Public Sub WriteScripts(ByVal tableName As String, ByVal insertqry As String, ByVal IDvalues As String, ByVal PrimaryKey As String, ByVal i As Integer)
        Dim script As String = ""


        If i = 1 Then
            script += "CREATE Table [dbo].[" & tableName & "]" & Environment.NewLine
            script += "(" & Environment.NewLine

            Dim sql As String = ""
            Dim dt As System.Data.DataTable = Nothing
            sql = "Select '[' + column_name + ']' as column_name"
            sql += " , '[' + data_type + ']' as data_type"
            sql += " , character_maximum_length, IS_NULLABLE"
            sql += " ,NUMERIC_PRECISION , NUMERIC_SCALE"
            sql += " From information_schema.columns"
            sql += " Where table_name = '" & tableName & "'"
            dt = clsCommand.SQL_exec(sql)
            If dt.Rows.Count > 0 Then
                For z As Integer = 0 To dt.Rows.Count - 1
                    script += dt.Rows(z).Item("column_name") & " " & dt.Rows(z).Item("data_type")
                    If dt.Rows(z).Item("data_type") = "[decimal]" Then
                        If z = dt.Rows.Count - 1 Then
                            script += "(" & dt.Rows(z).Item("character_maximum_length") & ")" & " " & IIf(dt.Rows(z).Item("IS_NULLABLE") = "YES", "NULL,", "NOT NULL") & Environment.NewLine
                        Else
                            script += "(" & dt.Rows(z).Item("character_maximum_length") & ")" & " " & IIf(dt.Rows(z).Item("IS_NULLABLE") = "YES", "NULL,", "NOT NULL,") & Environment.NewLine
                        End If
                    Else
                        If z = dt.Rows.Count - 1 Then
                            script += "(" & dt.Rows(z).Item("character_maximum_length") & ")" & " " & IIf(dt.Rows(z).Item("IS_NULLABLE") = "YES", "NULL,", "NOT NULL") & Environment.NewLine
                        Else
                            script += "(" & dt.Rows(z).Item("character_maximum_length") & ")" & " " & IIf(dt.Rows(z).Item("IS_NULLABLE") = "YES", "NULL,", "NOT NULL,") & Environment.NewLine
                        End If
                    End If
                Next
                script += ")" & Environment.NewLine
            End If

            sql = "Select CONSTRAINT_NAME , '[' + COLUMN_NAME + ']' as COLUMN_NAME"
            sql += " From INFORMATION_SCHEMA.KEY_COLUMN_USAGE"
            sql += " Where TABLE_NAME = '" & tableName & "'"
            sql += " order by ORDINAL_POSITION "
            dt = clsCommand.SQL_exec(sql)
            If dt.Rows.Count > 0 Then
                script += "Constraint [" & dt.Rows(0).Item("CONSTRAINT_NAME") & "] PRIMARY KEY CLUSTERED" & Environment.NewLine
                script += "(" & Environment.NewLine
                For z As Integer = 0 To dt.Rows.Count - 1
                    If z = dt.Rows.Count - 1 Then
                        script += dt.Rows(z).Item("COLUMN_NAME") & " Asc" & Environment.NewLine
                    Else
                        script += dt.Rows(z).Item("COLUMN_NAME") & " Asc," & Environment.NewLine
                    End If
                Next
                script += ") WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]" & Environment.NewLine
                script += ") ON [PRIMARY]" & Environment.NewLine
            End If

            script += insertqry + "" + Environment.NewLine

            Dim sw As StreamWriter = New StreamWriter(Server.MapPath("~/UCMA/generateScript/script1.txt"), True, Encoding.UTF8)
            sw.Write(script)
            sw.Close()
        Else
            script += insertqry + "" + Environment.NewLine

            Dim sw As StreamWriter = New StreamWriter(Server.MapPath("~/UCMA/generateScript/script1.txt"), True, Encoding.UTF8)
            sw.Write(script)
            sw.Close()

        End If
    End Sub

    Public Function InsertQuery(ByVal coulmenName As String, ByVal celldata As String, ByVal TableName As String) As String
        Return CSharpImpl.__Assign(Insertqry, "insert into " & TableName & "(" & coulmenName & ") values (" & celldata & ")")
    End Function

    Private Class CSharpImpl
        <Obsolete("Please refactor calling code to use normal Visual Basic assignment")>
        Shared Function __Assign(Of T)(ByRef target As T, value As T) As T
            target = value
            Return value
        End Function
    End Class
    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        alertYes.Visible = False
        alertNo.Visible = False
        lblAlertYes.Text = ""
        lblAlertNo.Text = ""
        Button2.Visible = False

        Try
            Run(ConfigurationManager.ConnectionStrings("AppConnectionString").ConnectionString)
            alertYes.Visible = True
            lblAlertYes.Text = "all data is generated (^-^;) Let-go download"
            Button2.Visible = True
        Catch ex As Exception
            alertNo.Visible = True
            lblAlertNo.Text = ex.Message
        End Try

    End Sub

    Protected Sub Page_Load(sender As Object, e As System.EventArgs) Handles Me.Load

        If IsNothing(Session("USER")) Then
            Session("ERROR") = "หมดเวลากรุณา Login ใหม่"
            Response.Redirect("~/SignInPage.aspx")
            Return
        Else
            oUser = Session("USER")
            If (oUser.LoginName.ToString.ToUpper <> System.Configuration.ConfigurationManager.AppSettings("sysUSER1").ToString.ToUpper) Then
                If (oUser.LoginName.ToString.ToUpper <> System.Configuration.ConfigurationManager.AppSettings("sysUSER2").ToString.ToUpper) Then
                    Response.Redirect("~/SignInPage.aspx")
                    Return
                End If
            End If
        End If

    End Sub
    Protected Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim response As System.Web.HttpResponse = System.Web.HttpContext.Current.Response
        Dim filename As String = "script1.txt"
        response.ClearContent()
        response.Clear()
        response.ContentType = "text/plain"
        response.AddHeader("Content-Disposition", "attachment; filename=" & filename & ";")
        response.TransmitFile(Server.MapPath("~/UCMA/generateScript/script1.txt"))
        response.Flush()
        response.[End]()
    End Sub

End Class
