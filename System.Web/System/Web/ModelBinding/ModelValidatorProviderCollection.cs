using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace System.Web.ModelBinding
{
	// Token: 0x02000661 RID: 1633
	public class ModelValidatorProviderCollection : Collection<ModelValidatorProvider>
	{
		// Token: 0x0600502A RID: 20522 RVA: 0x00114E54 File Offset: 0x00113054
		public ModelValidatorProviderCollection()
		{
		}

		// Token: 0x0600502B RID: 20523 RVA: 0x00114E5C File Offset: 0x0011305C
		public ModelValidatorProviderCollection(IList<ModelValidatorProvider> list) : base(list)
		{
		}

		// Token: 0x0600502C RID: 20524 RVA: 0x00114E65 File Offset: 0x00113065
		protected override void InsertItem(int index, ModelValidatorProvider item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			base.InsertItem(index, item);
		}

		// Token: 0x0600502D RID: 20525 RVA: 0x00114E7D File Offset: 0x0011307D
		protected override void SetItem(int index, ModelValidatorProvider item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			base.SetItem(index, item);
		}

		// Token: 0x0600502E RID: 20526 RVA: 0x00114E98 File Offset: 0x00113098
		public IEnumerable<ModelValidator> GetValidators(ModelMetadata metadata, ModelBindingExecutionContext context)
		{
			return this.SelectMany((ModelValidatorProvider provider) => provider.GetValidators(metadata, context));
		}
	}
}
