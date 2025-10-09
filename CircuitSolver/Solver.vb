'Payden Hoskins
'Spring 2025
'RCET2265
'CircuitSolver
'

Option Strict On
Option Explicit On

Public Class Solver

    'Event handlers for buttons and other controls
    Private Sub EndButton_Click(sender As Object, e As EventArgs) Handles EndButton.Click
        Me.Close()
    End Sub

    Private Sub ClearButton_Click(sender As Object, e As EventArgs) Handles ClearButton.Click 'clears everything in the form
        ListBox1.Items.Clear() ' clears the listbox
        FrequencyTextBox.Text = ("1000") ' clears the textbox to default value of 1000 for frequency
        ResistorComboBox.SelectedIndex = -1 ' resets the combobox
        Capacitor1ComboBox.SelectedIndex = -1 ' resets the combobox
        Inductor1ComboBox.SelectedIndex = -1 ' resets the combobox
        Capacitor2ComboBox.SelectedIndex = -1 ' resets the combobox
        WindingResistanceTextBox.Text = ("20") ' clears the textbox to default value of 20
        VoltageTrackBar.Value = 5 ' resets the trackbar to default value
    End Sub

    Private Sub CalculateButton_Click(sender As Object, e As EventArgs) Handles CalculateButton.Click
        Dim Frequency As Integer

        ListBox1.Items.Clear() ' clears the listbox
        ListBox1.Items.Add(VoltageTrackBar.Value) ' adds the voltage value to the listbox
        'allows frequencies if they are between 1 and 1,000,000
        If Integer.TryParse(FrequencyTextBox.Text, Frequency) Then
            If Frequency >= 1 And Frequency <= 1000000 Then
                ListBox1.Items.Add(Frequency) ' adds the frequency value to the listbox
            ElseIf Frequency < 1 Or Frequency > 1000000 Then
                MessageBox.Show("Frequency must be at least 1 Hz.")
                Return
            End If
        Else
            MessageBox.Show("Please enter a valid integer for frequency.")
            Return
        End If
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

    Private Sub Solver_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim standardValues As Double() = {
        1.0, 1.2, 1.5, 1.8, 2.2, 2.7, 3.3, 3.9, 4.7, 5.6, 6.8, 8.2,
        10, 12, 15, 18, 22, 27, 33, 39, 47, 56, 68, 82,
        100, 120, 150, 180, 220, 270, 330, 390, 470, 560, 680, 820, 910
        }


        'Adding common values to the Resistor1 ComboBox
        For Each rValue In standardValues
            ResistorComboBox.Items.Add(rValue.ToString())
        Next

        'load prefix for resistor1prefix combobox
        ResistorPrefixComboBox.Items.Add("k")
        ResistorPrefixComboBox.Items.Add("M")

        'Adding common values to the Capacitor1 ComboBoxes
        For Each cValue In standardValues
            Capacitor1ComboBox.Items.Add(cValue.ToString())
        Next

        'load prefix for capacitor1prefix combobox
        Capacitor1PrefixComboBox.Items.Add("p")
        Capacitor1PrefixComboBox.Items.Add("μ")

        'Adding common values to the Capacitor2 ComboBoxes
        For Each c2Value In standardValues
            Capacitor2ComboBox.Items.Add(c2Value.ToString())
        Next

        'load prefix for capacitor2prefix combobox
        Capacitor2PrefixComboBox.Items.Add("p")
        Capacitor2PrefixComboBox.Items.Add("μ")

        'Adding common values to the Inductor1 ComboBox
        For Each lValue In standardValues
            Inductor1ComboBox.Items.Add(lValue.ToString())
        Next

        'load prefix for inductor1prefix combobox
        Inductor1PrefixComboBox.Items.Add("μ")
        Inductor1PrefixComboBox.Items.Add("m")

    End Sub
End Class
