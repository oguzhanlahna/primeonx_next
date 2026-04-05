using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.UI;

namespace primeonx_next
{
    public partial class payment_details : Page
    {
        private readonly string connStr = ConfigurationManager.ConnectionStrings["PrimeonxDB"].ConnectionString;
        private int courseStudentID;

        protected void Page_Load(object sender, EventArgs e)
        {
            PermissionHelper.Authorize("page.member_payment_details.view");

            if (!int.TryParse(Request.QueryString["coursestudentid"], out courseStudentID) || courseStudentID <= 0)
            {
                Response.Redirect("members.aspx", true);
                return;
            }

            if (!IsPostBack)
            {
                LoadPaymentDetails();
                ApplyPaymentDetailPermissions();
                WireRemoveButtonSweetAlert();
            }
        }

        protected string FormatMoney(object value)
        {
            decimal amount = SafeToDecimal(value);
            return amount.ToString("N2", new CultureInfo("tr-TR")) + " ₺";
        }

        protected string FormatDateTime(object value)
        {
            DateTime dt;
            if (DateTime.TryParse(Convert.ToString(value), out dt))
                return dt.ToString("dd.MM.yyyy HH:mm");

            return "-";
        }

        protected string GetPaymentStatusText(object value)
        {
            int status = 0;
            int.TryParse(Convert.ToString(value), out status);

            switch (status)
            {
                case 0: return "Tamamlandı";
                case 1: return "Bekliyor";
                case 2: return "İptal";
                default: return "-";
            }
        }

        private decimal SafeToDecimal(object value)
        {
            if (value == null || value == DBNull.Value)
                return 0m;

            if (value is decimal dec) return dec;
            if (value is int i) return i;
            if (value is long l) return l;
            if (value is short sh) return sh;
            if (value is double d) return Convert.ToDecimal(d);
            if (value is float f) return Convert.ToDecimal(f);

            string s = Convert.ToString(value)?.Trim() ?? "0";
            if (string.IsNullOrWhiteSpace(s))
                return 0m;

            s = s.Replace("₺", "").Replace("TL", "").Replace("tl", "").Trim();
            s = s.Replace(" ", "");

            decimal result;

            // 1,00 / 25,50 / 2000,75
            if (s.Contains(",") && !s.Contains("."))
            {
                if (decimal.TryParse(s, NumberStyles.Any, new CultureInfo("tr-TR"), out result))
                    return result;

                s = s.Replace(",", ".");
                if (decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out result))
                    return result;

                return 0m;
            }

            // 1.00 / 25.50
            if (s.Contains(".") && !s.Contains(","))
            {
                if (decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out result))
                    return result;

                if (decimal.TryParse(s, NumberStyles.Any, new CultureInfo("tr-TR"), out result))
                    return result;

                return 0m;
            }

            // 2.000,50  veya  2,000.50
            if (s.Contains(".") && s.Contains(","))
            {
                int lastComma = s.LastIndexOf(',');
                int lastDot = s.LastIndexOf('.');

                if (lastComma > lastDot)
                    s = s.Replace(".", "").Replace(",", ".");
                else
                    s = s.Replace(",", "");

                if (decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out result))
                    return result;

                return 0m;
            }

            if (decimal.TryParse(s, NumberStyles.Any, new CultureInfo("tr-TR"), out result))
                return result;

            if (decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out result))
                return result;

            return 0m;
        }

        private int GetCurrentUserId()
        {
            object o = Session["UserID"] ?? Session["UserId"];
            int id = 0;
            if (o != null)
                int.TryParse(o.ToString(), out id);
            return id;
        }

        private void ApplyPaymentDetailPermissions()
        {
            bool canViewPage = PermissionHelper.Has("page.member_payment_details.view");
            bool canAddPayment = PermissionHelper.Has("action.member.payment_add");
            bool canRefundPayment = PermissionHelper.Has("action.member.payment_delete");
            bool canDownloadInvoice = canViewPage;
            bool canRemoveStudent = PermissionHelper.Has("action.course.student_remove");

            btnPay.Visible = canAddPayment;
            btnRefund.Visible = canRefundPayment;
            btnDownloadInvoice.Visible = canDownloadInvoice;
            btnRemoveFromCourse.Visible = canRemoveStudent;

            bool hasAnyPaymentAction = canAddPayment || canRefundPayment || canDownloadInvoice || canRemoveStudent;

            pnlPaymentActions.Visible = hasAnyPaymentAction;
            pnlNoPaymentPermission.Visible = !hasAnyPaymentAction;
        }

        private void WireRemoveButtonSweetAlert()
        {
            if (btnRemoveFromCourse == null || !btnRemoveFromCourse.Visible)
                return;

            btnRemoveFromCourse.UseSubmitBehavior = false;

            string postBackTarget = btnRemoveFromCourse.UniqueID;

            btnRemoveFromCourse.OnClientClick = $@"
Swal.fire({{
  title: 'Emin misin?',
  text: 'Öğrenci pasife alınacak ve ödeme kayıtları İptal olarak işaretlenecek.',
  icon: 'warning',
  showCancelButton: true,
  confirmButtonText: 'Evet',
  cancelButtonText: 'Vazgeç',
  reverseButtons: true
}}).then((result) => {{
  if (result.isConfirmed) {{
    __doPostBack('{postBackTarget}', '');
  }}
}});
return false;";
        }

        private void LoadPaymentDetails()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string summaryQuery = @"
