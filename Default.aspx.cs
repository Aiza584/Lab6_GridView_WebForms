using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class _Default : Page
{
    private string ConnectionString
    {
        get
        {
            var cs = ConfigurationManager.ConnectionStrings["CollegeDataConnection"];
            if (cs == null || string.IsNullOrWhiteSpace(cs.ConnectionString))
            {
                throw new InvalidOperationException("CollegeDataConnection connection string is missing in Web.config.");
            }
            return cs.ConnectionString;
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindGrid();
        }
    }

    private void BindGrid()
    {
        GridView1.DataSource = SqlDataSource1;
        GridView1.DataBind();
    }

    protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
    {
        GridView1.EditIndex = e.NewEditIndex;
        BindGrid();
        Label8.Text = string.Empty;
        GridView1.EditRowStyle.BackColor = Color.Orange;
    }

    protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        GridView1.EditIndex = -1;
        BindGrid();
        Label8.Text = string.Empty;
    }

    protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        Label rollnoLabel = GridView1.Rows[e.RowIndex].FindControl("Label7") as Label;
        TextBox snameBox = GridView1.Rows[e.RowIndex].FindControl("TextBox1") as TextBox;
        TextBox fatherBox = GridView1.Rows[e.RowIndex].FindControl("TextBox2") as TextBox;
        TextBox motherBox = GridView1.Rows[e.RowIndex].FindControl("TextBox3") as TextBox;

        if (rollnoLabel == null || snameBox == null || fatherBox == null || motherBox == null)
        {
            return;
        }

        int rollno;
        if (!int.TryParse(rollnoLabel.Text.Trim(), out rollno))
        {
            Label8.Text = "Invalid Roll Number.";
            return;
        }

        using (SqlConnection con = new SqlConnection(ConnectionString))
        using (SqlCommand cmd = new SqlCommand(
            "UPDATE [StudentData] SET sname = @sname, fathername = @fathername, mothername = @mothername WHERE rollno = @rollno", con))
        {
            cmd.Parameters.Add("@sname", SqlDbType.NVarChar, 100).Value = snameBox.Text.Trim();
            cmd.Parameters.Add("@fathername", SqlDbType.NVarChar, 100).Value = fatherBox.Text.Trim();
            cmd.Parameters.Add("@mothername", SqlDbType.NVarChar, 100).Value = motherBox.Text.Trim();
            cmd.Parameters.Add("@rollno", SqlDbType.Int).Value = rollno;

            con.Open();
            cmd.ExecuteNonQuery();
        }

        Label8.Text = "Row Data Has Been Updated Successfully";
        GridView1.EditIndex = -1;
        SqlDataSource1.DataBind();
        BindGrid();
    }

    protected void LinkButton5_Click(object sender, EventArgs e)
    {
        if (GridView1.FooterRow == null)
        {
            return;
        }

        TextBox rollnoBox = GridView1.FooterRow.FindControl("TextBox4") as TextBox;
        TextBox snameBox = GridView1.FooterRow.FindControl("TextBox5") as TextBox;
        TextBox fatherBox = GridView1.FooterRow.FindControl("TextBox6") as TextBox;
        TextBox motherBox = GridView1.FooterRow.FindControl("TextBox7") as TextBox;

        if (rollnoBox == null || snameBox == null || fatherBox == null || motherBox == null)
        {
            return;
        }

        int rollno;
        if (!int.TryParse(rollnoBox.Text.Trim(), out rollno))
        {
            Label8.Text = "Please enter a valid numeric Roll Number.";
            return;
        }

        using (SqlConnection con = new SqlConnection(ConnectionString))
        using (SqlCommand cmd = new SqlCommand(
            "INSERT INTO [StudentData] (rollno, sname, fathername, mothername) VALUES (@rollno, @sname, @fathername, @mothername)", con))
        {
            cmd.Parameters.Add("@rollno", SqlDbType.Int).Value = rollno;
            cmd.Parameters.Add("@sname", SqlDbType.NVarChar, 100).Value = snameBox.Text.Trim();
            cmd.Parameters.Add("@fathername", SqlDbType.NVarChar, 100).Value = fatherBox.Text.Trim();
            cmd.Parameters.Add("@mothername", SqlDbType.NVarChar, 100).Value = motherBox.Text.Trim();

            con.Open();
            cmd.ExecuteNonQuery();
        }

        Label8.Text = "New Row Inserted Successfully";
        SqlDataSource1.DataBind();
        BindGrid();
    }

    protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        Label rollnoLabel = GridView1.Rows[e.RowIndex].FindControl("Label3") as Label;
        int rollno = 0;
        if (rollnoLabel == null || !int.TryParse(rollnoLabel.Text.Trim(), out rollno))
        {
            return;
        }

        using (SqlConnection con = new SqlConnection(ConnectionString))
        using (SqlCommand cmd = new SqlCommand("DELETE FROM [StudentData] WHERE rollno = @rollno", con))
        {
            cmd.Parameters.Add("@rollno", SqlDbType.Int).Value = rollno;
            con.Open();
            cmd.ExecuteNonQuery();
        }

        Label8.Text = "Row Data Has Been Deleted Successfully";
        GridView1.EditIndex = -1;
        SqlDataSource1.DataBind();
        BindGrid();
    }
}
