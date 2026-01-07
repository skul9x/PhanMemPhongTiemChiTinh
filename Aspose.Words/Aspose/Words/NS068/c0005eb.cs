using System;

namespace Aspose.Words.NS068
{
	// Token: 0x02000574 RID: 1396
	internal abstract class c0005eb
	{
		// Token: 0x17000C1F RID: 3103
		// (get) Token: 0x06003578 RID: 13688 RVA: 0x00124E10 File Offset: 0x00123010
		// (set) Token: 0x06003579 RID: 13689 RVA: 0x00124E18 File Offset: 0x00123018
		public c0005ec p000212
		{
			get
			{
				return this.f000a4c;
			}
			set
			{
				this.f000a4c = value;
			}
		}

		// Token: 0x0600357A RID: 13690
		public abstract void Accept(c0005ed visitor);

		// Token: 0x04002760 RID: 10080
		private c0005ec f000a4c;
	}
}
