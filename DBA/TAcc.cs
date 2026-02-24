using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.IO;

/// <summary>
/// List Of All Fields Of TAcc Table. [ Developed By Sajjad ]
/// </summary>
public enum TAccFields
{

	ID, HAccNo, SAccNo, AccNo, AccName, OpeningBalance, OpeingDate, Line, AND__, OR__
	
}

/// <summary>
/// Class Extract From Table TAcc. [ Developed By Sajjad ]
/// </summary>
partial class TAcc
{

	#region Define Variables

	private int _ID;	//INTEGER(10)
	private string _HAccNo;	//VARCHAR(4)
	private string _SAccNo;	//VARCHAR(4)
	private string _AccNo;	//VARCHAR(4)
	private string _AccName;	//VARCHAR(250)
	private float _OpeningBalance;	//FLOAT(53)
	private DateTime _OpeingDate;	//DATE TIME(23)
	private int _Line;	//INTEGER(10)

	#endregion

	#region Constructors

	public TAcc()
	{

		InitilizeVariables();

	}
	public TAcc(int c_ID)
	{

		#region Assigning Values

		_ID = c_ID;
		DataTable Ds;
		Ds = GetWhere(TAccFields.ID, CND.EQUAL);
		if (Ds == null || Ds.Rows.Count < 1)
			throw new Exception(TAccFields.ID.ToString() + " = " + _ID + "Not Found!");
		InitilizeVariables();
		if (Ds.Rows[0]["ID"] != DBNull.Value)
				_ID = int.Parse(Ds.Rows[0]["ID"].ToString());
		if (Ds.Rows[0]["HAccNo"] != DBNull.Value)
				_HAccNo = Ds.Rows[0]["HAccNo"].ToString().Trim();
		if (Ds.Rows[0]["SAccNo"] != DBNull.Value)
				_SAccNo = Ds.Rows[0]["SAccNo"].ToString().Trim();
		if (Ds.Rows[0]["AccNo"] != DBNull.Value)
				_AccNo = Ds.Rows[0]["AccNo"].ToString().Trim();
		if (Ds.Rows[0]["AccName"] != DBNull.Value)
				_AccName = Ds.Rows[0]["AccName"].ToString().Trim();
		if (Ds.Rows[0]["OpeningBalance"] != DBNull.Value)
				_OpeningBalance = float.Parse(Ds.Rows[0]["OpeningBalance"].ToString());
		if (Ds.Rows[0]["OpeingDate"] != DBNull.Value)
				_OpeingDate = DateTime.Parse(Ds.Rows[0]["OpeingDate"].ToString());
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
	public string HAccNo
	{
		get{ return _HAccNo.Trim(); }
		set{ _HAccNo = value.Trim(); }
	}
	public string SAccNo
	{
		get{ return _SAccNo.Trim(); }
		set{ _SAccNo = value.Trim(); }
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
	public float OpeningBalance
	{
		get{ return _OpeningBalance; }
		set{ _OpeningBalance = value; }
	}
	public DateTime OpeingDate
	{
		get{ return _OpeingDate; }
		set{ _OpeingDate = value; }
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
	/// For Get All From TAcc Table's Selected Field. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetAll()
	{
		DataSet Ds;
		string SQL;
		try
		{
			SQL = "select * from [TAcc]";
			Ds = DBA.ExecuteQuery( SQL );
			if( Ds.Tables.Count == 0 || Ds.Tables[0].Rows.Count == 0 )
				return null;
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From TAcc Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// For Get Data From TAcc Table's Selected Field Base On Condition That You Give. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetWhere(TAccFields Target, CND Con)
	{
		DataSet Ds = new DataSet();
		string SQL = "";
		try
		{
			SQL = "Select * From [TAcc] Where ";
			if(TAccFields.ID == Target )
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
			else if(TAccFields.HAccNo == Target )
			{
				SQL += " [HAccNo] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _HAccNo.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _HAccNo.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [HAccNo]");
			}
			else if(TAccFields.SAccNo == Target )
			{
				SQL += " [SAccNo] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _SAccNo.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _SAccNo.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [SAccNo]");
			}
			else if(TAccFields.AccNo == Target )
			{
				SQL += " [AccNo] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _AccNo.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _AccNo.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccNo]");
			}
			else if(TAccFields.AccName == Target )
			{
				SQL += " [AccName] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _AccName.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _AccName.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccName]");
			}
			else if(TAccFields.OpeningBalance == Target )
			{
				SQL += " [OpeningBalance] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _OpeningBalance;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _OpeningBalance;
				else if(CND.LESS == Con )
					SQL += " < 0" + _OpeningBalance;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _OpeningBalance;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _OpeningBalance;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [OpeningBalance]");
			}
			else if(TAccFields.OpeingDate == Target )
			{
				SQL += " [OpeingDate] ";
				if(CND.EQUAL == Con )
					SQL += "  = '" + _OpeingDate.ToShortDateString() + "'";
				else if(CND.GREATER == Con )
					SQL += "  > '" + _OpeingDate.ToShortDateString() + "'";
				else if(CND.LESS == Con )
					SQL += "  < '" + _OpeingDate.ToShortDateString() + "'";
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += "  >= '" + _OpeingDate.ToShortDateString() + "'";
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += "  <= '" + _OpeingDate.ToShortDateString() + "'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [OpeingDate]");
			}
			else if(TAccFields.Line == Target )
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
			throw new Exception("Can't Get Data From TAcc Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// Get TAcc Class Objects Array (For Report Use Only). [ Develop By Sajjad ]
	/// </summary>
	/// <param name="dataTable">Data Table Must Contain TAcc's Table Columns Only.</param>
	/// <returns></returns>
	public static TAcc[] GetObjects(DataTable dataTable)
	{
		TAcc[] obj = new TAcc[dataTable.Rows.Count];
		try
		{
			for (int i = 0; i < dataTable.Rows.Count; i++)
			{
			
				obj[i] = new TAcc();
				obj[i].ID = int.Parse(dataTable.Rows[i][TAccFields.ID.ToString()].ToString());
				obj[i].HAccNo = dataTable.Rows[i][TAccFields.HAccNo.ToString()].ToString();
				obj[i].SAccNo = dataTable.Rows[i][TAccFields.SAccNo.ToString()].ToString();
				obj[i].AccNo = dataTable.Rows[i][TAccFields.AccNo.ToString()].ToString();
				obj[i].AccName = dataTable.Rows[i][TAccFields.AccName.ToString()].ToString();
				obj[i].OpeningBalance = float.Parse(dataTable.Rows[i][TAccFields.OpeningBalance.ToString()].ToString());
				obj[i].OpeingDate = DateTime.Parse(dataTable.Rows[i][TAccFields.OpeingDate.ToString()].ToString());
				obj[i].Line = int.Parse(dataTable.Rows[i][TAccFields.Line.ToString()].ToString());
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Error Occure During Creating TAcc Objects Array!\nSystem Exception : " + ex.Message);
		}
		return obj;
	}

	/// <summary>
	/// For Get Data From Multiple TAcc Table's Fields. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetWhereMulti(params TAccFields[] Target)
	{
		DataSet Ds = new DataSet();
		string SQL = "";
		try
		{
			SQL = "Select * From [TAcc] Where ";
			int count=Target.GetLength(0);
			for (int i = 0; i < count; i++)
			{
				if(TAccFields.ID == Target[i] )
				SQL += "[ID] =0" + _ID;
				 else if(TAccFields.HAccNo == Target[i] )
				SQL += "[HAccNo] =' " + _HAccNo.Trim() + "'";
				 else if(TAccFields.SAccNo == Target[i] )
				SQL += "[SAccNo] =' " + _SAccNo.Trim() + "'";
				 else if(TAccFields.AccNo == Target[i] )
				SQL += "[AccNo] =' " + _AccNo.Trim() + "'";
				 else if(TAccFields.AccName == Target[i] )
				SQL += "[AccName] =' " + _AccName.Trim() + "'";
				 else if(TAccFields.OpeningBalance == Target[i] )
				SQL += "[OpeningBalance] =0" + _OpeningBalance;
				 else if(TAccFields.OpeingDate == Target[i] )
				SQL += "[OpeingDate] ='" + _OpeingDate.Month + "/" + _OpeingDate.Day + "/" + _OpeingDate.Year + "'";
				 else if(TAccFields.Line == Target[i] )
				SQL += "[Line] =0" + _Line;
				else if(TAccFields.AND__ == Target[i] )
					SQL += " AND ";
				else if(TAccFields.OR__ == Target[i] )
					SQL += " OR ";
				}
			Ds = DBA.ExecuteQuery( SQL );
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From TAcc Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// For Get Data From Multiple TAcc Table's Fields Only For String Searching. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetWhereLike(params TAccFields[] Target)
	{
		DataSet Ds = new DataSet();
		string SQL = "";
		try
		{
			SQL = "Select * From [TAcc] Where ";
			int count=Target.GetLength(0);
			for (int i = 0; i < count; i++)
			{
				if(TAccFields.HAccNo == Target[i] )
					SQL += "[HAccNo] Like ' %" + _HAccNo.Trim() + "%'";
				if(TAccFields.SAccNo == Target[i] )
					SQL += "[SAccNo] Like ' %" + _SAccNo.Trim() + "%'";
				if(TAccFields.AccNo == Target[i] )
					SQL += "[AccNo] Like ' %" + _AccNo.Trim() + "%'";
				if(TAccFields.AccName == Target[i] )
					SQL += "[AccName] Like ' %" + _AccName.Trim() + "%'";
				if (count - 1 > i)
					SQL += " AND ";
			}
			Ds = DBA.ExecuteQuery( SQL );
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From TAcc Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// For Get Max Value From TAcc Table's Selected Field. [ Developed By Sajjad ]
	/// </summary>
	public int GetMax(TAccFields Target)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			if(TAccFields.ID == Target )
				SQL = "SELECT Max([ID]) AS [Max Value] FROM [TAcc]";
			else if(TAccFields.HAccNo == Target )
				SQL = "SELECT Max([HAccNo]) AS [Max Value] FROM [TAcc]";
			else if(TAccFields.SAccNo == Target )
				SQL = "SELECT Max([SAccNo]) AS [Max Value] FROM [TAcc]";
			else if(TAccFields.AccNo == Target )
				SQL = "SELECT Max([AccNo]) AS [Max Value] FROM [TAcc]";
			else if(TAccFields.AccName == Target )
				SQL = "SELECT Max([AccName]) AS [Max Value] FROM [TAcc]";
			else if(TAccFields.OpeningBalance == Target )
				SQL = "SELECT Max([OpeningBalance]) AS [Max Value] FROM [TAcc]";
			else if(TAccFields.OpeingDate == Target )
				SQL = "SELECT Max([OpeingDate]) AS [Max Value] FROM [TAcc]";
			else if(TAccFields.Line == Target )
				SQL = "SELECT Max([Line]) AS [Max Value] FROM [TAcc]";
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
	/// For Get Missing Or Next Value From TAcc Table. Field Must Be Numeric And Non-Auto. [ Developed By Sajjad ]
	/// </summary>
	public int GetNext(TAccFields Target)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			if(TAccFields.ID == Target )
				SQL = "SELECT [ID] AS [Next Value] FROM [TAcc]  ORDER BY [ID]";
			else if(TAccFields.HAccNo == Target )
				SQL = "SELECT [HAccNo] AS [Next Value] FROM [TAcc]  ORDER BY [HAccNo]";
			else if(TAccFields.SAccNo == Target )
				SQL = "SELECT [SAccNo] AS [Next Value] FROM [TAcc]  ORDER BY [SAccNo]";
			else if(TAccFields.AccNo == Target )
				SQL = "SELECT [AccNo] AS [Next Value] FROM [TAcc]  ORDER BY [AccNo]";
			else if(TAccFields.AccName == Target )
				SQL = "SELECT [AccName] AS [Next Value] FROM [TAcc]  ORDER BY [AccName]";
			else if(TAccFields.OpeningBalance == Target )
				SQL = "SELECT [OpeningBalance] AS [Next Value] FROM [TAcc]  ORDER BY [OpeningBalance]";
			else if(TAccFields.OpeingDate == Target )
				SQL = "SELECT [OpeingDate] AS [Next Value] FROM [TAcc]  ORDER BY [OpeingDate]";
			else if(TAccFields.Line == Target )
				SQL = "SELECT [Line] AS [Next Value] FROM [TAcc]  ORDER BY [Line]";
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
	/// Set All Data Fields Of TAcc Table Against First Field ( Primary Key ). [ Developed By Sajjad ]
	/// </summary>
	public int SetAll()
	{
		int EffectedRows;
		string SQL;
		try
		{
			SQL = "Update [TAcc] Set ";
			SQL += "[HAccNo] =' " + _HAccNo.Trim() + "'";
			SQL += ",[SAccNo] =' " + _SAccNo.Trim() + "'";
			SQL += ",[AccNo] =' " + _AccNo.Trim() + "'";
			SQL += ",[AccName] =' " + _AccName.Trim() + "'";
			SQL += ",[OpeningBalance] =0" + _OpeningBalance;
			SQL += ",[OpeingDate] ='" + _OpeingDate.Month + "/" + _OpeingDate.Day + "/" + _OpeingDate.Year + "'";
			SQL += ",[Line] =0" + _Line;
			SQL += " Where [ID] = " + _ID;
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Update The TAcc Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	/// <summary>
	///"UPDATE [TAcc] SET [Target] = 3.9 WHERE [Source] = 1". [ Developed By Sajjad ]
	/// </summary>
	public int SetWhere(TAccFields Target, TAccFields Source, CND Con)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			SQL = "Update [TAcc] Set ";
			if(TAccFields.ID == Target )
				SQL += "[ID] =0" + _ID;
			 else if(TAccFields.HAccNo == Target )
				SQL += "[HAccNo] =' " + _HAccNo.Trim() + "'";
			 else if(TAccFields.SAccNo == Target )
				SQL += "[SAccNo] =' " + _SAccNo.Trim() + "'";
			 else if(TAccFields.AccNo == Target )
				SQL += "[AccNo] =' " + _AccNo.Trim() + "'";
			 else if(TAccFields.AccName == Target )
				SQL += "[AccName] =' " + _AccName.Trim() + "'";
			 else if(TAccFields.OpeningBalance == Target )
				SQL += "[OpeningBalance] =0" + _OpeningBalance;
			 else if(TAccFields.OpeingDate == Target )
				SQL += "[OpeingDate] ='" + _OpeingDate.Month + "/" + _OpeingDate.Day + "/" + _OpeingDate.Year + "'";
			 else if(TAccFields.Line == Target )
				SQL += "[Line] =0" + _Line;
			SQL += " Where ";
			if(TAccFields.ID == Source )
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
			else if(TAccFields.HAccNo == Source )
			{
				SQL += " [HAccNo] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _HAccNo.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _HAccNo.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [HAccNo]");
			}
			else if(TAccFields.SAccNo == Source )
			{
				SQL += " [SAccNo] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _SAccNo.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _SAccNo.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [SAccNo]");
			}
			else if(TAccFields.AccNo == Source )
			{
				SQL += " [AccNo] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _AccNo.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _AccNo.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccNo]");
			}
			else if(TAccFields.AccName == Source )
			{
				SQL += " [AccName] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _AccName.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _AccName.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccName]");
			}
			else if(TAccFields.OpeningBalance == Source )
			{
				SQL += " [OpeningBalance] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _OpeningBalance;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _OpeningBalance;
				else if(CND.LESS == Con )
					SQL += " < 0" + _OpeningBalance;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _OpeningBalance;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _OpeningBalance;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [OpeningBalance]");
			}
			else if(TAccFields.OpeingDate == Target )
			{
				SQL += " [OpeingDate] ";
				if(CND.EQUAL == Con )
					SQL += "  = '" + _OpeingDate.ToShortDateString() + "'";
				else if(CND.GREATER == Con )
					SQL += "  > '" + _OpeingDate.ToShortDateString() + "'";
				else if(CND.LESS == Con )
					SQL += "  < '" + _OpeingDate.ToShortDateString() + "'";
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += "  >= '" + _OpeingDate.ToShortDateString() + "'";
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += "  <= '" + _OpeingDate.ToShortDateString() + "'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [OpeingDate]");
			}
			else if(TAccFields.Line == Source )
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
			throw new Exception("Can't Update The TAcc Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	#endregion

	#region Other Methods

	/// <summary>
	/// For Add New Record In TAcc Table. [ Developed By Sajjad ]
	/// </summary>
	public int NewTAcc()
	{
		int EffectedRows;
		string SQL;
		try
		{
			if (_ID == -1)
				_ID = GetMax(TAccFields.ID) + 1;
			SQL = "Insert into [TAcc](";
			SQL += " [ID]";
			SQL += ",[HAccNo]";
			SQL += ",[SAccNo]";
			SQL += ",[AccNo]";
			SQL += ",[AccName]";
			SQL += ",[OpeningBalance]";
			SQL += ",[OpeingDate]";
			SQL += ",[Line]";
			SQL += ") values(";
			SQL += "0"+ _ID;
			SQL += ",' "+ _HAccNo.Trim() + "'";
			SQL += ",' "+ _SAccNo.Trim() + "'";
			SQL += ",' "+ _AccNo.Trim() + "'";
			SQL += ",' "+ _AccName.Trim() + "'";
			SQL += ",0"+ _OpeningBalance;
			SQL += ",'" + _OpeingDate.Month + "/" + _OpeingDate.Day + "/" + _OpeingDate.Year + "'";
			SQL += ",0"+ _Line;
			SQL += ")";
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Insert New Record In TAcc Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	/// <summary>
	/// For ReSet All Field In TAcc Class Object. [ Developed By Sajjad ]
	/// </summary>
	public void InitilizeVariables()
	{
		_ID = 0;
		_HAccNo = "";
		_SAccNo = "";
		_AccNo = "";
		_AccName = "";
		_OpeningBalance = 0;
		_OpeingDate = DateTime.Now;
		_Line = 0;

	}

	/// <summary>
	/// For Delete Record From TAcc Table It Depend Upon Data In The Selected Field. [ Developed By Sajjad ]
	/// </summary>
	public int DeleteWhere(TAccFields Target, CND Con)
	{
		int EffectedRows = -1;
		string SQL;
		try
		{
			SQL = "Delete From [TAcc] Where ";
			if(TAccFields.ID == Target )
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
			else if(TAccFields.HAccNo == Target )
			{
				SQL += " [HAccNo] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _HAccNo.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _HAccNo.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [HAccNo]");
			}
			else if(TAccFields.SAccNo == Target )
			{
				SQL += " [SAccNo] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _SAccNo.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _SAccNo.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [SAccNo]");
			}
			else if(TAccFields.AccNo == Target )
			{
				SQL += " [AccNo] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _AccNo.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _AccNo.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccNo]");
			}
			else if(TAccFields.AccName == Target )
			{
				SQL += " [AccName] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _AccName.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _AccName.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccName]");
			}
			else if(TAccFields.OpeningBalance == Target )
			{
				SQL += " [OpeningBalance] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _OpeningBalance;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _OpeningBalance;
				else if(CND.LESS == Con )
					SQL += " < 0" + _OpeningBalance;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _OpeningBalance;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _OpeningBalance;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [OpeningBalance]");
			}
			else if(TAccFields.OpeingDate == Target )
			{
				SQL += " [OpeingDate] ";
				if(CND.EQUAL == Con )
					SQL += "  = '" + _OpeingDate.ToShortDateString() + "'";
				else if(CND.GREATER == Con )
					SQL += "  > '" + _OpeingDate.ToShortDateString() + "'";
				else if(CND.LESS == Con )
					SQL += "  < '" + _OpeingDate.ToShortDateString() + "'";
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += "  >= '" + _OpeingDate.ToShortDateString() + "'";
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += "  <= '" + _OpeingDate.ToShortDateString() + "'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [OpeingDate]");
			}
			else if(TAccFields.Line == Target )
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
			throw new Exception("Can't Delete Data From TAcc Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	/// <summary>
	/// For Delete Record From TAcc Table It Depend Upon Data In The Selected Fields. [ Developed By Sajjad ]
	/// </summary>
	public int DeleteWhereMulti(params TAccFields[] Target)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			SQL = "Delete From [TAcc] Where ";
			int count=Target.GetLength(0);
			for (int i = 0; i < count; i++)
			{
				if(TAccFields.ID == Target[i] )
				SQL += "[ID] =0" + _ID;
					else if(TAccFields.HAccNo == Target[i] )
				SQL += "[HAccNo] =' " + _HAccNo.Trim() + "'";
					else if(TAccFields.SAccNo == Target[i] )
				SQL += "[SAccNo] =' " + _SAccNo.Trim() + "'";
					else if(TAccFields.AccNo == Target[i] )
				SQL += "[AccNo] =' " + _AccNo.Trim() + "'";
					else if(TAccFields.AccName == Target[i] )
				SQL += "[AccName] =' " + _AccName.Trim() + "'";
					else if(TAccFields.OpeningBalance == Target[i] )
				SQL += "[OpeningBalance] =0" + _OpeningBalance;
					else if(TAccFields.OpeingDate == Target[i] )
				SQL += "[OpeingDate] ='" + _OpeingDate.Month + "/" + _OpeingDate.Day + "/" + _OpeingDate.Year + "'";
					else if(TAccFields.Line == Target[i] )
				SQL += "[Line] =0" + _Line;
				else if(TAccFields.AND__ == Target[i] )
					SQL += " AND ";
				else if(TAccFields.OR__ == Target[i] )
					SQL += " OR ";
			}
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Delete Data From TAcc Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	#endregion

	#endregion

}