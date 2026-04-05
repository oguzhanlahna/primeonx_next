<%@ Page Title="Finans Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="dashboard-finance.aspx.cs" Inherits="primeonx_next.dashboard_finance" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    
    <link href="<%= ResolveUrl("~/assets/css/pages/dashboard-finance.css") %>" rel="stylesheet" type="text/css" />
<div class="page-wrapper dashboard-finance-page">
        <div class="page-content-tab">
            <div class="container-fluid">

                <!-- Page-Title -->
                <div class="row">
                    <div class="col-sm-12">
                        <div class="page-title-box">
                            <div class="float-end">
                                <ol class="breadcrumb">
                                    <li class="breadcrumb-item"><a href="https://primeonx.online/">primeonX</a></li>
                                    <li class="breadcrumb-item active">Finans Dashboard</li>
                                </ol>
                            </div>
                            <h4 class="page-title">Finans Dashboard</h4>
                        </div>
                    </div>
                </div>

                <!-- Widgets -->
                <div class="row justify-content-center">

                    <div class="col-md-6 col-lg-3">
                        <div class="card report-card">
                            <div class="card-body">
                                <div class="row">
                                    <div class="col">
                                        <p class="text-dark mb-1 fw-semibold">Bu Ay Gelir</p>
                                        <h4 class="my-1"><asp:Label ID="lblMonthIncome" runat="server" Text="₺0,00"></asp:Label></h4>
                                        <p class="mb-0 text-muted"><span class="badge badge-soft-success">Toplam</span></p>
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

                    <div class="col-md-6 col-lg-3">
                        <div class="card report-card">
                            <div class="card-body">
                                <div class="row">
                                    <div class="col">
                                        <p class="text-dark mb-1 fw-semibold">Bu Ay Gider</p>
                                        <h4 class="my-1"><asp:Label ID="lblMonthExpense" runat="server" Text="₺0,00"></asp:Label></h4>
                                        <p class="mb-0 text-muted"><span class="badge badge-soft-danger">Toplam</span></p>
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

                    <div class="col-md-6 col-lg-3">
                        <div class="card report-card">
                            <div class="card-body">
                                <div class="row">
                                    <div class="col">
                                        <p class="text-dark mb-1 fw-semibold">Bu Ay Net</p>
                                        <h4 class="my-1"><asp:Label ID="lblMonthNet" runat="server" Text="₺0,00"></asp:Label></h4>
                                        <p class="mb-0 text-muted"><span class="badge badge-soft-primary">Gelir - Gider</span></p>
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

                    <div class="col-md-6 col-lg-3">
                        <div class="card report-card">
                            <div class="card-body">
                                <div class="row">
                                    <div class="col">
                                        <p class="text-dark mb-1 fw-semibold">Toplam Alacak</p>
                                        <h4 class="my-1"><asp:Label ID="lblOutstandingTotal" runat="server" Text="₺0,00"></asp:Label></h4>
                                        <p class="mb-0 text-muted">
                                            <span class="badge badge-soft-warning">Bekleyen: <asp:Label ID="lblUnpaidCount" runat="server" Text="0"></asp:Label></span>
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

                </div>

                <div class="row">

                    <!-- Top Unpaid -->
                    <div class="col-lg-6">
                        <div class="card">
                            <div class="card-header">
                                <div class="row align-items-center">
                                    <div class="col">
                                        <h4 class="card-title mb-0">En Yüksek Borç (Top 10)</h4>
                                    </div>
                                    <div class="col-auto">
                                        <a href="/member/member-unpaid.aspx" class="btn btn-sm btn-soft-primary">Tümü</a>
                                    </div>
                                </div>
                            </div>
                            <div class="card-body">
                                <div class="table-responsive">
                                    <asp:Repeater ID="rptTopUnpaid" runat="server">
                                        <HeaderTemplate>
                                            <table class="table mb-0">
                                                <thead class="thead-light">
                                                    <tr>
                                                        <th class="border-top-0">Kullanıcı</th>
                                                        <th class="border-top-0">Telefon</th>
                                                        <th class="border-top-0">Kalan</th>
                                                        <th class="border-top-0 text-end">İşlem</th>
                                                    </tr>
                                                </thead>
                                                <tbody>
                                        </HeaderTemplate>
                                        <ItemTemplate>
<tr>
        <td>
            <div class="d-flex flex-column">
                <span class="fw-semibold"><%# Eval("FullName") %></span>
                <span class="font-12 text-muted">
                    <a href='<%# Eval("DetailUrl") %>' class="text-muted text-decoration-none">ID: <%# Eval("UserID") %>
                    </a>
                </span>
            </div>
        </td>
        <td><%# Eval("Phone") %></td>
        <td><span class="badge badge-soft-danger"><%# Eval("AmountText") %></span></td>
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

                                    <asp:Panel ID="pnlTopUnpaidEmpty" runat="server" Visible="false" CssClass="text-center text-muted py-4">
                                        Kayıt bulunamadı.
                                    </asp:Panel>
                                </div>
                            </div>
                        </div>
                    </div>

                    <!-- Recent Transactions -->
                    <div class="col-lg-6">
                        <div class="card">
                            <div class="card-header">
                                <div class="row align-items-center">
                                    <div class="col">
                                        <h4 class="card-title mb-0">Son İşlemler (Gelir / Gider)</h4>
                                    </div>
                                    <div class="col-auto">
                                        <a href="accounting-report.aspx" class="btn btn-sm btn-soft-primary">Rapor</a>
                                    </div>
                                </div>
                            </div>
                            <div class="card-body">
                                <div class="table-responsive">
                                    <asp:Repeater ID="rptRecentTransactions" runat="server">
                                        <HeaderTemplate>
                                            <table class="table mb-0">
                                                <thead class="thead-light">
                                                    <tr>
                                                        <th class="border-top-0">Tarih</th>
                                                        <th class="border-top-0">Kullanıcı</th>
                                                        <th class="border-top-0">Tip</th>
                                                        <th class="border-top-0">Tutar</th>
                                                        <th class="border-top-0 text-end">İşlem</th>
                                                    </tr>
                                                </thead>
                                                <tbody>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <tr>
                                                <td><%# Eval("PaymentDateText") %></td>
                                                <td><%# Eval("FullName") %></td>
                                                <td><span class='<%# Eval("TypeBadgeCss") %>'><%# Eval("TypeText") %></span></td>
                                                <td><%# Eval("AmountText") %></td>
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

                                    <asp:Panel ID="pnlRecentTransactionsEmpty" runat="server" Visible="false" CssClass="text-center text-muted py-4">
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
