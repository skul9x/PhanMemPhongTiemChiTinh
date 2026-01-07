using System;
using System.Xml.Serialization;

namespace CrystalDecisions.Shared
{
	// Token: 0x02000143 RID: 323
	[CLSCompliant(true)]
	public struct TwipPoint
	{
		// Token: 0x060004DF RID: 1247 RVA: 0x000141E1 File Offset: 0x000131E1
		public TwipPoint(int xCor, int yCor)
		{
			this.X = xCor;
			this.Y = yCor;
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x000141F2 File Offset: 0x000131F2
		public TwipPoint(TwipPoint tp)
		{
			this.X = tp.X;
			this.Y = tp.Y;
		}

		// Token: 0x060004E1 RID: 1249 RVA: 0x0001420F File Offset: 0x0001320F
		public TwipPoint(TwipSize ts)
		{
			this.X = ts.Width;
			this.Y = ts.Height;
		}

		// Token: 0x060004E2 RID: 1250 RVA: 0x0001422C File Offset: 0x0001322C
		public static TwipPoint operator +(TwipPoint pt, TwipSize sz)
		{
			return new TwipPoint(pt.X + sz.Width, pt.Y + sz.Height);
		}

		// Token: 0x060004E3 RID: 1251 RVA: 0x00014264 File Offset: 0x00013264
		public static TwipPoint operator -(TwipPoint pt, TwipSize sz)
		{
			return new TwipPoint(pt.X - sz.Width, pt.Y - sz.Height);
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x00014299 File Offset: 0x00013299
		public void Offset(int dx, int dy)
		{
			this.X += dx;
			this.Y += dy;
		}

		// Token: 0x04000E3F RID: 3647
		[XmlAttribute]
		public int X;

		// Token: 0x04000E40 RID: 3648
		[XmlAttribute]
		public int Y;
	}
}
