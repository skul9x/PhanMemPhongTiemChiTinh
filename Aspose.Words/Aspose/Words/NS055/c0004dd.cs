using System;
using System.Collections;
using Aspose.Words.Fields;

namespace Aspose.Words.NS055
{
	// Token: 0x02000464 RID: 1124
	internal class c0004dd : c0004dc
	{
		// Token: 0x170008CE RID: 2254
		// (get) Token: 0x0600285E RID: 10334 RVA: 0x000DED08 File Offset: 0x000DCF08
		internal Hashtable p000079
		{
			get
			{
				return this.f0004fc;
			}
		}

		// Token: 0x0600285F RID: 10335 RVA: 0x000DED10 File Offset: 0x000DCF10
		protected override void OnFieldExtracted(Field field)
		{
			base.OnFieldExtracted(field);
			this.f0004fc[field.Start] = field;
		}

		// Token: 0x040020E9 RID: 8425
		private readonly Hashtable f0004fc = new Hashtable();
	}
}
