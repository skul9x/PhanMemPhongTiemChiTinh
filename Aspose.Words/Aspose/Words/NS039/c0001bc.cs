using System;
using System.Drawing;
using System.IO;

namespace Aspose.Words.NS039
{
	// Token: 0x0200036D RID: 877
	internal class c0001bc
	{
		// Token: 0x06001FC4 RID: 8132 RVA: 0x000A97C4 File Offset: 0x000A79C4
		internal c0001bc()
		{
		}

		// Token: 0x06001FC5 RID: 8133 RVA: 0x000A97CC File Offset: 0x000A79CC
		internal void m00001a(BinaryReader p0)
		{
			this.f000924 = p0.ReadUInt32();
			this.f000925 = p0.ReadUInt16();
			this.f000926 = p0.ReadInt16();
			this.f000927 = p0.ReadInt16();
			this.f000928 = p0.ReadInt16();
			this.f000929 = p0.ReadInt16();
			this.f00092a = p0.ReadUInt16();
			this.f00092b = p0.ReadUInt32();
			this.f00092c = p0.ReadUInt16();
			this.m000606();
		}

		// Token: 0x06001FC6 RID: 8134 RVA: 0x000A984C File Offset: 0x000A7A4C
		private void m000606()
		{
			ushort num = 0;
			num ^= (ushort)(this.f000924 & 65535U);
			num ^= (ushort)((this.f000924 & 4294901760U) >> 16);
			num ^= this.f000925;
			num ^= (ushort)this.f000926;
			num ^= (ushort)this.f000927;
			num ^= (ushort)this.f000928;
			num ^= (ushort)this.f000929;
			num ^= this.f00092a;
			num ^= (ushort)(this.f00092b & 65535U);
			num ^= (ushort)((this.f00092b & 4294901760U) >> 16);
			if (num != this.f00092c)
			{
				throw new InvalidOperationException(string.Intern("Metafile checksum is invalid."));
			}
		}

		// Token: 0x17000742 RID: 1858
		// (get) Token: 0x06001FC7 RID: 8135 RVA: 0x000A9900 File Offset: 0x000A7B00
		internal bool p000131
		{
			get
			{
				return this.f000928 - this.f000926 > 0 && this.f000929 - this.f000927 > 0;
			}
		}

		// Token: 0x17000743 RID: 1859
		// (get) Token: 0x06001FC8 RID: 8136 RVA: 0x000A9924 File Offset: 0x000A7B24
		internal Rectangle p000132
		{
			get
			{
				return new Rectangle(0, 0, (int)(this.f000928 - this.f000926), (int)(this.f000929 - this.f000927));
			}
		}

		// Token: 0x17000744 RID: 1860
		// (get) Token: 0x06001FC9 RID: 8137 RVA: 0x000A9948 File Offset: 0x000A7B48
		internal int p000133
		{
			get
			{
				return (int)this.f00092a;
			}
		}

		// Token: 0x04001A35 RID: 6709
		private uint f000924;

		// Token: 0x04001A36 RID: 6710
		private ushort f000925;

		// Token: 0x04001A37 RID: 6711
		private short f000926;

		// Token: 0x04001A38 RID: 6712
		private short f000927;

		// Token: 0x04001A39 RID: 6713
		private short f000928;

		// Token: 0x04001A3A RID: 6714
		private short f000929;

		// Token: 0x04001A3B RID: 6715
		private ushort f00092a;

		// Token: 0x04001A3C RID: 6716
		private uint f00092b;

		// Token: 0x04001A3D RID: 6717
		private ushort f00092c;
	}
}
