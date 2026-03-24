

using App.core.Contracts;
using App.core.Models;
using App.core.Utilites;
using System;
using System.Collections.Generic;
using System.Text;

namespace App.core.Services
{
    public class InMemoryProductService : IproductService

    {
        private List<Product> _products;

        public InMemoryProductService() {
            _products = new List<Product>();
            GenerateFakeProducts(); // ✅ IMPORTANT
           
        }
        public Product add(Product product)
        {
            product.id = GenerateId();
            _products.Add(product);
            return product;

        }
        public bool Update(Product product)
        {
            return false;
        }
        public bool Delete(Product product)
        {
            return false;
        }
        public Product GetbyID(string id)
        {
            throw new NotImplementedException();
        }
        public List<Product> GetAll()

        {
            return _products.OrderBy(p => p.name).ToList();
        }
       

        private void GenerateFakeProducts()
        {
            _products.Clear();
            _products.Add(new Product {


                id = GenerateId(),
                name = "Laptop",
                category = ProductcategoryEnum.Electronics,
                price = 150000.00m,
                stock = 10,
                status = ProductStatusEnum.Active

            });
            _products.Add(new Product {
                id = GenerateId(),
                name = "Usb-cable",
                category = ProductcategoryEnum.Electronics,
                price = 1200m,
                stock = 18,
                status = ProductStatusEnum.Active

            });}
        private string GenerateId()
        {
            // e.g., P-1A2B3C
            return "P-" + Guid.NewGuid().ToString("N").Substring(0, 6);
        }

        List<Product> IproductService.Search(string text, ProductcategoryEnum? category, ProductStatusEnum status)
        {
            throw new NotImplementedException();
        }
    }
}
