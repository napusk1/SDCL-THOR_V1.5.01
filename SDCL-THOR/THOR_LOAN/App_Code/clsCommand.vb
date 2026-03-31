Imports Microsoft.VisualBasic
Imports System
Imports System.Math
Imports System.Data.SqlClient
Imports System.Data
Imports Microsoft
Imports System.Data.Odbc
Imports System.Web.Configuration
'Imports MySql.Data
'Imports MySql.Data.MySqlClient

Public Class clsCommand
    '  Shared conn As String = System.Configuration.ConfigurationManager.AppSettings("dbConnection")
    Shared conn As String = ConfigurationManager.ConnectionStrings("AppConnectionString").ConnectionString

    Public Shared Function sql_bulk(ByVal dt As Data.DataTable) As String
        Dim Result As String = ""
        Dim bulkcopy As SqlBulkCopy = New SqlBulkCopy(conn)

        bulkcopy.DestinationTableName = "mas_unit_role"

        Try
            bulkcopy.WriteToServer(dt)
        Catch e As Exception
            Result = e.Message
        End Try

        bulkcopy.Close()

        Return Result
    End Function

    Public Shared Function SQL_exec(ByVal sqlstr As String) As DataTable
        Dim objConn As New SqlClient.SqlConnection
        Dim Command As New SqlDataAdapter
        Dim MyTable As New DataTable


        objConn = New SqlConnection(conn)
        objConn.Open()


        Command = New SqlDataAdapter(sqlstr, objConn)
        Command.SelectCommand.CommandTimeout = 0
        Command.Fill(MyTable)
       

        Command = Nothing
        objConn.Close()
        objConn = Nothing
       

        Return MyTable

    End Function


    Public Shared Function Execute(ByVal SQL As String) As Integer
        Dim NumSQL As Integer
        Dim comm As SqlCommand
        Dim objConn As New SqlConnection

        objConn = New SqlConnection(conn)
        objConn.Open()
        comm = objConn.CreateCommand()

        Try
            comm.CommandText = SQL
            NumSQL = comm.ExecuteNonQuery()
            objConn.Close()
        Catch ex As Exception
            '' MsgBox("เกิดความผิดพลาดในการประมวลผล [" & ex.Message & "]", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "พบความผิดพลาด")
            'Response.Write("")
            '"เกิดความผิดพลาดในการประมวลผล [" & ex.Message & "]"
            objConn.Close()
            NumSQL = -1
            Return NumSQL
        End Try
        Return NumSQL
    End Function

    Public Shared Sub SQL_cmd(ByVal sqlstr As String) ' insert update delete
        Dim Command As New SqlCommand
        ' Dim da As SqlDataAdapter
        Dim objConn As New SqlConnection
        ' Dim MyDataset As DataSet
        Dim Trans As SqlTransaction

        objConn = New SqlConnection(conn)
        objConn.Open()

        Trans = objConn.BeginTransaction(IsolationLevel.ReadCommitted) ' ** start transaction

        Command.Connection = objConn
        Command.Transaction = Trans ' assign transaction to command

        Try
            Command.CommandText = sqlstr
            Command.CommandType = CommandType.Text
            Command.CommandTimeout = 0
            Command.ExecuteNonQuery()
            Trans.Commit()
        Catch ex As Exception
            Trans.Rollback()
            Throw
        Finally
            objConn.Close()
        End Try

    End Sub

    Public Shared Function SQL_cmd2(ByVal sqlstr As String) As String ' insert update delete
        Dim Command As New SqlCommand
        ' Dim da As SqlDataAdapter
        Dim objConn As New SqlConnection
        ' Dim MyDataset As DataSet
        Dim Trans As SqlTransaction
        Dim result As String = ""

        objConn = New SqlConnection(conn)
        objConn.Open()

        Trans = objConn.BeginTransaction(IsolationLevel.ReadCommitted) ' ** start transaction

        Command.Connection = objConn
        Command.Transaction = Trans ' assign transaction to command

        Try
            Command.CommandText = sqlstr
            Command.CommandType = CommandType.Text
            Command.CommandTimeout = 0
            Command.ExecuteNonQuery()
            Trans.Commit()
        Catch ex As Exception
            Trans.Rollback()
            result = ex.Message.ToString
            Throw
        Finally
            objConn.Close()
        End Try
        Return result
    End Function

    Public Shared Function SQL_cmd_SP(ByVal sqlstr As String) As String ' insert update delete
        Dim Command As New SqlCommand
        ' Dim da As SqlDataAdapter
        Dim objConn As New SqlConnection
        ' Dim MyDataset As DataSet
        Dim Trans As SqlTransaction
        Dim result As String = ""

        objConn = New SqlConnection(conn)
        objConn.Open()

        Trans = objConn.BeginTransaction(IsolationLevel.ReadCommitted) ' ** start transaction

        Command.Connection = objConn
        Command.Transaction = Trans ' assign transaction to command

        Try
            Command.CommandText = sqlstr
            Command.CommandType = CommandType.StoredProcedure
            Command.CommandTimeout = 0
            Command.ExecuteNonQuery()
            Trans.Commit()
        Catch ex As Exception
            Trans.Rollback()
            result = ex.Message.ToString
            Throw
        Finally
            objConn.Close()
        End Try
        Return result
    End Function

    Public Shared Function SQL_cmd2_1(ByVal sqlstr As String) As String
        'Create by Cheamchit : insert update delete check rows effect
        Dim Command As New SqlCommand
        ' Dim da As SqlDataAdapter
        Dim objConn As New SqlConnection
        ' Dim MyDataset As DataSet
        Dim Trans As SqlTransaction
        Dim result As String = ""
        Dim rtn As Integer = -70

        objConn = New SqlConnection(conn)
        objConn.Open()

        Trans = objConn.BeginTransaction(IsolationLevel.ReadCommitted) ' ** start transaction

        Command.Connection = objConn
        Command.Transaction = Trans ' assign transaction to command

        Try
            Command.CommandText = sqlstr
            Command.CommandType = CommandType.Text
            rtn = Command.ExecuteNonQuery() ' For UPDATE, INSERT, and DELETE statements, the return value is the number of rows affected by the command. 
            If rtn > 0 Then
                Trans.Commit()
            Else
                result = "ไม่สามารถทำได้"
                Trans.Rollback()
            End If
        Catch ex As Exception
            Trans.Rollback()
            result = ex.Message.ToString
            Throw
        Finally
            objConn.Close()
        End Try
        Return result
    End Function

    Public Shared Function SQL_cmd2_manySQL(ByVal sqlstr1 As String, ByVal sqlstr2 As String, ByVal sqlstr3 As String, ByVal sqlstr4 As String) As String
        'Create by Cheamchit : insert update delete check rows effect
        Dim Command As New SqlCommand
        ' Dim da As SqlDataAdapter
        Dim objConn As New SqlConnection
        ' Dim MyDataset As DataSet
        Dim Trans As SqlTransaction
        Dim result As String = ""
        Dim rtn1 As Integer = -50
        Dim rtn2 As Integer = -60
        Dim rtn3 As Integer = -70
        Dim rtn4 As Integer = -80

        objConn = New SqlConnection(conn)
        objConn.Open()

        Trans = objConn.BeginTransaction(IsolationLevel.ReadCommitted) ' ** start transaction

        Command.Connection = objConn
        Command.Transaction = Trans ' assign transaction to command

        Try
            Command.CommandText = sqlstr1
            Command.CommandType = CommandType.Text
            rtn1 = Command.ExecuteNonQuery()

            Command.CommandText = sqlstr2
            Command.CommandType = CommandType.Text
            rtn2 = Command.ExecuteNonQuery()

            Command.CommandText = sqlstr3
            Command.CommandType = CommandType.Text
            rtn3 = Command.ExecuteNonQuery()

            Command.CommandText = sqlstr4
            Command.CommandType = CommandType.Text
            rtn4 = Command.ExecuteNonQuery()


            'If (rtn1 > 0) And (rtn2 > 0) And (rtn3 > 0) And (rtn4 > 0) Then
            Trans.Commit()
            'Else
            'result = "ไม่สามารถ แก้ไขรหัสหัวข้อหลักทั้งหมดได้"
            'Trans.Rollback()
            'End If
        Catch ex As Exception
            Trans.Rollback()
            result = ex.Message.ToString
            Throw
        Finally
            objConn.Close()
        End Try
        Return result
    End Function

    'Public Shared Function SQL_exec(ByVal sqlstr As String) As DataTable
    '    Dim objConn As New MySql.Data.MySqlClient.MySqlConnection
    '    Dim Command As New MySqlDataAdapter
    '    Dim MyTable As New DataTable

    '    objConn = New MySqlConnection(conn)
    '    objConn.Open()

    '    Command = New MySqlDataAdapter(sqlstr, objConn)
    '    Command.Fill(MyTable)

    '    Command = Nothing
    '    objConn.Close()
    '    objConn = Nothing

    '    Return MyTable

    'End Function


    'Public Shared Function Execute(ByVal SQL As String) As Integer
    '    Dim NumSQL As Integer
    '    Dim comm As MySqlCommand
    '    Dim objConn As New MySqlConnection

    '    objConn = New MySqlConnection(conn)
    '    objConn.Open()
    '    comm = objConn.CreateCommand()

    '    Try
    '        comm.CommandText = SQL
    '        NumSQL = comm.ExecuteNonQuery()
    '        objConn.Close()
    '    Catch ex As Exception
    '        '' MsgBox("เกิดความผิดพลาดในการประมวลผล [" & ex.Message & "]", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "พบความผิดพลาด")
    '        'Response.Write("")
    '        '"เกิดความผิดพลาดในการประมวลผล [" & ex.Message & "]"
    '        objConn.Close()
    '        NumSQL = -1
    '        Return NumSQL
    '    End Try
    '    Return NumSQL
    'End Function

    'Public Shared Sub SQL_cmd(ByVal sqlstr As String) ' insert update delete
    '    Dim Command As New MySqlCommand
    '    ' Dim da As SqlDataAdapter
    '    Dim objConn As New MySqlConnection
    '    ' Dim MyDataset As DataSet
    '    Dim Trans As MySqlTransaction

    '    objConn = New MySqlConnection(conn)
    '    objConn.Open()

    '    Trans = objConn.BeginTransaction(IsolationLevel.ReadCommitted) ' ** start transaction

    '    Command.Connection = objConn
    '    Command.Transaction = Trans ' assign transaction to command

    '    Try
    '        Command.CommandText = sqlstr
    '        Command.CommandType = CommandType.Text
    '        Command.ExecuteNonQuery()
    '        Trans.Commit()
    '    Catch ex As Exception
    '        Trans.Rollback()
    '        Throw
    '    Finally
    '        objConn.Close()
    '    End Try

    'End Sub

    'Public Shared Function SQL_cmd2(ByVal sqlstr As String) As String ' insert update delete
    '    Dim Command As New MySqlCommand
    '    ' Dim da As SqlDataAdapter
    '    Dim objConn As New MySqlConnection
    '    ' Dim MyDataset As DataSet
    '    Dim Trans As MySqlTransaction
    '    Dim result As String = ""

    '    objConn = New MySqlConnection(conn)
    '    objConn.Open()

    '    Trans = objConn.BeginTransaction(IsolationLevel.ReadCommitted) ' ** start transaction

    '    Command.Connection = objConn
    '    Command.Transaction = Trans ' assign transaction to command

    '    Try
    '        Command.CommandText = sqlstr
    '        Command.CommandType = CommandType.Text
    '        Command.ExecuteNonQuery()
    '        Trans.Commit()
    '    Catch ex As Exception
    '        Trans.Rollback()
    '        result = ex.Message.ToString
    '        Throw
    '    Finally
    '        objConn.Close()
    '    End Try
    '    Return result
    'End Function

    'Public Shared Function SQL_cmd2_1(ByVal sqlstr As String) As String
    '    'Create by Cheamchit : insert update delete check rows effect
    '    Dim Command As New MySqlCommand
    '    ' Dim da As SqlDataAdapter
    '    Dim objConn As New MySqlConnection
    '    ' Dim MyDataset As DataSet
    '    Dim Trans As MySqlTransaction
    '    Dim result As String = ""
    '    Dim rtn As Integer = -70

    '    objConn = New MySqlConnection(conn)
    '    objConn.Open()

    '    Trans = objConn.BeginTransaction(IsolationLevel.ReadCommitted) ' ** start transaction

    '    Command.Connection = objConn
    '    Command.Transaction = Trans ' assign transaction to command

    '    Try
    '        Command.CommandText = sqlstr
    '        Command.CommandType = CommandType.Text
    '        rtn = Command.ExecuteNonQuery() ' For UPDATE, INSERT, and DELETE statements, the return value is the number of rows affected by the command. 
    '        If rtn > 0 Then
    '            Trans.Commit()
    '        Else
    '            result = "ไม่สามารถทำได้"
    '            Trans.Rollback()
    '        End If
    '    Catch ex As Exception
    '        Trans.Rollback()
    '        result = ex.Message.ToString
    '        Throw
    '    Finally
    '        objConn.Close()
    '    End Try
    '    Return result
    'End Function

    'Public Shared Function SQL_cmd2_manySQL(ByVal sqlstr1 As String, ByVal sqlstr2 As String, ByVal sqlstr3 As String, ByVal sqlstr4 As String) As String
    '    'Create by Cheamchit : insert update delete check rows effect
    '    Dim Command As New MySqlCommand
    '    ' Dim da As SqlDataAdapter
    '    Dim objConn As New MySqlConnection
    '    ' Dim MyDataset As DataSet
    '    Dim Trans As MySqlTransaction
    '    Dim result As String = ""
    '    Dim rtn1 As Integer = -50
    '    Dim rtn2 As Integer = -60
    '    Dim rtn3 As Integer = -70
    '    Dim rtn4 As Integer = -80

    '    objConn = New MySqlConnection(conn)
    '    objConn.Open()

    '    Trans = objConn.BeginTransaction(IsolationLevel.ReadCommitted) ' ** start transaction

    '    Command.Connection = objConn
    '    Command.Transaction = Trans ' assign transaction to command

    '    Try
    '        Command.CommandText = sqlstr1
    '        Command.CommandType = CommandType.Text
    '        rtn1 = Command.ExecuteNonQuery()

    '        Command.CommandText = sqlstr2
    '        Command.CommandType = CommandType.Text
    '        rtn2 = Command.ExecuteNonQuery()

    '        Command.CommandText = sqlstr3
    '        Command.CommandType = CommandType.Text
    '        rtn3 = Command.ExecuteNonQuery()

    '        Command.CommandText = sqlstr4
    '        Command.CommandType = CommandType.Text
    '        rtn4 = Command.ExecuteNonQuery()


    '        'If (rtn1 > 0) And (rtn2 > 0) And (rtn3 > 0) And (rtn4 > 0) Then
    '        Trans.Commit()
    '        'Else
    '        'result = "ไม่สามารถ แก้ไขรหัสหัวข้อหลักทั้งหมดได้"
    '        'Trans.Rollback()
    '        'End If
    '    Catch ex As Exception
    '        Trans.Rollback()
    '        result = ex.Message.ToString
    '        Throw
    '    Finally
    '        objConn.Close()
    '    End Try
    '    Return result
    'End Function


    Public Shared Function SQL_result(ByVal rsData As DataTable, ByVal Field As Object, ByVal i As Integer) As Object
        SQL_result = rsData.Rows(i).Item(Field)
    End Function

    Public Shared Function GenId(ByVal tableName As String, ByVal field As String) As String
        Dim sql As String = ""
        sql = " select isnull(max(cast(" & field & " as int)),0)+1 as genid from " & tableName & ""
        Dim dt As Data.DataTable
        dt = SQL_exec(sql)
        GenId = SQL_result(dt, "genid", 0)
    End Function

    Public Shared Function SQL_execStore(ByVal StoreName As String, ByVal cmd As SqlCommand) As DataTable
        Dim objConn As New SqlClient.SqlConnection
        Dim Command As New SqlDataAdapter
        Dim MyTable As New DataTable
        Dim ds As New DataSet

        objConn = New SqlConnection(conn)
        objConn.Open()

        cmd.Connection = objConn
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = StoreName

        Command = New SqlDataAdapter(cmd)
        Command.Fill(ds)

        Command = Nothing
        objConn.Close()
        objConn = Nothing

        If ds.Tables.Count > 0 Then
            MyTable = ds.Tables(0)
        End If
        Return MyTable


    End Function

    '   CREATE By KanthiraN on 2017-08-01
    Public Shared Function SQL_cmd_SP(ByVal sqlstr As String, Optional ByVal Parameters As Specialized.ListDictionary = Nothing) As String ' insert update delete
        Dim Command As New SqlCommand
        ' Dim da As SqlDataAdapter
        Dim objConn As New SqlConnection
        ' Dim MyDataset As DataSet
        Dim Trans As SqlTransaction
        Dim result As String = ""

        objConn = New SqlConnection(conn)
        objConn.Open()

        Trans = objConn.BeginTransaction(IsolationLevel.ReadCommitted) ' ** start transaction

        Command.Connection = objConn
        Command.Transaction = Trans ' assign transaction to command

        Try
            Command.CommandText = sqlstr
            Dim ArrPar(Parameters.Count - 1) As DictionaryEntry

            Parameters.CopyTo(ArrPar, 0)

            For i = 0 To ArrPar.Length - 1
                Command.Parameters.AddWithValue(ArrPar(i).Key, ArrPar(i).Value)
            Next

            Command.CommandType = CommandType.StoredProcedure
            Command.CommandTimeout = 0
            Command.ExecuteNonQuery()
            Trans.Commit()
        Catch ex As Exception
            Trans.Rollback()
            result = ex.Message.ToString
            Throw
        Finally
            objConn.Close()
        End Try
        Return result
    End Function

    Public Shared Function SQL_cmd_SP2(ByVal sqlstr As String, Optional ByVal Parameters() As SqlParameter = Nothing) As String ' insert update delete
        Dim Command As New SqlCommand
        ' Dim da As SqlDataAdapter
        Dim objConn As New SqlConnection
        ' Dim MyDataset As DataSet
        Dim Trans As SqlTransaction
        Dim result As String = ""

        objConn = New SqlConnection(conn)
        objConn.Open()

        Trans = objConn.BeginTransaction(IsolationLevel.ReadCommitted) ' ** start transaction

        Command.Connection = objConn
        Command.Transaction = Trans ' assign transaction to command

        Try
            Command.CommandText = sqlstr

            'Dim ArrPar(Parameters.Count - 1) As DictionaryEntry
            'Parameters.CopyTo(ArrPar, 0)
            'For i = 0 To ArrPar.Length - 1
            '    Command.Parameters.AddWithValue(ArrPar(i).Key, ArrPar(i).Value)
            'Next

            Command.Parameters.AddRange(Parameters)

            Command.CommandType = CommandType.StoredProcedure
            Command.CommandTimeout = 0
            Command.ExecuteNonQuery()
            Trans.Commit()
        Catch ex As Exception
            Trans.Rollback()
            result = ex.Message.ToString
            Throw
        Finally
            objConn.Close()
        End Try
        Return result
    End Function

    ' Create BY KanthiraN on 2017-08-01
    Public Shared Function SQL_execStore(ByVal StoreName As String, Optional ByVal Parameters As Specialized.ListDictionary = Nothing) As DataTable

        Dim connection As New SqlConnection
        Dim adapter As New SqlDataAdapter
        Dim command = New SqlCommand()
        Dim MyTable As New Data.DataTable


        connection = New SqlConnection(conn)

        connection.Open()
        command.Connection = connection
        command.CommandType = CommandType.StoredProcedure
        command.CommandTimeout = 0
        command.CommandText = StoreName

        Dim ArrPar(Parameters.Count - 1) As DictionaryEntry

        Parameters.CopyTo(ArrPar, 0)

        For i = 0 To ArrPar.Length - 1
            command.Parameters.AddWithValue(ArrPar(i).Key, ArrPar(i).Value)
        Next

        adapter = New SqlDataAdapter(command)
        adapter.Fill(MyTable)


        adapter = Nothing
        connection.Close()

        Return MyTable

    End Function

    Public Shared Function SQL_execStore2(ByVal StoreName As String, Optional ByVal Parameters() As SqlParameter = Nothing) As DataTable

        Dim connection As New SqlConnection
        Dim adapter As New SqlDataAdapter
        Dim command = New SqlCommand
        Dim MyTable As New Data.DataTable


        connection = New SqlConnection(conn)

        connection.Open()
        command.Connection = connection

        command.CommandText = StoreName
        command.CommandType = CommandType.StoredProcedure
        command.CommandTimeout = 0

        command.Parameters.AddRange(Parameters)
        adapter = New SqlDataAdapter(command)
        adapter.Fill(MyTable)


        adapter = Nothing
        connection.Close()
        command.Dispose()


        Return MyTable

    End Function

End Class


