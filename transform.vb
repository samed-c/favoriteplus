Imports System.Xml
Imports System.IO
Imports System.Text

Public Class transform

    Public title As New ArrayList
    Public url As New ArrayList

    Private Sub transform_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        transform_favorites()
    End Sub

End Class
