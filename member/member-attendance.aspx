<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="member-attendance.aspx.cs" Inherits="primeonx_next.member_attendance" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

<link href="<%= ResolveUrl("~/assets/css/pages/member-attendance.css") %>" rel="stylesheet" type="text/css" />
<script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>

<div class="page-wrapper member-attendance-page">
    <div class="page-content-tab">
        <div class="container-fluid">

            <div class="row">
                <div class="col-sm-12">
                    <div class="page-title-box">
                        <div class="float-end">
                            <ol class="breadcrumb">
                                <li class="breadcrumb-item"><a href="#">primeonX</a></li>
                                <li class="breadcrumb-item"><a href="#">Raporlar</a></li>
                                <li class="breadcrumb-item active">Devamsızlık</li>
                            </ol>
                        </div>
                        <h4 class="page-title">Devamsızlık Takip</h4>
                    </div>
                </div>
            </div>

            <div class="row" id="pnlWidgets" runat="server">
                <div class="col-md-6 col-lg-3">
                    <div class="card report-card">
                        <div class="card-body">
                            <div class="row d-flex justify-content-center">
                                <div class="col">
                                    <p class="text-dark mb-1 fw-semibold">Listelenen Üye</p>
                                    <h4 class="my-1">
                                        <asp:Label ID="lblWTotal" runat="server" Text="0"></asp:Label>
                                    </h4>
                                    <p class="mb-0 text-truncate text-muted">
                                        <span class="badge badge-soft-primary">Filtreye göre</span>
                                    </p>
                                </div>
                                <div class="col-auto align-self-center">
                                    <div class="bg-light-alt d-flex justify-content-center align-items-center thumb-md rounded-circle">
                                        <i data-feather="users" class="align-self-center text-muted icon-sm"></i>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="col-md-6 col-lg-3">
                    <div class="card report-card">
                        <div class="card-body">
                            <div class="row d-flex justify-content-center">
                                <div class="col">
                                    <p class="text-dark mb-1 fw-semibold">Toplam Devamsızlık</p>
                                    <h4 class="my-1">
                                        <asp:Label ID="lblWAbsentTotal" runat="server" Text="0"></asp:Label>
                                    </h4>
                                    <p class="mb-0 text-truncate text-muted">
                                        <span class="badge badge-soft-warning">Seçili aralık</span>
                                    </p>
                                </div>
                                <div class="col-auto align-self-center">
                                    <div class="bg-light-alt d-flex justify-content-center align-items-center thumb-md rounded-circle">
                                        <i data-feather="alert-triangle" class="align-self-center text-muted icon-sm"></i>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="col-md-6 col-lg-3">
                    <div class="card report-card">
                        <div class="card-body">
                            <div class="row d-flex justify-content-center">
                                <div class="col">
                                    <p class="text-dark mb-1 fw-semibold">Alarm (2+ Devamsız)</p>
                                    <h4 class="my-1">
                                        <asp:Label ID="lblWAlarm2" runat="server" Text="0"></asp:Label>
                                    </h4>
                                    <p class="mb-0 text-truncate text-muted">
                                        <span class="badge badge-soft-danger">Dikkat</span>
                                    </p>
                                </div>
                                <div class="col-auto align-self-center">
                                    <div class="bg-light-alt d-flex justify-content-center align-items-center thumb-md rounded-circle">
                                        <i data-feather="bell" class="align-self-center text-muted icon-sm"></i>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="col-md-6 col-lg-3">
                    <div class="card report-card">
                        <div class="card-body">
                            <div class="row d-flex justify-content-center">
                                <div class="col">
                                    <p class="text-dark mb-1 fw-semibold">Kritik (3+ Devamsız)</p>
                                    <h4 class="my-1">
                                        <asp:Label ID="lblWAlarm3" runat="server" Text="0"></asp:Label>
                                    </h4>
                                    <p class="mb-0 text-truncate text-muted">
                                        <span class="badge badge-soft-dark">Öncelikli</span>
                                    </p>
                                </div>
                                <div class="col-auto align-self-center">
                                    <div class="bg-light-alt d-flex justify-content-center align-items-center thumb-md rounded-circle">
                                        <i data-feather="shield" class="align-self-center text-muted icon-sm"></i>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <div class="row">
                <div class="col-12">
                    <div class="card">
                        <div class="card-body">

                            <div class="row g-2 align-items-end">
                                <div class="col-md-3">
                                    <label class="form-label">Ara (Ad Soyad / Telefon)</label>
                                    <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="Örn: Ali / 0555..."></asp:TextBox>
                                </div>

                                <div class="col-md-2">
                                    <label class="form-label">Kurs</label>
                                    <asp:DropDownList ID="ddlCourse" runat="server" CssClass="form-select"></asp:DropDownList>
                                </div>

                                <div class="col-md-2">
                                    <label class="form-label">Başlangıç</label>
                                    <asp:TextBox ID="txtFrom" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                                </div>

                                <div class="col-md-2">
                                    <label class="form-label">Bitiş</label>
                                    <asp:TextBox ID="txtTo" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                                </div>

                                <div class="col-md-3 d-flex gap-2">
                                    <asp:Button ID="btnFilter" runat="server" CssClass="btn btn-primary" Text="Filtrele" OnClick="btnFilter_Click" />
                                    <asp:Button ID="btnReset" runat="server" CssClass="btn btn-outline-secondary" Text="Sıfırla" OnClick="btnReset_Click" />
                                </div>
                            </div>

                            <div class="mt-3 d-flex justify-content-between flex-wrap gap-2">
                                <div class="text-muted">
                                    <small>
                                        Sıralama: <span class="fw-semibold">Kritik (3+)</span> → <span class="fw-semibold">Alarm (2+)</span> → Devamsız sayısı → Üyelik bitişe yakın
                                    </small>
                                </div>

                                <div>
                                    <asp:LinkButton ID="btnSendAll" runat="server" CssClass="btn btn-outline-danger btn-sm"
                                        OnClick="btnSendAll_Click">
                                        <i class="mdi mdi-bell-ring-outline me-1"></i> Tüm Listeye Hatırlatma Gönder
                                    </asp:LinkButton>
                                </div>
                            </div>

                            <asp:Panel ID="pnlReadOnlyInfo" runat="server" Visible="false" CssClass="alert alert-warning mt-3 mb-0">
                                Bu sayfada bildirim ve mail gönderme yetkiniz yok. Sadece listeyi görüntüleyebilirsiniz.
                            </asp:Panel>

                        </div>
                    </div>
                </div>
            </div>

            <div class="row">
                <div class="col-12">
                    <div class="card">
                        <div class="card-body">

                            <div class="d-flex justify-content-between align-items-center mb-2">
                                <div>
                                    <span class="badge badge-soft-danger">
                                        Toplam: <asp:Label ID="lblTotalCount" runat="server" Text="0"></asp:Label>
                                    </span>
                                </div>
                                <div class="text-muted">
                                    <asp:Label ID="lblPageInfo" runat="server" Text=""></asp:Label>
                                </div>
                            </div>

                            <asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="alert alert-light border">
                                Kayıt bulunamadı.
                            </asp:Panel>

                            <div class="table-responsive">
                                <table class="table table-hover align-middle">
                                    <thead class="table-light">
                                        <tr>
                                            <th>Üye</th>
                                            <th>Kurs</th>
                                            <th>Üyelik</th>
                                            <th class="text-center">Kalan Ders</th>
                                            <th class="text-center">Katıldı</th>
                                            <th class="text-center">Katılmadı</th>
                                            <th>Son Yoklama</th>
                                            <th>Hatırlatma</th>
                                            <th class="text-end">İşlem</th>
                                        </tr>
                                    </thead>

                                    <tbody>
                                        <asp:Repeater ID="rptAbsentList" runat="server"
                                            OnItemCommand="rptAbsentList_ItemCommand"
                                            OnItemDataBound="rptAbsentList_ItemDataBound">

                                            <ItemTemplate>
                                                <tr class='<%# Eval("RowCss") %>'>

                                                    <td class="member-cell" style="min-width:260px;">
                                                        <%# (Eval("ProfilePic") != DBNull.Value && Eval("ProfilePic").ToString() != "")
                                                            ? "<img src='" + Eval("ProfilePic") + "' class='rounded-circle thumb-sm me-2' />"
                                                            : "<span class='thumb-sm justify-content-center d-inline-flex align-items-center bg-warning rounded-circle me-2'><i class='fas fa-user text-white'></i></span>" %>

                                                        <div class="d-inline-block align-middle">
                                                            <a href='<%# Eval("DetailUrl") %>' class="fw-semibold text-dark">
                                                                <%# Eval("FullName") %>
                                                            </a>
                                                            <div class="text-muted small">
                                                                <%# Eval("Phone") %>
                                                                <span class="mx-1">•</span>
                                                                ID: <%# Eval("UserID") %>
                                                                <%# Eval("AlarmBadgeHtml") %>
                                                                <%# Eval("EndWarnHtml") %>
                                                            </div>
                                                        </div>
                                                    </td>

                                                    <td style="min-width:160px;">
                                                        <div class="fw-semibold"><%# Eval("CourseName") %></div>
                                                        <div class="text-muted small"><%# Eval("CourseDaysShort") %></div>
                                                    </td>

                                                    <td style="min-width:180px;">
                                                        <div class="text-muted small">Bitiş</div>
                                                        <div class="fw-semibold"><%# Eval("EndDateText") %></div>
                                                        <div class="text-muted small">Kalan: <%# Eval("DaysLeftText") %> gün</div>
                                                    </td>

                                                    <td class="text-center">
                                                        <span class="badge badge-soft-primary"><%# Eval("RemainingLessonsText") %></span>
                                                    </td>

                                                    <td class="text-center">
                                                        <span class="badge badge-soft-success"><%# Eval("AttendedCount") %></span>
                                                    </td>

                                                    <td class="text-center">
                                                        <span class="badge badge-soft-danger"><%# Eval("AbsentCount") %></span>
                                                        <div class="text-muted small mt-1" style="max-width:180px; white-space:normal;">
                                                            <%# Eval("AbsentDatesText") %>
                                                        </div>
                                                    </td>

                                                    <td style="min-width:170px;">
                                                        <div class="text-muted small">Son</div>
                                                        <div class="fw-semibold"><%# Eval("LastAttendanceText") %></div>
                                                        <div class="text-muted small">By: <%# Eval("LastAttendanceBy") %></div>
                                                    </td>

                                                    <td class="reminder-cell">
                                                        <div class="rem-box bg-light">
                                                            <div class="rem-title mb-1">Hatırlatma Durumu</div>
                                                            <div class="rem-kv">
                                                                Hatırlatma Adet:
                                                                <span class="val"><%# Eval("ReminderCount") %></span>
                                                                <span class="mx-1">•</span>
                                                                Son:
                                                                <span class="val"><%# Eval("LastReminderText") %></span>
                                                            </div>

                                                            <div class="rem-kv mt-1">
                                                                Mail:
                                                                <span class="val"><%# Eval("MailCount") %></span>
                                                                <span class="mx-1">•</span>
                                                                Son:
                                                                <span class="val"><%# Eval("LastMailText") %></span>
                                                            </div>

                                                            <div class="hint-line">
                                                                <%# Eval("EmailHintHtml") %>
                                                            </div>
                                                        </div>
                                                    </td>

                                                    <td class="text-end" style="min-width:240px;">
                                                        <div class="act-box text-start">
                                                            <div class="rem-title mb-2">İşlemler</div>

                                                            <div class="act-grid">
                                                                <asp:LinkButton ID="btnWarn" runat="server"
                                                                    CommandName="warn"
                                                                    CommandArgument='<%# Eval("CourseStudentID") %>'
                                                                    CssClass="btn btn-outline-primary btn-sm"
                                                                    Text='<%# Eval("WarnBtnText") %>' />

                                                                <asp:LinkButton ID="btnResend" runat="server"
                                                                    CommandName="rewarn"
                                                                    CommandArgument='<%# Eval("CourseStudentID") %>'
                                                                    CssClass="btn btn-outline-secondary btn-sm"
                                                                    Visible='<%# Convert.ToBoolean(Eval("ResendVisible")) %>'
                                                                    Text="Tekrar Hatırlat" />

                                                                <asp:LinkButton ID="btnMail" runat="server"
                                                                    CommandName="mail"
                                                                    CommandArgument='<%# Eval("CourseStudentID") %>'
                                                                    CssClass="btn btn-outline-info btn-sm"
                                                                    Text='<%# Eval("MailBtnText") %>' />

                                                                <asp:LinkButton ID="btnMailResend" runat="server"
                                                                    CommandName="remail"
                                                                    CommandArgument='<%# Eval("CourseStudentID") %>'
                                                                    CssClass="btn btn-outline-secondary btn-sm"
                                                                    Visible='<%# Convert.ToBoolean(Eval("MailResendVisible")) %>'
                                                                    Text="Tekrar Gönder" />
                                                            </div>
                                                        </div>
                                                    </td>

                                                </tr>
                                            </ItemTemplate>

                                        </asp:Repeater>
                                    </tbody>
                                </table>
                            </div>

                            <div class="row">
                                <div class="col"></div>
                                <div class="col-auto">
                                    <nav aria-label="...">
                                        <ul class="pagination pagination-sm mb-0">
                                            <li class="page-item">
                                                <asp:LinkButton ID="lnkPrev" runat="server" CssClass="page-link" OnClick="lnkPrev_Click">Previous</asp:LinkButton>
                                            </li>
                                            <li class="page-item active">
                                                <a class="page-link" href="javascript:void(0);">
                                                    <asp:Label ID="lblCurrentPage" runat="server" Text="1"></asp:Label>
                                                </a>
                                            </li>
                                            <li class="page-item">
                                                <asp:LinkButton ID="lnkNext" runat="server" CssClass="page-link" OnClick="lnkNext_Click">Next</asp:LinkButton>
                                            </li>
                                        </ul>
                                    </nav>
                                </div>
                            </div>

                        </div>
                    </div>
                </div>
            </div>

        </div>
    </div>
</div>

</asp:Content>