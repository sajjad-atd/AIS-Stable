using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.IO;

/// <summary>
/// List Of All Fields Of Transactions Table. [ Developed By Sajjad ]
/// </summary>
public enum TransactionsFields
{

	ID, VoucherNo, VoucherID, HAcc, SAcc, AccNo, Description, CurrentDate, Debit, Credit, AND__, OR__
	
}

/// <summary>
/// Class Extract From Table Transactions. [ Developed By Sajjad ]
/// </summary>
partial class Transactions
{

	#region Define Variables

	private int _ID;	//INTEGER(10)
	private int _VoucherNo;	//INTEGER(10)
	private int _VoucherID;	//INTEGER(10)
	private string _HAcc;	//VARCHAR(4)
	private string _SAcc;	//VARCHAR(4)
	private string _AccNo;	//VARCHAR(4)
	private string _Description;	//VARCHAR(250)
	private DateTime _CurrentDate;	//DATE TIME(23)
	private float _Debit;	//FLOAT(53)
	private float _Credit;	//FLOAT(53)

	#endregion

	#region Constructors

	public Transactions()
	{

		InitilizeVariables();

	}
	public Transactions(int c_ID)
	{

		#region Assigning Values

		_ID = c_ID;
		DataTable Ds;
		Ds = GetWhere(TransactionsFields.ID, CND.EQUAL);
		if (Ds == null || Ds.Rows.Count < 1)
			throw new Exception(TransactionsFields.ID.ToString() + " = " + _ID + "Not Found!");
		InitilizeVariables();
		if (Ds.Rows[0]["ID"] != DBNull.Value)
				_ID = int.Parse(Ds.Rows[0]["ID"].ToString());
		if (Ds.Rows[0]["VoucherNo"] != DBNull.Value)
				_VoucherNo = int.Parse(Ds.Rows[0]["VoucherNo"].ToString());
		if (Ds.Rows[0]["VoucherID"] != DBNull.Value)
				_VoucherID = int.Parse(Ds.Rows[0]["VoucherID"].ToString());
		if (Ds.Rows[0]["HAcc"] != DBNull.Value)
				_HAcc = Ds.Rows[0]["HAcc"].ToString().Trim();
		if (Ds.Rows[0]["SAcc"] != DBNull.Value)
				_SAcc = Ds.Rows[0]["SAcc"].ToString().Trim();
		if (Ds.Rows[0]["AccNo"] != DBNull.Value)
				_AccNo = Ds.Rows[0]["AccNo"].ToString().Trim();
		if (Ds.Rows[0]["Description"] != DBNull.Value)
				_Description = Ds.Rows[0]["Description"].ToString().Trim();
		if (Ds.Rows[0]["CurrentDate"] != DBNull.Value)
				_CurrentDate = DateTime.Parse(Ds.Rows[0]["CurrentDate"].ToString());
		if (Ds.Rows[0]["Debit"] != DBNull.Value)
				_Debit = float.Parse(Ds.Rows[0]["Debit"].ToString());
		if (Ds.Rows[0]["Credit"] != DBNull.Value)
				_Credit = float.Parse(Ds.Rows[0]["Credit"].ToString());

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
	public int VoucherID
	{
		get{ return _VoucherID; }
		set{ _VoucherID = value; }
	 }
	public string HAcc
	{
		get{ return _HAcc.Trim(); }
		set{ _HAcc = value.Trim(); }
	}
	public string SAcc
	{
		get{ return _SAcc.Trim(); }
		set{ _SAcc = value.Trim(); }
	}
	public string AccNo
	{
		get{ return _AccNo.Trim(); }
		set{ _AccNo = value.Trim(); }
	}
	public string Description
	{
		get{ return _Description.Trim(); }
		set{ _Description = value.Trim(); }
	}
	public DateTime CurrentDate
	{
		get{ return _CurrentDate; }
		set{ _CurrentDate = value; }
	}
	public float Debit
	{
		get{ return _Debit; }
		set{ _Debit = value; }
	}
	public float Credit
	{
		get{ return _Credit; }
		set{ _Credit = value; }
	}


	#endregion

	#region Methods

	#region Get Data Methods


	/// <summary>
	/// For Get All From Transactions Table's Selected Field. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetAll()
	{
		DataSet Ds;
		string SQL;
		try
		{
			SQL = "select * from [Transactions]";
			Ds = DBA.ExecuteQuery( SQL );
			if( Ds.Tables.Count == 0 || Ds.Tables[0].Rows.Count == 0 )
				return null;
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From Transactions Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// For Get Data From Transactions Table's Selected Field Base On Condition That You Give. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetWhere(TransactionsFields Target, CND Con)
	{
		DataSet Ds = new DataSet();
		string SQL = "";
		try
		{
			SQL = "Select * From [Transactions] Where ";
			if(TransactionsFields.ID == Target )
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
			else if(TransactionsFields.VoucherNo == Target )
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
			else if(TransactionsFields.VoucherID == Target )
			{
				SQL += " [VoucherID] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _VoucherID;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _VoucherID;
				else if(CND.LESS == Con )
					SQL += " < 0" + _VoucherID;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _VoucherID;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _VoucherID;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [VoucherID]");
			}
			else if(TransactionsFields.HAcc == Target )
			{
				SQL += " [HAcc] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _HAcc.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _HAcc.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [HAcc]");
			}
			else if(TransactionsFields.SAcc == Target )
			{
				SQL += " [SAcc] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _SAcc.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _SAcc.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [SAcc]");
			}
			else if(TransactionsFields.AccNo == Target )
			{
				SQL += " [AccNo] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _AccNo.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _AccNo.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccNo]");
			}
			else if(TransactionsFields.Description == Target )
			{
				SQL += " [Description] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _Description.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _Description.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Description]");
			}
			else if(TransactionsFields.CurrentDate == Target )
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
			else if(TransactionsFields.Debit == Target )
			{
				SQL += " [Debit] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _Debit;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _Debit;
				else if(CND.LESS == Con )
					SQL += " < 0" + _Debit;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _Debit;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _Debit;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Debit]");
			}
			else if(TransactionsFields.Credit == Target )
			{
				SQL += " [Credit] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _Credit;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _Credit;
				else if(CND.LESS == Con )
					SQL += " < 0" + _Credit;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _Credit;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _Credit;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Credit]");
			}
			Ds = DBA.ExecuteQuery( SQL );
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From Transactions Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// Get Transactions Class Objects Array (For Report Use Only). [ Develop By Sajjad ]
	/// </summary>
	/// <param name="dataTable">Data Table Must Contain Transactions's Table Columns Only.</param>
	/// <returns></returns>
	public static Transactions[] GetObjects(DataTable dataTable)
	{
		Transactions[] obj = new Transactions[dataTable.Rows.Count];
		try
		{
			for (int i = 0; i < dataTable.Rows.Count; i++)
			{
			
				obj[i] = new Transactions();
				obj[i].ID = int.Parse(dataTable.Rows[i][TransactionsFields.ID.ToString()].ToString());
				obj[i].VoucherNo = int.Parse(dataTable.Rows[i][TransactionsFields.VoucherNo.ToString()].ToString());
				obj[i].VoucherID = int.Parse(dataTable.Rows[i][TransactionsFields.VoucherID.ToString()].ToString());
				obj[i].HAcc = dataTable.Rows[i][TransactionsFields.HAcc.ToString()].ToString();
				obj[i].SAcc = dataTable.Rows[i][TransactionsFields.SAcc.ToString()].ToString();
				obj[i].AccNo = dataTable.Rows[i][TransactionsFields.AccNo.ToString()].ToString();
				obj[i].Description = dataTable.Rows[i][TransactionsFields.Description.ToString()].ToString();
				obj[i].CurrentDate = DateTime.Parse(dataTable.Rows[i][TransactionsFields.CurrentDate.ToString()].ToString());
				obj[i].Debit = float.Parse(dataTable.Rows[i][TransactionsFields.Debit.ToString()].ToString());
				obj[i].Credit = float.Parse(dataTable.Rows[i][TransactionsFields.Credit.ToString()].ToString());
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Error Occure During Creating Transactions Objects Array!\nSystem Exception : " + ex.Message);
		}
		return obj;
	}

	/// <summary>
	/// For Get Data From Multiple Transactions Table's Fields. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetWhereMulti(params TransactionsFields[] Target)
	{
		DataSet Ds = new DataSet();
		string SQL = "";
		try
		{
			SQL = "Select * From [Transactions] Where ";
			int count=Target.GetLength(0);
			for (int i = 0; i < count; i++)
			{
				if(TransactionsFields.ID == Target[i] )
				SQL += "[ID] =0" + _ID;
				 else if(TransactionsFields.VoucherNo == Target[i] )
				SQL += "[VoucherNo] =0" + _VoucherNo;
				 else if(TransactionsFields.VoucherID == Target[i] )
				SQL += "[VoucherID] =0" + _VoucherID;
				 else if(TransactionsFields.HAcc == Target[i] )
				SQL += "[HAcc] =' " + _HAcc.Trim() + "'";
				 else if(TransactionsFields.SAcc == Target[i] )
				SQL += "[SAcc] =' " + _SAcc.Trim() + "'";
				 else if(TransactionsFields.AccNo == Target[i] )
				SQL += "[AccNo] =' " + _AccNo.Trim() + "'";
				 else if(TransactionsFields.Description == Target[i] )
				SQL += "[Description] =' " + _Description.Trim() + "'";
				 else if(TransactionsFields.CurrentDate == Target[i] )
				SQL += "[CurrentDate] ='" + _CurrentDate.Month + "/" + _CurrentDate.Day + "/" + _CurrentDate.Year + "'";
				 else if(TransactionsFields.Debit == Target[i] )
				SQL += "[Debit] =0" + _Debit;
				 else if(TransactionsFields.Credit == Target[i] )
				SQL += "[Credit] =0" + _Credit;
				else if(TransactionsFields.AND__ == Target[i] )
					SQL += " AND ";
				else if(TransactionsFields.OR__ == Target[i] )
					SQL += " OR ";
				}
			Ds = DBA.ExecuteQuery( SQL );
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From Transactions Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// For Get Data From Multiple Transactions Table's Fields Only For String Searching. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetWhereLike(params TransactionsFields[] Target)
	{
		DataSet Ds = new DataSet();
		string SQL = "";
		try
		{
			SQL = "Select * From [Transactions] Where ";
			int count=Target.GetLength(0);
			for (int i = 0; i < count; i++)
			{
				if(TransactionsFields.HAcc == Target[i] )
					SQL += "[HAcc] Like ' %" + _HAcc.Trim() + "%'";
				if(TransactionsFields.SAcc == Target[i] )
					SQL += "[SAcc] Like ' %" + _SAcc.Trim() + "%'";
				if(TransactionsFields.AccNo == Target[i] )
					SQL += "[AccNo] Like ' %" + _AccNo.Trim() + "%'";
				if(TransactionsFields.Description == Target[i] )
					SQL += "[Description] Like ' %" + _Description.Trim() + "%'";
				if (count - 1 > i)
					SQL += " AND ";
			}
			Ds = DBA.ExecuteQuery( SQL );
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From Transactions Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// For Get Max Value From Transactions Table's Selected Field. [ Developed By Sajjad ]
	/// </summary>
	public int GetMax(TransactionsFields Target)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			if(TransactionsFields.ID == Target )
				SQL = "SELECT Max([ID]) AS [Max Value] FROM [Transactions]";
			else if(TransactionsFields.VoucherNo == Target )
				SQL = "SELECT Max([VoucherNo]) AS [Max Value] FROM [Transactions]";
			else if(TransactionsFields.VoucherID == Target )
				SQL = "SELECT Max([VoucherID]) AS [Max Value] FROM [Transactions]";
			else if(TransactionsFields.HAcc == Target )
				SQL = "SELECT Max([HAcc]) AS [Max Value] FROM [Transactions]";
			else if(TransactionsFields.SAcc == Target )
				SQL = "SELECT Max([SAcc]) AS [Max Value] FROM [Transactions]";
			else if(TransactionsFields.AccNo == Target )
				SQL = "SELECT Max([AccNo]) AS [Max Value] FROM [Transactions]";
			else if(TransactionsFields.Description == Target )
				SQL = "SELECT Max([Description]) AS [Max Value] FROM [Transactions]";
			else if(TransactionsFields.CurrentDate == Target )
				SQL = "SELECT Max([CurrentDate]) AS [Max Value] FROM [Transactions]";
			else if(TransactionsFields.Debit == Target )
				SQL = "SELECT Max([Debit]) AS [Max Value] FROM [Transactions]";
			else if(TransactionsFields.Credit == Target )
				SQL = "SELECT Max([Credit]) AS [Max Value] FROM [Transactions]";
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
	/// For Get Missing Or Next Value From Transactions Table. Field Must Be Numeric And Non-Auto. [ Developed By Sajjad ]
	/// </summary>
	public int GetNext(TransactionsFields Target)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			if(TransactionsFields.ID == Target )
				SQL = "SELECT [ID] AS [Next Value] FROM [Transactions]  ORDER BY [ID]";
			else if(TransactionsFields.VoucherNo == Target )
				SQL = "SELECT [VoucherNo] AS [Next Value] FROM [Transactions]  ORDER BY [VoucherNo]";
			else if(TransactionsFields.VoucherID == Target )
				SQL = "SELECT [VoucherID] AS [Next Value] FROM [Transactions]  ORDER BY [VoucherID]";
			else if(TransactionsFields.HAcc == Target )
				SQL = "SELECT [HAcc] AS [Next Value] FROM [Transactions]  ORDER BY [HAcc]";
			else if(TransactionsFields.SAcc == Target )
				SQL = "SELECT [SAcc] AS [Next Value] FROM [Transactions]  ORDER BY [SAcc]";
			else if(TransactionsFields.AccNo == Target )
				SQL = "SELECT [AccNo] AS [Next Value] FROM [Transactions]  ORDER BY [AccNo]";
			else if(TransactionsFields.Description == Target )
				SQL = "SELECT [Description] AS [Next Value] FROM [Transactions]  ORDER BY [Description]";
			else if(TransactionsFields.CurrentDate == Target )
				SQL = "SELECT [CurrentDate] AS [Next Value] FROM [Transactions]  ORDER BY [CurrentDate]";
			else if(TransactionsFields.Debit == Target )
				SQL = "SELECT [Debit] AS [Next Value] FROM [Transactions]  ORDER BY [Debit]";
			else if(TransactionsFields.Credit == Target )
				SQL = "SELECT [Credit] AS [Next Value] FROM [Transactions]  ORDER BY [Credit]";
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
	/// Set All Data Fields Of Transactions Table Against First Field ( Primary Key ). [ Developed By Sajjad ]
	/// </summary>
	public int SetAll()
	{
		int EffectedRows;
		string SQL;
		try
		{
			SQL = "Update [Transactions] Set ";
			SQL += "[VoucherNo] =0" + _VoucherNo;
			SQL += ",[VoucherID] =0" + _VoucherID;
			SQL += ",[HAcc] =' " + _HAcc.Trim() + "'";
			SQL += ",[SAcc] =' " + _SAcc.Trim() + "'";
			SQL += ",[AccNo] =' " + _AccNo.Trim() + "'";
			SQL += ",[Description] =' " + _Description.Trim() + "'";
			SQL += ",[CurrentDate] ='" + _CurrentDate.Month + "/" + _CurrentDate.Day + "/" + _CurrentDate.Year + "'";
			SQL += ",[Debit] =0" + _Debit;
			SQL += ",[Credit] =0" + _Credit;
			SQL += " Where [ID] = " + _ID;
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Update The Transactions Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	/// <summary>
	///"UPDATE [Transactions] SET [Target] = 3.9 WHERE [Source] = 1". [ Developed By Sajjad ]
	/// </summary>
	public int SetWhere(TransactionsFields Target, TransactionsFields Source, CND Con)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			SQL = "Update [Transactions] Set ";
			if(TransactionsFields.ID == Target )
				SQL += "[ID] =0" + _ID;
			 else if(TransactionsFields.VoucherNo == Target )
				SQL += "[VoucherNo] =0" + _VoucherNo;
			 else if(TransactionsFields.VoucherID == Target )
				SQL += "[VoucherID] =0" + _VoucherID;
			 else if(TransactionsFields.HAcc == Target )
				SQL += "[HAcc] =' " + _HAcc.Trim() + "'";
			 else if(TransactionsFields.SAcc == Target )
				SQL += "[SAcc] =' " + _SAcc.Trim() + "'";
			 else if(TransactionsFields.AccNo == Target )
				SQL += "[AccNo] =' " + _AccNo.Trim() + "'";
			 else if(TransactionsFields.Description == Target )
				SQL += "[Description] =' " + _Description.Trim() + "'";
			 else if(TransactionsFields.CurrentDate == Target )
				SQL += "[CurrentDate] ='" + _CurrentDate.Month + "/" + _CurrentDate.Day + "/" + _CurrentDate.Year + "'";
			 else if(TransactionsFields.Debit == Target )
				SQL += "[Debit] =0" + _Debit;
			 else if(TransactionsFields.Credit == Target )
				SQL += "[Credit] =0" + _Credit;
			SQL += " Where ";
			if(TransactionsFields.ID == Source )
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
			else if(TransactionsFields.VoucherNo == Source )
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
			else if(TransactionsFields.VoucherID == Source )
			{
				SQL += " [VoucherID] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _VoucherID;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _VoucherID;
				else if(CND.LESS == Con )
					SQL += " < 0" + _VoucherID;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _VoucherID;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _VoucherID;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [VoucherID]");
			}
			else if(TransactionsFields.HAcc == Source )
			{
				SQL += " [HAcc] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _HAcc.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _HAcc.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [HAcc]");
			}
			else if(TransactionsFields.SAcc == Source )
			{
				SQL += " [SAcc] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _SAcc.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _SAcc.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [SAcc]");
			}
			else if(TransactionsFields.AccNo == Source )
			{
				SQL += " [AccNo] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _AccNo.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _AccNo.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccNo]");
			}
			else if(TransactionsFields.Description == Source )
			{
				SQL += " [Description] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _Description.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _Description.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Description]");
			}
			else if(TransactionsFields.CurrentDate == Target )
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
			else if(TransactionsFields.Debit == Source )
			{
				SQL += " [Debit] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _Debit;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _Debit;
				else if(CND.LESS == Con )
					SQL += " < 0" + _Debit;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _Debit;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _Debit;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Debit]");
			}
			else if(TransactionsFields.Credit == Source )
			{
				SQL += " [Credit] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _Credit;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _Credit;
				else if(CND.LESS == Con )
					SQL += " < 0" + _Credit;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _Credit;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _Credit;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Credit]");
			}
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Update The Transactions Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	#endregion

	#region Other Methods

	/// <summary>
	/// For Add New Record In Transactions Table. [ Developed By Sajjad ]
	/// </summary>
	public int NewTransactions()
	{
		int EffectedRows;
		string SQL;
		try
		{
			if (_ID == -1)
				_ID = GetMax(TransactionsFields.ID) + 1;
			SQL = "Insert into [Transactions](";
			SQL += " [ID]";
			SQL += ",[VoucherNo]";
			SQL += ",[VoucherID]";
			SQL += ",[HAcc]";
			SQL += ",[SAcc]";
			SQL += ",[AccNo]";
			SQL += ",[Description]";
			SQL += ",[CurrentDate]";
			SQL += ",[Debit]";
			SQL += ",[Credit]";
			SQL += ") values(";
			SQL += "0"+ _ID;
			SQL += ",0"+ _VoucherNo;
			SQL += ",0"+ _VoucherID;
			SQL += ",' "+ _HAcc.Trim() + "'";
			SQL += ",' "+ _SAcc.Trim() + "'";
			SQL += ",' "+ _AccNo.Trim() + "'";
			SQL += ",' "+ _Description.Trim() + "'";
			SQL += ",'" + _CurrentDate.Month + "/" + _CurrentDate.Day + "/" + _CurrentDate.Year + "'";
			SQL += ",0"+ _Debit;
			SQL += ",0"+ _Credit;
			SQL += ")";
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Insert New Record In Transactions Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	/// <summary>
	/// For ReSet All Field In Transactions Class Object. [ Developed By Sajjad ]
	/// </summary>
	public void InitilizeVariables()
	{
		_ID = 0;
		_VoucherNo = 0;
		_VoucherID = 0;
		_HAcc = "";
		_SAcc = "";
		_AccNo = "";
		_Description = "";
		_CurrentDate = DateTime.Now;
		_Debit = 0;
		_Credit = 0;

	}

	/// <summary>
	/// For Delete Record From Transactions Table It Depend Upon Data In The Selected Field. [ Developed By Sajjad ]
	/// </summary>
	public int DeleteWhere(TransactionsFields Target, CND Con)
	{
		int EffectedRows = -1;
		string SQL;
		try
		{
			SQL = "Delete From [Transactions] Where ";
			if(TransactionsFields.ID == Target )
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
			else if(TransactionsFields.VoucherNo == Target )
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
			else if(TransactionsFields.VoucherID == Target )
			{
				SQL += " [VoucherID] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _VoucherID;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _VoucherID;
				else if(CND.LESS == Con )
					SQL += " < 0" + _VoucherID;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _VoucherID;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _VoucherID;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [VoucherID]");
			}
			else if(TransactionsFields.HAcc == Target )
			{
				SQL += " [HAcc] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _HAcc.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _HAcc.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [HAcc]");
			}
			else if(TransactionsFields.SAcc == Target )
			{
				SQL += " [SAcc] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _SAcc.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _SAcc.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [SAcc]");
			}
			else if(TransactionsFields.AccNo == Target )
			{
				SQL += " [AccNo] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _AccNo.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _AccNo.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [AccNo]");
			}
			else if(TransactionsFields.Description == Target )
			{
				SQL += " [Description] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _Description.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _Description.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Description]");
			}
			else if(TransactionsFields.CurrentDate == Target )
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
			else if(TransactionsFields.Debit == Target )
			{
				SQL += " [Debit] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _Debit;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _Debit;
				else if(CND.LESS == Con )
					SQL += " < 0" + _Debit;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _Debit;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _Debit;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Debit]");
			}
			else if(TransactionsFields.Credit == Target )
			{
				SQL += " [Credit] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _Credit;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _Credit;
				else if(CND.LESS == Con )
					SQL += " < 0" + _Credit;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _Credit;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _Credit;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Credit]");
			}
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Delete Data From Transactions Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	/// <summary>
	/// For Delete Record From Transactions Table It Depend Upon Data In The Selected Fields. [ Developed By Sajjad ]
	/// </summary>
	public int DeleteWhereMulti(params TransactionsFields[] Target)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			SQL = "Delete From [Transactions] Where ";
			int count=Target.GetLength(0);
			for (int i = 0; i < count; i++)
			{
				if(TransactionsFields.ID == Target[i] )
				SQL += "[ID] =0" + _ID;
					else if(TransactionsFields.VoucherNo == Target[i] )
				SQL += "[VoucherNo] =0" + _VoucherNo;
					else if(TransactionsFields.VoucherID == Target[i] )
				SQL += "[VoucherID] =0" + _VoucherID;
					else if(TransactionsFields.HAcc == Target[i] )
				SQL += "[HAcc] =' " + _HAcc.Trim() + "'";
					else if(TransactionsFields.SAcc == Target[i] )
				SQL += "[SAcc] =' " + _SAcc.Trim() + "'";
					else if(TransactionsFields.AccNo == Target[i] )
				SQL += "[AccNo] =' " + _AccNo.Trim() + "'";
					else if(TransactionsFields.Description == Target[i] )
				SQL += "[Description] =' " + _Description.Trim() + "'";
					else if(TransactionsFields.CurrentDate == Target[i] )
				SQL += "[CurrentDate] ='" + _CurrentDate.Month + "/" + _CurrentDate.Day + "/" + _CurrentDate.Year + "'";
					else if(TransactionsFields.Debit == Target[i] )
				SQL += "[Debit] =0" + _Debit;
					else if(TransactionsFields.Credit == Target[i] )
				SQL += "[Credit] =0" + _Credit;
				else if(TransactionsFields.AND__ == Target[i] )
					SQL += " AND ";
				else if(TransactionsFields.OR__ == Target[i] )
					SQL += " OR ";
			}
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Delete Data From Transactions Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	#endregion

	#endregion

}