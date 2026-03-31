Imports System.DirectoryServices

Public Class ActiveDirectoryCTL

    Private Address As String
    Private Port As String
    Private Domain As String
    Private Employee As Employee

    Public WriteOnly Property S_Address() As String
        Set(ByVal value As String)
            Address = value
        End Set
    End Property

    Public WriteOnly Property S_Port() As String
        Set(ByVal value As String)
            Port = value
        End Set
    End Property

    Public WriteOnly Property S_Domain() As String
        Set(ByVal value As String)
            Domain = value
        End Set
    End Property

    Public ReadOnly Property R_Employee() As Employee
        Get
            Return Employee
        End Get
    End Property

    Public Function AuthenticateAD(ByVal sLogin As String, Optional ByVal sPass As String = "") As Boolean

        Dim entry As DirectoryEntry
        Dim enObj As Object

        Employee = Nothing

        Try

            entry = New DirectoryEntry(Address, sLogin, sPass)
            enObj = entry.NativeObject()

            Dim mySearcher As DirectorySearcher = New DirectorySearcher(entry)
            mySearcher.Filter = "(&(objectClass=user) (cn=" & sLogin & "))"

            Dim Details As DirectoryEntry
            Details = mySearcher.FindOne().GetDirectoryEntry()

            Employee = LoadEmployeeData(Details, sPass)

        Catch ex As Exception

            Employee = Nothing

        End Try

        Return Not (Employee Is Nothing)
    End Function

    Private Function LoadEmployeeData(ByRef Result As DirectoryEntry, ByVal sPass As String) As Employee

        Dim Emp As New Employee

        With Emp

            '������ҧ   .LOGONNAME = String.Format("{0}", Result.Properties("cn").Value())

            .LoginName = String.Format("{0}", Result.Properties("cn").Value())
            .LoginPass = sPass
            .ID = String.Format("{0}", Result.Properties("employeeid").Value())
            .FirstName = String.Format("{0}", Result.Properties("givenname").Value())
            .LastName = String.Format("{0}", Result.Properties("sn").Value())
            .FullNameEN = String.Format("{0}", Result.Properties("displayname").Value())
            .FullNameTH = String.Format("{0}", Result.Properties("description").Value())
            .EmailName = String.Format("{0}", Result.Properties("userprincipalname").Value())
            .JobTitleDesc = String.Format("{0}", Result.Properties("title").Value())
            .DEPARTMENTDESC = String.Format("{0}", Result.Properties("streetAddress").Value())
            .DepartmentID = String.Format("{0}", Result.Properties("division").Value())
            .COSTCENTER = String.Format("{0}", Result.Properties("postalCode").Value())
            .distinguishedName = String.Format("{0}", Result.Properties("distinguishedName").Value())

        End With

        'If Left(Emp.JobTitleDesc, 7) = "�١��ҧ" Then
        '    Emp = Nothing
        'End If

        Return Emp

    End Function

    Public Function LoadUserDetails(ByRef oEmp As Employee) As String

        ' ��Ǩ�� ������ �Ѻ �ҹ������ ������Է��㹡��������к��������
        Dim Status As String = "0"       '0 ������Է�������     '-1 ���˵ؼԴ��Ҵ     '1 �դ���������ʹ������      '2 �֧����������ó�       '3 ��úѹ�֡ŧ log �ջѭ��
        Try
            Dim bank_code As String = IIf(oEmp.DepartmentID.ToString.Substring(0, 8) = "00000000", "0", oEmp.DepartmentID.ToString.Substring(0, 8))
            Dim group_code As String = IIf(oEmp.DepartmentID.ToString.Substring(8, 8) = "00000000", "0", oEmp.DepartmentID.ToString.Substring(8, 8))
            Dim division_code As String = IIf(oEmp.DepartmentID.ToString.Substring(16, 8) = "00000000", "0", oEmp.DepartmentID.ToString.Substring(16, 8))
            Dim reg_code As String = IIf(oEmp.DepartmentID.ToString.Substring(24, 8) = "00000000", "0", oEmp.DepartmentID.ToString.Substring(24, 8))
            Dim zone_code As String = IIf(oEmp.DepartmentID.ToString.Substring(32, 8) = "00000000", "0", oEmp.DepartmentID.ToString.Substring(32, 8))
            Dim branch_code As String = IIf(oEmp.DepartmentID.ToString.Substring(40, 8) = "00000000", "0", oEmp.DepartmentID.ToString.Substring(40, 8))
            Dim unit_code As String = IIf(oEmp.DepartmentID.ToString.Substring(48, 8) = "00000000", "0", oEmp.DepartmentID.ToString.Substring(48, 8))
            Dim sub_unit_code As String = IIf(oEmp.DepartmentID.ToString.Substring(56, 8) = "00000000", "0", oEmp.DepartmentID.ToString.Substring(56, 8))


            Dim dt As New Data.DataTable
            Dim clsUser As New clsUser
            With clsUser

                'Dim sqlA As String = ""
                'Dim dtA As Data.DataTable = Nothing
                'sqlA = "SELECT Affiliation_degree FROM [mas_unit_role] WHERE fullcode64 = '" & oEmp.DepartmentID & "'"
                'dtA = clsCommand.SQL_exec(sqlA)
                'If dtA.Rows.Count > 0 Then
                '    oEmp.Affiliation_degree = dtA.Rows(0).Item("Affiliation_degree")
                'End If

                dt = .getDataByPrimarykey_signin(oEmp.LoginName)
                If dt.Rows.Count > 0 Then
                    If Not IsDBNull(dt.Rows(0)("usergroupid")) Then
                        Status = "2"
                        oEmp.USRGroup = dt.Rows(0)("usergroupid").ToString
                    Else
                        Status = "0"
                    End If
                    'Else
                    '    '��Ǩ�ͺ����������к� �� �ӹѡ �ٹ�� �Ҥ ࢵ �����Ң�
                    '    'check �Ң�
                    '    Dim sqlC As String = ""
                    '    Dim dtC As New Data.DataTable
                    '    sqlC = " SELECT branch_code FROM mas_branch WHERE branch_code ='" & oEmp.COSTCENTER & "' "
                    '    dtC = clsCommand.SQL_exec(sqlC)
                    '    If dtC.Rows.Count > 0 Then
                    '        oEmp.USRGroup = "B"
                    '        Status = "2"
                    '    Else
                    '        'check ࢵ
                    '        sqlC = " SELECT zone_code FROM mas_zone WHERE zone_code ='" & oEmp.COSTCENTER & "' "
                    '        dtC = clsCommand.SQL_exec(sqlC)
                    '        If dtC.Rows.Count > 0 Then
                    '            oEmp.USRGroup = "Z"
                    '            Status = "2"
                    '        Else
                    '            'check �Ҥ
                    '            sqlC = " SELECT cost_center,reg_code FROM mas_region WHERE cost_center='" & oEmp.COSTCENTER & "' "
                    '            dtC = clsCommand.SQL_exec(sqlC)
                    '            If dtC.Rows.Count > 0 Then
                    '                oEmp.USRGroup = "R"
                    '                Status = "2"
                    '            Else
                    '                'check ���� �ӹѡ �ٹ�� 

                    '                sqlC = "select Costcenter,Role_ID"
                    '                sqlC &= " from mas_user_OTH "
                    '                sqlC &= " where"
                    '                sqlC &= " Affiliation_degree  = '" & oEmp.Affiliation_degree & "'"

                    '                dtC = clsCommand.SQL_exec(sqlC)
                    '                If dtC.Rows.Count > 0 Then
                    '                    oEmp.USRGroup = dtC.Rows(0).Item("Role_id").ToString
                    '                    Status = "2"
                    '                Else
                    '                    Status = "0"
                    '                End If
                    '            End If
                    '        End If
                    '    End If
                End If



            End With

        Catch ex As Exception
            Status = ex.ToString
        End Try

        Return Status
    End Function

   

    Public Function Authenticate(ByVal usernaame As String, ByVal pass As String) As Boolean

        Employee = LoadEmployeeDataNOT_AD(usernaame, pass)

        Return Not (Employee Is Nothing)
    End Function

    Private Function LoadEmployeeDataNOT_AD(ByVal usernaame As String, ByVal pass As String) As Employee

        Dim Emp As New Employee

        With Emp

            '������ҧ   .LOGONNAME = String.Format("{0}", Result.Properties("cn").Value())

            .LoginName = usernaame
            .LoginPass = pass
            .ID = "5310143"
            .FirstName = "Test"
            .LastName = "Test"
            .FullNameEN = "Test System"
            .FullNameTH = "���ͺ�к�"
            .EmailName = ""
            .JobTitleDesc = ""
            .JobTitleCode = ""
            .DepartmentID = ""
            .DEPARTMENTDESC = ""
            .COSTCENTER = "0004"
        End With

        Return Emp

    End Function

