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
        Private Shared _ConnectionString As [String] = ConfigurationManager.ConnectionStrings("constr").ConnectionString
        Shared dt As New DataTable()

        Public Shared Function getgetSqlConnection() As String
            Return _ConnectionString
        End Function


        Public Shared Function getData(_sql As [String]) As DataTable
            dt = New DataTable()


            Using conn = New SqlConnection(_ConnectionString)
                conn.Open()
                Dim cmd As New SqlCommand(_sql, conn)
                Dim daPath As New SqlDataAdapter(cmd)
                daPath.Fill(dt)
                conn.Close()
            End Using
            Return dt
        End Function

        Public Shared Function getData(_sql As [String], param As SqlParameter()) As DataTable
            dt = New DataTable()

            Using conn = New SqlConnection(_ConnectionString)
                conn.Open()
                Dim cmd As New SqlCommand(_sql, conn)
                For Each sqlParam As SqlParameter In param
                    If sqlParam IsNot Nothing Then
                        cmd.Parameters.Add(sqlParam)
                    End If
                Next
                Dim daPath As New SqlDataAdapter(cmd)
                daPath.Fill(dt)
                conn.Close()
            End Using
            Return dt
        End Function

        Public Shared Function getDataOne(_sql As [String]) As Object
            Dim temp As Object = Nothing
            Using conn = New SqlConnection(_ConnectionString)
                conn.Open()
                Dim cmd As New SqlCommand(_sql, conn)
                temp = cmd.ExecuteScalar()
                conn.Close()
            End Using
            Return temp
        End Function


        Public Shared Function getDataOne(_sql As [String], param As SqlParameter()) As Object
            Dim temp As Object = Nothing
            Using conn = New SqlConnection(_ConnectionString)
                conn.Open()
                Dim cmd As New SqlCommand(_sql, conn)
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

        Public Shared Sub updateData(_sql As [String])

            Using conn = New SqlConnection(_ConnectionString)
                conn.Open()
                Dim cmd As New SqlCommand(_sql, conn)
                cmd.ExecuteNonQuery()
                conn.Close()
            End Using
        End Sub


        Public Shared Sub updateData(_sql As [String], param As SqlParameter())

            Using conn = New SqlConnection(_ConnectionString)
                conn.Open()
                Dim cmd As New SqlCommand(_sql, conn)
                For Each sqlParam As SqlParameter In param
                    If sqlParam IsNot Nothing Then
                        cmd.Parameters.Add(sqlParam)
                    End If
                Next
                cmd.ExecuteNonQuery()
                conn.Close()
            End Using
        End Sub


        Public Shared Function insertData(databaseName As [String], param As SqlParameter()) As Object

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


        Private Shared Function getSqlUpdate(databaseName As [String], param As SqlParameter()) As [String]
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


        Public Shared Sub updateData(databaseName As [String], param As SqlParameter(), where As [String])

            Dim sql As [String] = getSqlUpdate(databaseName, param) + where
            updateData(sql, param)
        End Sub

        Public Shared Sub updateData(databaseName As [String], param As SqlParameter(), where As [String], whereParam As SqlParameter())

            Dim sql As [String] = getSqlUpdate(databaseName, param) + where
            Using conn = New SqlConnection(_ConnectionString)
                conn.Open()
                Dim cmd As New SqlCommand(sql, conn)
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


        Public Shared Sub updateData(databaseName As [String], param As SqlParameter(), whereParam As SqlParameter())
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

        Public Shared Sub deleteData(databaseName As [String], where As [String], whereParam As SqlParameter())

            Dim sql As [String] = "  DELETE FROM " + databaseName + " " + where
            Using conn = New SqlConnection(_ConnectionString)
                conn.Open()
                Dim cmd As New SqlCommand(sql, conn)

                For Each sqlParam As SqlParameter In whereParam
                    cmd.Parameters.Add(sqlParam)
                Next
                cmd.ExecuteNonQuery()
                conn.Close()
            End Using
        End Sub


        Public Shared Sub deleteData(databaseName As [String], whereParam As SqlParameter())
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
                For Each sqlParam As SqlParameter In whereParam
                    If sqlParam IsNot Nothing Then
                        cmd.Parameters.Add(sqlParam)
                    End If
                Next
                cmd.ExecuteNonQuery()
                conn.Close()
            End Using
        End Sub

        Public Shared Function checkData(databaseName As [String], whereParam As SqlParameter()) As [Boolean]
            Dim sql As [String] = ""
            dt = New DataTable()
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
                For Each sqlParam As SqlParameter In whereParam
                    If sqlParam IsNot Nothing Then
                        cmd.Parameters.Add(sqlParam)
                    End If
                Next
                Dim daPath As New SqlDataAdapter(cmd)
                daPath.Fill(dt)
                conn.Close()
            End Using
            Return dt.Rows.Count > 0
        End Function


        Public Shared Function checkDataN(databaseName As [String], whereParam As SqlParameter()) As [Boolean]
            Dim sql As [String] = ""
            dt = New DataTable()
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
                For Each sqlParam As SqlParameter In whereParam
                    If sqlParam IsNot Nothing Then
                        cmd.Parameters.Add(sqlParam)
                    End If
                Next
                Dim daPath As New SqlDataAdapter(cmd)
                daPath.Fill(dt)
                conn.Close()
            End Using
            Return dt.Rows.Count > 0
        End Function

        Public Shared Function checkData(databaseName As [String], whereParam As SqlParameter(), oldId As [String]) As [Boolean]
            Dim sql As [String] = ""
            dt = New DataTable()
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
                For Each sqlParam As SqlParameter In whereParam
                    If sqlParam IsNot Nothing Then
                        cmd.Parameters.Add(sqlParam)
                    End If
                Next
                Dim daPath As New SqlDataAdapter(cmd)
                daPath.Fill(dt)
                conn.Close()
            End Using
            Return dt.Rows.Count > 0
        End Function



        Public Shared Sub UpdateUsedData(databaseName As [String], columnName As [String], Id As [String])

            Dim sql As [String] = " update  " + databaseName + " set isUsed = 'Y'  " + " where " + columnName + " ='" + Id + "' " + " and ( isUse != 'Y' or isUse is null) "
            updateData(sql)
        End Sub


        Public Shared Sub UpdateUsedData(databaseName As [String], whereParam As SqlParameter())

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
                For Each sqlParam As SqlParameter In whereParam
                    If sqlParam IsNot Nothing Then
                        cmd.Parameters.Add(sqlParam)
                    End If
                Next
                cmd.ExecuteNonQuery()
                conn.Close()
            End Using


        End Sub

        Public Shared Function selectCode(databaseName As [String], whereParam As SqlParameter()) As [String]
            Dim sql As [String] = ""
            Dim temp As [String] = ""
            dt = New DataTable()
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
                For Each sqlParam As SqlParameter In whereParam
                    If sqlParam IsNot Nothing Then
                        cmd.Parameters.Add(sqlParam)
                    End If
                Next
                Dim daPath As New SqlDataAdapter(cmd)
                daPath.Fill(dt)
                conn.Close()
            End Using

            If dt.Rows.Count > 0 AndAlso dt.Rows(0)(0).ToString().Length > 0 Then
                Dim prefix As [String] = whereParam(0).Value.ToString()
                Dim suffix As [String] = dt.Rows(0)(0).ToString().Replace(prefix, "")
                Dim tempInt As Int64 = Convert.ToInt64(suffix)
                tempInt += 1
                temp = tempInt.ToString()
                temp = temp.PadLeft(suffix.Length, "0"c)
                temp = prefix + temp
            End If

            Return temp
        End Function

        Public Shared Sub TextSearch(userId As [String], report As [String], textSearch__1 As [String])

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








        Public Shared Function convertDateToString([date] As [String]) As [String]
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


        Public Shared Function DateToString([Date] As DateTime) As [String]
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



        Public Shared Function StringToDate(StringDate As [String]) As Object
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


        Public Shared Function StringToDate2(StringDate As [String]) As Object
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

        Public Shared Function DateToString2([Date] As DateTime) As [String]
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

        Public Shared Function DTS(DateInput As String) As [String]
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