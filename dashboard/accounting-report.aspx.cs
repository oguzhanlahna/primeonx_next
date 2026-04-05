// accounting-report.aspx.cs (FULL)
// - Server-side paging (PAGE_SIZE)
// - Filters: date range, income/expense, method, search, min/max amount
// - Totals + transaction count
// - Excel export as CSV (UTF-8 BOM) with semicolon delimiter for TR Excel

using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web.UI;

namespace primeonx_next
{
    public partial class accounting_report : Page
    {
        private readonly string connStr = ConfigurationManager.ConnectionStrings["PrimeonxDB"].ConnectionString;

        private const int PAGE_SIZE = 25;

        private int PageIndex
        {
            get { return ViewState["PageIndex"] == null ? 0 : (int)ViewState["PageIndex"]; }
            set { ViewState["PageIndex"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            PermissionHelper.Authorize("page.accounting_report.view");

            if (!IsPostBack)
            {
                DateTime today = DateTime.Now.Date;

                txtStartDate.Text = today.AddDays(-30).ToString("yyyy-MM-dd");
                txtEndDate.Text = today.ToString("yyyy-MM-dd");

                ddlTransactionType.SelectedValue = "";
                ddlMethod.Items.Clear();
                ddlMethod.Items.Add(new System.Web.UI.WebControls.ListItem("Tümü", ""));

                txtSearch.Text = "";
                txtMinAmount.Text = "";
                txtMaxAmount.Text = "";

                PageIndex = 0;

                BindMethodDropdown();
                LoadReport();
            }
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            PageIndex = 0;
            LoadReport();
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadReport();
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            DateTime today = DateTime.Now.Date;

            txtStartDate.Text = today.AddDays(-30).ToString("yyyy-MM-dd");
            txtEndDate.Text = today.ToString("yyyy-MM-dd");

            ddlTransactionType.SelectedValue = "";
            ddlMethod.SelectedValue = "";

            txtSearch.Text = "";
            txtMinAmount.Text = "";
            txtMaxAmount.Text = "";

            PageIndex = 0;

            BindMethodDropdown();
            LoadReport();
        }

        protected void lbPrev_Click(object sender, EventArgs e)
        {
            if (PageIndex > 0) PageIndex--;
            LoadReport();
        }

        protected void lbNext_Click(object sender, EventArgs e)
        {
            PageIndex++;
            LoadReport();
        }

        protected void btnExportExcel_Click(object sender, EventArgs e)
        {
            decimal income, expense;
            int totalCount;
            DataTable dt = GetFinanceRows(pageIndex: 0, pageSize: int.MaxValue, out income, out expense, out totalCount);

            Response.Clear();
            Response.Buffer = true;
            Response.Charset = "utf-8";
            Response.ContentEncoding = Encoding.UTF8;

            string filename = "accounting-report_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".csv";
            Response.AddHeader("Content-Disposition", "attachment;filename=" + filename);
            Response.ContentType = "text/csv";
            Response.Write("\uFEFF"); // UTF-8 BOM

            // TR Excel -> semicolon delimiter
            Response.Write("Tarih;Öğrenci;Kurs;Ödemeyi Alan;Yöntem;İşlem Türü;Açıklama;Tutar\r\n");

            foreach (DataRow r in dt.Rows)
            {
                string line =
                    Csv(r["PaymentDateText"]) + ";" +
                    Csv(r["FullName"]) + ";" +
                    Csv(r["CourseName"]) + ";" +
                    Csv(r["ReceivedBy"]) + ";" +
                    Csv(r["MethodText"]) + ";" +
                    Csv((bool)r["IsIncome"] ? "Gelir" : "Gider") + ";" +
                    Csv(r["Description"]) + ";" +
                    Csv(r["AmountText"]);

                Response.Write(line + "\r\n");
            }

            Response.End();
        }

        private void LoadReport()
        {
            BindMethodDropdown();

            decimal income, expense;
            int totalCount;

            DataTable dt = GetFinanceRows(PageIndex, PAGE_SIZE, out income, out expense, out totalCount);

            lblTotalIncome.Text = "₺" + FormatTry(income);
            lblTotalExpense.Text = "₺" + FormatTry(expense);
            lblNetProfit.Text = "₺" + FormatTry(income - expense);

            lblTxnCount.Text = totalCount.ToString("N0", new CultureInfo("tr-TR"));

            int totalPages = (int)Math.Ceiling(totalCount / (double)PAGE_SIZE);
            if (totalPages <= 0) totalPages = 1;

            // PageIndex overflow protection
            if (PageIndex >= totalPages) PageIndex = totalPages - 1;
            if (PageIndex < 0) PageIndex = 0;

            lblPageInfo.Text = (PageIndex + 1) + " / " + totalPages;

            lbPrev.Enabled = PageIndex > 0;
            lbNext.Enabled = PageIndex < (totalPages - 1);

            lblResultInfo.Text = totalCount == 0
                ? "0 kayıt"
                : string.Format(new CultureInfo("tr-TR"),
                    "{0:N0} kayıt • {1:N0}-{2:N0} arası gösteriliyor",
                    totalCount,
                    (PageIndex * PAGE_SIZE) + 1,
                    Math.Min((PageIndex + 1) * PAGE_SIZE, totalCount));

            lblActiveFilter.Text = BuildActiveFilterLabel();

            if (dt.Rows.Count == 0)
            {
                rptFinance.DataSource = null;
                rptFinance.DataBind();
                pnlEmpty.Visible = true;
                return;
            }

            pnlEmpty.Visible = false;
            rptFinance.DataSource = dt;
            rptFinance.DataBind();
        }

        private void BindMethodDropdown()
        {
            // Keep selection if possible
            string current = ddlMethod.SelectedValue;

            ddlMethod.Items.Clear();
            ddlMethod.Items.Add(new System.Web.UI.WebControls.ListItem("Tümü", ""));

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                if (!TableExists(conn, "CoursePaymentHistory") || !ColumnExists(conn, "CoursePaymentHistory", "PaymentMethod"))
                    return;

                string cancelFilter = ColumnExists(conn, "CoursePaymentHistory", "PaymentStatus")
                    ? " AND ISNULL(PaymentStatus,1) <> 2 "
                    : "";

                string sql = $@"
SELECT DISTINCT ISNULL(NULLIF(LTRIM(RTRIM(CAST(PaymentMethod AS NVARCHAR(100)))),''),'-') AS Method
FROM CoursePaymentHistory
WHERE PaymentDate IS NOT NULL
{cancelFilter}
ORDER BY Method";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            string method = r["Method"].ToString();
                            ddlMethod.Items.Add(new System.Web.UI.WebControls.ListItem(method, method == "-" ? "" : method));
                        }
                    }
                }
            }

