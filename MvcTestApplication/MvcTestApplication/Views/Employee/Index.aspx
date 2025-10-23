<%@ Page Language="C#" Inherits="System.Web.Mvc.ViewPage<IEnumerable<MvcTestApplication.Models.Employee>>" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Index</title>
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap@4.0.0/dist/css/bootstrap.min.css" integrity="sha384-Gn5384xqQ1aoWXA+058RXPxPg6fy4IWvTNh0E263XmFcJlSAwiGgFAW/dAiS6JXm" crossorigin="anonymous">
</head>
<body>
    <div>
        <h2>Employee Details</h2>

        <table class="table table-bordered">
            <thead>
                <tr>
                    <th>EmpID</th>
                    <th>Name</th>
                    <th>Email</th>
                    <th>Department</th>
                    <th>Salary</th>
                    <th>Actions</th>
                </tr>
            </thead>

            <tbody>
                <% foreach (var employee in Model) { %>
                    <tr>
                        <td><%= employee.EmpID %></td>
                        <td><%= employee.Name %></td>
                        <td><%= employee.Email %></td>
                        <td><%= employee.Department %></td>
                        <td><%= employee.Salary %></td>
                        <td>
                            <%= Html.ActionLink("Edit", "Edit", new { id = employee.EmpID }) %> |
                            <%= Html.ActionLink("Details", "Details", new { id = employee.EmpID }) %> |
                            <% using (Html.BeginForm("Delete", "Employee", new { id = employee.EmpID }, FormMethod.Post)) { %>
                                <%= Html.AntiForgeryToken() %>
                                <button type="submit" class="btn btn-danger" onclick="return confirm('Are you sure you want to delete this employee?');">Delete</button>
                            <% } %>
                        </td>
                    </tr>
                <% } %>
            </tbody>
        </table>
    </div>
</body>
</html>