<%@ Page Title="Kullanıcı Rol Yönetimi" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="admin-user-roles.aspx.cs" Inherits="primeonx_next.admin_user_roles" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>

    <style>
        .admin-user-role-ui {
            --px-bg: linear-gradient(180deg,#f8fbff 0%,#f4f7fb 100%);
            --px-card-radius: 22px;
            --px-border: 1px solid #e9eef5;
            --px-shadow: 0 16px 34px rgba(15,23,42,.06);
            --px-muted: #64748b;
            --px-title: #0f172a;
            --px-accent: #2563eb;
        }

        .admin-user-role-ui.page-wrapper,
        .page-wrapper.admin-user-role-ui {
            background: var(--px-bg);
        }

        .admin-user-role-ui .container-fluid {
            padding-top: 10px;
            padding-bottom: 24px;
        }

        .admin-user-role-ui .page-title-box {
            margin-bottom: 22px;
        }

        .admin-user-role-ui .page-title {
            font-size: 1.55rem;
            font-weight: 800;
            color: var(--px-title);
            letter-spacing: -.02em;
        }

        .admin-user-role-ui .page-subtitle {
            color: var(--px-muted);
            font-size: .95rem;
            margin-top: 6px;
        }

        .admin-user-role-ui .breadcrumb {
            background: transparent;
            margin-bottom: 0;
        }

        .admin-user-role-ui .breadcrumb-item,
        .admin-user-role-ui .breadcrumb-item a {
            color: var(--px-muted);
            text-decoration: none;
        }

        .admin-user-role-ui .card {
            border: var(--px-border);
            border-radius: var(--px-card-radius);
            box-shadow: var(--px-shadow);
            overflow: hidden;
            background: #fff;
        }

        .admin-user-role-ui .card-header {
            background: linear-gradient(180deg,#ffffff 0%,#fafcff 100%);
            border-bottom: 1px solid #edf2f7;
            padding: 1rem 1.2rem;
        }

        .admin-user-role-ui .card-body {
            padding: 1.2rem;
        }

        .admin-user-role-ui .form-label,
        .admin-user-role-ui label {
            font-weight: 700;
            color: #334155;
            margin-bottom: .5rem;
        }

        .admin-user-role-ui .form-control,
        .admin-user-role-ui .form-select,
        .admin-user-role-ui select {
            border-radius: 14px;
            border: 1px solid #d9e2ec;
            min-height: 46px;
            box-shadow: none;
        }

        .admin-user-role-ui .form-control:focus,
        .admin-user-role-ui .form-select:focus,
        .admin-user-role-ui select:focus {
            border-color: rgba(37,99,235,.45);
            box-shadow: 0 0 0 .22rem rgba(37,99,235,.10);
        }

        .admin-user-role-ui .btn {
            border-radius: 14px;
            font-weight: 700;
            padding: .7rem 1rem;
        }

        .admin-user-role-ui .btn-primary {
            box-shadow: 0 12px 22px rgba(37,99,235,.18);
        }

        .admin-user-role-ui .uur-hero {
            position: relative;
            overflow: hidden;
            border-radius: 28px;
            background: linear-gradient(135deg,#0f172a 0%,#1d4ed8 58%,#38bdf8 100%);
            color: #fff;
            padding: 24px;
            margin-bottom: 18px;
            box-shadow: 0 24px 48px rgba(2,6,23,.16);
        }

        .admin-user-role-ui .uur-hero:before {
            content: "";
            position: absolute;
            right: -36px;
            top: -36px;
            width: 170px;
            height: 170px;
            border-radius: 50%;
            background: rgba(255,255,255,.08);
        }

        .admin-user-role-ui .uur-hero:after {
            content: "";
            position: absolute;
            right: 72px;
            bottom: -68px;
            width: 180px;
            height: 180px;
            border-radius: 50%;
            background: rgba(255,255,255,.06);
        }

        .admin-user-role-ui .uur-hero-inner {
            position: relative;
            z-index: 2;
            display: grid;
            grid-template-columns: 1.3fr .85fr;
            gap: 18px;
        }

        .admin-user-role-ui .uur-kicker {
            font-size: .82rem;
            letter-spacing: .08em;
            text-transform: uppercase;
            opacity: .86;
            margin-bottom: 10px;
            font-weight: 700;
        }

        .admin-user-role-ui .uur-title {
            font-size: 1.8rem;
            line-height: 1.2;
            font-weight: 800;
            margin: 0 0 12px 0;
        }

        .admin-user-role-ui .uur-text {
            max-width: 760px;
            color: rgba(255,255,255,.9);
            margin-bottom: 14px;
        }

        .admin-user-role-ui .uur-chip-row {
            display: flex;
            flex-wrap: wrap;
            gap: 10px;
        }

        .admin-user-role-ui .uur-chip {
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

        .admin-user-role-ui .uur-side-card {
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

        .admin-user-role-ui .uur-side-label {
            font-size: .88rem;
            opacity: .84;
            margin-bottom: 8px;
        }

        .admin-user-role-ui .uur-side-value {
            font-size: 1.6rem;
            font-weight: 800;
            line-height: 1;
            margin-bottom: 10px;
        }

        .admin-user-role-ui .uur-side-sub {
            font-size: .95rem;
            opacity: .92;
        }

        .admin-user-role-ui .user-summary {
            display: flex;
            align-items: center;
            gap: 14px;
            background: linear-gradient(180deg,#f8fbff 0%,#ffffff 100%);
            border: 1px solid #e8eef6;
            border-radius: 18px;
            padding: 18px;
        }

        .admin-user-role-ui .user-avatar {
            width: 68px;
            height: 68px;
            border-radius: 18px;
            background: linear-gradient(135deg,#2563eb,#38bdf8);
            color: #fff;
            display: flex;
            align-items: center;
            justify-content: center;
            font-weight: 800;
            font-size: 1.2rem;
            flex-shrink: 0;
            box-shadow: 0 10px 24px rgba(37,99,235,.22);
        }

        .admin-user-role-ui .user-name {
            font-size: 1.2rem;
            font-weight: 800;
            color: #111827;
            line-height: 1.2;
        }

        .admin-user-role-ui .user-meta {
            color: #64748b;
            font-size: .88rem;
            margin-top: 4px;
        }

        .admin-user-role-ui .uur-soft-box {
            background: linear-gradient(180deg,#f8fbff 0%,#ffffff 100%);
            border: 1px solid #e8eef6;
            border-radius: 18px;
            padding: 18px;
        }

        .admin-user-role-ui .current-role-badge {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            min-height: 36px;
            padding: 8px 14px;
            border-radius: 999px;
            font-size: .82rem;
            font-weight: 800;
            background: #eef4ff;
            color: #2952cc;
        }

        .admin-user-role-ui .info-box {
            background: #fffdf0;
            border: 1px solid #f5e6a8;
            color: #7c5d00;
            border-radius: 16px;
            padding: 14px 16px;
            font-size: .9rem;
            line-height: 1.6;
        }

        @media (max-width: 991.98px) {
            .admin-user-role-ui .page-title-box .float-end {
                float: none !important;
                margin-bottom: .75rem;
            }

            .admin-user-role-ui .uur-hero-inner {
                grid-template-columns: 1fr;
            }
        }

        @media (max-width: 575.98px) {
            .admin-user-role-ui .uur-title {
                font-size: 1.45rem;
            }

            .admin-user-role-ui .user-summary {
                align-items: flex-start;
            }
        }
    </style>

    <div class="page-wrapper admin-user-role-ui">
        <div class="page-content-tab">
            <div class="container-fluid">

                <div class="row">
                    <div class="col-sm-12">
                        <div class="page-title-box">
                            <div class="float-end">
                                <ol class="breadcrumb">
                                    <li class="breadcrumb-item"><a href="<%= ResolveUrl("~/dashboard/dashboard.aspx") %>">Ana Sayfa</a></li>
                                    <li class="breadcrumb-item"><a href="<%= ResolveUrl("~/admin/admin-users.aspx") %>">Kullanıcı Yönetimi</a></li>
                                    <li class="breadcrumb-item active">Kullanıcı Rol Yönetimi</li>
                                </ol>
                            </div>
                            <h4 class="page-title">Kullanıcı Rol Yönetimi</h4>
                            <div class="page-subtitle">Seçilen kullanıcıya rol ata veya mevcut rolünü değiştir.</div>
                        </div>
                    </div>
                </div>

                <div class="uur-hero">
                    <div class="uur-hero-inner">
                        <div>
                            <div class="uur-kicker">Kullanıcı Erişimi</div>
                            <div class="uur-title">Rol atamasını tek ekrandan yönet</div>
                            <div class="uur-text">
                                Kullanıcının mevcut rolünü görüntüleyebilir, yeni rol seçebilir ve ilgili rolün permission ekranına geçebilirsin.
                            </div>
                            <div class="uur-chip-row">
                                <span class="uur-chip">Mevcut rol</span>
                                <span class="uur-chip">Yeni rol seçimi</span>
                                <span class="uur-chip">Yetki ekranına hızlı geçiş</span>
                            </div>
                        </div>

                        <div class="uur-side-card">
                            <div>
                                <div class="uur-side-label">Yapı</div>
                                <div class="uur-side-value">User → Role → Permissions</div>
                                <div class="uur-side-sub">Kullanıcıya doğrudan değil, rol üzerinden erişim verilir.</div>
                            </div>
                            <div class="uur-side-sub">Temiz ve sürdürülebilir RBAC akışı için ideal yapı.</div>
                        </div>
                    </div>
                </div>

                <div class="row g-4">
                    <div class="col-lg-5">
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
                                    </div>
                                </div>

                                <div class="info-box">
                                    Burada kullanıcıya bir rol atanır. Permissionlar kullanıcıya tek tek değil, rol üzerinden gelir.
                                </div>

                            </div>
                        </div>
                    </div>

                    <div class="col-lg-7">
                        <div class="card">
                            <div class="card-header">
                                <h5 class="mb-0 fw-bold">Rol Atama</h5>
                            </div>
                            <div class="card-body">

                                <div class="uur-soft-box">
                                    <div class="mb-3">
                                        <label class="form-label">Mevcut Rol</label><br />
                                        <span class="current-role-badge">
                                            <asp:Literal ID="litCurrentRole" runat="server" Text="-"></asp:Literal>
                                        </span>
                                    </div>

                                    <div class="mb-3">
                                        <label class="form-label">Yeni Rol Seç</label>
                                        <asp:DropDownList ID="ddlRoles" runat="server" CssClass="form-select"></asp:DropDownList>
                                    </div>

                                    <div class="d-flex gap-2 flex-wrap">
                                        <asp:Button ID="btnSaveRole" runat="server" CssClass="btn btn-primary" Text="Rolü Kaydet" OnClick="btnSaveRole_Click" />
                                        <asp:Button ID="btnGoPermissions" runat="server" CssClass="btn btn-outline-secondary" Text="Bu Rolün Yetkilerini Aç" OnClick="btnGoPermissions_Click" CausesValidation="false" />
                                        <asp:Button ID="btnBackUsers" runat="server" CssClass="btn btn-light" Text="Kullanıcılara Dön" PostBackUrl="~/admin/admin-users.aspx" CausesValidation="false" />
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
