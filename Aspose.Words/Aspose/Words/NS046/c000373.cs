using System;
using System.IO;
using System.Text;
using Aspose.Words.Drawing;
using Aspose.Words.NS013;
using Aspose.Words.NS014;
using Aspose.Words.NS041;

namespace Aspose.Words.NS046
{
	// Token: 0x020003CC RID: 972
	internal class c000373 : c00037c
	{
		// Token: 0x060022AA RID: 8874 RVA: 0x000BAE44 File Offset: 0x000B9044
		internal c000373(c000395 context) : base(context)
		{
			this.f001ebf = true;
		}

		// Token: 0x060022AB RID: 8875 RVA: 0x000BAE54 File Offset: 0x000B9054
		internal c000373(c000395 context, Shape shape) : base(context)
		{
			this.f00012c = shape;
			this.f001ebf = false;
		}

		// Token: 0x060022AC RID: 8876 RVA: 0x000BAE6C File Offset: 0x000B906C
		internal override void m000a49(c000389 p0)
		{
			enum00039f p00000a = base.p000276.p00000a;
			if (p00000a == enum00039f.f000e75)
			{
				this.m001323();
				return;
			}
			if (p00000a != enum00039f.f001433)
			{
				base.m000a49(p0);
				return;
			}
			this.f001ec0 = true;
		}

		// Token: 0x060022AD RID: 8877 RVA: 0x000BAEA8 File Offset: 0x000B90A8
		internal override void m000a4a()
		{
			enum00039f p00000a = base.p000276.p00000a;
			if (p00000a == enum00039f.f000e75)
			{
				this.m001324();
				return;
			}
			if (p00000a != enum00039f.f001433)
			{
				base.m000a4a();
				return;
			}
			this.f001ec0 = false;
		}

		// Token: 0x060022AE RID: 8878 RVA: 0x000BAEE4 File Offset: 0x000B90E4
		private void m001323()
		{
			if (this.f001ebf)
			{
				this.f00012c = new Shape(base.p00001f);
				this.f00012c.WrapType = WrapType.Inline;
				base.p000277.m000ab0(this.f00012c);
			}
			if (!this.f00012c.p0001bb)
			{
				this.f00012c.m001378(ShapeType.OleObject);
			}
		}

		// Token: 0x060022AF RID: 8879 RVA: 0x000BAF44 File Offset: 0x000B9144
		private void m001324()
		{
			if (!this.p0005ff.IsLink && this.p0005ff.p0002e7 == null)
			{
				this.m001325();
			}
			if (this.f001ebf)
			{
				base.p000277.m000ab1(this.f00012c);
			}
		}

		// Token: 0x060022B0 RID: 8880 RVA: 0x000BAF80 File Offset: 0x000B9180
		private void m001325()
		{
			this.f00012c.m001378(ShapeType.Image);
			this.f00012c.p00027b.m000071(4116);
			this.f00012c.p00027b.m000071(4119);
			this.f00012c.p00027b.m000071(826);
			this.f00012c.p00027b.m000071(4118);
			this.f00012c.p00027b.m000071(4112);
			this.f00012c.p00027b.m000071(4114);
			this.f00012c.p00027b.m000071(4115);
			this.f00012c.p00027b.m000071(267);
		}

		// Token: 0x060022B1 RID: 8881 RVA: 0x000BB044 File Offset: 0x000B9244
		internal override void m000a4d(c000389 p0)
		{
			string key;
			switch (key = p0.m000a76())
			{
			case "\\objocx":
				this.f00012c.m001378(ShapeType.OleControl);
				return;
			case "\\objlink":
				this.p0005ff.SourceFullName = " ";
				return;
			case "\\objautlink":
				this.p0005ff.SourceFullName = " ";
				this.p0005ff.AutoUpdate = true;
				return;
			case "\\objw":
				this.f00012c.m001379(c00026e.m000806(p0.m000a81()));
				return;
			case "\\objh":
				this.f00012c.m00137b(c00026e.m000806(p0.m000a81()));
				return;
			case "\\rsltbmp":
				this.p0005ff.p0002e9 = enum0001fb.f000ab7;
				return;
			case "\\rslttxt":
				this.p0005ff.p0002e9 = enum0001fb.f000aba;
				return;
			case "\\rsltmerge":
				this.p0005ff.p0002e9 = enum0001fb.f000abb;
				return;
			case "\\rslthtml":
				this.p0005ff.p0002e9 = enum0001fb.f000ab8;
				return;
			case "\\rsltrtf":
				this.p0005ff.p0002e9 = enum0001fb.f000ab9;
				return;
			}
			if (this.m001326())
			{
				base.m000a4d(p0);
			}
		}

		// Token: 0x060022B2 RID: 8882 RVA: 0x000BB1F8 File Offset: 0x000B93F8
		private bool m001326()
		{
			return this.f001ec0 && this.p0005ff != null && !this.p0005ff.IsLink && this.p0005ff.p0002e9 == enum0001fb.f000ab9;
		}

