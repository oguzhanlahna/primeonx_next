<%@ Page Title="Bildirim Merkezi" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="notification-center.aspx.cs" Inherits="primeonx_next.notification_center" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    
    <link href="<%= ResolveUrl("~/assets/css/pages/notification-center.css") %>" rel="stylesheet" type="text/css" />
<asp:HiddenField ID="hfSelectedIds" runat="server" />
    <asp:HiddenField ID="hfComposeOpen" runat="server" Value="0" />
    <asp:HiddenField ID="hfViewOpen" runat="server" Value="0" />

    <div class="page-wrapper notification-center-page">
        <div class="page-content-tab">
            <div class="container-fluid">

                <!-- Page Title -->
                <div class="row">
                    <div class="col-sm-12">
                        <div class="page-title-box">
                            <div class="float-end">
                                <ol class="breadcrumb">
                                    <li class="breadcrumb-item"><a href="#">primeonX</a></li>
                                    <li class="breadcrumb-item"><a href="#">Bildirimler</a></li>
                                    <li class="breadcrumb-item active">Bildirim Merkezi</li>
                                </ol>
                            </div>
                            <h4 class="page-title">Bildirim Merkezi</h4>
                        </div>
                    </div>
                </div>

                <!-- Summary Widgets -->
                <div class="row">
                    <div class="col-lg-3">
                        <div class="card">
                            <div class="card-body">
                                <div class="row d-flex justify-content-center">
                                    <div class="col">
                                        <p class="text-dark mb-0 text-uppercase fw-semibold">Toplam</p>
                                        <h4 class="my-1"><asp:Label ID="lblWTotal" runat="server" Text="0" /></h4>
                                        <p class="mb-0 text-truncate text-muted">Filtreye göre listelenen toplam kayıt</p>
                                    </div>
                                    <div class="col-auto align-self-center">
                                        <div class="d-flex justify-content-center align-items-center thumb-md bg-light-alt rounded-circle mx-auto">
                                            <i class="ti ti-bell font-24 align-self-center text-muted"></i>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="col-lg-3">
                        <div class="card">
                            <div class="card-body">
                                <div class="row d-flex justify-content-center">
                                    <div class="col">
                                        <p class="text-dark mb-0 text-uppercase fw-semibold">Okunmamış</p>
                                        <h4 class="my-1"><asp:Label ID="lblWUnread" runat="server" Text="0" /></h4>
                                        <p class="mb-0 text-truncate text-muted">Okunmamış bildirim sayısı</p>
                                    </div>
                                    <div class="col-auto align-self-center">
                                        <div class="d-flex justify-content-center align-items-center thumb-md bg-light-alt rounded-circle mx-auto">
                                            <i class="ti ti-mail-opened font-24 align-self-center text-muted"></i>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="col-lg-3">
                        <div class="card">
                            <div class="card-body">
                                <div class="row d-flex justify-content-center">
                                    <div class="col">
                                        <p class="text-dark mb-0 text-uppercase fw-semibold">Son 7 Gün</p>
                                        <h4 class="my-1"><asp:Label ID="lblWLast7" runat="server" Text="0" /></h4>
                                        <p class="mb-0 text-truncate text-muted">Son 7 gün oluşturulanlar</p>
                                    </div>
                                    <div class="col-auto align-self-center">
                                        <div class="d-flex justify-content-center align-items-center thumb-md bg-light-alt rounded-circle mx-auto">
                                            <i class="ti ti-calendar font-24 align-self-center text-muted"></i>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="col-lg-3">
                        <div class="card">
                            <div class="card-body">
                                <div class="row d-flex justify-content-center">
                                    <div class="col">
                                        <p class="text-dark mb-0 text-uppercase fw-semibold">Hata / Başarısız</p>
                                        <h4 class="my-1"><asp:Label ID="lblWFailed" runat="server" Text="0" /></h4>
                                        <p class="mb-0 text-truncate text-muted">Kanal logları geldikçe dolacak</p>
                                    </div>
                                    <div class="col-auto align-self-center">
                                        <div class="d-flex justify-content-center align-items-center thumb-md bg-light-alt rounded-circle mx-auto">
                                            <i class="ti ti-alert-triangle font-24 align-self-center text-muted"></i>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

                <!-- Filters -->
                <div class="row">
                    <div class="col-12">
                        <div class="card">
                            <div class="card-header">
                                <div class="row align-items-center">
                                    <div class="col">
                                        <h4 class="card-title">Filtreler</h4>
                                    </div>
                                    <div class="col-auto d-flex gap-2">

                                        <asp:LinkButton ID="btnOpenCompose" runat="server" CssClass="btn btn-sm btn-de-primary"
                                            CausesValidation="false"
                                            OnClientClick="openComposeModal(); return false;">
                                            <i class="ti ti-plus"></i> Bildirim Oluştur
                                        </asp:LinkButton>

                                        <asp:LinkButton ID="btnPurgeOld" runat="server" CssClass="btn btn-sm btn-outline-danger"
                                            CausesValidation="false" OnClick="btnPurgeOld_Click"
                                            OnClientClick="return confirm('2 aydan eski bildirimler temizlensin mi?');">
                                            <i class="ti ti-trash"></i> 2 Aydan Eskileri Temizle
                                        </asp:LinkButton>

                                        <asp:LinkButton ID="btnRefresh" runat="server" CssClass="btn btn-sm btn-de-secondary"
                                            OnClick="btnRefresh_Click" CausesValidation="false">
                                            <i class="ti ti-refresh"></i> Yenile
                                        </asp:LinkButton>
                                    </div>
                                </div>
                            </div>

                            <div class="card-body">
                                <div class="row g-2">
                                    <div class="col-lg-3">
                                        <asp:Label runat="server" AssociatedControlID="txtSearch" CssClass="form-label" Text="Ara"></asp:Label>
                                        <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" Placeholder="Başlık / mesaj / kullanıcı adı..." />
                                    </div>

                                    <div class="col-lg-2">
                                        <asp:Label runat="server" AssociatedControlID="ddlType" CssClass="form-label" Text="Tip"></asp:Label>
                                        <asp:DropDownList ID="ddlType" runat="server" CssClass="form-select" />
                                    </div>

                                    <div class="col-lg-2">
                                        <asp:Label runat="server" AssociatedControlID="ddlChannel" CssClass="form-label" Text="İletişim Türü"></asp:Label>
                                        <asp:DropDownList ID="ddlChannel" runat="server" CssClass="form-select" />
                                    </div>

                                    <div class="col-lg-2">
                                        <asp:Label runat="server" AssociatedControlID="ddlStatus" CssClass="form-label" Text="Durum"></asp:Label>
                                        <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-select">
                                            <asp:ListItem Text="Tümü" Value="all" />
                                            <asp:ListItem Text="Okunmamış" Value="unread" />
                                            <asp:ListItem Text="Okundu" Value="read" />
                                        </asp:DropDownList>
                                    </div>

                                    <div class="col-lg-1">
                                        <asp:Label runat="server" AssociatedControlID="txtFrom" CssClass="form-label" Text="Başlangıç"></asp:Label>
                                        <asp:TextBox ID="txtFrom" runat="server" CssClass="form-control" TextMode="Date" />
                                    </div>

                                    <div class="col-lg-1">
                                        <asp:Label runat="server" AssociatedControlID="txtTo" CssClass="form-label" Text="Bitiş"></asp:Label>
                                        <asp:TextBox ID="txtTo" runat="server" CssClass="form-control" TextMode="Date" />
                                    </div>

                                    <div class="col-lg-1 d-grid">
                                        <asp:Label runat="server" CssClass="form-label" Text="&nbsp;"></asp:Label>
                                        <asp:LinkButton ID="btnFilter" runat="server" CssClass="btn btn-de-primary"
                                            OnClick="btnFilter_Click" CausesValidation="false">
                                            Filtrele
                                        </asp:LinkButton>
                                    </div>

                                    <div class="col-12">
                                        <div class="d-flex flex-wrap gap-2 mt-2">
                                            <asp:LinkButton ID="btnReset" runat="server" CssClass="btn btn-sm btn-de-secondary"
                                                OnClick="btnReset_Click" CausesValidation="false">
                                                Sıfırla
                                            </asp:LinkButton>

                                            <asp:LinkButton ID="btnBulkRead" runat="server" CssClass="btn btn-sm btn-outline-success"
                                                OnClick="btnBulkRead_Click" CausesValidation="false"
                                                OnClientClick="return confirmBulk('Seçili kayıtlar OKUNDU olarak işaretlensin mi?');">
                                                <i class="ti ti-check"></i> Seçili Okundu
                                            </asp:LinkButton>

                                            <asp:LinkButton ID="btnBulkUnread" runat="server" CssClass="btn btn-sm btn-outline-warning"
                                                OnClick="btnBulkUnread_Click" CausesValidation="false"
                                                OnClientClick="return confirmBulk('Seçili kayıtlar OKUNMADI olarak işaretlensin mi?');">
                                                <i class="ti ti-mail"></i> Seçili Okunmadı
                                            </asp:LinkButton>

                                            <asp:LinkButton ID="btnBulkDelete" runat="server" CssClass="btn btn-sm btn-outline-danger"
                                                OnClick="btnBulkDelete_Click" CausesValidation="false"
                                                OnClientClick="return confirmBulk('Seçili kayıtlar silinsin mi?');">
                                                <i class="ti ti-trash"></i> Seçili Sil
                                            </asp:LinkButton>
                                        </div>
                                    </div>
                                </div>

                            </div>
                        </div>
                    </div>
                </div>

                <!-- List -->
                <div class="row">
                    <div class="col-12">
                        <div class="card">

                            <div class="card-header">
                                <div class="row align-items-center">
                                    <div class="col">
                                        <h4 class="card-title">Bildirimler</h4>
                                    </div>
                                    <div class="col-auto">
                                        <span class="text-muted">Toplam: </span><asp:Label ID="lblTotalCount" runat="server" Text="0" CssClass="fw-semibold" />
                                    </div>
                                </div>
                            </div>

                            <div class="card-body">

                                <asp:Panel ID="pnlEmpty" runat="server" Visible="false">
                                    <div class="text-center py-5">
                                        <div class="mb-2">
                                            <i class="ti ti-inbox font-48 text-muted"></i>
                                        </div>
                                        <h5 class="text-muted mb-1">Kayıt bulunamadı</h5>
                                        <div class="text-muted">Filtreleri genişletmeyi deneyebilirsin.</div>
                                    </div>
                                </asp:Panel>

                                <div class="table-responsive" id="listWrap" runat="server">
                                    <table class="table align-middle mb-0">
                                        <thead class="thead-light">
                                            <tr>
                                                <th style="width:44px;">
                                                    <input type="checkbox" class="form-check-input" id="chkAll" onclick="toggleAll(this)" />
                                                </th>
                                                <th style="width:110px;">Tarih</th>
                                                <th style="width:210px;">Kullanıcı</th>
                                                <th>Başlık / Mesaj</th>
                                                <th style="width:140px;">Tip</th>
                                                <th style="width:110px;">Durum</th>
                                                <th style="width:260px;" class="text-end">İşlemler</th>
                                            </tr>
                                        </thead>

                                        <tbody>
                                            <asp:Repeater ID="rptList" runat="server" OnItemCommand="rptList_ItemCommand" OnItemDataBound="rptList_ItemDataBound">
                                                <ItemTemplate>
                                                    <tr class='<%# Eval("RowCss") %>'>
                                                        <td>
                                                            <input type="checkbox" class="form-check-input rowchk" value='<%# Eval("NotificationID") %>' onclick="collectSelected()" />
                                                        </td>

                                                        <td>
                                                            <div class="text-nowrap"><%# Eval("CreatedText") %></div>
                                                            <div class="text-muted small"><%# Eval("CreatedAgoText") %></div>
                                                        </td>

                                                        <td>
                                                            <div class="d-flex align-items-center">
                                                                <div class="me-2">
                                                                    <%# (Eval("ProfilePic") != DBNull.Value && Eval("ProfilePic").ToString() != "")
                                                                        ? "<img src='" + Eval("ProfilePic") + "' class='rounded-circle thumb-sm me-1' />"
                                                                        : "<span class='thumb-sm justify-content-center d-flex align-items-center bg-warning rounded me-2'><i class='fas fa-user text-white'></i></span>" %>
                                                                </div>
                                                                <div>
                                                                    <div class="fw-semibold"><%# Eval("UserFullName") %></div>
                                                                    <div class="text-muted small"><%# Eval("UserPhoneOrEmail") %></div>
                                                                </div>
                                                            </div>
                                                        </td>

                                                        <td>
                                                            <div class="fw-semibold d-flex align-items-center flex-wrap gap-2">
                                                                <span><%# Eval("TitleHtml") %></span>
                                                                <span><%# Eval("PriorityBadgeHtml") %></span>
                                                                <span><%# Eval("ChannelBadgeHtml") %></span>
                                                                <span><%# Eval("SentBadgeHtml") %></span>
                                                            </div>
                                                            <div class="text-muted small text-truncate" style="max-width: 620px;">
                                                                <%# Eval("MessagePreview") %>
                                                            </div>
                                                        </td>

                                                        <td>
                                                            <span class="badge badge-soft-primary p-2"><%# Eval("NotificationTypeHtml") %></span>
                                                        </td>

                                                        <td>
                                                            <%# Eval("ReadBadgeHtml") %>
                                                        </td>

                                                        <td class="text-end">
                                                            <div class="btn-group">
                                                                <asp:LinkButton ID="btnView" runat="server" CssClass="btn btn-sm btn-de-secondary"
                                                                    CommandName="view" CommandArgument='<%# Eval("NotificationID") %>' CausesValidation="false"
                                                                    ToolTip="Detay / Kanal Durumu"
                                                                    OnClientClick="keepViewOpen();">
                                                                    <i class="ti ti-eye"></i>
                                                                </asp:LinkButton>

                                                                <asp:LinkButton ID="btnReadToggle" runat="server" CssClass="btn btn-sm btn-outline-success"
                                                                    CommandName="toggleRead" CommandArgument='<%# Eval("NotificationID") %>' CausesValidation="false"
                                                                    ToolTip="Okundu / Okunmadı">
                                                                    <%# Eval("ReadBtnText") %>
                                                                </asp:LinkButton>

                                                                <asp:LinkButton ID="btnDelete" runat="server" CssClass="btn btn-sm btn-outline-danger"
                                                                    CommandName="delete" CommandArgument='<%# Eval("NotificationID") %>' CausesValidation="false"
                                                                    ToolTip="Sil">
                                                                    <i class="ti ti-trash"></i>
                                                                </asp:LinkButton>
                                                            </div>
                                                        </td>
                                                    </tr>
                                                </ItemTemplate>
                                            </asp:Repeater>
                                        </tbody>
                                    </table>
                                </div>

                                <!-- Pager -->
                                <div class="row mt-3">
                                    <div class="col-6 align-self-center">
                                        <span class="text-muted">Sayfa: </span>
                                        <asp:Label ID="lblPageInfo" runat="server" Text="1 / 1" CssClass="fw-semibold" />
                                    </div>
                                    <div class="col-6">
                                        <div class="btn-group float-end">
                                            <asp:LinkButton ID="lnkPrev" runat="server" CssClass="btn btn-sm btn-de-secondary"
                                                OnClick="lnkPrev_Click" CausesValidation="false">
                                                <i class="fa fa-chevron-left"></i>
                                            </asp:LinkButton>
                                            <asp:LinkButton ID="lnkNext" runat="server" CssClass="btn btn-sm btn-de-secondary"
                                                OnClick="lnkNext_Click" CausesValidation="false">
                                                <i class="fa fa-chevron-right"></i>
                                            </asp:LinkButton>
                                        </div>
                                    </div>
                                </div>

                            </div><!-- end card-body -->
                        </div>
                    </div>
                </div>

            </div><!-- container -->
        </div><!-- page-content-tab -->
    </div><!-- page-wrapper -->

    <!-- VIEW MODAL (AYNI) -->
    <div class="modal fade" id="viewModal" tabindex="-1" aria-hidden="true" data-bs-backdrop="static" data-bs-keyboard="false">
        <div class="modal-dialog modal-lg modal-dialog-centered">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title">Bildirim Detayı</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close" onclick="closeViewModalState()"></button>
                </div>
                <div class="modal-body">

                    <div class="d-flex justify-content-between align-items-start mb-2">
                        <div>
                            <div class="fw-semibold"><asp:Label ID="lblViewTitle" runat="server" /></div>
                            <div class="text-muted small">
                                <asp:Label ID="lblViewMeta" runat="server" />
                            </div>
                        </div>
                        <div class="text-end">
                            <asp:Label ID="lblViewStatus" runat="server" />
                            <div class="mt-2">
                                <asp:Label ID="lblViewChannel" runat="server" />
                                <asp:Label ID="lblViewSent" runat="server" />
                            </div>
                        </div>
                    </div>

                    <div class="row g-2 mt-2">
                        <div class="col-lg-6">
                            <div class="card bg-light-alt mb-0">
                                <div class="card-body py-2">
                                    <div class="text-muted small mb-1">Kanal Bilgileri</div>
                                    <div class="d-flex flex-wrap gap-2">
                                        <span class="badge bg-light text-dark">Son Gönderim: <asp:Label ID="lblViewSentAt" runat="server" Text="-" /></span>
                                        <span class="badge bg-light text-dark">Gönderim Adedi: <asp:Label ID="lblViewSendCount" runat="server" Text="-" /></span>
                                        <span class="badge bg-light text-dark">Hedef: <asp:Label ID="lblViewAudience" runat="server" Text="-" /></span>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="col-lg-6">
                            <div class="card bg-light-alt mb-0">
                                <div class="card-body py-2">
                                    <div class="text-muted small mb-1">Öncelik</div>
                                    <asp:Label ID="lblViewPriority" runat="server" />
                                </div>
                            </div>
                        </div>
                    </div>

                    <hr class="my-3" />

                    <div style="white-space: pre-wrap;">
                        <asp:Label ID="lblViewMessage" runat="server" />
                    </div>
                </div>
                <div class="modal-footer d-flex justify-content-between">
                    <div class="text-muted small">
                        <i class="ti ti-info-circle"></i> Email / WhatsApp / Push entegrasyonları geldikçe buradan kanal durumları daha da genişletilebilir.
                    </div>
                    <button type="button" class="btn btn-de-secondary" data-bs-dismiss="modal" onclick="closeViewModalState()">Kapat</button>
                </div>
            </div>
        </div>
    </div>

    <!-- COMPOSE MODAL -->
    <div class="modal fade" id="composeModal" tabindex="-1" aria-hidden="true" data-bs-backdrop="static" data-bs-keyboard="false">
        <div class="modal-dialog modal-lg modal-dialog-centered">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title">Bildirim Oluştur</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close" onclick="closeComposeModalState()"></button>
                </div>

                <div class="modal-body">
                    <div class="row g-2">
                        <div class="col-lg-6">
                            <label class="form-label">Hedef</label>
                            <asp:DropDownList ID="ddlTarget" runat="server" CssClass="form-select">
                                <asp:ListItem Text="Tüm Aktif Öğrenciler (Kurslardan)" Value="all_students" />
                                <asp:ListItem Text="Kursa Göre (Aktif Öğrenciler)" Value="by_course" />
                                <asp:ListItem Text="Tek Kullanıcı (ID)" Value="single_user" />
                            </asp:DropDownList>
                            <div class="text-muted small mt-1">Kurs veya tek kullanıcı seçimi için aşağıyı doldur.</div>
                        </div>

                        <div class="col-lg-6">
                            <label class="form-label">Kurs / UserID</label>
                            <div class="row g-2">
                                <div class="col-7">
                                    <asp:DropDownList ID="ddlCourse" runat="server" CssClass="form-select" />
                                </div>
                                <div class="col-5">
                                    <asp:TextBox ID="txtSingleUserId" runat="server" CssClass="form-control" Placeholder="UserID" />
                                </div>
                            </div>
                        </div>

                        <div class="col-lg-6">
                            <label class="form-label">Bildirim Tipi</label>
                            <asp:TextBox ID="txtType" runat="server" CssClass="form-control" Placeholder="Örn: AttendanceWarning / PaymentReminder" />
                        </div>

                        <div class="col-lg-6">
                            <label class="form-label">Öncelik</label>
                            <asp:DropDownList ID="ddlPriority" runat="server" CssClass="form-select">
                                <asp:ListItem Text="Normal" Value="normal" />
                                <asp:ListItem Text="Önemli" Value="high" />
                            </asp:DropDownList>
                            <div class="text-muted small mt-1">Önemli seçilirse tip "Critical_" prefix ile kaydedilir (UI etiketi için).</div>
                        </div>

                        <div class="col-12">
                            <label class="form-label">Başlık</label>
                            <asp:TextBox ID="txtTitle" runat="server" CssClass="form-control" MaxLength="200" />
                        </div>

                        <div class="col-12">
                            <label class="form-label">Mesaj</label>
                            <asp:TextBox ID="txtMessage" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="5" MaxLength="1000" />
                        </div>

                        <div class="col-12">
                            <div class="card bg-light-alt mb-0">
                                <div class="card-body py-2">
                                    <div class="d-flex flex-wrap gap-3 align-items-center">
                                        <div class="fw-semibold">Kanallar</div>

                                        <!-- ✅ FIX: InApp artık opsiyonel -->
                                        <div class="form-check">
                                            <asp:CheckBox ID="chkSendInApp" runat="server" CssClass="form-check-input" Checked="true" />
                                            <label class="form-check-label" for="<%= chkSendInApp.ClientID %>">Uygulama içi</label>
                                        </div>

                                        <div class="form-check">
                                            <asp:CheckBox ID="chkSendEmail" runat="server" CssClass="form-check-input" />
                                            <label class="form-check-label" for="<%= chkSendEmail.ClientID %>">Email</label>
                                        </div>

                                        <div class="form-check" title="Henüz entegre değil">
                                            <input class="form-check-input" type="checkbox" disabled />
                                            <label class="form-check-label">WhatsApp</label>
                                        </div>

                                        <div class="form-check" title="Henüz entegre değil">
                                            <input class="form-check-input" type="checkbox" disabled />
                                            <label class="form-check-label">Push</label>
                                        </div>

                                        <span class="text-muted small ms-auto">
                                            Hedef Kitle: <asp:Label ID="lblAudienceCount" runat="server" Text="-" CssClass="fw-semibold" />
                                        </span>
                                    </div>
                                </div>
                            </div>
                            <div class="text-muted small mt-1">
                                En az 1 kanal seçmelisin (Uygulama içi veya Email).
                            </div>
                        </div>

                        <div class="col-12">
                            <div class="d-flex gap-2 justify-content-end mt-1">
                                <asp:LinkButton ID="btnPreviewAudience" runat="server" CssClass="btn btn-sm btn-outline-secondary"
                                    OnClick="btnPreviewAudience_Click" CausesValidation="false"
                                    OnClientClick="keepComposeOpen();">
                                    <i class="ti ti-users"></i> Hedefi Hesapla
                                </asp:LinkButton>
                            </div>
                        </div>

                    </div>
                </div>

                <div class="modal-footer">
                    <asp:LinkButton ID="btnSend" runat="server" CssClass="btn btn-de-primary"
                        OnClick="btnSend_Click" CausesValidation="false"
                        OnClientClick="keepComposeOpen(); return confirm('Bildirim oluşturulsun mu?');">
                        <i class="ti ti-send"></i> Gönder
                    </asp:LinkButton>
                    <button type="button" class="btn btn-de-secondary" data-bs-dismiss="modal" onclick="closeComposeModalState()">Kapat</button>
                </div>
            </div>
        </div>
    </div>

    <script type="text/javascript">
        function keepComposeOpen() {
            var hf = document.getElementById('<%= hfComposeOpen.ClientID %>');
            if (hf) hf.value = '1';
        }
        function closeComposeModalState() {
            var hf = document.getElementById('<%= hfComposeOpen.ClientID %>');
            if (hf) hf.value = '0';
        }

        function keepViewOpen() {
            var hf = document.getElementById('<%= hfViewOpen.ClientID %>');
            if (hf) hf.value = '1';
        }
        function closeViewModalState() {
            var hf = document.getElementById('<%= hfViewOpen.ClientID %>');
            if (hf) hf.value = '0';
        }

        function openComposeModal() {
            keepComposeOpen();
            var el = document.getElementById('composeModal');
            var m = bootstrap.Modal.getOrCreateInstance(el, { backdrop: 'static', keyboard: false });
            m.show();
        }

        function openViewModal() {
            keepViewOpen();
            var el = document.getElementById('viewModal');
            var m = bootstrap.Modal.getOrCreateInstance(el, { backdrop: 'static', keyboard: false });
            m.show();
        }

        document.addEventListener('DOMContentLoaded', function () {
            var vm = document.getElementById('viewModal');
            if (vm) vm.addEventListener('hidden.bs.modal', function () { closeViewModalState(); });

            var cm = document.getElementById('composeModal');
            if (cm) cm.addEventListener('hidden.bs.modal', function () { closeComposeModalState(); });
        });

        function toggleAll(master) {
            var checks = document.querySelectorAll('.rowchk');
            for (var i = 0; i < checks.length; i++) checks[i].checked = master.checked;
            collectSelected();
        }

        function collectSelected() {
            var ids = [];
            var checks = document.querySelectorAll('.rowchk');
            for (var i = 0; i < checks.length; i++) {
                if (checks[i].checked) ids.push(checks[i].value);
            }
            var hf = document.getElementById('<%= hfSelectedIds.ClientID %>');
            if (hf) hf.value = ids.join(',');
        }

        function confirmBulk(msg) {
            collectSelected();
            var hf = document.getElementById('<%= hfSelectedIds.ClientID %>');
            if (!hf || !hf.value) {
                alert('Önce en az 1 kayıt seç.');
                return false;
            }
            return confirm(msg);
        }
    </script>

</asp:Content>