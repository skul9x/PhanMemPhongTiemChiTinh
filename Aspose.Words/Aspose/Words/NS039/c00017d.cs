using System;
using System.Collections;
using System.Drawing;

namespace Aspose.Words.NS039
{
	// Token: 0x02000363 RID: 867
	internal class c00017d : i0001d7
	{
		// Token: 0x06001EF8 RID: 7928 RVA: 0x000A6EAC File Offset: 0x000A50AC
		internal void m000697(c000197 p0)
		{
			p0.ReadInt16();
			p0.ReadInt16();
			p0.ReadInt32();
			p0.ReadInt16();
			int num = (int)p0.ReadInt16();
			p0.ReadInt16();
			this.f001e5d = p0.m000549();
			this.f001e5e.Clear();
			for (int i = 0; i < num; i++)
			{
				int num2 = (int)p0.ReadUInt16();
				int num3 = (int)p0.ReadUInt16();
				int num4 = (int)p0.ReadUInt16();
				for (int j = 0; j < num2; j++)
				{
					int num5 = (int)p0.ReadUInt16();
					int num6 = (int)p0.ReadUInt16();
					this.f001e5e.Add(new RectangleF((float)num5, (float)num3, (float)(num6 - num5), (float)(num4 - num3)));
				}
				p0.ReadUInt16();
			}
		}

		// Token: 0x06001EF9 RID: 7929 RVA: 0x000A6F6C File Offset: 0x000A516C
		internal void m000698(c000198 p0)
		{
			p0.ReadInt32();
			p0.ReadInt32();
			int num = p0.ReadInt32();
			p0.ReadInt32();
			this.f001e5d = p0.m00054f();
			this.f001e5e.Clear();
			for (int i = 0; i < num; i++)
			{
				this.f001e5e.Add(p0.m00054f());
			}
		}

		// Token: 0x17000715 RID: 1813
		// (get) Token: 0x06001EFA RID: 7930 RVA: 0x000A6FD0 File Offset: 0x000A51D0
		public enum00018a p00000a
		{
			get
			{
				return enum00018a.f0007c2;
			}
		}

		// Token: 0x17000716 RID: 1814
		// (get) Token: 0x06001EFB RID: 7931 RVA: 0x000A6FD4 File Offset: 0x000A51D4
		// (set) Token: 0x06001EFC RID: 7932 RVA: 0x000A6FDC File Offset: 0x000A51DC
		public uint p000144
		{
			get
			{
				return this.f000925;
			}
			set
			{
				this.f000925 = value;
			}
		}

		// Token: 0x17000717 RID: 1815
		// (get) Token: 0x06001EFD RID: 7933 RVA: 0x000A6FE8 File Offset: 0x000A51E8
		// (set) Token: 0x06001EFE RID: 7934 RVA: 0x000A6FF0 File Offset: 0x000A51F0
		internal RectangleF p000132
		{
			get
			{
				return this.f001e5d;
			}
			set
			{
				this.f001e5d = value;
			}
		}

		// Token: 0x17000718 RID: 1816
		// (get) Token: 0x06001EFF RID: 7935 RVA: 0x000A6FFC File Offset: 0x000A51FC
		internal ArrayList p00057f
		{
			get
			{
				return this.f001e5e;
			}
		}

		// Token: 0x04001A03 RID: 6659
		private uint f000925;

		// Token: 0x04001A04 RID: 6660
		private RectangleF f001e5d;

		// Token: 0x04001A05 RID: 6661
		private readonly ArrayList f001e5e = new ArrayList();
	}
}
