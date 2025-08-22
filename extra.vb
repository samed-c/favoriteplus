Imports System.IO
Imports System.Text

Module extra
    Public directory As String = System.Environment.CurrentDirectory + "\"
    Public datafile As String = "favorites.xml"


    Function searchmode()
        editor.Enabled = True
        Call find(search.TextBox1.Text)
        If editor.ListBox1.Items.Count = 0 Then
            editor.Label1.Text = ""
        End If
        search.Close()
        editor.Enabled = True
        editor.Button3.Enabled = False
    End Function

    Function find(ByVal key)
        key = key
        Dim vartitlefirst, varurlfirst

        editor.title.Clear()
        editor.url.Clear()
        editor.ListBox1.Items.Clear()
        editor.ListBox2.Items.Clear()

        vartitlefirst = ""
        varurlfirst = ""
        editor.Label3.Text = 0


        Dim XMLReader As System.Xml.XmlReader
        XMLReader = New System.Xml.XmlTextReader(directory & datafile)
        On Error Resume Next
        While XMLReader.Read
            If Err.Number = 53 Then
                MessageBox.Show("Missing Database file (" & datafile & ")")
                End
            End If
            Select Case XMLReader.NodeType
                Case System.Xml.XmlNodeType.Element
                    If XMLReader.AttributeCount > 0 Then
                        While XMLReader.MoveToNextAttribute





                            If XMLReader.Name = "title" Then

                                vartitlefirst = XMLReader.Value

                            ElseIf XMLReader.Name = "url" Then

                                varurlfirst = XMLReader.Value


                                If InStr(vartitlefirst, key) > 0 Or InStr(varurlfirst, key) > 0 Or InStr(LCase(vartitlefirst), LCase(key)) > 0 Or InStr(LCase(varurlfirst), LCase(key)) > 0 Then

                                    editor.title.Add(vartitlefirst)
                                    editor.ListBox1.Items.Add(vartitlefirst)

                                    editor.url.Add(varurlfirst)
                                    editor.ListBox2.Items.Add(varurlfirst)

                                    vartitlefirst = ""
                                    varurlfirst = ""
                                    editor.Label3.Text = editor.Label3.Text + 1
                                End If

                            End If


                        End While
                    End If


            End Select

            If editor.ListBox1.Items.Count > 0 Then
                editor.ListBox1.SetSelected(0, True)
                editor.Label1.Text = editor.ListBox2.Items.Item(0)
            End If

        End While
        XMLReader.Close()
    End Function

    Sub Write_XML(ByRef title As ArrayList, ByRef url As ArrayList)
        On Error Resume Next
        editor.Label3.Text = 0
        Dim XMLobj As System.Xml.XmlTextWriter
        Dim ue As New System.[Text].UnicodeEncoding
        XMLobj = New System.Xml.XmlTextWriter(directory & datafile, ue)
        XMLobj.Formatting = System.Xml.Formatting.Indented
        XMLobj.Indentation = 3
        XMLobj.WriteStartDocument()
        XMLobj.WriteStartElement("List")
        Dim i As Integer
        For i = 0 To title.Count - 1
            XMLobj.WriteStartElement("Site")
            XMLobj.WriteAttributeString("title", title.Item(i))
            XMLobj.WriteAttributeString("url", url.Item(i))
            editor.Label3.Text = editor.Label3.Text + 1
            XMLobj.WriteEndElement()
        Next
        XMLobj.WriteEndElement()
        XMLobj.Close()


        If Err.Number = 53 Then
            MessageBox.Show("Missing Database file (" & datafile & ")")
            End
        End If
    End Sub

    Sub trans_Write_XML(ByRef title As ArrayList, ByRef url As ArrayList)
        Dim XMLobj As System.Xml.XmlTextWriter
        Dim ue As New System.[Text].UnicodeEncoding
        XMLobj = New System.Xml.XmlTextWriter(directory & datafile, ue)
        XMLobj.Formatting = System.Xml.Formatting.Indented
        XMLobj.Indentation = 3
        XMLobj.WriteStartDocument()
        XMLobj.WriteStartElement("List")
        Dim i As Integer
        For i = 0 To title.Count - 1
            XMLobj.WriteStartElement("Site")
            XMLobj.WriteAttributeString("title", title.Item(i))
            XMLobj.WriteAttributeString("url", url.Item(i))

            XMLobj.WriteEndElement()
        Next
        XMLobj.WriteEndElement()
        XMLobj.Close()
    End Sub

    Function getsites()
        editor.Label3.Text = 0
        editor.title.Clear()
        editor.url.Clear()
        editor.ListBox1.Items.Clear()
        editor.ListBox2.Items.Clear()
        editor.Button3.Enabled = True


        Dim XMLReader As System.Xml.XmlReader
        XMLReader = New System.Xml.XmlTextReader(directory & datafile)

        On Error Resume Next
        While XMLReader.Read
            If Err.Number = 53 Then
                MessageBox.Show("Missing Database file (" & datafile & ")")
                End
            End If

            Select Case XMLReader.NodeType
                Case System.Xml.XmlNodeType.Element
                    If XMLReader.AttributeCount > 0 Then
                        While XMLReader.MoveToNextAttribute



                            If XMLReader.Name = "title" Then

                                editor.title.Add(XMLReader.Value)
                                editor.ListBox1.Items.Add(XMLReader.Value)

                            ElseIf XMLReader.Name = "url" Then

                                editor.url.Add(XMLReader.Value)

                                editor.ListBox2.Items.Add(XMLReader.Value)
                                editor.Label3.Text = editor.Label3.Text + 1

                            Else
                                ' Do Nothing
                            End If


                        End While
                    End If
            End Select
            If editor.ListBox1.Items.Count > 0 Then
                editor.ListBox1.SetSelected(0, True)
                editor.Label1.Text = editor.ListBox2.Items.Item(0)
            End If
        End While
        XMLReader.Close()

    End Function

    Sub Read_XML(ByRef title As ArrayList, ByRef url As ArrayList)
        title.Clear()
        url.Clear()

        Dim Site As New FileInfo(directory & datafile)
        If Site.Exists() = False Then
            Call createfavfile()
        End If

        Dim XMLReader As System.Xml.XmlReader
        XMLReader = New System.Xml.XmlTextReader(directory & datafile)

        While XMLReader.Read
            Select Case XMLReader.NodeType
                Case System.Xml.XmlNodeType.Element
                    If XMLReader.AttributeCount > 0 Then
                        While XMLReader.MoveToNextAttribute



                            If XMLReader.Name = "title" Then
                                title.Add(XMLReader.Value)
                            ElseIf XMLReader.Name = "url" Then
                                url.Add(XMLReader.Value)
                            Else
                                ' Do Nothing
                            End If


                        End While
                    End If
            End Select
        End While
        XMLReader.Close()
    End Sub


    Sub createfavfile()
        Dim TextFile As New StreamWriter(directory & datafile, True, Encoding.Unicode)
        TextFile.WriteLine("<?xml version=""1.0"" encoding=""utf-16""?>")
        TextFile.WriteLine("<List>")
        TextFile.WriteLine("</List>")

        TextFile.Close()

    End Sub

    Function getdata(ByVal file)

        Dim filename As String
        Dim lock1
        Dim readnow As String


        lock1 = ""
        readnow = ""
        filename = file


        Dim reader As System.IO.StreamReader


        If System.IO.File.Exists(filename) Then
            reader = New System.IO.StreamReader(filename)
        Else
            MsgBox("File Not Found")
            Exit Function
        End If

        While reader.Peek <> -1
            readnow = reader.ReadLine


            If lock1 = "ok" Then
                getdata = Mid(readnow, 5)
                Exit While

            End If
            If readnow = "[InternetShortcut]" Then lock1 = "ok"


        End While
        reader.Close()


        lock1 = ""
        readnow = ""


    End Function


    Function deletefile(ByVal dir_of_file, ByVal file)
        Dim file_to_delete

        file_to_delete = New IO.FileInfo(dir_of_file & file)
        file_to_delete.Delete()
    End Function


    Function notify_transforming()
        main.NotifyIcon1.BalloonTipText = "Favorite Plus is transforming the current IE Favorites now..."
        main.NotifyIcon1.BalloonTipTitle = "Transform Process"
        main.NotifyIcon1.ShowBalloonTip(1)
    End Function


    Function notify_transformed()
        main.NotifyIcon1.BalloonTipText = "Current IE Favorites have been transformed..."
        main.NotifyIcon1.BalloonTipTitle = "Transform Process Completed"
        main.NotifyIcon1.ShowBalloonTip(1)
    End Function


    Function notify_loading()
        main.NotifyIcon1.BalloonTipText = "Favorite Plus is getting favorite websites into database..."
        main.NotifyIcon1.BalloonTipTitle = "Loading"
        main.NotifyIcon1.ShowBalloonTip(1)
    End Function

    Function notify_loaded()
        main.NotifyIcon1.BalloonTipText = "Favorite websites loaded..."
        main.NotifyIcon1.BalloonTipTitle = "Loaded"
        main.NotifyIcon1.ShowBalloonTip(1)
    End Function



    Function transform_favorites()

        notify_transforming()
        transform.Visible = False

        Read_XML(transform.title, transform.url)


        Dim urldata, titledata, fav_dir, filedata

        fav_dir = CreateObject("Wscript.Shell").SpecialFolders("Favorites") & "\"
        filedata = Dir(fav_dir & "*.url")


        While Not filedata = ""

            urldata = getdata(fav_dir & filedata)

            titledata = StrReverse(Mid(StrReverse(filedata), 5))

            ''deletefile(fav_dir, filedata)

            transform.title.Add(titledata)
            transform.url.Add(urldata)

            trans_Write_XML(transform.title, transform.url)

            filedata = Dir()

        End While

        editor.Show()
        editor.Hide()

        notify_transformed()
        transform.Close()

    End Function


End Module
