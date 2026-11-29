namespace EgitimPortali.Helpers
{
    public static class VideoHelper
    {
        // YouTube bağlantısını iframe içinde gösterilebilecek embed adresine çevirir
        // Desteklenen biçimler: youtube.com/watch?v=ID, youtu.be/ID, youtube.com/embed/ID
        public static string ToEmbedUrl(string url)
        {
            if (string.IsNullOrWhiteSpace(url)) return null;
            url = url.Trim();

            string id = null;
            if (url.Contains("youtube.com/embed/"))
                return url;
            if (url.Contains("watch?v="))
                id = url.Split("watch?v=")[1].Split('&')[0];
            else if (url.Contains("youtu.be/"))
                id = url.Split("youtu.be/")[1].Split('?')[0];

            return id == null ? null : "https://www.youtube.com/embed/" + id;
        }
    }
}
