using System;
using System.Reflection;
using System.Web.Http.Controllers;

namespace System.Web.Http
{
	/// <summary>Represents an attribute that is used to indicate that a controller method is not an action method.</summary>
	// Token: 0x02000082 RID: 130
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
	public sealed class NonActionAttribute : Attribute, IActionMethodSelector
	{
		// Token: 0x060002B2 RID: 690 RVA: 0x0000B978 File Offset: 0x00009B78
		bool IActionMethodSelector.IsValidForRequest(HttpControllerContext controllerContext, MethodInfo methodInfo)
		{
			return false;
		}
	}
}
