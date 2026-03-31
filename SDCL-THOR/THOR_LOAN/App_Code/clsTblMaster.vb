Imports Microsoft.VisualBasic

Public Class clsTblMaster
    Public Shared Function getAmphur(Optional ByVal amp_code As String = "" _
                        , Optional ByVal amp_name As String = "" _
                        , Optional ByVal prov_code As String = "") As Data.DataTable
        Dim sql As String = ""
        Dim dt As New Data.DataTable

        sql = " SELECT amp_code, amp_name,prov_code,dola_code FROM mas_amphur where 1=1 "

        If amp_code <> "" Then
            sql += " and amp_code='" & amp_code & "'"
        End If

        If amp_name <> "" Then
            sql += " and amp_name='" & amp_name & "'"
        End If

        If prov_code <> "" Then
            sql += " and prov_code='" & prov_code & "'"
        End If

        sql += " order by amp_name"

        dt = clsCommand.SQL_exec(sql)

        Return dt
    End Function

    Public Shared Function getBranch(Optional ByVal reg_code As String = "" _
                     , Optional ByVal zone_code As String = "" _
                     , Optional ByVal branch_code As String = "" _
                     , Optional ByVal branch_name As String = "" _
                     , Optional ByVal prov_code As String = "" _
                     , Optional ByVal amp_code As String = "") As Data.DataTable
        Dim sql As String = ""
        Dim dt As New Data.DataTable

        sql = "SELECT"
        sql += " reg_code,"
        sql += " zone_code,"
        sql += " branch_code,"
        sql += " branch_name,"
        sql += " prov_code,"
        sql += " amp_code"
        sql += " FROM mas_branch where 1=1 "

        If reg_code <> "" Then
            sql += " and reg_code='" & reg_code & "'"
        End If

        If zone_code <> "" Then
            sql += " and zone_code='" & zone_code & "'"
        End If

        If branch_code <> "" Then
            sql += " and branch_code='" & branch_code & "'"
        End If

        If branch_name <> "" Then
            sql += " and branch_name like '%" & branch_name & "%'"
        End If

        If amp_code <> "" Then
            sql += " and amp_code='" & amp_code & "'"
        End If

        dt = clsCommand.SQL_exec(sql)

        Return dt
    End Function


    Public Shared Function getProvince(Optional ByVal prov_code As String = "" _
                     , Optional ByVal prov_name As String = "" _
                     , Optional ByVal dola_code As String = "") As Data.DataTable
        Dim sql As String = ""
        Dim dt As New Data.DataTable

        sql = " SELECT"
        sql += "  prov_code,"
        sql += "   prov_name,"
        sql += "  dola_code "
        sql += " FROM mas_province where 1=1 "

        If prov_code <> "" Then
            sql += " and prov_code='" & prov_code & "'"
        End If

        If prov_name <> "" Then
            sql += " and prov_name='" & prov_name & "'"
        End If

        If dola_code <> "" Then
            sql += " and dola_code='" & dola_code & "'"
        End If

        sql += " order by prov_name"

        dt = clsCommand.SQL_exec(sql)

        Return dt
    End Function

    Public Shared Function getRegion(Optional ByVal reg_code As String = "" _
                    , Optional ByVal reg_name As String = "" _
                    , Optional ByVal cost_center As String = "") As Data.DataTable
        Dim sql As String = ""
        Dim dt As New Data.DataTable

        sql = " SELECT"
        sql += " reg_code,"
        sql += " reg_name,"
        sql += "  cost_center "
        sql += " FROM mas_region where 1=1 "

        If reg_code <> "" Then
            sql += " and reg_code='" & reg_code & "'"
        End If

        If reg_name <> "" Then
            sql += " and reg_name='" & reg_name & "'"
        End If

        If cost_center <> "" Then
            sql += " and cost_center='" & cost_center & "'"
        End If

        dt = clsCommand.SQL_exec(sql)

        Return dt
    End Function


    Public Shared Function getTambon(Optional ByVal tambon_code As String = "" _
                   , Optional ByVal tambon_name As String = "" _
                   , Optional ByVal amp_code As String = "" _
                    , Optional ByVal prov_code As String = "" _
                    , Optional ByVal post_code As String = "") As Data.DataTable
        Dim sql As String = ""
        Dim dt As New Data.DataTable

        sql = " SELECT"
        sql += " tambon_code,"
        sql += " tambon_name,"
        sql += " amp_code,"
        sql += " prov_code,"
        sql += " post_code "
        sql += " FROM mas_tambon where 1=1 "

        If tambon_code <> "" Then
            sql += " and tambon_code='" & tambon_code & "'"
        End If

        If tambon_name <> "" Then
            sql += " and tambon_name like '%" & tambon_name & "%'"
        End If

        If amp_code <> "" Then
            sql += " and amp_code='" & amp_code & "'"
        End If

        If prov_code <> "" Then
            sql += " and prov_code='" & prov_code & "'"
        End If

        If post_code <> "" Then
            sql += " and post_code='" & post_code & "'"
        End If

        sql += " order by tambon_name"

        dt = clsCommand.SQL_exec(sql)

        Return dt
    End Function


    Public Shared Function getUsers(Optional ByVal user_name As String = "" _
                   , Optional ByVal user_id As String = "" _
                   , Optional ByVal full_name As String = "" _
                    , Optional ByVal usergroupid As String = "") As Data.DataTable
        Dim sql As String = ""
        Dim dt As New Data.DataTable

        sql = " SELECT"
        sql += "  user_name,"
        sql += "  user_id,"
        sql += "  full_name,"
        sql += "  usergroupid "
        sql += "   "
        sql += " FROM mas_users where 1=1 "

        If user_name <> "" Then
            sql += " and user_name='" & user_name & "'"
        End If

        If user_id <> "" Then
            sql += " and user_id = '" & user_id & "'"
        End If

        If full_name <> "" Then
            sql += " and full_name='%" & full_name & "%'"
        End If


        dt = clsCommand.SQL_exec(sql)

        Return dt
    End Function


    Public Shared Function getZone(Optional ByVal zone_code As String = "" _
                  , Optional ByVal zone_name As String = "" _
                  , Optional ByVal reg_code As String = "" _
                   , Optional ByVal prov_code As String = "" _
                    , Optional ByVal amp_code As String = "") As Data.DataTable
        Dim sql As String = ""
        Dim dt As New Data.DataTable

        sql = "SELECT"
        sql += " zone_code,"
        sql += " zone_name,"
        sql += " reg_code,"
        sql += " prov_code,"
        sql += " amp_code"
        sql += " FROM mas_zone where 1=1 "

        If zone_code <> "" Then
            sql += " and zone_code='" & zone_code & "'"
        End If

        If zone_name <> "" Then
            sql += " and zone_name like '%" & zone_name & "%'"
        End If

        If reg_code <> "" Then
            sql += " and reg_code='" & reg_code & "'"
        End If

        If prov_code <> "" Then
            sql += " and prov_code='" & prov_code & "'"
        End If

        If amp_code <> "" Then
            sql += " and amp_code='" & prov_code & "'"
        End If

        dt = clsCommand.SQL_exec(sql)

        Return dt
    End Function



    ' Manage Menu
    Public Shared Function checkDup_Menu(ByVal menu_code As String) As Integer
        Dim sql As String = ""
        Dim dt As New Data.DataTable
        Dim rs As Integer = 0

        sql = " SELECT count(menu_code) cnt "
        sql += " FROM mas_menu where menu_code ='" & menu_code & "'"

        dt = clsCommand.SQL_exec(sql)

        If dt.Rows.Count > 0 Then
            If dt.Rows(0)("cnt") > 0 Then
                rs = 1
            End If
        End If

        Return rs

    End Function

    Public Shared Function getMenu(Optional ByVal menu_code As String = "" _
                  , Optional ByVal menu_name As String = "" _
                  , Optional ByVal menu_url As String = "") As Data.DataTable

        Dim sql As String = ""
        Dim dt As New Data.DataTable

        sql = " SELECT "
        sql += " menu_code,"
        sql += " menu_name,"
        sql += " menu_url,menu_sort,'false' as menu_status "
        sql += " FROM mas_menu m  where 1=1 "

        If menu_code <> "" Then
            sql += " and left(menu_code,2)='" & menu_code & "'"
        End If

        If menu_name <> "" Then
            sql += " and menu_name like '%" & menu_name & "%'"
        End If

        If menu_url <> "" Then
            sql += " and menu_url='" & menu_url & "'"
        End If


        sql += " order by menu_code "

        dt = clsCommand.SQL_exec(sql)

        Return dt
    End Function

    Public Shared Function getMaxMenu_Code(ByVal menu_group As String) As String
        Dim sql As String = ""
        Dim dt As New Data.DataTable
        Dim count As Integer = 0
        Dim menu As String = menu_group

        sql = "SELECT isnull(max(right(menu_code,3)),0) + 1 as cnt "
        sql += " FROM mas_menu where left(menu_code,2)='" & menu_group & "' "


        dt = clsCommand.SQL_exec(sql)

        If dt.Rows.Count > 0 Then
            count = dt.Rows(0)("cnt")
            menu += Format(count, "000")
        End If

        Return menu
    End Function

    Public Shared Function insertMenu(ByVal menu_code As String _
                  , ByVal menu_name As String _
                  , ByVal menu_url As String, ByVal menu_sort As String) As String
        Dim sql As String = ""
        Dim dt As New Data.DataTable

        sql += " INSERT INTO [mas_menu]"
        sql += "    ([menu_code]"
        sql += "    ,[menu_name]"
        sql += "    ,[menu_url],[menu_sort])"
        sql += "  VALUES "
        sql += "  ('" & menu_code & "'"
        sql += "   ,'" & menu_name & "'"
        sql += "   ,'" & menu_url & "','" & menu_sort & "')"

        Dim rs As String = clsCommand.SQL_cmd2(sql)

        Return rs

    End Function

    Public Shared Function updateMenu(ByVal menu_code As String _
                  , ByVal menu_name As String _
                  , ByVal menu_url As String, ByVal menu_sort As String) As String
        Dim sql As String = ""
        Dim dt As New Data.DataTable

        sql += " UPDATE [mas_menu]"
        sql += " Set [menu_name]='" & menu_name & "'"
        sql += "    ,[menu_url]='" & menu_url & "'"
        sql += "    ,[menu_sort]='" & menu_sort & "'"
        sql += " Where menu_code='" & menu_code & "'"

        Dim rs As String = clsCommand.SQL_cmd2(sql)

        Return rs

    End Function

    Public Shared Function deleteMenu(ByVal menu_code As String) As String
        Dim sql As String = ""
        Dim dt As New Data.DataTable

        sql += " DELETE FROM [mas_menu]"
        sql += " Where menu_code='" & menu_code & "'"

        Dim rs As String = clsCommand.SQL_cmd2(sql)

        Return rs

    End Function

    ' จัดการเมนูกับกลุ่มผู้ใช้งาน
    Public Shared Function getMenu_and_Group(Optional ByVal user_group As String = "",
                                             Optional ByVal menu_group As String = "", Optional projectid As String = "") As Data.DataTable
        Dim sql As String = ""
        Dim dt As New Data.DataTable

        sql = " SELECT m.[menu_code],[menu_name],[menu_url],menu_sort"
        sql += " ,case isnull(mg.[menu_status],'false') "
        sql += " when '0' then 'true' "
        sql += " when '1' then 'false' "
        sql += "  else 'false'  end [menu_status]"
        sql += " ,mg.user_group"
        If projectid <> "" Then
            sql += ",mg.projectid "
        End If
        sql += " FROM [dbo].[mas_menu] m left join mas_menu_usergroup mg "
        sql += " on m.menu_code = mg.menu_code where 1=1 "

        If user_group <> "" Then
            sql += " and mg.user_group='" & user_group & "'"
        End If

        If menu_group <> "" Then
            sql += " and left(m.menu_code,2) ='" & menu_group & "'"
        End If

        If projectid <> "" Then
            sql += " and mg.projectid ='" & projectid & "'"
        End If

        sql += " order by m.[menu_code],menu_sort "

        dt = clsCommand.SQL_exec(sql)

        Return dt
    End Function

    Public Shared Function insertMenuGroup(ByVal user_group As String, ByVal gridview As GridView, ByVal Optional projectid As String = "") As String
        Dim sql As String = ""
        Dim dt As New Data.DataTable
        Dim rs As String = ""

        sql = " DELETE FROM mas_menu_usergroup where user_group='" & user_group & "' ;"

        If projectid <> "" Then
            sql += " and projectid='" & projectid & "'"
        End If

        rs = clsCommand.SQL_cmd2(sql)

        If rs = "" Then
            For i As Integer = 0 To gridview.Rows.Count - 1
                Dim chkSelect As CheckBox = gridview.Rows(i).FindControl("chkSelect")
                Dim lblmenu_code As Label = gridview.Rows(i).FindControl("lblmenu_code")

                If Not IsNothing(chkSelect) Then

                    If chkSelect.Checked Then
                        sql += " INSERT INTO [mas_menu_usergroup]"
                        sql += "    ([user_group]"
                        sql += "    ,[menu_code]"
                        sql += "    ,[menu_status]"
                        If projectid <> "" Then
                            sql += "    ,[projectid]"
                        End If
                        sql += " )"
                        sql += "  VALUES "
                        sql += "  ('" & user_group & "'"
                        sql += "   ,'" & lblmenu_code.Text & "'"
                        If chkSelect.Checked Then
                            sql += "   ,'0'"
                        Else
                            sql += "   ,'1'"
                        End If
                        If projectid <> "" Then
                            sql += "   ,'" & projectid & "'"
                        End If

                        sql += " );"
                    End If

                End If

            Next
        End If


        rs = clsCommand.SQL_cmd2(sql)

        Return rs

    End Function

    Public Shared Function getGroupMenu() As Data.DataTable
        Dim sql As String = ""
        Dim dt As New Data.DataTable

        sql = " select isnull(menu_group,'')menu_group,isnull(group_name,'')group_name from [mas_menu_group] order by group_sort"

        dt = clsCommand.SQL_exec(sql)

        Return dt

    End Function


    Public Shared Function getUserGroup(Optional ByVal UserGroupID As String = "" _
                        , Optional ByVal UserGroupName As String = "") As Data.DataTable
        Dim sql As String = ""
        Dim dt As New Data.DataTable

        sql = " SELECT UserGroupID, UserGroupName FROM UserGroup where 1=1 and SeprateGroup='1' and UserGroupID != 'A' and UserGroupID != 'A|C' "

        If UserGroupID <> "" Then
            sql += " and UserGroupID='" & UserGroupID & "'"
        End If

        If UserGroupName <> "" Then
            sql += " and UserGroupName like '%" & UserGroupName & "%'"
        End If

        sql += " order by sortid "

        dt = clsCommand.SQL_exec(sql)

        Return dt
    End Function

    Public Shared Function getProject(Optional ByVal ProjectID As String = "" _
                       , Optional ByVal ProjectName As String = "") As Data.DataTable
        Dim sql As String = ""
        Dim dt As New Data.DataTable

        sql = " SELECT ProjectID, ProjectName FROM Project where 1=1 "

        If ProjectID <> "" Then
            sql += " and ProjectID='" & ProjectID & "'"
        End If

        If ProjectName <> "" Then
            sql += " and ProjectName like '%" & ProjectName & "%'"
        End If

        sql += " order by ProjectID "

        dt = clsCommand.SQL_exec(sql)

        Return dt
    End Function
End Class
