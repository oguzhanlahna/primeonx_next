<%@ Page Title="Fatura" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="invoice.aspx.cs" Inherits="primeonx_next.invoice" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

<link href="<%= ResolveUrl("~/assets/css/pages/invoice.css") %>" rel="stylesheet" type="text/css" />

<div class="page-wrapper invoice-page">
    <div class="page-content-tab">
        <div class="container-fluid">

            <div class="row">
                <div class="col-sm-12">
                    <div class="page-title-box">
                        <div class="float-end">
                            <ol class="breadcrumb">
                                <li class="breadcrumb-item"><a href="#">Metrica</a></li>
                                <li class="breadcrumb-item"><a href="#">Uygulamalar</a></li>
                                <li class="breadcrumb-item active">Fatura</li>
                            </ol>
                        </div>
                        <h4 class="page-title">Fatura</h4>
                    </div>
                </div>
            </div>

            <asp:Panel ID="pnlReadOnlyInfo" runat="server" Visible="false" CssClass="alert alert-warning">
                Bu sayfayı görüntüleyebilirsiniz ancak yazdırma yetkiniz yok.
            </asp:Panel>

            <div class="row">
                <div class="col-lg-10 mx-auto">
                    <div class="card">
                        <div class="card-body invoice-head">
                            <div class="row">
                                <div class="col-md-4 align-self-center">
                                    <img src="assets/images/logo-sm.png" class="logo-sm me-1" height="24" alt="Logo" />
                                    <img src="assets/images/logo-dark.png" class="logo-lg brand-dark" height="16" alt="Logo Dark" />
                                    <img src="assets/images/logo.png" class="logo-lg brand-light" height="16" alt="Logo Light" />
                                    <p class="mt-2 mb-0 text-muted">Garantili ve güvenilir yüzmenin adresi olarak, her dalışınızda güvenle ilerlemenizi sağlıyoruz.</p>
                                </div>
                                <div class="col-md-8">
                                    <ul class="list-inline mb-0 contact-detail float-end">
                                        <li class="list-inline-item">
                                            <div class="ps-3">
                                                <i class="mdi mdi-web"></i>
                                                <p class="text-muted mb-0">www.karasustilyuzme.com</p>
                                                <p class="text-muted mb-0"></p>
                                            </div>
                                        </li>
                                        <li class="list-inline-item">
                                            <div class="ps-3">
                                                <i class="mdi mdi-phone"></i>
                                                <p class="text-muted mb-0">+90 (553) 664 0754</p>
                                                <p class="text-muted mb-0"></p>
                                            </div>
                                        </li>
                                        <li class="list-inline-item">
                                            <div class="ps-3">
                                                <i class="mdi mdi-map-marker"></i>
                                                <p class="text-muted mb-0">Aziziye, Huzur Cd. No:6/1,</p>
                                                <p class="text-muted mb-0">54500 Karasu/Sakarya, Türkiye.</p>
                                            </div>
                                        </li>
                                    </ul>
                                </div>
                            </div>
                        </div>

                        <div class="card-body">
                            <div class="row row-cols-3 d-flex justify-content-md-between">
                                <div class="col-md-3 d-print-flex">
                                    <div>
                                        <h6 class="mb-0"><b>Sipariş Tarihi :</b> <asp:Label ID="lblOrderDate" runat="server" /></h6>
                                        <h6><b>Sipariş ID :</b> <asp:Label ID="lblOrderID" runat="server" /></h6>
                                    </div>
                                </div>
                                <div class="col-md-3 d-print-flex">
                                    <address class="font-13">
                                        <strong class="font-14">Faturalandırılan :</strong><br />
                                        <asp:Label ID="lblStudentName" runat="server" /><br />
                                        <asp:Label ID="lblStudentAddress" runat="server" /><br />
                                        <abbr title="Telefon">T:</abbr> <asp:Label ID="lblStudentPhone" runat="server" />
                                    </address>
                                </div>
                                <div class="col-md-3 d-print-flex">
                                    <address class="font-13">
                                        <strong class="font-14">Gönderilen :</strong><br />
                                        <asp:Label ID="lblStudentNameShip" runat="server" /><br />
                                        <asp:Label ID="lblStudentAddressShip" runat="server" /><br />
                                        <abbr title="Telefon">T:</abbr> <asp:Label ID="lblStudentPhoneShip" runat="server" />
                                    </address>
                                </div>
                            </div>

                            <div class="row mt-3">
                                <div class="col-lg-12">
                                    <div class="table-responsive project-invoice">
                                        <table class="table table-bordered mb-0">
                                            <thead class="thead-light">
                                                <tr>
                                                    <th>Açıklama</th>
                                                    <th>Ödenen Tutar</th>
                                                    <th>Toplam Ücret</th>
                                                    <th>Kalan</th>
                                                </tr>
                                            </thead>
                                            <tbody>
                                                <asp:Repeater ID="rptInvoiceItems" runat="server">
                                                    <ItemTemplate>
                                                        <tr>
                                                            <td><%# Eval("Description") %></td>
                                                            <td>₺<%# Eval("PaidAmount") %></td>
                                                            <td>₺<%# Eval("TotalFee") %></td>
                                                            <td>₺<%# Eval("Remaining") %></td>
                                                        </tr>
                                                    </ItemTemplate>
                                                </asp:Repeater>

                                                <tr>
                                                    <td class="border-0 font-14 text-dark"><b>Ara Toplam</b></td>
                                                    <td class="border-0 font-14 text-dark"><b>₺<asp:Label ID="lblTotalPaid" runat="server" /></b></td>
                                                    <td class="border-0 font-14 text-dark"><b>₺<asp:Label ID="lblTotalFee" runat="server" /></b></td>
                                                    <td class="border-0 font-14 text-dark"><b>₺<asp:Label ID="lblRemaining" runat="server" /></b></td>
                                                </tr>
                                                <tr>
                                                    <td colspan="4" class="border-0 font-14 text-dark"><b>Fiyatlara KDV dahildir.</b></td>
                                                </tr>
                                                <tr class="bg-black text-white">
                                                    <td colspan="3" class="border-0 font-14"><b>Toplam</b></td>
                                                    <td class="border-0 font-14"><b>₺<asp:Label ID="lblTotalWithTax" runat="server" /></b></td>
                                                </tr>
                                            </tbody>
                                        </table>
                                    </div>
                                </div>
                            </div>

                            <div class="row mt-4">
                                <div class="col-lg-6">
                                    <h5>Şartlar ve Koşullar :</h5>
                                    <ul class="ps-3">
                                        <li><small class="font-12">Bu belge, yapılan ödemelere ilişkin bilgilendirme amacı taşır ve resmi bir fatura yerine geçmez.</small></li>
                                        <li><small class="font-12">Tüm ödemeler kayıt altındadır ve hizmetin karşılığı olarak verilmiştir.</small></li>
                                        <li><small class="font-12">Ödeme bilgileri doğru şekilde kaydedilmiş olup, tüketici haklarına uygun olarak sunulmuştur.</small></li>
                                        <li><small class="font-12">Herhangi bir ihtilaf durumunda bizimle iletişime geçebilirsiniz; bilgilerimiz doğrultusunda işlem yapılacaktır.</small></li>
                                    </ul>
                                </div>

                                <div class="col-lg-6 align-self-center">
                                    <div class="float-none float-md-end" style="width: 30%;">
                                        <small>Hesap Yöneticisi</small>
                                        <img src="assets/images/signature.png" alt="" class="mt-2 mb-1" height="20" />
                                        <p class="border-top">İmza</p>
                                    </div>
                                </div>
                            </div>

                            <hr />
                            <div class="row d-flex justify-content-center">
                                <div class="col-lg-12 col-xl-4 ms-auto align-self-center">
                                    <div class="text-center"><small class="font-12">Bizimle çalıştığınız için çok teşekkür ederiz.</small></div>
                                </div>
                                <div class="col-lg-12 col-xl-4">
                                    <div class="float-end d-print-none mt-2 mt-md-0">
                                        <asp:HyperLink ID="lnkPrint" runat="server" NavigateUrl="javascript:window.print()" CssClass="btn btn-de-info btn-sm">Yazdır</asp:HyperLink>
                                        <asp:HyperLink ID="lnkCancel" runat="server" CssClass="btn btn-de-danger btn-sm">İptal</asp:HyperLink>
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

</asp:Content>
