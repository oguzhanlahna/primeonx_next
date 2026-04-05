<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="client-course-edit.aspx.cs" Inherits="primeonx_next.client_course_edit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <link href="<%= ResolveUrl("~/assets/css/pages/client-course-list.css") %>" rel="stylesheet" type="text/css" />

    <div class="page-wrapper client-course-list-page">
        <div class="page-content-tab">
            <div class="container-fluid">

                <div class="row">
                    <div class="col-sm-12">
                        <div class="page-title-box">
                            <div class="float-end">
                                <ol class="breadcrumb">
                                    <li class="breadcrumb-item"><a href="#">primeonX</a></li>
                                    <li class="breadcrumb-item"><a href="#">Öğrenciler</a></li>
                                    <li class="breadcrumb-item active">Kurs Atama</li>
                                </ol>
                            </div>
                            <h4 class="page-title">Öğrenciler → Kurs Atama</h4>
                        </div>
                    </div>
                </div>

                <asp:Literal ID="ltAlert" runat="server"></asp:Literal>

                <asp:HiddenField ID="hfActiveTab" runat="server" Value="enrolled" />

                <asp:HiddenField ID="hfRemoveCourseStudentID" runat="server" />
                <asp:Button ID="btnForceRemoveCourse" runat="server" Style="display:none;"
                    OnClick="btnForceRemoveCourse_Click" UseSubmitBehavior="false" />

                <ul class="nav nav-tabs mb-3" id="myTab" role="tablist">
                    <li class="nav-item" role="presentation" id="liEnrolledTab" runat="server">
                        <button class="nav-link active" id="enrolled-tab" data-bs-toggle="tab"
                            data-bs-target="#enrolled" type="button" role="tab"
                            onclick="setActiveTab('enrolled')">
                            Kayıtlı Öğrenciler
                        </button>
                    </li>

                    <li class="nav-item" role="presentation" id="liAssignTab" runat="server">
                        <button class="nav-link" id="assign-tab" data-bs-toggle="tab"
                            data-bs-target="#assign" type="button" role="tab"
                            onclick="setActiveTab('assign')">
                            Kurs Atama
                        </button>
                    </li>
                </ul>

                <div class="tab-content" id="myTabContent">

                    <div class="tab-pane fade show active" id="enrolled" role="tabpanel" runat="server">
                        <div class="row">
                            <div class="col-12">
                                <div class="card">
                                    <div class="card-body">

                                        <h5 class="mb-3">Aktif Kursa Kayıtlı Öğrenciler</h5>

                                        <div class="table-responsive">
                                            <table class="table table-striped">
                                                <thead class="thead-light">
                                                    <tr>
                                                        <th>Avatar</th>
                                                        <th>İsim</th>
                                                        <th>Email</th>
                                                        <th>Telefon</th>
                                                        <th>Aktif Kurslar</th>
                                                    </tr>
                                                </thead>
                                                <tbody>

                                                    <asp:Repeater ID="rptEnrolledStudents" runat="server"
                                                        OnItemDataBound="rptEnrolledStudents_ItemDataBound">

                                                        <ItemTemplate>
                                                            <tr>
                                                                <td>
                                                                    <img src='<%# (Eval("ProfilePic") == DBNull.Value || Eval("ProfilePic").ToString() == "")
                                                                        ? "assets/images/users/user-vector.png"
                                                                        : Eval("ProfilePic") %>'
                                                                        class="rounded-circle thumb-sm" />
                                                                </td>

                                                                <td><%# Eval("FirstName") %> <%# Eval("Surname") %></td>
                                                                <td><%# Eval("Email") %></td>
                                                                <td><%# Eval("Phone") %></td>

                                                                <td>
                                                                    <asp:Repeater ID="rptEnrolledCourses" runat="server"
                                                                        OnItemCommand="rptCourses_ItemCommand"
                                                                        OnItemDataBound="rptCourses_ItemDataBound">
                                                                        <ItemTemplate>
                                                                            <div class="d-flex justify-content-between">
                                                                                <span>- <%# Eval("CourseName") %></span>

                                                                                <asp:LinkButton ID="btnRemove" runat="server"
                                                                                    CommandName="removeCourse"
                                                                                    CommandArgument='<%# Eval("CourseStudentID") %>'
                                                                                    CssClass="text-danger ms-2">
                                                                                    <i class="las la-times"></i>
                                                                                </asp:LinkButton>
                                                                            </div>
                                                                        </ItemTemplate>
                                                                    </asp:Repeater>
                                                                </td>
                                                            </tr>
                                                        </ItemTemplate>

                                                    </asp:Repeater>

                                                </tbody>
                                            </table>
                                        </div>

                                        <asp:Literal ID="ltEnrolledEmpty" runat="server"></asp:Literal>

                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="tab-pane fade" id="assign" role="tabpanel" runat="server">

                        <div class="row mb-3">
                            <div class="col-md-12">
                                <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control"
                                    placeholder="Öğrenci Adı Ara..." AutoPostBack="true"
                                    OnTextChanged="txtSearch_TextChanged"></asp:TextBox>
                            </div>
                        </div>

                        <div class="row">
                            <div class="col-12">
                                <div class="card">
                                    <div class="card-body">

                                        <div class="table-responsive">
                                            <table class="table table-striped">
                                                <thead class="thead-light">
                                                    <tr>
                                                        <th>Avatar</th>
                                                        <th>İsim</th>
                                                        <th>Email</th>
                                                        <th>Telefon</th>
                                                        <th>Mevcut Kurslar</th>
                                                        <th>Kurs Ata</th>
                                                    </tr>
                                                </thead>

                                                <tbody>

                                                    <asp:Repeater ID="rptStudents" runat="server"
                                                        OnItemCommand="rptStudents_ItemCommand"
                                                        OnItemDataBound="rptStudents_ItemDataBound">

                                                        <ItemTemplate>

                                                            <tr>

                                                                <td>
                                                                    <img src='<%# (Eval("ProfilePic") == DBNull.Value || Eval("ProfilePic").ToString() == "")
                                                                        ? "assets/images/users/user-vector.png"
                                                                        : Eval("ProfilePic") %>'
                                                                        class="rounded-circle thumb-sm" />
                                                                </td>

                                                                <td><%# Eval("FirstName") %> <%# Eval("Surname") %></td>
                                                                <td><%# Eval("Email") %></td>
                                                                <td><%# Eval("Phone") %></td>

                                                                <td>
                                                                    <asp:Repeater ID="rptCourses" runat="server"
                                                                        OnItemCommand="rptCourses_ItemCommand"
                                                                        OnItemDataBound="rptCourses_ItemDataBound">
                                                                        <ItemTemplate>
                                                                            <div class="d-flex justify-content-between">
                                                                                <span>- <%# Eval("CourseName") %></span>

                                                                                <asp:LinkButton ID="btnRemove" runat="server"
                                                                                    CommandName="removeCourse"
                                                                                    CommandArgument='<%# Eval("CourseStudentID") %>'
                                                                                    CssClass="text-danger ms-2">
                                                                                    <i class="las la-times"></i>
                                                                                </asp:LinkButton>
                                                                            </div>
                                                                        </ItemTemplate>
                                                                    </asp:Repeater>
                                                                </td>

                                                                <td>

                                                                    <asp:DropDownList ID="ddlCourses" runat="server"
                                                                        CssClass="form-select"></asp:DropDownList>

                                                                    <div class="row g-1 mt-1">
                                                                        <div class="col-6">
                                                                            <asp:TextBox ID="txtDurationDays" runat="server" CssClass="form-control form-control-sm"
                                                                                placeholder="Gün" Text="30"></asp:TextBox>
                                                                        </div>
                                                                        <div class="col-6">
                                                                            <asp:TextBox ID="txtDurationTime" runat="server" CssClass="form-control form-control-sm"
                                                                                placeholder="Ders" Text="1"></asp:TextBox>
                                                                        </div>
                                                                    </div>

                                                                    <asp:LinkButton ID="btnAssignCourse" runat="server"
                                                                        CommandName="assignCourse"
                                                                        CommandArgument='<%# Eval("UserID") %>'
                                                                        CssClass="btn btn-sm btn-primary mt-1">
                                                                        Ata
                                                                    </asp:LinkButton>

                                                                </td>

                                                            </tr>

                                                        </ItemTemplate>

                                                    </asp:Repeater>

                                                </tbody>
                                            </table>
                                        </div>

                                        <div class="row mt-3">
                                            <div class="col-auto">
                                                <nav>
                                                    <ul class="pagination pagination-sm mb-0">
                                                        <li class="page-item">
                                                            <asp:Button ID="btnPrev" runat="server" CssClass="page-link"
                                                                Text="Önceki" OnClick="btnPrev_Click" />
                                                        </li>
                                                        <li class="page-item">
                                                            <asp:Button ID="btnNext" runat="server" CssClass="page-link"
                                                                Text="Sonraki" OnClick="btnNext_Click" />
                                                        </li>
                                                    </ul>
                                                </nav>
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
        function setActiveTab(tab) {
            var hf = document.getElementById('<%= hfActiveTab.ClientID %>');
            if (hf) hf.value = tab;
        }

        document.addEventListener("DOMContentLoaded", function () {
            var tab = document.getElementById('<%= hfActiveTab.ClientID %>')?.value || 'enrolled';

            if (tab === 'assign') {
                document.getElementById('assign-tab')?.click();
            } else {
                document.getElementById('enrolled-tab')?.click();
            }
        });
    </script>

</asp:Content>
