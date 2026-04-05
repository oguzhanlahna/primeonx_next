<%@ Page Title="Yeni Üye" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="member-add.aspx.cs" Inherits="primeonx_next.member_add" Async="true" UnobtrusiveValidationMode="None" %> 
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

<link href="<%= ResolveUrl("~/assets/css/pages/member-add.css") %>" rel="stylesheet" type="text/css" />
<script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>

<div class="page-wrapper member-add-page">
    <div class="page-content-tab">
        <div class="container-fluid">

            <div class="row mb-3">
                <div class="col-sm-12">
                    <div class="page-title-box">
                        <h4 class="page-title">Öğrenci Ekleme Sihirbazı</h4>
                        <ol class="breadcrumb float-end">
                            <li class="breadcrumb-item"><a href="#">Anasayfa</a></li>
                            <li class="breadcrumb-item active">Yeni Üye</li>
                        </ol>
                    </div>
                </div>
            </div>

            <div class="row">
                <div class="col-12">
                    <div class="card wizard-card">
                        <div class="card-header">
                            <h4 class="card-title">Üye Ekleme Adımları</h4>
                            <p class="text-muted mb-0">Bu sayfadan eklenen kullanıcıların rolü otomatik olarak Öğrenci olur.</p>
                        </div>
                        <div class="card-body">
                            <asp:Panel ID="pnlForm" runat="server">

                                <asp:Panel ID="pnlReadOnlyInfo" runat="server" Visible="false" CssClass="alert alert-warning">
                                    Bu sayfayı görüntüleyebilirsiniz ancak yeni üye ekleme yetkiniz yok.
                                </asp:Panel>

                                <ul class="nav nav-tabs" id="userTab" role="tablist">
                                    <li class="nav-item" role="presentation">
                                        <button class="nav-link active" id="tab1-tab" data-bs-toggle="tab" data-bs-target="#tab1" type="button" role="tab">Temel Bilgiler</button>
                                    </li>
                                    <li class="nav-item" role="presentation">
                                        <button class="nav-link" id="tab2-tab" data-bs-toggle="tab" data-bs-target="#tab2" type="button" role="tab">Hesap Bilgileri</button>
                                    </li>
                                    <li class="nav-item" role="presentation">
                                        <button class="nav-link" id="tab3-tab" data-bs-toggle="tab" data-bs-target="#tab3" type="button" role="tab">Adres & Sosyal</button>
                                    </li>
                                </ul>

                                <div class="tab-content mt-3">

                                    <!-- TAB 1 -->
                                    <div class="tab-pane fade show active" id="tab1" role="tabpanel">
                                        <h5 class="mb-3">Temel Bilgiler</h5>

                                        <div class="row g-3">
                                            <div class="col-md-6">
                                                <div class="form-group row align-items-center">
                                                    <label class="col-sm-4 col-form-label text-end" for="fuAvatar">Profil Fotoğrafı</label>
                                                    <div class="col-sm-8">
                                                        <asp:FileUpload ID="fuAvatar" runat="server" CssClass="form-control" />
                                                        <span id="fileName" class="small text-success"></span>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="col-md-6">
                                                <div class="form-group row align-items-center">
                                                    <label class="col-sm-4 col-form-label text-end" for="ddlRoles">Rol</label>
                                                    <div class="col-sm-8">
                                                        <asp:DropDownList ID="ddlRoles" runat="server" CssClass="form-select" Enabled="false">
                                                            <asp:ListItem Text="Müşteri" Value="Student" Selected="True" />
                                                        </asp:DropDownList>
                                                        <small class="text-muted">Bu sayfada rol otomatik olarak Student atanır.</small>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="row g-3 mt-2">
                                            <div class="col-md-6">
                                                <div class="form-group row align-items-center">
                                                    <label class="col-sm-4 col-form-label text-end" for="txtFirstName">Ad</label>
                                                    <div class="col-sm-8">
                                                        <asp:TextBox ID="txtFirstName" runat="server" CssClass="form-control" />
                                                        <asp:RequiredFieldValidator ID="rfvFirstName" runat="server" ControlToValidate="txtFirstName"
                                                            ErrorMessage="Ad zorunludur." CssClass="text-danger" Display="Dynamic" />
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="col-md-6">
                                                <div class="form-group row align-items-center">
                                                    <label class="col-sm-4 col-form-label text-end" for="txtSurname">Soyad</label>
                                                    <div class="col-sm-8">
                                                        <asp:TextBox ID="txtSurname" runat="server" CssClass="form-control" />
                                                        <asp:RequiredFieldValidator ID="rfvSurname" runat="server" ControlToValidate="txtSurname"
                                                            ErrorMessage="Soyad zorunludur." CssClass="text-danger" Display="Dynamic" />
                                                    </div>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="row g-3 mt-2">
                                            <div class="col-md-6">
                                                <div class="form-group row align-items-center">
                                                    <label class="col-sm-4 col-form-label text-end" for="txtBirthdate">Doğum Tarihi</label>
                                                    <div class="col-sm-8">
                                                        <asp:TextBox ID="txtBirthdate" runat="server" CssClass="form-control birthdate" />
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="col-md-6">
                                                <div class="form-group row align-items-center">
                                                    <label class="col-sm-4 col-form-label text-end" for="txtDocNum">TC Kimlik Numarası</label>
                                                    <div class="col-sm-8">
                                                        <asp:TextBox ID="txtDocNum" runat="server" CssClass="form-control" MaxLength="11" />
                                                        <asp:RequiredFieldValidator ID="rfvDocNum" runat="server" ControlToValidate="txtDocNum"
                                                            ErrorMessage="TC Kimlik Numarası zorunludur." CssClass="text-danger" Display="Dynamic" />
                                                    </div>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="row g-3 mt-2">
                                            <div class="col-md-6">
                                                <div class="form-group row align-items-center">
                                                    <label class="col-sm-4 col-form-label text-end" for="ddlGender">Cinsiyet</label>
                                                    <div class="col-sm-8">
                                                        <asp:DropDownList ID="ddlGender" runat="server" CssClass="form-select">
                                                            <asp:ListItem Text="Seçiniz" Value="" />
                                                            <asp:ListItem Text="Erkek" Value="Male" />
                                                            <asp:ListItem Text="Kadın" Value="Female" />
                                                        </asp:DropDownList>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="mt-3">
                                            <button type="button" class="btn btn-primary float-end" onclick="nextTab(2)">İleri →</button>
                                        </div>
                                    </div>

                                    <!-- TAB 2 -->
                                    <div class="tab-pane fade" id="tab2" role="tabpanel">
                                        <h5 class="mb-3">Hesap Bilgileri</h5>

                                        <div class="row g-3">
                                            <div class="col-md-6">
                                                <div class="form-group row align-items-center">
                                                    <label class="col-sm-4 col-form-label text-end" for="txtUsername">Kullanıcı Adı</label>
                                                    <div class="col-sm-8">
                                                        <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" />
                                                        <asp:RequiredFieldValidator ID="rfvUsername" runat="server" ControlToValidate="txtUsername"
                                                            ErrorMessage="Kullanıcı adı zorunludur." CssClass="text-danger" Display="Dynamic" />
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="col-md-6">
                                                <div class="form-group row align-items-center">
                                                    <label class="col-sm-4 col-form-label text-end" for="txtNewPass">Şifre</label>
                                                    <div class="col-sm-8">
                                                        <asp:TextBox ID="txtNewPass" runat="server" CssClass="form-control" TextMode="Password" />
                                                        <span id="passStrength" class="small"></span>
                                                        <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ControlToValidate="txtNewPass"
                                                            ErrorMessage="Şifre zorunludur." CssClass="text-danger" Display="Dynamic" />
                                                    </div>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="row g-3 mt-2">
                                            <div class="col-md-6">
                                                <div class="form-group row align-items-center">
                                                    <label class="col-sm-4 col-form-label text-end" for="txtConfirmPass">Şifre Onay</label>
                                                    <div class="col-sm-8">
                                                        <asp:TextBox ID="txtConfirmPass" runat="server" CssClass="form-control" TextMode="Password" />
                                                        <span id="passMatch" class="small"></span>
                                                        <asp:RequiredFieldValidator ID="rfvConfirmPass" runat="server" ControlToValidate="txtConfirmPass"
                                                            ErrorMessage="Şifre onayı zorunludur." CssClass="text-danger" Display="Dynamic" />
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="col-md-6">
                                                <div class="form-group row align-items-center">
                                                    <label class="col-sm-4 col-form-label text-end" for="txtEmail">E-Posta</label>
                                                    <div class="col-sm-8">
                                                        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email" />
                                                    </div>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="row g-3 mt-2">
                                            <div class="col-md-6">
                                                <div class="form-group row align-items-center">
                                                    <label class="col-sm-4 col-form-label text-end" for="txtPhone">Telefon</label>
                                                    <div class="col-sm-8">
                                                        <div class="input-group">
                                                            <span class="input-group-text">+90</span>
                                                            <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control"
                                                                oninput="this.value=this.value.replace(/\D/g,'').slice(0,10);"
                                                                placeholder="10 haneli telefon" />
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="mt-3">
                                            <button type="button" class="btn btn-secondary float-start" onclick="prevTab(1)">← Geri</button>
                                            <button type="button" class="btn btn-primary float-end" onclick="nextTab(3)">İleri →</button>
                                        </div>
                                    </div>

                                    <!-- TAB 3 -->
                                    <div class="tab-pane fade" id="tab3" role="tabpanel">
                                        <h5 class="mb-3">Adres & Sosyal</h5>

                                        <div class="row g-3">
                                            <div class="col-md-6">
                                                <div class="form-group row align-items-center">
                                                    <label class="col-sm-4 col-form-label text-end" for="txtAddress">Adres</label>
                                                    <div class="col-sm-8">
                                                        <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" />
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="col-md-6">
                                                <div class="form-group row align-items-center">
                                                    <label class="col-sm-4 col-form-label text-end" for="txtCityCountry">Şehir / Ülke</label>
                                                    <div class="col-sm-8">
                                                        <asp:TextBox ID="txtCityCountry" runat="server" CssClass="form-control" />
                                                    </div>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="row g-3 mt-2">
                                            <div class="col-md-6">
                                                <div class="form-group row align-items-center">
                                                    <label class="col-sm-4 col-form-label text-end" for="txtFacebook">Facebook</label>
                                                    <div class="col-sm-8">
                                                        <asp:TextBox ID="txtFacebook" runat="server" CssClass="form-control" />
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="col-md-6">
                                                <div class="form-group row align-items-center">
                                                    <label class="col-sm-4 col-form-label text-end" for="txtInstagram">Instagram</label>
                                                    <div class="col-sm-8">
                                                        <asp:TextBox ID="txtInstagram" runat="server" CssClass="form-control" />
                                                    </div>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="row g-3 mt-2">
                                            <div class="col-md-6">
                                                <div class="form-group row align-items-center">
                                                    <label class="col-sm-4 col-form-label text-end" for="txtLinkedIn">LinkedIn</label>
                                                    <div class="col-sm-8">
                                                        <asp:TextBox ID="txtLinkedIn" runat="server" CssClass="form-control" />
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="col-md-6">
                                                <div class="form-group row align-items-center">
                                                    <label class="col-sm-4 col-form-label text-end" for="txtWeb">Web</label>
                                                    <div class="col-sm-8">
                                                        <asp:TextBox ID="txtWeb" runat="server" CssClass="form-control" />
                                                    </div>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="mt-3">
                                            <button type="button" class="btn btn-secondary float-start" onclick="prevTab(2)">← Geri</button>
                                            <asp:Button ID="btnSubmit" runat="server" CssClass="btn btn-success float-end" Text="Kaydet" OnClick="btnSubmit_Click" />
                                        </div>
                                    </div>

                                </div>

                                <asp:HiddenField ID="hdnCreatedBy" runat="server" />
                                <asp:HiddenField ID="hdnCreatedDate" runat="server" />
                                <asp:HiddenField ID="hdnStatus" runat="server" />

                            </asp:Panel>
                        </div>
                    </div>
                </div>
            </div>

        </div>
    </div>

    <script>
        function executeExample(type, message) {
            if (type === 'customPosition') {
                Swal.fire({
                    icon: 'success',
                    title: 'Kayıt başarılı',
                    text: message || 'Yeni üye başarıyla eklendi.',
                    position: 'top-end',
                    toast: true,
                    showConfirmButton: false,
                    timer: 2600,
                    timerProgressBar: true
                });
            }
        }

        function nextTab(tabNumber) {
            var tab = new bootstrap.Tab(document.querySelector('#tab' + tabNumber + '-tab'));
            tab.show();
        }

        function prevTab(tabNumber) {
            var tab = new bootstrap.Tab(document.querySelector('#tab' + tabNumber + '-tab'));
            tab.show();
        }

        const newPass = document.getElementById('<%= txtNewPass.ClientID %>');
        const confirmPass = document.getElementById('<%= txtConfirmPass.ClientID %>');
        const strengthDiv = document.getElementById("passStrength");
        const matchDiv = document.getElementById("passMatch");

        function checkStrength(password) {
            let score = 0;
            if (password.length >= 8) score++;
            if (/[A-Z]/.test(password)) score++;
            if (/[a-z]/.test(password)) score++;
            if (/[0-9]/.test(password)) score++;
            if (/[^A-Za-z0-9]/.test(password)) score++;

            if (score <= 2) { strengthDiv.style.color = "red"; return "Zayıf Şifre ❌"; }
            if (score === 3 || score === 4) { strengthDiv.style.color = "orange"; return "Orta Şifre ⚠️"; }
            if (score === 5) { strengthDiv.style.color = "green"; return "Güçlü Şifre ✔️"; }
            return "";
        }

        if (newPass) {
            newPass.addEventListener("keyup", function () {
                const password = newPass.value;
                if (password.length === 0) { strengthDiv.innerHTML = ""; return; }
                strengthDiv.innerHTML = checkStrength(password);
                checkMatch();
            });
        }

        if (confirmPass) {
            confirmPass.addEventListener("keyup", checkMatch);
        }

        function checkMatch() {
            if (!confirmPass) return;
            if (confirmPass.value.length === 0) { matchDiv.innerHTML = ""; return; }
            if (newPass.value === confirmPass.value) {
                matchDiv.style.color = "green";
                matchDiv.innerHTML = "Şifreler Uyuşuyor ✔️";
            } else {
                matchDiv.style.color = "red";
                matchDiv.innerHTML = "Şifreler Uyuşmuyor ❌";
            }
        }

        const fuAvatar = document.getElementById('<%= fuAvatar.ClientID %>');
        const fileNameSpan = document.getElementById("fileName");
        if (fuAvatar) {
            fuAvatar.addEventListener("change", function () {
                fileNameSpan.innerHTML = fuAvatar.files.length > 0 ? "Seçilen dosya: " + fuAvatar.files[0].name + " ✔️" : "";
            });
        }

        const txtDocNum = document.getElementById('<%= txtDocNum.ClientID %>');
        if (txtDocNum) {
            const docNumMsg = document.createElement("span");
            docNumMsg.style.fontSize = "0.9em";
            docNumMsg.style.display = "block";
            docNumMsg.style.marginTop = "3px";
            txtDocNum.parentNode.appendChild(docNumMsg);

            txtDocNum.addEventListener("input", function () {
                this.value = this.value.replace(/\D/g, '').slice(0, 11);
                if (this.value.length === 0) {
                    docNumMsg.innerHTML = "";
                } else if (this.value.length < 11) {
                    docNumMsg.style.color = "red";
                    docNumMsg.innerHTML = "TC Kimlik Numarası 11 hane olmalıdır ❌";
                } else {
                    docNumMsg.style.color = "green";
                    docNumMsg.innerHTML = "Geçerli TC Kimlik ✔️";
                }
            });
        }

        const txtUsernameField = document.getElementById('<%= txtUsername.ClientID %>');
        if (txtUsernameField) {
            const usernameMsg = document.createElement("span");
            usernameMsg.style.fontSize = "0.9em";
            usernameMsg.style.display = "block";
            usernameMsg.style.marginTop = "3px";
            txtUsernameField.parentNode.appendChild(usernameMsg);

            txtUsernameField.addEventListener("input", function () {
                this.value = this.value.replace(/[^a-zA-Z0-9_]/g, '');
                if (this.value.length === 0) {
                    usernameMsg.style.color = "red";
                    usernameMsg.innerHTML = "Kullanıcı adı geçersiz ❌";
                } else {
                    usernameMsg.style.color = "green";
                    usernameMsg.innerHTML = "Geçerli kullanıcı adı ✔️";
                }
            });
        }

        const txtEmailField = document.getElementById('<%= txtEmail.ClientID %>');
        if (txtEmailField) {
            const emailMsg = document.createElement("span");
            emailMsg.style.fontSize = "0.9em";
            emailMsg.style.display = "block";
            emailMsg.style.marginTop = "3px";
            txtEmailField.parentNode.appendChild(emailMsg);

            txtEmailField.addEventListener("input", function () {
                if (this.value.length === 0) {
                    emailMsg.innerHTML = "";
                } else if (!this.value.includes("@")) {
                    emailMsg.style.color = "red";
                    emailMsg.innerHTML = "Geçerli bir e-posta giriniz ❌";
                } else {
                    emailMsg.style.color = "green";
                    emailMsg.innerHTML = "Geçerli e-posta ✔️";
                }
            });
        }
    </script>

    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/flatpickr/dist/flatpickr.min.css">
    <script src="https://cdn.jsdelivr.net/npm/flatpickr"></script>
    <script>
        flatpickr(".birthdate", {
            dateFormat: "d/m/Y",
            allowInput: true
        });
    </script>

</div>
</asp:Content>