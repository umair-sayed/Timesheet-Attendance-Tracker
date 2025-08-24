Imports System.Data.OracleClient
Imports System.Web.HttpContext
Imports System.Data
Imports DbUtility
Public Class UserHelper
    Public Function ValidateUser(ByVal strUserId As String, ByVal strPassword As String, ByRef strRole As String, ByRef strUserName As String) As Boolean

        Dim objdata As New DataObjectClass
        Dim bolFlag As Boolean
        Try
            Dim objArrInputParam As OracleParameter() = {New OracleParameter("i_USER_ID", OracleType.VarChar), _
                                                        New OracleParameter("i_USER_PASSWORD", OracleType.VarChar), _
                                                        New OracleParameter("o_USER_VALIDATE_FLAG", OracleType.VarChar, 10), _
                                                        New OracleParameter("o_USER_ROLE", OracleType.VarChar, 10), _
                                                        New OracleParameter("o_USER_NAME", OracleType.VarChar, 100), _
                                                            New OracleParameter("o_OUT_MSG", OracleType.VarChar, 100)}
            objArrInputParam(0).Value = strUserId
            objArrInputParam(1).Value = strPassword
            objArrInputParam(2).Direction = ParameterDirection.Output
            objArrInputParam(3).Direction = ParameterDirection.Output
            objArrInputParam(4).Direction = ParameterDirection.Output
            objArrInputParam(5).Direction = ParameterDirection.Output
            Dim objArrayOut As ArrayList = objdata.getProcArrayList("DEP.DEP_PROC_USER_VALIDATE", objArrInputParam)
            If Not objArrayOut Is Nothing Then
                bolFlag = Boolean.Parse(IIf(IsDBNull(objArrayOut(0)), "False", objArrayOut(0)))
                strRole = IIf(IsDBNull(objArrayOut(1)), "", objArrayOut(1))
                strUserName = IIf(IsDBNull(objArrayOut(2)), "", objArrayOut(2))
            Else
                bolFlag = False
            End If
        Catch ex As Exception
            bolFlag = False
        End Try
        Return bolFlag
    End Function

    Public Function GetUserList() As DataTable
        Dim objdata As New DataObjectClass
        Dim dt As DataTable
        Try
            dt = New DataTable
            Dim objArrInputParam As OracleParameter() = {New OracleParameter("P_RESULT_SET", OracleType.Cursor)}
            objArrInputParam(0).Direction = ParameterDirection.Output
            dt = objdata.getProcDataTable("DEP.DEP_PROC_USER_MST", objArrInputParam)
        Catch ex As Exception
            dt = Nothing
        End Try
        Return dt
    End Function

    Public Function AddNewInternalDeployment(ByVal strSeqNumber As String, ByVal strOperation As String, ByVal strCRId As String, ByVal strDefectId As String, ByVal strAddedBy As String, ByRef strInternalDoc As String) As Boolean
        Dim objdata As New DataObjectClass
        Dim bolFlag As Boolean
        Try
            Dim objArrInputParam As OracleParameter() = {New OracleParameter("I_DOC_NUMBER", OracleType.VarChar), _
                                                        New OracleParameter("I_DOC_CR_ID", OracleType.VarChar), _
                                                        New OracleParameter("I_DOC_DEFECT_ID", OracleType.VarChar), _
                                                        New OracleParameter("I_DOC_SENT_BY", OracleType.VarChar), _
                                                        New OracleParameter("I_DOC_OPERATION", OracleType.VarChar), _
                                                        New OracleParameter("I_DOCUMNET_NAME", OracleType.VarChar, 100), _
                                                            New OracleParameter("O_OUT_MSG", OracleType.VarChar, 100)}
            objArrInputParam(0).Value = strSeqNumber
            objArrInputParam(1).Value = strCRId
            objArrInputParam(2).Value = strDefectId
            objArrInputParam(3).Value = strAddedBy
            objArrInputParam(4).Value = strOperation
            objArrInputParam(5).Direction = ParameterDirection.Output
            objArrInputParam(6).Direction = ParameterDirection.Output
            Dim objArrayOut As ArrayList = objdata.getProcArrayList("DEP.SP_PROC_INTDOC_ADD_MODIFY", objArrInputParam)
            If Not objArrayOut Is Nothing Then
                strInternalDoc = IIf(IsDBNull(objArrayOut(0)), "", objArrayOut(0))
                strInternalDoc = IIf(objArrayOut(0).Equals("NA"), "", objArrayOut(0))
                If String.IsNullOrEmpty(strInternalDoc.Trim) Then
                    bolFlag = False
                Else
                    bolFlag = True
                End If
            Else
                bolFlag = False
            End If
        Catch ex As Exception
            bolFlag = False
        End Try
        Return bolFlag
    End Function

    Public Function AddModifyUser(ByVal objUser As UserData, ByVal strOperation As String, ByRef strOutMsg As String) As Boolean
        Dim objdata As New DataObjectClass
        Dim bolFlag As Boolean
        Try
            Dim objArrInputParam As OracleParameter() = {New OracleParameter("I_USER_SEQ", OracleType.VarChar), _
                                                        New OracleParameter("I_USER_ID", OracleType.VarChar), _
                                                        New OracleParameter("I_USER_NAME", OracleType.VarChar), _
                                                        New OracleParameter("I_USER_EMAIL", OracleType.VarChar), _
                                                        New OracleParameter("I_USER_ROLE", OracleType.VarChar), _
                                                        New OracleParameter("I_USER_OPERATION", OracleType.VarChar), _
                                                            New OracleParameter("O_OUT_MSG", OracleType.VarChar, 100)}
            objArrInputParam(0).Value = objUser.UserSequence
            objArrInputParam(1).Value = objUser.UserId
            objArrInputParam(2).Value = objUser.UserName
            objArrInputParam(3).Value = objUser.UserEmail
            objArrInputParam(4).Value = objUser.UserRole
            objArrInputParam(5).Value = strOperation
            objArrInputParam(6).Direction = ParameterDirection.Output
            Dim objArrayOut As ArrayList = objdata.getProcArrayList("DEP.DEP_PROC_USER_ADD_MODIFY", objArrInputParam)
            If Not objArrayOut Is Nothing Then
                strOutMsg = IIf(IsDBNull(objArrayOut(0)), "", objArrayOut(0))
                strOutMsg = IIf(objArrayOut(0).Equals("NA"), "", objArrayOut(0))
                If Not String.IsNullOrEmpty(strOutMsg.Trim) Then
                    bolFlag = False
                Else
                    bolFlag = True
                End If
            Else
                bolFlag = False
            End If
        Catch ex As Exception
            bolFlag = False
        End Try
        Return bolFlag
    End Function

    Public Function ModifyUserPassword(ByVal strUserId As String, ByVal strOldPassword As String, ByVal strNewPassword As String, ByVal strOperation As String, ByRef strOutMsg As String) As Boolean
        Dim objdata As New DataObjectClass
        Dim bolFlag As Boolean
        Try
            Dim objArrInputParam As OracleParameter() = {New OracleParameter("I_USER_ID", OracleType.VarChar), _
                                                        New OracleParameter("I_USER_PASS", OracleType.VarChar), _
                                                        New OracleParameter("I_USER_NEW_PASS", OracleType.VarChar), _
                                                        New OracleParameter("I_USER_OPERATION", OracleType.VarChar), _
                                                            New OracleParameter("O_OUT_MSG", OracleType.VarChar, 100)}
            objArrInputParam(0).Value = strUserId
            objArrInputParam(1).Value = strOldPassword
            objArrInputParam(2).Value = strNewPassword
            objArrInputParam(3).Value = strOperation
            objArrInputParam(4).Direction = ParameterDirection.Output
            Dim objArrayOut As ArrayList = objdata.getProcArrayList("DEP.DEP_PROC_USER_PASSWORD_CHANGE", objArrInputParam)
            If Not objArrayOut Is Nothing Then
                strOutMsg = IIf(IsDBNull(objArrayOut(0)), "", objArrayOut(0))
                strOutMsg = IIf(objArrayOut(0).Equals("NA"), "", objArrayOut(0))
                If Not String.IsNullOrEmpty(strOutMsg.Trim) Then
                    bolFlag = False
                Else
                    bolFlag = True
                End If
            Else
                bolFlag = False
            End If
        Catch ex As Exception
            bolFlag = False
        End Try
        Return bolFlag
    End Function

    Public Function GetUserActivityMenu(ByVal strRole As String) As String
        Dim objdata As New DataObjectClass
        Dim dt As DataTable
        Dim strHtmlString As String = ""
        Try
            dt = New DataTable
            Dim objArrInputParam As OracleParameter() = {New OracleParameter("I_USER_ROLE", OracleType.VarChar), _
                                                            New OracleParameter("P_RESULT_SET", OracleType.Cursor)}
            objArrInputParam(0).Value = strRole
            objArrInputParam(1).Direction = ParameterDirection.Output
            dt = objdata.getProcDataTable("DEP.DEP_PROC_GET_USER_ACTIVITY", objArrInputParam)
            If Not dt Is Nothing Then
                strHtmlString = "<ul class='ul-sidebar' runat='server'>"
                strHtmlString = strHtmlString + " <li class='li-sidebar selected'><a href='frmHome.aspx' class='home'>Home</a></li>"
                For Each dtr As DataRow In dt.Rows
                    strHtmlString = strHtmlString + "<li class='li-sidebar'><a href='" + dtr.Item("FORM_PATH").ToString() + "' class='" + dtr.Item("ICONS").ToString() + "'> " + dtr.Item("FORM_DESCRIPTION").ToString() + "</a></li>"
                Next
                strHtmlString = strHtmlString + "</ul>"
            Else
                strHtmlString = ""
            End If
        Catch ex As Exception
            strHtmlString = ""
        End Try
        Return strHtmlString
    End Function

    Public Function GetInternalDeploymentNumber() As String
        Dim objdata As New DataObjectClass
        Dim bolFlag As Boolean
        Try
            Dim objArrInputParam As OracleParameter() = {New OracleParameter("O_OUT_MSG", OracleType.VarChar, 100)}
            objArrInputParam(0).Direction = ParameterDirection.Output
            Dim objArrayOut As ArrayList = objdata.getProcArrayList("DEP.SP_GET_NEW_INT_DEP_ID", objArrInputParam)
            If Not objArrayOut Is Nothing Then
                Return IIf(IsDBNull(objArrayOut(0)), "", objArrayOut(0))
            Else
                Return String.Empty
            End If
        Catch ex As Exception
            bolFlag = False
        End Try
        Return bolFlag
    End Function
End Class

Public Structure UserData
    Public UserName As String
    Public UserRole As String
    Public UserId As String
    Public UserEmail As String
    Public UserSequence As String
End Structure


