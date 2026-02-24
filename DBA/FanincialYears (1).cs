using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.IO;

/// <summary>
/// List Of All Fields Of FanincialYears Table. [ Developed By Sajjad ]
/// </summary>
public enum FanincialYearsFields
{

	ID, StartYear, EndYear, Active, Description, AND__, OR__
	
}

/// <summary>
/// Class Extract From Table FanincialYears. [ Developed By Sajjad ]
/// </summary>
partial class FanincialYears
{

	#region Define Variables

	private int _ID;	//INTEGER(10)
	private DateTime _StartYear;	//DATE TIME(23)
	private DateTime _EndYear;	//DATE TIME(23)
	private int _Active;	////BIT(1)
	private string _Description;	//VARCHAR(250)

	#endregion

	#region Constructors

	public FanincialYears()
	{

		InitilizeVariables();

	}
	public FanincialYears(int c_ID)
	{

		#region Assigning Values

		_ID = c_ID;
		DataTable Ds;
		Ds = GetWhere(FanincialYearsFields.ID, CND.EQUAL);
		if (Ds == null || Ds.Rows.Count < 1)
			throw new Exception(FanincialYearsFields.ID.ToString() + " = " + _ID + "Not Found!");
		InitilizeVariables();
		if (Ds.Rows[0]["ID"] != DBNull.Value)
				_ID = int.Parse(Ds.Rows[0]["ID"].ToString());
		if (Ds.Rows[0]["StartYear"] != DBNull.Value)
				_StartYear = DateTime.Parse(Ds.Rows[0]["StartYear"].ToString());
		if (Ds.Rows[0]["EndYear"] != DBNull.Value)
				_EndYear = DateTime.Parse(Ds.Rows[0]["EndYear"].ToString());
		if (Ds.Rows[0]["Active"] != DBNull.Value)
				Active = bool.Parse(Ds.Rows[0]["Active"].ToString());
		if (Ds.Rows[0]["Description"] != DBNull.Value)
				_Description = Ds.Rows[0]["Description"].ToString().Trim();

		#endregion
	
	}

	#endregion

	#region Properties

	public int ID
	{
		get{ return _ID; }
		set{ _ID = value; }
	 }
	public DateTime StartYear
	{
		get{ return _StartYear; }
		set{ _StartYear = value; }
	}
	public DateTime EndYear
	{
		get{ return _EndYear; }
		set{ _EndYear = value; }
	}
	public bool Active
	{
		get{ return ( _Active == 1 )?true:false; }
		set{ _Active =(value)?1:0; }
	}
	public string Description
	{
		get{ return _Description.Trim(); }
		set{ _Description = value.Trim(); }
	}


	#endregion

	#region Methods

	#region Get Data Methods


