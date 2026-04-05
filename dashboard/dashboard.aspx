<%@ Page Title="Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="dashboard.aspx.cs" Inherits="primeonx_next.dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    
    <link href="<%= ResolveUrl("~/assets/css/pages/dashboard.css") %>" rel="stylesheet" type="text/css" />
<div class="page-wrapper dashboard-page">
        <div class="page-content-tab">
            <div class="container-fluid">

                <!-- Page-Title -->
                <div class="row">
                    <div class="col-sm-12">
                        <div class="page-title-box">
                            <div class="float-end">
                                <ol class="breadcrumb">
                                    <li class="breadcrumb-item"><a href="https://primeonx.online/">primeonX</a></li>
                                    <li class="breadcrumb-item active">Gösterge Paneli</li>
                                </ol>
                            </div>
                            <h4 class="page-title">Gösterge Paneli</h4>
                        </div>
                    </div>
                </div>

                <!-- ========================= -->
                <!--  WIDGETS (GÜNLÜK)         -->
                <!-- ========================= -->
                <div class="row justify-content-center">

                    <!-- 1) Kullanıcı (Aktif / Pasif) -->
                    <div class="col-md-6 col-lg-3">
                        <div class="card report-card">
                            <div class="card-body">
                                <div class="row d-flex justify-content-center">
                                    <div class="col">
                                        <p class="text-dark mb-1 fw-semibold">Kullanıcı</p>
                                        <h4 class="my-1">
                                            <asp:Label ID="lblUsersActive" runat="server" Text="0"></asp:Label>
                                            <span class="text-muted">/</span>
                                            <asp:Label ID="lblUsersPassive" runat="server" Text="0"></asp:Label>
                                        </h4>
                                        <p class="mb-0 text-truncate text-muted">
                                            <span class="badge badge-soft-success">Aktif</span>
                                            <span class="mx-1">-</span>
                                            <span class="badge badge-soft-danger">Pasif</span>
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

                    <!-- 2) Bugün kayıt -->
                    <div class="col-md-6 col-lg-3">
                        <div class="card report-card">
                            <div class="card-body">
                                <div class="row d-flex justify-content-center">
                                    <div class="col">
                                        <p class="text-dark mb-1 fw-semibold">Kayıtlar</p>
                                        <h4 class="my-1">
                                            <asp:Label ID="lblTodayRegistrations" runat="server" Text="0"></asp:Label>
                                        </h4>
                                        <p class="mb-0 text-truncate text-muted">
                                            <span class="badge badge-soft-primary">Bugün kayıt</span>
                                        </p>
                                    </div>
                                    <div class="col-auto align-self-center">
                                        <div class="bg-light-alt d-flex justify-content-center align-items-center thumb-md rounded-circle">
                                            <i data-feather="user-plus" class="align-self-center text-muted icon-sm"></i>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>

                    <!-- 3) Bugün alınan ödeme sayısı -->
                    <div class="col-md-6 col-lg-3">
                        <div class="card report-card">
                            <div class="card-body">
                                <div class="row d-flex justify-content-center">
                                    <div class="col">
                                        <p class="text-dark mb-1 fw-semibold">Ödemeler</p>
                                        <h4 class="my-1">
                                            <asp:Label ID="lblTodayPaymentCount" runat="server" Text="0"></asp:Label>
                                        </h4>
                                        <p class="mb-0 text-truncate text-muted">
                                            <span class="badge badge-soft-success">Bugün alınan ödeme</span>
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

                    <!-- 4) Bugün Kasa (Profit) -->
                    <div class="col-md-6 col-lg-3">
                        <div class="card report-card">
                            <div class="card-body">
                                <div class="row d-flex justify-content-center">
                                    <div class="col">
                                        <p class="text-dark mb-1 fw-semibold">Bugün Kasa (Net)</p>
                                        <h4 class="my-1">
                                            <asp:Label ID="lblTodayProfit" runat="server" Text="₺0,00"></asp:Label>
                                        </h4>
                                        <p class="mb-0 text-truncate text-muted">
                                            <span class="text-success">+<asp:Label ID="lblTodayIncome" runat="server" Text="₺0,00"></asp:Label></span>
                                            &nbsp; / &nbsp;
                                            <span class="text-danger">-<asp:Label ID="lblTodayExpense" runat="server" Text="₺0,00"></asp:Label></span>
                                        </p>
                                    </div>
                                    <div class="col-auto align-self-center">
                                        <div class="bg-light-alt d-flex justify-content-center align-items-center thumb-md rounded-circle">
                                            <span class="align-self-center text-muted icon-sm fw-bold">₺</span>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>

                </div><!--end row-->

                <!-- ========================= -->
                <!--  AYLIK ÖZET (3 WIDGET)    -->
                <!-- ========================= -->
                <div class="row justify-content-center">
                    <div class="col-md-6 col-lg-4">
                        <div class="card report-card">
                            <div class="card-body">
                                <div class="row">
                                    <div class="col">
                                        <p class="text-dark mb-1 fw-semibold">Bu Ay Gelir</p>
                                        <h4 class="my-1">
                                            <asp:Label ID="lblMonthIncome" runat="server" Text="₺0,00"></asp:Label>
                                        </h4>
                                        <p class="mb-0 text-truncate text-muted">
                                            <span class="badge badge-soft-success">Toplam</span>
                                        </p>
                                    </div>
                                    <div class="col-auto align-self-center">
                                        <div class="bg-light-alt d-flex justify-content-center align-items-center thumb-md rounded-circle">
                                            <i data-feather="trending-up" class="align-self-center text-muted icon-sm"></i>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="col-md-6 col-lg-4">
                        <div class="card report-card">
                            <div class="card-body">
                                <div class="row">
                                    <div class="col">
                                        <p class="text-dark mb-1 fw-semibold">Bu Ay Gider</p>
                                        <h4 class="my-1">
                                            <asp:Label ID="lblMonthExpense" runat="server" Text="₺0,00"></asp:Label>
                                        </h4>
                                        <p class="mb-0 text-truncate text-muted">
                                            <span class="badge badge-soft-danger">Toplam</span>
                                        </p>
                                    </div>
                                    <div class="col-auto align-self-center">
                                        <div class="bg-light-alt d-flex justify-content-center align-items-center thumb-md rounded-circle">
                                            <i data-feather="trending-down" class="align-self-center text-muted icon-sm"></i>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="col-md-12 col-lg-4">
                        <div class="card report-card">
                            <div class="card-body">
                                <div class="row">
                                    <div class="col">
                                        <p class="text-dark mb-1 fw-semibold">Bu Ay Net</p>
                                        <h4 class="my-1">
                                            <asp:Label ID="lblMonthProfit" runat="server" Text="₺0,00"></asp:Label>
                                        </h4>
                                        <p class="mb-0 text-truncate text-muted">
                                            <span class="badge badge-soft-primary">Gelir - Gider</span>
                                        </p>
                                    </div>
                                    <div class="col-auto align-self-center">
                                        <div class="bg-light-alt d-flex justify-content-center align-items-center thumb-md rounded-circle">
                                            <i data-feather="bar-chart-2" class="align-self-center text-muted icon-sm"></i>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div><!--end row-->

                <!-- ========================= -->
                <!--  HIZLI BÖLÜM (2 KART)     -->
                <!-- ========================= -->
                <div class="row">

                    <!-- Son Ödemeler -->
                    <div class="col-lg-6">
                        <div class="card">
                            <div class="card-header">
                                <div class="row align-items-center">
                                    <div class="col">
                                        <h4 class="card-title mb-0">Son Ödemeler</h4>
                                    </div>
                                    <div class="col-auto">
                                        <a href="accounting-report.aspx" class="btn btn-sm btn-soft-primary">Rapor</a>
                                    </div>
                                </div>
                            </div>
                            <div class="card-body">
                                <div class="table-responsive">
                                    <asp:Repeater ID="rptRecentPayments" runat="server">
                                        <HeaderTemplate>
                                            <table class="table mb-0">
                                                <thead class="thead-light">
                                                    <tr>
                                                        <th class="border-top-0">Kullanıcı</th>
                                                        <th class="border-top-0">Tarih</th>
                                                        <th class="border-top-0">Tutar</th>
                                                        <th class="border-top-0 text-end">İşlem</th>
                                                    </tr>
                                                </thead>
                                                <tbody>
                                        </HeaderTemplate>

                                        <ItemTemplate>
                                            <tr>
                                                <td>
                                                    <div class="media">
                                                        <div class="media-body align-self-center">
                                                            <h6 class="m-0"><%# Eval("FullName") %></h6>
                                                            <a class="font-12 text-primary" href="<%# Eval("DetailUrl") %>">ID: <%# Eval("UserId") %></a>
                                                        </div>
                                                    </div>
                                                </td>
                                                <td><%# Eval("PaymentDateText") %></td>
                                                <td><span class="badge badge-soft-success"><%# Eval("AmountText") %></span></td>
                                                <td class="text-end">
                                                    <a href="<%# Eval("DetailUrl") %>" class="btn btn-sm btn-soft-primary">Detay</a>
                                                </td>
                                            </tr>
                                        </ItemTemplate>

                                        <FooterTemplate>
                                                </tbody>
                                            </table>
                                        </FooterTemplate>
                                    </asp:Repeater>

                                    <asp:Panel ID="pnlRecentPaymentsEmpty" runat="server" Visible="false" CssClass="text-center text-muted py-4">
                                        Kayıt bulunamadı.
                                    </asp:Panel>
                                </div>
                            </div>
                        </div>
                    </div>

                    <!-- Son Bildirimler -->
                    <div class="col-lg-6">
                        <div class="card">
                            <div class="card-header">
                                <div class="row align-items-center">
                                    <div class="col">
                                        <h4 class="card-title mb-0">Son Bildirimler</h4>
                                    </div>
                                    <div class="col-auto">
                                        <a href="notification-center.aspx" class="btn btn-sm btn-soft-primary">Bildirim Merkezi</a>
                                    </div>
                                </div>
                            </div>
                            <div class="card-body">
                                <div class="table-responsive">
                                    <asp:Repeater ID="rptRecentNotifications" runat="server">
                                        <HeaderTemplate>
                                            <table class="table mb-0">
                                                <thead class="thead-light">
                                                    <tr>
                                                        <th class="border-top-0">Başlık</th>
                                                        <th class="border-top-0">Kanal</th>
                                                        <th class="border-top-0">Tarih</th>
                                                        <th class="border-top-0">Kullanıcı</th>
                                                    </tr>
                                                </thead>
                                                <tbody>
                                        </HeaderTemplate>

                                        <ItemTemplate>
                                            <tr>
                                                <td>
                                                    <div class="d-flex flex-column">
                                                        <span class="fw-semibold"><%# Eval("Title") %></span>
                                                        <span class="font-12 text-muted">ID: <%# Eval("NotificationID") %></span>
                                                    </div>
                                                </td>
                                                <td><%# Eval("ChannelBadges") %></td>
                                                <td><%# Eval("CreatedAtText") %></td>
                                                <td><%# Eval("FullName") %></td>
                                            </tr>
                                        </ItemTemplate>

                                        <FooterTemplate>
                                                </tbody>
                                            </table>
                                        </FooterTemplate>
                                    </asp:Repeater>

                                    <asp:Panel ID="pnlRecentNotificationsEmpty" runat="server" Visible="false" CssClass="text-center text-muted py-4">
                                        Kayıt bulunamadı.
                                    </asp:Panel>
                                </div>
                            </div>
                        </div>
                    </div>

                </div><!--end row-->

                <!-- ========================= -->
                <!--  LİSTELER (SIRALI)        -->
                <!-- ========================= -->

                <div class="row">

                    <!-- 1) Ödemesi Tamamlanmamış Kullanıcılar -->
                    <div class="col-lg-6">
                        <div class="card">
                            <div class="card-header">
                                <div class="row align-items-center">
                                    <div class="col">
                                        <a href="unpaid-users.aspx" class="text-decoration-none">
                                            <h4 class="card-title mb-0">Ödemesi Tamamlanmamış Kullanıcılar</h4>
                                        </a>
                                    </div>
                                    <div class="col-auto d-flex align-items-center">
                                        <a href="/member/member-unpaid.aspx" class="btn btn-sm btn-soft-primary me-2">Tümü</a>
                                        <span class="badge badge-soft-danger">
                                            <asp:Label ID="lblUnpaidUsersCount" runat="server" Text="0"></asp:Label>
                                        </span>
                                    </div>
                                </div>
                            </div>

                            <div class="card-body">
                                <div class="table-responsive">
                                    <asp:Repeater ID="rptUnpaidUsers" runat="server">
                                        <HeaderTemplate>
                                            <table class="table mb-0">
                                                <thead class="thead-light">
                                                    <tr>
                                                        <th class="border-top-0">Kullanıcı</th>
                                                        <th class="border-top-0">Telefon</th>
                                                        <th class="border-top-0">Tutar</th>
                                                        <th class="border-top-0">Durum</th>
                                                        <th class="border-top-0 text-end">İşlem</th>
                                                    </tr>
                                                </thead>
                                                <tbody>
                                        </HeaderTemplate>

                                        <ItemTemplate>
                                            <tr>
                                                <td>
                                                    <div class="media">
                                                        <div class="media-body align-self-center">
                                                            <h6 class="m-0"><%# Eval("FullName") %></h6>
                                                            <a class="font-12 text-primary" href="<%# Eval("DetailUrl") %>">ID: <%# Eval("UserId") %></a>
                                                        </div>
                                                    </div>
                                                </td>
                                                <td><%# Eval("Phone") %></td>
                                                <td><%# Eval("AmountText") %></td>
                                                <td><span class="badge badge-soft-danger px-2">Ödeme Bekliyor</span></td>
                                                <td class="text-end">
                                                    <a href="<%# Eval("DetailUrl") %>" class="btn btn-sm btn-soft-primary">Detay</a>
                                                </td>
                                            </tr>
                                        </ItemTemplate>

                                        <FooterTemplate>
                                                </tbody>
                                            </table>
                                        </FooterTemplate>
                                    </asp:Repeater>

                                    <asp:Panel ID="pnlUnpaidEmpty" runat="server" Visible="false" CssClass="text-center text-muted py-4">
                                        Kayıt bulunamadı.
                                    </asp:Panel>

                                    <!-- Paging -->
                                    <asp:Panel ID="pnlUnpaidPager" runat="server" CssClass="d-flex justify-content-between align-items-center mt-3" Visible="false">
                                        <div class="d-flex align-items-center gap-2">
                                            <asp:LinkButton ID="lnkUnpaidPrev" runat="server" CssClass="btn btn-sm btn-soft-secondary"
                                                OnClick="lnkUnpaidPrev_Click">
                                                ‹
                                            </asp:LinkButton>

                                            <asp:Label ID="lblUnpaidPageInfo" runat="server" CssClass="text-muted"></asp:Label>

                                            <asp:LinkButton ID="lnkUnpaidNext" runat="server" CssClass="btn btn-sm btn-soft-secondary"
                                                OnClick="lnkUnpaidNext_Click">
                                                ›
                                            </asp:LinkButton>
                                        </div>

                                        <a href="/~member/member-expring.aspx" class="btn btn-sm btn-soft-primary">Listeye Git</a>
                                    </asp:Panel>
                                </div>
                            </div>
                        </div>
                    </div>

                    <!-- 2) Derse Katılmayan Kullanıcılar -->
                    <div class="col-lg-6">
                        <div class="card">
                            <div class="card-header">
                                <div class="row align-items-center">
                                    <div class="col">
                                        <a href="absent-users.aspx" class="text-decoration-none">
                                            <h4 class="card-title mb-0">Derse Katılmayan Kullanıcılar</h4>
                                        </a>
                                    </div>
                                    <div class="col-auto d-flex align-items-center">
                                        <a href="/member/member-attendance.aspx" class="btn btn-sm btn-soft-primary me-2">Tümü</a>
                                        <span class="badge badge-soft-warning">
                                            <asp:Label ID="lblNoCourseUsersCount" runat="server" Text="0"></asp:Label>
                                        </span>
                                    </div>
                                </div>
                            </div>

                            <div class="card-body">
                                <div class="table-responsive">
                                    <asp:Repeater ID="rptNoCourseUsers" runat="server" OnItemCommand="rptNoCourseUsers_ItemCommand">
                                        <HeaderTemplate>
                                            <table class="table mb-0">
                                                <thead class="thead-light">
                                                    <tr>
                                                        <th class="border-top-0">Kullanıcı</th>
                                                        <th class="border-top-0">Gelinmeyen Tarih</th>
                                                        <th class="border-top-0">Durum</th>
                                                        <th class="border-top-0 text-end">İşlem</th>
                                                    </tr>
                                                </thead>
                                                <tbody>
                                        </HeaderTemplate>

                                        <ItemTemplate>
                                            <tr>
                                                <td>
                                                    <div class="media">
                                                        <div class="media-body align-self-center">
                                                            <h6 class="m-0"><%# Eval("FullName") %></h6>
                                                            <a class="font-12 text-primary" href="<%# Eval("DetailUrl") %>">ID: <%# Eval("UserId") %></a>
                                                        </div>
                                                    </div>
                                                </td>
                                                <td><%# Eval("AbsentDateText") %></td>
                                                <td><span class="badge badge-soft-warning px-2">Katılmadı</span></td>
                                                <td class="text-end">
