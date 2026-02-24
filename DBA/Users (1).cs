using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.IO;

/// <summary>
/// List Of All Fields Of Users Table. [ Developed By Sajjad ]
/// </summary>
public enum UsersFields
{

	ID, UserName, Password, AND__, OR__
	
}

/// <summary>
/// Class Extract From Table Users. [ Developed By Sajjad ]
/// </summary>
partial class Users
{

	#region Define Variables

	private int _ID;	//INTEGER(10)
	private string _UserName;	//VARCHAR(250)
	private string _Password;	//VARCHAR(250)

	#endregion

	#region Constructors

	public Users()
	{

		InitilizeVariables();

	}
	public Users(int c_ID)
	{

		#region Assigning Values

		_ID = c_ID;
		DataTable Ds;
		Ds = GetWhere(UsersFields.ID, CND.EQUAL);
		if (Ds == null || Ds.Rows.Count < 1)
			throw new Exception(UsersFields.ID.ToString() + " = " + _ID + "Not Found!");
		InitilizeVariables();
		if (Ds.Rows[0]["ID"] != DBNull.Value)
				_ID = int.Parse(Ds.Rows[0]["ID"].ToString());
		if (Ds.Rows[0]["UserName"] != DBNull.Value)
				_UserName = Ds.Rows[0]["UserName"].ToString().Trim();
		if (Ds.Rows[0]["Password"] != DBNull.Value)
				_Password = Ds.Rows[0]["Password"].ToString().Trim();

		#endregion
	
	}

	#endregion

	#region Properties

	public int ID
	{
		get{ return _ID; }
		set{ _ID = value; }
	 }
	public string UserName
	{
		get{ return _UserName.Trim(); }
		set{ _UserName = value.Trim(); }
	}
	public string Password
	{
		get{ return _Password.Trim(); }
		set{ _Password = value.Trim(); }
	}


	#endregion

	#region Methods

	#region Get Data Methods


