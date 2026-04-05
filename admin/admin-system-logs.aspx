<%@ Page Title="System Logs" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="admin-system-logs.aspx.cs" Inherits="primeonx_next.admin.admin_system_logs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <style>
        .admin-system-logs-ui {
            --px-bg: linear-gradient(180deg,#f8fbff 0%,#f4f7fb 100%);
            --px-card-radius: 22px;
            --px-border: 1px solid #e9eef5;
            --px-shadow: 0 16px 34px rgba(15,23,42,.06);
            --px-muted: #64748b;
            --px-title: #0f172a;
            --px-accent: #2563eb;
            --px-accent-2: #38bdf8;
        }

        .admin-system-logs-ui.page-wrapper,
        .page-wrapper.admin-system-logs-ui {
            background: var(--px-bg);
        }

        .admin-system-logs-ui .container-fluid {
            padding-top: 10px;
            padding-bottom: 24px;
        }

        .admin-system-logs-ui .page-title-box {
            margin-bottom: 22px;
        }

        .admin-system-logs-ui .page-title {
            font-size: 1.55rem;
            font-weight: 800;
            color: var(--px-title);
            letter-spacing: -.02em;
        }

        .admin-system-logs-ui .page-subtitle {
            color: var(--px-muted);
            font-size: .95rem;
            margin-top: 6px;
        }

        .admin-system-logs-ui .breadcrumb {
            background: transparent;
            margin-bottom: 0;
        }

        .admin-system-logs-ui .breadcrumb-item,
        .admin-system-logs-ui .breadcrumb-item a {
            color: var(--px-muted);
            text-decoration: none;
        }

        .admin-system-logs-ui .card {
            border: var(--px-border);
            border-radius: var(--px-card-radius);
            box-shadow: var(--px-shadow);
            overflow: hidden;
            background: #fff;
        }

        .admin-system-logs-ui .card-header {
            background: linear-gradient(180deg,#ffffff 0%,#fafcff 100%);
            border-bottom: 1px solid #edf2f7;
            padding: 1rem 1.2rem;
        }

        .admin-system-logs-ui .card-body {
            padding: 1.2rem;
        }

        .admin-system-logs-ui .sl-hero {
            position: relative;
            overflow: hidden;
            border-radius: 28px;
            background: linear-gradient(135deg,#0f172a 0%,#1d4ed8 58%,#38bdf8 100%);
            color: #fff;
            padding: 24px;
            margin-bottom: 18px;
            box-shadow: 0 24px 48px rgba(2,6,23,.16);
        }

        .admin-system-logs-ui .sl-hero:before {
            content: "";
            position: absolute;
            right: -36px;
            top: -36px;
            width: 170px;
            height: 170px;
            border-radius: 50%;
            background: rgba(255,255,255,.08);
        }

        .admin-system-logs-ui .sl-hero:after {
            content: "";
            position: absolute;
            right: 72px;
            bottom: -68px;
            width: 180px;
            height: 180px;
            border-radius: 50%;
            background: rgba(255,255,255,.06);
        }

        .admin-system-logs-ui .sl-hero-inner {
            position: relative;
            z-index: 2;
            display: grid;
            grid-template-columns: 1.25fr .9fr;
            gap: 18px;
            align-items: stretch;
        }

        .admin-system-logs-ui .sl-kicker {
            font-size: .82rem;
            letter-spacing: .08em;
            text-transform: uppercase;
            opacity: .86;
            margin-bottom: 10px;
            font-weight: 700;
        }

        .admin-system-logs-ui .sl-title {
            font-size: 1.85rem;
            line-height: 1.2;
            font-weight: 800;
            margin: 0 0 12px 0;
        }

        .admin-system-logs-ui .sl-text {
            max-width: 760px;
            color: rgba(255,255,255,.9);
            margin-bottom: 14px;
        }

        .admin-system-logs-ui .sl-chip-row {
            display: flex;
            flex-wrap: wrap;
            gap: 10px;
        }

        .admin-system-logs-ui .sl-chip {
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

        .admin-system-logs-ui .sl-side-card {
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

        .admin-system-logs-ui .sl-side-label {
            font-size: .88rem;
            opacity: .84;
            margin-bottom: 8px;
        }

        .admin-system-logs-ui .sl-side-value {
            font-size: 1.7rem;
            font-weight: 800;
            line-height: 1;
            margin-bottom: 10px;
        }

        .admin-system-logs-ui .sl-side-sub {
            font-size: .95rem;
            opacity: .92;
        }

        .admin-system-logs-ui .stat-card {
            height: 100%;
        }

        .admin-system-logs-ui .stat-label {
            font-size: .78rem;
            color: #64748b;
            text-transform: uppercase;
            letter-spacing: .06em;
            margin-bottom: 8px;
            font-weight: 800;
        }

        .admin-system-logs-ui .stat-value {
            font-size: 1.55rem;
            font-weight: 800;
            color: #0f172a;
        }

        .admin-system-logs-ui .form-label,
        .admin-system-logs-ui label {
            font-weight: 700;
            color: #334155;
            margin-bottom: .5rem;
        }

        .admin-system-logs-ui .form-control,
        .admin-system-logs-ui .form-select {
            border-radius: 14px;
            border: 1px solid #d9e2ec;
            min-height: 46px;
            box-shadow: none;
        }

        .admin-system-logs-ui .form-control:focus,
        .admin-system-logs-ui .form-select:focus {
            border-color: rgba(37,99,235,.45);
            box-shadow: 0 0 0 .22rem rgba(37,99,235,.10);
        }

        .admin-system-logs-ui .btn {
            border-radius: 14px;
            font-weight: 700;
            padding: .7rem 1rem;
        }

        .admin-system-logs-ui .btn-primary {
            box-shadow: 0 12px 22px rgba(37,99,235,.18);
        }

        .admin-system-logs-ui .table-wrap {
            overflow: auto;
        }

        .admin-system-logs-ui .table {
            margin-bottom: 0;
        }

        .admin-system-logs-ui .table thead th {
            color: #64748b;
            font-size: .78rem;
            text-transform: uppercase;
            letter-spacing: .05em;
            border-bottom-width: 1px;
            white-space: nowrap;
            background: #f8fafc;
        }

        .admin-system-logs-ui .table td {
            vertical-align: middle;
            border-color: #edf2f7;
            padding-top: 14px;
            padding-bottom: 14px;
        }

        .admin-system-logs-ui .pill {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            padding: .44rem .76rem;
            border-radius: 999px;
            font-size: .75rem;
            font-weight: 700;
            white-space: nowrap;
        }

        .admin-system-logs-ui .pill-success { background: #dcfce7; color: #166534; }
        .admin-system-logs-ui .pill-fail { background: #fee2e2; color: #b91c1c; }
        .admin-system-logs-ui .pill-pageview { background: #dbeafe; color: #1d4ed8; }
        .admin-system-logs-ui .pill-create { background: #ecfdf5; color: #047857; }
        .admin-system-logs-ui .pill-update { background: #fef3c7; color: #92400e; }
        .admin-system-logs-ui .pill-delete { background: #fee2e2; color: #b91c1c; }
        .admin-system-logs-ui .pill-login { background: #ede9fe; color: #6d28d9; }
        .admin-system-logs-ui .pill-logout { background: #e0f2fe; color: #0369a1; }
        .admin-system-logs-ui .pill-unauthorized { background: #ffe4e6; color: #be123c; }
        .admin-system-logs-ui .pill-default { background: #e2e8f0; color: #475569; }

        .admin-system-logs-ui .log-title {
            font-weight: 800;
            color: #0f172a;
            line-height: 1.25;
        }

        .admin-system-logs-ui .log-sub {
            font-size: .82rem;
            color: #64748b;
            margin-top: 4px;
        }

        .admin-system-logs-ui .mono {
            font-family: Consolas, Menlo, Monaco, monospace;
            font-size: .83rem;
            word-break: break-word;
        }

        .admin-system-logs-ui .empty-box {
            border: 1px dashed #dbe3ee;
            border-radius: 18px;
            padding: 30px 20px;
            text-align: center;
            color: #64748b;
            background: #fbfdff;
        }

        .admin-system-logs-ui .pager-wrap {
            padding-top: 16px;
        }

        .admin-system-logs-ui .pagination-wrapper table {
            margin: 0 auto;
        }

        .admin-system-logs-ui .pagination-wrapper td {
            padding: 0 4px;
        }

        .admin-system-logs-ui .pagination-wrapper a,
        .admin-system-logs-ui .pagination-wrapper span {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            min-width: 36px;
            height: 36px;
            border-radius: 10px;
            border: 1px solid #dbe3ee;
            background: #fff;
            color: #334155;
            text-decoration: none;
            font-weight: 700;
            padding: 0 10px;
        }

        .admin-system-logs-ui .pagination-wrapper span {
            background: #2563eb;
            color: #fff;
            border-color: #2563eb;
        }

        @media (max-width: 991.98px) {
            .admin-system-logs-ui .page-title-box .float-end {
                float: none !important;
                margin-bottom: .75rem;
            }

            .admin-system-logs-ui .sl-hero-inner {
                grid-template-columns: 1fr;
            }
        }

        @media (max-width: 575.98px) {
            .admin-system-logs-ui .sl-title {
                font-size: 1.5rem;
            }
        }
    </style>

    <div class="page-wrapper admin-system-logs-ui">
        <div class="page-content-tab">
            <div class="container-fluid">

                <div class="row">
                    <div class="col-sm-12">
                        <div class="page-title-box">
                            <div class="float-end">
                                <ol class="breadcrumb">
                                    <li class="breadcrumb-item"><a href="<%= ResolveUrl("~/dashboard/dashboard.aspx") %>">Ana Sayfa</a></li>
                                    <li class="breadcrumb-item"><a href="<%= ResolveUrl("~/admin/admin-users.aspx") %>">Kullanıcı Yönetimi</a></li>
                                    <li class="breadcrumb-item active">System Logs</li>
                                </ol>
                            </div>
                            <h4 class="page-title">System Logs</h4>
                            <div class="page-subtitle">Sistemde gerçekleşen tüm aksiyonları filtreleyip detaylı şekilde inceleyebilirsin.</div>
                        </div>
                    </div>
                </div>

                <div class="sl-hero">
                    <div class="sl-hero-inner">
                        <div>
                            <div class="sl-kicker">Audit Log</div>
                            <div class="sl-title">Sistem hareketlerini tek ekrandan takip et</div>
                            <div class="sl-text">
                                Login, logout, sayfa görüntüleme, yetkisiz erişim, kullanıcı oluşturma ve güncelleme gibi tüm kritik hareketleri bu ekrandan izleyebilirsin.
                            </div>
                            <div class="sl-chip-row">
                                <span class="sl-chip">Login / Logout</span>
                                <span class="sl-chip">Page View</span>
                                <span class="sl-chip">Create / Update</span>
                                <span class="sl-chip">Unauthorized Access</span>
                            </div>
                        </div>

                        <div class="sl-side-card">
                            <div>
                                <div class="sl-side-label">Takip yapısı</div>
                                <div class="sl-side-value">AUDIT</div>
                                <div class="sl-side-sub">Tüm loglar SystemLogs tablosundan gerçek zamanlı yüklenir.</div>
                            </div>
                            <div class="sl-side-sub">Filtreleme, arama ve durum kırılımı ile hızlı inceleme yapabilirsin.</div>
                        </div>
                    </div>
                </div>

                <div class="row g-3 mb-3">
                    <div class="col-md-6 col-xl-3">
                        <div class="card stat-card">
                            <div class="card-body">
                                <div class="stat-label">Toplam Log</div>
                                <div class="stat-value">
                                    <asp:Literal ID="litTotalLogs" runat="server" />
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="col-md-6 col-xl-3">
                        <div class="card stat-card">
                            <div class="card-body">
                                <div class="stat-label">Bugün</div>
                                <div class="stat-value">
                                    <asp:Literal ID="litTodayLogs" runat="server" />
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="col-md-6 col-xl-3">
                        <div class="card stat-card">
                            <div class="card-body">
                                <div class="stat-label">Başarılı</div>
                                <div class="stat-value">
                                    <asp:Literal ID="litSuccessLogs" runat="server" />
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="col-md-6 col-xl-3">
                        <div class="card stat-card">
                            <div class="card-body">
                                <div class="stat-label">Başarısız</div>
                                <div class="stat-value">
                                    <asp:Literal ID="litFailedLogs" runat="server" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="card mb-3">
                    <div class="card-header">
                        <h5 class="mb-0 fw-bold">Filtreler</h5>
                    </div>
                    <div class="card-body">
                        <div class="row g-3">
                            <div class="col-xl-3 col-lg-6">
                                <label class="form-label">Arama</label>
                                <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="Başlık, açıklama, kullanıcı..." />
                            </div>

                            <div class="col-xl-2 col-lg-6">
                                <label class="form-label">Aksiyon</label>
                                <asp:DropDownList ID="ddlActionType" runat="server" CssClass="form-select" />
                            </div>

                            <div class="col-xl-2 col-lg-6">
                                <label class="form-label">Entity</label>
                                <asp:DropDownList ID="ddlEntityType" runat="server" CssClass="form-select" />
                            </div>

                            <div class="col-xl-2 col-lg-6">
                                <label class="form-label">Durum</label>
                                <asp:DropDownList ID="ddlResult" runat="server" CssClass="form-select">
                                    <asp:ListItem Text="Tümü" Value="" />
                                    <asp:ListItem Text="Başarılı" Value="1" />
                                    <asp:ListItem Text="Başarısız" Value="0" />
                                </asp:DropDownList>
                            </div>

                            <div class="col-xl-3 col-lg-12">
                                <label class="form-label">İşlem</label>
                                <div class="d-flex gap-2 flex-wrap">
                                    <asp:Button ID="btnSearch" runat="server" CssClass="btn btn-primary" Text="Filtrele" OnClick="btnSearch_Click" />
                                    <asp:Button ID="btnClear" runat="server" CssClass="btn btn-light" Text="Temizle" OnClick="btnClear_Click" CausesValidation="false" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="card">
                    <div class="card-header d-flex justify-content-between align-items-center flex-wrap gap-2">
                        <div>
                            <h5 class="mb-0 fw-bold">Log Listesi</h5>
                        </div>
                    </div>

                    <div class="card-body">
                        <asp:Panel ID="pnlEmpty" runat="server" Visible="false">
                            <div class="empty-box">
                                Henüz log kaydı yok.
                            </div>
                        </asp:Panel>

                        <div class="table-wrap">
                            <asp:GridView ID="gvLogs"
                                runat="server"
                                AutoGenerateColumns="False"
                                CssClass="table table-hover align-middle"
                                GridLines="None"
                                AllowPaging="True"
                                PageSize="25"
                                OnPageIndexChanging="gvLogs_PageIndexChanging"
                                EmptyDataText="Kayıt bulunamadı.">
                                <Columns>

                                    <asp:TemplateField HeaderText="Log">
                                        <ItemTemplate>
                                            <div class="log-title"><%# Eval("Title") %></div>
                                            <div class="log-sub">
                                                <%# string.IsNullOrWhiteSpace(Convert.ToString(Eval("Description"))) ? "-" : Eval("Description") %>
                                            </div>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Aksiyon">
                                        <ItemStyle Width="130" />
                                        <ItemTemplate>
                                            <span class='pill <%# GetActionCss(Eval("ActionType")) %>'>
                                                <%# GetActionText(Eval("ActionType")) %>
                                            </span>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Durum">
                                        <ItemStyle Width="120" />
                                        <ItemTemplate>
                                            <span class='pill <%# Convert.ToBoolean(Eval("IsSuccess")) ? "pill-success" : "pill-fail" %>'>
                                                <%# Convert.ToBoolean(Eval("IsSuccess")) ? "Başarılı" : "Başarısız" %>
                                            </span>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:BoundField DataField="UserName" HeaderText="Kullanıcı" />
                                    <asp:BoundField DataField="UserRole" HeaderText="Rol" />
                                    <asp:BoundField DataField="EntityType" HeaderText="Entity" />
                                    <asp:BoundField DataField="EntityId" HeaderText="Entity Id" />

                                    <asp:TemplateField HeaderText="IP / Method">
                                        <ItemStyle Width="150" />
                                        <ItemTemplate>
                                            <div class="mono"><%# Eval("IpAddress") %></div>
                                            <div class="log-sub mono"><%# Eval("HttpMethod") %></div>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Sayfa">
                                        <ItemStyle Width="260" />
                                        <ItemTemplate>
                                            <span class="mono"><%# Eval("PageUrl") %></span>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Tarih">
                                        <ItemStyle Width="170" />
                                        <ItemTemplate>
                                            <%# Convert.ToDateTime(Eval("CreatedAt")).ToString("dd.MM.yyyy HH:mm:ss") %>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                </Columns>

                                <PagerStyle CssClass="pagination-wrapper" />
                            </asp:GridView>
                        </div>
                    </div>
                </div>

            </div>
        </div>
    </div>

</asp:Content>