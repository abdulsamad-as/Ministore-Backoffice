using App.core.Contracts;
using App.core.Models;
using App.core.Utilites;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;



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
            if(product != null)
            {
                product.id = GenerateId();
                _products.Add(product);
            }
            
            return product;

        }
        public bool Update(Product product)
        {
            if (product != null)
            {
                Product? existing = _products.Find(p => p.id == product.id);
                if (existing == null) return false;

                existing.name = product.name;
                existing.category = product.category;
                existing.price = product.price;
                existing.stock = product.stock;
                existing.status = product.status;
                return true;


            }
            return false;
        }
        //public bool Delete(string id)
        //{
        //    Product proTobeDeleted = GetbyID(id);
        //    _products.Remove(proTobeDeleted);
        //    return true;    
        //}
        public bool Delete(Product product)
        {
            if (product == null) return false;
            return _products.Remove(product);
        }
        public Product GetbyID(string id)
        {
            Product? prod = _products.Find(p => p.id == id);
            return prod;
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

        List<Product> IproductService.Search(string text, ProductcategoryEnum? category, ProductStatusEnum? status)
        {
            List<Product> _filtered = _products.ToList();
           _filtered=_filtered.Where(p => p.name.Contains(text)).ToList();
            if (category != null)
            {
                _filtered = _filtered.Where(p => p.category == category).ToList();
            }
            if (status != null)
            {
                _filtered = _filtered.Where(p => p.status == status).ToList();
            }
            return _filtered;
        }

        //public bool Delete(Product product)
        //{
        //    throw new NotImplementedException();
        //}
    }
}
