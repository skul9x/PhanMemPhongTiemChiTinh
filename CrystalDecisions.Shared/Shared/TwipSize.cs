using System;
using System.Xml.Serialization;

namespace CrystalDecisions.Shared
{
	// Token: 0x02000142 RID: 322
	[CLSCompliant(true)]
	public struct TwipSize
	{
		// Token: 0x060004DB RID: 1243 RVA: 0x00014144 File Offset: 0x00013144
		public TwipSize(int width, int height)
		{
			this.Width = width;
			this.Height = height;
		}

		// Token: 0x060004DC RID: 1244 RVA: 0x00014155 File Offset: 0x00013155
		public TwipSize(TwipSize ts)
		{
			this.Width = ts.Width;
			this.Height = ts.Height;
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x00014174 File Offset: 0x00013174
		public static TwipSize operator +(TwipSize sz1, TwipSize sz2)
		{
			return new TwipSize(sz1.Width + sz2.Width, sz1.Height + sz2.Height);
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x000141AC File Offset: 0x000131AC
		public static TwipSize operator -(TwipSize sz1, TwipSize sz2)
		{
			return new TwipSize(sz1.Width - sz2.Width, sz1.Height - sz2.Height);
		}

		// Token: 0x04000E3D RID: 3645
		[XmlAttribute]
		public int Width;

		// Token: 0x04000E3E RID: 3646
		[XmlAttribute]
		public int Height;
	}
}
