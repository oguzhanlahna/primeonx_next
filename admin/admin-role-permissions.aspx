<%@ Page Title="Role Permissions" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="admin-role-permissions.aspx.cs" Inherits="primeonx_next.admin.admin_role_permissions" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>

    <style>
        .admin-role-perm-ui {
            --px-bg: linear-gradient(180deg,#f8fbff 0%,#f4f7fb 100%);
            --px-card-radius: 22px;
            --px-border: 1px solid #e9eef5;
            --px-shadow: 0 16px 34px rgba(15,23,42,.06);
            --px-muted: #64748b;
            --px-title: #0f172a;
            --px-accent: #2563eb;
        }

        .admin-role-perm-ui.page-wrapper,
        .page-wrapper.admin-role-perm-ui {
            background: var(--px-bg);
        }

        .admin-role-perm-ui .container-fluid {
            padding-top: 10px;
            padding-bottom: 24px;
        }

        .admin-role-perm-ui .page-title-box {
            margin-bottom: 22px;
        }

        .admin-role-perm-ui .page-title {
            font-size: 1.55rem;
            font-weight: 800;
            color: var(--px-title);
            letter-spacing: -.02em;
        }

        .admin-role-perm-ui .page-subtitle {
            color: var(--px-muted);
            font-size: .95rem;
            margin-top: 6px;
        }

        .admin-role-perm-ui .breadcrumb {
            background: transparent;
            margin-bottom: 0;
        }

        .admin-role-perm-ui .breadcrumb-item,
        .admin-role-perm-ui .breadcrumb-item a {
            color: var(--px-muted);
            text-decoration: none;
        }

        .admin-role-perm-ui .card {
            border: var(--px-border);
            border-radius: var(--px-card-radius);
            box-shadow: var(--px-shadow);
            overflow: hidden;
            background: #fff;
        }

        .admin-role-perm-ui .card-header {
            background: linear-gradient(180deg,#ffffff 0%,#fafcff 100%);
            border-bottom: 1px solid #edf2f7;
            padding: 1rem 1.2rem;
        }

        .admin-role-perm-ui .card-body {
            padding: 1.2rem;
        }

        .admin-role-perm-ui .form-label,
        .admin-role-perm-ui label {
            font-weight: 700;
            color: #334155;
            margin-bottom: .5rem;
        }

        .admin-role-perm-ui .form-control,
        .admin-role-perm-ui .form-select,
        .admin-role-perm-ui select {
            border-radius: 14px;
            border: 1px solid #d9e2ec;
            min-height: 46px;
            box-shadow: none;
        }

        .admin-role-perm-ui .form-control:focus,
        .admin-role-perm-ui .form-select:focus,
        .admin-role-perm-ui select:focus {
            border-color: rgba(37,99,235,.45);
            box-shadow: 0 0 0 .22rem rgba(37,99,235,.10);
        }

        .admin-role-perm-ui .btn {
            border-radius: 14px;
            font-weight: 700;
            padding: .7rem 1rem;
        }

        .admin-role-perm-ui .btn-primary {
            box-shadow: 0 12px 22px rgba(37,99,235,.18);
        }

        .admin-role-perm-ui .rp-hero {
            position: relative;
            overflow: hidden;
            border-radius: 28px;
            background: linear-gradient(135deg,#0f172a 0%,#1d4ed8 58%,#38bdf8 100%);
            color: #fff;
            padding: 24px;
            margin-bottom: 18px;
            box-shadow: 0 24px 48px rgba(2,6,23,.16);
        }

        .admin-role-perm-ui .rp-hero:before {
            content: "";
            position: absolute;
            right: -36px;
            top: -36px;
            width: 170px;
            height: 170px;
            border-radius: 50%;
            background: rgba(255,255,255,.08);
        }

        .admin-role-perm-ui .rp-hero:after {
            content: "";
            position: absolute;
            right: 72px;
            bottom: -68px;
            width: 180px;
            height: 180px;
            border-radius: 50%;
            background: rgba(255,255,255,.06);
        }

        .admin-role-perm-ui .rp-hero-inner {
            position: relative;
            z-index: 2;
            display: grid;
            grid-template-columns: 1.25fr .9fr;
            gap: 18px;
        }

        .admin-role-perm-ui .rp-kicker {
            font-size: .82rem;
            letter-spacing: .08em;
            text-transform: uppercase;
            opacity: .86;
            margin-bottom: 10px;
            font-weight: 700;
        }

        .admin-role-perm-ui .rp-title {
            font-size: 1.8rem;
            line-height: 1.2;
            font-weight: 800;
            margin: 0 0 12px 0;
        }

        .admin-role-perm-ui .rp-text {
            max-width: 760px;
            color: rgba(255,255,255,.9);
            margin-bottom: 14px;
        }

        .admin-role-perm-ui .rp-chip-row {
            display: flex;
            flex-wrap: wrap;
            gap: 10px;
        }

        .admin-role-perm-ui .rp-chip {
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

        .admin-role-perm-ui .rp-side-card {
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

        .admin-role-perm-ui .rp-side-label {
            font-size: .88rem;
            opacity: .84;
            margin-bottom: 8px;
        }

        .admin-role-perm-ui .rp-side-value {
            font-size: 1.55rem;
            font-weight: 800;
            line-height: 1.1;
            margin-bottom: 10px;
        }

        .admin-role-perm-ui .rp-side-sub {
            font-size: .95rem;
            opacity: .92;
        }

        .admin-role-perm-ui .rp-soft-box {
            background: linear-gradient(180deg,#f8fbff 0%,#ffffff 100%);
            border: 1px solid #e8eef6;
            border-radius: 18px;
            padding: 18px;
        }

        .admin-role-perm-ui .rp-note {
            color: #64748b;
            font-size: .9rem;
            line-height: 1.6;
        }

        .admin-role-perm-ui .empty-box {
            border: 1px dashed #dbe3ee;
            border-radius: 18px;
            padding: 30px 20px;
            text-align: center;
            color: #64748b;
            background: #fbfdff;
        }

        .admin-role-perm-ui .perm-group {
            border: 1px solid #e8eef6;
            border-radius: 18px;
            margin-bottom: 16px;
            overflow: hidden;
            background: #fff;
        }

        .admin-role-perm-ui .perm-group-header {
            background: linear-gradient(180deg,#ffffff 0%,#fbfdff 100%);
            border-bottom: 1px solid #eef2f7;
            padding: 14px 18px;
            font-weight: 800;
            text-transform: uppercase;
            font-size: .76rem;
            color: #475569;
            letter-spacing: .08em;
        }

        .admin-role-perm-ui .perm-group-body {
            padding: 8px 18px;
        }

        .admin-role-perm-ui .perm-item {
            display: flex;
            align-items: flex-start;
            gap: 12px;
            padding: 14px 0;
            border-bottom: 1px dashed #edf1f5;
        }

        .admin-role-perm-ui .perm-item:last-child {
            border-bottom: none;
        }

        .admin-role-perm-ui .perm-check {
            width: 42px;
            height: 42px;
            border-radius: 12px;
            background: #eff6ff;
            border: 1px solid #dbeafe;
            display: flex;
            align-items: center;
            justify-content: center;
            flex-shrink: 0;
            margin-top: 2px;
        }

        .admin-role-perm-ui .perm-title {
            font-weight: 800;
            color: #0f172a;
            font-size: .98rem;
            line-height: 1.4;
        }

        .admin-role-perm-ui .perm-key {
            color: #64748b;
            font-size: .82rem;
            margin-top: 4px;
            word-break: break-all;
        }

        .admin-role-perm-ui .perm-selected-role {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            min-height: 34px;
            padding: 7px 12px;
            border-radius: 999px;
            font-size: .82rem;
            font-weight: 800;
            background: #eef4ff;
            color: #2952cc;
        }

        .admin-role-perm-ui .sticky-actions {
            position: sticky;
            bottom: 12px;
            z-index: 10;
            background: rgba(255,255,255,.92);
            backdrop-filter: blur(8px);
            padding-top: 12px;
        }

        @media (max-width: 991.98px) {
            .admin-role-perm-ui .page-title-box .float-end {
                float: none !important;
                margin-bottom: .75rem;
            }

            .admin-role-perm-ui .rp-hero-inner {
                grid-template-columns: 1fr;
            }
        }
    </style>

    <div class="page-wrapper admin-role-perm-ui">
        <div class="page-content-tab">
            <div class="container-fluid">

                <div class="row">
                    <div class="col-sm-12">
                        <div class="page-title-box">
                            <div class="float-end">
                                <ol class="breadcrumb">
                                    <li class="breadcrumb-item"><a href="<%= ResolveUrl("~/dashboard/dashboard.aspx") %>">Ana Sayfa</a></li>
                                    <li class="breadcrumb-item"><a href="<%= ResolveUrl("~/admin/admin-users.aspx") %>">Kullanıcı Yönetimi</a></li>
                                    <li class="breadcrumb-item"><a href="<%= ResolveUrl("~/admin/admin-roles.aspx") %>">Rol Yönetimi</a></li>
                                    <li class="breadcrumb-item active">Role Permission</li>
                                </ol>
                            </div>
                            <h4 class="page-title">Role Permission Yönetimi</h4>
                            <div class="page-subtitle">Seçilen role hangi permissionların ait olduğunu yönet.</div>
                        </div>
                    </div>
                </div>

                <div class="rp-hero">
                    <div class="rp-hero-inner">
                        <div>
                            <div class="rp-kicker">Yetki Yapısı</div>
                            <div class="rp-title">Role bağlı permission listesini düzenle</div>
                            <div class="rp-text">
                                İlgili role ait izinleri tek ekrandan açıp kapatabilir, kategori bazında daha rahat yönetebilirsin.
                            </div>
                            <div class="rp-chip-row">
                                <span class="rp-chip">Kategori bazlı görünüm</span>
                                <span class="rp-chip">Hızlı seçim</span>
                                <span class="rp-chip">Role özel atama</span>
                            </div>
                        </div>

                        <div class="rp-side-card">
                            <div>
                                <div class="rp-side-label">Akış</div>
                                <div class="rp-side-value">Rol Seç → Permissionları Yükle</div>
                                <div class="rp-side-sub">Kaydettiğinde seçilen role izinler işlenir.</div>
                            </div>
                            <div class="rp-side-sub">Bu yapı kullanıcı bazlı değil, doğrudan rol bazlı çalışır.</div>
                        </div>
                    </div>
                </div>

                <div class="row g-4">
                    <div class="col-lg-4">
                        <div class="card">
                            <div class="card-header">
                                <h5 class="mb-0 fw-bold">Rol Seçimi</h5>
                            </div>
                            <div class="card-body">
                                <div class="rp-soft-box">
                                    <div class="mb-3">
                                        <label class="form-label">Rol</label>
                                        <asp:DropDownList ID="ddlRoles" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlRoles_SelectedIndexChanged"></asp:DropDownList>
                                    </div>

                                    <div class="d-flex gap-2 flex-wrap">
                                        <asp:Button ID="btnLoadPermissions" runat="server" CssClass="btn btn-primary" Text="Permissionları Yükle" OnClick="btnLoadPermissions_Click" />
                                        <asp:Button ID="btnBackRoles" runat="server" CssClass="btn btn-light" Text="Rol Sayfası" PostBackUrl="~/admin/admin-roles.aspx" CausesValidation="false" />
                                    </div>
                                </div>

                                <div class="rp-soft-box mt-3">
                                    <div class="fw-bold mb-2">Bilgi</div>
                                    <div class="rp-note">
                                        Bu sayfa sadece superuser tarafından kullanılabilir.<br />
                                        İşaretlenen permissionlar kaydedildiğinde seçilen role atanır, işareti kaldırılanlar silinir.
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="col-lg-8">
                        <div class="card">
                            <div class="card-header d-flex justify-content-between align-items-center flex-wrap gap-2">
                                <div>
                                    <h5 class="mb-0 fw-bold">Permission Listesi</h5>
                                </div>
                                <div>
                                    Seçili Rol:
                                    <span class="perm-selected-role">
                                        <asp:Literal ID="litSelectedRole" runat="server" Text="-"></asp:Literal>
                                    </span>
                                </div>
                            </div>

                            <div class="card-body">
                                <asp:Panel ID="pnlEmpty" runat="server" Visible="false">
                                    <div class="empty-box">
                                        Görüntülenecek permission bulunamadı.
                                    </div>
                                </asp:Panel>

                                <asp:Panel ID="pnlPermissions" runat="server" Visible="false">
                                    <asp:Repeater ID="rptCategories" runat="server" OnItemDataBound="rptCategories_ItemDataBound">
                                        <ItemTemplate>
                                            <div class="perm-group">
                                                <div class="perm-group-header">
                                                    <%# Eval("CategoryName") %>
                                                </div>

                                                <div class="perm-group-body">
                                                    <asp:HiddenField ID="hfCategory" runat="server" Value='<%# Eval("CategoryName") %>' />

                                                    <asp:Repeater ID="rptPermissionItems" runat="server">
                                                        <ItemTemplate>
                                                            <div class="perm-item">
                                                                <div class="perm-check">
                                                                    <asp:CheckBox ID="chkPermission" runat="server" />
                                                                    <asp:HiddenField ID="hfPermissionId" runat="server" Value='<%# Eval("PermissionId") %>' />
                                                                </div>

                                                                <div class="flex-grow-1">
                                                                    <div class="perm-title"><%# Eval("PermissionName") %></div>
                                                                    <div class="perm-key"><%# Eval("PermissionKey") %></div>
                                                                </div>
                                                            </div>
                                                        </ItemTemplate>
                                                    </asp:Repeater>
                                                </div>
                                            </div>
                                        </ItemTemplate>
                                    </asp:Repeater>

                                    <div class="sticky-actions">
                                        <div class="d-flex gap-2 flex-wrap">
                                            <asp:Button ID="btnSave" runat="server" CssClass="btn btn-success" Text="Permissionları Kaydet" OnClick="btnSave_Click" />
                                            <asp:Button ID="btnReload" runat="server" CssClass="btn btn-outline-secondary" Text="Tekrar Yükle" OnClick="btnReload_Click" />
                                        </div>
                                    </div>
                                </asp:Panel>
                            </div>
                        </div>
                    </div>
                </div>

            </div>
        </div>
    </div>

</asp:Content>