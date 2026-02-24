using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;

public partial class TAcc
{
    public string Header
    {
        get
        {
            HAcc obj = new HAcc();
            obj.AccNo = _HAccNo;
            DataTable dt = new DataTable();
            dt = obj.GetWhere(HAccFields.AccNo, CND.EQUAL);
            if (dt.Rows.Count > 0)
                return dt.Rows[0][HAccFields.AccName.ToString()].ToString().Trim();
            else
                return "";
        }
    }

    public string SubHeader
    {
        get
        {
            SAcc obj = new SAcc();
            obj.AccNo = _SAccNo;
            obj.HAccNo = _HAccNo;
            DataTable dt = new DataTable();
            dt = obj.GetWhereMulti(SAccFields.AccNo, SAccFields.AND__, SAccFields.HAccNo);
            if (dt.Rows.Count > 0)
                return dt.Rows[0][SAccFields.AccName.ToString()].ToString().Trim();
            else
                return "";
        }
    }
}

public partial class VoucherTransactions
{
    public string VoucherType
    {
        get
        {
            Vouchers obj = new Vouchers(_VoucherID);
            VoucherType obj1 = new VoucherType(obj.TypeID);
            return obj1.Name;
        }
    }

    public string Date
    {
        get
        {
            Vouchers obj = new Vouchers(_VoucherID);
            return obj.Date;
        }
    }

    public string VoucherDescription
    {
        get
        {
            Vouchers obj = new Vouchers(_VoucherID);
            return obj.Description;
        }
    }

    public static float balance = 0.0f;
    public float Balance
    {
        get
        {
            balance += (_Debit - _Credit);
            return balance;
        }
    }

    public DateTime Sdt;

    public float OpeningBalance
    {
        get
        {
            float prvBalance = 0f, OB = 0f;
            OpeningBalances obj = new OpeningBalances();
            obj.SAccNo = _SAcc;
            obj.HAccNo = _HAcc;
            obj.AccNo = _AccNo;
            FanincialYears obj1 = new FanincialYears();
            obj1.Active = true;
            if (obj1.GetWhere(FanincialYearsFields.Active, CND.EQUAL).Rows.Count > 0)
                obj1 = new FanincialYears(int.Parse((obj1.GetWhere(FanincialYearsFields.Active, CND.EQUAL).Rows[0][FanincialYearsFields.ID.ToString()].ToString())));
            obj.FanincialYearID = obj1.ID;
            DataTable dt1 = new DataTable();
            dt1 = DBA.ExecuteQuery("Select * From [VoucherTransactions] Where [AccNo] =' " + AccNo + "' AND [SAcc] =' " + SAcc + "' AND [HAcc] =' " + HAcc + "' AND ( CurrentDate > '" + obj1.StartYear.ToShortDateString() + "' AND CurrentDate < '" + Sdt.ToShortDateString() + "') ORDER BY CurrentDate,VoucherID").Tables[0];
            for (int i = 0; i < dt1.Rows.Count; i++)
                prvBalance += (float.Parse(dt1.Rows[i][VoucherTransactionsFields.Debit.ToString()].ToString()) - float.Parse(dt1.Rows[i][VoucherTransactionsFields.Credit.ToString()].ToString()));
            DataTable dataTable = new DataTable();
            dataTable = obj.GetWhereMulti(OpeningBalancesFields.AccNo, OpeningBalancesFields.AND__, OpeningBalancesFields.SAccNo, OpeningBalancesFields.AND__, OpeningBalancesFields.HAccNo, OpeningBalancesFields.AND__, OpeningBalancesFields.FanincialYearID);
            if (dataTable.Rows.Count > 0)
                OB = float.Parse(dataTable.Rows[0][OpeningBalancesFields.Balance.ToString()].ToString());
            return OB + prvBalance;
        }
    }

    private float _OpeningBalanceHeader;

    public float OpeningBalanceHeader
    {
        get
        {
            return _OpeningBalanceHeader;
        }
        set
        {
            _OpeningBalanceHeader = value;
        }
    }

    private float _OpeningBalanceSub;

