using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.IO;

/// <summary>
/// List Of All Fields Of HAcc Table. [ Developed By Sajjad ]
/// </summary>
public enum HAccFields
{

	ID, AccNo, AccName, Line, AND__, OR__
	
}

/// <summary>
/// Class Extract From Table HAcc. [ Developed By Sajjad ]
/// </summary>
partial class HAcc
{

	#region Define Variables

	private int _ID;	//INTEGER(10)
	private string _AccNo;	//VARCHAR(4)
	private string _AccName;	//VARCHAR(250)
	private int _Line;	//INTEGER(10)

	#endregion

	#region Constructors

	public HAcc()
	{

		InitilizeVariables();

	}
	public HAcc(int c_ID)
	{

		#region Assigning Values

		_ID = c_ID;
		DataTable Ds;
		Ds = GetWhere(HAccFields.ID, CND.EQUAL);
		if (Ds == null || Ds.Rows.Count < 1)
			throw new Exception(HAccFields.ID.ToString() + " = " + _ID + "Not Found!");
		InitilizeVariables();
		if (Ds.Rows[0]["ID"] != DBNull.Value)
				_ID = int.Parse(Ds.Rows[0]["ID"].ToString());
		if (Ds.Rows[0]["AccNo"] != DBNull.Value)
				_AccNo = Ds.Rows[0]["AccNo"].ToString().Trim();
		if (Ds.Rows[0]["AccName"] != DBNull.Value)
				_AccName = Ds.Rows[0]["AccName"].ToString().Trim();
		if (Ds.Rows[0]["Line"] != DBNull.Value)
				_Line = int.Parse(Ds.Rows[0]["Line"].ToString());

		#endregion
	
	}

	#endregion

	#region Properties

	public int ID
	{
		get{ return _ID; }
		set{ _ID = value; }
	 }
	public string AccNo
	{
		get{ return _AccNo.Trim(); }
		set{ _AccNo = value.Trim(); }
	}
	public string AccName
	{
		get{ return _AccName.Trim(); }
		set{ _AccName = value.Trim(); }
	}
	public int Line
	{
		get{ return _Line; }
		set{ _Line = value; }
	 }


	#endregion

	#region Methods

	#region Get Data Methods


