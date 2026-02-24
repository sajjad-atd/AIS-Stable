using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.IO;

/// <summary>
/// List Of All Fields Of Suppliers Table. [ Developed By Sajjad ]
/// </summary>
public enum SuppliersFields
{

	ID, CompanyName, SupplierName, PhoneNo, MobileNo, FAXNo, POBox, Address, AND__, OR__
	
}

/// <summary>
/// Class Extract From Table Suppliers. [ Developed By Sajjad ]
/// </summary>
partial class Suppliers
{

	#region Define Variables

	private int _ID;	//INTEGER(10)
	private string _CompanyName;	//VARCHAR(255)
	private string _SupplierName;	//VARCHAR(255)
	private string _PhoneNo;	//VARCHAR(255)
	private string _MobileNo;	//VARCHAR(255)
	private string _FAXNo;	//VARCHAR(255)
	private string _POBox;	//VARCHAR(255)
	private string _Address;	//VARCHAR(255)

	#endregion

	#region Constructors

	public Suppliers()
	{

		InitilizeVariables();

	}
	public Suppliers(int c_ID)
	{

		#region Assigning Values

		_ID = c_ID;
		DataTable Ds;
		Ds = GetWhere(SuppliersFields.ID, CND.EQUAL);
		if (Ds == null || Ds.Rows.Count < 1)
			throw new Exception(SuppliersFields.ID.ToString() + " = " + _ID + "Not Found!");
		InitilizeVariables();
		if (Ds.Rows[0]["ID"] != DBNull.Value)
				_ID = int.Parse(Ds.Rows[0]["ID"].ToString());
		if (Ds.Rows[0]["CompanyName"] != DBNull.Value)
				_CompanyName = Ds.Rows[0]["CompanyName"].ToString().Trim();
		if (Ds.Rows[0]["SupplierName"] != DBNull.Value)
				_SupplierName = Ds.Rows[0]["SupplierName"].ToString().Trim();
		if (Ds.Rows[0]["PhoneNo"] != DBNull.Value)
				_PhoneNo = Ds.Rows[0]["PhoneNo"].ToString().Trim();
		if (Ds.Rows[0]["MobileNo"] != DBNull.Value)
				_MobileNo = Ds.Rows[0]["MobileNo"].ToString().Trim();
		if (Ds.Rows[0]["FAXNo"] != DBNull.Value)
				_FAXNo = Ds.Rows[0]["FAXNo"].ToString().Trim();
		if (Ds.Rows[0]["POBox"] != DBNull.Value)
				_POBox = Ds.Rows[0]["POBox"].ToString().Trim();
		if (Ds.Rows[0]["Address"] != DBNull.Value)
				_Address = Ds.Rows[0]["Address"].ToString().Trim();

		#endregion
	
	}

	#endregion

	#region Properties

	public int ID
	{
		get{ return _ID; }
		set{ _ID = value; }
	 }
	public string CompanyName
	{
		get{ return _CompanyName.Trim(); }
		set{ _CompanyName = value.Trim(); }
	}
	public string SupplierName
	{
		get{ return _SupplierName.Trim(); }
		set{ _SupplierName = value.Trim(); }
	}
	public string PhoneNo
	{
		get{ return _PhoneNo.Trim(); }
		set{ _PhoneNo = value.Trim(); }
	}
	public string MobileNo
	{
		get{ return _MobileNo.Trim(); }
		set{ _MobileNo = value.Trim(); }
	}
	public string FAXNo
	{
		get{ return _FAXNo.Trim(); }
		set{ _FAXNo = value.Trim(); }
	}
	public string POBox
	{
		get{ return _POBox.Trim(); }
		set{ _POBox = value.Trim(); }
	}
	public string Address
	{
		get{ return _Address.Trim(); }
		set{ _Address = value.Trim(); }
	}


	#endregion

	#region Methods

	#region Get Data Methods


