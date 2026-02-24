using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
namespace uid=sa;password=sa;Database=AIS1{
public partial class frmAutoNumber : Form{
public frmAutoNumber()
{
InitializeComponent();
}
public static bool IsOpen = false;
bool IsNew = false, IsEdit = false, IsSearch = false;
private void frmAutoNumber_Load(object sender, EventArgs e)
{
IsOpen = true;
#region Load Data From Table AutoNumber
AutoNumber obj = new AutoNumber();
txtID.Text = (obj.GetMax(AutoNumberFields.ID) + 1).ToString();
dtS_Date.Value = obj.S_Date;
dtE_Date.Value = obj.E_Date;
txtMaxValue.Text = obj.MaxValue.ToString();
txtFieldName.Text = obj.FieldName.Trim();
txtTableName.Text = obj.TableName.Trim();
txtConditionalField.Text = obj.ConditionalField.Trim();
DG.DataSource = obj.GetAll();
if (DG.RowCount > 0 && !IsNew)
DG_CellClick(null, new DataGridViewCellEventArgs(0, 0));
#endregion
}
private void frmAutoNumber_FormClosed(object sender, FormClosedEventArgs e)
{
IsOpen = false;
}
private void DG_CellClick(object sender, DataGridViewCellEventArgs e)
{
if (e.ColumnIndex == -1 || e.RowIndex == -1)
return;
#region Load Data
txtID.Text = DG[AutoNumberFields.ID.ToString(), e.RowIndex].Value.ToString();
dtS_Date.Value = DateTime.Parse(DG[AutoNumberFields.S_Date.ToString(), e.RowIndex].Value.ToString());
dtE_Date.Value = DateTime.Parse(DG[AutoNumberFields.E_Date.ToString(), e.RowIndex].Value.ToString());
txtMaxValue.Text = DG[AutoNumberFields.MaxValue.ToString(), e.RowIndex].Value.ToString();
txtFieldName.Text = DG[AutoNumberFields.FieldName.ToString(), e.RowIndex].Value.ToString().Trim();
txtTableName.Text = DG[AutoNumberFields.TableName.ToString(), e.RowIndex].Value.ToString().Trim();
txtConditionalField.Text = DG[AutoNumberFields.ConditionalField.ToString(), e.RowIndex].Value.ToString().Trim();
#endregion
#region Disable Edit
txtID.Enabled = false;
dtS_Date.Enabled = false;
dtE_Date.Enabled = false;
txtMaxValue.Enabled = false;
txtFieldName.Enabled = false;
txtTableName.Enabled = false;
txtConditionalField.Enabled = false;
IsEdit = false;
IsNew = false;
IsSearch = false;
#endregion
}
private void btnNew_Click(object sender, EventArgs e)
{
#region New Record
dtS_Date.Enabled = true;
dtE_Date.Enabled = true;
txtMaxValue.Enabled = true;
txtFieldName.Enabled = true;
txtTableName.Enabled = true;
txtConditionalField.Enabled = true;
IsNew = true;
frmAutoNumber_Load(null, null);
#endregion
}
private void btnEdit_Click(object sender, EventArgs e)
{
#region Enable Edit
dtS_Date.Enabled = true;
dtE_Date.Enabled = true;
txtMaxValue.Enabled = true;
txtFieldName.Enabled = true;
txtTableName.Enabled = true;
txtConditionalField.Enabled = true;
IsEdit = true;
#endregion
}
private void btnSave_Click(object sender, EventArgs e)
{
#region Save New Record For Table AutoNumber
AutoNumber obj = new AutoNumber();
if (!DBA.IsNumber(txtID.Text.Trim()))
{
MessageBox.Show("ID Field Must Be Numeric!");
txtID.Text = "0";
txtID.Focus();
return;
}
obj.ID = int.Parse(txtID.Text.Trim());
obj.S_Date = dtS_Date.Value;
obj.E_Date = dtE_Date.Value;
if (!DBA.IsNumber(txtMaxValue.Text.Trim()))
{
MessageBox.Show("MaxValue Field Must Be Numeric!");
txtMaxValue.Text = "0";
txtMaxValue.Focus();
return;
}
obj.MaxValue = int.Parse(txtMaxValue.Text.Trim());
obj.FieldName = txtFieldName.Text.Trim();
obj.TableName = txtTableName.Text.Trim();
obj.ConditionalField = txtConditionalField.Text.Trim();
if (IsNew){obj.NewAutoNumber();
MessageBox.Show("New Record Successfully Inserted.");
IsNew = false;
}
else if (IsEdit){obj.SetAll();
MessageBox.Show("Record Successfully Updated.");
IsEdit = false;
}
frmAutoNumber_Load(null, null);
#endregion
}
private void btnDelete_Click(object sender, EventArgs e)
{
#region Delete
if (DG.RowCount <= 0) return;
AutoNumber obj = new AutoNumber(int.Parse(txtID.Text.Trim()));
obj.DeleteWhere(AutoNumberFields.ID, CND.EQUAL);
frmAutoNumber_Load(null, null);
#endregion
}
private void btnSearch_Click(object sender, EventArgs e)
{
try
{
#region Search
if (!IsSearch)
{
txtFieldName.Enabled = true;
txtFieldName.Text = "";
txtTableName.Enabled = true;
txtTableName.Text = "";
txtConditionalField.Enabled = true;
txtConditionalField.Text = "";
IsSearch = true;
return;}
IsSearch = false;
AutoNumber obj = new AutoNumber();
txtFieldName.Enabled = false;
obj.FieldName = txtFieldName.Text.Trim();
txtTableName.Enabled = false;
obj.TableName = txtTableName.Text.Trim();
txtConditionalField.Enabled = false;
obj.ConditionalField = txtConditionalField.Text.Trim();
DG.DataSource = obj.GetWhereLike(AutoNumberFields.FieldName, AutoNumberFields.TableName, AutoNumberFields.ConditionalField);
#endregion
}
catch (Exception ex)
{
MessageBox.Show("Error Occure During Guest Searching!\nSystem Exception : " + ex.Message);
}
}
}
}