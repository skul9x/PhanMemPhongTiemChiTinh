using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using Aspose.Words.NS038;

namespace Aspose.Words.NS039
{
	// Token: 0x02000372 RID: 882
	internal class c000282 : c00017f
	{
		// Token: 0x06001FF8 RID: 8184 RVA: 0x000AA1EC File Offset: 0x000A83EC
		protected override void DoPlay()
		{
			Stream p0000a = base.p0000fb.p0000a4;
			p0000a.Position = (long)base.p0000fb.p0000ec;
			this.f000053 = new c000198(p0000a);
			while (p0000a.Position < p0000a.Length)
			{
				if (p0000a.Position + 8L > p0000a.Length)
				{
					return;
				}
				int num = (int)p0000a.Position;
				enum000192 p = (enum000192)this.f000053.ReadUInt32();
				int num2 = this.f000053.ReadInt32();
				if (!this.m00081f(p))
				{
					return;
				}
				int num3 = num + num2;
				if (p0000a.Position != (long)num3)
				{
					p0000a.Position = (long)num3;
				}
			}
		}

		// Token: 0x06001FF9 RID: 8185 RVA: 0x000AA288 File Offset: 0x000A8488
		private bool m00081f(enum000192 p0)
		{
			switch (p0)
			{
			case enum000192.f0000e3:
				return false;
			case enum000192.f0007e5:
				this.m000849(enum000285.f00059c);
				break;
			case enum000192.f0007e6:
				this.m00084b(enum000285.f00059c);
				break;
			case enum000192.f0007e7:
				this.m000848(enum000285.f00059c);
				break;
			case enum000192.f0007e8:
				this.m000849(enum000285.f000c74);
				break;
			case enum000192.f0007e9:
				this.m000848(enum000285.f000c74);
				break;
			case enum000192.f0007ea:
				this.m00084a(enum000285.f00059c);
				break;
			case enum000192.f0007eb:
				this.m00084c(enum000285.f00059c);
				break;
			case enum000192.f0007ec:
				this.m000834();
				break;
			case enum000192.f0007ed:
				this.m000833();
				break;
			case enum000192.f0007ee:
				this.m000838();
				break;
			case enum000192.f0007ef:
				this.m000837();
				break;
			case enum000192.f0007f1:
				return false;
			case enum000192.f0007f2:
				this.m000846();
				break;
			case enum000192.f0007f4:
				this.m000832();
				break;
			case enum000192.f0007f5:
				this.m00083c();
				break;
			case enum000192.f0007f6:
				this.m0004cf();
				break;
			case enum000192.f0007f8:
				this.m000822();
				break;
			case enum000192.f0007f9:
				this.m00083a();
				break;
			case enum000192.f0007fb:
				this.m00083b();
				break;
			case enum000192.f0007fc:
				this.m00083d();
				break;
			case enum000192.f0007fd:
				this.m000830();
				break;
			case enum000192.f0007fe:
				this.m000844();
				break;
			case enum000192.f0007ff:
				this.m000831();
				break;
			case enum000192.f000800:
				this.m00082f();
				break;
			case enum000192.f000801:
				this.m00082e();
				break;
			case enum000192.f000802:
				this.m000839();
				break;
			case enum000192.f000803:
				this.m000836();
				break;
			case enum000192.f000804:
				base.m0004d3();
				this.f000c29++;
				break;
			case enum000192.f000805:
				this.f000c29--;
				base.m0004d4();
				break;
			case enum000192.f000806:
				this.m000824();
				break;
			case enum000192.f000807:
				this.m000823();
				break;
			case enum000192.f000808:
				this.m000859();
				break;
			case enum000192.f000809:
				this.m000856();
				break;
			case enum000192.f00080a:
				this.m000852();
				break;
			case enum000192.f00080b:
				this.m00085a();
				break;
			case enum000192.f00080d:
				this.m00084f();
				break;
			case enum000192.f00080e:
				this.m000842();
				break;
			case enum000192.f00080f:
				this.m000843();
				break;
			case enum000192.f000810:
				this.m00084e(enum000285.f00059c);
				break;
			case enum000192.f000811:
				this.m000850();
				break;
			case enum000192.f000812:
				this.m000851();
				break;
			case enum000192.f000814:
				this.m000858();
				break;
			case enum000192.f000819:
				this.m000845();
				break;
			case enum000192.f00081a:
				this.m00084e(enum000285.f000c74);
				break;
			case enum000192.f00081b:
				this.m00084d(enum000285.f00059c);
				break;
			case enum000192.f00081e:
				this.m0004c8();
				break;
			case enum000192.f00081f:
				this.m0004c9();
				break;
			case enum000192.f000820:
				this.m0004ca();
				break;
			case enum000192.f000821:
				this.m0004cb();
				break;
			case enum000192.f000822:
				this.m000825();
				break;
			case enum000192.f000823:
				this.m0004cc();
				break;
			case enum000192.f000826:
				this.m0004ce();
				break;
			case enum000192.f00082a:
				this.m000827();
				break;
			case enum000192.f00082b:
				this.m000828();
				break;
			case enum000192.f00082c:
				this.m000829();
				break;
			case enum000192.f00082d:
				this.m00082a();
				break;
			case enum000192.f00082e:
				this.m00082c();
				break;
			case enum000192.f00082f:
				this.m000821();
				break;
			case enum000192.f000830:
				this.m0004c6();
				break;
			case enum000192.f000834:
				this.m000820();
				break;
			case enum000192.f000835:
				this.m000855();
				break;
			case enum000192.f000836:
				this.m00083e();
				break;
			case enum000192.f000837:
				this.m00083f();
				break;
			case enum000192.f000838:
				this.m000849(enum000285.f000c73);
				break;
			case enum000192.f000839:
				this.m00084b(enum000285.f000c73);
				break;
			case enum000192.f00083a:
				this.m000848(enum000285.f000c73);
				break;
			case enum000192.f00083b:
				this.m000849(enum000285.f000c74);
				break;
			case enum000192.f00083c:
				this.m000848(enum000285.f000c74);
				break;
			case enum000192.f00083d:
				this.m00084a(enum000285.f000c73);
				break;
			case enum000192.f00083e:
				this.m00084c(enum000285.f000c73);
				break;
			case enum000192.f00083f:
				this.m00084d(enum000285.f000c73);
				break;
			case enum000192.f000840:
				this.m000854();
				break;
			case enum000192.f000841:
				this.m000853();
				break;
			case enum000192.f000842:
				this.m000857();
				break;
			case enum000192.f000843:
				this.m000841();
				break;
			case enum000192.f000844:
				this.m000840();
				break;
			case enum000192.f000845:
				this.m000826();
				break;
			}
			return true;
		}

