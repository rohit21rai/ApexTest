<%@ Page Language="C#" Inherits="System.Web.Mvc.ViewPage<MvcTestApplication.Models.Employee>" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Create Employee</title>
</head>
<body>
    <div>
        <h2>Create New Employee</h2>

        <% using (Html.BeginForm()) { %>
            <div class="form-group">
                <label for="Name">Name</label>
                <input type="text" name="Name" value="<%= Model.Name %>" class="form-control" />
            </div>

            <div class="form-group">
                <label for="Email">Email</label>
                <input type="text" name="Email" value="<%= Model.Email %>" class="form-control" />
            </div>

            <div class="form-group">
                <label for="Department">Department</label>
                <input type="text" name="Department" value="<%= Model.Department %>" class="form-control" />
            </div>

            <div class="form-group">
                <label for="Salary">Salary</label>
                <input type="text" name="Salary" value="<%= Model.Salary %>" class="form-control" />
            </div>

            <button type="submit" class="btn btn-success">Create Employee</button>
        <% } %>

        <br />
        <%= Html.ActionLink("Back to List", "Index") %>
    </div>
</body>
</html>
