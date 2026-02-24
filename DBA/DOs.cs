using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.IO;

/// <summary>
/// List Of All Fields Of DOs Table. [ Developed By Sajjad ]
/// </summary>
public enum DOsFields
{

	ID, LPONo, JobNo, DODate, Supplier, DONo, Description, Unit, Quantity, Price, AND__, OR__
	
}

/// <summary>
/// Class Extract From Table DOs. [ Developed By Sajjad ]
/// </summary>
partial class DOs
{

	#region Define Variables

	private int _ID;	//INTEGER(10)
	private string _LPONo;	//VARCHAR(255)
	private string _JobNo;	//VARCHAR(255)
	private DateTime _DODate;	//DATE TIME(23)
	private string _Supplier;	//VARCHAR(255)
	private string _DONo;	//VARCHAR(255)
	private string _Description;	//VARCHAR(255)
	private string _Unit;	//VARCHAR(255)
	private int _Quantity;	//INTEGER(10)
	private float _Price;	//FLOAT(53)

	#endregion

	#region Constructors

	public DOs()
	{

		InitilizeVariables();

	}
	public DOs(int c_ID)
	{

		#region Assigning Values

		_ID = c_ID;
		DataTable Ds;
		Ds = GetWhere(DOsFields.ID, CND.EQUAL);
		if (Ds == null || Ds.Rows.Count < 1)
			throw new Exception(DOsFields.ID.ToString() + " = " + _ID + "Not Found!");
		InitilizeVariables();
		if (Ds.Rows[0]["ID"] != DBNull.Value)
				_ID = int.Parse(Ds.Rows[0]["ID"].ToString());
		if (Ds.Rows[0]["LPONo"] != DBNull.Value)
				_LPONo = Ds.Rows[0]["LPONo"].ToString().Trim();
		if (Ds.Rows[0]["JobNo"] != DBNull.Value)
				_JobNo = Ds.Rows[0]["JobNo"].ToString().Trim();
		if (Ds.Rows[0]["DODate"] != DBNull.Value)
				_DODate = DateTime.Parse(Ds.Rows[0]["DODate"].ToString());
		if (Ds.Rows[0]["Supplier"] != DBNull.Value)
				_Supplier = Ds.Rows[0]["Supplier"].ToString().Trim();
		if (Ds.Rows[0]["DONo"] != DBNull.Value)
				_DONo = Ds.Rows[0]["DONo"].ToString().Trim();
		if (Ds.Rows[0]["Description"] != DBNull.Value)
				_Description = Ds.Rows[0]["Description"].ToString().Trim();
		if (Ds.Rows[0]["Unit"] != DBNull.Value)
				_Unit = Ds.Rows[0]["Unit"].ToString().Trim();
		if (Ds.Rows[0]["Quantity"] != DBNull.Value)
				_Quantity = int.Parse(Ds.Rows[0]["Quantity"].ToString());
		if (Ds.Rows[0]["Price"] != DBNull.Value)
				_Price = float.Parse(Ds.Rows[0]["Price"].ToString());

		#endregion
	
	}

	#endregion

	#region Properties

	public int ID
	{
		get{ return _ID; }
		set{ _ID = value; }
	 }
	public string LPONo
	{
		get{ return _LPONo.Trim(); }
		set{ _LPONo = value.Trim(); }
	}
	public string JobNo
	{
		get{ return _JobNo.Trim(); }
		set{ _JobNo = value.Trim(); }
	}
	public DateTime DODate
	{
		get{ return _DODate; }
		set{ _DODate = value; }
	}
	public string Supplier
	{
		get{ return _Supplier.Trim(); }
		set{ _Supplier = value.Trim(); }
	}
	public string DONo
	{
		get{ return _DONo.Trim(); }
		set{ _DONo = value.Trim(); }
	}
	public string Description
	{
		get{ return _Description.Trim(); }
		set{ _Description = value.Trim(); }
	}
	public string Unit
	{
		get{ return _Unit.Trim(); }
		set{ _Unit = value.Trim(); }
	}
	public int Quantity
	{
		get{ return _Quantity; }
		set{ _Quantity = value; }
	 }
	public float Price
	{
		get{ return _Price; }
		set{ _Price = value; }
	}


	#endregion

	#region Methods

	#region Get Data Methods


