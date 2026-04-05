<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="member-expring.aspx.cs" Inherits="primeonx_next.member_expring" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

<link href="<%= ResolveUrl("~/assets/css/pages/member-expiring.css") %>" rel="stylesheet" type="text/css" />
<script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>

<div class="page-wrapper member-expiring-page">
    <div class="page-content-tab">
        <div class="container-fluid">

            <div class="row">
                <div class="col-sm-12">
                    <div class="page-title-box">
                        <div class="float-end">
                            <ol class="breadcrumb">
                                <li class="breadcrumb-item"><a href="#">primeonX</a></li>
                                <li class="breadcrumb-item"><a href="#">Üyeler</a></li>
                                <li class="breadcrumb-item active">Üyelik Bitimi</li>
                            </ol>
                        </div>
                        <h4 class="page-title">Yakında Bitecek Üyelikler</h4>
                    </div>
                </div>
            </div>

            <div class="row">

                <div class="col-md-6 col-lg-3">
                    <div class="card report-card">
                        <div class="card-body">
                            <div class="row d-flex justify-content-center">
                                <div class="col">
                                    <p class="text-dark mb-1 fw-semibold">Yakında Bitecek</p>
                                    <h4 class="my-1"><asp:Label ID="lblWidgetTotal" runat="server" Text="0"></asp:Label></h4>
                                    <p class="mb-0 text-truncate text-muted">
                                        <span class="badge badge-soft-warning">Seçili gün aralığı</span>
                                    </p>
                                </div>
                                <div class="col-auto align-self-center">
                                    <div class="bg-light-alt d-flex justify-content-center align-items-center thumb-md rounded-circle">
                                        <i data-feather="alert-circle" class="align-self-center text-muted icon-sm"></i>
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
                                    <p class="text-dark mb-1 fw-semibold">Acil (0-2 gün)</p>
                                    <h4 class="my-1"><asp:Label ID="lblWidgetUrgent" runat="server" Text="0"></asp:Label></h4>
                                    <p class="mb-0 text-truncate text-muted">
                                        <span class="badge badge-soft-danger">Hemen arayın</span>
                                    </p>
                                </div>
                                <div class="col-auto align-self-center">
                                    <div class="bg-light-alt d-flex justify-content-center align-items-center thumb-md rounded-circle">
                                        <i data-feather="phone-call" class="align-self-center text-muted icon-sm"></i>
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
                                    <p class="text-dark mb-1 fw-semibold">Hatırlatma Gönderilen</p>
                                    <h4 class="my-1"><asp:Label ID="lblWidgetReminded" runat="server" Text="0"></asp:Label></h4>
                                    <p class="mb-0 text-truncate text-muted">
                                        <span class="badge badge-soft-primary">Yenileme Bildirimi</span>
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
                                    <p class="text-dark mb-1 fw-semibold">Okunmayan Bildirim</p>
                                    <h4 class="my-1"><asp:Label ID="lblWidgetUnread" runat="server" Text="0"></asp:Label></h4>
                                    <p class="mb-0 text-truncate text-muted">
                                        <span class="badge badge-soft-warning text-dark">Okunmadı</span>
                                    </p>
                                </div>
                                <div class="col-auto align-self-center">
                                    <div class="bg-light-alt d-flex justify-content-center align-items-center thumb-md rounded-circle">
                                        <i data-feather="mail" class="align-self-center text-muted icon-sm"></i>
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

                                <div class="col-md-2">
                                    <label class="form-label">Gün Aralığı</label>
                                    <asp:DropDownList ID="ddlDays" runat="server" CssClass="form-select">
                                        <asp:ListItem Text="7 Gün" Value="7" />
                                        <asp:ListItem Text="15 Gün" Value="15" />
                                        <asp:ListItem Text="30 Gün" Value="30" />
                                    </asp:DropDownList>
                                </div>

                                <div class="col-md-3">
                                    <label class="form-label">Kurs</label>
                                    <asp:DropDownList ID="ddlCourse" runat="server" CssClass="form-select"></asp:DropDownList>
                                </div>

                                <div class="col-md-3 d-flex gap-2 flex-wrap">
                                    <asp:Button ID="btnFilter" runat="server" CssClass="btn btn-primary" Text="Filtrele" OnClick="btnFilter_Click" />
                                    <asp:Button ID="btnReset" runat="server" CssClass="btn btn-outline-secondary" Text="Sıfırla" OnClick="btnReset_Click" />
                                    <asp:Button ID="btnSendAll" runat="server" CssClass="btn btn-danger"
                                        Text="Tüm Herkese Bildirim Gönder"
                                        OnClick="btnSendAll_Click" />
                                </div>

                            </div>

                            <asp:Panel ID="pnlReadOnlyInfo" runat="server" Visible="false" CssClass="alert alert-warning mt-3 mb-0">
                                Bu sayfada üyelik yenileme hatırlatması gönderme yetkiniz yok. Sadece listeyi görüntüleyebilirsiniz.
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
                                            <th>Durum</th>
                                            <th>Bildirim</th>
                                            <th>Hatırlatma</th>
                                            <th style="width:220px;">İşlem</th>
                                        </tr>
                                    </thead>

                                    <tbody>
                                        <asp:Repeater ID="rptExpiring" runat="server"
                                            OnItemCommand="rptExpiring_ItemCommand"
                                            OnItemDataBound="rptExpiring_ItemDataBound">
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

                                                    <td><%# Eval("StatusBadgeHtml") %></td>
                                                    <td><%# Eval("NotifReadBadgeHtml") %></td>

                                                    <td>
                                                        <div class="bg-white p-2 rounded border">
                                                            <%# Eval("ReminderInfoHtml") %>
                                                        </div>
                                                    </td>

                                                    <td>
                                                        <a href='<%# Eval("DetailUrl") %>' class="me-1" title="Detay">
                                                            <i class="las la-pen text-secondary font-16"></i>
                                                        </a>

                                                        <asp:LinkButton ID="btnReminder" runat="server"
                                                            CommandName="remind"
                                                            CommandArgument='<%# Eval("CourseStudentID") %>'
                                                            CssClass="btn btn-outline-light btn-sm ms-1"
                                                            Text='<%# Eval("ReminderBtnText") %>' />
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
