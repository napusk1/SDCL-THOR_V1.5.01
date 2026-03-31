Imports Microsoft.VisualBasic

Public Class clsLog

    Dim tblLog As New Hashtable

#Region "parameter"
    Private sLog_LogID As String
    Private sLog_UserName As String
    Private sLog_UserRole As String
    Private sLog_CostCenter As String
    Private sLog_LogAction As String
    Private sLog_LogTable As String
    Private sLog_LogCondition As String
    Private sLog_UpdDateTime As String
    Private sLog_Menu As String

    Private sLog_Date As String
    Private sLog_Branch As String
    Private sLog_User As String
    Private sLog_Screen As String
    Private sLog_Action As String
    Private sLog_Old As String
    Private sLog_New As String
    Private sLog_Time As String

    Private sLog_emp_id As String
    Private sLog_user_ad As String
    Private sLog_emp_fullname As String
    Private sLog_action_date_time As String
    Private sLog_ip As String
    Private sLog_type As String
    Private sLog_status As String
#End Region

    Public Property Log_LogID() As String
        Get
            Return sLog_LogID
        End Get
        Set(ByVal Value As String)
            sLog_LogID = Value
        End Set
    End Property
    Public Property Log_UserName() As String
        Get
            Return sLog_UserName
        End Get
        Set(ByVal Value As String)
            sLog_UserName = Value
        End Set
    End Property
    Public Property Log_UserRole() As String
        Get
            Return sLog_UserRole
        End Get
        Set(ByVal Value As String)
            sLog_UserRole = Value
        End Set
    End Property
    Public Property Log_CostCenter() As String
        Get
            Return sLog_CostCenter
        End Get
        Set(ByVal Value As String)
            sLog_CostCenter = Value
        End Set
    End Property
    Public Property Log_LogAction() As String
        Get
            Return sLog_LogAction
        End Get
        Set(ByVal Value As String)
            sLog_LogAction = Value
        End Set
    End Property
    Public Property Log_LogTable() As String
        Get
            Return sLog_LogTable
        End Get
        Set(ByVal Value As String)
            sLog_LogTable = Value
        End Set
    End Property
    Public Property Log_LogCondition() As String
        Get
            Return sLog_LogCondition
        End Get
        Set(ByVal Value As String)
            sLog_LogCondition = Value
        End Set
    End Property
    Public Property Log_UpdDateTime() As String
        Get
            Return sLog_UpdDateTime
        End Get
        Set(ByVal Value As String)
            sLog_UpdDateTime = Value
        End Set
    End Property
    Public Property Log_Menu() As String
        Get
            Return sLog_Menu
        End Get
        Set(ByVal Value As String)
            sLog_Menu = Value
        End Set
    End Property

    Public Property Log_Date() As String
        Get
            Return sLog_Date
        End Get
        Set(ByVal Value As String)
            sLog_Date = Value
        End Set
    End Property

    Public Property Log_Branch() As String
        Get
            Return sLog_Branch
        End Get
        Set(ByVal Value As String)
            sLog_Branch = Value
        End Set
    End Property

    Public Property Log_User() As String
        Get
            Return sLog_User
        End Get
        Set(ByVal Value As String)
            sLog_User = Value
        End Set
    End Property

    Public Property Log_Screen() As String
        Get
            Return sLog_Screen
        End Get
        Set(ByVal Value As String)
            sLog_Screen = Value
        End Set
    End Property

    Public Property Log_Action() As String
        Get
            Return sLog_Action
        End Get
        Set(ByVal Value As String)
            sLog_Action = Value
        End Set
    End Property

    Public Property Log_Old() As String
        Get
            Return sLog_Old
        End Get
        Set(ByVal Value As String)
            sLog_Old = Value
        End Set
    End Property

    Public Property Log_New() As String
        Get
            Return sLog_New
        End Get
        Set(ByVal Value As String)
            sLog_New = Value
        End Set
    End Property

    Public Property Log_Time() As String
        Get
            Return sLog_Time
        End Get
        Set(ByVal Value As String)
            sLog_Time = Value
        End Set
    End Property
    Public Property Log_emp_id() As String
        Get
            Return sLog_emp_id
        End Get
        Set(ByVal Value As String)
            sLog_emp_id = Value
        End Set
    End Property
    Public Property Log_user_ad() As String
        Get
            Return sLog_user_ad
        End Get
        Set(ByVal Value As String)
            sLog_user_ad = Value
        End Set
    End Property
    Public Property Log_emp_fullname() As String
        Get
            Return sLog_emp_fullname
        End Get
        Set(ByVal Value As String)
            sLog_emp_fullname = Value
        End Set
    End Property
    Public Property Log_action_date_time() As String
        Get
            Return sLog_action_date_time
        End Get
        Set(ByVal Value As String)
            sLog_action_date_time = Value
        End Set
    End Property
    'Public Property Log_action_time() As String
    '    Get
    '        Return sLog_action_time
    '    End Get
    '    Set(ByVal Value As String)
    '        sLog_action_time = Value
    '    End Set
    'End Property
    Public Property Log_ip() As String
        Get
            Return sLog_ip
        End Get
        Set(ByVal Value As String)
            sLog_ip = Value
        End Set
    End Property
    Public Property Log_type() As String
        Get
            Return sLog_type
        End Get
        Set(ByVal Value As String)
            sLog_type = Value
        End Set
    End Property
    Public Property Log_status() As String
        Get
            Return sLog_status
        End Get
        Set(ByVal Value As String)
            sLog_status = Value
        End Set
    End Property


    Public Sub New()

        sLog_LogID = ""
        sLog_UserName = ""
        sLog_UserRole = ""
        sLog_CostCenter = ""
        sLog_LogAction = ""
        sLog_LogTable = ""
        sLog_LogCondition = ""
        sLog_UpdDateTime = ""
        sLog_Menu = ""



        sLog_Date = ""
        sLog_Branch = ""
        sLog_User = ""
        sLog_Screen = ""
        sLog_Action = ""
        sLog_Old = ""
        sLog_New = ""
        sLog_Time = ""

        sLog_emp_id = ""
        sLog_user_ad = ""
        sLog_emp_fullname = ""
        sLog_action_date_time = ""
        sLog_ip = ""
        sLog_type = ""
        sLog_status = ""
    End Sub





    Public Function getData(Optional ByVal Log_Date As String = "", _
                                   Optional ByVal Log_Branch As String = "", Optional ByVal Log_User As String = "") As Data.DataTable

        Dim dt As New Data.DataTable
        Dim sql As String = ""
        sql = "SELECT Log_Date"
        sql &= " ,Log_Branch"
        sql &= "  ,Log_User"
        sql &= "  ,Log_Screen"
        sql &= "  ,Log_Action"
        sql &= "  ,Log_Old"
        sql &= "   ,Log_New"
        sql &= "  ,Log_Time"
        sql &= " FROM tr_log_file "
        sql &= " where 1=1 "

        If Log_Date <> "" Then
            sql &= " and Log_Date='" & Log_Date & "'"
        End If

        If Log_Branch <> "" Then
            sql &= " and Log_Branch='" & Log_Branch & "'"
        End If

        If Log_User <> "" Then
            sql &= " and Log_User='" & Log_User & "'"
        End If

        dt = clsCommand.SQL_exec(sql)

        Return dt

    End Function
    Public Function get_maxid_log() As Integer
        Dim max_no_cus As Integer = 0
        Dim dt As New Data.DataTable

        Dim strsql As [String] = "select isnull(max(LogID),0) as max_id from THOR_LogInfo "

        dt = Utility.DatabaseConn.getData(strsql)
        max_no_cus = CInt(dt.Rows(0)("max_id").ToString)
        Return max_no_cus + 1
    End Function
    Public Function insertData() As String
        Dim msg As String = ""
        Dim sql As String = ""

        sql = "  INSERT INTO THOR_LogInfo"
        sql &= "  (LogID"
        sql &= "  ,UserName"
        sql &= "  ,UserRole"
        sql &= "  ,CostCenter"
        sql &= "  ,LogAction"
        sql &= "  ,LogTable"
        sql &= "  ,LogCondition"
        sql &= "  ,UpdDateTime"
        sql &= "  ,LogMenu)"
        sql &= "  VALUES "
        sql &= "   ('" & sLog_LogID & "'"
        sql &= "   ,'" & sLog_UserName & "'"
        sql &= "   ,'" & sLog_UserRole & "'"
        sql &= "   ,'" & sLog_CostCenter & "'"
        sql &= "  ,'" & sLog_LogAction & "'"
        sql &= "  ,'" & sLog_LogTable & "'"
        sql &= "  ,'" & sLog_LogCondition & "'"
        sql &= "  ,'" & sLog_UpdDateTime & "'"
        sql &= "  ,'" & sLog_Menu & "')"

        msg = clsCommand.SQL_cmd2(sql)

        Return msg
    End Function
    Public Function insertData_login() As String
        Dim msg As String = ""
        Dim sql As String = ""

        sql = "  INSERT INTO tbl_log_login"
        sql &= "  (emp_id"
        sql &= "  ,user_ad"
        sql &= "  ,emp_fullname"
        sql &= "  ,action_date_time"
        sql &= "  ,ip"
        sql &= "  ,type"
        sql &= "  ,status)"
        sql &= "  VALUES "
        sql &= "   ('" & sLog_emp_id & "'"
        sql &= "   ,'" & sLog_user_ad & "'"
        sql &= "   ,'" & sLog_emp_fullname & "'"
        sql &= "   ,'" & sLog_action_date_time & "'"
        sql &= "  ,'" & sLog_ip & "'"
        sql &= "  ,'" & sLog_type & "'"
        sql &= "  ,'" & sLog_status & "')"

        msg = clsCommand.SQL_cmd2(sql)

        Return msg
    End Function

    Public Function insertDataDev() As String
        Dim msg As String = ""
        Dim sql As String = ""

        sql = "  INSERT INTO tr_log_file_dev "
        sql &= "  (Log_Date"
        sql &= "  ,Log_Branch"
        sql &= "  ,Log_User"
        sql &= "  ,Log_Screen"
        sql &= "  ,Log_Action"
        sql &= "  ,Log_Old"
        sql &= "  ,Log_New"
        sql &= "  ,Log_Time)"
        sql &= "  VALUES "
        sql &= "   ('" & sLog_Date & "'"
        sql &= "   ,'" & sLog_Branch & "'"
        sql &= "   ,'" & sLog_User & "'"
        sql &= "   ,'" & sLog_Screen & "'"
        sql &= "  ,'" & sLog_Action & "'"
        sql &= "  ,'" & sLog_Old & "'"
        sql &= "  ,'" & sLog_New & "'"
        sql &= "  ,'" & sLog_Time & "')"

        msg = clsCommand.SQL_cmd2(sql)

        Return msg
    End Function


End Class
