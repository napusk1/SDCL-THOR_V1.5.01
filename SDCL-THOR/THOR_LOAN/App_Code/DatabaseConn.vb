Imports Microsoft.VisualBasic
Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Configuration
Imports System.Linq
Imports System.Web
Imports System.Globalization


Namespace Utility
    Public Class DatabaseConn
        'WBSDatasourceConnectionString
        Private Shared _ConnectionString As [String] = ConfigurationManager.ConnectionStrings("AppConnectionString").ConnectionString
        'Shared MyTable1 As New DataTable()

        Public Shared Function getgetSqlConnection() As String
            Return _ConnectionString
        End Function


        Public Shared Function getData(ByVal _sql As [String]) As DataTable
            'Dim MyTable1 As New Data.DataTable
            Dim MyTable1 As New Data.DataTable

            Using conn = New SqlConnection(_ConnectionString)
                conn.Open()
                Dim cmd As New SqlCommand(_sql, conn)
                cmd.CommandTimeout = 0
                Dim daPath As New SqlDataAdapter(cmd)
                daPath.Fill(MyTable1)
                conn.Close()
            End Using
            Return MyTable1
        End Function

        Public Shared Function getData(ByVal _sql As [String], ByVal param As SqlParameter()) As DataTable
            Dim MyTable1 As New Data.DataTable

            Using conn = New SqlConnection(_ConnectionString)

                conn.Open()
                Dim cmd As New SqlCommand(_sql, conn)
                cmd.CommandTimeout = 0
                For Each sqlParam As SqlParameter In param
                    If sqlParam IsNot Nothing Then
                        cmd.Parameters.Add(sqlParam)
                    End If
                Next
                Dim daPath As New SqlDataAdapter(cmd)
                daPath.Fill(MyTable1)
                conn.Close()
            End Using
            Return MyTable1
        End Function

        Public Shared Function getDataOne(ByVal _sql As [String]) As Object
            Dim temp As Object = Nothing
            Using conn = New SqlConnection(_ConnectionString)
                conn.Open()
                Dim cmd As New SqlCommand(_sql, conn)
                cmd.CommandTimeout = 0
                temp = cmd.ExecuteScalar()
                conn.Close()
            End Using
            Return temp
        End Function


        Public Shared Function getDataOne(ByVal _sql As [String], ByVal param As SqlParameter()) As Object
            Dim temp As Object = Nothing
            Using conn = New SqlConnection(_ConnectionString)
                conn.Open()
                Dim cmd As New SqlCommand(_sql, conn)
                cmd.CommandTimeout = 0
                For Each sqlParam As SqlParameter In param
                    If sqlParam IsNot Nothing Then
                        cmd.Parameters.Add(sqlParam)
                    End If
                Next
                temp = cmd.ExecuteScalar()
                conn.Close()
            End Using
            Return temp
        End Function

        Public Shared Sub updateData(ByVal _sql As [String])

            Using conn = New SqlConnection(_ConnectionString)
                conn.Open()
                Dim cmd As New SqlCommand(_sql, conn)
                cmd.CommandTimeout = 0
                cmd.ExecuteNonQuery()
                conn.Close()
            End Using
        End Sub


        Public Shared Sub updateData(ByVal _sql As [String], ByVal param As SqlParameter())

            Using conn = New SqlConnection(_ConnectionString)
                conn.Open()
                Dim cmd As New SqlCommand(_sql, conn)
                cmd.CommandTimeout = 0
                For Each sqlParam As SqlParameter In param
                    If sqlParam IsNot Nothing Then
                        cmd.Parameters.Add(sqlParam)
                    End If
                Next
                cmd.ExecuteNonQuery()
                conn.Close()
            End Using
        End Sub

        Public Shared Sub insertDatCmd(ByVal _sql As [String], ByVal param As SqlParameter())

            Using conn = New SqlConnection(_ConnectionString)
                conn.Open()
                Dim cmd As New SqlCommand(_sql, conn)
                cmd.CommandTimeout = 0
                For Each sqlParam As SqlParameter In param
                    If sqlParam IsNot Nothing Then
                        cmd.Parameters.Add(sqlParam)
                    End If
                Next
                cmd.ExecuteNonQuery()
                conn.Close()
            End Using
        End Sub


        Public Shared Function insertData(ByVal databaseName As [String], ByVal param As SqlParameter()) As Object

            Dim sqlPrefix As [String] = "  INSERT INTO  " + databaseName + " ( "
            Dim sqlSuffix As [String] = ""
            Dim i As Integer = 0

            For Each sqlParam As SqlParameter In param
                If sqlParam IsNot Nothing Then
                    If i = 0 Then
                        i += 1
                    Else
                        sqlPrefix += ","

                        sqlSuffix += ","
                    End If
                    sqlPrefix += sqlParam.ParameterName
                    sqlSuffix += sqlParam.ParameterName
                End If
            Next


            Dim sql As [String] = sqlPrefix.Replace("@", "") + " ) VALUES (" + sqlSuffix + "); "

            Return getDataOne(sql, param)
        End Function


        Private Shared Function getSqlUpdate(ByVal databaseName As [String], ByVal param As SqlParameter()) As [String]
            Dim sql As [String] = "  Update " + databaseName + " set "
            Dim i As Integer = 0

            For Each sqlParam As SqlParameter In param
                If sqlParam IsNot Nothing Then
                    If i = 0 Then
                        i += 1
                    Else

                        sql += ","
                    End If
                    sql += sqlParam.ParameterName.Replace("@", "") + "=" + sqlParam.ParameterName
                End If
            Next


            Return sql
        End Function


        Public Shared Sub updateData(ByVal databaseName As [String], ByVal param As SqlParameter(), where As [String])

            Dim sql As [String] = getSqlUpdate(databaseName, param) + where
            updateData(sql, param)
        End Sub

        Public Shared Sub updateData(ByVal databaseName As [String], ByVal param As SqlParameter(), ByVal where As [String], ByVal whereParam As SqlParameter())

            Dim sql As [String] = getSqlUpdate(databaseName, param) + where
            Using conn = New SqlConnection(_ConnectionString)
                conn.Open()
                Dim cmd As New SqlCommand(sql, conn)
                cmd.CommandTimeout = 0
                For Each sqlParam As SqlParameter In param
                    If sqlParam IsNot Nothing Then
                        cmd.Parameters.Add(sqlParam)
                    End If
                Next
                For Each sqlParam As SqlParameter In whereParam
                    If sqlParam IsNot Nothing Then
                        cmd.Parameters.Add(sqlParam)
                    End If
                Next
                cmd.ExecuteNonQuery()
                conn.Close()
            End Using
        End Sub


        Public Shared Sub updateData(ByVal databaseName As [String], ByVal param As SqlParameter(), ByVal whereParam As SqlParameter())
            Dim sql As [String] = getSqlUpdate(databaseName, param)
            Dim i As Integer = 0
            For Each sqlParam As SqlParameter In whereParam
                If sqlParam IsNot Nothing Then
                    If i = 0 Then
                        sql += " where "
                        i += 1
                    Else
                        sql += " and "
                    End If
                    sql += sqlParam.ParameterName.Replace("@", "") + "=" + sqlParam.ParameterName
                End If
            Next

            Using conn = New SqlConnection(_ConnectionString)
                conn.Open()
                Dim cmd As New SqlCommand(sql, conn)
                cmd.CommandTimeout = 0
                For Each sqlParam As SqlParameter In param
                    If sqlParam IsNot Nothing Then
                        cmd.Parameters.Add(sqlParam)
                    End If
                Next
                For Each sqlParam As SqlParameter In whereParam
                    If sqlParam IsNot Nothing Then
                        cmd.Parameters.Add(sqlParam)
                    End If
                Next
                cmd.ExecuteNonQuery()
                conn.Close()
            End Using
        End Sub

        Public Shared Sub deleteData(ByVal databaseName As [String], ByVal where As [String], ByVal whereParam As SqlParameter())

            Dim sql As [String] = "  DELETE FROM " + databaseName + " " + where
            Using conn = New SqlConnection(_ConnectionString)
                conn.Open()
                Dim cmd As New SqlCommand(sql, conn)
                cmd.CommandTimeout = 0
                For Each sqlParam As SqlParameter In whereParam
                    cmd.Parameters.Add(sqlParam)
                Next
                cmd.ExecuteNonQuery()
                conn.Close()
            End Using
        End Sub


        Public Shared Sub deleteData(ByVal databaseName As [String], ByVal whereParam As SqlParameter())
            Dim sql As [String] = "  DELETE FROM " + databaseName + " "
            Dim i As Integer = 0
            For Each sqlParam As SqlParameter In whereParam
                If sqlParam IsNot Nothing Then
                    If i = 0 Then
                        sql += " where "
                        i += 1
                    Else
                        sql += " and "
                    End If
                    sql += sqlParam.ParameterName.Replace("@", "") + "=" + sqlParam.ParameterName
                End If
            Next

            Using conn = New SqlConnection(_ConnectionString)
                conn.Open()
                Dim cmd As New SqlCommand(sql, conn)
                cmd.CommandTimeout = 0
                For Each sqlParam As SqlParameter In whereParam
                    If sqlParam IsNot Nothing Then
                        cmd.Parameters.Add(sqlParam)
                    End If
                Next
                cmd.ExecuteNonQuery()
                conn.Close()
            End Using
        End Sub


        Public Shared Function checkData(ByVal databaseName As [String], ByVal whereParam As SqlParameter()) As [Boolean]
            Dim sql As [String] = ""
            Dim MyTable1 As New Data.DataTable
            Dim i As Integer = 0
            For Each sqlParam As SqlParameter In whereParam
                If sqlParam IsNot Nothing Then
                    If i = 0 Then
                        sql = "  select " + sqlParam.ParameterName.Replace("@", "") + " FROM " + databaseName + " "
                        sql += " where "
                        sql += sqlParam.ParameterName.Replace("@", "") + "=" + sqlParam.ParameterName
                        i += 1
                    Else
                        sql += " and "
                        sql += sqlParam.ParameterName.Replace("@", "") + "=" + sqlParam.ParameterName
                    End If
                End If
            Next

            Using conn = New SqlConnection(_ConnectionString)
                conn.Open()
                Dim cmd As New SqlCommand(sql, conn)
                cmd.CommandTimeout = 0
                For Each sqlParam As SqlParameter In whereParam
                    If sqlParam IsNot Nothing Then
                        cmd.Parameters.Add(sqlParam)
                    End If
                Next
                Dim daPath As New SqlDataAdapter(cmd)
                daPath.Fill(MyTable1)
                conn.Close()
            End Using
            Return MyTable1.Rows.Count > 0
        End Function


        Public Shared Function checkDataN(ByVal databaseName As [String], ByVal whereParam As SqlParameter()) As [Boolean]
            Dim sql As [String] = ""
            Dim MyTable1 As New Data.DataTable
            Dim i As Integer = 0
            For Each sqlParam As SqlParameter In whereParam
                If sqlParam IsNot Nothing Then
                    If i = 0 Then
                        sql = "  select " + sqlParam.ParameterName.Replace("@", "") + " FROM " + databaseName + " "
                        sql += " where "
                        sql += sqlParam.ParameterName.Replace("@", "") + "!=" + sqlParam.ParameterName
                        i += 1
                    Else
                        sql += " and "
                        sql += sqlParam.ParameterName.Replace("@", "") + "=" + sqlParam.ParameterName
                    End If
                End If
            Next

            Using conn = New SqlConnection(_ConnectionString)
                conn.Open()
                Dim cmd As New SqlCommand(sql, conn)
                cmd.CommandTimeout = 0
                For Each sqlParam As SqlParameter In whereParam
                    If sqlParam IsNot Nothing Then
                        cmd.Parameters.Add(sqlParam)
                    End If
                Next
                Dim daPath As New SqlDataAdapter(cmd)
                daPath.Fill(MyTable1)
                conn.Close()
            End Using
            Return MyTable1.Rows.Count > 0
        End Function

        Public Shared Function checkData(ByVal databaseName As [String], ByVal whereParam As SqlParameter(), ByVal oldId As [String]) As [Boolean]
            Dim sql As [String] = ""
            Dim MyTable1 As New Data.DataTable
            Dim i As Integer = 0
            For Each sqlParam As SqlParameter In whereParam
                If sqlParam IsNot Nothing Then
                    If i = 0 Then
                        sql = "  select " + sqlParam.ParameterName.Replace("@", "") + " FROM " + databaseName + " "
                        sql += " where "
                        sql += sqlParam.ParameterName.Replace("@", "") + "!='" + oldId + "' "
                        sql += " and "
                        i += 1
                    Else
                        sql += " and "
                    End If
                    sql += sqlParam.ParameterName.Replace("@", "") + "=" + sqlParam.ParameterName
                End If
            Next

            Using conn = New SqlConnection(_ConnectionString)
                conn.Open()
                Dim cmd As New SqlCommand(sql, conn)
                cmd.CommandTimeout = 0
                For Each sqlParam As SqlParameter In whereParam
                    If sqlParam IsNot Nothing Then
                        cmd.Parameters.Add(sqlParam)
                    End If
                Next
                Dim daPath As New SqlDataAdapter(cmd)
                daPath.Fill(MyTable1)
                conn.Close()
            End Using
            Return MyTable1.Rows.Count > 0
        End Function



        Public Shared Sub UpdateUsedData(ByVal databaseName As [String], ByVal columnName As [String], Id As [String])

            Dim sql As [String] = " update  " + databaseName + " set isUsed = 'Y'  " + " where " + columnName + " ='" + Id + "' " + " and ( isUse != 'Y' or isUse is null) "
            updateData(sql)
        End Sub


        Public Shared Sub UpdateUsedData(ByVal databaseName As [String], ByVal whereParam As SqlParameter())

            Dim sql As [String] = " update  " + databaseName + " set isUse = 'Y'  "
            Dim i As Integer = 0
            For Each sqlParam As SqlParameter In whereParam
                If sqlParam IsNot Nothing Then
                    If i = 0 Then
                        sql += " where "
                        i += 1
                    Else
                        sql += " and "
                    End If
                    sql += sqlParam.ParameterName.Replace("@", "") + "=" + sqlParam.ParameterName
                End If
            Next
            sql += " and ( isUse != 'Y' or isUse is null) "


            Using conn = New SqlConnection(_ConnectionString)
                conn.Open()
                Dim cmd As New SqlCommand(sql, conn)
                cmd.CommandTimeout = 0
                For Each sqlParam As SqlParameter In whereParam
                    If sqlParam IsNot Nothing Then
                        cmd.Parameters.Add(sqlParam)
                    End If
                Next
                cmd.ExecuteNonQuery()
                conn.Close()
            End Using


        End Sub

        Public Shared Function selectCode(ByVal databaseName As [String], ByVal whereParam As SqlParameter()) As [String]
            Dim sql As [String] = ""
            Dim temp As [String] = ""
            Dim MyTable1 As New Data.DataTable
            Dim i As Integer = 0
            For Each sqlParam As SqlParameter In whereParam
                If sqlParam IsNot Nothing Then
                    If i = 0 Then
                        sql = "  select max(" + sqlParam.ParameterName.Replace("@", "") + ") FROM " + databaseName + " "
                        sql += " where "
                        sql += sqlParam.ParameterName.Replace("@", "") + " like " + sqlParam.ParameterName + "+'%'"
                        i += 1
                    Else
                        sql += " and "
                        sql += sqlParam.ParameterName.Replace("@", "") + " like " + sqlParam.ParameterName + "+'%'"
                    End If
                End If
            Next

            Using conn = New SqlConnection(_ConnectionString)
                conn.Open()
                Dim cmd As New SqlCommand(sql, conn)
                cmd.CommandTimeout = 0
                For Each sqlParam As SqlParameter In whereParam
                    If sqlParam IsNot Nothing Then
                        cmd.Parameters.Add(sqlParam)
                    End If
                Next
                Dim daPath As New SqlDataAdapter(cmd)
                daPath.Fill(MyTable1)
                conn.Close()
            End Using

            If MyTable1.Rows.Count > 0 AndAlso MyTable1.Rows(0)(0).ToString().Length > 0 Then
                Dim prefix As [String] = whereParam(0).Value.ToString()
                Dim suffix As [String] = MyTable1.Rows(0)(0).ToString().Replace(prefix, "")
                Dim tempInt As Int64 = Convert.ToInt64(suffix)
                tempInt += 1
                temp = tempInt.ToString()
                temp = temp.PadLeft(suffix.Length, "0"c)
                temp = prefix + temp
            End If

            Return temp
        End Function

        Public Shared Sub TextSearch(ByVal userId As [String], report As [String], ByVal textSearch__1 As [String])

            Try
                Dim now As DateTime = DateTime.Now

                Dim param As SqlParameter() = New SqlParameter(1) {}
                param(0) = New SqlParameter("@username", userId)
                param(1) = New SqlParameter("@report", report)
                deleteData("tempSearch", param)

                param = New SqlParameter(3) {}
                param(0) = New SqlParameter("@username", userId)
                param(1) = New SqlParameter("@report", report)
                param(2) = New SqlParameter("@keyword", textSearch__1)
                param(3) = New SqlParameter("@updateDate", now)
                insertData("tempSearch", param)
                'return temp;
            Catch ex As Exception
            End Try

        End Sub




        'Public Shared Function GetStringCheck(ByVal txtTemp As Object, ByVal txtTexlValue As String) As Object
        '    Dim txtValue As String = ""
        '    If (TypeOf txtTemp Is TextBox) Then
        '        Dim NEWTEXT As TextBox = TryCast(txtTemp, TextBox)
        '        Dim dateTemp As Date
        '        If Date.TryParse(MyTable1(0)(txtTexlValue), dateTemp) Then
        '            NEWTEXT.Text = DateToString(dateTemp)
        '        Else
        '            NEWTEXT.Text = MyTable1(0)(txtTexlValue)
        '        End If
        '        Return NEWTEXT
        '    ElseIf (TypeOf txtTemp Is RadioButtonList) Then
        '        Dim ddl As RadioButtonList = TryCast(txtTemp, RadioButtonList)
        '        If ddl.Items.Count > 0 Then
        '            Dim selectedListItem As ListItem = Nothing
        '            selectedListItem = ddl.Items.FindByValue(MyTable1(0)(txtTexlValue))

        '            If selectedListItem IsNot Nothing Then
        '                ddl.SelectedValue = selectedListItem.Value
        '            End If
        '            Return ddl
        '        End If
        '    ElseIf (TypeOf txtTemp Is DropDownList) Then
        '        Dim ddl As DropDownList = TryCast(txtTemp, DropDownList)
        '        If ddl.Items.Count > 0 Then
        '            Dim selectedListItem As ListItem = Nothing
        '            selectedListItem = ddl.Items.FindByValue(MyTable1(0)(txtTexlValue))

        '            If selectedListItem IsNot Nothing Then
        '                ddl.SelectedValue = selectedListItem.Value
        '            End If
        '            Return ddl
        '        End If
        '    End If



        '    Return txtTemp
        'End Function



        Public Shared Function convertDateToString(ByVal [date] As [String]) As [String]
            Dim stringMonth As [String]() = {"", "ม.ค.", "ก.พ.", "มี.ค.", "เม.ย.", "พ.ค.",
                "มิ.ย.", "ก.ค.", "ส.ค.", "ก.ย.", "ต.ค.", "พ.ย.",
                "ธ.ค."}
            Dim returnDate As [String] = ""
            If [date].Length > 7 Then
                Dim str As String() = [date].Split("/"c)
                returnDate = str(0) + " " + stringMonth(Convert.ToInt32(str(1))) + " " + str(2)
            End If
            Return returnDate
        End Function


        Public Shared Function DateToString(ByVal [Date] As DateTime) As [String]
            Dim temp As [String] = ""
            Try
                Dim ThaiCulture As New CultureInfo("th-TH")
                ThaiCulture.DateTimeFormat.ShortDatePattern = "dd/MM/yyyy"
                ThaiCulture.DateTimeFormat.LongTimePattern = "dd/MM/yyyy hh:mm:ss"
                temp = [Date].ToString("dd/MM/yyyy", ThaiCulture)
            Catch ex As Exception
                Return temp
            End Try
            Return temp
        End Function



        Public Shared Function StringToDate(ByVal StringDate As [String]) As Object
            Dim [date] As Object = DBNull.Value
            Try
                Dim dateStr As String() = StringDate.Split("/"c)
                Dim culture As CultureInfo
                If Convert.ToInt32(dateStr(2).Substring(0, 4)) > 2500 Then
                    culture = New CultureInfo("th-TH")
                Else
                    culture = New CultureInfo("en-US")
                End If
                culture.DateTimeFormat.ShortDatePattern = "dd/MM/yyyy"
                [date] = Convert.ToDateTime(StringDate, culture)
            Catch ex As Exception
                Return [date]
            End Try
            Return [date]
        End Function


        Public Shared Function StringToDate2(ByVal StringDate As [String]) As Object
            Dim [date] As Object = DBNull.Value
            Try
                Dim dateStr As String() = StringDate.Split("/"c)
                Dim culture As CultureInfo
                If Convert.ToInt32(dateStr(2).Substring(0, 4)) > 2500 Then
                    culture = New CultureInfo("th-TH")
                Else
                    culture = New CultureInfo("en-US")
                End If
                culture.DateTimeFormat.ShortDatePattern = "yyyyMMdd"
                culture.DateTimeFormat.LongTimePattern = "yyyyMMdd hh:mm:ss"
                [date] = Convert.ToDateTime(StringDate, culture)
            Catch ex As Exception
                Return [date]
            End Try
            Return [date]
        End Function

        Public Shared Function DateToString2(ByVal [Date] As DateTime) As [String]
            Dim temp As [String] = ""
            Try
                Dim ThaiCulture As New CultureInfo("th-TH")
                ThaiCulture.DateTimeFormat.ShortDatePattern = "yyyyMMdd"
                temp = [Date].ToString("yyyyMMdd", ThaiCulture)
            Catch ex As Exception
                Return temp
            End Try
            Return temp
        End Function

        Public Shared Function MyTable1S(ByVal DateInput As String) As [String]
            Dim temp As [String] = ""
            Try

                temp = Utility.DatabaseConn.DateToString2(Utility.DatabaseConn.StringToDate(DateInput))
            Catch ex As Exception
                Return temp
            End Try
            Return temp
        End Function


    End Class
End Namespace