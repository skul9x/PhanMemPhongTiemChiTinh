using System;

namespace Aspose.Words.NS068
{
	// Token: 0x0200057C RID: 1404
	internal class c0005f5 : c0005ec
	{
		// Token: 0x060035E4 RID: 13796 RVA: 0x0012591C File Offset: 0x00123B1C
		public override void Accept(c0005ed visitor)
		{
			if (visitor.VisitGroup(this))
			{
				base.Accept(visitor);
			}
		}

		// Token: 0x060035E5 RID: 13797 RVA: 0x00125930 File Offset: 0x00123B30
		protected override bool CanInsert(c0005eb node)
		{
			return true;
		}

		// Token: 0x17000C3F RID: 3135
		// (get) Token: 0x060035E6 RID: 13798 RVA: 0x00125934 File Offset: 0x00123B34
		// (set) Token: 0x060035E7 RID: 13799 RVA: 0x0012593C File Offset: 0x00123B3C
		public object p00048d
		{
			get
			{
				return this.f001afe;
			}
			set
			{
				this.f001afe = value;
			}
		}

		// Token: 0x04002775 RID: 10101
		[NonSerialized]
		private object f001afe;
	}
}
