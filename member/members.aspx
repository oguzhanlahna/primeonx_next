<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="members.aspx.cs" Inherits="primeonx_next.members" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

<link href="<%= ResolveUrl("~/assets/css/pages/members.css") %>" rel="stylesheet" />

<div class="page-wrapper members-ui">
    <div class="page-content-tab">
        <div class="container-fluid">

            <div class="row">
                <div class="col-sm-12">
                    <div class="page-title-box">
                        <div class="float-end">
                            <ol class="breadcrumb">
                                <li class="breadcrumb-item"><a href="#">PrimeOnX</a></li>
                                <li class="breadcrumb-item"><a href="#">Yönetim</a></li>
                                <li class="breadcrumb-item active">Öğrenciler</li>
                            </ol>
                        </div>
                        <h4 class="page-title">Öğrenci Yönetimi</h4>
                    </div>
                </div>
            </div>

            <div class="row g-3 mb-3">
                <div class="col-md-6 col-xl-3">
                    <div class="card stat-card"><div class="card-body"><div class="stat-label">Toplam Sonuç</div><div class="stat-value"><asp:Literal ID="litTotalCount" runat="server" /></div></div></div>
                </div>
                <div class="col-md-6 col-xl-3">
                    <div class="card stat-card"><div class="card-body"><div class="stat-label">Aktif</div><div class="stat-value"><asp:Literal ID="litActiveCount" runat="server" /></div></div></div>
                </div>
                <div class="col-md-6 col-xl-3">
                    <div class="card stat-card"><div class="card-body"><div class="stat-label">Askıda</div><div class="stat-value"><asp:Literal ID="litSuspendedCount" runat="server" /></div></div></div>
                </div>
                <div class="col-md-6 col-xl-3">
                    <div class="card stat-card"><div class="card-body"><div class="stat-label">Borçlu</div><div class="stat-value"><asp:Literal ID="litDebtCount" runat="server" /></div></div></div>
                </div>
            </div>

            <div class="card search-card mb-3">
                <div class="card-body">
                    <div class="row g-3 align-items-end">
                        <div class="col-md-6 col-xl-3">
                            <label class="form-label">Ad Soyad</label>
                            <asp:TextBox ID="txtSearchName" runat="server" CssClass="form-control" />
                        </div>
                        <div class="col-md-6 col-xl-2">
                            <label class="form-label">Öğrenci ID</label>
                            <asp:TextBox ID="txtSearchUserID" runat="server" CssClass="form-control" />
                        </div>
                        <div class="col-md-6 col-xl-2">
                            <label class="form-label">TC</label>
                            <asp:TextBox ID="txtSearchDocNum" runat="server" CssClass="form-control" />
                        </div>
                        <div class="col-md-6 col-xl-3">
                            <label class="form-label">Kurs</label>
                            <asp:TextBox ID="txtSearchCourse" runat="server" CssClass="form-control" />
                        </div>
                        <div class="col-md-6 col-xl-2">
                            <label class="form-label">Durum</label>
                            <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-select">
                                <asp:ListItem Text="Tümü" Value="" />
                                <asp:ListItem Text="Aktif" Value="Aktif" />
                                <asp:ListItem Text="Askıda" Value="Askıda" />
                                <asp:ListItem Text="Tamamlandı" Value="Tamamlandı" />
                                <asp:ListItem Text="Pasif" Value="Pasif" />
                            </asp:DropDownList>
                        </div>
                        <div class="col-12 d-flex gap-2">
                            <asp:Button ID="btnSearch" runat="server" Text="Ara" CssClass="btn btn-primary" OnClick="btnSearch_Click" />
                            <asp:Button ID="btnClear" runat="server" Text="Temizle" CssClass="btn btn-outline-secondary" OnClick="btnClear_Click" CausesValidation="false" />
                        </div>
                    </div>
                </div>
            </div>

            <asp:Panel ID="pnlList" runat="server" CssClass="card list-card">
                <div class="card-body">
                    <div class="table-responsive">
                        <asp:Repeater ID="rptMembers" runat="server" OnItemDataBound="rptMembers_ItemDataBound">
                            <HeaderTemplate>
                                <table class="table align-middle mb-0">
                                    <thead>
                                        <tr>
                                            <th>Öğrenci</th>
                                            <th>TC</th>
                                            <th>Telefon</th>
                                            <th>Güncel Kurs</th>
                                            <th>Instructor</th>
                                            <th>Durum</th>
                                            <th>Kalan Gün</th>
                                            <th>Kalan Ödeme</th>
                                            <th>Devamsızlık</th>
                                            <th class="text-center">İşlem</th>
                                        </tr>
                                    </thead>
                                    <tbody>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <tr>
                                    <td>
                                        <div class="member-main">
                                            <div class="avatar-box"><%# GetInitials(Eval("FirstName"), Eval("Surname")) %></div>
                                            <div>
                                                <div class="member-name"><%# ToText(Eval("FirstName")) %> <%# ToText(Eval("Surname")) %></div>
                                                <div class="member-sub">ID: <%# Eval("UserID") %></div>
                                            </div>
                                        </div>
                                    </td>
                                    <td><%# ToText(Eval("DocNumber")) %></td>
                                    <td><%# ToText(Eval("Phone")) %></td>
                                    <td><%# ToText(Eval("CourseName")) %></td>
                                    <td><%# ToText(Eval("InstructorName")) %></td>
                                    <td><span class='<%# GetStatusCss(Eval("CourseStatus")) %>'><%# GetStatusText(Eval("CourseStatus")) %></span></td>
                                    <td><span class="pill pill-light"><%# GetRemainingDaysText(Eval("RemainingDays"), Eval("CourseStatus")) %></span></td>
                                    <td><span class='<%# GetDebtCss(Eval("RemainingAmount")) %>'><%# FormatMoney(Eval("RemainingAmount")) %></span></td>
                                    <td><span class='<%# GetAttendanceCss(Eval("AbsentCount")) %>'><%# ToText(Eval("AbsentCount")) %></span></td>
                                    <td class="text-center">
                                        <asp:HiddenField ID="hfUserId" runat="server" Value='<%# Eval("UserID") %>' />
                                        <a id="lnkViewDetails" runat="server" class="view-btn" href="#" title="Detay">
                                            <i class="ti ti-eye"></i>
                                        </a>
                                    </td>
                                </tr>
                            </ItemTemplate>
                            <FooterTemplate>
                                    </tbody>
                                </table>
                            </FooterTemplate>
                        </asp:Repeater>
                    </div>

                    <asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="empty-box">
                        <i class="ti ti-search-off"></i>
                        <div><strong>Kayıt bulunamadı.</strong></div>
                        <div>Filtreleri değiştirip tekrar deneyin.</div>
                    </asp:Panel>
                </div>
            </asp:Panel>

        </div>
    </div>
</div>

</asp:Content>