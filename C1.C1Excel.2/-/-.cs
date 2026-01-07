using System;

namespace \u009C\u008E\u0004
{
	// Token: 0x0200003F RID: 63
	internal class \u008B\u008F\u0004
	{
		// Token: 0x060002CF RID: 719 RVA: 0x000166C4 File Offset: 0x00012EC4
		internal \u008B\u008F\u0004(\u0007\u008F\u0004 code, byte[] buffer)
		{
			this.\u0003 = true;
			this.\u0001 = code;
			this.\u0002 = buffer;
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x000166E4 File Offset: 0x00012EE4
		public \u008B\u008F\u0004(\u009F\u008E\u0004 br)
		{
			this.\u0003 = false;
			this.\u0001 = br.Code;
			this.\u0002 = br.\u009C\u0097\u0004();
		}

		// Token: 0x040002DB RID: 731
		public readonly \u0007\u008F\u0004 \u0001;

		// Token: 0x040002DC RID: 732
		public readonly byte[] \u0002;

		// Token: 0x040002DD RID: 733
		public readonly bool \u0003;
	}
}