    public float OpeningBalanceSub
    {
        get
        {
            return _OpeningBalanceSub;
        }
        set
        {
            _OpeningBalanceSub = value;
        }
    }

    public static float HOB = 0, SOB = 0;

    public float BalanceHeader
    {
        get
        {
            HOB += (_Debit - _Credit);
            return HOB;
        }
    }

    public float BalanceSub
    {
        get
        {
            SOB += (_Debit - _Credit);
            return SOB;
        }
    }
    /// <summary>
    /// Update Debit/Credit As Header Sum Debit/Credit
    /// </summary>
    /// <param name="start">Opening Date</param>
    /// <param name="end">Closing Date</param>
    /// <returns></returns>
    public VoucherTransactions[] GroupByHeader(DateTime start, DateTime end)
    {
        VoucherTransactions[] obj1 = new VoucherTransactions[1];
        DataSet Ds = new DataSet();
        string d1, d2;
        d1 = start.Year + "-" + start.Month + "-" + start.Day;
        d2 = end.Year + "-" + end.Month + "-" + end.Day;
        DataTable dt = new DataTable();
        DataTable dt1 = new DataTable();
        dt = DBA.ExecuteQuery("SELECT * FROM Accounts").Tables[0];
        float Debit, Credit;
        int objCount = 1;
        for (int i = 0; i < dt.Rows.Count; i++)
        {
            Debit = 0.0f;
            Credit = 0.0f;
            if (i > 0)
                if (dt.Rows[i]["HAccNo"].ToString() == dt.Rows[i - 1]["HAccNo"].ToString())
                    continue;
            Ds = DBA.ExecuteQuery("SELECT * FROM dbo.VoucherTransactions WHERE (CurrentDate >= CONVERT(DATETIME, '" + d1 + " 00:00:00', 102)) AND (CurrentDate <= CONVERT(DATETIME, '" + d2 + " 00:00:00', 102)) AND (HAcc = '" + dt.Rows[i]["HAccNo"].ToString() + "')");
            int j = 0;
            if (Ds.Tables.Count > 0)
            {
                for (j = 0; j < Ds.Tables[0].Rows.Count; j++)
                {
                    Debit += float.Parse(Ds.Tables[0].Rows[j]["Debit"].ToString());
                    Credit += float.Parse(Ds.Tables[0].Rows[j]["Credit"].ToString());
                }
                if (j > 0)
                {
                    VoucherTransactions[] obj2;
                    obj2 = obj1;
                    obj1 = new VoucherTransactions[objCount];
                    for (int k = 0; k < objCount - 1; k++)
                        obj1[k] = obj2[k];
                    objCount--;
                    obj1[objCount] = new VoucherTransactions();
                    obj1[objCount].HAcc = Ds.Tables[0].Rows[0]["HAcc"].ToString();
                    obj1[objCount].SAcc = Ds.Tables[0].Rows[0]["SAcc"].ToString();
                    obj1[objCount].AccNo = Ds.Tables[0].Rows[0]["AccNo"].ToString();
                    obj1[objCount].Description = Ds.Tables[0].Rows[0]["Description"].ToString();
                    obj1[objCount].Debit = Debit;
                    obj1[objCount].Credit = Credit;
                    //// For Balance
                    FanincialYears obj3 = new FanincialYears();
                    obj3.Active = true;
                    DataTable dt3 = new DataTable();
                    dt3 = obj3.GetWhere(FanincialYearsFields.Active, CND.EQUAL);
                    Debit = Credit = 0.0f;
                    DateTime dat3 = new DateTime();
                    dat3 = DateTime.Parse(dt3.Rows[0][FanincialYearsFields.StartYear.ToString()].ToString());
                    string d3 = dat3.Year.ToString() + "-" + dat3.Month.ToString() + "-" + dat3.Day.ToString();
                    DataSet Ds1 = DBA.ExecuteQuery("SELECT * FROM dbo.VoucherTransactions WHERE (CurrentDate >= CONVERT(DATETIME, '" + d3 + " 00:00:00', 102)) AND (CurrentDate < CONVERT(DATETIME, '" + d1 + " 00:00:00', 102)) AND (HAcc = '" + dt.Rows[i]["HAccNo"].ToString() + "')");
                    if (Ds1.Tables.Count > 0)
                    {
                        for (j = 0; j < Ds1.Tables[0].Rows.Count; j++)
                        {
                            Debit += float.Parse(Ds1.Tables[0].Rows[j]["Debit"].ToString());
                            Credit += float.Parse(Ds1.Tables[0].Rows[j]["Credit"].ToString());
                        }
                    }
                    ////
                    obj1[objCount].OpeningBalanceHeader = Debit - Credit;
                    objCount += 2;
                }
            }
        }
        return obj1;
    }
    /// <summary>
    /// Update Debit/Credit As SubHead Sum Debit/Credit
    /// </summary>
    /// <param name="start">Opening Date</param>
    /// <param name="end">Closing Date</param>
    /// <returns></returns>
    public VoucherTransactions[] GroupBySub(DateTime start, DateTime end)
    {
        VoucherTransactions[] obj1 = new VoucherTransactions[1];
        DataSet Ds = new DataSet();
        string d1, d2;
        d1 = start.Year + "-" + start.Month + "-" + start.Day;
        d2 = end.Year + "-" + end.Month + "-" + end.Day;
        DataTable dt = new DataTable();
        DataTable dt1 = new DataTable();
        dt = DBA.ExecuteQuery("SELECT * FROM Accounts WHERE HAccNo = ' " + _HAcc.Trim() + "'").Tables[0];
        float Debit, Credit;
        int objCount = 1;
        for (int i = 0; i < dt.Rows.Count; i++)
        {
            Debit = 0.0f;
            Credit = 0.0f;
            if (i > 0)
                if (dt.Rows[i]["SAccNo"].ToString() == dt.Rows[i - 1]["SAccNo"].ToString())
                    continue;
            Ds = DBA.ExecuteQuery("SELECT * FROM dbo.VoucherTransactions WHERE (CurrentDate >= CONVERT(DATETIME, '" + d1 + " 00:00:00', 102)) AND (CurrentDate <= CONVERT(DATETIME, '" + d2 + " 00:00:00', 102)) AND (HAcc = '" + dt.Rows[i]["HAccNo"].ToString() + "') AND (SAcc = '" + dt.Rows[i]["SAccNo"].ToString() + "')");
            int j = 0;
            if (Ds.Tables.Count > 0)
            {
                for (j = 0; j < Ds.Tables[0].Rows.Count; j++)
                {
                    Debit += float.Parse(Ds.Tables[0].Rows[j]["Debit"].ToString());
                    Credit += float.Parse(Ds.Tables[0].Rows[j]["Credit"].ToString());
                }
                if (j > 0)
                {
                    VoucherTransactions[] obj2;
                    obj2 = obj1;
                    obj1 = new VoucherTransactions[objCount];
                    for (int k = 0; k < objCount - 1; k++)
                        obj1[k] = obj2[k];
                    objCount--;
                    obj1[objCount] = new VoucherTransactions();
                    obj1[objCount].HAcc = Ds.Tables[0].Rows[0]["HAcc"].ToString();
                    obj1[objCount].SAcc = Ds.Tables[0].Rows[0]["SAcc"].ToString();
                    obj1[objCount].AccNo = Ds.Tables[0].Rows[0]["AccNo"].ToString();
                    obj1[objCount].Description = Ds.Tables[0].Rows[0]["Description"].ToString();
                    obj1[objCount].Debit = Debit;
                    obj1[objCount].Credit = Credit;
                    //// For Balance
                    FanincialYears obj3 = new FanincialYears();
                    obj3.Active = true;
                    DataTable dt3 = new DataTable();
                    dt3 = obj3.GetWhere(FanincialYearsFields.Active, CND.EQUAL);
                    Debit = Credit = 0.0f;
                    DateTime dat3 = new DateTime();
                    dat3 = DateTime.Parse(dt3.Rows[0][FanincialYearsFields.StartYear.ToString()].ToString());
                    string d3 = dat3.Year.ToString() + "-" + dat3.Month.ToString() + "-" + dat3.Day.ToString();
                    DataSet Ds1 = DBA.ExecuteQuery("SELECT * FROM dbo.VoucherTransactions WHERE (CurrentDate >= CONVERT(DATETIME, '" + d3 + " 00:00:00', 102)) AND (CurrentDate < CONVERT(DATETIME, '" + d1 + " 00:00:00', 102)) AND (HAcc = '" + dt.Rows[i]["HAccNo"].ToString() + "' AND SAcc = '" + dt.Rows[i]["SAccNo"].ToString() + "')");
                    if (Ds1.Tables.Count > 0)
                    {
                        for (j = 0; j < Ds1.Tables[0].Rows.Count; j++)
                        {
                            Debit += float.Parse(Ds1.Tables[0].Rows[j]["Debit"].ToString());
                            Credit += float.Parse(Ds1.Tables[0].Rows[j]["Credit"].ToString());
                        }
                    }
                    ////
                    obj1[objCount].OpeningBalanceSub = Debit - Credit;
                    objCount += 2;
                }
            }
        }
        return obj1;
    }
    /// <summary>
    /// Update Debit/Credit As Transaction Sum Debit/Credit
    /// </summary>
    /// <param name="start">Opening Date</param>
    /// <param name="end">Closing Date</param>
    /// <returns></returns>
    public VoucherTransactions[] GroupByTransaction(DateTime start, DateTime end)
    {
        VoucherTransactions[] obj1 = new VoucherTransactions[1];
        DataSet Ds = new DataSet();
        string d1, d2;
        d1 = start.Year + "-" + start.Month + "-" + start.Day;
        d2 = end.Year + "-" + end.Month + "-" + end.Day;
        DataTable dt = new DataTable();
        DataTable dt1 = new DataTable();
        dt = DBA.ExecuteQuery("SELECT * FROM Accounts WHERE HAccNo = ' " + _HAcc.Trim() + "' AND SAccNo = ' " + _SAcc.Trim() + "'").Tables[0];
        float Debit, Credit;
        int objCount = 1;
        for (int i = 0; i < dt.Rows.Count; i++)
        {
            Debit = 0.0f;
            Credit = 0.0f;
            if (i > 0)
                if (dt.Rows[i]["AccNo"].ToString() == dt.Rows[i - 1]["AccNo"].ToString())
                    continue;
            Ds = DBA.ExecuteQuery("SELECT * FROM dbo.VoucherTransactions WHERE (CurrentDate >= CONVERT(DATETIME, '" + d1 + " 00:00:00', 102)) AND (CurrentDate <= CONVERT(DATETIME, '" + d2 + " 00:00:00', 102)) AND (HAcc = '" + dt.Rows[i]["HAccNo"].ToString() + "') AND (SAcc = '" + dt.Rows[i]["SAccNo"].ToString() + "') AND (AccNo = '" + dt.Rows[i]["AccNo"].ToString() + "')");
            int j = 0;
            if (Ds.Tables.Count > 0)
            {
                for (j = 0; j < Ds.Tables[0].Rows.Count; j++)
                {
                    Debit += float.Parse(Ds.Tables[0].Rows[j]["Debit"].ToString());
                    Credit += float.Parse(Ds.Tables[0].Rows[j]["Credit"].ToString());
                }
                if (j > 0)
                {
                    VoucherTransactions[] obj2;
                    obj2 = obj1;
                    obj1 = new VoucherTransactions[objCount];
                    for (int k = 0; k < objCount - 1; k++)
                        obj1[k] = obj2[k];
                    objCount--;
                    obj1[objCount] = new VoucherTransactions();
                    obj1[objCount].Sdt = Sdt;
                    obj1[objCount].HAcc = Ds.Tables[0].Rows[0]["HAcc"].ToString();
                    obj1[objCount].SAcc = Ds.Tables[0].Rows[0]["SAcc"].ToString();
                    obj1[objCount].AccNo = Ds.Tables[0].Rows[0]["AccNo"].ToString();
                    obj1[objCount].Description = Ds.Tables[0].Rows[0]["Description"].ToString();
                    obj1[objCount].Debit = Debit;
                    obj1[objCount].Credit = Credit;
                    objCount += 2;
                }
            }
        }
        return obj1;
    }

