using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.IO;

/// <summary>
/// List Of All Fields Of Jobs Table. [ Developed By Sajjad ]
/// </summary>
public enum JobsFields
{

	ID, JobID, JobDescription, AND__, OR__
	
}

/// <summary>
/// Class Extract From Table Jobs. [ Developed By Sajjad ]
/// </summary>
partial class Jobs
{

	#region Define Variables

	private int _ID;	//INTEGER(10)
	private string _JobID;	//VARCHAR(250)
	private string _JobDescription;	//VARCHAR(250)

	#endregion

	#region Constructors

	public Jobs()
	{

		InitilizeVariables();

	}
	public Jobs(int c_ID)
	{

		#region Assigning Values

		_ID = c_ID;
		DataTable Ds;
		Ds = GetWhere(JobsFields.ID, CND.EQUAL);
		if (Ds == null || Ds.Rows.Count < 1)
			throw new Exception(JobsFields.ID.ToString() + " = " + _ID + "Not Found!");
		InitilizeVariables();
		if (Ds.Rows[0]["ID"] != DBNull.Value)
				_ID = int.Parse(Ds.Rows[0]["ID"].ToString());
		if (Ds.Rows[0]["JobID"] != DBNull.Value)
				_JobID = Ds.Rows[0]["JobID"].ToString().Trim();
		if (Ds.Rows[0]["JobDescription"] != DBNull.Value)
				_JobDescription = Ds.Rows[0]["JobDescription"].ToString().Trim();

		#endregion
	
	}

	#endregion

	#region Properties

	public int ID
	{
		get{ return _ID; }
		set{ _ID = value; }
	 }
	public string JobID
	{
		get{ return _JobID.Trim(); }
		set{ _JobID = value.Trim(); }
	}
	public string JobDescription
	{
		get{ return _JobDescription.Trim(); }
		set{ _JobDescription = value.Trim(); }
	}


	#endregion

	#region Methods

	#region Get Data Methods


