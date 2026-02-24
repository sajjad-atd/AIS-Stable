using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.IO;

/// <summary>
/// List Of All Fields Of AutoNumber Table. [ Developed By Sajjad ]
/// </summary>
public enum AutoNumberFields
{

	ID, S_Date, E_Date, MaxValue, FieldName, TableName, ConditionalField, AND__, OR__
	
}

/// <summary>
/// Class Extract From Table AutoNumber. [ Developed By Sajjad ]
/// </summary>
/// <summary>
/// This Class Is Extract From Table AutoNumber For DataBase Complete Data Manipulation. [ Developed By Sajjad If You Found Any Error In This Then Please Email Me At sajjad4any1@yahoo.com, hotmail.com, gmail.com It Open Source And Free For All.]
/// </summary>
partial class AutoNumber
{

	#region Define Variables

	private int _ID;	//INTEGER(10)
	private DateTime _S_Date;	//DATE TIME(23)
	private DateTime _E_Date;	//DATE TIME(23)
	private int _MaxValue;	//INTEGER(10)
	private string _FieldName;	//VARCHAR(50)
	private string _TableName;	//VARCHAR(50)
	private string _ConditionalField;	//VARCHAR(50)

	#endregion

	#region Constructors

	public AutoNumber()
	{

		InitilizeVariables();

	}
	public AutoNumber(int c_ID)
	{

		#region Assigning Values

		_ID = c_ID;
		DataTable Ds;
		Ds = GetWhere(AutoNumberFields.ID, CND.EQUAL);
		if (Ds == null || Ds.Rows.Count < 1)
			throw new Exception(AutoNumberFields.ID.ToString() + " = " + _ID + "Not Found!");
		InitilizeVariables();
		if (Ds.Rows[0]["ID"] != DBNull.Value)
				_ID = int.Parse(Ds.Rows[0]["ID"].ToString());
		if (Ds.Rows[0]["S_Date"] != DBNull.Value)
				_S_Date = DateTime.Parse(Ds.Rows[0]["S_Date"].ToString());
		if (Ds.Rows[0]["E_Date"] != DBNull.Value)
				_E_Date = DateTime.Parse(Ds.Rows[0]["E_Date"].ToString());
		if (Ds.Rows[0]["MaxValue"] != DBNull.Value)
				_MaxValue = int.Parse(Ds.Rows[0]["MaxValue"].ToString());
		if (Ds.Rows[0]["FieldName"] != DBNull.Value)
				_FieldName = Ds.Rows[0]["FieldName"].ToString().Trim();
		if (Ds.Rows[0]["TableName"] != DBNull.Value)
				_TableName = Ds.Rows[0]["TableName"].ToString().Trim();
		if (Ds.Rows[0]["ConditionalField"] != DBNull.Value)
				_ConditionalField = Ds.Rows[0]["ConditionalField"].ToString().Trim();

		#endregion
	
	}

	#endregion

	#region Properties

	public int ID
	{
		get{ return _ID; }
		set{ _ID = value; }
	 }
	public DateTime S_Date
	{
		get{ return _S_Date; }
		set{ _S_Date = value; }
	}
	public DateTime E_Date
	{
		get{ return _E_Date; }
		set{ _E_Date = value; }
	}
	public int MaxValue
	{
		get{ return _MaxValue; }
		set{ _MaxValue = value; }
	 }
	public string FieldName
	{
		get{ return _FieldName.Trim(); }
		set{ _FieldName = value.Trim(); }
	}
	public string TableName
	{
		get{ return _TableName.Trim(); }
		set{ _TableName = value.Trim(); }
	}
	public string ConditionalField
	{
		get{ return _ConditionalField.Trim(); }
		set{ _ConditionalField = value.Trim(); }
	}


	#endregion

	#region Methods

	#region Get Data Methods


