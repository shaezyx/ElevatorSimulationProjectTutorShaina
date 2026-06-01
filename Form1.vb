Public Class Form1

    Private targetFloor As Integer = 1
    Private currentFloor As Integer = 1

    ' Floor positions (IMPORTANT: adjust if needed)
    Private floorY() As Integer = {436, 320, 200, 80}

    Private doorState As Integer = 0
    Private waitCounter As Integer = 0

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        AddHandler btnF1.Click, AddressOf FloorButton_Click
        AddHandler btnF2.Click, AddressOf FloorButton_Click
        AddHandler btnF3.Click, AddressOf FloorButton_Click
        AddHandler btnF4.Click, AddressOf FloorButton_Click

        lblFloor.Text = "Floor 1"

        Dim half As Integer = pnlCabin.Width \ 2

        pnlDoorLeft.Parent = pnlCabin
        pnlDoorRight.Parent = pnlCabin

        pnlDoorLeft.Left = 0
        pnlDoorRight.Left = half

        pnlDoorLeft.Width = half
        pnlDoorRight.Width = half

    End Sub

    Private Sub FloorButton_Click(sender As Object, e As EventArgs)

        Dim btn As Button = CType(sender, Button)

        Select Case btn.Name
            Case "btnF1"
                targetFloor = 1
            Case "btnF2"
                targetFloor = 2
            Case "btnF3"
                targetFloor = 3
            Case "btnF4"
                targetFloor = 4
        End Select

        If targetFloor <> currentFloor Then
            tmrMove.Start()
        End If

    End Sub

    Private Sub TmrMove_Tick(sender As Object, e As EventArgs) Handles tmrMove.Tick

        Dim floorHeight As Integer = pnlShaft.Height \ 4

        Dim targetY As Integer =
        pnlShaft.Bottom -
        pnlCabin.Height -
        ((targetFloor - 1) * floorHeight)

        ' CLAMP (HINDI LALAGPAS SA SHAFT)
        Dim minY As Integer = pnlShaft.Top
        Dim maxY As Integer = pnlShaft.Bottom - pnlCabin.Height

        If targetY < minY Then targetY = minY
        If targetY > maxY Then targetY = maxY

        If pnlCabin.Top > targetY Then

            pnlCabin.Top -= 4
            If pnlCabin.Top < targetY Then pnlCabin.Top = targetY

        ElseIf pnlCabin.Top < targetY Then

            pnlCabin.Top += 4
            If pnlCabin.Top > targetY Then pnlCabin.Top = targetY

        Else

            tmrMove.Stop()

            currentFloor = targetFloor
            lblFloor.Text = "Floor " & currentFloor

            doorState = 1
            waitCounter = 0

            tmrDoor.Start()

        End If

    End Sub

    Private Sub TmrDoor_Tick(sender As Object, e As EventArgs) Handles tmrDoor.Tick

        Dim half As Integer = pnlCabin.Width \ 2

        Select Case doorState

            Case 1 ' OPEN

                pnlDoorLeft.Left -= 3
                pnlDoorRight.Left += 3

                If pnlDoorLeft.Left <= -half Then
                    pnlDoorLeft.Left = -half
                    pnlDoorRight.Left = pnlCabin.Width
                    doorState = 2
                End If

            Case 2 ' WAIT

                waitCounter += 1
                If waitCounter >= 50 Then doorState = 3

            Case 3 ' CLOSE

                pnlDoorLeft.Left += 3
                pnlDoorRight.Left -= 3

                If pnlDoorLeft.Left >= 0 Then

                    ' 🔥 FORCE PERFECT ALIGN (NO GAP EVER)
                    pnlDoorLeft.Left = 0
                    pnlDoorRight.Left = half

                    doorState = 0
                    tmrDoor.Stop()

                End If

        End Select

    End Sub
End Class
