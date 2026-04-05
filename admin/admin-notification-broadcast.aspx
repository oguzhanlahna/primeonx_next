<%@ Page Title="Admin Bildirim Yönetimi" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="admin-notification-broadcast.aspx.cs" Inherits="primeonx_next.admin.admin_notification_broadcast" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <style>
        .admin-notification-ui {
            --px-bg: linear-gradient(180deg,#f8fbff 0%,#f4f7fb 100%);
            --px-card-radius: 22px;
            --px-border: 1px solid #e9eef5;
            --px-shadow: 0 16px 34px rgba(15,23,42,.06);
            --px-muted: #64748b;
            --px-title: #0f172a;
            --px-accent: #2563eb;
        }

        .admin-notification-ui.page-wrapper,
        .page-wrapper.admin-notification-ui {
            background: var(--px-bg);
        }

        .admin-notification-ui .container-fluid {
            padding-top: 10px;
            padding-bottom: 24px;
        }

        .admin-notification-ui .page-title-box {
            margin-bottom: 22px;
        }

        .admin-notification-ui .page-title {
            font-size: 1.55rem;
            font-weight: 800;
            color: var(--px-title);
            letter-spacing: -.02em;
        }

        .admin-notification-ui .page-subtitle {
            color: var(--px-muted);
            font-size: .95rem;
            margin-top: 6px;
        }

        .admin-notification-ui .breadcrumb {
            background: transparent;
            margin-bottom: 0;
        }

        .admin-notification-ui .breadcrumb-item,
        .admin-notification-ui .breadcrumb-item a {
            color: var(--px-muted);
            text-decoration: none;
        }

        .admin-notification-ui .card {
            border: var(--px-border);
            border-radius: var(--px-card-radius);
            box-shadow: var(--px-shadow);
            overflow: hidden;
            background: #fff;
        }

        .admin-notification-ui .card-header {
            background: linear-gradient(180deg,#ffffff 0%,#fafcff 100%);
            border-bottom: 1px solid #edf2f7;
            padding: 1rem 1.2rem;
        }

        .admin-notification-ui .card-body {
            padding: 1.2rem;
        }

        .admin-notification-ui .form-label,
        .admin-notification-ui label {
            font-weight: 700;
            color: #334155;
            margin-bottom: .5rem;
        }

        .admin-notification-ui .form-control,
        .admin-notification-ui .form-select,
        .admin-notification-ui select,
        .admin-notification-ui textarea {
            border-radius: 14px;
            border: 1px solid #d9e2ec;
            min-height: 46px;
            box-shadow: none;
        }

        .admin-notification-ui textarea.form-control {
            min-height: 130px;
        }

        .admin-notification-ui .form-control:focus,
        .admin-notification-ui .form-select:focus,
        .admin-notification-ui select:focus,
        .admin-notification-ui textarea:focus {
            border-color: rgba(37,99,235,.45);
            box-shadow: 0 0 0 .22rem rgba(37,99,235,.10);
        }

        .admin-notification-ui .btn {
            border-radius: 14px;
            font-weight: 700;
            padding: .7rem 1rem;
        }

        .admin-notification-ui .btn-primary {
            box-shadow: 0 12px 22px rgba(37,99,235,.18);
        }

        .admin-notification-ui .an-hero {
            position: relative;
            overflow: hidden;
            border-radius: 28px;
            background: linear-gradient(135deg,#0f172a 0%,#1d4ed8 58%,#38bdf8 100%);
            color: #fff;
            padding: 24px;
            margin-bottom: 18px;
            box-shadow: 0 24px 48px rgba(2,6,23,.16);
        }

        .admin-notification-ui .an-hero:before {
            content: "";
            position: absolute;
            right: -36px;
            top: -36px;
            width: 170px;
            height: 170px;
            border-radius: 50%;
            background: rgba(255,255,255,.08);
        }

        .admin-notification-ui .an-hero:after {
            content: "";
            position: absolute;
            right: 72px;
            bottom: -68px;
            width: 180px;
            height: 180px;
            border-radius: 50%;
            background: rgba(255,255,255,.06);
        }

        .admin-notification-ui .an-hero-inner {
            position: relative;
            z-index: 2;
            display: grid;
            grid-template-columns: 1.3fr .8fr;
            gap: 18px;
        }

        .admin-notification-ui .an-kicker {
            font-size: .82rem;
            letter-spacing: .08em;
            text-transform: uppercase;
            opacity: .86;
            margin-bottom: 10px;
            font-weight: 700;
        }

        .admin-notification-ui .an-title {
            font-size: 1.8rem;
            line-height: 1.2;
            font-weight: 800;
            margin: 0 0 12px 0;
        }

        .admin-notification-ui .an-text {
            max-width: 760px;
            color: rgba(255,255,255,.9);
            margin-bottom: 14px;
        }

        .admin-notification-ui .an-chip-row {
            display: flex;
            flex-wrap: wrap;
            gap: 10px;
        }

        .admin-notification-ui .an-chip {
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

        .admin-notification-ui .an-side-card {
            background: rgba(255,255,255,.12);
            border: 1px solid rgba(255,255,255,.16);
            border-radius: 18px;
            padding: 18px;
            backdrop-filter: blur(6px);
            display: flex;
            flex-direction: column;
            justify-content: space-between;
        }

        .admin-notification-ui .an-side-label {
            font-size: .88rem;
            opacity: .84;
            margin-bottom: 8px;
        }

        .admin-notification-ui .an-side-value {
            font-size: 1.65rem;
            font-weight: 800;
            line-height: 1.1;
            margin-bottom: 10px;
        }

        .admin-notification-ui .an-side-sub {
            font-size: .95rem;
            opacity: .92;
        }

        .admin-notification-ui .nav-tabs {
            border-bottom: none;
            gap: .55rem;
            margin-bottom: 16px;
        }

        .admin-notification-ui .nav-tabs .nav-link {
            border: none;
            border-radius: 14px;
            background: #eef4ff;
            color: #334155;
            font-weight: 700;
            padding: .8rem 1rem;
        }

        .admin-notification-ui .nav-tabs .nav-link.active {
            background: linear-gradient(135deg,#2563eb 0%,#3b82f6 100%);
            color: #fff;
            box-shadow: 0 10px 20px rgba(37,99,235,.18);
        }

        .admin-notification-ui .table {
            margin-bottom: 0;
        }

        .admin-notification-ui .table thead th {
            color: #64748b;
            font-size: .78rem;
            text-transform: uppercase;
            letter-spacing: .05em;
            border-bottom-width: 1px;
            white-space: nowrap;
        }

        .admin-notification-ui .table td {
            vertical-align: middle;
            border-color: #edf2f7;
        }

        .admin-notification-ui .badge-soft-info {
            background: #eff6ff;
            color: #1d4ed8;
        }

        .admin-notification-ui .badge-soft-success {
            background: #ecfdf5;
            color: #166534;
        }

        .admin-notification-ui .badge-soft-warning {
            background: #fffbeb;
            color: #92400e;
        }

        .admin-notification-ui .badge-soft-danger {
            background: #fef2f2;
            color: #b91c1c;
        }

        .admin-notification-ui .badge-soft-secondary {
            background: #f1f5f9;
            color: #475569;
        }

        .admin-notification-ui .soft-box {
            background: linear-gradient(180deg,#f8fbff 0%,#ffffff 100%);
            border: 1px solid #e8eef6;
            border-radius: 18px;
            padding: 18px;
        }

        .admin-notification-ui .empty-box {
            border: 1px dashed #dbe3ee;
            border-radius: 18px;
            padding: 30px 20px;
            text-align: center;
            color: #64748b;
            background: #fbfdff;
        }

        .audience-panel {
            display: none;
        }

        .audience-listbox {
            min-height: 150px !important;
        }

        @media (max-width: 991.98px) {
            .admin-notification-ui .page-title-box .float-end {
                float: none !important;
                margin-bottom: .75rem;
            }

            .admin-notification-ui .an-hero-inner {
                grid-template-columns: 1fr;
            }
        }
    </style>

    <script type="text/javascript">
        function toggleAudienceFields() {
            var ddl = document.getElementById('<%= ddlAudienceType.ClientID %>');
            var rolesPanel = document.getElementById('rolesAudiencePanel');
            var userPanel = document.getElementById('userAudiencePanel');

            if (!ddl) return;

            if (rolesPanel) rolesPanel.style.display = 'none';
            if (userPanel) userPanel.style.display = 'none';

            if (ddl.value === 'roles') {
                if (rolesPanel) rolesPanel.style.display = 'block';
            }
            else if (ddl.value === 'user') {
                if (userPanel) userPanel.style.display = 'block';
            }
        }

        document.addEventListener('DOMContentLoaded', function () {
            toggleAudienceFields();
        });
    </script>

    <div class="page-wrapper admin-notification-ui">
        <div class="page-content-tab">
            <div class="container-fluid">

                <div class="row">
                    <div class="col-sm-12">
                        <div class="page-title-box">
                            <div class="float-end">
                                <ol class="breadcrumb">
                                    <li class="breadcrumb-item"><a href="<%= ResolveUrl("~/dashboard/dashboard.aspx") %>">Ana Sayfa</a></li>
                                    <li class="breadcrumb-item"><a href="<%= ResolveUrl("~/admin/admin-users.aspx") %>">Admin</a></li>
                                    <li class="breadcrumb-item active">Bildirim Yönetimi</li>
                                </ol>
                            </div>
                            <h4 class="page-title">Bildirim Yönetimi</h4>
                            <div class="page-subtitle">Oluştur, düzenle, sil ve top bar bildirimlerini tek yerden yönet.</div>
                        </div>
                    </div>
                </div>

                <div class="an-hero">
                    <div class="an-hero-inner">
                        <div>
                            <div class="an-kicker">Admin Notifications</div>
                            <div class="an-title">Panel içi bildirim merkezi</div>
                            <div class="an-text">
                                Buradan sistem bildirimleri, manuel duyurular ve kullanıcıya gösterilecek top bar bildirimleri yönetilir.
                            </div>
                            <div class="an-chip-row">
                                <div class="an-chip">Görme</div>
                                <div class="an-chip">Gönderme</div>
                                <div class="an-chip">Düzenleme</div>
                                <div class="an-chip">Silme</div>
                            </div>
                        </div>
                        <div class="an-side-card">
                            <div>
                                <div class="an-side-label">Son 30 gün</div>
                                <div class="an-side-value">
                                    <asp:Label ID="lblLast30DayCount" runat="server" Text="0"></asp:Label>
                                </div>
                                <div class="an-side-sub">Aktif yönetilebilir bildirim sayısı</div>
                            </div>
                        </div>
                    </div>
                </div>

                <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert alert-info mb-3">
                    <asp:Literal ID="litMessage" runat="server"></asp:Literal>
                </asp:Panel>

                <ul class="nav nav-tabs" id="notificationTabs" role="tablist">
                    <li class="nav-item" role="presentation">
                        <button class="nav-link active" id="tab-create-tab" data-bs-toggle="tab" data-bs-target="#tab-create" type="button" role="tab">Bildirim Oluştur / Düzenle</button>
                    </li>
                    <li class="nav-item" role="presentation">
                        <button class="nav-link" id="tab-manage-tab" data-bs-toggle="tab" data-bs-target="#tab-manage" type="button" role="tab">Bildirimleri Yönet</button>
                    </li>
                </ul>

                <div class="tab-content">

                    <div class="tab-pane fade show active" id="tab-create" role="tabpanel">
                        <div class="card">
                            <div class="card-header">
                                <h4 class="card-title mb-0">
                                    <asp:Literal ID="litFormTitle" runat="server" Text="Yeni Bildirim"></asp:Literal>
                                </h4>
                            </div>
                            <div class="card-body">

                                <asp:HiddenField ID="hfEditNotificationId" runat="server" Value="0" />

                                <div class="row">
                                    <div class="col-lg-8">

                                        <div class="mb-3">
                                            <label class="form-label">Başlık</label>
                                            <asp:TextBox ID="txtTitle" runat="server" CssClass="form-control" MaxLength="200"></asp:TextBox>
                                        </div>

                                        <div class="mb-3">
                                            <label class="form-label">Mesaj</label>
                                            <asp:TextBox ID="txtMessage" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="5" MaxLength="1000"></asp:TextBox>
                                        </div>

                                        <div class="row">
                                            <div class="col-md-6 mb-3">
                                                <label class="form-label">Bildirim Türü</label>
                                                <asp:TextBox ID="txtNotificationType" runat="server" CssClass="form-control" MaxLength="50"></asp:TextBox>
                                            </div>

                                            <div class="col-md-6 mb-3">
                                                <label class="form-label">Severity</label>
                                                <asp:DropDownList ID="ddlSeverity" runat="server" CssClass="form-select">
                                                    <asp:ListItem Text="Info" Value="info"></asp:ListItem>
                                                    <asp:ListItem Text="Success" Value="success"></asp:ListItem>
                                                    <asp:ListItem Text="Warning" Value="warning"></asp:ListItem>
                                                    <asp:ListItem Text="Danger" Value="danger"></asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-md-6 mb-3">
                                                <label class="form-label">Kimler Görecek</label>
                                                <asp:DropDownList ID="ddlAudienceType" runat="server" CssClass="form-select" onchange="toggleAudienceFields();">
                                                    <asp:ListItem Text="Herkes" Value="all"></asp:ListItem>
                                                    <asp:ListItem Text="Belirli Roller" Value="roles"></asp:ListItem>
                                                    <asp:ListItem Text="Tek Kullanıcı (UserID)" Value="user"></asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>

                                        <div id="rolesAudiencePanel" class="audience-panel mb-3">
                                            <label class="form-label">Roller</label>
                                            <asp:ListBox ID="lstAudienceRoles" runat="server" CssClass="form-control audience-listbox" SelectionMode="Multiple"></asp:ListBox>
                                            <small class="text-muted">Birden fazla rol seçebilirsiniz.</small>
                                        </div>

                                        <div id="userAudiencePanel" class="audience-panel mb-3">
                                            <label class="form-label">Kullanıcı ID</label>
                                            <asp:TextBox ID="txtAudienceUserId" runat="server" CssClass="form-control" MaxLength="20" TextMode="Number" placeholder="15"></asp:TextBox>
                                        </div>

                                        <div class="mb-3">
                                            <label class="form-label">Link URL</label>
                                            <asp:TextBox ID="txtLinkUrl" runat="server" CssClass="form-control" MaxLength="300" placeholder="~/admin/admin-system-logs.aspx"></asp:TextBox>
                                        </div>

                                        <div class="row">
                                            <div class="col-md-6 mb-3">
                                                <label class="form-label">Bitiş Tarihi</label>
                                                <asp:TextBox ID="txtExpireAt" runat="server" CssClass="form-control" TextMode="DateTimeLocal"></asp:TextBox>
                                            </div>

                                            <div class="col-md-6 mb-3 d-flex align-items-end">
                                                <div class="form-check">
                                                    <asp:CheckBox ID="chkIsActive" runat="server" CssClass="form-check-input" Checked="true" />
                                                    <label class="form-check-label" for="<%= chkIsActive.ClientID %>">Aktif</label>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="d-flex gap-2 flex-wrap">
                                            <asp:Button ID="btnSave" runat="server" Text="Kaydet" CssClass="btn btn-primary" OnClick="btnSave_Click" />
                                            <asp:Button ID="btnClear" runat="server" Text="Temizle" CssClass="btn btn-light" OnClick="btnClear_Click" CausesValidation="false" />
                                        </div>
                                    </div>

                                    <div class="col-lg-4">
                                        <div class="soft-box">
                                            <div class="fw-bold mb-2">Notlar</div>
                                            <div class="text-muted mb-2"><strong>Herkes:</strong> tüm kullanıcılar görür</div>
                                            <div class="text-muted mb-2"><strong>Belirli Roller:</strong> bir veya birden fazla rol seçilir</div>
                                            <div class="text-muted mb-2"><strong>User:</strong> tek kullanıcı ID</div>
                                            <div class="text-muted mb-0"><strong>Link:</strong> bildirime tıklanınca gidilecek sayfa</div>
                                        </div>
                                    </div>
                                </div>

                            </div>
                        </div>
                    </div>

                    <div class="tab-pane fade" id="tab-manage" role="tabpanel">
                        <div class="card">
                            <div class="card-header">
                                <div class="row align-items-center">
                                    <div class="col">
                                        <h4 class="card-title mb-0">Son 30 Gün Bildirimleri</h4>
                                    </div>
                                    <div class="col-auto">
                                        <asp:Button ID="btnRefresh" runat="server" Text="Yenile" CssClass="btn btn-sm btn-soft-primary" OnClick="btnRefresh_Click" />
                                    </div>
                                </div>
                            </div>
                            <div class="card-body">
                                <div class="table-responsive">
                                    <asp:GridView ID="gvNotifications" runat="server" AutoGenerateColumns="false" CssClass="table table-striped table-bordered"
                                        OnRowCommand="gvNotifications_RowCommand" DataKeyNames="AdminNotificationID">
                                        <Columns>
                                            <asp:BoundField DataField="Title" HeaderText="Başlık" />
                                            <asp:BoundField DataField="NotificationType" HeaderText="Tür" />
                                            <asp:BoundField DataField="AudienceType" HeaderText="Audience" />
                                            <asp:BoundField DataField="AudienceDisplay" HeaderText="Audience Value" />
                                            <asp:BoundField DataField="Severity" HeaderText="Severity" />
                                            <asp:CheckBoxField DataField="IsActive" HeaderText="Aktif" />
                                            <asp:BoundField DataField="CreatedAtText" HeaderText="Tarih" />
                                            <asp:TemplateField HeaderText="İşlem">
                                                <ItemTemplate>
                                                    <div class="d-flex gap-2">
                                                        <asp:LinkButton ID="btnEdit" runat="server"
                                                            CommandName="editNotification"
                                                            CommandArgument='<%# Eval("AdminNotificationID") %>'
                                                            CssClass="btn btn-sm btn-soft-warning">
                                                            Düzenle
                                                        </asp:LinkButton>

                                                        <asp:LinkButton ID="btnDelete" runat="server"
                                                            CommandName="deleteNotification"
                                                            CommandArgument='<%# Eval("AdminNotificationID") %>'
                                                            OnClientClick="return confirm('Bu bildirimi silmek istediğinize emin misiniz?');"
                                                            CssClass="btn btn-sm btn-soft-danger">
                                                            Sil
                                                        </asp:LinkButton>
                                                    </div>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        <EmptyDataTemplate>
                                            <div class="empty-box">Kayıt bulunamadı.</div>
                                        </EmptyDataTemplate>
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