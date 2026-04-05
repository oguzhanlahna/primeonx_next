<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="accounting-report.aspx.cs" Inherits="primeonx_next.accounting_report" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    
    <link href="<%= ResolveUrl("~/assets/css/pages/accounting-report.css") %>" rel="stylesheet" type="text/css" />
<div class="page-wrapper accounting-report-page">
        <div class="page-content-tab">
            <div class="container-fluid">

                <!-- Page-Title -->
                <div class="row">
                    <div class="col-sm-12">
                        <div class="page-title-box">
                            <div class="float-end">
                                <ol class="breadcrumb">
                                    <li class="breadcrumb-item"><a href="https://primeonx.online/">primeonX</a></li>
                                    <li class="breadcrumb-item"><a href="dashboard-finance.aspx">Finans</a></li>
                                    <li class="breadcrumb-item active">Ödemeler Raporu</li>
                                </ol>
                            </div>
                            <h4 class="page-title">Finans & Ödeme Raporu</h4>
                        </div>
                    </div>
                </div>

                <!-- ================= FILTER ALANI ================= -->
                <div class="row">
                    <div class="col-12">
                        <div class="card">
                            <div class="card-body">

                                <div class="row g-3 align-items-end">

                                    <div class="col-md-3">
                                        <label class="form-label">Tarih Başlangıç</label>
                                        <asp:TextBox ID="txtStartDate" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                                    </div>

                                    <div class="col-md-3">
                                        <label class="form-label">Tarih Bitiş</label>
                                        <asp:TextBox ID="txtEndDate" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                                    </div>

                                    <div class="col-md-3">
                                        <label class="form-label">İşlem Türü</label>
                                        <asp:DropDownList ID="ddlTransactionType" runat="server" CssClass="form-select">
                                            <asp:ListItem Text="Tümü" Value=""></asp:ListItem>
                                            <asp:ListItem Text="Gelir (Ödeme)" Value="income"></asp:ListItem>
                                            <asp:ListItem Text="Gider (Çıkış)" Value="expense"></asp:ListItem>
                                        </asp:DropDownList>
                                    </div>

                                    <div class="col-md-3">
                                        <label class="form-label">Yöntem</label>
                                        <asp:DropDownList ID="ddlMethod" runat="server" CssClass="form-select">
                                            <asp:ListItem Text="Tümü" Value=""></asp:ListItem>
                                        </asp:DropDownList>
                                    </div>

                                    <div class="col-md-6">
                                        <label class="form-label">Ara (Öğrenci / Kurs / Açıklama)</label>
                                        <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" MaxLength="150" placeholder="örn: Oğuzhan, Yetişkin Erkekler Grubu, açıklama..."></asp:TextBox>
                                    </div>

                                    <div class="col-md-3">
                                        <label class="form-label">Tutar (Min)</label>
                                        <asp:TextBox ID="txtMinAmount" runat="server" CssClass="form-control" placeholder="örn: 100"></asp:TextBox>
                                    </div>

                                    <div class="col-md-3">
                                        <label class="form-label">Tutar (Max)</label>
                                        <asp:TextBox ID="txtMaxAmount" runat="server" CssClass="form-control" placeholder="örn: 500"></asp:TextBox>
                                    </div>

                                    <div class="col-md-12 d-flex gap-2">
                                        <asp:Button ID="btnFilter" runat="server" Text="Filtrele"
                                            CssClass="btn btn-primary" OnClick="btnFilter_Click" />

                                        <asp:LinkButton ID="btnRefresh" runat="server"
                                            CssClass="btn btn-outline-secondary"
                                            ToolTip="Yenile" OnClick="btnRefresh_Click">
                                            <i data-feather="refresh-cw" class="icon-xs"></i>
                                        </asp:LinkButton>

                                        <asp:Button ID="btnReset" runat="server" Text="Sıfırla"
                                            CssClass="btn btn-outline-secondary" OnClick="btnReset_Click" />

                                        <div class="ms-auto d-flex align-items-center gap-2">
                                            <asp:Label ID="lblActiveFilter" runat="server" CssClass="text-muted font-12"></asp:Label>
                                        </div>
                                    </div>

                                </div>

                            </div>
                        </div>
                    </div>
                </div>

                <!-- ================= ÖZET KARTLAR ================= -->
                <div class="row">

                    <div class="col-md-6 col-lg-3">
                        <div class="card report-card">
                            <div class="card-body">
                                <div class="row d-flex justify-content-center">
                                    <div class="col">
                                        <p class="text-dark mb-1 fw-semibold">Toplam Gelir</p>
                                        <h4 class="my-1 text-success">
                                            <asp:Label ID="lblTotalIncome" runat="server" Text="₺0"></asp:Label>
                                        </h4>
                                        <p class="mb-0 text-truncate text-muted">
                                            <span class="badge badge-soft-success">Filtreye göre</span>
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

                    <div class="col-md-6 col-lg-3">
                        <div class="card report-card">
                            <div class="card-body">
                                <div class="row d-flex justify-content-center">
                                    <div class="col">
                                        <p class="text-dark mb-1 fw-semibold">Toplam Gider</p>
                                        <h4 class="my-1 text-danger">
                                            <asp:Label ID="lblTotalExpense" runat="server" Text="₺0"></asp:Label>
                                        </h4>
                                        <p class="mb-0 text-truncate text-muted">
                                            <span class="badge badge-soft-danger">Filtreye göre</span>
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

                    <div class="col-md-6 col-lg-3">
                        <div class="card report-card">
                            <div class="card-body">
                                <div class="row d-flex justify-content-center">
                                    <div class="col">
                                        <p class="text-dark mb-1 fw-semibold">Net</p>
                                        <h4 class="my-1 text-primary">
                                            <asp:Label ID="lblNetProfit" runat="server" Text="₺0"></asp:Label>
                                        </h4>
                                        <p class="mb-0 text-truncate text-muted">
                                            <span class="badge badge-soft-primary">Gelir - Gider</span>
                                        </p>
                                    </div>
                                    <div class="col-auto align-self-center">
                                        <div class="bg-light-alt d-flex justify-content-center align-items-center thumb-md rounded-circle">
                                            <i data-feather="activity" class="align-self-center text-muted icon-sm"></i>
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
                                        <p class="text-dark mb-1 fw-semibold">İşlem Adedi</p>
                                        <h4 class="my-1">
                                            <asp:Label ID="lblTxnCount" runat="server" Text="0"></asp:Label>
                                        </h4>
                                        <p class="mb-0 text-truncate text-muted">
                                            <span class="badge badge-soft-warning">Kayıt sayısı</span>
                                        </p>
                                    </div>
                                    <div class="col-auto align-self-center">
                                        <div class="bg-light-alt d-flex justify-content-center align-items-center thumb-md rounded-circle">
                                            <i data-feather="list" class="align-self-center text-muted icon-sm"></i>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>

                </div>

                <!-- ================= DETAY TABLO ================= -->
                <div class="row">
                    <div class="col-12">
                        <div class="card">

                            <div class="card-header">
                                <div class="row align-items-center">
                                    <div class="col">
                                        <h4 class="card-title mb-0">İşlem Detayları</h4>
                                        <div class="text-muted font-12">
                                            <asp:Label ID="lblResultInfo" runat="server" Text=""></asp:Label>
                                        </div>
                                    </div>

                                    <div class="col-auto d-flex align-items-center gap-2">

                                        <asp:LinkButton ID="lbPrev" runat="server" CssClass="btn btn-outline-secondary btn-sm"
                                            OnClick="lbPrev_Click" CausesValidation="false">
                                            <i data-feather="chevron-left" class="icon-xs"></i>
                                        </asp:LinkButton>

                                        <span class="text-muted font-12">
                                            <asp:Label ID="lblPageInfo" runat="server" Text="1 / 1"></asp:Label>
                                        </span>

                                        <asp:LinkButton ID="lbNext" runat="server" CssClass="btn btn-outline-secondary btn-sm"
                                            OnClick="lbNext_Click" CausesValidation="false">
                                            <i data-feather="chevron-right" class="icon-xs"></i>
                                        </asp:LinkButton>

                                        <asp:Button ID="btnExportExcel" runat="server" Text="Excel'e Aktar"
                                            CssClass="btn btn-success btn-sm" OnClick="btnExportExcel_Click" />
                                    </div>
                                </div>
                            </div>

                            <div class="card-body">
                                <div class="table-responsive">

                                    <asp:Repeater ID="rptFinance" runat="server">
                                        <HeaderTemplate>
                                            <table class="table table-hover mb-0">
                                                <thead class="thead-light">
                                                    <tr>
                                                        <th style="min-width:140px;">Tarih</th>
                                                        <th style="min-width:220px;">Öğrenci</th>
                                                        <th style="min-width:180px;">Kurs</th>
                                                        <th style="min-width:160px;">Ödemeyi Alan</th>
                                                        <th style="min-width:120px;">Yöntem</th>
                                                        <th style="min-width:110px;">Tür</th>
                                                        <th>Açıklama</th>
                                                        <th class="text-end" style="min-width:120px;">Tutar</th>
                                                    </tr>
                                                </thead>
                                                <tbody>
                                        </HeaderTemplate>

                                        <ItemTemplate>
                                            <tr>
                                                <td><%# Eval("PaymentDateText") %></td>

                                                <td>
                                                    <a class="text-primary fw-semibold" href="<%# Eval("PaymentDetailUrl") %>">
                                                        <%# Eval("FullName") %>
                                                    </a>
                                                    <div class="text-muted font-12">ID: <%# Eval("UserID") %></div>
                                                </td>

                                                <td><%# Eval("CourseName") %></td>
                                                <td><%# Eval("ReceivedBy") %></td>
                                                <td><%# Eval("MethodText") %></td>

                                                <td>
                                                    <span class='<%# (bool)Eval("IsIncome") ? "badge badge-soft-success" : "badge badge-soft-danger" %>'>
                                                        <%# (bool)Eval("IsIncome") ? "Gelir" : "Gider" %>
                                                    </span>
                                                </td>

                                                <td class="text-muted"><%# Eval("Description") %></td>

                                                <td class="text-end fw-bold">
                                                    <%# Eval("AmountText") %>
                                                </td>
                                            </tr>
                                        </ItemTemplate>

                                        <FooterTemplate>
                                                </tbody>
                                            </table>
                                        </FooterTemplate>
                                    </asp:Repeater>

                                    <asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="text-center text-muted py-4">
                                        Kayıt bulunamadı.
                                    </asp:Panel>

                                </div>
                            </div>

                        </div>
                    </div>
                </div>

            </div><!-- container-fluid -->
        </div><!-- page-content-tab -->
    </div><!-- page-wrapper -->

</asp:Content>
