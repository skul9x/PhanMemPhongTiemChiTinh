using System;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x02000247 RID: 583
	public class PlaneCommand : RasterCommand
	{
		// Token: 0x060005AB RID: 1451 RVA: 0x0000AF2C File Offset: 0x0000A32C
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
				result = <Module>.L_PlaneBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), x, (uint)this.ZValue, this.Distance, (uint)this.PlaneOffset, this.Repeat, this.PyramidAngle, (uint)this.Stretch, (uint)this.StartBright, (uint)this.EndBright, (uint)this.BrightLength, num6, num3, (uint)this.Flags);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x060005AC RID: 1452 RVA: 0x0000AC8C File Offset: 0x0000A08C
		public PlaneCommand(LeadPoint centerPoint, int zValue, int distance, int planeOffset, int repeat, int pyramidAngle, int stretch, int startBright, int endBright, int brightLength, RasterColor brightColor, RasterColor fillColor, PlaneCommandFlags flags)
		{
			this._centerPoint = centerPoint;
			this._zValue = zValue;
			this._distance = distance;
			this._planeOffset = planeOffset;
			this._repeat = repeat;
			this._pyramidAngle = pyramidAngle;
			this._stretch = stretch;
			this._startBright = startBright;
			this._endBright = endBright;
			this._brightLength = brightLength;
			this._brightColor = brightColor;
			this._fillColor = fillColor;
			this._flags = flags;
		}

		// Token: 0x060005AD RID: 1453 RVA: 0x0000ABF4 File Offset: 0x00009FF4
		public PlaneCommand()
		{
			LeadPoint empty = LeadPoint.Empty;
			this._centerPoint = empty;
			this._zValue = 0;
			this._distance = 500;
			this._planeOffset = 500;
			this._repeat = -1;
			this._pyramidAngle = 0;
			this._stretch = 100;
			this._startBright = 0;
			this._endBright = 0;
			this._brightLength = 50;
			RasterColor brightColor = new RasterColor(0, 0, 0);
			this._brightColor = brightColor;
			RasterColor fillColor = new RasterColor(0, 0, 0);
			this._fillColor = fillColor;
			this._flags = (PlaneCommandFlags.Down | PlaneCommandFlags.Up | PlaneCommandFlags.Right | PlaneCommandFlags.Left | PlaneCommandFlags.Color);
		}

		// Token: 0x060005AE RID: 1454 RVA: 0x0000AD04 File Offset: 0x0000A104
		public override string ToString()
		{
			return "Plane";
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x060005AF RID: 1455 RVA: 0x0000AD18 File Offset: 0x0000A118
		// (set) Token: 0x060005B0 RID: 1456 RVA: 0x0000AD30 File Offset: 0x0000A130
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

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x060005B1 RID: 1457 RVA: 0x0000AD44 File Offset: 0x0000A144
		// (set) Token: 0x060005B2 RID: 1458 RVA: 0x0000AD58 File Offset: 0x0000A158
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

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x060005B3 RID: 1459 RVA: 0x0000AD6C File Offset: 0x0000A16C
		// (set) Token: 0x060005B4 RID: 1460 RVA: 0x0000AD80 File Offset: 0x0000A180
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

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x060005B5 RID: 1461 RVA: 0x0000AD94 File Offset: 0x0000A194
		// (set) Token: 0x060005B6 RID: 1462 RVA: 0x0000ADA8 File Offset: 0x0000A1A8
		public int PlaneOffset
		{
			get
			{
				return this._planeOffset;
			}
			set
			{
				this._planeOffset = value;
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x060005B7 RID: 1463 RVA: 0x0000ADBC File Offset: 0x0000A1BC
		// (set) Token: 0x060005B8 RID: 1464 RVA: 0x0000ADD0 File Offset: 0x0000A1D0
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

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x060005B9 RID: 1465 RVA: 0x0000ADE4 File Offset: 0x0000A1E4
		// (set) Token: 0x060005BA RID: 1466 RVA: 0x0000ADF8 File Offset: 0x0000A1F8
		public int PyramidAngle
		{
			get
			{
				return this._pyramidAngle;
			}
			set
			{
				this._pyramidAngle = value;
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x060005BB RID: 1467 RVA: 0x0000AE0C File Offset: 0x0000A20C
		// (set) Token: 0x060005BC RID: 1468 RVA: 0x0000AE20 File Offset: 0x0000A220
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

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x060005BD RID: 1469 RVA: 0x0000AE34 File Offset: 0x0000A234
		// (set) Token: 0x060005BE RID: 1470 RVA: 0x0000AE48 File Offset: 0x0000A248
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

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x060005BF RID: 1471 RVA: 0x0000AE5C File Offset: 0x0000A25C
		// (set) Token: 0x060005C0 RID: 1472 RVA: 0x0000AE70 File Offset: 0x0000A270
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

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x060005C1 RID: 1473 RVA: 0x0000AE84 File Offset: 0x0000A284
		// (set) Token: 0x060005C2 RID: 1474 RVA: 0x0000AE98 File Offset: 0x0000A298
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

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x060005C3 RID: 1475 RVA: 0x0000AEAC File Offset: 0x0000A2AC
		// (set) Token: 0x060005C4 RID: 1476 RVA: 0x0000AEC4 File Offset: 0x0000A2C4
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

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x060005C5 RID: 1477 RVA: 0x0000AED8 File Offset: 0x0000A2D8
		// (set) Token: 0x060005C6 RID: 1478 RVA: 0x0000AEF0 File Offset: 0x0000A2F0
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

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x060005C7 RID: 1479 RVA: 0x0000AF04 File Offset: 0x0000A304
		// (set) Token: 0x060005C8 RID: 1480 RVA: 0x0000AF18 File Offset: 0x0000A318
		public PlaneCommandFlags Flags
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

		// Token: 0x04000661 RID: 1633
		private LeadPoint _centerPoint;

		// Token: 0x04000662 RID: 1634
		private int _zValue;

		// Token: 0x04000663 RID: 1635
		private int _distance;

		// Token: 0x04000664 RID: 1636
		private int _planeOffset;

		// Token: 0x04000665 RID: 1637
		private int _repeat;

		// Token: 0x04000666 RID: 1638
		private int _pyramidAngle;

		// Token: 0x04000667 RID: 1639
		private int _stretch;

		// Token: 0x04000668 RID: 1640
		private int _startBright;

		// Token: 0x04000669 RID: 1641
		private int _endBright;

		// Token: 0x0400066A RID: 1642
		private int _brightLength;

		// Token: 0x0400066B RID: 1643
		private RasterColor _brightColor;

		// Token: 0x0400066C RID: 1644
		private RasterColor _fillColor;

		// Token: 0x0400066D RID: 1645
		private PlaneCommandFlags _flags;
	}
}