    public string Header
    {
        get
        {
            HAcc obj = new HAcc();
            obj.AccNo = _HAcc;
            DataTable dt = new DataTable();
            dt = obj.GetWhere(HAccFields.AccNo, CND.EQUAL);
            if (dt.Rows.Count > 0)
                return dt.Rows[0][HAccFields.AccName.ToString()].ToString().Trim();
            else
                return "";
        }
    }

    public string SubHeader
    {
        get
        {
            SAcc obj = new SAcc();
            obj.AccNo = _SAcc;
            obj.HAccNo = _HAcc;
            DataTable dt = new DataTable();
            dt = obj.GetWhereMulti(SAccFields.AccNo, SAccFields.AND__, SAccFields.HAccNo);
            if (dt.Rows.Count > 0)
                return dt.Rows[0][SAccFields.AccName.ToString()].ToString().Trim();
            else
                return "";
        }
    }
}

public partial class Vouchers
{
    public string VoucherType
    {
        get
        {
            VoucherType obj = new VoucherType(_TypeID);
            return obj.Name;
        }
    }

    public DataTable GetByDate(DateTime start, DateTime end, int VoucherType)
    {
        DataSet Ds = new DataSet();
        Ds = DBA.ExecuteQuery("SELECT * FROM [" + TABLES.Vouchers.ToString() + "]" + " WHERE [" + VouchersFields.CurrentDate.ToString() + "] >= '" + start.ToShortDateString() + "' AND [" + VouchersFields.CurrentDate.ToString() + "] <= '" + end.ToShortDateString() + "'" + " AND " + VouchersFields.TypeID + " = " + VoucherType.ToString());
        return Ds.Tables[0];
    }
    
