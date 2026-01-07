using System;

namespace Janus.Windows.Ribbon
{
	// Token: 0x0200003D RID: 61
	internal class JNSCO
	{
		// Token: 0x060007B9 RID: 1977 RVA: 0x00036975 File Offset: 0x00034B75
		public JNSCO(JNSD item)
		{
			this.a = item;
		}

		// Token: 0x060007BA RID: 1978 RVA: 0x00036984 File Offset: 0x00034B84
		public JNSCO(CommandBase command)
		{
			this.a = command;
		}

		// Token: 0x060007BB RID: 1979 RVA: 0x00036993 File Offset: 0x00034B93
		public JNSCO(RibbonTab tab)
		{
			this.a = tab;
		}

		// Token: 0x060007BC RID: 1980 RVA: 0x000369A2 File Offset: 0x00034BA2
		public CommandBase a()
		{
			return this.a;
		}

		// Token: 0x060007BD RID: 1981 RVA: 0x000369AA File Offset: 0x00034BAA
		public JNSD a()
		{
			return this.a;
		}

		// Token: 0x040004BD RID: 1213
		private JNSD a;

		// Token: 0x040004BE RID: 1214
		private CommandBase a;

		// Token: 0x040004BF RID: 1215
		private RibbonTab a;
	}
}
