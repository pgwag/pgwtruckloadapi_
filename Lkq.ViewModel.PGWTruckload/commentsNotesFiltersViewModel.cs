using System.ComponentModel.DataAnnotations;

namespace Lkq.ViewModel.PGWTruckload
{
    public class commentsNotesFiltersViewModel
    {
        private string _cmntTypeCd;
        public string cmntTypeCd { get { return _cmntTypeCd?.ToUpper(); } set { _cmntTypeCd = value?.ToUpper(); } }
        private string _cmntText;
        [MinLength(3)]
        public string cmntText { get { return _cmntText?.ToUpper(); } set { _cmntText = value?.ToUpper(); } }

    }
}