	/// <summary>
	/// For Get All From Suppliers Table's Selected Field. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetAll()
	{
		DataSet Ds;
		string SQL;
		try
		{
			SQL = "select * from [Suppliers]";
			Ds = DBA.ExecuteQuery( SQL );
			if( Ds.Tables.Count == 0 || Ds.Tables[0].Rows.Count == 0 )
				return null;
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From Suppliers Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// For Get Data From Suppliers Table's Selected Field Base On Condition That You Give. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetWhere(SuppliersFields Target, CND Con)
	{
		DataSet Ds = new DataSet();
		string SQL = "";
		try
		{
			SQL = "Select * From [Suppliers] Where ";
			if(SuppliersFields.ID == Target )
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
			else if(SuppliersFields.CompanyName == Target )
			{
				SQL += " [CompanyName] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _CompanyName.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _CompanyName.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [CompanyName]");
			}
			else if(SuppliersFields.SupplierName == Target )
			{
				SQL += " [SupplierName] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _SupplierName.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _SupplierName.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [SupplierName]");
			}
			else if(SuppliersFields.PhoneNo == Target )
			{
				SQL += " [PhoneNo] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _PhoneNo.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _PhoneNo.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [PhoneNo]");
			}
			else if(SuppliersFields.MobileNo == Target )
			{
				SQL += " [MobileNo] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _MobileNo.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _MobileNo.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [MobileNo]");
			}
			else if(SuppliersFields.FAXNo == Target )
			{
				SQL += " [FAXNo] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _FAXNo.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _FAXNo.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [FAXNo]");
			}
			else if(SuppliersFields.POBox == Target )
			{
				SQL += " [POBox] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _POBox.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _POBox.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [POBox]");
			}
			else if(SuppliersFields.Address == Target )
			{
				SQL += " [Address] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _Address.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _Address.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Address]");
			}
			Ds = DBA.ExecuteQuery( SQL );
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From Suppliers Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// Get Suppliers Class Objects Array (For Report Use Only). [ Develop By Sajjad ]
	/// </summary>
	/// <param name="dataTable">Data Table Must Contain Suppliers's Table Columns Only.</param>
	/// <returns></returns>
	public static Suppliers[] GetObjects(DataTable dataTable)
	{
		Suppliers[] obj = new Suppliers[dataTable.Rows.Count];
		try
		{
			for (int i = 0; i < dataTable.Rows.Count; i++)
			{
			
				obj[i] = new Suppliers();
				obj[i].ID = int.Parse(dataTable.Rows[i][SuppliersFields.ID.ToString()].ToString());
				obj[i].CompanyName = dataTable.Rows[i][SuppliersFields.CompanyName.ToString()].ToString();
				obj[i].SupplierName = dataTable.Rows[i][SuppliersFields.SupplierName.ToString()].ToString();
				obj[i].PhoneNo = dataTable.Rows[i][SuppliersFields.PhoneNo.ToString()].ToString();
				obj[i].MobileNo = dataTable.Rows[i][SuppliersFields.MobileNo.ToString()].ToString();
				obj[i].FAXNo = dataTable.Rows[i][SuppliersFields.FAXNo.ToString()].ToString();
				obj[i].POBox = dataTable.Rows[i][SuppliersFields.POBox.ToString()].ToString();
				obj[i].Address = dataTable.Rows[i][SuppliersFields.Address.ToString()].ToString();
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Error Occure During Creating Suppliers Objects Array!\nSystem Exception : " + ex.Message);
		}
		return obj;
	}

	/// <summary>
	/// For Get Data From Multiple Suppliers Table's Fields. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetWhereMulti(params SuppliersFields[] Target)
	{
		DataSet Ds = new DataSet();
		string SQL = "";
		try
		{
			SQL = "Select * From [Suppliers] Where ";
			int count=Target.GetLength(0);
			for (int i = 0; i < count; i++)
			{
				if(SuppliersFields.ID == Target[i] )
				SQL += "[ID] =0" + _ID;
				 else if(SuppliersFields.CompanyName == Target[i] )
				SQL += "[CompanyName] =' " + _CompanyName.Trim() + "'";
				 else if(SuppliersFields.SupplierName == Target[i] )
				SQL += "[SupplierName] =' " + _SupplierName.Trim() + "'";
				 else if(SuppliersFields.PhoneNo == Target[i] )
				SQL += "[PhoneNo] =' " + _PhoneNo.Trim() + "'";
				 else if(SuppliersFields.MobileNo == Target[i] )
				SQL += "[MobileNo] =' " + _MobileNo.Trim() + "'";
				 else if(SuppliersFields.FAXNo == Target[i] )
				SQL += "[FAXNo] =' " + _FAXNo.Trim() + "'";
				 else if(SuppliersFields.POBox == Target[i] )
				SQL += "[POBox] =' " + _POBox.Trim() + "'";
				 else if(SuppliersFields.Address == Target[i] )
				SQL += "[Address] =' " + _Address.Trim() + "'";
				else if(SuppliersFields.AND__ == Target[i] )
					SQL += " AND ";
				else if(SuppliersFields.OR__ == Target[i] )
					SQL += " OR ";
				}
			Ds = DBA.ExecuteQuery( SQL );
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From Suppliers Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// For Get Data From Multiple Suppliers Table's Fields Only For String Searching. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetWhereLike(params SuppliersFields[] Target)
	{
		DataSet Ds = new DataSet();
		string SQL = "";
		try
		{
			SQL = "Select * From [Suppliers] Where ";
			int count=Target.GetLength(0);
			for (int i = 0; i < count; i++)
			{
				if(SuppliersFields.CompanyName == Target[i] )
					SQL += "[CompanyName] Like ' %" + _CompanyName.Trim() + "%'";
				if(SuppliersFields.SupplierName == Target[i] )
					SQL += "[SupplierName] Like ' %" + _SupplierName.Trim() + "%'";
				if(SuppliersFields.PhoneNo == Target[i] )
					SQL += "[PhoneNo] Like ' %" + _PhoneNo.Trim() + "%'";
				if(SuppliersFields.MobileNo == Target[i] )
					SQL += "[MobileNo] Like ' %" + _MobileNo.Trim() + "%'";
				if(SuppliersFields.FAXNo == Target[i] )
					SQL += "[FAXNo] Like ' %" + _FAXNo.Trim() + "%'";
				if(SuppliersFields.POBox == Target[i] )
					SQL += "[POBox] Like ' %" + _POBox.Trim() + "%'";
				if(SuppliersFields.Address == Target[i] )
					SQL += "[Address] Like ' %" + _Address.Trim() + "%'";
				if (count - 1 > i)
					SQL += " AND ";
			}
			Ds = DBA.ExecuteQuery( SQL );
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From Suppliers Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// For Get Max Value From Suppliers Table's Selected Field. [ Developed By Sajjad ]
	/// </summary>
	public int GetMax(SuppliersFields Target)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			if(SuppliersFields.ID == Target )
				SQL = "SELECT Max([ID]) AS [Max Value] FROM [Suppliers]";
			else if(SuppliersFields.CompanyName == Target )
				SQL = "SELECT Max([CompanyName]) AS [Max Value] FROM [Suppliers]";
			else if(SuppliersFields.SupplierName == Target )
				SQL = "SELECT Max([SupplierName]) AS [Max Value] FROM [Suppliers]";
			else if(SuppliersFields.PhoneNo == Target )
				SQL = "SELECT Max([PhoneNo]) AS [Max Value] FROM [Suppliers]";
			else if(SuppliersFields.MobileNo == Target )
				SQL = "SELECT Max([MobileNo]) AS [Max Value] FROM [Suppliers]";
			else if(SuppliersFields.FAXNo == Target )
				SQL = "SELECT Max([FAXNo]) AS [Max Value] FROM [Suppliers]";
			else if(SuppliersFields.POBox == Target )
				SQL = "SELECT Max([POBox]) AS [Max Value] FROM [Suppliers]";
			else if(SuppliersFields.Address == Target )
				SQL = "SELECT Max([Address]) AS [Max Value] FROM [Suppliers]";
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
	/// For Get Missing Or Next Value From Suppliers Table. Field Must Be Numeric And Non-Auto. [ Developed By Sajjad ]
	/// </summary>
	public int GetNext(SuppliersFields Target)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			if(SuppliersFields.ID == Target )
				SQL = "SELECT [ID] AS [Next Value] FROM [Suppliers]  ORDER BY [ID]";
			else if(SuppliersFields.CompanyName == Target )
				SQL = "SELECT [CompanyName] AS [Next Value] FROM [Suppliers]  ORDER BY [CompanyName]";
			else if(SuppliersFields.SupplierName == Target )
				SQL = "SELECT [SupplierName] AS [Next Value] FROM [Suppliers]  ORDER BY [SupplierName]";
			else if(SuppliersFields.PhoneNo == Target )
				SQL = "SELECT [PhoneNo] AS [Next Value] FROM [Suppliers]  ORDER BY [PhoneNo]";
			else if(SuppliersFields.MobileNo == Target )
				SQL = "SELECT [MobileNo] AS [Next Value] FROM [Suppliers]  ORDER BY [MobileNo]";
			else if(SuppliersFields.FAXNo == Target )
				SQL = "SELECT [FAXNo] AS [Next Value] FROM [Suppliers]  ORDER BY [FAXNo]";
			else if(SuppliersFields.POBox == Target )
				SQL = "SELECT [POBox] AS [Next Value] FROM [Suppliers]  ORDER BY [POBox]";
			else if(SuppliersFields.Address == Target )
				SQL = "SELECT [Address] AS [Next Value] FROM [Suppliers]  ORDER BY [Address]";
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
	/// Set All Data Fields Of Suppliers Table Against First Field ( Primary Key ). [ Developed By Sajjad ]
	/// </summary>
	public int SetAll()
	{
		int EffectedRows;
		string SQL;
		try
		{
			SQL = "Update [Suppliers] Set ";
			SQL += "[CompanyName] =' " + _CompanyName.Trim() + "'";
			SQL += ",[SupplierName] =' " + _SupplierName.Trim() + "'";
			SQL += ",[PhoneNo] =' " + _PhoneNo.Trim() + "'";
			SQL += ",[MobileNo] =' " + _MobileNo.Trim() + "'";
			SQL += ",[FAXNo] =' " + _FAXNo.Trim() + "'";
			SQL += ",[POBox] =' " + _POBox.Trim() + "'";
			SQL += ",[Address] =' " + _Address.Trim() + "'";
			SQL += " Where [ID] = " + _ID;
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Update The Suppliers Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	/// <summary>
	///"UPDATE [Suppliers] SET [Target] = 3.9 WHERE [Source] = 1". [ Developed By Sajjad ]
	/// </summary>
	public int SetWhere(SuppliersFields Target, SuppliersFields Source, CND Con)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			SQL = "Update [Suppliers] Set ";
			if(SuppliersFields.ID == Target )
				SQL += "[ID] =0" + _ID;
			 else if(SuppliersFields.CompanyName == Target )
				SQL += "[CompanyName] =' " + _CompanyName.Trim() + "'";
			 else if(SuppliersFields.SupplierName == Target )
				SQL += "[SupplierName] =' " + _SupplierName.Trim() + "'";
			 else if(SuppliersFields.PhoneNo == Target )
				SQL += "[PhoneNo] =' " + _PhoneNo.Trim() + "'";
			 else if(SuppliersFields.MobileNo == Target )
				SQL += "[MobileNo] =' " + _MobileNo.Trim() + "'";
			 else if(SuppliersFields.FAXNo == Target )
				SQL += "[FAXNo] =' " + _FAXNo.Trim() + "'";
			 else if(SuppliersFields.POBox == Target )
				SQL += "[POBox] =' " + _POBox.Trim() + "'";
			 else if(SuppliersFields.Address == Target )
				SQL += "[Address] =' " + _Address.Trim() + "'";
			SQL += " Where ";
			if(SuppliersFields.ID == Source )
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
			else if(SuppliersFields.CompanyName == Source )
			{
				SQL += " [CompanyName] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _CompanyName.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _CompanyName.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [CompanyName]");
			}
			else if(SuppliersFields.SupplierName == Source )
			{
				SQL += " [SupplierName] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _SupplierName.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _SupplierName.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [SupplierName]");
			}
			else if(SuppliersFields.PhoneNo == Source )
			{
				SQL += " [PhoneNo] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _PhoneNo.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _PhoneNo.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [PhoneNo]");
			}
			else if(SuppliersFields.MobileNo == Source )
			{
				SQL += " [MobileNo] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _MobileNo.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _MobileNo.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [MobileNo]");
			}
			else if(SuppliersFields.FAXNo == Source )
			{
				SQL += " [FAXNo] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _FAXNo.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _FAXNo.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [FAXNo]");
			}
			else if(SuppliersFields.POBox == Source )
			{
				SQL += " [POBox] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _POBox.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _POBox.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [POBox]");
			}
			else if(SuppliersFields.Address == Source )
			{
				SQL += " [Address] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _Address.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _Address.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Address]");
			}
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Update The Suppliers Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	#endregion

	#region Other Methods

	/// <summary>
	/// For Add New Record In Suppliers Table. [ Developed By Sajjad ]
	/// </summary>
	public int NewSuppliers()
	{
		int EffectedRows;
		string SQL;
		try
		{
			if (_ID == -1)
				_ID = GetMax(SuppliersFields.ID) + 1;
			SQL = "Insert into [Suppliers](";
			SQL += " [ID]";
			SQL += ",[CompanyName]";
			SQL += ",[SupplierName]";
			SQL += ",[PhoneNo]";
			SQL += ",[MobileNo]";
			SQL += ",[FAXNo]";
			SQL += ",[POBox]";
			SQL += ",[Address]";
			SQL += ") values(";
			SQL += "0"+ _ID;
			SQL += ",' "+ _CompanyName.Trim() + "'";
			SQL += ",' "+ _SupplierName.Trim() + "'";
			SQL += ",' "+ _PhoneNo.Trim() + "'";
			SQL += ",' "+ _MobileNo.Trim() + "'";
			SQL += ",' "+ _FAXNo.Trim() + "'";
			SQL += ",' "+ _POBox.Trim() + "'";
			SQL += ",' "+ _Address.Trim() + "'";
			SQL += ")";
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Insert New Record In Suppliers Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	/// <summary>
	/// For ReSet All Field In Suppliers Class Object. [ Developed By Sajjad ]
	/// </summary>
	public void InitilizeVariables()
	{
		_ID = 0;
		_CompanyName = "";
		_SupplierName = "";
		_PhoneNo = "";
		_MobileNo = "";
		_FAXNo = "";
		_POBox = "";
		_Address = "";

	}

	/// <summary>
	/// For Delete Record From Suppliers Table It Depend Upon Data In The Selected Field. [ Developed By Sajjad ]
	/// </summary>
	public int DeleteWhere(SuppliersFields Target, CND Con)
	{
		int EffectedRows = -1;
		string SQL;
		try
		{
			SQL = "Delete From [Suppliers] Where ";
			if(SuppliersFields.ID == Target )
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
			else if(SuppliersFields.CompanyName == Target )
			{
				SQL += " [CompanyName] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _CompanyName.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _CompanyName.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [CompanyName]");
			}
			else if(SuppliersFields.SupplierName == Target )
			{
				SQL += " [SupplierName] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _SupplierName.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _SupplierName.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [SupplierName]");
			}
			else if(SuppliersFields.PhoneNo == Target )
			{
				SQL += " [PhoneNo] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _PhoneNo.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _PhoneNo.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [PhoneNo]");
			}
			else if(SuppliersFields.MobileNo == Target )
			{
				SQL += " [MobileNo] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _MobileNo.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _MobileNo.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [MobileNo]");
			}
			else if(SuppliersFields.FAXNo == Target )
			{
				SQL += " [FAXNo] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _FAXNo.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _FAXNo.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [FAXNo]");
			}
			else if(SuppliersFields.POBox == Target )
			{
				SQL += " [POBox] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _POBox.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _POBox.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [POBox]");
			}
			else if(SuppliersFields.Address == Target )
			{
				SQL += " [Address] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _Address.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _Address.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Address]");
			}
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Delete Data From Suppliers Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	/// <summary>
	/// For Delete Record From Suppliers Table It Depend Upon Data In The Selected Fields. [ Developed By Sajjad ]
	/// </summary>
	public int DeleteWhereMulti(params SuppliersFields[] Target)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			SQL = "Delete From [Suppliers] Where ";
			int count=Target.GetLength(0);
			for (int i = 0; i < count; i++)
			{
				if(SuppliersFields.ID == Target[i] )
				SQL += "[ID] =0" + _ID;
					else if(SuppliersFields.CompanyName == Target[i] )
				SQL += "[CompanyName] =' " + _CompanyName.Trim() + "'";
					else if(SuppliersFields.SupplierName == Target[i] )
				SQL += "[SupplierName] =' " + _SupplierName.Trim() + "'";
					else if(SuppliersFields.PhoneNo == Target[i] )
				SQL += "[PhoneNo] =' " + _PhoneNo.Trim() + "'";
					else if(SuppliersFields.MobileNo == Target[i] )
				SQL += "[MobileNo] =' " + _MobileNo.Trim() + "'";
					else if(SuppliersFields.FAXNo == Target[i] )
				SQL += "[FAXNo] =' " + _FAXNo.Trim() + "'";
					else if(SuppliersFields.POBox == Target[i] )
				SQL += "[POBox] =' " + _POBox.Trim() + "'";
					else if(SuppliersFields.Address == Target[i] )
				SQL += "[Address] =' " + _Address.Trim() + "'";
				else if(SuppliersFields.AND__ == Target[i] )
					SQL += " AND ";
				else if(SuppliersFields.OR__ == Target[i] )
					SQL += " OR ";
			}
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Delete Data From Suppliers Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	#endregion

	#endregion

}