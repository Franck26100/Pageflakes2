using System;
using System.Collections.Generic;
using Pageflakes.Services;
using Pageflakes.ObjectModel;

namespace Pageflakes.Data
{
    public static class PageRepository
{
    // Le stockage interne utilise TON modèle : pageSetting
    private static readonly Dictionary<int, pageSetting> _pages =
        new Dictionary<int, pageSetting>();

    public static pageSetting GetPage(int id)
    {
        pageSetting page;
        if (_pages.TryGetValue(id, out page))
            return ClonePage(page); // éviter les références partagées
        return null;
    }

    public static void Save(pageSetting page)
    {
        if (page == null)
            throw new ArgumentNullException("page");

        _pages[page.ID] = ClonePage(page);
    }

    public static void Delete(int id)
    {
        if (_pages.ContainsKey(id))
            _pages.Remove(id);
    }

    public static IEnumerable<pageSetting> GetAll()
    {
        foreach (var p in _pages.Values)
            yield return ClonePage(p);
    }

    // Conversion pour StartupBuilder : ici inutile, car pageSetting est déjà le bon modèle
    public static List<pageSetting> GetPages()
    {
        var my = MyRepository.Get();

        // Normalisation de PageOrder
        var order = new List<string>();
        var raw = (my.Profile.PageOrder ?? "")
            .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

        foreach (var p in raw)
        {
            var trimmed = p.Trim();
            if (trimmed.Length > 0)
                order.Add(trimmed);
        }

        var list = new List<pageSetting>();

        foreach (var idStr in order)
        {
            int id;
            if (int.TryParse(idStr, out id))
            {
                var page = GetPage(id);
                if (page != null)
                    list.Add(page);
            }
        }

        return list;
    }

    // Clonage manuel pour éviter les références partagées
    private static pageSetting ClonePage(pageSetting src)
    {
        var clone = new pageSetting();

        clone.ID = src.ID;
        clone.VersionNo = src.VersionNo;
        clone.Name = src.Name;
        clone.OrderNo = src.OrderNo;
        clone.SharingStatus = src.SharingStatus;
        clone.ColumnCount = src.ColumnCount;
        clone.OwnerName = src.OwnerName;
        clone.OwnerFullname = src.OwnerFullname;
        clone.HitCount = src.HitCount;
        clone.IsPublished = src.IsPublished;
        clone.IsOwner = src.IsOwner;
        clone.IsShared = src.IsShared;
        clone.Scripts = src.Scripts;
        clone.Stylesheets = src.Stylesheets;
        clone.CanMoveFlakes = src.CanMoveFlakes;
        clone.CanAddFlake = src.CanAddFlake;
        clone.CanEditFlake = src.CanEditFlake;
        clone.CanDeleteFlake = src.CanDeleteFlake;
        clone.CanChangeFlake = src.CanChangeFlake;
        clone.CanRemovePage = src.CanRemovePage;
        clone.CanChangePage = src.CanChangePage;
        clone.CanInviteOthers = src.CanInviteOthers;
        clone.IsNewlyShared = src.IsNewlyShared;
        clone.SharedBy = src.SharedBy;
        clone.ColumnSizes = src.ColumnSizes;
        clone.HasChanged = src.HasChanged;

        // Clonage des listes
        clone.Modules = src.Modules != null ? new List<Module>(src.Modules) : new List<Module>();
        clone.PageParts = src.PageParts != null ? new List<PageParts>(src.PageParts) : new List<PageParts>();

        // Clonage du thème
        clone.Theme = src.Theme != null ? new PageTheme2
        {
            IsCustomTheme = src.Theme.IsCustomTheme,
            ThemeName = src.Theme.ThemeName,
            CanEdit = src.Theme.CanEdit,
            CanDelete = src.Theme.CanDelete,
            ThemeID = src.Theme.ThemeID,
            VersionNo = src.Theme.VersionNo,
            CSS = src.Theme.CSS,
            PreviewGraphics = src.Theme.PreviewGraphics,
            Properties = src.Theme.Properties,
            ThemeHandlerUrl = src.Theme.ThemeHandlerUrl,
            ThemeShortcut = src.Theme.ThemeShortcut,
            PreviewHandlerUrl = src.Theme.PreviewHandlerUrl
        } : new PageTheme2();

        return clone;
    }
}


}