	/// <summary>
	/// For Get All From DOs Table's Selected Field. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetAll()
	{
		DataSet Ds;
		string SQL;
		try
		{
			SQL = "select * from [DOs]";
			Ds = DBA.ExecuteQuery( SQL );
			if( Ds.Tables.Count == 0 || Ds.Tables[0].Rows.Count == 0 )
				return null;
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From DOs Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// For Get Data From DOs Table's Selected Field Base On Condition That You Give. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetWhere(DOsFields Target, CND Con)
	{
		DataSet Ds = new DataSet();
		string SQL = "";
		try
		{
			SQL = "Select * From [DOs] Where ";
			if(DOsFields.ID == Target )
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
			else if(DOsFields.LPONo == Target )
			{
				SQL += " [LPONo] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _LPONo.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _LPONo.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [LPONo]");
			}
			else if(DOsFields.JobNo == Target )
			{
				SQL += " [JobNo] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _JobNo.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _JobNo.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [JobNo]");
			}
			else if(DOsFields.DODate == Target )
			{
				SQL += " [DODate] ";
				if(CND.EQUAL == Con )
					SQL += "  = '" + _DODate.ToShortDateString() + "'";
				else if(CND.GREATER == Con )
					SQL += "  > '" + _DODate.ToShortDateString() + "'";
				else if(CND.LESS == Con )
					SQL += "  < '" + _DODate.ToShortDateString() + "'";
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += "  >= '" + _DODate.ToShortDateString() + "'";
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += "  <= '" + _DODate.ToShortDateString() + "'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [DODate]");
			}
			else if(DOsFields.Supplier == Target )
			{
				SQL += " [Supplier] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _Supplier.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _Supplier.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Supplier]");
			}
			else if(DOsFields.DONo == Target )
			{
				SQL += " [DONo] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _DONo.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _DONo.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [DONo]");
			}
			else if(DOsFields.Description == Target )
			{
				SQL += " [Description] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _Description.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _Description.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Description]");
			}
			else if(DOsFields.Unit == Target )
			{
				SQL += " [Unit] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _Unit.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _Unit.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Unit]");
			}
			else if(DOsFields.Quantity == Target )
			{
				SQL += " [Quantity] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _Quantity;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _Quantity;
				else if(CND.LESS == Con )
					SQL += " < 0" + _Quantity;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _Quantity;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _Quantity;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Quantity]");
			}
			else if(DOsFields.Price == Target )
			{
				SQL += " [Price] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _Price;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _Price;
				else if(CND.LESS == Con )
					SQL += " < 0" + _Price;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _Price;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _Price;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Price]");
			}
			Ds = DBA.ExecuteQuery( SQL );
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From DOs Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// Get DOs Class Objects Array (For Report Use Only). [ Develop By Sajjad ]
	/// </summary>
	/// <param name="dataTable">Data Table Must Contain DOs's Table Columns Only.</param>
	/// <returns></returns>
	public static DOs[] GetObjects(DataTable dataTable)
	{
		DOs[] obj = new DOs[dataTable.Rows.Count];
		try
		{
			for (int i = 0; i < dataTable.Rows.Count; i++)
			{
			
				obj[i] = new DOs();
				obj[i].ID = int.Parse(dataTable.Rows[i][DOsFields.ID.ToString()].ToString());
				obj[i].LPONo = dataTable.Rows[i][DOsFields.LPONo.ToString()].ToString();
				obj[i].JobNo = dataTable.Rows[i][DOsFields.JobNo.ToString()].ToString();
				obj[i].DODate = DateTime.Parse(dataTable.Rows[i][DOsFields.DODate.ToString()].ToString());
				obj[i].Supplier = dataTable.Rows[i][DOsFields.Supplier.ToString()].ToString();
				obj[i].DONo = dataTable.Rows[i][DOsFields.DONo.ToString()].ToString();
				obj[i].Description = dataTable.Rows[i][DOsFields.Description.ToString()].ToString();
				obj[i].Unit = dataTable.Rows[i][DOsFields.Unit.ToString()].ToString();
				obj[i].Quantity = int.Parse(dataTable.Rows[i][DOsFields.Quantity.ToString()].ToString());
				obj[i].Price = float.Parse(dataTable.Rows[i][DOsFields.Price.ToString()].ToString());
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Error Occure During Creating DOs Objects Array!\nSystem Exception : " + ex.Message);
		}
		return obj;
	}

	/// <summary>
	/// For Get Data From Multiple DOs Table's Fields. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetWhereMulti(params DOsFields[] Target)
	{
		DataSet Ds = new DataSet();
		string SQL = "";
		try
		{
			SQL = "Select * From [DOs] Where ";
			int count=Target.GetLength(0);
			for (int i = 0; i < count; i++)
			{
				if(DOsFields.ID == Target[i] )
				SQL += "[ID] =0" + _ID;
				 else if(DOsFields.LPONo == Target[i] )
				SQL += "[LPONo] =' " + _LPONo.Trim() + "'";
				 else if(DOsFields.JobNo == Target[i] )
				SQL += "[JobNo] =' " + _JobNo.Trim() + "'";
				 else if(DOsFields.DODate == Target[i] )
				SQL += "[DODate] ='" + _DODate.Month + "/" + _DODate.Day + "/" + _DODate.Year + "'";
				 else if(DOsFields.Supplier == Target[i] )
				SQL += "[Supplier] =' " + _Supplier.Trim() + "'";
				 else if(DOsFields.DONo == Target[i] )
				SQL += "[DONo] =' " + _DONo.Trim() + "'";
				 else if(DOsFields.Description == Target[i] )
				SQL += "[Description] =' " + _Description.Trim() + "'";
				 else if(DOsFields.Unit == Target[i] )
				SQL += "[Unit] =' " + _Unit.Trim() + "'";
				 else if(DOsFields.Quantity == Target[i] )
				SQL += "[Quantity] =0" + _Quantity;
				 else if(DOsFields.Price == Target[i] )
				SQL += "[Price] =0" + _Price;
				else if(DOsFields.AND__ == Target[i] )
					SQL += " AND ";
				else if(DOsFields.OR__ == Target[i] )
					SQL += " OR ";
				}
			Ds = DBA.ExecuteQuery( SQL );
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From DOs Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// For Get Data From Multiple DOs Table's Fields Only For String Searching. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetWhereLike(params DOsFields[] Target)
	{
		DataSet Ds = new DataSet();
		string SQL = "";
		try
		{
			SQL = "Select * From [DOs] Where ";
			int count=Target.GetLength(0);
			for (int i = 0; i < count; i++)
			{
				if(DOsFields.LPONo == Target[i] )
					SQL += "[LPONo] Like ' %" + _LPONo.Trim() + "%'";
				if(DOsFields.JobNo == Target[i] )
					SQL += "[JobNo] Like ' %" + _JobNo.Trim() + "%'";
				if(DOsFields.Supplier == Target[i] )
					SQL += "[Supplier] Like ' %" + _Supplier.Trim() + "%'";
				if(DOsFields.DONo == Target[i] )
					SQL += "[DONo] Like ' %" + _DONo.Trim() + "%'";
				if(DOsFields.Description == Target[i] )
					SQL += "[Description] Like ' %" + _Description.Trim() + "%'";
				if(DOsFields.Unit == Target[i] )
					SQL += "[Unit] Like ' %" + _Unit.Trim() + "%'";
				if (count - 1 > i)
					SQL += " AND ";
			}
			Ds = DBA.ExecuteQuery( SQL );
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From DOs Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// For Get Max Value From DOs Table's Selected Field. [ Developed By Sajjad ]
	/// </summary>
	public int GetMax(DOsFields Target)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			if(DOsFields.ID == Target )
				SQL = "SELECT Max([ID]) AS [Max Value] FROM [DOs]";
			else if(DOsFields.LPONo == Target )
				SQL = "SELECT Max([LPONo]) AS [Max Value] FROM [DOs]";
			else if(DOsFields.JobNo == Target )
				SQL = "SELECT Max([JobNo]) AS [Max Value] FROM [DOs]";
			else if(DOsFields.DODate == Target )
				SQL = "SELECT Max([DODate]) AS [Max Value] FROM [DOs]";
			else if(DOsFields.Supplier == Target )
				SQL = "SELECT Max([Supplier]) AS [Max Value] FROM [DOs]";
			else if(DOsFields.DONo == Target )
				SQL = "SELECT Max([DONo]) AS [Max Value] FROM [DOs]";
			else if(DOsFields.Description == Target )
				SQL = "SELECT Max([Description]) AS [Max Value] FROM [DOs]";
			else if(DOsFields.Unit == Target )
				SQL = "SELECT Max([Unit]) AS [Max Value] FROM [DOs]";
			else if(DOsFields.Quantity == Target )
				SQL = "SELECT Max([Quantity]) AS [Max Value] FROM [DOs]";
			else if(DOsFields.Price == Target )
				SQL = "SELECT Max([Price]) AS [Max Value] FROM [DOs]";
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
	/// For Get Missing Or Next Value From DOs Table. Field Must Be Numeric And Non-Auto. [ Developed By Sajjad ]
	/// </summary>
	public int GetNext(DOsFields Target)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			if(DOsFields.ID == Target )
				SQL = "SELECT [ID] AS [Next Value] FROM [DOs]  ORDER BY [ID]";
			else if(DOsFields.LPONo == Target )
				SQL = "SELECT [LPONo] AS [Next Value] FROM [DOs]  ORDER BY [LPONo]";
			else if(DOsFields.JobNo == Target )
				SQL = "SELECT [JobNo] AS [Next Value] FROM [DOs]  ORDER BY [JobNo]";
			else if(DOsFields.DODate == Target )
				SQL = "SELECT [DODate] AS [Next Value] FROM [DOs]  ORDER BY [DODate]";
			else if(DOsFields.Supplier == Target )
				SQL = "SELECT [Supplier] AS [Next Value] FROM [DOs]  ORDER BY [Supplier]";
			else if(DOsFields.DONo == Target )
				SQL = "SELECT [DONo] AS [Next Value] FROM [DOs]  ORDER BY [DONo]";
			else if(DOsFields.Description == Target )
				SQL = "SELECT [Description] AS [Next Value] FROM [DOs]  ORDER BY [Description]";
			else if(DOsFields.Unit == Target )
				SQL = "SELECT [Unit] AS [Next Value] FROM [DOs]  ORDER BY [Unit]";
			else if(DOsFields.Quantity == Target )
				SQL = "SELECT [Quantity] AS [Next Value] FROM [DOs]  ORDER BY [Quantity]";
			else if(DOsFields.Price == Target )
				SQL = "SELECT [Price] AS [Next Value] FROM [DOs]  ORDER BY [Price]";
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
	/// Set All Data Fields Of DOs Table Against First Field ( Primary Key ). [ Developed By Sajjad ]
	/// </summary>
	public int SetAll()
	{
		int EffectedRows;
		string SQL;
		try
		{
			SQL = "Update [DOs] Set ";
			SQL += "[LPONo] =' " + _LPONo.Trim() + "'";
			SQL += ",[JobNo] =' " + _JobNo.Trim() + "'";
			SQL += ",[DODate] ='" + _DODate.Month + "/" + _DODate.Day + "/" + _DODate.Year + "'";
			SQL += ",[Supplier] =' " + _Supplier.Trim() + "'";
			SQL += ",[DONo] =' " + _DONo.Trim() + "'";
			SQL += ",[Description] =' " + _Description.Trim() + "'";
			SQL += ",[Unit] =' " + _Unit.Trim() + "'";
			SQL += ",[Quantity] =0" + _Quantity;
			SQL += ",[Price] =0" + _Price;
			SQL += " Where [ID] = " + _ID;
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Update The DOs Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	/// <summary>
	///"UPDATE [DOs] SET [Target] = 3.9 WHERE [Source] = 1". [ Developed By Sajjad ]
	/// </summary>
	public int SetWhere(DOsFields Target, DOsFields Source, CND Con)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			SQL = "Update [DOs] Set ";
			if(DOsFields.ID == Target )
				SQL += "[ID] =0" + _ID;
			 else if(DOsFields.LPONo == Target )
				SQL += "[LPONo] =' " + _LPONo.Trim() + "'";
			 else if(DOsFields.JobNo == Target )
				SQL += "[JobNo] =' " + _JobNo.Trim() + "'";
			 else if(DOsFields.DODate == Target )
				SQL += "[DODate] ='" + _DODate.Month + "/" + _DODate.Day + "/" + _DODate.Year + "'";
			 else if(DOsFields.Supplier == Target )
				SQL += "[Supplier] =' " + _Supplier.Trim() + "'";
			 else if(DOsFields.DONo == Target )
				SQL += "[DONo] =' " + _DONo.Trim() + "'";
			 else if(DOsFields.Description == Target )
				SQL += "[Description] =' " + _Description.Trim() + "'";
			 else if(DOsFields.Unit == Target )
				SQL += "[Unit] =' " + _Unit.Trim() + "'";
			 else if(DOsFields.Quantity == Target )
				SQL += "[Quantity] =0" + _Quantity;
			 else if(DOsFields.Price == Target )
				SQL += "[Price] =0" + _Price;
			SQL += " Where ";
			if(DOsFields.ID == Source )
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
			else if(DOsFields.LPONo == Source )
			{
				SQL += " [LPONo] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _LPONo.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _LPONo.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [LPONo]");
			}
			else if(DOsFields.JobNo == Source )
			{
				SQL += " [JobNo] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _JobNo.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _JobNo.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [JobNo]");
			}
			else if(DOsFields.DODate == Target )
			{
				SQL += " [DODate] ";
				if(CND.EQUAL == Con )
					SQL += "  = '" + _DODate.ToShortDateString() + "'";
				else if(CND.GREATER == Con )
					SQL += "  > '" + _DODate.ToShortDateString() + "'";
				else if(CND.LESS == Con )
					SQL += "  < '" + _DODate.ToShortDateString() + "'";
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += "  >= '" + _DODate.ToShortDateString() + "'";
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += "  <= '" + _DODate.ToShortDateString() + "'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [DODate]");
			}
			else if(DOsFields.Supplier == Source )
			{
				SQL += " [Supplier] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _Supplier.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _Supplier.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Supplier]");
			}
			else if(DOsFields.DONo == Source )
			{
				SQL += " [DONo] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _DONo.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _DONo.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [DONo]");
			}
			else if(DOsFields.Description == Source )
			{
				SQL += " [Description] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _Description.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _Description.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Description]");
			}
			else if(DOsFields.Unit == Source )
			{
				SQL += " [Unit] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _Unit.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _Unit.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Unit]");
			}
			else if(DOsFields.Quantity == Source )
			{
				SQL += " [Quantity] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _Quantity;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _Quantity;
				else if(CND.LESS == Con )
					SQL += " < 0" + _Quantity;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _Quantity;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _Quantity;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Quantity]");
			}
			else if(DOsFields.Price == Source )
			{
				SQL += " [Price] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _Price;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _Price;
				else if(CND.LESS == Con )
					SQL += " < 0" + _Price;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _Price;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _Price;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Price]");
			}
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Update The DOs Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	#endregion

	#region Other Methods

	/// <summary>
	/// For Add New Record In DOs Table. [ Developed By Sajjad ]
	/// </summary>
	public int NewDOs()
	{
		int EffectedRows;
		string SQL;
		try
		{
			if (_ID == -1)
				_ID = GetMax(DOsFields.ID) + 1;
			SQL = "Insert into [DOs](";
			SQL += " [ID]";
			SQL += ",[LPONo]";
			SQL += ",[JobNo]";
			SQL += ",[DODate]";
			SQL += ",[Supplier]";
			SQL += ",[DONo]";
			SQL += ",[Description]";
			SQL += ",[Unit]";
			SQL += ",[Quantity]";
			SQL += ",[Price]";
			SQL += ") values(";
			SQL += "0"+ _ID;
			SQL += ",' "+ _LPONo.Trim() + "'";
			SQL += ",' "+ _JobNo.Trim() + "'";
			SQL += ",'" + _DODate.Month + "/" + _DODate.Day + "/" + _DODate.Year + "'";
			SQL += ",' "+ _Supplier.Trim() + "'";
			SQL += ",' "+ _DONo.Trim() + "'";
			SQL += ",' "+ _Description.Trim() + "'";
			SQL += ",' "+ _Unit.Trim() + "'";
			SQL += ",0"+ _Quantity;
			SQL += ",0"+ _Price;
			SQL += ")";
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Insert New Record In DOs Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	/// <summary>
	/// For ReSet All Field In DOs Class Object. [ Developed By Sajjad ]
	/// </summary>
	public void InitilizeVariables()
	{
		_ID = 0;
		_LPONo = "";
		_JobNo = "";
		_DODate = DateTime.Now;
		_Supplier = "";
		_DONo = "";
		_Description = "";
		_Unit = "";
		_Quantity = 0;
		_Price = 0;

	}

	/// <summary>
	/// For Delete Record From DOs Table It Depend Upon Data In The Selected Field. [ Developed By Sajjad ]
	/// </summary>
	public int DeleteWhere(DOsFields Target, CND Con)
	{
		int EffectedRows = -1;
		string SQL;
		try
		{
			SQL = "Delete From [DOs] Where ";
			if(DOsFields.ID == Target )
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
			else if(DOsFields.LPONo == Target )
			{
				SQL += " [LPONo] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _LPONo.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _LPONo.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [LPONo]");
			}
			else if(DOsFields.JobNo == Target )
			{
				SQL += " [JobNo] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _JobNo.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _JobNo.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [JobNo]");
			}
			else if(DOsFields.DODate == Target )
			{
				SQL += " [DODate] ";
				if(CND.EQUAL == Con )
					SQL += "  = '" + _DODate.ToShortDateString() + "'";
				else if(CND.GREATER == Con )
					SQL += "  > '" + _DODate.ToShortDateString() + "'";
				else if(CND.LESS == Con )
					SQL += "  < '" + _DODate.ToShortDateString() + "'";
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += "  >= '" + _DODate.ToShortDateString() + "'";
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += "  <= '" + _DODate.ToShortDateString() + "'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [DODate]");
			}
			else if(DOsFields.Supplier == Target )
			{
				SQL += " [Supplier] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _Supplier.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _Supplier.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Supplier]");
			}
			else if(DOsFields.DONo == Target )
			{
				SQL += " [DONo] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _DONo.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _DONo.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [DONo]");
			}
			else if(DOsFields.Description == Target )
			{
				SQL += " [Description] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _Description.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _Description.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Description]");
			}
			else if(DOsFields.Unit == Target )
			{
				SQL += " [Unit] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _Unit.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _Unit.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Unit]");
			}
			else if(DOsFields.Quantity == Target )
			{
				SQL += " [Quantity] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _Quantity;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _Quantity;
				else if(CND.LESS == Con )
					SQL += " < 0" + _Quantity;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _Quantity;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _Quantity;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Quantity]");
			}
			else if(DOsFields.Price == Target )
			{
				SQL += " [Price] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _Price;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _Price;
				else if(CND.LESS == Con )
					SQL += " < 0" + _Price;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _Price;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _Price;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Price]");
			}
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Delete Data From DOs Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	/// <summary>
	/// For Delete Record From DOs Table It Depend Upon Data In The Selected Fields. [ Developed By Sajjad ]
	/// </summary>
	public int DeleteWhereMulti(params DOsFields[] Target)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			SQL = "Delete From [DOs] Where ";
			int count=Target.GetLength(0);
			for (int i = 0; i < count; i++)
			{
				if(DOsFields.ID == Target[i] )
				SQL += "[ID] =0" + _ID;
					else if(DOsFields.LPONo == Target[i] )
				SQL += "[LPONo] =' " + _LPONo.Trim() + "'";
					else if(DOsFields.JobNo == Target[i] )
				SQL += "[JobNo] =' " + _JobNo.Trim() + "'";
					else if(DOsFields.DODate == Target[i] )
				SQL += "[DODate] ='" + _DODate.Month + "/" + _DODate.Day + "/" + _DODate.Year + "'";
					else if(DOsFields.Supplier == Target[i] )
				SQL += "[Supplier] =' " + _Supplier.Trim() + "'";
					else if(DOsFields.DONo == Target[i] )
				SQL += "[DONo] =' " + _DONo.Trim() + "'";
					else if(DOsFields.Description == Target[i] )
				SQL += "[Description] =' " + _Description.Trim() + "'";
					else if(DOsFields.Unit == Target[i] )
				SQL += "[Unit] =' " + _Unit.Trim() + "'";
					else if(DOsFields.Quantity == Target[i] )
				SQL += "[Quantity] =0" + _Quantity;
					else if(DOsFields.Price == Target[i] )
				SQL += "[Price] =0" + _Price;
				else if(DOsFields.AND__ == Target[i] )
					SQL += " AND ";
				else if(DOsFields.OR__ == Target[i] )
					SQL += " OR ";
			}
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Delete Data From DOs Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	#endregion

	#endregion

}