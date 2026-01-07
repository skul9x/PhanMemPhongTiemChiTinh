using System;
using System.Globalization;

namespace System.Web.ModelBinding
{
	// Token: 0x02000664 RID: 1636
	public sealed class QueryStringValueProvider : NameValueCollectionValueProvider
	{
		// Token: 0x06005036 RID: 20534 RVA: 0x00115013 File Offset: 0x00113213
		public QueryStringValueProvider(ModelBindingExecutionContext modelBindingExecutionContext) : this(modelBindingExecutionContext, modelBindingExecutionContext.HttpContext.Request.Unvalidated)
		{
		}

		// Token: 0x06005037 RID: 20535 RVA: 0x0011502C File Offset: 0x0011322C
		internal QueryStringValueProvider(ModelBindingExecutionContext modelBindingExecutionContext, UnvalidatedRequestValuesBase unvalidatedValues) : base(modelBindingExecutionContext.HttpContext.Request.QueryString, unvalidatedValues.QueryString, CultureInfo.InvariantCulture)
		{
		}
	}
}
