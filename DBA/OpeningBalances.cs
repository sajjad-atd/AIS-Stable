using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.IO;

/// <summary>
/// List Of All Fields Of OpeningBalances Table. [ Developed By Sajjad ]
/// </summary>
public enum OpeningBalancesFields
{

	ID, FanincialYearID, HAccNo, SAccNo, AccNo, Balance, AND__, OR__
	
}

/// <summary>
/// Class Extract From Table OpeningBalances. [ Developed By Sajjad ]
/// </summary>
partial class OpeningBalances
{

	#region Define Variables

	private int _ID;	//INTEGER(10)
	private int _FanincialYearID;	//INTEGER(10)
	private string _HAccNo;	//VARCHAR(4)
	private string _SAccNo;	//VARCHAR(4)
	private string _AccNo;	//VARCHAR(4)
	private float _Balance;	//FLOAT(53)

	#endregion

	#region Constructors

	public OpeningBalances()
	{

		InitilizeVariables();

	}
	public OpeningBalances(int c_ID)
	{

		#region Assigning Values

		_ID = c_ID;
		DataTable Ds;
		Ds = GetWhere(OpeningBalancesFields.ID, CND.EQUAL);
		if (Ds == null || Ds.Rows.Count < 1)
			throw new Exception(OpeningBalancesFields.ID.ToString() + " = " + _ID + "Not Found!");
		InitilizeVariables();
		if (Ds.Rows[0]["ID"] != DBNull.Value)
				_ID = int.Parse(Ds.Rows[0]["ID"].ToString());
		if (Ds.Rows[0]["FanincialYearID"] != DBNull.Value)
				_FanincialYearID = int.Parse(Ds.Rows[0]["FanincialYearID"].ToString());
		if (Ds.Rows[0]["HAccNo"] != DBNull.Value)
				_HAccNo = Ds.Rows[0]["HAccNo"].ToString().Trim();
		if (Ds.Rows[0]["SAccNo"] != DBNull.Value)
				_SAccNo = Ds.Rows[0]["SAccNo"].ToString().Trim();
		if (Ds.Rows[0]["AccNo"] != DBNull.Value)
				_AccNo = Ds.Rows[0]["AccNo"].ToString().Trim();
		if (Ds.Rows[0]["Balance"] != DBNull.Value)
				_Balance = float.Parse(Ds.Rows[0]["Balance"].ToString());

		#endregion
	
	}

	#endregion

	#region Properties

