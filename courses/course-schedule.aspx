<%@ Page Title="Kurs Takvimi" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="course-schedule.aspx.cs" Inherits="primeonx_next.course_schedule" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <link href="<%= ResolveUrl("~/assets/css/pages/course-schedule.css") %>" rel="stylesheet" type="text/css" />

    <div class="page-wrapper course-schedule-page">
        <div class="page-content-tab">
            <div class="container-fluid cs-page">

                <div class="cs-head">
                    <div class="cs-title-wrap">
                        <h4>Kurs Takvimi</h4>
                        <p>Takvim görünümünden günü seç, liste görünümünden tüm oturumları takip et.</p>
                    </div>
                    <div class="cs-now-badge">
                        <span>Güncel Saat</span>
                        <strong><asp:Label ID="lblNow" runat="server" /></strong>
                    </div>
                </div>

                <asp:Panel ID="pnlReadOnlyInfo" runat="server" Visible="false" CssClass="alert alert-warning mb-3">
                    Bu sayfayı görüntüleyebilirsiniz ancak kurs detayına gitme yetkiniz yok.
                </asp:Panel>

                <asp:Panel ID="pnlNext" runat="server" CssClass="cs-hero" Visible="true">
                    <div class="cs-hero-inner">
                        <div>
                            <div class="cs-kicker">Sıradaki / aktif ders</div>
                            <div class="cs-course-title">
                                <asp:Label ID="lblNextCourse" runat="server" />
                            </div>

                            <div class="cs-hero-meta">
                                <span class='cs-pill <%= NextPillClass %>'><%= NextPillText %></span>
                                <span class="cs-meta-chip">Tarih: <strong><asp:Label ID="lblNextDate" runat="server" /></strong></span>
                                <span class="cs-meta-chip">Saat: <strong><asp:Label ID="lblNextTime" runat="server" /></strong></span>
                                <span class="cs-meta-chip">Eğitmen: <strong><asp:Label ID="lblNextInstructor" runat="server" /></strong></span>
                            </div>

                            <div class="cs-hero-actions">
                                <a id="lnkNextDetail" runat="server" class="cs-btn-main primary">Ders detayını aç</a>
                            </div>
                        </div>

                        <div class="cs-side-card">
                            <div>
                                <div class="cs-side-label">Katılımcı sayısı</div>
                                <div class="cs-side-value"><asp:Label ID="lblNextCount" runat="server" /></div>
                                <div class="cs-side-sub">Yaklaşan ders için hızlı görünüm.</div>
                            </div>
                            <div class="cs-side-sub">
                                Oturum durumu, tarih ve eğitmen bilgisi otomatik güncellenir.
                            </div>
                        </div>
                    </div>
                </asp:Panel>

                <asp:Panel ID="pnlNextEmpty" runat="server" Visible="false" CssClass="cs-empty-card">
                    <div class="cs-empty-title">Yaklaşan ders bulunamadı</div>
                    <div>Seçilen filtrelere göre aktif veya yaklaşan oturum görünmüyor.</div>
                </asp:Panel>

                <div class="cs-filter-card">
                    <div class="cs-filter-head">
                        <div>
                            <div class="cs-filter-title">Filtreler</div>
                            <div class="cs-filter-sub">Arama ve filtre seçeneklerini görmek için açın</div>
                        </div>

                        <button type="button" id="btnToggleFilters" class="cs-icon-btn" aria-label="Filtreleri aç kapat" title="Filtreleri aç kapat">
                            <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round">
                                <polyline points="6 9 12 15 18 9"></polyline>
                            </svg>
                        </button>
                    </div>

                    <div id="filterBody" class="cs-filter-body" style="display: none;">
                        <div class="row g-3">
                            <div class="col-12 col-md-6 col-xl-3">
                                <label class="cs-field-label" for="<%= txtSearch.ClientID %>">Kurs adı</label>
                                <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="Kurs adı ara..." />
                            </div>

                            <div class="col-12 col-md-6 col-xl-3">
                                <label class="cs-field-label" for="<%= txtStudentSearch.ClientID %>">Öğrenci</label>
                                <asp:TextBox ID="txtStudentSearch" runat="server" CssClass="form-control" placeholder="Öğrenci adı ara..." />
                            </div>

                            <div class="col-12 col-md-6 col-xl-3">
                                <label class="cs-field-label" for="<%= ddlInstructor.ClientID %>">Instructor</label>
                                <asp:DropDownList ID="ddlInstructor" runat="server" CssClass="form-control" />
                            </div>

                            <div class="col-12 col-md-6 col-xl-3">
                                <label class="cs-field-label" for="<%= ddlRange.ClientID %>">Aralık</label>
                                <asp:DropDownList ID="ddlRange" runat="server" CssClass="form-control">
                                    <asp:ListItem Value="3">3 Gün</asp:ListItem>
                                    <asp:ListItem Value="7" Selected="True">7 Gün</asp:ListItem>
                                    <asp:ListItem Value="14">14 Gün</asp:ListItem>
                                    <asp:ListItem Value="30">30 Gün</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>

                        <div class="cs-action-row">
                            <asp:Button ID="btnReset" runat="server" Text="Sıfırla" CssClass="btn cs-btn cs-btn-reset" OnClick="btnReset_Click" />
                            <asp:Button ID="btnFilter" runat="server" Text="Filtrele" CssClass="btn btn-primary cs-btn" OnClick="btnFilter_Click" />
                        </div>
                    </div>
                </div>

                <div class="cs-hidden-asp">
                    <asp:Label ID="lblTotalCount" runat="server" Text="0" />
                    <asp:Label ID="lblPageInfo" runat="server" Text="" />
                </div>

                <div class="cs-tabs" role="tablist" aria-label="Kurs takvimi görünümü">
                    <button type="button" class="cs-tab-btn active" data-tab-target="tabCalendar">Takvim</button>
                    <button type="button" class="cs-tab-btn" data-tab-target="tabList">Liste</button>
                </div>

                <asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="cs-empty-card">
                    <div class="cs-empty-title">Kayıt bulunamadı</div>
                    <div>Bu filtrelerle eşleşen ders programı yok.</div>
                </asp:Panel>

                <div id="tabCalendar" class="cs-tab-pane active">
                    <div class="row g-3">
                        <div class="col-12 col-xl-8">
                            <div class="cs-calendar-card">
                                <div class="cs-calendar-head">
                                    <div class="cs-calendar-title" id="calendarMonthLabel">Takvim</div>
                                    <div class="cs-calendar-nav">
                                        <button type="button" id="btnPrevMonth" class="cs-icon-btn" aria-label="Önceki ay" title="Önceki ay">
                                            <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round">
                                                <polyline points="15 18 9 12 15 6"></polyline>
                                            </svg>
                                        </button>
                                        <button type="button" id="btnNextMonth" class="cs-icon-btn" aria-label="Sonraki ay" title="Sonraki ay">
                                            <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round">
                                                <polyline points="9 18 15 12 9 6"></polyline>
                                            </svg>
                                        </button>
                                    </div>
                                </div>

                                <div class="cs-calendar-grid" id="calendarWeekdays">
                                    <div class="cs-weekday">Pzt</div>
                                    <div class="cs-weekday">Sal</div>
                                    <div class="cs-weekday">Çar</div>
                                    <div class="cs-weekday">Per</div>
                                    <div class="cs-weekday">Cum</div>
                                    <div class="cs-weekday">Cmt</div>
                                    <div class="cs-weekday">Paz</div>
                                </div>

                                <div class="cs-calendar-grid" id="calendarGrid"></div>
                            </div>
                        </div>

                        <div class="col-12 col-xl-4">
                            <div class="cs-calendar-info">
                                <h6 id="calendarInfoTitle">Gün detayı</h6>
                                <div id="calendarInfoBody" class="cs-calendar-empty">Takvimden bir gün seç. O güne ait dersler burada görünsün.</div>
                            </div>
                        </div>
                    </div>
                </div>

                <div id="tabList" class="cs-tab-pane">
                    <div class="cs-days-wrap">
                        <asp:Repeater ID="rptDays" runat="server" OnItemDataBound="rptDays_ItemDataBound">
                            <ItemTemplate>
                                <div class="cs-day-card">
                                    <div class="cs-day-top">
                                        <div class="cs-day-title">
                                            <span class="cs-day-name"><%# Eval("DayChip") %></span>
                                            <%# (bool)Eval("IsToday") ? "<span class='cs-today-chip'>Bugün</span>" : "" %>
                                        </div>
                                        <span class="cs-count-chip"><%# Eval("Count") %> oturum</span>
                                    </div>

                                    <div class="cs-day-body">
                                        <asp:Repeater ID="rptSessions" runat="server" OnItemDataBound="rptSessions_ItemDataBound">
                                            <ItemTemplate>
                                                <div class="cs-session">
                                                    <div class="cs-session-grid">
                                                        <div class="cs-session-left">
                                                            <div class="cs-session-top">
                                                                <span class='cs-pin <%# Eval("PinClass") %>'></span>
                                                                <div class="cs-session-title"><%# Eval("CourseName") %></div>
                                                            </div>

                                                            <div class="cs-session-time"><%# Eval("TimeText") %></div>

                                                            <div class="cs-mini-meta">
                                                                <span class="cs-mini-chip">Instructor: <%# Eval("InstructorName") %></span>
                                                                <span class="cs-mini-chip">Katılımcı: <%# Eval("ParticipantCount") %></span>
                                                            </div>

                                                            <asp:PlaceHolder ID="phMatchedStudents" runat="server" Visible='<%# !string.IsNullOrWhiteSpace(Convert.ToString(Eval("MatchedStudentsText"))) %>'>
                                                                <div class="cs-match">
                                                                    Eşleşen öğrenci: <%# Eval("MatchedStudentsText") %>
                                                                </div>
                                                            </asp:PlaceHolder>

                                                            <div class="cs-hidden-source js-session-source"
                                                                 data-date='<%# Eval("Date", "{0:yyyy-MM-dd}") %>'
                                                                 data-course='<%# Server.HtmlEncode(Convert.ToString(Eval("CourseName"))) %>'
                                                                 data-time='<%# Server.HtmlEncode(Convert.ToString(Eval("TimeText"))) %>'
                                                                 data-instructor='<%# Server.HtmlEncode(Convert.ToString(Eval("InstructorName"))) %>'
                                                                 data-count='<%# Eval("ParticipantCount") %>'
                                                                 data-pill='<%# Eval("PillClass") %>'
                                                                 data-pilltext='<%# Server.HtmlEncode(Convert.ToString(Eval("PillText"))) %>'
                                                                 data-detail='<%# Eval("DetailUrl") %>'></div>
                                                        </div>

                                                        <div class="cs-session-right">
                                                            <span class='cs-pill <%# Eval("PillClass") %>'><%# Eval("PillText") %></span>
                                                            <asp:HyperLink ID="lnkDetail" runat="server" CssClass="cs-btn-detail" Text="Detaya Git" />
                                                        </div>
                                                    </div>
                                                </div>
                                            </ItemTemplate>
                                        </asp:Repeater>

                                        <asp:Panel ID="pnlNoSess" runat="server" Visible="false" CssClass="cs-empty-day">
                                            Bu gün için oturum bulunmuyor.
                                        </asp:Panel>
                                    </div>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                </div>

            </div>
        </div>
    </div>

    <script>
        (function () {

            var filterBtn = document.getElementById('btnToggleFilters');
            var filterBody = document.getElementById('filterBody');

            if (filterBtn && filterBody) {
                filterBody.style.display = "none";
                filterBtn.classList.remove("is-open");

                filterBtn.addEventListener("click", function () {
                    if (filterBody.style.display === "none") {
                        filterBody.style.display = "block";
                        filterBtn.classList.add("is-open");
                    } else {
                        filterBody.style.display = "none";
                        filterBtn.classList.remove("is-open");
                    }
                });
            }

            var tabButtons = document.querySelectorAll('.cs-tab-btn');
            var tabPanes = document.querySelectorAll('.cs-tab-pane');

            function openTab(targetId) {
                tabButtons.forEach(function (btn) {
                    btn.classList.toggle('active', btn.getAttribute('data-tab-target') === targetId);
                });

                tabPanes.forEach(function (pane) {
                    pane.classList.toggle('active', pane.id === targetId);
                });
            }

            tabButtons.forEach(function (btn) {
                btn.addEventListener('click', function () {
                    openTab(btn.getAttribute('data-tab-target'));
                });
            });

            if (tabButtons.length > 0) {
                openTab(tabButtons[0].getAttribute('data-tab-target'));
            }

            var sourceNodes = document.querySelectorAll('.js-session-source');
            var sessionsByDate = {};
            var today = new Date();
            var selectedDateKey = null;
            var viewYear = today.getFullYear();
            var viewMonth = today.getMonth();

            sourceNodes.forEach(function (node) {
                var dateKey = node.getAttribute('data-date');
                if (!dateKey) return;

                if (!sessionsByDate[dateKey]) sessionsByDate[dateKey] = [];
                sessionsByDate[dateKey].push({
                    course: node.getAttribute('data-course') || '',
                    time: node.getAttribute('data-time') || '',
                    instructor: node.getAttribute('data-instructor') || '',
                    count: node.getAttribute('data-count') || '0',
                    pill: node.getAttribute('data-pill') || 'pill-up',
                    pillText: node.getAttribute('data-pilltext') || '',
                    detail: node.getAttribute('data-detail') || '#'
                });
            });

            var sessionKeys = Object.keys(sessionsByDate).sort();
            if (sessionKeys.length > 0) {
                var first = sessionKeys[0].split('-');
                if (first.length === 3) {
                    viewYear = parseInt(first[0], 10);
                    viewMonth = parseInt(first[1], 10) - 1;
                    selectedDateKey = sessionKeys[0];
                }
            }

            var monthLabel = document.getElementById('calendarMonthLabel');
            var calendarGrid = document.getElementById('calendarGrid');
            var infoTitle = document.getElementById('calendarInfoTitle');
            var infoBody = document.getElementById('calendarInfoBody');
            var btnPrevMonth = document.getElementById('btnPrevMonth');
            var btnNextMonth = document.getElementById('btnNextMonth');

            function toKey(dateObj) {
                var y = dateObj.getFullYear();
                var m = String(dateObj.getMonth() + 1).padStart(2, '0');
                var d = String(dateObj.getDate()).padStart(2, '0');
                return y + '-' + m + '-' + d;
            }

            function prettyDate(dateKey) {
                var parts = dateKey.split('-');
                if (parts.length !== 3) return dateKey;
                var dt = new Date(parseInt(parts[0], 10), parseInt(parts[1], 10) - 1, parseInt(parts[2], 10));
                return dt.toLocaleDateString('tr-TR', { weekday: 'long', day: '2-digit', month: 'long', year: 'numeric' });
            }

            function dotColorClass(pill) {
                if (pill === 'pill-now') return 'pin-live';
                if (pill === 'pill-next') return 'pin-next';
                if (pill === 'pill-past') return 'pin-past';
                return 'pin-wait';
            }

            function renderInfo(dateKey) {
                if (!infoTitle || !infoBody) return;

                if (!dateKey) {
                    infoTitle.textContent = 'Gün detayı';
                    infoBody.className = 'cs-calendar-empty';
                    infoBody.innerHTML = 'Takvimden bir gün seç. O güne ait dersler burada görünsün.';
                    return;
                }

                var list = sessionsByDate[dateKey] || [];
                infoTitle.textContent = prettyDate(dateKey);

                if (list.length === 0) {
                    infoBody.className = 'cs-calendar-empty';
                    infoBody.innerHTML = 'Bu gün için ders bulunmuyor.';
                    return;
                }

                var html = '<div class="cs-calendar-session-list">';
                list.forEach(function (s) {
                    html += '<div class="cs-calendar-session">';
                    html += '<div class="cs-calendar-session-top">';
                    html += '<div class="cs-calendar-session-title">' + escapeHtml(s.course) + '</div>';
                    html += '<span class="cs-pill ' + escapeAttr(s.pill) + '">' + escapeHtml(s.pillText) + '</span>';
                    html += '</div>';
                    html += '<div class="cs-calendar-session-meta">Saat: ' + escapeHtml(s.time) + '</div>';
                    html += '<div class="cs-calendar-session-meta">Instructor: ' + escapeHtml(s.instructor) + '</div>';
                    html += '<div class="cs-calendar-session-meta">Katılımcı: ' + escapeHtml(s.count) + '</div>';
                    html += '<div style="margin-top:10px;"><a class="cs-btn-detail" href="' + escapeAttr(s.detail) + '">Detaya Git</a></div>';
                    html += '</div>';
                });
                html += '</div>';

                infoBody.className = '';
                infoBody.innerHTML = html;
            }

            function renderCalendar() {
                if (!calendarGrid || !monthLabel) return;

                var firstDay = new Date(viewYear, viewMonth, 1);
                var lastDay = new Date(viewYear, viewMonth + 1, 0);
                var startOffset = (firstDay.getDay() + 6) % 7;
                var totalCells = Math.ceil((startOffset + lastDay.getDate()) / 7) * 7;

                monthLabel.textContent = firstDay.toLocaleDateString('tr-TR', { month: 'long', year: 'numeric' });
                calendarGrid.innerHTML = '';

                for (var i = 0; i < totalCells; i++) {
                    var cellDate = new Date(viewYear, viewMonth, 1 - startOffset + i);
                    var key = toKey(cellDate);
                    var inCurrentMonth = cellDate.getMonth() === viewMonth;
                    var items = sessionsByDate[key] || [];
                    var isToday = key === toKey(today);
                    var isSelected = key === selectedDateKey;

                    var cell = document.createElement('button');
                    cell.type = 'button';
                    cell.className = 'cs-day' + (inCurrentMonth ? '' : ' is-other') + (isToday ? ' is-today' : '') + (isSelected ? ' is-selected' : '');
                    cell.setAttribute('data-date', key);

                    var dots = '';
                    for (var d = 0; d < items.length && d < 4; d++) {
                        dots += '<span class="cs-dot ' + dotColorClass(items[d].pill) + '"></span>';
                    }

                    cell.innerHTML =
                        '<div class="cs-day-num">' + cellDate.getDate() + '</div>' +
                        '<div class="cs-day-count">' + (items.length > 0 ? items.length + ' ders' : '&nbsp;') + '</div>' +
                        '<div class="cs-day-dots">' + dots + '</div>';

                    cell.addEventListener('click', function () {
                        selectedDateKey = this.getAttribute('data-date');
                        renderCalendar();
                        renderInfo(selectedDateKey);
                    });

                    calendarGrid.appendChild(cell);
                }

                if (selectedDateKey) {
                    var selected = selectedDateKey.split('-');
                    if (selected.length === 3) {
                        var selectedMonth = parseInt(selected[1], 10) - 1;
                        var selectedYear = parseInt(selected[0], 10);
                        if (selectedMonth !== viewMonth || selectedYear !== viewYear) {
                            selectedDateKey = null;
                            renderInfo(null);
                        } else {
                            renderInfo(selectedDateKey);
                        }
                    }
                } else {
                    renderInfo(null);
                }
            }

            function escapeHtml(text) {
                return String(text || '')
                    .replace(/&/g, '&amp;')
                    .replace(/</g, '&lt;')
                    .replace(/>/g, '&gt;')
                    .replace(/"/g, '&quot;')
                    .replace(/'/g, '&#39;');
            }

            function escapeAttr(text) {
                return escapeHtml(text);
            }

            if (btnPrevMonth) {
                btnPrevMonth.addEventListener('click', function () {
                    viewMonth--;
                    if (viewMonth < 0) {
                        viewMonth = 11;
                        viewYear--;
                    }
                    renderCalendar();
                });
            }

            if (btnNextMonth) {
                btnNextMonth.addEventListener('click', function () {
                    viewMonth++;
                    if (viewMonth > 11) {
                        viewMonth = 0;
                        viewYear++;
                    }
                    renderCalendar();
                });
            }

            renderCalendar();

        })();
    </script>

</asp:Content>
