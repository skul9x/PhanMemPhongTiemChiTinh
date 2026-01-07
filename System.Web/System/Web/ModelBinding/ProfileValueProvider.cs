using System;
using System.Configuration;

namespace System.Web.ModelBinding
{
	// Token: 0x02000682 RID: 1666
	public sealed class ProfileValueProvider : SimpleValueProvider
	{
		// Token: 0x060050E2 RID: 20706 RVA: 0x00116CE6 File Offset: 0x00114EE6
		public ProfileValueProvider(ModelBindingExecutionContext modelBindingExecutionContext) : base(modelBindingExecutionContext)
		{
		}

		// Token: 0x060050E3 RID: 20707 RVA: 0x00116CF0 File Offset: 0x00114EF0
		protected override object FetchValue(string key)
		{
			object result = null;
			try
			{
				result = base.ModelBindingExecutionContext.HttpContext.Profile[key];
			}
			catch (SettingsPropertyNotFoundException)
			{
			}
			return result;
		}
	}
}
