<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Location.aspx.cs" Inherits="Princess_Poudel_23050280.Location" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Geographic Locations | KumariCinemas</title>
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
                    <a class="nav-link report-pill-link text-white bg-primary active shadow" href="Location.aspx">Locations</a>
                    <a class="nav-link report-pill-link text-muted" href="Cinema_Branch.aspx">Branches</a>
                    <a class="nav-link report-pill-link text-muted" href="Hall.aspx">Halls</a>
                    <a class="nav-link report-pill-link text-muted" href="User.aspx">Users</a>
                </nav>
            </div>

            <div class="hero-section text-center mb-5">
                <h1 class="display-4 fw-bold text-gradient mb-2"><i class="fas fa-globe-americas me-3 text-success fa-spin-slow"></i>Geographic Locations</h1>
                <p class="text-muted lead mx-auto" style="max-width: 650px;">Architecting the geographic footprint of your cinema network by managing metropolitan hubs and localized theater districts.</p>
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
                        <div class="card-header bg-success py-4">
                            <h4 class="mb-0 text-white"><i class="fas fa-map-pin me-2"></i>Region Mapping</h4>
                        </div>
                        <div class="card-body p-4 p-xl-5">
                            <div class="mb-4">
                                <label class="form-label small text-primary fw-bold">Location Identifier (ID)</label>
                                <div class="input-group">
                                    <span class="input-group-text bg-transparent text-muted border-glass"><i class="fas fa-fingerprint"></i></span>
                                    <asp:TextBox ID="txtLocationID" runat="server" CssClass="form-control" placeholder="e.g. L001" />
                                </div>
                                <asp:RequiredFieldValidator ID="rfvLocationID" runat="server" ControlToValidate="txtLocationID" ErrorMessage="Location ID required" ForeColor="#f43f5e" ValidationGroup="LocGroup" Display="Dynamic" CssClass="small" />
                            </div>

                            <div class="mb-4">
                                <label class="form-label small text-primary fw-bold">City / Metropolitan Hub</label>
                                <div class="input-group">
                                    <span class="input-group-text bg-transparent text-muted border-glass"><i class="fas fa-city"></i></span>
                                    <asp:TextBox ID="txtCity" runat="server" CssClass="form-control" placeholder="e.g. Kathmandu" />
                                </div>
                                <asp:RequiredFieldValidator ID="rfvCity" runat="server" ControlToValidate="txtCity" ErrorMessage="City required" ForeColor="#f43f5e" ValidationGroup="LocGroup" Display="Dynamic" CssClass="small" />
                            </div>

                            <div class="mb-5">
                                <label class="form-label small text-primary fw-bold">Area / District Name</label>
                                <div class="input-group">
                                    <span class="input-group-text bg-transparent text-muted border-glass"><i class="fas fa-map-marked-alt"></i></span>
                                    <asp:TextBox ID="txtAreaName" runat="server" CssClass="form-control" placeholder="e.g. New Baneshwor" />
                                </div>
                                <asp:RequiredFieldValidator ID="rfvArea" runat="server" ControlToValidate="txtAreaName" ErrorMessage="Area name required" ForeColor="#f43f5e" ValidationGroup="LocGroup" Display="Dynamic" CssClass="small" />
                            </div>

                            <div class="mb-4">
                                <label class="form-label small text-primary fw-bold">Address Line / Street</label>
                                <asp:TextBox ID="txtAddressLine" runat="server" CssClass="form-control" placeholder="e.g. 123 Cineplex Way" />
                            </div>

                            <div class="mb-5">
                                <label class="form-label small text-primary fw-bold">Local Landmark</label>
                                <asp:TextBox ID="txtLandmark" runat="server" CssClass="form-control" placeholder="e.g. Opposite Central Park" />
                            </div>
                            
                            <div class="d-grid gap-3">
                                <asp:LinkButton ID="btnSave" runat="server" CssClass="btn btn-success btn-glow py-3 fw-bold" OnClick="btnSave_Click" ValidationGroup="LocGroup">
                                    <i class="fas fa-plus-circle me-2"></i> Register New Location
                                </asp:LinkButton>
                                <div class="row g-2">
                                    <div class="col-6">
                                        <asp:LinkButton ID="btnUpdate" runat="server" CssClass="btn btn-primary text-white py-3 w-100 fw-bold" OnClick="btnUpdate_Click" ValidationGroup="LocGroup">
                                            Update
                                        </asp:LinkButton>
                                    </div>
                                    <div class="col-6">
                                        <asp:LinkButton ID="btnDelete" runat="server" CssClass="btn btn-danger py-3 w-100 fw-bold" OnClick="btnDelete_Click" OnClientClick="return confirm('Warning: Removing this location may orphan associated branch records. Proceed?');">
                                            Remove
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

                <!-- Data Records Visualizer -->
                <div class="col-lg-7">
                                    </Columns>
                                    <HeaderStyle CssClass="text-muted text-uppercase small bg-transparent" />
                                    <EmptyDataTemplate>
                                        <div class="p-5 text-center fade-in">
                                            <i class="fas fa-map-location fa-5x mb-4 text-muted opacity-25"></i>
                                            <h4 class="text-white">Location Registry Void</h4>
                                            <p class="text-muted">No metropolitan hubs have been established in the network directory.</p>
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