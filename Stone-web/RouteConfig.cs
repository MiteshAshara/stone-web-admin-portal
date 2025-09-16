using Microsoft.AspNetCore.Builder;

namespace Stone_web
{
    public class RouteConfig
    {
        public static void RegisterRoutes(IEndpointRouteBuilder app)
        {
            app.MapControllerRoute(
                name: "home",
                pattern: "",
                defaults: new { controller = "Home", action = "Index" });

            app.MapControllerRoute(
                name: "about",
                pattern: "about",
                defaults: new { controller = "Home", action = "About" });

            app.MapControllerRoute(
                name: "services",
                pattern: "services",
                defaults: new { controller = "Home", action = "Services" });

            app.MapControllerRoute(
                name: "serviceDetails",
                pattern: "services/details",
                defaults: new { controller = "Services", action = "Details" });

            app.MapControllerRoute(
                name: "contact-us",
                pattern: "contact-us",
                defaults: new { controller = "Home", action = "Contact" });

            app.MapControllerRoute(
                name: "blog",
                pattern: "blog",
                defaults: new { controller = "Home", action = "Blogs" });

            app.MapControllerRoute(
                name: "blogDetails",
                pattern: "blog/details",
                defaults: new { controller = "Blog", action = "Details" });

            app.MapControllerRoute(
                name: "team",
                pattern: "team",
                defaults: new { controller = "Home", action = "Team" });

            app.MapControllerRoute(
                name: "teamDetails",
                pattern: "team/details",
                defaults: new { controller = "Home", action = "TeamDetails" });

            app.MapControllerRoute(
                name: "pricing",
                pattern: "pricing",
                defaults: new { controller = "Home", action = "Pricing" });

            app.MapControllerRoute(
                name: "faq",
                pattern: "faq",
                defaults: new { controller = "Home", action = "Faq" });

            app.MapControllerRoute(
                name: "projects",
                pattern: "projects",
                defaults: new { controller = "Home", action = "Index" });

            app.MapControllerRoute(
                name: "news",
                pattern: "news",
                defaults: new { controller = "Home", action = "News" });


            app.MapControllerRoute(
                name: "projectDetails",
                pattern: "projects/details",
                defaults: new { controller = "Home", action = "Details" });

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.MapControllerRoute(
                name: "admin",
                pattern: "admin/{action=Index}/{id?}",
                defaults: new { controller = "Admin" });

            app.MapControllerRoute(
                name: "quotes",
                pattern: "admin/quotes",
                defaults: new { controller = "Quotes" });

            app.MapControllerRoute(
                name: "editQuotes",
                pattern: "admin/quotes/edit/{id?}",
                defaults: new { controller = "Quotes", action = "Edit" });

            app.MapControllerRoute(
                name: "editBlog",
                pattern: "admin/blog/edit/{id?}",
                defaults: new { controller = "Blog", action = "Edit" });


            app.MapControllerRoute(
                name: "contact-us",
                pattern: "admin/contact-us",
                defaults: new { controller = "Home" });

            app.MapControllerRoute(
                name: "logout",
                pattern: "admin/logout",

                defaults: new { controller = "Admin", action = "Logout" });

        }
    }
}
