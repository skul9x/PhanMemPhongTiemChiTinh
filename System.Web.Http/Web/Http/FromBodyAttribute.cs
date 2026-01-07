using System;
using System.Collections.Generic;
using System.Net.Http.Formatting;
using System.Web.Http.Controllers;
using System.Web.Http.Validation;

namespace System.Web.Http
{
	/// <summary> An attribute that specifies that an action parameter comes only from the entity body of the incoming <see cref="T:System.Net.Http.HttpRequestMessage" />. </summary>
	// Token: 0x0200010B RID: 267
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Parameter, Inherited = true, AllowMultiple = false)]
	public sealed class FromBodyAttribute : ParameterBindingAttribute
	{
		/// <summary>Gets a parameter binding.</summary>
		/// <returns>The parameter binding.</returns>
		/// <param name="parameter">The parameter description.</param>
		// Token: 0x060006A7 RID: 1703 RVA: 0x00018750 File Offset: 0x00016950
		public override HttpParameterBinding GetBinding(HttpParameterDescriptor parameter)
		{
			if (parameter == null)
			{
				throw Error.ArgumentNull("parameter");
			}
			IEnumerable<MediaTypeFormatter> formatters = parameter.Configuration.Formatters;
			IBodyModelValidator bodyModelValidator = parameter.Configuration.Services.GetBodyModelValidator();
			return parameter.BindWithFormatter(formatters, bodyModelValidator);
		}
	}
}
