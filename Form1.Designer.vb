<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Me.components = New System.ComponentModel.Container()
        Me.pnlShaft = New System.Windows.Forms.Panel()
        Me.pnlCabin = New System.Windows.Forms.Panel()
        Me.btnF1 = New System.Windows.Forms.Button()
        Me.btnF2 = New System.Windows.Forms.Button()
        Me.btnF3 = New System.Windows.Forms.Button()
        Me.btnF4 = New System.Windows.Forms.Button()
        Me.lblFloor = New System.Windows.Forms.Label()
        Me.tmrMove = New System.Windows.Forms.Timer(Me.components)
        Me.tmrDoor = New System.Windows.Forms.Timer(Me.components)
        Me.pnlDoorLeft = New System.Windows.Forms.Panel()
        Me.pnlDoorRight = New System.Windows.Forms.Panel()
        Me.pnlShaft.SuspendLayout()
        Me.pnlCabin.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlShaft
        '
        Me.pnlShaft.BackColor = System.Drawing.Color.Black
        Me.pnlShaft.Controls.Add(Me.pnlCabin)
        Me.pnlShaft.Location = New System.Drawing.Point(437, 55)
        Me.pnlShaft.Name = "pnlShaft"
        Me.pnlShaft.Size = New System.Drawing.Size(248, 566)
        Me.pnlShaft.TabIndex = 0
        '
        'pnlCabin
        '
        Me.pnlCabin.BackColor = System.Drawing.Color.Gray
        Me.pnlCabin.Controls.Add(Me.pnlDoorLeft)
        Me.pnlCabin.Controls.Add(Me.pnlDoorRight)
        Me.pnlCabin.Location = New System.Drawing.Point(24, 436)
        Me.pnlCabin.Name = "pnlCabin"
        Me.pnlCabin.Size = New System.Drawing.Size(200, 100)
        Me.pnlCabin.TabIndex = 0
        '
        'btnF1
        '
        Me.btnF1.BackColor = System.Drawing.Color.Yellow
        Me.btnF1.Location = New System.Drawing.Point(838, 101)
        Me.btnF1.Name = "btnF1"
        Me.btnF1.Size = New System.Drawing.Size(75, 23)
        Me.btnF1.TabIndex = 1
        Me.btnF1.Text = "1"
        Me.btnF1.UseVisualStyleBackColor = False
        '
        'btnF2
        '
        Me.btnF2.BackColor = System.Drawing.Color.LightGreen
        Me.btnF2.Location = New System.Drawing.Point(838, 174)
        Me.btnF2.Name = "btnF2"
        Me.btnF2.Size = New System.Drawing.Size(75, 23)
        Me.btnF2.TabIndex = 2
        Me.btnF2.Text = "2"
        Me.btnF2.UseVisualStyleBackColor = False
        '
        'btnF3
        '
        Me.btnF3.BackColor = System.Drawing.Color.Aqua
        Me.btnF3.Location = New System.Drawing.Point(838, 258)
        Me.btnF3.Name = "btnF3"
        Me.btnF3.Size = New System.Drawing.Size(75, 23)
        Me.btnF3.TabIndex = 3
        Me.btnF3.Text = "3"
        Me.btnF3.UseVisualStyleBackColor = False
        '
        'btnF4
        '
        Me.btnF4.BackColor = System.Drawing.Color.Orchid
        Me.btnF4.Location = New System.Drawing.Point(838, 342)
        Me.btnF4.Name = "btnF4"
        Me.btnF4.Size = New System.Drawing.Size(75, 23)
        Me.btnF4.TabIndex = 4
        Me.btnF4.Text = "4"
        Me.btnF4.UseVisualStyleBackColor = False
        '
        'lblFloor
        '
        Me.lblFloor.AutoSize = True
        Me.lblFloor.Location = New System.Drawing.Point(990, 242)
        Me.lblFloor.Name = "lblFloor"
        Me.lblFloor.Size = New System.Drawing.Size(48, 16)
        Me.lblFloor.TabIndex = 5
        Me.lblFloor.Text = "Floor 1"
        '
        'tmrMove
        '
        Me.tmrMove.Interval = 20
        '
        'tmrDoor
        '
        Me.tmrDoor.Interval = 10
        '
        'pnlDoorLeft
        '
        Me.pnlDoorLeft.BackColor = System.Drawing.Color.Red
        Me.pnlDoorLeft.Location = New System.Drawing.Point(0, 0)
        Me.pnlDoorLeft.Name = "pnlDoorLeft"
        Me.pnlDoorLeft.Size = New System.Drawing.Size(100, 100)
        Me.pnlDoorLeft.TabIndex = 0
        '
        'pnlDoorRight
        '
        Me.pnlDoorRight.BackColor = System.Drawing.Color.Red
        Me.pnlDoorRight.Location = New System.Drawing.Point(100, 0)
        Me.pnlDoorRight.Name = "pnlDoorRight"
        Me.pnlDoorRight.Size = New System.Drawing.Size(100, 100)
        Me.pnlDoorRight.TabIndex = 1
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1117, 686)
        Me.Controls.Add(Me.lblFloor)
        Me.Controls.Add(Me.btnF4)
        Me.Controls.Add(Me.btnF3)
        Me.Controls.Add(Me.btnF2)
        Me.Controls.Add(Me.btnF1)
        Me.Controls.Add(Me.pnlShaft)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.pnlShaft.ResumeLayout(False)
        Me.pnlCabin.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents pnlShaft As Panel
    Friend WithEvents pnlCabin As Panel
    Friend WithEvents btnF1 As Button
    Friend WithEvents btnF2 As Button
    Friend WithEvents btnF3 As Button
    Friend WithEvents btnF4 As Button
    Friend WithEvents lblFloor As Label
    Friend WithEvents tmrMove As Timer
    Friend WithEvents tmrDoor As Timer
    Friend WithEvents pnlDoorRight As Panel
    Friend WithEvents pnlDoorLeft As Panel
End Class
