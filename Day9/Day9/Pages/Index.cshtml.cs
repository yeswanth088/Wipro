using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MiddlewareApp.Pages
{
    public class IndexModel : PageModel
    {
        public static List<string> Items = new List<string>()
        {
            "Yeswanth",
            "Vidavaluru"
        };

        public void OnGet()
        {
        }
    }
}