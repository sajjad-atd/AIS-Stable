using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.IO;

/// <summary>
/// List Of All Fields Of Vouchers Table. [ Developed By Sajjad ]
/// </summary>
public enum VouchersFields
{

	ID, VoucherNo, TypeID, CurrentDate, Description, IsPosted, EnterBy, PostBy, AND__, OR__
	
}

/// <summary>
/// Class Extract From Table Vouchers. [ Developed By Sajjad ]
/// </summary>
partial class Vouchers
{

	#region Define Variables

	private int _ID;	//INTEGER(10)
	private int _VoucherNo;	//INTEGER(10)
	private int _TypeID;	//INTEGER(10)
	private DateTime _CurrentDate;	//DATE TIME(23)
	private string _Description;	//VARCHAR(250)
	private int _IsPosted;	////BIT(1)
	private string _EnterBy;	//VARCHAR(20)
	private string _PostBy;	//VARCHAR(20)

	#endregion

	#region Constructors

	public Vouchers()
	{

		InitilizeVariables();

	}
	public Vouchers(int c_ID)
	{

		#region Assigning Values

		_ID = c_ID;
		DataTable Ds;
		Ds = GetWhere(VouchersFields.ID, CND.EQUAL);
		if (Ds == null || Ds.Rows.Count < 1)
			throw new Exception(VouchersFields.ID.ToString() + " = " + _ID + "Not Found!");
		InitilizeVariables();
		if (Ds.Rows[0]["ID"] != DBNull.Value)
				_ID = int.Parse(Ds.Rows[0]["ID"].ToString());
		if (Ds.Rows[0]["VoucherNo"] != DBNull.Value)
				_VoucherNo = int.Parse(Ds.Rows[0]["VoucherNo"].ToString());
		if (Ds.Rows[0]["TypeID"] != DBNull.Value)
				_TypeID = int.Parse(Ds.Rows[0]["TypeID"].ToString());
		if (Ds.Rows[0]["CurrentDate"] != DBNull.Value)
				_CurrentDate = DateTime.Parse(Ds.Rows[0]["CurrentDate"].ToString());
		if (Ds.Rows[0]["Description"] != DBNull.Value)
				_Description = Ds.Rows[0]["Description"].ToString().Trim();
		if (Ds.Rows[0]["IsPosted"] != DBNull.Value)
				IsPosted = bool.Parse(Ds.Rows[0]["IsPosted"].ToString());
		if (Ds.Rows[0]["EnterBy"] != DBNull.Value)
				_EnterBy = Ds.Rows[0]["EnterBy"].ToString().Trim();
		if (Ds.Rows[0]["PostBy"] != DBNull.Value)
				_PostBy = Ds.Rows[0]["PostBy"].ToString().Trim();

		#endregion
	
	}

	#endregion

	#region Properties

	public int ID
	{
		get{ return _ID; }
		set{ _ID = value; }
	 }
	public int VoucherNo
	{
		get{ return _VoucherNo; }
		set{ _VoucherNo = value; }
	 }
	public int TypeID
	{
		get{ return _TypeID; }
		set{ _TypeID = value; }
	 }
	public DateTime CurrentDate
	{
		get{ return _CurrentDate; }
		set{ _CurrentDate = value; }
	}
	public string Description
	{
		get{ return _Description.Trim(); }
		set{ _Description = value.Trim(); }
	}
	public bool IsPosted
	{
		get{ return ( _IsPosted == 1 )?true:false; }
		set{ _IsPosted =(value)?1:0; }
	}
	public string EnterBy
	{
		get{ return _EnterBy.Trim(); }
		set{ _EnterBy = value.Trim(); }
	}
	public string PostBy
	{
		get{ return _PostBy.Trim(); }
		set{ _PostBy = value.Trim(); }
	}


	#endregion

	#region Methods

	#region Get Data Methods


