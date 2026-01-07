using System;
using Aspose.Words.Fields;

namespace Aspose.Words.NS055
{
	// Token: 0x02000451 RID: 1105
	internal class c0004c8 : c0004dc
	{
		// Token: 0x17000889 RID: 2185
		// (get) Token: 0x060027AE RID: 10158 RVA: 0x000DD718 File Offset: 0x000DB918
		internal c0004db p000079
		{
			get
			{
				return this.f0004fc;
			}
		}

		// Token: 0x060027AF RID: 10159 RVA: 0x000DD720 File Offset: 0x000DB920
		protected override void OnFieldExtracted(Field field)
		{
			base.OnFieldExtracted(field);
			this.f0004fc.Add(field);
		}

		// Token: 0x040020B3 RID: 8371
		private readonly c0004db f0004fc = new c0004db();
	}
}
