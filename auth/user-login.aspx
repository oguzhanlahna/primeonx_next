<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="user-login.aspx.cs" Inherits="primeonx_next.user_login" %>

<!DOCTYPE html>
<html lang="en" dir="ltr">
<head runat="server">
    <meta charset="utf-8" />
    <title>Welcome primeonx</title>
    <meta name="viewport" content="width=device-width, initial-scale=1, shrink-to-fit=no">
    <meta content="primeonx login panel" name="description" />
    <meta content="" name="author" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />

    <link rel="shortcut icon" href="<%= ResolveUrl("~/assets/images/favicon.ico") %>">

    <link href="<%= ResolveUrl("~/assets/css/bootstrap.min.css") %>" rel="stylesheet" type="text/css" />
    <link href="<%= ResolveUrl("~/assets/css/icons.min.css") %>" rel="stylesheet" type="text/css" />
    <link href="<%= ResolveUrl("~/assets/css/app.min.css") %>" rel="stylesheet" type="text/css" />
    <link href="<%= ResolveUrl("~/assets/css/pages/user-login.css") %>" rel="stylesheet" type="text/css" />
</head>

<body id="body" class="auth-page user-login-page" style='background-image: url("<%= ResolveUrl("~/assets/images/p-1.png") %>"); background-size: cover; background-position: center center;'>
    <form id="form1" runat="server">
        <div class="login-shell">
            <div class="login-panel">
                <div class="card">
                    <div class="card-body p-0 auth-header-box">
                        <div class="text-center">
                            <a href="javascript:void(0);" class="logo logo-admin">
                                <img src="<%= ResolveUrl("~/assets/images/logo-sm.png") %>" height="50" alt="logo" class="auth-logo" />
                            </a>
                            <h4 class="mt-3 mb-1 fw-semibold text-white font-18">Primeonx Kontrol Paneli</h4>
                            <p class="text-muted mb-0">Sisteme erişmek için kullanıcı bilgilerinizi giriniz</p>
                        </div>
                    </div>

                    <div class="card-body pt-0">
                        <div class="my-4">
                            <asp:Label ID="lblError" runat="server" CssClass="text-danger text-center d-block mb-3" Visible="false"></asp:Label>

                            <div class="form-group mb-2">
                                <label class="form-label" for="<%= txtUsername.ClientID %>">Username</label>
                                <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" placeholder="Enter username"></asp:TextBox>
                            </div>

                            <div class="form-group">
                                <label class="form-label" for="<%= txtPassword.ClientID %>">Password</label>
                                <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" placeholder="Enter password"></asp:TextBox>
                            </div>

                            <div class="form-group row mt-3">
                                <div class="col-sm-6">
                                    <div class="form-check form-switch form-switch-success">
                                        <asp:CheckBox ID="chkRemember" runat="server" CssClass="form-check-input" />
                                        <label class="form-check-label" for="<%= chkRemember.ClientID %>">Remember me</label>
                                    </div>
                                </div>
                                <div class="col-sm-6 text-end">
                                    <a href="<%= ResolveUrl("~/auth/reset-password.aspx") %>" class="forgot-link font-13">
                                        <i class="dripicons-lock"></i>Forgot password?
                                    </a>
                                </div>
                            </div>

                            <div class="form-group mb-0 row">
                                <div class="col-12">
                                    <div class="d-grid mt-3">
                                        <asp:Button ID="btnLogin" runat="server" CssClass="btn btn-primary" Text="Log In" OnClick="btnLogin_Click" />
                                    </div>
                                </div>
                            </div>
                        </div>

                        <hr class="hr-dashed mt-4" />

                        <div class="text-center mt-n5">
                            <h6 class="card-bg px-3 my-4 d-inline-block">Primeonx Access</h6>
                        </div>

                        <div class="d-flex justify-content-center mb-1">
                            <a href="javascript:void(0);" class="d-flex justify-content-center align-items-center thumb-sm bg-soft-primary rounded-circle me-2">
                                <i class="fas fa-user align-self-center"></i>
                            </a>
                            <a href="javascript:void(0);" class="d-flex justify-content-center align-items-center thumb-sm bg-soft-info rounded-circle me-2">
                                <i class="fas fa-shield-alt align-self-center"></i>
                            </a>
                            <a href="javascript:void(0);" class="d-flex justify-content-center align-items-center thumb-sm bg-soft-success rounded-circle">
                                <i class="fas fa-sign-in-alt align-self-center"></i>
                            </a>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <script src="<%= ResolveUrl("~/assets/libs/bootstrap/js/bootstrap.bundle.min.js") %>"></script>
        <script src="<%= ResolveUrl("~/assets/libs/simplebar/simplebar.min.js") %>"></script>
        <script src="<%= ResolveUrl("~/assets/libs/feather-icons/feather.min.js") %>"></script>
        <script src="<%= ResolveUrl("~/assets/js/app.js") %>"></script>
    </form>
</body>
</html>