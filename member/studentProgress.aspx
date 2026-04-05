<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="studentProgress.aspx.cs" Inherits="primeonx_next.studentProgress" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

<link href="<%= ResolveUrl("~/assets/css/pages/student-progress.css") %>" rel="stylesheet" type="text/css" />
<script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>

<div class="page-wrapper student-progress-page">
    <div class="page-content-tab">
        <div class="container-fluid">

            <div class="row">
                <div class="col-sm-12">
                    <div class="page-title-box">
                        <div class="float-end">
                            <ol class="breadcrumb">
                                <li class="breadcrumb-item"><a href="#">PrimeOnX</a></li>
                                <li class="breadcrumb-item"><a href="#">Student</a></li>
                                <li class="breadcrumb-item active">Progress</li>
                            </ol>
                        </div>
                        <h4 class="page-title">Student Progress</h4>
                    </div>
                </div>
            </div>

            <asp:Panel ID="pnlPageContent" runat="server">

                <div class="row">
                    <div class="col-lg-12">
                        <div class="card page-card">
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
                                                        <asp:Label ID="lblFullName" runat="server" Text="Student Name"></asp:Label>
                                                    </h5>
                                                    <p class="mb-0 met-user-name-post">
                                                        <asp:Label ID="lblCourseName" runat="server" Text="Course"></asp:Label>
                                                    </p>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-lg-8 d-flex align-items-center justify-content-lg-end mt-3 mt-lg-0">
                                            <asp:Panel ID="pnlReadOnlyInfo" runat="server" Visible="false" CssClass="alert alert-warning mb-0 py-2 px-3">
                                                Bu sayfayı görüntüleyebilirsiniz ancak düzenleme yetkiniz yok.
                                            </asp:Panel>
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <div class="card-body p-0">
                                <ul class="nav nav-tabs" role="tablist">
                                    <li class="nav-item" id="liPerformanceTab" runat="server">
                                        <a class="nav-link active" data-bs-toggle="tab" href="#performance" role="tab" aria-selected="true">PERFORMANS-GELİŞİM</a>
                                    </li>
                                    <li class="nav-item" id="liHealthTab" runat="server">
                                        <a class="nav-link" data-bs-toggle="tab" href="#health" role="tab" aria-selected="false">SAĞLIK-ÖZEL NOTLAR</a>
                                    </li>
                                    <li class="nav-item" id="liAttendanceTab" runat="server">
                                        <a class="nav-link" data-bs-toggle="tab" href="#attendance" role="tab" aria-selected="false">DEVAM DURUMU</a>
                                    </li>
                                </ul>

                                <div class="tab-content p-3">
                                    <div class="tab-pane fade show active" id="performance" role="tabpanel" runat="server" clientidmode="Static">
                                        <div class="card">
                                            <div class="card-header">
                                                <h4 class="card-title">Performans ve Gelişim</h4>
                                                <p class="text-muted mb-0">Öğrencinin yüzme performansını değerlendirin.</p>
                                            </div>
                                            <div class="card-body">
                                                <h5 class="mb-3">Yüzme Stilleri</h5>

                                                <div class="mb-3">
                                                    <label class="form-label">Serbest Stil (1-10)</label>
                                                    <div class="d-flex align-items-center">
                                                        <input runat="server" id="rangeFreestyle" type="range" class="form-range" min="1" max="10" value="5" oninput="updateRangeValue(this)" />
                                                        <span class="badge bg-primary ms-3 range-value">5</span>
                                                    </div>
                                                </div>

                                                <div class="mb-3">
                                                    <label class="form-label">Sırtüstü (1-10)</label>
                                                    <div class="d-flex align-items-center">
                                                        <input runat="server" id="rangeBackstroke" type="range" class="form-range" min="1" max="10" value="5" oninput="updateRangeValue(this)" />
                                                        <span class="badge bg-primary ms-3 range-value">5</span>
                                                    </div>
                                                </div>

                                                <div class="mb-3">
                                                    <label class="form-label">Kurbağalama (1-10)</label>
                                                    <div class="d-flex align-items-center">
                                                        <input runat="server" id="rangeBreaststroke" type="range" class="form-range" min="1" max="10" value="5" oninput="updateRangeValue(this)" />
                                                        <span class="badge bg-primary ms-3 range-value">5</span>
                                                    </div>
                                                </div>

                                                <div class="mb-3">
                                                    <label class="form-label">Kelebek (1-10)</label>
                                                    <div class="d-flex align-items-center">
                                                        <input runat="server" id="rangeButterfly" type="range" class="form-range" min="1" max="10" value="5" oninput="updateRangeValue(this)" />
                                                        <span class="badge bg-primary ms-3 range-value">5</span>
                                                    </div>
                                                </div>

                                                <hr />

                                                <h5 class="mb-3">Hız ve Teknik</h5>

                                                <div class="mb-3">
                                                    <label class="form-label">Hız (1-10)</label>
                                                    <div class="d-flex align-items-center">
                                                        <input runat="server" id="rangeSpeed" type="range" class="form-range" min="1" max="10" value="5" oninput="updateRangeValue(this)" />
                                                        <span class="badge bg-primary ms-3 range-value">5</span>
                                                    </div>
                                                </div>

                                                <div class="mb-3">
                                                    <label class="form-label">Teknik Becerisi (1-10)</label>
                                                    <div class="d-flex align-items-center">
                                                        <input runat="server" id="rangeTechnique" type="range" class="form-range" min="1" max="10" value="5" oninput="updateRangeValue(this)" />
                                                        <span class="badge bg-primary ms-3 range-value">5</span>
                                                    </div>
                                                </div>

                                                <div class="mb-3">
                                                    <label class="form-label">Patlayıcı Güç / Sprint (1-10)</label>
                                                    <div class="d-flex align-items-center">
                                                        <input runat="server" id="rangeSprint" type="range" class="form-range" min="1" max="10" value="5" oninput="updateRangeValue(this)" />
                                                        <span class="badge bg-primary ms-3 range-value">5</span>
                                                    </div>
                                                </div>

                                                <hr />

                                                <h5 class="mb-3">Dayanıklılık ve Nefes</h5>

                                                <div class="mb-3">
                                                    <label class="form-label">Dayanıklılık (1-10)</label>
                                                    <div class="d-flex align-items-center">
                                                        <input runat="server" id="rangeEndurance" type="range" class="form-range" min="1" max="10" value="5" oninput="updateRangeValue(this)" />
                                                        <span class="badge bg-primary ms-3 range-value">5</span>
                                                    </div>
                                                </div>

                                                <div class="mb-3">
                                                    <label class="form-label">Nefes Kontrolü (1-10)</label>
                                                    <div class="d-flex align-items-center">
                                                        <input runat="server" id="rangeBreathControl" type="range" class="form-range" min="1" max="10" value="5" oninput="updateRangeValue(this)" />
                                                        <span class="badge bg-primary ms-3 range-value">5</span>
                                                    </div>
                                                </div>

                                                <div class="mb-3">
                                                    <label class="form-label">Dönüşler & Start (1-10)</label>
                                                    <div class="d-flex align-items-center">
                                                        <input runat="server" id="rangeTurns" type="range" class="form-range" min="1" max="10" value="5" oninput="updateRangeValue(this)" />
                                                        <span class="badge bg-primary ms-3 range-value">5</span>
                                                    </div>
                                                </div>

                                                <hr />

                                                <h5 class="mb-3">Mesafe</h5>

                                                <label class="form-label">Maksimum Yüzülen Mesafe (metre)</label>
                                                <input runat="server" id="txtMaxDistance" type="number" class="form-control mb-3" placeholder="Örn: 500" />

                                                <label class="form-label">Ortalama Yüzülen Mesafe (metre)</label>
                                                <input runat="server" id="txtAvgDistance" type="number" class="form-control mb-3" placeholder="Örn: 250" />
                                            </div>
                                        </div>

                                        <div class="action-row">
                                            <asp:Button ID="btnSavePerformance" runat="server" Text="Kaydet" CssClass="btn btn-primary" OnClick="btnSavePerformance_Click" />
                                        </div>
                                    </div>

                                    <div class="tab-pane fade" id="health" role="tabpanel" runat="server" clientidmode="Static">
                                        <div class="card">
                                            <div class="card-header">
                                                <h4 class="card-title">Sağlık ve Özel Notlar</h4>
                                                <p class="text-muted mb-0">Öğrencinin temel sağlık bilgilerini giriniz.</p>
                                            </div>
                                            <div class="card-body">
                                                <div class="mb-3">
                                                    <label class="form-label">Sağlık Durumu</label>
                                                    <select runat="server" id="ddlHealthStatus" class="form-select">
                                                        <option value="">Seçiniz...</option>
                                                        <option value="Sağlıklı">Sağlıklı</option>
                                                        <option value="Hafif Sağlık Problemi">Hafif Sağlık Problemi (nefes, omuz vb.)</option>
                                                        <option value="Mevcut Sakatlık">Mevcut Sakatlık</option>
                                                        <option value="Geçmiş Sakatlık">Geçmiş Sakatlık</option>
                                                    </select>
                                                </div>

                                                <div class="mb-3">
                                                    <label class="form-label">Alerji Durumu</label>
                                                    <select runat="server" id="ddlAllergy" class="form-select">
                                                        <option value="">Seçiniz...</option>
                                                        <option value="Yok">Yok</option>
                                                        <option value="Klor">Klor Alerjisi</option>
                                                        <option value="Gida">Gıda Alerjisi</option>
                                                        <option value="Diger">Diğer</option>
                                                    </select>
                                                </div>

                                                <div class="mb-3">
                                                    <label class="form-label">Özel Notlar</label>
                                                    <textarea runat="server" id="txtHealthNotes" class="form-control" rows="3" placeholder="Öğrenci ile ilgili önemli bir not varsa yazabilirsiniz."></textarea>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="action-row">
                                            <asp:Button ID="btnSaveHealth" runat="server" Text="Kaydet" CssClass="btn btn-primary" OnClick="btnSaveHealth_Click" />
                                        </div>
                                    </div>

                                    <div class="tab-pane fade" id="attendance" role="tabpanel" runat="server" clientidmode="Static">
                                        <div class="card">
                                            <div class="card-header">
                                                <h4 class="card-title">Devam Durumu</h4>
                                                <p class="text-muted mb-0">Öğrencinin katılım bilgilerini giriniz.</p>
                                            </div>
                                            <div class="card-body">
                                                <div class="mb-3">
                                                    <label class="form-label">Gelmediği Günler</label>
                                                    <input type="date" id="absentDate" class="form-control mb-2" />
                                                    <button type="button" class="btn btn-secondary mb-2" onclick="addAbsentDate()">Ekle</button>
                                                    <button type="button" class="btn btn-danger mb-2" onclick="removeSelectedDates()">Sil</button>

                                                    <asp:HiddenField ID="hfAbsentDates" runat="server" />
                                                    <select runat="server" id="lstAbsentDates" class="form-select" multiple size="4"></select>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="action-row">
                                            <asp:Button ID="btnSaveAttendance" runat="server" Text="Kaydet" CssClass="btn btn-primary" OnClick="btnSaveAttendance_Click" />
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

