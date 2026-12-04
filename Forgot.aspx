<%@ Page Title="" Language="C#" MasterPageFile="~/MainMaster.master" AutoEventWireup="true" CodeFile="Forgot.aspx.cs" Inherits="Forgot" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="assets/css/custom_styelsheet.css?v=1" rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <section class="section8 destinations" id="holiday-section">
        <div class="destinations-container ">

            <div class="wow-header text-center">
                <h2 class="wow-heading text-center">Forgot Password</h2>
            </div>

            <div class="login">
                <div class="text">

                    <div class="form-box">

                        <h2 class="form-title">Recover Password</h2>

                        <!-- User ID -->
                        <div class="form-group">
                            <label>User ID <span class="required">*</span></label>
                            <asp:TextBox ID="TxtUserID" runat="server" placeholder="Enter User ID" MaxLength="50"></asp:TextBox>
                        </div>

                        <!-- Mobile No -->
                        <div class="form-group">
                            <label>Registered Mobile No <span class="required">*</span></label>
                            <asp:TextBox ID="TxtMobileNo" runat="server" placeholder="Enter 10 digit Mobile No" MaxLength="10"
                                onkeypress="return event.charCode >= 48 && event.charCode <= 57"></asp:TextBox>
                        </div>

                        <asp:Button ID="BtnSubmit" runat="server" Text="Submit" class="login-btn" OnClick="BtnSubmit_Click" />

                        <p class="register-text">
                            Remember your password? <a href="Login.aspx">Login</a>
                        </p>

                    </div>

                </div>
            </div>

        </div>
    </section>

</asp:Content>