		// Token: 0x06001FFA RID: 8186 RVA: 0x000AA7DC File Offset: 0x000A89DC
		private void m000820()
		{
			this.f000053.m00054f();
			int num = this.f000053.ReadInt32();
			int num2 = this.f000053.ReadInt32();
			int num3 = this.f000053.ReadInt32();
			int num4 = this.f000053.ReadInt32();
			int num5 = this.f000053.ReadInt32();
			int num6 = this.f000053.ReadInt32();
			this.f000053.ReadInt32();
			int p = this.f000053.ReadInt32();
			this.f000053.ReadInt32();
			int num7 = this.f000053.ReadInt32();
			this.f000053.ReadInt32();
			this.f000053.ReadInt32();
			int num8 = this.f000053.ReadInt32();
			int num9 = this.f000053.ReadInt32();
			RectangleF rectangleF = new RectangleF((float)num, (float)num2, (float)num8, (float)num9);
			if (num7 == 0)
			{
				this.f0000d6.m0004b8(rectangleF);
				return;
			}
			byte[] p2 = c0001c1.m00061c(this.f000053, p, num7);
			RectangleF p3 = new RectangleF((float)num3, (float)num4, (float)num5, (float)num6);
			this.f0000d6.m0004c4(p3, rectangleF, p2);
		}