	/// <summary>
	/// For Get All From Jobs Table's Selected Field. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetAll()
	{
		DataSet Ds;
		string SQL;
		try
		{
			SQL = "select * from [Jobs]";
			Ds = DBA.ExecuteQuery( SQL );
			if( Ds.Tables.Count == 0 || Ds.Tables[0].Rows.Count == 0 )
				return null;
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From Jobs Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// For Get Data From Jobs Table's Selected Field Base On Condition That You Give. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetWhere(JobsFields Target, CND Con)
	{
		DataSet Ds = new DataSet();
		string SQL = "";
		try
		{
			SQL = "Select * From [Jobs] Where ";
			if(JobsFields.ID == Target )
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
			else if(JobsFields.JobID == Target )
			{
				SQL += " [JobID] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _JobID.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _JobID.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [JobID]");
			}
			else if(JobsFields.JobDescription == Target )
			{
				SQL += " [JobDescription] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _JobDescription.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _JobDescription.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [JobDescription]");
			}
			Ds = DBA.ExecuteQuery( SQL );
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From Jobs Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// Get Jobs Class Objects Array (For Report Use Only). [ Develop By Sajjad ]
	/// </summary>
	/// <param name="dataTable">Data Table Must Contain Jobs's Table Columns Only.</param>
	/// <returns></returns>
	public static Jobs[] GetObjects(DataTable dataTable)
	{
		Jobs[] obj = new Jobs[dataTable.Rows.Count];
		try
		{
			for (int i = 0; i < dataTable.Rows.Count; i++)
			{
			
				obj[i] = new Jobs();
				obj[i].ID = int.Parse(dataTable.Rows[i][JobsFields.ID.ToString()].ToString());
				obj[i].JobID = dataTable.Rows[i][JobsFields.JobID.ToString()].ToString();
				obj[i].JobDescription = dataTable.Rows[i][JobsFields.JobDescription.ToString()].ToString();
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Error Occure During Creating Jobs Objects Array!\nSystem Exception : " + ex.Message);
		}
		return obj;
	}

	/// <summary>
	/// For Get Data From Multiple Jobs Table's Fields. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetWhereMulti(params JobsFields[] Target)
	{
		DataSet Ds = new DataSet();
		string SQL = "";
		try
		{
			SQL = "Select * From [Jobs] Where ";
			int count=Target.GetLength(0);
			for (int i = 0; i < count; i++)
			{
				if(JobsFields.ID == Target[i] )
				SQL += "[ID] =0" + _ID;
				 else if(JobsFields.JobID == Target[i] )
				SQL += "[JobID] =' " + _JobID.Trim() + "'";
				 else if(JobsFields.JobDescription == Target[i] )
				SQL += "[JobDescription] =' " + _JobDescription.Trim() + "'";
				else if(JobsFields.AND__ == Target[i] )
					SQL += " AND ";
				else if(JobsFields.OR__ == Target[i] )
					SQL += " OR ";
				}
			Ds = DBA.ExecuteQuery( SQL );
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From Jobs Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// For Get Data From Multiple Jobs Table's Fields Only For String Searching. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetWhereLike(params JobsFields[] Target)
	{
		DataSet Ds = new DataSet();
		string SQL = "";
		try
		{
			SQL = "Select * From [Jobs] Where ";
			int count=Target.GetLength(0);
			for (int i = 0; i < count; i++)
			{
				if(JobsFields.JobID == Target[i] )
					SQL += "[JobID] Like ' %" + _JobID.Trim() + "%'";
				if(JobsFields.JobDescription == Target[i] )
					SQL += "[JobDescription] Like ' %" + _JobDescription.Trim() + "%'";
				if (count - 1 > i)
					SQL += " AND ";
			}
			Ds = DBA.ExecuteQuery( SQL );
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From Jobs Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// For Get Max Value From Jobs Table's Selected Field. [ Developed By Sajjad ]
	/// </summary>
	public int GetMax(JobsFields Target)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			if(JobsFields.ID == Target )
				SQL = "SELECT Max([ID]) AS [Max Value] FROM [Jobs]";
			else if(JobsFields.JobID == Target )
				SQL = "SELECT Max([JobID]) AS [Max Value] FROM [Jobs]";
			else if(JobsFields.JobDescription == Target )
				SQL = "SELECT Max([JobDescription]) AS [Max Value] FROM [Jobs]";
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
	/// For Get Missing Or Next Value From Jobs Table. Field Must Be Numeric And Non-Auto. [ Developed By Sajjad ]
	/// </summary>
	public int GetNext(JobsFields Target)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			if(JobsFields.ID == Target )
				SQL = "SELECT [ID] AS [Next Value] FROM [Jobs]  ORDER BY [ID]";
			else if(JobsFields.JobID == Target )
				SQL = "SELECT [JobID] AS [Next Value] FROM [Jobs]  ORDER BY [JobID]";
			else if(JobsFields.JobDescription == Target )
				SQL = "SELECT [JobDescription] AS [Next Value] FROM [Jobs]  ORDER BY [JobDescription]";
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
	/// Set All Data Fields Of Jobs Table Against First Field ( Primary Key ). [ Developed By Sajjad ]
	/// </summary>
	public int SetAll()
	{
		int EffectedRows;
		string SQL;
		try
		{
			SQL = "Update [Jobs] Set ";
			SQL += "[JobID] =' " + _JobID.Trim() + "'";
			SQL += ",[JobDescription] =' " + _JobDescription.Trim() + "'";
			SQL += " Where [ID] = " + _ID;
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Update The Jobs Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	/// <summary>
	///"UPDATE [Jobs] SET [Target] = 3.9 WHERE [Source] = 1". [ Developed By Sajjad ]
	/// </summary>
	public int SetWhere(JobsFields Target, JobsFields Source, CND Con)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			SQL = "Update [Jobs] Set ";
			if(JobsFields.ID == Target )
				SQL += "[ID] =0" + _ID;
			 else if(JobsFields.JobID == Target )
				SQL += "[JobID] =' " + _JobID.Trim() + "'";
			 else if(JobsFields.JobDescription == Target )
				SQL += "[JobDescription] =' " + _JobDescription.Trim() + "'";
			SQL += " Where ";
			if(JobsFields.ID == Source )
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
			else if(JobsFields.JobID == Source )
			{
				SQL += " [JobID] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _JobID.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _JobID.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [JobID]");
			}
			else if(JobsFields.JobDescription == Source )
			{
				SQL += " [JobDescription] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _JobDescription.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _JobDescription.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [JobDescription]");
			}
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Update The Jobs Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	#endregion

	#region Other Methods

	/// <summary>
	/// For Add New Record In Jobs Table. [ Developed By Sajjad ]
	/// </summary>
	public int NewJobs()
	{
		int EffectedRows;
		string SQL;
		try
		{
			if (_ID == -1)
				_ID = GetMax(JobsFields.ID) + 1;
			SQL = "Insert into [Jobs](";
			SQL += " [ID]";
			SQL += ",[JobID]";
			SQL += ",[JobDescription]";
			SQL += ") values(";
			SQL += "0"+ _ID;
			SQL += ",' "+ _JobID.Trim() + "'";
			SQL += ",' "+ _JobDescription.Trim() + "'";
			SQL += ")";
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Insert New Record In Jobs Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	/// <summary>
	/// For ReSet All Field In Jobs Class Object. [ Developed By Sajjad ]
	/// </summary>
	public void InitilizeVariables()
	{
		_ID = 0;
		_JobID = "";
		_JobDescription = "";

	}

	/// <summary>
	/// For Delete Record From Jobs Table It Depend Upon Data In The Selected Field. [ Developed By Sajjad ]
	/// </summary>
	public int DeleteWhere(JobsFields Target, CND Con)
	{
		int EffectedRows = -1;
		string SQL;
		try
		{
			SQL = "Delete From [Jobs] Where ";
			if(JobsFields.ID == Target )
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
			else if(JobsFields.JobID == Target )
			{
				SQL += " [JobID] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _JobID.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _JobID.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [JobID]");
			}
			else if(JobsFields.JobDescription == Target )
			{
				SQL += " [JobDescription] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _JobDescription.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _JobDescription.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [JobDescription]");
			}
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Delete Data From Jobs Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	/// <summary>
	/// For Delete Record From Jobs Table It Depend Upon Data In The Selected Fields. [ Developed By Sajjad ]
	/// </summary>
	public int DeleteWhereMulti(params JobsFields[] Target)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			SQL = "Delete From [Jobs] Where ";
			int count=Target.GetLength(0);
			for (int i = 0; i < count; i++)
			{
				if(JobsFields.ID == Target[i] )
				SQL += "[ID] =0" + _ID;
					else if(JobsFields.JobID == Target[i] )
				SQL += "[JobID] =' " + _JobID.Trim() + "'";
					else if(JobsFields.JobDescription == Target[i] )
				SQL += "[JobDescription] =' " + _JobDescription.Trim() + "'";
				else if(JobsFields.AND__ == Target[i] )
					SQL += " AND ";
				else if(JobsFields.OR__ == Target[i] )
					SQL += " OR ";
			}
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Delete Data From Jobs Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	#endregion

	#endregion

}