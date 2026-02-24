using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.IO;

/// <summary>
/// List Of All Fields Of ChequeBook Table. [ Developed By Sajjad ]
/// </summary>
public enum ChequeBookFields
{

	ID, Bank, Branch, ACNo, ChequeNo, PaidTo, IssuedBy, Date, Amount, Description, IsClear, AND__, OR__
	
}

/// <summary>
/// Class Extract From Table ChequeBook. [ Developed By Sajjad ]
/// </summary>
partial class ChequeBook
{

	#region Define Variables

	private int _ID;	//INTEGER(10)
	private string _Bank;	//VARCHAR(250)
	private string _Branch;	//VARCHAR(250)
	private string _ACNo;	//VARCHAR(250)
	private string _ChequeNo;	//VARCHAR(250)
	private string _PaidTo;	//VARCHAR(250)
	private string _IssuedBy;	//VARCHAR(250)
	private DateTime _Date;	//DATE TIME(23)
	private float _Amount;	//FLOAT(53)
	private string _Description;	//VARCHAR(250)
	private int _IsClear;	////BIT(1)

	#endregion

	#region Constructors

	public ChequeBook()
	{

		InitilizeVariables();

	}
	public ChequeBook(int c_ID)
	{

		#region Assigning Values

		_ID = c_ID;
		DataTable Ds;
		Ds = GetWhere(ChequeBookFields.ID, CND.EQUAL);
		if (Ds == null || Ds.Rows.Count < 1)
			throw new Exception(ChequeBookFields.ID.ToString() + " = " + _ID + "Not Found!");
		InitilizeVariables();
		if (Ds.Rows[0]["ID"] != DBNull.Value)
				_ID = int.Parse(Ds.Rows[0]["ID"].ToString());
		if (Ds.Rows[0]["Bank"] != DBNull.Value)
				_Bank = Ds.Rows[0]["Bank"].ToString().Trim();
		if (Ds.Rows[0]["Branch"] != DBNull.Value)
				_Branch = Ds.Rows[0]["Branch"].ToString().Trim();
		if (Ds.Rows[0]["ACNo"] != DBNull.Value)
				_ACNo = Ds.Rows[0]["ACNo"].ToString().Trim();
		if (Ds.Rows[0]["ChequeNo"] != DBNull.Value)
				_ChequeNo = Ds.Rows[0]["ChequeNo"].ToString().Trim();
		if (Ds.Rows[0]["PaidTo"] != DBNull.Value)
				_PaidTo = Ds.Rows[0]["PaidTo"].ToString().Trim();
		if (Ds.Rows[0]["IssuedBy"] != DBNull.Value)
				_IssuedBy = Ds.Rows[0]["IssuedBy"].ToString().Trim();
		if (Ds.Rows[0]["Date"] != DBNull.Value)
				_Date = DateTime.Parse(Ds.Rows[0]["Date"].ToString());
		if (Ds.Rows[0]["Amount"] != DBNull.Value)
				_Amount = float.Parse(Ds.Rows[0]["Amount"].ToString());
		if (Ds.Rows[0]["Description"] != DBNull.Value)
				_Description = Ds.Rows[0]["Description"].ToString().Trim();
		if (Ds.Rows[0]["IsClear"] != DBNull.Value)
				IsClear = bool.Parse(Ds.Rows[0]["IsClear"].ToString());

		#endregion
	
	}

	#endregion

	#region Properties

	public int ID
	{
		get{ return _ID; }
		set{ _ID = value; }
	 }
	public string Bank
	{
		get{ return _Bank.Trim(); }
		set{ _Bank = value.Trim(); }
	}
	public string Branch
	{
		get{ return _Branch.Trim(); }
		set{ _Branch = value.Trim(); }
	}
	public string ACNo
	{
		get{ return _ACNo.Trim(); }
		set{ _ACNo = value.Trim(); }
	}
	public string ChequeNo
	{
		get{ return _ChequeNo.Trim(); }
		set{ _ChequeNo = value.Trim(); }
	}
	public string PaidTo
	{
		get{ return _PaidTo.Trim(); }
		set{ _PaidTo = value.Trim(); }
	}
	public string IssuedBy
	{
		get{ return _IssuedBy.Trim(); }
		set{ _IssuedBy = value.Trim(); }
	}
	public DateTime Date
	{
		get{ return _Date; }
		set{ _Date = value; }
	}
	public float Amount
	{
		get{ return _Amount; }
		set{ _Amount = value; }
	}
	public string Description
	{
		get{ return _Description.Trim(); }
		set{ _Description = value.Trim(); }
	}
	public bool IsClear
	{
		get{ return ( _IsClear == 1 )?true:false; }
		set{ _IsClear =(value)?1:0; }
	}