		// Token: 0x06001FFB RID: 8187 RVA: 0x000AA8FC File Offset: 0x000A8AFC
		private void m0004c6()
		{
			this.f000053.m00054f();
			int num = this.f000053.ReadInt32();
			int num2 = this.f000053.ReadInt32();
			int num3 = this.f000053.ReadInt32();
			int num4 = this.f000053.ReadInt32();
			enum000196 @enum = (enum000196)this.f000053.ReadUInt32();
			int num5 = this.f000053.ReadInt32();
			int num6 = this.f000053.ReadInt32();
			Matrix p = this.f000053.m000553();
			Color p2 = this.f000053.m0002c7();
			this.f000053.ReadUInt32();
			this.f000053.ReadUInt32();
			int p3 = this.f000053.ReadInt32();
			this.f000053.ReadUInt32();
			int num7 = this.f000053.ReadInt32();
			RectangleF rectangleF = new RectangleF((float)num, (float)num2, (float)num3, (float)num4);
			if (num7 != 0)
			{
				int num8 = this.f000053.ReadInt32();
				int num9 = this.f000053.ReadInt32();
				byte[] p4 = c0001c1.m00061c(this.f000053, p3, num7);
				RectangleF p5 = new RectangleF((float)num5, (float)num6, (float)num8, (float)num9);
				this.f0000d6.m0004c6(p5, rectangleF, p, p2, @enum, p4);
				return;
			}
			enum000196 enum2 = @enum;
			if (enum2 != enum000196.f00089d && enum2 != enum000196.f0008a6)
			{
				return;
			}
			this.f0000d6.m0004b8(rectangleF);
		}

		// Token: 0x06001FFC RID: 8188 RVA: 0x000AAA54 File Offset: 0x000A8C54
		private void m000821()
		{
			this.m0004c6();
		}

		// Token: 0x06001FFD RID: 8189 RVA: 0x000AAA5C File Offset: 0x000A8C5C
		private void m000822()
		{
			base.p0000fc.p00011d = (enum00027a)this.f000053.ReadInt32();
		}

		// Token: 0x06001FFE RID: 8190 RVA: 0x000AAA74 File Offset: 0x000A8C74
		private void m000823()
		{
			Matrix p = this.f000053.m000553();
			enum0001f1 p2 = (enum0001f1)this.f000053.ReadInt32();
			base.p0000fc.m000568(p, p2);
			this.f0000d6.m0004c7();
		}

		// Token: 0x06001FFF RID: 8191 RVA: 0x000AAAB4 File Offset: 0x000A8CB4
		private void m000824()
		{
			Matrix p = this.f000053.m000553();
			base.p0000fc.m000567(p);
			this.f0000d6.m0004c7();
		}

		// Token: 0x06002000 RID: 8192 RVA: 0x000AAAE4 File Offset: 0x000A8CE4
		private void m0004c8()
		{
			this.f0000d6.m0004c8();
		}

		// Token: 0x06002001 RID: 8193 RVA: 0x000AAAF4 File Offset: 0x000A8CF4
		private void m0004c9()
		{
			this.f0000d6.m0004c9();
		}

		// Token: 0x06002002 RID: 8194 RVA: 0x000AAB04 File Offset: 0x000A8D04
		private void m0004ca()
		{
			this.f0000d6.m0004ca();
		}

		// Token: 0x06002003 RID: 8195 RVA: 0x000AAB14 File Offset: 0x000A8D14
		private void m0004cb()
		{
			this.f0000d6.m0004cb();
		}

		// Token: 0x06002004 RID: 8196 RVA: 0x000AAB24 File Offset: 0x000A8D24
		private void m0004cc()
		{
			this.f0000d6.m0004cc();
		}

		// Token: 0x06002005 RID: 8197 RVA: 0x000AAB34 File Offset: 0x000A8D34
		private void m000825()
		{
			this.f0000d6.m0004cd();
		}

		// Token: 0x06002006 RID: 8198 RVA: 0x000AAB44 File Offset: 0x000A8D44
		private void m000826()
		{
			base.p0000fc.p00011c = (enum000279)this.f000053.ReadInt32();
		}