            if (!string.IsNullOrEmpty(current) && ddlMethod.Items.FindByValue(current) != null)
                ddlMethod.SelectedValue = current;
        }

        private DataTable GetFinanceRows(int pageIndex, int pageSize, out decimal totalIncome, out decimal totalExpense, out int totalCount)
        {
            totalIncome = 0m;
            totalExpense = 0m;
            totalCount = 0;

            DateTime start = ReadDate(txtStartDate.Text);
            DateTime end = ReadDate(txtEndDate.Text);

            if (end < start)
            {
                var t = start;
                start = end;
                end = t;
            }

            DateTime endExclusive = end.AddDays(1);

            // Filters
            string type = ddlTransactionType.SelectedValue ?? "";
            string method = ddlMethod.SelectedValue ?? "";
            string search = (txtSearch.Text ?? "").Trim();
            decimal? minAmount = ReadDecimalNullable(txtMinAmount.Text);
            decimal? maxAmount = ReadDecimalNullable(txtMaxAmount.Text);

            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                // Cancel / soft-delete filters
                string cancelFilter = ColumnExists(conn, "CoursePaymentHistory", "PaymentStatus")
                    ? " AND ISNULL(h.PaymentStatus,1) <> 2 "
                    : "";

                string csPasifFilter = ColumnExists(conn, "CourseStudents", "Pasif") ? " AND ISNULL(cs.Pasif,0)=0 " : "";
                string coursePasifFilter = ColumnExists(conn, "Courses", "Pasif") ? " AND ISNULL(c.Pasif,0)=0 " : "";
                string userPasifFilter = ColumnExists(conn, "Users", "Pasif") ? " AND ISNULL(u.Pasif,0)=0 " : "";

                string signFilter =
                    type == "income" ? " AND h.PaidAmount > 0 " :
                    type == "expense" ? " AND h.PaidAmount < 0 " :
                    "";

                string methodFilter = !string.IsNullOrWhiteSpace(method) ? " AND LTRIM(RTRIM(CAST(h.PaymentMethod AS NVARCHAR(100)))) = @Method " : "";

                string searchFilter = "";
                if (!string.IsNullOrWhiteSpace(search))
                {
                    // student name / course name / notification
                    searchFilter = @" AND (
                        (u.FirstName + ' ' + u.Surname) LIKE @Search OR
                        c.CourseName LIKE @Search OR
                        ISNULL(CAST(h.PaymentNotification AS NVARCHAR(4000)),'') LIKE @Search
                    ) ";
                }

                string minMaxFilter = "";
                if (minAmount.HasValue)
                    minMaxFilter += " AND ABS(h.PaidAmount) >= @MinAmount ";
                if (maxAmount.HasValue)
                    minMaxFilter += " AND ABS(h.PaidAmount) <= @MaxAmount ";

                string receivedJoin = "";
                string receivedSelect = "CAST('-' AS NVARCHAR(200)) AS ReceivedBy";

                if (ColumnExists(conn, "CoursePayments", "Created_By"))
                {
                    receivedJoin = "LEFT JOIN CoursePayments cp ON cp.CourseStudentID = h.CourseStudentID " +
                                   "LEFT JOIN Users ru ON ru.UserID = cp.Created_By";

                    receivedSelect = "ISNULL(NULLIF(LTRIM(RTRIM(ru.FirstName + ' ' + ru.Surname)), ''), '-') AS ReceivedBy";
                }

                // DATA (paged)
                string paging = "";
                if (pageSize != int.MaxValue)
                    paging = " OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY ";

                string sqlData = $@"