<asp:LinkButton ID="btnSendWarning"
        runat="server"
        CommandName="sendWarning"
        CommandArgument='<%# Eval("AttendanceID") %>'
        CssClass='<%# (bool)Eval("HasNotification") ? "btn btn-sm btn-soft-secondary" : "btn btn-sm btn-soft-danger" %>'>
    <%# Eval("WarningBtnText") %>
    </asp:LinkButton>

    <asp:LinkButton ID="btnResendWarning"
        runat="server"
        Visible='<%# (bool)Eval("ResendBtnVisible") %>'
        CommandName="resendWarning"
        CommandArgument='<%# Eval("AttendanceID") %>'
        CssClass="btn btn-sm btn-soft-danger ms-1">
    Tekrar Uyarı
    </asp:LinkButton>
                                                </td>
                                            </tr>
                                        </ItemTemplate>

                                        <FooterTemplate>
                                                </tbody>
                                            </table>
                                        </FooterTemplate>
                                    </asp:Repeater>

                                    <asp:Panel ID="pnlNoCourseEmpty" runat="server" Visible="false" CssClass="text-center text-muted py-4">
                                        Kayıt bulunamadı.
                                    </asp:Panel>

                                    <!-- Paging -->
                                    <asp:Panel ID="pnlAbsentPager" runat="server" CssClass="d-flex justify-content-between align-items-center mt-3" Visible="false">
                                        <div class="d-flex align-items-center gap-2">
                                            <asp:LinkButton ID="lnkAbsentPrev" runat="server" CssClass="btn btn-sm btn-soft-secondary"
                                                OnClick="lnkAbsentPrev_Click">
                                                ‹
                                            </asp:LinkButton>

                                            <asp:Label ID="lblAbsentPageInfo" runat="server" CssClass="text-muted"></asp:Label>

                                            <asp:LinkButton ID="lnkAbsentNext" runat="server" CssClass="btn btn-sm btn-soft-secondary"
                                                OnClick="lnkAbsentNext_Click">
                                                ›
                                            </asp:LinkButton>
                                        </div>

                                        <a href="/member/member-attendance.aspx" class="btn btn-sm btn-soft-primary">Listeye Git</a>
                                    </asp:Panel>
                                </div>
                            </div>
                        </div>
                    </div>

                </div><!--end row-->

                <!-- ================================================== -->
                <!--  EK BÖLÜM 1: Kurs bitimine 7 gün kalan üyeler       -->
                <!-- ================================================== -->
                <div class="row">

                    <div class="col-lg-4">
                        <div class="card">
                            <div class="card-header">
                                <div class="row align-items-center">
                                    <div class="col">
                                        <h4 class="card-title">Kurs Bitimine 7 Gün Kalan Üyeler</h4>
                                    </div>
                                    <div class="col-auto">
                                        <span class="badge badge-soft-warning">
                                            <asp:Label ID="lblExpiringMembersCount" runat="server" Text="0"></asp:Label>
                                        </span>
                                    </div>
                                </div>
                            </div>

                            <div class="card-body dash-info-carousel">
                                <div id="carouselExpiringMembers" class="carousel slide" data-bs-ride="carousel">
                                    <div class="carousel-inner">

                                        <asp:Repeater ID="rptExpiringMembersCarousel" runat="server" OnItemCommand="rptExpiringMembersCarousel_ItemCommand">
                                            <ItemTemplate>
                                                <div class='carousel-item <%# Container.ItemIndex == 0 ? "active" : "" %>'>
                                                    <div class="row">
                                                        <div class="col-12 align-self-center">

                                                            <h6 class="mt-0 text-start"><%# Eval("CourseName") %></h6>

                                                            <div class="media mt-3">
                                                                <img src='<%# Eval("PhotoUrl") %>' alt="" height="70" class="rounded-circle" />
                                                                <div class="media-body align-self-center ms-3">
                                                                    <h5 class="mt-0 mb-1 font-15"><%# Eval("FullName") %></h5>
                                                                    <p class="text-muted mb-0">
                                                                        <span class="me-2 text-secondary"><%# Eval("PackageName") %></span>
                                                                        Bitiş: <%# Eval("EndDateText") %> (Kalan: <%# Eval("DaysLeft") %> gün)
                                                                    </p>
                                                                    <ul class="list-inline mb-0">
                                                                        <li class="list-inline-item m-0">
                                                                            <small class="text-muted">Telefon: <%# Eval("Phone") %></small>
                                                                        </li>
                                                                    </ul>
                                                                </div>
                                                            </div>

                                                            <hr class="hr-dashed">

                                                            <div class="p-2 bg-light">
                                                                <div class="media">
                                                                    <h3><%# Eval("RemainingLessonCount") %></h3>
                                                                    <div class="media-body align-self-center ms-3">
                                                                        <p class="mb-0 font-weight-semibold text-uppercase text-dark-alt">Kalan Ders</p>
                                                                        <p class="mb-0 text-muted">Toplam: <%# Eval("TotalLessonCount") %> ders</p>
                                                                    </div>
                                                                </div>
                                                            </div>

                                                            <div class="d-flex justify-content-end mt-3">
