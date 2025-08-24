Imports System.Web.Caching
Imports System.Web.HttpContext
Imports System.Text
Imports System.Text.RegularExpressions
Imports DbUtility
Imports System.Net
Imports System.Reflection
Imports System.IO

Public Class GenericHelper
    Inherits System.Web.UI.Page
    Shared returnVale As String
    Shared errorMsg As String

    Shared Property ReturnValue() As String
        Get
            Return returnVale
        End Get
        Set(ByVal value As String)
            returnVale = value
        End Set
    End Property

    Shared Property ErrorMessage() As String
        Get
            Return errorMsg
        End Get
        Set(ByVal value As String)
            errorMsg = value
        End Set
    End Property

    Shared Function getSingleValue(ByVal strQuery As String) As String
        Try
            returnVale = String.Empty
            Dim objDep As New DataObjectClass
            Dim drRow As DataRow = objDep.getSQLDataRow(strQuery)
            If Not IsNothing(drRow) Then
                If Not IsDBNull(drRow.Item(0)) Then
                    returnVale = drRow.Item(0).ToString.Trim
                Else
                    Return String.Empty
                End If
            Else
                Return String.Empty
            End If
            Return returnVale
        Catch ex As Exception
            errorMsg = ex.Message
            Return String.Empty
        Finally

        End Try
    End Function

    Shared Function getDataTable(ByVal strQuery As String) As DataTable
        Dim dtTable As DataTable
        Dim objDep As New DataObjectClass
        Try
            returnVale = String.Empty

            dtTable = objDep.getSQLDataTable(strQuery)
            If Not IsNothing(dtTable) Then
                Return dtTable
            Else
                Return Nothing
            End If
        Catch ex As Exception
            Return Nothing
        Finally
            dtTable = Nothing
            objDep.Dispose()
        End Try
    End Function

    Shared Function ExecuteScript(ByVal strQry As String) As Integer
        Dim objCVData As New DataObjectClass
        Dim numRowAffected As Integer
        Try
            numRowAffected = objCVData.ExecuteSQL(strQry)

            If objCVData.ErrorMessage = "" Then
                objCVData.CommitTransaction()
                Return numRowAffected
            Else
                errorMsg = objCVData.ErrorMessage
                objCVData.RollBackTransaction()
                Return -1
            End If
        Catch ex As Exception
            Return -1
        End Try
    End Function

    Shared Sub GenLogException(ByVal strBatchNo As String, ByVal strErrorID As String, ByVal exDesc As String, ByVal exText As String)
        Try
            If exDesc = Nothing Then
                exDesc = String.Empty
            End If
            If exText = Nothing Then
                exText = String.Empty
            End If

            NewLogError(strBatchNo, strErrorID, exDesc, exText, "12345")
        Catch ex As Exception
        Finally
            'bl = Nothing
        End Try
    End Sub

    Shared Sub GenLogInnerEx(ByVal strBatchNo As String, ByVal strErrorID As String, ByVal strMethodName As String, ByVal ex As Exception)
        Try
            Dim errorMessage, errorInnerException As String
            errorMessage = ex.Message.Replace("'", String.Empty)
            If Not (ex.InnerException Is Nothing) Then
                errorInnerException = ex.InnerException.Message.Replace("'", String.Empty)
            End If
            If errorMessage = Nothing Then
                errorMessage = String.Empty
            End If
            If errorInnerException = Nothing Then
                errorInnerException = String.Empty
            End If

            NewLogError(strBatchNo, strErrorID, strMethodName & " - " & errorMessage, errorInnerException, "12345")

            Dim path As String = "D:\IDT\errorLog.txt"
            Dim sw As StreamWriter

            If File.Exists(path) = False Then
                sw = File.CreateText(path)
                sw.Flush()
                sw.Close()
            End If

            sw = File.AppendText(path)

            sw.WriteLine(strBatchNo + Environment.NewLine)
            sw.WriteLine(strErrorID + Environment.NewLine)
            sw.WriteLine(errorMessage + Environment.NewLine)
            sw.WriteLine(errorInnerException + Environment.NewLine)
            sw.Flush()
            sw.Close()
        Catch
        Finally

        End Try
    End Sub

    Shared Function NewLogError(ByVal strBatchNo As String, ByVal strErrorID As String, ByVal strMethodName As String, ByVal errorMessage As String, ByVal errorInnerException As String)
        Dim objDep As New DataObjectClass
        objDep.BeginTransaction()
        objDep.ExecuteSQL("Insert into ID_ERROR_LOGS (NUM_BATCH_NO, NUM_ERROR_ID, TXT_ERROR_DESC, TXT_REMARKS, DAT_ERROR_DATE, NUM_TRANS_ID, DAT_TRANS_DATE)" & _
        "Values('" & strBatchNo & "', '" & strErrorID & "', '" & strMethodName & "-" & errorMessage & "', '" & errorInnerException & "',sysdate,'12345', sysdate)")
        objDep.CommitTransaction()
    End Function

    Shared Function GetTodaysDate() As String
        Return GenericHelper.getSingleValue("select to_char(sysdate,'dd/mm/yyyy') from dual")
    End Function
    
    Shared Function getSingleValueInt(ByVal strQuery As String) As Integer
        Try
            Dim returnValeInt As Integer = 0
            Dim objDep As New DataObjectClass
            Dim drRow As DataRow = objDep.getSQLDataRow(strQuery)
            If Not IsNothing(drRow) Then
                If Not IsDBNull(drRow.Item(0)) Then
                    returnValeInt = CInt(drRow.Item(0))
                Else
                    Return 0
                End If
            Else
                Return 0
            End If
            Return returnValeInt
        Catch ex As Exception
            errorMsg = ex.Message
            Return 0
        Finally

        End Try
    End Function

    Shared Function getSingleValueIntNext(ByVal strQuery As String) As Integer
        Dim returnValeInt As Integer = 0
        Dim objDep As New DataObjectClass
        Dim drRow As DataRow
        Try
            drRow = objDep.getSQLDataRow(strQuery)
            If Not IsNothing(drRow) Then
                If Not IsDBNull(drRow.Item(0)) Then
                    returnValeInt = CInt(drRow.Item(0)) + 1
                Else
                    Return 1
                End If
            Else
                Return 1
            End If
            Return returnValeInt
        Catch ex As Exception
            errorMsg = ex.Message
            Return 1
        Finally
            objDep = Nothing
            drRow = Nothing
        End Try
    End Function

    Shared Function GetErrorMessageAlert(ByVal strErrormessage As String) As String
        Return "<script>alert('" & strErrormessage & "')</script>"
    End Function

    Shared Function IsRowPresent(ByVal strCondition As String) As Boolean
        Dim dtTable As DataTable
        Try
            dtTable = GenericHelper.getDataTable(strCondition)
            If IsNothing(dtTable) = False Then
                If (dtTable.Rows.Count > 0) Then
                    Return True
                Else
                    Return False
                End If
            End If
        Catch ex As Exception
            Return False
        Finally
            dtTable = Nothing
        End Try
    End Function

    Shared Function CheckDBNullAndReturnStringValue(ByVal objInput As Object) As String
        If IsDBNull(objInput) Then
            Return String.Empty
        Else
            Return objInput
        End If
    End Function

    Shared Function CheckDBNullAndReturnIntValue(ByVal objInput As Object) As Integer
        If IsDBNull(objInput) Then
            Return 0
        Else
            Return CInt(objInput)
        End If
    End Function
End Class

