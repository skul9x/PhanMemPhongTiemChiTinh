using System;
using System.Web.Http.Controllers;

namespace System.Web.Http
{
	/// <summary> Attribute on a parameter or type that produces a <see cref="T:System.Web.Http.Controllers.HttpParameterBinding" />.  If the attribute is on a type-declaration, then it's as if that attribute is present on all action parameters  of that type. </summary>
	// Token: 0x02000044 RID: 68
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Parameter, Inherited = true, AllowMultiple = false)]
	public abstract class ParameterBindingAttribute : Attribute
	{
		/// <summary>Gets the parameter binding.</summary>
		/// <returns>The parameter binding.</returns>
		/// <param name="parameter">The parameter description.</param>
		// Token: 0x06000187 RID: 391
		public abstract HttpParameterBinding GetBinding(HttpParameterDescriptor parameter);
	}
}
