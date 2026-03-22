using Microsoft.Extensions.Configuration;

namespace FlashBank.Infrastructure.ServicesBuild
{
    public class ConexionUrl
    {
        private static readonly Lazy<ConexionUrl> _instance = new Lazy<ConexionUrl>(() => new ConexionUrl());

        private IConfiguration _configuration;

        public static ConexionUrl Instance => _instance.Value;

        private ConexionUrl()
        {

        }

        public static void Initialize(IConfiguration configuration)
        {
            var instance = Instance;
            instance._configuration = configuration;
        }

    }
}
