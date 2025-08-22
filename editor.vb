Public Class editor

    Public title As New ArrayList
    Public url As New ArrayList

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Call getsites()
    End Sub

    Private Sub ListBox1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles ListBox1.Click
        If ListBox1.Items.Count > 0 Then
            Label1.Text = ListBox2.Items.Item(ListBox1.SelectedIndex)
        End If
    End Sub

    Private Sub editor_FormClosed(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed
        search.Close()
        transform.Close()

    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        If ListBox1.Items.Count > 0 Then
            Dim askfor
            askfor = MessageBox.Show("Do you really want to delete this site from your favorite list?", "Delete Site", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)

            If askfor = 6 Then

                title.RemoveAt(ListBox1.SelectedIndex)
                url.RemoveAt(ListBox1.SelectedIndex)
                ListBox2.Items.RemoveAt(ListBox1.SelectedIndex)
                ListBox1.Items.RemoveAt(ListBox1.SelectedIndex)

                If ListBox1.Items.Count > 0 Then ListBox1.SetSelected(0, True)

                Write_XML(title, url)
            End If
        End If
    End Sub

    Private Sub Label1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Label1.Click
        MessageBox.Show(Label1.Text)
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Me.Enabled = False
        search.Show()
        search.TextBox1.Focus()
    End Sub

    Private Sub ListBox1_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles ListBox1.DoubleClick
        On Error Resume Next
        If ListBox1.Items.Count > 0 Then
            Process.Start(ListBox2.Items.Item(ListBox1.SelectedIndex))
        End If
    End Sub

    Private Sub editor_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        notify_loading()
        Call getsites()
        notify_loaded()
    End Sub


    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        Me.Hide()
    End Sub

End Class