		// Token: 0x06002007 RID: 8199 RVA: 0x000AAB5C File Offset: 0x000A8D5C
		private void m000827()
		{
			this.f000053.m00054f();
			this.f000053.ReadInt32();
			uint p = this.f000053.ReadUInt32();
			c00017d p2 = this.m00082b();
			this.f0000d6.m0004b9(p2, null, base.p0000fc.m000563(p));
		}

		// Token: 0x06002008 RID: 8200 RVA: 0x000AABB0 File Offset: 0x000A8DB0
		private void m000828()
		{
			this.f000053.m00054f();
			this.f000053.ReadInt32();
			uint p = this.f000053.ReadUInt32();
			int num = this.f000053.ReadInt32();
			this.f000053.ReadInt32();
			Pen pen = new Pen(base.p0000fc.m000563(p));
			pen.Width = (float)num;
			c00017d p2 = this.m00082b();
			this.f0000d6.m0004b9(p2, pen, null);
		}

		// Token: 0x06002009 RID: 8201 RVA: 0x000AAC28 File Offset: 0x000A8E28
		private void m000829()
		{
			this.f000053.m00054f();
			this.f000053.ReadInt32();
			c00017d p = this.m00082b();
			this.f0000d6.m0004b9(p, Pens.Black, null);
		}

		// Token: 0x0600200A RID: 8202 RVA: 0x000AAC68 File Offset: 0x000A8E68
		private void m00082a()
		{
			this.f000053.m00054f();
			this.f000053.ReadInt32();
			c00017d p = this.m00082b();
			this.f0000d6.m0004b9(p, null, base.p0000fc.p000112);
		}

		// Token: 0x0600200B RID: 8203 RVA: 0x000AACAC File Offset: 0x000A8EAC
		private c00017d m00082b()
		{
			c00017d c00017d = new c00017d();
			c00017d.m000698(this.f000053);
			return c00017d;
		}

		// Token: 0x0600200C RID: 8204 RVA: 0x000AACCC File Offset: 0x000A8ECC
		private void m00082c()
		{
			int count = this.f000053.ReadInt32();
			enum000199 @enum = (enum000199)this.f000053.ReadInt32();
			if (@enum == enum000199.f0008b2)
			{
				base.p0000fc.p000128 = null;
				return;
			}
			byte[] p = this.f000053.ReadBytes(count);
			Region region = c000282.m00082d(p);
			switch (@enum)
			{
			case enum000199.f0008ae:
				base.p0000fc.p000128.Intersect(region);
				return;
			case enum000199.f0008af:
				base.p0000fc.p000128.Union(region);
				return;
			case enum000199.f0008b0:
				base.p0000fc.p000128.Xor(region);
				return;
			case enum000199.f0008b1:
				base.p0000fc.p000128.Complement(region);
				return;
			default:
				return;
			}
		}

		// Token: 0x0600200D RID: 8205 RVA: 0x000AAD7C File Offset: 0x000A8F7C
		private static Region m00082d(byte[] p0)
		{
			Region result;
			using (Region region = new Region())
			{
				RegionData regionData = region.GetRegionData();
				regionData.Data = p0;
				result = new Region(regionData);
			}
			return result;
		}

		// Token: 0x0600200E RID: 8206 RVA: 0x000AADC4 File Offset: 0x000A8FC4
		private void m00082e()
		{
			RectangleF rect = this.f000053.m00054f();
			base.p0000fc.p000128.Intersect(rect);
			base.p0000fc.f0008b5 = base.p0000fc.p000127.Clone();
		}

		// Token: 0x0600200F RID: 8207 RVA: 0x000AAE0C File Offset: 0x000A900C
		private void m00082f()
		{
			RectangleF rect = this.f000053.m00054f();
			base.p0000fc.p000128.Exclude(rect);
		}

		// Token: 0x06002010 RID: 8208 RVA: 0x000AAE38 File Offset: 0x000A9038
		private void m000830()
		{
			PointF pointF = this.f000053.m000546();
			base.p0000fc.p000128.Translate(pointF.X, pointF.Y);
		}