SELECT TOP 1
    (u.FirstName + ' ' + u.Surname) AS StudentName,
    c.CourseName,
    cp.CourseFee,
    cp.PaidAmount,
    (cp.CourseFee - cp.PaidAmount) AS RemainingAmount,
    cp.PaymentStatus,
    cp.PaymentNotification,
    MAX(h.PaymentDate) AS LastPaymentDate
FROM CoursePayments cp
JOIN CourseStudents cs ON cs.CourseStudentID = cp.CourseStudentID
JOIN Users u ON u.UserID = cs.UserID
JOIN Courses c ON c.CourseID = cs.CourseID
LEFT JOIN CoursePaymentHistory h ON h.CourseStudentID = cp.CourseStudentID
WHERE cp.CourseStudentID = @ID
GROUP BY
    u.FirstName,
    u.Surname,
    c.CourseName,
    cp.CourseFee,
    cp.PaidAmount,
    cp.PaymentStatus,
    cp.PaymentNotification;";

                using (SqlCommand cmd = new SqlCommand(summaryQuery, conn))
                {
                    cmd.Parameters.Add("@ID", SqlDbType.Int).Value = courseStudentID;

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            string studentName = Convert.ToString(dr["StudentName"]);
                            string courseName = Convert.ToString(dr["CourseName"]);
                            decimal courseFee = SafeToDecimal(dr["CourseFee"]);
                            decimal paidAmount = SafeToDecimal(dr["PaidAmount"]);
                            decimal remainingAmount = SafeToDecimal(dr["RemainingAmount"]);
                            int paymentStatus = dr["PaymentStatus"] == DBNull.Value ? 1 : Convert.ToInt32(dr["PaymentStatus"]);
                            string paymentNotification = dr["PaymentNotification"] == DBNull.Value ? "-" : Convert.ToString(dr["PaymentNotification"]);

                            lblStudentName.Text = string.IsNullOrWhiteSpace(studentName) ? "-" : studentName;
                            lblCourseName.Text = string.IsNullOrWhiteSpace(courseName) ? "-" : courseName;
                            lblCourseFee.Text = courseFee.ToString("N2", new CultureInfo("tr-TR")) + " ₺";
                            lblPaidAmount.Text = paidAmount.ToString("N2", new CultureInfo("tr-TR")) + " ₺";
                            lblRemainingAmount.Text = remainingAmount.ToString("N2", new CultureInfo("tr-TR")) + " ₺";
                            lblPaymentNotification.Text = string.IsNullOrWhiteSpace(paymentNotification) ? "-" : paymentNotification;

                            if (remainingAmount > 0)
                                lblRemainingAmount.CssClass = "payment-summary-value-remaining-danger";
                            else
                                lblRemainingAmount.CssClass = "payment-summary-value-remaining-ok";

                            if (dr["LastPaymentDate"] == DBNull.Value)
                            {
                                lblLastPaymentDate.Text = "-";
                                lblRemainingDays.Text = "";
                            }
                            else
                            {
                                DateTime lastPaymentDate = Convert.ToDateTime(dr["LastPaymentDate"]);
                                lblLastPaymentDate.Text = lastPaymentDate.ToString("dd.MM.yyyy");

                                int days = (DateTime.Now.Date - lastPaymentDate.Date).Days;
                                if (days <= 0)
                                    lblRemainingDays.Text = "Bugün ödeme hareketi var.";
                                else
                                    lblRemainingDays.Text = days + " gün önce ödeme hareketi var.";
                            }

                            SetPaymentStatusBadge(paymentStatus);
                        }
                        else
                        {
                            lblStudentName.Text = "-";
                            lblCourseName.Text = "-";
                            lblCourseFee.Text = "0,00 ₺";
                            lblPaidAmount.Text = "0,00 ₺";
                            lblRemainingAmount.Text = "0,00 ₺";
                            lblRemainingAmount.CssClass = "payment-summary-value-remaining-danger";
                            lblLastPaymentDate.Text = "-";
                            lblRemainingDays.Text = "";
                            lblPaymentNotification.Text = "-";
                            lblPaymentStatusBadge.Text = "<span class='payment-status-badge payment-status-pending'>Kayıt Yok</span>";
                        }
                    }
                }

                string historyQuery = @"
