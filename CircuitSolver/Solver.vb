'Payden Hoskins
'Spring 2025
'RCET2265
'CircuitSolver
'

Option Strict On
Option Explicit On

Public Class Solver

    'Event handlers for buttons and other controls
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles EndButton.Click
        Me.Close()
    End Sub

    Private Sub ClearButton_Click(sender As Object, e As EventArgs) Handles ClearButton.Click 'clears everything in the form
        ListBox1.Items.Clear() ' clears the listbox
        FrequencyTextBox.Clear() ' clears the textbox
        ResistorComboBox.SelectedIndex = -1 ' resets the combobox
        Capacitor1ComboBox.SelectedIndex = -1 ' resets the combobox
        Inductor1ComboBox.SelectedIndex = -1 ' resets the combobox
        Capacitor2ComboBox.SelectedIndex = -1 ' resets the combobox
        WindingResistanceTextBox.Clear() ' clears the textbox
        VoltageTrackBar.Value = 0 ' resets the trackbar
    End Sub

    Private Sub CalculateButton_Click(sender As Object, e As EventArgs) Handles CalculateButton.Click

    End Sub

    'Function and subroutine handlers

    'Function to convert a number to engineering notation
    Function ConvertToEngineeringNotation(ByVal Number As Double) As String
        Dim Exponent As Integer
        Dim Coefficient As Double
        Dim EngineeringNotation As String
        If Number = 0 Then
            Return "0.00E+00"
        End If
        Exponent = CInt(Math.Floor(Math.Log10(Math.Abs(Number)) / 3) * 3)
        Coefficient = Number / Math.Pow(10, Exponent)
        EngineeringNotation = String.Format("{0:0.00}E{1:+00;-00}", Coefficient, Exponent)
        Return EngineeringNotation
    End Function

End Class