SELECT
    u.UserID,
    (u.FirstName + ' ' + u.Surname) AS FullName,
    c.CourseName,
    h.CourseStudentID,
    h.PaidAmount,
    h.PaymentDate,
    h.PaymentMethod,
    h.PaymentNotification,
    {receivedSelect}
FROM CoursePaymentHistory h
INNER JOIN CourseStudents cs ON cs.CourseStudentID = h.CourseStudentID
INNER JOIN Users u ON u.UserID = cs.UserID
INNER JOIN Courses c ON c.CourseID = cs.CourseID
{receivedJoin}
WHERE h.PaymentDate >= @Start AND h.PaymentDate < @End
{cancelFilter}
{csPasifFilter}
{coursePasifFilter}
{userPasifFilter}
{signFilter}
{methodFilter}
{searchFilter}
{minMaxFilter}
ORDER BY h.PaymentDate DESC
{paging}";

                using (SqlCommand cmd = new SqlCommand(sqlData, conn))
                {
                    cmd.Parameters.Add("@Start", SqlDbType.DateTime).Value = start;
                    cmd.Parameters.Add("@End", SqlDbType.DateTime).Value = endExclusive;

                    if (!string.IsNullOrWhiteSpace(method))
                        cmd.Parameters.Add("@Method", SqlDbType.NVarChar, 100).Value = method;

                    if (!string.IsNullOrWhiteSpace(search))
                        cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 200).Value = "%" + search + "%";

                    if (minAmount.HasValue)
                        cmd.Parameters.Add("@MinAmount", SqlDbType.Decimal).Value = minAmount.Value;

                    if (maxAmount.HasValue)
                        cmd.Parameters.Add("@MaxAmount", SqlDbType.Decimal).Value = maxAmount.Value;

                    if (pageSize != int.MaxValue)
                    {
                        cmd.Parameters.Add("@Offset", SqlDbType.Int).Value = Math.Max(0, pageIndex) * pageSize;
                        cmd.Parameters.Add("@PageSize", SqlDbType.Int).Value = pageSize;
                    }

                    using (SqlDataReader r = cmd.ExecuteReader())
                        dt.Load(r);
                }

                // TOTALS + COUNT
                string sqlTotals = $@"
SELECT
    ISNULL(SUM(CASE WHEN h.PaidAmount > 0 THEN h.PaidAmount ELSE 0 END),0) AS Income,
    ISNULL(SUM(CASE WHEN h.PaidAmount < 0 THEN -h.PaidAmount ELSE 0 END),0) AS Expense,
    COUNT(1) AS TotalCount
