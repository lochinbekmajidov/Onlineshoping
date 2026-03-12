using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Types;
using System.Linq;


namespace Onlineshoping.Services
{
    public class SmsService
    {
        private readonly string accountSid = "TWILIO_ACCOUNT_SID";
        private readonly string authToken = "TWILIO_AUTH_TOKEN";
        private readonly string fromNumber = "+1234567890"; 

        public SmsService()
        {
            TwilioClient.Init(accountSid, authToken);
        }

        public void SendSms(string to, string message)
        {
            MessageResource.Create(
                to: new PhoneNumber(to),
                from: new PhoneNumber(fromNumber),
                body: message
            );
        }
    }
}