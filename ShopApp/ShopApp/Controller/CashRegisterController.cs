using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Windows.Forms;
using ShopSystem.DbManager;

namespace ShopSystem.Controller
{
    public class CashRegisterController
    {
        private DBTableNames dbName;
        private readonly TransactionManager repo = new TransactionManager();
        public DataSet dsDataSet;
        public BindingSource bsBindingSource;
        public SqlDataAdapter sdaAdapter;

        public CashRegisterController()
        {
            this.dbName = new DBTableNames();
            this.sdaAdapter = repo.GetDataAdapter();
            this.dsDataSet = new DataSet();
            this.sdaAdapter.Fill(this.dsDataSet, this.dbName.strTBL_Transactions);
            bsBindingSource = new BindingSource { DataSource = this.dsDataSet.Tables[this.dbName.strTBL_Transactions] };
        }

        public void TotalAmountRefresh()
        {
            this.dsDataSet.Tables[this.dbName.strTBL_Transactions].Clear();
            this.sdaAdapter.Fill(this.dsDataSet, this.dbName.strTBL_Transactions);
        }


        public void GetTransaction(string strType, decimal dAmount, string strDescription)
        {
            DataTable dtTable = this.dsDataSet.Tables[this.dbName.strTBL_Transactions];
            DataRow drRow = dtTable.NewRow();
            drRow[this.dbName.strArticleType] = strType;
            drRow[this.dbName.strArticleAmount] = dAmount;
            drRow[this.dbName.strDescription] = strDescription;
            dtTable.Rows.Add(drRow);
        }


        public void ArticleDelete()
        {
            this.bsBindingSource.RemoveCurrent();
        }


        public void ArticleSave()
        {
            this.sdaAdapter.Update(this.dsDataSet, this.dbName.strTBL_Transactions);
        }

   
        public decimal CalculateTotal()
        {
            decimal dTotal = repo.GetStartingAmount();
            foreach (DataRow drLine in this.dsDataSet.Tables[this.dbName.strTBL_Transactions].Rows)
            {
                string strArticleType = drLine.Field<string>(this.dbName.strArticleType);
                decimal dAmount = drLine.Field<decimal>(this.dbName.strArticleAmount);
               
                if (strArticleType.Equals("Return"))
                {
                    dTotal -= dAmount; 
                }
                else
                {
                    dTotal += dAmount;
                }
               
            }
            return dTotal;
        }

    }
}
