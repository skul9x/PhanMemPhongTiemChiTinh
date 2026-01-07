using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Web.Http.Controllers;
using System.Web.Http.Internal;
using System.Web.Http.Properties;

namespace System.Web.Http.ModelBinding
{
	/// <summary>No content here will be updated; please do not add material here.</summary>
	// Token: 0x0200005B RID: 91
	public class DefaultActionValueBinder : IActionValueBinder
	{
		/// <summary>Default implementation of the <see cref="T:System.Web.Http.Controllers.IActionValueBinder" /> interface. This interface is the primary entry point for binding action parameters.</summary>
		/// <returns>The <see cref="T:System.Web.Http.Controllers.HttpActionBinding" /> associated with the <see cref="T:System.Web.Http.ModelBinding.DefaultActionValueBinder" />.</returns>
		/// <param name="actionDescriptor">The action descriptor.</param>
		// Token: 0x06000218 RID: 536 RVA: 0x000093A8 File Offset: 0x000075A8
		public virtual HttpActionBinding GetBinding(HttpActionDescriptor actionDescriptor)
		{
			if (actionDescriptor == null)
			{
				throw Error.ArgumentNull("actionDescriptor");
			}
			HttpParameterDescriptor[] array = actionDescriptor.GetParameters().ToArray<HttpParameterDescriptor>();
			HttpParameterBinding[] bindings = Array.ConvertAll<HttpParameterDescriptor, HttpParameterBinding>(array, new Converter<HttpParameterDescriptor, HttpParameterBinding>(this.GetParameterBinding));
			HttpActionBinding httpActionBinding = new HttpActionBinding(actionDescriptor, bindings);
			DefaultActionValueBinder.EnsureOneBodyParameter(httpActionBinding);
			return httpActionBinding;
		}

		// Token: 0x06000219 RID: 537 RVA: 0x000093F4 File Offset: 0x000075F4
		private static void EnsureOneBodyParameter(HttpActionBinding actionBinding)
		{
			IList<HttpParameterDescriptor> parameters = actionBinding.ActionDescriptor.GetParameters();
			int num = -1;
			for (int i = 0; i < actionBinding.ParameterBindings.Length; i++)
			{
				if (actionBinding.ParameterBindings[i].WillReadBody)
				{
					if (num >= 0)
					{
						string parameterName = parameters[num].ParameterName;
						string parameterName2 = parameters[i].ParameterName;
						string message = Error.Format(SRResources.ParameterBindingCantHaveMultipleBodyParameters, new object[]
						{
							parameterName,
							parameterName2
						});
						actionBinding.ParameterBindings[i] = new ErrorParameterBinding(parameters[i], message);
						actionBinding.ParameterBindings[num] = new ErrorParameterBinding(parameters[num], message);
					}
					else
					{
						num = i;
					}
				}
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.Http.Controllers.HttpParameterBinding" /> associated with the <see cref="T:System.Web.Http.ModelBinding.DefaultActionValueBinder" />.</summary>
		/// <returns>The <see cref="T:System.Web.Http.Controllers.HttpParameterBinding" /> associated with the <see cref="T:System.Web.Http.ModelBinding.DefaultActionValueBinder" />.</returns>
		/// <param name="parameter">The parameter descriptor.</param>
		// Token: 0x0600021A RID: 538 RVA: 0x000094A8 File Offset: 0x000076A8
		protected virtual HttpParameterBinding GetParameterBinding(HttpParameterDescriptor parameter)
		{
			ParameterBindingAttribute parameterBindingAttribute = parameter.ParameterBinderAttribute;
			if (parameterBindingAttribute != null)
			{
				return parameterBindingAttribute.GetBinding(parameter);
			}
			ParameterBindingRulesCollection parameterBindingRules = parameter.Configuration.ParameterBindingRules;
			if (parameterBindingRules != null)
			{
				HttpParameterBinding httpParameterBinding = parameterBindingRules.LookupBinding(parameter);
				if (httpParameterBinding != null)
				{
					return httpParameterBinding;
				}
			}
			Type parameterType = parameter.ParameterType;
			if (TypeHelper.IsSimpleUnderlyingType(parameterType) || TypeHelper.HasStringConverter(parameterType))
			{
				return parameter.BindWithAttribute(new FromUriAttribute());
			}
			parameterBindingAttribute = new FromBodyAttribute();
			return parameterBindingAttribute.GetBinding(parameter);
		}

		// Token: 0x0600021B RID: 539 RVA: 0x0000957C File Offset: 0x0000777C
		internal static ParameterBindingRulesCollection GetDefaultParameterBinders()
		{
			ParameterBindingRulesCollection parameterBindingRulesCollection = new ParameterBindingRulesCollection();
			parameterBindingRulesCollection.Add(typeof(CancellationToken), (HttpParameterDescriptor parameter) => new CancellationTokenParameterBinding(parameter));
			parameterBindingRulesCollection.Add(typeof(HttpRequestMessage), (HttpParameterDescriptor parameter) => new HttpRequestParameterBinding(parameter));
			parameterBindingRulesCollection.Add(delegate(HttpParameterDescriptor parameter)
			{
				if (!typeof(HttpContent).IsAssignableFrom(parameter.ParameterType))
				{
					return null;
				}
				return parameter.BindAsError(Error.Format(SRResources.ParameterBindingIllegalType, new object[]
				{
					parameter.ParameterType.Name,
					parameter.ParameterName
				}));
			});
			return parameterBindingRulesCollection;
		}
	}
}
