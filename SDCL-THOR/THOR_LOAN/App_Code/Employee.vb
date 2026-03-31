Imports Microsoft.VisualBasic

Public Class Project
    Private _project_items As List(Of Employee)
    Public Property Project() As List(Of Employee)
        Get
            Return _project_items
        End Get
        Set(ByVal value As List(Of Employee))
            _project_items = value
        End Set
    End Property
End Class

Public Class Employee

#Region "Class Variable"

    Private _LoginName As String
    Private _LoginPass As String
    Private _ID As String               'รหัสพนักงาน
    Private _FirstName As String        'ชื่อ (en)
    Private _LastName As String         'นามสกุล (en)
    Private _FullNameEN As String       'ชื่อ - นามสกุล (en)
    Private _FullNameTH As String       'ชื่อ - นามสกุล (th)
    Private _EmailName As String        'email พนักงาน
    Private _JobTitleDesc As String     'ชื่อตำแหน่ง
    Private _JobTitleCode As String     'รหัสตำแหน่ง
    Private _DepartmentID As String     'รหัสหน่วยงาน 15 ตัว
    Private _DEPARTMENTDESC As String   ' ชื่อสังกัด
    Private _distinguishedName As String
    Private _Affiliation_degree As String ' Affiliation_degree

    Private _USRGroup As String         'สิทธิผู้ใช้งาน
    Private _CostCenter As String       'รหัส cost center ex. 9602
    Private _Info As String             'ข้อความข่าวสาร
    Private _INFODev As String          'ข้อความข่าวสาร 
    Private _Project As String         'โครงการ
#End Region


    Public Property Project() As String
        Get
            Return _Project
        End Get
        Set(ByVal value As String)
            _Project = value
        End Set
    End Property

    Public Property USRGroup() As String
        Get
            Return _USRGroup
        End Get
        Set(ByVal Value As String)
            _USRGroup = Value
        End Set
    End Property

    Public Property LoginName() As String
        Get
            Return _LoginName
        End Get
        Set(ByVal Value As String)
            _LoginName = Value
        End Set
    End Property
    Public Property LoginPass() As String
        Get
            Return _LoginPass
        End Get
        Set(ByVal Value As String)
            _LoginPass = Value
        End Set
    End Property
    Public Property ID() As String
        Get
            Return _ID
        End Get
        Set(ByVal Value As String)
            _ID = Value
        End Set
    End Property
    Public Property FirstName() As String
        Get
            Return _FirstName
        End Get
        Set(ByVal Value As String)
            _FirstName = Value
        End Set
    End Property
    Public Property LastName() As String
        Get
            Return _LastName
        End Get
        Set(ByVal Value As String)
            _LastName = Value
        End Set
    End Property
    Public Property FullNameEN() As String
        Get
            Return _FullNameEN
        End Get
        Set(ByVal Value As String)
            _FullNameEN = Value
        End Set
    End Property
    Public Property FullNameTH() As String
        Get
            Return _FullNameTH
        End Get
        Set(ByVal Value As String)
            _FullNameTH = Value
        End Set
    End Property
    Public Property EmailName() As String
        Get
            Return _EmailName
        End Get
        Set(ByVal Value As String)
            _EmailName = Value
        End Set
    End Property
    Public Property JobTitleDesc() As String
        Get
            Return _JobTitleDesc
        End Get
        Set(ByVal Value As String)
            _JobTitleDesc = Value
        End Set
    End Property
    Public Property JobTitleCode() As String
        Get
            Return _JobTitleCode
        End Get
        Set(ByVal Value As String)
            _JobTitleCode = Value
        End Set
    End Property
    Public Property DepartmentID() As String
        Get
            Return _DepartmentID
        End Get
        Set(ByVal Value As String)
            _DepartmentID = Value
        End Set
    End Property

    Public Property DEPARTMENTDESC() As String
        Get
            Return _DEPARTMENTDESC
        End Get
        Set(ByVal Value As String)
            _DEPARTMENTDESC = Value
        End Set
    End Property

    Public Property COSTCENTER() As String
        Get
            Return _CostCenter
        End Get
        Set(ByVal Value As String)
            _CostCenter = Value
        End Set
    End Property

    Public Property distinguishedName() As String
        Get
            Return _distinguishedName
        End Get
        Set(ByVal Value As String)
            _distinguishedName = Value
        End Set
    End Property

    Public Property Affiliation_degree() As String
        Get
            Return _Affiliation_degree
        End Get
        Set(ByVal Value As String)
            _Affiliation_degree = Value
        End Set
    End Property

    Public Property INFO() As String
        Get
            Return _Info
        End Get
        Set(ByVal Value As String)
            _Info = Value
        End Set
    End Property

    Public Property INFODev() As String
        Get
            Return _INFODev
        End Get
        Set(ByVal Value As String)
            _INFODev = Value
        End Set
    End Property



    Public Sub New()


        _USRGroup = ""

        _LoginName = Nothing
        _LoginPass = Nothing
        _ID = ""
        _FirstName = ""
        _LastName = ""
        _FullNameEN = ""
        _FullNameTH = ""
        _EmailName = ""
        _JobTitleDesc = ""
        _JobTitleCode = ""
        _DepartmentID = ""
        _DEPARTMENTDESC = ""
        _CostCenter = ""
        _distinguishedName = ""
        _Affiliation_degree = ""
        _Info = ""
    End Sub

End Class

