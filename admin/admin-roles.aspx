<%@ Page Title="Rol Yönetimi" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="admin-roles.aspx.cs" Inherits="primeonx_next.admin.admin_roles" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>

    <style>
        .admin-role-ui {
            --px-bg: linear-gradient(180deg,#f8fbff 0%,#f4f7fb 100%);
            --px-card-radius: 22px;
            --px-border: 1px solid #e9eef5;
            --px-shadow: 0 16px 34px rgba(15,23,42,.06);
            --px-muted: #64748b;
            --px-title: #0f172a;
            --px-accent: #2563eb;
            --px-accent-2: #38bdf8;
        }

        .admin-role-ui.page-wrapper,
        .page-wrapper.admin-role-ui {
            background: var(--px-bg);
        }

        .admin-role-ui .container-fluid {
            padding-top: 10px;
            padding-bottom: 24px;
        }

        .admin-role-ui .page-title-box {
            margin-bottom: 22px;
        }

        .admin-role-ui .page-title {
            font-size: 1.55rem;
            font-weight: 800;
            color: var(--px-title);
            letter-spacing: -.02em;
        }

        .admin-role-ui .page-subtitle {
            color: var(--px-muted);
            font-size: .95rem;
            margin-top: 6px;
        }

        .admin-role-ui .breadcrumb {
            background: transparent;
            margin-bottom: 0;
        }

        .admin-role-ui .breadcrumb-item,
        .admin-role-ui .breadcrumb-item a {
            color: var(--px-muted);
            text-decoration: none;
        }

        .admin-role-ui .card {
            border: var(--px-border);
            border-radius: var(--px-card-radius);
            box-shadow: var(--px-shadow);
            overflow: hidden;
            background: #fff;
        }

        .admin-role-ui .card-header {
            background: linear-gradient(180deg,#ffffff 0%,#fafcff 100%);
            border-bottom: 1px solid #edf2f7;
            padding: 1rem 1.2rem;
        }

        .admin-role-ui .card-body {
            padding: 1.2rem;
        }

        .admin-role-ui .form-label,
        .admin-role-ui label {
            font-weight: 700;
            color: #334155;
            margin-bottom: .5rem;
        }

        .admin-role-ui .form-control,
        .admin-role-ui .form-select,
        .admin-role-ui select {
            border-radius: 14px;
            border: 1px solid #d9e2ec;
            min-height: 46px;
            box-shadow: none;
        }

        .admin-role-ui .form-control:focus,
        .admin-role-ui .form-select:focus,
        .admin-role-ui select:focus {
            border-color: rgba(37,99,235,.45);
            box-shadow: 0 0 0 .22rem rgba(37,99,235,.10);
        }

        .admin-role-ui .btn {
            border-radius: 14px;
            font-weight: 700;
            padding: .7rem 1rem;
        }

        .admin-role-ui .btn-primary {
            box-shadow: 0 12px 22px rgba(37,99,235,.18);
        }

        .admin-role-ui .ar-hero {
            position: relative;
            overflow: hidden;
            border-radius: 28px;
            background: linear-gradient(135deg,#0f172a 0%,#1d4ed8 58%,#38bdf8 100%);
            color: #fff;
            padding: 24px;
            margin-bottom: 18px;
            box-shadow: 0 24px 48px rgba(2,6,23,.16);
        }

        .admin-role-ui .ar-hero:before {
            content: "";
            position: absolute;
            right: -36px;
            top: -36px;
            width: 170px;
            height: 170px;
            border-radius: 50%;
            background: rgba(255,255,255,.08);
        }

        .admin-role-ui .ar-hero:after {
            content: "";
            position: absolute;
            right: 72px;
            bottom: -68px;
            width: 180px;
            height: 180px;
            border-radius: 50%;
            background: rgba(255,255,255,.06);
        }

        .admin-role-ui .ar-hero-inner {
            position: relative;
            z-index: 2;
            display: grid;
            grid-template-columns: 1.25fr .9fr;
            gap: 18px;
            align-items: stretch;
        }

        .admin-role-ui .ar-kicker {
            font-size: .82rem;
            letter-spacing: .08em;
            text-transform: uppercase;
            opacity: .86;
            margin-bottom: 10px;
            font-weight: 700;
        }

        .admin-role-ui .ar-title {
            font-size: 1.85rem;
            line-height: 1.2;
            font-weight: 800;
            margin: 0 0 12px 0;
        }

        .admin-role-ui .ar-text {
            max-width: 760px;
            color: rgba(255,255,255,.9);
            margin-bottom: 14px;
        }

        .admin-role-ui .ar-chip-row {
            display: flex;
            flex-wrap: wrap;
            gap: 10px;
        }

        .admin-role-ui .ar-chip {
            display: inline-flex;
            align-items: center;
            gap: 8px;
            padding: 9px 12px;
            border-radius: 999px;
            background: rgba(255,255,255,.13);
            border: 1px solid rgba(255,255,255,.16);
            backdrop-filter: blur(4px);
            font-size: .92rem;
        }

        .admin-role-ui .ar-side-card {
            background: rgba(255,255,255,.12);
            border: 1px solid rgba(255,255,255,.16);
            border-radius: 18px;
            padding: 18px;
            backdrop-filter: blur(6px);
            display: flex;
            flex-direction: column;
            justify-content: space-between;
            min-height: 100%;
        }

        .admin-role-ui .ar-side-label {
            font-size: .88rem;
            opacity: .84;
            margin-bottom: 8px;
        }

        .admin-role-ui .ar-side-value {
            font-size: 1.7rem;
            font-weight: 800;
            line-height: 1;
            margin-bottom: 10px;
        }

        .admin-role-ui .ar-side-sub {
            font-size: .95rem;
            opacity: .92;
        }

        .admin-role-ui .ar-soft-box {
            background: linear-gradient(180deg,#f8fbff 0%,#ffffff 100%);
            border: 1px solid #e8eef6;
            border-radius: 18px;
            padding: 18px;
        }

        .admin-role-ui .ar-section-title {
            font-size: 1rem;
            font-weight: 800;
            color: #111827;
            margin: 0 0 12px 0;
        }

        .admin-role-ui .ar-helper {
            color: #64748b;
            font-size: .9rem;
            line-height: 1.55;
        }

        .admin-role-ui .ar-stat-row {
            display: grid;
            grid-template-columns: repeat(2,minmax(0,1fr));
            gap: 12px;
            margin-bottom: 14px;
        }

        .admin-role-ui .ar-stat {
            border: 1px solid #e8eef6;
            border-radius: 16px;
            background: #fff;
            padding: 14px;
        }

        .admin-role-ui .ar-stat-label {
            font-size: .78rem;
            font-weight: 800;
            text-transform: uppercase;
            letter-spacing: .04em;
            color: #64748b;
            margin-bottom: 6px;
        }

        .admin-role-ui .ar-stat-value {
            font-size: 1.2rem;
            font-weight: 800;
            color: #0f172a;
        }

        .admin-role-ui .ar-status {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            min-height: 34px;
            padding: 7px 12px;
            border-radius: 999px;
            font-size: .78rem;
            font-weight: 800;
            white-space: nowrap;
        }

        .admin-role-ui .status-active {
            background: #dcfce7;
            color: #166534;
        }

        .admin-role-ui .status-passive {
            background: #fee2e2;
            color: #b91c1c;
        }

        .admin-role-ui .table-wrap {
            overflow: auto;
        }

        .admin-role-ui .table {
            margin-bottom: 0;
        }

        .admin-role-ui .table thead th {
            color: #64748b;
            font-size: .78rem;
            text-transform: uppercase;
            letter-spacing: .05em;
            border-bottom-width: 1px;
            white-space: nowrap;
        }

        .admin-role-ui .table td {
            vertical-align: middle;
            border-color: #edf2f7;
        }

        .admin-role-ui .ar-role-name {
            font-weight: 800;
            color: #0f172a;
        }

        .admin-role-ui .ar-role-id {
            font-size: .78rem;
            color: #64748b;
            margin-top: 2px;
        }

        .admin-role-ui .ar-search-bar {
            display: flex;
            gap: 10px;
            flex-wrap: wrap;
        }

        .admin-role-ui .ar-search-bar .form-control {
            min-width: 220px;
        }

        .admin-role-ui .empty-box {
            border: 1px dashed #dbe3ee;
            border-radius: 18px;
            padding: 30px 20px;
            text-align: center;
            color: #64748b;
            background: #fbfdff;
        }

        @media (max-width: 991.98px) {
            .admin-role-ui .page-title-box .float-end {
                float: none !important;
                margin-bottom: .75rem;
            }

            .admin-role-ui .ar-hero-inner {
                grid-template-columns: 1fr;
            }
        }

        @media (max-width: 575.98px) {
            .admin-role-ui .ar-title {
                font-size: 1.5rem;
            }

            .admin-role-ui .ar-stat-row {
                grid-template-columns: 1fr;
            }

            .admin-role-ui .ar-search-bar {
                flex-direction: column;
            }

            .admin-role-ui .ar-search-bar .form-control {
                width: 100% !important;
                min-width: 0;
            }
        }
    </style>

    <div class="page-wrapper admin-role-ui">
        <div class="page-content-tab">
            <div class="container-fluid">

                <div class="row">
                    <div class="col-sm-12">
                        <div class="page-title-box">
                            <div class="float-end">
                                <ol class="breadcrumb">
                                    <li class="breadcrumb-item"><a href="<%= ResolveUrl("~/dashboard/dashboard.aspx") %>">Ana Sayfa</a></li>
                                    <li class="breadcrumb-item"><a href="<%= ResolveUrl("~/admin/admin-users.aspx") %>">Kullanıcı Yönetimi</a></li>
                                    <li class="breadcrumb-item active">Rol Yönetimi</li>
                                </ol>
                            </div>
                            <h4 class="page-title">Rol Yönetimi</h4>
                            <div class="page-subtitle">Rolleri oluştur, düzenle ve yetki sayfalarına hızlı geçiş yap.</div>
                        </div>
                    </div>
                </div>

                <div class="ar-hero">
                    <div class="ar-hero-inner">
                        <div>
                            <div class="ar-kicker">Admin Paneli</div>
                            <div class="ar-title">Rol yapısını tek merkezden yönet</div>
                            <div class="ar-text">
                                Yeni roller oluşturabilir, mevcut rolleri güncelleyebilir ve ilgili permission ekranına hızlıca geçebilirsin.
                            </div>
                            <div class="ar-chip-row">
                                <span class="ar-chip">Rol ekleme</span>
                                <span class="ar-chip">Aktif / pasif yönetimi</span>
                                <span class="ar-chip">Permission sayfasına hızlı geçiş</span>
                            </div>
                        </div>

                        <div class="ar-side-card">
                            <div>
                                <div class="ar-side-label">Yönetim akışı</div>
                                <div class="ar-side-value">RBAC</div>
                                <div class="ar-side-sub">Önce rolü oluştur, sonra yetkileri role bağla.</div>
                            </div>
                            <div class="ar-side-sub">Kullanıcıya tek tek yetki vermek yerine rol mantığını koruyan düzen.</div>
                        </div>
                    </div>
                </div>

                <div class="row g-4">
                    <div class="col-lg-4">
                        <div class="card">
                            <div class="card-header">
                                <h5 class="mb-0 fw-bold">Rol Formu</h5>
                            </div>
                            <div class="card-body">

                                <div class="ar-stat-row">
                                    <div class="ar-stat">
                                        <div class="ar-stat-label">İşlem</div>
                                        <div class="ar-stat-value">Oluştur / Güncelle</div>
                                    </div>
                                    <div class="ar-stat">
                                        <div class="ar-stat-label">Bağlantı</div>
                                        <div class="ar-stat-value">Permission</div>
                                    </div>
                                </div>

                                <div class="ar-soft-box">
                                    <asp:HiddenField ID="hfRoleId" runat="server" Value="0" />

                                    <div class="mb-3">
                                        <label class="form-label">Rol Adı</label>
                                        <asp:TextBox ID="txtRoleName" runat="server" CssClass="form-control" placeholder="Örn: manager"></asp:TextBox>
                                    </div>

                                    <div class="mb-3">
                                        <div class="form-check">
                                            <asp:CheckBox ID="chkIsActive" runat="server" CssClass="form-check-input" Checked="true" />
                                            <label class="form-check-label fw-semibold" for="<%= chkIsActive.ClientID %>">Rol aktif olsun</label>
                                        </div>
                                    </div>

                                    <div class="d-flex gap-2 flex-wrap">
                                        <asp:Button ID="btnSave" runat="server" CssClass="btn btn-primary" Text="Rolü Kaydet" OnClick="btnSave_Click" />
                                        <asp:Button ID="btnClear" runat="server" CssClass="btn btn-light" Text="Temizle" CausesValidation="false" OnClick="btnClear_Click" />
                                    </div>
                                </div>

                                <div class="ar-soft-box mt-3">
                                    <div class="ar-section-title">Sonraki adım</div>
                                    <div class="ar-helper">
                                        Bu ekranda rolü yönetirsin. Permission atamaları ayrı sayfadan yapılır.
                                    </div>
                                    <div class="mt-3">
                                        <a href="<%= ResolveUrl("~/admin/admin-role-permissions.aspx") %>" class="btn btn-outline-secondary">
                                            Role Permission Sayfasına Git
                                        </a>
                                    </div>
                                </div>

                            </div>
                        </div>
                    </div>

                    <div class="col-lg-8">
                        <div class="card">
                            <div class="card-header d-flex justify-content-between align-items-center flex-wrap gap-2">
                                <div>
                                    <h5 class="mb-0 fw-bold">Rol Listesi</h5>
                                </div>

                                <div class="ar-search-bar">
                                    <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control form-control-sm" placeholder="Rol ara..." Width="220"></asp:TextBox>
                                    <asp:Button ID="btnSearch" runat="server" CssClass="btn btn-sm btn-outline-primary" Text="Ara" OnClick="btnSearch_Click" />
                                    <asp:Button ID="btnRefresh" runat="server" CssClass="btn btn-sm btn-outline-dark" Text="Yenile" OnClick="btnRefresh_Click" />
                                </div>
                            </div>

                            <div class="card-body">
                                <asp:Panel ID="pnlEmpty" runat="server" Visible="false">
                                    <div class="empty-box">
                                        Kayıtlı rol bulunamadı.
                                    </div>
                                </asp:Panel>

                                <div class="table-wrap">
                                    <asp:GridView ID="gvRoles" runat="server"
                                        AutoGenerateColumns="false"
                                        CssClass="table table-hover align-middle"
                                        GridLines="None"
                                        OnRowCommand="gvRoles_RowCommand"
                                        OnRowDataBound="gvRoles_RowDataBound"
                                        DataKeyNames="RoleId">

                                        <Columns>
                                            <asp:TemplateField HeaderText="#">
                                                <ItemStyle Width="80" />
                                                <ItemTemplate>
                                                    <div class="ar-role-name">#<%# Eval("RoleId") %></div>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Rol">
                                                <ItemTemplate>
                                                    <div class="ar-role-name"><%# Eval("RoleName") %></div>
                                                    <div class="ar-role-id">Rol kaydı</div>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Durum">
                                                <ItemStyle Width="140" />
                                                <ItemTemplate>
                                                    <asp:Literal ID="litStatus" runat="server"></asp:Literal>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Permission">
                                                <ItemStyle Width="160" />
                                                <ItemTemplate>
                                                    <asp:PlaceHolder ID="phPermissionLink" runat="server" Visible='<%# !string.Equals(Convert.ToString(Eval("RoleName")), "superuser", StringComparison.OrdinalIgnoreCase) %>'>
                                                        <a class="btn btn-sm btn-outline-secondary" href='<%# ResolveUrl("~/admin/admin-role-permissions.aspx?roleId=" + Eval("RoleId")) %>'>Yetkiler</a>
                                                    </asp:PlaceHolder>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="İşlem">
                                                <ItemStyle Width="240" />
                                                <ItemTemplate>
                                                    <div class="d-flex gap-2 flex-wrap">
                                                        <asp:LinkButton ID="btnEdit" runat="server"
                                                            CssClass="btn btn-sm btn-outline-primary"
                                                            CommandName="EditRole"
                                                            CommandArgument='<%# Eval("RoleId") %>'>
                                                            Düzenle
                                                        </asp:LinkButton>

                                                        <asp:LinkButton ID="btnToggle" runat="server"
                                                            CssClass="btn btn-sm btn-outline-danger"
                                                            CommandName="ToggleStatus"
                                                            CommandArgument='<%# Eval("RoleId") %>'
                                                            OnClientClick="return confirm('Bu rolün durumunu değiştirmek istediğinize emin misiniz?');">
                                                            Aktif/Pasif
                                                        </asp:LinkButton>
                                                    </div>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

            </div>
        </div>
    </div>

</asp:Content>