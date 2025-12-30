using System;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Profile;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using Pageflakes.Utilities;

    

public class GetJSON : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        ProfileBase profil = context.Profile;        
        var pageflakes = new Pageflakes.ObjectModel.PageflakeInfo();
        string userGuidProfile =""; //(string)profil["UserGuidPageflakes"];
        if(string.IsNullOrEmpty(userGuidProfile))
        {
            string newUserGuid = Guid.NewGuid().ToString();
            int pageid = ModuleIdGenerator.GeneratePageId();
            int moduleid = ModuleIdGenerator.GenerateModuleId();
            //profil["UserGuidPageflakes"] = newUserGuid.ToString();
            pageflakes = new Pageflakes.ObjectModel.PageflakeInfo
            {
                VersionSuffix = "213en",
                Language = "en",
                DomainID = 1,
                LanguageID = 1,
                UserUniqueName = "",
                UserFullName = "",
                UserGUID = newUserGuid,
                UserVersionNo = 1,
                CurrentPageID = 550547310,
                CurrentPageVersionNo = 9,
                IsSubscribedForNewsletter = false,
                ViewingPageOf = "",
                IsFirstVisit = false,
                Template = new Pageflakes.ObjectModel.template
                {
                    ModuleHtml = "<div class=\"flake_placeholder\"> " +
" <div class=\"flake\"> " +
" <div class=\"flake_header\" onmouseover=\"opqTb(this)\" onmouseout=\"alphaTb(this)\" id=\"handle_FLAKE_ID_\"> " +
" <div class=\"flake_toolbar\"> " +
" <a class=\"refresh_icon\" style=\"display:none;\" title=\"Refresh Flake\" id=\"refresh_FLAKE_ID_\" onmouseover=\"hover(this)\" onmouseout=\"hout(this)\" onclick=\"$module('_FLAKE_ID_').refresh()\">Refresh</a> " +
" <a class=\"sendFlake_icon\" id=\"sendFlake_FLAKE_ID_\" onmouseover=\"hover(this)\" onmouseout=\"hout(this)\" onmousedown=\"$stopBubble(event)\" onclick=\"$module('_FLAKE_ID_').showFlakeMenu()\">Send</a> " +
" <a class=\"settings_icon\" id=\"editLink_FLAKE_ID_\" title=\"Edit Flake settings\" onmouseover=\"hover(this)\" onmouseout=\"hout(this)\" onmousedown=\"$stopBubble(event)\" onclick=\"$module('_FLAKE_ID_').toggleEdit()\">EDIT</a> " +
" <a class=\"close_icon\" id=\"closeLink_FLAKE_ID_\" title=\"Remove Flake\" onmouseover=\"hover(this)\" onmousedown=\"$stopBubble(event)\" onmouseout=\"hout(this)\" onclick=\"$module('_FLAKE_ID_').close()\">x</a> " +
" </div> " +
" <div class=\"flake_title\"> " +
" <div class=\"flake_icon\"><img OnError='$module(\"_FLAKE_ID_\").loadDefaultFavicon(\"icon_FLAKE_ID_\");' id=\"icon_FLAKE_ID_\" /></div> " +
" <div class=\"flake_name_container\"> " +
" <span class=\"flake_name\" id=\"title_FLAKE_ID_\">_FLAKE_TITLE_</span> " +
" <span class=\"rss_number\" id=\"number_FLAKE_ID_\"></span> " +
" </div> " +
" </div> " +
" </div> " +

" <div id=\"editContainer_FLAKE_ID_\" style=\"display:none\"> " +
" <table class=\"flake_tabbar\" cellspacing=\"0\" cellpadding=\"0\"> " +
" <tr> " +
" <td width=\"100\" id=\"td_tab_basic_FLAKE_ID_\">" +
" <div id=\"tab_basic_FLAKE_ID_\" class=\"edit_tabup\" onclick=\"$module('_FLAKE_ID_').showBasicSetting()\" disable=\"$remove('td_tab_basic_FLAKE_ID_')\">Settings</div></td> " +
" <td width=\"100\" id=\"td_tab_other_FLAKE_ID_\">" +
" <div id=\"tab_other_FLAKE_ID_\" class=\"edit_tabdown\" onclick=\"$module('_FLAKE_ID_').showAdvancedSetting()\" disable=\"$remove('td_tab_other_FLAKE_ID_')\">Preferences</div></td> " +
" <td>&nbsp;</td> " +
" </tr> " +
" </table> " +

" <div class=\"flake_settings\"> " +
" <div id=\"editBody_FLAKE_ID_\" style=\"padding:8px\"></div> " +

" <div id=\"editOthers_FLAKE_ID_\" style=\"padding:8px;display:none; height:100px\"> " +
" <table width=100%> " +
" <tr><td width=70>Flake title:</td><td><input style=\"width:70%\" type=\"text\" id=\"flakeTitleEdit_FLAKE_ID_\" onkeypress=\"if(event.keyCode==13)$module('_FLAKE_ID_').editEdit();\" value=\"_FLAKE_TITLE_\"/></td></tr> " +
" <tr><td>&nbsp;</td><td><input type=\"button\" value=\"Save\" onclick=\"$module('_FLAKE_ID_').editEdit()\" class=\"button\"/>&nbsp;&nbsp;<input type=\"button\" onclick=\"$module('_FLAKE_ID_').toggleEdit()\" class=\"button cancel\" value=\"Cancel\"/></td></tr> " +
" </table> " +
" </div> " +
" </div> " +
" </div> " +

" <div class=\"flake_content\" style=\"_FLAKE_COLLAPSED_\" id=\"body_FLAKE_ID_\"> " +
" <div class=\"flake_spaceholder\">Loading...</div> " +
" </div> " +

" <div class=\"flake_footer\">" +
" <a id=\"collapseLink_FLAKE_ID_\" title=\"Collapse Flake\" class=\"colapse_icon\" onmouseover=\"hover(this)\" onmouseout=\"hout(this)\" style=\"_FLAKE_COLLAPSED_\" onclick=\"$module('_FLAKE_ID_').collapse()\">-</a> " +
" <a id=\"expandLink_FLAKE_ID_\" class=\"expand_icon\" title=\"Expand Flake\" style=\"_FLAKE_EXPANDED_\" onmouseover=\"hover(this)\" onmouseout=\"hout(this)\" onclick=\"$module('_FLAKE_ID_').expand()\">+</a>" +
" </div> " +

" </div></div>",
                    StylesheetHref = "http://10.0.0.1/Pageflakes/App_Themes/T12/s.axd?s=CSS1&h=www.pageflakes.com&l=en&v=&b=Mozilla&m=5&t=T12",
                    PopupHtml = "<div class=\"flake_placeholder\">" +
"<div class=\"flake\">" +
"<div class=\"flake_header\" id=\"handle_FLAKE_ID_\" onmouseover=\"opqTb(this)\" onmouseout=\"alphaTb(this)\">" +
"<div class=\"flake_toolbar\">" +
"<div class=\"close_icon\" id=\"closeLink_FLAKE_ID_\" onmouseover=\"hover(this)\" onmouseout=\"hout(this)\">x</div>" +
"</div>" +
"<div class=\"flake_title\">" +
"<span class=\"flake_icon\"><img src=\"images/pficon.gif\" id=\"icon_FLAKE_ID_\" /></span>" +
"<span class=\"flake_name flake_name_popup\" id=\"title_FLAKE_ID_\">_FLAKE_TITLE_</span>" +
"</div>" +
"</div>" +
"<div class=\"popup_content\" id=\"body_FLAKE_ID_\">Loading...\\</div>" +
"<div class=\"flake_footer\"></div>" +
"</div>" +
"</div>",
                    ThemePath = "http://10.0.0.1/Pageflakes/App_Themes/T12/"
                },
                CurrentPageTheme = new Pageflakes.ObjectModel.PageTheme2
                {
                    ThemeName = "Cool Blue",
                    ThemeID = 12,
                    VersionNo = 4,
                    CSS = ".menu a { color:#ffffff; font-weight:bold; }",
                    ThemeShortcut = "T12"
                },
                //Pages = LoadUserPages(userName), // ⚠️ à implémenter pour charger les pages existantes
                Pages = new List<Pageflakes.ObjectModel.pageSetting> {
                    new Pageflakes.ObjectModel.pageSetting {
                        ID = 550547310,                        
                        VersionNo = 1,
                        Name = "Click & Type Page Name",
                        ColumnCount = 3,
                        OrderNo=1,
                        OwnerName = "",
                        OwnerFullname = "",
                        IsPublished = false,
                        IsOwner = true,
                        Scripts = "",
                        Stylesheets = "",
                        CanMoveFlakes = true,
                        CanAddFlake = true,
                        CanEditFlake = true,
                        CanDeleteFlake = true,
                        CanChangeFlake = true,
                        CanRemovePage = true,
                        CanChangePage = true,
                        CanInviteOthers = true,
                        IsNewlyShared = false,
                        SharedBy = "",
                        HasChanged = false,
                        ColumnSizes = "33%,33%,33%",
                        Modules = new List<Pageflakes.ObjectModel.Module> {
                            new Pageflakes.ObjectModel.Module {
                                id = "m" + moduleid.ToString(),
                                row = 0,
                                col = 1,
                                title = "Weather Channel",
                                url = "__WEATHERCOMFLAKE__?useLocation=true",
                                internalID = moduleid,
                                pageID = 550547310,
                                expanded = true,
                                Permission = new Pageflakes.ObjectModel.permission {
                                    CanDrag = true,
                                    CanEdit = true,
                                    CanCollapse = true,
                                    CanClose = true
                                },
                                Profiles = new string[][] {
                                   new string[] {"UNIT = m"},
                                   new string [] {"TABSELECT = 0"},
                                   new string[] {"SHOWCITIES = tabs"},
                                   new string[] {"OPENLINKS = new"},
                                   new string[] {"LOCID = "},
                                   new string[] {"LOCNAME = Paris"},
                                   new string[] {"LOCCHK = 0"}
                                },
                                PrivateProfiles =  { },
                                ProtectedProfiles =  { },
                                PublicProfiles =  { }                            
                            }
                        },
                        PageParts = new List<Pageflakes.ObjectModel.PageParts> {
                            new Pageflakes.ObjectModel.PageParts {
                                scripts = new List<Pageflakes.ObjectModel.ScriptTag> {
                                    new Pageflakes.ObjectModel.ScriptTag {
                                        id = "CommonFlakeJS_TopFlakes",
                                        src = "script/CommonFlake.js",
                                        content = (string)null
                                    },
                                    new Pageflakes.ObjectModel.ScriptTag {
                                        id ="m" + moduleid.ToString() + "Instance",
                                        src = (string)null,
                                        content = "$m" + moduleid + "=function(){return new WeatherComFlake('m" + moduleid + "');}"
                                    }
                                },styles = new List<Pageflakes.ObjectModel.StyleTag> {
                                    new Pageflakes.ObjectModel.StyleTag {
                                        id = "CommonFlakeCSS",
                                        href = "s.axd?s=CommonFlakeCSS&t=c&v=217",
                                        content = (string)null
                                    }
                                },body = "",
                                    id = "m" + moduleid.ToString(),
                                    title = "The Weather Channel®",
                                    url = "flakes/WeatherComFlake/Weather.html",
                                    icon = "images/pficon.gif",
                                    importUrl = (string)null,
                                    exportUrl = (string)null,
                                    xslUrl = (string)null,
                                    Permission = new Pageflakes.ObjectModel.permission {
                                        CanDrag = true,
                                        CanEdit = true,
                                        CanCollapse = true,
                                        CanClose = true
                                    },
                                    texts = { }
                            }
                        },Theme = new Pageflakes.ObjectModel.PageTheme2 {
                            ThemeName = "Cool Blue",
                            ThemeID = 12,
                            VersionNo = 4,
                            CSS = ".menu a { color:#ffffff; font-weight:bold; }",
                            ThemeShortcut = "T12",
                            PreviewHandlerUrl="App_Themes/Purple_Unified/ThemePreview.png",
                    PreviewGraphics="App_Themes/Purple_Unified/ThemePreview.png",
                    ThemeHandlerUrl ="/p.axd?i=12&t=&h=www.pageflakes.com&v=4&b=AppleMAC-Safari&m=5"                       
                        }                
                    }
                },
                ShowSearchBar =true,
                SearchEngine=0,
                IsAnonymous =false,
                IsMySite = true,
                              
                My = new Pageflakes.ObjectModel.UserMetaData
                    {
                        UniqueName ="" ,
                        Country = "",
                        City = "",
                        FirstName = "",
                        LastName = "",
                        InProductMessage = "rebuild|\u003cb\u003e\u003ca href=\"javascript:WWHelper.show()\"\u003eClick here to create a page personalized with your interests or to change your location.\u003c/a\u003e\u003c/b\u003e",
                        Timezone = 100,
                        Profile = new Pageflakes.ObjectModel.profile                        
                        {
                            Language="en",
                            WelcomeWizardCompleted = true,
                            IsRealUser = true,
                            BVSTT = 1,//Browser Version Supports Theme Thumbnails
                            MSHP = 1,
                            MLSV=0,
                            MSUI=0,
                            UV =1
                        },
                    }                    
                ,IsCurrentPageLoaded = true 
            };            
        }
        else{
            if(UserRepository2.IsUserRegistered(userGuidProfile))
            {
                //Ajoute l'appel de DB pour Recupere Le PageFlakesInfo
                pageflakes = new Pageflakes.ObjectModel.PageflakeInfo{
                VersionSuffix = "217fr",
                Language = "fr",
                DomainID = 1,
                LanguageID = 1,
                UserUniqueName = "userName",
                UserFullName = "userName",
                UserGUID = Guid.NewGuid().ToString(),
                UserVersionNo = 42,
                CurrentPageID = 33874442,
                CurrentPageVersionNo = 9,
                IsSubscribedForNewsletter = true,
                ViewingPageOf = "userName",
                IsFirstVisit = false,
                Template = new Pageflakes.ObjectModel.template {
                    ModuleHtml = "<div class=\"flake_placeholder\"> <div class=\"flake\"> <div class=\"flake_header\" onmouseover=\"opqTb(this)\" onmouseout=\"alphaTb(this)\" id=\"handle_FLAKE_ID_\"> <div class=\"flake_toolbar\"> <a class=\"refresh_icon\" style=\"display:none;\" title=\"Refresh Flake\" id=\"refresh_FLAKE_ID_\" onmouseover=\"hover(this)\" onmouseout=\"hout(this)\" onclick=\"$module('_FLAKE_ID_').refresh()\">Refresh</a> <a class=\"sendFlake_icon\" id=\"sendFlake_FLAKE_ID_\" onmouseover=\"hover(this)\" onmouseout=\"hout(this)\" onmousedown=\"$stopBubble(event)\" onclick=\"$module('_FLAKE_ID_').showFlakeMenu()\">Send</a> <a class=\"settings_icon\" id=\"editLink_FLAKE_ID_\" title=\"Edit Flake settings\" onmouseover=\"hover(this)\" onmouseout=\"hout(this)\" onmousedown=\"$stopBubble(event)\" onclick=\"$module('_FLAKE_ID_').toggleEdit()\">EDIT</a> <a class=\"close_icon\" id=\"closeLink_FLAKE_ID_\" title=\"Remove Flake\" onmouseover=\"hover(this)\" onmousedown=\"$stopBubble(event)\" onmouseout=\"hout(this)\" onclick=\"$module('_FLAKE_ID_').close()\">x</a> </div> <div class=\"flake_title\"> <div class=\"flake_icon\"><img OnError='$module(\"_FLAKE_ID_\").loadDefaultFavicon(\"icon_FLAKE_ID_\");' id=\"icon_FLAKE_ID_\" /></div> <div class=\"flake_name_container\"> <span class=\"flake_name\" id=\"title_FLAKE_ID_\">_FLAKE_TITLE_</span> <span class=\"rss_number\" id=\"number_FLAKE_ID_\"></span> </div> </div> </div> <div id=\"editContainer_FLAKE_ID_\" style=\"display:none\"> ... </div> <div class=\"flake_content\" style=\"_FLAKE_COLLAPSED_\" id=\"body_FLAKE_ID_\"> <div class=\"flake_spaceholder\">Loading...</div> </div> <div class=\"flake_footer\"> <a id=\"collapseLink_FLAKE_ID_\" ...>-</a> <a id=\"expandLink_FLAKE_ID_\" ...>+</a> </div> </div></div>",
                    StylesheetHref = "http://10.0.0.1/Pageflakes/App_Themes/T12/s.axd?s=CSS1&h=www.pageflakes.com&l=en&v=&b=Mozilla&m=5&t=T12",
                    PopupHtml = "\u003cdiv class=\"flake_placeholder\"\u003e\u003cdiv class=\"flake\"\u003e\u003cdiv class=\"flake_header\" id=\"handle_FLAKE_ID_\" onmouseover=\"opqTb(this)\" onmouseout=\"alphaTb(this)\"\u003e\u003cdiv class=\"flake_toolbar\"\u003e\u003cdiv class=\"close_icon\" id=\"closeLink_FLAKE_ID_\" onmouseover=\"hover(this)\" onmouseout=\"hout(this)\"\u003ex\u003c/div\u003e\u003c/div\u003e\u003cdiv class=\"flake_title\"\u003e\u003cspan class=\"flake_icon\"\u003e\u003cimg src=\"images/pficon.gif\" id=\"icon_FLAKE_ID_\" /\u003e\u003c/span\u003e\u003cspan class=\"flake_name flake_name_popup\" id=\"title_FLAKE_ID_\"\u003e_FLAKE_TITLE_\u003c/span\u003e\u003c/div\u003e\u003c/div\u003e\u003cdiv class=\"popup_content\" id=\"body_FLAKE_ID_\"\u003eLoading...\u003c/div\u003e\u003cdiv class=\"flake_footer\"\u003e\u003c/div\u003e\u003c/div\u003e\u003c/div\u003e",
                    ThemePath = "http://10.0.0.1/Pageflakes/App_Themes/T12/"
                },
                CurrentPageTheme = new Pageflakes.ObjectModel.PageTheme2 {
                    ThemeName = "Cool Blue",
                    ThemeID = 12,
                    VersionNo = 4,
                    CSS = ".menu a { color:#ffffff; font-weight:bold; }",
                    ThemeShortcut = "T12",
                    PreviewHandlerUrl="App_Themes/Purple_Unified/ThemePreview.png",
                    PreviewGraphics="App_Themes/Purple_Unified/ThemePreview.png",
                    ThemeHandlerUrl ="/p.axd?i=12&t=&h=www.pageflakes.com&v=4&b=AppleMAC-Safari&m=5"
                },
                //Pages = LoadUserPages(userName), // ⚠️ à implémenter pour charger les pages existantes
               Pages = new List<Pageflakes.ObjectModel.pageSetting> {
                    new Pageflakes.ObjectModel.pageSetting {
                        ID = 1258,
                        VersionNo = 1,
                        Name = "Ma première page",
                        ColumnCount = 3,
                        OwnerName = "userName",
                        OwnerFullname = "Franck",
                        IsPublished = false,
                        IsOwner = true,
                        Scripts = "",
                        Stylesheets = "",
                        CanMoveFlakes = true,
                        CanAddFlake = true,
                        CanEditFlake = true,
                        CanDeleteFlake = true,
                        CanChangeFlake = true,
                        CanRemovePage = true,
                        CanChangePage = true,
                        CanInviteOthers = true,
                        IsNewlyShared = false,
                        SharedBy = "",
                        HasChanged = false,
                        ColumnSizes = "33%,33%,33%",
                        Modules = new List<Pageflakes.ObjectModel.Module> {
                            new Pageflakes.ObjectModel.Module {
                                id = "m313466497",
                                row = 0,
                                col = 1,
                                title = "Weather Channel",
                                url = "__WEATHERCOMFLAKE__",
                                internalID = 313466497,
                                pageID = 1,
                                expanded = true,
                                Permission = new Pageflakes.ObjectModel.permission {
                                    CanDrag = true,
                                    CanEdit = true,
                                    CanCollapse = true,
                                    CanClose = true
                                },
                                Profiles = new string[][] {
                                   new string[] {"UNIT = m"},
                                   new string [] {"TABSELECT = 0"},
                                   new string[] {"SHOWCITIES = tabs"},
                                   new string[] {"OPENLINKS = new"},
                                   new string[] {"LOCID = "},
                                   new string[] {"LOCNAME = Paris"},
                                   new string[] {"LOCCHK = 0"}
                                },
                                PrivateProfiles =  { },
                                ProtectedProfiles =  { },
                                PublicProfiles =  { }
                            }
                            },
                                PageParts = new List<Pageflakes.ObjectModel.PageParts> {
                                    new Pageflakes.ObjectModel.PageParts {
                                        scripts = new List<Pageflakes.ObjectModel.ScriptTag> {
                                            new Pageflakes.ObjectModel.ScriptTag {
                                                id = "CommonFlakeJS_TopFlakes",
                                                src = "/Pageflakes/script/CommonFlakeJS.js",
                                                content = (string)null
                                            },
                                            new Pageflakes.ObjectModel.ScriptTag{
                                                id = "m313466497Instance",
                                                src = (string)null,
                                                content = "\n$m313466497=function(){return new WeatherComFlake('m313466497');}"
                                            }
                                        },
                                        styles = new List<Pageflakes.ObjectModel.StyleTag> {
                                            new Pageflakes.ObjectModel.StyleTag {
                                                id = "CommonFlakeCSS",
                                                href = "/Pageflakes/s.axd?s=CommonFlakeCSS&t=c&v=217",
                                                content = (string)null
                                            }
                                        },
                                        body = "",
                                        id = "m313466497",
                                        title = "The Weather Channel®",
                                        url = "/Pageflakes/flakes/WeatherComFlake/Weather.html",
                                        icon = "images/pficon.gif",
                                        importUrl = (string)null,
                                        exportUrl = (string)null,
                                        xslUrl = (string)null,
                                        Permission = new Pageflakes.ObjectModel.permission {
                                            CanDrag = true,
                                            CanEdit = true,
                                            CanCollapse = true,
                                            CanClose = true
                                        },
                                        texts = { }
                                    }
                                                            
                        },

                        Theme = new Pageflakes.ObjectModel.PageTheme2 {
                            ThemeName = "Cool Blue",
                            ThemeID = 12,
                            VersionNo = 4,
                            CSS = ".menu a { color:#ffffff; font-weight:bold; }",
                            ThemeShortcut = "T12"
                        }
                    }
                },                
                My = new Pageflakes.ObjectModel.UserMetaData {
                    UniqueName = "userName",
                    Country = "France",
                    City = "Valence",
                    FirstName = "Franck",
                    LastName = "Marquis",
                    InProductMessage = "rebuild|\u003cb\u003e\u003ca href=\"javascript:WWHelper.show()\"\u003eClick here to create a page personalized with your interests or to change your location.\u003c/a\u003e\u003c/b\u003e",
                    Timezone = 100,
                    Profile = new Pageflakes.ObjectModel.profile {                       
                            Language="en",
                            WelcomeWizardCompleted = true,
                            IsRealUser = true,
                            MSHP = 1,
                            MLSV=0,
                            MSUI=0,
                            UV =1
                    }                        
                },
                IsCurrentPageLoaded = true
            };                
        }
              
        }


        var serializer = new JavaScriptSerializer();
        string json = serializer.Serialize(pageflakes);

        HttpContext.Current.Response.ContentType = "application/javascript";
        HttpContext.Current.Response.Write(";(function(){ window.__json = true; window.startupInfo= (");
        HttpContext.Current.Response.Write(json);
        HttpContext.Current.Response.Write("); window.__preCachedRSS = null; })();");
    }

    public bool IsReusable { get { return true; } }

    private bool HasUserPages(string userName)
    {
        // TODO: requête en base pour vérifier si l'utilisateur a des pages
        return false; // Simule première visite
    }

    private object[] LoadUserPages(string userName)
    {
        // TODO: charger les pages existantes avec Modules complets
        return new object[0];
    }
}
