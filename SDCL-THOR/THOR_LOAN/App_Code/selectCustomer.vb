Imports Microsoft.VisualBasic
Imports System.Data

Public Class selectCustomer
    Public Shared Function selectData(ByVal s As String) As Data.DataTable
        Dim dt As Data.DataTable = Nothing

        dt = clsCommand.SQL_exec(s)

        Return dt
    End Function
    Public Shared Function querySelect2(ByVal Optional myInputID As String = "", ByVal Optional NN As String = "") As String 'หาข้อมูลผู้กู้ที่บันทึกโดย RM
        Dim whereSelect1 As String = ""
        Dim whereSelect2 As String = ""

        If myInputID.ToString.Trim <> "" Then
            whereSelect1 = "cus_id='" & myInputID.ToString.Trim & "'"
            whereSelect2 = "co_id='" & myInputID.ToString.Trim & "'"
        Else
            whereSelect1 = "cus_name='" & NN & "'"
            whereSelect2 = "co_name='" & NN & "'"
        End If
        Dim sql2 As String
        sql2 = "SELECT * FROM"
        sql2 &= " ("
        sql2 &= " select '3' as list, isnull(p.cus_id,'') + '' + isnull(c.co_id,'') as sameid"
        sql2 &= " , isnull(p.Joint_loan_no, '') as Pjoin ,isnull(c.Joint_loan_no,'') as Cjoin"
        sql2 &= " , isnull(p.type_loan,'') as type_loan , "
        sql2 &= " , isnull(p.cus_id,'') as cus_id , isnull(p.SL_Money,0) as SL_Money"
        sql2 &= " , isnull(p.cus_init,'') + ' ' + isnull(replace(p.cus_name,isnull(p.cus_init,''),''),'') as cus_name"
        sql2 &= " , convert(datetime,isnull(insert_date,''),103) as insert_date"
        sql2 &= " , isnull(c.co_id,'') as co_id"
        sql2 &= " , isnull(c.co_init,'') + ' ' + isnull(replace(c.co_name,isnull(c.co_init,''),''),'') as co_name"
        sql2 &= " , isnull(p.ln_net_balance,0) as ln_net_balance"
        sql2 &= " from tbl_insert_dept_SL p"
        sql2 &= " left join tbl_insert_co_dept c"
        sql2 &= " on p.Joint_loan_no = c.Joint_loan_no"
        sql2 &= " where " & whereSelect1
        sql2 &= " AND p.status not in ('U', 'R', 'AN')"
        sql2 &= " UNION ALL"
        sql2 &= " select '4' as list, isnull(p.cus_id,'') + '' + isnull(c.co_id,'') as sameid"
        sql2 &= " , isnull(p.Joint_loan_no, '') as Pjoin ,isnull(c.Joint_loan_no,'') as Cjoin"
        sql2 &= " , isnull(p.type_loan,'') as type_loan , "
        sql2 &= " , isnull(p.cus_id,'') as cus_id , isnull(p.SL_Money,0) as SL_Money"
        sql2 &= " , isnull(p.cus_init,'') + ' ' + isnull(replace(p.cus_name,isnull(p.cus_init,''),''),'') as cus_name"
        sql2 &= " , convert(datetime,isnull(insert_date,''),103) as insert_date"
        sql2 &= " , isnull(c.co_id,'') as co_id"
        sql2 &= " , isnull(c.co_init,'') + ' ' + isnull(replace(c.co_name,isnull(c.co_init,''),''),'') as co_name"
        sql2 &= " , isnull(p.ln_net_balance,0) as ln_net_balance"
        sql2 &= " from tbl_insert_dept_SL p"
        sql2 &= " left join tbl_insert_co_dept c"
        sql2 &= " on p.Joint_loan_no = c.Joint_loan_no"
        sql2 &= " where  " & whereSelect2
        sql2 &= " AND p.status not in ('U', 'R', 'AN')"
        sql2 &= ") Z"
        sql2 &= " order by Z.sameid, Z.list, Z.cus_id , Z.co_id"
        Return sql2
    End Function
    Public Shared Function querySelect(ByVal caseSel As String, ByVal Optional myInputID As String = "", ByVal Optional NN As String = "") As String
        Dim whereSelect1 As String = ""
        Dim whereSelect2 As String = ""

        If myInputID.ToString.Trim <> "" Then
            whereSelect1 = "cus_id='" & myInputID.ToString.Trim & "'"
            whereSelect2 = "co_id='" & myInputID.ToString.Trim & "'"
        Else
            whereSelect1 = "cus_name='" & NN & "'"
            whereSelect2 = "co_name='" & NN & "'"
        End If

        Dim sql As String = ""
        sql = "select * from "
        sql &= " ("
        sql &= " select 'ผู้กู้หลักกู้เดี่ยว' as comment"
        sql &= " ,'1' as list , '1' as oder"
        sql &= " , cus_no as joint , cus_id , cus_name , '' as co_id , '' as co_name"
        sql &= " , ln_net_balance, ln_balance, (ln_balance * 20 / 100) as ln_balance20"
        sql &= " , type_loan , account_loan"
        sql &= " from tbl_primary_dept"
        sql &= " where joint_loan_no is null"
        sql &= " and " & whereSelect1  'เป็นผู้กู้หลักคนเดียว
        sql &= "  union all"
        sql &= " select 'ผู้กู้หลักที่มีผู้กู้ร่วม' as comment"
        sql &= " ,'2' as list , '1' as oder"
        sql &= " , cus_no as joint , cus_id , cus_name , '' as co_id , '' as co_name"
        sql &= " , ln_net_balance, ln_balance, (ln_balance * 20 / 100) as ln_balance20"
        sql &= " , type_loan , account_loan"
        sql &= " from tbl_primary_dept"
        sql &= " where " & whereSelect1
        sql &= " and Joint_loan_no is not null"  'ผู้กู้หลัก
        sql &= "  union all"
        sql &= " select 'ผู้กู้ร่วมของผู้กู้หลัก' as comment"
        sql &= " ,'2' as list , '2' as oder"
        sql &= " , p.cus_no as joint , c.co_id as cus_id , c.co_name as cus_name"
        sql &= " , '1' as co_id , p.cus_name as co_name"
        sql &= " , p.ln_net_balance, p.ln_balance, (p.ln_balance * 20 / 100) as ln_balance20"
        sql &= " , p.type_loan , p.account_loan"
        sql &= " from tbl_primary_dept p"
        sql &= " inner join tbl_primary_co_dept c"
        sql &= " on p.Joint_loan_no = c.Joint_loan_no"
        sql &= " where p.Joint_loan_no in"
        sql &= " (select Joint_loan_no"
        sql &= "  from tbl_primary_dept"
        sql &= "  where " & whereSelect1
        sql &= "  and Joint_loan_no is not null)" 'ผู้กู้ร่วมของ 2
        sql &= "  union all"
        sql &= "  select 'ผู้กู้หลักที่มีผู้กู้หลักตอนนี้ร่วม' as comment"
        sql &= " ,'3' as list , '1' as oder"
        sql &= " , Joint_loan_no as joint , cus_id , cus_name , '' as co_id , '' as co_name"
        sql &= " , ln_net_balance, ln_balance, (ln_balance * 20 / 100) as ln_balance20"
        sql &= " , type_loan , account_loan"
        sql &= " from tbl_primary_dept"
        sql &= " where Joint_loan_no in"
        sql &= " (select Joint_loan_no"
        sql &= "  from tbl_primary_co_dept"
        sql &= "  where " & whereSelect2 & ")" 'ผู้กูู้หลัก 3
        sql &= "  union all"
        sql &= " select 'ผู้กู้ร่วมของผู้กู้หลักที่มีผู้กู้หลักตอนนี้ร่วม' as comment"
        sql &= " ,'3' as list , '2' as oder"
        sql &= " , c.Joint_loan_no as joint , c.co_id as cus_id , c.co_name as cus_name"
        sql &= " , '1' as co_id , p.cus_name as co_name"
        sql &= " , p.ln_net_balance, p.ln_balance, (ln_balance * 20 / 100) as ln_balance20"
        sql &= " , p.type_loan , p.account_loan"
        sql &= " from tbl_primary_dept p"
        sql &= " inner join tbl_primary_co_dept c"
        sql &= " on p.Joint_loan_no = c.Joint_loan_no"
        sql &= " where p.Joint_loan_no in"
        sql &= " (select Joint_loan_no"
        sql &= "  from tbl_primary_co_dept"
        sql &= "  where " & whereSelect2 & ")" 'ผู้กูู้ร่วมของ 3
        sql &= "  ) z"
        sql &= "  order by  z.joint , z.cus_id"

        If caseSel = "row" Then
            sql = sql
        ElseIf caseSel = "max" Then
            Dim newQ As String
            newQ = "select max(m) as m from (select count(joint) as m from ("
            newQ = newQ & Replace(sql, "  order by  z.joint , z.cus_id", "")
            newQ = newQ & " ) zz group by joint) zzz"
            sql = newQ
        End If

        Return sql
    End Function
    Public Shared Function convertSelectData(ByVal senddt As Data.DataTable, ByVal maxcol As String) As Data.DataTable
        Dim maindt As Data.DataTable = senddt
        Dim dt As New Data.DataTable
        dt.Columns.Add("joint", GetType(String))
        dt.Columns.Add("cus_id", GetType(String))
        dt.Columns.Add("cus_name", GetType(String))
        dt.Columns.Add("ln_net_balance", GetType(String))
        dt.Columns.Add("ln_balance", GetType(String))
        dt.Columns.Add("ln_balance20", GetType(String))
        dt.Columns.Add("type_loan", GetType(String))
        dt.Columns.Add("account_loan", GetType(String))
        dt.Columns.Add("odr", GetType(String))

        Dim dtCol As New Data.DataTable
        dtCol.Columns.Add("joint", GetType(String))
        dtCol.Columns.Add("ln_net_balance", GetType(String))
        dtCol.Columns.Add("ln_balance", GetType(String))
        dtCol.Columns.Add("ln_balance20", GetType(String))
        dtCol.Columns.Add("type_loan", GetType(String))
        dtCol.Columns.Add("account_loan", GetType(String))
        For i As Integer = 1 To maxcol
            dtCol.Columns.Add("ismain" & i, GetType(String))
            dtCol.Columns.Add("cus_id" & i, GetType(String))
            dtCol.Columns.Add("cus_name" & i, GetType(String))
        Next
        dtCol.Columns.Add("odr", GetType(String))

        Dim joint As String = ""
        Dim ismain As String = ""
        Dim cus_id As String = ""
        Dim cus_name As String = ""
        Dim ln_net_balance As String = ""
        Dim ln_balance As String = ""
        Dim ln_balance20 As String = ""
        Dim type_loan As String = ""
        Dim account_loan As String = ""
        Dim odr As String = ""
        Dim chkJoint As String = ""
        Dim val As String = ""

        '===================================================================================
        'ใส่ ผู้กู้หลักกู้เดี่ยวใน dt ใหม่
        Dim mainCusOnly1 = maindt.[Select]("list = '1' AND oder = '1'")
        If mainCusOnly1.Length > 0 Then
            For j As Integer = 0 To mainCusOnly1.Length - 1
                joint = mainCusOnly1(j)("joint").ToString()
                cus_id = mainCusOnly1(j)("cus_id").ToString()
                cus_name = mainCusOnly1(j)("cus_name").ToString()
                ln_net_balance = mainCusOnly1(j)("ln_net_balance").ToString()
                ln_balance = mainCusOnly1(j)("ln_balance").ToString()
                ln_balance20 = mainCusOnly1(j)("ln_balance20").ToString()
                type_loan = mainCusOnly1(j)("type_loan").ToString()
                account_loan = mainCusOnly1(j)("account_loan").ToString()
                odr = cus_id
                dt.Rows.Add(joint, cus_id, cus_name, ln_net_balance, ln_balance, ln_balance20, type_loan, account_loan, odr)
            Next
        End If
        'delete ผู้กู้หลักกู้เดี่ยวออก จาก dt ที่เอาไว้เป็นหลักในการเช็ค
        For i As Integer = 0 To maindt.Rows.Count - 1
            Dim dr As DataRow = maindt.Rows(i)
            If dr("list") = "1" And dr("oder") = "1" Then dr.Delete()
        Next
        maindt.AcceptChanges()
        'delete ผู้กู้หลักกู้เดี่ยวออก จาก dt ที่เอาไว้วนลูปเช็ค
        For i As Integer = 0 To senddt.Rows.Count - 1
            Dim dr As DataRow = senddt.Rows(i)
            If dr("list") = "1" And dr("oder") = "1" Then dr.Delete()
        Next
        senddt.AcceptChanges()
        '=========================================================================================


        '=========================================================================================
        Dim stringAdd As List(Of String) = New List(Of String)()
        Dim lostcell As Integer = 0
        For i As Integer = 0 To senddt.Rows.Count - 1
            joint = ""
            ismain = ""
            cus_id = ""
            cus_name = ""
            ln_net_balance = ""
            ln_balance = ""
            ln_balance20 = ""
            type_loan = ""
            account_loan = ""
            joint = senddt.Rows(i).Item("joint").ToString
            ismain = senddt.Rows(i).Item("co_id").ToString.Trim 'ถ้าฟิว coid มีค่าแปลว่าเป็นผู้กู้ร่วม ถ้าว่างเป็นผู้กู้หลัก
            cus_id = senddt.Rows(i).Item("cus_id").ToString
            cus_name = senddt.Rows(i).Item("cus_name").ToString
            ln_net_balance = senddt.Rows(i).Item("ln_net_balance").ToString
            ln_balance = senddt.Rows(i).Item("ln_balance").ToString
            ln_balance20 = senddt.Rows(i).Item("ln_balance20").ToString
            type_loan = senddt.Rows(i).Item("type_loan").ToString
            account_loan = senddt.Rows(i).Item("account_loan").ToString


            If chkJoint <> "" And chkJoint <> senddt.Rows(i).Item("joint").ToString Then
                'ถ้าเปลี่ยนแถว
                If lostcell < maxcol Then
                    stringAdd.Add("") : stringAdd.Add("") : stringAdd.Add("")
                    stringAdd.Add(odr)
                    dtCol.Rows.Add(stringAdd.ToArray)
                    stringAdd.Clear()
                    odr = ""
                    stringAdd.Add(joint) : stringAdd.Add(ln_net_balance) : stringAdd.Add(ln_balance) : stringAdd.Add(ln_balance20) : stringAdd.Add(type_loan) : stringAdd.Add(account_loan) : stringAdd.Add(ismain) : stringAdd.Add(cus_id) : stringAdd.Add(cus_name)
                    odr = cus_id
                    lostcell = 1
                Else
                    stringAdd.Add(odr)
                    dtCol.Rows.Add(stringAdd.ToArray)
                    stringAdd.Clear()
                    odr = ""
                    stringAdd.Add(joint) : stringAdd.Add(ln_net_balance) : stringAdd.Add(ln_balance) : stringAdd.Add(ln_balance20) : stringAdd.Add(type_loan) : stringAdd.Add(account_loan) : stringAdd.Add(ismain) : stringAdd.Add(cus_id) : stringAdd.Add(cus_name)
                    odr = cus_id
                    lostcell = 1
                End If

                If i = senddt.Rows.Count - 1 Then
                    'ถ้าเป็นบรรทัดสุดท้าย
                    If lostcell < maxcol Then
                        stringAdd.Add("") : stringAdd.Add("") : stringAdd.Add("")
                        stringAdd.Add(odr)
                        dtCol.Rows.Add(stringAdd.ToArray)
                    Else
                        stringAdd.Add(odr)
                        dtCol.Rows.Add(stringAdd.ToArray)
                    End If
                End If
            ElseIf chkJoint = "" Then
                'ถ้าเป็นบรรทัดแรก
                stringAdd.Add(joint) : stringAdd.Add(ln_net_balance) : stringAdd.Add(ln_balance) : stringAdd.Add(ln_balance20) : stringAdd.Add(type_loan) : stringAdd.Add(account_loan) : stringAdd.Add(ismain) : stringAdd.Add(cus_id) : stringAdd.Add(cus_name)
                odr = cus_id
                lostcell = 1
            Else
                'ถ้ายังไม่เปลี่ยน
                stringAdd.Add(ismain) : stringAdd.Add(cus_id) : stringAdd.Add(cus_name)
                odr = odr & cus_id
                lostcell = lostcell + 1

                If i = senddt.Rows.Count - 1 Then
                    'ถ้าเป็นบรรทัดสุดท้าย
                    If lostcell < maxcol Then
                        stringAdd.Add("") : stringAdd.Add("") : stringAdd.Add("")
                        stringAdd.Add(odr)
                        dtCol.Rows.Add(stringAdd.ToArray)
                    Else
                        stringAdd.Add(odr)
                        dtCol.Rows.Add(stringAdd.ToArray)
                    End If
                End If
            End If
            chkJoint = senddt.Rows(i).Item("joint").ToString
        Next

        Dim dtColOdered As New Data.DataTable
        dtCol.DefaultView.Sort = "odr asc"
        dtColOdered = dtCol.DefaultView.ToTable
        '===============================================================================================


        '===============================================================================================
        joint = ""
        cus_id = ""
        cus_name = ""
        ln_net_balance = ""
        ln_balance = ""
        ln_balance20 = ""
        type_loan = ""
        account_loan = ""
        odr = ""

        For i As Integer = 0 To dtColOdered.Rows.Count - 1
            'ผู้กู้หลัก
            mainCusOnly1 = maindt.[Select]("co_id = '' AND joint = '" & dtColOdered.Rows(i).Item("joint").ToString & "'")
            If mainCusOnly1.Length > 0 Then
                For j As Integer = 0 To mainCusOnly1.Length - 1
                    joint = mainCusOnly1(j)("joint").ToString()
                    cus_id = mainCusOnly1(j)("cus_id").ToString()
                    cus_name = mainCusOnly1(j)("cus_name").ToString()
                    ln_net_balance = mainCusOnly1(j)("ln_net_balance").ToString()
                    ln_balance = mainCusOnly1(j)("ln_balance").ToString()
                    ln_balance20 = mainCusOnly1(j)("ln_balance20").ToString()
                    type_loan = mainCusOnly1(j)("type_loan").ToString()
                    account_loan = mainCusOnly1(j)("account_loan").ToString()
                    odr = dtColOdered(i)("odr").ToString()
                    dt.Rows.Add(joint, cus_id, cus_name, ln_net_balance, ln_balance, ln_balance20, type_loan, account_loan, odr)
                Next
            End If
            'ผู้กู้ร่วม
            mainCusOnly1 = maindt.[Select]("co_id = '1' AND joint = '" & dtColOdered.Rows(i).Item("joint").ToString & "'")
            If mainCusOnly1.Length > 0 Then
                For j As Integer = 0 To mainCusOnly1.Length - 1
                    joint = mainCusOnly1(j)("joint").ToString()
                    cus_id = mainCusOnly1(j)("cus_id").ToString()
                    cus_name = mainCusOnly1(j)("cus_name").ToString()
                    ln_net_balance = mainCusOnly1(j)("ln_net_balance").ToString()
                    ln_balance = mainCusOnly1(j)("ln_balance").ToString()
                    ln_balance20 = mainCusOnly1(j)("ln_balance20").ToString()
                    type_loan = mainCusOnly1(j)("type_loan").ToString()
                    account_loan = mainCusOnly1(j)("account_loan").ToString()
                    odr = dtColOdered(i)("odr").ToString()
                    dt.Rows.Add(joint, cus_id, cus_name, ln_net_balance, ln_balance, ln_balance20, type_loan, account_loan, odr)
                Next
            End If
        Next

        Return dt
    End Function
    Public Shared Function selectforshow(ByVal joint As String) As Data.DataTable
        Dim dtshow As Data.DataTable = Nothing
        Dim sqlshow As String = ""

        sqlshow = "select isnull(p.type_loan,'') as type_loan"
        sqlshow &= " , isnull(p.account_loan,'') as account_loan"
        sqlshow &= " , isnull(p.cus_id ,'') as cus_id"
        sqlshow &= " , isnull(p.cus_init,'') as cus_init"
        sqlshow &= " , isnull(p.cus_name,'') as cus_namez"
        sqlshow &= " , isnull(p.cus_init,'') + ' ' + isnull(replace(p.cus_name,isnull(p.cus_init,''),''),'') as cus_name"
        sqlshow &= " , isnull(c.co_id,'') as co_id"
        sqlshow &= " , isnull(c.co_init,'') + ' ' + isnull(replace(c.co_name,isnull(c.co_init,''),''),'') as co_name"
        sqlshow &= " , isnull(p.ln_net_balance,0) as ln_net_balance"
        sqlshow &= " , isnull(p.ln_balance,0) as ln_balance"
        sqlshow &= " , (isnull(p.ln_balance,0) * 20 / 100) as ln_balance20"
        sqlshow &= " , isnull(p.cus_no,'') as joint_loan_no"
        sqlshow &= " , isnull(p.Unique_ID,'0') as unique_id"
        sqlshow &= " from tbl_primary_dept p"
        sqlshow &= " left join tbl_primary_co_dept c"
        sqlshow &= " on p.Joint_loan_no = c.Joint_loan_no"
        sqlshow &= " where p.cus_no = '" & joint & "'"
        dtshow = clsCommand.SQL_exec(sqlshow)
        Return dtshow
    End Function

    Public Shared Function selectforshowInserted(ByVal joint As String) As Data.DataTable
        Dim dtshow As Data.DataTable = Nothing
        Dim sqlshow As String = ""

        sqlshow = "select isnull(p.type_loan,'') as type_loan"
        sqlshow &= " , isnull(p.cus_id ,'') as cus_id"
        sqlshow &= " , isnull(p.cus_init,'') as cus_init"
        sqlshow &= " , isnull(p.cus_name,'') as cus_namez"
        sqlshow &= " , isnull(p.cus_init,'') + ' ' + isnull(replace(p.cus_name,isnull(p.cus_init,''),''),'') as cus_name"
        sqlshow &= " , isnull(c.co_id,'') as co_id"
        sqlshow &= " , isnull(c.co_init,'') + ' ' + isnull(replace(c.co_name,isnull(c.co_init,''),''),'') as co_name"
        sqlshow &= " , isnull(p.ln_net_balance,0) as ln_net_balance"
        sqlshow &= " , isnull(p.ln_balance,0) as ln_balance"
        sqlshow &= " , (isnull(p.ln_balance,0) * 20 / 100) as ln_balance20"
        sqlshow &= " , isnull(p.cus_no,'') as joint_loan_no"
        sqlshow &= " , isnull(p.Unique_ID,'0') as unique_id"
        sqlshow &= " from tbl_insert_dept_SL p"
        sqlshow &= " left join tbl_insert_co_dept c"
        sqlshow &= " on p.Joint_loan_no = c.Joint_loan_no"
        sqlshow &= " where p.cus_no = '" & joint & "'"
        dtshow = clsCommand.SQL_exec(sqlshow)
        Return dtshow
    End Function

    Public Shared Function selectforshowInsertCus(ByVal joint As String) As Data.DataTable
        Dim dtshow As Data.DataTable = Nothing
        Dim sqlshow As String = ""

        sqlshow = "select p.insert_Date"
        sqlshow &= " , isnull(p.type_loan,'') as type_loan"
        sqlshow &= " , isnull(p.cus_id ,'') as cus_id"
        sqlshow &= " , isnull(p.cus_init,'') as cus_init"
        sqlshow &= " , isnull(p.cus_name,'') as cus_namez"
        sqlshow &= " , isnull(p.cus_init,'') + ' ' + isnull(replace(p.cus_name,isnull(p.cus_init,''),''),'') as cus_name"
        sqlshow &= " , isnull(c.co_id,'') as co_id"
        sqlshow &= " , isnull(c.co_init,'') as co_init"
        sqlshow &= " , isnull(c.co_name,'') as co_namez"
        sqlshow &= " , isnull(c.co_init,'') + ' ' + isnull(replace(c.co_name,isnull(c.co_init,''),''),'') as co_name"
        sqlshow &= " , isnull(p.ln_net_balance,0) as ln_net_balance"
        sqlshow &= " , isnull(p.ln_balance,0) as ln_balance"
        sqlshow &= " , (isnull(p.ln_balance,0) * 20 / 100) as ln_balance20"
        sqlshow &= " , isnull(p.cus_no,'') as joint_loan_no"
        sqlshow &= " , isnull(p.Unique_ID,'0') as unique_id"
        sqlshow &= " , isnull(p.ICR_ID,'0') as ICR_ID"
        sqlshow &= " , isnull(p.ISIC,'0') as ISIC"
        sqlshow &= " , isnull(p.branch_code,'0') as branch_code"
        sqlshow &= " , isnull(p.prv_code,'0') as prv_code"
        sqlshow &= " , isnull(p.dept_CLS_ID,'0') as dept_CLS_ID"
        sqlshow &= " , isnull(p.regis_set,'0') as regis_set"
        sqlshow &= " , isnull(p.SL_money,0) as SL_money"
        sqlshow &= " , isnull(p.maxSL20,0) as maxSL20"
        sqlshow &= " , isnull(p.SL_aprove_date,'DD-MM-YY') as SL_aprove_date"
        sqlshow &= " , isnull(p.Insert_Date,'DD-MM-YY') as Input_Date"
        sqlshow &= " , isnull(p.[status],'') as [status]"
        sqlshow &= " , isnull(p.[C_BY],'') as C_BY"
        sqlshow &= " , isnull(p.dept_group,'') as dept_group"
        sqlshow &= " from tbl_insert_dept_SL p"
        sqlshow &= " left join tbl_insert_co_dept c"
        sqlshow &= " on p.Joint_loan_no = c.Joint_loan_no"
        sqlshow &= " where p.cus_no = '" & joint & "'"
        dtshow = clsCommand.SQL_exec(sqlshow)
        Return dtshow
    End Function

    Public Shared Function selectforshowUpdateCus(ByVal cus_id As String, ByVal caseSel As String) As Data.DataTable
        Dim dtshow As Data.DataTable = Nothing
        Dim sqlshow As String = ""

        sqlshow = "select isnull(p.type_loan,'') as type_loan"
        sqlshow &= " , isnull(p.cus_no ,'') as cus_no"
        sqlshow &= " , isnull(p.cus_id ,'') as cus_id"
        sqlshow &= " , isnull(p.cus_init,'') as cus_init"
        sqlshow &= " , isnull(p.cus_name,'') as cus_namez"
        sqlshow &= " , isnull(p.cus_init,'') + ' ' + isnull(replace(p.cus_name,isnull(p.cus_init,''),''),'') as cus_name"
        sqlshow &= " , isnull(c.co_id,'') as co_id"
        sqlshow &= " , isnull(c.co_init,'') as co_init"
        sqlshow &= " , isnull(c.co_name,'') as co_namez"
        sqlshow &= " , isnull(c.co_init,'') + ' ' + isnull(replace(c.co_name,isnull(c.co_init,''),''),'') as co_name"
        sqlshow &= " , isnull(p.ln_net_balance,0) as ln_net_balance"
        sqlshow &= " , isnull(p.ln_balance,0) as ln_balance"
        sqlshow &= " , (isnull(p.ln_balance,0) * 20 / 100) as ln_balance20"
        sqlshow &= " , isnull(p.cus_no,'') as joint_loan_no"
        sqlshow &= " , isnull(p.maxSL20,0) as maxSL20"
        sqlshow &= " , isnull(p.Unique_ID,'0') as unique_id"
        sqlshow &= " , isnull(p.ICR_ID,'0') as ICR_ID"
        sqlshow &= " , isnull(p.ISIC,'0') as ISIC"
        sqlshow &= " , isnull(p.branch_code,'0') as branch_code"
        sqlshow &= " , isnull(p.prv_code,'0') as prv_code"
        sqlshow &= " , isnull(p.dept_CLS_ID,'0') as dept_CLS_ID"
        sqlshow &= " , isnull(p.regis_set,'0') as regis_set"
        sqlshow &= " , isnull(p.SL_money,0) as SL_money"
        sqlshow &= " , isnull(p.SL_aprove_date,'DD-MM-YY') as SL_aprove_date"
        sqlshow &= " , isnull(p.[status],'') as [status]"
        sqlshow &= " , isnull(p.[C_BY],'') as C_BY"
        sqlshow &= " , isnull(p.dept_group,'') as dept_group"
        sqlshow &= " from tbl_insert_dept_SL p"
        sqlshow &= " left join tbl_insert_co_dept c"
        sqlshow &= " on p.Joint_loan_no = c.Joint_loan_no"
        sqlshow &= " where p.cus_id = '" & cus_id & "'"

        If caseSel = "row" Then
            sqlshow = sqlshow
        ElseIf caseSel = "max" Then
            Dim newQ As String
            newQ = "select max(m) as m from (select count(cus_no) as m from ("
            newQ = newQ & sqlshow
            newQ = newQ & " ) aa ) aaaa"
            sqlshow = newQ
        End If

        dtshow = clsCommand.SQL_exec(sqlshow)

        Return dtshow
    End Function

    Public Shared Function selectforshowWhoSelectMainCus(ByVal joint As String, ByVal Optional cus_id As String = "", ByVal Optional M As String = "") As Data.DataTable
        Dim dtshow As Data.DataTable = Nothing
        Dim sqlshow As String = ""
        sqlshow = " Select * from"
        sqlshow &= " ("
        sqlshow &= " select isnull(p.type_loan,'') as type_loan"
        sqlshow &= " , isnull(p.account_loan,'') as account_loan"
        sqlshow &= " , isnull(p.cus_id ,'') as cus_id"
        sqlshow &= " , isnull(p.cus_init,'') as cus_init"
        sqlshow &= " , isnull(p.cus_name,'') as cus_namez"
        sqlshow &= " , isnull(p.cus_init,'') + ' ' + isnull(replace(p.cus_name,isnull(p.cus_init,''),''),'') as cus_name"
        sqlshow &= " , isnull(c.co_id,'') as co_id"
        sqlshow &= " , isnull(c.co_init,'') as co_init"
        sqlshow &= " , isnull(c.co_name,'') as co_namez"
        sqlshow &= " , isnull(c.co_init,'') + ' ' + isnull(replace(c.co_name,isnull(c.co_init,''),''),'') as co_name"
        sqlshow &= " , isnull(p.ln_net_balance,0) as ln_net_balance"
        sqlshow &= " , isnull(p.ln_balance,0) as ln_balance"
        sqlshow &= " , (isnull(p.ln_balance,0) * 20 / 100) as ln_balance20"
        sqlshow &= " , isnull(p.cus_no,'') as joint_loan_no"
        sqlshow &= " , isnull(p.Unique_ID,'0') as unique_id"
        sqlshow &= " , isnull(p.dept_group,'') as dept_group"
        sqlshow &= " from tbl_primary_dept p"
        sqlshow &= " left join tbl_primary_co_dept c"
        sqlshow &= " on p.Joint_loan_no = c.Joint_loan_no"
        sqlshow &= " where p.cus_no = '" & joint & "'"
        sqlshow &= " ) Z"
        If M <> "" Then
            If M = "M" Then
                sqlshow &= " WHERE z.cus_id = '" & cus_id & "'"
            Else
                sqlshow &= " WHERE z.co_id = '" & cus_id & "'"
            End If
        End If


        dtshow = clsCommand.SQL_exec(sqlshow)
        Return dtshow
    End Function
End Class
