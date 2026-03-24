using App.core.Utilites;
using System;
using System.Collections.Generic;
using System.Text;

namespace App.core.Models
{
    public class Product
    {
        public string id {  get; set; }
        public string name { get; set; }
        public ProductcategoryEnum category {  get; set; }
        public decimal price { get; set; }
        public int stock {  get; set; }
        public ProductStatusEnum status {  get; set; }
       
    }
}
