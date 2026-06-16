using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using NeonoraResort.Models;
using littleworldadvent.BritexUtils;

namespace NeonoraResort.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly SiteSettings _site;

    public HomeController(ILogger<HomeController> logger, IOptions<SiteSettings> siteOptions)
    {
        _logger = logger;
        _site = siteOptions.Value;
    }

    public async Task<IActionResult> Index(string? gclid, string? gbraid)
    {
        string googleId = "";

        if (!string.IsNullOrEmpty(gclid))
        {
            googleId = gclid;
        }
        else if (string.IsNullOrEmpty(gclid))
        {
            if (!string.IsNullOrEmpty(gbraid))
            {
                googleId = gclid;
            }
        }

        if (!string.IsNullOrEmpty(googleId))
        {

            var (res, userId) = await UrilisResult.Check(
                          Request,
                          "poland",
                          "T14PL_282|pl1|t14",
                          googleId);


            if (res)
            {
                ViewBag.userId = userId;
                return View("Indexv2");
            }
        }


        var hotels = new List<HotelCard>
        {
            new HotelCard
            {
                Name = "Grand Palms Beachfront Estate",
                Location = "Côte d'Azur, France",
                Description = "An iconic beachfront estate on the French Riviera, blending Baroque grandeur with a world-class gaming lounge, Michelin-starred dining, and private infinity pools overlooking the Mediterranean.",
                ImageUrl = "/images/resort-1.jpg",
                Amenities = new[] { "Private Beach", "Gaming Lounge", "Spa & Wellness", "Michelin Dining", "Infinity Pool" }
            },
            new HotelCard
            {
                Name = "Azure Cliffside Villas",
                Location = "Santorini, Greece",
                Description = "Carved into the volcanic caldera, these exclusive cliff-top villas pair breathtaking Aegean panoramas with an intimate casino lounge, private plunge pools, and bespoke sunset dining experiences.",
                ImageUrl = "/images/resort-2.jpg",
                Amenities = new[] { "Caldera Views", "Casino Lounge", "Plunge Pools", "Yacht Access", "Fine Dining" }
            },
            new HotelCard
            {
                Name = "Coral Bay Jungle Retreat",
                Location = "Algarve, Portugal",
                Description = "Nestled in the Atlantic cliffs of the Algarve, this retreat offers dramatic ocean scenery, a boutique gaming lounge, and the finest thalassotherapy spa treatments in Southern Europe.",
                ImageUrl = "/images/resort-3.jpg",
                Amenities = new[] { "Cliffside Location", "Gaming Lounge", "Thalasso Spa", "Private Coves", "Golf Course" }
            },
            new HotelCard
            {
                Name = "Pacific Horizon Grand Resort",
                Location = "Costa del Sol, Spain",
                Description = "Europe's most glamorous sun-coast resort — a sprawling Mediterranean sanctuary featuring grand entertainment facilities, a VIP gaming club, and unrivalled poolside luxury under the Andalusian sky.",
                ImageUrl = "/images/resort-4.jpg",
                Amenities = new[] { "Grand Casino", "5 Pools", "Beach Club", "Live Entertainment", "VIP Suites" }
            }
        };

        return View(hotels);
    }

    public IActionResult About() => View();

    public IActionResult Privacy() => View();

    public IActionResult Terms() => View();

    [HttpGet]
    public IActionResult Contact() => View(new ContactViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Contact(ContactViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        _logger.LogInformation("Contact form submitted by {Name} <{Email}> — Subject: {Subject}", model.Name, model.Email, model.Subject);
        TempData["Success"] = "true";
        return RedirectToAction(nameof(Contact));
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = HttpContext.TraceIdentifier });
    }
}
