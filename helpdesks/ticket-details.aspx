<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ticket-details.aspx.cs" Inherits="primeonx_next.ticket_details" %>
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
                                    <li class="breadcrumb-item"><a href="#">Tickets</a></li>
                                    <li class="breadcrumb-item active">Ticket Details</li>
                                </ol>
                            </div>
                            <h4 class="page-title">Ticket Details</h4>
                        </div>
                    </div>
                </div>

                <!-- Ticket Messages -->
                <div class="row">
                    <div class="col-12">
                        <div class="card">
                            <div class="card-body" style="max-height:500px; overflow-y:auto;">
                                <asp:Repeater ID="rptMessages" runat="server">
                                    <ItemTemplate>
                                        <div class='<%# Convert.ToBoolean(Eval("IsCurrentUser")) ? "media reverse mb-2" : "media mb-2" %>'>
                                            <div class="media-img">
                                                <asp:Image ID="imgUser" runat="server" ImageUrl='<%# Eval("UserAvatar") %>' CssClass="rounded-circle thumb-sm" />
                                            </div>
                                            <div class="media-body">
                                                <div class="chat-msg">
                                                    <p><%# Eval("MessageText") %></p>
                                                </div>
                                                <div class="chat-time"><%# Eval("SentTime") %></div>
                                            </div>
                                        </div>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </div>
                        </div>

                        <!-- Reply Box -->
                        <div class="card mt-3">
                            <div class="card-body">
                                <asp:TextBox ID="txtReply" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" Placeholder="Type your reply..."></asp:TextBox>
                                <asp:Button ID="btnSend" runat="server" CssClass="btn btn-primary mt-2" Text="Send" OnClick="btnSend_Click" />
                            </div>
                        </div>
                    </div>
                </div>
                
            </div>
        </div>
    </div>

</asp:Content>
