using System;

namespace \u009C\u008E\u0004
{
	// Token: 0x0200000F RID: 15
	internal class \u0003\u008F\u0004
	{
		// Token: 0x060000C0 RID: 192 RVA: 0x00008DD4 File Offset: 0x000055D4
		internal \u0003\u008F\u0004(\u009F\u008E\u0004 br)
		{
			this.\u0001 = br.\u0005\u0098\u0004();
			this.\u0002 = br.ReadByte();
			this.\u0003 = br.ReadByte();
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00008E00 File Offset: 0x00005600
		internal \u0003\u008F\u0004(uint ixfe, int isstyBuiltIn, int iLevel)
		{
			this.\u0001 = (ushort)ixfe;
			this.\u0002 = (byte)isstyBuiltIn;
			this.\u0003 = (byte)iLevel;
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00008E20 File Offset: 0x00005620
		internal void Save(\u0001\u008F\u0004 bw)
		{
			bw.\u0005\u0093\u0002(\u0007\u008F\u0004.\u0005);
			bw.Write(this.\u0001);
			bw.Write(this.\u0002);
			bw.Write(this.\u0003);
			bw.Close();
		}

		// Token: 0x0400003F RID: 63
		internal ushort \u0001;

		// Token: 0x04000040 RID: 64
		internal byte \u0002;

		// Token: 0x04000041 RID: 65
		internal byte \u0003;
	}
}
