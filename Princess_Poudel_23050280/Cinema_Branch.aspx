<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Cinema_Branch.aspx.cs" Inherits="Princess_Poudel_23050280.Cinema_Branch" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Branch Network | KumariCinemas</title>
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
                    <a class="nav-link report-pill-link text-muted" href="Location.aspx">Locations</a>
                    <a class="nav-link report-pill-link text-white bg-primary active shadow" href="Cinema_Branch.aspx">Branches</a>
                    <a class="nav-link report-pill-link text-muted" href="Hall.aspx">Halls</a>
                    <a class="nav-link report-pill-link text-muted" href="User.aspx">Users</a>
                </nav>
            </div>

            <div class="hero-section text-center mb-5">
                <h1 class="display-4 fw-bold text-gradient mb-2"><i class="fas fa-network-wired me-3 text-primary fa-beat-slow"></i>Theater Network Strategy</h1>
                <p class="text-muted lead mx-auto" style="max-width: 650px;">Manage global theater expansions, contact endpoints, and operational statuses across your cinematic infrastructure.</p>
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
                            <h4 class="mb-0 text-white"><i class="fas fa-building me-2"></i>Branch Profile</h4>
                        </div>
                        <div class="card-body p-4 p-xl-5">
                            <div class="mb-4">
                                <label class="form-label small text-primary fw-bold">Branch Identifier (ID)</label>
                                <div class="input-group">
                                    <span class="input-group-text bg-transparent text-muted border-glass"><i class="fas fa-hashtag"></i></span>
                                    <asp:TextBox ID="txtBranchID" runat="server" CssClass="form-control" placeholder="e.g. BR001" />
                                </div>
                                <asp:RequiredFieldValidator ID="rfvBranchID" runat="server" ControlToValidate="txtBranchID" ErrorMessage="Branch ID required" ForeColor="#f43f5e" ValidationGroup="BranchGroup" Display="Dynamic" CssClass="small" />
                            </div>

                            <div class="mb-4">
                                <label class="form-label small text-primary fw-bold">Theater Name</label>
                                <div class="input-group">
                                    <span class="input-group-text bg-transparent text-muted border-glass"><i class="fas fa-signature"></i></span>
                                    <asp:TextBox ID="txtBranchName" runat="server" CssClass="form-control" placeholder="e.g. Kumari Civil Mall" />
                                </div>
                                <asp:RequiredFieldValidator ID="rfvName" runat="server" ControlToValidate="txtBranchName" ErrorMessage="Branch Name required" ForeColor="#f43f5e" ValidationGroup="BranchGroup" Display="Dynamic" CssClass="small" />
                            </div>

                            <div class="row g-3 mb-4">
                                <div class="col-md-6">
                                    <label class="form-label small text-primary fw-bold">Contact Number</label>
                                    <asp:TextBox ID="txtContact" runat="server" CssClass="form-control" placeholder="98XXXXXXXX" />
                                </div>
                                <div class="col-md-6">
                                    <label class="form-label small text-primary fw-bold">Official Email</label>
                                    <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" placeholder="branch@kumari.com" TextMode="Email" />
                                </div>
                            </div>

                            <div class="mb-4">
                                <label class="form-label small text-primary fw-bold">Operational State</label>
                                <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-select">
                                    <asp:ListItem Text="Operational (Active)" Value="Active"></asp:ListItem>
                                    <asp:ListItem Text="Under Maintenance" Value="Maintenance"></asp:ListItem>
                                    <asp:ListItem Text="Closed / Inactive" Value="Inactive"></asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <div class="mb-5">
                                <label class="form-label small text-primary fw-bold">Geographic Anchor (Location)</label>
                                <asp:DropDownList ID="ddlLocation" runat="server" CssClass="form-select"></asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvLocation" runat="server" ControlToValidate="ddlLocation" InitialValue="" ErrorMessage="Location link required" ForeColor="#f43f5e" ValidationGroup="BranchGroup" Display="Dynamic" CssClass="small" />
                            </div>
                            
                            <div class="d-grid gap-3">
                                <asp:LinkButton ID="btnSave" runat="server" CssClass="btn btn-primary btn-glow py-3 fw-bold" OnClick="btnSave_Click" ValidationGroup="BranchGroup">
                                    <i class="fas fa-map-marker-alt me-2"></i> Establish Theater Site
                                </asp:LinkButton>
                                <div class="row g-2">
                                    <div class="col-6">
                                        <asp:LinkButton ID="btnUpdate" runat="server" CssClass="btn btn-info text-white py-3 w-100 fw-bold" OnClick="btnUpdate_Click" ValidationGroup="BranchGroup">
                                            Update
                                        </asp:LinkButton>
                                    </div>
                                    <div class="col-6">
                                        <asp:LinkButton ID="btnDelete" runat="server" CssClass="btn btn-danger py-3 w-100 fw-bold" OnClick="btnDelete_Click" OnClientClick="return confirm('Warning: Evoking this branch site will revoke its presence in the network. Proceed?');">
                                            Revoke
                                        </asp:LinkButton>
                                    </div>
                                </div>
                                <asp:LinkButton ID="btnClear" runat="server" CssClass="btn btn-outline-secondary py-3 w-100 border-glass" OnClick="btnClear_Click" CausesValidation="false">
                                    <i class="fas fa-eraser me-2"></i> Reset Registry
                                </asp:LinkButton>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="col-lg-7">
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="BRANCH_CONTACT" HeaderText="Contact" />
                                        <asp:TemplateField HeaderText="Status">
                                            <ItemTemplate>
                                                <span class='<%# "badge rounded-pill px-3 py-2 " + (Eval("BRANCH_STATUS").ToString() == "Active" ? "bg-success shadow-sm" : "bg-dark border-glass text-muted") %>'>
                                                    <%# Eval("BRANCH_STATUS") %>
                                                </span>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="LOCATION_LOCATION_ID" HeaderText="LocID" HeaderStyle-CssClass="d-none" ItemStyle-CssClass="d-none" />
                                    </Columns>
                                    <HeaderStyle CssClass="text-muted text-uppercase small bg-transparent" />
                                    <EmptyDataTemplate>
                                        <div class="p-5 text-center fade-in">
                                            <i class="fas fa-building-circle-slash fa-5x mb-4 text-muted opacity-25"></i>
                                            <h4 class="text-white">Network Directory Empty</h4>
                                            <p class="text-muted">No theater sites have been identified in the strategic registry.</p>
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