		// Token: 0x06002011 RID: 8209 RVA: 0x000AAE70 File Offset: 0x000A9070
		private void m0004ce()
		{
			enum000199 p = (enum000199)this.f000053.ReadInt32();
			this.f0000d6.m0004ce(p);
		}

		// Token: 0x06002012 RID: 8210 RVA: 0x000AAE98 File Offset: 0x000A9098
		private void m000831()
		{
			base.p0000fc.p000128 = null;
		}

		// Token: 0x06002013 RID: 8211 RVA: 0x000AAEA8 File Offset: 0x000A90A8
		private void m000832()
		{
			base.p0000fc.p00011a = (enum000277)this.f000053.ReadInt32();
			base.p0000fc.m000565();
		}

		// Token: 0x06002014 RID: 8212 RVA: 0x000AAECC File Offset: 0x000A90CC
		private void m0004cf()
		{
			base.p0000fc.p00011b = (enum00019c)this.f000053.ReadUInt32();
			this.f0000d6.m0004cf(base.p0000fc.p00011b);
		}

		// Token: 0x06002015 RID: 8213 RVA: 0x000AAEFC File Offset: 0x000A90FC
		private void m000833()
		{
			base.p0000fc.m00055b(this.f000053.m000546());
			base.p0000fc.m000565();
		}

		// Token: 0x06002016 RID: 8214 RVA: 0x000AAF20 File Offset: 0x000A9120
		private void m000834()
		{
			base.p0000fc.m00055c(this.f000053.m000548());
			base.p0000fc.m000565();
		}

		// Token: 0x06002017 RID: 8215 RVA: 0x000AAF44 File Offset: 0x000A9144
		private SizeF m000835(SizeF p0)
		{
			int num = this.f000053.ReadInt32();
			int num2 = this.f000053.ReadInt32();
			int num3 = this.f000053.ReadInt32();
			int num4 = this.f000053.ReadInt32();
			if (num == 0 || num3 == 0)
			{
				throw new InvalidOperationException(string.Intern("Invalid scale values."));
			}
			return new SizeF(p0.Width * (float)num4 / (float)num3, p0.Height * (float)num2 / (float)num);
		}

		// Token: 0x06002018 RID: 8216 RVA: 0x000AAFB8 File Offset: 0x000A91B8
		private void m000836()
		{
			base.p0000fc.m00055c(this.m000835(base.p0000fc.p000115.Size));
			base.p0000fc.m000565();
		}

		// Token: 0x06002019 RID: 8217 RVA: 0x000AAFF4 File Offset: 0x000A91F4
		private void m000837()
		{
			base.m0004d5(this.f000053.m000546());
			base.p0000fc.m000565();
		}

		// Token: 0x0600201A RID: 8218 RVA: 0x000AB014 File Offset: 0x000A9214
		private void m000838()
		{
			SizeF p = this.f000053.m000548();
			base.m0004d6(p);
			base.p0000fc.m00055d(p);
			base.p0000fc.m000565();
		}

		// Token: 0x0600201B RID: 8219 RVA: 0x000AB04C File Offset: 0x000A924C
		private void m000839()
		{
			base.m0004d6(this.m000835(base.p0000fd.Size));
			base.p0000fc.m000565();
		}

		// Token: 0x0600201C RID: 8220 RVA: 0x000AB080 File Offset: 0x000A9280
		private void m00083a()
		{
			base.p0000fc.p000119 = (enum000278)this.f000053.ReadUInt32();
		}

		// Token: 0x0600201D RID: 8221 RVA: 0x000AB098 File Offset: 0x000A9298
		private void m00083b()
		{
			base.p0000fc.p000118 = this.f000053.m0002c7();
		}

		// Token: 0x0600201E RID: 8222 RVA: 0x000AB0B0 File Offset: 0x000A92B0
		private void m00083c()
		{
			base.p0000fc.p000117 = (enum000276)this.f000053.ReadInt32();
		}

