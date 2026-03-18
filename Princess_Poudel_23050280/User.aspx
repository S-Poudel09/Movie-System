<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="User.aspx.cs" Inherits="Princess_Poudel_23050280.User" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Identity & Access | KumariCinemas</title>
    <!-- Font Awesome -->
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="styles.css" rel="stylesheet" />
</head>
<body class="bg-deep">
    <form id="form1" runat="server">
        <div class="container py-5 fade-in">
            <!-- Advanced Navigation Pills -->
            <div class="d-flex justify-content-center mb-5">
                <nav class="nav p-2 report-pills shadow-lg">
                    <a class="nav-link report-pill-link text-muted" href="Dashboard.aspx"><i class="fas fa-home me-2"></i>Dashboard</a>
                    <a class="nav-link report-pill-link text-muted" href="Movie.aspx">Movies</a>
                    <a class="nav-link report-pill-link text-muted" href="Show.aspx">Shows</a>
                    <a class="nav-link report-pill-link text-muted" href="Booking.aspx">Bookings</a>
                    <a class="nav-link report-pill-link text-white bg-primary active shadow" href="User.aspx">Users</a>
                </nav>
            </div>

            <div class="hero-section text-center mb-5">
                <h1 class="display-4 fw-bold text-gradient mb-2"><i class="fas fa-user-shield me-3 text-primary fa-beat-slow"></i>Identity & Access Control</h1>
                <p class="text-muted lead mx-auto" style="max-width: 650px;">Architecting secure boundaries and encrypted credential management for your professional team and cinematic patrons.</p>
            </div>

            <div class="row justify-content-center mb-4">
                <div class="col-lg-8">
                   <asp:Label ID="lblMessage" runat="server" CssClass="alert d-block text-center" Visible="false"></asp:Label>
                </div>
            </div>

            <div class="row g-5">
                <!-- Data Entry Sidebar -->
                <div class="col-lg-5">
                    <div class="card card-premium shadow-lg h-100 border-0 overflow-hidden">
                        <div class="card-header bg-primary py-4">
                            <h4 class="mb-0 text-white"><i class="fas fa-user-lock me-2"></i>Profile Blueprint</h4>
                        </div>
                        <div class="card-body p-4 p-xl-5">
                            <div class="mb-4">
                                <label class="form-label small text-white fw-bold">Identity ID (Username)</label>
                                <div class="input-group">
                                    <span class="input-group-text bg-transparent text-muted border-glass"><i class="fas fa-fingerprint"></i></span>
                                    <asp:TextBox ID="txtUserID" runat="server" CssClass="form-control" placeholder="e.g. admin_01" />
                                </div>
                                <asp:RequiredFieldValidator ID="rfvUserID" runat="server" ControlToValidate="txtUserID" ErrorMessage="User ID required" ForeColor="#f43f5e" ValidationGroup="UserGroup" Display="Dynamic" CssClass="small" />
                            </div>

                            <div class="mb-4">
                                <label class="form-label small text-white fw-bold">Full Name</label>
                                <div class="input-group">
                                    <span class="input-group-text bg-transparent text-muted border-glass"><i class="fas fa-id-card-clip"></i></span>
                                    <asp:TextBox ID="txtUserName" runat="server" CssClass="form-control" placeholder="e.g. John Doe" />
                                </div>
                                <asp:RequiredFieldValidator ID="rfvUserName" runat="server" ControlToValidate="txtUserName" ErrorMessage="Name required" ForeColor="#f43f5e" ValidationGroup="UserGroup" Display="Dynamic" CssClass="small" />
                            </div>

                            <div class="row g-3 mb-4">
                                <div class="col-md-6">
                                    <label class="form-label small text-white fw-bold">Email Address</label>
                                    <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" placeholder="email@example.com" TextMode="Email" />
                                </div>
                                <div class="col-md-6">
                                    <label class="form-label small text-white fw-bold">Phone Reference</label>
                                    <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" placeholder="98XXXXXXXX" />
                                </div>
                            </div>

                            <div class="mb-4">
                                <label class="form-label small text-white fw-bold">Security Credential (Password)</label>
                                <div class="input-group">
                                    <span class="input-group-text bg-transparent text-muted border-glass"><i class="fas fa-key"></i></span>
                                    <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" placeholder="••••••••" />
                                </div>
                                <small class="text-muted d-block mt-1">Leave empty during update to retain current credential.</small>
                            </div>

                            <div class="mb-5">
                                <label class="form-label small text-white fw-bold">Account Authorization</label>
                                <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-select">
                                    <asp:ListItem Text="Authorized (Active)" Value="Active"></asp:ListItem>
                                    <asp:ListItem Text="Suspended (Inactive)" Value="Inactive"></asp:ListItem>
                                    <asp:ListItem Text="Pending Approval" Value="Pending"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            
                            <div class="d-grid gap-3">
                                <asp:LinkButton ID="btnSave" runat="server" CssClass="btn btn-primary btn-glow py-3" OnClick="btnSave_Click" ValidationGroup="UserGroup">
                                    <i class="fas fa-user-plus me-2"></i> Establish Identity
                                </asp:LinkButton>
                                <div class="row g-2">
                                    <div class="col-6">
                                        <asp:LinkButton ID="btnUpdate" runat="server" CssClass="btn btn-info text-white py-3 w-100" OnClick="btnUpdate_Click" ValidationGroup="UserGroup">
                                            Update
                                        </asp:LinkButton>
                                    </div>
                                    <div class="col-6">
                                        <asp:LinkButton ID="btnDelete" runat="server" CssClass="btn btn-danger py-3 w-100" OnClick="btnDelete_Click" OnClientClick="return confirm('Note: Evoking this digital identity will revoke all system access. Proceed?');">
                                            Revoke
                                        </asp:LinkButton>
                                    </div>
                                </div>
                                <asp:LinkButton ID="btnClear" runat="server" CssClass="btn btn-outline-secondary py-3 w-100 border-glass" OnClick="btnClear_Click" CausesValidation="false">
                                    <i class="fas fa-eraser me-2"></i> Clear Credentials
                                </asp:LinkButton>
                            </div>
                        </div>
                    </div>
                </div>

                <!-- Data Records Visualizer -->
                <div class="col-lg-7">
                    <div class="card card-premium shadow-lg h-100 border-0">
                        <div class="card-header bg-dark text-white d-flex justify-content-between align-items-center py-4">
                            <h5 class="mb-0 fw-bold"><i class="fas fa-users-gear me-2 text-primary"></i>Identity Registry</h5>
                            <span class="badge bg-primary px-3 py-1 rounded-pill">Encrypted Stream</span>
                        </div>
                        <div class="card-body p-0">
                            <div class="table-responsive">
                                <asp:GridView ID="gvUsers" runat="server" AutoGenerateColumns="False" 
                                    CssClass="table table-premium mb-0" 
                                    OnSelectedIndexChanged="gvUsers_SelectedIndexChanged" 
                                    DataKeyNames="USER_ID" 
                                    GridLines="None">
                                    <Columns>
                                        <asp:CommandField ShowSelectButton="True" SelectText="<i class='fas fa-pen-nib'></i>" ControlStyle-CssClass="btn btn-sm btn-outline-primary px-3 rounded-pill" />
                                        <asp:BoundField DataField="USER_ID" HeaderText="ID" ItemStyle-Font-Bold="true" />
                                        <asp:TemplateField HeaderText="Operator">
                                            <ItemTemplate>
                                                <div class="d-flex flex-column">
                                                    <span class="text-gradient-primary fw-bold"><%# Eval("USER_NAME") %></span>
                                                    <small class="text-muted"><%# Eval("USER_ID") %></small>
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="USER_EMAIL" HeaderText="Email" />
                                        <asp:TemplateField HeaderText="Joined">
                                            <ItemTemplate>
                                                <span class="text-muted small"><%# Eval("REGISTERED_DATE", "{0:MMM dd, yyyy}") %></span>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Status">
                                            <ItemTemplate>
                                                <span class='<%# "badge rounded-pill px-3 py-2 " + (Eval("USER_STATUS").ToString() == "Active" ? "bg-success shadow-sm" : "bg-dark border-glass text-muted") %>'>
                                                    <%# Eval("USER_STATUS") %>
                                                </span>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="USER_STATUS" HeaderText="S" HeaderStyle-CssClass="d-none" ItemStyle-CssClass="d-none" />
                                    </Columns>
                                    <HeaderStyle CssClass="text-muted text-uppercase small bg-transparent" />
                                    <EmptyDataTemplate>
                                        <div class="p-5 text-center fade-in">
                                            <i class="fas fa-user-secret fa-5x mb-4 text-muted opacity-25"></i>
                                            <h4 class="text-white">Registry Integrity Void</h4>
                                            <p class="text-muted">No system operators have been established in the identity database.</p>
                                        </div>
                                    </EmptyDataTemplate>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>