	/// <summary>
	/// For Get All From FanincialYears Table's Selected Field. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetAll()
	{
		DataSet Ds;
		string SQL;
		try
		{
			SQL = "select * from [FanincialYears]";
			Ds = DBA.ExecuteQuery( SQL );
			if( Ds.Tables.Count == 0 || Ds.Tables[0].Rows.Count == 0 )
				return null;
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From FanincialYears Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// For Get Data From FanincialYears Table's Selected Field Base On Condition That You Give. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetWhere(FanincialYearsFields Target, CND Con)
	{
		DataSet Ds = new DataSet();
		string SQL = "";
		try
		{
			SQL = "Select * From [FanincialYears] Where ";
			if(FanincialYearsFields.ID == Target )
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
			else if(FanincialYearsFields.StartYear == Target )
			{
				SQL += " [StartYear] ";
				if(CND.EQUAL == Con )
					SQL += "  = '" + _StartYear.ToShortDateString() + "'";
				else if(CND.GREATER == Con )
					SQL += "  > '" + _StartYear.ToShortDateString() + "'";
				else if(CND.LESS == Con )
					SQL += "  < '" + _StartYear.ToShortDateString() + "'";
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += "  >= '" + _StartYear.ToShortDateString() + "'";
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += "  <= '" + _StartYear.ToShortDateString() + "'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [StartYear]");
			}
			else if(FanincialYearsFields.EndYear == Target )
			{
				SQL += " [EndYear] ";
				if(CND.EQUAL == Con )
					SQL += "  = '" + _EndYear.ToShortDateString() + "'";
				else if(CND.GREATER == Con )
					SQL += "  > '" + _EndYear.ToShortDateString() + "'";
				else if(CND.LESS == Con )
					SQL += "  < '" + _EndYear.ToShortDateString() + "'";
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += "  >= '" + _EndYear.ToShortDateString() + "'";
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += "  <= '" + _EndYear.ToShortDateString() + "'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [EndYear]");
			}
			 else if(FanincialYearsFields.Active == Target )
				SQL += "[Active] = " + _Active.ToString();
			else if(FanincialYearsFields.Description == Target )
			{
				SQL += " [Description] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _Description.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _Description.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Description]");
			}
			Ds = DBA.ExecuteQuery( SQL );
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From FanincialYears Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// Get FanincialYears Class Objects Array (For Report Use Only). [ Develop By Sajjad ]
	/// </summary>
	/// <param name="dataTable">Data Table Must Contain FanincialYears's Table Columns Only.</param>
	/// <returns></returns>
	public static FanincialYears[] GetObjects(DataTable dataTable)
	{
		FanincialYears[] obj = new FanincialYears[dataTable.Rows.Count];
		try
		{
			for (int i = 0; i < dataTable.Rows.Count; i++)
			{
			
				obj[i] = new FanincialYears();
				obj[i].ID = int.Parse(dataTable.Rows[i][FanincialYearsFields.ID.ToString()].ToString());
				obj[i].StartYear = DateTime.Parse(dataTable.Rows[i][FanincialYearsFields.StartYear.ToString()].ToString());
				obj[i].EndYear = DateTime.Parse(dataTable.Rows[i][FanincialYearsFields.EndYear.ToString()].ToString());
				obj[i].Active = bool.Parse(dataTable.Rows[i][FanincialYearsFields.Active.ToString()].ToString());
				obj[i].Description = dataTable.Rows[i][FanincialYearsFields.Description.ToString()].ToString();
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Error Occure During Creating FanincialYears Objects Array!\nSystem Exception : " + ex.Message);
		}
		return obj;
	}

	/// <summary>
	/// For Get Data From Multiple FanincialYears Table's Fields. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetWhereMulti(params FanincialYearsFields[] Target)
	{
		DataSet Ds = new DataSet();
		string SQL = "";
		try
		{
			SQL = "Select * From [FanincialYears] Where ";
			int count=Target.GetLength(0);
			for (int i = 0; i < count; i++)
			{
				if(FanincialYearsFields.ID == Target[i] )
				SQL += "[ID] =0" + _ID;
				 else if(FanincialYearsFields.StartYear == Target[i] )
				SQL += "[StartYear] ='" + _StartYear.Month + "/" + _StartYear.Day + "/" + _StartYear.Year + "'";
				 else if(FanincialYearsFields.EndYear == Target[i] )
				SQL += "[EndYear] ='" + _EndYear.Month + "/" + _EndYear.Day + "/" + _EndYear.Year + "'";
				 else if(FanincialYearsFields.Active == Target[i] )
				SQL += "[Active] = " + _Active.ToString();
				 else if(FanincialYearsFields.Description == Target[i] )
				SQL += "[Description] =' " + _Description.Trim() + "'";
				else if(FanincialYearsFields.AND__ == Target[i] )
					SQL += " AND ";
				else if(FanincialYearsFields.OR__ == Target[i] )
					SQL += " OR ";
				}
			Ds = DBA.ExecuteQuery( SQL );
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From FanincialYears Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// For Get Data From Multiple FanincialYears Table's Fields Only For String Searching. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetWhereLike(params FanincialYearsFields[] Target)
	{
		DataSet Ds = new DataSet();
		string SQL = "";
		try
		{
			SQL = "Select * From [FanincialYears] Where ";
			int count=Target.GetLength(0);
			for (int i = 0; i < count; i++)
			{
				if(FanincialYearsFields.Description == Target[i] )
					SQL += "[Description] Like ' %" + _Description.Trim() + "%'";
				if (count - 1 > i)
					SQL += " AND ";
			}
			Ds = DBA.ExecuteQuery( SQL );
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From FanincialYears Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// For Get Max Value From FanincialYears Table's Selected Field. [ Developed By Sajjad ]
	/// </summary>
	public int GetMax(FanincialYearsFields Target)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			if(FanincialYearsFields.ID == Target )
				SQL = "SELECT Max([ID]) AS [Max Value] FROM [FanincialYears]";
			else if(FanincialYearsFields.StartYear == Target )
				SQL = "SELECT Max([StartYear]) AS [Max Value] FROM [FanincialYears]";
			else if(FanincialYearsFields.EndYear == Target )
				SQL = "SELECT Max([EndYear]) AS [Max Value] FROM [FanincialYears]";
			else if(FanincialYearsFields.Active == Target )
				SQL = "SELECT Max([Active]) AS [Max Value] FROM [FanincialYears]";
			else if(FanincialYearsFields.Description == Target )
				SQL = "SELECT Max([Description]) AS [Max Value] FROM [FanincialYears]";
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
	/// For Get Missing Or Next Value From FanincialYears Table. Field Must Be Numeric And Non-Auto. [ Developed By Sajjad ]
	/// </summary>
	public int GetNext(FanincialYearsFields Target)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			if(FanincialYearsFields.ID == Target )
				SQL = "SELECT [ID] AS [Next Value] FROM [FanincialYears]  ORDER BY [ID]";
			else if(FanincialYearsFields.StartYear == Target )
				SQL = "SELECT [StartYear] AS [Next Value] FROM [FanincialYears]  ORDER BY [StartYear]";
			else if(FanincialYearsFields.EndYear == Target )
				SQL = "SELECT [EndYear] AS [Next Value] FROM [FanincialYears]  ORDER BY [EndYear]";
			else if(FanincialYearsFields.Active == Target )
				SQL = "SELECT [Active] AS [Next Value] FROM [FanincialYears]  ORDER BY [Active]";
			else if(FanincialYearsFields.Description == Target )
				SQL = "SELECT [Description] AS [Next Value] FROM [FanincialYears]  ORDER BY [Description]";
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
	/// Set All Data Fields Of FanincialYears Table Against First Field ( Primary Key ). [ Developed By Sajjad ]
	/// </summary>
	public int SetAll()
	{
		int EffectedRows;
		string SQL;
		try
		{
			SQL = "Update [FanincialYears] Set ";
			SQL += "[StartYear] ='" + _StartYear.Month + "/" + _StartYear.Day + "/" + _StartYear.Year + "'";
			SQL += ",[EndYear] ='" + _EndYear.Month + "/" + _EndYear.Day + "/" + _EndYear.Year + "'";
			SQL += ",[Active] = " + _Active.ToString();
			SQL += ",[Description] =' " + _Description.Trim() + "'";
			SQL += " Where [ID] = " + _ID;
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Update The FanincialYears Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	/// <summary>
	///"UPDATE [FanincialYears] SET [Target] = 3.9 WHERE [Source] = 1". [ Developed By Sajjad ]
	/// </summary>
	public int SetWhere(FanincialYearsFields Target, FanincialYearsFields Source, CND Con)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			SQL = "Update [FanincialYears] Set ";
			if(FanincialYearsFields.ID == Target )
				SQL += "[ID] =0" + _ID;
			 else if(FanincialYearsFields.StartYear == Target )
				SQL += "[StartYear] ='" + _StartYear.Month + "/" + _StartYear.Day + "/" + _StartYear.Year + "'";
			 else if(FanincialYearsFields.EndYear == Target )
				SQL += "[EndYear] ='" + _EndYear.Month + "/" + _EndYear.Day + "/" + _EndYear.Year + "'";
			 else if(FanincialYearsFields.Active == Target )
				SQL += "[Active] = " + _Active.ToString();
			 else if(FanincialYearsFields.Description == Target )
				SQL += "[Description] =' " + _Description.Trim() + "'";
			SQL += " Where ";
			if(FanincialYearsFields.ID == Source )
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
			else if(FanincialYearsFields.StartYear == Target )
			{
				SQL += " [StartYear] ";
				if(CND.EQUAL == Con )
					SQL += "  = '" + _StartYear.ToShortDateString() + "'";
				else if(CND.GREATER == Con )
					SQL += "  > '" + _StartYear.ToShortDateString() + "'";
				else if(CND.LESS == Con )
					SQL += "  < '" + _StartYear.ToShortDateString() + "'";
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += "  >= '" + _StartYear.ToShortDateString() + "'";
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += "  <= '" + _StartYear.ToShortDateString() + "'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [StartYear]");
			}
			else if(FanincialYearsFields.EndYear == Target )
			{
				SQL += " [EndYear] ";
				if(CND.EQUAL == Con )
					SQL += "  = '" + _EndYear.ToShortDateString() + "'";
				else if(CND.GREATER == Con )
					SQL += "  > '" + _EndYear.ToShortDateString() + "'";
				else if(CND.LESS == Con )
					SQL += "  < '" + _EndYear.ToShortDateString() + "'";
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += "  >= '" + _EndYear.ToShortDateString() + "'";
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += "  <= '" + _EndYear.ToShortDateString() + "'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [EndYear]");
			}
			 else if(FanincialYearsFields.Active == Source )
				SQL += "[Active] = " + _Active.ToString();
			else if(FanincialYearsFields.Description == Source )
			{
				SQL += " [Description] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _Description.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _Description.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Description]");
			}
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Update The FanincialYears Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	#endregion

	#region Other Methods

	/// <summary>
	/// For Add New Record In FanincialYears Table. [ Developed By Sajjad ]
	/// </summary>
	public int NewFanincialYears()
	{
		int EffectedRows;
		string SQL;
		try
		{
			if (_ID == -1)
				_ID = GetMax(FanincialYearsFields.ID) + 1;
			SQL = "Insert into [FanincialYears](";
			SQL += " [ID]";
			SQL += ",[StartYear]";
			SQL += ",[EndYear]";
			SQL += ",[Active]";
			SQL += ",[Description]";
			SQL += ") values(";
			SQL += "0"+ _ID;
			SQL += ",'" + _StartYear.Month + "/" + _StartYear.Day + "/" + _StartYear.Year + "'";
			SQL += ",'" + _EndYear.Month + "/" + _EndYear.Day + "/" + _EndYear.Year + "'";
			SQL += ", "+ _Active;
			SQL += ",' "+ _Description.Trim() + "'";
			SQL += ")";
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Insert New Record In FanincialYears Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	/// <summary>
	/// For ReSet All Field In FanincialYears Class Object. [ Developed By Sajjad ]
	/// </summary>
	public void InitilizeVariables()
	{
		_ID = 0;
		_StartYear = DateTime.Now;
		_EndYear = DateTime.Now;
		_Active = 0;
		_Description = "";

	}

	/// <summary>
	/// For Delete Record From FanincialYears Table It Depend Upon Data In The Selected Field. [ Developed By Sajjad ]
	/// </summary>
	public int DeleteWhere(FanincialYearsFields Target, CND Con)
	{
		int EffectedRows = -1;
		string SQL;
		try
		{
			SQL = "Delete From [FanincialYears] Where ";
			if(FanincialYearsFields.ID == Target )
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
			else if(FanincialYearsFields.StartYear == Target )
			{
				SQL += " [StartYear] ";
				if(CND.EQUAL == Con )
					SQL += "  = '" + _StartYear.ToShortDateString() + "'";
				else if(CND.GREATER == Con )
					SQL += "  > '" + _StartYear.ToShortDateString() + "'";
				else if(CND.LESS == Con )
					SQL += "  < '" + _StartYear.ToShortDateString() + "'";
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += "  >= '" + _StartYear.ToShortDateString() + "'";
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += "  <= '" + _StartYear.ToShortDateString() + "'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [StartYear]");
			}
			else if(FanincialYearsFields.EndYear == Target )
			{
				SQL += " [EndYear] ";
				if(CND.EQUAL == Con )
					SQL += "  = '" + _EndYear.ToShortDateString() + "'";
				else if(CND.GREATER == Con )
					SQL += "  > '" + _EndYear.ToShortDateString() + "'";
				else if(CND.LESS == Con )
					SQL += "  < '" + _EndYear.ToShortDateString() + "'";
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += "  >= '" + _EndYear.ToShortDateString() + "'";
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += "  <= '" + _EndYear.ToShortDateString() + "'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [EndYear]");
			}
			 else if(FanincialYearsFields.Active == Target )
				SQL += "[Active] = " + _Active.ToString();
			else if(FanincialYearsFields.Description == Target )
			{
				SQL += " [Description] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _Description.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _Description.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Description]");
			}
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Delete Data From FanincialYears Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	/// <summary>
	/// For Delete Record From FanincialYears Table It Depend Upon Data In The Selected Fields. [ Developed By Sajjad ]
	/// </summary>
	public int DeleteWhereMulti(params FanincialYearsFields[] Target)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			SQL = "Delete From [FanincialYears] Where ";
			int count=Target.GetLength(0);
			for (int i = 0; i < count; i++)
			{
				if(FanincialYearsFields.ID == Target[i] )
				SQL += "[ID] =0" + _ID;
					else if(FanincialYearsFields.StartYear == Target[i] )
				SQL += "[StartYear] ='" + _StartYear.Month + "/" + _StartYear.Day + "/" + _StartYear.Year + "'";
					else if(FanincialYearsFields.EndYear == Target[i] )
				SQL += "[EndYear] ='" + _EndYear.Month + "/" + _EndYear.Day + "/" + _EndYear.Year + "'";
					else if(FanincialYearsFields.Active == Target[i] )
				SQL += "[Active] = " + _Active.ToString();
					else if(FanincialYearsFields.Description == Target[i] )
				SQL += "[Description] =' " + _Description.Trim() + "'";
				else if(FanincialYearsFields.AND__ == Target[i] )
					SQL += " AND ";
				else if(FanincialYearsFields.OR__ == Target[i] )
					SQL += " OR ";
			}
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Delete Data From FanincialYears Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	#endregion

	#endregion

}