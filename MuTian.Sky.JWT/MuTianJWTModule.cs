using Autofac;
using MuTian.Sky.JWT.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
