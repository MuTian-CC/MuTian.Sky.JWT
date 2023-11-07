using Autofac;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MuTian.Sky.Core.Extensions;
using MuTian.Sky.JWT.Interfaces;
using MuTian.Sky.JWT.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MuTian.Sky.Core;

namespace MuTian.Sky.JWT.Test
{

    public class JwtManagerTest
    {
        [Fact]
        public void CreateTokenTest()
        {
            ServiceCollection service = new ServiceCollection();
            var cfgBuild = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
            IConfiguration configuration = cfgBuild.Build();
            ContainerBuilder containerBuilder = new ContainerBuilder();
            containerBuilder.RegisterInstance(configuration).As<IConfiguration>();
            containerBuilder.RegisterModule<MuTianAutomaticInjectionModule>();
            containerBuilder.RegisterModule<MuTianJWTModule>();
            service.AddSysJwt(configuration);
            IContainer container = containerBuilder.Build();
            IJwtManager jwtManager = container.Resolve<IJwtManager>();
            var token = jwtManager.CreateToken(new Models.ModelClaimValue<int>(10));
            Assert.NotEmpty(token);
        }
    }
}
