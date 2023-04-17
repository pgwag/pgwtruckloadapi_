namespace Lkq.ViewModel.PGWTruckload
{
    public class ColorViewModel
    {

        private string _colorCd;
        public string ColorCd { get { return _colorCd?.ToUpper(); } set { _colorCd = value?.ToUpper(); } }
        private string _colorName;
        /// <summary>
        /// 
        /// </summary>
        public string ColorName { get { return _colorName?.ToUpper(); } set { _colorName = value?.ToUpper(); } }
    }
}
