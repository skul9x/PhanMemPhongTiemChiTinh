using System;
using System.Globalization;

namespace System.Web.ModelBinding
{
	// Token: 0x0200064E RID: 1614
	public sealed class FormValueProvider : NameValueCollectionValueProvider
	{
		// Token: 0x06004F8F RID: 20367 RVA: 0x001143ED File Offset: 0x001125ED
		public FormValueProvider(ModelBindingExecutionContext modelBindingExecutionContext) : this(modelBindingExecutionContext, modelBindingExecutionContext.HttpContext.Request.Unvalidated)
		{
		}

		// Token: 0x06004F90 RID: 20368 RVA: 0x00114406 File Offset: 0x00112606
		internal FormValueProvider(ModelBindingExecutionContext modelBindingExecutionContext, UnvalidatedRequestValuesBase unvalidatedValues) : base(modelBindingExecutionContext.HttpContext.Request.Form, unvalidatedValues.Form, CultureInfo.CurrentCulture)
		{
		}
	}
}
