<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="reset-password.aspx.cs" Inherits="primeonx_next.reset_password" %>

<!DOCTYPE html>
<html lang="tr" dir="ltr">
<head runat="server">
    <meta charset="utf-8" />
    <title>Şifre Yenileme | primeonX</title>
    <meta name="viewport" content="width=device-width, initial-scale=1, shrink-to-fit=no" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />

<link rel="shortcut icon" href="<%= ResolveUrl("~/assets/images/favicon.ico") %>" />
<link href="<%= ResolveUrl("~/assets/css/bootstrap.min.css") %>" rel="stylesheet" type="text/css" />
<link href="<%= ResolveUrl("~/assets/css/icons.min.css") %>" rel="stylesheet" type="text/css" />
<link href="<%= ResolveUrl("~/assets/css/app.min.css") %>" rel="stylesheet" type="text/css" />

    
    <link href="<%= ResolveUrl("~/assets/css/pages/reset-password.css") %>" rel="stylesheet" type="text/css" />
</head>
<body id="body" class="auth-page">
    <form id="form1" runat="server">
        <div class="container auth-wrapper">
            <div class="row justify-content-center w-100">
                <div class="col-xl-5 col-lg-6 col-md-8">
                    <div class="card reset-card">
                        <div class="card-body p-0 auth-header-box">
                            <div class="text-center p-4 position-relative">
                                <div class="auth-logo-wrap">
                                    <img src="<%= ResolveUrl("~/assets/images/logo-sm.png") %>" alt="logo" />
                                </div>

                                <div class="mini-badge mb-3">
                                    <i class="mdi mdi-shield-refresh"></i>
                                    Güvenli Şifre İşlemi
                                </div>

                                <h4 class="auth-title">Şifre Yenileme</h4>
                                <p class="auth-subtitle">
                                    E-posta adresinizi girin, size güvenli bir şifre yenileme bağlantısı gönderelim.
                                </p>
                            </div>
                        </div>

                        <div class="card-body p-4 p-lg-5">
                            <asp:Panel ID="pnlAlert" runat="server" Visible="false" CssClass="mb-4">
                                <div id="divAlert" runat="server" class="alert alert-info border-0 rounded-3 mb-0"></div>
                            </asp:Panel>

                            <asp:Panel ID="pnlRequestReset" runat="server" Visible="true">
                                <div class="section-title">Şifremi Unuttum</div>
                                <div class="section-text">
                                    Hesabınıza kayıtlı e-posta adresini yazın. Adres sistemde kayıtlıysa,
                                    birkaç dakika içinde bağlantı gönderilir.
                                </div>

                                <div class="my-4">
                                    <div class="form-group mb-3">
                                        <label class="form-label" for="txtEmail">E-posta Adresi</label>
                                        <div class="input-icon-wrap">
                                            <i class="mdi mdi-email-outline input-icon"></i>
                                            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control"
                                                TextMode="Email" placeholder="ornek@mail.com" MaxLength="100"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="info-box mb-4">
                                        <i class="mdi mdi-information-outline"></i>
                                        Bağlantı belirli süre geçerli olur ve yalnızca bir kez kullanılabilir.
                                    </div>

                                    <div class="form-group mb-0">
                                        <asp:Button ID="btnSendResetLink" runat="server"
                                            CssClass="btn btn-primary btn-reset-main w-100"
                                            Text="Şifre Yenileme Linki Gönder"
                                            OnClick="btnSendResetLink_Click" />
                                    </div>
                                </div>

                                <div class="text-center footer-note">
                                    Şifrenizi hatırladıysanız
                                    <a href="<%= ResolveUrl("~/user-login.aspx") %>" class="link-muted">giriş sayfasına dönün</a>.
                                </div>
                            </asp:Panel>

                            <asp:Panel ID="pnlResetPassword" runat="server" Visible="false">
                                <div class="section-title">Yeni Şifre Belirle</div>
                                <div class="section-text">
                                    Hesabınız için yeni bir şifre oluşturun. Güvenliğiniz için eski şifre kullanılamaz.
                                </div>

                                <div class="info-box mb-4">
                                    <i class="mdi mdi-account-outline"></i>
                                    <strong>Kullanıcı:</strong>
                                    <asp:Literal ID="litUserEmail" runat="server"></asp:Literal>
                                </div>

                                <div class="form-group mb-3">
                                    <label class="form-label" for="txtNewPassword">Yeni Şifre</label>
                                    <div class="input-icon-wrap">
                                        <i class="mdi mdi-lock-outline input-icon"></i>
                                        <asp:TextBox ID="txtNewPassword" runat="server" CssClass="form-control"
                                            TextMode="Password" placeholder="Yeni şifrenizi girin" MaxLength="100"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="form-group mb-3">
                                    <label class="form-label" for="txtConfirmPassword">Yeni Şifre Tekrar</label>
                                    <div class="input-icon-wrap">
                                        <i class="mdi mdi-lock-check-outline input-icon"></i>
                                        <asp:TextBox ID="txtConfirmPassword" runat="server" CssClass="form-control"
                                            TextMode="Password" placeholder="Şifreyi tekrar girin" MaxLength="100"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="info-box mb-4">
                                    <div class="fw-semibold mb-2">Şifre Kuralları</div>
                                    <ul class="password-rules">
                                        <li>En az 8 karakter olmalı</li>
                                        <li>En az 1 büyük harf içermeli</li>
                                        <li>En az 1 küçük harf içermeli</li>
                                        <li>En az 1 rakam içermeli</li>
                                    </ul>
                                </div>

                                <div class="form-group mb-0">
                                    <asp:Button ID="btnUpdatePassword" runat="server"
                                        CssClass="btn btn-primary btn-reset-main w-100"
                                        Text="Şifreyi Güncelle"
                                        OnClick="btnUpdatePassword_Click" />
                                </div>
                            </asp:Panel>

                            <asp:Panel ID="pnlSuccess" runat="server" Visible="false" CssClass="success-panel">
                                <div class="success-icon">
                                    <i class="mdi mdi-check-bold"></i>
                                </div>
                                <h4 class="mb-2">İşlem Başarılı</h4>
                                <p class="text-muted mb-4">
                                    Şifreniz başarıyla güncellendi. Artık yeni şifreniz ile giriş yapabilirsiniz.
                                </p>
                                <a href="<%= ResolveUrl("~/user-login.aspx") %>" class="btn btn-success btn-reset-main w-100">Giriş Sayfasına Git</a>
                            </asp:Panel>
                        </div>

                        <div class="card-body bg-light-alt text-center py-3">
                            <span class="footer-note">
                                &copy; <%= DateTime.Now.Year %> primeonX
                            </span>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <asp:HiddenField ID="hfToken" runat="server" />
        <asp:HiddenField ID="hfUserId" runat="server" />
    </form>

<script src="<%= ResolveUrl("~/assets/libs/bootstrap/js/bootstrap.bundle.min.js") %>"></script>
<script src="<%= ResolveUrl("~/assets/js/app.js") %>"></script>
</body>
</html>