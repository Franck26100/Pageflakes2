//Fichier Vena de IA Copilot


using System;
using System.Web;
using System.Web.Script.Serialization;
using Pageflakes.Data;
using Pageflakes.ObjectModel;

public class GetJSON : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        context.Response.ContentType = "application/javascript";

        // 1. Récupérer My (UserMetadata)
        var my = MyRepository.Get();

        // 2. Initialiser CurrentPageID si nécessaire
        if (my.Profile.CurrentPageID == 0 && !string.IsNullOrEmpty(my.Profile.PageOrder))
        {
            var firstPage = my.Profile.PageOrder.Split(',')[0];
            my.Profile.CurrentPageID = int.Parse(firstPage);
            MyRepository.Save(my);
        }

        // 3. Construire startupInfo (offline)
        var startupInfo = StartupBuilder.BuildStartupInfo();

        // 4. Sérialiser en JSON
        var serializer = new JavaScriptSerializer();
        string json = serializer.Serialize(startupInfo);

        // 5. Formater EXACTEMENT comme Pageflakes
        string output = @";(function(){
window.__json = true;
window.startupInfo = " + json + @";
window.__preCachedRSS = null;
})();";

        context.Response.Write(output);
    }

    public bool IsReusable => false;
}
