Imports System.Data.OracleClient
Imports System.Web.HttpContext
Imports System.Data
Imports DbUtility

Public Class IdtHelper
    Public Shared Function GetMyBuildDashboard(ByVal strUserId As String, ByVal strStatus As String) As DataTable
        Try
            Dim objdata As New DataObjectClass
            Dim dt As DataTable
            Dim objArrInputParam As OracleParameter() = {New OracleParameter("strUserName", OracleType.VarChar), _
                                                          New OracleParameter("strStatus", OracleType.VarChar), _
                                                          New OracleParameter("P_RESULT_SET", OracleType.Cursor)}
            objArrInputParam(0).Value = strUserId
            objArrInputParam(1).Value = strStatus
            objArrInputParam(2).Direction = ParameterDirection.Output
            dt = objdata.getProcDataTable("DEP.SP_GET_BUILD_DASHBOARD", objArrInputParam)
            Return dt
        Catch ex As Exception

        End Try
    End Function

    Public Shared Function GetMyBuildIDDashboard(ByVal strUserId As String, ByVal strUserRole As String, ByVal strStatus As String, ByVal strBuildNo As String) As DataTable
        Try
            Dim objdata As New DataObjectClass
            Dim dt As DataTable
            Dim objArrInputParam As OracleParameter() = {New OracleParameter("strUserName", OracleType.VarChar), _
                                                          New OracleParameter("strStatus", OracleType.VarChar), _
                                                          New OracleParameter("strBuildID", OracleType.VarChar), _
                                                          New OracleParameter("P_RESULT_SET", OracleType.Cursor)}
            objArrInputParam(0).Value = strUserId
            objArrInputParam(1).Value = strStatus
            objArrInputParam(2).Value = strBuildNo
            objArrInputParam(3).Direction = ParameterDirection.Output
            dt = objdata.getProcDataTable("DEP.SP_GET_BUILD_ID_DASHBOARD", objArrInputParam)
            Return dt
        Catch ex As Exception

        End Try
    End Function

    Public Shared Function GetHomeBuildDashboard(ByVal strUserId As String, ByVal strStatus As String) As DataTable
        Try
            Dim objdata As New DataObjectClass
            Dim dt As DataTable
            Dim objArrInputParam As OracleParameter() = {New OracleParameter("strUserName", OracleType.VarChar), _
                                                          New OracleParameter("strStatus", OracleType.VarChar), _
                                                          New OracleParameter("P_RESULT_SET", OracleType.Cursor)}
            objArrInputParam(0).Value = strUserId
            objArrInputParam(1).Value = strStatus
            objArrInputParam(2).Direction = ParameterDirection.Output
            dt = objdata.getProcDataTable("DEP.SP_BUILD_HOME_BOARD", objArrInputParam)
            Return dt
        Catch ex As Exception

        End Try
    End Function

    Public Shared Function GetBuildInformation(ByVal strBuildNo As String) As DataTable
        Try
            Dim objdata As New DataObjectClass
            Dim dt As DataTable
            Dim objArrInputParam As OracleParameter() = {New OracleParameter("strBuildNo", OracleType.VarChar, 200), _
                                                            New OracleParameter("P_RESULT_SET", OracleType.Cursor)}
            objArrInputParam(0).Direction = ParameterDirection.Input
            objArrInputParam(1).Direction = ParameterDirection.Output
            objArrInputParam(0).Value = strBuildNo
            dt = objdata.getProcDataTable("DEP.SP_GET_BUILDINFO", objArrInputParam)
            Return dt
        Catch ex As Exception

        End Try
    End Function

    Public Shared Function GetBuildFilesInformation(ByVal strUserName As String) As DataTable
        Try
            Dim objdata As New DataObjectClass
            Dim dt As DataTable
            Dim objArrInputParam As OracleParameter() = {New OracleParameter("strBuildNo", OracleType.VarChar, 20), _
                                                            New OracleParameter("P_RESULT_SET", OracleType.Cursor)}
            objArrInputParam(0).Direction = ParameterDirection.Input
            objArrInputParam(1).Direction = ParameterDirection.Output
            objArrInputParam(0).Value = strUserName
            dt = objdata.getProcDataTable("DEP.SP_GET_BUILD_FILEINFO", objArrInputParam)
            Return dt
        Catch ex As Exception

        End Try
    End Function

    Public Shared Function FileUpload(ByVal strUserName As String) As String
        Try
            Return String.Empty
        Catch ex As Exception

        End Try
    End Function

    Public Function GetMyInternalDocDetails(ByVal strInternalDepNumber As String, ByVal strVersionNumber As String, ByVal strQueryId As String) As DataTable
        Try
            Dim objdata As New DataObjectClass
            Dim dt As DataTable
            Dim objArrInputParam As OracleParameter() = {New OracleParameter("I_INTERNAL_DEPLOYMENT_NUM", OracleType.VarChar), _
                                                         New OracleParameter("I_VERSION_NUM", OracleType.VarChar), _
                                                            New OracleParameter("I_DEPLOYMENT_TYPE", OracleType.VarChar), _
                                                            New OracleParameter("P_RESULT_SET", OracleType.Cursor)}
            objArrInputParam(3).Direction = ParameterDirection.Output
            objArrInputParam(0).Value = strInternalDepNumber
            objArrInputParam(1).Value = strVersionNumber
            objArrInputParam(2).Value = strQueryId
            dt = objdata.getProcDataTable("DEP.SP_GET_INT_MST_DTLS", objArrInputParam)
            Return dt
        Catch ex As Exception
        End Try
    End Function

    Public Function GetMyInternalDashboard(ByVal strUserId As String, ByVal strUserRole As String, ByVal strStatus As String) As DataTable
        Dim dt As DataTable
        Try
            Dim objdata As New DataObjectClass
            dt = New DataTable
            Dim objArrInputParam As OracleParameter() = {New OracleParameter("strUserId", OracleType.VarChar), _
                                                         New OracleParameter("strUserRole", OracleType.VarChar), _
                                                         New OracleParameter("strStatus", OracleType.VarChar), _
                                                         New OracleParameter("P_RESULT_SET", OracleType.Cursor)}

            objArrInputParam(0).Value = strUserId
            objArrInputParam(1).Value = strUserRole
            objArrInputParam(2).Value = strStatus

            objArrInputParam(3).Direction = ParameterDirection.Output
            dt = objdata.getProcDataTable("DEP.SP_GET_INTDOC_DASHBOARD", objArrInputParam)
            Return dt
        Catch ex As Exception
        Finally
            dt = Nothing
        End Try
    End Function

    Public Function GetMyIntDashboard(ByVal strUserId As String, ByVal strUserRole As String, ByVal strStatus As String, ByVal strIntDepNo As String) As DataTable
        Dim dt As DataTable
        Try
            Dim objdata As New DataObjectClass
            dt = New DataTable
            Dim objArrInputParam As OracleParameter() = {New OracleParameter("strUserId", OracleType.VarChar), _
                                                         New OracleParameter("strUserRole", OracleType.VarChar), _
                                                         New OracleParameter("strStatus", OracleType.VarChar), _
                                                         New OracleParameter("strDepId", OracleType.VarChar), _
                                                         New OracleParameter("P_RESULT_SET", OracleType.Cursor)}

            objArrInputParam(0).Value = strUserId
            objArrInputParam(1).Value = strUserRole
            objArrInputParam(2).Value = strStatus
            objArrInputParam(3).Value = strIntDepNo
            objArrInputParam(4).Direction = ParameterDirection.Output
            dt = objdata.getProcDataTable("DEP.SP_GET_INT_DASHBOARD", objArrInputParam)
            Return dt
        Catch ex As Exception
        Finally
            dt = Nothing
        End Try
    End Function

    Public Function GetNewInternalDepId(ByVal strID As String, ByVal strMode As String) As ArrayList
        Try
            Dim objdata As New DataObjectClass
            Dim objArrInputParam As OracleParameter() = {New OracleParameter("I_INTERNAL_DEPLOYMENT_ID", OracleType.VarChar), _
                                                         New OracleParameter("I_MODE", OracleType.VarChar), _
                                                         New OracleParameter("O_VERSION_NO", OracleType.VarChar, 200)}

            objArrInputParam(0).Value = strID
            objArrInputParam(1).Value = strMode
            objArrInputParam(2).Direction = ParameterDirection.Output
            Dim lstIntInfo As ArrayList = objdata.getProcArrayList("DEP.SP_GET_ONLY_INTID", objArrInputParam)
            Return lstIntInfo
        Catch ex As Exception

        End Try
    End Function

    Public Function GetNewBuildId(ByVal strUserId As String) As String
        Try
            Dim objdata As New DataObjectClass
            Dim objArrInputParam As OracleParameter() = {New OracleParameter("I_CREATED_BY", OracleType.VarChar, 200), _
                                                         New OracleParameter("O_BUILD_ID", OracleType.VarChar, 200)}

            objArrInputParam(0).Direction = ParameterDirection.Input
            objArrInputParam(1).Direction = ParameterDirection.Output
            objArrInputParam(0).Value = strUserId
            Dim lstIntInfo As ArrayList = objdata.getProcArrayList("DEP.SP_ADD_BUILDID", objArrInputParam)
            If Not lstIntInfo Is Nothing Then
                Return lstIntInfo(0)
            Else
                Return String.Empty
            End If
        Catch ex As Exception
        End Try
    End Function

    Public Shared Function GetEmailInformation(ByVal strInternalDeployemntNo As String, ByVal strVersionNo As String, ByVal strUserId As String, ByVal strDepType As String, ByVal strSeries As String) As DataTable
        Try
            Dim objdata As New DataObjectClass
            Dim dt As DataTable
            Dim objArrInputParam As OracleParameter() = {New OracleParameter("I_Internal_Deployment_Id", OracleType.VarChar), _
                                                         New OracleParameter("I_Version_Id", OracleType.VarChar), _
                                                         New OracleParameter("I_User_Id", OracleType.VarChar), _
                                                          New OracleParameter("I_For", OracleType.VarChar), _
                                                          New OracleParameter("I_SERIES", OracleType.VarChar), _
                                                            New OracleParameter("P_Result_Set", OracleType.Cursor)}
            objArrInputParam(0).Value = strInternalDeployemntNo
            objArrInputParam(1).Value = strVersionNo
            objArrInputParam(2).Value = strUserId
            objArrInputParam(3).Value = strDepType
            objArrInputParam(4).Value = strSeries
            objArrInputParam(5).Direction = ParameterDirection.Output

            dt = objdata.getProcDataTable("Dep.Sp_Get_Email_Info", objArrInputParam)
            Return dt
        Catch ex As Exception

        End Try
    End Function

    Public Shared Function IsApprovalValid(ByVal strRoleType As String) As Boolean
        Try
            Dim objdata As New DataObjectClass
            Dim objArrInputParam As OracleParameter() = {New OracleParameter("I_User_Role", OracleType.VarChar), _
                                                         New OracleParameter("O_Valid_User", OracleType.VarChar, 20)}
            objArrInputParam(0).Value = strRoleType
            objArrInputParam(1).Direction = ParameterDirection.Output

            Dim lstIntInfo As ArrayList = objdata.getProcArrayList("Dep.SP_IS_APPROVAL", objArrInputParam)

            Return CBool(lstIntInfo.Item(0))
        Catch ex As Exception
        End Try
    End Function

    Public Shared Function GetBuildFilesInformationLOV(ByVal strLOV As String, ByVal strModule As String, ByVal strSubModule As String, ByVal strFileComponent As String) As DataTable
        Try
            Dim objdata As New DataObjectClass
            Dim dt As DataTable
            Dim objArrInputParam As OracleParameter() = {New OracleParameter("I_LOV", OracleType.VarChar), _
                                                         New OracleParameter("I_MODULE_NAME", OracleType.VarChar), _
                                                         New OracleParameter("I_SUB_MODULE", OracleType.VarChar), _
                                                         New OracleParameter("I_FILE_NAME", OracleType.VarChar), _
                                                            New OracleParameter("P_RESULT_SET", OracleType.Cursor)}
            objArrInputParam(0).Value = strLOV
            objArrInputParam(1).Value = strModule
            objArrInputParam(2).Value = strSubModule
            objArrInputParam(3).Value = strFileComponent
            objArrInputParam(4).Direction = ParameterDirection.Output

            dt = objdata.getProcDataTable("DEP.SP_GET_LOV_FILEINFO", objArrInputParam)
            Return dt
        Catch ex As Exception

        End Try
    End Function

    Public Function GetMyGCDeploymentDetails(ByVal strGCDepNumber As String, ByVal strVersion As String, ByVal strSeries As String) As DataTable
        Try
            Dim objdata As New DataObjectClass
            Dim dt As DataTable
            Dim objArrInputParam As OracleParameter() = {New OracleParameter("I_GC_ID", OracleType.VarChar), _
                                                         New OracleParameter("I_VERSION", OracleType.VarChar), _
                                                         New OracleParameter("I_SERIES", OracleType.VarChar), _
                                                            New OracleParameter("P_RESULT_SET", OracleType.Cursor)}
            objArrInputParam(0).Value = strGCDepNumber
            objArrInputParam(1).Value = strVersion
            objArrInputParam(2).Value = strSeries
            objArrInputParam(3).Direction = ParameterDirection.Output
            dt = objdata.getProcDataTable("DEP.SP_GET_GC_MST_DTLS", objArrInputParam)
            Return dt
        Catch ex As Exception
        End Try
    End Function

    Public Function GetIntDepRangeInfoTypeWise(ByVal strInternalDepNumber As String, ByVal strInternalDepVersion As String, ByVal strQueryId As String, ByVal strMode As String, ByVal strSeries As String) As DataTable
        Dim dt As DataTable
        Try
            Dim objdata As New DataObjectClass
            Dim objArrInputParam As OracleParameter() = {New OracleParameter("I_INTERNAL_DEPLOYMENT_NUM", OracleType.VarChar), _
                                                         New OracleParameter("I_VERSION_NUM", OracleType.VarChar), _
                                                            New OracleParameter("I_DEPLOYMENT_TYPE", OracleType.VarChar), _
                                                            New OracleParameter("I_MODE", OracleType.VarChar), _
                                                            New OracleParameter("I_SERIES", OracleType.VarChar), _
                                                            New OracleParameter("P_RESULT_SET", OracleType.Cursor)}
            objArrInputParam(5).Direction = ParameterDirection.Output
            objArrInputParam(0).Value = strInternalDepNumber
            objArrInputParam(1).Value = strInternalDepVersion
            objArrInputParam(2).Value = strQueryId
            objArrInputParam(3).Value = strMode
            objArrInputParam(4).Value = strSeries

            dt = objdata.getProcDataTable("DEP.SP_GET_GC_INT_MST_DTLS", objArrInputParam)

        Catch ex As Exception
        End Try
        Return dt
    End Function

    Public Shared Function GetIntDepRangeInfo(ByVal strIntDepStartNo As String, ByVal strIntDepEndNo As String) As DataTable
        Dim dt As DataTable
        Try
            Dim objdata As New DataObjectClass
            dt = New DataTable
            Dim objArrInputParam As OracleParameter() = {New OracleParameter("strIntStartId", OracleType.VarChar), _
                                                         New OracleParameter("strVerStart", OracleType.VarChar), _
                                                         New OracleParameter("strVerEnd", OracleType.VarChar), _
                                                         New OracleParameter("P_RESULT_SET", OracleType.Cursor)}

            objArrInputParam(0).Value = strIntDepStartNo.Substring(0, 10)
            If strIntDepStartNo.Contains(".") Then
                If strIntDepStartNo.Length = (strIntDepStartNo.IndexOf(".") + 1) Then
                    objArrInputParam(1).Value = "0"
                Else
                    objArrInputParam(1).Value = strIntDepStartNo.Substring(strIntDepStartNo.IndexOf(".") + 1)
                End If
            Else
                objArrInputParam(1).Value = "0"
            End If

            If strIntDepEndNo.Contains(".") Then
                If strIntDepEndNo.Length = (strIntDepEndNo.IndexOf(".") + 1) Then
                    objArrInputParam(2).Value = "0"
                Else
                    objArrInputParam(2).Value = strIntDepEndNo.Substring(strIntDepEndNo.IndexOf(".") + 1)
                End If
            Else
                objArrInputParam(2).Value = "0"
            End If

            objArrInputParam(3).Direction = ParameterDirection.Output
            dt = objdata.getProcDataTable("DEP.SP_GET_GC_DEP_INT", objArrInputParam)
            Return dt
        Catch ex As Exception
        Finally
            dt = Nothing
        End Try
    End Function

    Public Function GetMyGCDashboard(ByVal strUserId As String, ByVal strUserRole As String, ByVal strStatus As String, ByVal strDepNo As String) As DataTable
        Dim dt As DataTable
        Try
            Dim objdata As New DataObjectClass
            dt = New DataTable
            Dim objArrInputParam As OracleParameter() = {New OracleParameter("strUserId", OracleType.VarChar), _
                                                         New OracleParameter("strUserRole", OracleType.VarChar), _
                                                         New OracleParameter("strStatus", OracleType.VarChar), _
                                                         New OracleParameter("strDepId", OracleType.VarChar), _
                                                         New OracleParameter("P_RESULT_SET", OracleType.Cursor)}

            objArrInputParam(0).Value = strUserId
            objArrInputParam(1).Value = strUserRole
            objArrInputParam(2).Value = strStatus
            objArrInputParam(3).Value = strDepNo
            objArrInputParam(4).Direction = ParameterDirection.Output
            dt = objdata.getProcDataTable("DEP.SP_GET_GC_DASHBOARD", objArrInputParam)
            Return dt
        Catch ex As Exception
        Finally
            dt = Nothing
        End Try

    End Function

    Public Shared Function GetGCCRDefectInfo(ByVal strGCDeploymentId As String) As DataTable
        Dim dt As DataTable
        Try
            Dim objdata As New DataObjectClass
            dt = New DataTable
            Dim objArrInputParam As OracleParameter() = {New OracleParameter("GC_DEP_ID", OracleType.VarChar), _
                                                         New OracleParameter("P_RESULT_SET", OracleType.Cursor)}

            objArrInputParam(0).Value = strGCDeploymentId
            objArrInputParam(1).Direction = ParameterDirection.Output
            dt = objdata.getProcDataTable("DEP.SP_GET_CR_INFO", objArrInputParam)
            Return dt
        Catch ex As Exception
        Finally
            dt = Nothing
        End Try
    End Function

    Public Shared Function GetIntDepCRAndDefectWise(ByVal strCRDefectIds As String, ByVal strUserId As String) As DataTable
        Dim dt As DataTable
        Try
            Dim objdata As New DataObjectClass
            dt = New DataTable
            Dim objArrInputParam As OracleParameter() = {New OracleParameter("strCRDefectId", OracleType.VarChar), _
                                                         New OracleParameter("strUserName", OracleType.VarChar), _
                                                         New OracleParameter("P_RESULT_SET", OracleType.Cursor)}

            objArrInputParam(0).Value = strCRDefectIds.Replace(" ", String.Empty)
            objArrInputParam(1).Value = strUserId
            objArrInputParam(2).Direction = ParameterDirection.Output
            dt = objdata.getProcDataTable("DEP.SP_GET_GC_DEP_CR_DEFECT", objArrInputParam)
            Return dt
        Catch ex As Exception
        Finally
            dt = Nothing
        End Try
    End Function

    Public Shared Function GetMyBuildDashboardHome(ByVal strSearchType As String, ByVal strUserId As String, ByVal strParamType As String) As DataTable
        Try
            Dim objdata As New DataObjectClass
            Dim dt As DataTable
            Dim objArrInputParam As OracleParameter() = {New OracleParameter("STR_CRITERIA", OracleType.VarChar), _
                                                         New OracleParameter("PARAM_VAL", OracleType.VarChar), _
                                                         New OracleParameter("SEARCH_TYPE", OracleType.VarChar), _
                                                         New OracleParameter("P_RESULT_SET", OracleType.Cursor)}
            objArrInputParam(0).Value = strUserId.ToUpper
            objArrInputParam(1).Value = strParamType
            objArrInputParam(2).Value = strSearchType
            objArrInputParam(3).Direction = ParameterDirection.Output
            dt = objdata.getProcDataTable("DEP.SP_GET_DASHBOARD_HOME", objArrInputParam)
            Return dt
        Catch ex As Exception

        End Try
    End Function

    Public Shared Function GetMyBuildDashboardHomeCount(ByVal strUserName As String) As DataTable
        Try
            Dim objdata As New DataObjectClass
            Dim dt As DataTable
            Dim objArrInputParam As OracleParameter() = {New OracleParameter("STR_USERNAME", OracleType.VarChar), _
                                                         New OracleParameter("P_RESULT_SET", OracleType.Cursor)}
            objArrInputParam(0).Value = strUserName
            objArrInputParam(1).Direction = ParameterDirection.Output
            dt = objdata.getProcDataTable("DEP.SP_GET_DASHBOARD_COUNT", objArrInputParam)
            Return dt
        Catch ex As Exception

        End Try
    End Function

    Public Shared Function InsertAssemblyInfo(ByVal strBuildNo As String, ByVal strOp As String) As String
        Try
            Dim objdata As New DataObjectClass
            Dim objArrInputParam As OracleParameter() = {New OracleParameter("strBuildNo", OracleType.VarChar), _
                                                         New OracleParameter("strOp", OracleType.VarChar), _
                                                            New OracleParameter("P_RESULT_SET", OracleType.VarChar, 20)}
            objArrInputParam(0).Value = strBuildNo
            objArrInputParam(1).Value = strOp
            objArrInputParam(2).Direction = ParameterDirection.Output

            Dim lstIntInfo As ArrayList = objdata.getProcArrayList("DEP.SP_INSERT_ASSEMBLY_INFO", objArrInputParam)
            If Not lstIntInfo Is Nothing Then
                Return lstIntInfo(0)
            Else
                Return String.Empty
            End If
        Catch ex As Exception
        End Try
    End Function

    Public Shared Function GetTimeSavedInfo() As DataTable
        Try
            Dim objdata As New DataObjectClass
            Dim dt As DataTable
            Dim objArrInputParam As OracleParameter() = {New OracleParameter("P_RESULT_SET", OracleType.Cursor)}
            objArrInputParam(0).Direction = ParameterDirection.Output
            dt = objdata.getProcDataTable("DEP.SP_IDT_SAVED_TIME", objArrInputParam)
            Return dt
        Catch ex As Exception
        End Try
    End Function

    Public Shared Function GetDependencyInfo(ByVal strDeploymentNumber As String, ByVal strVersion As String, ByVal strSeriesType As String, ByVal strUserId As String) As DataTable
        Try
            Dim objdata As New DataObjectClass
            Dim dt As DataTable
            Dim objArrInputParam As OracleParameter() = {New OracleParameter("I_GC_DEP_ID", OracleType.VarChar), _
                                                         New OracleParameter("I_VERSION", OracleType.VarChar), _
                                                         New OracleParameter("I_SERIES", OracleType.VarChar), _
                                                         New OracleParameter("I_USER_ID", OracleType.VarChar), _
                                                         New OracleParameter("P_RESULT_SET", OracleType.Cursor)}
            objArrInputParam(0).Value = strDeploymentNumber
            objArrInputParam(1).Value = strVersion
            objArrInputParam(2).Value = strSeriesType
            objArrInputParam(3).Value = strUserId
            objArrInputParam(4).Direction = ParameterDirection.Output
            dt = objdata.getProcDataTable("DEP.SP_DEPENDENCY_INFO", objArrInputParam)
            Return dt
        Catch ex As Exception

        End Try
    End Function

    Public Shared Function GetMailServerInfo() As ArrayList
        Try
            Dim objdata As New DataObjectClass
            Dim dt As ArrayList
            Dim objArrInputParam As OracleParameter() = {New OracleParameter("O_MAILSERVERIP", OracleType.VarChar, 100), _
                                                         New OracleParameter("O_SMTPPORT", OracleType.VarChar, 100), _
                                                         New OracleParameter("O_MAIL_FROM_USER", OracleType.VarChar, 100)}

            objArrInputParam(0).Direction = ParameterDirection.Output
            objArrInputParam(1).Direction = ParameterDirection.Output
            objArrInputParam(2).Direction = ParameterDirection.Output
            dt = objdata.getProcArrayList("DEP.GENPROC_GET_MAILSERVER_INFO", objArrInputParam)
            Return dt
        Catch ex As Exception

        End Try
    End Function

    Public Shared Function GetDataForGraph(ByVal strType As String) As DataTable
        Try
            Dim objdata As New DataObjectClass
            Dim dt As DataTable
            Dim objArrInputParam As OracleParameter() = {New OracleParameter("I_TYPE", OracleType.VarChar, 10), _
                                                         New OracleParameter("P_RESULT_SET", OracleType.Cursor)}
            objArrInputParam(0).Value = strType
            objArrInputParam(0).Direction = ParameterDirection.Input
            objArrInputParam(1).Direction = ParameterDirection.Output
            dt = objdata.getProcDataTable("DEP.SP_GET_GRAPH_INFO", objArrInputParam)
            Return dt
        Catch ex As Exception
        End Try
    End Function

    Public Shared Function GetDataForGraph(ByVal strType As String, ByVal strUserName As String) As DataTable
        Try
            Dim objdata As New DataObjectClass
            Dim dt As DataTable
            Dim objArrInputParam As OracleParameter() = {New OracleParameter("I_TYPE", OracleType.VarChar), _
                                                         New OracleParameter("I_USER_NAME", OracleType.VarChar), _
                                                         New OracleParameter("P_RESULT_SET", OracleType.Cursor)}
            objArrInputParam(0).Value = strType
            objArrInputParam(1).Value = strUserName
            objArrInputParam(2).Direction = ParameterDirection.Output
            dt = objdata.getProcDataTable("DEP.SP_GET_GRAPH_INFO_USER", objArrInputParam)
            Return dt
        Catch ex As Exception
        End Try
    End Function

    Public Shared Sub WriteLog(ByVal strLogFrom As String, ByVal strPageName As String, ByVal strFunctionName As String, ByVal strErrorMsg As String, ByVal strErrorStackMsg As String)
        Dim cdoc_daccess As New DataObjectClass
        Dim arrSAVEOutParamList_New As ArrayList
        Try
            Dim objArrInputParam_New As OracleParameter() = {New OracleParameter("I_LOG_TYPE", OracleType.VarChar), _
                                                         New OracleParameter("I_LOG_FROM", OracleType.VarChar), _
                                                         New OracleParameter("I_PAGE_NAME", OracleType.VarChar), _
                                                         New OracleParameter("I_FUNCTION_NAME", OracleType.VarChar), _
                                                         New OracleParameter("I_ERROR_MSG", OracleType.VarChar), _
                                                         New OracleParameter("I_ERROR_STACK", OracleType.VarChar)}

            objArrInputParam_New(0).Value = "ERROR"
            objArrInputParam_New(1).Value = strLogFrom
            objArrInputParam_New(2).Value = strPageName
            objArrInputParam_New(3).Value = strFunctionName
            objArrInputParam_New(4).Value = strErrorMsg
            If strErrorStackMsg Is Nothing Then
                strErrorStackMsg = "No Stack Message."
            ElseIf strErrorStackMsg = String.Empty Then
                strErrorStackMsg = "No Stack Message."
            ElseIf strErrorMsg.Length > 4000 Then
                strErrorStackMsg = strErrorStackMsg.Substring(0, 3999)
            End If
            objArrInputParam_New(5).Value = strErrorStackMsg
            arrSAVEOutParamList_New = cdoc_daccess.getProcArrayList("DEP.PROC_LOG_APPLICAION_ERROR", objArrInputParam_New)
        Catch ex As Exception
        Finally
            cdoc_daccess.Dispose()
        End Try
    End Sub

    Public Shared Function DeleteGCDeploymentInfo(ByVal strGCDeploymentId As String, ByVal strGCDeploymentVersion As String, ByVal strSeries As String, ByVal strUserName As String) As Boolean
        Try
            Dim objdata As New DataObjectClass
            Dim dt As ArrayList
            Dim objArrInputParam As OracleParameter() = {New OracleParameter("I_GC_DEP_ID", OracleType.VarChar), _
                                                         New OracleParameter("I_VERSION", OracleType.VarChar), _
                                                         New OracleParameter("I_SERIES", OracleType.VarChar), _
                                                         New OracleParameter("I_USER_ID", OracleType.VarChar), _
                                                         New OracleParameter("P_RESULT_SET", OracleType.VarChar, 10)}
            objArrInputParam(0).Value = strGCDeploymentId
            objArrInputParam(1).Value = strGCDeploymentVersion
            objArrInputParam(2).Value = strSeries
            objArrInputParam(3).Value = strUserName
            objArrInputParam(4).Direction = ParameterDirection.Output
            dt = objdata.getProcArrayList("DEP.SP_DELETE_GC_INFO", objArrInputParam)
            If Not IsNothing(dt) Then
                If dt.Item(0).ToString() = "SUCCESS" Then
                    objdata.CommitTransaction()
                    Return True
                Else
                    Return False
                End If
            Else
                Return False
            End If
        Catch ex As Exception
        End Try
    End Function

    Public Shared Function GetDataForGraphQuarterWise(ByVal strType As String) As DataTable
        Try
            Dim objdata As New DataObjectClass
            Dim dt As DataTable
            Dim objArrInputParam As OracleParameter() = {New OracleParameter("I_TYPE", OracleType.VarChar, 10), _
                                                         New OracleParameter("P_RESULT_SET", OracleType.Cursor)}
            objArrInputParam(0).Value = strType
            objArrInputParam(0).Direction = ParameterDirection.Input
            objArrInputParam(1).Direction = ParameterDirection.Output
            dt = objdata.getProcDataTable("DEP.SP_GET_GRAPH_INFO_QTR_WISE", objArrInputParam)
            Return dt
        Catch ex As Exception
        End Try
    End Function
End Class