		// Token: 0x0600201F RID: 8223 RVA: 0x000AB0C8 File Offset: 0x000A92C8
		private void m00083d()
		{
			base.p0000fc.p000116 = this.f000053.m0002c7();
		}

		// Token: 0x06002020 RID: 8224 RVA: 0x000AB0E0 File Offset: 0x000A92E0
		private void m00083e()
		{
			this.m00083f();
		}

		// Token: 0x06002021 RID: 8225 RVA: 0x000AB0E8 File Offset: 0x000A92E8
		private void m0004b7()
		{
			PointF p = this.f000053.m000546();
			int num = this.f000053.ReadInt32();
			if (num == 0)
			{
				return;
			}
			this.f000053.ReadInt32();
			this.f000053.ReadInt32();
			this.f000053.m00054f();
			this.f000053.ReadInt32();
			string p2 = this.f000053.m000545(num);
			this.f0000d6.m0004b7(p, p2);
		}

		// Token: 0x06002022 RID: 8226 RVA: 0x000AB15C File Offset: 0x000A935C
		private void m00083f()
		{
			this.f000053.m00054f();
			this.f000053.ReadInt32();
			this.f000053.ReadSingle();
			this.f000053.ReadSingle();
			this.m0004b7();
		}

		// Token: 0x06002023 RID: 8227 RVA: 0x000AB194 File Offset: 0x000A9394
		private void m000840()
		{
			this.m000841();
		}

		// Token: 0x06002024 RID: 8228 RVA: 0x000AB19C File Offset: 0x000A939C
		private void m000841()
		{
			this.f000053.m00054f();
			this.f000053.ReadInt32();
			this.f000053.ReadSingle();
			this.f000053.ReadSingle();
			int num = this.f000053.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				this.m0004b7();
			}
		}

		// Token: 0x06002025 RID: 8229 RVA: 0x000AB1F8 File Offset: 0x000A93F8
		private void m000842()
		{
			RectangleF p = this.f000053.m00054f();
			this.f0000d6.m0004c1(p);
		}

		// Token: 0x06002026 RID: 8230 RVA: 0x000AB220 File Offset: 0x000A9420
		private void m000843()
		{
			RectangleF p = this.f000053.m00054f();
			SizeF p2 = this.f000053.m000548();
			this.f0000d6.m0004c2(p, p2);
		}

		// Token: 0x06002027 RID: 8231 RVA: 0x000AB254 File Offset: 0x000A9454
		private void m000844()
		{
			base.p0000fe = this.f000053.m000546();
		}

		// Token: 0x06002028 RID: 8232 RVA: 0x000AB268 File Offset: 0x000A9468
		private void m000845()
		{
			PointF pointF = this.f000053.m000546();
			this.f0000d6.m0004ba(pointF);
			base.p0000fe = pointF;
		}

		// Token: 0x06002029 RID: 8233 RVA: 0x000AB294 File Offset: 0x000A9494
		private void m000846()
		{
			PointF p = this.f000053.m000546();
			Color p2 = this.f000053.m0002c7();
			this.f0000d6.m0004c3(p, p2);
		}

		// Token: 0x0600202A RID: 8234 RVA: 0x000AB2C8 File Offset: 0x000A94C8
		private PointF[] m000847(PointF[] p0)
		{
			PointF[] array = new PointF[p0.Length + 1];
			array[0] = base.p0000fe;
			p0.CopyTo(array, 1);
			return array;
		}

		// Token: 0x0600202B RID: 8235 RVA: 0x000AB2FC File Offset: 0x000A94FC
		private void m000848(enum000285 p0)
		{
			this.f000053.m00054f();
			PointF[] array;
			if (c000282.m00085b(p0))
			{
				array = this.f000053.m000551();
			}
			else
			{
				array = this.f000053.m00054b();
			}
			if (array.Length < 1)
			{
				return;
			}
			if (c000282.m00085c(p0))
			{
				array = this.m000847(array);
				this.f0000d6.m0004be(array);
				base.p0000fe = array[array.Length - 1];
				return;
			}
			this.f0000d6.m0004be(array);
		}

