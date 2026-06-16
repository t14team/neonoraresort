using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using NeonoraResort.Models;
using System.Text;

namespace NeonoraResort.Controllers;

public class SitemapController : Controller
{
    private readonly SiteSettings _site;

    public SitemapController(IOptions<SiteSettings> siteOptions)
    {
        _site = siteOptions.Value;
    }

    [Route("sitemap.xml")]
    public IActionResult Index()
    {
        var urls = new[]
        {
            _site.SiteUrl + "/",
            _site.SiteUrl + "/Home/About",
            _site.SiteUrl + "/Home/Contact",
            _site.SiteUrl + "/Home/Privacy",
            _site.SiteUrl + "/Home/Terms"
        };

        var sb = new StringBuilder();
        sb.AppendLine("<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
        sb.AppendLine("<urlset xmlns=\"http://www.sitemaps.org/schemas/sitemap/0.9\">");
        foreach (var url in urls)
        {
            sb.AppendLine("  <url>");
            sb.AppendLine($"    <loc>{url}</loc>");
            sb.AppendLine($"    <lastmod>{DateTime.UtcNow:yyyy-MM-dd}</lastmod>");
            sb.AppendLine("    <changefreq>monthly</changefreq>");
            sb.AppendLine("    <priority>0.8</priority>");
            sb.AppendLine("  </url>");
        }
        sb.AppendLine("</urlset>");

        return Content(sb.ToString(), "application/xml", Encoding.UTF8);
    }
}
