# WPF Insurance Classes Registry

This is a WPF conversion of the Windows Forms Insurance Classes Registry application.

## Files

- **InsuranceClassesRegistry.xaml** - The XAML markup defining the UI layout
- **InsuranceClassesRegistry.xaml.vb** - The code-behind file with business logic

## Features

### Tab 1: Insurance Classes
- Add/Edit/Delete insurance types
- Fields:
  - Insurance Type (name of the insurance class)
  - Abbreviation (short code)
- DataGrid displays all insurance classes with Update/Delete buttons
- Alternating row colors (Khaki) for better readability

### Tab 2: Line of Businesses  
- Add/Edit/Delete lines of business
- Fields:
  - Insurance Type (ComboBox - populated from Tab 1)
  - Business Type (name of the line of business)
  - Abbreviation (short code)
- DataGrid displays all lines of business with Update/Delete buttons

## Key WPF Conversions

### From Windows Forms to WPF:

1. **DataGridView → DataGrid**
   - Used `DataGrid` with column templates
   - Button columns use `DataGridTemplateColumn` with embedded buttons
   - Data binding with `ObservableCollection`

2. **ToolStrip → ToolBar**
   - Converted to WPF `ToolBar` within `ToolBarTray`

3. **GroupBox**
   - Maintained similar layout with WPF `GroupBox`

4. **TextBox & Button Styles**
   - Applied consistent styles via `Window.Resources`
   - Buttons include image placeholders (update paths to actual resources)

5. **Data Binding**
   - Implemented `INotifyPropertyChanged` for data models
   - Used `ObservableCollection` for automatic UI updates

## Setup Instructions

1. **Add to your WPF project:**
   - Add both .xaml and .xaml.vb files to your project
   
2. **Update image resources:**
   Replace placeholder image paths with your actual resources:
   - `pack://application:,,,/Resources/save.png`
   - `pack://application:,,,/Resources/clear.png`
   - `pack://application:,,,/Resources/refresh_16x16.png`

3. **Implement database integration:**
   The TODO comments indicate where to add your data access code:
   - `LoadInsuranceClasses()` - Load data from database
   - `LoadLineOfBusinesses()` - Load LOB data
   - Save/Update/Delete operations

4. **Set as startup window:**
   In your App.xaml, set:
   ```xml
   <Application.StartupUri>InsuranceClassesRegistry.xaml</Application.StartupUri>
   ```

## Architecture

### MVVM-Ready
While this conversion maintains code-behind for simplicity, it's structured to easily convert to MVVM:
- Data models implement `INotifyPropertyChanged`
- UI is data-bound to collections
- Business logic can be extracted to ViewModels

### Data Models

**InsuranceClassItem**
- SNo (Integer) - Primary key
- ClassOfInsurance (String) - Insurance type name
- Abbreviation (String) - Short code

**LineOfBusinessItem**  
- SNo (Integer) - Primary key
- InsuranceType (String) - Foreign key reference
- BusinessType (String) - Line of business name
- Abbreviation (String) - Short code

## Usage

1. **Adding Insurance Classes:**
   - Enter Insurance Type and Abbreviation
   - Click Save
   
2. **Editing Insurance Classes:**
   - Click Update button in the grid
   - Modify fields
   - Click Save

3. **Deleting Insurance Classes:**
   - Click Delete button in the grid
   - Confirm deletion

4. **Lines of Business:**
   - Same workflow as Insurance Classes
   - Select Insurance Type from dropdown first

## Notes

- Form opens maximized by default
- Minimum window size: 1027x643
- Alternating row colors for better readability
- All delete operations require confirmation
- Input validation implemented for required fields
- Clear button resets form to add mode
