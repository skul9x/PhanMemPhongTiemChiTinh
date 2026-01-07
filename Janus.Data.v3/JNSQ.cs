using System;

namespace Janus.Data
{
	// Token: 0x0200000D RID: 13
	internal class JNSQ : TableListHolderRow
	{
		// Token: 0x060000CF RID: 207 RVA: 0x00004DDC File Offset: 0x00003DDC
		internal JNSQ(DataSourceManager manager, IJanusTable table) : base(table)
		{
			this.a = manager;
			base.a(false);
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060000D0 RID: 208 RVA: 0x00004DF3 File Offset: 0x00003DF3
		public override DataSourceManager DataSourceManager
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x04000038 RID: 56
		private new DataSourceManager a;
	}
}
