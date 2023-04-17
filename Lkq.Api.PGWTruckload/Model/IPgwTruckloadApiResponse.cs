namespace Lkq.Api.PGWTruckload.Model
{
    /// <summary>
    /// 
    /// </summary>
    public interface IPgwTruckloadApiResponse
    {

        /// <summary>
        /// Returns a 200 Status Code Response on successful eecution of a 
        /// </summary>
        /// <param name="result"></param>
        /// <returns></returns>
        public PgwTruckloadApiResponse CreateAPI200Response(dynamic result = null);
        /// <summary>
        ///  Returns Status of 202 when API call is successful and thrown validation error. Return this method for while throwing custom validation occur.
        /// </summary>
        /// <param name="result"></param>
        /// <returns></returns>
        public PgwTruckloadApiResponse CreateAPI202Response(dynamic result = null);
        /// <summary>
        /// Returns a 204 Status Code Response on successful eecution of a update  / delete 
        /// </summary>
        /// <param name="result"></param>
        /// <returns></returns>
        public PgwTruckloadApiResponse CreateAPI204Response(dynamic result = null);
        /// <summary>
        /// Returns a  status code of 400 on failed execution of API call because of bad data / input
        /// </summary>
        /// <param name="result"></param>
        /// <returns></returns>
        public PgwTruckloadApiResponse CreateAPI400Response(dynamic result = null);
        /// <summary>
        /// Returns a 403 error for Forbidden Requests
        /// </summary>
        /// <param name="result"></param>
        /// <returns></returns>
        public PgwTruckloadApiResponse CreateAPI403Response(dynamic result = null);
        /// <summary>
        /// Returns a 404 error for Page / Resource/  Data not Found.
        /// </summary>
        /// <param name="result"></param>
        /// <returns></returns>
        public PgwTruckloadApiResponse CreateAPI404Response(dynamic result = null);
        /// <summary>
        /// Returns a 400 error for Batch Processing.
        /// </summary>
        /// <param name="result"></param>
        /// <returns></returns>
        public PgwTruckloadApiResponse CreateAPI400forBatchProcess(dynamic result = null);

        /// <summary>
        /// Returns a 404 error for Page / Resource/  User not Found.
        /// </summary>
        /// <param name="result"></param>
        /// <returns></returns>
        PgwTruckloadApiResponse CreateAPIUserNotFound401Response(dynamic result = null);
        /// <summary>
        /// Returns a  status code of 400 on failed execution of API call because of bad data / input
        /// </summary>
        /// <param name="result"></param>
        /// <returns></returns>
        PgwTruckloadApiResponse CreateAPI405Response(dynamic result = null);

    }
}
