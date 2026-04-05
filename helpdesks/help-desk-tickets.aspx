<%@ Page Title="Helpdesk Tickets" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="help-desk-tickets.aspx.cs" Inherits="primeonx_next.help_desk_tickets" %>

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
                                    <li class="breadcrumb-item active">Tickets</li>
                                </ol>
                            </div>
                            <h4 class="page-title">Tickets</h4>
                        </div>
                    </div>
                </div>

                <!-- Ticket Stats -->
                <div class="row">
                    <div class="col-lg-4">
                        <div class="card mb-3">
                            <div class="card-body">
                                <p class="text-dark mb-0 text-uppercase fw-semibold">Tickets Worked</p>
                                <h4 class="my-1"><asp:Label ID="lblTicketsWorked" runat="server" Text="0"></asp:Label></h4>
                            </div>
                        </div>

                        <div class="card mb-3">
                            <div class="card-body">
                                <p class="text-dark mb-0 text-uppercase fw-semibold">Tickets Completed</p>
                                <h4 class="my-1"><asp:Label ID="lblTicketsCompleted" runat="server" Text="0"></asp:Label></h4>
                            </div>
                        </div>

                        <div class="card mb-3">
                            <div class="card-body">
                                <p class="text-dark mb-0 text-uppercase fw-semibold">Hours Worked</p>
                                <h4 class="my-1"><asp:Label ID="lblHoursWorked" runat="server" Text="0"></asp:Label></h4>
                            </div>
                        </div>
                    </div>

                    <!-- Charts -->
                    <div class="col-lg-8">
                        <div class="row">
                            <!-- Tickets By Status -->
                            <div class="col-lg-6">
                                <div class="card">
                                    <div class="card-header">
                                        <h4 class="card-title">Tickets By Status</h4>
                                    </div>
                                    <div class="card-body">
                                        <asp:Chart ID="chartStatus" runat="server" Width="400px" Height="250px">
                                            <Series>
                                                <asp:Series Name="StatusSeries" ChartType="Pie"></asp:Series>
                                            </Series>
                                            <ChartAreas>
                                                <asp:ChartArea Name="ChartArea1"></asp:ChartArea>
                                            </ChartAreas>
                                        </asp:Chart>
                                    </div>
                                </div>
                            </div>

                            <!-- Tickets By Category -->
                            <div class="col-lg-6">
                                <div class="card">
                                    <div class="card-header">
                                        <h4 class="card-title">Tickets By Request Type</h4>
                                    </div>
                                    <div class="card-body">
                                        <asp:Chart ID="chartCategory" runat="server" Width="400px" Height="250px">
                                            <Series>
                                                <asp:Series Name="CategorySeries" ChartType="Doughnut"></asp:Series>
                                            </Series>
                                            <ChartAreas>
                                                <asp:ChartArea Name="ChartArea1"></asp:ChartArea>
                                            </ChartAreas>
                                        </asp:Chart>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

                <!-- All Tickets -->
                <div class="row">
                    <div class="col-lg-12">
                        <div class="card mt-3">
                            <div class="card-header">
                                <h4 class="card-title">All Tickets</h4>
                                <div class="float-end">
                                    <asp:Button ID="btnCreateTicket" runat="server" CssClass="btn btn-de-primary btn-sm" Text="Create Ticket" OnClick="btnCreateTicket_Click" />
                                </div>
                            </div>
                            <div class="card-body">
                                <div class="table-responsive">
                                    <asp:GridView ID="gvTickets" runat="server" CssClass="table table-striped" AutoGenerateColumns="False">
                                        <Columns>
                                            <asp:TemplateField>
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="chkSelect" runat="server" />
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            
                                            <asp:TemplateField HeaderText="Ticket ID">
                                                <ItemTemplate>
                                                    <asp:HyperLink ID="hlTicket" runat="server" 
                                                        Text='<%# Eval("TicketCode") %>' 
                                                        NavigateUrl='<%# "ticket-details.aspx?TicketID=" + Eval("TicketID") %>'>
                                                    </asp:HyperLink>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:BoundField DataField="CustomerName" HeaderText="Customer" />
                                            <asp:BoundField DataField="Subject" HeaderText="Subject" />

                                           
                                            <asp:TemplateField HeaderText="Priority">
                                                <ItemTemplate>
                                                    <span class='<%# GetPriorityClass(Eval("Priority")) %>'>
                                                        <%# Eval("PriorityText") %>
                                                    </span>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                           
                                            <asp:TemplateField HeaderText="Status">
                                                <ItemTemplate>
                                                    <span class='<%# GetStatusClass(Eval("Status")) %>'>
                                                        <%# Eval("StatusText") %>
                                                    </span>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            
                                            <asp:TemplateField HeaderText="Response Time">
                                                <ItemTemplate>
                                                    <%# Eval("ResponseTimeText") %> hrs
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

            </div>
        </div>
    </div>
</asp:Content>
