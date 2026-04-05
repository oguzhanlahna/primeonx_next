using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace primeonx_next
{
    public partial class dashboard_finance : Page
    {
        private readonly string connStr = ConfigurationManager.ConnectionStrings["PrimeonxDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            PermissionHelper.Authorize("page.dashboard_finance.view");

            if (!IsPostBack)
            {
                LoadFinanceWidgets();
                LoadTopUnpaid();
                LoadRecentTransactions();
            }
        }

        private void LoadFinanceWidgets()
        {
            DateTime now = DateTime.Now;
            DateTime monthStart = new DateTime(now.Year, now.Month, 1);
            DateTime nextMonth = monthStart.AddMonths(1);

            decimal income = 0m, expense = 0m;
            decimal outstanding = 0m;
            int unpaidCount = 0;

            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();

                using (var cmd = new SqlCommand(@"
SELECT
    ISNULL(SUM(CASE WHEN PaidAmount > 0 THEN PaidAmount ELSE 0 END), 0) AS Income,
    ISNULL(SUM(CASE WHEN PaidAmount < 0 THEN -PaidAmount ELSE 0 END), 0) AS Expense
FROM CoursePaymentHistory
WHERE PaymentDate >= @Start AND PaymentDate < @End;", conn))
                {
                    cmd.Parameters.Add("@Start", SqlDbType.DateTime).Value = monthStart;
                    cmd.Parameters.Add("@End", SqlDbType.DateTime).Value = nextMonth;

                    using (var r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            income = r["Income"] == DBNull.Value ? 0m : Convert.ToDecimal(r["Income"]);
                            expense = r["Expense"] == DBNull.Value ? 0m : Convert.ToDecimal(r["Expense"]);
                        }
                    }
                }

                using (var cmd = new SqlCommand(@"
SELECT
    ISNULL(SUM(ISNULL(cp.CourseFee,0) - ISNULL(cp.PaidAmount,0)),0) AS Outstanding,
    COUNT(1) AS Cnt
FROM CourseStudents cs
INNER JOIN CoursePayments cp ON cp.CourseStudentID = cs.CourseStudentID
WHERE cs.CourseStatus = N'Aktif'
  AND (ISNULL(cp.CourseFee,0) - ISNULL(cp.PaidAmount,0)) > 0
  AND ISNULL(cp.PaymentStatus, 1) <> 2;", conn))
                {
                    using (var r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            outstanding = r["Outstanding"] == DBNull.Value ? 0m : Convert.ToDecimal(r["Outstanding"]);
                            unpaidCount = r["Cnt"] == DBNull.Value ? 0 : Convert.ToInt32(r["Cnt"]);
                        }
                    }
                }

                conn.Close();
            }

            lblMonthIncome.Text = "₺" + income.ToString("N2", new CultureInfo("tr-TR"));
            lblMonthExpense.Text = "₺" + expense.ToString("N2", new CultureInfo("tr-TR"));
            lblMonthNet.Text = "₺" + (income - expense).ToString("N2", new CultureInfo("tr-TR"));

            lblOutstandingTotal.Text = "₺" + outstanding.ToString("N2", new CultureInfo("tr-TR"));
            lblUnpaidCount.Text = unpaidCount.ToString();
        }

        private void LoadTopUnpaid()
        {
            DataTable dt = new DataTable();

            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();

                using (var cmd = new SqlCommand(@"
SELECT TOP 10
    u.UserID,
    (u.FirstName + ' ' + u.Surname) AS FullName,
    u.Phone,
    cs.CourseStudentID,
    ISNULL(cp.CourseFee,0) AS CourseFee,
    ISNULL(cp.PaidAmount,0) AS PaidAmount,
    (ISNULL(cp.CourseFee,0) - ISNULL(cp.PaidAmount,0)) AS RemainingAmount
FROM CourseStudents cs
INNER JOIN Users u ON u.UserID = cs.UserID
INNER JOIN CoursePayments cp ON cp.CourseStudentID = cs.CourseStudentID
WHERE cs.CourseStatus = N'Aktif'
  AND (ISNULL(cp.CourseFee,0) - ISNULL(cp.PaidAmount,0)) > 0
  AND ISNULL(cp.PaymentStatus, 1) <> 2
ORDER BY (ISNULL(cp.CourseFee,0) - ISNULL(cp.PaidAmount,0)) DESC, cs.CourseStudentID DESC;", conn))
                {
                    using (var r = cmd.ExecuteReader())
                        dt.Load(r);
                }

                conn.Close();
            }

            if (dt.Rows.Count == 0)
            {
                rptTopUnpaid.DataSource = null;
                rptTopUnpaid.DataBind();
                pnlTopUnpaidEmpty.Visible = true;
                return;
            }

            pnlTopUnpaidEmpty.Visible = false;

            dt.Columns.Add("AmountText", typeof(string));
            dt.Columns.Add("DetailUrl", typeof(string));

            foreach (DataRow row in dt.Rows)
            {
                decimal remaining = row["RemainingAmount"] == DBNull.Value ? 0m : Convert.ToDecimal(row["RemainingAmount"]);
                row["AmountText"] = "₺" + remaining.ToString("N2", new CultureInfo("tr-TR"));
                row["DetailUrl"] = "/member/member-details.aspx?id=" + row["UserID"].ToString();
            }

            rptTopUnpaid.DataSource = dt;
            rptTopUnpaid.DataBind();
        }

        private void LoadRecentTransactions()
        {
            DataTable dt = new DataTable();

            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();

                using (var cmd = new SqlCommand(@"
SELECT TOP 12
    cph.PaymentHistoryID,
    cph.CourseStudentID,
    cph.PaymentDate,
    cph.PaidAmount,
    u.UserID,
    (u.FirstName + ' ' + u.Surname) AS FullName
FROM CoursePaymentHistory cph
INNER JOIN CourseStudents cs ON cs.CourseStudentID = cph.CourseStudentID
INNER JOIN Users u ON u.UserID = cs.UserID
ORDER BY cph.PaymentDate DESC, cph.PaymentHistoryID DESC;", conn))
                {
                    using (var r = cmd.ExecuteReader())
                        dt.Load(r);
                }

                conn.Close();
            }

            if (dt.Rows.Count == 0)
            {
                rptRecentTransactions.DataSource = null;
                rptRecentTransactions.DataBind();
                pnlRecentTransactionsEmpty.Visible = true;
                return;
            }

            pnlRecentTransactionsEmpty.Visible = false;

            dt.Columns.Add("AmountText", typeof(string));
            dt.Columns.Add("PaymentDateText", typeof(string));
            dt.Columns.Add("TypeText", typeof(string));
            dt.Columns.Add("TypeBadgeCss", typeof(string));
            dt.Columns.Add("DetailUrl", typeof(string));

            foreach (DataRow row in dt.Rows)
            {
                decimal amt = row["PaidAmount"] == DBNull.Value ? 0m : Convert.ToDecimal(row["PaidAmount"]);
                bool isIncome = amt >= 0m;

                row["TypeText"] = isIncome ? "Gelir" : "Gider";
                row["TypeBadgeCss"] = isIncome ? "badge badge-soft-success" : "badge badge-soft-danger";
                row["AmountText"] = "₺" + Math.Abs(amt).ToString("N2", new CultureInfo("tr-TR"));

                DateTime d = row["PaymentDate"] == DBNull.Value ? DateTime.Now : Convert.ToDateTime(row["PaymentDate"]);
                row["PaymentDateText"] = d.ToString("dd.MM.yyyy HH:mm");

                row["DetailUrl"] = "/member/member-details.aspx?id=" + row["UserID"].ToString();
            }

            rptRecentTransactions.DataSource = dt;
            rptRecentTransactions.DataBind();
        }
    }
}


