using DianamicFormBuilder.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Xml.Linq;

[Route("Form")]
public class FormController : Controller
{

    private ApiRequestClass uc1= new ApiRequestClass();


    [HttpGet("GetCountryDropdown")]
    public IActionResult GetCountryDropdown()
    {
        return ViewComponent("CountryDropdown", new { selectedCountries = new List<string>() });
    }


    [HttpGet("")] 
    public IActionResult Index()
    {
        return View();
    }

    [HttpPost("saveForm")]
    public async Task<IActionResult> SaveForm([FromBody] FormDetails.FormData formData)
    {
        if (formData == null || string.IsNullOrEmpty(formData.FormTitle))
            return BadRequest();

        var pap1 = uc1.setparamFormrmberInfoInsert(formData);
        string jsondata = await ProcessClass.GetAppJsonData(pap1);
        var allRows = Newtonsoft.Json.JsonConvert.DeserializeObject<FormRowResponse>(jsondata);
        if (allRows?.Table == null || allRows.Table.Count == 0)
            return BadRequest("No data returned.");

        var insertedRow = allRows.Table.Last();

        // Parse XML
        var fields = new List<FormDetails.FormField>();
        var xml = System.Xml.Linq.XElement.Parse(insertedRow.FORMDETAILS);
        foreach (var fld in xml.Descendants("Fields"))
        {
            fields.Add(new FormDetails.FormField
            {
                Label = (string)fld.Element("Label"),
                Required = (bool)fld.Element("Required"),
                Option = (string)fld.Element("Option")
            });
        }
        return Ok(new
        {
            FORMID = insertedRow.FORMID,
            FORMTITLE = insertedRow.FORMTITLE,
            Fields = fields
        });
    }

   
    [HttpGet("Preview/{id}")]
    public async Task<IActionResult> Preview(string id)
    {
        var pap1 = uc1.setparamForIndividualForm(id);
        string jsondata = await ProcessClass.GetAppJsonData(pap1);

        var allRows = JsonConvert.DeserializeObject<FormRowResponse>(jsondata);
        if (allRows?.Table == null || allRows.Table.Count == 0)
            return NotFound();

        var row = allRows.Table.First();

        var fields = new List<FormDetails.FormField>();
        var xml = XElement.Parse(row.FORMDETAILS);
        foreach (var fld in xml.Descendants("Fields"))
        {
            fields.Add(new FormDetails.FormField
            {
                Label = (string)fld.Element("Label"),
                Required = (bool)fld.Element("Required"),
                Option = (string)fld.Element("Option")
            });
        }

        ViewBag.FormTitle = row.FORMTITLE;
        return View(fields);
    }

    public class FormRowResponse
    {
        public List<FormDetails.FormRow> Table { get; set; }
    }

}

