//Code Venant IA Copilot Statup offline

using Pageflakes.ObjectModel;
using Pageflakes.Data;
using System.Collections.Generic;

namespace Pageflakes.Data
{
    public static class StartupBuilder
    {
        public static PageflakeInfo BuildStartupInfo()
        {
            var my = MyRepository.Get();

            var info = new PageflakeInfo
            {
                VersionSuffix = "217en",
                Language = "en",
                DomainID = 1,
                LanguageID = 1,
                UserPublishURL = "http://www.pageflakes.com/" + my.UniqueName,
                UserUniqueName = my.UniqueName,
                UserFullName = my.FirstName,
                UserGUID = "offline-guid",
                UserVersionNo = 1,
                CurrentPageID = my.Profile.CurrentPageID,
                CurrentPageVersionNo = 1,
                IsSubscribedForNewsletter = false,
                ViewingPageOf = my.UniqueName,
                Template = TemplateRepository.GetTemplate(),
                CurrentPageTheme = ThemeRepository.GetTheme(),
                Pages = PageRepository.GetPages(),
                SearchEngine = 0,
                ShowSearchBar = true,
                IsAnonymous = false,
                IsMySite = true,
                PageSharedWithMeCount = 0,
                Channels = null,
                IsFirstVisit = false,
                ShowWelcomeWizard = false,
                ErrorMsg = "",
                My = my,
                IsCurrentPageLoaded = true
            };

            return info;
        }
    }
}
