using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.IO;

/// <summary>
/// List Of All Fields Of VoucherType Table. [ Developed By Sajjad ]
/// </summary>
public enum VoucherTypeFields
{

	ID, Name, Description, AND__, OR__
	
}

/// <summary>
/// Class Extract From Table VoucherType. [ Developed By Sajjad ]
/// </summary>
partial class VoucherType
{

	#region Define Variables

	private int _ID;	//INTEGER(10)
	private string _Name;	//VARCHAR(50)
	private string _Description;	//VARCHAR(250)

	#endregion

	#region Constructors

	public VoucherType()
	{

		InitilizeVariables();

	}
	public VoucherType(int c_ID)
	{

		#region Assigning Values

		_ID = c_ID;
		DataTable Ds;
		Ds = GetWhere(VoucherTypeFields.ID, CND.EQUAL);
		if (Ds == null || Ds.Rows.Count < 1)
			throw new Exception(VoucherTypeFields.ID.ToString() + " = " + _ID + "Not Found!");
		InitilizeVariables();
		if (Ds.Rows[0]["ID"] != DBNull.Value)
				_ID = int.Parse(Ds.Rows[0]["ID"].ToString());
		if (Ds.Rows[0]["Name"] != DBNull.Value)
				_Name = Ds.Rows[0]["Name"].ToString().Trim();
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
	public string Name
	{
		get{ return _Name.Trim(); }
		set{ _Name = value.Trim(); }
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
	/// For Get All From VoucherType Table's Selected Field. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetAll()
	{
		DataSet Ds;
		string SQL;
		try
		{
			SQL = "select * from [VoucherType]";
			Ds = DBA.ExecuteQuery( SQL );
			if( Ds.Tables.Count == 0 || Ds.Tables[0].Rows.Count == 0 )
				return null;
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From VoucherType Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// For Get Data From VoucherType Table's Selected Field Base On Condition That You Give. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetWhere(VoucherTypeFields Target, CND Con)
	{
		DataSet Ds = new DataSet();
		string SQL = "";
		try
		{
			SQL = "Select * From [VoucherType] Where ";
			if(VoucherTypeFields.ID == Target )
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
			else if(VoucherTypeFields.Name == Target )
			{
				SQL += " [Name] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _Name.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _Name.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Name]");
			}
			else if(VoucherTypeFields.Description == Target )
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
			throw new Exception("Can't Get Data From VoucherType Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// Get VoucherType Class Objects Array (For Report Use Only). [ Develop By Sajjad ]
	/// </summary>
	/// <param name="dataTable">Data Table Must Contain VoucherType's Table Columns Only.</param>
	/// <returns></returns>
	public static VoucherType[] GetObjects(DataTable dataTable)
	{
		VoucherType[] obj = new VoucherType[dataTable.Rows.Count];
		try
		{
			for (int i = 0; i < dataTable.Rows.Count; i++)
			{
			
				obj[i] = new VoucherType();
				obj[i].ID = int.Parse(dataTable.Rows[i][VoucherTypeFields.ID.ToString()].ToString());
				obj[i].Name = dataTable.Rows[i][VoucherTypeFields.Name.ToString()].ToString();
				obj[i].Description = dataTable.Rows[i][VoucherTypeFields.Description.ToString()].ToString();
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Error Occure During Creating VoucherType Objects Array!\nSystem Exception : " + ex.Message);
		}
		return obj;
	}

	/// <summary>
	/// For Get Data From Multiple VoucherType Table's Fields. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetWhereMulti(params VoucherTypeFields[] Target)
	{
		DataSet Ds = new DataSet();
		string SQL = "";
		try
		{
			SQL = "Select * From [VoucherType] Where ";
			int count=Target.GetLength(0);
			for (int i = 0; i < count; i++)
			{
				if(VoucherTypeFields.ID == Target[i] )
				SQL += "[ID] =0" + _ID;
				 else if(VoucherTypeFields.Name == Target[i] )
				SQL += "[Name] =' " + _Name.Trim() + "'";
				 else if(VoucherTypeFields.Description == Target[i] )
				SQL += "[Description] =' " + _Description.Trim() + "'";
				else if(VoucherTypeFields.AND__ == Target[i] )
					SQL += " AND ";
				else if(VoucherTypeFields.OR__ == Target[i] )
					SQL += " OR ";
				}
			Ds = DBA.ExecuteQuery( SQL );
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From VoucherType Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// For Get Data From Multiple VoucherType Table's Fields Only For String Searching. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetWhereLike(params VoucherTypeFields[] Target)
	{
		DataSet Ds = new DataSet();
		string SQL = "";
		try
		{
			SQL = "Select * From [VoucherType] Where ";
			int count=Target.GetLength(0);
			for (int i = 0; i < count; i++)
			{
				if(VoucherTypeFields.Name == Target[i] )
					SQL += "[Name] Like ' %" + _Name.Trim() + "%'";
				if(VoucherTypeFields.Description == Target[i] )
					SQL += "[Description] Like ' %" + _Description.Trim() + "%'";
				if (count - 1 > i)
					SQL += " AND ";
			}
			Ds = DBA.ExecuteQuery( SQL );
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From VoucherType Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// For Get Max Value From VoucherType Table's Selected Field. [ Developed By Sajjad ]
	/// </summary>
	public int GetMax(VoucherTypeFields Target)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			if(VoucherTypeFields.ID == Target )
				SQL = "SELECT Max([ID]) AS [Max Value] FROM [VoucherType]";
			else if(VoucherTypeFields.Name == Target )
				SQL = "SELECT Max([Name]) AS [Max Value] FROM [VoucherType]";
			else if(VoucherTypeFields.Description == Target )
				SQL = "SELECT Max([Description]) AS [Max Value] FROM [VoucherType]";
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
	/// For Get Missing Or Next Value From VoucherType Table. Field Must Be Numeric And Non-Auto. [ Developed By Sajjad ]
	/// </summary>
	public int GetNext(VoucherTypeFields Target)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			if(VoucherTypeFields.ID == Target )
				SQL = "SELECT [ID] AS [Next Value] FROM [VoucherType]  ORDER BY [ID]";
			else if(VoucherTypeFields.Name == Target )
				SQL = "SELECT [Name] AS [Next Value] FROM [VoucherType]  ORDER BY [Name]";
			else if(VoucherTypeFields.Description == Target )
				SQL = "SELECT [Description] AS [Next Value] FROM [VoucherType]  ORDER BY [Description]";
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
	/// Set All Data Fields Of VoucherType Table Against First Field ( Primary Key ). [ Developed By Sajjad ]
	/// </summary>
	public int SetAll()
	{
		int EffectedRows;
		string SQL;
		try
		{
			SQL = "Update [VoucherType] Set ";
			SQL += "[Name] =' " + _Name.Trim() + "'";
			SQL += ",[Description] =' " + _Description.Trim() + "'";
			SQL += " Where [ID] = " + _ID;
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Update The VoucherType Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	/// <summary>
	///"UPDATE [VoucherType] SET [Target] = 3.9 WHERE [Source] = 1". [ Developed By Sajjad ]
	/// </summary>
	public int SetWhere(VoucherTypeFields Target, VoucherTypeFields Source, CND Con)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			SQL = "Update [VoucherType] Set ";
			if(VoucherTypeFields.ID == Target )
				SQL += "[ID] =0" + _ID;
			 else if(VoucherTypeFields.Name == Target )
				SQL += "[Name] =' " + _Name.Trim() + "'";
			 else if(VoucherTypeFields.Description == Target )
				SQL += "[Description] =' " + _Description.Trim() + "'";
			SQL += " Where ";
			if(VoucherTypeFields.ID == Source )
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
			else if(VoucherTypeFields.Name == Source )
			{
				SQL += " [Name] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _Name.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _Name.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Name]");
			}
			else if(VoucherTypeFields.Description == Source )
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
			throw new Exception("Can't Update The VoucherType Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	#endregion

	#region Other Methods

	/// <summary>
	/// For Add New Record In VoucherType Table. [ Developed By Sajjad ]
	/// </summary>
	public int NewVoucherType()
	{
		int EffectedRows;
		string SQL;
		try
		{
			if (_ID == -1)
				_ID = GetMax(VoucherTypeFields.ID) + 1;
			SQL = "Insert into [VoucherType](";
			SQL += " [ID]";
			SQL += ",[Name]";
			SQL += ",[Description]";
			SQL += ") values(";
			SQL += "0"+ _ID;
			SQL += ",' "+ _Name.Trim() + "'";
			SQL += ",' "+ _Description.Trim() + "'";
			SQL += ")";
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Insert New Record In VoucherType Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	/// <summary>
	/// For ReSet All Field In VoucherType Class Object. [ Developed By Sajjad ]
	/// </summary>
	public void InitilizeVariables()
	{
		_ID = 0;
		_Name = "";
		_Description = "";

	}

	/// <summary>
	/// For Delete Record From VoucherType Table It Depend Upon Data In The Selected Field. [ Developed By Sajjad ]
	/// </summary>
	public int DeleteWhere(VoucherTypeFields Target, CND Con)
	{
		int EffectedRows = -1;
		string SQL;
		try
		{
			SQL = "Delete From [VoucherType] Where ";
			if(VoucherTypeFields.ID == Target )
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
			else if(VoucherTypeFields.Name == Target )
			{
				SQL += " [Name] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _Name.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _Name.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Name]");
			}
			else if(VoucherTypeFields.Description == Target )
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
			throw new Exception("Can't Delete Data From VoucherType Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	/// <summary>
	/// For Delete Record From VoucherType Table It Depend Upon Data In The Selected Fields. [ Developed By Sajjad ]
	/// </summary>
	public int DeleteWhereMulti(params VoucherTypeFields[] Target)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			SQL = "Delete From [VoucherType] Where ";
			int count=Target.GetLength(0);
			for (int i = 0; i < count; i++)
			{
				if(VoucherTypeFields.ID == Target[i] )
				SQL += "[ID] =0" + _ID;
					else if(VoucherTypeFields.Name == Target[i] )
				SQL += "[Name] =' " + _Name.Trim() + "'";
					else if(VoucherTypeFields.Description == Target[i] )
				SQL += "[Description] =' " + _Description.Trim() + "'";
				else if(VoucherTypeFields.AND__ == Target[i] )
					SQL += " AND ";
				else if(VoucherTypeFields.OR__ == Target[i] )
					SQL += " OR ";
			}
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Delete Data From VoucherType Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	#endregion

	#endregion

}