    public DataTable GetByDateAllVouchers(DateTime start, DateTime end, int VoucherType)
    {
        DataSet Ds = new DataSet();
        //Ds = DBA.ExecuteQuery("SELECT * FROM [" + TABLES.Vouchers.ToString() + "]" + " WHERE [" + VouchersFields.CurrentDate.ToString() + "] >= '" + start.ToShortDateString() + "' AND [" + VouchersFields.CurrentDate.ToString() + "] <= '" + end.ToShortDateString() + "'");
		Ds = DBA.ExecuteQuery("SELECT * FROM [" + TABLES.Vouchers.ToString() + "]" + " WHERE [" + VouchersFields.CurrentDate.ToString() + "] >= '" + start.Year + "/" + start.Month + "/" + start.Day + "' AND [" + VouchersFields.CurrentDate.ToString() + "] <= '" + end.Year + "/" + end.Month + "/" + end.Day + "'");
        return Ds.Tables[0];
    }

    public int GetMaxVoucherID(int VoucherType,DateTime VoucherDate)
    {
        try
        {
            /* For SQL Server
			 * 
			 * string SQL = "select max([" + VouchersFields.VoucherNo.ToString() + "]) as maxi from " + TABLES.Vouchers.ToString() + " where " + VouchersFields.TypeID.ToString() + "= " + VoucherType.ToString() + " and " + VouchersFields.CurrentDate.ToString() + " >= '" + VoucherDate.Year.ToString() + "-" + VoucherDate.Month.ToString() + "-01 00:00:00' and " + VouchersFields.CurrentDate.ToString() + " <= '" + VoucherDate.Year.ToString() + "-" + VoucherDate.Month.ToString() + "-" + DateTime.DaysInMonth(VoucherDate.Year, VoucherDate.Month).ToString() + " 00:00:00'";
			 * 
			*/
			string SQL = "select max([" + VouchersFields.VoucherNo.ToString() + "]) as maxi from " + TABLES.Vouchers.ToString() + " where " + VouchersFields.TypeID.ToString() + "= " + VoucherType.ToString() + "";
            DataSet Ds = new DataSet();
            Ds = DBA.ExecuteQuery(SQL);
            if (Ds.Tables.Count > 0)
                if (Ds.Tables[0].Rows.Count > 0)
                    if (Ds.Tables[0].Rows[0]["maxi"] != DBNull.Value)
                        return int.Parse(Ds.Tables[0].Rows[0]["maxi"].ToString());
            return 0;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
        return 0;
    }
}