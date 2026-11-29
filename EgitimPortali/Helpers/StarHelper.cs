using System.Text;
using Microsoft.AspNetCore.Html;

namespace EgitimPortali.Helpers
{
    public static class StarHelper
    {
        // Puanı (0-5) Font Awesome yıldızları olarak döndürür
        public static IHtmlContent Render(double rating)
        {
            var sb = new StringBuilder("<span class=\"stars\">");
            for (int i = 1; i <= 5; i++)
            {
                if (rating >= i) sb.Append("<i class=\"fas fa-star\"></i>");
                else if (rating >= i - 0.5) sb.Append("<i class=\"fas fa-star-half-alt\"></i>");
                else sb.Append("<i class=\"far fa-star\"></i>");
            }
            sb.Append("</span>");
            return new HtmlString(sb.ToString());
        }
    }
}