FROM CoursePaymentHistory h
INNER JOIN CourseStudents cs ON cs.CourseStudentID = h.CourseStudentID
INNER JOIN Users u ON u.UserID = cs.UserID
INNER JOIN Courses c ON c.CourseID = cs.CourseID
WHERE h.PaymentDate >= @Start AND h.PaymentDate < @End
{cancelFilter}
{csPasifFilter}
{coursePasifFilter}
{userPasifFilter}
{signFilter}
{methodFilter}
{searchFilter}
{minMaxFilter}";

                using (SqlCommand cmd = new SqlCommand(sqlTotals, conn))
                {
                    cmd.Parameters.Add("@Start", SqlDbType.DateTime).Value = start;
                    cmd.Parameters.Add("@End", SqlDbType.DateTime).Value = endExclusive;

                    if (!string.IsNullOrWhiteSpace(method))
                        cmd.Parameters.Add("@Method", SqlDbType.NVarChar, 100).Value = method;

                    if (!string.IsNullOrWhiteSpace(search))
                        cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 200).Value = "%" + search + "%";

                    if (minAmount.HasValue)
                        cmd.Parameters.Add("@MinAmount", SqlDbType.Decimal).Value = minAmount.Value;

                    if (maxAmount.HasValue)
                        cmd.Parameters.Add("@MaxAmount", SqlDbType.Decimal).Value = maxAmount.Value;

                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            totalIncome = Convert.ToDecimal(r["Income"]);
                            totalExpense = Convert.ToDecimal(r["Expense"]);
                            totalCount = Convert.ToInt32(r["TotalCount"]);
                        }
                    }
                }

                conn.Close();
            }

            PrepareUiColumns(dt);

            return dt;
        }

        private void PrepareUiColumns(DataTable dt)
        {
            AddCol(dt, "PaymentDateText", typeof(string));
            AddCol(dt, "MethodText", typeof(string));
            AddCol(dt, "Description", typeof(string));
            AddCol(dt, "IsIncome", typeof(bool));
            AddCol(dt, "AmountText", typeof(string));
            AddCol(dt, "PaymentDetailUrl", typeof(string));

            foreach (DataRow row in dt.Rows)
            {
                DateTime date = Convert.ToDateTime(row["PaymentDate"]);
                row["PaymentDateText"] = date.ToString("dd.MM.yyyy HH:mm");

                decimal amount = Convert.ToDecimal(row["PaidAmount"]);
                bool isIncome = amount >= 0;
                row["IsIncome"] = isIncome;

                row["AmountText"] = "₺" + Math.Abs(amount).ToString("N2", new CultureInfo("tr-TR"));

                string method = row["PaymentMethod"] == DBNull.Value ? "" : row["PaymentMethod"].ToString();
                string notif = row["PaymentNotification"] == DBNull.Value ? "" : row["PaymentNotification"].ToString();

                row["MethodText"] = string.IsNullOrWhiteSpace(method) ? "-" : method;
                row["Description"] = string.IsNullOrWhiteSpace(notif) ? "-" : notif;

                row["PaymentDetailUrl"] = "/member/payment-details.aspx?coursestudentid=" + row["CourseStudentID"].ToString();
            }
        }

        private string BuildActiveFilterLabel()
        {
            var sb = new StringBuilder();

            sb.Append("Filtre: ");
            sb.Append(ReadDate(txtStartDate.Text).ToString("dd.MM.yyyy"));
            sb.Append(" - ");
            sb.Append(ReadDate(txtEndDate.Text).ToString("dd.MM.yyyy"));

            if (!string.IsNullOrEmpty(ddlTransactionType.SelectedValue))
                sb.Append(" • " + (ddlTransactionType.SelectedValue == "income" ? "Gelir" : "Gider"));

            if (!string.IsNullOrEmpty(ddlMethod.SelectedValue))
                sb.Append(" • Yöntem: " + ddlMethod.SelectedValue);

            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                sb.Append(" • Ara: " + Server.HtmlEncode(txtSearch.Text.Trim()));

            if (!string.IsNullOrWhiteSpace(txtMinAmount.Text) || !string.IsNullOrWhiteSpace(txtMaxAmount.Text))
                sb.Append(" • Tutar: " +
                          (string.IsNullOrWhiteSpace(txtMinAmount.Text) ? "0" : txtMinAmount.Text.Trim()) +
                          " - " +
                          (string.IsNullOrWhiteSpace(txtMaxAmount.Text) ? "∞" : txtMaxAmount.Text.Trim()));

            return sb.ToString();
        }

        private DateTime ReadDate(string input)
        {
            if (DateTime.TryParseExact(input, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime d))
                return d;

            return DateTime.Now.Date;
        }

        private decimal? ReadDecimalNullable(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return null;

            input = input.Trim().Replace(",", ".");

            if (decimal.TryParse(input, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal d))
                return d;

            // tr-TR fallback
            if (decimal.TryParse(input, NumberStyles.Any, new CultureInfo("tr-TR"), out d))
                return d;

            return null;
        }

        private string FormatTry(decimal amount)
        {
            return amount.ToString("N2", new CultureInfo("tr-TR"));
        }

        private void AddCol(DataTable dt, string name, Type type)
        {
            if (!dt.Columns.Contains(name))
                dt.Columns.Add(name, type);
        }

        private string Csv(object val)
        {
            string s = val == null ? "" : val.ToString();
            s = s.Replace("\"", "\"\"");
            return "\"" + s + "\"";
        }

        private bool TableExists(SqlConnection conn, string table)
        {
            using (SqlCommand cmd = new SqlCommand(@"
SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_NAME=@T", conn))
            {
                cmd.Parameters.AddWithValue("@T", table);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        private bool ColumnExists(SqlConnection conn, string table, string col)
        {
            using (SqlCommand cmd = new SqlCommand(@"
SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME=@T AND COLUMN_NAME=@C", conn))
            {
                cmd.Parameters.AddWithValue("@T", table);
                cmd.Parameters.AddWithValue("@C", col);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }
    }
}