	public int ID
	{
		get{ return _ID; }
		set{ _ID = value; }
	 }
	public int FanincialYearID
	{
		get{ return _FanincialYearID; }
		set{ _FanincialYearID = value; }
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
	public float Balance
	{
		get{ return _Balance; }
		set{ _Balance = value; }
	}


	#endregion

	#region Methods

	#region Get Data Methods


	/// <summary>
	/// For Get All From OpeningBalances Table's Selected Field. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetAll()
	{
		DataSet Ds;
		string SQL;
		try
		{
			SQL = "select * from [OpeningBalances]";
			Ds = DBA.ExecuteQuery( SQL );
			if( Ds.Tables.Count == 0 || Ds.Tables[0].Rows.Count == 0 )
				return null;
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From OpeningBalances Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// For Get Data From OpeningBalances Table's Selected Field Base On Condition That You Give. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetWhere(OpeningBalancesFields Target, CND Con)
	{
		DataSet Ds = new DataSet();
		string SQL = "";
		try
		{
			SQL = "Select * From [OpeningBalances] Where ";
			if(OpeningBalancesFields.ID == Target )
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
			else if(OpeningBalancesFields.FanincialYearID == Target )
			{
				SQL += " [FanincialYearID] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _FanincialYearID;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _FanincialYearID;
				else if(CND.LESS == Con )
					SQL += " < 0" + _FanincialYearID;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _FanincialYearID;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _FanincialYearID;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [FanincialYearID]");
			}
			else if(OpeningBalancesFields.HAccNo == Target )
			{
				SQL += " [HAccNo] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _HAccNo.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _HAccNo.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [HAccNo]");
			}
			else if(OpeningBalancesFields.SAccNo == Target )
			{
				SQL += " [SAccNo] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _SAccNo.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _SAccNo.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [SAccNo]");
			}
			else if(OpeningBalancesFields.AccNo == Target )
			{
				SQL += " [AccNo] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _AccNo.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _AccNo.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccNo]");
			}
			else if(OpeningBalancesFields.Balance == Target )
			{
				SQL += " [Balance] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _Balance;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _Balance;
				else if(CND.LESS == Con )
					SQL += " < 0" + _Balance;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _Balance;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _Balance;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Balance]");
			}
			Ds = DBA.ExecuteQuery( SQL );
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From OpeningBalances Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// Get OpeningBalances Class Objects Array (For Report Use Only). [ Develop By Sajjad ]
	/// </summary>
	/// <param name="dataTable">Data Table Must Contain OpeningBalances's Table Columns Only.</param>
	/// <returns></returns>
	public static OpeningBalances[] GetObjects(DataTable dataTable)
	{
		OpeningBalances[] obj = new OpeningBalances[dataTable.Rows.Count];
		try
		{
			for (int i = 0; i < dataTable.Rows.Count; i++)
			{
			
				obj[i] = new OpeningBalances();
				obj[i].ID = int.Parse(dataTable.Rows[i][OpeningBalancesFields.ID.ToString()].ToString());
				obj[i].FanincialYearID = int.Parse(dataTable.Rows[i][OpeningBalancesFields.FanincialYearID.ToString()].ToString());
				obj[i].HAccNo = dataTable.Rows[i][OpeningBalancesFields.HAccNo.ToString()].ToString();
				obj[i].SAccNo = dataTable.Rows[i][OpeningBalancesFields.SAccNo.ToString()].ToString();
				obj[i].AccNo = dataTable.Rows[i][OpeningBalancesFields.AccNo.ToString()].ToString();
				obj[i].Balance = float.Parse(dataTable.Rows[i][OpeningBalancesFields.Balance.ToString()].ToString());
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Error Occure During Creating OpeningBalances Objects Array!\nSystem Exception : " + ex.Message);
		}
		return obj;
	}

	/// <summary>
	/// For Get Data From Multiple OpeningBalances Table's Fields. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetWhereMulti(params OpeningBalancesFields[] Target)
	{
		DataSet Ds = new DataSet();
		string SQL = "";
		try
		{
			SQL = "Select * From [OpeningBalances] Where ";
			int count=Target.GetLength(0);
			for (int i = 0; i < count; i++)
			{
				if(OpeningBalancesFields.ID == Target[i] )
				SQL += "[ID] =0" + _ID;
				 else if(OpeningBalancesFields.FanincialYearID == Target[i] )
				SQL += "[FanincialYearID] =0" + _FanincialYearID;
				 else if(OpeningBalancesFields.HAccNo == Target[i] )
				SQL += "[HAccNo] =' " + _HAccNo.Trim() + "'";
				 else if(OpeningBalancesFields.SAccNo == Target[i] )
				SQL += "[SAccNo] =' " + _SAccNo.Trim() + "'";
				 else if(OpeningBalancesFields.AccNo == Target[i] )
				SQL += "[AccNo] =' " + _AccNo.Trim() + "'";
				 else if(OpeningBalancesFields.Balance == Target[i] )
				SQL += "[Balance] =0" + _Balance;
				else if(OpeningBalancesFields.AND__ == Target[i] )
					SQL += " AND ";
				else if(OpeningBalancesFields.OR__ == Target[i] )
					SQL += " OR ";
				}
			Ds = DBA.ExecuteQuery( SQL );
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From OpeningBalances Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// For Get Data From Multiple OpeningBalances Table's Fields Only For String Searching. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetWhereLike(params OpeningBalancesFields[] Target)
	{
		DataSet Ds = new DataSet();
		string SQL = "";
		try
		{
			SQL = "Select * From [OpeningBalances] Where ";
			int count=Target.GetLength(0);
			for (int i = 0; i < count; i++)
			{
				if(OpeningBalancesFields.HAccNo == Target[i] )
					SQL += "[HAccNo] Like ' %" + _HAccNo.Trim() + "%'";
				if(OpeningBalancesFields.SAccNo == Target[i] )
					SQL += "[SAccNo] Like ' %" + _SAccNo.Trim() + "%'";
				if(OpeningBalancesFields.AccNo == Target[i] )
					SQL += "[AccNo] Like ' %" + _AccNo.Trim() + "%'";
				if (count - 1 > i)
					SQL += " AND ";
			}
			Ds = DBA.ExecuteQuery( SQL );
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From OpeningBalances Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// For Get Max Value From OpeningBalances Table's Selected Field. [ Developed By Sajjad ]
	/// </summary>
	public int GetMax(OpeningBalancesFields Target)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			if(OpeningBalancesFields.ID == Target )
				SQL = "SELECT Max([ID]) AS [Max Value] FROM [OpeningBalances]";
			else if(OpeningBalancesFields.FanincialYearID == Target )
				SQL = "SELECT Max([FanincialYearID]) AS [Max Value] FROM [OpeningBalances]";
			else if(OpeningBalancesFields.HAccNo == Target )
				SQL = "SELECT Max([HAccNo]) AS [Max Value] FROM [OpeningBalances]";
			else if(OpeningBalancesFields.SAccNo == Target )
				SQL = "SELECT Max([SAccNo]) AS [Max Value] FROM [OpeningBalances]";
			else if(OpeningBalancesFields.AccNo == Target )
				SQL = "SELECT Max([AccNo]) AS [Max Value] FROM [OpeningBalances]";
			else if(OpeningBalancesFields.Balance == Target )
				SQL = "SELECT Max([Balance]) AS [Max Value] FROM [OpeningBalances]";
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
	/// For Get Missing Or Next Value From OpeningBalances Table. Field Must Be Numeric And Non-Auto. [ Developed By Sajjad ]
	/// </summary>
	public int GetNext(OpeningBalancesFields Target)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			if(OpeningBalancesFields.ID == Target )
				SQL = "SELECT [ID] AS [Next Value] FROM [OpeningBalances]  ORDER BY [ID]";
			else if(OpeningBalancesFields.FanincialYearID == Target )
				SQL = "SELECT [FanincialYearID] AS [Next Value] FROM [OpeningBalances]  ORDER BY [FanincialYearID]";
			else if(OpeningBalancesFields.HAccNo == Target )
				SQL = "SELECT [HAccNo] AS [Next Value] FROM [OpeningBalances]  ORDER BY [HAccNo]";
			else if(OpeningBalancesFields.SAccNo == Target )
				SQL = "SELECT [SAccNo] AS [Next Value] FROM [OpeningBalances]  ORDER BY [SAccNo]";
			else if(OpeningBalancesFields.AccNo == Target )
				SQL = "SELECT [AccNo] AS [Next Value] FROM [OpeningBalances]  ORDER BY [AccNo]";
			else if(OpeningBalancesFields.Balance == Target )
				SQL = "SELECT [Balance] AS [Next Value] FROM [OpeningBalances]  ORDER BY [Balance]";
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
	/// Set All Data Fields Of OpeningBalances Table Against First Field ( Primary Key ). [ Developed By Sajjad ]
	/// </summary>
	public int SetAll()
	{
		int EffectedRows;
		string SQL;
		try
		{
			SQL = "Update [OpeningBalances] Set ";
			SQL += "[FanincialYearID] =0" + _FanincialYearID;
			SQL += ",[HAccNo] =' " + _HAccNo.Trim() + "'";
			SQL += ",[SAccNo] =' " + _SAccNo.Trim() + "'";
			SQL += ",[AccNo] =' " + _AccNo.Trim() + "'";
			SQL += ",[Balance] =0" + _Balance;
			SQL += " Where [ID] = " + _ID;
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Update The OpeningBalances Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	/// <summary>
	///"UPDATE [OpeningBalances] SET [Target] = 3.9 WHERE [Source] = 1". [ Developed By Sajjad ]
	/// </summary>
	public int SetWhere(OpeningBalancesFields Target, OpeningBalancesFields Source, CND Con)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			SQL = "Update [OpeningBalances] Set ";
			if(OpeningBalancesFields.ID == Target )
				SQL += "[ID] =0" + _ID;
			 else if(OpeningBalancesFields.FanincialYearID == Target )
				SQL += "[FanincialYearID] =0" + _FanincialYearID;
			 else if(OpeningBalancesFields.HAccNo == Target )
				SQL += "[HAccNo] =' " + _HAccNo.Trim() + "'";
			 else if(OpeningBalancesFields.SAccNo == Target )
				SQL += "[SAccNo] =' " + _SAccNo.Trim() + "'";
			 else if(OpeningBalancesFields.AccNo == Target )
				SQL += "[AccNo] =' " + _AccNo.Trim() + "'";
			 else if(OpeningBalancesFields.Balance == Target )
				SQL += "[Balance] =0" + _Balance;
			SQL += " Where ";
			if(OpeningBalancesFields.ID == Source )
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
			else if(OpeningBalancesFields.FanincialYearID == Source )
			{
				SQL += " [FanincialYearID] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _FanincialYearID;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _FanincialYearID;
				else if(CND.LESS == Con )
					SQL += " < 0" + _FanincialYearID;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _FanincialYearID;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _FanincialYearID;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [FanincialYearID]");
			}
			else if(OpeningBalancesFields.HAccNo == Source )
			{
				SQL += " [HAccNo] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _HAccNo.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _HAccNo.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [HAccNo]");
			}
			else if(OpeningBalancesFields.SAccNo == Source )
			{
				SQL += " [SAccNo] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _SAccNo.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _SAccNo.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [SAccNo]");
			}
			else if(OpeningBalancesFields.AccNo == Source )
			{
				SQL += " [AccNo] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _AccNo.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _AccNo.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccNo]");
			}
			else if(OpeningBalancesFields.Balance == Source )
			{
				SQL += " [Balance] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _Balance;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _Balance;
				else if(CND.LESS == Con )
					SQL += " < 0" + _Balance;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _Balance;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _Balance;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Balance]");
			}
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Update The OpeningBalances Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	#endregion

	#region Other Methods

	/// <summary>
	/// For Add New Record In OpeningBalances Table. [ Developed By Sajjad ]
	/// </summary>
	public int NewOpeningBalances()
	{
		int EffectedRows;
		string SQL;
		try
		{
			if (_ID == -1)
				_ID = GetMax(OpeningBalancesFields.ID) + 1;
			SQL = "Insert into [OpeningBalances](";
			SQL += " [ID]";
			SQL += ",[FanincialYearID]";
			SQL += ",[HAccNo]";
			SQL += ",[SAccNo]";
			SQL += ",[AccNo]";
			SQL += ",[Balance]";
			SQL += ") values(";
			SQL += "0"+ _ID;
			SQL += ",0"+ _FanincialYearID;
			SQL += ",' "+ _HAccNo.Trim() + "'";
			SQL += ",' "+ _SAccNo.Trim() + "'";
			SQL += ",' "+ _AccNo.Trim() + "'";
			SQL += ",0"+ _Balance;
			SQL += ")";
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Insert New Record In OpeningBalances Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	/// <summary>
	/// For ReSet All Field In OpeningBalances Class Object. [ Developed By Sajjad ]
	/// </summary>
	public void InitilizeVariables()
	{
		_ID = 0;
		_FanincialYearID = 0;
		_HAccNo = "";
		_SAccNo = "";
		_AccNo = "";
		_Balance = 0;

	}

	/// <summary>
	/// For Delete Record From OpeningBalances Table It Depend Upon Data In The Selected Field. [ Developed By Sajjad ]
	/// </summary>
	public int DeleteWhere(OpeningBalancesFields Target, CND Con)
	{
		int EffectedRows = -1;
		string SQL;
		try
		{
			SQL = "Delete From [OpeningBalances] Where ";
			if(OpeningBalancesFields.ID == Target )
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
			else if(OpeningBalancesFields.FanincialYearID == Target )
			{
				SQL += " [FanincialYearID] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _FanincialYearID;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _FanincialYearID;
				else if(CND.LESS == Con )
					SQL += " < 0" + _FanincialYearID;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _FanincialYearID;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _FanincialYearID;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [FanincialYearID]");
			}
			else if(OpeningBalancesFields.HAccNo == Target )
			{
				SQL += " [HAccNo] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _HAccNo.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _HAccNo.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [HAccNo]");
			}
			else if(OpeningBalancesFields.SAccNo == Target )
			{
				SQL += " [SAccNo] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _SAccNo.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _SAccNo.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [SAccNo]");
			}
			else if(OpeningBalancesFields.AccNo == Target )
			{
				SQL += " [AccNo] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _AccNo.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _AccNo.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccNo]");
			}
			else if(OpeningBalancesFields.Balance == Target )
			{
				SQL += " [Balance] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _Balance;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _Balance;
				else if(CND.LESS == Con )
					SQL += " < 0" + _Balance;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _Balance;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _Balance;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Balance]");
			}
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Delete Data From OpeningBalances Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	/// <summary>
	/// For Delete Record From OpeningBalances Table It Depend Upon Data In The Selected Fields. [ Developed By Sajjad ]
	/// </summary>
	public int DeleteWhereMulti(params OpeningBalancesFields[] Target)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			SQL = "Delete From [OpeningBalances] Where ";
			int count=Target.GetLength(0);
			for (int i = 0; i < count; i++)
			{
				if(OpeningBalancesFields.ID == Target[i] )
				SQL += "[ID] =0" + _ID;
					else if(OpeningBalancesFields.FanincialYearID == Target[i] )
				SQL += "[FanincialYearID] =0" + _FanincialYearID;
					else if(OpeningBalancesFields.HAccNo == Target[i] )
				SQL += "[HAccNo] =' " + _HAccNo.Trim() + "'";
					else if(OpeningBalancesFields.SAccNo == Target[i] )
				SQL += "[SAccNo] =' " + _SAccNo.Trim() + "'";
					else if(OpeningBalancesFields.AccNo == Target[i] )
				SQL += "[AccNo] =' " + _AccNo.Trim() + "'";
					else if(OpeningBalancesFields.Balance == Target[i] )
				SQL += "[Balance] =0" + _Balance;
				else if(OpeningBalancesFields.AND__ == Target[i] )
					SQL += " AND ";
				else if(OpeningBalancesFields.OR__ == Target[i] )
					SQL += " OR ";
			}
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Delete Data From OpeningBalances Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	#endregion

	#endregion

}