	/// <summary>
	/// For Get All From Vouchers Table's Selected Field. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetAll()
	{
		DataSet Ds;
		string SQL;
		try
		{
			SQL = "select * from [Vouchers]";
			Ds = DBA.ExecuteQuery( SQL );
			if( Ds.Tables.Count == 0 || Ds.Tables[0].Rows.Count == 0 )
				return null;
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From Vouchers Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// For Get Data From Vouchers Table's Selected Field Base On Condition That You Give. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetWhere(VouchersFields Target, CND Con)
	{
		DataSet Ds = new DataSet();
		string SQL = "";
		try
		{
			SQL = "Select * From [Vouchers] Where ";
			if(VouchersFields.ID == Target )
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
			else if(VouchersFields.VoucherNo == Target )
			{
				SQL += " [VoucherNo] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _VoucherNo;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _VoucherNo;
				else if(CND.LESS == Con )
					SQL += " < 0" + _VoucherNo;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _VoucherNo;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _VoucherNo;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [VoucherNo]");
			}
			else if(VouchersFields.TypeID == Target )
			{
				SQL += " [TypeID] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _TypeID;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _TypeID;
				else if(CND.LESS == Con )
					SQL += " < 0" + _TypeID;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _TypeID;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _TypeID;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [TypeID]");
			}
			else if(VouchersFields.CurrentDate == Target )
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
			else if(VouchersFields.Description == Target )
			{
				SQL += " [Description] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _Description.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _Description.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Description]");
			}
			 else if(VouchersFields.IsPosted == Target )
				SQL += "[IsPosted] = " + _IsPosted.ToString();
			else if(VouchersFields.EnterBy == Target )
			{
				SQL += " [EnterBy] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _EnterBy.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _EnterBy.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [EnterBy]");
			}
			else if(VouchersFields.PostBy == Target )
			{
				SQL += " [PostBy] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _PostBy.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _PostBy.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [PostBy]");
			}
			Ds = DBA.ExecuteQuery( SQL );
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From Vouchers Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// Get Vouchers Class Objects Array (For Report Use Only). [ Develop By Sajjad ]
	/// </summary>
	/// <param name="dataTable">Data Table Must Contain Vouchers's Table Columns Only.</param>
	/// <returns></returns>
	public static Vouchers[] GetObjects(DataTable dataTable)
	{
		Vouchers[] obj = new Vouchers[dataTable.Rows.Count];
		try
		{
			for (int i = 0; i < dataTable.Rows.Count; i++)
			{
			
				obj[i] = new Vouchers();
				obj[i].ID = int.Parse(dataTable.Rows[i][VouchersFields.ID.ToString()].ToString());
				obj[i].VoucherNo = int.Parse(dataTable.Rows[i][VouchersFields.VoucherNo.ToString()].ToString());
				obj[i].TypeID = int.Parse(dataTable.Rows[i][VouchersFields.TypeID.ToString()].ToString());
				obj[i].CurrentDate = DateTime.Parse(dataTable.Rows[i][VouchersFields.CurrentDate.ToString()].ToString());
				obj[i].Description = dataTable.Rows[i][VouchersFields.Description.ToString()].ToString();
				obj[i].IsPosted = bool.Parse(dataTable.Rows[i][VouchersFields.IsPosted.ToString()].ToString());
				obj[i].EnterBy = dataTable.Rows[i][VouchersFields.EnterBy.ToString()].ToString();
				obj[i].PostBy = dataTable.Rows[i][VouchersFields.PostBy.ToString()].ToString();
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Error Occure During Creating Vouchers Objects Array!\nSystem Exception : " + ex.Message);
		}
		return obj;
	}

	/// <summary>
	/// For Get Data From Multiple Vouchers Table's Fields. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetWhereMulti(params VouchersFields[] Target)
	{
		DataSet Ds = new DataSet();
		string SQL = "";
		try
		{
			SQL = "Select * From [Vouchers] Where ";
			int count=Target.GetLength(0);
			for (int i = 0; i < count; i++)
			{
				if(VouchersFields.ID == Target[i] )
				SQL += "[ID] =0" + _ID;
				 else if(VouchersFields.VoucherNo == Target[i] )
				SQL += "[VoucherNo] =0" + _VoucherNo;
				 else if(VouchersFields.TypeID == Target[i] )
				SQL += "[TypeID] =0" + _TypeID;
				 else if(VouchersFields.CurrentDate == Target[i] )
				SQL += "[CurrentDate] ='" + _CurrentDate.Month + "/" + _CurrentDate.Day + "/" + _CurrentDate.Year + "'";
				 else if(VouchersFields.Description == Target[i] )
				SQL += "[Description] =' " + _Description.Trim() + "'";
				 else if(VouchersFields.IsPosted == Target[i] )
				SQL += "[IsPosted] = " + _IsPosted.ToString();
				 else if(VouchersFields.EnterBy == Target[i] )
				SQL += "[EnterBy] =' " + _EnterBy.Trim() + "'";
				 else if(VouchersFields.PostBy == Target[i] )
				SQL += "[PostBy] =' " + _PostBy.Trim() + "'";
				else if(VouchersFields.AND__ == Target[i] )
					SQL += " AND ";
				else if(VouchersFields.OR__ == Target[i] )
					SQL += " OR ";
				}
			Ds = DBA.ExecuteQuery( SQL );
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From Vouchers Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// For Get Data From Multiple Vouchers Table's Fields Only For String Searching. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetWhereLike(params VouchersFields[] Target)
	{
		DataSet Ds = new DataSet();
		string SQL = "";
		try
		{
			SQL = "Select * From [Vouchers] Where ";
			int count=Target.GetLength(0);
			for (int i = 0; i < count; i++)
			{
				if(VouchersFields.Description == Target[i] )
					SQL += "[Description] Like ' %" + _Description.Trim() + "%'";
				if(VouchersFields.EnterBy == Target[i] )
					SQL += "[EnterBy] Like ' %" + _EnterBy.Trim() + "%'";
				if(VouchersFields.PostBy == Target[i] )
					SQL += "[PostBy] Like ' %" + _PostBy.Trim() + "%'";
				if (count - 1 > i)
					SQL += " AND ";
			}
			Ds = DBA.ExecuteQuery( SQL );
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From Vouchers Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// For Get Max Value From Vouchers Table's Selected Field. [ Developed By Sajjad ]
	/// </summary>
	public int GetMax(VouchersFields Target)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			if(VouchersFields.ID == Target )
				SQL = "SELECT Max([ID]) AS [Max Value] FROM [Vouchers]";
			else if(VouchersFields.VoucherNo == Target )
				SQL = "SELECT Max([VoucherNo]) AS [Max Value] FROM [Vouchers]";
			else if(VouchersFields.TypeID == Target )
				SQL = "SELECT Max([TypeID]) AS [Max Value] FROM [Vouchers]";
			else if(VouchersFields.CurrentDate == Target )
				SQL = "SELECT Max([CurrentDate]) AS [Max Value] FROM [Vouchers]";
			else if(VouchersFields.Description == Target )
				SQL = "SELECT Max([Description]) AS [Max Value] FROM [Vouchers]";
			else if(VouchersFields.IsPosted == Target )
				SQL = "SELECT Max([IsPosted]) AS [Max Value] FROM [Vouchers]";
			else if(VouchersFields.EnterBy == Target )
				SQL = "SELECT Max([EnterBy]) AS [Max Value] FROM [Vouchers]";
			else if(VouchersFields.PostBy == Target )
				SQL = "SELECT Max([PostBy]) AS [Max Value] FROM [Vouchers]";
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
	/// For Get Missing Or Next Value From Vouchers Table. Field Must Be Numeric And Non-Auto. [ Developed By Sajjad ]
	/// </summary>
	public int GetNext(VouchersFields Target)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			if(VouchersFields.ID == Target )
				SQL = "SELECT [ID] AS [Next Value] FROM [Vouchers]  ORDER BY [ID]";
			else if(VouchersFields.VoucherNo == Target )
				SQL = "SELECT [VoucherNo] AS [Next Value] FROM [Vouchers]  ORDER BY [VoucherNo]";
			else if(VouchersFields.TypeID == Target )
				SQL = "SELECT [TypeID] AS [Next Value] FROM [Vouchers]  ORDER BY [TypeID]";
			else if(VouchersFields.CurrentDate == Target )
				SQL = "SELECT [CurrentDate] AS [Next Value] FROM [Vouchers]  ORDER BY [CurrentDate]";
			else if(VouchersFields.Description == Target )
				SQL = "SELECT [Description] AS [Next Value] FROM [Vouchers]  ORDER BY [Description]";
			else if(VouchersFields.IsPosted == Target )
				SQL = "SELECT [IsPosted] AS [Next Value] FROM [Vouchers]  ORDER BY [IsPosted]";
			else if(VouchersFields.EnterBy == Target )
				SQL = "SELECT [EnterBy] AS [Next Value] FROM [Vouchers]  ORDER BY [EnterBy]";
			else if(VouchersFields.PostBy == Target )
				SQL = "SELECT [PostBy] AS [Next Value] FROM [Vouchers]  ORDER BY [PostBy]";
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
	/// Set All Data Fields Of Vouchers Table Against First Field ( Primary Key ). [ Developed By Sajjad ]
	/// </summary>
	public int SetAll()
	{
		int EffectedRows;
		string SQL;
		try
		{
			SQL = "Update [Vouchers] Set ";
			SQL += "[VoucherNo] =0" + _VoucherNo;
			SQL += ",[TypeID] =0" + _TypeID;
			SQL += ",[CurrentDate] ='" + _CurrentDate.Month + "/" + _CurrentDate.Day + "/" + _CurrentDate.Year + "'";
			SQL += ",[Description] =' " + _Description.Trim() + "'";
			SQL += ",[IsPosted] = " + _IsPosted.ToString();
			SQL += ",[EnterBy] =' " + _EnterBy.Trim() + "'";
			SQL += ",[PostBy] =' " + _PostBy.Trim() + "'";
			SQL += " Where [ID] = " + _ID;
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Update The Vouchers Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	/// <summary>
	///"UPDATE [Vouchers] SET [Target] = 3.9 WHERE [Source] = 1". [ Developed By Sajjad ]
	/// </summary>
	public int SetWhere(VouchersFields Target, VouchersFields Source, CND Con)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			SQL = "Update [Vouchers] Set ";
			if(VouchersFields.ID == Target )
				SQL += "[ID] =0" + _ID;
			 else if(VouchersFields.VoucherNo == Target )
				SQL += "[VoucherNo] =0" + _VoucherNo;
			 else if(VouchersFields.TypeID == Target )
				SQL += "[TypeID] =0" + _TypeID;
			 else if(VouchersFields.CurrentDate == Target )
				SQL += "[CurrentDate] ='" + _CurrentDate.Month + "/" + _CurrentDate.Day + "/" + _CurrentDate.Year + "'";
			 else if(VouchersFields.Description == Target )
				SQL += "[Description] =' " + _Description.Trim() + "'";
			 else if(VouchersFields.IsPosted == Target )
				SQL += "[IsPosted] = " + _IsPosted.ToString();
			 else if(VouchersFields.EnterBy == Target )
				SQL += "[EnterBy] =' " + _EnterBy.Trim() + "'";
			 else if(VouchersFields.PostBy == Target )
				SQL += "[PostBy] =' " + _PostBy.Trim() + "'";
			SQL += " Where ";
			if(VouchersFields.ID == Source )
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
			else if(VouchersFields.VoucherNo == Source )
			{
				SQL += " [VoucherNo] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _VoucherNo;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _VoucherNo;
				else if(CND.LESS == Con )
					SQL += " < 0" + _VoucherNo;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _VoucherNo;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _VoucherNo;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [VoucherNo]");
			}
			else if(VouchersFields.TypeID == Source )
			{
				SQL += " [TypeID] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _TypeID;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _TypeID;
				else if(CND.LESS == Con )
					SQL += " < 0" + _TypeID;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _TypeID;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _TypeID;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [TypeID]");
			}
			else if(VouchersFields.CurrentDate == Target )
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
			else if(VouchersFields.Description == Source )
			{
				SQL += " [Description] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _Description.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _Description.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Description]");
			}
			 else if(VouchersFields.IsPosted == Source )
				SQL += "[IsPosted] = " + _IsPosted.ToString();
			else if(VouchersFields.EnterBy == Source )
			{
				SQL += " [EnterBy] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _EnterBy.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _EnterBy.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [EnterBy]");
			}
			else if(VouchersFields.PostBy == Source )
			{
				SQL += " [PostBy] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _PostBy.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _PostBy.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [PostBy]");
			}
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Update The Vouchers Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	#endregion

	#region Other Methods

	/// <summary>
	/// For Add New Record In Vouchers Table. [ Developed By Sajjad ]
	/// </summary>
	public int NewVouchers()
	{
		int EffectedRows;
		string SQL;
		try
		{
			if (_ID == -1)
				_ID = GetMax(VouchersFields.ID) + 1;
			SQL = "Insert into [Vouchers](";
			SQL += " [ID]";
			SQL += ",[VoucherNo]";
			SQL += ",[TypeID]";
			SQL += ",[CurrentDate]";
			SQL += ",[Description]";
			SQL += ",[IsPosted]";
			SQL += ",[EnterBy]";
			SQL += ",[PostBy]";
			SQL += ") values(";
			SQL += "0"+ _ID;
			SQL += ",0"+ _VoucherNo;
			SQL += ",0"+ _TypeID;
			SQL += ",'" + _CurrentDate.Month + "/" + _CurrentDate.Day + "/" + _CurrentDate.Year + "'";
			SQL += ",' "+ _Description.Trim() + "'";
			SQL += ", "+ _IsPosted;
			SQL += ",' "+ _EnterBy.Trim() + "'";
			SQL += ",' "+ _PostBy.Trim() + "'";
			SQL += ")";
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Insert New Record In Vouchers Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	/// <summary>
	/// For ReSet All Field In Vouchers Class Object. [ Developed By Sajjad ]
	/// </summary>
	public void InitilizeVariables()
	{
		_ID = 0;
		_VoucherNo = 0;
		_TypeID = 0;
		_CurrentDate = DateTime.Now;
		_Description = "";
		_IsPosted = 0;
		_EnterBy = "";
		_PostBy = "";

	}

	/// <summary>
	/// For Delete Record From Vouchers Table It Depend Upon Data In The Selected Field. [ Developed By Sajjad ]
	/// </summary>
	public int DeleteWhere(VouchersFields Target, CND Con)
	{
		int EffectedRows = -1;
		string SQL;
		try
		{
			SQL = "Delete From [Vouchers] Where ";
			if(VouchersFields.ID == Target )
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
			else if(VouchersFields.VoucherNo == Target )
			{
				SQL += " [VoucherNo] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _VoucherNo;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _VoucherNo;
				else if(CND.LESS == Con )
					SQL += " < 0" + _VoucherNo;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _VoucherNo;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _VoucherNo;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [VoucherNo]");
			}
			else if(VouchersFields.TypeID == Target )
			{
				SQL += " [TypeID] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _TypeID;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _TypeID;
				else if(CND.LESS == Con )
					SQL += " < 0" + _TypeID;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _TypeID;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _TypeID;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [TypeID]");
			}
			else if(VouchersFields.CurrentDate == Target )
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
			else if(VouchersFields.Description == Target )
			{
				SQL += " [Description] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _Description.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _Description.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Description]");
			}
			 else if(VouchersFields.IsPosted == Target )
				SQL += "[IsPosted] = " + _IsPosted.ToString();
			else if(VouchersFields.EnterBy == Target )
			{
				SQL += " [EnterBy] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _EnterBy.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _EnterBy.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [EnterBy]");
			}
			else if(VouchersFields.PostBy == Target )
			{
				SQL += " [PostBy] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _PostBy.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _PostBy.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [PostBy]");
			}
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Delete Data From Vouchers Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	/// <summary>
	/// For Delete Record From Vouchers Table It Depend Upon Data In The Selected Fields. [ Developed By Sajjad ]
	/// </summary>
	public int DeleteWhereMulti(params VouchersFields[] Target)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			SQL = "Delete From [Vouchers] Where ";
			int count=Target.GetLength(0);
			for (int i = 0; i < count; i++)
			{
				if(VouchersFields.ID == Target[i] )
				SQL += "[ID] =0" + _ID;
					else if(VouchersFields.VoucherNo == Target[i] )
				SQL += "[VoucherNo] =0" + _VoucherNo;
					else if(VouchersFields.TypeID == Target[i] )
				SQL += "[TypeID] =0" + _TypeID;
					else if(VouchersFields.CurrentDate == Target[i] )
				SQL += "[CurrentDate] ='" + _CurrentDate.Month + "/" + _CurrentDate.Day + "/" + _CurrentDate.Year + "'";
					else if(VouchersFields.Description == Target[i] )
				SQL += "[Description] =' " + _Description.Trim() + "'";
					else if(VouchersFields.IsPosted == Target[i] )
				SQL += "[IsPosted] = " + _IsPosted.ToString();
					else if(VouchersFields.EnterBy == Target[i] )
				SQL += "[EnterBy] =' " + _EnterBy.Trim() + "'";
					else if(VouchersFields.PostBy == Target[i] )
				SQL += "[PostBy] =' " + _PostBy.Trim() + "'";
				else if(VouchersFields.AND__ == Target[i] )
					SQL += " AND ";
				else if(VouchersFields.OR__ == Target[i] )
					SQL += " OR ";
			}
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Delete Data From Vouchers Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	#endregion

	#endregion

}