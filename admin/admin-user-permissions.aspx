<%@ Page Title="Kullanıcı Özel Yetkileri" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="admin-user-permissions.aspx.cs" Inherits="primeonx_next.admin_user_permissions" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>

    <style>
        .admin-user-perm-ui {
            --px-bg: linear-gradient(180deg,#f8fbff 0%,#f4f7fb 100%);
            --px-card-radius: 22px;
            --px-border: 1px solid #e9eef5;
            --px-shadow: 0 16px 34px rgba(15,23,42,.06);
            --px-muted: #64748b;
            --px-title: #0f172a;
            --px-accent: #2563eb;
        }

        .admin-user-perm-ui.page-wrapper,
        .page-wrapper.admin-user-perm-ui {
            background: var(--px-bg);
        }

        .admin-user-perm-ui .container-fluid {
            padding-top: 10px;
            padding-bottom: 24px;
        }

        .admin-user-perm-ui .page-title-box {
            margin-bottom: 22px;
        }

        .admin-user-perm-ui .page-title {
            font-size: 1.55rem;
            font-weight: 800;
            color: var(--px-title);
            letter-spacing: -.02em;
        }

        .admin-user-perm-ui .page-subtitle {
            color: var(--px-muted);
            font-size: .95rem;
            margin-top: 6px;
        }

        .admin-user-perm-ui .breadcrumb {
            background: transparent;
            margin-bottom: 0;
        }

        .admin-user-perm-ui .breadcrumb-item,
        .admin-user-perm-ui .breadcrumb-item a {
            color: var(--px-muted);
            text-decoration: none;
        }

        .admin-user-perm-ui .card {
            border: var(--px-border);
            border-radius: var(--px-card-radius);
            box-shadow: var(--px-shadow);
            overflow: hidden;
            background: #fff;
        }

        .admin-user-perm-ui .card-header {
            background: linear-gradient(180deg,#ffffff 0%,#fafcff 100%);
            border-bottom: 1px solid #edf2f7;
            padding: 1rem 1.2rem;
        }

        .admin-user-perm-ui .card-body {
            padding: 1.2rem;
        }

        .admin-user-perm-ui .btn {
            border-radius: 14px;
            font-weight: 700;
            padding: .7rem 1rem;
        }

        .admin-user-perm-ui .up-hero {
            position: relative;
            overflow: hidden;
            border-radius: 28px;
            background: linear-gradient(135deg,#0f172a 0%,#1d4ed8 58%,#38bdf8 100%);
            color: #fff;
            padding: 24px;
            margin-bottom: 18px;
            box-shadow: 0 24px 48px rgba(2,6,23,.16);
        }

        .admin-user-perm-ui .up-hero:before {
            content: "";
            position: absolute;
            right: -36px;
            top: -36px;
            width: 170px;
            height: 170px;
            border-radius: 50%;
            background: rgba(255,255,255,.08);
        }

        .admin-user-perm-ui .up-hero:after {
            content: "";
            position: absolute;
            right: 72px;
            bottom: -68px;
            width: 180px;
            height: 180px;
            border-radius: 50%;
            background: rgba(255,255,255,.06);
        }

        .admin-user-perm-ui .up-hero-inner {
            position: relative;
            z-index: 2;
            display: grid;
            grid-template-columns: 1.3fr .85fr;
            gap: 18px;
        }

        .admin-user-perm-ui .up-kicker {
            font-size: .82rem;
            letter-spacing: .08em;
            text-transform: uppercase;
            opacity: .86;
            margin-bottom: 10px;
            font-weight: 700;
        }

        .admin-user-perm-ui .up-title {
            font-size: 1.8rem;
            line-height: 1.2;
            font-weight: 800;
            margin: 0 0 12px 0;
        }

        .admin-user-perm-ui .up-text {
            max-width: 760px;
            color: rgba(255,255,255,.9);
            margin-bottom: 14px;
        }

        .admin-user-perm-ui .up-chip-row {
            display: flex;
            flex-wrap: wrap;
            gap: 10px;
        }

        .admin-user-perm-ui .up-chip {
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

        .admin-user-perm-ui .up-side-card {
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

        .admin-user-perm-ui .up-side-label {
            font-size: .88rem;
            opacity: .84;
            margin-bottom: 8px;
        }

        .admin-user-perm-ui .up-side-value {
            font-size: 1.55rem;
            font-weight: 800;
            line-height: 1.1;
            margin-bottom: 10px;
        }

        .admin-user-perm-ui .up-side-sub {
            font-size: .95rem;
            opacity: .92;
        }

        .admin-user-perm-ui .user-summary {
            display: flex;
            align-items: center;
            gap: 14px;
            background: linear-gradient(180deg,#f8fbff 0%,#ffffff 100%);
            border: 1px solid #e8eef6;
            border-radius: 18px;
            padding: 18px;
        }

        .admin-user-perm-ui .user-avatar {
            width: 70px;
            height: 70px;
            border-radius: 18px;
            background: linear-gradient(135deg,#2563eb,#38bdf8);
            color: #fff;
            display: flex;
            align-items: center;
            justify-content: center;
            font-weight: 800;
            font-size: 1.25rem;
            flex-shrink: 0;
            box-shadow: 0 10px 24px rgba(37,99,235,.22);
        }

        .admin-user-perm-ui .user-name {
            font-size: 1.2rem;
            font-weight: 800;
            color: #111827;
            line-height: 1.2;
        }

        .admin-user-perm-ui .user-meta {
            color: #64748b;
            font-size: .88rem;
            margin-top: 4px;
        }

        .admin-user-perm-ui .info-box {
            background: #fffdf0;
            border: 1px solid #f5e6a8;
            color: #7c5d00;
            border-radius: 16px;
            padding: 14px 16px;
            font-size: .9rem;
            line-height: 1.65;
        }

        .admin-user-perm-ui .empty-box {
            border: 1px dashed #dbe3ee;
            border-radius: 18px;
            padding: 30px 20px;
            text-align: center;
            color: #64748b;
            background: #fbfdff;
        }

        .admin-user-perm-ui .perm-group {
            border: 1px solid #e8eef6;
            border-radius: 18px;
            margin-bottom: 16px;
            overflow: hidden;
            background: #fff;
        }

        .admin-user-perm-ui .perm-group-header {
            background: linear-gradient(180deg,#ffffff 0%,#fbfdff 100%);
            border-bottom: 1px solid #eef2f7;
            padding: 14px 18px;
            font-weight: 800;
            text-transform: uppercase;
            font-size: .76rem;
            color: #475569;
            letter-spacing: .08em;
        }

        .admin-user-perm-ui .perm-group-body {
            padding: 8px 18px;
        }

        .admin-user-perm-ui .perm-item {
            display: flex;
            align-items: flex-start;
            justify-content: space-between;
            gap: 16px;
            padding: 14px 0;
            border-bottom: 1px dashed #edf1f5;
        }

        .admin-user-perm-ui .perm-item:last-child {
            border-bottom: none;
        }

        .admin-user-perm-ui .perm-title {
            font-weight: 800;
            color: #0f172a;
            font-size: .98rem;
            line-height: 1.4;
        }

        .admin-user-perm-ui .perm-key {
            color: #64748b;
            font-size: .82rem;
            margin-top: 4px;
            word-break: break-all;
        }

        .admin-user-perm-ui .perm-role {
            color: #2563eb;
            font-size: .82rem;
            margin-top: 6px;
            font-weight: 700;
        }

        .admin-user-perm-ui .override-box {
            min-width: 240px;
            background: linear-gradient(180deg,#f8fbff 0%,#ffffff 100%);
            border: 1px solid #e8eef6;
            border-radius: 16px;
            padding: 12px 14px;
        }

        .admin-user-perm-ui .override-title {
            font-size: .72rem;
            font-weight: 800;
            color: #64748b;
            margin-bottom: 8px;
            text-transform: uppercase;
            letter-spacing: .08em;
        }

        .admin-user-perm-ui .sticky-actions {
            position: sticky;
            bottom: 12px;
            z-index: 10;
            background: rgba(255,255,255,.92);
            backdrop-filter: blur(8px);
            padding-top: 12px;
        }

        @media (max-width: 991.98px) {
            .admin-user-perm-ui .page-title-box .float-end {
                float: none !important;
                margin-bottom: .75rem;
            }

            .admin-user-perm-ui .up-hero-inner,
            .admin-user-perm-ui .perm-item {
                grid-template-columns: 1fr;
            }

            .admin-user-perm-ui .perm-item {
                flex-direction: column;
            }

            .admin-user-perm-ui .override-box {
                width: 100%;
                min-width: 0;
            }
        }

        @media (max-width: 575.98px) {
            .admin-user-perm-ui .up-title {
                font-size: 1.45rem;
            }
        }
    </style>

    <div class="page-wrapper admin-user-perm-ui">
        <div class="page-content-tab">
            <div class="container-fluid">

                <div class="row">
                    <div class="col-sm-12">
                        <div class="page-title-box">
                            <div class="float-end">
                                <ol class="breadcrumb">
                                    <li class="breadcrumb-item"><a href="<%= ResolveUrl("~/dashboard/dashboard.aspx") %>">Ana Sayfa</a></li>
                                    <li class="breadcrumb-item"><a href="<%= ResolveUrl("~/admin/admin-users.aspx") %>">Kullanıcı Yönetimi</a></li>
                                    <li class="breadcrumb-item active">Kullanıcı Özel Yetkileri</li>
                                </ol>
                            </div>
                            <h4 class="page-title">Kullanıcı Özel Yetkileri</h4>
                            <div class="page-subtitle">Rolü bozmadan kullanıcıya özel ek izin veya engel tanımla.</div>
                        </div>
                    </div>
                </div>

                <div class="up-hero">
                    <div class="up-hero-inner">
                        <div>
                            <div class="up-kicker">Override Mantığı</div>
                            <div class="up-title">Kullanıcı bazlı yetki istisnalarını yönet</div>
                            <div class="up-text">
                                Rol yapısını koruyup, sadece gerekli durumlarda kullanıcıya özel izin ver veya erişimi engelle.
                            </div>
                            <div class="up-chip-row">
                                <span class="up-chip">İzin Ver</span>
                                <span class="up-chip">Engelle</span>
                                <span class="up-chip">Rolü Kullan</span>
                            </div>
                        </div>

                        <div class="up-side-card">
                            <div>
                                <div class="up-side-label">Çalışma şekli</div>
                                <div class="up-side-value">Role ek override</div>
                                <div class="up-side-sub">Rol sonucu korunur, sadece kullanıcıya özel istisna uygulanır.</div>
                            </div>
                            <div class="up-side-sub">Temiz RBAC düzenini bozmadan esnek kontrol sağlar.</div>
                        </div>
                    </div>
                </div>

                <div class="row g-4">
                    <div class="col-lg-4">
                        <div class="card">
                            <div class="card-header">
                                <h5 class="mb-0 fw-bold">Kullanıcı Bilgisi</h5>
                            </div>
                            <div class="card-body">

                                <asp:HiddenField ID="hfUserId" runat="server" />

                                <div class="user-summary mb-3">
                                    <div class="user-avatar">
                                        <asp:Literal ID="litInitials" runat="server" Text="U"></asp:Literal>
                                    </div>
                                    <div>
                                        <div class="user-name">
                                            <asp:Literal ID="litFullName" runat="server" Text="-"></asp:Literal>
                                        </div>
                                        <div class="user-meta">
                                            E-Posta: <asp:Literal ID="litEmail" runat="server" Text="-"></asp:Literal>
                                        </div>
                                        <div class="user-meta">
                                            Telefon: <asp:Literal ID="litPhone" runat="server" Text="-"></asp:Literal>
                                        </div>
                                        <div class="user-meta">
                                            Rol: <asp:Literal ID="litRole" runat="server" Text="-"></asp:Literal>
                                        </div>
                                    </div>
                                </div>

                                <div class="info-box">
                                    Bu ekranda kullanıcıya özel override tanımlanır.<br />
                                    <strong>İzin Ver</strong> seçilirse role'de olmasa da kullanıcı erişir.<br />
                                    <strong>Engelle</strong> seçilirse role'de olsa bile kullanıcı erişemez.<br />
                                    Hiçbiri seçili değilse sistem normal rol yetkisini kullanır.
                                </div>

                                <div class="mt-3 d-flex gap-2 flex-wrap">
                                    <asp:Button ID="btnBackUsers" runat="server" CssClass="btn btn-light" Text="Kullanıcılara Dön" PostBackUrl="~/admin/admin-users.aspx" CausesValidation="false" />
                                    <asp:Button ID="btnGoRoles" runat="server" CssClass="btn btn-outline-secondary" Text="Rol Sayfasına Git" OnClick="btnGoRoles_Click" CausesValidation="false" />
                                </div>

                            </div>
                        </div>
                    </div>

                    <div class="col-lg-8">
                        <div class="card">
                            <div class="card-header">
                                <h5 class="mb-0 fw-bold">Permission Override Listesi</h5>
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
                                                    <asp:Repeater ID="rptPermissionItems" runat="server">
                                                        <ItemTemplate>
                                                            <div class="perm-item">
                                                                <div class="flex-grow-1">
                                                                    <asp:HiddenField ID="hfPermissionId" runat="server" Value='<%# Eval("PermissionId") %>' />
                                                                    <div class="perm-title"><%# Eval("PermissionName") %></div>
                                                                    <div class="perm-key"><%# Eval("PermissionKey") %></div>
                                                                    <div class="perm-role">Rol sonucu: <%# Convert.ToBoolean(Eval("RoleHasPermission")) ? "İzinli" : "İzinsiz" %></div>
                                                                </div>

                                                                <div class="override-box">
                                                                    <div class="override-title">Kullanıcı Override</div>

                                                                    <div class="form-check mb-2">
                                                                        <asp:RadioButton ID="rbAllow" runat="server" Text=" İzin Ver" GroupName='<%# "perm_" + Eval("PermissionId") %>' />
                                                                    </div>

                                                                    <div class="form-check mb-2">
                                                                        <asp:RadioButton ID="rbDeny" runat="server" Text=" Engelle" GroupName='<%# "perm_" + Eval("PermissionId") %>' />
                                                                    </div>

                                                                    <div class="form-check">
                                                                        <asp:RadioButton ID="rbInherit" runat="server" Text=" Rolü Kullan" GroupName='<%# "perm_" + Eval("PermissionId") %>' />
                                                                    </div>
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
                                            <asp:Button ID="btnSave" runat="server" CssClass="btn btn-success" Text="Override Kayıtlarını Kaydet" OnClick="btnSave_Click" />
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