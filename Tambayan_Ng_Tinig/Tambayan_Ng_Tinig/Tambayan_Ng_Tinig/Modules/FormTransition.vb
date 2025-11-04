Imports System.Windows.Forms


Module FormTransition

    ' Fade-in effect for a form
    Public Sub FadeIn(ByVal frm As Form, Optional ByVal interval As Integer = 10, Optional ByVal stepAmount As Double = 0.05)
        frm.Opacity = 0
        frm.Show()

        Dim t As New Timer()
        t.Tag = New FadeParams With {.Form = frm, .Timer = t, .StepValue = stepAmount}
        AddHandler t.Tick, AddressOf FadeInTick
        t.Interval = interval
        t.Start()
    End Sub

    Private Sub FadeInTick(ByVal sender As Object, ByVal e As EventArgs)
        Dim t As Timer = CType(sender, Timer)
        Dim p As FadeParams = CType(t.Tag, FadeParams)
        If p.Form IsNot Nothing Then
            p.Form.Opacity += p.StepValue
            If p.Form.Opacity >= 1 Then
                t.Stop()
                t.Dispose()
            End If
        Else
            t.Stop()
            t.Dispose()
        End If
    End Sub

    ' Fade-out effect with callback
    Public Sub FadeOut(ByVal frm As Form, Optional ByVal interval As Integer = 10, Optional ByVal stepAmount As Double = 0.05, Optional ByVal onComplete As System.Action = Nothing)
        Dim t As New Timer()
        t.Tag = New FadeParams With {.Form = frm, .Timer = t, .StepValue = stepAmount, .Callback = onComplete}
        AddHandler t.Tick, AddressOf FadeOutTick
        t.Interval = interval
        t.Start()
    End Sub

    Private Sub FadeOutTick(ByVal sender As Object, ByVal e As EventArgs)
        Dim t As Timer = CType(sender, Timer)
        Dim p As FadeParams = CType(t.Tag, FadeParams)

        If p.Form IsNot Nothing Then
            ' Reduce opacity gradually
            p.Form.Opacity -= p.StepValue

            ' Ensure opacity doesn't go below 0
            If p.Form.Opacity <= 0 Then
                p.Form.Opacity = 0
                t.Stop()
                t.Dispose()
                p.Form.Close()

                ' Optional callback after fade-out
                If p.Callback IsNot Nothing Then
                    p.Callback.Invoke()
                End If
            End If
        Else
            t.Stop()
            t.Dispose()
        End If
    End Sub


    ' Helper class
    Private Class FadeParams
        Public Form As Form
        Public Timer As Timer
        Public StepValue As Double
        Public Callback As System.Action
    End Class

End Module
