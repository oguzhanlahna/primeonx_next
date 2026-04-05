<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="course-list.aspx.cs" Inherits="primeonx_admin.course_list" enableEventValidation="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <link href="<%= ResolveUrl("~/assets/css/pages/course-list.css") %>" rel="stylesheet" type="text/css" />

    <div class="page-wrapper course-list-page course-ui">
        <div class="page-content-tab">
            <div class="container-fluid">

                <div class="row">
                    <div class="col-sm-12">
                        <div class="page-title-box">
                            <div class="float-end">
                                <ol class="breadcrumb">
                                    <li class="breadcrumb-item"><a href="#">PrimeOnX</a></li>
                                    <li class="breadcrumb-item"><a href="#">Kurslar</a></li>
                                    <li class="breadcrumb-item active">Kurs Listesi</li>
                                </ol>
                            </div>
                            <h4 class="page-title">Kurs Listesi</h4>
                        </div>
                    </div>
                </div>

                <asp:Panel ID="pnlReadOnlyInfo" runat="server" Visible="false" CssClass="alert alert-warning mb-3">
                    Kursları görüntüleyebilirsiniz ancak işlem yapma yetkiniz yok.
                </asp:Panel>

                <div id="statusTabs" class="mb-3">
                    <ul class="nav nav-pills status-tabs gap-2">
                        <li class="nav-item">
                            <asp:LinkButton ID="lnkActive" runat="server" CssClass="nav-link"
                                CommandName="FilterStatus" CommandArgument="Active" OnCommand="FilterStatus_Command">
                                Aktif Kurslar
                            </asp:LinkButton>
                        </li>
                        <li class="nav-item">
                            <asp:LinkButton ID="lnkCompleted" runat="server" CssClass="nav-link"
                                CommandName="FilterStatus" CommandArgument="Completed" OnCommand="FilterStatus_Command">
                                Pasif Kurslar
                            </asp:LinkButton>
                        </li>
                    </ul>
                </div>

                <div class="row g-3 mb-3">
                    <div class="col-md-6 col-xl-3">
                        <div class="card stat-card">
                            <div class="card-body">
                                <div class="stat-label">Gösterilen Kurs</div>
                                <div class="stat-value"><asp:Label ID="lblCourseCount" runat="server" Text="0"></asp:Label></div>
                            </div>
                        </div>
                    </div>
                    <div class="col-md-6 col-xl-3">
                        <div class="card stat-card">
                            <div class="card-body">
                                <div class="stat-label">Durum</div>
                                <div class="stat-value"><asp:Literal ID="litStatusText" runat="server"></asp:Literal></div>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="card search-card mb-4">
                    <div class="card-body">
                        <div class="row g-3 align-items-end">
                            <div class="col-md-6 col-xl-3">
                                <label class="form-label">Kurs Adı</label>
                                <asp:TextBox ID="txtCourseSearch" runat="server"
                                    CssClass="form-control"
                                    placeholder="Kurs ara"></asp:TextBox>
                            </div>

                            <div class="col-md-6 col-xl-3">
                                <label class="form-label">Öğrenci</label>
                                <asp:TextBox ID="txtStudentSearch" runat="server"
                                    CssClass="form-control"
                                    placeholder="Öğrenci adı soyadı"></asp:TextBox>
                            </div>

                            <div class="col-md-6 col-xl-3">
                                <label class="form-label">Instructor</label>
                                <asp:DropDownList ID="ddlInstructor" runat="server"
                                    CssClass="form-select">
                                </asp:DropDownList>
                            </div>

                            <div class="col-md-6 col-xl-3 d-flex gap-2 flex-wrap">
                                <asp:Button ID="btnFilter" runat="server" CssClass="btn btn-primary"
                                    Text="Filtrele" OnClick="btnFilter_Click" />

                                <asp:Button ID="btnReset" runat="server" CssClass="btn btn-outline-secondary"
                                    Text="Sıfırla" OnClick="btnReset_Click" />

                                <asp:Button ID="btnAddNewCourse" runat="server"
                                    CssClass="btn btn-success"
                                    Text="Yeni Kurs Ekle" OnClick="btnAddNewCourse_Click" />
                            </div>
                        </div>
                    </div>
                </div>

                <asp:Panel ID="pnlCourses" runat="server">
                    <div class="row g-4" id="courseList">
                        <asp:Repeater ID="rptCourses" runat="server" OnItemCommand="rptCourses_ItemCommand" OnItemDataBound="rptCourses_ItemDataBound">
                            <ItemTemplate>
                                <div class="col-md-6 col-xl-4">
                                    <div class="card course-card">
                                        <div class="course-head">
                                            <div class="course-main">
                                                <div class="course-avatar"><%# GetCourseInitials(Eval("CourseName")) %></div>
                                                <div>
                                                    <div class="course-name"><%# Eval("CourseName") %></div>
                                                    <div class="course-sub"><%# Eval("CourseDays") %></div>
                                                </div>
                                            </div>
                                            <div>
                                                <span class='<%# Eval("BadgeClass") %>'><%# Eval("BadgeText") %></span>
                                            </div>
                                        </div>

                                        <div class="course-body">

                                            <div class="info-grid">
                                                <div class="info-box">
                                                    <div class="info-label">Bir Sonraki Ders</div>
                                                    <div class="info-value"><%# Eval("NextLessonText") %></div>
                                                </div>

                                                <div class="info-box">
                                                    <div class="info-label">Derse Kalan</div>
                                                    <div class="info-value">
                                                        <%# string.IsNullOrWhiteSpace(Eval("TimeToNextText")?.ToString()) ? "-" : Eval("TimeToNextText") %>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="meta-list">
                                                <div class="meta-item">
                                                    <div class="label">Instructor</div>
                                                    <div class="value"><%# Eval("InstructorName") %></div>
                                                </div>

                                                <div class="meta-item">
                                                    <div class="label">Katılımcı</div>
                                                    <div class="value">
                                                        <span class="pill pill-info"><%# Eval("ParticipantCount") %></span>
                                                    </div>
                                                </div>

                                                <div class="meta-item">
                                                    <div class="label">Başlangıç / Bitiş</div>
                                                    <div class="value"><%# GetDateRangeText(Eval("StartDate"), Eval("EndDate")) %></div>
                                                </div>
                                            </div>

                                            <div class="student-row">
                                                <div class="student-title">Katılımcılar</div>
                                                <div class="img-group">
                                                    <asp:Literal ID="litStudents" runat="server"
                                                        Text='<%# RenderStudents(Eval("Students")) %>'></asp:Literal>
                                                </div>
                                            </div>

                                            <div class="action-row">
                                                <asp:Button ID="btnEdit" runat="server" Text="Düzenle"
                                                    CssClass="btn btn-sm btn-soft-view"
                                                    CommandName="EditCourse" CommandArgument='<%# Eval("CourseID") %>' />

                                                <asp:Button ID="btnCancelLesson" runat="server" Text="Dersi İptal"
                                                    CssClass="btn btn-sm btn-outline-danger"
                                                    Visible='<%# Eval("Status").ToString() == "Active" %>'
                                                    CommandName="CancelCurrentLesson" CommandArgument='<%# Eval("CourseID") %>' />

                                                <asp:Button ID="btnComplete" runat="server" Text="Pasife Al"
                                                    CssClass="btn btn-sm btn-success"
                                                    Visible='<%# Eval("Status").ToString() == "Active" %>'
                                                    CommandName="CompleteCourse" CommandArgument='<%# Eval("CourseID") %>' />

                                                <asp:Button ID="btnActivate" runat="server" Text="Aktif Yap"
                                                    CssClass="btn btn-sm btn-warning"
                                                    Visible='<%# Eval("Status").ToString() == "Completed" %>'
                                                    CommandName="ActivateCourse" CommandArgument='<%# Eval("CourseID") %>' />
                                            </div>

                                        </div>
                                    </div>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                </asp:Panel>

                <asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="empty-box">
                    <i class="ti ti-search-off"></i>
                    <div><strong>Kurs bulunamadı.</strong></div>
                    <div>Filtreleri değiştirip tekrar deneyin.</div>
                </asp:Panel>

            </div>
        </div>
    </div>

    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>

    <script type="text/javascript">
        function initTooltips() {
            var tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'));
            tooltipTriggerList.forEach(function (el) {
                try { new bootstrap.Tooltip(el); } catch (e) { }
            });
        }

        document.addEventListener("DOMContentLoaded", function () { initTooltips(); });

        if (typeof (Sys) !== "undefined" && Sys.WebForms && Sys.WebForms.PageRequestManager) {
            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(function () { initTooltips(); });
        }
    </script>

</asp:Content>
