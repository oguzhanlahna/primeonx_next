using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.UI;

namespace primeonx_next
{
    public partial class invoice : Page
    {
        private readonly string connStr = ConfigurationManager.ConnectionStrings["PrimeonxDB"].ConnectionString;
        private int courseStudentID;

        protected void Page_Load(object sender, EventArgs e)
        {
            PermissionHelper.Authorize("page.member_payment_details.view");

            if (!int.TryParse(Request.QueryString["coursestudentid"], out courseStudentID) || courseStudentID <= 0)
            {
                Response.Redirect("~/member/members.aspx", true);
                return;
            }

            if (!IsPostBack)
            {
                ApplyInvoicePermissions();
                LoadInvoice();
            }
        }

        private void ApplyInvoicePermissions()
        {
            bool canView = PermissionHelper.Has("page.member_payment_details.view");
            bool canPrint = PermissionHelper.Has("page.member_payment_details.view");

            pnlReadOnlyInfo.Visible = canView && !canPrint;
            lnkPrint.Visible = canPrint;
            lnkCancel.NavigateUrl = ResolveUrl("~/member/payment-details.aspx?coursestudentid=" + courseStudentID);
        }

        private void LoadInvoice()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string studentQuery = @"
SELECT TOP 1
       cs.CourseStudentID,
       (ISNULL(u.FirstName,'') + ' ' + ISNULL(u.Surname,'')) AS StudentName,
       ISNULL(u.Address,'-') AS Address,
       ISNULL(u.Phone,'-') AS Phone,
       ISNULL(c.CourseName,'-') AS CourseName,
       ISNULL(cp.CourseFee,0) AS CourseFee,
       ISNULL(cp.PaidAmount,0) AS PaidAmount
FROM CoursePayments cp
JOIN CourseStudents cs ON cs.CourseStudentID = cp.CourseStudentID
JOIN Users u ON u.UserID = cs.UserID
JOIN Courses c ON c.CourseID = cs.CourseID
WHERE cp.CourseStudentID = @ID;";

                SqlCommand cmd = new SqlCommand(studentQuery, conn);
                cmd.Parameters.Add("@ID", SqlDbType.Int).Value = courseStudentID;

                decimal totalPaid = 0m;
                decimal totalFee = 0m;
                string studentName = "-";
                string address = "-";
                string phone = "-";
                string courseName = "-";
                int userId = 0;

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        userId = dr["CourseStudentID"] == DBNull.Value ? 0 : 0;
                        studentName = dr["StudentName"].ToString();
                        address = dr["Address"].ToString();
                        phone = dr["Phone"].ToString();
                        courseName = dr["CourseName"].ToString();
                        totalPaid = Convert.ToDecimal(dr["PaidAmount"]);
                        totalFee = Convert.ToDecimal(dr["CourseFee"]);
                    }
                    else
                    {
                        Response.Redirect("~/member/members.aspx", true);
                        return;
                    }
                }

                string historyQuery = @"
SELECT PaymentDate, PaymentMethod, PaidAmount, PaymentNotification
FROM CoursePaymentHistory
WHERE CourseStudentID = @ID
ORDER BY PaymentDate;";

                SqlCommand cmdHistory = new SqlCommand(historyQuery, conn);
                cmdHistory.Parameters.Add("@ID", SqlDbType.Int).Value = courseStudentID;

                DataTable dtHistory = new DataTable();
                using (SqlDataReader historyReader = cmdHistory.ExecuteReader())
                {
                    dtHistory.Load(historyReader);
                }

                DataTable dtInvoice = new DataTable();
                dtInvoice.Columns.Add("Description");
                dtInvoice.Columns.Add("PaidAmount");
                dtInvoice.Columns.Add("TotalFee");
                dtInvoice.Columns.Add("Remaining");

                decimal runningPaid = 0m;
                CultureInfo tr = new CultureInfo("tr-TR");

                foreach (DataRow row in dtHistory.Rows)
                {
                    decimal paid = row["PaidAmount"] == DBNull.Value ? 0m : Convert.ToDecimal(row["PaidAmount"]);
                    runningPaid += paid;

                    DateTime paymentDate = row["PaymentDate"] == DBNull.Value ? DateTime.Now : Convert.ToDateTime(row["PaymentDate"]);
                    string method = row["PaymentMethod"] == DBNull.Value ? "-" : row["PaymentMethod"].ToString();

                    string desc = courseName + " - " + method + " - " + paymentDate.ToString("dd.MM.yyyy");
                    if (paid < 0)
                        desc += " (İade)";

                    dtInvoice.Rows.Add(
                        desc,
                        Math.Abs(paid).ToString("N2", tr),
                        totalFee.ToString("N2", tr),
                        (totalFee - runningPaid).ToString("N2", tr)
                    );
                }

                if (dtInvoice.Rows.Count == 0)
                {
                    dtInvoice.Rows.Add(
                        courseName + " - Kayıt oluşturuldu",
                        "0,00",
                        totalFee.ToString("N2", tr),
                        totalFee.ToString("N2", tr)
                    );
                }

                rptInvoiceItems.DataSource = dtInvoice;
                rptInvoiceItems.DataBind();

                lblTotalPaid.Text = totalPaid.ToString("N2", tr);
                lblTotalFee.Text = totalFee.ToString("N2", tr);
                lblRemaining.Text = (totalFee - totalPaid).ToString("N2", tr);
                lblTotalWithTax.Text = totalFee.ToString("N2", tr);

                lblStudentName.Text = studentName;
                lblStudentNameShip.Text = studentName;
                lblStudentAddress.Text = address;
                lblStudentAddressShip.Text = address;
                lblStudentPhone.Text = phone;
                lblStudentPhoneShip.Text = phone;

                lblOrderDate.Text = DateTime.Now.ToString("dd.MM.yyyy");
                lblOrderID.Text = courseStudentID.ToString();
            }
        }
    }
}