<asp:LinkButton ID="btnRenewal"
    runat="server"
    CommandName="sendRenewalReminder"
    CommandArgument='<%# Eval("CourseStudentID") %>'
    CssClass='<%# (bool)Eval("HasRenewalNotification") ? "btn btn-sm btn-soft-secondary" : "btn btn-sm btn-soft-warning" %>'>
    <%# Eval("RenewalBtnText") %>
</asp:LinkButton>
                                                            </div>

                                                        </div>
                                                    </div>
                                                </div>
                                            </ItemTemplate>
                                        </asp:Repeater>

                                    </div>

                                    <button class="carousel-control-prev" type="button" data-bs-target="#carouselExpiringMembers" data-bs-slide="prev">
                                        <span class="carousel-control-prev-icon" aria-hidden="true"></span>
                                        <span class="visually-hidden">Previous</span>
                                    </button>
                                    <button class="carousel-control-next" type="button" data-bs-target="#carouselExpiringMembers" data-bs-slide="next">
                                        <span class="carousel-control-next-icon" aria-hidden="true"></span>
                                        <span class="visually-hidden">Next</span>
                                    </button>
                                </div>

                                <asp:Panel ID="pnlExpiringMembersEmpty" runat="server" Visible="false" CssClass="text-center text-muted py-4">
                                    7 gün içinde bitecek üye bulunamadı.
                                </asp:Panel>
                            </div>
                        </div>
                    </div>

                    <div class="col-lg-8">
                        <div class="card">
                            <div class="card-header">
                                <div class="row align-items-center">
                                    <div class="col">
                                        <h4 class="card-title">Kurs Bitiş Özet</h4>
                                    </div>
                                </div>
                            </div>

                            <div class="card-body">
                                <div class="row">

                                    <div class="col-md-4 align-self-center">
                                        <div class="text-center">
                                            <div class="d-flex justify-content-center align-items-center thumb-lg bg-soft-warning rounded-circle mx-auto mb-2">
                                                <i class="las la-hourglass-half align-self-center"></i>
                                            </div>
                                            <h4 class="mt-0 fw-bold">
                                                <asp:Label ID="lblExpiringIn7Days" runat="server" Text="0"></asp:Label>
                                            </h4>
                                            <h6 class="text-uppercase m-0 mb-2">7 Gün İçinde Bitecek</h6>
                                            <p class="text-muted font-11">Aksiyon: Yenileme / Hatırlatma</p>
                                            <div class="d-grid">
                                                <a href="member-expring.aspx" class="btn btn-soft-warning btn-sm">Listeye Git</a>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="col-md-4 align-self-center">
                                        <div class="text-center">
                                            <div class="d-flex justify-content-center align-items-center thumb-lg bg-soft-primary rounded-circle mx-auto mb-2">
                                                <i class="las la-bell align-self-center"></i>
                                            </div>
                                            <h4 class="mt-0 fw-bold">
                                                <asp:Label ID="lblExpiringNotifiedToday" runat="server" Text="0"></asp:Label>
                                            </h4>
                                            <h6 class="text-uppercase m-0 mb-2">Bugün Hatırlatılan</h6>
                                            <p class="text-muted font-11">Notifications modülü</p>
                                            <div class="d-grid">
                                                <a href="notification-center.aspx" class="btn btn-soft-primary btn-sm">Bildirimler</a>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="col-md-4 align-self-center">
                                        <div class="text-center">
                                            <div class="d-flex justify-content-center align-items-center thumb-lg bg-soft-success rounded-circle mx-auto mb-2">
                                                <i class="las la-sync align-self-center"></i>
                                            </div>
                                            <h4 class="mt-0 fw-bold">
                                                <asp:Label ID="lblRenewedThisWeek" runat="server" Text="0"></asp:Label>
                                            </h4>
                                            <h6 class="text-uppercase m-0 mb-2">Bu Hafta Yenilenen</h6>
                                            <p class="text-muted font-11">Yakında</p>
                                            <div class="d-grid">
                                                <a href="/member/members.aspx" class="btn btn-soft-success btn-sm">Üyeler</a>
                                            </div>
                                        </div>
                                    </div>

                                </div>
                            </div>
                        </div>
                    </div>

                </div><!--end row-->

            </div><!-- container-fluid -->
        </div><!-- page-content-tab -->
    </div><!-- page-wrapper -->



    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>

<script>
    function executeExample(type, title, text) {
        if (type === "customPosition") {
            Swal.fire({
                toast: true,
                position: 'top-end',
                icon: 'success',
                title: title || 'İşlem başarılı',
                text: text || '',
                showConfirmButton: false,
                timer: 2500,
                timerProgressBar: true
            });
        }

        if (type === "customPositionError") {
            Swal.fire({
                toast: true,
                position: 'top-end',
                icon: 'error',
                title: title || 'Hata',
                text: text || '',
                showConfirmButton: false,
                timer: 3500,
                timerProgressBar: true
            });
        }

        if (type === "customPositionInfo") {
            Swal.fire({
                toast: true,
                position: 'top-end',
                icon: 'info',
                title: title || 'Bilgi',
                text: text || '',
                showConfirmButton: false,
                timer: 3000,
                timerProgressBar: true
            });
        }
    }
</script>

</asp:Content>