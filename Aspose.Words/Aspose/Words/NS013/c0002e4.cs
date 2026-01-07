using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Aspose.Words.NS013
{
	// Token: 0x020001CB RID: 459
	internal class c0002e4
	{
		// Token: 0x0600113E RID: 4414 RVA: 0x00040E20 File Offset: 0x0003F020
		internal c0002e4()
		{
			this.f000f86 = new Region();
			this.f000f86.MakeEmpty();
		}

		// Token: 0x0600113F RID: 4415 RVA: 0x00040E40 File Offset: 0x0003F040
		internal c0002e4(Rectangle rect) : this()
		{
			this.m00093b(rect);
		}

		// Token: 0x06001140 RID: 4416 RVA: 0x00040E50 File Offset: 0x0003F050
		internal c0002e4(Region region)
		{
			this.f000f86 = region;
		}

		// Token: 0x06001141 RID: 4417 RVA: 0x00040E60 File Offset: 0x0003F060
		internal void m000172(Rectangle p0)
		{
			Region region = this.f000f86.Clone();
			region.Complement(p0);
			this.f000f86.Xor(p0);
			this.f000f86.Xor(region);
		}

		// Token: 0x06001142 RID: 4418 RVA: 0x00040E98 File Offset: 0x0003F098
		internal void m000936(c0002e4 p0)
		{
			this.f000f86.Intersect(p0.f000f86);
		}

		// Token: 0x06001143 RID: 4419 RVA: 0x00040EAC File Offset: 0x0003F0AC
		internal void m000936(Region p0)
		{
			this.f000f86.Intersect(p0);
		}

		// Token: 0x06001144 RID: 4420 RVA: 0x00040EBC File Offset: 0x0003F0BC
		internal void m000936(Rectangle p0)
		{
			this.f000f86.Intersect(p0);
		}

		// Token: 0x06001145 RID: 4421 RVA: 0x00040ECC File Offset: 0x0003F0CC
		internal bool m000937(Rectangle p0)
		{
			if (this.p00003f)
			{
				return false;
			}
			if (p0.IsEmpty)
			{
				return false;
			}
			Region region = new Region(p0);
			region.Intersect(this.f000f86);
			Rectangle[] array = c0002e4.m000939(region);
			return null != array;
		}

		// Token: 0x06001146 RID: 4422 RVA: 0x00040F10 File Offset: 0x0003F110
		internal bool m000938(Point p0)
		{
			return this.m000937(new Rectangle(p0.X, p0.Y, 1, 1));
		}

		// Token: 0x06001147 RID: 4423 RVA: 0x00040F30 File Offset: 0x0003F130
		internal Rectangle[] m000939()
		{
			return c0002e4.m000939(this.f000f86);
		}

		// Token: 0x170004AC RID: 1196
		// (get) Token: 0x06001148 RID: 4424 RVA: 0x00040F40 File Offset: 0x0003F140
		internal bool p00003f
		{
			get
			{
				return null == this.m000939();
			}
		}

		// Token: 0x170004AD RID: 1197
		// (get) Token: 0x06001149 RID: 4425 RVA: 0x00040F4C File Offset: 0x0003F14C
		internal static c0002e4 p00024d
		{
			get
			{
				return new c0002e4();
			}
		}

		// Token: 0x170004AE RID: 1198
		// (get) Token: 0x0600114A RID: 4426 RVA: 0x00040F54 File Offset: 0x0003F154
		internal static c0002e4 p00024e
		{
			get
			{
				return new c0002e4
				{
					f000f86 = new Region()
				};
			}
		}

		// Token: 0x0600114B RID: 4427 RVA: 0x00040F74 File Offset: 0x0003F174
		internal Region m00093a()
		{
			return this.f000f86.Clone();
		}

		// Token: 0x0600114C RID: 4428 RVA: 0x00040F84 File Offset: 0x0003F184
		internal Region m00093a(Matrix p0)
		{
			Region region = this.f000f86.Clone();
			region.Transform(p0);
			return region;
		}

		// Token: 0x0600114D RID: 4429 RVA: 0x00040FA8 File Offset: 0x0003F1A8
		internal void m000600(int p0, int p1)
		{
			this.f000f86.Translate(p0, p1);
		}

		// Token: 0x0600114E RID: 4430 RVA: 0x00040FB8 File Offset: 0x0003F1B8
		internal void m000600(Point p0)
		{
			this.m000600(p0.X, p0.Y);
		}

		// Token: 0x0600114F RID: 4431 RVA: 0x00040FD0 File Offset: 0x0003F1D0
		internal void m000027(Matrix p0)
		{
			this.f000f86.Transform(p0);
		}

		// Token: 0x06001150 RID: 4432 RVA: 0x00040FE0 File Offset: 0x0003F1E0
		internal void m00093b(c0002e4 p0)
		{
			this.f000f86.Union(p0.f000f86);
		}

		// Token: 0x06001151 RID: 4433 RVA: 0x00040FF4 File Offset: 0x0003F1F4
		internal void m00093b(Region p0)
		{
			this.f000f86.Union(p0);
		}

		// Token: 0x06001152 RID: 4434 RVA: 0x00041004 File Offset: 0x0003F204
		internal void m00093b(Rectangle p0)
		{
			this.f000f86.Union(p0);
		}

		// Token: 0x06001153 RID: 4435 RVA: 0x00041014 File Offset: 0x0003F214
		internal c0002e4 m0000f3()
		{
			return new c0002e4(this.f000f86);
		}

		// Token: 0x06001154 RID: 4436 RVA: 0x00041024 File Offset: 0x0003F224
		public static implicit operator Region(c0002e4 scans)
		{
			return scans.f000f86;
		}

		// Token: 0x06001155 RID: 4437 RVA: 0x0004102C File Offset: 0x0003F22C
		public static implicit operator c0002e4(Region region)
		{
			return new c0002e4(region);
		}

		// Token: 0x06001156 RID: 4438 RVA: 0x00041034 File Offset: 0x0003F234
		private static Rectangle[] m000939(Region p0)
		{
			RectangleF[] regionScans = p0.GetRegionScans(new Matrix());
			if (regionScans == null || 0 >= regionScans.Length)
			{
				return null;
			}
			Rectangle[] array = new Rectangle[regionScans.Length];
			for (int i = 0; i < regionScans.Length; i++)
			{
				array[i] = c0002e4.m00093c(regionScans[i]);
			}
			return array;
		}

		// Token: 0x06001157 RID: 4439 RVA: 0x00041090 File Offset: 0x0003F290
		private static Rectangle m00093c(RectangleF p0)
		{
			return new Rectangle((int)p0.X, (int)p0.Y, (int)p0.Width, (int)p0.Height);
		}

		// Token: 0x04000F5F RID: 3935
		private Region f000f86;
	}
}
