<%@ Page Title="Yoklama Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="dashboard-attendance.aspx.cs" Inherits="primeonx_next.dashboard_attendance" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    
    <link href="<%= ResolveUrl("~/assets/css/pages/dashboard-attendance.css") %>" rel="stylesheet" type="text/css" />
<div class="page-wrapper dashboard-attendance-page">
        <div class="page-content-tab">
            <div class="container-fluid">

                <!-- Page-Title -->
                <div class="row">
                    <div class="col-sm-12">
                        <div class="page-title-box">
                            <div class="float-end">
                                <ol class="breadcrumb">
                                    <li class="breadcrumb-item"><a href="https://primeonx.online/">primeonX</a></li>
                                    <li class="breadcrumb-item active">Yoklama Dashboard</li>
                                </ol>
                            </div>
                            <h4 class="page-title">Yoklama Dashboard</h4>
                        </div>
                    </div>
                </div>

                <!-- Widgets -->
                <div class="row justify-content-center">
                    <div class="col-md-6 col-lg-4">
                        <div class="card report-card">
                            <div class="card-body">
                                <div class="row">
                                    <div class="col">
                                        <p class="text-dark mb-1 fw-semibold">Bugün Gelmeyen</p>
                                        <h4 class="my-1"><asp:Label ID="lblTodayAbsentCount" runat="server" Text="0"></asp:Label></h4>
                                        <p class="mb-0 text-muted"><span class="badge badge-soft-warning">Öğrenci</span></p>
                                    </div>
                                    <div class="col-auto align-self-center">
                                        <div class="bg-light-alt d-flex justify-content-center align-items-center thumb-md rounded-circle">
                                            <i data-feather="user-x" class="align-self-center text-muted icon-sm"></i>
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
                                        <p class="text-dark mb-1 fw-semibold">Son 7 Gün</p>
                                        <h4 class="my-1"><asp:Label ID="lblLast7AbsentDistinct" runat="server" Text="0"></asp:Label></h4>
                                        <p class="mb-0 text-muted"><span class="badge badge-soft-primary">Farklı öğrenci</span></p>
                                    </div>
                                    <div class="col-auto align-self-center">
                                        <div class="bg-light-alt d-flex justify-content-center align-items-center thumb-md rounded-circle">
                                            <i data-feather="calendar" class="align-self-center text-muted icon-sm"></i>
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
                                        <p class="text-dark mb-1 fw-semibold">Hızlı İşlemler</p>
                                        <h6 class="my-1 text-muted">Yoklama / Devamsızlık</h6>
                                        <div class="d-flex gap-2 flex-wrap mt-2">
                                            <a href="~member/ember-attendance.aspx" class="btn btn-sm btn-soft-primary">Devamsızlık Takip</a>
                                            <a href="notification-center.aspx" class="btn btn-sm btn-soft-warning">Bildirim</a>
                                        </div>
                                    </div>
                                    <div class="col-auto align-self-center">
                                        <div class="bg-light-alt d-flex justify-content-center align-items-center thumb-md rounded-circle">
                                            <i data-feather="zap" class="align-self-center text-muted icon-sm"></i>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="row">

                    <!-- Today absents -->
                    <div class="col-lg-6">
                        <div class="card">
                            <div class="card-header">
                                <div class="row align-items-center">
                                    <div class="col">
                                        <h4 class="card-title mb-0">Bugün Gelmeyenler (Top 10)</h4>
                                    </div>
                                    <div class="col-auto">
                                        <a href="/member/member-attendance.aspx" class="btn btn-sm btn-soft-primary">Tümü</a>
                                    </div>
                                </div>
                            </div>
                            <div class="card-body">
                                <div class="table-responsive">
                                    <asp:Repeater ID="rptTodayAbsents" runat="server">
                                        <HeaderTemplate>
                                            <table class="table mb-0">
                                                <thead class="thead-light">
                                                    <tr>
                                                        <th class="border-top-0">Kullanıcı</th>
                                                        <th class="border-top-0">Tarih</th>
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
                    <a class="font-12 text-primary" href="<%# Eval("DetailUrl") %>">ID: <%# Eval("UserID") %></a>
                </div>
            </div>
        </td>
        <td><%# Eval("AbsentDateText") %></td>
        <td>
            <span class='<%# (bool)Eval("HasNotification") ? "badge badge-soft-secondary" : "badge badge-soft-warning" %>'>
                <%# (bool)Eval("HasNotification") ? "Uyarı Var" : "Uyarı Yok" %>
            </span>
        </td>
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

                                    <asp:Panel ID="pnlTodayAbsentsEmpty" runat="server" Visible="false" CssClass="text-center text-muted py-4">
                                        Kayıt bulunamadı.
                                    </asp:Panel>
                                </div>
                            </div>
                        </div>
                    </div>

                    <!-- Top absentees 30 days -->
                    <div class="col-lg-6">
                        <div class="card">
                            <div class="card-header">
                                <div class="row align-items-center">
                                    <div class="col">
                                        <h4 class="card-title mb-0">Son 30 Gün En Çok Devamsız (Top 10)</h4>
                                    </div>
                                    <div class="col-auto">
                                        <a href="/member/member-attendance.aspx" class="btn btn-sm btn-soft-primary">Detaylı Takip</a>
                                    </div>
                                </div>
                            </div>
                            <div class="card-body">
                                <div class="table-responsive">
                                    <asp:Repeater ID="rptTopAbsentees" runat="server">
                                        <HeaderTemplate>
                                            <table class="table mb-0">
                                                <thead class="thead-light">
                                                    <tr>
                                                        <th class="border-top-0">Kullanıcı</th>
                                                        <th class="border-top-0">Devamsızlık</th>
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
                    <a class="font-12 text-primary" href="<%# Eval("DetailUrl") %>">ID: <%# Eval("UserID") %></a>
                </div>
            </div>
        </td>
        <td>
            <span class='<%# Eval("BadgeCss") %>'><%# Eval("AbsentCount") %></span>
        </td>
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

                                    <asp:Panel ID="pnlTopAbsenteesEmpty" runat="server" Visible="false" CssClass="text-center text-muted py-4">
                                        Kayıt bulunamadı.
                                    </asp:Panel>
                                </div>
                            </div>
                        </div>
                    </div>

                </div>

            </div>
        </div>
    </div>

</asp:Content>