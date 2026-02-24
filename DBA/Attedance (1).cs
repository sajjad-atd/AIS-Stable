using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.IO;

/// <summary>
/// List Of All Fields Of Attedance Table. [ Developed By Sajjad ]
/// </summary>
public enum AttedanceFields
{

	ID, EmployeeCode, IsPresent, OverTime, JobID, CurrentDate, AND__, OR__
	
}

/// <summary>
/// Class Extract From Table Attedance. [ Developed By Sajjad ]
/// </summary>
partial class Attedance
{

	#region Define Variables

	private int _ID;	//INTEGER(10)
	private int _EmployeeCode;	//INTEGER(10)
	private int _IsPresent;	////BIT(1)
	private int _OverTime;	//INTEGER(10)
	private string _JobID;	//VARCHAR(50)
	private DateTime _CurrentDate;	//DATE TIME(23)

	#endregion

	#region Constructors

	public Attedance()
	{

		InitilizeVariables();

	}
	public Attedance(int c_ID)
	{

		#region Assigning Values

		_ID = c_ID;
		DataTable Ds;
		Ds = GetWhere(AttedanceFields.ID, CND.EQUAL);
		if (Ds == null || Ds.Rows.Count < 1)
			throw new Exception(AttedanceFields.ID.ToString() + " = " + _ID + "Not Found!");
		InitilizeVariables();
		if (Ds.Rows[0]["ID"] != DBNull.Value)
				_ID = int.Parse(Ds.Rows[0]["ID"].ToString());
		if (Ds.Rows[0]["EmployeeCode"] != DBNull.Value)
				_EmployeeCode = int.Parse(Ds.Rows[0]["EmployeeCode"].ToString());
		if (Ds.Rows[0]["IsPresent"] != DBNull.Value)
				IsPresent = bool.Parse(Ds.Rows[0]["IsPresent"].ToString());
		if (Ds.Rows[0]["OverTime"] != DBNull.Value)
				_OverTime = int.Parse(Ds.Rows[0]["OverTime"].ToString());
		if (Ds.Rows[0]["JobID"] != DBNull.Value)
				_JobID = Ds.Rows[0]["JobID"].ToString().Trim();
		if (Ds.Rows[0]["CurrentDate"] != DBNull.Value)
				_CurrentDate = DateTime.Parse(Ds.Rows[0]["CurrentDate"].ToString());

		#endregion
	
	}

	#endregion

	#region Properties

	public int ID
	{
		get{ return _ID; }
		set{ _ID = value; }
	 }
	public int EmployeeCode
	{
		get{ return _EmployeeCode; }
		set{ _EmployeeCode = value; }
	 }
	public bool IsPresent
	{
		get{ return ( _IsPresent == 1 )?true:false; }
		set{ _IsPresent =(value)?1:0; }
	}
	public int OverTime
	{
		get{ return _OverTime; }
		set{ _OverTime = value; }
	 }
	public string JobID
	{
		get{ return _JobID.Trim(); }
		set{ _JobID = value.Trim(); }
	}
	public DateTime CurrentDate
	{
		get{ return _CurrentDate; }
		set{ _CurrentDate = value; }
	}


	#endregion

	#region Methods

	#region Get Data Methods


