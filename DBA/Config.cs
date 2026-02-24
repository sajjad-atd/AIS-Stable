using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.IO;

/// <summary>
/// List Of All Fields Of Config Table. [ Developed By Sajjad ]
/// </summary>
public enum ConfigFields
{

	ID, FieldName, FieldValue, AND__, OR__
	
}

/// <summary>
/// Class Extract From Table Config. [ Developed By Sajjad ]
/// </summary>
partial class Config
{

	#region Define Variables

	private int _ID;	//INTEGER(10)
	private string _FieldName;	//VARCHAR(250)
	private string _FieldValue;	//VARCHAR(250)

	#endregion

	#region Constructors

	public Config()
	{

		InitilizeVariables();

	}
	public Config(int c_ID)
	{

		#region Assigning Values

		_ID = c_ID;
		DataTable Ds;
		Ds = GetWhere(ConfigFields.ID, CND.EQUAL);
		if (Ds == null || Ds.Rows.Count < 1)
			throw new Exception(ConfigFields.ID.ToString() + " = " + _ID + "Not Found!");
		InitilizeVariables();
		if (Ds.Rows[0]["ID"] != DBNull.Value)
				_ID = int.Parse(Ds.Rows[0]["ID"].ToString());
		if (Ds.Rows[0]["FieldName"] != DBNull.Value)
				_FieldName = Ds.Rows[0]["FieldName"].ToString().Trim();
		if (Ds.Rows[0]["FieldValue"] != DBNull.Value)
				_FieldValue = Ds.Rows[0]["FieldValue"].ToString().Trim();

		#endregion
	
	}

	#endregion

	#region Properties

	public int ID
	{
		get{ return _ID; }
		set{ _ID = value; }
	 }
	public string FieldName
	{
		get{ return _FieldName.Trim(); }
		set{ _FieldName = value.Trim(); }
	}
	public string FieldValue
	{
		get{ return _FieldValue.Trim(); }
		set{ _FieldValue = value.Trim(); }
	}


	#endregion

	#region Methods

	#region Get Data Methods


