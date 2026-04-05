<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="course-add.aspx.cs" Inherits="primeonx_next.course_add" UnobtrusiveValidationMode="None" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <link href="<%= ResolveUrl("~/assets/css/pages/course-add.css") %>" rel="stylesheet" type="text/css" />
    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>

    <div class="page-wrapper course-add-page">
        <div class="page-content-tab">
            <div class="container-fluid">

                <div class="row">
                    <div class="col-sm-12">
                        <div class="page-title-box">
                            <div class="float-end">
                                <ol class="breadcrumb">
                                    <li class="breadcrumb-item"><a href="<%= ResolveUrl("~/dashboard.aspx") %>">Ana Sayfa</a></li>
                                    <li class="breadcrumb-item"><a href="<%= ResolveUrl("~/courses/course-list.aspx") %>">Kurslar</a></li>
                                    <li class="breadcrumb-item active">Kurs Ekle</li>
                                </ol>
                            </div>
                            <h4 class="page-title">Kurs Ekle</h4>
                        </div>
                    </div>
                </div>

                <div class="card border-0">
                    <div class="card-header">
                        <div class="d-flex flex-column flex-lg-row align-items-lg-center justify-content-between gap-3">
                            <div>
                                <h5 class="mb-1 fw-bold">Yeni Kurs Bilgileri</h5>
                                <div class="text-muted">Kurs detaylarını girin, gün ve saat planını belirleyin.</div>
                            </div>
                            <div class="d-flex gap-2 flex-wrap">
                                <span class="badge badge-soft-primary">Planlama</span>
                                <span class="badge badge-soft-success">Aktif Kayıt</span>
                            </div>
                        </div>
                    </div>

                    <div class="card-body">

                        <asp:Panel ID="pnlCourseForm" runat="server">

                            <div class="row g-4">

                                <div class="col-12 col-xl-8">
                                    <div class="card h-100">
                                        <div class="card-header">
                                            <h6 class="mb-0 fw-bold">Temel Bilgiler</h6>
                                        </div>
                                        <div class="card-body">

                                            <div class="row g-3">

                                                <div class="col-12">
                                                    <asp:Label ID="lblCourseName" runat="server" Text="Kurs Adı" CssClass="form-label"></asp:Label>
                                                    <asp:TextBox ID="txtCourseName" runat="server" CssClass="form-control" placeholder="Örn: İngilizce Konuşma Kulübü"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvCourseName" runat="server" ControlToValidate="txtCourseName"
                                                        ErrorMessage="Kurs adı zorunludur." CssClass="text-danger d-block mt-1" Display="Dynamic" />
                                                </div>

                                                <div class="col-12 col-md-6">
                                                    <asp:Label ID="lblStartDate" runat="server" Text="Başlangıç Tarihi" CssClass="form-label"></asp:Label>
                                                    <asp:TextBox ID="txtStartDate" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvStartDate" runat="server" ControlToValidate="txtStartDate"
                                                        ErrorMessage="Başlangıç tarihi zorunludur." CssClass="text-danger d-block mt-1" Display="Dynamic" />
                                                </div>

                                                <div class="col-12 col-md-6">
                                                    <asp:Label ID="lblEndDate" runat="server" Text="Bitiş Tarihi" CssClass="form-label"></asp:Label>
                                                    <asp:TextBox ID="txtEndDate" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvEndDate" runat="server" ControlToValidate="txtEndDate"
                                                        ErrorMessage="Bitiş tarihi zorunludur." CssClass="text-danger d-block mt-1" Display="Dynamic" />
                                                </div>

                                                <div class="col-12">
                                                    <asp:Label ID="lblDescription" runat="server" Text="Açıklama" CssClass="form-label"></asp:Label>
                                                    <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="5" placeholder="Kurs içeriği, kapsamı ve önemli notlar"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvDescription" runat="server" ControlToValidate="txtDescription"
                                                        ErrorMessage="Açıklama zorunludur." CssClass="text-danger d-block mt-1" Display="Dynamic" />
                                                </div>

                                                <div class="col-12">
                                                    <asp:Label ID="lblCourseGoal" runat="server" Text="Kurs Hedefi" CssClass="form-label"></asp:Label>
                                                    <asp:TextBox ID="txtCourseGoal" runat="server" CssClass="form-control" placeholder="Örn: 8 haftada temel konuşma pratiği kazandırmak"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvCourseGoal" runat="server" ControlToValidate="txtCourseGoal"
                                                        ErrorMessage="Kurs hedefi zorunludur." CssClass="text-danger d-block mt-1" Display="Dynamic" />
                                                </div>

                                            </div>

                                        </div>
                                    </div>
                                </div>

                                <div class="col-12 col-xl-4">
                                    <div class="card h-100">
                                        <div class="card-header">
                                            <h6 class="mb-0 fw-bold">Kurs Özeti</h6>
                                        </div>
                                        <div class="card-body">
                                            <div class="d-grid gap-3">

                                                <div class="rounded-4 p-3" style="background:#f8fbff;border:1px solid #e8eef8;">
                                                    <div class="text-muted small mb-1">Durum</div>
                                                    <div class="fw-bold text-dark">Yeni kurs oluşturulacak</div>
                                                </div>

                                                <div class="rounded-4 p-3" style="background:#f8fbff;border:1px solid #e8eef8;">
                                                    <div class="text-muted small mb-1">Planlama Notu</div>
                                                    <div class="fw-semibold text-dark">Seçilen gün ve saatlere göre ders süresi otomatik hesaplanır.</div>
                                                </div>

                                                <div class="rounded-4 p-3" style="background:#f8fbff;border:1px solid #e8eef8;">
                                                    <div class="text-muted small mb-1">Öneri</div>
                                                    <div class="fw-semibold text-dark">Önce eğitmen, tarih ve saat planını netleştirmen daha iyi olur.</div>
                                                </div>

                                            </div>
                                        </div>
                                    </div>
                                </div>

                                <div class="col-12">
                                    <div class="card">
                                        <div class="card-header">
                                            <h6 class="mb-0 fw-bold">Program ve Kapasite</h6>
                                        </div>
                                        <div class="card-body">

                                            <div class="row g-3">

                                                <div class="col-12 col-md-6 col-xl-3">
                                                    <asp:Label ID="lblInstructor" runat="server" Text="Eğitmen" CssClass="form-label"></asp:Label>
                                                    <asp:DropDownList ID="ddlInstructor" runat="server" CssClass="form-select"></asp:DropDownList>
                                                    <asp:RequiredFieldValidator ID="rfvInstructor" runat="server" ControlToValidate="ddlInstructor" InitialValue=""
                                                        ErrorMessage="Eğitmen seçmelisiniz." CssClass="text-danger d-block mt-1" Display="Dynamic" />
                                                </div>

                                                <div class="col-12 col-md-6 col-xl-3">
                                                    <asp:Label ID="lblLevel" runat="server" Text="Seviye" CssClass="form-label"></asp:Label>
                                                    <asp:DropDownList ID="ddlLevel" runat="server" CssClass="form-select">
                                                        <asp:ListItem Text="Seviye Seçiniz" Value=""></asp:ListItem>
                                                        <asp:ListItem Text="Başlangıç" Value="Beginner"></asp:ListItem>
                                                        <asp:ListItem Text="Orta" Value="Intermediate"></asp:ListItem>
                                                        <asp:ListItem Text="İleri" Value="Advanced"></asp:ListItem>
                                                    </asp:DropDownList>
                                                    <asp:RequiredFieldValidator ID="rfvLevel" runat="server" ControlToValidate="ddlLevel" InitialValue=""
                                                        ErrorMessage="Seviye seçmelisiniz." CssClass="text-danger d-block mt-1" Display="Dynamic" />
                                                </div>

                                                <div class="col-12 col-md-6 col-xl-3">
                                                    <asp:Label ID="lblStudentLimit" runat="server" Text="Öğrenci Limiti" CssClass="form-label"></asp:Label>
                                                    <asp:TextBox ID="txtStudentLimit" runat="server" CssClass="form-control" TextMode="Number" placeholder="Örn: 12"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvStudentLimit" runat="server" ControlToValidate="txtStudentLimit"
                                                        ErrorMessage="Öğrenci limiti zorunludur." CssClass="text-danger d-block mt-1" Display="Dynamic" />
                                                    <asp:RegularExpressionValidator ID="revStudentLimit" runat="server" ControlToValidate="txtStudentLimit"
                                                        ErrorMessage="Sadece sayı girilebilir." CssClass="text-danger d-block mt-1" Display="Dynamic"
                                                        ValidationExpression="^\d+$" />
                                                </div>

                                                <div class="col-12 col-md-6 col-xl-3">
                                                    <asp:Label ID="lblFee" runat="server" Text="Ücret" CssClass="form-label"></asp:Label>
                                                    <asp:TextBox ID="txtFee" runat="server" CssClass="form-control" placeholder="Örn: 1500.00"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvFee" runat="server" ControlToValidate="txtFee"
                                                        ErrorMessage="Ücret zorunludur." CssClass="text-danger d-block mt-1" Display="Dynamic" />
                                                    <asp:RegularExpressionValidator ID="revFee" runat="server" ControlToValidate="txtFee"
                                                        ErrorMessage="Sadece sayı girilebilir." CssClass="text-danger d-block mt-1" Display="Dynamic"
                                                        ValidationExpression="^\d+(\.\d{1,2})?$" />
                                                </div>

                                                <div class="col-12 col-md-6">
                                                    <asp:Label ID="lblLessonStartTime" runat="server" Text="Ders Başlama Saati" CssClass="form-label"></asp:Label>
                                                    <asp:TextBox ID="txtLessonStartTime" runat="server" CssClass="form-control" TextMode="Time"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvLessonStartTime" runat="server"
                                                        ControlToValidate="txtLessonStartTime"
                                                        ErrorMessage="Başlama saati zorunludur."
                                                        CssClass="text-danger d-block mt-1" Display="Dynamic" />
                                                </div>

                                                <div class="col-12 col-md-6">
                                                    <asp:Label ID="lblLessonEndTime" runat="server" Text="Ders Bitiş Saati" CssClass="form-label"></asp:Label>
                                                    <asp:TextBox ID="txtLessonEndTime" runat="server" CssClass="form-control" TextMode="Time"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvLessonEndTime" runat="server"
                                                        ControlToValidate="txtLessonEndTime"
                                                        ErrorMessage="Bitiş saati zorunludur."
                                                        CssClass="text-danger d-block mt-1" Display="Dynamic" />
                                                </div>

                                                <div class="col-12">
                                                    <asp:Label ID="lblDays" runat="server" Text="Kurs Günleri" CssClass="form-label"></asp:Label>
                                                    <div class="d-flex flex-wrap gap-3 rounded-4 p-3" style="background:#f8fbff;border:1px solid #e8eef8;">

                                                        <div class="form-check m-0">
                                                            <asp:CheckBox ID="chkMonday" runat="server" CssClass="form-check-input" />
                                                            <asp:Label AssociatedControlID="chkMonday" CssClass="form-check-label ms-1" runat="server" Text="Pazartesi"></asp:Label>
                                                        </div>

                                                        <div class="form-check m-0">
                                                            <asp:CheckBox ID="chkTuesday" runat="server" CssClass="form-check-input" />
                                                            <asp:Label AssociatedControlID="chkTuesday" CssClass="form-check-label ms-1" runat="server" Text="Salı"></asp:Label>
                                                        </div>

                                                        <div class="form-check m-0">
                                                            <asp:CheckBox ID="chkWednesday" runat="server" CssClass="form-check-input" />
                                                            <asp:Label AssociatedControlID="chkWednesday" CssClass="form-check-label ms-1" runat="server" Text="Çarşamba"></asp:Label>
                                                        </div>

                                                        <div class="form-check m-0">
                                                            <asp:CheckBox ID="chkThursday" runat="server" CssClass="form-check-input" />
                                                            <asp:Label AssociatedControlID="chkThursday" CssClass="form-check-label ms-1" runat="server" Text="Perşembe"></asp:Label>
                                                        </div>

                                                        <div class="form-check m-0">
                                                            <asp:CheckBox ID="chkFriday" runat="server" CssClass="form-check-input" />
                                                            <asp:Label AssociatedControlID="chkFriday" CssClass="form-check-label ms-1" runat="server" Text="Cuma"></asp:Label>
                                                        </div>

                                                        <div class="form-check m-0">
                                                            <asp:CheckBox ID="chkSaturday" runat="server" CssClass="form-check-input" />
                                                            <asp:Label AssociatedControlID="chkSaturday" CssClass="form-check-label ms-1" runat="server" Text="Cumartesi"></asp:Label>
                                                        </div>

                                                        <div class="form-check m-0">
                                                            <asp:CheckBox ID="chkSunday" runat="server" CssClass="form-check-input" />
                                                            <asp:Label AssociatedControlID="chkSunday" CssClass="form-check-label ms-1" runat="server" Text="Pazar"></asp:Label>
                                                        </div>

                                                    </div>
                                                    <small class="text-muted d-block mt-2">En az bir gün seçmelisiniz. Ders süresi saat aralığından otomatik hesaplanır.</small>
                                                </div>

                                            </div>

                                        </div>
                                    </div>
                                </div>

                                <div class="col-12">
                                    <div class="d-flex flex-column flex-md-row justify-content-between align-items-stretch align-items-md-center gap-3 pt-2">
                                        <asp:Button ID="btnCancel" runat="server" CssClass="btn btn-light border" Text="← Geri Dön" OnClientClick="window.history.back(); return false;" />
                                        <asp:Button ID="btnSubmit" runat="server" CssClass="btn btn-primary px-4" Text="Kurs Oluştur" OnClick="btnSubmit_Click" />
                                    </div>
                                </div>

                            </div>

                        </asp:Panel>

                    </div>
                </div>

            </div>
        </div>
    </div>

</asp:Content>