	/// <summary>
	/// For Get All From Attedance Table's Selected Field. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetAll()
	{
		DataSet Ds;
		string SQL;
		try
		{
			SQL = "select * from [Attedance]";
			Ds = DBA.ExecuteQuery( SQL );
			if( Ds.Tables.Count == 0 || Ds.Tables[0].Rows.Count == 0 )
				return null;
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From Attedance Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// For Get Data From Attedance Table's Selected Field Base On Condition That You Give. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetWhere(AttedanceFields Target, CND Con)
	{
		DataSet Ds = new DataSet();
		string SQL = "";
		try
		{
			SQL = "Select * From [Attedance] Where ";
			if(AttedanceFields.ID == Target )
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
			else if(AttedanceFields.EmployeeCode == Target )
			{
				SQL += " [EmployeeCode] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _EmployeeCode;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _EmployeeCode;
				else if(CND.LESS == Con )
					SQL += " < 0" + _EmployeeCode;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _EmployeeCode;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _EmployeeCode;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [EmployeeCode]");
			}
			 else if(AttedanceFields.IsPresent == Target )
				SQL += "[IsPresent] = " + _IsPresent.ToString();
			else if(AttedanceFields.OverTime == Target )
			{
				SQL += " [OverTime] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _OverTime;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _OverTime;
				else if(CND.LESS == Con )
					SQL += " < 0" + _OverTime;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _OverTime;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _OverTime;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [OverTime]");
			}
			else if(AttedanceFields.JobID == Target )
			{
				SQL += " [JobID] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _JobID.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _JobID.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [JobID]");
			}
			else if(AttedanceFields.CurrentDate == Target )
			{
				SQL += " [CurrentDate] ";
				if(CND.EQUAL == Con )
					SQL += "  = '" + _CurrentDate.ToShortDateString() + "'";
				else if(CND.GREATER == Con )
					SQL += "  > '" + _CurrentDate.ToShortDateString() + "'";
				else if(CND.LESS == Con )
					SQL += "  < '" + _CurrentDate.ToShortDateString() + "'";
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += "  >= '" + _CurrentDate.ToShortDateString() + "'";
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += "  <= '" + _CurrentDate.ToShortDateString() + "'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [CurrentDate]");
			}
			Ds = DBA.ExecuteQuery( SQL );
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From Attedance Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// Get Attedance Class Objects Array (For Report Use Only). [ Develop By Sajjad ]
	/// </summary>
	/// <param name="dataTable">Data Table Must Contain Attedance's Table Columns Only.</param>
	/// <returns></returns>
	public static Attedance[] GetObjects(DataTable dataTable)
	{
		Attedance[] obj = new Attedance[dataTable.Rows.Count];
		try
		{
			for (int i = 0; i < dataTable.Rows.Count; i++)
			{
			
				obj[i] = new Attedance();
				obj[i].ID = int.Parse(dataTable.Rows[i][AttedanceFields.ID.ToString()].ToString());
				obj[i].EmployeeCode = int.Parse(dataTable.Rows[i][AttedanceFields.EmployeeCode.ToString()].ToString());
				obj[i].IsPresent = bool.Parse(dataTable.Rows[i][AttedanceFields.IsPresent.ToString()].ToString());
				obj[i].OverTime = int.Parse(dataTable.Rows[i][AttedanceFields.OverTime.ToString()].ToString());
				obj[i].JobID = dataTable.Rows[i][AttedanceFields.JobID.ToString()].ToString();
				obj[i].CurrentDate = DateTime.Parse(dataTable.Rows[i][AttedanceFields.CurrentDate.ToString()].ToString());
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Error Occure During Creating Attedance Objects Array!\nSystem Exception : " + ex.Message);
		}
		return obj;
	}

	/// <summary>
	/// For Get Data From Multiple Attedance Table's Fields. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetWhereMulti(params AttedanceFields[] Target)
	{
		DataSet Ds = new DataSet();
		string SQL = "";
		try
		{
			SQL = "Select * From [Attedance] Where ";
			int count=Target.GetLength(0);
			for (int i = 0; i < count; i++)
			{
				if(AttedanceFields.ID == Target[i] )
				SQL += "[ID] =0" + _ID;
				 else if(AttedanceFields.EmployeeCode == Target[i] )
				SQL += "[EmployeeCode] =0" + _EmployeeCode;
				 else if(AttedanceFields.IsPresent == Target[i] )
				SQL += "[IsPresent] = " + _IsPresent.ToString();
				 else if(AttedanceFields.OverTime == Target[i] )
				SQL += "[OverTime] =0" + _OverTime;
				 else if(AttedanceFields.JobID == Target[i] )
				SQL += "[JobID] =' " + _JobID.Trim() + "'";
				 else if(AttedanceFields.CurrentDate == Target[i] )
				SQL += "[CurrentDate] ='" + _CurrentDate.Month + "/" + _CurrentDate.Day + "/" + _CurrentDate.Year + "'";
				else if(AttedanceFields.AND__ == Target[i] )
					SQL += " AND ";
				else if(AttedanceFields.OR__ == Target[i] )
					SQL += " OR ";
				}
			Ds = DBA.ExecuteQuery( SQL );
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From Attedance Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// For Get Data From Multiple Attedance Table's Fields Only For String Searching. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetWhereLike(params AttedanceFields[] Target)
	{
		DataSet Ds = new DataSet();
		string SQL = "";
		try
		{
			SQL = "Select * From [Attedance] Where ";
			int count=Target.GetLength(0);
			for (int i = 0; i < count; i++)
			{
				if(AttedanceFields.JobID == Target[i] )
					SQL += "[JobID] Like ' %" + _JobID.Trim() + "%'";
				if (count - 1 > i)
					SQL += " AND ";
			}
			Ds = DBA.ExecuteQuery( SQL );
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From Attedance Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// For Get Max Value From Attedance Table's Selected Field. [ Developed By Sajjad ]
	/// </summary>
	public int GetMax(AttedanceFields Target)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			if(AttedanceFields.ID == Target )
				SQL = "SELECT Max([ID]) AS [Max Value] FROM [Attedance]";
			else if(AttedanceFields.EmployeeCode == Target )
				SQL = "SELECT Max([EmployeeCode]) AS [Max Value] FROM [Attedance]";
			else if(AttedanceFields.IsPresent == Target )
				SQL = "SELECT Max([IsPresent]) AS [Max Value] FROM [Attedance]";
			else if(AttedanceFields.OverTime == Target )
				SQL = "SELECT Max([OverTime]) AS [Max Value] FROM [Attedance]";
			else if(AttedanceFields.JobID == Target )
				SQL = "SELECT Max([JobID]) AS [Max Value] FROM [Attedance]";
			else if(AttedanceFields.CurrentDate == Target )
				SQL = "SELECT Max([CurrentDate]) AS [Max Value] FROM [Attedance]";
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
	/// For Get Missing Or Next Value From Attedance Table. Field Must Be Numeric And Non-Auto. [ Developed By Sajjad ]
	/// </summary>
	public int GetNext(AttedanceFields Target)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			if(AttedanceFields.ID == Target )
				SQL = "SELECT [ID] AS [Next Value] FROM [Attedance]  ORDER BY [ID]";
			else if(AttedanceFields.EmployeeCode == Target )
				SQL = "SELECT [EmployeeCode] AS [Next Value] FROM [Attedance]  ORDER BY [EmployeeCode]";
			else if(AttedanceFields.IsPresent == Target )
				SQL = "SELECT [IsPresent] AS [Next Value] FROM [Attedance]  ORDER BY [IsPresent]";
			else if(AttedanceFields.OverTime == Target )
				SQL = "SELECT [OverTime] AS [Next Value] FROM [Attedance]  ORDER BY [OverTime]";
			else if(AttedanceFields.JobID == Target )
				SQL = "SELECT [JobID] AS [Next Value] FROM [Attedance]  ORDER BY [JobID]";
			else if(AttedanceFields.CurrentDate == Target )
				SQL = "SELECT [CurrentDate] AS [Next Value] FROM [Attedance]  ORDER BY [CurrentDate]";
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
	/// Set All Data Fields Of Attedance Table Against First Field ( Primary Key ). [ Developed By Sajjad ]
	/// </summary>
	public int SetAll()
	{
		int EffectedRows;
		string SQL;
		try
		{
			SQL = "Update [Attedance] Set ";
			SQL += "[EmployeeCode] =0" + _EmployeeCode;
			SQL += ",[IsPresent] = " + _IsPresent.ToString();
			SQL += ",[OverTime] =0" + _OverTime;
			SQL += ",[JobID] =' " + _JobID.Trim() + "'";
			SQL += ",[CurrentDate] ='" + _CurrentDate.Month + "/" + _CurrentDate.Day + "/" + _CurrentDate.Year + "'";
			SQL += " Where [ID] = " + _ID;
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Update The Attedance Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	/// <summary>
	///"UPDATE [Attedance] SET [Target] = 3.9 WHERE [Source] = 1". [ Developed By Sajjad ]
	/// </summary>
	public int SetWhere(AttedanceFields Target, AttedanceFields Source, CND Con)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			SQL = "Update [Attedance] Set ";
			if(AttedanceFields.ID == Target )
				SQL += "[ID] =0" + _ID;
			 else if(AttedanceFields.EmployeeCode == Target )
				SQL += "[EmployeeCode] =0" + _EmployeeCode;
			 else if(AttedanceFields.IsPresent == Target )
				SQL += "[IsPresent] = " + _IsPresent.ToString();
			 else if(AttedanceFields.OverTime == Target )
				SQL += "[OverTime] =0" + _OverTime;
			 else if(AttedanceFields.JobID == Target )
				SQL += "[JobID] =' " + _JobID.Trim() + "'";
			 else if(AttedanceFields.CurrentDate == Target )
				SQL += "[CurrentDate] ='" + _CurrentDate.Month + "/" + _CurrentDate.Day + "/" + _CurrentDate.Year + "'";
			SQL += " Where ";
			if(AttedanceFields.ID == Source )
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
			else if(AttedanceFields.EmployeeCode == Source )
			{
				SQL += " [EmployeeCode] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _EmployeeCode;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _EmployeeCode;
				else if(CND.LESS == Con )
					SQL += " < 0" + _EmployeeCode;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _EmployeeCode;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _EmployeeCode;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [EmployeeCode]");
			}
			 else if(AttedanceFields.IsPresent == Source )
				SQL += "[IsPresent] = " + _IsPresent.ToString();
			else if(AttedanceFields.OverTime == Source )
			{
				SQL += " [OverTime] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _OverTime;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _OverTime;
				else if(CND.LESS == Con )
					SQL += " < 0" + _OverTime;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _OverTime;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _OverTime;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [OverTime]");
			}
			else if(AttedanceFields.JobID == Source )
			{
				SQL += " [JobID] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _JobID.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _JobID.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [JobID]");
			}
			else if(AttedanceFields.CurrentDate == Target )
			{
				SQL += " [CurrentDate] ";
				if(CND.EQUAL == Con )
					SQL += "  = '" + _CurrentDate.ToShortDateString() + "'";
				else if(CND.GREATER == Con )
					SQL += "  > '" + _CurrentDate.ToShortDateString() + "'";
				else if(CND.LESS == Con )
					SQL += "  < '" + _CurrentDate.ToShortDateString() + "'";
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += "  >= '" + _CurrentDate.ToShortDateString() + "'";
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += "  <= '" + _CurrentDate.ToShortDateString() + "'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [CurrentDate]");
			}
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Update The Attedance Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	#endregion

	#region Other Methods

	/// <summary>
	/// For Add New Record In Attedance Table. [ Developed By Sajjad ]
	/// </summary>
	public int NewAttedance()
	{
		int EffectedRows;
		string SQL;
		try
		{
			if (_ID == -1)
				_ID = GetMax(AttedanceFields.ID) + 1;
			SQL = "Insert into [Attedance](";
			SQL += " [ID]";
			SQL += ",[EmployeeCode]";
			SQL += ",[IsPresent]";
			SQL += ",[OverTime]";
			SQL += ",[JobID]";
			SQL += ",[CurrentDate]";
			SQL += ") values(";
			SQL += "0"+ _ID;
			SQL += ",0"+ _EmployeeCode;
			SQL += ", "+ _IsPresent;
			SQL += ",0"+ _OverTime;
			SQL += ",' "+ _JobID.Trim() + "'";
			SQL += ",'" + _CurrentDate.Month + "/" + _CurrentDate.Day + "/" + _CurrentDate.Year + "'";
			SQL += ")";
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Insert New Record In Attedance Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	/// <summary>
	/// For ReSet All Field In Attedance Class Object. [ Developed By Sajjad ]
	/// </summary>
	public void InitilizeVariables()
	{
		_ID = 0;
		_EmployeeCode = 0;
		_IsPresent = 0;
		_OverTime = 0;
		_JobID = "";
		_CurrentDate = DateTime.Now;

	}

	/// <summary>
	/// For Delete Record From Attedance Table It Depend Upon Data In The Selected Field. [ Developed By Sajjad ]
	/// </summary>
	public int DeleteWhere(AttedanceFields Target, CND Con)
	{
		int EffectedRows = -1;
		string SQL;
		try
		{
			SQL = "Delete From [Attedance] Where ";
			if(AttedanceFields.ID == Target )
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
			else if(AttedanceFields.EmployeeCode == Target )
			{
				SQL += " [EmployeeCode] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _EmployeeCode;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _EmployeeCode;
				else if(CND.LESS == Con )
					SQL += " < 0" + _EmployeeCode;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _EmployeeCode;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _EmployeeCode;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [EmployeeCode]");
			}
			 else if(AttedanceFields.IsPresent == Target )
				SQL += "[IsPresent] = " + _IsPresent.ToString();
			else if(AttedanceFields.OverTime == Target )
			{
				SQL += " [OverTime] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _OverTime;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _OverTime;
				else if(CND.LESS == Con )
					SQL += " < 0" + _OverTime;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _OverTime;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _OverTime;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [OverTime]");
			}
			else if(AttedanceFields.JobID == Target )
			{
				SQL += " [JobID] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _JobID.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _JobID.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [JobID]");
			}
			else if(AttedanceFields.CurrentDate == Target )
			{
				SQL += " [CurrentDate] ";
				if(CND.EQUAL == Con )
					SQL += "  = '" + _CurrentDate.ToShortDateString() + "'";
				else if(CND.GREATER == Con )
					SQL += "  > '" + _CurrentDate.ToShortDateString() + "'";
				else if(CND.LESS == Con )
					SQL += "  < '" + _CurrentDate.ToShortDateString() + "'";
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += "  >= '" + _CurrentDate.ToShortDateString() + "'";
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += "  <= '" + _CurrentDate.ToShortDateString() + "'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [CurrentDate]");
			}
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Delete Data From Attedance Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	/// <summary>
	/// For Delete Record From Attedance Table It Depend Upon Data In The Selected Fields. [ Developed By Sajjad ]
	/// </summary>
	public int DeleteWhereMulti(params AttedanceFields[] Target)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			SQL = "Delete From [Attedance] Where ";
			int count=Target.GetLength(0);
			for (int i = 0; i < count; i++)
			{
				if(AttedanceFields.ID == Target[i] )
				SQL += "[ID] =0" + _ID;
					else if(AttedanceFields.EmployeeCode == Target[i] )
				SQL += "[EmployeeCode] =0" + _EmployeeCode;
					else if(AttedanceFields.IsPresent == Target[i] )
				SQL += "[IsPresent] = " + _IsPresent.ToString();
					else if(AttedanceFields.OverTime == Target[i] )
				SQL += "[OverTime] =0" + _OverTime;
					else if(AttedanceFields.JobID == Target[i] )
				SQL += "[JobID] =' " + _JobID.Trim() + "'";
					else if(AttedanceFields.CurrentDate == Target[i] )
				SQL += "[CurrentDate] ='" + _CurrentDate.Month + "/" + _CurrentDate.Day + "/" + _CurrentDate.Year + "'";
				else if(AttedanceFields.AND__ == Target[i] )
					SQL += " AND ";
				else if(AttedanceFields.OR__ == Target[i] )
					SQL += " OR ";
			}
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Delete Data From Attedance Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	#endregion

	#endregion

}