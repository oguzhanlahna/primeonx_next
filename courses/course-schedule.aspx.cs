using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace primeonx_next
{
    public partial class course_schedule : Page
    {
        private readonly string connStr = ConfigurationManager.ConnectionStrings["PrimeonxDB"].ConnectionString;

        protected string NextPillClass = "pill-up";
        protected string NextPillText = "Yaklaşıyor";

        private bool CanOpenCourseDetail
        {
            get { return PermissionHelper.Has("page.course_edit.view"); }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            PermissionHelper.Authorize("page.course_schedule.view");

            lblNow.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss", new CultureInfo("tr-TR"));

            if (!IsPostBack)
            {
                ApplySchedulePermissions();
                BindInstructors();
                BindSchedule();
            }
        }

        private void ApplySchedulePermissions()
        {
            pnlReadOnlyInfo.Visible = !CanOpenCourseDetail;
            lnkNextDetail.Visible = CanOpenCourseDetail;
        }

        private void BindInstructors()
        {
            ddlInstructor.Items.Clear();
            ddlInstructor.Items.Add(new ListItem("Tüm Instructor'lar", "0"));

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(@"
SELECT DISTINCT
    ins.UserID,
    (ISNULL(ins.FirstName,'') + CASE WHEN ISNULL(ins.Surname,'')='' THEN '' ELSE ' ' + ins.Surname END) AS InstructorName
FROM Courses c
INNER JOIN Users ins ON ins.UserID = c.UserID
WHERE c.Status='Active'
ORDER BY InstructorName;", conn))
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        ddlInstructor.Items.Add(new ListItem(
                            (r["InstructorName"]?.ToString() ?? "Instructor").Trim(),
                            r["UserID"].ToString()
                        ));
                    }
                }
            }

            ddlInstructor.SelectedValue = "0";
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            BindSchedule();
            ApplySchedulePermissions();
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            txtStudentSearch.Text = "";
            ddlRange.SelectedIndex = 0;
            ddlInstructor.SelectedValue = "0";
            BindSchedule();
            ApplySchedulePermissions();
        }

        private void BindSchedule()
        {
            int rangeDays = 7;
            int.TryParse(ddlRange.SelectedValue, out rangeDays);
            if (rangeDays <= 0) rangeDays = 7;

            string courseSearch = (txtSearch.Text ?? "").Trim();
            string studentSearch = (txtStudentSearch.Text ?? "").Trim();

            int instructorId = 0;
            int.TryParse(ddlInstructor.SelectedValue, out instructorId);

            CultureInfo tr = new CultureInfo("tr-TR");
            DateTime now = DateTime.Now;
            DateTime today = now.Date;
            TimeSpan nowTime = now.TimeOfDay;

            DateTime from = today;
            DateTime to = today.AddDays(rangeDays - 1);

            List<CourseRow> courses = new List<CourseRow>();
            List<DayGroup> dayGroups = new List<DayGroup>();
            List<SessionItem> allSessionsFlat = new List<SessionItem>();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand(@"
SELECT 
    c.CourseID,
    c.CourseName,
    c.CourseDays,
    c.LessonStartTime,
    c.LessonEndTime,
    c.UserID AS InstructorUserID,
    ISNULL(ins.FirstName,'') + CASE WHEN ISNULL(ins.Surname,'')='' THEN '' ELSE ' ' + ins.Surname END AS InstructorName
FROM Courses c
LEFT JOIN Users ins ON ins.UserID = c.UserID
WHERE c.Status='Active'
  AND (@Search='' OR c.CourseName LIKE '%' + @Search + '%')
  AND (@InstructorId=0 OR c.UserID=@InstructorId)
  AND (
        @Student='' OR EXISTS (
            SELECT 1
            FROM CourseStudents cs
            INNER JOIN Users u ON u.UserID=cs.UserID
            WHERE cs.CourseID=c.CourseID
              AND cs.CourseStatus=N'Aktif'
              AND (ISNULL(u.FirstName,'') + ' ' + ISNULL(u.Surname,'')) LIKE '%' + @Student + '%'
        )
      );", conn))
                {
                    cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 200).Value = courseSearch;
                    cmd.Parameters.Add("@InstructorId", SqlDbType.Int).Value = instructorId;
                    cmd.Parameters.Add("@Student", SqlDbType.NVarChar, 200).Value = studentSearch;

                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            courses.Add(new CourseRow
                            {
                                CourseID = Convert.ToInt32(r["CourseID"]),
                                CourseName = (r["CourseName"]?.ToString() ?? "").Trim(),
                                CourseDays = (r["CourseDays"]?.ToString() ?? "").Trim(),
                                LessonStartTime = r["LessonStartTime"] == DBNull.Value ? (TimeSpan?)null : (TimeSpan)r["LessonStartTime"],
                                LessonEndTime = r["LessonEndTime"] == DBNull.Value ? (TimeSpan?)null : (TimeSpan)r["LessonEndTime"],
                                InstructorName = (r["InstructorName"]?.ToString() ?? "Instructor").Trim()
                            });
                        }
                    }
                }

                List<int> courseIds = courses.Select(x => x.CourseID).Distinct().ToList();
                Dictionary<int, int> participantsMap = LoadStudentCounts(conn, courseIds);

                Dictionary<int, List<string>> matchedMap = new Dictionary<int, List<string>>();
                if (!string.IsNullOrWhiteSpace(studentSearch) && courseIds.Count > 0)
                    matchedMap = LoadMatchedStudents(conn, courseIds, studentSearch);

                int dayIndex = 0;
                for (DateTime d = from.Date; d <= to.Date; d = d.AddDays(1))
                {
                    string dayName = tr.DateTimeFormat.GetDayName(d.DayOfWeek);
                    dayName = char.ToUpper(dayName[0], tr) + dayName.Substring(1);

                    List<SessionItem> sessList = new List<SessionItem>();

                    foreach (CourseRow c in courses)
                    {
                        if (!IsDayMatch(c.CourseDays, d)) continue;

                        TimeSpan st = c.LessonStartTime ?? TimeSpan.Zero;
                        TimeSpan en = c.LessonEndTime ?? TimeSpan.Zero;

                        DateTime startDT = d.Add(st);
                        DateTime endDT = c.LessonEndTime.HasValue ? d.Add(en) : startDT.AddHours(1);

                        int pcount = participantsMap.ContainsKey(c.CourseID) ? participantsMap[c.CourseID] : 0;

                        bool isToday = d.Date == today;
                        bool isOngoing = isToday &&
                                         c.LessonStartTime.HasValue &&
                                         c.LessonEndTime.HasValue &&
                                         st <= nowTime && nowTime <= en;

                        string pillClass = "pill-up";
                        string pillText = "Bekliyor";
                        int groupKey = 20;

                        if (!isToday)
                        {
                            pillClass = "pill-up";
                            pillText = "Bekliyor";
                            groupKey = 20;
                        }
                        else
                        {
                            if (isOngoing)
                            {
                                pillClass = "pill-now";
                                pillText = "ŞU AN";
                                groupKey = 0;
                            }
                            else if (startDT >= now)
                            {
                                pillClass = "pill-up";
                                pillText = TimeToTextShort(startDT, now);
                                groupKey = 10;
                            }
                            else
                            {
                                pillClass = "pill-past";
                                pillText = "GEÇTİ";
                                groupKey = 99;
                            }
                        }

                        string matchedText = "";
                        if (!string.IsNullOrWhiteSpace(studentSearch) && matchedMap.ContainsKey(c.CourseID))
                        {
                            List<string> names = matchedMap[c.CourseID];
                            matchedText = (names.Count <= 3)
                                ? string.Join(", ", names)
                                : string.Join(", ", names.Take(3)) + $" (+{names.Count - 3})";
                        }

                        string timeText = (c.LessonStartTime.HasValue && c.LessonEndTime.HasValue)
                            ? $"{st:hh\\:mm} - {en:hh\\:mm}"
                            : (c.LessonStartTime.HasValue ? $"{st:hh\\:mm}" : "-");

                        SessionItem si = new SessionItem
                        {
                            CourseID = c.CourseID,
                            CourseName = c.CourseName,
                            InstructorName = c.InstructorName,
                            ParticipantCount = pcount,
                            Date = d.Date,
                            StartDT = startDT,
                            EndDT = endDT,
                            TimeText = timeText,
                            PillClass = pillClass,
                            PillText = pillText,
                            GroupKey = groupKey,
                            MatchedStudentsText = matchedText,
                            DetailUrl = "course-edit.aspx?courseid=" + c.CourseID,
                            IsNext = false,
                            PinClass = GetPinClass(false, pillClass)
                        };

                        sessList.Add(si);
                        allSessionsFlat.Add(si);
                    }

                    if (d.Date == today)
                    {
                        List<SessionItem> ongoingOnToday = sessList
                            .Where(x => x.StartDT <= now && now <= x.EndDT)
                            .OrderBy(x => x.StartDT)
                            .ToList();

                        List<SessionItem> upcomingOnToday = sessList
                            .Where(x => x.StartDT >= now && !(x.StartDT <= now && now <= x.EndDT))
                            .OrderBy(x => x.StartDT)
                            .ToList();

                        if (upcomingOnToday.Count > 0)
                        {
                            SessionItem blue = upcomingOnToday[0];
                            blue.PillClass = "pill-next";
                            blue.PillText = "SIRADAKİ";
                            blue.GroupKey = 5;
                            blue.PinClass = "pin-next";
                            blue.IsNext = true;

                            for (int i = 1; i < upcomingOnToday.Count; i++)
                            {
                                upcomingOnToday[i].PillClass = "pill-up";
                                upcomingOnToday[i].GroupKey = 10;
                                upcomingOnToday[i].PinClass = "pin-wait";
                            }
                        }

                        foreach (SessionItem og in ongoingOnToday)
                        {
                            og.PillClass = "pill-now";
                            og.PillText = "AKTİF";
                            og.GroupKey = 0;
                            og.PinClass = "pin-live";
                        }

                        foreach (SessionItem p in sessList.Where(x => x.StartDT < now && !(x.StartDT <= now && now <= x.EndDT)))
                        {
                            p.PillClass = "pill-past";
                            p.PillText = "GEÇTİ";
                            p.GroupKey = 99;
                            p.PinClass = "pin-past";
                        }
                    }
                    else
                    {
                        foreach (SessionItem s in sessList)
                        {
                            s.PillClass = "pill-up";
                            s.PillText = "Bekliyor";
                            s.GroupKey = 20;
                            s.PinClass = "pin-wait";
                        }
                    }

                    sessList = sessList
                        .OrderBy(x => x.GroupKey)
                        .ThenBy(x => x.StartDT)
                        .ThenBy(x => x.CourseName)
                        .ToList();

                    dayGroups.Add(new DayGroup
                    {
                        DayIndex = dayIndex,
                        Date = d.Date,
                        DayName = dayName,
                        DateText = d.ToString("dd.MM", tr),
                        Count = sessList.Count,
                        Sessions = sessList,
                        IsToday = d.Date == today,
                        DayChip = $"{dayName} • {d:dd.MM}"
                    });

                    dayIndex++;
                }

                SessionItem next = allSessionsFlat
                    .OrderBy(x => (x.StartDT <= now && now <= x.EndDT) ? 0 : 1)
                    .ThenBy(x => (x.StartDT <= now && now <= x.EndDT) ? now : x.StartDT)
                    .FirstOrDefault(x => (x.StartDT <= now && now <= x.EndDT) || x.StartDT >= now);

                rptDays.DataSource = dayGroups;
                rptDays.DataBind();

                lblTotalCount.Text = allSessionsFlat.Count.ToString();
                lblPageInfo.Text = $"{rangeDays} gün içinde";
                pnlEmpty.Visible = allSessionsFlat.Count == 0;

                if (next == null)
                {
                    pnlNext.Visible = false;
                    pnlNextEmpty.Visible = true;
                }
                else
                {
                    pnlNextEmpty.Visible = false;
                    pnlNext.Visible = true;

                    lblNextCourse.Text = next.CourseName;
                    lblNextDate.Text = next.Date.ToString("dd.MM.yyyy", tr);
                    lblNextTime.Text = next.TimeText;
                    lblNextInstructor.Text = next.InstructorName;
                    lblNextCount.Text = next.ParticipantCount.ToString();

                    lnkNextDetail.HRef = ResolveUrl("~/courses/course-edit.aspx?courseid=" + next.CourseID);
                    lnkNextDetail.Visible = CanOpenCourseDetail;

                    bool isOngoing = next.StartDT <= now && now <= next.EndDT;
                    if (isOngoing)
                    {
                        NextPillClass = "pill-now";
                        NextPillText = "AKTİF";
                    }
                    else
                    {
                        NextPillClass = next.PillClass == "pill-next" ? "pill-next" : "pill-up";
                        NextPillText = next.PillClass == "pill-next" ? "SIRADAKİ" : TimeToTextLong(next.StartDT, now);
                    }
                }

                ApplySchedulePermissions();
            }
        }

        protected void rptDays_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem)
                return;

            DayGroup day = e.Item.DataItem as DayGroup;
            if (day == null) return;

            Repeater rpt = e.Item.FindControl("rptSessions") as Repeater;
            Panel pnlNo = e.Item.FindControl("pnlNoSess") as Panel;

            if (rpt != null)
            {
                rpt.DataSource = day.Sessions;
                rpt.DataBind();
            }

            if (pnlNo != null)
                pnlNo.Visible = day.Sessions == null || day.Sessions.Count == 0;
        }

        protected void rptSessions_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem)
                return;

            SessionItem session = e.Item.DataItem as SessionItem;
            if (session == null) return;

            HyperLink lnkDetail = e.Item.FindControl("lnkDetail") as HyperLink;
            if (lnkDetail != null)
            {
                lnkDetail.NavigateUrl = ResolveUrl("~/courses/course-edit.aspx?courseid=" + session.CourseID);
                lnkDetail.Visible = CanOpenCourseDetail;
            }
        }

        private string GetPinClass(bool isNext, string pillClass)
        {
            if (pillClass == "pill-now") return "pin-live";
            if (pillClass == "pill-next") return "pin-next";
            if (pillClass == "pill-up") return "pin-wait";
            if (pillClass == "pill-past") return "pin-past";
            return "pin-muted";
        }

        private Dictionary<int, int> LoadStudentCounts(SqlConnection conn, List<int> courseIds)
        {
            Dictionary<int, int> map = new Dictionary<int, int>();
            if (courseIds == null || courseIds.Count == 0) return map;

            string[] paramNames = courseIds.Select((id, i) => "@id" + i).ToArray();

            string sql = $@"
SELECT cs.CourseID, COUNT(1) AS Cnt
FROM CourseStudents cs
WHERE cs.CourseStatus=N'Aktif'
  AND cs.CourseID IN ({string.Join(",", paramNames)})
GROUP BY cs.CourseID;";

            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                for (int i = 0; i < courseIds.Count; i++)
                    cmd.Parameters.AddWithValue(paramNames[i], courseIds[i]);

                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                        map[Convert.ToInt32(r["CourseID"])] = Convert.ToInt32(r["Cnt"]);
                }
            }

            return map;
        }

        private Dictionary<int, List<string>> LoadMatchedStudents(SqlConnection conn, List<int> courseIds, string studentSearch)
        {
            Dictionary<int, List<string>> map = new Dictionary<int, List<string>>();
            if (courseIds == null || courseIds.Count == 0) return map;

            string[] paramNames = courseIds.Select((id, i) => "@cid" + i).ToArray();

            string sql = $@"
SELECT cs.CourseID,
       (ISNULL(u.FirstName,'') + ' ' + ISNULL(u.Surname,'')) AS FullName
FROM CourseStudents cs
INNER JOIN Users u ON u.UserID=cs.UserID
WHERE cs.CourseStatus=N'Aktif'
  AND cs.CourseID IN ({string.Join(",", paramNames)})
  AND (ISNULL(u.FirstName,'') + ' ' + ISNULL(u.Surname,'')) LIKE '%' + @Student + '%'
ORDER BY u.FirstName;";

            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                for (int i = 0; i < courseIds.Count; i++)
                    cmd.Parameters.AddWithValue(paramNames[i], courseIds[i]);

                cmd.Parameters.Add("@Student", SqlDbType.NVarChar, 200).Value = (studentSearch ?? "").Trim();

                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        int cid = Convert.ToInt32(r["CourseID"]);
                        string name = (r["FullName"]?.ToString() ?? "").Trim();

                        if (!map.ContainsKey(cid))
                            map[cid] = new List<string>();

                        if (!string.IsNullOrWhiteSpace(name))
                            map[cid].Add(name);
                    }
                }
            }

            foreach (int k in map.Keys.ToList())
                map[k] = map[k].Distinct(StringComparer.OrdinalIgnoreCase).ToList();

            return map;
        }

        private bool IsDayMatch(string courseDaysRaw, DateTime date)
        {
            if (string.IsNullOrWhiteSpace(courseDaysRaw)) return false;

            List<string> parts = courseDaysRaw
                .Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => (x ?? "").Trim())
                .Where(x => x.Length > 0)
                .ToList();

            string trName = GetTurkishDayName(date.DayOfWeek);
            string enName = date.DayOfWeek.ToString();

            return parts.Any(x =>
                x.Equals(trName, StringComparison.OrdinalIgnoreCase) ||
                x.Equals(enName, StringComparison.OrdinalIgnoreCase));
        }

        private string GetTurkishDayName(DayOfWeek d)
        {
            switch (d)
            {
                case DayOfWeek.Monday: return "Pazartesi";
                case DayOfWeek.Tuesday: return "Salı";
                case DayOfWeek.Wednesday: return "Çarşamba";
                case DayOfWeek.Thursday: return "Perşembe";
                case DayOfWeek.Friday: return "Cuma";
                case DayOfWeek.Saturday: return "Cumartesi";
                case DayOfWeek.Sunday: return "Pazar";
                default: return "Pazartesi";
            }
        }

        private string TimeToTextShort(DateTime start, DateTime now)
        {
            TimeSpan diff = start - now;
            if (diff.TotalMinutes < 1) return "AZ SONRA";

            int mins = (int)Math.Round(diff.TotalMinutes);
            int h = mins / 60;
            int m = mins % 60;

            if (h <= 0) return $"{m} dk";
            if (m == 0) return $"{h} sa";
            return $"{h} sa {m} dk";
        }

        private string TimeToTextLong(DateTime start, DateTime now)
        {
            TimeSpan diff = start - now;
            if (diff.TotalMinutes < 1) return "Birazdan başlayacak";

            int mins = (int)Math.Round(diff.TotalMinutes);
            int h = mins / 60;
            int m = mins % 60;

            if (h <= 0) return $"{m} dk sonra başlayacak";
            if (m == 0) return $"{h} saat sonra başlayacak";
            return $"{h} saat {m} dk sonra başlayacak";
        }

        private class CourseRow
        {
            public int CourseID;
            public string CourseName;
            public string CourseDays;
            public TimeSpan? LessonStartTime;
            public TimeSpan? LessonEndTime;
            public string InstructorName;
        }

        [Serializable]
        private class DayGroup
        {
            public int DayIndex { get; set; }
            public DateTime Date { get; set; }
            public string DayName { get; set; }
            public string DateText { get; set; }
            public int Count { get; set; }
            public List<SessionItem> Sessions { get; set; }
            public bool IsToday { get; set; }
            public string DayChip { get; set; }
        }

        [Serializable]
        private class SessionItem
        {
            public int CourseID { get; set; }
            public string CourseName { get; set; }
            public string InstructorName { get; set; }
            public int ParticipantCount { get; set; }

            public DateTime Date { get; set; }
            public DateTime StartDT { get; set; }
            public DateTime EndDT { get; set; }

            public string TimeText { get; set; }
            public string PillClass { get; set; }
            public string PillText { get; set; }
            public int GroupKey { get; set; }

            public string MatchedStudentsText { get; set; }
            public string DetailUrl { get; set; }

            public bool IsNext { get; set; }
            public string PinClass { get; set; }
        }
    }
}
