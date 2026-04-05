<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="member-details.aspx.cs" Inherits="primeonx_next.member_details" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

  <link href="<%= ResolveUrl("~/assets/css/pages/member-details.css") %>" rel="stylesheet" type="text/css" />

<div class="page-wrapper md-page">
    <div class="page-content-tab">
        <div class="container-fluid">

            <div class="row">
                <div class="col-sm-12">
                    <div class="page-title-box">
                        <div class="float-end">
                            <ol class="breadcrumb">
                                <li class="breadcrumb-item"><a href="dashboard.aspx">PrimeOnX</a></li>
                                <li class="breadcrumb-item"><a href="members.aspx">Üyeler</a></li>
                                <li class="breadcrumb-item active">Üye Detayı</li>
                            </ol>
                        </div>
                        <h4 class="page-title">Öğrenci Detayları</h4>
                    </div>
                </div>
            </div>

            <asp:Panel ID="pnlMissing" runat="server" Visible="false" CssClass="md-alert mb-4">
                Öğrenci bulunamadı veya geçersiz bir kayıt istendi.
            </asp:Panel>

            <asp:Panel ID="pnlPage" runat="server">
                <asp:HiddenField ID="hfUserId" runat="server" />
                <asp:HiddenField ID="hfLatestCourseId" runat="server" />
                <asp:HiddenField ID="hfLatestCourseStudentId" runat="server" />

                <asp:Panel ID="pnlActionMessage" runat="server" Visible="false" CssClass="alert alert-success border-0 mb-4"></asp:Panel>

                <div class="row">
                    <div class="col-12">
                        <div class="card md-card md-soft mb-4">
                            <div class="card-body p-4">
                                <div class="row align-items-center g-4">
                                    <div class="col-xl-7 col-lg-8">
                                        <div class="md-profile-wrap">
                                            <asp:Image ID="imgAvatar" runat="server" CssClass="md-avatar-img" Visible="false" />
                                            <asp:Panel ID="pnlAvatarFallback" runat="server" CssClass="md-avatar">
                                                <asp:Literal ID="litInitials" runat="server"></asp:Literal>
                                            </asp:Panel>

                                            <div>
                                                <h2 class="md-name"><asp:Literal ID="litFullName" runat="server"></asp:Literal></h2>
                                                <div class="md-sub"><asp:Literal ID="litCurrentCourseTitle" runat="server"></asp:Literal></div>
                                                <div class="md-badges">
                                                    <asp:Literal ID="litRoleBadge" runat="server"></asp:Literal>
                                                    <asp:Literal ID="litStatusBadge" runat="server"></asp:Literal>
                                                    <asp:Literal ID="litDebtBadge" runat="server"></asp:Literal>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-xl-5 col-lg-4">
                                        <div class="md-info-grid">
                                            <div class="md-info-item">
                                                <div class="md-info-label">Üye ID</div>
                                                <div class="md-info-value"><asp:Literal ID="litUserID" runat="server"></asp:Literal></div>
                                            </div>
                                            <div class="md-info-item">
                                                <div class="md-info-label">TC / Belge No</div>
                                                <div class="md-info-value"><asp:Literal ID="litDocNumber" runat="server"></asp:Literal></div>
                                            </div>
                                            <div class="md-info-item">
                                                <div class="md-info-label">Telefon</div>
                                                <div class="md-info-value"><asp:Literal ID="litPhone" runat="server"></asp:Literal></div>
                                            </div>
                                            <div class="md-info-item">
                                                <div class="md-info-label">E-posta</div>
                                                <div class="md-info-value"><asp:Literal ID="litEmail" runat="server"></asp:Literal></div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="row g-3 mb-4">
                    <div class="col-xl-3 col-md-6"><div class="md-kpi"><div class="md-kpi-label">Toplam Kurs</div><div class="md-kpi-value"><asp:Literal ID="litKpiCourseCount" runat="server"></asp:Literal></div></div></div>
                    <div class="col-xl-3 col-md-6"><div class="md-kpi"><div class="md-kpi-label">Toplam Ödenen</div><div class="md-kpi-value"><asp:Literal ID="litKpiPaid" runat="server"></asp:Literal></div></div></div>
                    <div class="col-xl-3 col-md-6"><div class="md-kpi"><div class="md-kpi-label">Kalan Ödeme</div><div class="md-kpi-value"><asp:Literal ID="litKpiRemaining" runat="server"></asp:Literal></div></div></div>
                    <div class="col-xl-3 col-md-6"><div class="md-kpi"><div class="md-kpi-label">Devamsızlık</div><div class="md-kpi-value"><asp:Literal ID="litKpiAbsent" runat="server"></asp:Literal></div></div></div>
                </div>

                <div class="card md-card">
                    <div class="card-body p-0">
                        <ul class="nav nav-tabs" role="tablist">
                            <li id="liTabGeneral" runat="server" ClientIDMode="Static" class="nav-item"><a class="nav-link active" data-bs-toggle="tab" href="#tabGeneral" role="tab">Genel Bilgiler</a></li>
                            <li id="liTabPayments" runat="server" ClientIDMode="Static" class="nav-item"><a class="nav-link" data-bs-toggle="tab" href="#tabPayments" role="tab">Ödemeler</a></li>
                            <li id="liTabAttendance" runat="server" ClientIDMode="Static" class="nav-item"><a class="nav-link" data-bs-toggle="tab" href="#tabAttendance" role="tab">Devamsızlık</a></li>
                            <li id="liTabNotifications" runat="server" ClientIDMode="Static" class="nav-item"><a class="nav-link" data-bs-toggle="tab" href="#tabNotifications" role="tab">Bildirimler</a></li>
                            <li id="liTabCourses" runat="server" ClientIDMode="Static" class="nav-item"><a class="nav-link" data-bs-toggle="tab" href="#tabCourses" role="tab">Kurs Geçmişi</a></li>
                        </ul>

                        <div class="tab-content">
                            <div id="tabGeneral" runat="server" ClientIDMode="Static" class="tab-pane fade show active" role="tabpanel">
                                <div class="d-flex justify-content-between align-items-center mb-3 flex-wrap gap-2">
                                    <h5 class="md-section-title mb-0">Genel Bilgiler Yönetimi</h5>
                                    <div class="md-actions-right">
                                        <asp:LinkButton ID="btnToggleGeneralEdit" runat="server" CssClass="md-btn md-btn-primary" OnClick="btnToggleGeneralEdit_Click"><i class="ti ti-edit"></i> Düzenle</asp:LinkButton>
                                        <asp:LinkButton ID="btnToggleEmailPanel" runat="server" CssClass="md-btn md-btn-info" OnClick="btnToggleEmailPanel_Click"><i class="ti ti-mail"></i> Mail Gönder</asp:LinkButton>
                                        <asp:LinkButton ID="btnToggleSmsPanel" runat="server" CssClass="md-btn md-btn-warning" OnClick="btnToggleSmsPanel_Click"><i class="ti ti-message"></i> SMS Gönder</asp:LinkButton>
                                        <asp:LinkButton ID="btnToggleNotificationPanel" runat="server" CssClass="md-btn md-btn-success" OnClick="btnToggleNotificationPanel_Click"><i class="ti ti-bell"></i> Bildirimler</asp:LinkButton>
                                    </div>
                                </div>

                                <asp:Panel ID="pnlGeneralEdit" runat="server" Visible="false" CssClass="md-inline-panel mb-4">
                                    <div class="row g-3">
                                        <div class="col-md-6"><label class="md-label">Ad</label><asp:TextBox ID="txtEditFirstName" runat="server" CssClass="md-input"></asp:TextBox></div>
                                        <div class="col-md-6"><label class="md-label">Soyad</label><asp:TextBox ID="txtEditSurname" runat="server" CssClass="md-input"></asp:TextBox></div>
                                        <div class="col-md-6"><label class="md-label">Kullanıcı Adı</label><asp:TextBox ID="txtEditUsername" runat="server" CssClass="md-input"></asp:TextBox></div>
                                        <div class="col-md-6"><label class="md-label">TC / Belge No</label><asp:TextBox ID="txtEditDocNumber" runat="server" CssClass="md-input"></asp:TextBox></div>
                                        <div class="col-md-6"><label class="md-label">Telefon</label><asp:TextBox ID="txtEditPhone" runat="server" CssClass="md-input"></asp:TextBox></div>
                                        <div class="col-md-6"><label class="md-label">E-posta</label><asp:TextBox ID="txtEditEmail" runat="server" CssClass="md-input"></asp:TextBox></div>
                                        <div class="col-md-6"><label class="md-label">Doğum Tarihi</label><asp:TextBox ID="txtEditBirthDate" runat="server" TextMode="Date" CssClass="md-input"></asp:TextBox></div>
                                        <div class="col-md-6"><label class="md-label">Şehir / Ülke</label><asp:TextBox ID="txtEditCityCountry" runat="server" CssClass="md-input"></asp:TextBox></div>
                                        <div class="col-12"><label class="md-label">Adres</label><asp:TextBox ID="txtEditAddress" runat="server" CssClass="md-input"></asp:TextBox></div>
                                        <div class="col-md-6"><label class="md-label">Facebook</label><asp:TextBox ID="txtEditFacebook" runat="server" CssClass="md-input"></asp:TextBox></div>
                                        <div class="col-md-6"><label class="md-label">Instagram</label><asp:TextBox ID="txtEditInstagram" runat="server" CssClass="md-input"></asp:TextBox></div>
                                        <div class="col-md-6"><label class="md-label">LinkedIn</label><asp:TextBox ID="txtEditLinkedIn" runat="server" CssClass="md-input"></asp:TextBox></div>
                                        <div class="col-md-6"><label class="md-label">Web</label><asp:TextBox ID="txtEditWeb" runat="server" CssClass="md-input"></asp:TextBox></div>
                                    </div>
                                    <div class="md-actions mt-3 mb-2">
                                        <asp:LinkButton ID="btnSaveGeneral" runat="server" CssClass="md-btn md-btn-primary" OnClick="btnSaveGeneral_Click"><i class="ti ti-device-floppy"></i> Kaydet</asp:LinkButton>
                                        <asp:LinkButton ID="btnCancelGeneralEdit" runat="server" CssClass="md-btn" OnClick="btnCancelGeneralEdit_Click"><i class="ti ti-x"></i> Vazgeç</asp:LinkButton>
                                    </div>
                                </asp:Panel>

                                <asp:Panel ID="pnlEmailForm" runat="server" Visible="false" CssClass="md-inline-panel mb-4">
                                    <div class="row g-3">
                                        <div class="col-md-12"><label class="md-label">Konu</label><asp:TextBox ID="txtEmailSubject" runat="server" CssClass="md-input"></asp:TextBox></div>
                                        <div class="col-md-12"><label class="md-label">Mesaj</label><asp:TextBox ID="txtEmailBody" runat="server" TextMode="MultiLine" Rows="6" CssClass="md-input md-textarea"></asp:TextBox></div>
                                        <asp:TextBox ID="txtEmailTo" runat="server" CssClass="d-none"></asp:TextBox>
                                    </div>
                                    <div class="md-actions mt-3 mb-2">
                                        <asp:LinkButton ID="btnSendEmail" runat="server" CssClass="md-btn md-btn-info" OnClick="btnSendEmail_Click"><i class="ti ti-send"></i> Mail Gönder</asp:LinkButton>
                                        <asp:LinkButton ID="btnCancelEmail" runat="server" CssClass="md-btn" OnClick="btnCancelEmail_Click"><i class="ti ti-x"></i> Vazgeç</asp:LinkButton>
                                    </div>
                                </asp:Panel>

                                <asp:Panel ID="pnlSmsForm" runat="server" Visible="false" CssClass="md-inline-panel mb-4">
                                    <div class="row g-3">
                                        <div class="col-md-12"><label class="md-label">SMS Başlık</label><asp:TextBox ID="txtSmsTitle" runat="server" CssClass="md-input"></asp:TextBox></div>
                                        <div class="col-md-12"><label class="md-label">SMS Mesajı</label><asp:TextBox ID="txtSmsMessage" runat="server" TextMode="MultiLine" Rows="5" CssClass="md-input md-textarea"></asp:TextBox></div>
                                    </div>
                                    <div class="md-actions mt-3 mb-2">
                                        <asp:LinkButton ID="btnSendSms" runat="server" CssClass="md-btn md-btn-warning" OnClick="btnSendSms_Click"><i class="ti ti-message"></i> SMS Gönder</asp:LinkButton>
                                        <asp:LinkButton ID="btnCancelSms" runat="server" CssClass="md-btn" OnClick="btnCancelSms_Click"><i class="ti ti-x"></i> Vazgeç</asp:LinkButton>
                                    </div>
                                </asp:Panel>

                                <asp:Panel ID="pnlNotificationForm" runat="server" Visible="false" CssClass="md-inline-panel mb-4">
                                    <div class="row g-3">
                                        <div class="col-md-6"><label class="md-label">Başlık</label><asp:TextBox ID="txtNotifTitle" runat="server" CssClass="md-input"></asp:TextBox></div>
                                        <div class="col-md-6"><label class="md-label">İletişim Türü</label><asp:TextBox ID="txtNotifType" runat="server" CssClass="md-input"></asp:TextBox></div>
                                        <div class="col-md-12"><label class="md-label">Mesaj</label><asp:TextBox ID="txtNotifMessage" runat="server" TextMode="MultiLine" Rows="6" CssClass="md-input md-textarea"></asp:TextBox></div>
                                    </div>
                                    <div class="md-actions mt-3 mb-2">
                                        <asp:LinkButton ID="btnSendInlineNotification" runat="server" CssClass="md-btn md-btn-success" OnClick="btnSendInlineNotification_Click"><i class="ti ti-bell-ringing"></i> Bildirim Gönder</asp:LinkButton>
                                        <asp:LinkButton ID="btnCancelNotification" runat="server" CssClass="md-btn" OnClick="btnCancelNotification_Click"><i class="ti ti-x"></i> Vazgeç</asp:LinkButton>
                                    </div>
                                </asp:Panel>

                                <asp:Panel ID="pnlGeneralStaticInfo" runat="server">
                                <div class="row g-4">
                                    <div class="col-xl-6">
                                        <div class="card md-card mb-0">
                                            <div class="card-body">
                                                <h5 class="md-section-title mb-3">Temel Bilgiler</h5>
                                                <div class="md-info-grid">
                                                    <div class="md-info-item"><div class="md-info-label">Ad Soyad</div><div class="md-info-value"><asp:Literal ID="litGeneralFullName" runat="server"></asp:Literal></div></div>
                                                    <div class="md-info-item"><div class="md-info-label">Kullanıcı Adı</div><div class="md-info-value"><asp:Literal ID="litUsername" runat="server"></asp:Literal></div></div>
                                                    <div class="md-info-item"><div class="md-info-label">Doğum Tarihi</div><div class="md-info-value"><asp:Literal ID="litBirthDate" runat="server"></asp:Literal></div></div>
                                                    <div class="md-info-item"><div class="md-info-label">Şehir / Ülke</div><div class="md-info-value"><asp:Literal ID="litCityCountry" runat="server"></asp:Literal></div></div>
                                                    <div class="md-info-item"><div class="md-info-label">Güncel Kurs</div><div class="md-info-value"><asp:Literal ID="litGeneralCourse" runat="server"></asp:Literal></div></div>
                                                    <div class="md-info-item"><div class="md-info-label">Kayıt Durumu</div><div class="md-info-value"><asp:Literal ID="litGeneralStatus" runat="server"></asp:Literal></div></div>
                                                    <div class="md-info-item" style="grid-column:1/-1"><div class="md-info-label">Adres</div><div class="md-info-value"><asp:Literal ID="litAddress" runat="server"></asp:Literal></div></div>
                                                    <div class="md-info-item"><div class="md-info-label">Kayıt Tarihi</div><div class="md-info-value"><asp:Literal ID="litCreatedDate" runat="server"></asp:Literal></div></div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-xl-6">
                                        <div class="card md-card mb-0">
                                            <div class="card-body">
                                                <h5 class="md-section-title mb-3">Sosyal / İletişim Bağlantıları</h5>
                                                <div class="md-info-grid">
                                                    <div class="md-info-item"><div class="md-info-label">Facebook</div><div class="md-info-value"><asp:Literal ID="litFacebook" runat="server"></asp:Literal></div></div>
                                                    <div class="md-info-item"><div class="md-info-label">Instagram</div><div class="md-info-value"><asp:Literal ID="litInstagram" runat="server"></asp:Literal></div></div>
                                                    <div class="md-info-item"><div class="md-info-label">LinkedIn</div><div class="md-info-value"><asp:Literal ID="litLinkedIn" runat="server"></asp:Literal></div></div>
                                                    <div class="md-info-item"><div class="md-info-label">Web</div><div class="md-info-value"><asp:Literal ID="litWeb" runat="server"></asp:Literal></div></div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                </asp:Panel>
                            </div>

                            <div id="tabPayments" runat="server" ClientIDMode="Static" class="tab-pane fade" role="tabpanel">
                                <div class="card md-card mb-0">
                                    <div class="card-body">
                                        <div class="d-flex justify-content-between align-items-center mb-3 flex-wrap gap-2">
                                            <div>
                                                <h5 class="md-section-title">Ödeme Geçmişi</h5>
                                                <div class="md-muted">Üyenin kurs bazlı ödeme özeti listelenir.</div>
                                            </div>
                                            <div class="md-actions-right">
                                                <asp:LinkButton ID="btnTakePayment" runat="server" CssClass="md-btn md-btn-success" OnClick="btnTakePayment_Click"><i class="ti ti-credit-card"></i> Ödeme Al</asp:LinkButton>
                                                <asp:LinkButton ID="btnGoPaymentDetails" runat="server" CssClass="md-btn md-btn-info" OnClick="btnGoPaymentDetails_Click"><i class="ti ti-receipt"></i> Ödeme Detayı</asp:LinkButton>
                                            </div>
                                        </div>
                                        <asp:Panel ID="pnlPaymentsEmpty" runat="server" Visible="false" CssClass="md-empty mb-3">Ödeme kaydı bulunamadı.</asp:Panel>
                                        <div class="md-table-wrap">
                                            <table class="table table-hover align-middle">
                                                <thead>
                                                    <tr>
                                                        <th>ID</th>
                                                        <th>Kurs Adı</th>
                                                        <th>Durum</th>
                                                        <th>Bitiş Tarihi</th>
                                                        <th>Kurs Ücreti</th>
                                                        <th>Kalan Ücret</th>
                                                        <th>Son Ödeme Tarihi</th>
                                                        <th>Yöntem</th>
                                                        <th>Ödeme Alan User</th>
                                                        <th>Bildirim</th>
                                                    </tr>
                                                </thead>
                                                <tbody>
                                                    <asp:Repeater ID="rptPayments" runat="server">
                                                        <ItemTemplate>
                                                            <tr>
                                                                <td><%# ToText(Eval("CourseStudentID")) %></td>
                                                                <td><%# ToText(Eval("CourseName")) %></td>
                                                                <td><span class='<%# GetStatusCss(Eval("CourseStatus")) %>'><%# ToText(Eval("CourseStatus")) %></span></td>
                                                                <td><%# FormatDate(Eval("EndDate")) %></td>
                                                                <td><%# FormatMoney(Eval("CourseFee")) %></td>
                                                                <td><span class='<%# GetDebtCss(Eval("RemainingAmount")) %>'><%# FormatMoney(Eval("RemainingAmount")) %></span></td>
                                                                <td><%# FormatDate(Eval("LastPaymentDate")) %></td>
                                                                <td><%# ToText(Eval("PaymentMethod")) %></td>
                                                                <td>
                                                                    <div class="md-person-block">
                                                                        <span><%# ToText(Eval("ReceiverName")) %></span>
                                                                        <span class="md-person-id"><%# ToText(Eval("ReceiverUserId")) %></span>
                                                                    </div>
                                                                </td>
                                                                <td><span class='<%# GetPaymentNotifCss(Eval("PaymentNotification"), Eval("RemainingAmount"), Eval("PaymentStatus"), Eval("PaymentMethod")) %>'><%# GetPaymentNotifText(Eval("PaymentNotification"), Eval("RemainingAmount"), Eval("PaymentStatus"), Eval("PaymentMethod")) %></span></td>
                                                            </tr>
                                                        </ItemTemplate>
                                                    </asp:Repeater>
                                                </tbody>
                                            </table>
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <div id="tabAttendance" runat="server" ClientIDMode="Static" class="tab-pane fade" role="tabpanel">
                                <div class="card md-card mb-0">
                                    <div class="card-body">
                                        <div class="d-flex justify-content-between align-items-center mb-3 flex-wrap gap-2">
                                            <h5 class="md-section-title mb-0">Devamsızlık Kayıtları</h5>
                                            <div class="md-actions-right">
                                                <asp:LinkButton ID="btnGoAttendanceManage" runat="server" CssClass="md-btn md-btn-primary" OnClick="btnGoAttendanceManage_Click"><i class="ti ti-calendar-event"></i> Devamsızlığı Yönet</asp:LinkButton>
                                            </div>
                                        </div>
                                        <asp:Panel ID="pnlAttendanceEmpty" runat="server" Visible="false" CssClass="md-empty mb-3">Devamsızlık kaydı bulunamadı.</asp:Panel>
                                        <div class="md-table-wrap">
                                            <table class="table table-hover align-middle">
                                                <thead>
                                                    <tr>
                                                        <th>Öğrenci Adı</th>
                                                        <th>Yoklama Alan Instructor</th>
                                                        <th>Katılmadığı Tarih</th>
                                                        <th>Durum</th>
                                                        <th>Yoklama Alan User</th>
                                                        <th>Yoklama Alınan Tarih</th>
                                                    </tr>
                                                </thead>
                                                <tbody>
                                                    <asp:Repeater ID="rptAttendance" runat="server">
                                                        <ItemTemplate>
                                                            <tr>
                                                                <td class="md-nowrap"><%# ToText(Eval("StudentName")) %></td>
                                                                <td>
                                                                    <div class="md-person-block">
                                                                        <span><%# ToText(Eval("InstructorName")) %></span>
                                                                        <span class="md-person-id"><%# ToText(Eval("InstructorDisplayId")) %></span>
                                                                    </div>
                                                                </td>
                                                                <td><%# FormatDate(Eval("AbsentDate")) %></td>
                                                                <td><span class='<%# GetAttendanceStatusCss(Eval("StatusText")) %>'><%# ToText(Eval("StatusText")) %></span></td>
                                                                <td><%# ToText(Eval("InstructorDisplayId")) %></td>
                                                                <td><%# FormatDateTime(Eval("CreatedAt")) %></td>
                                                            </tr>
                                                        </ItemTemplate>
                                                    </asp:Repeater>
                                                </tbody>
                                            </table>
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <div id="tabNotifications" runat="server" ClientIDMode="Static" class="tab-pane fade" role="tabpanel">
                                <div class="card md-card mb-0">
                                    <div class="card-body">
                                        <div class="d-flex justify-content-between align-items-center mb-3 flex-wrap gap-2">
                                            <h5 class="md-section-title mb-0">Bildirim Geçmişi</h5>
                                            <div class="md-actions-right">
                                                <asp:LinkButton ID="btnNotifMailTop" runat="server" CssClass="md-btn md-btn-info" OnClick="btnToggleEmailPanel_Click"><i class="ti ti-mail"></i> Mail Gönder</asp:LinkButton>
                                                <asp:LinkButton ID="btnNotifSmsTop" runat="server" CssClass="md-btn md-btn-warning" OnClick="btnToggleSmsPanel_Click"><i class="ti ti-message"></i> SMS Gönder</asp:LinkButton>
                                                <asp:LinkButton ID="btnOpenNotificationCenter" runat="server" CssClass="md-btn md-btn-success" OnClick="btnOpenNotificationCenter_Click"><i class="ti ti-layout-grid"></i> Bildirim Merkezi</asp:LinkButton>
                                            </div>
                                        </div>
                                        <asp:Panel ID="pnlNotifEmpty" runat="server" Visible="false" CssClass="md-empty mb-3">Bildirim kaydı bulunamadı.</asp:Panel>
                                        <div class="md-table-wrap">
                                            <table class="table table-hover align-middle">
                                                <thead>
                                                    <tr>
                                                        <th>Başlık</th>
                                                        <th>Mesaj</th>
                                                        <th>Gönderen</th>
                                                        <th>Kanal</th>
                                                        <th>İletişim Türü</th>
                                                        <th>Durum</th>
                                                        <th>Gönderme Tarihi</th>
                                                        <th>İşlem</th>
                                                    </tr>
                                                </thead>
                                                <tbody>
                                                    <asp:Repeater ID="rptNotifications" runat="server" OnItemCommand="rptNotifications_ItemCommand">
                                                        <ItemTemplate>
                                                            <tr>
                                                                <td><%# ToText(Eval("Title")) %></td>
                                                                <td><%# ToText(Eval("MessagePreview")) %></td>
                                                                <td><%# ToText(Eval("SenderName")) %></td>
                                                                <td><span class='<%# GetChannelCss(Eval("Channel")) %>'><%# FormatChannel(Eval("Channel")) %></span></td>
                                                                <td><span class='md-pill md-pill-primary'><%# ToText(Eval("NotificationType")) %></span></td>
                                                                <td><span class='<%# Convert.ToInt32(Eval("IsRead")) == 1 ? "md-pill md-pill-success" : "md-pill md-pill-warning" %>'><%# Convert.ToInt32(Eval("IsRead")) == 1 ? "Okundu" : "Okunmadı" %></span></td>
                                                                <td><%# FormatDateTime(Eval("CreatedDT")) %></td>
                                                                <td>
                                                                    <asp:LinkButton ID="btnResendNotif" runat="server" CssClass="md-btn md-btn-primary" CommandName="resend" CommandArgument='<%# Eval("NotificationID") %>'><i class="ti ti-refresh"></i> Tekrar Gönder</asp:LinkButton>
                                                                </td>
                                                            </tr>
                                                        </ItemTemplate>
                                                    </asp:Repeater>
                                                </tbody>
                                            </table>
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <div id="tabCourses" runat="server" ClientIDMode="Static" class="tab-pane fade" role="tabpanel">
                                <div class="card md-card mb-0">
                                    <div class="card-body">
                                        <div class="d-flex justify-content-between align-items-center mb-3 flex-wrap gap-2">
                                            <h5 class="md-section-title mb-0">Kurs Geçmişi</h5>
                                            <div class="md-actions-right">
                                                <asp:LinkButton ID="btnGoCourseEdit" runat="server" CssClass="md-btn md-btn-primary" OnClick="btnGoCourseEdit_Click"><i class="ti ti-school"></i> Kursu Düzenle</asp:LinkButton>
                                            </div>
                                        </div>
                                        <asp:Panel ID="pnlCourseEmpty" runat="server" Visible="false" CssClass="md-empty mb-3">Kurs geçmişi bulunamadı.</asp:Panel>
                                        <div class="md-table-wrap">
                                            <table class="table table-hover align-middle">
                                                <thead>
                                                    <tr>
                                                        <th>Kurs</th>
                                                        <th>Durum</th>
                                                        <th>Kayıt</th>
                                                        <th>Başlangıç</th>
                                                        <th>Bitiş</th>
                                                        <th>Ders</th>
                                                        <th>Kalan Ders</th>
                                                        <th>Katıldı</th>
                                                        <th>Katılmadı</th>
                                                    </tr>
                                                </thead>
                                                <tbody>
                                                    <asp:Repeater ID="rptCourses" runat="server">
                                                        <ItemTemplate>
                                                            <tr>
                                                                <td><%# ToText(Eval("CourseName")) %></td>
                                                                <td><span class='<%# GetStatusCss(Eval("CourseStatus")) %>'><%# ToText(Eval("CourseStatus")) %></span></td>
                                                                <td><%# FormatDate(Eval("EnrollmentDate")) %></td>
                                                                <td><%# FormatDate(Eval("StartDate")) %></td>
                                                                <td><%# FormatDate(Eval("EndDate")) %></td>
                                                                <td><%# ToText(Eval("TotalLessons")) %></td>
                                                                <td><%# ToText(Eval("RemainingLessons")) %></td>
                                                                <td><span class='md-pill md-pill-success'><%# ToText(Eval("AttendedCount")) %></span></td>
                                                                <td><span class='md-pill md-pill-danger'><%# ToText(Eval("AbsentCount")) %></span></td>
                                                            </tr>
                                                        </ItemTemplate>
                                                    </asp:Repeater>
                                                </tbody>
                                            </table>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>
        </div>
    </div>
</div>

</asp:Content>