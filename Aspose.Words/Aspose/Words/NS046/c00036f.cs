using System;
using Aspose.Words.NS048;

namespace Aspose.Words.NS046
{
	// Token: 0x020003C8 RID: 968
	internal class c00036f
	{
		// Token: 0x06002295 RID: 8853 RVA: 0x000BA854 File Offset: 0x000B8A54
		internal c00036f(string inputString)
		{
			this.f00139d = inputString;
		}

		// Token: 0x06002296 RID: 8854 RVA: 0x000BA864 File Offset: 0x000B8A64
		internal short m00053f()
		{
			ushort num = 0;
			num |= (ushort)this.m000541();
			num |= (ushort)(this.m000541() << 8);
			return (short)num;
		}

		// Token: 0x06002297 RID: 8855 RVA: 0x000BA88C File Offset: 0x000B8A8C
		internal int m00053d()
		{
			int num = 0;
			num |= (int)this.m000541();
			num |= (int)this.m000541() << 8;
			num |= (int)this.m000541() << 16;
			return num | (int)this.m000541() << 24;
		}

		// Token: 0x06002298 RID: 8856 RVA: 0x000BA8C8 File Offset: 0x000B8AC8
		internal byte m000541()
		{
			byte b = 0;
			b |= (byte)(this.m000a5c() << 4);
			return b | (byte)this.m000a5c();
		}

		// Token: 0x06002299 RID: 8857 RVA: 0x000BA8F0 File Offset: 0x000B8AF0
		internal byte[] m000542(int p0)
		{
			byte[] array = new byte[p0];
			for (int i = 0; i < p0; i++)
			{
				array[i] = this.m000541();
			}
			return array;
		}

		// Token: 0x0600229A RID: 8858 RVA: 0x000BA91C File Offset: 0x000B8B1C
		private int m000a5c()
		{
			if (this.f00010c == this.f00139d.Length)
			{
				return -1;
			}
			return c0003a8.m000adc(this.f00139d[this.f00010c++]);
		}

		// Token: 0x04001DA6 RID: 7590
		private readonly string f00139d;

		// Token: 0x04001DA7 RID: 7591
		private int f00010c;
	}
}
