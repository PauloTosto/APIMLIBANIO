using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
//using LetsEncrypt.Client;
//using LetsEncrypt.Client.Entities;

namespace ApiMLSA2021.Core
{
    static public class CriandoUmCertificado
    {
       /* static public async void CrieCertificado()
        {
            var acmeClient = new AcmeClient(ApiEnvironment.LetsEncryptV2);
            var account = await acmeClient.CreateNewAccountAsync("ptosto@uol.com.br");
            var order = await acmeClient.NewOrderAsync(account, new List<string> { "mlibanio.realetech.net.br" });

            // ### Authorization

            // Wildcard certificates must by authorized by ** DNS challenge** only.So go one by one and create DNS TXT record.
            // cs
            var challenges = await acmeClient.GetDnsChallenges(account, order);

            foreach (var challenge in challenges)
            {
                var dnsText = challenge.VerificationValue;
                // value can be e.g.: eBAdFvukOz4Qq8nIVFPmNrMKPNlO8D1cr9bl8VFFsJM

                // Create DNS TXT record e.g.:
                // key: _acme-challenge.your.domain.com 
                // value: eBAdFvukOz4Qq8nIVFPmNrMKPNlO8D1cr9bl8VFFsJM
            }

            //### Validation

            //     All challenges must be validated:

            
            DateTime? data_expira = order.Expires;
            OrderStatus? status = order.Status;
            order.Status = OrderStatus.Ready;

            var certificate = await acmeClient.GenerateCertificateAsync(account, order, "mlibanio.realetech.net.br");
            var password = Environment.GetEnvironmentVariable("CERT_PASSWORD") ?? "__SET_VIA_ENV_VAR__";

            // Generate certificate in pfx format
            var pfx = certificate.GeneratePfx(password);

            // Generate certificate in crt format
            var crt = certificate.GenerateCrt(password);

            // Generate certificate in PEM format 
            var crtPem = certificate.GenerateCrtPem(password);

            // Generate certificate private key in PEM format 
            var keyPem = certificate.GenerateKeyPem();


        }*/
    }
    public class ApiEnvironment
    {
        //// V1

        //public static Uri LetsEncryptV1 { get; } = new Uri("https://acme-v01.api.letsencrypt.org/directory");

        //public static Uri LetsEncryptV1Staging { get; } = new Uri("https://acme-staging.api.letsencrypt.org/directory");

        // V2

        public static Uri LetsEncryptV2 { get; } = new Uri("https://acme-v02.api.letsencrypt.org/directory");
        public static Uri LetsEncryptV2Staging { get; } = new Uri("https://acme-staging-v02.api.letsencrypt.org/directory");
    }
}