#Region "��Ǩ�ͺ���������� AD ����"
    'Create By Kanthiran
    Private Function ExtractUserName(ByVal path As String) As String
        Dim userPath() As String = path.Split(New Char() {Microsoft.VisualBasic.ChrW(92)})
        Return userPath((userPath.Length - 1))
    End Function

    Public Function IsExistInAD(ByVal emp As Employee, ByVal loginName As String, ByRef newEmp As Employee) As Boolean

        Dim entry As DirectoryEntry
        Dim enObj As Object
        entry = New DirectoryEntry(Address, emp.LoginName, emp.LoginPass)
        enObj = entry.NativeObject()

        Dim mySearcher As DirectorySearcher = New DirectorySearcher(entry)
        'mySearcher.Filter = "(&(objectClass=user) (cn=" & sLogin & "))"

        Dim userName As String = ExtractUserName(loginName)
        'Dim search As DirectorySearcher = New DirectorySearcher
        mySearcher.Filter = String.Format("(SAMAccountName={0})", userName)
        mySearcher.PropertiesToLoad.Add("cn")
        Dim result As SearchResult = mySearcher.FindOne
        Dim Details As DirectoryEntry


        If (result Is Nothing) Then
            Return False
        Else
            Details = mySearcher.FindOne().GetDirectoryEntry()
            With newEmp
                .LoginName = String.Format("{0}", Details.Properties("cn").Value())
                .ID = String.Format("{0}", Details.Properties("employeeid").Value())
                .FullNameTH = String.Format("{0}", Details.Properties("description").Value())
                .COSTCENTER = String.Format("{0}", Details.Properties("postalCode").Value())
            End With

            Return True
        End If

    End Function
#End Region


End Class
