using System;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x02000261 RID: 609
	public class TunnelCommand : RasterCommand
	{
		// Token: 0x0600067F RID: 1663 RVA: 0x0000CCE4 File Offset: 0x0000C0E4
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				tagPOINT x = this.CenterPoint.X;
				LeadPoint centerPoint = this.CenterPoint;
				*(ref x + 4) = centerPoint.Y;
				RasterColor fillColor = this.FillColor;
				RasterColor fillColor2 = this.FillColor;
				RasterColor fillColor3 = this.FillColor;
				uint num = (uint)((uint)fillColor2.G << 8);
				uint num2 = (uint)((int)fillColor3.B << 16 | (int)num);
				uint num3 = (uint)fillColor.R | num2;
				RasterColor brightColor = this.BrightColor;
				RasterColor brightColor2 = this.BrightColor;
				RasterColor brightColor3 = this.BrightColor;
				uint num4 = (uint)((uint)brightColor2.G << 8);
				uint num5 = (uint)((int)brightColor3.B << 16 | (int)num4);
				uint num6 = (uint)brightColor.R | num5;
				result = <Module>.L_TunnelBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), x, (uint)this.ZValue, this.Distance, (uint)this.Radius, this.Repeat, this.RotationOffset, (uint)this.Stretch, (uint)this.StartBright, (uint)this.EndBright, (uint)this.BrightLength, num6, num3, (uint)this.Flags);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x06000680 RID: 1664 RVA: 0x0000CA44 File Offset: 0x0000BE44
		public TunnelCommand(LeadPoint centerPoint, int zValue, int distance, int radius, int repeat, int rotationOffset, int stretch, int startBright, int endBright, int brightLength, RasterColor brightColor, RasterColor fillColor, TunnelCommandFlags flags)
		{
			this._centerPoint = centerPoint;
			this._zValue = zValue;
			this._distance = distance;
			this._radius = radius;
			this._repeat = repeat;
			this._rotationOffset = rotationOffset;
			this._stretch = stretch;
			this._startBright = startBright;
			this._endBright = endBright;
			this._brightLength = brightLength;
			this._brightColor = brightColor;
			this._fillColor = fillColor;
			this._flags = flags;
		}

		// Token: 0x06000681 RID: 1665 RVA: 0x0000C9B0 File Offset: 0x0000BDB0
		public TunnelCommand()
		{
			LeadPoint empty = LeadPoint.Empty;
			this._centerPoint = empty;
			this._zValue = 0;
			this._distance = 500;
			this._radius = 500;
			this._repeat = -1;
			this._rotationOffset = 0;
			this._stretch = 100;
			this._startBright = 0;
			this._endBright = 0;
			this._brightLength = 50;
			RasterColor brightColor = new RasterColor(0, 0, 0);
			this._brightColor = brightColor;
			RasterColor fillColor = new RasterColor(0, 0, 0);
			this._fillColor = fillColor;
			this._flags = (TunnelCommandFlags.HeightAxis | TunnelCommandFlags.Color);
		}

		// Token: 0x06000682 RID: 1666 RVA: 0x0000CABC File Offset: 0x0000BEBC
		public override string ToString()
		{
			return "Tunnel";
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000683 RID: 1667 RVA: 0x0000CAD0 File Offset: 0x0000BED0
		// (set) Token: 0x06000684 RID: 1668 RVA: 0x0000CAE8 File Offset: 0x0000BEE8
		public LeadPoint CenterPoint
		{
			get
			{
				return this._centerPoint;
			}
			set
			{
				this._centerPoint = value;
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x06000685 RID: 1669 RVA: 0x0000CAFC File Offset: 0x0000BEFC
		// (set) Token: 0x06000686 RID: 1670 RVA: 0x0000CB10 File Offset: 0x0000BF10
		public int ZValue
		{
			get
			{
				return this._zValue;
			}
			set
			{
				this._zValue = value;
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x06000687 RID: 1671 RVA: 0x0000CB24 File Offset: 0x0000BF24
		// (set) Token: 0x06000688 RID: 1672 RVA: 0x0000CB38 File Offset: 0x0000BF38
		public int Distance
		{
			get
			{
				return this._distance;
			}
			set
			{
				this._distance = value;
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06000689 RID: 1673 RVA: 0x0000CB4C File Offset: 0x0000BF4C
		// (set) Token: 0x0600068A RID: 1674 RVA: 0x0000CB60 File Offset: 0x0000BF60
		public int Radius
		{
			get
			{
				return this._radius;
			}
			set
			{
				this._radius = value;
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x0600068B RID: 1675 RVA: 0x0000CB74 File Offset: 0x0000BF74
		// (set) Token: 0x0600068C RID: 1676 RVA: 0x0000CB88 File Offset: 0x0000BF88
		public int Repeat
		{
			get
			{
				return this._repeat;
			}
			set
			{
				this._repeat = value;
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x0600068D RID: 1677 RVA: 0x0000CB9C File Offset: 0x0000BF9C
		// (set) Token: 0x0600068E RID: 1678 RVA: 0x0000CBB0 File Offset: 0x0000BFB0
		public int RotationOffset
		{
			get
			{
				return this._rotationOffset;
			}
			set
			{
				this._rotationOffset = value;
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x0600068F RID: 1679 RVA: 0x0000CBC4 File Offset: 0x0000BFC4
		// (set) Token: 0x06000690 RID: 1680 RVA: 0x0000CBD8 File Offset: 0x0000BFD8
		public int Stretch
		{
			get
			{
				return this._stretch;
			}
			set
			{
				this._stretch = value;
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06000691 RID: 1681 RVA: 0x0000CBEC File Offset: 0x0000BFEC
		// (set) Token: 0x06000692 RID: 1682 RVA: 0x0000CC00 File Offset: 0x0000C000
		public int StartBright
		{
			get
			{
				return this._startBright;
			}
			set
			{
				this._startBright = value;
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000693 RID: 1683 RVA: 0x0000CC14 File Offset: 0x0000C014
		// (set) Token: 0x06000694 RID: 1684 RVA: 0x0000CC28 File Offset: 0x0000C028
		public int EndBright
		{
			get
			{
				return this._endBright;
			}
			set
			{
				this._endBright = value;
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000695 RID: 1685 RVA: 0x0000CC3C File Offset: 0x0000C03C
		// (set) Token: 0x06000696 RID: 1686 RVA: 0x0000CC50 File Offset: 0x0000C050
		public int BrightLength
		{
			get
			{
				return this._brightLength;
			}
			set
			{
				this._brightLength = value;
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000697 RID: 1687 RVA: 0x0000CC64 File Offset: 0x0000C064
		// (set) Token: 0x06000698 RID: 1688 RVA: 0x0000CC7C File Offset: 0x0000C07C
		public RasterColor BrightColor
		{
			get
			{
				return this._brightColor;
			}
			set
			{
				this._brightColor = value;
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000699 RID: 1689 RVA: 0x0000CC90 File Offset: 0x0000C090
		// (set) Token: 0x0600069A RID: 1690 RVA: 0x0000CCA8 File Offset: 0x0000C0A8
		public RasterColor FillColor
		{
			get
			{
				return this._fillColor;
			}
			set
			{
				this._fillColor = value;
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x0600069B RID: 1691 RVA: 0x0000CCBC File Offset: 0x0000C0BC
		// (set) Token: 0x0600069C RID: 1692 RVA: 0x0000CCD0 File Offset: 0x0000C0D0
		public TunnelCommandFlags Flags
		{
			get
			{
				return this._flags;
			}
			set
			{
				this._flags = value;
			}
		}

		// Token: 0x040006F3 RID: 1779
		private LeadPoint _centerPoint;

		// Token: 0x040006F4 RID: 1780
		private int _zValue;

		// Token: 0x040006F5 RID: 1781
		private int _distance;

		// Token: 0x040006F6 RID: 1782
		private int _radius;

		// Token: 0x040006F7 RID: 1783
		private int _repeat;

		// Token: 0x040006F8 RID: 1784
		private int _rotationOffset;

		// Token: 0x040006F9 RID: 1785
		private int _stretch;

		// Token: 0x040006FA RID: 1786
		private int _startBright;

		// Token: 0x040006FB RID: 1787
		private int _endBright;

		// Token: 0x040006FC RID: 1788
		private int _brightLength;

		// Token: 0x040006FD RID: 1789
		private RasterColor _brightColor;

		// Token: 0x040006FE RID: 1790
		private RasterColor _fillColor;

		// Token: 0x040006FF RID: 1791
		private TunnelCommandFlags _flags;
	}
}
