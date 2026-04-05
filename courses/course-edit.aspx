<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="course-edit.aspx.cs" Inherits="primeonx_next.course_edit" UnobtrusiveValidationMode="None" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <link href="<%= ResolveUrl("~/assets/css/pages/course-edit.css") %>" rel="stylesheet" type="text/css" />
    <asp:HiddenField ID="hfActiveTab" runat="server" />

    <div class="page-wrapper course-edit-page">
        <div class="page-content-tab">
            <div class="container-fluid">

                <div class="row">
                    <div class="col-sm-12">
                        <div class="page-title-box">
                            <div class="float-end">
                                <ol class="breadcrumb">
                                    <li class="breadcrumb-item"><a href="dashboard.aspx">Ana Sayfa</a></li>
                                    <li class="breadcrumb-item"><a href="course-list.aspx">Kurslar</a></li>
                                    <li class="breadcrumb-item active">Kurs Düzenle</li>
                                </ol>
                            </div>
                            <h4 class="page-title">Kurs Düzenle</h4>
                        </div>
                    </div>
                </div>

                <ul class="nav nav-tabs mb-3" id="courseTabs" role="tablist">
                    <li id="liStudentsTab" runat="server" ClientIDMode="Static" class="nav-item" role="presentation">
                        <button class="nav-link active" id="students-tab" data-bs-toggle="tab"
                            data-bs-target="#studentsTab" type="button" role="tab">
                            Kayıtlı Öğrenciler
                        </button>
                    </li>
                    <li id="liAddStudentTab" runat="server" ClientIDMode="Static" class="nav-item" role="presentation">
                        <button class="nav-link" id="add-student-tab" data-bs-toggle="tab"
                            data-bs-target="#addStudentTab" type="button" role="tab">
                            Öğrenci Ekle / Uzat
                        </button>
                    </li>
                    <li id="liAttendanceTab" runat="server" ClientIDMode="Static" class="nav-item" role="presentation">
                        <button class="nav-link" id="attendance-tab" data-bs-toggle="tab"
                            data-bs-target="#attendanceTab" type="button" role="tab">
                            Devamsızlık & Ders Planı
                        </button>
                    </li>
                    <li id="liEditTab" runat="server" ClientIDMode="Static" class="nav-item" role="presentation">
                        <button class="nav-link" id="edit-tab" data-bs-toggle="tab"
                            data-bs-target="#editTab" type="button" role="tab">
                            Kurs Bilgileri
                        </button>
                    </li>
                </ul>

                <div class="tab-content" id="courseTabsContent">

                    <!-- TAB 1 -->
                    <div id="studentsTab" runat="server" ClientIDMode="Static" class="tab-pane fade show active" role="tabpanel">
                        <div class="row">
                            <div class="col-12">
                                <div class="card soft-card">
                                    <div class="card-header">
                                        <div class="fw-semibold">Kayıtlı Öğrenciler</div>
                                    </div>

                                    <div class="card-body">
                                        <div class="table-responsive">
                                            <table class="table table-striped align-middle">
                                                <thead class="thead-light">
                                                    <tr>
                                                        <th>Avatar</th>
                                                        <th>İsim</th>
                                                        <th>Telefon</th>
                                                        <th class="nowrap">Başlangıç</th>
                                                        <th class="nowrap">Bitiş</th>
                                                        <th class="nowrap">Kalan Gün</th>
                                                        <th class="nowrap">Kalan Ders</th>
                                                        <th class="nowrap">Ödeme</th>
                                                        <th class="nowrap">Ücret</th>
                                                        <th class="nowrap">Kalan Tutar</th>
                                                        <th class="minw-320">İşlem</th>
                                                    </tr>
                                                </thead>

                                                <tbody>
                                                    <asp:Repeater ID="rptEnrolledStudents" runat="server"
                                                        OnItemCommand="rptEnrolledStudents_ItemCommand"
                                                        OnItemDataBound="rptEnrolledStudents_ItemDataBound">
                                                        <ItemTemplate>
                                                            <tr class="row-compact">
                                                                <td>
                                                                    <%# (Eval("ProfilePic") != DBNull.Value && Eval("ProfilePic").ToString() != "")
                                                                        ? "<img src='" + Eval("ProfilePic") + "' class='rounded-circle thumb-sm me-1' />"
                                                                        : "<span class='thumb-sm justify-content-center d-flex align-items-center bg-warning rounded me-2'><i class='fas fa-user text-white'></i></span>" %>
                                                                </td>

                                                                <td class="fw-semibold"><%# Eval("FirstName") %> <%# Eval("Surname") %></td>
                                                                <td class="nowrap"><%# Eval("Phone") %></td>

                                                                <td class="nowrap">
                                                                    <%# Eval("StudentStartDate") == DBNull.Value ? "-" : Convert.ToDateTime(Eval("StudentStartDate")).ToString("dd.MM.yyyy") %>
                                                                </td>

                                                                <td class="nowrap">
                                                                    <%# Eval("EndDate") == DBNull.Value ? "-" : Convert.ToDateTime(Eval("EndDate")).ToString("dd.MM.yyyy") %>
                                                                    <%# Eval("EndWarnHtml") %>
                                                                </td>

                                                                <td class="nowrap"><%# Eval("RemainingDays") %> gün</td>
                                                                <td class="nowrap"><%# Eval("RemainingLessons") %> ders</td>

                                                                <td class="nowrap"><%# Eval("PaymentStatusText") %></td>
                                                                <td class="nowrap"><%# Eval("CourseFee") %> ₺</td>
                                                                <td class="nowrap"><%# Eval("RemainingDebt") %> ₺</td>

                                                                <td class="minw-320">
                                                                    <div class="d-flex gap-2 flex-wrap">

                                                                        <asp:LinkButton ID="btnExtend"
                                                                            runat="server"
                                                                            CssClass="btn btn-outline-primary btn-sm"
                                                                            CommandName="extendStudent"
                                                                            CommandArgument='<%# Eval("CourseStudentID") %>'
                                                                            Visible='<%# (Eval("NeedsExtend") != DBNull.Value && Convert.ToInt32(Eval("NeedsExtend")) == 1) %>'
                                                                            CausesValidation="false"
                                                                            UseSubmitBehavior="false">
                                                                            Kursu Uzat
                                                                        </asp:LinkButton>

                                                                        <asp:LinkButton ID="btnPaymentDetails" runat="server"
                                                                            CommandName="paymentDetails"
                                                                            CommandArgument='<%# Eval("CourseStudentID") %>'
                                                                            CssClass="btn btn-sm btn-primary"
                                                                            CausesValidation="false"
                                                                            UseSubmitBehavior="false">
                                                                            Ödeme Detayı
                                                                        </asp:LinkButton>

                                                                        <asp:LinkButton ID="btnStudentProgress" runat="server"
                                                                            CommandName="studentProgress"
                                                                            CommandArgument='<%# Eval("StudentUserID") %>'
                                                                            CssClass="btn btn-sm btn-info"
                                                                            CausesValidation="false"
                                                                            UseSubmitBehavior="false">
                                                                            Öğrenci Gelişimi
                                                                        </asp:LinkButton>

                                                                        <asp:LinkButton ID="btnRemoveStudent" runat="server"
                                                                            CommandName="removeStudent"
                                                                            CommandArgument='<%# Eval("CourseStudentID") %>'
                                                                            CssClass="btn btn-sm btn-danger"
                                                                            CausesValidation="false"
                                                                            UseSubmitBehavior="false">
                                                                            Kurstan Çıkar
                                                                        </asp:LinkButton>

                                                                    </div>
                                                                </td>
                                                            </tr>
                                                        </ItemTemplate>
                                                    </asp:Repeater>
                                                </tbody>
                                            </table>
                                        </div>

                                        <asp:Label ID="lblNoStudents" runat="server" CssClass="text-muted" Visible="false"
                                            Text="Kursa kayıtlı öğrenci bulunmamaktadır."></asp:Label>

                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>

                    <!-- TAB 2 -->
                    <div id="addStudentTab" runat="server" ClientIDMode="Static" class="tab-pane fade" role="tabpanel">
                        <div class="row">
                            <div class="col-12">
                                <div class="card soft-card">
                                    <div class="card-header d-flex flex-wrap gap-2 align-items-center justify-content-between">
                                        <div class="fw-semibold">Öğrenci Ekle / Uzat</div>

                                        <div class="input-group" style="max-width: 420px;">
                                            <asp:TextBox ID="txtSearchStudent" runat="server"
                                                CssClass="form-control"
                                                Placeholder="Öğrenci adı/soyadı..."
                                                onkeydown="return tab3_search_enter(event);" />

                                            <asp:LinkButton ID="lbSearchStudent" runat="server"
                                                CssClass="btn btn-secondary"
                                                OnClick="btnSearchStudent_Click"
                                                CausesValidation="false"
                                                UseSubmitBehavior="false">
                                                Ara
                                            </asp:LinkButton>
                                        </div>
                                    </div>

                                    <div class="card-body">

                                        <asp:Panel ID="pnlStudentSearch" runat="server" DefaultButton="lbSearchStudent">

                                            <div class="table-responsive">
                                                <table class="table table-striped align-middle">
                                                    <thead class="thead-light">
                                                        <tr>
                                                            <th>Avatar</th>
                                                            <th>Öğrenci</th>
                                                            <th class="nowrap">Email</th>
                                                            <th class="nowrap">Telefon</th>
                                                            <th style="width: 160px;" class="nowrap">Başlangıç</th>
                                                            <th style="width: 160px;" class="nowrap">Bitiş</th>
                                                            <th style="width: 120px;" class="nowrap">Ders</th>
                                                            <th style="width: 280px;">İşlem</th>
                                                        </tr>
                                                    </thead>

                                                    <tbody>
                                                        <asp:Repeater ID="rptAllStudents" runat="server"
                                                            OnItemCommand="rptAllStudents_ItemCommand"
                                                            OnItemDataBound="rptAllStudents_ItemDataBound">
                                                            <ItemTemplate>

                                                                <asp:HiddenField ID="hfIsSuspended" runat="server" Value='<%# Eval("IsSuspended") %>' />
                                                                <asp:HiddenField ID="hfSuspendedCourseStudentID" runat="server" Value='<%# Eval("SuspendedCourseStudentID") %>' />
                                                                <asp:HiddenField ID="hfSuspendedRemainingDebt" runat="server" Value='<%# Eval("SuspendedRemainingDebt") %>' />

                                                                <tr class='<%# Convert.ToInt32(Eval("IsSuspended")) == 1 ? "table-warning" : "" %> row-compact'>
                                                                    <td>
                                                                        <%# (Eval("ProfilePic") != DBNull.Value && Eval("ProfilePic").ToString() != "")
                                                                            ? "<img src='" + Eval("ProfilePic") + "' class='rounded-circle thumb-sm me-1' />"
                                                                            : "<span class='thumb-sm justify-content-center d-flex align-items-center bg-warning rounded me-2'><i class='fas fa-user text-white'></i></span>" %>
                                                                    </td>

                                                                    <td>
                                                                        <div class="d-flex align-items-center gap-2 flex-wrap">
                                                                            <%# Convert.ToInt32(Eval("IsSuspended")) == 1 ? "<span class='badge bg-danger'>ASKIDA</span>" : "<span class='badge bg-success'>UYGUN</span>" %>
                                                                            <span class="fw-semibold"><%# Eval("FirstName") %> <%# Eval("Surname") %></span>
                                                                        </div>

                                                                        <%# (Convert.ToInt32(Eval("IsSuspended")) == 1 && Eval("SuspendedEndDate") != DBNull.Value)
                                                                            ? "<div class='cell-muted mt-1'>Son Bitiş: " + Convert.ToDateTime(Eval("SuspendedEndDate")).ToString("dd.MM.yyyy") + "</div>"
                                                                            : "" %>

                                                                        <%# (Convert.ToInt32(Eval("ShowCompletePayment")) == 1)
                                                                            ? "<div class='cell-muted mt-1 text-danger'>Kalan Ödeme: " + Convert.ToDecimal(Eval("SuspendedRemainingDebt")).ToString("0.00") + "</div>"
                                                                            : "" %>
                                                                    </td>

                                                                    <td class="nowrap"><%# Eval("Email") %></td>
                                                                    <td class="nowrap"><%# Eval("Phone") %></td>

                                                                    <td style="width: 160px;">
                                                                        <asp:TextBox ID="txtStudentStartDate" runat="server"
                                                                            CssClass="form-control form-control-sm"
                                                                            TextMode="Date" />
                                                                    </td>

                                                                    <td style="width: 160px;">
                                                                        <asp:TextBox ID="txtDurationDays" runat="server"
                                                                            CssClass="form-control form-control-sm"
                                                                            TextMode="Date" />
                                                                    </td>

                                                                    <td style="width: 120px;">
                                                                        <asp:TextBox ID="txtDurationTime" runat="server"
                                                                            CssClass="form-control form-control-sm"
                                                                            TextMode="Number" Placeholder="Ders" />
                                                                    </td>

                                                                    <td style="width: 280px;">
                                                                        <div class="d-flex gap-2 flex-wrap">

                                                                            <asp:LinkButton ID="btnCompletePayment" runat="server"
                                                                                Visible='<%# Convert.ToInt32(Eval("ShowCompletePayment")) == 1 %>'
                                                                                CommandName="completePayment"
                                                                                CommandArgument='<%# Eval("UserID") %>'
                                                                                CssClass="btn btn-sm btn-outline-danger"
                                                                                CausesValidation="false"
                                                                                UseSubmitBehavior="false"
                                                                                OnClientClick="if(this.getAttribute('data-clicked')==='1') return false; this.setAttribute('data-clicked','1'); this.classList.add('disabled');">
                                                                                Ödemeyi Tamamla
                                                                            </asp:LinkButton>

                                                                            <asp:LinkButton ID="btnAddStudent" runat="server"
                                                                                CommandName="addStudent"
                                                                                CommandArgument='<%# Eval("UserID") %>'
                                                                                CssClass='<%# Convert.ToInt32(Eval("IsSuspended")) == 1 ? "btn btn-sm btn-danger" : "btn btn-sm btn-primary" %>'
                                                                                CausesValidation="false"
                                                                                UseSubmitBehavior="false"
                                                                                OnClientClick="if(this.getAttribute('data-clicked')==='1') return false; this.setAttribute('data-clicked','1'); this.classList.add('disabled');">
                                                                                <%# Convert.ToInt32(Eval("IsSuspended")) == 1 ? "Kursu Uzat" : "Kursa Ekle" %>
                                                                            </asp:LinkButton>

                                                                        </div>
                                                                    </td>
                                                                </tr>

                                                            </ItemTemplate>
                                                        </asp:Repeater>
                                                    </tbody>
                                                </table>
                                            </div>

                                            <asp:Label ID="lblNoAvailableStudents" runat="server" CssClass="text-muted" Visible="false"
                                                Text="Kayıtlı öğrenci bulunmamaktadır."></asp:Label>

                                        </asp:Panel>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>

                    <script type="text/javascript">
                        function tab3_search_enter(e) {
                            e = e || window.event;
                            var key = e.key || e.keyCode;
                            if (key === 'Enter' || key === 13) {
                                if (e.preventDefault) e.preventDefault();
                                e.returnValue = false;

                                var btn = document.getElementById('<%= lbSearchStudent.ClientID %>');
                                if (btn) btn.click();
                                return false;
                            }
                            return true;
                        }
                    </script>

                    <!-- TAB 3 -->
                    <div id="attendanceTab" runat="server" ClientIDMode="Static" class="tab-pane fade" role="tabpanel">
                        <div class="row">
                            <div class="col-12">
                                <div class="card soft-card">
                                    <div class="card-header d-flex flex-wrap align-items-center justify-content-between gap-2">
                                        <div class="fw-semibold">Devamsızlık</div>
                                        <div class="d-flex gap-2 flex-wrap align-items-center">
                                            <span class="toolbar-chip">Gelmeyen: <span class="fw-semibold">
                                                <asp:Label ID="lblAbsentCountTop" runat="server" Text="0" /></span></span>
                                        </div>
                                    </div>

                                    <div class="card-body">

                                        <div class="d-flex flex-wrap gap-2 align-items-end mb-3">
                                            <div>
                                                <label class="form-label">Tarih</label>
                                                <asp:TextBox ID="txtAttendanceDate" runat="server" CssClass="form-control" TextMode="Date" />
                                            </div>

                                            <div>
                                                <asp:Button ID="btnLoadAttendance" runat="server"
                                                    CssClass="btn btn-secondary"
                                                    Text="Listele"
                                                    OnClick="btnLoadAttendance_Click"
                                                    CausesValidation="false"
                                                    UseSubmitBehavior="false" />
                                            </div>

                                            <div class="ms-auto">
                                                <span class="badge bg-soft-danger text-danger">Gelmeyen:
                                                    <asp:Label ID="lblAbsentCount" runat="server" Text="0" />
                                                </span>
                                            </div>
                                        </div>

                                        <div class="accordion mb-3" id="accSessionOps">

                                            <div class="accordion-item">
                                                <h2 class="accordion-header" id="headingCancel">
                                                    <button class="accordion-button collapsed" type="button" data-bs-toggle="collapse" data-bs-target="#collapseCancel" aria-expanded="false" aria-controls="collapseCancel">
                                                        Ders İptal (çoklu seçim)
                                                    </button>
                                                </h2>
                                                <div id="collapseCancel" class="accordion-collapse collapse" aria-labelledby="headingCancel" data-bs-parent="#accSessionOps">
                                                    <div class="accordion-body">

                                                        <div class="row g-2 align-items-end">
                                                            <div class="col-md-3">
                                                                <label class="form-label">Başlangıç</label>
                                                                <asp:TextBox ID="txtCancelFrom" runat="server" CssClass="form-control" TextMode="Date" />
                                                            </div>
                                                            <div class="col-md-3">
                                                                <label class="form-label">Bitiş</label>
                                                                <asp:TextBox ID="txtCancelTo" runat="server" CssClass="form-control" TextMode="Date" />
                                                            </div>
                                                            <div class="col-md-3">
                                                                <asp:Button ID="btnLoadCancelSessions" runat="server"
                                                                    CssClass="btn btn-outline-secondary w-100"
                                                                    Text="Dersleri Getir"
                                                                    OnClick="btnLoadCancelSessions_Click"
                                                                    CausesValidation="false"
                                                                    UseSubmitBehavior="false" />
                                                            </div>
                                                            <div class="col-md-3 d-flex gap-2">
                                                                <asp:Button ID="btnApplyCancelSelected" runat="server"
                                                                    CssClass="btn btn-outline-danger w-100"
                                                                    Text="İptal Et"
                                                                    OnClick="btnApplyCancelSelected_Click"
                                                                    CausesValidation="false"
                                                                    UseSubmitBehavior="false" />
                                                                <asp:Button ID="btnRevertCancelSelected" runat="server"
                                                                    CssClass="btn btn-outline-success w-100"
                                                                    Text="Geri Al"
                                                                    OnClick="btnRevertCancelSelected_Click"
                                                                    CausesValidation="false"
                                                                    UseSubmitBehavior="false" />
                                                            </div>
                                                        </div>

                                                        <div class="mt-2">
                                                            <asp:Label ID="lblCancelInfo" runat="server" />
                                                        </div>

                                                        <div class="mt-2 border rounded p-2" style="max-height: 260px; overflow: auto;">
                                                            <asp:CheckBoxList ID="cblCancelSessions" runat="server" CssClass="form-check"></asp:CheckBoxList>
                                                        </div>

                                                    </div>
                                                </div>
                                            </div>

                                            <div class="accordion-item">
                                                <h2 class="accordion-header" id="headingMakeup">
                                                    <button class="accordion-button collapsed" type="button" data-bs-toggle="collapse" data-bs-target="#collapseMakeup" aria-expanded="false" aria-controls="collapseMakeup">
                                                        Telafi Dersi (tarih + saat)
                                                    </button>
                                                </h2>
                                                <div id="collapseMakeup" class="accordion-collapse collapse" aria-labelledby="headingMakeup" data-bs-parent="#accSessionOps">
                                                    <div class="accordion-body">

                                                        <div class="row g-2 align-items-end">
                                                            <div class="col-md-3">
                                                                <label class="form-label">Telafi Tarihi</label>
                                                                <asp:TextBox ID="txtMakeupDate" runat="server" CssClass="form-control" TextMode="Date" />
                                                            </div>
                                                            <div class="col-md-3">
                                                                <label class="form-label">Başlangıç Saat</label>
                                                                <asp:TextBox ID="txtMakeupStartTime" runat="server" CssClass="form-control" TextMode="Time" />
                                                            </div>
                                                            <div class="col-md-3">
                                                                <label class="form-label">Bitiş Saat</label>
                                                                <asp:TextBox ID="txtMakeupEndTime" runat="server" CssClass="form-control" TextMode="Time" />
                                                            </div>
                                                            <div class="col-md-3">
                                                                <asp:Button ID="btnAddMakeupSession" runat="server"
                                                                    CssClass="btn btn-outline-primary w-100"
                                                                    Text="Telafi Ekle"
                                                                    OnClick="btnAddMakeupSession_Click"
                                                                    CausesValidation="false"
                                                                    UseSubmitBehavior="false" />
                                                            </div>
                                                        </div>

                                                        <hr class="my-3" />

                                                        <div class="row g-2 align-items-end">
                                                            <div class="col-md-9">
                                                                <label class="form-label">Mevcut Telafi Dersleri</label>
                                                                <asp:DropDownList ID="ddlMakeupSessions" runat="server" CssClass="form-select"></asp:DropDownList>
                                                            </div>

                                                            <div class="col-md-3">
                                                                <asp:Button ID="btnRemoveMakeupSession" runat="server"
                                                                    CssClass="btn btn-outline-danger w-100"
                                                                    Text="Telafiyi Kaldır"
                                                                    OnClick="btnRemoveMakeupSession_Click"
                                                                    CausesValidation="false"
                                                                    UseSubmitBehavior="false" />
                                                            </div>
                                                        </div>

                                                    </div>
                                                </div>
                                            </div>

                                        </div>

                                        <div class="table-responsive">
                                            <table class="table table-striped align-middle">
                                                <thead>
                                                    <tr>
                                                        <th style="width: 60px;">Gelmedi</th>
                                                        <th class="nowrap">Durum</th>
                                                        <th>Öğrenci</th>
                                                        <th class="nowrap">Telefon</th>
                                                        <th class="nowrap">Kursa Kayıt</th>
                                                        <th class="nowrap">Katıldı</th>
                                                        <th class="nowrap">Katılmadı</th>
                                                        <th class="minw-240">Katılmadığı</th>
                                                        <th class="minw-240">Katıldığı</th>
                                                    </tr>
                                                </thead>
                                                <tbody>
                                                    <asp:Repeater ID="rptAttendanceStudents" runat="server" OnItemDataBound="rptAttendanceStudents_ItemDataBound">
                                                        <ItemTemplate>
                                                            <tr class="row-compact">
                                                                <td>
                                                                    <asp:HiddenField ID="hfStudentUserID" runat="server" Value='<%# Eval("StudentUserID") %>' />
                                                                    <asp:HiddenField ID="hfCourseStudentID" runat="server" Value='<%# Eval("CourseStudentID") %>' />
                                                                    <asp:HiddenField ID="hfCanEdit" runat="server" Value='<%# Eval("CanEdit") %>' />

                                                                    <asp:CheckBox ID="chkAbsent" runat="server" CssClass="form-check-input"
                                                                        Checked='<%# Convert.ToInt32(Eval("IsAbsentUi")) == 1 %>' />
                                                                </td>

                                                                <td class="nowrap"><%# Eval("StatusBadgeHtml") %></td>

                                                                <td>
                                                                    <%# (Eval("ProfilePic") != DBNull.Value && Eval("ProfilePic").ToString() != "")
                                                                        ? "<img src='" + Eval("ProfilePic") + "' class='rounded-circle thumb-sm me-2' />"
                                                                        : "<span class='thumb-sm justify-content-center d-inline-flex align-items-center bg-warning rounded me-2'><i class='fas fa-user text-white'></i></span>" %>
                                                                    <span class="fw-semibold"><%# Eval("FirstName") %> <%# Eval("Surname") %></span>
                                                                </td>

                                                                <td class="nowrap"><%# Eval("Phone") %></td>
                                                                <td class="nowrap"><%# Eval("EnrollmentDateText") %></td>
                                                                <td class="nowrap"><%# Eval("AttendedCount") %></td>
                                                                <td class="nowrap"><%# Eval("AbsentCount") %></td>
                                                                <td class="minw-240"><%# Eval("AbsentDatesText") %></td>
                                                                <td class="minw-240"><%# Eval("AttendedDatesText") %></td>
                                                            </tr>
                                                        </ItemTemplate>
                                                    </asp:Repeater>
                                                </tbody>
                                            </table>
                                        </div>

                                        <asp:Label ID="lblNoAttendanceStudents" runat="server"
                                            CssClass="text-muted"
                                            Visible="false"
                                            Text="Bu kurs için aktif öğrenci bulunamadı."></asp:Label>

                                        <div class="mt-3 sticky-actions d-flex flex-wrap gap-2 align-items-center">
                                            <asp:Button ID="btnSaveCourseAttendance" runat="server"
                                                CssClass="btn btn-primary"
                                                Text="Devamsızlığı Kaydet"
                                                OnClick="btnSaveCourseAttendance_Click"
                                                CausesValidation="false"
                                                UseSubmitBehavior="false" />
                                        </div>

                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>

                    <!-- TAB 4 -->
                    <div id="editTab" runat="server" ClientIDMode="Static" class="tab-pane fade" role="tabpanel">
                        <div class="row g-4">

                            <div class="col-12 col-xl-8">
                                <div class="card soft-card h-100" style="border-radius:20px;">
                                    <div class="card-header d-flex align-items-center justify-content-between">
                                        <div>
                                            <div class="fw-semibold">Kurs Bilgileri</div>
                                            <div class="text-muted small">Kursun temel bilgilerini ve açıklamalarını buradan güncelle.</div>
                                        </div>
                                        <div class="d-flex gap-2">
                                            <asp:Button ID="btnUpdateTop" runat="server" CssClass="btn btn-de-primary btn-sm"
                                                Text="Kaydet" OnClick="btnUpdate_Click" />
                                            <asp:Button ID="btnCancelTop" runat="server" CssClass="btn btn-de-danger btn-sm"
                                                Text="Geri" OnClientClick="window.history.back(); return false;" CausesValidation="false" UseSubmitBehavior="false" />
                                        </div>
                                    </div>

                                    <div class="card-body">
                                        <asp:Panel ID="pnlCourseForm" runat="server">

                                            <div class="row g-3">

                                                <div class="col-12">
                                                    <asp:Label ID="lblCourseName" runat="server" Text="Kurs Adı" CssClass="form-label"></asp:Label>
                                                    <asp:TextBox ID="txtCourseName" runat="server" CssClass="form-control" placeholder="Örn: Yüzme Başlangıç - Grup A"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvCourseName" runat="server" ControlToValidate="txtCourseName"
                                                        ErrorMessage="Kurs adı zorunludur." CssClass="text-danger d-block mt-1" Display="Dynamic" />
                                                </div>

                                                <div class="col-12 col-md-6">
                                                    <asp:Label ID="lblStartDate" runat="server" Text="Başlangıç Tarihi" CssClass="form-label"></asp:Label>
                                                    <asp:TextBox ID="txtStartDate" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvStartDate" runat="server" ControlToValidate="txtStartDate"
                                                        ErrorMessage="Başlangıç tarihi zorunludur." CssClass="text-danger d-block mt-1" Display="Dynamic" />
                                                </div>

                                                <div class="col-12 col-md-6">
                                                    <asp:Label ID="lblEndDate" runat="server" Text="Bitiş Tarihi" CssClass="form-label"></asp:Label>
                                                    <asp:TextBox ID="txtEndDate" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvEndDate" runat="server" ControlToValidate="txtEndDate"
                                                        ErrorMessage="Bitiş tarihi zorunludur." CssClass="text-danger d-block mt-1" Display="Dynamic" />
                                                </div>

                                                <div class="col-12">
                                                    <asp:Label ID="lblDescription" runat="server" Text="Açıklama" CssClass="form-label"></asp:Label>
                                                    <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="5"
                                                        placeholder="Kurs ile ilgili notlar..."></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvDescription" runat="server" ControlToValidate="txtDescription"
                                                        ErrorMessage="Açıklama zorunludur." CssClass="text-danger d-block mt-1" Display="Dynamic" />
                                                </div>

                                                <div class="col-12">
                                                    <asp:Label ID="lblCourseGoal" runat="server" Text="Kurs Hedefi" CssClass="form-label"></asp:Label>
                                                    <asp:TextBox ID="txtCourseGoal" runat="server" CssClass="form-control" placeholder="Örn: Suya alışma, temel teknikler..."></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvCourseGoal" runat="server" ControlToValidate="txtCourseGoal"
                                                        ErrorMessage="Kurs hedefi zorunludur." CssClass="text-danger d-block mt-1" Display="Dynamic" />
                                                </div>

                                            </div>

                                        </asp:Panel>
                                    </div>
                                </div>
                            </div>

                            <div class="col-12 col-xl-4">
                                <div class="card soft-card h-100" style="border-radius:20px;">
                                    <div class="card-header">
                                        <div class="fw-semibold">Kurs Özeti</div>
                                        <div class="text-muted small">Düzenleme sırasında hızlı kontrol alanı.</div>
                                    </div>
                                    <div class="card-body">
                                        <div class="d-grid gap-3">

                                            <div class="rounded-4 p-3" style="background:#f8fbff;border:1px solid #e8eef8;">
                                                <div class="text-muted small mb-1">Durum</div>
                                                <div class="fw-bold text-dark">Kurs bilgileri güncellenebilir</div>
                                            </div>

                                            <div class="rounded-4 p-3" style="background:#f8fbff;border:1px solid #e8eef8;">
                                                <div class="text-muted small mb-1">Bilgi</div>
                                                <div class="fw-semibold text-dark">Eğitmen, kapasite ve ücret ayarlarını aşağıdan düzenleyebilirsin.</div>
                                            </div>

                                            <div class="rounded-4 p-3" style="background:#f8fbff;border:1px solid #e8eef8;">
                                                <div class="text-muted small mb-1">İpucu</div>
                                                <div class="fw-semibold text-dark">Gün seçimi ve süre bilgisi kurs planını doğrudan etkiler.</div>
                                            </div>

                                        </div>
                                    </div>
                                </div>
                            </div>

                            <div class="col-12">
                                <div class="card soft-card" style="border-radius:20px;">
                                    <div class="card-header">
                                        <div class="fw-semibold">Program ve Ayarlar</div>
                                        <div class="text-muted small">Eğitmen, seviye, kapasite, ücret ve kurs günleri.</div>
                                    </div>

                                    <div class="card-body">
                                        <div class="row g-3">

                                            <div class="col-12 col-md-6 col-xl-3">
                                                <asp:Label ID="lblInstructor" runat="server" Text="Eğitmen" CssClass="form-label"></asp:Label>
                                                <asp:DropDownList ID="ddlInstructor" runat="server" CssClass="form-select"></asp:DropDownList>
                                                <asp:RequiredFieldValidator ID="rfvInstructor" runat="server" ControlToValidate="ddlInstructor" InitialValue=""
                                                    ErrorMessage="Eğitmen seçmelisiniz." CssClass="text-danger d-block mt-1" Display="Dynamic" />
                                            </div>

                                            <div class="col-12 col-md-6 col-xl-3">
                                                <asp:Label ID="lblLevel" runat="server" Text="Seviye" CssClass="form-label"></asp:Label>
                                                <asp:DropDownList ID="ddlLevel" runat="server" CssClass="form-select">
                                                    <asp:ListItem Text="Seviye Seçiniz" Value=""></asp:ListItem>
                                                    <asp:ListItem Text="Başlangıç" Value="Beginner"></asp:ListItem>
                                                    <asp:ListItem Text="Orta" Value="Intermediate"></asp:ListItem>
                                                    <asp:ListItem Text="İleri" Value="Advanced"></asp:ListItem>
                                                </asp:DropDownList>
                                                <asp:RequiredFieldValidator ID="rfvLevel" runat="server" ControlToValidate="ddlLevel" InitialValue=""
                                                    ErrorMessage="Seviye seçmelisiniz." CssClass="text-danger d-block mt-1" Display="Dynamic" />
                                            </div>

                                            <div class="col-12 col-md-6 col-xl-2">
                                                <asp:Label ID="lblStudentLimit" runat="server" Text="Öğrenci Limiti" CssClass="form-label"></asp:Label>
                                                <asp:TextBox ID="txtStudentLimit" runat="server" CssClass="form-control" placeholder="Örn: 12"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rfvStudentLimit" runat="server" ControlToValidate="txtStudentLimit"
                                                    ErrorMessage="Öğrenci limiti zorunludur." CssClass="text-danger d-block mt-1" Display="Dynamic" />
                                            </div>

                                            <div class="col-12 col-md-6 col-xl-2">
                                                <asp:Label ID="lblFee" runat="server" Text="Ücret" CssClass="form-label"></asp:Label>
                                                <asp:TextBox ID="txtFee" runat="server" CssClass="form-control" placeholder="Örn: 3500"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rfvFee" runat="server" ControlToValidate="txtFee"
                                                    ErrorMessage="Ücret zorunludur." CssClass="text-danger d-block mt-1" Display="Dynamic" />
                                            </div>

                                            <div class="col-12 col-md-6 col-xl-2">
                                                <asp:Label ID="lblDuration" runat="server" Text="Süre" CssClass="form-label"></asp:Label>
                                                <asp:TextBox ID="txtDuration" runat="server" CssClass="form-control" placeholder="Örn: 1 Ay / 12 Ders"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rfvDuration" runat="server" ControlToValidate="txtDuration"
                                                    ErrorMessage="Süre zorunludur." CssClass="text-danger d-block mt-1" Display="Dynamic" />
                                            </div>

                                            <div class="col-12">
                                                <asp:Label ID="lblDays" runat="server" Text="Kurs Günleri" CssClass="form-label"></asp:Label>
                                                <div class="d-flex flex-wrap gap-3 rounded-4 p-3" style="background:#f8fbff;border:1px solid #e8eef8;">
                                                    <div class="form-check m-0">
                                                        <asp:CheckBox ID="chkMonday" runat="server" CssClass="form-check-input" />
                                                        <asp:Label AssociatedControlID="chkMonday" runat="server" CssClass="form-check-label ms-1" Text="Pazartesi"></asp:Label>
                                                    </div>
                                                    <div class="form-check m-0">
                                                        <asp:CheckBox ID="chkTuesday" runat="server" CssClass="form-check-input" />
                                                        <asp:Label AssociatedControlID="chkTuesday" runat="server" CssClass="form-check-label ms-1" Text="Salı"></asp:Label>
                                                    </div>
                                                    <div class="form-check m-0">
                                                        <asp:CheckBox ID="chkWednesday" runat="server" CssClass="form-check-input" />
                                                        <asp:Label AssociatedControlID="chkWednesday" runat="server" CssClass="form-check-label ms-1" Text="Çarşamba"></asp:Label>
                                                    </div>
                                                    <div class="form-check m-0">
                                                        <asp:CheckBox ID="chkThursday" runat="server" CssClass="form-check-input" />
                                                        <asp:Label AssociatedControlID="chkThursday" runat="server" CssClass="form-check-label ms-1" Text="Perşembe"></asp:Label>
                                                    </div>
                                                    <div class="form-check m-0">
                                                        <asp:CheckBox ID="chkFriday" runat="server" CssClass="form-check-input" />
                                                        <asp:Label AssociatedControlID="chkFriday" runat="server" CssClass="form-check-label ms-1" Text="Cuma"></asp:Label>
                                                    </div>
                                                    <div class="form-check m-0">
                                                        <asp:CheckBox ID="chkSaturday" runat="server" CssClass="form-check-input" />
                                                        <asp:Label AssociatedControlID="chkSaturday" runat="server" CssClass="form-check-label ms-1" Text="Cumartesi"></asp:Label>
                                                    </div>
                                                    <div class="form-check m-0">
                                                        <asp:CheckBox ID="chkSunday" runat="server" CssClass="form-check-input" />
                                                        <asp:Label AssociatedControlID="chkSunday" runat="server" CssClass="form-check-label ms-1" Text="Pazar"></asp:Label>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="col-12">
                                                <div class="sticky-actions d-flex gap-2 pt-2">
                                                    <asp:Button ID="btnUpdate" runat="server" CssClass="btn btn-de-primary btn-sm" Text="Kursu Güncelle" OnClick="btnUpdate_Click" />
                                                    <asp:Button ID="btnCancel" runat="server" CssClass="btn btn-de-danger btn-sm" Text="İptal" OnClientClick="window.history.back(); return false;" CausesValidation="false" UseSubmitBehavior="false" />
                                                </div>
                                            </div>

                                        </div>
                                    </div>
                                </div>
                            </div>

                        </div>
                    </div>

                </div>
            </div>
        </div>
    </div>

    <script type="text/javascript">
        document.addEventListener("DOMContentLoaded", function () {
            var courseTabs = document.getElementById('courseTabs');
            var hfActiveTab = document.getElementById('<%= hfActiveTab.ClientID %>');

            if (courseTabs) {
                courseTabs.addEventListener('shown.bs.tab', function (e) {
                    hfActiveTab.value = e.target.id;
                });
            }

            if (hfActiveTab && hfActiveTab.value) {
                var tabTriggerEl = document.getElementById(hfActiveTab.value);
                if (tabTriggerEl) {
                    var tab = new bootstrap.Tab(tabTriggerEl);
                    tab.show();
                }
            }

            try {
                var a = document.getElementById('<%= lblAbsentCount.ClientID %>');
                var b = document.getElementById('<%= lblAbsentCountTop.ClientID %>');
                if (a && b) b.textContent = a.textContent;
            } catch (e) { }
        });
    </script>

    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>

</asp:Content>