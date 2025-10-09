<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Solver
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.VoltageTrackBar = New System.Windows.Forms.TrackBar()
        Me.VoltageLabel = New System.Windows.Forms.Label()
        Me.FrequencyTextBox = New System.Windows.Forms.TextBox()
        Me.FrequencyLabel = New System.Windows.Forms.Label()
        Me.ResistorComboBox = New System.Windows.Forms.ComboBox()
        Me.ResistorPrefixComboBox = New System.Windows.Forms.ComboBox()
        Me.Capacitor1PrefixComboBox = New System.Windows.Forms.ComboBox()
        Me.Capacitor1ComboBox = New System.Windows.Forms.ComboBox()
        Me.Capacitor2PrefixComboBox = New System.Windows.Forms.ComboBox()
        Me.Capacitor2ComboBox = New System.Windows.Forms.ComboBox()
        Me.Inductor1PrefixComboBox = New System.Windows.Forms.ComboBox()
        Me.Inductor1ComboBox = New System.Windows.Forms.ComboBox()
        Me.WindingResistanceTextBox = New System.Windows.Forms.TextBox()
        Me.WindingResistanceLabel = New System.Windows.Forms.Label()
        Me.R1Label = New System.Windows.Forms.Label()
        Me.C1Label = New System.Windows.Forms.Label()
        Me.C2Label = New System.Windows.Forms.Label()
        Me.L1Label = New System.Windows.Forms.Label()
        Me.ListBox1 = New System.Windows.Forms.ListBox()
        Me.ClearButton = New System.Windows.Forms.Button()
        Me.CalculateButton = New System.Windows.Forms.Button()
        Me.EndButton = New System.Windows.Forms.Button()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.PolarRadioButton = New System.Windows.Forms.RadioButton()
        Me.RectangularRadioButton = New System.Windows.Forms.RadioButton()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.RgenComboBox = New System.Windows.Forms.ComboBox()
        Me.RGENLabel = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        CType(Me.VoltageTrackBar, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'VoltageTrackBar
        '
        Me.VoltageTrackBar.Location = New System.Drawing.Point(12, 32)
        Me.VoltageTrackBar.Name = "VoltageTrackBar"
        Me.VoltageTrackBar.Size = New System.Drawing.Size(104, 45)
        Me.VoltageTrackBar.TabIndex = 0
        '
        'VoltageLabel
        '
        Me.VoltageLabel.AutoSize = True
        Me.VoltageLabel.Location = New System.Drawing.Point(12, 16)
        Me.VoltageLabel.Name = "VoltageLabel"
        Me.VoltageLabel.Size = New System.Drawing.Size(43, 13)
        Me.VoltageLabel.TabIndex = 1
        Me.VoltageLabel.Text = "Voltage"
        '
        'FrequencyTextBox
        '
        Me.FrequencyTextBox.Location = New System.Drawing.Point(16, 105)
        Me.FrequencyTextBox.Name = "FrequencyTextBox"
        Me.FrequencyTextBox.Size = New System.Drawing.Size(100, 20)
        Me.FrequencyTextBox.TabIndex = 2
        '
        'FrequencyLabel
        '
        Me.FrequencyLabel.AutoSize = True
        Me.FrequencyLabel.Location = New System.Drawing.Point(16, 89)
        Me.FrequencyLabel.Name = "FrequencyLabel"
        Me.FrequencyLabel.Size = New System.Drawing.Size(57, 13)
        Me.FrequencyLabel.TabIndex = 3
        Me.FrequencyLabel.Text = "Frequency"
        '
        'ResistorComboBox
        '
        Me.ResistorComboBox.FormattingEnabled = True
        Me.ResistorComboBox.Location = New System.Drawing.Point(12, 156)
        Me.ResistorComboBox.Name = "ResistorComboBox"
        Me.ResistorComboBox.Size = New System.Drawing.Size(121, 21)
        Me.ResistorComboBox.TabIndex = 4
        '
        'ResistorPrefixComboBox
        '
        Me.ResistorPrefixComboBox.FormattingEnabled = True
        Me.ResistorPrefixComboBox.Location = New System.Drawing.Point(139, 156)
        Me.ResistorPrefixComboBox.Name = "ResistorPrefixComboBox"
        Me.ResistorPrefixComboBox.Size = New System.Drawing.Size(121, 21)
        Me.ResistorPrefixComboBox.TabIndex = 5
        '
        'Capacitor1PrefixComboBox
        '
        Me.Capacitor1PrefixComboBox.FormattingEnabled = True
        Me.Capacitor1PrefixComboBox.Location = New System.Drawing.Point(139, 200)
        Me.Capacitor1PrefixComboBox.Name = "Capacitor1PrefixComboBox"
        Me.Capacitor1PrefixComboBox.Size = New System.Drawing.Size(121, 21)
        Me.Capacitor1PrefixComboBox.TabIndex = 7
        '
        'Capacitor1ComboBox
        '
        Me.Capacitor1ComboBox.FormattingEnabled = True
        Me.Capacitor1ComboBox.Location = New System.Drawing.Point(12, 200)
        Me.Capacitor1ComboBox.Name = "Capacitor1ComboBox"
        Me.Capacitor1ComboBox.Size = New System.Drawing.Size(121, 21)
        Me.Capacitor1ComboBox.TabIndex = 6
        '
        'Capacitor2PrefixComboBox
        '
        Me.Capacitor2PrefixComboBox.FormattingEnabled = True
        Me.Capacitor2PrefixComboBox.Location = New System.Drawing.Point(139, 240)
        Me.Capacitor2PrefixComboBox.Name = "Capacitor2PrefixComboBox"
        Me.Capacitor2PrefixComboBox.Size = New System.Drawing.Size(121, 21)
        Me.Capacitor2PrefixComboBox.TabIndex = 9
        '
        'Capacitor2ComboBox
        '
        Me.Capacitor2ComboBox.FormattingEnabled = True
        Me.Capacitor2ComboBox.Location = New System.Drawing.Point(12, 240)
        Me.Capacitor2ComboBox.Name = "Capacitor2ComboBox"
        Me.Capacitor2ComboBox.Size = New System.Drawing.Size(121, 21)
        Me.Capacitor2ComboBox.TabIndex = 8
        '
        'Inductor1PrefixComboBox
        '
        Me.Inductor1PrefixComboBox.FormattingEnabled = True
        Me.Inductor1PrefixComboBox.Location = New System.Drawing.Point(139, 282)
        Me.Inductor1PrefixComboBox.Name = "Inductor1PrefixComboBox"
        Me.Inductor1PrefixComboBox.Size = New System.Drawing.Size(121, 21)
        Me.Inductor1PrefixComboBox.TabIndex = 11
        '
        'Inductor1ComboBox
        '
        Me.Inductor1ComboBox.FormattingEnabled = True
        Me.Inductor1ComboBox.Location = New System.Drawing.Point(12, 282)
        Me.Inductor1ComboBox.Name = "Inductor1ComboBox"
        Me.Inductor1ComboBox.Size = New System.Drawing.Size(121, 21)
        Me.Inductor1ComboBox.TabIndex = 10
        '
        'WindingResistanceTextBox
        '
        Me.WindingResistanceTextBox.Location = New System.Drawing.Point(16, 337)
        Me.WindingResistanceTextBox.Name = "WindingResistanceTextBox"
        Me.WindingResistanceTextBox.Size = New System.Drawing.Size(100, 20)
        Me.WindingResistanceTextBox.TabIndex = 12
        '
        'WindingResistanceLabel
        '
        Me.WindingResistanceLabel.AutoSize = True
        Me.WindingResistanceLabel.Location = New System.Drawing.Point(14, 321)
        Me.WindingResistanceLabel.Name = "WindingResistanceLabel"
        Me.WindingResistanceLabel.Size = New System.Drawing.Size(102, 13)
        Me.WindingResistanceLabel.TabIndex = 13
        Me.WindingResistanceLabel.Text = "Winding Resistance"
        '
        'R1Label
        '
        Me.R1Label.AutoSize = True
        Me.R1Label.Location = New System.Drawing.Point(16, 140)
        Me.R1Label.Name = "R1Label"
        Me.R1Label.Size = New System.Drawing.Size(21, 13)
        Me.R1Label.TabIndex = 14
        Me.R1Label.Text = "R1"
        '
        'C1Label
        '
        Me.C1Label.AutoSize = True
        Me.C1Label.Location = New System.Drawing.Point(16, 184)
        Me.C1Label.Name = "C1Label"
        Me.C1Label.Size = New System.Drawing.Size(20, 13)
        Me.C1Label.TabIndex = 15
        Me.C1Label.Text = "C1"
        '
        'C2Label
        '
        Me.C2Label.AutoSize = True
        Me.C2Label.Location = New System.Drawing.Point(16, 224)
        Me.C2Label.Name = "C2Label"
        Me.C2Label.Size = New System.Drawing.Size(20, 13)
        Me.C2Label.TabIndex = 16
        Me.C2Label.Text = "C2"
        '
        'L1Label
        '
        Me.L1Label.AutoSize = True
        Me.L1Label.Location = New System.Drawing.Point(16, 266)
        Me.L1Label.Name = "L1Label"
        Me.L1Label.Size = New System.Drawing.Size(19, 13)
        Me.L1Label.TabIndex = 17
        Me.L1Label.Text = "L1"
        '
        'ListBox1
        '
        Me.ListBox1.FormattingEnabled = True
        Me.ListBox1.Location = New System.Drawing.Point(294, 12)
        Me.ListBox1.Name = "ListBox1"
        Me.ListBox1.Size = New System.Drawing.Size(175, 420)
        Me.ListBox1.TabIndex = 18
        '
        'ClearButton
        '
        Me.ClearButton.Location = New System.Drawing.Point(103, 377)
        Me.ClearButton.Name = "ClearButton"
        Me.ClearButton.Size = New System.Drawing.Size(82, 46)
        Me.ClearButton.TabIndex = 19
        Me.ClearButton.Text = "CLEAR"
        Me.ClearButton.UseVisualStyleBackColor = True
        '
        'CalculateButton
        '
        Me.CalculateButton.Location = New System.Drawing.Point(12, 377)
        Me.CalculateButton.Name = "CalculateButton"
        Me.CalculateButton.Size = New System.Drawing.Size(85, 46)
        Me.CalculateButton.TabIndex = 20
        Me.CalculateButton.Text = "CALCULATE"
        Me.CalculateButton.UseVisualStyleBackColor = True
        '
        'EndButton
        '
        Me.EndButton.Location = New System.Drawing.Point(191, 377)
        Me.EndButton.Name = "EndButton"
        Me.EndButton.Size = New System.Drawing.Size(85, 46)
        Me.EndButton.TabIndex = 21
        Me.EndButton.Text = "END"
        Me.EndButton.UseVisualStyleBackColor = True
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.CircuitSolver.My.Resources.Resources.AC_SeriesParallel
        Me.PictureBox1.Location = New System.Drawing.Point(475, 12)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(374, 224)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 22
        Me.PictureBox1.TabStop = False
        '
        'PolarRadioButton
        '
        Me.PolarRadioButton.AutoSize = True
        Me.PolarRadioButton.Location = New System.Drawing.Point(28, 32)
        Me.PolarRadioButton.Name = "PolarRadioButton"
        Me.PolarRadioButton.Size = New System.Drawing.Size(49, 17)
        Me.PolarRadioButton.TabIndex = 23
        Me.PolarRadioButton.TabStop = True
        Me.PolarRadioButton.Text = "Polar"
        Me.PolarRadioButton.UseVisualStyleBackColor = True
        '
        'RectangularRadioButton
        '
        Me.RectangularRadioButton.AutoSize = True
        Me.RectangularRadioButton.Location = New System.Drawing.Point(28, 59)
        Me.RectangularRadioButton.Name = "RectangularRadioButton"
        Me.RectangularRadioButton.Size = New System.Drawing.Size(83, 17)
        Me.RectangularRadioButton.TabIndex = 24
        Me.RectangularRadioButton.TabStop = True
        Me.RectangularRadioButton.Text = "Rectangular"
        Me.RectangularRadioButton.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.RectangularRadioButton)
        Me.GroupBox1.Controls.Add(Me.PolarRadioButton)
        Me.GroupBox1.Location = New System.Drawing.Point(132, 28)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(153, 114)
        Me.GroupBox1.TabIndex = 25
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "GroupBox1"
        '
        'RgenComboBox
        '
        Me.RgenComboBox.FormattingEnabled = True
        Me.RgenComboBox.Location = New System.Drawing.Point(139, 337)
        Me.RgenComboBox.Name = "RgenComboBox"
        Me.RgenComboBox.Size = New System.Drawing.Size(121, 21)
        Me.RgenComboBox.TabIndex = 26
        '
        'RGENLabel
        '
        Me.RGENLabel.AutoSize = True
        Me.RGENLabel.Location = New System.Drawing.Point(136, 321)
        Me.RGENLabel.Name = "RGENLabel"
        Me.RGENLabel.Size = New System.Drawing.Size(38, 13)
        Me.RGENLabel.TabIndex = 27
        Me.RGENLabel.Text = "RGEN"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(16, 62)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(0, 13)
        Me.Label1.TabIndex = 28
        '
        'Solver
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(853, 450)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.RGENLabel)
        Me.Controls.Add(Me.RgenComboBox)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.EndButton)
        Me.Controls.Add(Me.CalculateButton)
        Me.Controls.Add(Me.ClearButton)
        Me.Controls.Add(Me.ListBox1)
        Me.Controls.Add(Me.L1Label)
        Me.Controls.Add(Me.C2Label)
        Me.Controls.Add(Me.C1Label)
        Me.Controls.Add(Me.R1Label)
        Me.Controls.Add(Me.WindingResistanceLabel)
        Me.Controls.Add(Me.WindingResistanceTextBox)
        Me.Controls.Add(Me.Inductor1PrefixComboBox)
        Me.Controls.Add(Me.Inductor1ComboBox)
        Me.Controls.Add(Me.Capacitor2PrefixComboBox)
        Me.Controls.Add(Me.Capacitor2ComboBox)
        Me.Controls.Add(Me.Capacitor1PrefixComboBox)
        Me.Controls.Add(Me.Capacitor1ComboBox)
        Me.Controls.Add(Me.ResistorPrefixComboBox)
        Me.Controls.Add(Me.ResistorComboBox)
        Me.Controls.Add(Me.FrequencyLabel)
        Me.Controls.Add(Me.FrequencyTextBox)
        Me.Controls.Add(Me.VoltageLabel)
        Me.Controls.Add(Me.VoltageTrackBar)
        Me.Name = "Solver"
        Me.Text = "Form1"
        CType(Me.VoltageTrackBar, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents VoltageTrackBar As TrackBar
    Friend WithEvents VoltageLabel As Label
    Friend WithEvents FrequencyTextBox As TextBox
    Friend WithEvents FrequencyLabel As Label
    Friend WithEvents ResistorComboBox As ComboBox
    Friend WithEvents ResistorPrefixComboBox As ComboBox
    Friend WithEvents Capacitor1PrefixComboBox As ComboBox
    Friend WithEvents Capacitor1ComboBox As ComboBox
    Friend WithEvents Capacitor2PrefixComboBox As ComboBox
    Friend WithEvents Capacitor2ComboBox As ComboBox
    Friend WithEvents Inductor1PrefixComboBox As ComboBox
    Friend WithEvents Inductor1ComboBox As ComboBox
    Friend WithEvents WindingResistanceTextBox As TextBox
    Friend WithEvents WindingResistanceLabel As Label
    Friend WithEvents R1Label As Label
    Friend WithEvents C1Label As Label
    Friend WithEvents C2Label As Label
    Friend WithEvents L1Label As Label
    Friend WithEvents ListBox1 As ListBox
    Friend WithEvents ClearButton As Button
    Friend WithEvents CalculateButton As Button
    Friend WithEvents EndButton As Button
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents PolarRadioButton As RadioButton
    Friend WithEvents RectangularRadioButton As RadioButton
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents RgenComboBox As ComboBox
    Friend WithEvents RGENLabel As Label
    Friend WithEvents Label1 As Label
End Class
