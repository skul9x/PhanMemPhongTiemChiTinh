using System;
using System.Drawing;
using System.IO;
using Aspose.Words.Drawing;
using Aspose.Words.NS003;
using Aspose.Words.NS013;
using Aspose.Words.NS014;

namespace Aspose.Words.NS008
{
	// Token: 0x020000EB RID: 235
	internal class c00022e
	{
		// Token: 0x060009C8 RID: 2504 RVA: 0x00026A74 File Offset: 0x00024C74
		internal c00022e()
		{
			this.f000b23 = 68;
			this.f000b3e = 1000;
			this.f000b3f = 1000;
		}

		// Token: 0x060009C9 RID: 2505 RVA: 0x00026AD4 File Offset: 0x00024CD4
		internal c00022e(BinaryReader reader) : this()
		{
			long position = reader.BaseStream.Position;
			this.f000b22 = reader.ReadInt32();
			this.f000b23 = (int)reader.ReadUInt16();
			this.f000b24 = (enum0000d9)reader.ReadUInt16();
			this.f000b25 = (int)reader.ReadUInt16();
			this.f000b26 = (int)reader.ReadUInt16();
			this.f000b27 = (int)reader.ReadUInt16();
			this.f000b28 = (enum0000d5)reader.ReadUInt16();
			this.f000b29 = (int)reader.ReadUInt16();
			this.f000b2a = (int)reader.ReadUInt16();
			this.f000b2b = (int)reader.ReadUInt16();
			this.f000b2c = (int)reader.ReadUInt16();
			this.f000b2d = (int)reader.ReadUInt16();
			this.f000b2e = (int)reader.ReadUInt16();
			this.f000b2f = (int)reader.ReadUInt16();
			this.f000b30 = (int)reader.ReadUInt16();
			this.f000b3e = (int)reader.ReadUInt16();
			this.f000b3f = (int)reader.ReadUInt16();
			this.f000b31 = (int)reader.ReadInt16();
			this.f000b32 = (int)reader.ReadInt16();
			this.f000b33 = (int)reader.ReadInt16();
			this.f000b34 = (int)reader.ReadInt16();
			int num = (int)reader.ReadUInt16();
			this.f000b35 = (num & 15);
			this.f000b36 = ((num & 16) != 0);
			this.f000b37 = ((num & 32) != 0);
			this.f000b38 = ((num & 64) != 0);
			this.f000b39 = ((num & 128) != 0);
			this.f000b3a = (num & 65280) >> 8;
			c00004a.m00008a(reader, this.f0006da);
			c00004a.m00008a(reader, this.f0006dc);
			c00004a.m00008a(reader, this.f0006db);
			c00004a.m00008a(reader, this.f0006dd);
			this.f000b3b = (int)reader.ReadInt16();
			this.f000b3c = (int)reader.ReadInt16();
			this.f000b3d = (int)reader.ReadInt16();
		}

		// Token: 0x060009CA RID: 2506 RVA: 0x00026CAC File Offset: 0x00024EAC
		internal c00022e(ShapeBase shape) : this()
		{
			if (shape.IsHorizontalRule)
			{
				this.f000b24 = enum0000d9.f000559;
				this.f000b28 = ((shape.ShapeType == ShapeType.Image) ? enum0000d5.f000540 : enum0000d5.f000541);
			}
			else if (shape.IsWordArt)
			{
				this.f000b24 = enum0000d9.f000559;
				this.f000b28 = enum0000d5.f00053d;
			}
			else
			{
				ShapeType shapeType = shape.ShapeType;
				if (shapeType != ShapeType.OleObject)
				{
					if (shapeType == ShapeType.Image)
					{
						Shape shape2 = (Shape)shape;
						this.f000b24 = (shape2.ImageData.IsLinkOnly ? enum0000d9.f00055a : enum0000d9.f000559);
						this.f000b28 = enum0000d5.f00053e;
						goto IL_AF;
					}
					if (shapeType != ShapeType.OleControl)
					{
						this.f000b24 = enum0000d9.f000559;
						this.f000b28 = enum0000d5.f00053c;
						goto IL_AF;
					}
				}
				this.f000b24 = enum0000d9.f000559;
				this.f000b28 = enum0000d5.f00053f;
			}
			IL_AF:
			if (shape.IsTopLevel)
			{
				this.f000b2f = c00026e.m00040b(shape.Width);
				this.f000b30 = c00026e.m00040b(shape.Height);
			}
			else
			{
				this.f000b2f = (int)shape.Width;
				this.f000b30 = (int)shape.Height;
			}
			c0001be p00027b = shape.p00027b;
			this.f0006da = (Border)p00027b.m0006a1(4106);
			this.f0006dc = (Border)p00027b.m0006a1(4107);
			this.f0006db = (Border)p00027b.m0006a1(4108);
			this.f0006dd = (Border)p00027b.m0006a1(4109);
		}

