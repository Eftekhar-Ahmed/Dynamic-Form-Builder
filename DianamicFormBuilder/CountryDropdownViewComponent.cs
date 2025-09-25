using Microsoft.AspNetCore.Mvc;

namespace DianamicFormBuilder.ViewComponents
{
    public class CountryDropdownViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(List<string> selectedCountries = null)
        {
            // Hardcoded list of countries
            var countries = new List<string>
            {
                "Bangladesh", "India", "Pakistan", "America","Nigeria","Egypt","Germany","France"
            };

            ViewBag.SelectedCountries = selectedCountries ?? new List<string>();
            return View(countries); // Pass the list to the view
        }
    }
}
