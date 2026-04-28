<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="adonet_login.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <tr>
                <td>
                    <td><asp:Label ID="lblusername" runat="server" Text="username:"></asp:Label></td>
                </td>
                <td><asp:TextBox ID="txtusername" runat="server"></asp:TextBox></td>
                <td><asp:RequiredFieldValidator ID="rfvusername" runat="server" ForeColor="Red" ControlToValidate="txtusername" ErrorMessage="enter valid username"></asp:RequiredFieldValidator></td>
            </tr>
            <br />
            <tr>                
                <td>
                    <td><asp:Label ID="lblpassword" runat="server" Text="password:"></asp:Label></td>
                </td>
                <td><asp:TextBox ID="txtpassword" runat="server" ></asp:TextBox></td>
                <td><asp:RequiredFieldValidator ID="rfvpassword" runat="server" ForeColor="Red" ControlToValidate="txtpassword" ErrorMessage="enter valid password"></asp:RequiredFieldValidator></td>
           <br />
                </tr>
            <td></td>
             <td>
 <asp:Button ID="btnsubmit" runat="server" Text="submit" OnClick="btn_submit_Click" />
            
            </td>                          
        </tr>
            <br />
            <br />
            <tr>
                <td><asp:Button ID="btndelete" runat="server" Text="delete" OnClick="btndelete_Click" /></td><br />
            </tr>
            <br />
            <asp:Button ID="btnupdate" runat="server" Text="update" OnClick="btnupdate_Click" /><br />
            <br />
            <tr>
                <td><asp:TextBox ID="txtsearch" runat="server"  placeholder="search username" OnTextChanged="txtsearch_TextChanged"></asp:TextBox></td><br /><br />
                <td>
                    <asp:Button ID="btnsearch" runat="server" Text="search" OnClick="btnselect_Click"  />
                </td>
            </tr>
            
            <br /><br />

            
            <asp:GridView ID="grdData" runat="server" AutoGenerateColumns="false" DataKeyNames="id" PageSize="5" AllowPaging="true"
                OnPageIndexChanging="grdData_pageindexchanging" OnRowEditing="grdData_rowediting" OnRowCancelingEdit="grdData_rowcancelingedit" OnRowDeleting="grdData_rowdeleting" OnRowUpdating="grdData_rowupdating" OnSelectedIndexChanged="grdData_SelectedIndexChanged">
                <Columns>
                    <asp:TemplateField HeaderText="username">
                        <ItemTemplate>
                            <asp:Label ID="lblusername" runat="server" Text='<%# Bind("username") %>'></asp:Label>

                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txtusername" runat="server" Text='<%# Bind("username") %>'></asp:TextBox>
                        </EditItemTemplate>
                        
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="password">
                        <ItemTemplate>
                            <asp:Label ID="lblpassword" runat="server" Text='<%# Bind("password") %>'></asp:Label>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txtpassword" runat="server" Text='<%# Bind("password") %>'></asp:TextBox>
                        </EditItemTemplate>
                        
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Actions">
                        <ItemTemplate>
                            <asp:Button ID="btnEdit" runat="server" Text="Edit" CommandName="Edit" />
                            <asp:Button ID="btnDelete" runat="server" Text="Delete" CommandName="Delete" />
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:Button ID="btnUpdate" runat="server" Text="Update" CommandName="Update" />
                            <asp:Button ID="btnCancel" runat="server" Text="Cancel" CommandName="Cancel" />
                        </EditItemTemplate>
                    </asp:TemplateField>

                       
                </Columns>
            </asp:GridView>
          

        </div>
    </form>
</body>
</html>