		// Token: 0x060009CB RID: 2507 RVA: 0x00026E10 File Offset: 0x00025010
		internal void m000006(BinaryWriter p0)
		{
			p0.Write(this.f000b22);
			p0.Write((ushort)this.f000b23);
			p0.Write((ushort)this.f000b24);
			p0.Write((ushort)this.f000b25);
			p0.Write((ushort)this.f000b26);
			p0.Write((ushort)this.f000b27);
			p0.Write((ushort)this.f000b28);
			p0.Write((ushort)this.f000b29);
			p0.Write((ushort)this.f000b2a);
			p0.Write((ushort)this.f000b2b);
			p0.Write((ushort)this.f000b2c);
			p0.Write((ushort)this.f000b2d);
			p0.Write((ushort)this.f000b2e);
			p0.Write((ushort)this.f000b2f);
			p0.Write((ushort)this.f000b30);
			p0.Write((ushort)this.f000b3e);
			p0.Write((ushort)this.f000b3f);
			p0.Write((short)this.f000b31);
			p0.Write((short)this.f000b32);
			p0.Write((short)this.f000b33);
			p0.Write((short)this.f000b34);
			int num = 0;
			num |= this.f000b35;
			num |= (this.f000b36 ? 16 : 0);
			num |= (this.f000b37 ? 32 : 0);
			num |= (this.f000b38 ? 64 : 0);
			num |= (this.f000b39 ? 128 : 0);
			num |= this.f000b3a << 8;
			p0.Write((ushort)num);
			c00004a.m00008c(this.f0006da, p0, false);
			c00004a.m00008c(this.f0006dc, p0, false);
			c00004a.m00008c(this.f0006db, p0, false);
			c00004a.m00008c(this.f0006dd, p0, false);
			p0.Write((short)this.f000b3b);
			p0.Write((short)this.f000b3c);
			p0.Write((short)this.f000b3d);
		}

		// Token: 0x060009CC RID: 2508 RVA: 0x00026FEC File Offset: 0x000251EC
		internal void m000743(ShapeBase p0)
		{
			p0.m001379(c00026e.m000806(this.p000197));
			p0.m00137b(c00026e.m000806(this.p000198));
			c00022e.m000744(this.f0006dc, p0, 4107, 924);
			c00022e.m000744(this.f0006da, p0, 4106, 923);
			c00022e.m000744(this.f0006dd, p0, 4109, 926);
			c00022e.m000744(this.f0006db, p0, 4108, 925);
		}

		// Token: 0x060009CD RID: 2509 RVA: 0x00027074 File Offset: 0x00025274
		private static void m000744(Border p0, ShapeBase p1, int p2, int p3)
		{
			c0001be p00027b = p1.p00027b;
			if (p00027b.m000067(p3))
			{
				p0.Color = (Color)p00027b.m0006ed(p3);
				p00027b.m000071(p3);
			}
			p00027b.SetAttr(p2, p0);
		}

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x060009CE RID: 2510 RVA: 0x000270B4 File Offset: 0x000252B4
		internal double p000195
		{
			get
			{
				return (double)this.f000b3e / 1000.0;
			}
		}

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x060009CF RID: 2511 RVA: 0x000270C8 File Offset: 0x000252C8
		internal double p000196
		{
			get
			{
				return (double)this.f000b3f / 1000.0;
			}
		}

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x060009D0 RID: 2512 RVA: 0x000270DC File Offset: 0x000252DC
		internal double p000197
		{
			get
			{
				return (double)this.f000b2f * this.p000195;
			}
		}

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x060009D1 RID: 2513 RVA: 0x000270EC File Offset: 0x000252EC
		internal double p000198
		{
			get
			{
				return (double)this.f000b30 * this.p000196;
			}
		}

		// Token: 0x04000854 RID: 2132
		internal const int f0000d5 = 68;

		// Token: 0x04000855 RID: 2133
		internal const int f000b21 = 1000;

		// Token: 0x04000856 RID: 2134
		internal int f000b22;

		// Token: 0x04000857 RID: 2135
		internal int f000b23;

		// Token: 0x04000858 RID: 2136
		internal enum0000d9 f000b24;

		// Token: 0x04000859 RID: 2137
		private int f000b25;

		// Token: 0x0400085A RID: 2138
		private int f000b26;

		// Token: 0x0400085B RID: 2139
		private int f000b27;

		// Token: 0x0400085C RID: 2140
		internal enum0000d5 f000b28;

		// Token: 0x0400085D RID: 2141
		private int f000b29;

		// Token: 0x0400085E RID: 2142
		private int f000b2a;

		// Token: 0x0400085F RID: 2143
		private int f000b2b;

		// Token: 0x04000860 RID: 2144
		private int f000b2c;

		// Token: 0x04000861 RID: 2145
		private int f000b2d;

		// Token: 0x04000862 RID: 2146
		private int f000b2e;

		// Token: 0x04000863 RID: 2147
		private int f000b2f;

		// Token: 0x04000864 RID: 2148
		private int f000b30;

		// Token: 0x04000865 RID: 2149
		private int f000b31;

		// Token: 0x04000866 RID: 2150
		private int f000b32;

		// Token: 0x04000867 RID: 2151
		private int f000b33;

		// Token: 0x04000868 RID: 2152
		private int f000b34;

		// Token: 0x04000869 RID: 2153
		private int f000b35;

		// Token: 0x0400086A RID: 2154
		private bool f000b36;

		// Token: 0x0400086B RID: 2155
		private bool f000b37;

		// Token: 0x0400086C RID: 2156
		private bool f000b38;

		// Token: 0x0400086D RID: 2157
		private bool f000b39;

		// Token: 0x0400086E RID: 2158
		private int f000b3a;

		// Token: 0x0400086F RID: 2159
		private Border f0006da = new Border();

		// Token: 0x04000870 RID: 2160
		private Border f0006dc = new Border();

		// Token: 0x04000871 RID: 2161
		private Border f0006db = new Border();

		// Token: 0x04000872 RID: 2162
		private Border f0006dd = new Border();

		// Token: 0x04000873 RID: 2163
		private int f000b3b;

		// Token: 0x04000874 RID: 2164
		private int f000b3c;

		// Token: 0x04000875 RID: 2165
		private int f000b3d;

		// Token: 0x04000876 RID: 2166
		private int f000b3e;

		// Token: 0x04000877 RID: 2167
		private int f000b3f;
	}
}
