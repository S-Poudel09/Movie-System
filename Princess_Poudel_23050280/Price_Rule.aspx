<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Price_Rule.aspx.cs" Inherits="Princess_Poudel_23050280.Price_Rule" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Revenue Strategy | KumariCinemas</title>
    <!-- Font Awesome -->
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.0.0/css/all.min.css" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="styles.css" rel="stylesheet" />
    <style>
        .page-header {
            background: linear-gradient(135deg, rgba(99, 102, 241, 0.1), rgba(168, 85, 247, 0.1));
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
                    <a class="nav-link" href="Location.aspx">Locations</a>
                    <a class="nav-link" href="Cinema_Branch.aspx">Branches</a>
                    <a class="nav-link" href="Hall.aspx">Halls</a>
                    <a class="nav-link" href="Seat.aspx">Seats</a>
                    <a class="nav-link" href="Movie.aspx">Movies</a>
                    <a class="nav-link" href="Show.aspx">Shows</a>
                    <a class="nav-link" href="Holiday.aspx">Holidays</a>
                    <a class="nav-link active" href="Price_Rule.aspx">Price Rules</a>
                    <a class="nav-link" href="User.aspx">Users</a>
                </nav>
            </div>

            <div class="page-header text-center">
                <h1 class="display-5 fw-bold text-gradient mb-2"><i class="fas fa-scale-balanced me-3 text-primary"></i>Strategic Revenue Calibration</h1>
                <p class="text-muted lead">Establish complex pricing logic and weight parameters for dynamic ticket valuation</p>
            </div>

            <div class="row justify-content-center mb-4">
                <div class="col-12">
                   <asp:Label ID="lblMessage" runat="server" CssClass="alert d-block" Visible="false"></asp:Label>
                </div>
            </div>

            <div class="row g-5">
                <!-- Data Entry Sidebar -->
                <div class="col-lg-5">
                    <div class="card shadow-lg">
                        <div class="card-header bg-primary py-3">
                            <h4 class="mb-0 text-white"><i class="fas fa-calculator me-2"></i>Logic Blueprint</h4>
                        </div>
                        <div class="card-body p-4 p-xl-5">
                            <div class="mb-4">
                                <label class="form-label">Pricing Identifier (Rule ID)</label>
                                <div class="input-group">
                                    <span class="input-group-text bg-dark border-secondary text-primary"><i class="fas fa-robot"></i></span>
                                    <asp:TextBox ID="txtRuleID" runat="server" CssClass="form-control" placeholder="e.g. PR001" />
                                </div>
                                <asp:RequiredFieldValidator ID="rfvRuleID" runat="server" ControlToValidate="txtRuleID" ErrorMessage="Rule ID is required" ForeColor="#f43f5e" ValidationGroup="RuleGroup" Display="Dynamic" />
                            </div>
                            <div class="mb-4">
                                <label class="form-label">Strategy Designation</label>
                                <div class="input-group">
                                    <span class="input-group-text bg-dark border-secondary text-primary"><i class="fas fa-id-badge"></i></span>
                                    <asp:TextBox ID="txtRuleName" runat="server" CssClass="form-control" placeholder="e.g. Weekend Prime Factor" />
                                </div>
                                <asp:RequiredFieldValidator ID="rfvName" runat="server" ControlToValidate="txtRuleName" ErrorMessage="Designation is required" ForeColor="#f43f5e" ValidationGroup="RuleGroup" Display="Dynamic" />
                            </div>
                            <div class="mb-5">
                                <label class="form-label">Weighted Valuation (Multiplier)</label>
                                <div class="input-group">
                                    <span class="input-group-text bg-dark border-secondary text-primary"><i class="fas fa-percent"></i></span>
                                    <asp:TextBox ID="txtRuleValue" runat="server" CssClass="form-control" TextMode="Number" step="0.01" placeholder="e.g. 1.25" />
                                </div>
                                <small class="text-muted d-block mt-2">Calculated as: Base Price × Multiplier</small>
                                <asp:RequiredFieldValidator ID="rfvValue" runat="server" ControlToValidate="txtRuleValue" ErrorMessage="valuation is required" ForeColor="#f43f5e" ValidationGroup="RuleGroup" Display="Dynamic" />
                            </div>
                            
                            <div class="d-grid gap-3">
                                <asp:LinkButton ID="btnSave" runat="server" CssClass="btn btn-primary btn-glow py-3 fw-bold" OnClick="btnSave_Click" ValidationGroup="RuleGroup">
                                    <i class="fas fa-check-circle me-2"></i> Register Strategy
                                </asp:LinkButton>
                                <div class="row g-2">
                                    <div class="col-6">
                                        <asp:LinkButton ID="btnUpdate" runat="server" CssClass="btn btn-outline-primary py-3 w-100" OnClick="btnUpdate_Click" ValidationGroup="RuleGroup">
                                            <i class="fas fa-sync-alt me-1"></i> Update
                                        </asp:LinkButton>
                                    </div>
                                    <div class="col-6">
                                        <asp:LinkButton ID="btnDelete" runat="server" CssClass="btn btn-outline-danger py-3 w-100" OnClick="btnDelete_Click" OnClientClick="return confirm('Warning: Retiring a rule will revert pricing to baseline values for all affected schedules. Proceed?');">
                                            <i class="fas fa-trash-alt me-1"></i> Purge
                                        </asp:LinkButton>
                                    </div>
                                </div>
                                <asp:LinkButton ID="btnClear" runat="server" CssClass="btn btn-secondary py-3 w-100" OnClick="btnClear_Click" CausesValidation="false">
                                    <i class="fas fa-eraser me-2"></i> Reset Parameters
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