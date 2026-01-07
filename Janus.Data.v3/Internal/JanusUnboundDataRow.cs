using System;

namespace Janus.Data.Internal
{
	// Token: 0x02000016 RID: 22
	public class JanusUnboundDataRow
	{
		// Token: 0x0600012E RID: 302 RVA: 0x000056B9 File Offset: 0x000046B9
		public JanusUnboundDataRow(object bookmark)
		{
			this.a = bookmark;
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x0600012F RID: 303 RVA: 0x000056C8 File Offset: 0x000046C8
		public object Bookmark
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x0400004D RID: 77
		internal JNSO a;

		// Token: 0x0400004E RID: 78
		private object a;
	}
}
