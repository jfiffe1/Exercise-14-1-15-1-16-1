using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Routing;

namespace ClassSchedule.TagHelpers
{
    public class MyLinkButtonTagHelper : TagHelper
    {
        private LinkGenerator linkBuilder;

      
        public MyLinkButtonTagHelper(LinkGenerator lg)
        {
            linkBuilder = lg;
        }

     
        [ViewContext]
        [HtmlAttributeNotBound]
        public ViewContext ViewCtx { get; set; }

 
        public string Action { get; set; }
        public string Controller { get; set; }
        public string Id { get; set; }
        public bool IsActive { get; set; }

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
        
            string action = Action ?? ViewCtx.RouteData.Values["action"]?.ToString();
            string controller = Controller ?? ViewCtx.RouteData.Values["controller"]?.ToString();

    
            object routeValues = (Id != null) ? new { id = Id } : null;

    
            string url = linkBuilder.GetPathByAction(action, controller, routeValues);

         
            string cssClasses = IsActive ? "btn btn-dark" : "btn btn-outline-dark";

      
            output.BuildLink(url, cssClasses);
        }
    }
}