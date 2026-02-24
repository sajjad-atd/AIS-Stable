using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.IO;

/// <summary>
/// List Of All Fields Of Employee Table. [ Developed By Sajjad ]
/// </summary>
public enum EmployeeFields
{

	EmpNo, PassportNo, Name, Nationality, DOB, NICNo, POB, FName, PassportIssueDate, PassportExpiryDate, Profession, VisaIssueDate, VisaExpiryDate, VisaStatus, BasicPay, Accommodation, Transportation, OtherAllowances, AND__, OR__
	
}

/// <summary>
/// Class Extract From Table Employee. [ Developed By Sajjad ]
/// </summary>
partial class Employee
{

	#region Define Variables

	private int _EmpNo;	//INTEGER(10)
	private string _PassportNo;	//VARCHAR(255)
	private string _Name;	//VARCHAR(255)
	private string _Nationality;	//VARCHAR(255)
	private DateTime _DOB;	//DATE TIME(23)
	private string _NICNo;	//VARCHAR(255)
	private string _POB;	//VARCHAR(255)
	private string _FName;	//VARCHAR(255)
	private DateTime _PassportIssueDate;	//DATE TIME(23)
	private DateTime _PassportExpiryDate;	//DATE TIME(23)
	private string _Profession;	//VARCHAR(255)
	private DateTime _VisaIssueDate;	//DATE TIME(23)
	private DateTime _VisaExpiryDate;	//DATE TIME(23)
	private string _VisaStatus;	//VARCHAR(255)
	private float _BasicPay;	//FLOAT(53)
	private float _Accommodation;	//FLOAT(53)
	private float _Transportation;	//FLOAT(53)
	private float _OtherAllowances;	//FLOAT(53)

	#endregion

	#region Constructors

	public Employee()
	{

		InitilizeVariables();

	}
	public Employee(int c_EmpNo)
	{

		#region Assigning Values

		_EmpNo = c_EmpNo;
		DataTable Ds;
		Ds = GetWhere(EmployeeFields.EmpNo, CND.EQUAL);
		if (Ds == null || Ds.Rows.Count < 1)
			throw new Exception(EmployeeFields.EmpNo.ToString() + " = " + _EmpNo + "Not Found!");
		InitilizeVariables();
		if (Ds.Rows[0]["EmpNo"] != DBNull.Value)
				_EmpNo = int.Parse(Ds.Rows[0]["EmpNo"].ToString());
		if (Ds.Rows[0]["PassportNo"] != DBNull.Value)
				_PassportNo = Ds.Rows[0]["PassportNo"].ToString().Trim();
		if (Ds.Rows[0]["Name"] != DBNull.Value)
				_Name = Ds.Rows[0]["Name"].ToString().Trim();
		if (Ds.Rows[0]["Nationality"] != DBNull.Value)
				_Nationality = Ds.Rows[0]["Nationality"].ToString().Trim();
		if (Ds.Rows[0]["DOB"] != DBNull.Value)
				_DOB = DateTime.Parse(Ds.Rows[0]["DOB"].ToString());
		if (Ds.Rows[0]["NICNo"] != DBNull.Value)
				_NICNo = Ds.Rows[0]["NICNo"].ToString().Trim();
		if (Ds.Rows[0]["POB"] != DBNull.Value)
				_POB = Ds.Rows[0]["POB"].ToString().Trim();
		if (Ds.Rows[0]["FName"] != DBNull.Value)
				_FName = Ds.Rows[0]["FName"].ToString().Trim();
		if (Ds.Rows[0]["PassportIssueDate"] != DBNull.Value)
				_PassportIssueDate = DateTime.Parse(Ds.Rows[0]["PassportIssueDate"].ToString());
		if (Ds.Rows[0]["PassportExpiryDate"] != DBNull.Value)
				_PassportExpiryDate = DateTime.Parse(Ds.Rows[0]["PassportExpiryDate"].ToString());
		if (Ds.Rows[0]["Profession"] != DBNull.Value)
				_Profession = Ds.Rows[0]["Profession"].ToString().Trim();
		if (Ds.Rows[0]["VisaIssueDate"] != DBNull.Value)
				_VisaIssueDate = DateTime.Parse(Ds.Rows[0]["VisaIssueDate"].ToString());
		if (Ds.Rows[0]["VisaExpiryDate"] != DBNull.Value)
				_VisaExpiryDate = DateTime.Parse(Ds.Rows[0]["VisaExpiryDate"].ToString());
		if (Ds.Rows[0]["VisaStatus"] != DBNull.Value)
				_VisaStatus = Ds.Rows[0]["VisaStatus"].ToString().Trim();
		if (Ds.Rows[0]["BasicPay"] != DBNull.Value)
				_BasicPay = float.Parse(Ds.Rows[0]["BasicPay"].ToString());
		if (Ds.Rows[0]["Accommodation"] != DBNull.Value)
				_Accommodation = float.Parse(Ds.Rows[0]["Accommodation"].ToString());
		if (Ds.Rows[0]["Transportation"] != DBNull.Value)
				_Transportation = float.Parse(Ds.Rows[0]["Transportation"].ToString());
		if (Ds.Rows[0]["OtherAllowances"] != DBNull.Value)
				_OtherAllowances = float.Parse(Ds.Rows[0]["OtherAllowances"].ToString());

		#endregion
	
	}

	#endregion

	#region Properties

	public int EmpNo
	{
		get{ return _EmpNo; }
		set{ _EmpNo = value; }
	 }
	public string PassportNo
	{
		get{ return _PassportNo.Trim(); }
		set{ _PassportNo = value.Trim(); }
	}
	public string Name
	{
		get{ return _Name.Trim(); }
		set{ _Name = value.Trim(); }
	}
	public string Nationality
	{
		get{ return _Nationality.Trim(); }
		set{ _Nationality = value.Trim(); }
	}
	public DateTime DOB
	{
		get{ return _DOB; }
		set{ _DOB = value; }
	}
	public string NICNo
	{
		get{ return _NICNo.Trim(); }
		set{ _NICNo = value.Trim(); }
	}
	public string POB
	{
		get{ return _POB.Trim(); }
		set{ _POB = value.Trim(); }
	}
	public string FName
	{
		get{ return _FName.Trim(); }
		set{ _FName = value.Trim(); }
	}
	public DateTime PassportIssueDate
	{
		get{ return _PassportIssueDate; }
		set{ _PassportIssueDate = value; }
	}
	public DateTime PassportExpiryDate
	{
		get{ return _PassportExpiryDate; }
		set{ _PassportExpiryDate = value; }
	}
	public string Profession
	{
		get{ return _Profession.Trim(); }
		set{ _Profession = value.Trim(); }
	}
	public DateTime VisaIssueDate
	{
		get{ return _VisaIssueDate; }
		set{ _VisaIssueDate = value; }
	}
	public DateTime VisaExpiryDate
	{
		get{ return _VisaExpiryDate; }
		set{ _VisaExpiryDate = value; }
	}
	public string VisaStatus
	{
		get{ return _VisaStatus.Trim(); }
		set{ _VisaStatus = value.Trim(); }
	}
	public float BasicPay
	{
		get{ return _BasicPay; }
		set{ _BasicPay = value; }
	}
	public float Accommodation
	{
		get{ return _Accommodation; }
		set{ _Accommodation = value; }
	}
	public float Transportation
	{
		get{ return _Transportation; }
		set{ _Transportation = value; }
	}
	public float OtherAllowances
	{
		get{ return _OtherAllowances; }
		set{ _OtherAllowances = value; }
	}


