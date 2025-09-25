namespace DianamicFormBuilder.Models
{
    public class FormDetails
    {
        public class FormField
        {
            public string Label { get; set; }
            public bool Required { get; set; }
            public string Option { get; set; }
        }

        public class FormData
        {
            public string FormTitle { get; set; }
            public List<FormField> Fields { get; set; }
        }

        public class FormRow
        {
            public string FORMID { get; set; }
            public string FORMTITLE { get; set; }
            public string FORMDETAILS { get; set; }
            public DateTime CREATEDATE { get; set; }
        }


        public class FormTable
        {
            public List<FormRow> Table { get; set; }
        }
    }

}