<script>
    function updateRangeValue(rangeInput) {
        var badge = rangeInput.parentElement.querySelector(".range-value");
        if (badge) {
            badge.innerText = rangeInput.value;
        }
    }
</script>

<script>
    function updateAbsentDatesHiddenField() {
        var lst = document.getElementById('<%= lstAbsentDates.ClientID %>');
        var arr = [];
        for (var i = 0; i < lst.options.length; i++) {
            arr.push(lst.options[i].value);
        }
        document.getElementById('<%= hfAbsentDates.ClientID %>').value = JSON.stringify(arr);
    }

    function addAbsentDate() {
        var dateInput = document.getElementById("absentDate");
        if (!dateInput.value) return;

        var lst = document.getElementById('<%= lstAbsentDates.ClientID %>');

        for (var i = 0; i < lst.options.length; i++) {
            if (lst.options[i].value.split('|')[1] === dateInput.value) return;
        }

        var option = document.createElement("option");
        option.text = dateInput.value;
        option.value = "0|" + dateInput.value;
        lst.add(option);

        updateAbsentDatesHiddenField();
        dateInput.value = "";
    }

    function removeSelectedDates() {
        var lst = document.getElementById('<%= lstAbsentDates.ClientID %>');

        for (var i = lst.options.length - 1; i >= 0; i--) {
            if (lst.options[i].selected) {
                lst.remove(i);
            }
        }

        updateAbsentDatesHiddenField();
    }
</script>

</asp:Content>