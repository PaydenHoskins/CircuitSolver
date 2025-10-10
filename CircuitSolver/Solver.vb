'Payden Hoskins
'Spring 2025
'RCET2265
'CircuitSolver
'https://github.com/PaydenHoskins/CircuitSolver.git

Option Strict On
Option Explicit On

Public Class Solver

    'Event handlers for buttons and other controls
    Private Sub EndButton_Click(sender As Object, e As EventArgs) Handles EndButton.Click
        Me.Close()
    End Sub

    Private Sub ClearButton_Click(sender As Object, e As EventArgs) Handles ClearButton.Click 'clears everything in the form
        PolarRadioButton.Checked = True 'sets the default radio button to polar
        RectangularRadioButton.Checked = False 'sets the rectangular radio button to false
        ListBox1.Items.Clear() ' clears the listbox
        FrequencyTextBox.Text = ("1000") ' clears the textbox to default value of 1000 for frequency
        ResistorComboBox.SelectedIndex = 24 ' resets the combobox
        ResistorPrefixComboBox.SelectedIndex = -1 ' resets the combobox to default value of no prefix
        Capacitor1ComboBox.SelectedIndex = 0 ' resets the combobox
        Capacitor1PrefixComboBox.SelectedIndex = 1 ' resets the combobox to default value of u prefix
        Inductor1ComboBox.SelectedIndex = 12 ' resets the combobox
        Inductor1PrefixComboBox.SelectedIndex = 1 ' resets the combobox to default value of m prefix
        Capacitor2ComboBox.SelectedIndex = 0 ' resets the combobox
        Capacitor2PrefixComboBox.SelectedIndex = 1 ' resets the combobox to default value of u prefix
        WindingResistanceTextBox.Text = ("20") ' clears the textbox to default value of 20
        VoltageTrackBar.Value = 5 ' resets the trackbar to default value
        RgenComboBox.SelectedIndex = 0 'sets the default value of rgen to 50 ohms
        Label1.Text = $"5 Vp"
    End Sub

    Private Sub CalculateButton_Click(sender As Object, e As EventArgs) Handles CalculateButton.Click
        Dim Frequency As Integer
        Dim Resistor1Value As Double
        Dim Inductor1Value As Double
        Dim Capacitor2Value As Double
        Dim Capacitor1Value As Double

        ListBox1.Items.Clear() ' clears the listbox
        ListBox1.Items.Add($"{VoltageTrackBar.Value}Vp") ' adds the voltage value to the listbox
        'allows frequencies if they are between 1 and 1,000,000
        If Integer.TryParse(FrequencyTextBox.Text, Frequency) Then
            If Frequency >= 1 And Frequency <= 1000000 Then
                ListBox1.Items.Add($"{ConvertToEngineeringNotation(Frequency)}Hz") ' adds the frequency value to the listbox
            ElseIf Frequency < 1 Or Frequency > 1000000 Then
                MessageBox.Show("Frequency must be at least 1 Hz.")
                Return
            End If
        Else
            MessageBox.Show("Please enter a valid integer for frequency.")
            Return
        End If

        'Resistor1 calculations
        If ResistorComboBox.SelectedItem IsNot Nothing Then
            If Double.TryParse(ResistorComboBox.SelectedItem.ToString(), Resistor1Value) Then
                If ResistorPrefixComboBox.SelectedItem IsNot Nothing Then
                    Dim ResistorPrefix As String = ResistorPrefixComboBox.SelectedItem.ToString()
                    Select Case ResistorPrefix
                        Case "k"
                            Resistor1Value *= 1000
                        Case "M"
                            Resistor1Value *= 1000000
                    End Select
                End If
                ListBox1.Items.Add($"{ConvertToEngineeringNotation(Resistor1Value)}Ω")
            Else
                MessageBox.Show("Please select a valid resistor value.")
                Return
            End If
        End If

        'Capacitor1 calculations
        If Capacitor1ComboBox.SelectedItem IsNot Nothing Then
            If Double.TryParse(Capacitor1ComboBox.SelectedItem.ToString(), Capacitor1Value) Then
                If Capacitor1PrefixComboBox.SelectedItem IsNot Nothing Then
                    Dim CapacitorPrefix As String = Capacitor1PrefixComboBox.SelectedItem.ToString()
                    Select Case CapacitorPrefix
                        Case "p"
                            Capacitor1Value *= 0.000000000001
                        Case "μ"
                            Capacitor1Value *= 0.000001
                    End Select
                End If
                ListBox1.Items.Add($"{ConvertToEngineeringNotation(Capacitor1Value)}F")
            Else
                MessageBox.Show("Please select a valid capacitor value.")
                Return
            End If
        End If

        'Inductor1 calculations
        If Inductor1ComboBox.SelectedItem IsNot Nothing Then
            If Double.TryParse(Inductor1ComboBox.SelectedItem.ToString(), Inductor1Value) Then
                If Inductor1PrefixComboBox.SelectedItem IsNot Nothing Then
                    Dim InductorPrefix As String = Inductor1PrefixComboBox.SelectedItem.ToString()
                    Select Case InductorPrefix
                        Case "μ"
                            Inductor1Value *= 0.000001
                        Case "m"
                            Inductor1Value *= 0.001
                    End Select
                End If
                ListBox1.Items.Add($"{ConvertToEngineeringNotation(Inductor1Value)}H")
            Else
                MessageBox.Show("Please select a valid inductor value.")
                Return
            End If
        End If

        'Capacitor2 calculations
        If Capacitor2ComboBox.SelectedItem IsNot Nothing Then
            If Double.TryParse(Capacitor2ComboBox.SelectedItem.ToString(), Capacitor2Value) Then
                If Capacitor2PrefixComboBox.SelectedItem IsNot Nothing Then
                    Dim Capacitor2Prefix As String = Capacitor2PrefixComboBox.SelectedItem.ToString()
                    Select Case Capacitor2Prefix
                        Case "p"
                            Capacitor2Value *= 0.000000000001
                        Case "μ"
                            Capacitor2Value *= 0.000001
                    End Select
                End If
                ListBox1.Items.Add($"{ConvertToEngineeringNotation(Capacitor2Value)}F")
            Else
                MessageBox.Show("Please select a valid capacitor value.")
                Return
            End If
        End If

        'Winding Resistance calculations
        Dim WindingResistance As Integer
        If Integer.TryParse(WindingResistanceTextBox.Text, WindingResistance) Then
            If WindingResistance >= 0 And WindingResistance <= 1000 Then
                ListBox1.Items.Add($"{ConvertToEngineeringNotation(WindingResistance)}Ω")
            Else
                MessageBox.Show("Winding resistance must be a non-negative, whole number or less than 1000.")
                Return
            End If
        Else
            MessageBox.Show("Please enter a valid number for winding resistance.")
            Return
        End If

        SolveCircuit(Resistor1Value, Capacitor1Value, Capacitor2Value, Inductor1Value, Frequency, WindingResistance, CDbl(VoltageTrackBar.Value))

    End Sub

    'Function that does the polar to rectangular conversion and solves for voltages and currents
    Function SolveCircuit(ByVal resistor1 As Double, ByVal capacitor1 As Double, ByVal capactior2 As Double, ByVal inductor1 As Double, ByVal frequency As Double, ByVal windingResistance As Double, ByVal voltage As Double) As String
        'Math to get polat and rectangular values
        Dim RgenValue As Double
        Dim capacitorAngle1 As Double = -90 'angle for capacitor1
        Dim capacitorAngle2 As Double = -90 'angle for capacitor2
        Dim inductorAngle As Double = 90 'angle for inductor1
        Dim resistorAngle As Double = 0 'angle for resistor1
        Dim WindingResistanceAngle As Double = 0 'angle for winding resistance
        Dim angularFrequency As Double = 2 * Math.PI * frequency
        Dim capacitiveReactance1 As Double = 1 / (angularFrequency * capacitor1)
        Dim capacitiveReactance2 As Double = 1 / (angularFrequency * capactior2)
        Dim inductiveReactance As Double = angularFrequency * inductor1
        Dim inductorAndWindingResistance As Double = Math.Sqrt((inductiveReactance ^ 2) + (windingResistance ^ 2))
        Dim inductorAndWindingResistanceAngle As Double = (Math.Atan((inductiveReactance / windingResistance))) * (180 / Math.PI)
        'parallel branch calculations

        Dim inductorRectangularInverse As Double = Math.Sqrt((inductiveReactance ^ 2) + (windingResistance ^ 2))


        Dim parallelBranchImpedanceRectangularInverse As Double = (1 / inductorAndWindingResistance) * Math.Cos(-inductorAndWindingResistanceAngle / (180 / Math.PI)) + (1 / capacitiveReactance2) * Math.Cos(-capacitorAngle2 / (180 / Math.PI))

        Dim parallelBranchImaginaryRectangularInverse As Double = -((1 / inductorAndWindingResistance) * Math.Sin(-inductorAndWindingResistanceAngle * (180 / Math.PI))) +
                                                             (1 / capacitiveReactance2) * Math.Sin(-capacitorAngle2 / (180 / Math.PI))
        'parallel branch magnitude
        Dim parallelBranchImpedancePolar As Double = 1 / (Math.Sqrt(((parallelBranchImpedanceRectangularInverse ^ 2) + (parallelBranchImaginaryRectangularInverse ^ 2))))
        'parallel branch angle
        Dim parallelBranchAnglePolar As Double = -(Math.Atan((parallelBranchImaginaryRectangularInverse / parallelBranchImpedanceRectangularInverse)) * (180 / Math.PI))
        'equivalent impedance calculations
        Dim ZEQRectangularImaginary As Double = (parallelBranchImpedancePolar) * Math.Sin(parallelBranchAnglePolar / (180 / Math.PI))
        Dim ZEQrectangular As Double = (parallelBranchImpedancePolar) * Math.Cos(parallelBranchAnglePolar / (180 / Math.PI))

        Dim zRectangularTotal As Double = (ZEQrectangular + resistor1 + CDbl(RgenComboBox.SelectedItem.ToString()))
        Dim zRectangularTotalImaginary As Double = (ZEQRectangularImaginary + -capacitiveReactance1)
        Dim zTotalImpedence As Double = Math.Sqrt((zRectangularTotal ^ 2) + (zRectangularTotalImaginary ^ 2))
        Dim zTotalAngle As Double = Math.Atan((zRectangularTotalImaginary / zRectangularTotal)) * (180 / Math.PI)

        Dim inductorAndWindingResistanceRectangular As Double = inductorAndWindingResistance * Math.Cos(inductorAndWindingResistanceAngle / (180 / Math.PI))
        Dim inductorAndWindingResistanceImaginary As Double = inductorAndWindingResistance * Math.Sin(inductorAndWindingResistanceAngle / (180 / Math.PI))



        'Calculations for current total and voltages and currents for each component
        Dim currentTotal As Double = voltage / zTotalImpedence
        Dim totalCurrnetAngle As Double = -zTotalAngle

        Dim currentResistor1 As Double = currentTotal
        Dim currentResistor1Angle As Double = totalCurrnetAngle

        Dim voltageResistor1 As Double = currentResistor1 * resistor1
        Dim voltageResistor1Angle As Double = currentResistor1Angle + resistorAngle

        Dim currentCapacitor1 As Double = currentTotal
        Dim currentCapacitor1Angle As Double = totalCurrnetAngle

        Dim voltageCapacitor1 As Double = currentCapacitor1 * capacitiveReactance1
        Dim voltageCapacitor1Angle As Double = currentCapacitor1Angle + capacitorAngle1

        'Rgen voltage calculations
        Dim voltageRgen As Double = (CDbl(RgenComboBox.SelectedItem.ToString()) * currentTotal)
        Dim voltageRgenAngle As Double = totalCurrnetAngle + resistorAngle

        'voltage of ZEQ
        Dim voltageZEQ As Double = currentTotal * parallelBranchImpedancePolar
        Dim voltageZEQAngle As Double = totalCurrnetAngle + parallelBranchAnglePolar

        'Current and voltage through inductor and winding
        Dim currentInductorAndWinding As Double = voltageZEQ / inductorAndWindingResistance
        Dim currentInductorAndWindingAngle As Double = voltageZEQAngle - inductorAndWindingResistanceAngle

        'current and oltage through capacitor2
        Dim currentCapacitor2 As Double = voltageZEQ / capacitiveReactance2
        Dim currentCapacitor2Angle As Double = voltageZEQAngle - capacitorAngle2




        If PolarRadioButton.Checked = True Then
            'polar form
            ListBox1.Items.Add($"Rgen={RgenComboBox.SelectedItem.ToString()}Ω")
            ListBox1.Items.Add($"------------------------------------------")
            ListBox1.Items.Add($"Results")
            ListBox1.Items.Add($"XC1={ConvertToEngineeringNotation(capacitiveReactance1)}Ω ∠ {capacitorAngle1}°")
            ListBox1.Items.Add($"XC2={ConvertToEngineeringNotation(capacitiveReactance2)}Ω ∠ {capacitorAngle2}°")
            ListBox1.Items.Add($"XL1={ConvertToEngineeringNotation(inductiveReactance)}Ω ∠ {inductorAngle}°")
            ListBox1.Items.Add($"-----------Inductor + Winding-----------")
            ListBox1.Items.Add($"ZL1+RW={ConvertToEngineeringNotation(inductorAndWindingResistance)}Ω ∠ {ConvertToEngineeringNotation(inductorAndWindingResistanceAngle)}°")
            ListBox1.Items.Add($"---------ZTotal and ZEQ---------")
            ListBox1.Items.Add($"ZEQ={ConvertToEngineeringNotation(parallelBranchImpedancePolar)}Ω ∠ {ConvertToEngineeringNotation(parallelBranchAnglePolar)}°")
            ListBox1.Items.Add($"ZTotal={ConvertToEngineeringNotation(zTotalImpedence)}Ω ∠ {ConvertToEngineeringNotation(zTotalAngle)}°")
            ListBox1.Items.Add($"--------Voltages---------")
            ListBox1.Items.Add($"VR1={ConvertToEngineeringNotation(voltageResistor1)}V ∠ {ConvertToEngineeringNotation(voltageResistor1Angle)}°")
            ListBox1.Items.Add($"VC1={ConvertToEngineeringNotation(voltageCapacitor1)}V ∠ {ConvertToEngineeringNotation(voltageCapacitor1Angle)}°")
            ListBox1.Items.Add($"VRgen={ConvertToEngineeringNotation(voltageRgen)}V ∠ {ConvertToEngineeringNotation(voltageRgenAngle)}°")
            ListBox1.Items.Add($"VZEQ={ConvertToEngineeringNotation(voltageZEQ)}V ∠ {ConvertToEngineeringNotation(voltageZEQAngle)}°")
            ListBox1.Items.Add($"VC2={ConvertToEngineeringNotation(voltageZEQ)}V ∠ {ConvertToEngineeringNotation(voltageZEQAngle)}°")
            ListBox1.Items.Add($"VL1+RW={ConvertToEngineeringNotation(voltageZEQ)}V ∠ {ConvertToEngineeringNotation(voltageZEQAngle)}°")
            ListBox1.Items.Add($"--------Currents---------")
            ListBox1.Items.Add($"Igen={ConvertToEngineeringNotation(currentTotal)}A ∠ {ConvertToEngineeringNotation(totalCurrnetAngle)}°")
            ListBox1.Items.Add($"R1={ConvertToEngineeringNotation(currentResistor1)}A ∠ {ConvertToEngineeringNotation(currentResistor1Angle)}°")
            ListBox1.Items.Add($"I2={ConvertToEngineeringNotation(currentCapacitor1)}A ∠ {ConvertToEngineeringNotation(currentCapacitor1Angle)}°")
            ListBox1.Items.Add($"IZEQ={ConvertToEngineeringNotation(currentTotal)}A ∠ {ConvertToEngineeringNotation(totalCurrnetAngle)}")
            ListBox1.Items.Add($"L1+RW={ConvertToEngineeringNotation(currentInductorAndWinding)}A ∠ {ConvertToEngineeringNotation(currentInductorAndWindingAngle)}°")
            ListBox1.Items.Add($"C2={ConvertToEngineeringNotation(currentCapacitor2)}A ∠ {ConvertToEngineeringNotation(currentCapacitor2Angle)}°")
        ElseIf RectangularRadioButton.Checked = True Then
            ListBox1.Items.Add($"Rgen={RgenComboBox.SelectedItem.ToString()}Ω")
            ListBox1.Items.Add($"------------------------------------------")
            ListBox1.Items.Add($"Results")
            ListBox1.Items.Add($"XC1=0 j -{ConvertToEngineeringNotation(capacitiveReactance1)}")
            ListBox1.Items.Add($"XC2=0 j -{ConvertToEngineeringNotation(capacitiveReactance1)}")
            ListBox1.Items.Add($"XL1=0 j {ConvertToEngineeringNotation(inductiveReactance)}")
            ListBox1.Items.Add($"-----------Inductor + Winding-----------")
            ListBox1.Items.Add($"ZL1+RW={ConvertToEngineeringNotation(inductorAndWindingResistanceRectangular)} j {ConvertToEngineeringNotation(inductorAndWindingResistanceImaginary)}°")
            ListBox1.Items.Add($"---------ZTotal and ZEQ---------")
            ListBox1.Items.Add($"ZEQ {ConvertToEngineeringNotation(ZEQrectangular)} j {ConvertToEngineeringNotation(ZEQRectangularImaginary)}")
            ListBox1.Items.Add($"ZTotal {ConvertToEngineeringNotation(zRectangularTotal)} j {ConvertToEngineeringNotation(zRectangularTotalImaginary)}")
            ListBox1.Items.Add($"--------Voltages---------")
            ListBox1.Items.Add($"VR1={ConvertToEngineeringNotation(voltageResistor1)}V ∠ {ConvertToEngineeringNotation(voltageResistor1Angle)}°")
            ListBox1.Items.Add($"VC1={ConvertToEngineeringNotation(voltageCapacitor1)}V ∠ {ConvertToEngineeringNotation(voltageCapacitor1Angle)}°")
            ListBox1.Items.Add($"VRgen={ConvertToEngineeringNotation(voltageRgen)}V ∠ {ConvertToEngineeringNotation(voltageRgenAngle)}°")
            ListBox1.Items.Add($"VZEQ={ConvertToEngineeringNotation(voltageZEQ)}V ∠ {ConvertToEngineeringNotation(voltageZEQAngle)}°")
            ListBox1.Items.Add($"VC2={ConvertToEngineeringNotation(voltageZEQ)}V ∠ {ConvertToEngineeringNotation(voltageZEQAngle)}°")
            ListBox1.Items.Add($"VL1+RW={ConvertToEngineeringNotation(voltageZEQ)}V ∠ {ConvertToEngineeringNotation(voltageZEQAngle)}°")
            ListBox1.Items.Add($"--------Currents---------")
            ListBox1.Items.Add($"Igen={ConvertToEngineeringNotation(currentTotal)}A ∠ {ConvertToEngineeringNotation(totalCurrnetAngle)}°")
            ListBox1.Items.Add($"R1={ConvertToEngineeringNotation(currentResistor1)}A ∠ {ConvertToEngineeringNotation(currentResistor1Angle)}°")
            ListBox1.Items.Add($"I2={ConvertToEngineeringNotation(currentCapacitor1)}A ∠ {ConvertToEngineeringNotation(currentCapacitor1Angle)}°")
            ListBox1.Items.Add($"IZEQ={ConvertToEngineeringNotation(currentTotal)}A ∠ {ConvertToEngineeringNotation(totalCurrnetAngle)}")
            ListBox1.Items.Add($"L1+RW={ConvertToEngineeringNotation(currentInductorAndWinding)}A ∠ {ConvertToEngineeringNotation(currentInductorAndWindingAngle)}°")
            ListBox1.Items.Add($"C2={ConvertToEngineeringNotation(currentCapacitor2)}A ∠ {ConvertToEngineeringNotation(currentCapacitor2Angle)}°")



        End If

        Return ("")
    End Function
    'Function and subroutine handlers

    'Function to convert a number to engineering notation
    Function ConvertToEngineeringNotation(ByVal Number As Double) As String
        Dim Exponent As Integer
        Dim Coefficient As Double
        Dim EngineeringNotation As String
        Dim preFix As String
        If Number = 0 Then
            Return "0.00E+00"
        End If

        Exponent = CInt(Math.Floor(Math.Log10(Math.Abs(Number)) / 3) * 3)
        If Exponent = 0 Then
            preFix = ""
        ElseIf Exponent = 3 Then
            preFix = "k"
        ElseIf Exponent = 6 Then
            preFix = "M"
        ElseIf Exponent = -3 Then
            preFix = "m"
        ElseIf Exponent = -6 Then
            preFix = "μ"
        ElseIf Exponent = -9 Then
            preFix = "n"
        ElseIf Exponent = -12 Then
            preFix = "p"
        End If
        Coefficient = Number / Math.Pow(10, Exponent)
        EngineeringNotation = String.Format("{0:0.00}{1:+00;-00}", Coefficient, preFix)
        Return EngineeringNotation
    End Function

    Private Sub Solver_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim standardValues As Double() = {
        1.0, 1.2, 1.5, 1.8, 2.2, 2.7, 3.3, 3.9, 4.7, 5.6, 6.8, 8.2,
        10, 12, 15, 18, 22, 27, 33, 39, 47, 56, 68, 82,
        100, 120, 150, 180, 220, 270, 330, 390, 470, 560, 680, 820, 910
        }

        PolarRadioButton.Checked = True 'sets the default radio button to polar
        RectangularRadioButton.Checked = False 'sets the rectangular radio button to false
        'Adding common values to the Resistor1 ComboBox
        For Each cValue In standardValues
            ResistorComboBox.Items.Add(cValue.ToString())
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

        'load default values into rgen
        RgenComboBox.Items.Add(50)
        RgenComboBox.Items.Add(400)

        PolarRadioButton.Checked = True 'sets the default radio button to polar
        RectangularRadioButton.Checked = False 'sets the rectangular radio button to false
        ListBox1.Items.Clear() ' clears the listbox
        FrequencyTextBox.Text = ("1000") ' clears the textbox to default value of 1000 for frequency
        ResistorComboBox.SelectedIndex = 24 ' resets the combobox
        ResistorPrefixComboBox.SelectedIndex = -1 ' resets the combobox to default value of no prefix
        Capacitor1ComboBox.SelectedIndex = 0 ' resets the combobox
        Capacitor1PrefixComboBox.SelectedIndex = 1 ' resets the combobox to default value of u prefix
        Inductor1ComboBox.SelectedIndex = 12 ' resets the combobox
        Inductor1PrefixComboBox.SelectedIndex = 1 ' resets the combobox to default value of m prefix
        Capacitor2ComboBox.SelectedIndex = 0 ' resets the combobox
        Capacitor2PrefixComboBox.SelectedIndex = 1 ' resets the combobox to default value of u prefix
        WindingResistanceTextBox.Text = ("20") ' clears the textbox to default value of 20
        VoltageTrackBar.Value = 5 ' resets the trackbar to default value
        RgenComboBox.SelectedIndex = 0 'sets the default value of rgen to 50 ohms
        Label1.Text = $"5 Vp"
    End Sub

    Private Sub VoltageTrackBar_Scroll(sender As Object, e As EventArgs) Handles VoltageTrackBar.Scroll
        Label1.Text = $"{VoltageTrackBar.Value} Vp"
    End Sub
End Class
