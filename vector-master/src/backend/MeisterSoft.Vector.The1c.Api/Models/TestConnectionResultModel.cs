namespace MeisterSoft.Vector.The1c.Api.Models
{
    public class TestConnectionResultModel
    {
        public bool IsSuccessful { get; set; }

        public ConnectionError? Error { get; set; }

        public string AdditionalInfo { get; set; }
    }
}
