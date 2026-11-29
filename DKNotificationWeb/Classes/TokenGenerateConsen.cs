using System;
using System.Data;

namespace DKNotificationWeb.Classes
{
    internal class TokenGenerateConsen
    {
        internal int GetCustomerIdIfValid(string token, string password, int customerID = -1)
        {
            DataTable dt = SQLCrud.LoadDataIntoGridView(
                $"SELECT TOP 1 ID FROM CustomersConsensus WITH (NOLOCK) WHERE CustomerToken = '{token}' AND CustomerPassword = '{password}'", customerID);
            if (dt.Rows.Count > 0)
                return Convert.ToInt32(dt.Rows[0]["ID"]);
            return -1;
        }
    }
}