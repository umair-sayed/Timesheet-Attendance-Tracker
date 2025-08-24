Imports System.Data.OracleClient
Imports DbUtility
Public Class _Default
    Inherits Page

    <Obsolete>
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        Dim conNew As String = "User ID=dep;Password=idtdep;Data Source=CONF;max pool size=100"
        Dim constr = ConfigurationManager.AppSettings("con")
        Application("con") = constr
        Dim conn As New OracleConnection(conNew)


        'Dim defaultitem As New ListItem("Select...", "")
        'defaultitem.Attributes("disabled") = "disabled"
        'defaultitem.Attributes("hidden") = "hidden"
        'combobox1.Items.Add(defaultitem)
        'combobox2.Items.Add(defaultitem)
        'combobox3.Items.Add(defaultitem)
        Try

            'combo1
            Dim query As String = "select USER_ID FROM DEP.USER_TIMESHEET_LIST T WHERE T.TXT_STATUS='A'"

            Using connection As New OracleConnection(conNew)
                Dim adapter As New OracleDataAdapter(query, connection)
                Dim datatable As New DataTable()
                adapter.Fill(datatable)

                Dim newrow As DataRow = datatable.NewRow()
                newrow("user_id") = "Select.."
                datatable.Rows.InsertAt(newrow, 0)
                combobox1.DataSource = datatable
                combobox1.DataTextField = "user_id"
                combobox1.DataBind()
            End Using
            combobox1.Items(0).Attributes("disabled") = "disabled"
            'conn.Open()
            'Dim cmnd As New OracleCommand(Query, conn)
            'Dim reader As OracleDataReader = cmnd.ExecuteReader()
            'While reader.Read()
            '    Dim columnname As String = reader("user_id").ToString()
            '    combobox1.Items.Add(columnname)

            'End While
            Dim result = GenericHelper.getSingleValue("Select dep.func_os_user from dual")
            If combobox1.SelectedValue = "Select.." Then
                combobox1.SelectedValue = result
            End If


            'combo2
            For Monthindex As Integer = 1 To 12
                Dim monthname = New DateTime(2023, Monthindex, 1).ToString("MMMM")
                combobox2.Items.Add(monthname)

            Next
            Dim newitem As New ListItem("1", "Select..")
            combobox2.Items.Insert(0, newitem)
            combobox2.Items(combobox2.Items.IndexOf(newitem)).Enabled = False
            If combobox2.SelectedValue = "Select.." Then
                combobox2.SelectedValue = DateTime.Now.ToString("MMMM")
            End If
            'combo3
            Dim styear = 2020
            Dim endyr = 2025
            For yearindex As Integer = styear To endyr
                combobox3.Items.Add(yearindex.ToString())
            Next
            Dim newitem2 As New ListItem("1", "Select..")
            combobox3.Items.Insert(0, newitem2)
            combobox3.Items(combobox3.Items.IndexOf(newitem2)).Enabled = False
            If combobox3.SelectedValue = "Select.." Then
                combobox3.SelectedValue = DateTime.Now.Year
            End If
        Catch ex As Exception
        Finally
            If ConnectionState.Open Then
                conn.Close()
            End If
        End Try
    End Sub
    Protected Sub LoginButton_click(sender As Object, e As EventArgs) Handles LoginButton.Click
        Session("UserName") = Server.HtmlEncode(combobox1.SelectedItem.ToString)
        Session("Month") = Server.HtmlEncode(combobox2.SelectedItem.ToString)
        Session("Year") = Server.HtmlEncode(combobox3.SelectedItem.ToString)
        Response.Redirect("WebForm1.aspx")
    End Sub

End Class