	/// <summary>
	/// For Get All From HAcc Table's Selected Field. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetAll()
	{
		DataSet Ds;
		string SQL;
		try
		{
			SQL = "select * from [HAcc]";
			Ds = DBA.ExecuteQuery( SQL );
			if( Ds.Tables.Count == 0 || Ds.Tables[0].Rows.Count == 0 )
				return null;
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From HAcc Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// For Get Data From HAcc Table's Selected Field Base On Condition That You Give. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetWhere(HAccFields Target, CND Con)
	{
		DataSet Ds = new DataSet();
		string SQL = "";
		try
		{
			SQL = "Select * From [HAcc] Where ";
			if(HAccFields.ID == Target )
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
			else if(HAccFields.AccNo == Target )
			{
				SQL += " [AccNo] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _AccNo.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _AccNo.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccNo]");
			}
			else if(HAccFields.AccName == Target )
			{
				SQL += " [AccName] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _AccName.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _AccName.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccName]");
			}
			else if(HAccFields.Line == Target )
			{
				SQL += " [Line] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _Line;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _Line;
				else if(CND.LESS == Con )
					SQL += " < 0" + _Line;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _Line;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _Line;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Line]");
			}
			Ds = DBA.ExecuteQuery( SQL );
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From HAcc Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// Get HAcc Class Objects Array (For Report Use Only). [ Develop By Sajjad ]
	/// </summary>
	/// <param name="dataTable">Data Table Must Contain HAcc's Table Columns Only.</param>
	/// <returns></returns>
	public static HAcc[] GetObjects(DataTable dataTable)
	{
		HAcc[] obj = new HAcc[dataTable.Rows.Count];
		try
		{
			for (int i = 0; i < dataTable.Rows.Count; i++)
			{
			
				obj[i] = new HAcc();
				obj[i].ID = int.Parse(dataTable.Rows[i][HAccFields.ID.ToString()].ToString());
				obj[i].AccNo = dataTable.Rows[i][HAccFields.AccNo.ToString()].ToString();
				obj[i].AccName = dataTable.Rows[i][HAccFields.AccName.ToString()].ToString();
				obj[i].Line = int.Parse(dataTable.Rows[i][HAccFields.Line.ToString()].ToString());
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Error Occure During Creating HAcc Objects Array!\nSystem Exception : " + ex.Message);
		}
		return obj;
	}

	/// <summary>
	/// For Get Data From Multiple HAcc Table's Fields. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetWhereMulti(params HAccFields[] Target)
	{
		DataSet Ds = new DataSet();
		string SQL = "";
		try
		{
			SQL = "Select * From [HAcc] Where ";
			int count=Target.GetLength(0);
			for (int i = 0; i < count; i++)
			{
				if(HAccFields.ID == Target[i] )
				SQL += "[ID] =0" + _ID;
				 else if(HAccFields.AccNo == Target[i] )
				SQL += "[AccNo] =' " + _AccNo.Trim() + "'";
				 else if(HAccFields.AccName == Target[i] )
				SQL += "[AccName] =' " + _AccName.Trim() + "'";
				 else if(HAccFields.Line == Target[i] )
				SQL += "[Line] =0" + _Line;
				else if(HAccFields.AND__ == Target[i] )
					SQL += " AND ";
				else if(HAccFields.OR__ == Target[i] )
					SQL += " OR ";
				}
			Ds = DBA.ExecuteQuery( SQL );
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From HAcc Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// For Get Data From Multiple HAcc Table's Fields Only For String Searching. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetWhereLike(params HAccFields[] Target)
	{
		DataSet Ds = new DataSet();
		string SQL = "";
		try
		{
			SQL = "Select * From [HAcc] Where ";
			int count=Target.GetLength(0);
			for (int i = 0; i < count; i++)
			{
				if(HAccFields.AccNo == Target[i] )
					SQL += "[AccNo] Like ' %" + _AccNo.Trim() + "%'";
				if(HAccFields.AccName == Target[i] )
					SQL += "[AccName] Like ' %" + _AccName.Trim() + "%'";
				if (count - 1 > i)
					SQL += " AND ";
			}
			Ds = DBA.ExecuteQuery( SQL );
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From HAcc Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// For Get Max Value From HAcc Table's Selected Field. [ Developed By Sajjad ]
	/// </summary>
	public int GetMax(HAccFields Target)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			if(HAccFields.ID == Target )
				SQL = "SELECT Max([ID]) AS [Max Value] FROM [HAcc]";
			else if(HAccFields.AccNo == Target )
				SQL = "SELECT Max([AccNo]) AS [Max Value] FROM [HAcc]";
			else if(HAccFields.AccName == Target )
				SQL = "SELECT Max([AccName]) AS [Max Value] FROM [HAcc]";
			else if(HAccFields.Line == Target )
				SQL = "SELECT Max([Line]) AS [Max Value] FROM [HAcc]";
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
	/// For Get Missing Or Next Value From HAcc Table. Field Must Be Numeric And Non-Auto. [ Developed By Sajjad ]
	/// </summary>
	public int GetNext(HAccFields Target)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			if(HAccFields.ID == Target )
				SQL = "SELECT [ID] AS [Next Value] FROM [HAcc]  ORDER BY [ID]";
			else if(HAccFields.AccNo == Target )
				SQL = "SELECT [AccNo] AS [Next Value] FROM [HAcc]  ORDER BY [AccNo]";
			else if(HAccFields.AccName == Target )
				SQL = "SELECT [AccName] AS [Next Value] FROM [HAcc]  ORDER BY [AccName]";
			else if(HAccFields.Line == Target )
				SQL = "SELECT [Line] AS [Next Value] FROM [HAcc]  ORDER BY [Line]";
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
	/// Set All Data Fields Of HAcc Table Against First Field ( Primary Key ). [ Developed By Sajjad ]
	/// </summary>
	public int SetAll()
	{
		int EffectedRows;
		string SQL;
		try
		{
			SQL = "Update [HAcc] Set ";
			SQL += "[AccNo] =' " + _AccNo.Trim() + "'";
			SQL += ",[AccName] =' " + _AccName.Trim() + "'";
			SQL += ",[Line] =0" + _Line;
			SQL += " Where [ID] = " + _ID;
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Update The HAcc Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	/// <summary>
	///"UPDATE [HAcc] SET [Target] = 3.9 WHERE [Source] = 1". [ Developed By Sajjad ]
	/// </summary>
	public int SetWhere(HAccFields Target, HAccFields Source, CND Con)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			SQL = "Update [HAcc] Set ";
			if(HAccFields.ID == Target )
				SQL += "[ID] =0" + _ID;
			 else if(HAccFields.AccNo == Target )
				SQL += "[AccNo] =' " + _AccNo.Trim() + "'";
			 else if(HAccFields.AccName == Target )
				SQL += "[AccName] =' " + _AccName.Trim() + "'";
			 else if(HAccFields.Line == Target )
				SQL += "[Line] =0" + _Line;
			SQL += " Where ";
			if(HAccFields.ID == Source )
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
			else if(HAccFields.AccNo == Source )
			{
				SQL += " [AccNo] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _AccNo.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _AccNo.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccNo]");
			}
			else if(HAccFields.AccName == Source )
			{
				SQL += " [AccName] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _AccName.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _AccName.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccName]");
			}
			else if(HAccFields.Line == Source )
			{
				SQL += " [Line] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _Line;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _Line;
				else if(CND.LESS == Con )
					SQL += " < 0" + _Line;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _Line;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _Line;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Line]");
			}
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Update The HAcc Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	#endregion

	#region Other Methods

	/// <summary>
	/// For Add New Record In HAcc Table. [ Developed By Sajjad ]
	/// </summary>
	public int NewHAcc()
	{
		int EffectedRows;
		string SQL;
		try
		{
			if (_ID == -1)
				_ID = GetMax(HAccFields.ID) + 1;
			SQL = "Insert into [HAcc](";
			SQL += " [ID]";
			SQL += ",[AccNo]";
			SQL += ",[AccName]";
			SQL += ",[Line]";
			SQL += ") values(";
			SQL += "0"+ _ID;
			SQL += ",' "+ _AccNo.Trim() + "'";
			SQL += ",' "+ _AccName.Trim() + "'";
			SQL += ",0"+ _Line;
			SQL += ")";
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Insert New Record In HAcc Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	/// <summary>
	/// For ReSet All Field In HAcc Class Object. [ Developed By Sajjad ]
	/// </summary>
	public void InitilizeVariables()
	{
		_ID = 0;
		_AccNo = "";
		_AccName = "";
		_Line = 0;

	}

	/// <summary>
	/// For Delete Record From HAcc Table It Depend Upon Data In The Selected Field. [ Developed By Sajjad ]
	/// </summary>
	public int DeleteWhere(HAccFields Target, CND Con)
	{
		int EffectedRows = -1;
		string SQL;
		try
		{
			SQL = "Delete From [HAcc] Where ";
			if(HAccFields.ID == Target )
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
			else if(HAccFields.AccNo == Target )
			{
				SQL += " [AccNo] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _AccNo.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _AccNo.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccNo]");
			}
			else if(HAccFields.AccName == Target )
			{
				SQL += " [AccName] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _AccName.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _AccName.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccName]");
			}
			else if(HAccFields.Line == Target )
			{
				SQL += " [Line] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _Line;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _Line;
				else if(CND.LESS == Con )
					SQL += " < 0" + _Line;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _Line;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _Line;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Line]");
			}
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Delete Data From HAcc Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	/// <summary>
	/// For Delete Record From HAcc Table It Depend Upon Data In The Selected Fields. [ Developed By Sajjad ]
	/// </summary>
	public int DeleteWhereMulti(params HAccFields[] Target)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			SQL = "Delete From [HAcc] Where ";
			int count=Target.GetLength(0);
			for (int i = 0; i < count; i++)
			{
				if(HAccFields.ID == Target[i] )
				SQL += "[ID] =0" + _ID;
					else if(HAccFields.AccNo == Target[i] )
				SQL += "[AccNo] =' " + _AccNo.Trim() + "'";
					else if(HAccFields.AccName == Target[i] )
				SQL += "[AccName] =' " + _AccName.Trim() + "'";
					else if(HAccFields.Line == Target[i] )
				SQL += "[Line] =0" + _Line;
				else if(HAccFields.AND__ == Target[i] )
					SQL += " AND ";
				else if(HAccFields.OR__ == Target[i] )
					SQL += " OR ";
			}
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Delete Data From HAcc Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	#endregion

	#endregion

}