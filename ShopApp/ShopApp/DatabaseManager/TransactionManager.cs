using System;
using System.Collections.Generic;
using System.Text;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;

namespace ShopSystem.DbManager
{
    public class TransactionManager
    {
        private static string strConnectionString = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
                  
        private DBTableNames dbName;

        public SqlDataAdapter GetDataAdapter()
        {
            SqlDataAdapter sdaAdapter;
            SqlCommandBuilder scbBuilder;
            string strSelectAllTransations;

            dbName = new DBTableNames();
            strSelectAllTransations = string.Format("SELECT * FROM {0} ORDER BY {1} DESC, {2}",
                                      dbName.strTBL_Transactions, dbName.strDate, dbName.strArticleId);
          
            sdaAdapter = new SqlDataAdapter(strSelectAllTransations, strConnectionString);
            scbBuilder = new SqlCommandBuilder(sdaAdapter);

            return sdaAdapter;
        }

        /// <summary>
        /// get the startingAmount
        /// </summary>
        /// <returns>starting Amount</returns>
        public decimal GetStartingAmount()
        {
            SqlCommand sqlcmdManager;
            SqlConnection sqlconManager= new SqlConnection(strConnectionString);
            string strSelectStartingAmount;
            int iStartingAmount;

            strSelectStartingAmount = string.Format("SELECT {0} FROM {1} WHERE {2} = 1",
                                      this.dbName.strStartingAmount, this.dbName.strTBL_CashRegister, this.dbName.strArticleId);

            sqlcmdManager = new SqlCommand(strSelectStartingAmount);
            sqlcmdManager.Connection = sqlconManager;
            sqlconManager.Open();
            iStartingAmount = (Int32)sqlcmdManager.ExecuteScalar();
                
            return  (decimal)iStartingAmount ;
            
        }

    }
}
