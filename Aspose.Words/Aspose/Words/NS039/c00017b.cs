using System;
using System.Drawing;
using System.IO;

namespace Aspose.Words.NS039
{
	// Token: 0x02000361 RID: 865
	internal class c00017b
	{
		// Token: 0x06001ECF RID: 7887 RVA: 0x000A6CC4 File Offset: 0x000A4EC4
		internal c00017b()
		{
		}

		// Token: 0x06001ED0 RID: 7888 RVA: 0x000A6CCC File Offset: 0x000A4ECC
		internal void m00001a(BinaryReader p0)
		{
			p0.ReadUInt32();
			uint num = p0.ReadUInt32();
			int left = p0.ReadInt32();
			int top = p0.ReadInt32();
			int right = p0.ReadInt32();
			int bottom = p0.ReadInt32();
			this.f000746 = Rectangle.FromLTRB(left, top, right, bottom);
			left = p0.ReadInt32();
			top = p0.ReadInt32();
			right = p0.ReadInt32();
			bottom = p0.ReadInt32();
			this.f000747 = Rectangle.FromLTRB(left, top, right, bottom);
			p0.ReadUInt32();
			p0.ReadUInt32();
			p0.ReadUInt32();
			p0.ReadUInt32();
			p0.ReadUInt16();
			p0.ReadUInt16();
			p0.ReadUInt32();
			p0.ReadUInt32();
			p0.ReadUInt32();
			this.f000748 = p0.ReadInt32();
			this.f000749 = p0.ReadInt32();
			this.f00074a = p0.ReadInt32();
			this.f00074b = p0.ReadInt32();
			p0.BaseStream.Position = (long)((ulong)num);
		}

		// Token: 0x17000710 RID: 1808
		// (get) Token: 0x06001ED1 RID: 7889 RVA: 0x000A6DC0 File Offset: 0x000A4FC0
		internal Rectangle p0000f6
		{
			get
			{
				return this.f000746;
			}
		}

		// Token: 0x17000711 RID: 1809
		// (get) Token: 0x06001ED2 RID: 7890 RVA: 0x000A6DC8 File Offset: 0x000A4FC8
		internal Rectangle p0000f9
		{
			get
			{
				return this.f000747;
			}
		}

		// Token: 0x17000712 RID: 1810
		// (get) Token: 0x06001ED3 RID: 7891 RVA: 0x000A6DD0 File Offset: 0x000A4FD0
		internal Rectangle p0000fa
		{
			get
			{
				return new Rectangle(this.m0004b1((float)this.f000747.X), this.m0004b1((float)this.f000747.Y), this.m0004b1((float)this.f000747.Width), this.m0004b1((float)this.f000747.Height));
			}
		}

		// Token: 0x06001ED4 RID: 7892 RVA: 0x000A6E2C File Offset: 0x000A502C
		private int m0004b1(float p0)
		{
			return (int)Math.Round((double)(p0 * (float)this.f000748 / ((float)this.f00074a * 100f)));
		}

		// Token: 0x17000713 RID: 1811
		// (get) Token: 0x06001ED5 RID: 7893 RVA: 0x000A6E4C File Offset: 0x000A504C
		internal float p0000f4
		{
			get
			{
				return (float)((double)this.f000748 / ((double)this.f00074a / 25.4));
			}
		}

		// Token: 0x17000714 RID: 1812
		// (get) Token: 0x06001ED6 RID: 7894 RVA: 0x000A6E68 File Offset: 0x000A5068
		internal float p0000f5
		{
			get
			{
				return (float)((double)this.f000749 / ((double)this.f00074b / 25.4));
			}
		}

		// Token: 0x040019FD RID: 6653
		private Rectangle f000746;

		// Token: 0x040019FE RID: 6654
		private Rectangle f000747;

		// Token: 0x040019FF RID: 6655
		private int f000748;

		// Token: 0x04001A00 RID: 6656
		private int f000749;

		// Token: 0x04001A01 RID: 6657
		private int f00074a;

		// Token: 0x04001A02 RID: 6658
		private int f00074b;
	}
}
