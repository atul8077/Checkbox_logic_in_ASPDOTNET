<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ChekboxProject290925.aspx.cs" Inherits="Checkbox.ChekboxProject290925" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <center>
                <table>

                    <tr>
                        <td>Student Name</td>
                        <td>
                            <asp:TextBox ID="Name" runat="server"> </asp:TextBox>
                        </td>
                    </tr>

                    <tr>
                        <td>Student Gender</td>
                        <td>
                            <asp:RadioButtonList ID="Gen" runat="server" RepeatDirection="Horizontal"></asp:RadioButtonList>
                        </td>
                    </tr>

                    <tr>
                        <td>Student Hobbies</td>
                        <td>
                            <asp:CheckBoxList ID="Hob" runat="server" RepeatDirection="Horizontal"></asp:CheckBoxList>
                        </td>
                    </tr>
                    <tr>
                        <td></td>
                        <td>
                            <asp:Button ID="btn" runat="server" Text="Save" OnClick="btn_Click" />
                        </td>
                    </tr>
                </table>

                <asp:GridView ID="grd" runat="server" AutoGenerateColumns="false" OnRowCommand="grd_RowCommand">

                    <Columns>
                        <asp:TemplateField HeaderText="STD ID">
                            <ItemTemplate>
                                <%#Eval("empid")%>
                            </ItemTemplate>
                        </asp:TemplateField>


                        <asp:TemplateField HeaderText="STD Name">
                            <ItemTemplate>
                                <%#Eval("empname")%>
                            </ItemTemplate>
                        </asp:TemplateField>


                        <asp:TemplateField HeaderText="STD gender">
                            <ItemTemplate>
                                <%# Eval("grndername") %>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="STD checkbox">
                            <ItemTemplate>
                                <%# Eval("emphobbies") %>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Button ID="dt" runat="server" Text="Delete" CommandName="A" CommandArgument='<%#Eval("empid")%>' />
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Button ID="et" runat="server" Text="Edit" CommandName="B" CommandArgument='<%#Eval("empid")%>' />
                            </ItemTemplate>
                        </asp:TemplateField>

                    </Columns>

                </asp:GridView>

            </center>

        </div>
    </form>
</body>
</html>
