<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Holiday.aspx.cs" Inherits="Princess_Poudel_23050280.Holiday" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Holiday Management | KumariCinemas</title>
    <!-- Font Awesome -->
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.0.0/css/all.min.css" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="styles.css" rel="stylesheet" />
    <style>
        .page-header {
            background: linear-gradient(135deg, rgba(234, 179, 8, 0.1), rgba(251, 191, 36, 0.1));
            padding: 2.5rem;
            border-radius: 20px;
            margin-bottom: 2.5rem;
            border: 1px solid var(--border);
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container py-5 fade-in">
            <!-- Global Navigation Pills -->
            <div class="d-flex justify-content-center mb-5">
                <nav class="nav nav-pills p-2 bg-card rounded-pill border border-dark shadow">
                    <a class="nav-link" href="Dashboard.aspx"><i class="fas fa-home me-2"></i>Dashboard</a>
                    <a class="nav-link" href="Price_Rule.aspx">Pricing Rules</a>
                    <a class="nav-link" href="Release_Week.aspx">Release weeks</a>
                    <a class="nav-link active" href="Holiday.aspx">Holidays</a>
                    <a class="nav-link" href="User.aspx">Users</a>
                </nav>
            </div>

            <div class="page-header text-center">
                <h1 class="display-5 fw-bold text-gradient mb-2"><i class="fas fa-umbrella-beach me-3 text-warning"></i>Fiscal Calendar & Holidays</h1>
                <p class="text-muted lead">Define seasonal peaks and operational pauses for dynamic tariff adjustments</p>
            </div>

            <div class="row justify-content-center mb-4">
                <div class="col-12">
                   <asp:Label ID="lblMessage" runat="server" CssClass="alert d-block" Visible="false"></asp:Label>
                </div>
            </div>

            <div class="row g-5">
                <!-- Data Entry Sidebar -->
                <div class="col-lg-5">
                    <div class="card shadow-lg h-100">
                        <div class="card-header bg-warning py-3">
                            <h4 class="mb-0 text-dark fw-bold"><i class="fas fa-calendar-star me-2"></i>Event Definition</h4>
                        </div>
                        <div class="card-body p-4 p-xl-5">
                            <div class="mb-4">
                                <label class="form-label">Holiday Identifier (ID)</label>
                                <div class="input-group">
                                    <span class="input-group-text bg-dark border-secondary text-warning"><i class="fas fa-hashtag"></i></span>
                                    <asp:TextBox ID="txtHolidayID" runat="server" CssClass="form-control" placeholder="e.g. HLE01" />
                                </div>
                                <asp:RequiredFieldValidator ID="rfvHolidayID" runat="server" ControlToValidate="txtHolidayID" ErrorMessage="Holiday ID is required" ForeColor="#f43f5e" ValidationGroup="HolidayGroup" Display="Dynamic" />
                            </div>
                            
                            <div class="mb-4">
                                <label class="form-label">Holiday Milestone Name</label>
                                <div class="input-group">
                                    <span class="input-group-text bg-dark border-secondary text-warning"><i class="fas fa-font"></i></span>
                                    <asp:TextBox ID="txtHolidayName" runat="server" CssClass="form-control" placeholder="e.g. New Year Special" />
                                </div>
                                <asp:RequiredFieldValidator ID="rfvHolidayName" runat="server" ControlToValidate="txtHolidayName" ErrorMessage="Name is required" ForeColor="#f43f5e" ValidationGroup="HolidayGroup" Display="Dynamic" />
                            </div>

                            <div class="mb-5">
                                <label class="form-label">Event Date</label>
                                <div class="input-group">
                                    <span class="input-group-text bg-dark border-secondary text-warning"><i class="fas fa-calendar-day"></i></span>
                                <label class="form-label small fw-bold">Temporal Anchor (Date)</label>
                                <div class="input-group">
                                    <span class="input-group-text bg-transparent text-muted border-glass"><i class="fas fa-calendar-day"></i></span>
                                    <asp:TextBox ID="txtHolidayDate" runat="server" CssClass="form-control" TextMode="Date" />
                                </div>
                                <asp:RequiredFieldValidator ID="rfvHolidayDate" runat="server" ControlToValidate="txtHolidayDate" ErrorMessage="Date is required" ForeColor="#f43f5e" ValidationGroup="HolidayGroup" Display="Dynamic" />
                            </div>
                            
                            <div class="d-grid gap-3">
                                <asp:LinkButton ID="btnSave" runat="server" CssClass="btn btn-primary btn-glow py-3 fw-bold" OnClick="btnSave_Click" ValidationGroup="HolidayGroup">
                                    <i class="fas fa-plus-circle me-2"></i> Register Holiday
                                </asp:LinkButton>
                                <div class="row g-2">
                                    <div class="col-6">
                                        <asp:LinkButton ID="btnUpdate" runat="server" CssClass="btn btn-outline-primary py-3 w-100" OnClick="btnUpdate_Click" ValidationGroup="HolidayGroup">
                                            <i class="fas fa-sync-alt me-1"></i> Update
                                        </asp:LinkButton>
                                    </div>
                                    <div class="col-6">
                                        <asp:LinkButton ID="btnDelete" runat="server" CssClass="btn btn-outline-danger py-3 w-100" OnClick="btnDelete_Click" OnClientClick="return confirm('Note: Deleting this holiday may revert ticket prices to standard rates for this day. Continue?');">
                                            <i class="fas fa-trash-alt me-1"></i> Remove
                                        </asp:LinkButton>
                                    </div>
                                </div>
                                <asp:LinkButton ID="btnClear" runat="server" CssClass="btn btn-outline-secondary py-3 w-100" OnClick="btnClear_Click" CausesValidation="false">
                                    <i class="fas fa-eraser me-2"></i> Clear Registry
                                </asp:LinkButton>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="col-lg-7">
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