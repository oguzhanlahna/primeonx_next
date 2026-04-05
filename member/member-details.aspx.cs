using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Net;
using System.Net.Mail;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace primeonx_next
{
    public partial class member_details : Page
    {
        private readonly string connStr = ConfigurationManager.ConnectionStrings["PrimeonxDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            PermissionHelper.Authorize("page.member_details.view");

            if (!IsPostBack)
            {
                int userId;
                if (!int.TryParse(Request.QueryString["id"], out userId) || userId <= 0)
                {
                    ShowMissing();
                    return;
                }

                if (!LoadUser(userId))
                {
                    ShowMissing();
                    return;
                }

                hfUserId.Value = userId.ToString();
                LoadLatestRelationIds(userId);
                LoadKpis(userId);
                BindPayments(userId);
                BindAttendance(userId);
                BindNotifications(userId);
                BindCourses(userId);
                FillEditForm(userId);
                FillMessageForms();
                UpdateGeneralStaticInfoVisibility();
                ApplyMemberDetailPermissions();
            }
        }

        private void ApplyMemberDetailPermissions()
        {
            bool canEditMember = PermissionHelper.Has("action.member.edit");
            bool canPaymentTab = PermissionHelper.Has("page.member_payment_details.view");
            bool canAttendanceTab = PermissionHelper.Has("page.member_attendance.view");
            bool canCourseTab = PermissionHelper.Has("page.member_student_progress.view");

            bool canTakePayment = PermissionHelper.Has("action.member.payment_add");

            bool canSendEmail = PermissionHelper.Has("action.member.email_send");
            bool canSendSms = PermissionHelper.Has("action.member.sms_send");
            bool canSendNotification = PermissionHelper.Has("action.member.notification_send");

            btnToggleGeneralEdit.Visible = canEditMember;
            btnSaveGeneral.Visible = canEditMember;

            btnTakePayment.Visible = canTakePayment;
            btnGoPaymentDetails.Visible = canPaymentTab;

            btnGoAttendanceManage.Visible = canAttendanceTab;
            btnGoCourseEdit.Visible = canCourseTab;

            btnToggleEmailPanel.Visible = canSendEmail;
            btnSendEmail.Visible = canSendEmail;
            if (!canSendEmail) pnlEmailForm.Visible = false;

            btnToggleSmsPanel.Visible = canSendSms;
            btnSendSms.Visible = canSendSms;
            if (!canSendSms) pnlSmsForm.Visible = false;

            btnToggleNotificationPanel.Visible = canSendNotification;
            btnSendInlineNotification.Visible = canSendNotification;
            if (!canSendNotification) pnlNotificationForm.Visible = false;

            btnNotifMailTop.Visible = canSendEmail;
            btnNotifSmsTop.Visible = canSendSms;
            btnOpenNotificationCenter.Visible = canSendNotification || PermissionHelper.Has("page.notification_center.view");

            liTabPayments.Visible = canPaymentTab;
            tabPayments.Visible = canPaymentTab;

            liTabAttendance.Visible = canAttendanceTab;
            tabAttendance.Visible = canAttendanceTab;

            bool canNotificationsTab = canSendEmail || canSendSms || canSendNotification || PermissionHelper.Has("page.notification_center.view");
            liTabNotifications.Visible = canNotificationsTab;
            tabNotifications.Visible = canNotificationsTab;

            liTabCourses.Visible = canCourseTab;
            tabCourses.Visible = canCourseTab;
        }

        private void ApplyActionPermissions()
        {
            btnSaveGeneral.Visible =
                PermissionHelper.Has("action.member.edit");

            btnTakePayment.Visible =
                PermissionHelper.Has("action.member.payment_add");

            btnSendEmail.Visible =
                PermissionHelper.Has("action.member.notification_send");

            btnSendSms.Visible =
                PermissionHelper.Has("action.member.notification_send");

            btnSendInlineNotification.Visible =
                PermissionHelper.Has("action.member.notification_send");
        }

        private void ShowMissing()
        {
            pnlPage.Visible = false;
            pnlMissing.Visible = true;
            pnlActionMessage.Visible = false;
        }

        private bool LoadUser(int userId)
        {
            string sql = @"
;WITH LastCourse AS
(
    SELECT TOP 1
        cs.UserID,
        cs.CourseStudentID,
        cs.CourseID,
        cs.CourseStatus,
        cs.EnrollmentDate,
        cs.StartDate,
        cs.EndDate
    FROM CourseStudents cs
    WHERE cs.UserID = @UserID
    ORDER BY
        CASE cs.CourseStatus
            WHEN N'Aktif' THEN 1
            WHEN N'Askıda' THEN 2
            WHEN N'Tamamlandı' THEN 3
            WHEN N'Pasif' THEN 4
            ELSE 5
        END,
        ISNULL(cs.EnrollmentDate, cs.Created_Date) DESC,
        cs.CourseStudentID DESC
)
SELECT
    u.UserID,
    u.FirstName,
    u.Surname,
    u.Roles,
    u.Username,
    u.DocNumber,
    u.Phone,
    u.Email,
    u.Birthdate,
    u.Address,
    u.CityCountry,
    u.ProfilePic,
    u.SocialFacebook,
    u.SocialInstagram,
    u.SocialLinkedIn,
    u.SocialWeb,
    u.CreatedDate,
    c.CourseName,
    lc.CourseStatus,
    ISNULL(cp.RemainingAmount, ISNULL(cp.CourseFee,0) - ISNULL(cp.PaidAmount,0)) AS RemainingAmount
FROM Users u
LEFT JOIN LastCourse lc ON lc.UserID = u.UserID
LEFT JOIN Courses c ON c.CourseID = lc.CourseID
LEFT JOIN CoursePayments cp ON cp.CourseStudentID = lc.CourseStudentID
WHERE u.UserID = @UserID
  AND u.Roles = 'Student';";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
                conn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    if (!rd.Read()) return false;

                    string firstName = Safe(rd["FirstName"]);
                    string surname = Safe(rd["Surname"]);
                    string fullName = (firstName + " " + surname).Trim();
                    string courseName = Safe(rd["CourseName"]);
                    string courseStatus = Safe(rd["CourseStatus"]);
                    decimal remaining = ToDecimal(rd["RemainingAmount"]);

                    litInitials.Text = GetInitials(firstName, surname);
                    litFullName.Text = fullName;
                    litGeneralFullName.Text = fullName;
                    litCurrentCourseTitle.Text = string.IsNullOrWhiteSpace(courseName) ? "Kurs kaydı bulunmuyor" : courseName;
                    litGeneralCourse.Text = string.IsNullOrWhiteSpace(courseName) ? "-" : courseName;
                    litGeneralStatus.Text = string.IsNullOrWhiteSpace(courseStatus) ? "Kayıt Yok" : courseStatus;

                    litUserID.Text = "#" + userId;
                    litDocNumber.Text = SafeOrDash(rd["DocNumber"]);
                    litPhone.Text = SafeOrDash(rd["Phone"]);
                    litEmail.Text = SafeOrDash(rd["Email"]);
                    litBirthDate.Text = FormatDate(rd["Birthdate"]);
                    litCityCountry.Text = SafeOrDash(rd["CityCountry"]);
                    litUsername.Text = SafeOrDash(rd["Username"]);
                    litAddress.Text = SafeOrDash(rd["Address"]);
                    litCreatedDate.Text = FormatDateTime(rd["CreatedDate"]);
                    litFacebook.Text = SafeOrDash(rd["SocialFacebook"]);
                    litInstagram.Text = SafeOrDash(rd["SocialInstagram"]);
                    litLinkedIn.Text = SafeOrDash(rd["SocialLinkedIn"]);
                    litWeb.Text = SafeOrDash(rd["SocialWeb"]);

                    litStatusBadge.Text = "<span class='" + GetStatusCss(courseStatus) + "'>" + (string.IsNullOrWhiteSpace(courseStatus) ? "Kayıt Yok" : courseStatus) + "</span>";
                    litRoleBadge.Text = "<span class='md-pill md-pill-primary'>Öğrenci</span>";
                    litDebtBadge.Text = "<span class='" + (remaining > 0 ? "md-pill md-pill-danger" : "md-pill md-pill-success") + "'>" +
                                        (remaining > 0 ? "Kalan: " + remaining.ToString("N2") + " ₺" : "Borç Yok") +
                                        "</span>";

                    string avatar = Safe(rd["ProfilePic"]);
                    if (!string.IsNullOrWhiteSpace(avatar))
                    {
                        imgAvatar.ImageUrl = avatar;
                        imgAvatar.Visible = true;
                        pnlAvatarFallback.Visible = false;
                    }
                    else
                    {
                        imgAvatar.Visible = false;
                        pnlAvatarFallback.Visible = true;
                    }
                }
            }

            return true;
        }

        private void LoadLatestRelationIds(int userId)
        {
            hfLatestCourseId.Value = "0";
            hfLatestCourseStudentId.Value = "0";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(@"
SELECT TOP 1 CourseID, CourseStudentID
FROM CourseStudents
WHERE UserID = @UserID
ORDER BY
    CASE CourseStatus
        WHEN N'Aktif' THEN 1
        WHEN N'Askıda' THEN 2
        WHEN N'Tamamlandı' THEN 3
        WHEN N'Pasif' THEN 4
        ELSE 5
    END,
    ISNULL(EnrollmentDate, Created_Date) DESC,
    CourseStudentID DESC;", conn))
            {
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
                conn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    if (rd.Read())
                    {
                        hfLatestCourseId.Value = rd["CourseID"] == DBNull.Value ? "0" : rd["CourseID"].ToString();
                        hfLatestCourseStudentId.Value = rd["CourseStudentID"] == DBNull.Value ? "0" : rd["CourseStudentID"].ToString();
                    }
                }
            }
        }

        private void LoadKpis(int userId)
        {
            string sql = @"
SELECT
    (SELECT COUNT(1) FROM CourseStudents WHERE UserID = @UserID) AS CourseCount,
    (SELECT ISNULL(SUM(ISNULL(PaidAmount,0)),0) FROM CoursePaymentHistory ph INNER JOIN CourseStudents cs ON cs.CourseStudentID = ph.CourseStudentID WHERE cs.UserID = @UserID) AS TotalPaid,
    (SELECT ISNULL(SUM(CASE WHEN cs.CourseStatus IN (N'Aktif', N'Askıda') THEN ISNULL(cp.RemainingAmount, ISNULL(cp.CourseFee,0) - ISNULL(cp.PaidAmount,0)) ELSE 0 END),0)
     FROM CourseStudents cs
     LEFT JOIN CoursePayments cp ON cp.CourseStudentID = cs.CourseStudentID
     WHERE cs.UserID = @UserID) AS TotalRemaining,
    (SELECT COUNT(1) FROM StudentAttendance WHERE UserID = @UserID) AS TotalAbsent;";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
                conn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    if (!rd.Read()) return;

                    litKpiCourseCount.Text = ToInt(rd["CourseCount"]).ToString("N0");
                    litKpiPaid.Text = ToDecimal(rd["TotalPaid"]).ToString("N2") + " ₺";
                    litKpiRemaining.Text = ToDecimal(rd["TotalRemaining"]).ToString("N2") + " ₺";
                    litKpiAbsent.Text = ToInt(rd["TotalAbsent"]).ToString("N0");
                }
            }
        }

        private void BindPayments(int userId)
        {
            bool hasCpRemainingAmount = HasColumnSafe("CoursePayments", "RemainingAmount");
            bool hasHistoryCreatedBy = HasColumnSafe("CoursePaymentHistory", "Created_By");
            bool hasCpCreatedBy = HasColumnSafe("CoursePayments", "Created_By");

            string remainingExpr = hasCpRemainingAmount
                ? "ISNULL(cp.RemainingAmount, ISNULL(cp.CourseFee,0) - ISNULL(cp.PaidAmount,0))"
                : "ISNULL(cp.CourseFee,0) - ISNULL(cp.PaidAmount,0)";

            string latestReceiverJoin = hasHistoryCreatedBy
                ? @"LEFT JOIN Users payUser ON payUser.UserID = lp.Created_By"
                : (hasCpCreatedBy ? @"LEFT JOIN Users payUser ON payUser.UserID = cp.Created_By" : "");

            string latestReceiverIdExpr = hasHistoryCreatedBy ? "ISNULL(CONVERT(nvarchar(20), lp.Created_By), '-')"
                : (hasCpCreatedBy ? "ISNULL(CONVERT(nvarchar(20), cp.Created_By), '-')" : "'-'");
            string latestReceiverNameExpr = (hasHistoryCreatedBy || hasCpCreatedBy) ? "ISNULL(payUser.FirstName + ' ' + payUser.Surname, '-')" : "'-'";
            string latestMethodExpr = "ISNULL(NULLIF(LTRIM(RTRIM(ISNULL(lp.PaymentMethod, cp.PaymentMethod))), ''), '-')";
            string latestDateExpr = "ISNULL(lp.PaymentDate, cp.PaymentDate)";

            string sql = @"
;WITH LatestPayment AS
(
    SELECT
        ph.CourseStudentID,
        ph.PaymentDate,
        ph.PaymentMethod," + (hasHistoryCreatedBy ? @"
        ph.Created_By," : "") + @"
        ROW_NUMBER() OVER (PARTITION BY ph.CourseStudentID ORDER BY ISNULL(ph.PaymentDate,'19000101') DESC, ph.PaymentHistoryID DESC) AS rn
    FROM CoursePaymentHistory ph
)
SELECT
    cs.CourseStudentID,
    c.CourseName,
    cs.CourseStatus,
    cs.EndDate,
    ISNULL(cp.CourseFee, 0) AS CourseFee,
    " + remainingExpr + @" AS RemainingAmount,
    " + latestDateExpr + @" AS LastPaymentDate,
    " + latestMethodExpr + @" AS PaymentMethod,
    " + latestReceiverNameExpr + @" AS ReceiverName,
    " + latestReceiverIdExpr + @" AS ReceiverUserId,
    ISNULL(NULLIF(LTRIM(RTRIM(cp.PaymentNotification)), ''), '-') AS PaymentNotification,
    ISNULL(cp.PaymentStatus, 0) AS PaymentStatus
FROM CourseStudents cs
INNER JOIN Courses c ON c.CourseID = cs.CourseID
LEFT JOIN CoursePayments cp ON cp.CourseStudentID = cs.CourseStudentID
LEFT JOIN LatestPayment lp ON lp.CourseStudentID = cs.CourseStudentID AND lp.rn = 1
" + latestReceiverJoin + @"
WHERE cs.UserID = @UserID
ORDER BY ISNULL(cs.EnrollmentDate, cs.Created_Date) DESC, cs.CourseStudentID DESC;";

            DataTable dt = FillTable(sql, new SqlParameter("@UserID", SqlDbType.Int) { Value = userId });
            rptPayments.DataSource = dt;
            rptPayments.DataBind();
            pnlPaymentsEmpty.Visible = dt.Rows.Count == 0;
        }

        private void BindAttendance(int userId)
        {
            string sql = @"
SELECT
    ISNULL(uStudent.FirstName + ' ' + uStudent.Surname, '-') AS StudentName,
    CASE 
        WHEN creator.UserID IS NULL 
            THEN ISNULL(NULLIF(LTRIM(RTRIM(sa.CreatedBy)),''), 'Sistem')
        ELSE (creator.FirstName + ' ' + creator.Surname)
    END AS InstructorName,
    sa.AbsentDate,
    CASE WHEN ISNULL(sa.Status,0) = 1 THEN N'KATILDI' ELSE N'KATILMADI' END AS StatusText,
    CASE WHEN creator.UserID IS NULL THEN '-' ELSE CONVERT(nvarchar(20), creator.UserID) END AS InstructorDisplayId,
    sa.CreatedAt
FROM StudentAttendance sa
LEFT JOIN Users uStudent ON uStudent.UserID = sa.UserID
LEFT JOIN Users creator 
    ON creator.UserID =
       CASE
           WHEN REPLACE(ISNULL(sa.CreatedBy,''), 'UserID:', '') NOT LIKE '%[^0-9]%'
                AND LTRIM(RTRIM(REPLACE(ISNULL(sa.CreatedBy,''), 'UserID:', ''))) <> ''
           THEN CONVERT(int, REPLACE(ISNULL(sa.CreatedBy,''), 'UserID:', ''))
           ELSE NULL
       END
WHERE sa.UserID = @UserID
ORDER BY sa.AbsentDate DESC, sa.AttendanceID DESC;";

            DataTable dt = FillTable(sql, new SqlParameter("@UserID", SqlDbType.Int) { Value = userId });
            rptAttendance.DataSource = dt;
            rptAttendance.DataBind();
            pnlAttendanceEmpty.Visible = dt.Rows.Count == 0;
        }

        private void BindNotifications(int userId)
        {
            bool hasCreatedAt = HasColumnSafe("Notifications", "CreatedAt");
            bool hasCreatedDate = HasColumnSafe("Notifications", "CreatedDate");
            bool hasChannel = HasColumnSafe("Notifications", "Channel");
            bool hasType = HasColumnSafe("Notifications", "NotificationType");
            bool hasIsRead = HasColumnSafe("Notifications", "IsRead");

            string createdCol = hasCreatedAt ? "n.CreatedAt" : (hasCreatedDate ? "n.CreatedDate" : "GETDATE()");
            string channelCol = hasChannel ? "ISNULL(NULLIF(LTRIM(RTRIM(n.Channel)),''),'InApp')" : "'InApp'";
            string typeCol = hasType ? "ISNULL(NULLIF(LTRIM(RTRIM(n.NotificationType)),''),'General')" : "'General'";
            string isReadCol = hasIsRead ? "ISNULL(n.IsRead,0)" : "0";

            string sql = @"
SELECT TOP 100
    n.NotificationID,
    ISNULL(NULLIF(LTRIM(RTRIM(n.Title)),''), '-') AS Title,
    ISNULL(NULLIF(LTRIM(RTRIM(n.Message)),''), '-') AS Message,
    LEFT(ISNULL(NULLIF(LTRIM(RTRIM(n.Message)),''), '-'), 180) AS MessagePreview,
    " + channelCol + @" AS Channel,
    " + typeCol + @" AS NotificationType,
    " + isReadCol + @" AS IsRead,
    " + createdCol + @" AS CreatedDT,
    N'PrimeOnX Panel' AS SenderName
FROM Notifications n
WHERE n.UserID = @UserID
ORDER BY " + createdCol + @" DESC, n.NotificationID DESC;";

            DataTable dt = FillTable(sql, new SqlParameter("@UserID", SqlDbType.Int) { Value = userId });
            rptNotifications.DataSource = dt;
            rptNotifications.DataBind();
            pnlNotifEmpty.Visible = dt.Rows.Count == 0;
        }

        private void BindCourses(int userId)
        {
            string sql = @"
;WITH AbsentCounts AS
(
    SELECT CourseStudentID, COUNT(1) AS AbsentCount
    FROM StudentAttendance
    GROUP BY CourseStudentID
)
SELECT
    c.CourseName,
    cs.CourseStatus,
    cs.EnrollmentDate,
    cs.StartDate,
    cs.EndDate,
    ISNULL(cs.CourseDurationTime,0) + ISNULL(cs.ExtraLessons,0) AS TotalLessons,
    CASE 
        WHEN cs.CourseStatus IN (N'Tamamlandı', N'Pasif') THEN 0
        ELSE CASE WHEN (ISNULL(cs.CourseDurationTime,0) + ISNULL(cs.ExtraLessons,0) - ISNULL(a.AbsentCount,0)) < 0 THEN 0
                  ELSE (ISNULL(cs.CourseDurationTime,0) + ISNULL(cs.ExtraLessons,0) - ISNULL(a.AbsentCount,0)) END
    END AS RemainingLessons,
    CASE 
        WHEN (ISNULL(cs.CourseDurationTime,0) + ISNULL(cs.ExtraLessons,0) - ISNULL(a.AbsentCount,0)) < 0 THEN 0
        ELSE (ISNULL(cs.CourseDurationTime,0) + ISNULL(cs.ExtraLessons,0) - ISNULL(a.AbsentCount,0))
    END AS AttendedCount,
    ISNULL(a.AbsentCount,0) AS AbsentCount
FROM CourseStudents cs
INNER JOIN Courses c ON c.CourseID = cs.CourseID
LEFT JOIN AbsentCounts a ON a.CourseStudentID = cs.CourseStudentID
WHERE cs.UserID = @UserID
ORDER BY ISNULL(cs.EnrollmentDate, cs.Created_Date) DESC, cs.CourseStudentID DESC;";

            DataTable dt = FillTable(sql, new SqlParameter("@UserID", SqlDbType.Int) { Value = userId });
            rptCourses.DataSource = dt;
            rptCourses.DataBind();
            pnlCourseEmpty.Visible = dt.Rows.Count == 0;
        }

        private DataTable FillTable(string sql, params SqlParameter[] parameters)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                da.Fill(dt);
            }
            return dt;
        }

        private int GetMemberId()
        {
            int id;
            if (int.TryParse(hfUserId.Value, out id) && id > 0) return id;
            if (int.TryParse(Request.QueryString["id"], out id) && id > 0) return id;
            return 0;
        }

        private int GetLatestCourseIdValue()
        {
            int id;
            return int.TryParse(hfLatestCourseId.Value, out id) ? id : 0;
        }

        private int GetLatestCourseStudentIdValue()
        {
            int id;
            return int.TryParse(hfLatestCourseStudentId.Value, out id) ? id : 0;
        }

        private void FillEditForm(int userId)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(@"
SELECT FirstName, Surname, Username, DocNumber, Phone, Email, Birthdate, Address, CityCountry, SocialFacebook, SocialInstagram, SocialLinkedIn, SocialWeb
FROM Users
WHERE UserID = @UserID;", conn))
            {
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
                conn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    if (!rd.Read()) return;
                    txtEditFirstName.Text = Safe(rd["FirstName"]);
                    txtEditSurname.Text = Safe(rd["Surname"]);
                    txtEditUsername.Text = Safe(rd["Username"]);
                    txtEditDocNumber.Text = Safe(rd["DocNumber"]);
                    txtEditPhone.Text = Safe(rd["Phone"]);
                    txtEditEmail.Text = Safe(rd["Email"]);
                    txtEditBirthDate.Text = rd["Birthdate"] == DBNull.Value ? "" : Convert.ToDateTime(rd["Birthdate"]).ToString("yyyy-MM-dd");
                    txtEditAddress.Text = Safe(rd["Address"]);
                    txtEditCityCountry.Text = Safe(rd["CityCountry"]);
                    txtEditFacebook.Text = Safe(rd["SocialFacebook"]);
                    txtEditInstagram.Text = Safe(rd["SocialInstagram"]);
                    txtEditLinkedIn.Text = Safe(rd["SocialLinkedIn"]);
                    txtEditWeb.Text = Safe(rd["SocialWeb"]);
                }
            }
        }

        private void FillMessageForms()
        {
            txtEmailTo.Text = Safe(litEmail.Text) == "-" ? "" : Safe(litEmail.Text);
            if (string.IsNullOrWhiteSpace(txtEmailSubject.Text)) txtEmailSubject.Text = "PrimeOnX Bilgilendirme";
            if (string.IsNullOrWhiteSpace(txtEmailBody.Text)) txtEmailBody.Text = "Mesajınızı buraya yazın.";
            if (string.IsNullOrWhiteSpace(txtSmsTitle.Text)) txtSmsTitle.Text = "PrimeOnX SMS";
            if (string.IsNullOrWhiteSpace(txtSmsMessage.Text)) txtSmsMessage.Text = "SMS mesajınızı buraya yazın.";
            if (string.IsNullOrWhiteSpace(txtNotifTitle.Text)) txtNotifTitle.Text = "Bilgilendirme";
            if (string.IsNullOrWhiteSpace(txtNotifType.Text)) txtNotifType.Text = "General";
            if (string.IsNullOrWhiteSpace(txtNotifMessage.Text)) txtNotifMessage.Text = "Bildirim mesajınızı buraya yazın.";
        }

        private void RefreshPageData()
        {
            int userId = GetMemberId();
            if (userId <= 0)
            {
                ShowMissing();
                return;
            }

            pnlMissing.Visible = false;
            pnlPage.Visible = true;
            LoadUser(userId);
            LoadLatestRelationIds(userId);
            LoadKpis(userId);
            BindPayments(userId);
            BindAttendance(userId);
            BindNotifications(userId);
            BindCourses(userId);
            FillEditForm(userId);
            FillMessageForms();
            UpdateGeneralStaticInfoVisibility();
        }

        private void UpdateGeneralStaticInfoVisibility()
        {
            pnlGeneralStaticInfo.Visible = !(pnlGeneralEdit.Visible || pnlEmailForm.Visible || pnlSmsForm.Visible || pnlNotificationForm.Visible);
        }

        private void ShowActionMessage(string message, bool isError)
        {
            pnlActionMessage.CssClass = isError ? "alert alert-danger border-0 mb-4" : "alert alert-success border-0 mb-4";
            pnlActionMessage.Controls.Clear();
            pnlActionMessage.Controls.Add(new LiteralControl(Server.HtmlEncode(message)));
            pnlActionMessage.Visible = true;
        }

        private void HideActionPanels()
        {
            pnlGeneralEdit.Visible = false;
            pnlEmailForm.Visible = false;
            pnlSmsForm.Visible = false;
            pnlNotificationForm.Visible = false;
            UpdateGeneralStaticInfoVisibility();
        }

        protected void btnToggleGeneralEdit_Click(object sender, EventArgs e)
        {
            if (!PermissionHelper.Has("action.member.edit"))
            {
                LogHelper.Log(
                    actionType: "Unauthorized",
                    title: "Üye düzenleme paneli yetkisiz denemesi",
                    description: $"Kullanıcı üye genel bilgi düzenleme panelini yetkisiz açmayı denedi. UserID: {GetMemberId()}",
                    entityType: "Member",
                    entityId: GetMemberId() > 0 ? (int?)GetMemberId() : null,
                    isSuccess: false
                );

                ShowActionMessage("Bu işlem için yetkiniz yok.", true);
                return;
            }

            bool show = !pnlGeneralEdit.Visible;
            HideActionPanels();
            pnlGeneralEdit.Visible = show;
            UpdateGeneralStaticInfoVisibility();
        }

        protected void btnCancelGeneralEdit_Click(object sender, EventArgs e)
        {
            pnlGeneralEdit.Visible = false;
            FillEditForm(GetMemberId());
            UpdateGeneralStaticInfoVisibility();
        }

        protected void btnSaveGeneral_Click(object sender, EventArgs e)
        {
            if (!PermissionHelper.Has("action.member.edit"))
            {
                LogHelper.Log(
                    actionType: "Unauthorized",
                    title: "Üye güncelleme yetkisiz denemesi",
                    description: $"Kullanıcı üye bilgilerini yetkisiz güncellemeyi denedi. UserID: {GetMemberId()}",
                    entityType: "Member",
                    entityId: GetMemberId() > 0 ? (int?)GetMemberId() : null,
                    isSuccess: false
                );

                ShowActionMessage("Bu işlem için yetkiniz yok.", true);
                return;
            }

            int userId = GetMemberId();
            if (userId <= 0)
            {
                ShowActionMessage("Geçersiz üye kaydı.", true);
                return;
            }

            MemberAuditInfo oldInfo = GetMemberAuditInfo(userId);

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                using (SqlCommand cmd = new SqlCommand(@"
UPDATE Users
SET FirstName=@FirstName,
    Surname=@Surname,
    Username=@Username,
    DocNumber=@DocNumber,
    Phone=@Phone,
    Email=@Email,
    Birthdate=@Birthdate,
    Address=@Address,
    CityCountry=@CityCountry,
    SocialFacebook=@Facebook,
    SocialInstagram=@Instagram,
    SocialLinkedIn=@LinkedIn,
    SocialWeb=@Web
WHERE UserID=@UserID;", conn))
                {
                    cmd.Parameters.Add("@FirstName", SqlDbType.NVarChar, 100).Value = (object)txtEditFirstName.Text.Trim() ?? DBNull.Value;
                    cmd.Parameters.Add("@Surname", SqlDbType.NVarChar, 100).Value = (object)txtEditSurname.Text.Trim() ?? DBNull.Value;
                    cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 100).Value = (object)txtEditUsername.Text.Trim() ?? DBNull.Value;
                    cmd.Parameters.Add("@DocNumber", SqlDbType.NVarChar, 100).Value = (object)txtEditDocNumber.Text.Trim() ?? DBNull.Value;
                    cmd.Parameters.Add("@Phone", SqlDbType.NVarChar, 100).Value = (object)txtEditPhone.Text.Trim() ?? DBNull.Value;
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 200).Value = (object)txtEditEmail.Text.Trim() ?? DBNull.Value;
                    DateTime birthDate;
                    cmd.Parameters.Add("@Birthdate", SqlDbType.Date).Value = DateTime.TryParse(txtEditBirthDate.Text, out birthDate) ? (object)birthDate.Date : DBNull.Value;
                    cmd.Parameters.Add("@Address", SqlDbType.NVarChar).Value = (object)txtEditAddress.Text.Trim() ?? DBNull.Value;
                    cmd.Parameters.Add("@CityCountry", SqlDbType.NVarChar, 200).Value = (object)txtEditCityCountry.Text.Trim() ?? DBNull.Value;
                    cmd.Parameters.Add("@Facebook", SqlDbType.NVarChar, 500).Value = (object)txtEditFacebook.Text.Trim() ?? DBNull.Value;
                    cmd.Parameters.Add("@Instagram", SqlDbType.NVarChar, 500).Value = (object)txtEditInstagram.Text.Trim() ?? DBNull.Value;
                    cmd.Parameters.Add("@LinkedIn", SqlDbType.NVarChar, 500).Value = (object)txtEditLinkedIn.Text.Trim() ?? DBNull.Value;
                    cmd.Parameters.Add("@Web", SqlDbType.NVarChar, 500).Value = (object)txtEditWeb.Text.Trim() ?? DBNull.Value;
                    cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                LogHelper.Log(
                    actionType: "Update",
                    title: "Üye bilgileri güncellendi",
                    description:
                        $"UserID: {userId}, " +
                        $"Eski Ad Soyad: {oldInfo.FullName}, Yeni Ad Soyad: {txtEditFirstName.Text.Trim()} {txtEditSurname.Text.Trim()}, " +
                        $"Eski Username: {oldInfo.Username}, Yeni Username: {txtEditUsername.Text.Trim()}, " +
                        $"Eski Email: {oldInfo.Email}, Yeni Email: {txtEditEmail.Text.Trim()}, " +
                        $"Eski Telefon: {oldInfo.Phone}, Yeni Telefon: {txtEditPhone.Text.Trim()}",
                    entityType: "Member",
                    entityId: userId,
                    isSuccess: true
                );

                pnlGeneralEdit.Visible = false;
                RefreshPageData();
                ShowActionMessage("Genel bilgiler güncellendi.", false);
            }
            catch (Exception ex)
            {
                LogHelper.Log(
                    actionType: "Update",
                    title: "Üye bilgileri güncelleme başarısız",
                    description: $"UserID: {userId}, Mesaj: {ex.Message}",
                    entityType: "Member",
                    entityId: userId,
                    isSuccess: false
                );

                ShowActionMessage("Güncelleme sırasında hata oluştu: " + ex.Message, true);
            }
        }

        protected void btnToggleEmailPanel_Click(object sender, EventArgs e)
        {
            if (!PermissionHelper.Has("action.member.email_send"))
            {
                LogHelper.Log(
                    actionType: "Unauthorized",
                    title: "Email paneli yetkisiz denemesi",
                    description: $"Kullanıcı email panelini yetkisiz açmayı denedi. UserID: {GetMemberId()}",
                    entityType: "Notification",
                    entityId: GetMemberId() > 0 ? (int?)GetMemberId() : null,
                    isSuccess: false
                );

                ShowActionMessage("Bu işlem için yetkiniz yok.", true);
                return;
            }

            bool show = !pnlEmailForm.Visible;
            HideActionPanels();
            pnlEmailForm.Visible = show;
            UpdateGeneralStaticInfoVisibility();
        }

        protected void btnCancelEmail_Click(object sender, EventArgs e)
        {
            pnlEmailForm.Visible = false;
            FillMessageForms();
            UpdateGeneralStaticInfoVisibility();
        }

        protected void btnSendEmail_Click(object sender, EventArgs e)
        {
            if (!PermissionHelper.Has("action.member.email_send"))
            {
                LogHelper.Log(
                    actionType: "Unauthorized",
                    title: "Email gönderme yetkisiz denemesi",
                    description: $"Kullanıcı email göndermeyi yetkisiz denedi. UserID: {GetMemberId()}",
                    entityType: "Notification",
                    entityId: GetMemberId() > 0 ? (int?)GetMemberId() : null,
                    isSuccess: false
                );

                ShowActionMessage("Bu işlem için yetkiniz yok.", true);
                return;
            }

            int userId = GetMemberId();
            string toEmail = txtEmailTo.Text.Trim();
            string subject = txtEmailSubject.Text.Trim();
            string body = txtEmailBody.Text.Trim();

            if (string.IsNullOrWhiteSpace(toEmail) || string.IsNullOrWhiteSpace(subject) || string.IsNullOrWhiteSpace(body))
            {
                ShowActionMessage("Mail alanları boş bırakılamaz.", true);
                pnlEmailForm.Visible = true;
                return;
            }

            string host = ConfigurationManager.AppSettings["CONTACT_SMTP_HOST"] ?? "";
            string smtpUser = ConfigurationManager.AppSettings["CONTACT_SMTP_USER"] ?? "";
            string smtpPass = ConfigurationManager.AppSettings["CONTACT_SMTP_PASSWORD"] ?? "";
            string fromMail = ConfigurationManager.AppSettings["CONTACT_MAIL_FROM"] ?? smtpUser;
            string bcc = ConfigurationManager.AppSettings["CONTACT_MAIL_BCC"] ?? "";
            int port = 587;
            int.TryParse(ConfigurationManager.AppSettings["CONTACT_SMTP_PORT"], out port);
            bool enableSsl = false;
            bool.TryParse(ConfigurationManager.AppSettings["CONTACT_SMTP_ENABLESSL"], out enableSsl);

            if (string.IsNullOrWhiteSpace(host))
            {
                ShowActionMessage("SMTP ayarları eksik. CONTACT_SMTP_HOST boş.", true);
                pnlEmailForm.Visible = true;
                return;
            }

            try
            {
                using (MailMessage mail = new MailMessage())
                {
                    mail.From = new MailAddress(fromMail, "PrimeOnX");
                    mail.To.Add(new MailAddress(toEmail));
                    if (!string.IsNullOrWhiteSpace(bcc)) mail.Bcc.Add(new MailAddress(bcc));
                    mail.Subject = subject;
                    mail.Body = body;
                    mail.SubjectEncoding = System.Text.Encoding.UTF8;
                    mail.BodyEncoding = System.Text.Encoding.UTF8;
                    mail.IsBodyHtml = false;

                    using (SmtpClient client = new SmtpClient(host, port))
                    {
                        client.EnableSsl = enableSsl;
                        client.Timeout = 30000;
                        client.UseDefaultCredentials = false;
                        if (!string.IsNullOrWhiteSpace(smtpUser)) client.Credentials = new NetworkCredential(smtpUser, smtpPass);
                        client.Send(mail);
                    }
                }

                LogHelper.Log(
                    actionType: "Update",
                    title: "Üyeye email gönderildi",
                    description: $"UserID: {userId}, To: {toEmail}, Subject: {subject}",
                    entityType: "Notification",
                    entityId: userId,
                    isSuccess: true
                );

                pnlEmailForm.Visible = false;
                UpdateGeneralStaticInfoVisibility();
                ShowActionMessage("Mail başarıyla gönderildi.", false);
            }
            catch (Exception ex)
            {
                LogHelper.Log(
                    actionType: "Update",
                    title: "Üyeye email gönderimi başarısız",
                    description: $"UserID: {userId}, To: {toEmail}, Subject: {subject}, Mesaj: {ex.Message}",
                    entityType: "Notification",
                    entityId: userId,
                    isSuccess: false
                );

                ShowActionMessage("Mail gönderimi sırasında hata oluştu: " + ex.Message, true);
                pnlEmailForm.Visible = true;
            }
        }

        protected void btnToggleSmsPanel_Click(object sender, EventArgs e)
        {
            if (!PermissionHelper.Has("action.member.sms_send"))
            {
                LogHelper.Log(
                    actionType: "Unauthorized",
                    title: "SMS paneli yetkisiz denemesi",
                    description: $"Kullanıcı SMS panelini yetkisiz açmayı denedi. UserID: {GetMemberId()}",
                    entityType: "Notification",
                    entityId: GetMemberId() > 0 ? (int?)GetMemberId() : null,
                    isSuccess: false
                );

                ShowActionMessage("Bu işlem için yetkiniz yok.", true);
                return;
            }

            bool show = !pnlSmsForm.Visible;
            HideActionPanels();
            pnlSmsForm.Visible = show;
            UpdateGeneralStaticInfoVisibility();
        }

        protected void btnCancelSms_Click(object sender, EventArgs e)
        {
            pnlSmsForm.Visible = false;
            FillMessageForms();
            UpdateGeneralStaticInfoVisibility();
        }

        protected void btnSendSms_Click(object sender, EventArgs e)
        {
            if (!PermissionHelper.Has("action.member.sms_send"))
            {
                LogHelper.Log(
                    actionType: "Unauthorized",
                    title: "SMS gönderme yetkisiz denemesi",
                    description: $"Kullanıcı SMS göndermeyi yetkisiz denedi. UserID: {GetMemberId()}",
                    entityType: "Notification",
                    entityId: GetMemberId() > 0 ? (int?)GetMemberId() : null,
                    isSuccess: false
                );

                ShowActionMessage("Bu işlem için yetkiniz yok.", true);
                return;
            }

            int userId = GetMemberId();
            string title = txtSmsTitle.Text.Trim();
            string message = txtSmsMessage.Text.Trim();

            if (userId <= 0)
            {
                ShowActionMessage("Geçersiz üye kaydı.", true);
                return;
            }

            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(message))
            {
                ShowActionMessage("SMS başlığı ve mesajı zorunludur.", true);
                pnlSmsForm.Visible = true;
                return;
            }

            try
            {
                InsertInlineNotification(userId, title, message, "SMS", "SMS");

                LogHelper.Log(
                    actionType: "Update",
                    title: "Üyeye SMS kaydı oluşturuldu",
                    description: $"UserID: {userId}, Başlık: {title}",
                    entityType: "Notification",
                    entityId: userId,
                    isSuccess: true
                );

                pnlSmsForm.Visible = false;
                UpdateGeneralStaticInfoVisibility();
                BindNotifications(userId);
                ShowActionMessage("SMS kaydı oluşturuldu.", false);
            }
            catch (Exception ex)
            {
                LogHelper.Log(
                    actionType: "Update",
                    title: "Üyeye SMS kaydı oluşturma başarısız",
                    description: $"UserID: {userId}, Başlık: {title}, Mesaj: {ex.Message}",
                    entityType: "Notification",
                    entityId: userId,
                    isSuccess: false
                );

                ShowActionMessage("SMS kaydı oluşturulamadı: " + ex.Message, true);
                pnlSmsForm.Visible = true;
            }
        }

        protected void btnToggleNotificationPanel_Click(object sender, EventArgs e)
        {
            if (!PermissionHelper.Has("action.member.notification_send"))
            {
                LogHelper.Log(
                    actionType: "Unauthorized",
                    title: "Bildirim paneli yetkisiz denemesi",
                    description: $"Kullanıcı bildirim panelini yetkisiz açmayı denedi. UserID: {GetMemberId()}",
                    entityType: "Notification",
                    entityId: GetMemberId() > 0 ? (int?)GetMemberId() : null,
                    isSuccess: false
                );

                ShowActionMessage("Bu işlem için yetkiniz yok.", true);
                return;
            }

            bool show = !pnlNotificationForm.Visible;
            HideActionPanels();
            pnlNotificationForm.Visible = show;
            UpdateGeneralStaticInfoVisibility();
        }

        protected void btnCancelNotification_Click(object sender, EventArgs e)
        {
            pnlNotificationForm.Visible = false;
            FillMessageForms();
            UpdateGeneralStaticInfoVisibility();
        }

        protected void btnSendInlineNotification_Click(object sender, EventArgs e)
        {
            if (!PermissionHelper.Has("action.member.notification_send"))
            {
                LogHelper.Log(
                    actionType: "Unauthorized",
                    title: "Bildirim gönderme yetkisiz denemesi",
                    description: $"Kullanıcı bildirim göndermeyi yetkisiz denedi. UserID: {GetMemberId()}",
                    entityType: "Notification",
                    entityId: GetMemberId() > 0 ? (int?)GetMemberId() : null,
                    isSuccess: false
                );

                ShowActionMessage("Bu işlem için yetkiniz yok.", true);
                return;
            }

            int userId = GetMemberId();
            if (userId <= 0)
            {
                ShowActionMessage("Geçersiz üye kaydı.", true);
                return;
            }

            string title = txtNotifTitle.Text.Trim();
            string message = txtNotifMessage.Text.Trim();
            string type = txtNotifType.Text.Trim();
            if (string.IsNullOrWhiteSpace(type)) type = "General";

            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(message))
            {
                ShowActionMessage("Bildirim başlığı ve mesajı zorunludur.", true);
                pnlNotificationForm.Visible = true;
                return;
            }

            try
            {
                InsertInlineNotification(userId, title, message, "InApp", type);

                LogHelper.Log(
                    actionType: "Update",
                    title: "Üyeye bildirim oluşturuldu",
                    description: $"UserID: {userId}, Başlık: {title}, Tip: {type}",
                    entityType: "Notification",
                    entityId: userId,
                    isSuccess: true
                );

                pnlNotificationForm.Visible = false;
                UpdateGeneralStaticInfoVisibility();
                BindNotifications(userId);
                ShowActionMessage("Bildirim başarıyla oluşturuldu.", false);
            }
            catch (Exception ex)
            {
                LogHelper.Log(
                    actionType: "Update",
                    title: "Üyeye bildirim oluşturma başarısız",
                    description: $"UserID: {userId}, Başlık: {title}, Tip: {type}, Mesaj: {ex.Message}",
                    entityType: "Notification",
                    entityId: userId,
                    isSuccess: false
                );

                ShowActionMessage("Bildirim oluşturulamadı: " + ex.Message, true);
                pnlNotificationForm.Visible = true;
            }
        }

        private int FindExistingNotificationId(SqlConnection conn, int userId, int? courseStudentId, string type)
        {
            if (courseStudentId == null || courseStudentId <= 0 || string.IsNullOrWhiteSpace(type) || !HasColumnSafe("Notifications", "CourseStudentID") || !HasColumnSafe("Notifications", "NotificationType"))
                return 0;

            using (SqlCommand cmd = new SqlCommand(@"
SELECT TOP 1 NotificationID
FROM Notifications
WHERE UserID=@UserID
  AND CourseStudentID=@CourseStudentID
  AND ISNULL(NotificationType,'')=@Type
ORDER BY NotificationID DESC;", conn))
            {
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
                cmd.Parameters.Add("@CourseStudentID", SqlDbType.Int).Value = courseStudentId.Value;
                cmd.Parameters.Add("@Type", SqlDbType.NVarChar, 100).Value = type;
                object o = cmd.ExecuteScalar();
                return (o == null || o == DBNull.Value) ? 0 : Convert.ToInt32(o);
            }
        }

        private void UpdateExistingNotification(SqlConnection conn, int notificationId, string title, string message, string channel)
        {
            bool hasCreatedAt = HasColumnSafe("Notifications", "CreatedAt");
            bool hasCreatedDate = HasColumnSafe("Notifications", "CreatedDate");
            bool hasIsRead = HasColumnSafe("Notifications", "IsRead");
            bool hasIsSent = HasColumnSafe("Notifications", "IsSent");
            bool hasChannel = HasColumnSafe("Notifications", "Channel");
            bool hasSendCount = HasColumnSafe("Notifications", "SendCount");
            bool hasLastSentAt = HasColumnSafe("Notifications", "LastSentAt");

            string sql = "UPDATE Notifications SET Title=@Title, Message=@Message";
            if (hasChannel) sql += ", Channel=@Channel";
            if (hasIsRead) sql += ", IsRead=0";
            if (hasIsSent) sql += ", IsSent=1";
            if (hasSendCount) sql += ", SendCount=ISNULL(SendCount,0)+1";
            if (hasLastSentAt) sql += ", LastSentAt=GETDATE()";
            if (hasCreatedAt) sql += ", CreatedAt=GETDATE()";
            else if (hasCreatedDate) sql += ", CreatedDate=GETDATE()";
            sql += " WHERE NotificationID=@NotificationID;";

            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@Title", SqlDbType.NVarChar, 200).Value = title;
                cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 1000).Value = message;
                if (hasChannel) cmd.Parameters.Add("@Channel", SqlDbType.NVarChar, 50).Value = channel;
                cmd.Parameters.Add("@NotificationID", SqlDbType.Int).Value = notificationId;
                cmd.ExecuteNonQuery();
            }
        }

        private void InsertInlineNotification(int userId, string title, string message, string channel, string type, bool updateExistingIfNeeded = false)
        {
            bool hasCreatedAt = HasColumnSafe("Notifications", "CreatedAt");
            bool hasCreatedDate = HasColumnSafe("Notifications", "CreatedDate");
            bool hasIsRead = HasColumnSafe("Notifications", "IsRead");
            bool hasIsSent = HasColumnSafe("Notifications", "IsSent");
            bool hasChannel = HasColumnSafe("Notifications", "Channel");
            bool hasAudience = HasColumnSafe("Notifications", "Audience");
            bool hasPriority = HasColumnSafe("Notifications", "Priority");
            bool hasSendCount = HasColumnSafe("Notifications", "SendCount");
            bool hasLastSentAt = HasColumnSafe("Notifications", "LastSentAt");
            bool hasCourseStudentId = HasColumnSafe("Notifications", "CourseStudentID");
            bool hasNotificationType = HasColumnSafe("Notifications", "NotificationType");
            int? courseStudentId = GetLatestCourseStudentIdValue() > 0 ? (int?)GetLatestCourseStudentIdValue() : null;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                if (updateExistingIfNeeded)
                {
                    int existingId = FindExistingNotificationId(conn, userId, courseStudentId, type);
                    if (existingId > 0)
                    {
                        UpdateExistingNotification(conn, existingId, title, message, channel);
                        return;
                    }
                }

                string cols = "UserID, Title, Message";
                string vals = "@UserID, @Title, @Message";

                if (hasNotificationType) { cols += ", NotificationType"; vals += ", @Type"; }
                if (hasCourseStudentId) { cols += ", CourseStudentID"; vals += ", @CourseStudentID"; }
                if (hasIsRead) { cols += ", IsRead"; vals += ", 0"; }
                if (hasIsSent) { cols += ", IsSent"; vals += ", 1"; }
                if (hasChannel) { cols += ", Channel"; vals += ", @Channel"; }
                if (hasAudience) { cols += ", Audience"; vals += ", @Audience"; }
                if (hasPriority) { cols += ", Priority"; vals += ", 0"; }
                if (hasSendCount) { cols += ", SendCount"; vals += ", 1"; }
                if (hasLastSentAt) { cols += ", LastSentAt"; vals += ", GETDATE()"; }
                if (hasCreatedAt) { cols += ", CreatedAt"; vals += ", GETDATE()"; }
                else if (hasCreatedDate) { cols += ", CreatedDate"; vals += ", GETDATE()"; }

                try
                {
                    using (SqlCommand cmd = new SqlCommand("INSERT INTO Notifications (" + cols + ") VALUES (" + vals + ");", conn))
                    {
                        cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
                        cmd.Parameters.Add("@Title", SqlDbType.NVarChar, 200).Value = title;
                        cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 1000).Value = message;
                        if (hasNotificationType) cmd.Parameters.Add("@Type", SqlDbType.NVarChar, 100).Value = type;
                        if (hasCourseStudentId) cmd.Parameters.Add("@CourseStudentID", SqlDbType.Int).Value = (object)courseStudentId ?? DBNull.Value;
                        if (hasChannel) cmd.Parameters.Add("@Channel", SqlDbType.NVarChar, 50).Value = channel;
                        if (hasAudience) cmd.Parameters.Add("@Audience", SqlDbType.NVarChar, 50).Value = "member_details";
                        cmd.ExecuteNonQuery();
                    }
                }
                catch (SqlException ex)
                {
                    if ((ex.Number == 2601 || ex.Number == 2627) && updateExistingIfNeeded)
                    {
                        int existingId = FindExistingNotificationId(conn, userId, courseStudentId, type);
                        if (existingId > 0)
                        {
                            UpdateExistingNotification(conn, existingId, title, message, channel);
                            return;
                        }
                    }
                    throw;
                }
            }
        }

        protected void btnTakePayment_Click(object sender, EventArgs e)
        {
            if (!PermissionHelper.Has("action.member.payment_add"))
            {
                LogHelper.Log(
                    actionType: "Unauthorized",
                    title: "Üye ödeme sayfası yönlendirme yetkisiz denemesi",
                    description: $"Kullanıcı ödeme sayfasına gitmeyi yetkisiz denedi. UserID: {GetMemberId()}",
                    entityType: "Payment",
                    entityId: GetMemberId() > 0 ? (int?)GetMemberId() : null,
                    isSuccess: false
                );

                ShowActionMessage("Bu işlem için yetkiniz yok.", true);
                return;
            }

            int courseStudentId = GetLatestCourseStudentIdValue();
            if (courseStudentId <= 0)
            {
                ShowActionMessage("Ödeme almak için kurs kaydı bulunamadı.", true);
                return;
            }



            Response.Redirect("payment-details.aspx?coursestudentid=" + courseStudentId);
        }

        protected void btnGoPaymentDetails_Click(object sender, EventArgs e)
        {
            btnTakePayment_Click(sender, e);
        }

        protected void btnGoCourseEdit_Click(object sender, EventArgs e)
        {
            int courseId = GetLatestCourseIdValue();
            if (courseId <= 0)
            {
                ShowActionMessage("Düzenlenecek kurs kaydı bulunamadı.", true);
                return;
            }



            Response.Redirect("/courses/course-edit.aspx?courseid=" + courseId);
        }

        protected void btnGoAttendanceManage_Click(object sender, EventArgs e)
        {
            int courseId = GetLatestCourseIdValue();
            if (courseId <= 0)
            {
                ShowActionMessage("Devamsızlık yönetimi için kurs kaydı bulunamadı.", true);
                return;
            }



            Response.Redirect("/courses/course-edit.aspx?courseid=" + courseId);
        }

        protected void btnOpenNotificationCenter_Click(object sender, EventArgs e)
        {


            Response.Redirect("/dashboard/notification-center.aspx");
        }

        protected void rptNotifications_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "resend") return;

            int notificationId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out notificationId) || notificationId <= 0)
            {
                ShowActionMessage("Tekrar gönderilecek bildirim bulunamadı.", true);
                return;
            }

            int userId = GetMemberId();
            if (userId <= 0)
            {
                ShowActionMessage("Geçersiz üye kaydı.", true);
                return;
            }

            bool hasCreatedAt = HasColumnSafe("Notifications", "CreatedAt");
            bool hasCreatedDate = HasColumnSafe("Notifications", "CreatedDate");
            bool hasChannel = HasColumnSafe("Notifications", "Channel");
            bool hasType = HasColumnSafe("Notifications", "NotificationType");

            string createdCol = hasCreatedAt ? "CreatedAt" : (hasCreatedDate ? "CreatedDate" : "GETDATE()");
            string channelCol = hasChannel ? "ISNULL(NULLIF(LTRIM(RTRIM(Channel)),''),'InApp')" : "'InApp'";
            string typeCol = hasType ? "ISNULL(NULLIF(LTRIM(RTRIM(NotificationType)),''),'General')" : "'General'";

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                using (SqlCommand cmd = new SqlCommand("SELECT TOP 1 Title, Message, " + channelCol + " AS Channel, " + typeCol + " AS NotificationType FROM Notifications WHERE NotificationID=@ID ORDER BY " + createdCol + " DESC;", conn))
                {
                    cmd.Parameters.Add("@ID", SqlDbType.Int).Value = notificationId;
                    conn.Open();
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        if (!rd.Read())
                        {
                            ShowActionMessage("Bildirim kaydı bulunamadı.", true);
                            return;
                        }

                        string title = Safe(rd["Title"]);
                        string message = Safe(rd["Message"]);
                        string channel = Safe(rd["Channel"]);
                        string type = Safe(rd["NotificationType"]);
                        if (string.IsNullOrWhiteSpace(channel)) channel = "InApp";
                        if (string.IsNullOrWhiteSpace(type)) type = "General";

                        InsertInlineNotification(userId, title, message, channel, type, true);

                        LogHelper.Log(
                            actionType: "Update",
                            title: "Bildirim tekrar gönderildi",
                            description: $"UserID: {userId}, NotificationID: {notificationId}, Başlık: {title}, Kanal: {channel}, Tip: {type}",
                            entityType: "Notification",
                            entityId: userId,
                            isSuccess: true
                        );
                    }
                }

                BindNotifications(userId);
                ShowActionMessage("Bildirim tekrar gönderildi.", false);
            }
            catch (Exception ex)
            {
                LogHelper.Log(
                    actionType: "Update",
                    title: "Bildirim tekrar gönderme başarısız",
                    description: $"UserID: {userId}, NotificationID: {notificationId}, Mesaj: {ex.Message}",
                    entityType: "Notification",
                    entityId: userId,
                    isSuccess: false
                );

                ShowActionMessage("Bildirim tekrar gönderilemedi: " + ex.Message, true);
            }
        }

        private MemberAuditInfo GetMemberAuditInfo(int userId)
        {
            MemberAuditInfo info = new MemberAuditInfo();

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(@"
SELECT TOP 1
    ISNULL(FirstName,'') AS FirstName,
    ISNULL(Surname,'') AS Surname,
    ISNULL(Username,'') AS Username,
    ISNULL(Email,'') AS Email,
    ISNULL(Phone,'') AS Phone
FROM Users
WHERE UserID = @UserID;", conn))
            {
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
                conn.Open();

                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    if (rd.Read())
                    {
                        info.FirstName = Safe(rd["FirstName"]);
                        info.Surname = Safe(rd["Surname"]);
                        info.Username = Safe(rd["Username"]);
                        info.Email = Safe(rd["Email"]);
                        info.Phone = Safe(rd["Phone"]);
                    }
                }
            }

            return info;
        }

        private class MemberAuditInfo
        {
            public string FirstName { get; set; }
            public string Surname { get; set; }
            public string Username { get; set; }
            public string Email { get; set; }
            public string Phone { get; set; }
            public string FullName
            {
                get { return (FirstName + " " + Surname).Trim(); }
            }
        }

        protected string ToText(object value)
        {
            return SafeOrDash(value);
        }

        protected string FormatDate(object value)
        {
            if (value == null || value == DBNull.Value) return "-";
            DateTime dt;
            return DateTime.TryParse(value.ToString(), out dt) ? dt.ToString("dd/MM/yyyy") : "-";
        }

        protected string FormatDateTime(object value)
        {
            if (value == null || value == DBNull.Value) return "-";
            DateTime dt;
            return DateTime.TryParse(value.ToString(), out dt) ? dt.ToString("dd/MM/yyyy HH:mm") : "-";
        }

        protected string FormatMoney(object value)
        {
            decimal amount = ToDecimal(value);
            return amount.ToString("N2") + " ₺";
        }

        protected string GetStatusCss(object value)
        {
            string text = Safe(value).ToLowerInvariant();
            if (text == "aktif") return "md-pill md-pill-success";
            if (text == "askıda" || text == "askida") return "md-pill md-pill-warning";
            if (text == "tamamlandı" || text == "tamamlandi") return "md-pill md-pill-primary";
            if (text == "pasif") return "md-pill md-pill-danger";
            return "md-pill md-pill-light";
        }

        protected string GetDebtCss(object value)
        {
            return ToDecimal(value) > 0 ? "md-pill md-pill-danger" : "md-pill md-pill-success";
        }

        protected string GetRecordCss(object value)
        {
            string text = Safe(value).ToLowerInvariant();
            return text == "ödeme" || text == "odeme" ? "md-pill md-pill-primary" : "md-pill md-pill-light";
        }

        protected string GetChannelCss(object channelObj)
        {
            string low = Safe(channelObj).ToLowerInvariant();
            if (low.Contains("sms")) return "md-pill md-pill-warning";
            if (low.Contains("email") && low.Contains("inapp")) return "md-pill md-pill-primary";
            if (low.Contains("email")) return "md-pill md-pill-info";
            if (low.Contains("inapp")) return "md-pill md-pill-success";
            return "md-pill md-pill-light";
        }

        protected string FormatChannel(object channelObj)
        {
            string channel = Safe(channelObj);
            if (string.IsNullOrWhiteSpace(channel)) return "Belirtilmemiş";
            return channel.Replace(";", " / ");
        }

        protected string GetPaymentNotifText(object notificationObj, object remainingAmountObj, object paymentStatusObj, object paymentMethodObj)
        {
            string methodLow = Safe(paymentMethodObj).ToLowerInvariant();
            if (methodLow.Contains("refund")) return "İADE";

            decimal remaining = ToDecimal(remainingAmountObj);
            int paymentStatus = ToInt(paymentStatusObj);
            string text = Safe(notificationObj);
            string low = text.ToLowerInvariant();

            if (remaining <= 0 || paymentStatus == 0 || low.Contains("tamam") || low.Contains("ödendi") || low.Contains("odendi") || low.Contains("başar") || low.Contains("basar"))
                return "ÖDENDİ";
            if (low.Contains("bekli") || paymentStatus == 1)
                return "BEKLİYOR";
            if (low.Contains("kısmi") || low.Contains("kismi") || remaining > 0)
                return "DEVAM EDİYOR";
            return string.IsNullOrWhiteSpace(text) ? "-" : text.ToUpperInvariant();
        }

        protected string GetPaymentNotifCss(object notificationObj, object remainingAmountObj, object paymentStatusObj, object paymentMethodObj)
        {
            string text = GetPaymentNotifText(notificationObj, remainingAmountObj, paymentStatusObj, paymentMethodObj);
            if (text == "ÖDENDİ") return "md-pill md-pill-success";
            if (text == "İADE") return "md-pill md-pill-danger";
            if (text == "BEKLİYOR") return "md-pill md-pill-warning";
            if (text == "DEVAM EDİYOR") return "md-pill md-pill-primary";
            return "md-pill md-pill-light";
        }

        protected string GetAttendanceStatusCss(object value)
        {
            string text = Safe(value).ToUpperInvariant();
            return text == "KATILDI" ? "md-pill md-pill-success" : "md-pill md-pill-danger";
        }

        protected string GetNotificationText(object notificationObj, object remainingAmountObj, object paymentStatusObj, object paymentMethodObj)
        {
            return GetPaymentNotifText(notificationObj, remainingAmountObj, paymentStatusObj, paymentMethodObj);
        }

        protected string GetNotificationCss(object notificationObj, object remainingAmountObj, object paymentStatusObj, object paymentMethodObj)
        {
            return GetPaymentNotifCss(notificationObj, remainingAmountObj, paymentStatusObj, paymentMethodObj);
        }

        private bool HasColumnSafe(string tableName, string columnName)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                using (SqlCommand cmd = new SqlCommand(@"
SELECT COUNT(1)
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME=@T AND COLUMN_NAME=@C;", conn))
                {
                    cmd.Parameters.Add("@T", SqlDbType.NVarChar, 128).Value = tableName;
                    cmd.Parameters.Add("@C", SqlDbType.NVarChar, 128).Value = columnName;
                    conn.Open();
                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
            catch
            {
                return false;
            }
        }

        private string Safe(object value)
        {
            return value == null || value == DBNull.Value ? "" : value.ToString().Trim();
        }

        private string SafeOrDash(object value)
        {
            string s = Safe(value);
            return string.IsNullOrWhiteSpace(s) ? "-" : s;
        }

        private decimal ToDecimal(object value)
        {
            decimal result = 0m;
            if (value != null && value != DBNull.Value) decimal.TryParse(value.ToString(), out result);
            return result;
        }

        private int ToInt(object value)
        {
            int result = 0;
            if (value != null && value != DBNull.Value) int.TryParse(value.ToString(), out result);
            return result;
        }

        private string GetInitials(string firstName, string surname)
        {
            string a = string.IsNullOrWhiteSpace(firstName) ? "?" : firstName.Substring(0, 1).ToUpper(new CultureInfo("tr-TR"));
            string b = string.IsNullOrWhiteSpace(surname) ? "" : surname.Substring(0, 1).ToUpper(new CultureInfo("tr-TR"));
            return a + b;
        }
    }
}