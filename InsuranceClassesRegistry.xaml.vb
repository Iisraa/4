Imports System.Collections.ObjectModel
Imports System.ComponentModel
Imports System.Windows

Public Class InsuranceClassesRegistry
    Inherits Window

    ' Observable collections for data binding
    Private _insuranceClasses As New ObservableCollection(Of InsuranceClassItem)
    Private _lineOfBusinesses As New ObservableCollection(Of LineOfBusinessItem)
    Private _currentEditSNo As Integer = -1
    Private _currentEditLineSNo As Integer = -1

    Public Sub New()
        InitializeComponent()
        
        ' Set data context for grids
        GridInsuranceClasses.ItemsSource = _insuranceClasses
        GridLines.ItemsSource = _lineOfBusinesses
        
        ' Wire up event handlers
        AddHandler btnSave.Click, AddressOf btnSave_Click
        AddHandler btnClear.Click, AddressOf btnClear_Click
        AddHandler ToolStripButton1.Click, AddressOf ToolStripButton1_Click
        
        AddHandler Button1.Click, AddressOf Button1_Click
        AddHandler btnClearLines.Click, AddressOf btnClearLines_Click
        AddHandler ToolStripButton2.Click, AddressOf ToolStripButton2_Click
        
        AddHandler Me.Loaded, AddressOf Window_Loaded
    End Sub

    Private Sub Window_Loaded(sender As Object, e As RoutedEventArgs)
        ' Initialize form
        LoadInsuranceClasses()
        LoadLineOfBusinesses()
        LoadInsuranceTypesCombo()
    End Sub

    #region Insurance Classes Tab

    Private Sub LoadInsuranceClasses()
        ' TODO: Load data from database
        _insuranceClasses.Clear()
        ' Example:
        ' Dim data = YourDataAccess.GetInsuranceClasses()
        ' For Each item In data
        '     _insuranceClasses.Add(New InsuranceClassItem With {
        '         .SNo = item.SNo,
        '         .ClassOfInsurance = item.ClassName,
        '         .Abbreviation = item.Abbreviation
        '     })
        ' Next
    End Sub

    Private Sub btnSave_Click(sender As Object, e As RoutedEventArgs)
        If Not ValidateInsuranceClassInput() Then
            Return
        End If

        Try
            If _currentEditSNo = -1 Then
                ' Add new record
                ' TODO: Save to database
                Dim newItem As New InsuranceClassItem With {
                    .SNo = GetNextSNo(),
                    .ClassOfInsurance = txtInsuranceClass.Text.Trim(),
                    .Abbreviation = txtAbbreviation.Text.Trim()
                }
                _insuranceClasses.Add(newItem)
                MessageBox.Show("Insurance class saved successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information)
            Else
                ' Update existing record
                ' TODO: Update in database
                Dim item = _insuranceClasses.FirstOrDefault(Function(x) x.SNo = _currentEditSNo)
                If item IsNot Nothing Then
                    item.ClassOfInsurance = txtInsuranceClass.Text.Trim()
                    item.Abbreviation = txtAbbreviation.Text.Trim()
                    MessageBox.Show("Insurance class updated successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information)
                End If
            End If

            ClearInsuranceClassForm()
        Catch ex As Exception
            MessageBox.Show("Error saving insurance class: " & ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error)
        End Try
    End Sub

    Private Sub btnClear_Click(sender As Object, e As RoutedEventArgs)
        ClearInsuranceClassForm()
    End Sub

    Private Sub ClearInsuranceClassForm()
        txtInsuranceClass.Clear()
        txtAbbreviation.Clear()
        _currentEditSNo = -1
        txtInsuranceClass.Focus()
    End Sub

    Private Function ValidateInsuranceClassInput() As Boolean
        If String.IsNullOrWhiteSpace(txtInsuranceClass.Text) Then
            MessageBox.Show("Please enter Insurance Type.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning)
            txtInsuranceClass.Focus()
            Return False
        End If

        If String.IsNullOrWhiteSpace(txtAbbreviation.Text) Then
            MessageBox.Show("Please enter Abbreviation.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning)
            txtAbbreviation.Focus()
            Return False
        End If

        Return True
    End Function

    Private Sub btnUpdate_Click(sender As Object, e As RoutedEventArgs)
        Dim btn As Button = CType(sender, Button)
        Dim sno As Integer = CInt(btn.Tag)
        
        Dim item = _insuranceClasses.FirstOrDefault(Function(x) x.SNo = sno)
        If item IsNot Nothing Then
            txtInsuranceClass.Text = item.ClassOfInsurance
            txtAbbreviation.Text = item.Abbreviation
            _currentEditSNo = sno
            txtInsuranceClass.Focus()
        End If
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As RoutedEventArgs)
        Dim btn As Button = CType(sender, Button)
        Dim sno As Integer = CInt(btn.Tag)
        
        Dim result = MessageBox.Show("Are you sure you want to delete this insurance class?", _
                                     "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Question)
        
        If result = MessageBoxResult.Yes Then
            Try
                ' TODO: Delete from database
                Dim item = _insuranceClasses.FirstOrDefault(Function(x) x.SNo = sno)
                If item IsNot Nothing Then
                    _insuranceClasses.Remove(item)
                    MessageBox.Show("Insurance class deleted successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information)
                End If
            Catch ex As Exception
                MessageBox.Show("Error deleting insurance class: " & ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error)
            End Try
        End If
    End Sub

    Private Sub ToolStripButton1_Click(sender As Object, e As RoutedEventArgs)
        LoadInsuranceClasses()
    End Sub

    #End Region

    #region Line of Business Tab

    Private Sub LoadLineOfBusinesses()
        ' TODO: Load data from database
        _lineOfBusinesses.Clear()
    End Sub

    Private Sub LoadInsuranceTypesCombo()
        ' TODO: Load insurance types for combo box
        CombClass.Items.Clear()
        For Each item In _insuranceClasses
            CombClass.Items.Add(item.ClassOfInsurance)
        Next
    End Sub

    Private Sub Button1_Click(sender As Object, e As RoutedEventArgs)
        If Not ValidateLineOfBusinessInput() Then
            Return
        End If

        Try
            If _currentEditLineSNo = -1 Then
                ' Add new record
                Dim newItem As New LineOfBusinessItem With {
                    .SNo = GetNextLineSNo(),
                    .InsuranceType = CombClass.Text,
                    .BusinessType = txtLineOfBusiness.Text.Trim(),
                    .Abbreviation = txtAbb.Text.Trim()
                }
                _lineOfBusinesses.Add(newItem)
                MessageBox.Show("Line of business saved successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information)
            Else
                ' Update existing record
                Dim item = _lineOfBusinesses.FirstOrDefault(Function(x) x.SNo = _currentEditLineSNo)
                If item IsNot Nothing Then
                    item.InsuranceType = CombClass.Text
                    item.BusinessType = txtLineOfBusiness.Text.Trim()
                    item.Abbreviation = txtAbb.Text.Trim()
                    MessageBox.Show("Line of business updated successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information)
                End If
            End If

            ClearLineOfBusinessForm()
        Catch ex As Exception
            MessageBox.Show("Error saving line of business: " & ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error)
        End Try
    End Sub

    Private Sub btnClearLines_Click(sender As Object, e As RoutedEventArgs)
        ClearLineOfBusinessForm()
    End Sub

    Private Sub ClearLineOfBusinessForm()
        CombClass.SelectedIndex = -1
        txtLineOfBusiness.Clear()
        txtAbb.Clear()
        _currentEditLineSNo = -1
        CombClass.Focus()
    End Sub

    Private Function ValidateLineOfBusinessInput() As Boolean
        If CombClass.SelectedIndex = -1 Then
            MessageBox.Show("Please select Insurance Type.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning)
            CombClass.Focus()
            Return False
        End If

        If String.IsNullOrWhiteSpace(txtLineOfBusiness.Text) Then
            MessageBox.Show("Please enter Business Type.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning)
            txtLineOfBusiness.Focus()
            Return False
        End If

        If String.IsNullOrWhiteSpace(txtAbb.Text) Then
            MessageBox.Show("Please enter Abbreviation.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning)
            txtAbb.Focus()
            Return False
        End If

        Return True
    End Function

    Private Sub btnLineUpdate_Click(sender As Object, e As RoutedEventArgs)
        Dim btn As Button = CType(sender, Button)
        Dim sno As Integer = CInt(btn.Tag)
        
        Dim item = _lineOfBusinesses.FirstOrDefault(Function(x) x.SNo = sno)
        If item IsNot Nothing Then
            CombClass.Text = item.InsuranceType
            txtLineOfBusiness.Text = item.BusinessType
            txtAbb.Text = item.Abbreviation
            _currentEditLineSNo = sno
            CombClass.Focus()
        End If
    End Sub

    Private Sub btnLineDelete_Click(sender As Object, e As RoutedEventArgs)
        Dim btn As Button = CType(sender, Button)
        Dim sno As Integer = CInt(btn.Tag)
        
        Dim result = MessageBox.Show("Are you sure you want to delete this line of business?", _
                                     "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Question)
        
        If result = MessageBoxResult.Yes Then
            Try
                Dim item = _lineOfBusinesses.FirstOrDefault(Function(x) x.SNo = sno)
                If item IsNot Nothing Then
                    _lineOfBusinesses.Remove(item)
                    MessageBox.Show("Line of business deleted successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information)
                End If
            Catch ex As Exception
                MessageBox.Show("Error deleting line of business: " & ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error)
            End Try
        End If
    End Sub

    Private Sub ToolStripButton2_Click(sender As Object, e As RoutedEventArgs)
        LoadLineOfBusinesses()
    End Sub

    #End Region

    #region Helper Methods

    Private Function GetNextSNo() As Integer
        If _insuranceClasses.Count = 0 Then
            Return 1
        Else
            Return _insuranceClasses.Max(Function(x) x.SNo) + 1
        End If
    End Function

    Private Function GetNextLineSNo() As Integer
        If _lineOfBusinesses.Count = 0 Then
            Return 1
        Else
            Return _lineOfBusinesses.Max(Function(x) x.SNo) + 1
        End If
    End Function

    #End Region

End Class

#region Data Models

Public Class InsuranceClassItem
    Implements INotifyPropertyChanged

    Private _sNo As Integer
    Private _classOfInsurance As String
    Private _abbreviation As String

    Public Property SNo As Integer
        Get
            Return _sNo
        End Get
        Set(value As Integer)
            _sNo = value
            OnPropertyChanged("SNo")
        End Set
    End Property

    Public Property ClassOfInsurance As String
        Get
            Return _classOfInsurance
        End Get
        Set(value As String)
            _classOfInsurance = value
            OnPropertyChanged("ClassOfInsurance")
        End Set
    End Property

    Public Property Abbreviation As String
        Get
            Return _abbreviation
        End Get
        Set(value As String)
            _abbreviation = value
            OnPropertyChanged("Abbreviation")
        End Set
    End Property

    Public Event PropertyChanged As PropertyChangedEventHandler Implements INotifyPropertyChanged.PropertyChanged

    Protected Sub OnPropertyChanged(propertyName As String)
        RaiseEvent PropertyChanged(Me, New PropertyChangedEventArgs(propertyName))
    End Sub
End Class

Public Class LineOfBusinessItem
    Implements INotifyPropertyChanged

    Private _sNo As Integer
    Private _insuranceType As String
    Private _businessType As String
    Private _abbreviation As String

    Public Property SNo As Integer
        Get
            Return _sNo
        End Get
        Set(value As Integer)
            _sNo = value
            OnPropertyChanged("SNo")
        End Set
    End Property

    Public Property InsuranceType As String
        Get
            Return _insuranceType
        End Get
        Set(value As String)
            _insuranceType = value
            OnPropertyChanged("InsuranceType")
        End Set
    End Property

    Public Property BusinessType As String
        Get
            Return _businessType
        End Get
        Set(value As String)
            _businessType = value
            OnPropertyChanged("BusinessType")
        End Set
    End Property

    Public Property Abbreviation As String
        Get
            Return _abbreviation
        End Get
        Set(value As String)
            _abbreviation = value
            OnPropertyChanged("Abbreviation")
        End Set
    End Property

    Public Event PropertyChanged As PropertyChangedEventHandler Implements INotifyPropertyChanged.PropertyChanged

    Protected Sub OnPropertyChanged(propertyName As String)
        RaiseEvent PropertyChanged(Me, New PropertyChangedEventArgs(propertyName))
    End Sub
End Class

#End Region