	/// <summary>
	/// For Get All From Config Table's Selected Field. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetAll()
	{
		DataSet Ds;
		string SQL;
		try
		{
			SQL = "select * from [Config]";
			Ds = DBA.ExecuteQuery( SQL );
			if( Ds.Tables.Count == 0 || Ds.Tables[0].Rows.Count == 0 )
				return null;
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From Config Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// For Get Data From Config Table's Selected Field Base On Condition That You Give. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetWhere(ConfigFields Target, CND Con)
	{
		DataSet Ds = new DataSet();
		string SQL = "";
		try
		{
			SQL = "Select * From [Config] Where ";
			if(ConfigFields.ID == Target )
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
			else if(ConfigFields.FieldName == Target )
			{
				SQL += " [FieldName] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _FieldName.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _FieldName.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [FieldName]");
			}
			else if(ConfigFields.FieldValue == Target )
			{
				SQL += " [FieldValue] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _FieldValue.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _FieldValue.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [FieldValue]");
			}
			Ds = DBA.ExecuteQuery( SQL );
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From Config Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// Get Config Class Objects Array (For Report Use Only). [ Develop By Sajjad ]
	/// </summary>
	/// <param name="dataTable">Data Table Must Contain Config's Table Columns Only.</param>
	/// <returns></returns>
	public static Config[] GetObjects(DataTable dataTable)
	{
		Config[] obj = new Config[dataTable.Rows.Count];
		try
		{
			for (int i = 0; i < dataTable.Rows.Count; i++)
			{
			
				obj[i] = new Config();
				obj[i].ID = int.Parse(dataTable.Rows[i][ConfigFields.ID.ToString()].ToString());
				obj[i].FieldName = dataTable.Rows[i][ConfigFields.FieldName.ToString()].ToString();
				obj[i].FieldValue = dataTable.Rows[i][ConfigFields.FieldValue.ToString()].ToString();
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Error Occure During Creating Config Objects Array!\nSystem Exception : " + ex.Message);
		}
		return obj;
	}

	/// <summary>
	/// For Get Data From Multiple Config Table's Fields. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetWhereMulti(params ConfigFields[] Target)
	{
		DataSet Ds = new DataSet();
		string SQL = "";
		try
		{
			SQL = "Select * From [Config] Where ";
			int count=Target.GetLength(0);
			for (int i = 0; i < count; i++)
			{
				if(ConfigFields.ID == Target[i] )
				SQL += "[ID] =0" + _ID;
				 else if(ConfigFields.FieldName == Target[i] )
				SQL += "[FieldName] =' " + _FieldName.Trim() + "'";
				 else if(ConfigFields.FieldValue == Target[i] )
				SQL += "[FieldValue] =' " + _FieldValue.Trim() + "'";
				else if(ConfigFields.AND__ == Target[i] )
					SQL += " AND ";
				else if(ConfigFields.OR__ == Target[i] )
					SQL += " OR ";
				}
			Ds = DBA.ExecuteQuery( SQL );
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From Config Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// For Get Data From Multiple Config Table's Fields Only For String Searching. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetWhereLike(params ConfigFields[] Target)
	{
		DataSet Ds = new DataSet();
		string SQL = "";
		try
		{
			SQL = "Select * From [Config] Where ";
			int count=Target.GetLength(0);
			for (int i = 0; i < count; i++)
			{
				if(ConfigFields.FieldName == Target[i] )
					SQL += "[FieldName] Like ' %" + _FieldName.Trim() + "%'";
				if(ConfigFields.FieldValue == Target[i] )
					SQL += "[FieldValue] Like ' %" + _FieldValue.Trim() + "%'";
				if (count - 1 > i)
					SQL += " AND ";
			}
			Ds = DBA.ExecuteQuery( SQL );
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From Config Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// For Get Max Value From Config Table's Selected Field. [ Developed By Sajjad ]
	/// </summary>
	public int GetMax(ConfigFields Target)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			if(ConfigFields.ID == Target )
				SQL = "SELECT Max([ID]) AS [Max Value] FROM [Config]";
			else if(ConfigFields.FieldName == Target )
				SQL = "SELECT Max([FieldName]) AS [Max Value] FROM [Config]";
			else if(ConfigFields.FieldValue == Target )
				SQL = "SELECT Max([FieldValue]) AS [Max Value] FROM [Config]";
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
	/// For Get Missing Or Next Value From Config Table. Field Must Be Numeric And Non-Auto. [ Developed By Sajjad ]
	/// </summary>
	public int GetNext(ConfigFields Target)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			if(ConfigFields.ID == Target )
				SQL = "SELECT [ID] AS [Next Value] FROM [Config]  ORDER BY [ID]";
			else if(ConfigFields.FieldName == Target )
				SQL = "SELECT [FieldName] AS [Next Value] FROM [Config]  ORDER BY [FieldName]";
			else if(ConfigFields.FieldValue == Target )
				SQL = "SELECT [FieldValue] AS [Next Value] FROM [Config]  ORDER BY [FieldValue]";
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
	/// Set All Data Fields Of Config Table Against First Field ( Primary Key ). [ Developed By Sajjad ]
	/// </summary>
	public int SetAll()
	{
		int EffectedRows;
		string SQL;
		try
		{
			SQL = "Update [Config] Set ";
			SQL += "[FieldName] =' " + _FieldName.Trim() + "'";
			SQL += ",[FieldValue] =' " + _FieldValue.Trim() + "'";
			SQL += " Where [ID] = " + _ID;
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Update The Config Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	/// <summary>
	///"UPDATE [Config] SET [Target] = 3.9 WHERE [Source] = 1". [ Developed By Sajjad ]
	/// </summary>
	public int SetWhere(ConfigFields Target, ConfigFields Source, CND Con)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			SQL = "Update [Config] Set ";
			if(ConfigFields.ID == Target )
				SQL += "[ID] =0" + _ID;
			 else if(ConfigFields.FieldName == Target )
				SQL += "[FieldName] =' " + _FieldName.Trim() + "'";
			 else if(ConfigFields.FieldValue == Target )
				SQL += "[FieldValue] =' " + _FieldValue.Trim() + "'";
			SQL += " Where ";
			if(ConfigFields.ID == Source )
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
			else if(ConfigFields.FieldName == Source )
			{
				SQL += " [FieldName] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _FieldName.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _FieldName.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [FieldName]");
			}
			else if(ConfigFields.FieldValue == Source )
			{
				SQL += " [FieldValue] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _FieldValue.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _FieldValue.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [FieldValue]");
			}
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Update The Config Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	#endregion

	#region Other Methods

	/// <summary>
	/// For Add New Record In Config Table. [ Developed By Sajjad ]
	/// </summary>
	public int NewConfig()
	{
		int EffectedRows;
		string SQL;
		try
		{
			if (_ID == -1)
				_ID = GetMax(ConfigFields.ID) + 1;
			SQL = "Insert into [Config](";
			SQL += " [ID]";
			SQL += ",[FieldName]";
			SQL += ",[FieldValue]";
			SQL += ") values(";
			SQL += "0"+ _ID;
			SQL += ",' "+ _FieldName.Trim() + "'";
			SQL += ",' "+ _FieldValue.Trim() + "'";
			SQL += ")";
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Insert New Record In Config Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	/// <summary>
	/// For ReSet All Field In Config Class Object. [ Developed By Sajjad ]
	/// </summary>
	public void InitilizeVariables()
	{
		_ID = 0;
		_FieldName = "";
		_FieldValue = "";

	}

	/// <summary>
	/// For Delete Record From Config Table It Depend Upon Data In The Selected Field. [ Developed By Sajjad ]
	/// </summary>
	public int DeleteWhere(ConfigFields Target, CND Con)
	{
		int EffectedRows = -1;
		string SQL;
		try
		{
			SQL = "Delete From [Config] Where ";
			if(ConfigFields.ID == Target )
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
			else if(ConfigFields.FieldName == Target )
			{
				SQL += " [FieldName] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _FieldName.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _FieldName.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [FieldName]");
			}
			else if(ConfigFields.FieldValue == Target )
			{
				SQL += " [FieldValue] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _FieldValue.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _FieldValue.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [FieldValue]");
			}
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Delete Data From Config Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	/// <summary>
	/// For Delete Record From Config Table It Depend Upon Data In The Selected Fields. [ Developed By Sajjad ]
	/// </summary>
	public int DeleteWhereMulti(params ConfigFields[] Target)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			SQL = "Delete From [Config] Where ";
			int count=Target.GetLength(0);
			for (int i = 0; i < count; i++)
			{
				if(ConfigFields.ID == Target[i] )
				SQL += "[ID] =0" + _ID;
					else if(ConfigFields.FieldName == Target[i] )
				SQL += "[FieldName] =' " + _FieldName.Trim() + "'";
					else if(ConfigFields.FieldValue == Target[i] )
				SQL += "[FieldValue] =' " + _FieldValue.Trim() + "'";
				else if(ConfigFields.AND__ == Target[i] )
					SQL += " AND ";
				else if(ConfigFields.OR__ == Target[i] )
					SQL += " OR ";
			}
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Delete Data From Config Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	#endregion

	#endregion

}