	#endregion

	#region Methods

	#region Get Data Methods


	/// <summary>
	/// For Get All From ChequeBook Table's Selected Field. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetAll()
	{
		DataSet Ds;
		string SQL;
		try
		{
			SQL = "select * from [ChequeBook]";
			Ds = DBA.ExecuteQuery( SQL );
			if( Ds.Tables.Count == 0 || Ds.Tables[0].Rows.Count == 0 )
				return null;
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From ChequeBook Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// For Get Data From ChequeBook Table's Selected Field Base On Condition That You Give. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetWhere(ChequeBookFields Target, CND Con)
	{
		DataSet Ds = new DataSet();
		string SQL = "";
		try
		{
			SQL = "Select * From [ChequeBook] Where ";
			if(ChequeBookFields.ID == Target )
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
			else if(ChequeBookFields.Bank == Target )
			{
				SQL += " [Bank] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _Bank.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _Bank.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Bank]");
			}
			else if(ChequeBookFields.Branch == Target )
			{
				SQL += " [Branch] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _Branch.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _Branch.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Branch]");
			}
			else if(ChequeBookFields.ACNo == Target )
			{
				SQL += " [ACNo] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _ACNo.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _ACNo.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [ACNo]");
			}
			else if(ChequeBookFields.ChequeNo == Target )
			{
				SQL += " [ChequeNo] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _ChequeNo.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _ChequeNo.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [ChequeNo]");
			}
			else if(ChequeBookFields.PaidTo == Target )
			{
				SQL += " [PaidTo] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _PaidTo.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _PaidTo.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [PaidTo]");
			}
			else if(ChequeBookFields.IssuedBy == Target )
			{
				SQL += " [IssuedBy] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _IssuedBy.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _IssuedBy.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [IssuedBy]");
			}
			else if(ChequeBookFields.Date == Target )
			{
				SQL += " [Date] ";
				if(CND.EQUAL == Con )
					SQL += "  = '" + _Date.ToShortDateString() + "'";
				else if(CND.GREATER == Con )
					SQL += "  > '" + _Date.ToShortDateString() + "'";
				else if(CND.LESS == Con )
					SQL += "  < '" + _Date.ToShortDateString() + "'";
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += "  >= '" + _Date.ToShortDateString() + "'";
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += "  <= '" + _Date.ToShortDateString() + "'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Date]");
			}
			else if(ChequeBookFields.Amount == Target )
			{
				SQL += " [Amount] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _Amount;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _Amount;
				else if(CND.LESS == Con )
					SQL += " < 0" + _Amount;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _Amount;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _Amount;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Amount]");
			}
			else if(ChequeBookFields.Description == Target )
			{
				SQL += " [Description] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _Description.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _Description.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Description]");
			}
			 else if(ChequeBookFields.IsClear == Target )
				SQL += "[IsClear] = " + _IsClear.ToString();
			Ds = DBA.ExecuteQuery( SQL );
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From ChequeBook Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// Get ChequeBook Class Objects Array (For Report Use Only). [ Develop By Sajjad ]
	/// </summary>
	/// <param name="dataTable">Data Table Must Contain ChequeBook's Table Columns Only.</param>
	/// <returns></returns>
	public static ChequeBook[] GetObjects(DataTable dataTable)
	{
		ChequeBook[] obj = new ChequeBook[dataTable.Rows.Count];
		try
		{
			for (int i = 0; i < dataTable.Rows.Count; i++)
			{
			
				obj[i] = new ChequeBook();
				obj[i].ID = int.Parse(dataTable.Rows[i][ChequeBookFields.ID.ToString()].ToString());
				obj[i].Bank = dataTable.Rows[i][ChequeBookFields.Bank.ToString()].ToString();
				obj[i].Branch = dataTable.Rows[i][ChequeBookFields.Branch.ToString()].ToString();
				obj[i].ACNo = dataTable.Rows[i][ChequeBookFields.ACNo.ToString()].ToString();
				obj[i].ChequeNo = dataTable.Rows[i][ChequeBookFields.ChequeNo.ToString()].ToString();
				obj[i].PaidTo = dataTable.Rows[i][ChequeBookFields.PaidTo.ToString()].ToString();
				obj[i].IssuedBy = dataTable.Rows[i][ChequeBookFields.IssuedBy.ToString()].ToString();
				obj[i].Date = DateTime.Parse(dataTable.Rows[i][ChequeBookFields.Date.ToString()].ToString());
				obj[i].Amount = float.Parse(dataTable.Rows[i][ChequeBookFields.Amount.ToString()].ToString());
				obj[i].Description = dataTable.Rows[i][ChequeBookFields.Description.ToString()].ToString();
				obj[i].IsClear = bool.Parse(dataTable.Rows[i][ChequeBookFields.IsClear.ToString()].ToString());
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Error Occure During Creating ChequeBook Objects Array!\nSystem Exception : " + ex.Message);
		}
		return obj;
	}

	/// <summary>
	/// For Get Data From Multiple ChequeBook Table's Fields. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetWhereMulti(params ChequeBookFields[] Target)
	{
		DataSet Ds = new DataSet();
		string SQL = "";
		try
		{
			SQL = "Select * From [ChequeBook] Where ";
			int count=Target.GetLength(0);
			for (int i = 0; i < count; i++)
			{
				if(ChequeBookFields.ID == Target[i] )
				SQL += "[ID] =0" + _ID;
				 else if(ChequeBookFields.Bank == Target[i] )
				SQL += "[Bank] =' " + _Bank.Trim() + "'";
				 else if(ChequeBookFields.Branch == Target[i] )
				SQL += "[Branch] =' " + _Branch.Trim() + "'";
				 else if(ChequeBookFields.ACNo == Target[i] )
				SQL += "[ACNo] =' " + _ACNo.Trim() + "'";
				 else if(ChequeBookFields.ChequeNo == Target[i] )
				SQL += "[ChequeNo] =' " + _ChequeNo.Trim() + "'";
				 else if(ChequeBookFields.PaidTo == Target[i] )
				SQL += "[PaidTo] =' " + _PaidTo.Trim() + "'";
				 else if(ChequeBookFields.IssuedBy == Target[i] )
				SQL += "[IssuedBy] =' " + _IssuedBy.Trim() + "'";
				 else if(ChequeBookFields.Date == Target[i] )
				SQL += "[Date] ='" + _Date.Month + "/" + _Date.Day + "/" + _Date.Year + "'";
				 else if(ChequeBookFields.Amount == Target[i] )
				SQL += "[Amount] =0" + _Amount;
				 else if(ChequeBookFields.Description == Target[i] )
				SQL += "[Description] =' " + _Description.Trim() + "'";
				 else if(ChequeBookFields.IsClear == Target[i] )
				SQL += "[IsClear] = " + _IsClear.ToString();
				else if(ChequeBookFields.AND__ == Target[i] )
					SQL += " AND ";
				else if(ChequeBookFields.OR__ == Target[i] )
					SQL += " OR ";
				}
			Ds = DBA.ExecuteQuery( SQL );
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From ChequeBook Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// For Get Data From Multiple ChequeBook Table's Fields Only For String Searching. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetWhereLike(params ChequeBookFields[] Target)
	{
		DataSet Ds = new DataSet();
		string SQL = "";
		try
		{
			SQL = "Select * From [ChequeBook] Where ";
			int count=Target.GetLength(0);
			for (int i = 0; i < count; i++)
			{
				if(ChequeBookFields.Bank == Target[i] )
					SQL += "[Bank] Like ' %" + _Bank.Trim() + "%'";
				if(ChequeBookFields.Branch == Target[i] )
					SQL += "[Branch] Like ' %" + _Branch.Trim() + "%'";
				if(ChequeBookFields.ACNo == Target[i] )
					SQL += "[ACNo] Like ' %" + _ACNo.Trim() + "%'";
				if(ChequeBookFields.ChequeNo == Target[i] )
					SQL += "[ChequeNo] Like ' %" + _ChequeNo.Trim() + "%'";
				if(ChequeBookFields.PaidTo == Target[i] )
					SQL += "[PaidTo] Like ' %" + _PaidTo.Trim() + "%'";
				if(ChequeBookFields.IssuedBy == Target[i] )
					SQL += "[IssuedBy] Like ' %" + _IssuedBy.Trim() + "%'";
				if(ChequeBookFields.Description == Target[i] )
					SQL += "[Description] Like ' %" + _Description.Trim() + "%'";
				if (count - 1 > i)
					SQL += " AND ";
			}
			Ds = DBA.ExecuteQuery( SQL );
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From ChequeBook Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// For Get Max Value From ChequeBook Table's Selected Field. [ Developed By Sajjad ]
	/// </summary>
	public int GetMax(ChequeBookFields Target)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			if(ChequeBookFields.ID == Target )
				SQL = "SELECT Max([ID]) AS [Max Value] FROM [ChequeBook]";
			else if(ChequeBookFields.Bank == Target )
				SQL = "SELECT Max([Bank]) AS [Max Value] FROM [ChequeBook]";
			else if(ChequeBookFields.Branch == Target )
				SQL = "SELECT Max([Branch]) AS [Max Value] FROM [ChequeBook]";
			else if(ChequeBookFields.ACNo == Target )
				SQL = "SELECT Max([ACNo]) AS [Max Value] FROM [ChequeBook]";
			else if(ChequeBookFields.ChequeNo == Target )
				SQL = "SELECT Max([ChequeNo]) AS [Max Value] FROM [ChequeBook]";
			else if(ChequeBookFields.PaidTo == Target )
				SQL = "SELECT Max([PaidTo]) AS [Max Value] FROM [ChequeBook]";
			else if(ChequeBookFields.IssuedBy == Target )
				SQL = "SELECT Max([IssuedBy]) AS [Max Value] FROM [ChequeBook]";
			else if(ChequeBookFields.Date == Target )
				SQL = "SELECT Max([Date]) AS [Max Value] FROM [ChequeBook]";
			else if(ChequeBookFields.Amount == Target )
				SQL = "SELECT Max([Amount]) AS [Max Value] FROM [ChequeBook]";
			else if(ChequeBookFields.Description == Target )
				SQL = "SELECT Max([Description]) AS [Max Value] FROM [ChequeBook]";
			else if(ChequeBookFields.IsClear == Target )
				SQL = "SELECT Max([IsClear]) AS [Max Value] FROM [ChequeBook]";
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
	/// For Get Missing Or Next Value From ChequeBook Table. Field Must Be Numeric And Non-Auto. [ Developed By Sajjad ]
	/// </summary>
	public int GetNext(ChequeBookFields Target)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			if(ChequeBookFields.ID == Target )
				SQL = "SELECT [ID] AS [Next Value] FROM [ChequeBook]  ORDER BY [ID]";
			else if(ChequeBookFields.Bank == Target )
				SQL = "SELECT [Bank] AS [Next Value] FROM [ChequeBook]  ORDER BY [Bank]";
			else if(ChequeBookFields.Branch == Target )
				SQL = "SELECT [Branch] AS [Next Value] FROM [ChequeBook]  ORDER BY [Branch]";
			else if(ChequeBookFields.ACNo == Target )
				SQL = "SELECT [ACNo] AS [Next Value] FROM [ChequeBook]  ORDER BY [ACNo]";
			else if(ChequeBookFields.ChequeNo == Target )
				SQL = "SELECT [ChequeNo] AS [Next Value] FROM [ChequeBook]  ORDER BY [ChequeNo]";
			else if(ChequeBookFields.PaidTo == Target )
				SQL = "SELECT [PaidTo] AS [Next Value] FROM [ChequeBook]  ORDER BY [PaidTo]";
			else if(ChequeBookFields.IssuedBy == Target )
				SQL = "SELECT [IssuedBy] AS [Next Value] FROM [ChequeBook]  ORDER BY [IssuedBy]";
			else if(ChequeBookFields.Date == Target )
				SQL = "SELECT [Date] AS [Next Value] FROM [ChequeBook]  ORDER BY [Date]";
			else if(ChequeBookFields.Amount == Target )
				SQL = "SELECT [Amount] AS [Next Value] FROM [ChequeBook]  ORDER BY [Amount]";
			else if(ChequeBookFields.Description == Target )
				SQL = "SELECT [Description] AS [Next Value] FROM [ChequeBook]  ORDER BY [Description]";
			else if(ChequeBookFields.IsClear == Target )
				SQL = "SELECT [IsClear] AS [Next Value] FROM [ChequeBook]  ORDER BY [IsClear]";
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
	/// Set All Data Fields Of ChequeBook Table Against First Field ( Primary Key ). [ Developed By Sajjad ]
	/// </summary>
	public int SetAll()
	{
		int EffectedRows;
		string SQL;
		try
		{
			SQL = "Update [ChequeBook] Set ";
			SQL += "[Bank] =' " + _Bank.Trim() + "'";
			SQL += ",[Branch] =' " + _Branch.Trim() + "'";
			SQL += ",[ACNo] =' " + _ACNo.Trim() + "'";
			SQL += ",[ChequeNo] =' " + _ChequeNo.Trim() + "'";
			SQL += ",[PaidTo] =' " + _PaidTo.Trim() + "'";
			SQL += ",[IssuedBy] =' " + _IssuedBy.Trim() + "'";
			SQL += ",[Date] ='" + _Date.Month + "/" + _Date.Day + "/" + _Date.Year + "'";
			SQL += ",[Amount] =0" + _Amount;
			SQL += ",[Description] =' " + _Description.Trim() + "'";
			SQL += ",[IsClear] = " + _IsClear.ToString();
			SQL += " Where [ID] = " + _ID;
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Update The ChequeBook Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	/// <summary>
	///"UPDATE [ChequeBook] SET [Target] = 3.9 WHERE [Source] = 1". [ Developed By Sajjad ]
	/// </summary>
	public int SetWhere(ChequeBookFields Target, ChequeBookFields Source, CND Con)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			SQL = "Update [ChequeBook] Set ";
			if(ChequeBookFields.ID == Target )
				SQL += "[ID] =0" + _ID;
			 else if(ChequeBookFields.Bank == Target )
				SQL += "[Bank] =' " + _Bank.Trim() + "'";
			 else if(ChequeBookFields.Branch == Target )
				SQL += "[Branch] =' " + _Branch.Trim() + "'";
			 else if(ChequeBookFields.ACNo == Target )
				SQL += "[ACNo] =' " + _ACNo.Trim() + "'";
			 else if(ChequeBookFields.ChequeNo == Target )
				SQL += "[ChequeNo] =' " + _ChequeNo.Trim() + "'";
			 else if(ChequeBookFields.PaidTo == Target )
				SQL += "[PaidTo] =' " + _PaidTo.Trim() + "'";
			 else if(ChequeBookFields.IssuedBy == Target )
				SQL += "[IssuedBy] =' " + _IssuedBy.Trim() + "'";
			 else if(ChequeBookFields.Date == Target )
				SQL += "[Date] ='" + _Date.Month + "/" + _Date.Day + "/" + _Date.Year + "'";
			 else if(ChequeBookFields.Amount == Target )
				SQL += "[Amount] =0" + _Amount;
			 else if(ChequeBookFields.Description == Target )
				SQL += "[Description] =' " + _Description.Trim() + "'";
			 else if(ChequeBookFields.IsClear == Target )
				SQL += "[IsClear] = " + _IsClear.ToString();
			SQL += " Where ";
			if(ChequeBookFields.ID == Source )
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
			else if(ChequeBookFields.Bank == Source )
			{
				SQL += " [Bank] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _Bank.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _Bank.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Bank]");
			}
			else if(ChequeBookFields.Branch == Source )
			{
				SQL += " [Branch] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _Branch.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _Branch.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Branch]");
			}
			else if(ChequeBookFields.ACNo == Source )
			{
				SQL += " [ACNo] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _ACNo.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _ACNo.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [ACNo]");
			}
			else if(ChequeBookFields.ChequeNo == Source )
			{
				SQL += " [ChequeNo] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _ChequeNo.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _ChequeNo.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [ChequeNo]");
			}
			else if(ChequeBookFields.PaidTo == Source )
			{
				SQL += " [PaidTo] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _PaidTo.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _PaidTo.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [PaidTo]");
			}
			else if(ChequeBookFields.IssuedBy == Source )
			{
				SQL += " [IssuedBy] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _IssuedBy.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _IssuedBy.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [IssuedBy]");
			}
			else if(ChequeBookFields.Date == Target )
			{
				SQL += " [Date] ";
				if(CND.EQUAL == Con )
					SQL += "  = '" + _Date.ToShortDateString() + "'";
				else if(CND.GREATER == Con )
					SQL += "  > '" + _Date.ToShortDateString() + "'";
				else if(CND.LESS == Con )
					SQL += "  < '" + _Date.ToShortDateString() + "'";
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += "  >= '" + _Date.ToShortDateString() + "'";
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += "  <= '" + _Date.ToShortDateString() + "'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Date]");
			}
			else if(ChequeBookFields.Amount == Source )
			{
				SQL += " [Amount] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _Amount;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _Amount;
				else if(CND.LESS == Con )
					SQL += " < 0" + _Amount;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _Amount;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _Amount;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Amount]");
			}
			else if(ChequeBookFields.Description == Source )
			{
				SQL += " [Description] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _Description.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _Description.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Description]");
			}
			 else if(ChequeBookFields.IsClear == Source )
				SQL += "[IsClear] = " + _IsClear.ToString();
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Update The ChequeBook Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	#endregion

	#region Other Methods

	/// <summary>
	/// For Add New Record In ChequeBook Table. [ Developed By Sajjad ]
	/// </summary>
	public int NewChequeBook()
	{
		int EffectedRows;
		string SQL;
		try
		{
			if (_ID == -1)
				_ID = GetMax(ChequeBookFields.ID) + 1;
			SQL = "Insert into [ChequeBook](";
			SQL += " [ID]";
			SQL += ",[Bank]";
			SQL += ",[Branch]";
			SQL += ",[ACNo]";
			SQL += ",[ChequeNo]";
			SQL += ",[PaidTo]";
			SQL += ",[IssuedBy]";
			SQL += ",[Date]";
			SQL += ",[Amount]";
			SQL += ",[Description]";
			SQL += ",[IsClear]";
			SQL += ") values(";
			SQL += "0"+ _ID;
			SQL += ",' "+ _Bank.Trim() + "'";
			SQL += ",' "+ _Branch.Trim() + "'";
			SQL += ",' "+ _ACNo.Trim() + "'";
			SQL += ",' "+ _ChequeNo.Trim() + "'";
			SQL += ",' "+ _PaidTo.Trim() + "'";
			SQL += ",' "+ _IssuedBy.Trim() + "'";
			SQL += ",'" + _Date.Month + "/" + _Date.Day + "/" + _Date.Year + "'";
			SQL += ",0"+ _Amount;
			SQL += ",' "+ _Description.Trim() + "'";
			SQL += ", "+ _IsClear;
			SQL += ")";
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Insert New Record In ChequeBook Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	/// <summary>
	/// For ReSet All Field In ChequeBook Class Object. [ Developed By Sajjad ]
	/// </summary>
	public void InitilizeVariables()
	{
		_ID = 0;
		_Bank = "";
		_Branch = "";
		_ACNo = "";
		_ChequeNo = "";
		_PaidTo = "";
		_IssuedBy = "";
		_Date = DateTime.Now;
		_Amount = 0;
		_Description = "";
		_IsClear = 0;

	}

	/// <summary>
	/// For Delete Record From ChequeBook Table It Depend Upon Data In The Selected Field. [ Developed By Sajjad ]
	/// </summary>
	public int DeleteWhere(ChequeBookFields Target, CND Con)
	{
		int EffectedRows = -1;
		string SQL;
		try
		{
			SQL = "Delete From [ChequeBook] Where ";
			if(ChequeBookFields.ID == Target )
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
			else if(ChequeBookFields.Bank == Target )
			{
				SQL += " [Bank] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _Bank.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _Bank.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Bank]");
			}
			else if(ChequeBookFields.Branch == Target )
			{
				SQL += " [Branch] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _Branch.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _Branch.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Branch]");
			}
			else if(ChequeBookFields.ACNo == Target )
			{
				SQL += " [ACNo] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _ACNo.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _ACNo.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [ACNo]");
			}
			else if(ChequeBookFields.ChequeNo == Target )
			{
				SQL += " [ChequeNo] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _ChequeNo.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _ChequeNo.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [ChequeNo]");
			}
			else if(ChequeBookFields.PaidTo == Target )
			{
				SQL += " [PaidTo] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _PaidTo.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _PaidTo.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [PaidTo]");
			}
			else if(ChequeBookFields.IssuedBy == Target )
			{
				SQL += " [IssuedBy] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _IssuedBy.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _IssuedBy.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [IssuedBy]");
			}
			else if(ChequeBookFields.Date == Target )
			{
				SQL += " [Date] ";
				if(CND.EQUAL == Con )
					SQL += "  = '" + _Date.ToShortDateString() + "'";
				else if(CND.GREATER == Con )
					SQL += "  > '" + _Date.ToShortDateString() + "'";
				else if(CND.LESS == Con )
					SQL += "  < '" + _Date.ToShortDateString() + "'";
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += "  >= '" + _Date.ToShortDateString() + "'";
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += "  <= '" + _Date.ToShortDateString() + "'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Date]");
			}
			else if(ChequeBookFields.Amount == Target )
			{
				SQL += " [Amount] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _Amount;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _Amount;
				else if(CND.LESS == Con )
					SQL += " < 0" + _Amount;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _Amount;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _Amount;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Amount]");
			}
			else if(ChequeBookFields.Description == Target )
			{
				SQL += " [Description] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _Description.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _Description.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Description]");
			}
			 else if(ChequeBookFields.IsClear == Target )
				SQL += "[IsClear] = " + _IsClear.ToString();
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Delete Data From ChequeBook Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	/// <summary>
	/// For Delete Record From ChequeBook Table It Depend Upon Data In The Selected Fields. [ Developed By Sajjad ]
	/// </summary>
	public int DeleteWhereMulti(params ChequeBookFields[] Target)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			SQL = "Delete From [ChequeBook] Where ";
			int count=Target.GetLength(0);
			for (int i = 0; i < count; i++)
			{
				if(ChequeBookFields.ID == Target[i] )
				SQL += "[ID] =0" + _ID;
					else if(ChequeBookFields.Bank == Target[i] )
				SQL += "[Bank] =' " + _Bank.Trim() + "'";
					else if(ChequeBookFields.Branch == Target[i] )
				SQL += "[Branch] =' " + _Branch.Trim() + "'";
					else if(ChequeBookFields.ACNo == Target[i] )
				SQL += "[ACNo] =' " + _ACNo.Trim() + "'";
					else if(ChequeBookFields.ChequeNo == Target[i] )
				SQL += "[ChequeNo] =' " + _ChequeNo.Trim() + "'";
					else if(ChequeBookFields.PaidTo == Target[i] )
				SQL += "[PaidTo] =' " + _PaidTo.Trim() + "'";
					else if(ChequeBookFields.IssuedBy == Target[i] )
				SQL += "[IssuedBy] =' " + _IssuedBy.Trim() + "'";
					else if(ChequeBookFields.Date == Target[i] )
				SQL += "[Date] ='" + _Date.Month + "/" + _Date.Day + "/" + _Date.Year + "'";
					else if(ChequeBookFields.Amount == Target[i] )
				SQL += "[Amount] =0" + _Amount;
					else if(ChequeBookFields.Description == Target[i] )
				SQL += "[Description] =' " + _Description.Trim() + "'";
					else if(ChequeBookFields.IsClear == Target[i] )
				SQL += "[IsClear] = " + _IsClear.ToString();
				else if(ChequeBookFields.AND__ == Target[i] )
					SQL += " AND ";
				else if(ChequeBookFields.OR__ == Target[i] )
					SQL += " OR ";
			}
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Delete Data From ChequeBook Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	#endregion

	#endregion

}