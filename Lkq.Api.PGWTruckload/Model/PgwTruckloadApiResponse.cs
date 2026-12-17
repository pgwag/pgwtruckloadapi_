using Lkq.Core.PGWTruckload.Common;

namespace Lkq.Api.PGWTruckload.Model
{
    /// <summary>
    /// 
    /// </summary>
    public class PgwTruckloadApiResponse : IPgwTruckloadApiResponse
    {
        /// <summary>
        /// API Response Code
        /// </summary>
        public string StatusCode { get; set; }

        /// <summary>
        /// API Response Message
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// API Response Result
        /// </summary>
        public dynamic Result { get; set; }


        /// <summary>
        /// Returns Status of 200 when API call is successful. Return this method for successful API Calls. 
        /// </summary>
        public PgwTruckloadApiResponse CreateAPI200Response(dynamic result = null)
        {
            return new PgwTruckloadApiResponse
            {
                StatusCode = Constants.STATUS_CODE_OK,
                Message = Constants.MESSAGE_OK,
                Result = result
            };
        }
        /// <summary>
        /// Returns Status of 202 when API call is successful and thrown validation error. Return this method for while throwing custom validation occur. 
        /// </summary>
        /// <param name="result"></param>
        /// <returns></returns>
        public PgwTruckloadApiResponse CreateAPI202Response(dynamic result = null)
        {
            return new PgwTruckloadApiResponse
            {
                StatusCode = Constants.STATUS_CODE_Accept,
                Message = Constants.MESSAGE_BADREQUEST,
                Result = result
            };
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public PgwTruckloadApiResponse CreateAPI204Response(dynamic result = null)
        {

            return new PgwTruckloadApiResponse
            {
                StatusCode = Constants.STATUS_CODE_NOCONTENT,
                Message = Constants.MESSAGE_NOCONTENT
            };
        }

        public PgwTruckloadApiResponse CreateAPI400forBatchProcess(dynamic result = null)
        {
            return new PgwTruckloadApiResponse
            {
                StatusCode = Constants.STATUS_CODE_BADREQUEST,
                Message = Constants.MESSAGE_BADREQUEST,
                Result = result
            };
        }

        public PgwTruckloadApiResponse CreateAPI400Response(dynamic result = null)
        {

            return new PgwTruckloadApiResponse
            {
                StatusCode = Constants.STATUS_CODE_BADREQUEST,
                Message = (result !=null && result !="") ? result:Constants.MESSAGE_BADREQUEST,
                Result = result
            };
        }

        public PgwTruckloadApiResponse CreateAPIUserNotFound401Response(dynamic result = null)
        {

            return new PgwTruckloadApiResponse
            {
                StatusCode = Constants.STATUS_CODE_UNAUTHORIZE,
                Message = result,
                Result = result
            };
        }

        public PgwTruckloadApiResponse CreateAPI403Response(dynamic result = null)
        {
            return new PgwTruckloadApiResponse
            {
                StatusCode = Constants.STATUS_CODE_FORBIDDEN,
                Message = Constants.MESSAGE_FORBIDDEN
            };
        }

        public PgwTruckloadApiResponse CreateAPI404Response(dynamic result = null)
        {
            return new PgwTruckloadApiResponse
            {
                StatusCode = Constants.STATUS_CODE_NOTFOUND,
                Message = Constants.MESSAGE_NOTFOUND
            };
        }
        public PgwTruckloadApiResponse CreateAPI405Response(dynamic result = null)
        {
            return new PgwTruckloadApiResponse
            {
                StatusCode = Constants.STATUS_CODE_NOTALLOWED,
                Message = Constants.MESSAGE_NOTALLOWED,
                Result = result
            };
        }


    }
}
