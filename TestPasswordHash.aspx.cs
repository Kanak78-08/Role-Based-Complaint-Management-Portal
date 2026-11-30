using System;
using System.Data.SqlClient;
using System.Configuration;
using System.Text;
using System.Web.UI;
using ComplaintManagement;

namespace ComplaintManagement
{
    public partial class TestPasswordHash : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            StringBuilder results = new StringBuilder();
            
            results.Append("<h3>Password Hashing Test Results</h3>");
            
            // Test 1: Generate hash in C#
            // Test both passwords
            string testPassword1 = "110316";
            string testPassword2 = "111111";
            string csharpHash1 = SecurityHelper.HashPassword(testPassword1);
            string csharpHash2 = SecurityHelper.HashPassword(testPassword2);
            
            results.Append("<div class='result'>");
            results.Append("<strong>Test 1: C# Hash Generation</strong><br/>");
            results.Append($"Password: {testPassword1}<br/>");
            results.Append($"C# Hash: {csharpHash1}<br/>");
            results.Append($"Hash Length: {csharpHash1.Length}<br/>");
            results.Append("<br/>");
            results.Append($"Password: {testPassword2}<br/>");
            results.Append($"C# Hash: {csharpHash2}<br/>");
            results.Append($"Hash Length: {csharpHash2.Length}<br/>");
            results.Append("</div>");
            
            // Test 2: Verify the hash
            bool verifyResult1 = SecurityHelper.VerifyPassword(testPassword1, csharpHash1);
            bool verifyResult2 = SecurityHelper.VerifyPassword(testPassword2, csharpHash2);
            results.Append("<div class='result " + (verifyResult1 && verifyResult2 ? "success" : "error") + "'>");
            results.Append("<strong>Test 2: C# Hash Verification</strong><br/>");
            results.Append($"Password '{testPassword1}' verification: {(verifyResult1 ? "✓ SUCCESS" : "✗ FAILED")}<br/>");
            results.Append($"Password '{testPassword2}' verification: {(verifyResult2 ? "✓ SUCCESS" : "✗ FAILED")}<br/>");
            results.Append("</div>");
            
            // Test 3: Check database
            string connectionString = ConfigurationManager.ConnectionStrings["ComplaintDBConnection"].ConnectionString;
            results.Append("<div class='result'>");
            results.Append("<strong>Test 3: Database Check</strong><br/>");
            
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    
                    // Check if user exists
                    string query = "SELECT EmployeeId, Username, Password, LEN(Password) AS HashLength FROM Users WHERE EmployeeId = '123456'";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string dbEmployeeId = reader["EmployeeId"]?.ToString() ?? "";
                                string dbUsername = reader["Username"]?.ToString() ?? "";
                                string dbPassword = reader["Password"]?.ToString() ?? "";
                                int hashLength = reader["HashLength"] != DBNull.Value ? Convert.ToInt32(reader["HashLength"]) : 0;
                                
                                results.Append($"Employee ID: {dbEmployeeId}<br/>");
                                results.Append($"Username: {dbUsername}<br/>");
                                results.Append($"Password Hash Length: {hashLength}<br/>");
                                results.Append($"Password Hash (first 50 chars): {dbPassword.Substring(0, Math.Min(50, dbPassword.Length))}...<br/>");
                                
                                // Test verification
                                if (!string.IsNullOrEmpty(dbPassword))
                                {
                                    bool dbVerify = SecurityHelper.VerifyPassword("110316", dbPassword);
                                    results.Append($"<br/><strong>Verification Test:</strong><br/>");
                                    results.Append($"Password '110316' vs Database Hash: {(dbVerify ? "✓ MATCH" : "✗ NO MATCH")}<br/>");
                                    
                                    if (!dbVerify)
                                    {
                                        results.Append("<br/><strong style='color:red;'>⚠️ PASSWORD MISMATCH!</strong><br/>");
                                        results.Append("The password in the database does not match '110316'.<br/>");
                                        results.Append("You need to update the password in the database.<br/>");
                                    }
                                }
                                else
                                {
                                    results.Append("<br/><strong style='color:red;'>⚠️ NO PASSWORD IN DATABASE!</strong><br/>");
                                }
                            }
                            else
                            {
                                results.Append("<strong style='color:red;'>✗ User with Employee ID '123456' not found!</strong><br/>");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                results.Append($"<strong style='color:red;'>Error:</strong> {ex.Message}<br/>");
                results.Append($"Stack Trace: {ex.StackTrace}<br/>");
            }
            
            results.Append("</div>");
            
            // Test 4: Generate new hash and show update command
            string newHash1 = SecurityHelper.HashPassword("110316");
            string newHash2 = SecurityHelper.HashPassword("111111");
            results.Append("<div class='result'>");
            results.Append("<strong>Test 4: SQL Update Commands</strong><br/>");
            results.Append("Copy and run these SQL commands to update passwords:<br/>");
            results.Append($"<code style='background:#fff;padding:5px;display:block;margin:5px 0;'>");
            results.Append($"-- Employee ID 123456 (Password: 110316)<br/>");
            results.Append($"UPDATE dbo.Users SET Password = '{newHash1}' WHERE EmployeeId = '123456';");
            results.Append("</code>");
            results.Append($"<code style='background:#fff;padding:5px;display:block;margin:5px 0;'>");
            results.Append($"-- Employee ID 654321 (Password: 111111)<br/>");
            results.Append($"UPDATE dbo.Users SET Password = '{newHash2}' WHERE EmployeeId = '654321';");
            results.Append("</code>");
            results.Append("</div>");
            
            lblResults.Text = results.ToString();
        }
    }
}

