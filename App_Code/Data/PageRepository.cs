using System;
using System.Collections.Generic;
using Pageflakes.Services;

namespace Pageflakes.Data
{
    public static class PageRepository
    {
        private static readonly Dictionary<int, PageProperties> _pages =
            new Dictionary<int, PageProperties>();

        public static PageProperties GetPage(int id)
        {
            PageProperties page;
            if (_pages.TryGetValue(id, out page))
                return page.Clone(); // évite les références partagées
            return null;
        }

        public static void Save(PageProperties page)
        {
            if (page == null)
                throw new ArgumentNullException("page");

            _pages[page.id] = page;
        }
        public static void Delete(int id) { 
            if (_pages.ContainsKey(id)) 
            _pages.Remove(id); 
        }
        public static IEnumerable<PageProperties> GetAll()
        {
            foreach (var p in _pages.Values)
                yield return p.Clone();
        }
    }
}
