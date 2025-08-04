<%@ Page 
    Title="Login - Cartier Academy"
    MasterPageFile="~/MasterPages/Site.master"
    Language="C#" 
    AutoEventWireup="true" 
    CodeBehind="Login.aspx.cs"
    Inherits="CartierAcademy.WebForms.Pages.Login"
    UnobtrusiveValidationMode="None" %>

<asp:Content 
    ID="ContentLogin" 
    ContentPlaceHolderID="MainContent" 
    runat="server">

<section class="page-section">
    <div class="main-container">
        <div class="login-container" style="max-width: 450px; margin: 0 auto;">
            <!-- Login Header -->
            <div class="login-header" style="text-align: center; margin-bottom: var(--space-2xl);">
                <div class="login-icon" style="font-size: 3rem; margin-bottom: var(--space-m);">🔐</div>
                <h2 style="margin-bottom: var(--space-s);">Welcome Back!</h2>
                <p style="color: var(--neutral-600);">Sign in to continue your learning journey</p>
            </div>

            <!-- Validation Summary -->
            <asp:ValidationSummary runat="server" CssClass="validation-summary" />

            <!-- Login Form -->
            <div class="login-form">
                <!-- Email Field -->
                <div class="form-group">
                    <asp:Label runat="server" AssociatedControlID="txtEmail" Text="Email Address" />
                    <div class="input-wrapper" style="position: relative;">
                        <span class="input-icon" style="position: absolute; left: 1rem; top: 50%; transform: translateY(-50%); color: var(--neutral-600);">📧</span>
                        <asp:TextBox runat="server" ID="txtEmail" 
                            CssClass="form-control" 
                            placeholder="Enter your email"
                            style="padding-left: 3rem;" />
                    </div>
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtEmail"
                        ErrorMessage="Email is required." Display="Dynamic" CssClass="text-danger" />
                </div>

                <!-- Password Field -->
                <div class="form-group">
                    <asp:Label runat="server" AssociatedControlID="txtPassword" Text="Password" />
                    <div class="input-wrapper" style="position: relative;">
                        <span class="input-icon" style="position: absolute; left: 1rem; top: 50%; transform: translateY(-50%); color: var(--neutral-600);">🔒</span>
                        <asp:TextBox runat="server" ID="txtPassword" 
                            TextMode="Password" 
                            CssClass="form-control" 
                            placeholder="Enter your password"
                            style="padding-left: 3rem;" />
                    </div>
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtPassword"
                        ErrorMessage="Password is required." Display="Dynamic" CssClass="text-danger" />
                </div>

                <!-- Remember Me & Forgot Password -->
                <div class="form-options" style="display: flex; justify-content: space-between; align-items: center; margin-bottom: var(--space-l);">
                    <div class="remember-me">
                        <asp:CheckBox runat="server" ID="chkRememberMe" Text=" Remember me" />
                    </div>
                    <asp:HyperLink runat="server" NavigateUrl="~/Pages/ForgotPassword.aspx" 
                        style="color: var(--secondary-color); text-decoration: none; font-size: 0.875rem;">
                        Forgot password?
                    </asp:HyperLink>
                </div>

                <!-- Error Message -->
                <asp:Label runat="server" ID="lblMessage" CssClass="text-danger" style="display: block; text-align: center; margin-bottom: var(--space-m);" />

                <!-- Login Button -->
                <asp:Button runat="server" ID="btnLogin" 
                    Text="Sign In" 
                    OnClick="btnLogin_Click" 
                    CssClass="btn btn-primary" 
                    style="width: 100%; font-size: 1.125rem; padding: var(--space-m);" />

                <!-- Divider -->
                <div class="divider" style="text-align: center; margin: var(--space-xl) 0; position: relative;">
                    <span style="background: white; padding: 0 var(--space-m); color: var(--neutral-600); position: relative; z-index: 1;">
                        New to Cartier Academy?
                    </span>
                    <hr style="position: absolute; top: 50%; left: 0; right: 0; margin: 0; border-color: var(--neutral-200); z-index: 0;" />
                </div>

                <!-- Register Link -->
                <div style="text-align: center;">
                    <asp:HyperLink runat="server" 
                        NavigateUrl="~/Pages/Register.aspx" 
                        CssClass="btn btn-secondary" 
                        style="width: 100%;">
                        Create an Account
                    </asp:HyperLink>
                </div>

                <!-- Instructor Link -->
                <div style="text-align: center; margin-top: var(--space-m);">
                    <p style="color: var(--neutral-600); font-size: 0.875rem;">
                        Are you an instructor? 
                        <asp:HyperLink runat="server" NavigateUrl="~/Pages/ApplyInstructor.aspx" 
                            style="color: var(--secondary-color); text-decoration: none; font-weight: 500;">
                            Apply here
                        </asp:HyperLink>
                    </p>
                </div>
            </div>
        </div>
    </div>
</section>

<!-- Additional Page Styles -->
<style>
    /* Login page specific enhancements */
    .page-section {
        background: linear-gradient(to bottom, var(--neutral-50), white);
        min-height: calc(100vh - 200px);
        display: flex;
        align-items: center;
    }
    
    .login-container {
        animation: fadeInUp 0.6s ease;
    }
    
    .input-wrapper {
        position: relative;
    }
    
    .form-control {
        transition: all 0.3s ease;
    }
    
    .form-control:focus {
        transform: translateY(-2px);
    }
    
    .remember-me input[type="checkbox"] {
        margin-right: 0.5rem;
    }
    
    /* Hover effects */
    .btn:hover {
        transform: translateY(-2px);
    }
    
    /* Mobile responsiveness */
    @media (max-width: 480px) {
        .login-container {
            padding: var(--space-l);
        }
        
        .form-options {
            flex-direction: column;
            gap: var(--space-s);
            align-items: flex-start !important;
        }
    }
</style>

</asp:Content>