		// Token: 0x060022B3 RID: 8883 RVA: 0x000BB230 File Offset: 0x000B9430
		internal override void m000a4e(c000389 p0)
		{
			switch (base.p000276.p00000a)
			{
			case enum00039f.f001431:
				this.p0005ff.ProgId = p0.m000a80();
				return;
			case enum00039f.f001432:
				this.m001327(p0);
				return;
			default:
				if (this.m001326())
				{
					base.m000a4e(p0);
				}
				return;
			}
		}

		// Token: 0x060022B4 RID: 8884 RVA: 0x000BB288 File Offset: 0x000B9488
		private void m001327(c000389 p0)
		{
			byte[] array = p0.m000a77();
			using (BinaryReader binaryReader = new BinaryReader(new MemoryStream(array), Encoding.ASCII))
			{
				binaryReader.ReadInt32();
				int num = binaryReader.ReadInt32();
				binaryReader.ReadInt32();
				string progId = c000373.m0006bb(binaryReader);
				if (!c0001c3.m00064e(this.p0005ff.ProgId))
				{
					this.p0005ff.ProgId = progId;
				}
				switch (num)
				{
				case 1:
					this.m001329(binaryReader);
					break;
				case 2:
					this.m001328(array, binaryReader);
					break;
				}
			}
		}

		// Token: 0x060022B5 RID: 8885 RVA: 0x000BB32C File Offset: 0x000B952C
		private void m001328(byte[] p0, BinaryReader p1)
		{
			p1.BaseStream.Position += 8L;
			int count = p1.ReadInt32();
			int num = (int)p1.ReadInt16();
			if (num == 2)
			{
				c000373.m0006bb(p1);
				c000373.m0006bb(p1);
				p1.ReadInt32();
				p1.ReadInt32();
				c000373.m0006bb(p1);
				count = p1.ReadInt32();
			}
			else
			{
				p1.BaseStream.Position -= 2L;
			}
			if (p1.ReadUInt64() == 16220472316735377360UL)
			{
				MemoryStream stream = new MemoryStream(p0, (int)p1.BaseStream.Position - 8, count);
				c0001f5 c0001f = new c0001f5(stream);
				this.p0005ff.p0002e7 = new c0001f0(base.p000275.m00133f(), c0001f.p00016e);
				if (this.p0005ff.IsLink)
				{
					MemoryStream input = (MemoryStream)c0001f.p00016e["\u0003LinkInfo"];
					BinaryReader binaryReader = new BinaryReader(input, Encoding.ASCII);
					int p2 = (int)binaryReader.ReadInt16();
					this.p0005ff.SourceFullName = c000373.m00132a(binaryReader, p2);
					int p3 = (int)binaryReader.ReadInt16();
					this.p0005ff.SourceItem = c000373.m00132a(binaryReader, p3);
				}
			}
		}

		// Token: 0x060022B6 RID: 8886 RVA: 0x000BB460 File Offset: 0x000B9660
		private void m001329(BinaryReader p0)
		{
			p0.ReadInt32();
			this.p0005ff.SourceFullName = c000373.m0006bb(p0);
			p0.ReadInt32();
			this.p0005ff.SourceItem = c000373.m0006bb(p0);
		}

		// Token: 0x060022B7 RID: 8887 RVA: 0x000BB494 File Offset: 0x000B9694
		private static string m00132a(BinaryReader p0, int p1)
		{
			return new string(p0.ReadChars(p1));
		}

		// Token: 0x060022B8 RID: 8888 RVA: 0x000BB4A4 File Offset: 0x000B96A4
		private static string m0006bb(BinaryReader p0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (;;)
			{
				char c = p0.ReadChar();
				if (c == '\0')
				{
					break;
				}
				stringBuilder.Append(c);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060022B9 RID: 8889 RVA: 0x000BB4D4 File Offset: 0x000B96D4
		internal override c00036c m000a4f(c00039e p0)
		{
			switch (p0.p00000a)
			{
			case enum00039f.f0008eb:
				return new c00036b(base.p000275, this.f00012c);
			case enum00039f.f001431:
			case enum00039f.f001433:
				return this;
			case enum00039f.f001432:
				if (base.p000276.p00000a != enum00039f.f000e75)
				{
					return null;
				}
				return this;
			}
			return base.m000a4f(p0);
		}

		// Token: 0x170007AF RID: 1967
		// (get) Token: 0x060022BA RID: 8890 RVA: 0x000BB540 File Offset: 0x000B9740
		private OleFormat p0005ff
		{
			get
			{
				return this.f00012c.OleFormat;
			}
		}

		// Token: 0x04001DAE RID: 7598
		private const ulong f000a54 = 16220472316735377360UL;

		// Token: 0x04001DAF RID: 7599
		private Shape f00012c;

		// Token: 0x04001DB0 RID: 7600
		private bool f001ebf;

		// Token: 0x04001DB1 RID: 7601
		private bool f001ec0;
	}
}
