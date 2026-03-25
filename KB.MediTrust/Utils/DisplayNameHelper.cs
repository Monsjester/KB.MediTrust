using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using System.ComponentModel;
using System.Reflection;

namespace KB.MediTrust.Utils
{
    public static class DisplayNameHelper
    {
        public static string GetControllerDisplayName(ActionContext context)
        {
            var controllerType = ((ControllerActionDescriptor)context.ActionDescriptor).ControllerTypeInfo;
            var displayName = controllerType.GetCustomAttribute<DisplayNameAttribute>()?.DisplayName;

            string? res = displayName ?? context.RouteData.Values["controller"]?.ToString();
            return res ?? "";
        }

        public static string GetActionDisplayName(ActionContext context)
        {
            var controllerType = ((ControllerActionDescriptor)context.ActionDescriptor).ControllerTypeInfo;
            var actionName = context.RouteData.Values["action"]?.ToString();
            var method = controllerType.GetMethods().FirstOrDefault(m =>
                m.Name.Equals(actionName, StringComparison.InvariantCultureIgnoreCase));

            var displayName = method?.GetCustomAttribute<DisplayNameAttribute>()?.DisplayName;

            string? res = displayName ?? actionName;
            return res ?? "";
        }

        public static string GetControllerDescription(ActionContext context)
        {
            var controllerType = ((ControllerActionDescriptor)context.ActionDescriptor).ControllerTypeInfo;
            var description = controllerType.GetCustomAttribute<DescriptionAttribute>()?.Description;

            string? res = description ?? context.RouteData.Values["controller"]?.ToString();
            return res ?? "";
        }

        public static string GetActionDescription(ActionContext context)
        {
            var controllerType = ((ControllerActionDescriptor)context.ActionDescriptor).ControllerTypeInfo;
            var actionName = context.RouteData.Values["action"]?.ToString();
            var method = controllerType.GetMethods().FirstOrDefault(m =>
                m.Name.Equals(actionName, StringComparison.InvariantCultureIgnoreCase));

            var description = method?.GetCustomAttribute<DescriptionAttribute>()?.Description;

            string? res = description ?? actionName;
            return res ?? "";
        }
    }
}
