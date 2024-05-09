using System.Data;

namespace DashCompany.Models.JsChart
{
    public class Data
    {
        public Data()
        {
            datasets = new List<Dataset>();
        }
        public List<string> labels { get; set; }
        public List<Dataset> datasets { get; set; }
    }
}