	/// <summary>
	/// For Get All From Users Table's Selected Field. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetAll()
	{
		DataSet Ds;
		string SQL;
		try
		{
			SQL = "select * from [Users]";
			Ds = DBA.ExecuteQuery( SQL );
			if( Ds.Tables.Count == 0 || Ds.Tables[0].Rows.Count == 0 )
				return null;
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From Users Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// For Get Data From Users Table's Selected Field Base On Condition That You Give. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetWhere(UsersFields Target, CND Con)
	{
		DataSet Ds = new DataSet();
		string SQL = "";
		try
		{
			SQL = "Select * From [Users] Where ";
			if(UsersFields.ID == Target )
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
			else if(UsersFields.UserName == Target )
			{
				SQL += " [UserName] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _UserName.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _UserName.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [UserName]");
			}
			else if(UsersFields.Password == Target )
			{
				SQL += " [Password] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _Password.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _Password.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Password]");
			}
			Ds = DBA.ExecuteQuery( SQL );
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From Users Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// Get Users Class Objects Array (For Report Use Only). [ Develop By Sajjad ]
	/// </summary>
	/// <param name="dataTable">Data Table Must Contain Users's Table Columns Only.</param>
	/// <returns></returns>
	public static Users[] GetObjects(DataTable dataTable)
	{
		Users[] obj = new Users[dataTable.Rows.Count];
		try
		{
			for (int i = 0; i < dataTable.Rows.Count; i++)
			{
			
				obj[i] = new Users();
				obj[i].ID = int.Parse(dataTable.Rows[i][UsersFields.ID.ToString()].ToString());
				obj[i].UserName = dataTable.Rows[i][UsersFields.UserName.ToString()].ToString();
				obj[i].Password = dataTable.Rows[i][UsersFields.Password.ToString()].ToString();
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Error Occure During Creating Users Objects Array!\nSystem Exception : " + ex.Message);
		}
		return obj;
	}

	/// <summary>
	/// For Get Data From Multiple Users Table's Fields. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetWhereMulti(params UsersFields[] Target)
	{
		DataSet Ds = new DataSet();
		string SQL = "";
		try
		{
			SQL = "Select * From [Users] Where ";
			int count=Target.GetLength(0);
			for (int i = 0; i < count; i++)
			{
				if(UsersFields.ID == Target[i] )
				SQL += "[ID] =0" + _ID;
				 else if(UsersFields.UserName == Target[i] )
				SQL += "[UserName] =' " + _UserName.Trim() + "'";
				 else if(UsersFields.Password == Target[i] )
				SQL += "[Password] =' " + _Password.Trim() + "'";
				else if(UsersFields.AND__ == Target[i] )
					SQL += " AND ";
				else if(UsersFields.OR__ == Target[i] )
					SQL += " OR ";
				}
			Ds = DBA.ExecuteQuery( SQL );
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From Users Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// For Get Data From Multiple Users Table's Fields Only For String Searching. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetWhereLike(params UsersFields[] Target)
	{
		DataSet Ds = new DataSet();
		string SQL = "";
		try
		{
			SQL = "Select * From [Users] Where ";
			int count=Target.GetLength(0);
			for (int i = 0; i < count; i++)
			{
				if(UsersFields.UserName == Target[i] )
					SQL += "[UserName] Like ' %" + _UserName.Trim() + "%'";
				if(UsersFields.Password == Target[i] )
					SQL += "[Password] Like ' %" + _Password.Trim() + "%'";
				if (count - 1 > i)
					SQL += " AND ";
			}
			Ds = DBA.ExecuteQuery( SQL );
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From Users Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// For Get Max Value From Users Table's Selected Field. [ Developed By Sajjad ]
	/// </summary>
	public int GetMax(UsersFields Target)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			if(UsersFields.ID == Target )
				SQL = "SELECT Max([ID]) AS [Max Value] FROM [Users]";
			else if(UsersFields.UserName == Target )
				SQL = "SELECT Max([UserName]) AS [Max Value] FROM [Users]";
			else if(UsersFields.Password == Target )
				SQL = "SELECT Max([Password]) AS [Max Value] FROM [Users]";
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
	/// For Get Missing Or Next Value From Users Table. Field Must Be Numeric And Non-Auto. [ Developed By Sajjad ]
	/// </summary>
	public int GetNext(UsersFields Target)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			if(UsersFields.ID == Target )
				SQL = "SELECT [ID] AS [Next Value] FROM [Users]  ORDER BY [ID]";
			else if(UsersFields.UserName == Target )
				SQL = "SELECT [UserName] AS [Next Value] FROM [Users]  ORDER BY [UserName]";
			else if(UsersFields.Password == Target )
				SQL = "SELECT [Password] AS [Next Value] FROM [Users]  ORDER BY [Password]";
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
	/// Set All Data Fields Of Users Table Against First Field ( Primary Key ). [ Developed By Sajjad ]
	/// </summary>
	public int SetAll()
	{
		int EffectedRows;
		string SQL;
		try
		{
			SQL = "Update [Users] Set ";
			SQL += "[UserName] =' " + _UserName.Trim() + "'";
			SQL += ",[Password] =' " + _Password.Trim() + "'";
			SQL += " Where [ID] = " + _ID;
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Update The Users Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	/// <summary>
	///"UPDATE [Users] SET [Target] = 3.9 WHERE [Source] = 1". [ Developed By Sajjad ]
	/// </summary>
	public int SetWhere(UsersFields Target, UsersFields Source, CND Con)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			SQL = "Update [Users] Set ";
			if(UsersFields.ID == Target )
				SQL += "[ID] =0" + _ID;
			 else if(UsersFields.UserName == Target )
				SQL += "[UserName] =' " + _UserName.Trim() + "'";
			 else if(UsersFields.Password == Target )
				SQL += "[Password] =' " + _Password.Trim() + "'";
			SQL += " Where ";
			if(UsersFields.ID == Source )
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
			else if(UsersFields.UserName == Source )
			{
				SQL += " [UserName] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _UserName.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _UserName.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [UserName]");
			}
			else if(UsersFields.Password == Source )
			{
				SQL += " [Password] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _Password.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _Password.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Password]");
			}
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Update The Users Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	#endregion

	#region Other Methods

	/// <summary>
	/// For Add New Record In Users Table. [ Developed By Sajjad ]
	/// </summary>
	public int NewUsers()
	{
		int EffectedRows;
		string SQL;
		try
		{
			if (_ID == -1)
				_ID = GetMax(UsersFields.ID) + 1;
			SQL = "Insert into [Users](";
			SQL += " [ID]";
			SQL += ",[UserName]";
			SQL += ",[Password]";
			SQL += ") values(";
			SQL += "0"+ _ID;
			SQL += ",' "+ _UserName.Trim() + "'";
			SQL += ",' "+ _Password.Trim() + "'";
			SQL += ")";
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Insert New Record In Users Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	/// <summary>
	/// For ReSet All Field In Users Class Object. [ Developed By Sajjad ]
	/// </summary>
	public void InitilizeVariables()
	{
		_ID = 0;
		_UserName = "";
		_Password = "";

	}

	/// <summary>
	/// For Delete Record From Users Table It Depend Upon Data In The Selected Field. [ Developed By Sajjad ]
	/// </summary>
	public int DeleteWhere(UsersFields Target, CND Con)
	{
		int EffectedRows = -1;
		string SQL;
		try
		{
			SQL = "Delete From [Users] Where ";
			if(UsersFields.ID == Target )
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
			else if(UsersFields.UserName == Target )
			{
				SQL += " [UserName] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _UserName.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _UserName.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [UserName]");
			}
			else if(UsersFields.Password == Target )
			{
				SQL += " [Password] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _Password.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _Password.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Password]");
			}
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Delete Data From Users Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	/// <summary>
	/// For Delete Record From Users Table It Depend Upon Data In The Selected Fields. [ Developed By Sajjad ]
	/// </summary>
	public int DeleteWhereMulti(params UsersFields[] Target)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			SQL = "Delete From [Users] Where ";
			int count=Target.GetLength(0);
			for (int i = 0; i < count; i++)
			{
				if(UsersFields.ID == Target[i] )
				SQL += "[ID] =0" + _ID;
					else if(UsersFields.UserName == Target[i] )
				SQL += "[UserName] =' " + _UserName.Trim() + "'";
					else if(UsersFields.Password == Target[i] )
				SQL += "[Password] =' " + _Password.Trim() + "'";
				else if(UsersFields.AND__ == Target[i] )
					SQL += " AND ";
				else if(UsersFields.OR__ == Target[i] )
					SQL += " OR ";
			}
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Delete Data From Users Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	#endregion

	#endregion

}