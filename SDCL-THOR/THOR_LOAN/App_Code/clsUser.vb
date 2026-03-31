Imports System.Data.SqlClient
Imports Microsoft.VisualBasic

Public Class clsUser

#Region "Register"

    Public Function getData(Optional ByVal uname As String = "",
                                   Optional ByVal uid As String = "") As Data.DataTable

        Dim dt As New Data.DataTable
        Dim sql As String = ""
        sql = " select user_name,user_id,full_name, "
        sql &= " case when u.usergroupid = 'A|C' then 'C' else u.usergroupid end as usergroupid, "
        sql &= " case when u.usergroupid = 'A|C' then 'ผู้บันทึกข้อมูลหลัก' else UserGroupName end as UserGroupName, "
        sql &= " REPLACE(user_id, '-', '') user_id11 "
        sql &= " From mas_users u inner join UserGroup g on "
        sql &= " u.usergroupid = g.usergroupid "
        sql &= " where 1=1 and u.usergroupid != 'A'"

        If uname <> "" Then
            sql &= " and user_name Like '%" & uname & "%'"
        End If

        If uid <> "" Then
            sql &= " and User_Id='" & uid & "'"
        End If

        sql &= " Order by User_Name,User_Id"

        dt = clsCommand.SQL_exec(sql)

        Return dt

    End Function
    Public Function getDataAdmin(Optional ByVal uname As String = "",
                                   Optional ByVal uid As String = "") As Data.DataTable

        Dim dt As New Data.DataTable
        Dim sql As String = ""
        sql = " select user_name,user_id,full_name,u.usergroupid, "
        sql &= " UserGroupName, "
        sql &= " REPLACE(user_id, '-', '') user_id11 "
        sql &= " From mas_users u inner join UserGroup g on "
        sql &= " u.usergroupid = g.usergroupid and (u.usergroupid = 'A' or u.usergroupid = 'A|C') "
        sql &= " where 1=1 "

        If uname <> "" Then
            sql &= " and user_name Like '%" & uname & "%'"
        End If

        If uid <> "" Then
            sql &= " and User_Id='" & uid & "'"
        End If

        sql &= " Order by User_Name,User_Id"

        dt = clsCommand.SQL_exec(sql)

        Return dt

    End Function
    Public Function getDataNoAdmin(Optional ByVal uname As String = "",
                                   Optional ByVal uid As String = "") As Data.DataTable

        Dim dt As New Data.DataTable
        Dim sql As String = ""
        sql = " select user_name,user_id,full_name,u.usergroupid, "
        sql &= " UserGroupName, "
        sql &= " REPLACE(user_id, '-', '') user_id11 "
        sql &= " From mas_users u inner join UserGroup g on "
        sql &= " u.usergroupid = g.usergroupid and u.usergroupid = 'C' "
        sql &= " where 1=1 "

        If uname <> "" Then
            sql &= " and user_name Like '%" & uname & "%'"
        End If

        If uid <> "" Then
            sql &= " and User_Id='" & uid & "'"
        End If

        sql &= " Order by User_Name,User_Id"

        dt = clsCommand.SQL_exec(sql)

        Return dt

    End Function
    Public Function getDataByPrimarykey(Optional ByVal uname As String = "") As Data.DataTable

        Dim dt As New Data.DataTable
        Dim sql As String = ""
        sql = " select user_name,user_id,full_name,  "
        sql &= " case when usergroupid = 'A|C' then 'C' else usergroupid end as usergroupid "
        sql &= " From mas_users "
        sql &= " where 1=1 "

        If uname <> "" Then
            sql &= " and user_name = '" & uname & "'"
        End If

        sql &= " Order by User_Name,User_Id"

        dt = clsCommand.SQL_exec(sql)

        Return dt

    End Function
    Public Function getDataByPrimarykey_signin(Optional ByVal uname As String = "") As Data.DataTable

        Dim dt As New Data.DataTable
        Dim sql As String = ""
        sql = " select user_name,user_id,full_name,  "
        sql &= " usergroupid "
        sql &= " From mas_users "
        sql &= " where 1=1 "

        If uname <> "" Then
            sql &= " and user_name = '" & uname & "'"
        End If

        sql &= " Order by User_Name,User_Id"

        dt = clsCommand.SQL_exec(sql)

        Return dt

    End Function

    Public Function getDataWithProject(Optional ByVal uname As String = "",
                                 Optional ByVal uid As String = "", Optional ByVal usergroupid As Integer = 0) As Data.DataTable

        Dim dt As New Data.DataTable
        Dim sql As String = ""
        sql = " select user_name,user_id,full_name,u.usergroupid, "
        sql &= " UserGroupName,up.projectid,p.projectname "
        sql &= " From mas_users u inner join UserGroup g on "
        sql &= " u.usergroupid = g.usergroupid inner join mas_users_project up "
        sql &= " on u.user_name = up.user_name inner join project p "
        sql &= " on up.projectid = p.projectid "
        sql &= " where 1=1 "

        If uname <> "" Then
            sql &= " and user_name = '" & uname & "'"
        End If

        If uid <> "" Then
            sql &= " and User_Id='" & uid & "'"
        End If

        If usergroupid <> "" Then
            sql &= " and u.usergroupid='" & usergroupid & "'"
        End If
        sql &= " Order by User_Name,User_Id"

        dt = clsCommand.SQL_exec(sql)

        Return dt

    End Function

    Public Function getUserProject(Optional ByVal uname As String = "",
                                 Optional ByVal projectid As String = "") As Data.DataTable

        Dim dt As New Data.DataTable
        Dim sql As String = ""
        sql = " select user_name,projectid from mas_users_project "
        sql &= " where 1=1 "

        If uname <> "" Then
            sql &= " and user_name = '" & uname & "'"
        End If

        If projectid <> "" Then
            sql &= " and projectid='" & projectid & "'"
        End If


        sql &= " Order by User_Name,projectid"

        dt = clsCommand.SQL_exec(sql)

        Return dt

    End Function

    Public Function insertData(ByVal tbluser As Hashtable, ByVal oUser As Employee, ByVal arrp As ArrayList) As String
        Dim msg As String = ""
        Dim sql As String = ""
        Dim rs As String = ""

        sql = "  INSERT INTO mas_users"
        sql &= "   (User_Name"
        sql &= "   ,User_Id"
        sql &= "   ,full_name"
        sql &= "   ,usergroupid)"
        sql &= " VALUES "
        sql &= "   ('" & tbluser("user_name") & "'"
        sql &= "   ,'" & tbluser("user_id") & "'"
        sql &= "   ,'" & tbluser("full_name") & "'"
        sql &= "   ,'" & tbluser("UserGroupID") & "'); "

        msg = clsCommand.SQL_cmd2(sql)

        If msg = "" Then

            Dim clsLog As New clsLog
            With clsLog
                .Log_LogID = clsLog.get_maxid_log
                .Log_UserName = HttpContext.Current.Session("loginname")
                .Log_UserRole = HttpContext.Current.Session("UserRole")
                .Log_CostCenter = HttpContext.Current.Session("costcenter")
                .Log_LogAction = "Insert"
                .Log_LogTable = "mas_users"
                .Log_LogCondition = "ชื่อผู้ใช้ " & tbluser("user_name") & " รหัส " & tbluser("user_id") & " ชื่อ-สกุล " & tbluser("full_name") & "ระดับ " & tbluser("UserGroupID_TH")
                .Log_UpdDateTime = Utility.clscheckDatetime.ConvertDateDBThLong(DateTime.Now)
                .Log_Menu = "จัดการข้อมูลผู้ใช้งานระบบ"
            End With
            rs = clsLog.insertData()
        Else
            rs = msg
        End If

        Return rs
    End Function

    Public Function insertDataAdmin(ByVal tbluser As Hashtable, ByVal oUser As Employee, ByVal arrp As ArrayList) As String
        Dim msg As String = ""
        Dim sql As String = ""
        Dim rs As String = ""

        sql = "  INSERT INTO mas_users"
        sql &= "   (User_Name"
        sql &= "   ,User_Id"
        sql &= "   ,full_name"
        sql &= "   ,usergroupid)"
        sql &= " VALUES "
        sql &= "   ('" & tbluser("user_name") & "'"
        sql &= "   ,'" & tbluser("user_id") & "'"
        sql &= "   ,'" & tbluser("full_name") & "'"
        sql &= "   ,'A'); "

        msg = clsCommand.SQL_cmd2(sql)

        If msg = "" Then

            Dim clsLog As New clsLog
            With clsLog
                .Log_LogID = clsLog.get_maxid_log
                .Log_UserName = HttpContext.Current.Session("loginname")
                .Log_UserRole = HttpContext.Current.Session("UserRole")
                .Log_CostCenter = HttpContext.Current.Session("costcenter")
                .Log_LogAction = "Insert"
                .Log_LogTable = "mas_users"
                .Log_LogCondition = "ชื่อผู้ใช้ " & tbluser("user_name") & " รหัส " & tbluser("user_id") & " ชื่อ-สกุล " & tbluser("full_name") & "ระดับ ผู้ดูแลระบบ"
                .Log_UpdDateTime = Utility.clscheckDatetime.ConvertDateDBThLong(DateTime.Now)
                .Log_Menu = "จัดการข้อมูลผู้ดูแลระบบ"
            End With
            rs = clsLog.insertData()
        Else
            rs = msg
        End If

        Return rs
    End Function

    Public Function updateData(ByVal tbluser As Hashtable, ByVal oUser As Employee, ByVal arrp As ArrayList) As String
        Dim msg As String = ""
        Dim sql As String = ""
        Dim rs As String = ""

        Dim LogOld As String = getLogOld(tbluser("user_name"))
        sql = " UPDATE mas_users "
        sql &= " SET "
        sql &= " user_id = '" & tbluser("user_id") & "'"
        sql &= " ,full_name = '" & tbluser("full_name") & "'"
        If get_usergroupid(tbluser("user_name")) = "" Then
            sql &= "  ,usergroupid = '" & tbluser("UserGroupID") & "'"
        Else
            sql &= "  ,usergroupid = 'A|C'"
        End If


        sql &= "  WHERE user_name = '" & tbluser("user_name") & "'; "

        msg = clsCommand.SQL_cmd2(sql)
        If msg = "" Then
            Dim clsLog As New clsLog
            With clsLog
                .Log_LogID = clsLog.get_maxid_log
                .Log_UserName = HttpContext.Current.Session("loginname")
                .Log_UserRole = HttpContext.Current.Session("UserRole")
                .Log_CostCenter = HttpContext.Current.Session("costcenter")
                .Log_LogAction = "Update"
                .Log_LogTable = "mas_users"
                .Log_LogCondition = LogOld + " | " + "ชื่อผู้ใช้ " & tbluser("user_name") & " รหัส " & tbluser("user_id") & " ชื่อ-สกุล " & tbluser("full_name") & "ระดับ " & tbluser("UserGroupID_TH")
                .Log_UpdDateTime = Utility.clscheckDatetime.ConvertDateDBThLong(DateTime.Now)
                .Log_Menu = "จัดการข้อมูลผู้ใช้งานระบบ"
            End With
            rs = clsLog.insertData()
        Else
            rs = msg
        End If

        Return rs
    End Function
    Private Function get_usergroupid(username As String) As String
        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(2) {}


        Dim strsql As [String] = "select user_name," &
                                "usergroupid " &
                                "From mas_users where user_name=@user_name "



        param(0) = New SqlParameter("@user_name", username.Trim)




        dt = Utility.DatabaseConn.getData(strsql, param)

        If dt.Rows.Count > 0 Then
            Return dt.Rows(0)("usergroupid").ToString
        Else
            Return ""
        End If



    End Function
    Public Function updateDataAdmin(ByVal tbluser As Hashtable, ByVal oUser As Employee, ByVal arrp As ArrayList) As String
        Dim msg As String = ""
        Dim sql As String = ""
        Dim rs As String = ""

        Dim LogOld As String = getLogOld(tbluser("user_name"))
        sql = " UPDATE mas_users "
        sql &= " SET "
        sql &= " user_id = '" & tbluser("user_id") & "'"
        sql &= " ,full_name = '" & tbluser("full_name") & "'"
        If get_usergroupid(tbluser("user_name")) = "" Then
            sql &= "  ,usergroupid = 'A'"
        Else
            sql &= "  ,usergroupid = 'A|C'"
        End If

        sql &= "  WHERE user_name = '" & tbluser("user_name") & "'; "

        msg = clsCommand.SQL_cmd2(sql)
        If msg = "" Then
            Dim clsLog As New clsLog
            With clsLog
                .Log_LogID = clsLog.get_maxid_log
                .Log_UserName = HttpContext.Current.Session("loginname")
                .Log_UserRole = HttpContext.Current.Session("UserRole")
                .Log_CostCenter = HttpContext.Current.Session("costcenter")
                .Log_LogAction = "Update"
                .Log_LogTable = "mas_users"
                If get_usergroupid(tbluser("user_name")) = "" Then
                    .Log_LogCondition = LogOld + " | " + "ชื่อผู้ใช้ " & tbluser("user_name") & " รหัส " & tbluser("user_id") & " ชื่อ-สกุล " & tbluser("full_name") & "ระดับ ผู้ดูแลระบบ"

                Else
                    .Log_LogCondition = LogOld + " | " + "ชื่อผู้ใช้ " & tbluser("user_name") & " รหัส " & tbluser("user_id") & " ชื่อ-สกุล " & tbluser("full_name") & "ระดับ ผู้ดูแลระบบและผู้บันทึกข้อมูลหลัก"

                End If

                .Log_UpdDateTime = Utility.clscheckDatetime.ConvertDateDBThLong(DateTime.Now)
                    .Log_Menu = "จัดการข้อมูลผู้ดูแลระบบ"
            End With
            rs = clsLog.insertData()
        Else
            rs = msg
        End If

        Return rs
    End Function

    Public Function delData_admin(ByVal ouser As Employee, ByVal uname As String,
                                   Optional ByVal uid As String = "",
                                   Optional ByVal usergroupid As String = "") As String

        Dim sql As String = ""
        Dim msg As String = ""
        Dim rs As String = ""
        Dim LogOld As String = getLogOld(uid)


        sql = " DELETE FROM mas_users Where user_name ='" & uname & "'"
        If uid <> "" Then
            sql &= " and user_id='" & uid & "'"
        End If

        If usergroupid <> "" Then
            sql &= " and usergroupid='" & usergroupid & "'"
        End If

        msg = clsCommand.SQL_cmd2(sql)
        'If msg = "" Then
        '    Dim clsLog As New clsLog
        '    With clsLog
        '        .Log_Date = Utility.clscheckDatetime.ConvertDateDBTh(Now.Date)
        '        .Log_Branch = ouser.DEPARTMENTDESC
        '        .Log_User = ouser.LoginName
        '        .Log_Screen = "Add_User"
        '        .Log_Action = "Delete"
        '        .Log_Old = LogOld
        '        .Log_Time = Format(Now.Hour, "00") & ":" & Format(Now.Minute, "00")
        '    End With
        '    rs = clsLog.insertData()
        'Else
        '    rs = msg
        'End If
        If rs <> "" Then
            rs = msg

        End If

        Return rs
    End Function

    Public Function delData(ByVal ouser As Employee, ByVal uname As String, ByVal page As String,
                                   Optional ByVal uid As String = "",
                                   Optional ByVal usergroupid As String = "") As String

        Dim sql As String = ""
        Dim msg As String = ""
        Dim rs As String = ""
        Dim LogOld As String = getLogOld(uid)


        If get_usergroupid(uname) = "" Then
            sql = " DELETE FROM mas_users Where user_name ='" & uname & "'"
            If uid <> "" Then
                sql &= " and user_id='" & uid & "'"
            End If

            If usergroupid <> "" Then
                sql &= " and usergroupid='" & usergroupid & "'"
            End If
        Else
            If page = "admin" Then
                sql = " update mas_users set usergroupid='C' where  user_name ='" & uname & "' "
            Else
                sql = " update mas_users set usergroupid='A' where  user_name ='" & uname & "' "
            End If

        End If



        msg = clsCommand.SQL_cmd2(sql)
        'If msg = "" Then
        '    Dim clsLog As New clsLog
        '    With clsLog
        '        .Log_Date = Utility.clscheckDatetime.ConvertDateDBTh(Now.Date)
        '        .Log_Branch = ouser.DEPARTMENTDESC
        '        .Log_User = ouser.LoginName
        '        .Log_Screen = "Add_User"
        '        .Log_Action = "Delete"
        '        .Log_Old = LogOld
        '        .Log_Time = Format(Now.Hour, "00") & ":" & Format(Now.Minute, "00")
        '    End With
        '    rs = clsLog.insertData()
        'Else
        '    rs = msg
        'End If
        If rs <> "" Then
            rs = msg

        End If

        Return rs
    End Function

    Private Function getLogOld(ByVal user_name As String) As String
        Dim logO As String = ""
        Dim dtLog As New Data.DataTable

        dtLog = getData(user_name)
        If dtLog.Rows.Count > 0 Then
            logO = "ชื่อผู้ใช้ " & dtLog.Rows(0)("user_name") & " รหัส " & dtLog.Rows(0)("user_id") & " ชื่อ-สกุล " & dtLog.Rows(0)("full_name") & "ระดับ " & dtLog.Rows(0)("UserGroupName")
        End If

        Return logO
    End Function

    Public Function insertUserInProject(ByVal user_name As String, ByVal projectid As String) As String
        Dim msg As String = ""
        Dim sql As String = ""
        Dim rs As String = ""

        sql = " DELETE FROM mas_users_project where user_name='" & user_name & "' and projectid='" & projectid & "'"
        If clsCommand.SQL_cmd2(sql) = "" Then

            sql = "  INSERT mas_users_project "
            sql &= "   (user_name"
            sql &= "   ,projectid)"
            sql &= " VALUES "
            sql &= "   ('" & user_name & "'"
            sql &= "   ,'" & projectid & "')"
            msg = clsCommand.SQL_cmd2(sql)

        End If

        rs = msg

        Return rs
    End Function

    Public Function deletetUserInProject(ByVal user_name As String, ByVal projectid As String) As String
        Dim msg As String = ""
        Dim sql As String = ""
        Dim rs As String = ""

        sql = " DELETE FROM mas_users_project where user_name='" & user_name & "' and projectid='" & projectid & "'"
        clsCommand.SQL_cmd2(sql)


        rs = msg

        Return rs
    End Function




#End Region



End Class
