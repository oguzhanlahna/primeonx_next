<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="member-unpaid.aspx.cs" Inherits="primeonx_next.member_unpaid" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

<link href="<%= ResolveUrl("~/assets/css/pages/member-unpaid.css") %>" rel="stylesheet" type="text/css" />
<script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>

<div class="page-wrapper member-unpaid-page">
    <div class="page-content-tab">
        <div class="container-fluid">

            <div class="row">
                <div class="col-sm-12">
                    <div class="page-title-box">
                        <div class="float-end">
                            <ol class="breadcrumb">
                                <li class="breadcrumb-item"><a href="#">primeonX</a></li>
                                <li class="breadcrumb-item"><a href="#">Finans</a></li>
                                <li class="breadcrumb-item active">Ödeme Yapmayanlar</li>
                            </ol>
                        </div>
                        <h4 class="page-title">Ödemesi Tamamlanmamış Üyeler</h4>
                    </div>
                </div>
            </div>

            <div class="row">

                <div class="col-md-6 col-lg-3">
                    <div class="card report-card">
                        <div class="card-body">
                            <div class="row d-flex justify-content-center">
                                <div class="col">
                                    <p class="text-dark mb-1 fw-semibold">Ödeme Eksik (Toplam)</p>
                                    <h4 class="my-1"><asp:Label ID="lblWidgetUnpaid" runat="server" Text="0"></asp:Label></h4>
                                    <p class="mb-0 text-truncate text-muted">
                                        <span class="badge badge-soft-warning">Aktif/Askıda + borç var</span>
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
                                    <p class="text-dark mb-1 fw-semibold">Süresi Geçen</p>
                                    <h4 class="my-1"><asp:Label ID="lblWidgetExpired" runat="server" Text="0"></asp:Label></h4>
                                    <p class="mb-0 text-truncate text-muted">
                                        <span class="badge badge-soft-danger">Bitiş Tarihi &lt; Bugün</span>
                                    </p>
                                </div>
                                <div class="col-auto align-self-center">
                                    <div class="bg-light-alt d-flex justify-content-center align-items-center thumb-md rounded-circle">
                                        <i data-feather="clock" class="align-self-center text-muted icon-sm"></i>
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
                                    <p class="text-dark mb-1 fw-semibold">Toplam Kalan Tutar</p>
                                    <h4 class="my-1"><asp:Label ID="lblWidgetDebt" runat="server" Text="₺0"></asp:Label></h4>
                                    <p class="mb-0 text-truncate text-muted">
                                        <span class="badge badge-soft-success">Kalan borç toplamı</span>
                                    </p>
                                </div>
                                <div class="col-auto align-self-center">
                                    <div class="bg-light-alt d-flex justify-content-center align-items-center thumb-md rounded-circle">
                                        <i data-feather="credit-card" class="align-self-center text-muted icon-sm"></i>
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
                                    <p class="text-dark mb-1 fw-semibold">Bugün Hatırlatma</p>
                                    <h4 class="my-1"><asp:Label ID="lblWidgetReminderToday" runat="server" Text="0"></asp:Label></h4>
                                    <p class="mb-0 text-truncate text-muted">
                                        <span class="badge badge-soft-primary">Ödeme Bildirimi</span>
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

            </div>

            <div class="row">
                <div class="col-12">
                    <div class="card">
                        <div class="card-body">

                            <div class="row g-2 align-items-end">
                                <div class="col-md-4">
                                    <label class="form-label">Ara (Ad Soyad / Telefon)</label>
                                    <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="Örn: Ali / 0555..."></asp:TextBox>
                                </div>

                                <div class="col-md-4">
                                    <label class="form-label">Kurs</label>
                                    <asp:DropDownList ID="ddlCourse" runat="server" CssClass="form-select"></asp:DropDownList>
                                </div>

                                <div class="col-md-4 d-flex gap-2 flex-wrap">
                                    <asp:Button ID="btnFilter" runat="server" CssClass="btn btn-primary" Text="Filtrele" OnClick="btnFilter_Click" />
                                    <asp:Button ID="btnReset" runat="server" CssClass="btn btn-outline-secondary" Text="Filtre Sıfırla" OnClick="btnReset_Click" />
                                    <asp:Button ID="btnSendAll" runat="server" CssClass="btn btn-danger"
                                        Text="Tüm Herkese Bildirim Gönder"
                                        OnClick="btnSendAll_Click" />
                                </div>
                            </div>

                            <asp:Panel ID="pnlReadOnlyInfo" runat="server" Visible="false" CssClass="alert alert-warning mt-3 mb-0">
                                Bu sayfada ödeme hatırlatma ve mail gönderme yetkiniz yok. Sadece listeyi görüntüleyebilirsiniz.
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
                                <table class="table table-bordered table-hover align-middle">
                                    <thead class="table-light">
                                        <tr>
                                            <th style="width:60px;">Avatar</th>
                                            <th>Üye</th>
                                            <th>Telefon</th>
                                            <th>Kurs</th>
                                            <th>Üyelik Bitiş</th>
                                            <th>Kalan Gün</th>
                                            <th>Kalan Tutar</th>
                                            <th>Bildirim</th>
                                            <th>Hatırlatma</th>
                                            <th style="width:260px;">İşlem</th>
                                        </tr>
                                    </thead>

                                    <tbody>
                                        <asp:Repeater ID="rptUnpaidList" runat="server"
                                            OnItemCommand="rptUnpaidList_ItemCommand"
                                            OnItemDataBound="rptUnpaidList_ItemDataBound">
                                            <ItemTemplate>
                                                <tr class='<%# Eval("RowCss") %>'>

                                                    <td>
                                                        <%# (Eval("ProfilePic") != DBNull.Value && Eval("ProfilePic").ToString() != "")
                                                            ? "<img src='" + Eval("ProfilePic") + "' class='rounded-circle thumb-sm me-1' />"
                                                            : "<span class='thumb-sm justify-content-center d-flex align-items-center bg-warning rounded me-2'><i class='fas fa-user text-white'></i></span>" %>
                                                    </td>

                                                    <td>
                                                        <a href='<%# Eval("DetailUrl") %>' class="fw-semibold text-dark">
                                                            <%# Eval("FullName") %>
                                                        </a>
                                                        <div class="text-muted font-13">ID: <%# Eval("UserID") %></div>
                                                        <div class="mt-1"><%# Eval("StatusBadgeHtml") %></div>
                                                    </td>

                                                    <td><%# Eval("Phone") %></td>
                                                    <td><%# Eval("CourseName") %></td>

                                                    <td>
                                                        <%# Eval("EndDateText") %>
                                                        <%# Eval("EndWarnHtml") %>
                                                    </td>

                                                    <td>
                                                        <span class="badge badge-soft-primary"><%# Eval("DaysLeftText") %></span>
                                                    </td>

                                                    <td>
                                                        <span class="fw-semibold"><%# Eval("RemainingText") %></span>
                                                        <div class="text-muted font-13">
                                                            <span class="badge badge-soft-warning">Ödeme Eksik</span>
                                                        </div>
                                                    </td>

                                                    <td><%# Eval("NotifReadBadgeHtml") %></td>

                                                    <td style="min-width:300px;">
                                                        <div class="uc-rembox">
                                                            <div class="uc-remtitle mb-1">Hatırlatma</div>
                                                            <div class="uc-remtext"><%# Eval("ReminderInfoHtml") %></div>

                                                            <hr class="my-2" />

                                                            <div class="uc-remtitle mb-1">Mail</div>
                                                            <div class="uc-remtext"><%# Eval("MailInfoHtml") %></div>
                                                        </div>
                                                    </td>

                                                    <td style="min-width:260px;">
                                                        <div class="uc-actions">
                                                            <a href='<%# Eval("DetailUrl") %>' class="btn btn-outline-primary btn-sm" title="Detay">Detay</a>

                                                            <asp:LinkButton ID="btnReminder" runat="server"
                                                                CommandName="remind"
                                                                CommandArgument='<%# Eval("CourseStudentID") %>'
                                                                CssClass="btn btn-outline-secondary btn-sm"
                                                                Text='<%# Eval("ReminderBtnText") %>' />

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

                                                        <div class="uc-hint">
                                                            <%# Eval("EmailHintHtml") %>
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
