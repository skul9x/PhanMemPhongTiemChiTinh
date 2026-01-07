using System;

namespace \u009C\u008E\u0004
{
	// Token: 0x0200000E RID: 14
	internal class \u0002\u008F\u0004
	{
		// Token: 0x060000BB RID: 187 RVA: 0x00008C90 File Offset: 0x00005490
		internal \u0002\u008F\u0004(\u0008\u008F\u0004 streamType)
		{
			this.\u0002 = 1536;
			this.\u0003 = (short)streamType;
			this.\u0004 = 3515;
			this.\u0005 = 1996;
			this.\u0006 = 16577U;
			this.\u0007 = 262U;
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00008CE4 File Offset: 0x000054E4
		internal \u0002\u008F\u0004(\u009F\u008E\u0004 br)
		{
			this.\u0002 = br.\u009F\u0097\u0004();
			this.\u0003 = br.\u009F\u0097\u0004();
			if (br.\u0004 >= 4)
			{
				this.\u0004 = br.\u009F\u0097\u0004();
				this.\u0005 = br.\u009F\u0097\u0004();
			}
			if (br.\u0004 >= 16)
			{
				this.\u0006 = br.\u0003\u0098\u0004();
				this.\u0007 = br.\u0003\u0098\u0004();
			}
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00008D54 File Offset: 0x00005554
		internal void Save(\u0001\u008F\u0004 bw)
		{
			bw.\u0005\u0093\u0002(\u0007\u008F\u0004.\u0001);
			bw.Write(this.\u0002);
			bw.Write(this.\u0003);
			bw.Write(this.\u0004);
			bw.Write(this.\u0005);
			bw.Write(this.\u0006);
			bw.Write(this.\u0007);
			bw.Close();
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060000BE RID: 190 RVA: 0x00008DBC File Offset: 0x000055BC
		internal \u0008\u008F\u0004 StreamType
		{
			get
			{
				return (\u0008\u008F\u0004)this.\u0003;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060000BF RID: 191 RVA: 0x00008DC4 File Offset: 0x000055C4
		internal bool IsExcel97
		{
			get
			{
				return this.\u0002 == 1536;
			}
		}

		// Token: 0x04000038 RID: 56
		private const short \u0001 = 16;

		// Token: 0x04000039 RID: 57
		private short \u0002;

		// Token: 0x0400003A RID: 58
		private short \u0003;

		// Token: 0x0400003B RID: 59
		private short \u0004;

		// Token: 0x0400003C RID: 60
		private short \u0005;

		// Token: 0x0400003D RID: 61
		private uint \u0006;

		// Token: 0x0400003E RID: 62
		private uint \u0007;
	}
}
