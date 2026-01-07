using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Reflection;
using Aspose.Words.NS013;

namespace Aspose.Words.NS072
{
	// Token: 0x020005E6 RID: 1510
	internal class c000668 : c000659
	{
		// Token: 0x06003A42 RID: 14914 RVA: 0x00137E4C File Offset: 0x0013604C
		internal c000668(HatchBrush brush)
		{
			this.f0008ce = brush;
		}

		// Token: 0x06003A43 RID: 14915 RVA: 0x00137E5C File Offset: 0x0013605C
		static c000668()
		{
			using (Stream stream = c0001c3.m000648(Assembly.GetExecutingAssembly(), "Aspose.Foundation.Resources.HatchMasks.dat"))
			{
				c000668.f001cbf = new byte[stream.Length];
				stream.Read(c000668.f001cbf, 0, c000668.f001cbf.Length);
			}
		}

		// Token: 0x06003A44 RID: 14916 RVA: 0x00137EC0 File Offset: 0x001360C0
		public override int GetHashCode()
		{
			return this.f0008ce.GetHashCode();
		}

		// Token: 0x06003A45 RID: 14917 RVA: 0x00137ED0 File Offset: 0x001360D0
		internal override c00065a m0011bb()
		{
			c00065a c00065a = new c00065a();
			c00065a.f000a46 = c000668.f001cc0;
			c00065a.f000c1c = c000668.f001cc0;
			c00065a.f001c84 = 1;
			c00065a.f001c85 = c000627.p0004ff;
			this.m0011ca(c00065a);
			return c00065a;
		}

		// Token: 0x06003A46 RID: 14918 RVA: 0x00137F14 File Offset: 0x00136114
		private void m0011ca(c00065a p0)
		{
			p0.f001c86 = (this.f0008ce.BackgroundColor.A < byte.MaxValue || this.f0008ce.ForegroundColor.A < byte.MaxValue);
			p0.f001c87 = new byte[8];
			Array.Copy(c000668.f001cbf, (int)(this.f0008ce.HatchStyle * HatchStyle.Percent20), p0.f001c87, 0, 8);
			p0.f0013ee = new Color[2];
			p0.f0013ee[0] = this.f0008ce.BackgroundColor;
			p0.f0013ee[1] = this.f0008ce.ForegroundColor;
			if (p0.f001c86)
			{
				p0.f001c88 = new byte[64];
				for (int i = 0; i < 8; i++)
				{
					for (int j = 0; j < 8; j++)
					{
						int num = (((int)p0.f001c87[i] & 128 >> j) > 0) ? 1 : 0;
						p0.f001c88[j + i * 8] = p0.f0013ee[num].A;
					}
				}
				return;
			}
			p0.f001c88 = new byte[0];
		}

		// Token: 0x17000D4F RID: 3407
		// (get) Token: 0x06003A47 RID: 14919 RVA: 0x00138044 File Offset: 0x00136244
		internal override byte[] p00003d
		{
			get
			{
				return null;
			}
		}

		// Token: 0x040029BB RID: 10683
		private readonly HatchBrush f0008ce;

		// Token: 0x040029BC RID: 10684
		private static readonly byte[] f001cbf;

		// Token: 0x040029BD RID: 10685
		internal static int f001cc0 = 8;
	}
}