		// Token: 0x0600202C RID: 8236 RVA: 0x000AB380 File Offset: 0x000A9580
		private void m000849(enum000285 p0)
		{
			this.f000053.m00054f();
			PointF[] array;
			if (c000282.m00085b(p0))
			{
				array = this.f000053.m000551();
			}
			else
			{
				array = this.f000053.m00054b();
			}
			if (array.Length < 1)
			{
				return;
			}
			if (c000282.m00085c(p0))
			{
				array = this.m000847(array);
				this.f0000d6.m0004bc(array);
				base.p0000fe = array[array.Length - 1];
				return;
			}
			this.f0000d6.m0004bc(array);
		}

		// Token: 0x0600202D RID: 8237 RVA: 0x000AB404 File Offset: 0x000A9604
		private void m00084a(enum000285 p0)
		{
			this.f000053.m00054f();
			PointF[][] p = c000282.m00085b(p0) ? this.f000053.m000552() : this.f000053.m00054c();
			this.f0000d6.m0004c0(p);
		}

		// Token: 0x0600202E RID: 8238 RVA: 0x000AB44C File Offset: 0x000A964C
		private void m00084b(enum000285 p0)
		{
			this.f000053.m00054f();
			PointF[] p = c000282.m00085b(p0) ? this.f000053.m000551() : this.f000053.m00054b();
			this.f0000d6.m0004bd(p);
		}

		// Token: 0x0600202F RID: 8239 RVA: 0x000AB494 File Offset: 0x000A9694
		private void m00084c(enum000285 p0)
		{
			this.f000053.m00054f();
			if (c000282.m00085b(p0))
			{
				this.f0000d6.m0004bf(this.f000053.m000552());
				return;
			}
			this.f0000d6.m0004bf(this.f000053.m00054c());
		}

		// Token: 0x06002030 RID: 8240 RVA: 0x000AB4E4 File Offset: 0x000A96E4
		private void m00084d(enum000285 p0)
		{
			this.f000053.m00054f();
			int num = this.f000053.ReadInt32();
			PointF[] array;
			if (c000282.m00085b(p0))
			{
				array = this.f000053.m000551(num);
			}
			else
			{
				array = this.f000053.m00054b(num);
			}
			enum000195[] array2 = this.f000053.m000554(num);
			int num2 = 0;
			for (;;)
			{
				if ((array2[num2] & enum000195.f000792) == enum000195.f000792)
				{
					base.p0000fe = array[num2];
					num2++;
				}
				if ((array2[num2] & enum000195.f000790) == enum000195.f000790)
				{
					this.f0000d6.m0004ba(array[num2]);
					base.p0000fe = array[num2];
					if ((array2[num2] & enum000195.f00089b) == enum000195.f00089b)
					{
						break;
					}
					num2++;
				}
				if ((array2[num2] & enum000195.f00089c) == enum000195.f00089c)
				{
					PointF[] p = new PointF[]
					{
						base.p0000fe,
						array[++num2],
						array[++num2],
						array[++num2]
					};
					this.f0000d6.m0004bc(p);
					base.p0000fe = array[num2];
					if ((array2[num2] & enum000195.f00089b) == enum000195.f00089b)
					{
						return;
					}
				}
				if (num2 >= num)
				{
					return;
				}
			}
		}

		// Token: 0x06002031 RID: 8241 RVA: 0x000AB644 File Offset: 0x000A9844
		private void m00084e(enum000285 p0)
		{
			RectangleF p = this.f000053.m00054f();
			PointF p2 = this.f000053.m000546();
			PointF pointF = this.f000053.m000546();
			this.f0000d6.m0004b4(p, p2, pointF);
			if ((p0 & enum000285.f000c74) == enum000285.f000c74)
			{
				base.p0000fe = pointF;
			}
		}

		// Token: 0x06002032 RID: 8242 RVA: 0x000AB690 File Offset: 0x000A9890
		private void m00084f()
		{
			RectangleF p = this.f000053.m00054f();
			p = new RectangleF(p.X, p.Y, Math.Abs(p.Width), Math.Abs(p.Height));
			this.f0000d6.m0004b6(p);
		}

