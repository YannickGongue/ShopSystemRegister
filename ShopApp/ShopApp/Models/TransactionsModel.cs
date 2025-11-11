using System;
using System.Collections.Generic;
using System.Text;

namespace ShopApp.Models
{
    public class TransactionsModel
    {
        public int ArticleId { get; set; }
        public DateTime Date { get; set; }
        public string AticleType { get; set; }
        public decimal ArticleAmount { get; set; }
        public string Description { get; set; }
    }
}
