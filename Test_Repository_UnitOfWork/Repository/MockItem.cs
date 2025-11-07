using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Test_Repository_UnitOfWork.Data;
using Test_Repository_UnitOfWork.Models;

namespace Test_Repository_UnitOfWork.Repository
{
    public class MockItem : IRepoItem
    {
        private readonly AppDbContext _context;
        public MockItem(AppDbContext context)
        {
            _context = context;
        }

        public void AddItem(Item item)
        {
            _context.items.Add(item);
            _context.SaveChanges();
        }

        public void DeleteItem(int id)
        {
            var item = GetItemById(id);
            if (item != null)
            {
                _context.items.Remove(item);
                _context.SaveChanges();
            }
        }

        public IEnumerable<Item> GetAllItems()
        {
            var items = _context.items.Include(i => i.Category).ToList();
            return items;
        }
        public SelectList SelectCategories(int seid)
        {
            var categories = _context.categories.ToList();
            SelectList categoriesList = new SelectList(categories, "Id", "Name", seid);
           return categoriesList;
        }
        public Item GetItemById(int id)
        {
           var item = _context.items.Find(id);
            return item;
        }

        public void UpdateItem(Item item)
        {
            var existingItem = GetItemById(item.Id);
            if (existingItem != null)
            {
                existingItem.Name = item.Name;
                existingItem.Price = item.Price;
                existingItem.CategoryId = item.CategoryId;
                _context.SaveChanges();
            }
        }
    }
}