		// Token: 0x06002033 RID: 8243 RVA: 0x000AB6E4 File Offset: 0x000A98E4
		private void m000850()
		{
			RectangleF p = this.f000053.m00054f();
			PointF p2 = this.f000053.m000546();
			PointF p3 = this.f000053.m000546();
			this.f0000d6.m0004b5(p, p2, p3);
		}

		// Token: 0x06002034 RID: 8244 RVA: 0x000AB724 File Offset: 0x000A9924
		private void m000851()
		{
			RectangleF p = this.f000053.m00054f();
			PointF p2 = this.f000053.m000546();
			PointF p3 = this.f000053.m000546();
			this.f0000d6.m0004bb(p, p2, p3);
		}

		// Token: 0x06002035 RID: 8245 RVA: 0x000AB764 File Offset: 0x000A9964
		private void m000852()
		{
			c000281 c = new c000281();
			c.m000698(this.f000053);
			this.m00085d(c);
		}

		// Token: 0x06002036 RID: 8246 RVA: 0x000AB78C File Offset: 0x000A998C
		private void m000853()
		{
			c000281 c = new c000281();
			c.m00081d(this.f000053);
			this.m00085d(c);
		}

		// Token: 0x06002037 RID: 8247 RVA: 0x000AB7B4 File Offset: 0x000A99B4
		private void m000854()
		{
			this.m000853();
		}

		// Token: 0x06002038 RID: 8248 RVA: 0x000AB7BC File Offset: 0x000A99BC
		private void m000855()
		{
			c0001d8 c0001d = new c0001d8();
			c0001d.m000698(this.f000053);
			this.m00085d(c0001d);
		}

		// Token: 0x06002039 RID: 8249 RVA: 0x000AB7E4 File Offset: 0x000A99E4
		private void m000856()
		{
			c0001fd c0001fd = new c0001fd();
			c0001fd.m000698(this.f000053);
			this.m00085d(c0001fd);
		}

		// Token: 0x0600203A RID: 8250 RVA: 0x000AB80C File Offset: 0x000A9A0C
		private void m000857()
		{
			c0001fd c0001fd = new c0001fd();
			c0001fd.m0006c7(this.f000053);
			this.m00085d(c0001fd);
		}

		// Token: 0x0600203B RID: 8251 RVA: 0x000AB834 File Offset: 0x000A9A34
		private void m000858()
		{
			c00018f c00018f = new c00018f();
			c00018f.m000698(this.f000053);
			this.m00085d(c00018f);
		}

		// Token: 0x0600203C RID: 8252 RVA: 0x000AB85C File Offset: 0x000A9A5C
		private void m000859()
		{
			base.p0000fc.m00055a(this.f000053.ReadUInt32());
		}

		// Token: 0x0600203D RID: 8253 RVA: 0x000AB874 File Offset: 0x000A9A74
		private void m00085a()
		{
			this.m00085e(this.f000053.ReadUInt32());
		}

		// Token: 0x0600203E RID: 8254 RVA: 0x000AB888 File Offset: 0x000A9A88
		private static bool m00085b(enum000285 p0)
		{
			return (p0 & enum000285.f000c73) == enum000285.f000c73;
		}

		// Token: 0x0600203F RID: 8255 RVA: 0x000AB890 File Offset: 0x000A9A90
		private static bool m00085c(enum000285 p0)
		{
			return (p0 & enum000285.f000c74) == enum000285.f000c74;
		}

		// Token: 0x06002040 RID: 8256 RVA: 0x000AB898 File Offset: 0x000A9A98
		internal void m00085d(i0001d7 p0)
		{
			base.p0000ff.m000063(p0);
		}

		// Token: 0x06002041 RID: 8257 RVA: 0x000AB8A8 File Offset: 0x000A9AA8
		internal void m00085e(uint p0)
		{
			base.p0000ff.m00085f(p0);
		}

		// Token: 0x04001A5E RID: 6750
		private int f000c29;

		// Token: 0x04001A5F RID: 6751
		private c000198 f000053;
	}
}
