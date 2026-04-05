<%@ Page Title="Ödeme Detayları" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="payment-details.aspx.cs" Inherits="primeonx_next.payment_details" %> 

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <link href="<%= ResolveUrl("~/assets/css/pages/payment-details.css") %>" rel="stylesheet" type="text/css" />
    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>

    <style>
        .payment-details-page .summary-table td {
            vertical-align: middle;
        }

        .payment-status-badge {
            display: inline-block;
            padding: 6px 12px;
            border-radius: 999px;
            font-size: 12px;
            font-weight: 700;
            letter-spacing: .2px;
        }

        .payment-status-paid {
            background: #dcfce7;
            color: #166534;
        }

        .payment-status-pending {
            background: #fef3c7;
            color: #92400e;
        }

        .payment-status-cancelled {
            background: #fee2e2;
            color: #991b1b;
        }

        .payment-summary-value-remaining-negative,
        .payment-summary-value-remaining-danger {
            color: #dc2626;
            font-weight: 700;
        }

        .payment-summary-value-remaining-ok {
            color: #16a34a;
            font-weight: 700;
        }

        .payment-empty-box,
        .payment-info-box {
            border: 1px dashed #d0d7de;
            border-radius: 10px;
            padding: 18px;
            background: #f8fafc;
            color: #475569;
        }

        .payment-action-grid {
            display: grid;
            grid-template-columns: repeat(3, minmax(0, 1fr));
            gap: 10px;
        }

        @media (max-width: 767px) {
            .payment-action-grid {
                grid-template-columns: 1fr;
            }
        }
    </style>

    <div class="page-wrapper payment-details-page">
        <div class="page-content-tab">
            <div class="container-fluid">

                <div class="row">
                    <div class="col-sm-12">
                        <div class="page-title-box">
                            <h4 class="page-title">Ödeme Detayları</h4>
                        </div>
                    </div>
                </div>

                <asp:Panel ID="pnlPageContent" runat="server">
                    <div class="row">

                        <!-- SOL SÜTUN -->
                        <div class="col-lg-4">

                            <!-- Ödeme Özeti -->
                            <div class="card">
                                <div class="card-header d-flex align-items-center justify-content-between">
                                    <h4 class="card-title mb-0">Ödeme Özeti</h4>
                                    <asp:Label ID="lblPaymentStatusBadge" runat="server" />
                                </div>

                                <div class="card-body">
                                    <table class="table mb-0 summary-table">
                                        <tr>
                                            <td><strong>Öğrenci</strong></td>
                                            <td><asp:Label ID="lblStudentName" runat="server" /></td>
                                        </tr>
                                        <tr>
                                            <td><strong>Kurs</strong></td>
                                            <td><asp:Label ID="lblCourseName" runat="server" /></td>
                                        </tr>
                                        <tr>
                                            <td><strong>Kurs Ücreti</strong></td>
                                            <td><asp:Label ID="lblCourseFee" runat="server" /></td>
                                        </tr>
                                        <tr>
                                            <td><strong>Ödenen</strong></td>
                                            <td><asp:Label ID="lblPaidAmount" runat="server" /></td>
                                        </tr>
                                        <tr>
                                            <td><strong>Kalan</strong></td>
                                            <td>
                                                <asp:Label ID="lblRemainingAmount" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td><strong>Son Ödeme</strong></td>
                                            <td>
                                                <asp:Label ID="lblLastPaymentDate" runat="server" />
                                                <br />
                                                <asp:Label ID="lblRemainingDays" runat="server" CssClass="text-muted small" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td><strong>Açıklama</strong></td>
                                            <td><asp:Label ID="lblPaymentNotification" runat="server" /></td>
                                        </tr>
                                    </table>
                                </div>
                            </div>

                            <!-- Ödeme Geçmişi -->
                            <div class="card mt-3">
                                <div class="card-header">
                                    <h4 class="card-title mb-0">Ödeme Geçmişi</h4>
                                </div>

                                <div class="card-body">
                                    <asp:Panel ID="pnlPaymentHistoryEmpty" runat="server" Visible="false" CssClass="payment-empty-box">
                                        Henüz ödeme hareketi bulunmuyor.
                                    </asp:Panel>

                                    <asp:Repeater ID="rptPaymentHistory" runat="server">
                                        <HeaderTemplate>
                                            <div class="table-responsive">
                                                <table class="table table-striped align-middle mb-0">
                                                    <thead>
                                                        <tr>
                                                            <th>Tutar</th>
                                                            <th>Tarih</th>
                                                            <th>Yöntem</th>
                                                            <th>Ödemeyi Alan</th>
                                                            <th>Durum</th>
                                                        </tr>
                                                    </thead>
                                                    <tbody>
                                        </HeaderTemplate>

                                        <ItemTemplate>
                                            <tr>
                                                <td><%# string.Format(new System.Globalization.CultureInfo("tr-TR"), "{0:N2} ₺", Eval("PaidAmount")) %></td>
                                                <td><%# FormatDateTime(Eval("PaymentDate")) %></td>
                                                <td><%# Eval("PaymentMethod") %></td>
                                                <td><%# Eval("CollectedBy") %></td>
                                                <td><%# GetPaymentStatusText(Eval("PaymentStatus")) %></td>
                                            </tr>
                                        </ItemTemplate>

                                        <FooterTemplate>
                                                    </tbody>
                                                </table>
                                            </div>
                                        </FooterTemplate>
                                    </asp:Repeater>
                                </div>
                            </div>

                        </div>

                        <!-- SAĞ SÜTUN - ÖDEME -->
                        <div class="col-lg-8">
                            <div class="card">
                                <div class="card-header">
                                    <h4 class="card-title mb-0">Ödeme İşlemleri</h4>
                                </div>

                                <div class="card-body">

                                    <asp:Panel ID="pnlNoPaymentPermission" runat="server" Visible="false" CssClass="payment-info-box mb-3">
                                        Bu alandaki ödeme işlemleri için yetkiniz yok. Sadece ödeme detaylarını görüntüleyebilirsiniz.
                                    </asp:Panel>

                                    <asp:Panel ID="pnlPaymentActions" runat="server">
                                        <div class="mb-3">
                                            <label class="form-label">Ödeme Yöntemi</label>
                                            <asp:DropDownList ID="ddlPaymentMethod" runat="server" CssClass="form-control">
                                                <asp:ListItem Text="Nakit" Value="Nakit" />
                                                <asp:ListItem Text="Kredi Kartı" Value="Kredi Kartı" />
                                                <asp:ListItem Text="Banka Transferi" Value="Havale/EFT" />
                                                <asp:ListItem Text="Online" Value="Online" />
                                            </asp:DropDownList>
                                        </div>

                                        <div class="mb-3">
                                            <label class="form-label">Ödeme Tutarı</label>
                                            <asp:TextBox
                                                ID="txtPaymentAmount"
                                                runat="server"
                                                CssClass="form-control"
                                                TextMode="Number"
                                                step="0.01" />
                                        </div>

                                        <div class="payment-action-grid">
                                            <asp:Button
                                                ID="btnPay"
                                                runat="server"
                                                Text="Ödemeyi Onayla"
                                                CssClass="btn btn-success"
                                                OnClick="btnPay_Click" />

                                            <asp:Button
                                                ID="btnRefund"
                                                runat="server"
                                                Text="İade / Geri Al"
                                                CssClass="btn btn-warning"
                                                OnClick="btnRefund_Click" />

                                            <asp:Button
                                                ID="btnDownloadInvoice"
                                                runat="server"
                                                Text="Fatura İndir"
                                                CssClass="btn btn-primary"
                                                OnClick="btnDownloadInvoice_Click" />
                                        </div>

                                        <div class="mt-3">
                                            <asp:Button
                                                ID="btnRemoveFromCourse"
                                                runat="server"
                                                Text="Kurstan Çıkar (Hatalı Kayıt)"
                                                CssClass="btn btn-danger w-100"
                                                CausesValidation="false"
                                                UseSubmitBehavior="true"
                                                OnClick="btnRemoveFromCourse_Click" />
                                        </div>
                                    </asp:Panel>

                                </div>
                            </div>
                        </div>

                    </div>
                </asp:Panel>

            </div>
        </div>
    </div>

</asp:Content>