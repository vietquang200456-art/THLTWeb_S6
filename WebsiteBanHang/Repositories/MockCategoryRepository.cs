namespace WebsiteBanHang.Repositories; 
using System.Collections.Generic;
using WebsiteBanHang.Models;
using System.Linq;
public class MockCategoryRepository : ICategoryRepository
{
    private List<Category> _categoryList;
    public MockCategoryRepository() 
    {
        _categoryList = new List<Category>()
        {
            new Category{Id = 1, Name = "Laptop"},
            new Category{Id = 2, Name = "Destop"}
        };
    }
    public IEnumerable<Category> GetAllCategories()
    {
        return _categoryList;
    }
}

