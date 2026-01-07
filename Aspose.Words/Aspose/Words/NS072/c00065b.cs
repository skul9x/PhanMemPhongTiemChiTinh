using System;
using System.Drawing;
using System.IO;
using Aspose.Words.NS038;

namespace Aspose.Words.NS072
{
	// Token: 0x020005DB RID: 1499
	internal class c00065b : c00065c
	{
		// Token: 0x060039EE RID: 14830 RVA: 0x001363A0 File Offset: 0x001345A0
		internal c00065b(c000624 context, c000659 imageProxy) : base(context)
		{
			this.f001cbd = imageProxy;
			this.f001f7d = null;
			this.f001f7f = false;
			this.f0006c7 = this.f000129.p0004e8.p0004d6;
			if (this.f0006c7 == enum00061d.f00009e)
			{
				enum0002b8 enum0002b = c0001c1.m000607(imageProxy.p00003d);
				if (enum0002b == enum0002b8.f000b9c)
				{
					this.f0006c7 = enum00061d.f000b9c;
					return;
				}
				this.f0006c7 = enum00061d.f001ba2;
			}
		}

		// Token: 0x060039EF RID: 14831 RVA: 0x00136408 File Offset: 0x00134608
		private c00065b(c00065b parent) : base(parent.f000129)
		{
			this.f001cbd = parent.f001cbd;
			this.f001f7d = parent.f001f7d;
			this.f001f7f = true;
			this.f0006c7 = enum00061d.f00009e;
		}

		// Token: 0x060039F0 RID: 14832 RVA: 0x0013643C File Offset: 0x0013463C
		public override void WriteToPdf(c000621 writer)
		{
			try
			{
				if (this.f001f7d == null)
				{
					this.f001f7d = this.f001cbd.m0011bb();
				}
				if (this.p0006a1)
				{
					this.m0013eb();
				}
				else
				{
					byte[] array = this.f001f7f ? this.f001f7d.f001c88 : this.f001f7d.f001c87;
					base.m000006(array, 0, array.Length);
				}
				base.WriteToPdf(writer);
				if (this.f001f7e != null)
				{
					this.f001f7e.WriteToPdf(writer);
				}
				if (this.f001f80 != null)
				{
					this.f001f80.WriteToPdf(writer);
				}
				this.f001f7d = null;
			}
			catch (Exception)
			{
				writer.m0013e4(this);
				writer.m0007c7("<</Type/XObject/Subtype/Image/Width 1/Height 1/ColorSpace/DeviceRGB/BitsPerComponent 8/Length 3>>");
				writer.m0007c7("stream");
				writer.m0007c7("ÿÿÿ");
				writer.m0007c7("endstream");
				writer.m0013e5();
			}
		}

		// Token: 0x060039F1 RID: 14833 RVA: 0x00136524 File Offset: 0x00134724
		private void m0013eb()
		{
			using (Bitmap bitmap = (Bitmap)Image.FromStream(new MemoryStream(this.f001cbd.p00003d)))
			{
				switch (this.f0006c7)
				{
				case enum00061d.f000b9c:
					c00014b.m0003e3(bitmap, base.p000110, this.f000129.p0004e8.p0004d7);
					break;
				case enum00061d.f0006cb:
					c00014b.m0003e4(bitmap, base.p000110, enum00014d.f0006cb, false);
					break;
				case enum00061d.f0006cc:
					c00014b.m0003e4(bitmap, base.p000110, enum00014d.f0006cc, false);
					break;
				default:
					throw new InvalidOperationException(string.Intern("Unknown image compression."));
				}
			}
		}

		// Token: 0x060039F2 RID: 14834 RVA: 0x001365D8 File Offset: 0x001347D8
		internal override void m001162(c000621 p0)
		{
			p0.m00113a("/Type", "/XObject");
			p0.m00113a("/Subtype", "/Image");
			p0.m00113a("/Width", this.f001f7d.f000a46);
			p0.m00113a("/Height", this.f001f7d.f000c1c);
			this.m00114f(p0);
			p0.m00113a("/BitsPerComponent", this.m0013e8());
			if (!this.f000129.p0004ea && !this.f001f7f && this.f001f7d.f001c86)
			{
				this.f001f80 = new c00065b(this);
				p0.m00113a("/SMask", this.f001f80.p0004e4);
			}
		}

