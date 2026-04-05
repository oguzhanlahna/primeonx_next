<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="instructors.aspx.cs" Inherits="primeonx_next.instructors" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

  <link href="<%= ResolveUrl("~/assets/css/pages/instructors.css") %>" rel="stylesheet" type="text/css" />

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
                                <li class="breadcrumb-item active">Eğitmenler</li>
                            </ol>
                        </div>
                        <h4 class="page-title">Eğitmen Yönetimi</h4>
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
                    <div class="card stat-card"><div class="card-body"><div class="stat-label">Pasif</div><div class="stat-value"><asp:Literal ID="litPassiveCount" runat="server" /></div></div></div>
                </div>
                <div class="col-md-6 col-xl-3">
                    <div class="card stat-card"><div class="card-body"><div class="stat-label">Filtreli Sonuç</div><div class="stat-value"><asp:Literal ID="litFilteredCount" runat="server" /></div></div></div>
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
                            <label class="form-label">Eğitmen ID</label>
                            <asp:TextBox ID="txtSearchUserID" runat="server" CssClass="form-control" />
                        </div>
                        <div class="col-md-6 col-xl-3">
                            <label class="form-label">E-Posta</label>
                            <asp:TextBox ID="txtSearchEmail" runat="server" CssClass="form-control" />
                        </div>
                        <div class="col-md-6 col-xl-2">
                            <label class="form-label">Telefon</label>
                            <asp:TextBox ID="txtSearchPhone" runat="server" CssClass="form-control" />
                        </div>
                        <div class="col-md-6 col-xl-2">
                            <label class="form-label">Durum</label>
                            <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-select">
                                <asp:ListItem Text="Tümü" Value="" />
                                <asp:ListItem Text="Aktif" Value="Active" />
                                <asp:ListItem Text="Pasif" Value="Passive" />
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
                        <asp:Repeater ID="rptInstructors" runat="server">
                            <HeaderTemplate>
                                <table class="table align-middle mb-0">
                                    <thead>
                                        <tr>
                                            <th>Eğitmen</th>
                                            <th>E-Posta</th>
                                            <th>Telefon</th>
                                            <th>Kullanıcı Adı</th>
                                            <th>Rol</th>
                                            <th>Durum</th>
                                            <th>Kayıt Tarihi</th>
                                            <th class="text-center">View</th>
                                        </tr>
                                    </thead>
                                    <tbody>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <tr>
                                    <td>
                                        <div class="member-main">
                                            <div class="avatar-box"><%# GetInitials(Eval("firstname"), Eval("surname")) %></div>
                                            <div>
                                                <div class="member-name"><%# ToText(Eval("firstname")) %> <%# ToText(Eval("surname")) %></div>
                                                <div class="member-sub">ID: <%# Eval("UserID") %></div>
                                            </div>
                                        </div>
                                    </td>
                                    <td><%# ToText(Eval("email")) %></td>
                                    <td><%# ToText(Eval("phone")) %></td>
                                    <td><%# ToText(Eval("username")) %></td>
                                    <td><span class="pill pill-light"><%# ToText(Eval("roles")) %></span></td>
                                    <td><span class='<%# GetStatusCss(Eval("status")) %>'><%# GetStatusText(Eval("status")) %></span></td>
                                    <td><span class="pill pill-light"><%# FormatDate(Eval("CreatedDate")) %></span></td>
                                    <td class="text-center">
                                        <a class="view-btn" href='<%# GetDetailsUrl(Eval("UserID")) %>' title="Detay">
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