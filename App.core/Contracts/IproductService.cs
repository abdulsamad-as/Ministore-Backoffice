using App.core.Models;
using App.core.Utilites;
using System;
using System.Collections.Generic;
using System.Text;

namespace App.core.Contracts
{
    public interface IproductService
    {
        public Product add(Product product);
        public bool Update(Product product);
        public bool Delete(Product product);
        public Product GetbyID(string id);
        public List<Product> GetAll();
        //public List<Product> Search(string text,ProductcategoryEnum? category,ProductStatusEnum status);
        //void Search(string searchText, ProductcategoryEnum? category, ProductStatusEnum? status);
        public List<Product> Search(string text, ProductcategoryEnum? category, ProductStatusEnum? status);

    }
}
