using Autofac;
using MuTian.Sky.JWT.Interfaces;

namespace MuTian.Sky.JWT
{
    public class MuTianJWTModule:Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterType<JwtManager>().As<IJwtManager>().InstancePerDependency().PropertiesAutowired();
        }
    }
}
