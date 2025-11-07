using Microsoft.AspNetCore.Mvc.Rendering;
using Test_Repository_UnitOfWork.Models;

namespace Test_Repository_UnitOfWork.Repository
{
    public interface IRepoItem
    {
        IEnumerable<Item> GetAllItems();
        Item GetItemById(int id);
        void AddItem(Item item);
        void UpdateItem(Item item);
        void DeleteItem(int id);

        public SelectList SelectCategories(int seid);


    }
}