		// Token: 0x060039F3 RID: 14835 RVA: 0x00136690 File Offset: 0x00134890
		internal override c000631 m00116e()
		{
			if (this.f001f7f)
			{
				return new c000635
				{
					p00050a = 8,
					p00034f = this.f001f7d.f000a46,
					p000502 = 1,
					p00050b = true
				};
			}
			switch (this.f0006c7)
			{
			case enum00061d.f0000e3:
				return null;
			case enum00061d.f0006c9:
				return new c00063a();
			case enum00061d.f001ba2:
				return new c000632();
			case enum00061d.f001ba3:
			case enum00061d.f001ba4:
				if (this.f000129.p0004ea)
				{
					return new c000632();
				}
				return new c000635
				{
					p00050a = this.m0013e8(),
					p00034f = this.f001f7d.f000a46,
					p000502 = this.m0013ed().p000502,
					p00050b = (this.f0006c7 == enum00061d.f001ba3)
				};
			case enum00061d.f000b9c:
				return new c000662();
			case enum00061d.f0006cb:
			case enum00061d.f0006cc:
			{
				c00065d c00065d = new c00065d(this.f0006c7);
				c00065d.m0011bc(this.f001f7d.f000a46, this.f001f7d.f000c1c);
				return c00065d;
			}
			default:
				throw new InvalidOperationException("Unknown image compression filter type.");
			}
		}

		// Token: 0x060039F4 RID: 14836 RVA: 0x001367A8 File Offset: 0x001349A8
		private void m00114f(c000621 p0)
		{
			c000627 c = this.m0013ed();
			if (c != c000627.p0004ff)
			{
				p0.m00113a("/ColorSpace", string.Format("/{0}", c.p000500));
				return;
			}
			this.m0013ec();
			p0.m00113a("/ColorSpace", string.Format("[/{0}/DeviceRGB {1} {2}]", c.p000500, this.f001f7d.f0013ee.Length - 1, this.f001f7e.p0004e4));
		}

		// Token: 0x060039F5 RID: 14837 RVA: 0x00136820 File Offset: 0x00134A20
		private void m0013ec()
		{
			this.f001f7e = new c00062f(this.f000129, false);
			for (int i = 0; i < this.f001f7d.f0013ee.Length; i++)
			{
				this.f001f7e.m0000a5(this.f001f7d.f0013ee[i].R);
				this.f001f7e.m0000a5(this.f001f7d.f0013ee[i].G);
				this.f001f7e.m0000a5(this.f001f7d.f0013ee[i].B);
			}
		}

		// Token: 0x060039F6 RID: 14838 RVA: 0x001368BC File Offset: 0x00134ABC
		private c000627 m0013ed()
		{
			if (this.f001f7f)
			{
				return c000627.p0004fc;
			}
			if (this.p0006a0)
			{
				return c000627.p0004fc;
			}
			if (this.p0006a1)
			{
				return c000627.p0004fd;
			}
			return this.f001f7d.f001c85;
		}

		// Token: 0x060039F7 RID: 14839 RVA: 0x001368F4 File Offset: 0x00134AF4
		private int m0013e8()
		{
			if (this.f001f7f)
			{
				return 8;
			}
			if (this.p0006a0)
			{
				return 1;
			}
			return this.f001f7d.f001c84;
		}

		// Token: 0x17000D3D RID: 3389
		// (get) Token: 0x060039F8 RID: 14840 RVA: 0x00136918 File Offset: 0x00134B18
		private bool p0006a0
		{
			get
			{
				return this.f0006c7 == enum00061d.f0006cb || this.f0006c7 == enum00061d.f0006cc;
			}
		}

		// Token: 0x17000D3E RID: 3390
		// (get) Token: 0x060039F9 RID: 14841 RVA: 0x00136930 File Offset: 0x00134B30
		private bool p0006a1
		{
			get
			{
				bool flag = this.f0006c7 == enum00061d.f000b9c || this.f0006c7 == enum00061d.f0006cb || this.f0006c7 == enum00061d.f0006cc;
				return !this.f001f7f && flag && this.f001cbd.p00003d != null;
			}
		}

		// Token: 0x04002973 RID: 10611
		private readonly c000659 f001cbd;

		// Token: 0x04002974 RID: 10612
		private c00065a f001f7d;

		// Token: 0x04002975 RID: 10613
		private c00062f f001f7e;

		// Token: 0x04002976 RID: 10614
		private readonly bool f001f7f;

		// Token: 0x04002977 RID: 10615
		private c00065b f001f80;

		// Token: 0x04002978 RID: 10616
		private readonly enum00061d f0006c7;
	}
}