SELECT
    h.PaymentHistoryID,
    h.PaidAmount,
    h.PaymentDate,
    h.PaymentMethod,
    h.PaymentStatus,
    ISNULL(u.FirstName + ' ' + u.Surname, '-') AS CollectedBy
FROM CoursePaymentHistory h
LEFT JOIN Users u ON u.UserID = h.Created_By
WHERE h.CourseStudentID = @ID
ORDER BY h.PaymentDate DESC, h.PaymentHistoryID DESC;";

                using (SqlCommand cmdHistory = new SqlCommand(historyQuery, conn))
                {
                    cmdHistory.Parameters.Add("@ID", SqlDbType.Int).Value = courseStudentID;

                    using (SqlDataReader drHistory = cmdHistory.ExecuteReader())
                    {
                        DataTable dtHistory = new DataTable();
                        dtHistory.Load(drHistory);

                        pnlPaymentHistoryEmpty.Visible = dtHistory.Rows.Count == 0;
                        rptPaymentHistory.Visible = dtHistory.Rows.Count > 0;

                        rptPaymentHistory.DataSource = dtHistory;
                        rptPaymentHistory.DataBind();
                    }
                }
            }
        }

        private void SetPaymentStatusBadge(int paymentStatus)
        {
            switch (paymentStatus)
            {
                case 0:
                    lblPaymentStatusBadge.Text = "<span class='payment-status-badge payment-status-paid'>Tamamlandı</span>";
                    break;
                case 1:
                    lblPaymentStatusBadge.Text = "<span class='payment-status-badge payment-status-pending'>Bekliyor</span>";
                    break;
                case 2:
                    lblPaymentStatusBadge.Text = "<span class='payment-status-badge payment-status-cancelled'>İptal</span>";
                    break;
                default:
                    lblPaymentStatusBadge.Text = "<span class='payment-status-badge payment-status-pending'>Bilinmiyor</span>";
                    break;
            }
        }

        protected void btnDownloadInvoice_Click(object sender, EventArgs e)
        {
            if (!PermissionHelper.Has("page.member_payment_details.view"))
            {
                LogHelper.Log(
                    actionType: "Unauthorized",
                    title: "Fatura görüntüleme yetkisiz denemesi",
                    description: $"Kullanıcı ödeme detayında fatura açmayı yetkisiz denedi. CourseStudentID: {courseStudentID}",
                    entityType: "Invoice",
                    entityId: courseStudentID,
                    isSuccess: false
                );

                ShowErrorPopup("Bu işlem için yetkiniz yok.");
                return;
            }

            LogHelper.Log(
                actionType: "PageView",
                title: "Fatura açıldı",
                description: $"Ödeme detayından fatura sekmesi açıldı. CourseStudentID: {courseStudentID}",
                entityType: "Invoice",
                entityId: courseStudentID,
                isSuccess: true
            );

            string url = "invoice.aspx?coursestudentid=" + courseStudentID;
            string script = "window.open('" + url + "', '_blank');";
            ClientScript.RegisterStartupScript(GetType(), "OpenInvoice", script, true);
        }

        protected void btnPay_Click(object sender, EventArgs e)
        {
            if (!PermissionHelper.Has("action.member.payment_add"))
            {
                LogHelper.Log(
                    actionType: "Unauthorized",
                    title: "Ödeme ekleme yetkisiz denemesi",
                    description: $"Kullanıcı ödeme eklemeyi yetkisiz denedi. CourseStudentID: {courseStudentID}, Tutar: {(txtPaymentAmount.Text ?? "").Trim()}",
                    entityType: "Payment",
                    entityId: courseStudentID,
                    isSuccess: false
                );

                ShowErrorPopup("Bu işlem için yetkiniz yok.");
                return;
            }

            ProcessPayment(txtPaymentAmount.Text, ddlPaymentMethod.SelectedValue, "Payment");
        }

        protected void btnRefund_Click(object sender, EventArgs e)
        {
            if (!PermissionHelper.Has("action.member.payment_delete"))
            {
                LogHelper.Log(
                    actionType: "Unauthorized",
                    title: "İade işlemi yetkisiz denemesi",
                    description: $"Kullanıcı iade işlemini yetkisiz denedi. CourseStudentID: {courseStudentID}, Tutar: {(txtPaymentAmount.Text ?? "").Trim()}",
                    entityType: "Payment",
                    entityId: courseStudentID,
                    isSuccess: false
                );

                ShowErrorPopup("Bu işlem için yetkiniz yok.");
                return;
            }

            ProcessPayment(txtPaymentAmount.Text, "Refund", "Refund");
        }

        protected void btnRemoveFromCourse_Click(object sender, EventArgs e)
        {
            if (!PermissionHelper.Has("action.course.student_remove"))
            {
                LogHelper.Log(
                    actionType: "Unauthorized",
                    title: "Öğrenci kurstan çıkarma yetkisiz denemesi",
                    description: $"Kullanıcı öğrenciyi kurstan çıkarmayı yetkisiz denedi. CourseStudentID: {courseStudentID}",
                    entityType: "CourseStudent",
                    entityId: courseStudentID,
                    isSuccess: false
                );

                ShowErrorPopup("Bu işlem için yetkiniz yok.");
                return;
            }

            try
            {
                PaymentAuditInfo info = GetPaymentAuditInfo();

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    using (SqlTransaction tran = conn.BeginTransaction())
                    {
                        try
                        {
                            using (SqlCommand cmd1 = new SqlCommand(@"
UPDATE CoursePaymentHistory
SET PaymentStatus = 2
WHERE CourseStudentID = @ID;", conn, tran))
                            {
                                cmd1.Parameters.Add("@ID", SqlDbType.Int).Value = courseStudentID;
                                cmd1.ExecuteNonQuery();
                            }

                            using (SqlCommand cmd2 = new SqlCommand(@"
UPDATE CoursePayments
SET PaymentStatus = 2,
    PaymentNotification = N'Kurstan hatalı ekleme sebebi ile çıkartıldı (İptal)'
WHERE CourseStudentID = @ID;", conn, tran))
                            {
                                cmd2.Parameters.Add("@ID", SqlDbType.Int).Value = courseStudentID;
                                cmd2.ExecuteNonQuery();
                            }

                            using (SqlCommand cmd3 = new SqlCommand(@"
UPDATE CourseStudents
SET CourseStatus = N'Pasif',
    LeftDate = GETDATE(),
    EndReason = N'Kurstan hatalı ekleme sebebi ile çıkartılmıştır'
WHERE CourseStudentID = @ID;", conn, tran))
                            {
                                cmd3.Parameters.Add("@ID", SqlDbType.Int).Value = courseStudentID;
                                cmd3.ExecuteNonQuery();
                            }

                            tran.Commit();
                        }
                        catch
                        {
                            tran.Rollback();
                            throw;
                        }
                    }
                }

                LogHelper.Log(
                    actionType: "Update",
                    title: "Öğrenci kurstan çıkarıldı",
                    description: $"Öğrenci kurstan çıkarıldı ve ödeme kayıtları iptal edildi. CourseStudentID: {courseStudentID}, UserID: {info.UserId}, Öğrenci: {info.StudentName}, Kurs: {info.CourseName}",
                    entityType: "CourseStudent",
                    entityId: courseStudentID,
                    isSuccess: true
                );

                string ok = @"
Swal.fire({
  title: 'Başarılı',
  text: 'Öğrenci pasife alındı ve ödeme kayıtları İptal olarak işaretlendi.',
  icon: 'success',
  confirmButtonText: 'Tamam'
}).then(() => {
  window.location = 'course-list.aspx';
});";
                ClientScript.RegisterStartupScript(GetType(), "removeOk", ok, true);
            }
            catch (Exception ex)
            {
                LogHelper.Log(
                    actionType: "Update",
                    title: "Öğrenci kurstan çıkarma başarısız",
                    description: $"Öğrenciyi kurstan çıkarma işlemi başarısız oldu. CourseStudentID: {courseStudentID}, Mesaj: {ex.Message}",
                    entityType: "CourseStudent",
                    entityId: courseStudentID,
                    isSuccess: false
                );

                ShowErrorPopup("İşlem başarısız: " + ex.Message);
            }
        }

        private void ProcessPayment(string inputAmount, string method, string paymentType)
        {
            decimal amount;
            string rawAmount = (inputAmount ?? "").Trim().Replace("₺", "").Replace(" ", "");

            if (!decimal.TryParse(rawAmount, NumberStyles.Any, CultureInfo.InvariantCulture, out amount) &&
                !decimal.TryParse(rawAmount, NumberStyles.Any, new CultureInfo("tr-TR"), out amount))
            {
                amount = 0m;
            }

            if (amount <= 0)
            {
                ShowErrorPopup("Geçersiz ödeme tutarı. Lütfen tekrar deneyin.");
                return;
            }

            decimal originalAmount = amount;

            if (paymentType == "Refund")
                amount = -amount;

            try
            {
                PaymentAuditInfo info = GetPaymentAuditInfo();

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    decimal paidAmount = 0m;
                    decimal courseFee = 0m;

                    using (SqlCommand cmdSelect = new SqlCommand(
                        "SELECT PaidAmount, CourseFee FROM CoursePayments WHERE CourseStudentID = @ID", conn))
                    {
                        cmdSelect.Parameters.Add("@ID", SqlDbType.Int).Value = courseStudentID;

                        using (SqlDataReader dr = cmdSelect.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                paidAmount = SafeToDecimal(dr["PaidAmount"]);
                                courseFee = SafeToDecimal(dr["CourseFee"]);
                            }
                            else
                            {
                                ShowErrorPopup("CoursePayments kaydı bulunamadı.");
                                return;
                            }
                        }
                    }

                    decimal oldPaidAmount = paidAmount;
                    int oldStatus = (courseFee - oldPaidAmount) > 0 ? 1 : 0;

                    decimal newPaid = paidAmount + amount;
                    if (newPaid < 0)
                        newPaid = 0;

                    decimal remaining = courseFee - newPaid;
                    int status = remaining > 0 ? 1 : 0;

                    string historyNotification = remaining > 0
                        ? remaining.ToString("0.##", CultureInfo.InvariantCulture)
                        : "Bitti";

                    string paymentNotificationText = status == 0
                        ? "Ödeme tamamlandı"
                        : "Ödeme bekliyor (kalan: " + remaining.ToString("0.##", new CultureInfo("tr-TR")) + ")";

                    int createdBy = GetCurrentUserId();

                    using (SqlCommand cmdHistory = new SqlCommand(@"
INSERT INTO CoursePaymentHistory
(CourseStudentID, PaidAmount, PaymentDate, PaymentMethod, PaymentNotification, PaymentStatus, Created_By)
VALUES (@CourseStudentID, @PaidAmount, GETDATE(), @Method, @Notification, @Status, @CreatedBy);", conn))
                    {
                        cmdHistory.Parameters.Add("@CourseStudentID", SqlDbType.Int).Value = courseStudentID;

                        SqlParameter pPaidAmount = cmdHistory.Parameters.Add("@PaidAmount", SqlDbType.Decimal);
                        pPaidAmount.Precision = 18;
                        pPaidAmount.Scale = 2;
                        pPaidAmount.Value = amount;

                        cmdHistory.Parameters.Add("@Method", SqlDbType.NVarChar, 100).Value = method;
                        cmdHistory.Parameters.Add("@Notification", SqlDbType.NVarChar, 500).Value = historyNotification;
                        cmdHistory.Parameters.Add("@Status", SqlDbType.Int).Value = status;
                        cmdHistory.Parameters.Add("@CreatedBy", SqlDbType.Int).Value = createdBy == 0 ? (object)DBNull.Value : createdBy;
                        cmdHistory.ExecuteNonQuery();
                    }

                    using (SqlCommand cmdUpdate = new SqlCommand(@"
UPDATE CoursePayments
SET PaidAmount = @Paid,
    PaymentStatus = @Status,
    PaymentNotification = @PayNotif
WHERE CourseStudentID = @ID;", conn))
                    {
                        SqlParameter pPaid = cmdUpdate.Parameters.Add("@Paid", SqlDbType.Decimal);
                        pPaid.Precision = 18;
                        pPaid.Scale = 2;
                        pPaid.Value = newPaid;

                        cmdUpdate.Parameters.Add("@Status", SqlDbType.Int).Value = status;
                        cmdUpdate.Parameters.Add("@PayNotif", SqlDbType.NVarChar, 500).Value = paymentNotificationText;
                        cmdUpdate.Parameters.Add("@ID", SqlDbType.Int).Value = courseStudentID;
                        cmdUpdate.ExecuteNonQuery();
                    }

                    LogHelper.Log(
                        actionType: "Update",
                        title: paymentType == "Refund" ? "Ödeme iadesi yapıldı" : "Ödeme alındı",
                        description: $"İşlem: {paymentType}, CourseStudentID: {courseStudentID}, UserID: {info.UserId}, Öğrenci: {info.StudentName}, Kurs: {info.CourseName}, Yöntem: {method}, İşlem Tutarı: {originalAmount.ToString("N2", new CultureInfo("tr-TR"))} ₺, Eski PaidAmount: {oldPaidAmount.ToString("N2", new CultureInfo("tr-TR"))} ₺, Yeni PaidAmount: {newPaid.ToString("N2", new CultureInfo("tr-TR"))} ₺, CourseFee: {courseFee.ToString("N2", new CultureInfo("tr-TR"))} ₺, Kalan: {remaining.ToString("N2", new CultureInfo("tr-TR"))} ₺, Eski Status: {oldStatus}, Yeni Status: {status}",
                        entityType: "Payment",
                        entityId: courseStudentID,
                        isSuccess: true
                    );
                }

                txtPaymentAmount.Text = string.Empty;

                LoadPaymentDetails();
                ApplyPaymentDetailPermissions();
                WireRemoveButtonSweetAlert();

                ShowSuccessPopup(paymentType == "Refund"
                    ? "İade işlemi başarıyla tamamlandı!"
                    : "Ödeme başarıyla tamamlandı!");
            }
            catch (Exception ex)
            {
                LogHelper.Log(
                    actionType: "Update",
                    title: paymentType == "Refund" ? "Ödeme iadesi başarısız" : "Ödeme alma başarısız",
                    description: $"Ödeme işlemi başarısız oldu. CourseStudentID: {courseStudentID}, İşlem: {paymentType}, Yöntem: {method}, Girilen Tutar: {inputAmount}, Mesaj: {ex.Message}",
                    entityType: "Payment",
                    entityId: courseStudentID,
                    isSuccess: false
                );

                ShowErrorPopup("Bir hata oluştu. Lütfen sayfayı yenileyip tekrar deneyin.");
            }
        }

        private PaymentAuditInfo GetPaymentAuditInfo()
        {
            PaymentAuditInfo info = new PaymentAuditInfo
            {
                CourseStudentID = courseStudentID,
                UserId = 0,
                StudentName = "-",
                CourseName = "-"
            };

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(@"
SELECT TOP 1
    cs.CourseStudentID,
    cs.UserID,
    ISNULL(u.FirstName,'') + ' ' + ISNULL(u.Surname,'') AS StudentName,
    ISNULL(c.CourseName,'') AS CourseName
FROM CourseStudents cs
INNER JOIN Users u ON u.UserID = cs.UserID
INNER JOIN Courses c ON c.CourseID = cs.CourseID
WHERE cs.CourseStudentID = @ID;", conn))
            {
                cmd.Parameters.Add("@ID", SqlDbType.Int).Value = courseStudentID;
                conn.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        info.UserId = dr["UserID"] == DBNull.Value ? 0 : Convert.ToInt32(dr["UserID"]);
                        info.StudentName = dr["StudentName"] == DBNull.Value ? "-" : Convert.ToString(dr["StudentName"]);
                        info.CourseName = dr["CourseName"] == DBNull.Value ? "-" : Convert.ToString(dr["CourseName"]);
                    }
                }
            }

            return info;
        }

        private class PaymentAuditInfo
        {
            public int CourseStudentID { get; set; }
            public int UserId { get; set; }
            public string StudentName { get; set; }
            public string CourseName { get; set; }
        }

        private void ShowSuccessPopup(string message)
        {
            string safe = (message ?? string.Empty).Replace("\\", "\\\\").Replace("'", "\\'");
            string script = $@"
Swal.fire({{
  title: '{safe}',
  icon: 'success',
  confirmButtonText: 'Tamam'
}});";
            ClientScript.RegisterStartupScript(GetType(), "SuccessPopup", script, true);
        }

        private void ShowErrorPopup(string message)
        {
            string safe = (message ?? string.Empty).Replace("\\", "\\\\").Replace("'", "\\'");
            string script = $@"
Swal.fire({{
  title: '{safe}',
  icon: 'error',
  confirmButtonText: 'Tamam'
}});";
            ClientScript.RegisterStartupScript(GetType(), "ErrorPopup", script, true);
        }
    }
}