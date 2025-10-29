
using KPSPublic;

namespace WebApplication1.Services
{
    public class MerniceService : IMernisService
    {
        public async Task<bool> VerifyIdentityAsync(string tcNo, string firstName, string lastName, int birthYear)
        {
                using (var client = new KPSPublicSoapClient(KPSPublicSoapClient.EndpointConfiguration.KPSPublicSoap))
                {

                    var response = await client.TCKimlikNoDogrulaAsync(Convert.ToInt64(tcNo), firstName, lastName, birthYear);
                    return response.Body.TCKimlikNoDogrulaResult;


                }
        }
    }
}
