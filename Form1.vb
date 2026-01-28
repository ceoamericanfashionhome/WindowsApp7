Imports Microsoft.Web.WebView2.Core

Public Class Form1

    ' Your specific scheduling link
    Private Const TargetURL As String = "https://blueprintcatalogen.as.me/schedule/d4c62968"

    Private Async Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            ' 1. Initialize Engine
            Await WebView.EnsureCoreWebView2Async(Nothing)

            ' 2. SECURITY FIX: Enable features needed for scheduling sites
            WebView.CoreWebView2.Settings.IsPasswordAutosaveEnabled = True

            ' Allow the site to ask for permissions (like calendar or camera if needed)
            AddHandler WebView.CoreWebView2.PermissionRequested,
                Sub(s, args) args.State = CoreWebView2PermissionState.Allow
            End Sub

            ' 3. Navigate
            WebView.CoreWebView2.Navigate(TargetURL)

        Catch ex As Exception
            MessageBox.Show("Modern Browser Engine failed to load: " & ex.Message)
        End Try
    End Sub

    ' Ensures the window is always filled by the browser
    Private Sub Form1_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
        WebView.Size = Me.ClientSize
    End Sub
End Class