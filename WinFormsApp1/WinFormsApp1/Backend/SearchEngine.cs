using System;
using System.Collections.Generic;
using System.Linq;

namespace WinFormsApp1.Backend
{
    public static class SearchEngine
    {
        // Linear Search Implementation
        public static List<Product> LinearSearch(List<Product> products, string keyword)
        {
            var results = new List<Product>();
            foreach (var product in products)
            {
                if (product.Name.ToLower().Contains(keyword.ToLower()) ||
                    product.Category.ToLower().Contains(keyword.ToLower()) ||
                    product.Supplier?.ToLower().Contains(keyword.ToLower()) == true)
                {
                    results.Add(product);
                }
            }
            return results;
        }

        // Binary Search Implementation (requires sorted list)
        public static List<Product> BinarySearchByName(List<Product> sortedProducts, string name)
        {
            var results = new List<Product>();
            int left = 0, right = sortedProducts.Count - 1;
            
            while (left <= right)
            {
                int mid = (left + right) / 2;
                int comparison = string.Compare(sortedProducts[mid].Name, name, StringComparison.OrdinalIgnoreCase);
                
                if (comparison == 0)
                {
                    results.Add(sortedProducts[mid]);
                    // Find all matches around this position
                    int i = mid - 1;
                    while (i >= 0 && sortedProducts[i].Name.ToLower().Contains(name.ToLower()))
                        results.Insert(0, sortedProducts[i--]);
                    
                    i = mid + 1;
                    while (i < sortedProducts.Count && sortedProducts[i].Name.ToLower().Contains(name.ToLower()))
                        results.Add(sortedProducts[i++]);
                    break;
                }
                else if (comparison < 0)
                    left = mid + 1;
                else
                    right = mid - 1;
            }
            return results;
        }

        // Advanced Filter with Multiple Criteria
        public static List<Product> AdvancedFilter(List<Product> products, SearchCriteria criteria)
        {
            return products.Where(p =>
                (string.IsNullOrEmpty(criteria.Name) || p.Name.ToLower().Contains(criteria.Name.ToLower())) &&
                (string.IsNullOrEmpty(criteria.Category) || p.Category.Equals(criteria.Category, StringComparison.OrdinalIgnoreCase)) &&
                (criteria.MinPrice == null || p.DiscountedPrice >= criteria.MinPrice) &&
                (criteria.MaxPrice == null || p.DiscountedPrice <= criteria.MaxPrice) &&
                (criteria.MinRating == null || p.Rating >= criteria.MinRating) &&
                (criteria.InStock == null || (criteria.InStock.Value ? p.Stock > 0 : p.Stock == 0))
            ).ToList();
        }

        // Sort Products by Different Criteria
        public static List<Product> SortProducts(List<Product> products, SortCriteria sortBy, bool ascending = true)
        {
            return sortBy switch
            {
                SortCriteria.Name => ascending ? products.OrderBy(p => p.Name).ToList() : products.OrderByDescending(p => p.Name).ToList(),
                SortCriteria.Price => ascending ? products.OrderBy(p => p.DiscountedPrice).ToList() : products.OrderByDescending(p => p.DiscountedPrice).ToList(),
                SortCriteria.Rating => ascending ? products.OrderBy(p => p.Rating).ToList() : products.OrderByDescending(p => p.Rating).ToList(),
                SortCriteria.Stock => ascending ? products.OrderBy(p => p.Stock).ToList() : products.OrderByDescending(p => p.Stock).ToList(),
                _ => products
            };
        }
    }

    public class SearchCriteria
    {
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public decimal? MinRating { get; set; }
        public bool? InStock { get; set; }
    }

    public enum SortCriteria
    {
        Name,
        Price,
        Rating,
        Stock
    }
}