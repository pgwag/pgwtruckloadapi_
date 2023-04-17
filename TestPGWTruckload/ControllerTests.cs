using Microsoft.AspNetCore.TestHost;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using TestPGWTruckload.Server;
using Xunit;

namespace TestPGWTruckload
{
    /// <summary>
    /// Test class used to do integration style testing of your controllers from HTTP call to completion
    /// </summary>
    public class ControllerTests : IDisposable
    {
        // TODO: Remove this sample Controller Test

        private readonly TestServer testServer;

        #region CTOR
        public ControllerTests()
        {
            // Create a test server, and generate fake data
            testServer = TestServers.CreateServer();
            //Lkq.Core.PGWTruckload.DataGenerator.Initialize(testServer.Services);
        }
        #endregion

        public void Dispose()
        {
            // Dispose test server
            testServer.Dispose();
        }

        /// <summary>
        ///  Working with API version 1
        /// </summary>
        private static Dictionary<string, string> ApiVersion =>
            new Dictionary<string, string>()
                {{"x-api-version", "1"}};

        /// <summary>
        /// Test the Predict Endpoint
        /// </summary>
        /// <returns></returns>
        [Fact]
        public async Task TestPredict()
        {
            // PGWTruckload showing how to get a token if one is needed
            var client = testServer.CreateClient();
            var baseAuth = await new HttpClient().GetTokenAsync("https://identityqc.lkqcorp.com/connect/token", "b2fa2d0f-a74a-4aec-a115-cda94f177382", "BiGxCl3d9vXPmRguJYpG");

            Assert.True(baseAuth.Success);

            var token = baseAuth.AsSuccess.AccessToken;

            // Call out to an endpoint from the "Test"Server
            using var result = await client.GetAsync("/v1/WeatherForecast?daysFromNow=2", token, ApiVersion);

            Assert.Equal(System.Net.HttpStatusCode.OK, result.StatusCode);

            // Parse Results
            //            var item = await result.ReadResultAsAsync<WeatherForecast>();

            //  Assert.True(item.TemperatureF > 0);

        }
    }
}
