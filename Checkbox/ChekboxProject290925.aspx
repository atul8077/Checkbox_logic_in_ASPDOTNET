<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ChekboxProject290925.aspx.cs" Inherits="Checkbox.ChekboxProject290925" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Student Details Form</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <center>
                <table>
                    <%-- Student Name input: TextBox for entering student name --%> 
                    <tr>
                        <td>Student Name</td>
                        <td>
                            <asp:TextBox ID="Name" runat="server"></asp:TextBox>
                        </td>
                    </tr>
                    
                    <%-- Student Gender selection: RadioButtonList for choosing gender with horizontal layout --%>
                    <tr>
                        <td>Student Gender</td>
                        <td>
                            <asp:RadioButtonList ID="Gen" runat="server" RepeatDirection="Horizontal"></asp:RadioButtonList>
                        </td>
                    </tr>
                    
                    <%-- Student Hobbies selection: CheckBoxList for multi-select hobbies with horizontal layout --%>
                    <tr>
                        <td>Student Hobbies</td>
                        <td>
                            <asp:CheckBoxList ID="Hob" runat="server" RepeatDirection="Horizontal"></asp:CheckBoxList>
                        </td>
                    </tr>
                    
                    <%-- Save Button: Triggers server side event to save or update data --%>
                    <tr>
                        <td></td>
                        <td>
                            <asp:Button ID="btn" runat="server" Text="Save" OnClick="btn_Click" />
                        </td>
                    </tr>
                </table>
                
                <%-- GridView to display data from database --%>
                <%-- AutoGenerateColumns set to false to define custom columns manually --%> 
                <%-- OnRowCommand used to handle Edit/Delete button commands by empid --%>
                <asp:GridView ID="grd" runat="server" AutoGenerateColumns="false" OnRowCommand="grd_RowCommand">
                    <Columns>
                        <%-- Student ID column showing empid from data source --%>
                        <asp:TemplateField HeaderText="STD ID">
                            <ItemTemplate>
                                <%# Eval("empid") %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        
                        <%-- Student Name column showing empname from data source --%>
                        <asp:TemplateField HeaderText="STD Name">
                            <ItemTemplate>
                                <%# Eval("empname") %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        
                        <%-- Student Gender column showing gender name (assuming 'grndername' is gender text) --%>
                        <asp:TemplateField HeaderText="STD gender">
                            <ItemTemplate>
                                <%# Eval("grndername") %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        
                        <%-- Student Hobbies column showing comma separated hobbies string --%>
                        <asp:TemplateField HeaderText="STD checkbox">
                            <ItemTemplate>
                                <%# Eval("emphobbies") %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        
                        <%-- Delete Button for each row with CommandName 'A' and empid as CommandArgument --%>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Button ID="dt" runat="server" Text="Delete" CommandName="A" CommandArgument='<%# Eval("empid") %>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                        
                        <%-- Edit Button for each row with CommandName 'B' and empid as CommandArgument --%>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Button ID="et" runat="server" Text="Edit" CommandName="B" CommandArgument='<%# Eval("empid") %>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </center>
        </div>
    </form>
</body>
</html>
