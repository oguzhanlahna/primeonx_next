<%@ Page Title="Karasu Stil Yüzme - Profilim" Language="C#" MasterPageFile="~/client/client.Master"
    AutoEventWireup="true" CodeBehind="client-profile.aspx.cs" Inherits="primeonx_next.client.client_profile1" Async="true" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <link href="../assets/libs/fullcalendar/main.min.css" rel="stylesheet" />


    <script>
        var __popupNotif = <%= popupNotifJsonScript %>;

        document.addEventListener('DOMContentLoaded', function () {
            if (!__popupNotif) return;

            var title = (__popupNotif.title || "Bildirim");
            var msg = (__popupNotif.message || "");
            var nid = (__popupNotif.id || 0);

            var htmlMsg = "<div style='text-align:left;white-space:pre-line;'>" + escapeHtml(msg) + "</div>";

            Swal.fire({
                icon: 'info',
                title: title,
                html: htmlMsg,
                showCancelButton: true,
                showDenyButton: true,
                confirmButtonText: 'Okudum',
                cancelButtonText: 'Daha Sonra',
                denyButtonText: 'Bildirimler',
                allowOutsideClick: true
            }).then(function (res) {
                if (res.isConfirmed) {
                    var url = new URL(window.location.href);
                    url.searchParams.set('markRead', nid);
                    window.location.href = url.toString();
                } else if (res.isDenied) {
                    window.location.href = '<%= ResolveUrl("~/client/notifications.aspx") %>';
                }
            });

            function escapeHtml(unsafe) {
                return String(unsafe)
                    .replace(/&/g, "&amp;")
                    .replace(/</g, "&lt;")
                    .replace(/>/g, "&gt;")
                    .replace(/"/g, "&quot;")
                    .replace(/'/g, "&#039;");
            }
        });
    </script>

    
   <link href="<%= ResolveUrl("~/assets/css/pages/client-profile.css") %>" rel="stylesheet" />


    <div class="client-profile-ui">
    <div class="page-wrapper">
        <div class="page-content-tab">
            <div class="container-fluid">

                <div class="row">
                    <div class="col-sm-12">
                        <div class="page-title-box">
                            <div class="float-end">
                                <ol class="breadcrumb">
                                    <li class="breadcrumb-item"><a href="https://karasustilyuzme.com/">Karasu Stil Yüzme</a></li>
                                    <li class="breadcrumb-item active">Profilim</li>
                                </ol>
                            </div>
                            <h4 class="page-title">Profil</h4>
                        </div>
                    </div>
                </div>

                <div class="row">
                    <div class="col-12">
                        <div class="card profile-hero-card">
                            <div class="card-body">
                                <div class="met-profile">
                                    <div class="row">
                                        <div class="col-lg-4 align-self-center mb-3 mb-lg-0">
                                            <div class="met-profile-main">
                                                <div class="met-profile-main-pic">
                                                    <asp:Image ID="imgAvatar" runat="server" CssClass="rounded-circle" Height="110" Visible="false" />
                                                    <span id="spnDefaultAvatar" runat="server" class="thumb-xl justify-content-center d-flex align-items-center bg-primary rounded me-2">
                                                        <i class="far fa-grin-alt text-white"></i>
                                                    </span>
                                                </div>
                                                <div class="met-profile_user-detail">
                                                    <h5 class="met-user-name">
                                                        <asp:Label ID="lblFullName" runat="server" Text="Kullanıcı Adı"></asp:Label>
                                                    </h5>
                                                    <p class="mb-0 met-user-name-post" title="Kurs Adı">
                                                        <asp:Label ID="lblRoles" runat="server" Text="Rol"></asp:Label>
                                                    </p>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="col-lg-4 ms-auto align-self-center">
                                            <ul class="list-unstyled personal-detail mb-0">
                                                <li><i class="las la-phone mr-2 text-secondary font-22 align-middle"></i>
                                                    <b>Telefon</b> : <asp:Label ID="lblPhone" runat="server"></asp:Label>
                                                </li>
                                                <li class="mt-2"><i class="las la-envelope text-secondary font-22 align-middle mr-2"></i>
                                                    <b>E-posta</b> : <asp:Label ID="lblEmail" runat="server"></asp:Label>
                                                </li>
                                                <li class="mt-2"><i class="las la-globe text-secondary font-22 align-middle mr-2"></i>
                                                    <b>Doğum Tarihi</b> : <asp:Label ID="lblWeb" runat="server"></asp:Label>
                                                </li>
                                            </ul>
                                        </div>

                                        <div class="col-lg-4 align-self-center">
                                            <div class="button-list btn-social-icon">
                                                <asp:HyperLink ID="lnkFacebook" runat="server" CssClass="btn btn-soft-primary btn-icon-circle me-2" Target="_blank">
                                                    <i class="fab fa-facebook-f"></i>
                                                </asp:HyperLink>
                                                <asp:HyperLink ID="lnkTwitter" runat="server" CssClass="btn btn-soft-info btn-icon-circle me-2" Target="_blank">
                                                    <i class="fab fa-twitter"></i>
                                                </asp:HyperLink>
                                                <asp:HyperLink ID="lnkInstagram" runat="server" CssClass="btn btn-soft-pink btn-icon-circle me-2" Target="_blank">
                                                    <i class="fab fa-instagram"></i>
                                                </asp:HyperLink>
                                                <asp:HyperLink ID="lnkLinkedIn" runat="server" CssClass="btn btn-soft-info btn-icon-circle me-2" Target="_blank">
                                                    <i class="fab fa-linkedin-in"></i>
                                                </asp:HyperLink>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <div class="card-body p-0">
                                <asp:HiddenField ID="hdnActiveTab" runat="server" Value="#Post" />
                                <ul class="nav nav-tabs" role="tablist">
                                    <li class="nav-item">
                                        <a class="nav-link active" data-bs-toggle="tab" href="#Post" role="tab" aria-selected="true">Genel</a>
                                    </li>
                                    <li class="nav-item">
                                        <a class="nav-link" data-bs-toggle="tab" href="#payments" role="tab" aria-selected="true">Ödemeler</a>
                                    </li>
                                    <li class="nav-item">
                                        <a class="nav-link" data-bs-toggle="tab" href="#performance" role="tab" aria-selected="false">Performans</a>
                                    </li>
                                    <li class="nav-item">
                                        <a class="nav-link" data-bs-toggle="tab" href="#health" role="tab" aria-selected="false">Sağlık</a>
                                    </li>
                                    <li class="nav-item">
                                        <a class="nav-link" data-bs-toggle="tab" href="#attendance" role="tab" aria-selected="false">Devam Durumu</a>
                                    </li>
                                    <li class="nav-item">
                                        <a class="nav-link" data-bs-toggle="tab" href="#Settings" role="tab" aria-selected="false">Profil Ayarları</a>
                                    </li>
                                </ul>

                                <div class="tab-content p-3">

                                    <div class="tab-pane fade show active" id="Post" role="tabpanel">
                                        <div class="row">
                                            <div class="col-lg-9">
                                                <div class="row">
                                                    <div class="col-lg-6">
                                                        <div class="card">
                                                            <div class="card-header">
                                                                <h4 class="card-title">Performans Genel Görünümü / Mesafe</h4>
                                                            </div>
                                                            <div class="card-body">
                                                                <div class="row">
                                                                    <div class="col-lg-6">
                                                                        <div id="circlechart" class="apex-charts"></div>
                                                                    </div>
                                                                    <div class="col-lg-6 align-self-center">
                                                                        <h4 id="totalScore">0%</h4>
                                                                        <h6>Ortalama Beceri</h6>
                                                                        <div class="progress mb-2 rounded">
                                                                            <div id="progressSkill" class="progress-bar progress-bar-striped progress-bar-animated bg-primary" style="width: 0%">0%</div>
                                                                            <div id="progressDistance" class="progress-bar bg-secondary" style="width: 0%">0%</div>
                                                                        </div>
                                                                        <ul class="list-unstyled mb-0">
                                                                            <li><i class="mdi mdi-circle-medium text-primary"></i> Beceriler</li>
                                                                            <li><i class="mdi mdi-circle-medium text-secondary"></i> Mesafe</li>
                                                                        </ul>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="col-lg-6">
                                                        <div class="card">
                                                            <div class="card-header">
                                                                <h4 class="card-title">En İyi 3 Beceri</h4>
                                                            </div>
                                                            <div class="card-body">
                                                                <div class="row" id="topSkillsContainer"></div>
                                                            </div>
                                                        </div>
                                                    </div>

                                                </div>
                                            </div>

                                            <div class="col-lg-3">
                                                <div class="card profile-side-card">
                                                    <div class="card-body">
                                                        <div class="media mb-3">
                                                            <img id="imgProfile" runat="server"
                                                                class="me-3 thumb-lg align-self-center rounded-circle"
                                                                alt="Öğrenci Profili" />

                                                            <span id="spanNoPhoto" runat="server"
                                                                visible="false"
                                                                class="thumb-md justify-content-center d-flex align-items-center bg-purple rounded me-2">
                                                                <i class="fab fa-mailchimp text-white"></i>
                                                            </span>

                                                            <div class="media-body align-self-center">
                                                                <h4 class="mt-0 mb-0 font-16">
                                                                    <asp:Literal ID="litFullName" runat="server"></asp:Literal>
                                                                </h4>
                                                                <p class="text-muted mb-0 font-12">Eğitmen Profili</p>
                                                            </div>
                                                        </div>

                                                        <ul class="list-unstyled mb-2">
                                                            <li><i data-feather="calendar" class="align-self-center icon-xs icon-dual me-1"></i>
                                                                <b>Doğum Tarihi:</b> <asp:Literal ID="litBirthdate" runat="server"></asp:Literal>
                                                            </li>
                                                            <li class="mt-2"><i data-feather="phone" class="align-self-center icon-xs icon-dual me-1"></i>
                                                                <b>Telefon:</b> <asp:Literal ID="litPhone" runat="server"></asp:Literal>
                                                            </li>
                                                            <li class="mt-2"><i data-feather="mail" class="align-self-center icon-xs icon-dual me-1"></i>
                                                                <b>E-posta:</b> <asp:Literal ID="litEmail" runat="server"></asp:Literal>
                                                            </li>
                                                        </ul>

                                                        <hr />
                                                        <div class="section-kicker">Genel Bilgiler</div><h5 class="mb-3">Kurs Bilgileri</h5>
                                                        <ul class="list-unstyled mb-2">
                                                            <li><b>Kurs:</b> <asp:Literal ID="litCourseName" runat="server"></asp:Literal></li>
                                                            <li class="mt-2"><b>Kurs Günleri:</b> <asp:Literal ID="litCourseDays" runat="server"></asp:Literal></li>
                                                            <li class="mt-2"><b>Kurs Saati:</b> <asp:Literal ID="litCourseTime" runat="server"></asp:Literal></li>
                                                            <li class="mt-2"><b>Eğitmen:</b> <asp:Literal ID="litInstructor" runat="server"></asp:Literal></li>
                                                        </ul>

                                                        <hr />
                                                        <div class="action-btn-row">
                                                            <a href="https://wa.me/905336640754" target="_blank" class="btn btn-success btn-sm">
                                                                WhatsApp Destek
                                                            </a>
                                                            <a href="sms:+905336640754?body=Merhaba%2C%20h%C4%B1zl%C4%B1%20destek%20rica%20ediyorum." class="btn btn-soft-primary btn-sm">
                                                                Hızlı Mesaj Gönder
                                                            </a>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="tab-pane fade show" id="payments" role="tabpanel">
                                        <div class="card">
                                            <div class="card-header">
                                                <h4 class="card-title">Ödemelerim</h4>
                                                <p class="text-muted mb-0">Tüm kurs geçmişine ait ödeme hareketlerini ve kurs bazlı ödeme özetlerini burada görebilirsin.</p>
                                            </div>
                                            <div class="card-body">

                                                <div class="row g-3 mb-3">
                                                    <div class="col-lg-4">
                                                        <div class="payment-summary-card">
                                                            <div class="payment-summary-label">Son Yapılan Ödeme</div>
                                                            <div class="payment-summary-value">
                                                                <asp:Label ID="lblLastPaymentAmount" runat="server" Text="-"></asp:Label>
                                                            </div>
                                                            <div class="text-muted mt-1">
                                                                <asp:Label ID="lblLastPaymentDate" runat="server" Text="-"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="col-lg-4">
                                                        <div class="payment-summary-card">
                                                            <div class="payment-summary-label">Son Ödeme Kursu</div>
                                                            <div class="payment-summary-value">
                                                                <asp:Label ID="lblLastPaymentCourse" runat="server" Text="-"></asp:Label>
                                                            </div>
                                                            <div class="text-muted mt-1">
                                                                <asp:Label ID="lblLastPaymentMethod" runat="server" Text="-"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="col-lg-4">
                                                        <div class="payment-summary-card">
                                                            <div class="payment-summary-label">Son Ödeme Notu</div>
                                                            <div class="payment-summary-value" style="font-size:.98rem;">
                                                                <asp:Label ID="lblLastPaymentNote" runat="server" Text="-"></asp:Label>
                                                            </div>
                                                            <div class="text-muted mt-1">Geçmiş tüm kurs ödemeleri listelenir.</div>
                                                        </div>
                                                    </div>
                                                </div>

                                                <div class="row g-3 mb-3">
                                                    <div class="col-lg-4">
                                                        <label class="form-label fw-semibold">Kurs Filtresi</label>
                                                        <asp:DropDownList ID="ddlPaymentCourseFilter" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlPaymentCourseFilter_SelectedIndexChanged"></asp:DropDownList>
                                                    </div>
                                                    <div class="col-lg-4">
                                                        <label class="form-label fw-semibold">Kayıt Türü</label>
                                                        <asp:DropDownList ID="ddlPaymentTypeFilter" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlPaymentTypeFilter_SelectedIndexChanged">
                                                            <asp:ListItem Text="Tüm Kayıtlar" Value="all"></asp:ListItem>
                                                            <asp:ListItem Text="Sadece Ödeme Hareketleri" Value="payment"></asp:ListItem>
                                                            <asp:ListItem Text="Sadece Kurs Özetleri" Value="summary"></asp:ListItem>
                                                        </asp:DropDownList>
                                                    </div>
                                                </div>

                                                <div id="divPaymentAlertDanger" runat="server" class="alert alert-danger border-0" role="alert" visible="false">
                                                    <asp:Label ID="lblPaymentAlertDanger" runat="server"></asp:Label>
                                                </div>

                                                <div id="divPaymentAlertSuccess" runat="server" class="alert alert-success border-0" role="alert" visible="false">
                                                    <asp:Label ID="lblPaymentAlertSuccess" runat="server"></asp:Label>
                                                </div>

                                                <div class="table-responsive">
                                                    <asp:GridView ID="gvPayments" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered table-striped align-middle mb-0" EmptyDataText="Seçilen filtre için ödeme kaydı bulunamadı.">
                                                        <Columns>
                                                            <asp:BoundField DataField="CourseName" HeaderText="Kurs" />
                                                            <asp:TemplateField HeaderText="Kurs Durumu">
                                                                <ItemTemplate>
                                                                    <span class='<%# GetCourseStatusBadgeCss(Eval("CourseStatus")) %>'><%# GetCourseStatusText(Eval("CourseStatus")) %></span>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:BoundField DataField="RecordTypeText" HeaderText="Kayıt Türü" />
                                                            <asp:TemplateField HeaderText="Paket Tutarı">
                                                                <ItemTemplate>
                                                                    <%# string.Format("{0:N2} ₺", Eval("CourseFee")) %>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Ödenen">
                                                                <ItemTemplate>
                                                                    <%# string.Format("{0:N2} ₺", Eval("PaidAmount")) %>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Kalan">
                                                                <ItemTemplate>
                                                                    <%# string.Format("{0:N2} ₺", Eval("RemainingAmount")) %>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:BoundField DataField="PaymentDateText" HeaderText="Tarih" />
                                                            <asp:TemplateField HeaderText="Ödeme Yöntemi">
                                                                <ItemTemplate>
                                                                    <span class='<%# GetPaymentMethodBadgeCss(Eval("PaymentMethod")) %>'><%# GetPaymentMethodText(Eval("PaymentMethod")) %></span>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Bildirim">
                                                                <ItemTemplate>
                                                                    <span class='<%# GetPaymentNotificationBadgeCss(Eval("PaymentNotification"), Eval("RemainingAmount"), Eval("PaymentStatus"), Eval("PaymentMethod")) %>'><%# GetPaymentNotificationText(Eval("PaymentNotification"), Eval("RemainingAmount"), Eval("PaymentStatus"), Eval("PaymentMethod")) %></span>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                        </Columns>
                                                    </asp:GridView>
                                                </div>

                                            </div>
                                        </div>
                                    </div>

                                    <div class="tab-pane fade" id="performance" role="tabpanel">
                                        <div class="row">
                                            <div class="col-12">
                                                <div class="card">
                                                    <div class="card-header">
                                                        <h4 class="card-title">Senin Performansın</h4>
                                                        <p class="text-muted mb-0">Her bir değer senin gelişimini gösteriyor. Performansını takip et, kendini geliştirmeye devam et!</p>
                                                    </div>
                                                    <div class="card-body">
                                                        <div class="row">

                                                            <div class="col-lg-6 mb-3">
                                                                <h6>Serbest Stil</h6>
                                                                <div class="progress mb-2">
                                                                    <div id="progressFreestyle" class="progress-bar bg-primary progress-bar-striped progress-bar-animated" role="progressbar" style="width:0%" aria-valuenow="0" aria-valuemin="0" aria-valuemax="100">0%</div>
                                                                </div>
                                                            </div>

                                                            <div class="col-lg-6 mb-3">
                                                                <h6>Sırtüstü</h6>
                                                                <div class="progress mb-2">
                                                                    <div id="progressBackstroke" class="progress-bar bg-success progress-bar-striped progress-bar-animated" role="progressbar" style="width:0%" aria-valuenow="0" aria-valuemin="0" aria-valuemax="100">0%</div>
                                                                </div>
                                                            </div>

                                                            <div class="col-lg-6 mb-3">
                                                                <h6>Kurbağalama</h6>
                                                                <div class="progress mb-2">
                                                                    <div id="progressBreaststroke" class="progress-bar bg-warning progress-bar-striped progress-bar-animated" role="progressbar" style="width:0%" aria-valuenow="0" aria-valuemin="0" aria-valuemax="100">0%</div>
                                                                </div>
                                                            </div>

                                                            <div class="col-lg-6 mb-3">
                                                                <h6>Kelebek</h6>
                                                                <div class="progress mb-2">
                                                                    <div id="progressButterfly" class="progress-bar bg-danger progress-bar-striped progress-bar-animated" role="progressbar" style="width:0%" aria-valuenow="0" aria-valuemin="0" aria-valuemax="100">0%</div>
                                                                </div>
                                                            </div>

                                                            <div class="col-lg-6 mb-3">
                                                                <h6>Hız</h6>
                                                                <div class="progress mb-2">
                                                                    <div id="progressSpeed" class="progress-bar bg-info progress-bar-striped progress-bar-animated" role="progressbar" style="width:0%" aria-valuenow="0" aria-valuemin="0" aria-valuemax="100">0%</div>
                                                                </div>
                                                            </div>

                                                            <div class="col-lg-6 mb-3">
                                                                <h6>Teknik</h6>
                                                                <div class="progress mb-2">
                                                                    <div id="progressTechnique" class="progress-bar bg-secondary progress-bar-striped progress-bar-animated" role="progressbar" style="width:0%" aria-valuenow="0" aria-valuemin="0" aria-valuemax="100">0%</div>
                                                                </div>
                                                            </div>

                                                            <div class="col-lg-6 mb-3">
                                                                <h6>Sprint</h6>
                                                                <div class="progress mb-2">
                                                                    <div id="progressSprint" class="progress-bar bg-primary progress-bar-striped progress-bar-animated" role="progressbar" style="width:0%" aria-valuenow="0" aria-valuemin="0" aria-valuemax="100">0%</div>
                                                                </div>
                                                            </div>

                                                            <div class="col-lg-6 mb-3">
                                                                <h6>Dayanıklılık</h6>
                                                                <div class="progress mb-2">
                                                                    <div id="progressEndurance" class="progress-bar bg-success progress-bar-striped progress-bar-animated" role="progressbar" style="width:0%" aria-valuenow="0" aria-valuemin="0" aria-valuemax="100">0%</div>
                                                                </div>
                                                            </div>

                                                            <div class="col-lg-6 mb-3">
                                                                <h6>Nefes Kontrolü</h6>
                                                                <div class="progress mb-2">
                                                                    <div id="progressBreathControl" class="progress-bar bg-warning progress-bar-striped progress-bar-animated" role="progressbar" style="width:0%" aria-valuenow="0" aria-valuemin="0" aria-valuemax="100">0%</div>
                                                                </div>
                                                            </div>

                                                            <div class="col-lg-6 mb-3">
                                                                <h6>Dönüşler</h6>
                                                                <div class="progress mb-2">
                                                                    <div id="progressTurns" class="progress-bar bg-danger progress-bar-striped progress-bar-animated" role="progressbar" style="width:0%" aria-valuenow="0" aria-valuemin="0" aria-valuemax="100">0%</div>
                                                                </div>
                                                            </div>

                                                            <div class="col-lg-6 mb-3">
                                                                <h6>Maksimum Mesafe (m)</h6>
                                                                <input type="number" id="txtMaxDistance" class="form-control" readonly />
                                                            </div>

                                                            <div class="col-lg-6 mb-3">
                                                                <h6>Ortalama Mesafe (m)</h6>
                                                                <input type="number" id="txtAvgDistance" class="form-control" readonly />
                                                            </div>

                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="tab-pane fade" id="health" role="tabpanel">
                                        <div class="card">
                                            <div class="card-header">
                                                <h4 class="card-title">Sağlık Durumu</h4>
                                            </div>
                                            <div class="card-body">
                                                <div id="divHealthStatus" runat="server" class="alert alert-outline-success" role="alert"></div>
                                                <div id="divAllergyStatus" runat="server" class="alert alert-outline-info mt-2" role="alert"></div>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="tab-pane fade" id="attendance" role="tabpanel">
                                        <div class="row">
                                            <div class="col-lg-4">
                                                <div class="card">
                                                    <div class="card-body">
                                                        <div class="next-lesson-box">
                                                            <div class="d-flex align-items-center justify-content-between">
                                                                <div class="next-lesson-title">Bir Sonraki Ders</div>
                                                                <span class="badge badge-yellow">YAKLAŞAN DERS</span>
                                                            </div>
                                                            <div class="next-lesson-date" id="nextLessonWhen">-</div>
                                                            <div class="next-lesson-left" id="nextLessonLeft">Kalan süre: <b>-</b></div>
                                                            <div class="next-lesson-hint">(Detaylar takvimde görünecek)</div>
                                                        </div>

                                                        <div class="att-mini-card">
                                                            <div class="att-mini-title">Katılmadığı Dersler ve Tarihler</div>
                                                            <div class="att-dates" id="datesAbsent">-</div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="col-lg-8">
                                                <div class="card">
                                                    <div class="card-body">
                                                        <div id='attendanceCalendar'></div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="tab-pane fade" id="Settings" role="tabpanel">
                                        <asp:HiddenField ID="hdnUserID" runat="server" />
                                        <asp:FileUpload ID="fuAvatar" runat="server" CssClass="form-control mb-2" />

                                        <div class="row">
                                            <div class="col-lg-6">
                                                <div class="card">
                                                    <div class="card-header"><h4 class="card-title">Kişisel Bilgiler</h4></div>
                                                    <div class="card-body">
                                                        <div class="alert alert-outline-info mb-3">Ad, Soyad, E-posta ve Telefon alanları güvenlik nedeniyle bu sayfadan değiştirilemez.</div>
                                                        <div class="form-group mb-3 row">
                                                            <label class="col-xl-3 col-lg-3 text-end mb-lg-0 align-self-center form-label">Ad</label>
                                                            <div class="col-lg-9 col-xl-8">
                                                                <asp:TextBox ID="txtFirstName" runat="server" CssClass="form-control readonly-lock" ReadOnly="true" ToolTip="Bu alan değiştirilemez"></asp:TextBox>
                                                            </div>
                                                        </div>
                                                        <div class="form-group mb-3 row">
                                                            <label class="col-xl-3 col-lg-3 text-end mb-lg-0 align-self-center form-label">Soyad</label>
                                                            <div class="col-lg-9 col-xl-8">
                                                                <asp:TextBox ID="txtSurname" runat="server" CssClass="form-control readonly-lock" ReadOnly="true" ToolTip="Bu alan değiştirilemez"></asp:TextBox>
                                                            </div>
                                                        </div>
                                                        <div class="form-group mb-3 row">
                                                            <label class="col-xl-3 col-lg-3 text-end mb-lg-0 align-self-center form-label">E-posta</label>
                                                            <div class="col-lg-9 col-xl-8">
                                                                <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control readonly-lock" ReadOnly="true" ToolTip="Bu alan değiştirilemez"></asp:TextBox>
                                                                <span id="emailMsg" style="font-size:0.9em; display:block; margin-top:3px;"></span>
                                                            </div>
                                                        </div>
                                                        <div class="form-group mb-3 row">
                                                            <label class="col-xl-3 col-lg-3 text-end mb-lg-0 align-self-center form-label">Telefon</label>
                                                            <div class="col-lg-9 col-xl-8">
                                                                <div class="input-group">
                                                                    <span class="input-group-text">+90</span>
                                                                    <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control readonly-lock" MaxLength="10" ReadOnly="true" ToolTip="Bu alan değiştirilemez"></asp:TextBox>
                                                                </div>
                                                                <small class="text-muted"><i class="mdi mdi-lock-outline me-1"></i>Bu alan değiştirilemez.</small>
                                                            </div>
                                                        </div>
                                                        <div class="form-group mb-3 row">
                                                            <label class="col-xl-3 col-lg-3 text-end mb-lg-0 align-self-center form-label">Yeni Şifre</label>
                                                            <div class="col-lg-9 col-xl-8">
                                                                <asp:TextBox ID="txtNewPass" runat="server" CssClass="form-control" TextMode="Password"></asp:TextBox>
                                                                <div id="passStrength" class="mt-1"></div>
                                                            </div>
                                                        </div>
                                                        <div class="form-group mb-3 row">
                                                            <label class="col-xl-3 col-lg-3 text-end mb-lg-0 align-self-center form-label">Şifreyi Onayla</label>
                                                            <div class="col-lg-9 col-xl-8">
                                                                <asp:TextBox ID="txtConfirmPass" runat="server" CssClass="form-control" TextMode="Password"></asp:TextBox>
                                                                <div id="passMatch" class="mt-1"></div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="col-lg-6">
                                                <div class="card">
                                                    <div class="card-header"><h4 class="card-title">Sosyal / Adres</h4></div>
                                                    <div class="card-body">
                                                        <div class="form-group mb-3 row">
                                                            <label class="col-xl-3 col-lg-3 text-end mb-lg-0 align-self-center form-label">Adres</label>
                                                            <div class="col-lg-9 col-xl-8">
                                                                <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control"></asp:TextBox>
                                                            </div>
                                                        </div>
                                                        <div class="form-group mb-3 row">
                                                            <label class="col-xl-3 col-lg-3 text-end mb-lg-0 align-self-center form-label">Şehir / Ülke</label>
                                                            <div class="col-lg-9 col-xl-8">
                                                                <asp:TextBox ID="txtCityCountry" runat="server" CssClass="form-control"></asp:TextBox>
                                                            </div>
                                                        </div>
                                                        <div class="form-group mb-3 row">
                                                            <label class="col-xl-3 col-lg-3 text-end mb-lg-0 align-self-center form-label">Facebook</label>
                                                            <div class="col-lg-9 col-xl-8">
                                                                <asp:TextBox ID="SocialFacebook" runat="server" CssClass="form-control"></asp:TextBox>
                                                            </div>
                                                        </div>
                                                        <div class="form-group mb-3 row">
                                                            <label class="col-xl-3 col-lg-3 text-end mb-lg-0 align-self-center form-label">Instagram</label>
                                                            <div class="col-lg-9 col-xl-8">
                                                                <asp:TextBox ID="txtSocialInstagram" runat="server" CssClass="form-control"></asp:TextBox>
                                                            </div>
                                                        </div>
                                                        <div class="form-group mb-3 row">
                                                            <label class="col-xl-3 col-lg-3 text-end mb-lg-0 align-self-center form-label">LinkedIn</label>
                                                            <div class="col-lg-9 col-xl-8">
                                                                <asp:TextBox ID="txtSocialLinkedIn" runat="server" CssClass="form-control"></asp:TextBox>
                                                            </div>
                                                        </div>
                                                        <div class="form-group mb-3 row">
                                                            <label class="col-xl-3 col-lg-3 text-end mb-lg-0 align-self-center form-label">Web Sitesi</label>
                                                            <div class="col-lg-9 col-xl-8">
                                                                <asp:TextBox ID="txtSocialWeb" runat="server" CssClass="form-control"></asp:TextBox>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="form-group mt-3">
                                            <div class="col-lg-12 text-end">
                                                <asp:Button ID="btnSubmit" runat="server" CssClass="btn btn-de-primary" Text="Profili Kaydet" OnClick="btnSubmit_Click" />
                                            </div>
                                        </div>
                                    </div>

                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
        </div>

    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>

    <script>
        const newPass = document.getElementById('<%= txtNewPass.ClientID %>');
        const confirmPass = document.getElementById('<%= txtConfirmPass.ClientID %>');
        const strengthDiv = document.getElementById("passStrength");
        const matchDiv = document.getElementById("passMatch");
        const emailInput = document.getElementById('<%= txtEmail.ClientID %>');
        const emailMsg = document.getElementById("emailMsg");

        function checkStrength(password) {
            let score = 0;
            if (password.length >= 8) score++;
            if (/[A-Z]/.test(password)) score++;
            if (/[a-z]/.test(password)) score++;
            if (/[0-9]/.test(password)) score++;
            if (/[^A-Za-z0-9]/.test(password)) score++;

            if (score <= 2) { strengthDiv.style.color = "red"; return "Zayıf ❌"; }
            if (score === 3 || score === 4) { strengthDiv.style.color = "orange"; return "Orta ⚠️"; }
            if (score === 5) { strengthDiv.style.color = "green"; return "Güçlü ✔️"; }
        }

        if (newPass) {
            newPass.addEventListener("keyup", function () {
                const password = newPass.value;
                if (password.length === 0) { strengthDiv.innerHTML = ""; return; }
                strengthDiv.innerHTML = checkStrength(password);
                checkMatch();
            });
        }

        if (confirmPass) confirmPass.addEventListener("keyup", checkMatch);

        function checkMatch() {
            if (!confirmPass) return;
            if (confirmPass.value.length === 0) { matchDiv.innerHTML = ""; return; }
            if (newPass.value === confirmPass.value) {
                matchDiv.style.color = "green";
                matchDiv.innerHTML = "Şifreler eşleşiyor ✔️";
            } else {
                matchDiv.style.color = "red";
                matchDiv.innerHTML = "Şifreler eşleşmiyor ❌";
            }
        }

        if (emailInput) {
            emailInput.addEventListener("keyup", function () {
                if (!emailInput.value.includes("@")) {
                    emailMsg.style.color = "red";
                    emailMsg.innerHTML = "Geçersiz e-posta ❌";
                } else {
                    emailMsg.style.color = "green";
                    emailMsg.innerHTML = "Geçerli e-posta ✔️";
                }
            });
        }
    </script>

    <script src="../assets/libs/fullcalendar/main.min.js"></script>
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/apexcharts"></script>

    <script>
        var attendanceData = JSON.parse('<%= System.Web.HttpUtility.JavaScriptStringEncode(attendanceDataJson ?? "[]") %>');
        var lessonEvents = JSON.parse('<%= System.Web.HttpUtility.JavaScriptStringEncode(lessonEventsJson ?? "[]") %>');
        var __courseLessonTime = '<%= System.Web.HttpUtility.JavaScriptStringEncode(courseLessonTimeText ?? "") %>';
        var performanceData = JSON.parse('<%= System.Web.HttpUtility.JavaScriptStringEncode(performanceDataJson ?? "{}") %>');
        var chartData = JSON.parse('<%= System.Web.HttpUtility.JavaScriptStringEncode(chartDataJson ?? "{}") %>');
    </script>

    <script>
        const skills = [
            "Freestyle", "Backstroke", "Breaststroke", "Butterfly",
            "Speed", "Technique", "Sprint", "Endurance",
            "BreathControl", "Turns"
        ];

        skills.forEach(skill => {
            const barEl = document.getElementById("progress" + skill);
            if (barEl && performanceData[skill] !== undefined) {
                const value = Math.min(100, (parseFloat(performanceData[skill]) / 10) * 100);
                barEl.style.width = value + "%";
                barEl.setAttribute("aria-valuenow", value);
                barEl.innerText = value.toFixed(1) + "%";
            }
        });

        var maxEl = document.getElementById("txtMaxDistance");
        var avgEl = document.getElementById("txtAvgDistance");
        if (maxEl) maxEl.value = performanceData.MaxDistance || 0;
        if (avgEl) avgEl.value = performanceData.AvgDistance || 0;
    </script>

    <script>
        document.addEventListener('DOMContentLoaded', function () {

            function fmtTRDate(d) {
                if (!d) return "-";
                var dd = new Date(d);
                if (isNaN(dd.getTime())) return d;
                var day = String(dd.getDate()).padStart(2, '0');
                var mo = String(dd.getMonth() + 1).padStart(2, '0');
                var yr = dd.getFullYear();
                return day + "/" + mo + "/" + yr;
            }

            function fmtHM(dateObj) {
                var h = String(dateObj.getHours()).padStart(2, '0');
                var m = String(dateObj.getMinutes()).padStart(2, '0');
                return h + ":" + m;
            }

            function fmtTRDateTime(dateObj) {
                return fmtTRDate(dateObj) + " " + fmtHM(dateObj);
            }

            function parseLessonDateTime(dateStr) {
                if (!dateStr) return null;
                var iso = dateStr;
                if (__courseLessonTime && __courseLessonTime.length >= 4) {
                    iso = dateStr + "T" + __courseLessonTime + ":00";
                } else {
                    iso = dateStr + "T00:00:00";
                }
                var d = new Date(iso);
                if (isNaN(d.getTime())) return null;
                return d;
            }

            function statusLow(s) { return (s || "").toString().toLowerCase(); }

            var all = Array.isArray(lessonEvents) && lessonEvents.length ? lessonEvents : [];
            if (!all.length && Array.isArray(attendanceData)) {
                all = attendanceData.map(function (d) { return { date: d.date, status: "Katılmadı", title: "Ders" }; });
            }

            var now = new Date();

            var next = all
                .map(function (x) {
                    return { raw: x, dt: parseLessonDateTime(x.date) };
                })
                .filter(function (o) {
                    if (!o.dt) return false;
                    var st = statusLow(o.raw.status);
                    if (st.indexOf("iptal") >= 0) return false;
                    if (o.dt.getTime() < now.getTime()) return false;
                    return true;
                })
                .sort(function (a, b) { return a.dt.getTime() - b.dt.getTime(); })[0];

            var absentDates = all
                .filter(function (x) {
                    var st = statusLow(x.status);
                    return st === "katılmadı" || st === "katilmadi";
                })
                .sort(function (a, b) { return (a.date || "").localeCompare(b.date || ""); })
                .map(function (x) {
                    var dt = parseLessonDateTime(x.date);
                    return dt ? fmtTRDateTime(dt) : fmtTRDate(x.date);
                });

            var elWhen = document.getElementById('nextLessonWhen');
            var elLeft = document.getElementById('nextLessonLeft');
            var elAbsent = document.getElementById('datesAbsent');

            function renderNext() {
                if (!next || !next.dt) {
                    if (elWhen) elWhen.textContent = "Planlı ders bulunamadı";
                    if (elLeft) elLeft.innerHTML = "Kalan süre: <b>-</b>";
                } else {
                    var dt = next.dt;
                    if (elWhen) elWhen.textContent = fmtTRDateTime(dt);

                    var diff = dt.getTime() - (new Date()).getTime();
                    if (diff < 0) diff = 0;

                    var totalMin = Math.floor(diff / 60000);
                    var days = Math.floor(totalMin / (60 * 24));
                    var hours = Math.floor((totalMin % (60 * 24)) / 60);
                    var mins = totalMin % 60;

                    var leftText = "";
                    if (days > 0) leftText += days + " gün ";
                    leftText += hours + " saat " + mins + " dk";

                    if (elLeft) elLeft.innerHTML = "Kalan süre: <b>" + leftText + "</b>";
                }

                if (elAbsent) {
                    if (!absentDates.length) {
                        elAbsent.innerHTML = '<span class="att-empty">Katılmadığı ders kaydı bulunmuyor.</span>';
                    } else {
                        elAbsent.textContent = absentDates.join("\n");
                    }
                }
            }

            renderNext();
            setInterval(renderNext, 30000);

            var calendarEl = document.getElementById('attendanceCalendar');
            var calendar = new FullCalendar.Calendar(calendarEl, {
                initialView: 'dayGridMonth',
                locale: 'tr',
                headerToolbar: { left: 'prev,next today', center: 'title', right: '' },
                buttonText: { today: 'Bugün', month: 'Ay', week: 'Hafta', day: 'Gün', list: 'Liste' },
                displayEventTime: true,
                eventTimeFormat: {
                    hour: '2-digit',
                    minute: '2-digit',
                    hour12: false
                },
                events: (all || []).map(function (x) {
                    var st = statusLow(x.status);
                    var color = '#0dcaf0';
                    var title = "Ders";

                    if (st === "katıldı" || st === "katildi") { color = '#198754'; title = "KATILDI"; }
                    else if (st === "katılmadı" || st === "katilmadi") { color = '#dc3545'; title = "KATILMADI"; }
                    else if (st === "telafi") { color = '#ffc107'; title = "TELAFİ"; }
                    else if (st.indexOf("iptal") >= 0) { color = '#6c757d'; title = "İPTAL"; }
                    else { color = '#ffc107'; title = "YAKLAŞAN DERS"; }

                    var start = x.date;
                    if (__courseLessonTime && __courseLessonTime.length >= 4) {
                        start = x.date + "T" + __courseLessonTime + ":00";
                    }

                    return {
                        title: title,
                        start: start,
                        color: color
                    };
                })
            });

            var attendanceTab = document.querySelector('a[href="#attendance"]');
            if (attendanceTab) {
                attendanceTab.addEventListener('shown.bs.tab', function () {
                    calendar.render();
                });
            }
        });
    </script>

    <script>
        document.addEventListener('DOMContentLoaded', function () {
            if (typeof chartData === "string") chartData = JSON.parse(chartData);

            var skillKeys = ['Freestyle', 'Backstroke', 'Breaststroke', 'Butterfly',
                'Speed', 'Technique', 'Sprint', 'Endurance', 'BreathControl', 'Turns'];

            var skillMap = {
                'Freestyle': 'Serbest',
                'Backstroke': 'Sırtüstü',
                'Breaststroke': 'Kurbağalama',
                'Butterfly': 'Kelebek',
                'Speed': 'Hız',
                'Technique': 'Teknik',
                'Sprint': 'Sprint',
                'Endurance': 'Dayanıklılık',
                'BreathControl': 'Nefes Kontrolü',
                'Turns': 'Dönüşler'
            };

            var skillValues = skillKeys.map(k => parseFloat(chartData[k] || 0));
            var avgSkill = skillValues.reduce((a, b) => a + b, 0) / (skillValues.length || 1);

            var distanceValues = [parseFloat(chartData.MaxDistance || 0), parseFloat(chartData.AvgDistance || 0)];
            var avgDistance = distanceValues.reduce((a, b) => a + b, 0) / (distanceValues.length || 1);

            var ps = document.getElementById('progressSkill');
            var pd = document.getElementById('progressDistance');
            var ts = document.getElementById('totalScore');

            if (ps) { ps.style.width = avgSkill + '%'; ps.innerText = avgSkill.toFixed(1) + '%'; }
            if (pd) { pd.style.width = avgDistance + '%'; pd.innerText = avgDistance.toFixed(1) + '%'; }
            if (ts) ts.innerText = avgSkill.toFixed(1) + '%';

            var options = {
                chart: { type: 'donut', height: 250 },
                series: [avgSkill, avgDistance],
                labels: ['Beceri', 'Mesafe'],
                legend: { position: 'bottom' },
                dataLabels: { formatter: val => val.toFixed(1) + '%' }
            };

            var el = document.querySelector("#circlechart");
            if (el) {
                var chart = new ApexCharts(el, options);
                chart.render();
            }

            var skillData = skillKeys.map(s => ({
                name: skillMap[s] || s,
                value: parseFloat(chartData[s] || 0)
            }));

            skillData.sort((a, b) => b.value - a.value);
            var top3 = skillData.slice(0, 3);

            var container = document.getElementById('topSkillsContainer');
            if (container) {
                container.innerHTML = '';
                top3.forEach((s, index) => {
                    var div = document.createElement('div');
                    div.className = 'col-lg-12 mb-2';
                    div.innerHTML = `
                        <div class="d-flex justify-content-start align-items-center border rounded p-2">
                            <span class="badge badge-outline-info badge-pill me-2">${index + 1}</span>
                            <span><b>${s.name}</b></span>
                            <span class="ms-auto">${s.value}</span>
                        </div>
                    `;
                    container.appendChild(div);
                });
            }
        });
    </script>


    <script>
        document.addEventListener('DOMContentLoaded', function () {
            var hidden = document.getElementById('<%= hdnActiveTab.ClientID %>');
            var tabs = Array.prototype.slice.call(document.querySelectorAll('a[data-bs-toggle="tab"]'));
            if (!tabs.length) return;

            function safeTabId(val) {
                if (!val) return '#Post';
                return val.charAt(0) === '#' ? val : ('#' + val.replace(/^#/, ''));
            }

            function activateTab(tabId) {
                tabId = safeTabId(tabId);
                var trigger = document.querySelector('a[data-bs-toggle="tab"][href="' + tabId + '"]');
                if (!trigger || typeof bootstrap === 'undefined' || !bootstrap.Tab) return;
                bootstrap.Tab.getOrCreateInstance(trigger).show();
            }

            var storedTab = sessionStorage.getItem('clientProfileActiveTab');
            var initialTab = (hidden && hidden.value) ? hidden.value : storedTab;
            if (initialTab && initialTab !== '#Post') {
                activateTab(initialTab);
            }

            tabs.forEach(function (tab) {
                tab.addEventListener('shown.bs.tab', function (e) {
                    var href = e.target.getAttribute('href') || '#Post';
                    if (hidden) hidden.value = href;
                    sessionStorage.setItem('clientProfileActiveTab', href);
                });
            });

            document.querySelectorAll('select[autopostback], input[type="submit"], button[type="submit"]').forEach(function (el) {
                el.addEventListener('click', function () {
                    var active = document.querySelector('a[data-bs-toggle="tab"].active');
                    var href = active ? active.getAttribute('href') : '#Post';
                    if (hidden) hidden.value = href;
                    sessionStorage.setItem('clientProfileActiveTab', href);
                });
                el.addEventListener('change', function () {
                    var active = document.querySelector('a[data-bs-toggle="tab"].active');
                    var href = active ? active.getAttribute('href') : '#Post';
                    if (hidden) hidden.value = href;
                    sessionStorage.setItem('clientProfileActiveTab', href);
                });
            });

            var form = document.forms[0];
            if (form) {
                form.addEventListener('submit', function () {
                    var active = document.querySelector('a[data-bs-toggle="tab"].active');
                    var href = active ? active.getAttribute('href') : '#Post';
                    if (hidden) hidden.value = href;
                    sessionStorage.setItem('clientProfileActiveTab', href);
                });
            }
        });
    </script>

</asp:Content>