	/// <summary>
	/// For Get All From AutoNumber Table's Selected Field. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetAll()
	{
		DataSet Ds;
		string SQL;
		try
		{
			SQL = "select * from [AutoNumber]";
			Ds = DBA.ExecuteQuery( SQL );
			if( Ds.Tables.Count == 0 || Ds.Tables[0].Rows.Count == 0 )
				return null;
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From AutoNumber Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// For Get Data From AutoNumber Table's Selected Field Base On Condition That You Give. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetWhere(AutoNumberFields Target, CND Con)
	{
		DataSet Ds = new DataSet();
		string SQL = "";
		try
		{
			SQL = "Select * From [AutoNumber] Where ";
			if(AutoNumberFields.ID == Target )
			{
				SQL += " [ID] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _ID;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _ID;
				else if(CND.LESS == Con )
					SQL += " < 0" + _ID;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _ID;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _ID;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [ID]");
			}
			else if(AutoNumberFields.S_Date == Target )
			{
				SQL += " [S_Date] ";
				if(CND.EQUAL == Con )
					SQL += "  = '" + _S_Date.ToShortDateString() + "'";
				else if(CND.GREATER == Con )
					SQL += "  > '" + _S_Date.ToShortDateString() + "'";
				else if(CND.LESS == Con )
					SQL += "  < '" + _S_Date.ToShortDateString() + "'";
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += "  >= '" + _S_Date.ToShortDateString() + "'";
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += "  <= '" + _S_Date.ToShortDateString() + "'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [S_Date]");
			}
			else if(AutoNumberFields.E_Date == Target )
			{
				SQL += " [E_Date] ";
				if(CND.EQUAL == Con )
					SQL += "  = '" + _E_Date.ToShortDateString() + "'";
				else if(CND.GREATER == Con )
					SQL += "  > '" + _E_Date.ToShortDateString() + "'";
				else if(CND.LESS == Con )
					SQL += "  < '" + _E_Date.ToShortDateString() + "'";
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += "  >= '" + _E_Date.ToShortDateString() + "'";
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += "  <= '" + _E_Date.ToShortDateString() + "'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [E_Date]");
			}
			else if(AutoNumberFields.MaxValue == Target )
			{
				SQL += " [MaxValue] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _MaxValue;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _MaxValue;
				else if(CND.LESS == Con )
					SQL += " < 0" + _MaxValue;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _MaxValue;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _MaxValue;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [MaxValue]");
			}
			else if(AutoNumberFields.FieldName == Target )
			{
				SQL += " [FieldName] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _FieldName.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _FieldName.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [FieldName]");
			}
			else if(AutoNumberFields.TableName == Target )
			{
				SQL += " [TableName] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _TableName.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _TableName.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [TableName]");
			}
			else if(AutoNumberFields.ConditionalField == Target )
			{
				SQL += " [ConditionalField] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _ConditionalField.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _ConditionalField.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [ConditionalField]");
			}
			Ds = DBA.ExecuteQuery( SQL );
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From AutoNumber Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// Get AutoNumber Class Objects Array (For Report Use Only). [ Develop By Sajjad ]
	/// </summary>
	/// <param name="dataTable">Data Table Must Contain AutoNumber's Table Columns Only.</param>
	/// <returns></returns>
	public static AutoNumber[] GetObjects(DataTable dataTable)
	{
		AutoNumber[] obj = new AutoNumber[dataTable.Rows.Count];
		try
		{
			for (int i = 0; i < dataTable.Rows.Count; i++)
			{
			
				obj[i] = new AutoNumber();
				obj[i].ID = int.Parse(dataTable.Rows[i][AutoNumberFields.ID.ToString()].ToString());
				obj[i].S_Date = DateTime.Parse(dataTable.Rows[i][AutoNumberFields.S_Date.ToString()].ToString());
				obj[i].E_Date = DateTime.Parse(dataTable.Rows[i][AutoNumberFields.E_Date.ToString()].ToString());
				obj[i].MaxValue = int.Parse(dataTable.Rows[i][AutoNumberFields.MaxValue.ToString()].ToString());
				obj[i].FieldName = dataTable.Rows[i][AutoNumberFields.FieldName.ToString()].ToString();
				obj[i].TableName = dataTable.Rows[i][AutoNumberFields.TableName.ToString()].ToString();
				obj[i].ConditionalField = dataTable.Rows[i][AutoNumberFields.ConditionalField.ToString()].ToString();
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Error Occure During Creating AutoNumber Objects Array!\nSystem Exception : " + ex.Message);
		}
		return obj;
	}

	/// <summary>
	/// For Get Data From Multiple AutoNumber Table's Fields. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetWhereMulti(params AutoNumberFields[] Target)
	{
		DataSet Ds = new DataSet();
		string SQL = "";
		try
		{
			SQL = "Select * From [AutoNumber] Where ";
			int count=Target.GetLength(0);
			for (int i = 0; i < count; i++)
			{
				if(AutoNumberFields.ID == Target[i] )
				SQL += "[ID] =0" + _ID;
				 else if(AutoNumberFields.S_Date == Target[i] )
				SQL += "[S_Date] ='" + _S_Date.Month + "/" + _S_Date.Day + "/" + _S_Date.Year + "'";
				 else if(AutoNumberFields.E_Date == Target[i] )
				SQL += "[E_Date] ='" + _E_Date.Month + "/" + _E_Date.Day + "/" + _E_Date.Year + "'";
				 else if(AutoNumberFields.MaxValue == Target[i] )
				SQL += "[MaxValue] =0" + _MaxValue;
				 else if(AutoNumberFields.FieldName == Target[i] )
				SQL += "[FieldName] =' " + _FieldName.Trim() + "'";
				 else if(AutoNumberFields.TableName == Target[i] )
				SQL += "[TableName] =' " + _TableName.Trim() + "'";
				 else if(AutoNumberFields.ConditionalField == Target[i] )
				SQL += "[ConditionalField] =' " + _ConditionalField.Trim() + "'";
				else if(AutoNumberFields.AND__ == Target[i] )
					SQL += " AND ";
				else if(AutoNumberFields.OR__ == Target[i] )
					SQL += " OR ";
				}
			Ds = DBA.ExecuteQuery( SQL );
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From AutoNumber Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// For Get Data From Multiple AutoNumber Table's Fields Only For String Searching. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetWhereLike(params AutoNumberFields[] Target)
	{
		DataSet Ds = new DataSet();
		string SQL = "";
		try
		{
			SQL = "Select * From [AutoNumber] Where ";
			int count=Target.GetLength(0);
			for (int i = 0; i < count; i++)
			{
				if(AutoNumberFields.FieldName == Target[i] )
					SQL += "[FieldName] Like ' %" + _FieldName.Trim() + "%'";
				if(AutoNumberFields.TableName == Target[i] )
					SQL += "[TableName] Like ' %" + _TableName.Trim() + "%'";
				if(AutoNumberFields.ConditionalField == Target[i] )
					SQL += "[ConditionalField] Like ' %" + _ConditionalField.Trim() + "%'";
				if (count - 1 > i)
					SQL += " AND ";
			}
			Ds = DBA.ExecuteQuery( SQL );
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From AutoNumber Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// For Get Max Value From AutoNumber Table's Selected Field. [ Developed By Sajjad ]
	/// </summary>
	public int GetMax(AutoNumberFields Target)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			if(AutoNumberFields.ID == Target )
				SQL = "SELECT Max([ID]) AS [Max Value] FROM [AutoNumber]";
			else if(AutoNumberFields.S_Date == Target )
				SQL = "SELECT Max([S_Date]) AS [Max Value] FROM [AutoNumber]";
			else if(AutoNumberFields.E_Date == Target )
				SQL = "SELECT Max([E_Date]) AS [Max Value] FROM [AutoNumber]";
			else if(AutoNumberFields.MaxValue == Target )
				SQL = "SELECT Max([MaxValue]) AS [Max Value] FROM [AutoNumber]";
			else if(AutoNumberFields.FieldName == Target )
				SQL = "SELECT Max([FieldName]) AS [Max Value] FROM [AutoNumber]";
			else if(AutoNumberFields.TableName == Target )
				SQL = "SELECT Max([TableName]) AS [Max Value] FROM [AutoNumber]";
			else if(AutoNumberFields.ConditionalField == Target )
				SQL = "SELECT Max([ConditionalField]) AS [Max Value] FROM [AutoNumber]";
			DataSet Ds = new DataSet();
			Ds = DBA.ExecuteQuery( SQL );
			if(Ds.Tables[0].Rows.Count > 0 && Ds.Tables[0].Rows[0][0].ToString() != "")
				EffectedRows = int.Parse(Ds.Tables[0].Rows[0][0].ToString());
			else
				EffectedRows = 0;
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Getting Max Value From " + Target.ToString() + " Field.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	/// <summary>
	/// For Get Missing Or Next Value From AutoNumber Table. Field Must Be Numeric And Non-Auto. [ Developed By Sajjad ]
	/// </summary>
	public int GetNext(AutoNumberFields Target)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			if(AutoNumberFields.ID == Target )
				SQL = "SELECT [ID] AS [Next Value] FROM [AutoNumber]  ORDER BY [ID]";
			else if(AutoNumberFields.S_Date == Target )
				SQL = "SELECT [S_Date] AS [Next Value] FROM [AutoNumber]  ORDER BY [S_Date]";
			else if(AutoNumberFields.E_Date == Target )
				SQL = "SELECT [E_Date] AS [Next Value] FROM [AutoNumber]  ORDER BY [E_Date]";
			else if(AutoNumberFields.MaxValue == Target )
				SQL = "SELECT [MaxValue] AS [Next Value] FROM [AutoNumber]  ORDER BY [MaxValue]";
			else if(AutoNumberFields.FieldName == Target )
				SQL = "SELECT [FieldName] AS [Next Value] FROM [AutoNumber]  ORDER BY [FieldName]";
			else if(AutoNumberFields.TableName == Target )
				SQL = "SELECT [TableName] AS [Next Value] FROM [AutoNumber]  ORDER BY [TableName]";
			else if(AutoNumberFields.ConditionalField == Target )
				SQL = "SELECT [ConditionalField] AS [Next Value] FROM [AutoNumber]  ORDER BY [ConditionalField]";
			DataSet Ds = new DataSet();
			Ds = DBA.ExecuteQuery( SQL );
			if (int.Parse(Ds.Tables[0].Rows[0][0].ToString()) != 0)
				return 0;
			else
				for (int i = 1; i < Ds.Tables[0].Rows.Count; i++)
					if (int.Parse(Ds.Tables[0].Rows[i][0].ToString()) != i)
						return i;
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Getting Next Value From " + Target.ToString() + " Field.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	#endregion

	#region Set Data Methods

	/// <summary>
	/// Set All Data Fields Of AutoNumber Table Against First Field ( Primary Key ). [ Developed By Sajjad ]
	/// </summary>
	public int SetAll()
	{
		int EffectedRows;
		string SQL;
		try
		{
			SQL = "Update [AutoNumber] Set ";
			SQL += "[S_Date] ='" + _S_Date.Month + "/" + _S_Date.Day + "/" + _S_Date.Year + "'";
			SQL += ",[E_Date] ='" + _E_Date.Month + "/" + _E_Date.Day + "/" + _E_Date.Year + "'";
			SQL += ",[MaxValue] =0" + _MaxValue;
			SQL += ",[FieldName] =' " + _FieldName.Trim() + "'";
			SQL += ",[TableName] =' " + _TableName.Trim() + "'";
			SQL += ",[ConditionalField] =' " + _ConditionalField.Trim() + "'";
			SQL += " Where [ID] = " + _ID;
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Update The AutoNumber Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	/// <summary>
	///"UPDATE [AutoNumber] SET [Target] = 3.9 WHERE [Source] = 1". [ Developed By Sajjad ]
	/// </summary>
	public int SetWhere(AutoNumberFields Target, AutoNumberFields Source, CND Con)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			SQL = "Update [AutoNumber] Set ";
			if(AutoNumberFields.ID == Target )
				SQL += "[ID] =0" + _ID;
			 else if(AutoNumberFields.S_Date == Target )
				SQL += "[S_Date] ='" + _S_Date.Month + "/" + _S_Date.Day + "/" + _S_Date.Year + "'";
			 else if(AutoNumberFields.E_Date == Target )
				SQL += "[E_Date] ='" + _E_Date.Month + "/" + _E_Date.Day + "/" + _E_Date.Year + "'";
			 else if(AutoNumberFields.MaxValue == Target )
				SQL += "[MaxValue] =0" + _MaxValue;
			 else if(AutoNumberFields.FieldName == Target )
				SQL += "[FieldName] =' " + _FieldName.Trim() + "'";
			 else if(AutoNumberFields.TableName == Target )
				SQL += "[TableName] =' " + _TableName.Trim() + "'";
			 else if(AutoNumberFields.ConditionalField == Target )
				SQL += "[ConditionalField] =' " + _ConditionalField.Trim() + "'";
			SQL += " Where ";
			if(AutoNumberFields.ID == Source )
			{
				SQL += " [ID] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _ID;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _ID;
				else if(CND.LESS == Con )
					SQL += " < 0" + _ID;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _ID;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _ID;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [ID]");
			}
			else if(AutoNumberFields.S_Date == Target )
			{
				SQL += " [S_Date] ";
				if(CND.EQUAL == Con )
					SQL += "  = '" + _S_Date.ToShortDateString() + "'";
				else if(CND.GREATER == Con )
					SQL += "  > '" + _S_Date.ToShortDateString() + "'";
				else if(CND.LESS == Con )
					SQL += "  < '" + _S_Date.ToShortDateString() + "'";
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += "  >= '" + _S_Date.ToShortDateString() + "'";
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += "  <= '" + _S_Date.ToShortDateString() + "'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [S_Date]");
			}
			else if(AutoNumberFields.E_Date == Target )
			{
				SQL += " [E_Date] ";
				if(CND.EQUAL == Con )
					SQL += "  = '" + _E_Date.ToShortDateString() + "'";
				else if(CND.GREATER == Con )
					SQL += "  > '" + _E_Date.ToShortDateString() + "'";
				else if(CND.LESS == Con )
					SQL += "  < '" + _E_Date.ToShortDateString() + "'";
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += "  >= '" + _E_Date.ToShortDateString() + "'";
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += "  <= '" + _E_Date.ToShortDateString() + "'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [E_Date]");
			}
			else if(AutoNumberFields.MaxValue == Source )
			{
				SQL += " [MaxValue] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _MaxValue;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _MaxValue;
				else if(CND.LESS == Con )
					SQL += " < 0" + _MaxValue;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _MaxValue;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _MaxValue;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [MaxValue]");
			}
			else if(AutoNumberFields.FieldName == Source )
			{
				SQL += " [FieldName] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _FieldName.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _FieldName.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [FieldName]");
			}
			else if(AutoNumberFields.TableName == Source )
			{
				SQL += " [TableName] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _TableName.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _TableName.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [TableName]");
			}
			else if(AutoNumberFields.ConditionalField == Source )
			{
				SQL += " [ConditionalField] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _ConditionalField.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _ConditionalField.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [ConditionalField]");
			}
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Update The AutoNumber Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	#endregion

	#region Other Methods

	/// <summary>
	/// For Add New Record In AutoNumber Table. [ Developed By Sajjad ]
	/// </summary>
	public int NewAutoNumber()
	{
		int EffectedRows;
		string SQL;
		try
		{
			if (_ID == -1)
				_ID = GetMax(AutoNumberFields.ID) + 1;
			SQL = "Insert into [AutoNumber](";
			SQL += " [ID]";
			SQL += ",[S_Date]";
			SQL += ",[E_Date]";
			SQL += ",[MaxValue]";
			SQL += ",[FieldName]";
			SQL += ",[TableName]";
			SQL += ",[ConditionalField]";
			SQL += ") values(";
			SQL += "0"+ _ID;
			SQL += ",'" + _S_Date.Month + "/" + _S_Date.Day + "/" + _S_Date.Year + "'";
			SQL += ",'" + _E_Date.Month + "/" + _E_Date.Day + "/" + _E_Date.Year + "'";
			SQL += ",0"+ _MaxValue;
			SQL += ",' "+ _FieldName.Trim() + "'";
			SQL += ",' "+ _TableName.Trim() + "'";
			SQL += ",' "+ _ConditionalField.Trim() + "'";
			SQL += ")";
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Insert New Record In AutoNumber Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	/// <summary>
	/// For ReSet All Field In AutoNumber Class Object. [ Developed By Sajjad ]
	/// </summary>
	public void InitilizeVariables()
	{
		_ID = 0;
		_S_Date = DateTime.Now;
		_E_Date = DateTime.Now;
		_MaxValue = 0;
		_FieldName = "";
		_TableName = "";
		_ConditionalField = "";

	}

	/// <summary>
	/// For Delete Record From AutoNumber Table It Depend Upon Data In The Selected Field. [ Developed By Sajjad ]
	/// </summary>
	public int DeleteWhere(AutoNumberFields Target, CND Con)
	{
		int EffectedRows = -1;
		string SQL;
		try
		{
			SQL = "Delete From [AutoNumber] Where ";
			if(AutoNumberFields.ID == Target )
			{
				SQL += " [ID] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _ID;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _ID;
				else if(CND.LESS == Con )
					SQL += " < 0" + _ID;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _ID;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _ID;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [ID]");
			}
			else if(AutoNumberFields.S_Date == Target )
			{
				SQL += " [S_Date] ";
				if(CND.EQUAL == Con )
					SQL += "  = '" + _S_Date.ToShortDateString() + "'";
				else if(CND.GREATER == Con )
					SQL += "  > '" + _S_Date.ToShortDateString() + "'";
				else if(CND.LESS == Con )
					SQL += "  < '" + _S_Date.ToShortDateString() + "'";
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += "  >= '" + _S_Date.ToShortDateString() + "'";
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += "  <= '" + _S_Date.ToShortDateString() + "'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [S_Date]");
			}
			else if(AutoNumberFields.E_Date == Target )
			{
				SQL += " [E_Date] ";
				if(CND.EQUAL == Con )
					SQL += "  = '" + _E_Date.ToShortDateString() + "'";
				else if(CND.GREATER == Con )
					SQL += "  > '" + _E_Date.ToShortDateString() + "'";
				else if(CND.LESS == Con )
					SQL += "  < '" + _E_Date.ToShortDateString() + "'";
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += "  >= '" + _E_Date.ToShortDateString() + "'";
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += "  <= '" + _E_Date.ToShortDateString() + "'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [E_Date]");
			}
			else if(AutoNumberFields.MaxValue == Target )
			{
				SQL += " [MaxValue] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _MaxValue;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _MaxValue;
				else if(CND.LESS == Con )
					SQL += " < 0" + _MaxValue;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _MaxValue;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _MaxValue;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [MaxValue]");
			}
			else if(AutoNumberFields.FieldName == Target )
			{
				SQL += " [FieldName] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _FieldName.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _FieldName.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [FieldName]");
			}
			else if(AutoNumberFields.TableName == Target )
			{
				SQL += " [TableName] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _TableName.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _TableName.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [TableName]");
			}
			else if(AutoNumberFields.ConditionalField == Target )
			{
				SQL += " [ConditionalField] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _ConditionalField.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _ConditionalField.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [ConditionalField]");
			}
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Delete Data From AutoNumber Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	/// <summary>
	/// For Delete Record From AutoNumber Table It Depend Upon Data In The Selected Fields. [ Developed By Sajjad ]
	/// </summary>
	public int DeleteWhereMulti(params AutoNumberFields[] Target)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			SQL = "Delete From [AutoNumber] Where ";
			int count=Target.GetLength(0);
			for (int i = 0; i < count; i++)
			{
				if(AutoNumberFields.ID == Target[i] )
				SQL += "[ID] =0" + _ID;
					else if(AutoNumberFields.S_Date == Target[i] )
				SQL += "[S_Date] ='" + _S_Date.Month + "/" + _S_Date.Day + "/" + _S_Date.Year + "'";
					else if(AutoNumberFields.E_Date == Target[i] )
				SQL += "[E_Date] ='" + _E_Date.Month + "/" + _E_Date.Day + "/" + _E_Date.Year + "'";
					else if(AutoNumberFields.MaxValue == Target[i] )
				SQL += "[MaxValue] =0" + _MaxValue;
					else if(AutoNumberFields.FieldName == Target[i] )
				SQL += "[FieldName] =' " + _FieldName.Trim() + "'";
					else if(AutoNumberFields.TableName == Target[i] )
				SQL += "[TableName] =' " + _TableName.Trim() + "'";
					else if(AutoNumberFields.ConditionalField == Target[i] )
				SQL += "[ConditionalField] =' " + _ConditionalField.Trim() + "'";
				else if(AutoNumberFields.AND__ == Target[i] )
					SQL += " AND ";
				else if(AutoNumberFields.OR__ == Target[i] )
					SQL += " OR ";
			}
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Delete Data From AutoNumber Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	#endregion

	#endregion

}