using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HIT.Common.Interfaces;
using Microsoft.Extensions.Configuration;
using System;
using System.Threading.Tasks;
using Twilio;
using Twilio.Rest.Verify.V2.Service;
namespace HIT.Common.Helpers
{
    public class TwilioSmsService : ISmsService
    {
        private readonly string _accountSid;
        private readonly string _authToken;
        private readonly string _verifySid;

        public TwilioSmsService(IConfiguration config)
        {
            _accountSid = config["Twilio:AccountSid"];
            _authToken = config["Twilio:AuthToken"];
            _verifySid = config["Twilio:VerifySid"];

            TwilioClient.Init(_accountSid, _authToken);
        }

        public async Task SendSmsAsync(string phoneNumber)
        {
            var verification = await VerificationResource.CreateAsync(
                to: phoneNumber,
                channel: "sms",
                pathServiceSid: _verifySid
            );

            Console.WriteLine($"OTP Sent: {verification.Sid}");
        }

        public async Task<bool> VerifyOtpAsync(string phoneNumber, string code)
        {
            var verificationCheck = await VerificationCheckResource.CreateAsync(
                to: phoneNumber,
                code: code,
                pathServiceSid: _verifySid
            );

            return verificationCheck.Status == "approved";
        }
    }
}
