<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="admin-users.aspx.cs" Inherits="primeonx_next.admin_users" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

<link href="<%= ResolveUrl("~/assets/css/pages/admin-users.css") %>" rel="stylesheet" />

<div class="page-wrapper admin-users-ui">
    <div class="page-content-tab">
        <div class="container-fluid">

            <div class="row">
                <div class="col-sm-12">
                    <div class="page-title-box">
                        <div class="float-end">
                            <ol class="breadcrumb">
                                <li class="breadcrumb-item"><a href="#">PrimeOnX</a></li>
                                <li class="breadcrumb-item"><a href="#">Yönetim</a></li>
                                <li class="breadcrumb-item active">Kullanıcılar</li>
                            </ol>
                        </div>
                        <h4 class="page-title">Kullanıcı Yönetimi</h4>
                    </div>
                </div>
            </div>

            <!-- WIDGETS -->
            <div class="row g-3 mb-3">
                <div class="col-md-6 col-xl-2">
                    <div class="card stat-card">
                        <div class="card-body">
                            <div class="stat-label">Aktif</div>
                            <div class="stat-value"><%= GetStatusCount("Active") %></div>
                        </div>
                    </div>
                </div>

                <div class="col-md-6 col-xl-2">
                    <div class="card stat-card">
                        <div class="card-body">
                            <div class="stat-label">Pasif</div>
                            <div class="stat-value"><%= GetStatusCount("Passive") %></div>
                        </div>
                    </div>
                </div>

                <div class="col-md-6 col-xl-2">
                    <div class="card stat-card">
                        <div class="card-body">
                            <div class="stat-label">Yönetici</div>
                            <div class="stat-value"><%= GetRoleCount("superuser") %></div>
                        </div>
                    </div>
                </div>

                <div class="col-md-6 col-xl-2">
                    <div class="card stat-card">
                        <div class="card-body">
                            <div class="stat-label">Personel</div>
                            <div class="stat-value"><%= GetRoleCount("employee") %></div>
                        </div>
                    </div>
                </div>

                <div class="col-md-6 col-xl-2">
                    <div class="card stat-card">
                        <div class="card-body">
                            <div class="stat-label">Eğitmen</div>
                            <div class="stat-value"><%= GetRoleCount("instructor") %></div>
                        </div>
                    </div>
                </div>

                <div class="col-md-6 col-xl-2">
                    <div class="card stat-card">
                        <div class="card-body">
                            <div class="stat-label">Müşteri</div>
                            <div class="stat-value"><%= GetRoleCount("student") %></div>
                        </div>
                    </div>
                </div>
            </div>

            <div class="row g-3 mb-3">
                <div class="col-md-6 col-xl-3">
                    <div class="card stat-card">
                        <div class="card-body">
                            <div class="stat-label">Pazarlama</div>
                            <div class="stat-value"><%= GetRoleCount("marketing") %></div>
                        </div>
                    </div>
                </div>
            </div>

            <div class="card search-card mb-3">
                <div class="card-body">
                    <div class="row g-3 align-items-end">

                        <div class="col-12">
                            <ul class="nav nav-pills nav-justified status-tabs" role="tablist" id="userStatusTabs">
                                <li class="nav-item waves-effect waves-light">
                                    <a id="tabActive" class="nav-link" href="javascript:void(0);" runat="server" onclick="setStatusFilter('Active')">Aktif</a>
                                </li>
                                <li class="nav-item waves-effect waves-light">
                                    <a id="tabPassive" class="nav-link" href="javascript:void(0);" runat="server" onclick="setStatusFilter('Passive')">Pasif</a>
                                </li>
                                <li class="nav-item waves-effect waves-light">
                                    <a id="tabAll" class="nav-link" href="javascript:void(0);" runat="server" onclick="setStatusFilter('All')">Tümü</a>
                                </li>
                            </ul>
                        </div>

                        <div class="col-md-6 col-xl-4">
                            <label class="form-label">Ad Soyad</label>
                            <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" Placeholder="İsim ile ara..." AutoPostBack="true" OnTextChanged="txtSearch_TextChanged" />
                        </div>

                        <div class="col-md-6 col-xl-4">
                            <label class="form-label">Rol</label>
                            <asp:DropDownList ID="ddlRoleFilter" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlRoleFilter_SelectedIndexChanged">
                                <asp:ListItem Text="Tümü" Value="" />
                                <asp:ListItem Text="Yönetici" Value="superuser" />
                                <asp:ListItem Text="Personel" Value="employee" />
                                <asp:ListItem Text="Eğitmen" Value="instructor" />
                                <asp:ListItem Text="Müşteri" Value="student" />
                                <asp:ListItem Text="Pazarlama" Value="marketing" />
                            </asp:DropDownList>
                        </div>

                        <div class="col-md-6 col-xl-4 d-flex gap-2">
                            <asp:Button ID="btnSearch" runat="server" Text="Ara" CssClass="btn btn-primary" OnClick="btnSearch_Click" />
                            <asp:Button ID="btnClear" runat="server" Text="Temizle" CssClass="btn btn-outline-secondary" OnClick="btnClear_Click" CausesValidation="false" />
                        </div>

                    </div>
                </div>
            </div>

            <asp:Panel ID="pnlList" runat="server" CssClass="card list-card">
                <div class="card-body">
                    <div class="table-responsive">
                        <asp:Repeater ID="rptUsers" runat="server" OnItemCommand="rptUsers_ItemCommand" OnItemDataBound="rptUsers_ItemDataBound">
                            <HeaderTemplate>
                                <table class="table align-middle mb-0">
                                    <thead>
                                        <tr>
                                            <th>Kullanıcı</th>
                                            <th>Rol</th>
                                            <th>E-Posta</th>
                                            <th>Telefon</th>
                                            <th>Durum</th>
                                            <th class="text-center">İşlemler</th>
                                            <th class="text-center">Yetki</th>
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

                                    <td>
                                        <span class='<%# GetRoleCss(Eval("Roles")) %>'><%# GetRoleText(Eval("Roles")) %></span>
                                    </td>

                                    <td><%# ToText(Eval("Email")) %></td>
                                    <td><%# ToText(Eval("Phone")) %></td>

                                    <td>
                                        <span class='<%# GetStatusCss(Eval("Status")) %>'><%# GetStatusText(Eval("Status")) %></span>
                                    </td>

                                    <td class="text-center">
                                        <div class="d-flex justify-content-center align-items-center gap-2 flex-wrap">

                                            <a class="view-btn minimal" href='<%# "admin-user-edit.aspx?id=" + Eval("UserID") %>' title="Detay">
                                                <i class="ti ti-eye"></i>
                                            </a>

                                            <asp:LinkButton ID="btnToggleStatus" runat="server"
                                                CommandName="toggleStatus"
                                                CommandArgument='<%# Eval("UserID") %>'
                                                CssClass='<%# GetToggleButtonCss(Eval("Status")) %>'
                                                ToolTip='<%# Eval("Status").ToString() == "Active" ? "Pasife Al" : "Aktife Al" %>'>
                                                <i class='<%# Eval("Status").ToString() == "Active" ? "ti ti-user-x" : "ti ti-user-check" %>'></i>
                                            </asp:LinkButton>

                                            <a class="log-btn" href="javascript:void(0);" title="Log History">
                                                <i class="ti ti-history"></i>
                                            </a>

                                        </div>
                                    </td>

                                    <td class="text-center">
                                        <a class="role-btn" href='<%# "admin-user-permissions.aspx?id=" + Eval("UserID") %>' title="Rol Yetki">
                                            <i class="ti ti-shield-lock"></i>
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

                    <div class="pager-wrap mt-4">
                        <asp:Button ID="btnPrev" runat="server" CssClass="btn btn-sm btn-outline-secondary" Text="Önceki" OnClick="btnPrev_Click" />
                        <asp:Button ID="btnNext" runat="server" CssClass="btn btn-sm btn-outline-secondary" Text="Sonraki" OnClick="btnNext_Click" />
                    </div>
                </div>
            </asp:Panel>

        </div>
    </div>
</div>

<script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>

<script>
    function setStatusFilter(status) {
        __doPostBack('StatusFilter', status);
    }
</script>

</asp:Content>
