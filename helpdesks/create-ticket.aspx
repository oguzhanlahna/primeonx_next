<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="create-ticket.aspx.cs" Inherits="primeonx_next.create_ticket" UnobtrusiveValidationMode="None" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="page-wrapper">
        <div class="page-content-tab">
            <div class="container-fluid">
                <!-- Page Title -->
                <div class="row">
                    <div class="col-sm-12">
                        <div class="page-title-box">
                            <div class="float-end">
                                <ol class="breadcrumb">
                                    <li class="breadcrumb-item"><a href="#">Metrica</a></li>
                                    <li class="breadcrumb-item"><a href="#">Helpdesk</a></li>
                                    <li class="breadcrumb-item active">Create Ticket</li>
                                </ol>
                            </div>
                            <h4 class="page-title">Create Ticket</h4>
                        </div>
                    </div>
                </div>

                <!-- Create Ticket Form -->
                <div class="row">
                    <div class="col-lg-8">
                        <div class="card">
                            <div class="card-body">
                                <asp:ValidationSummary ID="ValidationSummary1" runat="server" CssClass="text-danger" />
                                <asp:Panel ID="pnlForm" runat="server">
                                    <div class="form-group mb-3">
                                        <label class="form-label" for="txtSubject">Subject</label>
                                        <asp:TextBox ID="txtSubject" runat="server" CssClass="form-control" />
                                        <asp:RequiredFieldValidator ID="rfvSubject" runat="server" ControlToValidate="txtSubject" ErrorMessage="Subject is required." CssClass="text-danger" />
                                    </div>

                                    <div class="form-group mb-3">
                                        <label class="form-label" for="ddlCategory">Category</label>
                                        <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-select">
                                            <asp:ListItem Text="--Select--" Value="" />
                                            <asp:ListItem Text="Kayıt ve Ödeme Sorunları" Value="Kayıt ve Ödeme Sorunları" />
                                            <asp:ListItem Text="Program ve Dersler" Value="Program ve Dersler" />
                                            <asp:ListItem Text="Eğitmen ve Performans Geri Bildirimi" Value="Eğitmen ve Performans Geri Bildirimi" />
                                            <asp:ListItem Text="Ekipman ve Havuz Sorunları" Value="Ekipman ve Havuz Sorunları" />
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfvCategory" runat="server" ControlToValidate="ddlCategory" InitialValue="" ErrorMessage="Category is required." CssClass="text-danger" />
                                    </div>

                                    <div class="form-group mb-3">
                                        <label class="form-label" for="ddlPriority">Priority</label>
                                        <asp:DropDownList ID="ddlPriority" runat="server" CssClass="form-select">
                                            <asp:ListItem Text="--Select--" Value="" />
                                            <asp:ListItem Text="Low" Value="1" />
                                            <asp:ListItem Text="Medium" Value="2" />
                                            <asp:ListItem Text="High" Value="3" />
                                            <asp:ListItem Text="Critical" Value="4" />
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfvPriority" runat="server" ControlToValidate="ddlPriority" InitialValue="" ErrorMessage="Priority is required." CssClass="text-danger" />
                                    </div>

                                    <div class="form-group mb-3">
                                        <label class="form-label" for="txtMessage">Message</label>
                                        <asp:TextBox ID="txtMessage" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="5" />
                                        <asp:RequiredFieldValidator ID="rfvMessage" runat="server" ControlToValidate="txtMessage" ErrorMessage="Message is required." CssClass="text-danger" />
                                    </div>

                                    <asp:Button ID="btnSubmit" runat="server" Text="Create Ticket" CssClass="btn btn-de-primary btn-sm" OnClick="btnSubmit_Click" />
                                    <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-de-danger btn-sm" OnClick="btnCancel_Click" CausesValidation="False" />
                                </asp:Panel>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>



</asp:Content>
