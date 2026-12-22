using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using FluentValidation;
using Popup3DMVC.Classes;

namespace Popup3DMVC
{
	public class Startup
	{
		public static IWebHostEnvironment _env { get; private set; }
		public IConfiguration Configuration { get; }

		public Startup(IConfiguration configuration, IWebHostEnvironment env)
		{
			CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CurrentCulture =
			CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.CurrentUICulture = new CultureInfo("en-us");

			ValidatorOptions.Global.LanguageManager.Culture = new CultureInfo("pt-br");

			Configuration = configuration;
		}

		// This method gets called by the runtime. Use this method to add services to the container.
		public void ConfigureServices(IServiceCollection services)
		{
			/*services.Configure<CookiePolicyOptions>(options =>
            {
                // This lambda determines whether user consent for non-essential cookies is needed for a given request.
                options.CheckConsentNeeded = context => true;
                options.MinimumSameSitePolicy = SameSiteMode.None;
            });*/


			services.AddControllersWithViews().AddNewtonsoftJson();
			services.AddDistributedMemoryCache();
			services.AddSession();
			services.AddScoped<IViewRenderService, ViewRenderService>();
		}

		// This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
		public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
		{
			_env = env;

			// Developer exception page is always on, in every environment.
			// Production pipeline, to restore under env.IsDevelopment():
			//   app.UseExceptionHandler("/Home/Error");
			//   app.UseHsts();
			//   app.UseHttpsRedirection();
			app.UseStatusCodePages();
			app.UseDeveloperExceptionPage();

			app.UseStaticFiles();
			app.UseRouting();
			app.UseSession();
			//app.UseCookiePolicy();

			app.UseEndpoints(endpoints =>
			{
				endpoints.MapControllerRoute(
					name: "default",
					pattern: "{controller=Home}/{action=Index}/{id?}");
			});
		}

		public static string MapPath(string path)
		{
			if(path[0] == '~')
				return _env.WebRootPath + '/' + path.Substring(1);
			return _env.ContentRootPath + '/' + path;
		}
	}
}
