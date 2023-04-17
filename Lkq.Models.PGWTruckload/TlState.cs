namespace Lkq.Models.PGWTruckload
{
    public partial class TlState
    {
        public int StateId { get; set; }
        public int CountryId { get; set; }
        public string StateNm { get; set; }
        public string StateCode { get; set; }

        public virtual TlCountry Country { get; set; }
    }
}