	#endregion

	#region Methods

	#region Get Data Methods


	/// <summary>
	/// For Get All From Employee Table's Selected Field. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetAll()
	{
		DataSet Ds;
		string SQL;
		try
		{
			SQL = "select * from [Employee]";
			Ds = DBA.ExecuteQuery( SQL );
			if( Ds.Tables.Count == 0 || Ds.Tables[0].Rows.Count == 0 )
				return null;
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From Employee Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// For Get Data From Employee Table's Selected Field Base On Condition That You Give. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetWhere(EmployeeFields Target, CND Con)
	{
		DataSet Ds = new DataSet();
		string SQL = "";
		try
		{
			SQL = "Select * From [Employee] Where ";
			if(EmployeeFields.EmpNo == Target )
			{
				SQL += " [EmpNo] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _EmpNo;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _EmpNo;
				else if(CND.LESS == Con )
					SQL += " < 0" + _EmpNo;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _EmpNo;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _EmpNo;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [EmpNo]");
			}
			else if(EmployeeFields.PassportNo == Target )
			{
				SQL += " [PassportNo] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _PassportNo.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _PassportNo.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [PassportNo]");
			}
			else if(EmployeeFields.Name == Target )
			{
				SQL += " [Name] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _Name.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _Name.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Name]");
			}
			else if(EmployeeFields.Nationality == Target )
			{
				SQL += " [Nationality] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _Nationality.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _Nationality.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Nationality]");
			}
			else if(EmployeeFields.DOB == Target )
			{
				SQL += " [DOB] ";
				if(CND.EQUAL == Con )
					SQL += "  = '" + _DOB.ToShortDateString() + "'";
				else if(CND.GREATER == Con )
					SQL += "  > '" + _DOB.ToShortDateString() + "'";
				else if(CND.LESS == Con )
					SQL += "  < '" + _DOB.ToShortDateString() + "'";
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += "  >= '" + _DOB.ToShortDateString() + "'";
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += "  <= '" + _DOB.ToShortDateString() + "'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [DOB]");
			}
			else if(EmployeeFields.NICNo == Target )
			{
				SQL += " [NICNo] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _NICNo.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _NICNo.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [NICNo]");
			}
			else if(EmployeeFields.POB == Target )
			{
				SQL += " [POB] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _POB.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _POB.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [POB]");
			}
			else if(EmployeeFields.FName == Target )
			{
				SQL += " [FName] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _FName.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _FName.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [FName]");
			}
			else if(EmployeeFields.PassportIssueDate == Target )
			{
				SQL += " [PassportIssueDate] ";
				if(CND.EQUAL == Con )
					SQL += "  = '" + _PassportIssueDate.ToShortDateString() + "'";
				else if(CND.GREATER == Con )
					SQL += "  > '" + _PassportIssueDate.ToShortDateString() + "'";
				else if(CND.LESS == Con )
					SQL += "  < '" + _PassportIssueDate.ToShortDateString() + "'";
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += "  >= '" + _PassportIssueDate.ToShortDateString() + "'";
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += "  <= '" + _PassportIssueDate.ToShortDateString() + "'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [PassportIssueDate]");
			}
			else if(EmployeeFields.PassportExpiryDate == Target )
			{
				SQL += " [PassportExpiryDate] ";
				if(CND.EQUAL == Con )
					SQL += "  = '" + _PassportExpiryDate.ToShortDateString() + "'";
				else if(CND.GREATER == Con )
					SQL += "  > '" + _PassportExpiryDate.ToShortDateString() + "'";
				else if(CND.LESS == Con )
					SQL += "  < '" + _PassportExpiryDate.ToShortDateString() + "'";
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += "  >= '" + _PassportExpiryDate.ToShortDateString() + "'";
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += "  <= '" + _PassportExpiryDate.ToShortDateString() + "'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [PassportExpiryDate]");
			}
			else if(EmployeeFields.Profession == Target )
			{
				SQL += " [Profession] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _Profession.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _Profession.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Profession]");
			}
			else if(EmployeeFields.VisaIssueDate == Target )
			{
				SQL += " [VisaIssueDate] ";
				if(CND.EQUAL == Con )
					SQL += "  = '" + _VisaIssueDate.ToShortDateString() + "'";
				else if(CND.GREATER == Con )
					SQL += "  > '" + _VisaIssueDate.ToShortDateString() + "'";
				else if(CND.LESS == Con )
					SQL += "  < '" + _VisaIssueDate.ToShortDateString() + "'";
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += "  >= '" + _VisaIssueDate.ToShortDateString() + "'";
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += "  <= '" + _VisaIssueDate.ToShortDateString() + "'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [VisaIssueDate]");
			}
			else if(EmployeeFields.VisaExpiryDate == Target )
			{
				SQL += " [VisaExpiryDate] ";
				if(CND.EQUAL == Con )
					SQL += "  = '" + _VisaExpiryDate.ToShortDateString() + "'";
				else if(CND.GREATER == Con )
					SQL += "  > '" + _VisaExpiryDate.ToShortDateString() + "'";
				else if(CND.LESS == Con )
					SQL += "  < '" + _VisaExpiryDate.ToShortDateString() + "'";
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += "  >= '" + _VisaExpiryDate.ToShortDateString() + "'";
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += "  <= '" + _VisaExpiryDate.ToShortDateString() + "'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [VisaExpiryDate]");
			}
			else if(EmployeeFields.VisaStatus == Target )
			{
				SQL += " [VisaStatus] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _VisaStatus.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _VisaStatus.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [VisaStatus]");
			}
			else if(EmployeeFields.BasicPay == Target )
			{
				SQL += " [BasicPay] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _BasicPay;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _BasicPay;
				else if(CND.LESS == Con )
					SQL += " < 0" + _BasicPay;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _BasicPay;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _BasicPay;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [BasicPay]");
			}
			else if(EmployeeFields.Accommodation == Target )
			{
				SQL += " [Accommodation] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _Accommodation;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _Accommodation;
				else if(CND.LESS == Con )
					SQL += " < 0" + _Accommodation;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _Accommodation;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _Accommodation;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Accommodation]");
			}
			else if(EmployeeFields.Transportation == Target )
			{
				SQL += " [Transportation] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _Transportation;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _Transportation;
				else if(CND.LESS == Con )
					SQL += " < 0" + _Transportation;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _Transportation;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _Transportation;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Transportation]");
			}
			else if(EmployeeFields.OtherAllowances == Target )
			{
				SQL += " [OtherAllowances] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _OtherAllowances;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _OtherAllowances;
				else if(CND.LESS == Con )
					SQL += " < 0" + _OtherAllowances;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _OtherAllowances;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _OtherAllowances;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [OtherAllowances]");
			}
			Ds = DBA.ExecuteQuery( SQL );
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From Employee Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// Get Employee Class Objects Array (For Report Use Only). [ Develop By Sajjad ]
	/// </summary>
	/// <param name="dataTable">Data Table Must Contain Employee's Table Columns Only.</param>
	/// <returns></returns>
	public static Employee[] GetObjects(DataTable dataTable)
	{
		Employee[] obj = new Employee[dataTable.Rows.Count];
		try
		{
			for (int i = 0; i < dataTable.Rows.Count; i++)
			{
			
				obj[i] = new Employee();
				obj[i].EmpNo = int.Parse(dataTable.Rows[i][EmployeeFields.EmpNo.ToString()].ToString());
				obj[i].PassportNo = dataTable.Rows[i][EmployeeFields.PassportNo.ToString()].ToString();
				obj[i].Name = dataTable.Rows[i][EmployeeFields.Name.ToString()].ToString();
				obj[i].Nationality = dataTable.Rows[i][EmployeeFields.Nationality.ToString()].ToString();
				obj[i].DOB = DateTime.Parse(dataTable.Rows[i][EmployeeFields.DOB.ToString()].ToString());
				obj[i].NICNo = dataTable.Rows[i][EmployeeFields.NICNo.ToString()].ToString();
				obj[i].POB = dataTable.Rows[i][EmployeeFields.POB.ToString()].ToString();
				obj[i].FName = dataTable.Rows[i][EmployeeFields.FName.ToString()].ToString();
				obj[i].PassportIssueDate = DateTime.Parse(dataTable.Rows[i][EmployeeFields.PassportIssueDate.ToString()].ToString());
				obj[i].PassportExpiryDate = DateTime.Parse(dataTable.Rows[i][EmployeeFields.PassportExpiryDate.ToString()].ToString());
				obj[i].Profession = dataTable.Rows[i][EmployeeFields.Profession.ToString()].ToString();
				obj[i].VisaIssueDate = DateTime.Parse(dataTable.Rows[i][EmployeeFields.VisaIssueDate.ToString()].ToString());
				obj[i].VisaExpiryDate = DateTime.Parse(dataTable.Rows[i][EmployeeFields.VisaExpiryDate.ToString()].ToString());
				obj[i].VisaStatus = dataTable.Rows[i][EmployeeFields.VisaStatus.ToString()].ToString();
				obj[i].BasicPay = float.Parse(dataTable.Rows[i][EmployeeFields.BasicPay.ToString()].ToString());
				obj[i].Accommodation = float.Parse(dataTable.Rows[i][EmployeeFields.Accommodation.ToString()].ToString());
				obj[i].Transportation = float.Parse(dataTable.Rows[i][EmployeeFields.Transportation.ToString()].ToString());
				obj[i].OtherAllowances = float.Parse(dataTable.Rows[i][EmployeeFields.OtherAllowances.ToString()].ToString());
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Error Occure During Creating Employee Objects Array!\nSystem Exception : " + ex.Message);
		}
		return obj;
	}

	/// <summary>
	/// For Get Data From Multiple Employee Table's Fields. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetWhereMulti(params EmployeeFields[] Target)
	{
		DataSet Ds = new DataSet();
		string SQL = "";
		try
		{
			SQL = "Select * From [Employee] Where ";
			int count=Target.GetLength(0);
			for (int i = 0; i < count; i++)
			{
				if(EmployeeFields.EmpNo == Target[i] )
				SQL += "[EmpNo] =0" + _EmpNo;
				 else if(EmployeeFields.PassportNo == Target[i] )
				SQL += "[PassportNo] =' " + _PassportNo.Trim() + "'";
				 else if(EmployeeFields.Name == Target[i] )
				SQL += "[Name] =' " + _Name.Trim() + "'";
				 else if(EmployeeFields.Nationality == Target[i] )
				SQL += "[Nationality] =' " + _Nationality.Trim() + "'";
				 else if(EmployeeFields.DOB == Target[i] )
				SQL += "[DOB] ='" + _DOB.Month + "/" + _DOB.Day + "/" + _DOB.Year + "'";
				 else if(EmployeeFields.NICNo == Target[i] )
				SQL += "[NICNo] =' " + _NICNo.Trim() + "'";
				 else if(EmployeeFields.POB == Target[i] )
				SQL += "[POB] =' " + _POB.Trim() + "'";
				 else if(EmployeeFields.FName == Target[i] )
				SQL += "[FName] =' " + _FName.Trim() + "'";
				 else if(EmployeeFields.PassportIssueDate == Target[i] )
				SQL += "[PassportIssueDate] ='" + _PassportIssueDate.Month + "/" + _PassportIssueDate.Day + "/" + _PassportIssueDate.Year + "'";
				 else if(EmployeeFields.PassportExpiryDate == Target[i] )
				SQL += "[PassportExpiryDate] ='" + _PassportExpiryDate.Month + "/" + _PassportExpiryDate.Day + "/" + _PassportExpiryDate.Year + "'";
				 else if(EmployeeFields.Profession == Target[i] )
				SQL += "[Profession] =' " + _Profession.Trim() + "'";
				 else if(EmployeeFields.VisaIssueDate == Target[i] )
				SQL += "[VisaIssueDate] ='" + _VisaIssueDate.Month + "/" + _VisaIssueDate.Day + "/" + _VisaIssueDate.Year + "'";
				 else if(EmployeeFields.VisaExpiryDate == Target[i] )
				SQL += "[VisaExpiryDate] ='" + _VisaExpiryDate.Month + "/" + _VisaExpiryDate.Day + "/" + _VisaExpiryDate.Year + "'";
				 else if(EmployeeFields.VisaStatus == Target[i] )
				SQL += "[VisaStatus] =' " + _VisaStatus.Trim() + "'";
				 else if(EmployeeFields.BasicPay == Target[i] )
				SQL += "[BasicPay] =0" + _BasicPay;
				 else if(EmployeeFields.Accommodation == Target[i] )
				SQL += "[Accommodation] =0" + _Accommodation;
				 else if(EmployeeFields.Transportation == Target[i] )
				SQL += "[Transportation] =0" + _Transportation;
				 else if(EmployeeFields.OtherAllowances == Target[i] )
				SQL += "[OtherAllowances] =0" + _OtherAllowances;
				else if(EmployeeFields.AND__ == Target[i] )
					SQL += " AND ";
				else if(EmployeeFields.OR__ == Target[i] )
					SQL += " OR ";
				}
			Ds = DBA.ExecuteQuery( SQL );
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From Employee Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// For Get Data From Multiple Employee Table's Fields Only For String Searching. [ Developed By Sajjad ]
	/// </summary>
	public DataTable GetWhereLike(params EmployeeFields[] Target)
	{
		DataSet Ds = new DataSet();
		string SQL = "";
		try
		{
			SQL = "Select * From [Employee] Where ";
			int count=Target.GetLength(0);
			for (int i = 0; i < count; i++)
			{
				if(EmployeeFields.PassportNo == Target[i] )
					SQL += "[PassportNo] Like ' %" + _PassportNo.Trim() + "%'";
				if(EmployeeFields.Name == Target[i] )
					SQL += "[Name] Like ' %" + _Name.Trim() + "%'";
				if(EmployeeFields.Nationality == Target[i] )
					SQL += "[Nationality] Like ' %" + _Nationality.Trim() + "%'";
				if(EmployeeFields.NICNo == Target[i] )
					SQL += "[NICNo] Like ' %" + _NICNo.Trim() + "%'";
				if(EmployeeFields.POB == Target[i] )
					SQL += "[POB] Like ' %" + _POB.Trim() + "%'";
				if(EmployeeFields.FName == Target[i] )
					SQL += "[FName] Like ' %" + _FName.Trim() + "%'";
				if(EmployeeFields.Profession == Target[i] )
					SQL += "[Profession] Like ' %" + _Profession.Trim() + "%'";
				if(EmployeeFields.VisaStatus == Target[i] )
					SQL += "[VisaStatus] Like ' %" + _VisaStatus.Trim() + "%'";
				if (count - 1 > i)
					SQL += " AND ";
			}
			Ds = DBA.ExecuteQuery( SQL );
		}
		catch(Exception e)
		{
			Ds = null;
			throw new Exception("Can't Get Data From Employee Table.\nSystem Exception : " + e.Message);
		}
		return Ds.Tables[0];
	}

	/// <summary>
	/// For Get Max Value From Employee Table's Selected Field. [ Developed By Sajjad ]
	/// </summary>
	public int GetMax(EmployeeFields Target)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			if(EmployeeFields.EmpNo == Target )
				SQL = "SELECT Max([EmpNo]) AS [Max Value] FROM [Employee]";
			else if(EmployeeFields.PassportNo == Target )
				SQL = "SELECT Max([PassportNo]) AS [Max Value] FROM [Employee]";
			else if(EmployeeFields.Name == Target )
				SQL = "SELECT Max([Name]) AS [Max Value] FROM [Employee]";
			else if(EmployeeFields.Nationality == Target )
				SQL = "SELECT Max([Nationality]) AS [Max Value] FROM [Employee]";
			else if(EmployeeFields.DOB == Target )
				SQL = "SELECT Max([DOB]) AS [Max Value] FROM [Employee]";
			else if(EmployeeFields.NICNo == Target )
				SQL = "SELECT Max([NICNo]) AS [Max Value] FROM [Employee]";
			else if(EmployeeFields.POB == Target )
				SQL = "SELECT Max([POB]) AS [Max Value] FROM [Employee]";
			else if(EmployeeFields.FName == Target )
				SQL = "SELECT Max([FName]) AS [Max Value] FROM [Employee]";
			else if(EmployeeFields.PassportIssueDate == Target )
				SQL = "SELECT Max([PassportIssueDate]) AS [Max Value] FROM [Employee]";
			else if(EmployeeFields.PassportExpiryDate == Target )
				SQL = "SELECT Max([PassportExpiryDate]) AS [Max Value] FROM [Employee]";
			else if(EmployeeFields.Profession == Target )
				SQL = "SELECT Max([Profession]) AS [Max Value] FROM [Employee]";
			else if(EmployeeFields.VisaIssueDate == Target )
				SQL = "SELECT Max([VisaIssueDate]) AS [Max Value] FROM [Employee]";
			else if(EmployeeFields.VisaExpiryDate == Target )
				SQL = "SELECT Max([VisaExpiryDate]) AS [Max Value] FROM [Employee]";
			else if(EmployeeFields.VisaStatus == Target )
				SQL = "SELECT Max([VisaStatus]) AS [Max Value] FROM [Employee]";
			else if(EmployeeFields.BasicPay == Target )
				SQL = "SELECT Max([BasicPay]) AS [Max Value] FROM [Employee]";
			else if(EmployeeFields.Accommodation == Target )
				SQL = "SELECT Max([Accommodation]) AS [Max Value] FROM [Employee]";
			else if(EmployeeFields.Transportation == Target )
				SQL = "SELECT Max([Transportation]) AS [Max Value] FROM [Employee]";
			else if(EmployeeFields.OtherAllowances == Target )
				SQL = "SELECT Max([OtherAllowances]) AS [Max Value] FROM [Employee]";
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
	/// For Get Missing Or Next Value From Employee Table. Field Must Be Numeric And Non-Auto. [ Developed By Sajjad ]
	/// </summary>
	public int GetNext(EmployeeFields Target)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			if(EmployeeFields.EmpNo == Target )
				SQL = "SELECT [EmpNo] AS [Next Value] FROM [Employee]  ORDER BY [EmpNo]";
			else if(EmployeeFields.PassportNo == Target )
				SQL = "SELECT [PassportNo] AS [Next Value] FROM [Employee]  ORDER BY [PassportNo]";
			else if(EmployeeFields.Name == Target )
				SQL = "SELECT [Name] AS [Next Value] FROM [Employee]  ORDER BY [Name]";
			else if(EmployeeFields.Nationality == Target )
				SQL = "SELECT [Nationality] AS [Next Value] FROM [Employee]  ORDER BY [Nationality]";
			else if(EmployeeFields.DOB == Target )
				SQL = "SELECT [DOB] AS [Next Value] FROM [Employee]  ORDER BY [DOB]";
			else if(EmployeeFields.NICNo == Target )
				SQL = "SELECT [NICNo] AS [Next Value] FROM [Employee]  ORDER BY [NICNo]";
			else if(EmployeeFields.POB == Target )
				SQL = "SELECT [POB] AS [Next Value] FROM [Employee]  ORDER BY [POB]";
			else if(EmployeeFields.FName == Target )
				SQL = "SELECT [FName] AS [Next Value] FROM [Employee]  ORDER BY [FName]";
			else if(EmployeeFields.PassportIssueDate == Target )
				SQL = "SELECT [PassportIssueDate] AS [Next Value] FROM [Employee]  ORDER BY [PassportIssueDate]";
			else if(EmployeeFields.PassportExpiryDate == Target )
				SQL = "SELECT [PassportExpiryDate] AS [Next Value] FROM [Employee]  ORDER BY [PassportExpiryDate]";
			else if(EmployeeFields.Profession == Target )
				SQL = "SELECT [Profession] AS [Next Value] FROM [Employee]  ORDER BY [Profession]";
			else if(EmployeeFields.VisaIssueDate == Target )
				SQL = "SELECT [VisaIssueDate] AS [Next Value] FROM [Employee]  ORDER BY [VisaIssueDate]";
			else if(EmployeeFields.VisaExpiryDate == Target )
				SQL = "SELECT [VisaExpiryDate] AS [Next Value] FROM [Employee]  ORDER BY [VisaExpiryDate]";
			else if(EmployeeFields.VisaStatus == Target )
				SQL = "SELECT [VisaStatus] AS [Next Value] FROM [Employee]  ORDER BY [VisaStatus]";
			else if(EmployeeFields.BasicPay == Target )
				SQL = "SELECT [BasicPay] AS [Next Value] FROM [Employee]  ORDER BY [BasicPay]";
			else if(EmployeeFields.Accommodation == Target )
				SQL = "SELECT [Accommodation] AS [Next Value] FROM [Employee]  ORDER BY [Accommodation]";
			else if(EmployeeFields.Transportation == Target )
				SQL = "SELECT [Transportation] AS [Next Value] FROM [Employee]  ORDER BY [Transportation]";
			else if(EmployeeFields.OtherAllowances == Target )
				SQL = "SELECT [OtherAllowances] AS [Next Value] FROM [Employee]  ORDER BY [OtherAllowances]";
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
	/// Set All Data Fields Of Employee Table Against First Field ( Primary Key ). [ Developed By Sajjad ]
	/// </summary>
	public int SetAll()
	{
		int EffectedRows;
		string SQL;
		try
		{
			SQL = "Update [Employee] Set ";
			SQL += "[PassportNo] =' " + _PassportNo.Trim() + "'";
			SQL += ",[Name] =' " + _Name.Trim() + "'";
			SQL += ",[Nationality] =' " + _Nationality.Trim() + "'";
			SQL += ",[DOB] ='" + _DOB.Month + "/" + _DOB.Day + "/" + _DOB.Year + "'";
			SQL += ",[NICNo] =' " + _NICNo.Trim() + "'";
			SQL += ",[POB] =' " + _POB.Trim() + "'";
			SQL += ",[FName] =' " + _FName.Trim() + "'";
			SQL += ",[PassportIssueDate] ='" + _PassportIssueDate.Month + "/" + _PassportIssueDate.Day + "/" + _PassportIssueDate.Year + "'";
			SQL += ",[PassportExpiryDate] ='" + _PassportExpiryDate.Month + "/" + _PassportExpiryDate.Day + "/" + _PassportExpiryDate.Year + "'";
			SQL += ",[Profession] =' " + _Profession.Trim() + "'";
			SQL += ",[VisaIssueDate] ='" + _VisaIssueDate.Month + "/" + _VisaIssueDate.Day + "/" + _VisaIssueDate.Year + "'";
			SQL += ",[VisaExpiryDate] ='" + _VisaExpiryDate.Month + "/" + _VisaExpiryDate.Day + "/" + _VisaExpiryDate.Year + "'";
			SQL += ",[VisaStatus] =' " + _VisaStatus.Trim() + "'";
			SQL += ",[BasicPay] =0" + _BasicPay;
			SQL += ",[Accommodation] =0" + _Accommodation;
			SQL += ",[Transportation] =0" + _Transportation;
			SQL += ",[OtherAllowances] =0" + _OtherAllowances;
			SQL += " Where [EmpNo] = " + _EmpNo;
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Update The Employee Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	/// <summary>
	///"UPDATE [Employee] SET [Target] = 3.9 WHERE [Source] = 1". [ Developed By Sajjad ]
	/// </summary>
	public int SetWhere(EmployeeFields Target, EmployeeFields Source, CND Con)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			SQL = "Update [Employee] Set ";
			if(EmployeeFields.EmpNo == Target )
				SQL += "[EmpNo] =0" + _EmpNo;
			 else if(EmployeeFields.PassportNo == Target )
				SQL += "[PassportNo] =' " + _PassportNo.Trim() + "'";
			 else if(EmployeeFields.Name == Target )
				SQL += "[Name] =' " + _Name.Trim() + "'";
			 else if(EmployeeFields.Nationality == Target )
				SQL += "[Nationality] =' " + _Nationality.Trim() + "'";
			 else if(EmployeeFields.DOB == Target )
				SQL += "[DOB] ='" + _DOB.Month + "/" + _DOB.Day + "/" + _DOB.Year + "'";
			 else if(EmployeeFields.NICNo == Target )
				SQL += "[NICNo] =' " + _NICNo.Trim() + "'";
			 else if(EmployeeFields.POB == Target )
				SQL += "[POB] =' " + _POB.Trim() + "'";
			 else if(EmployeeFields.FName == Target )
				SQL += "[FName] =' " + _FName.Trim() + "'";
			 else if(EmployeeFields.PassportIssueDate == Target )
				SQL += "[PassportIssueDate] ='" + _PassportIssueDate.Month + "/" + _PassportIssueDate.Day + "/" + _PassportIssueDate.Year + "'";
			 else if(EmployeeFields.PassportExpiryDate == Target )
				SQL += "[PassportExpiryDate] ='" + _PassportExpiryDate.Month + "/" + _PassportExpiryDate.Day + "/" + _PassportExpiryDate.Year + "'";
			 else if(EmployeeFields.Profession == Target )
				SQL += "[Profession] =' " + _Profession.Trim() + "'";
			 else if(EmployeeFields.VisaIssueDate == Target )
				SQL += "[VisaIssueDate] ='" + _VisaIssueDate.Month + "/" + _VisaIssueDate.Day + "/" + _VisaIssueDate.Year + "'";
			 else if(EmployeeFields.VisaExpiryDate == Target )
				SQL += "[VisaExpiryDate] ='" + _VisaExpiryDate.Month + "/" + _VisaExpiryDate.Day + "/" + _VisaExpiryDate.Year + "'";
			 else if(EmployeeFields.VisaStatus == Target )
				SQL += "[VisaStatus] =' " + _VisaStatus.Trim() + "'";
			 else if(EmployeeFields.BasicPay == Target )
				SQL += "[BasicPay] =0" + _BasicPay;
			 else if(EmployeeFields.Accommodation == Target )
				SQL += "[Accommodation] =0" + _Accommodation;
			 else if(EmployeeFields.Transportation == Target )
				SQL += "[Transportation] =0" + _Transportation;
			 else if(EmployeeFields.OtherAllowances == Target )
				SQL += "[OtherAllowances] =0" + _OtherAllowances;
			SQL += " Where ";
			if(EmployeeFields.EmpNo == Source )
			{
				SQL += " [EmpNo] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _EmpNo;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _EmpNo;
				else if(CND.LESS == Con )
					SQL += " < 0" + _EmpNo;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _EmpNo;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _EmpNo;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [EmpNo]");
			}
			else if(EmployeeFields.PassportNo == Source )
			{
				SQL += " [PassportNo] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _PassportNo.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _PassportNo.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [PassportNo]");
			}
			else if(EmployeeFields.Name == Source )
			{
				SQL += " [Name] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _Name.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _Name.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Name]");
			}
			else if(EmployeeFields.Nationality == Source )
			{
				SQL += " [Nationality] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _Nationality.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _Nationality.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Nationality]");
			}
			else if(EmployeeFields.DOB == Target )
			{
				SQL += " [DOB] ";
				if(CND.EQUAL == Con )
					SQL += "  = '" + _DOB.ToShortDateString() + "'";
				else if(CND.GREATER == Con )
					SQL += "  > '" + _DOB.ToShortDateString() + "'";
				else if(CND.LESS == Con )
					SQL += "  < '" + _DOB.ToShortDateString() + "'";
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += "  >= '" + _DOB.ToShortDateString() + "'";
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += "  <= '" + _DOB.ToShortDateString() + "'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [DOB]");
			}
			else if(EmployeeFields.NICNo == Source )
			{
				SQL += " [NICNo] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _NICNo.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _NICNo.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [NICNo]");
			}
			else if(EmployeeFields.POB == Source )
			{
				SQL += " [POB] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _POB.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _POB.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [POB]");
			}
			else if(EmployeeFields.FName == Source )
			{
				SQL += " [FName] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _FName.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _FName.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [FName]");
			}
			else if(EmployeeFields.PassportIssueDate == Target )
			{
				SQL += " [PassportIssueDate] ";
				if(CND.EQUAL == Con )
					SQL += "  = '" + _PassportIssueDate.ToShortDateString() + "'";
				else if(CND.GREATER == Con )
					SQL += "  > '" + _PassportIssueDate.ToShortDateString() + "'";
				else if(CND.LESS == Con )
					SQL += "  < '" + _PassportIssueDate.ToShortDateString() + "'";
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += "  >= '" + _PassportIssueDate.ToShortDateString() + "'";
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += "  <= '" + _PassportIssueDate.ToShortDateString() + "'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [PassportIssueDate]");
			}
			else if(EmployeeFields.PassportExpiryDate == Target )
			{
				SQL += " [PassportExpiryDate] ";
				if(CND.EQUAL == Con )
					SQL += "  = '" + _PassportExpiryDate.ToShortDateString() + "'";
				else if(CND.GREATER == Con )
					SQL += "  > '" + _PassportExpiryDate.ToShortDateString() + "'";
				else if(CND.LESS == Con )
					SQL += "  < '" + _PassportExpiryDate.ToShortDateString() + "'";
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += "  >= '" + _PassportExpiryDate.ToShortDateString() + "'";
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += "  <= '" + _PassportExpiryDate.ToShortDateString() + "'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [PassportExpiryDate]");
			}
			else if(EmployeeFields.Profession == Source )
			{
				SQL += " [Profession] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _Profession.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _Profession.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Profession]");
			}
			else if(EmployeeFields.VisaIssueDate == Target )
			{
				SQL += " [VisaIssueDate] ";
				if(CND.EQUAL == Con )
					SQL += "  = '" + _VisaIssueDate.ToShortDateString() + "'";
				else if(CND.GREATER == Con )
					SQL += "  > '" + _VisaIssueDate.ToShortDateString() + "'";
				else if(CND.LESS == Con )
					SQL += "  < '" + _VisaIssueDate.ToShortDateString() + "'";
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += "  >= '" + _VisaIssueDate.ToShortDateString() + "'";
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += "  <= '" + _VisaIssueDate.ToShortDateString() + "'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [VisaIssueDate]");
			}
			else if(EmployeeFields.VisaExpiryDate == Target )
			{
				SQL += " [VisaExpiryDate] ";
				if(CND.EQUAL == Con )
					SQL += "  = '" + _VisaExpiryDate.ToShortDateString() + "'";
				else if(CND.GREATER == Con )
					SQL += "  > '" + _VisaExpiryDate.ToShortDateString() + "'";
				else if(CND.LESS == Con )
					SQL += "  < '" + _VisaExpiryDate.ToShortDateString() + "'";
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += "  >= '" + _VisaExpiryDate.ToShortDateString() + "'";
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += "  <= '" + _VisaExpiryDate.ToShortDateString() + "'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [VisaExpiryDate]");
			}
			else if(EmployeeFields.VisaStatus == Source )
			{
				SQL += " [VisaStatus] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _VisaStatus.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _VisaStatus.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [VisaStatus]");
			}
			else if(EmployeeFields.BasicPay == Source )
			{
				SQL += " [BasicPay] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _BasicPay;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _BasicPay;
				else if(CND.LESS == Con )
					SQL += " < 0" + _BasicPay;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _BasicPay;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _BasicPay;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [BasicPay]");
			}
			else if(EmployeeFields.Accommodation == Source )
			{
				SQL += " [Accommodation] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _Accommodation;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _Accommodation;
				else if(CND.LESS == Con )
					SQL += " < 0" + _Accommodation;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _Accommodation;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _Accommodation;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Accommodation]");
			}
			else if(EmployeeFields.Transportation == Source )
			{
				SQL += " [Transportation] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _Transportation;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _Transportation;
				else if(CND.LESS == Con )
					SQL += " < 0" + _Transportation;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _Transportation;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _Transportation;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Transportation]");
			}
			else if(EmployeeFields.OtherAllowances == Source )
			{
				SQL += " [OtherAllowances] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _OtherAllowances;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _OtherAllowances;
				else if(CND.LESS == Con )
					SQL += " < 0" + _OtherAllowances;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _OtherAllowances;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _OtherAllowances;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [OtherAllowances]");
			}
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Update The Employee Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	#endregion

	#region Other Methods

	/// <summary>
	/// For Add New Record In Employee Table. [ Developed By Sajjad ]
	/// </summary>
	public int NewEmployee()
	{
		int EffectedRows;
		string SQL;
		try
		{
			if (_EmpNo == -1)
				_EmpNo = GetMax(EmployeeFields.EmpNo) + 1;
			SQL = "Insert into [Employee](";
			SQL += " [EmpNo]";
			SQL += ",[PassportNo]";
			SQL += ",[Name]";
			SQL += ",[Nationality]";
			SQL += ",[DOB]";
			SQL += ",[NICNo]";
			SQL += ",[POB]";
			SQL += ",[FName]";
			SQL += ",[PassportIssueDate]";
			SQL += ",[PassportExpiryDate]";
			SQL += ",[Profession]";
			SQL += ",[VisaIssueDate]";
			SQL += ",[VisaExpiryDate]";
			SQL += ",[VisaStatus]";
			SQL += ",[BasicPay]";
			SQL += ",[Accommodation]";
			SQL += ",[Transportation]";
			SQL += ",[OtherAllowances]";
			SQL += ") values(";
			SQL += "0"+ _EmpNo;
			SQL += ",' "+ _PassportNo.Trim() + "'";
			SQL += ",' "+ _Name.Trim() + "'";
			SQL += ",' "+ _Nationality.Trim() + "'";
			SQL += ",'" + _DOB.Month + "/" + _DOB.Day + "/" + _DOB.Year + "'";
			SQL += ",' "+ _NICNo.Trim() + "'";
			SQL += ",' "+ _POB.Trim() + "'";
			SQL += ",' "+ _FName.Trim() + "'";
			SQL += ",'" + _PassportIssueDate.Month + "/" + _PassportIssueDate.Day + "/" + _PassportIssueDate.Year + "'";
			SQL += ",'" + _PassportExpiryDate.Month + "/" + _PassportExpiryDate.Day + "/" + _PassportExpiryDate.Year + "'";
			SQL += ",' "+ _Profession.Trim() + "'";
			SQL += ",'" + _VisaIssueDate.Month + "/" + _VisaIssueDate.Day + "/" + _VisaIssueDate.Year + "'";
			SQL += ",'" + _VisaExpiryDate.Month + "/" + _VisaExpiryDate.Day + "/" + _VisaExpiryDate.Year + "'";
			SQL += ",' "+ _VisaStatus.Trim() + "'";
			SQL += ",0"+ _BasicPay;
			SQL += ",0"+ _Accommodation;
			SQL += ",0"+ _Transportation;
			SQL += ",0"+ _OtherAllowances;
			SQL += ")";
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Insert New Record In Employee Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	/// <summary>
	/// For ReSet All Field In Employee Class Object. [ Developed By Sajjad ]
	/// </summary>
	public void InitilizeVariables()
	{
		_EmpNo = 0;
		_PassportNo = "";
		_Name = "";
		_Nationality = "";
		_DOB = DateTime.Now;
		_NICNo = "";
		_POB = "";
		_FName = "";
		_PassportIssueDate = DateTime.Now;
		_PassportExpiryDate = DateTime.Now;
		_Profession = "";
		_VisaIssueDate = DateTime.Now;
		_VisaExpiryDate = DateTime.Now;
		_VisaStatus = "";
		_BasicPay = 0;
		_Accommodation = 0;
		_Transportation = 0;
		_OtherAllowances = 0;

	}

	/// <summary>
	/// For Delete Record From Employee Table It Depend Upon Data In The Selected Field. [ Developed By Sajjad ]
	/// </summary>
	public int DeleteWhere(EmployeeFields Target, CND Con)
	{
		int EffectedRows = -1;
		string SQL;
		try
		{
			SQL = "Delete From [Employee] Where ";
			if(EmployeeFields.EmpNo == Target )
			{
				SQL += " [EmpNo] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _EmpNo;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _EmpNo;
				else if(CND.LESS == Con )
					SQL += " < 0" + _EmpNo;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _EmpNo;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _EmpNo;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [EmpNo]");
			}
			else if(EmployeeFields.PassportNo == Target )
			{
				SQL += " [PassportNo] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _PassportNo.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _PassportNo.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [PassportNo]");
			}
			else if(EmployeeFields.Name == Target )
			{
				SQL += " [Name] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _Name.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _Name.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Name]");
			}
			else if(EmployeeFields.Nationality == Target )
			{
				SQL += " [Nationality] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _Nationality.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _Nationality.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Nationality]");
			}
			else if(EmployeeFields.DOB == Target )
			{
				SQL += " [DOB] ";
				if(CND.EQUAL == Con )
					SQL += "  = '" + _DOB.ToShortDateString() + "'";
				else if(CND.GREATER == Con )
					SQL += "  > '" + _DOB.ToShortDateString() + "'";
				else if(CND.LESS == Con )
					SQL += "  < '" + _DOB.ToShortDateString() + "'";
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += "  >= '" + _DOB.ToShortDateString() + "'";
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += "  <= '" + _DOB.ToShortDateString() + "'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [DOB]");
			}
			else if(EmployeeFields.NICNo == Target )
			{
				SQL += " [NICNo] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _NICNo.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _NICNo.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [NICNo]");
			}
			else if(EmployeeFields.POB == Target )
			{
				SQL += " [POB] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _POB.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _POB.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [POB]");
			}
			else if(EmployeeFields.FName == Target )
			{
				SQL += " [FName] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _FName.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _FName.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [FName]");
			}
			else if(EmployeeFields.PassportIssueDate == Target )
			{
				SQL += " [PassportIssueDate] ";
				if(CND.EQUAL == Con )
					SQL += "  = '" + _PassportIssueDate.ToShortDateString() + "'";
				else if(CND.GREATER == Con )
					SQL += "  > '" + _PassportIssueDate.ToShortDateString() + "'";
				else if(CND.LESS == Con )
					SQL += "  < '" + _PassportIssueDate.ToShortDateString() + "'";
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += "  >= '" + _PassportIssueDate.ToShortDateString() + "'";
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += "  <= '" + _PassportIssueDate.ToShortDateString() + "'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [PassportIssueDate]");
			}
			else if(EmployeeFields.PassportExpiryDate == Target )
			{
				SQL += " [PassportExpiryDate] ";
				if(CND.EQUAL == Con )
					SQL += "  = '" + _PassportExpiryDate.ToShortDateString() + "'";
				else if(CND.GREATER == Con )
					SQL += "  > '" + _PassportExpiryDate.ToShortDateString() + "'";
				else if(CND.LESS == Con )
					SQL += "  < '" + _PassportExpiryDate.ToShortDateString() + "'";
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += "  >= '" + _PassportExpiryDate.ToShortDateString() + "'";
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += "  <= '" + _PassportExpiryDate.ToShortDateString() + "'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [PassportExpiryDate]");
			}
			else if(EmployeeFields.Profession == Target )
			{
				SQL += " [Profession] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _Profession.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _Profession.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Profession]");
			}
			else if(EmployeeFields.VisaIssueDate == Target )
			{
				SQL += " [VisaIssueDate] ";
				if(CND.EQUAL == Con )
					SQL += "  = '" + _VisaIssueDate.ToShortDateString() + "'";
				else if(CND.GREATER == Con )
					SQL += "  > '" + _VisaIssueDate.ToShortDateString() + "'";
				else if(CND.LESS == Con )
					SQL += "  < '" + _VisaIssueDate.ToShortDateString() + "'";
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += "  >= '" + _VisaIssueDate.ToShortDateString() + "'";
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += "  <= '" + _VisaIssueDate.ToShortDateString() + "'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [VisaIssueDate]");
			}
			else if(EmployeeFields.VisaExpiryDate == Target )
			{
				SQL += " [VisaExpiryDate] ";
				if(CND.EQUAL == Con )
					SQL += "  = '" + _VisaExpiryDate.ToShortDateString() + "'";
				else if(CND.GREATER == Con )
					SQL += "  > '" + _VisaExpiryDate.ToShortDateString() + "'";
				else if(CND.LESS == Con )
					SQL += "  < '" + _VisaExpiryDate.ToShortDateString() + "'";
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += "  >= '" + _VisaExpiryDate.ToShortDateString() + "'";
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += "  <= '" + _VisaExpiryDate.ToShortDateString() + "'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [VisaExpiryDate]");
			}
			else if(EmployeeFields.VisaStatus == Target )
			{
				SQL += " [VisaStatus] ";
				if(CND.EQUAL == Con )
					SQL += " = ' " + _VisaStatus.Trim() + "'";
				else if(CND.LIKE == Con )
					SQL += "  LIKE '%" + _VisaStatus.Trim() + "%'";
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [VisaStatus]");
			}
			else if(EmployeeFields.BasicPay == Target )
			{
				SQL += " [BasicPay] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _BasicPay;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _BasicPay;
				else if(CND.LESS == Con )
					SQL += " < 0" + _BasicPay;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _BasicPay;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _BasicPay;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [BasicPay]");
			}
			else if(EmployeeFields.Accommodation == Target )
			{
				SQL += " [Accommodation] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _Accommodation;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _Accommodation;
				else if(CND.LESS == Con )
					SQL += " < 0" + _Accommodation;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _Accommodation;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _Accommodation;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Accommodation]");
			}
			else if(EmployeeFields.Transportation == Target )
			{
				SQL += " [Transportation] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _Transportation;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _Transportation;
				else if(CND.LESS == Con )
					SQL += " < 0" + _Transportation;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _Transportation;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _Transportation;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [Transportation]");
			}
			else if(EmployeeFields.OtherAllowances == Target )
			{
				SQL += " [OtherAllowances] ";
				if(CND.EQUAL == Con )
					SQL += " = 0" + _OtherAllowances;
				else if(CND.GREATER == Con )
					SQL += " > 0" + _OtherAllowances;
				else if(CND.LESS == Con )
					SQL += " < 0" + _OtherAllowances;
				else if(CND.GREATER_OR_EQUAL == Con )
					SQL += " >= 0" + _OtherAllowances;
				else if(CND.LESS_OR_EQUAL == Con )
					SQL += " <= 0" + _OtherAllowances;
				else
					throw new Exception(Con.ToString() + " Condition Not Compatible With Field [OtherAllowances]");
			}
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Delete Data From Employee Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	/// <summary>
	/// For Delete Record From Employee Table It Depend Upon Data In The Selected Fields. [ Developed By Sajjad ]
	/// </summary>
	public int DeleteWhereMulti(params EmployeeFields[] Target)
	{
		int EffectedRows = -1;
		string SQL = "";
		try
		{
			SQL = "Delete From [Employee] Where ";
			int count=Target.GetLength(0);
			for (int i = 0; i < count; i++)
			{
				if(EmployeeFields.EmpNo == Target[i] )
				SQL += "[EmpNo] =0" + _EmpNo;
					else if(EmployeeFields.PassportNo == Target[i] )
				SQL += "[PassportNo] =' " + _PassportNo.Trim() + "'";
					else if(EmployeeFields.Name == Target[i] )
				SQL += "[Name] =' " + _Name.Trim() + "'";
					else if(EmployeeFields.Nationality == Target[i] )
				SQL += "[Nationality] =' " + _Nationality.Trim() + "'";
					else if(EmployeeFields.DOB == Target[i] )
				SQL += "[DOB] ='" + _DOB.Month + "/" + _DOB.Day + "/" + _DOB.Year + "'";
					else if(EmployeeFields.NICNo == Target[i] )
				SQL += "[NICNo] =' " + _NICNo.Trim() + "'";
					else if(EmployeeFields.POB == Target[i] )
				SQL += "[POB] =' " + _POB.Trim() + "'";
					else if(EmployeeFields.FName == Target[i] )
				SQL += "[FName] =' " + _FName.Trim() + "'";
					else if(EmployeeFields.PassportIssueDate == Target[i] )
				SQL += "[PassportIssueDate] ='" + _PassportIssueDate.Month + "/" + _PassportIssueDate.Day + "/" + _PassportIssueDate.Year + "'";
					else if(EmployeeFields.PassportExpiryDate == Target[i] )
				SQL += "[PassportExpiryDate] ='" + _PassportExpiryDate.Month + "/" + _PassportExpiryDate.Day + "/" + _PassportExpiryDate.Year + "'";
					else if(EmployeeFields.Profession == Target[i] )
				SQL += "[Profession] =' " + _Profession.Trim() + "'";
					else if(EmployeeFields.VisaIssueDate == Target[i] )
				SQL += "[VisaIssueDate] ='" + _VisaIssueDate.Month + "/" + _VisaIssueDate.Day + "/" + _VisaIssueDate.Year + "'";
					else if(EmployeeFields.VisaExpiryDate == Target[i] )
				SQL += "[VisaExpiryDate] ='" + _VisaExpiryDate.Month + "/" + _VisaExpiryDate.Day + "/" + _VisaExpiryDate.Year + "'";
					else if(EmployeeFields.VisaStatus == Target[i] )
				SQL += "[VisaStatus] =' " + _VisaStatus.Trim() + "'";
					else if(EmployeeFields.BasicPay == Target[i] )
				SQL += "[BasicPay] =0" + _BasicPay;
					else if(EmployeeFields.Accommodation == Target[i] )
				SQL += "[Accommodation] =0" + _Accommodation;
					else if(EmployeeFields.Transportation == Target[i] )
				SQL += "[Transportation] =0" + _Transportation;
					else if(EmployeeFields.OtherAllowances == Target[i] )
				SQL += "[OtherAllowances] =0" + _OtherAllowances;
				else if(EmployeeFields.AND__ == Target[i] )
					SQL += " AND ";
				else if(EmployeeFields.OR__ == Target[i] )
					SQL += " OR ";
			}
			EffectedRows = DBA.ExecuteNonQuery( SQL );
		}
		catch(Exception e)
		{
			EffectedRows = -1;
			throw new Exception("Can't Delete Data From Employee Table.\nSystem Exception : " + e.Message);
		}
		return EffectedRows;
	}

	#endregion

	#endregion

}