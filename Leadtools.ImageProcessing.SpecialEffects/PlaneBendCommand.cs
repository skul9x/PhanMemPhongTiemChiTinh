using System;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x02000245 RID: 581
	public class PlaneBendCommand : RasterCommand
	{
		// Token: 0x0600058B RID: 1419 RVA: 0x0000AACC File Offset: 0x00009ECC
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
				result = <Module>.L_PlaneBendBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), x, (uint)this.ZValue, this.Distance, (uint)this.PlaneOffset, this.Repeat, this.PyramidAngle, (uint)this.Stretch, (uint)this.BendFactor, (uint)this.StartBright, (uint)this.EndBright, (uint)this.BrightLength, num6, num3, (uint)this.Flags);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x0600058C RID: 1420 RVA: 0x0000A7FC File Offset: 0x00009BFC
		public PlaneBendCommand(LeadPoint centerPoint, int zValue, int distance, int planeOffset, int repeat, int pyramidAngle, int stretch, int bendFactor, int startBright, int endBright, int brightLength, RasterColor brightColor, RasterColor fillColor, PlaneCommandFlags flags)
		{
			this._centerPoint = centerPoint;
			this._zValue = zValue;
			this._distance = distance;
			this._planeOffset = planeOffset;
			this._repeat = repeat;
			this._pyramidAngle = pyramidAngle;
			this._stretch = stretch;
			this._bendFactor = bendFactor;
			this._startBright = startBright;
			this._endBright = endBright;
			this._brightLength = brightLength;
			this._brightColor = brightColor;
			this._fillColor = fillColor;
			this._flags = flags;
		}

		// Token: 0x0600058D RID: 1421 RVA: 0x0000A758 File Offset: 0x00009B58
		public PlaneBendCommand()
		{
			LeadPoint empty = LeadPoint.Empty;
			this._centerPoint = empty;
			this._zValue = 0;
			this._distance = 500;
			this._planeOffset = 500;
			this._repeat = -1;
			this._pyramidAngle = 0;
			this._stretch = 100;
			this._bendFactor = 300;
			this._startBright = 0;
			this._endBright = 0;
			this._brightLength = 50;
			RasterColor brightColor = new RasterColor(0, 0, 0);
			this._brightColor = brightColor;
			RasterColor fillColor = new RasterColor(0, 0, 0);
			this._fillColor = fillColor;
			this._flags = (PlaneCommandFlags.Down | PlaneCommandFlags.Up | PlaneCommandFlags.Right | PlaneCommandFlags.Left | PlaneCommandFlags.Color);
		}

		// Token: 0x0600058E RID: 1422 RVA: 0x0000A87C File Offset: 0x00009C7C
		public override string ToString()
		{
			return "Plane Bend";
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x0600058F RID: 1423 RVA: 0x0000A890 File Offset: 0x00009C90
		// (set) Token: 0x06000590 RID: 1424 RVA: 0x0000A8A8 File Offset: 0x00009CA8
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

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x06000591 RID: 1425 RVA: 0x0000A8BC File Offset: 0x00009CBC
		// (set) Token: 0x06000592 RID: 1426 RVA: 0x0000A8D0 File Offset: 0x00009CD0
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

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000593 RID: 1427 RVA: 0x0000A8E4 File Offset: 0x00009CE4
		// (set) Token: 0x06000594 RID: 1428 RVA: 0x0000A8F8 File Offset: 0x00009CF8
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

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000595 RID: 1429 RVA: 0x0000A90C File Offset: 0x00009D0C
		// (set) Token: 0x06000596 RID: 1430 RVA: 0x0000A920 File Offset: 0x00009D20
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

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000597 RID: 1431 RVA: 0x0000A934 File Offset: 0x00009D34
		// (set) Token: 0x06000598 RID: 1432 RVA: 0x0000A948 File Offset: 0x00009D48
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

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000599 RID: 1433 RVA: 0x0000A95C File Offset: 0x00009D5C
		// (set) Token: 0x0600059A RID: 1434 RVA: 0x0000A970 File Offset: 0x00009D70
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

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x0600059B RID: 1435 RVA: 0x0000A984 File Offset: 0x00009D84
		// (set) Token: 0x0600059C RID: 1436 RVA: 0x0000A998 File Offset: 0x00009D98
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

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x0600059D RID: 1437 RVA: 0x0000A9AC File Offset: 0x00009DAC
		// (set) Token: 0x0600059E RID: 1438 RVA: 0x0000A9C0 File Offset: 0x00009DC0
		public int BendFactor
		{
			get
			{
				return this._bendFactor;
			}
			set
			{
				this._bendFactor = value;
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x0600059F RID: 1439 RVA: 0x0000A9D4 File Offset: 0x00009DD4
		// (set) Token: 0x060005A0 RID: 1440 RVA: 0x0000A9E8 File Offset: 0x00009DE8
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

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x060005A1 RID: 1441 RVA: 0x0000A9FC File Offset: 0x00009DFC
		// (set) Token: 0x060005A2 RID: 1442 RVA: 0x0000AA10 File Offset: 0x00009E10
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

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x060005A3 RID: 1443 RVA: 0x0000AA24 File Offset: 0x00009E24
		// (set) Token: 0x060005A4 RID: 1444 RVA: 0x0000AA38 File Offset: 0x00009E38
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

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x060005A5 RID: 1445 RVA: 0x0000AA4C File Offset: 0x00009E4C
		// (set) Token: 0x060005A6 RID: 1446 RVA: 0x0000AA64 File Offset: 0x00009E64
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

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x060005A7 RID: 1447 RVA: 0x0000AA78 File Offset: 0x00009E78
		// (set) Token: 0x060005A8 RID: 1448 RVA: 0x0000AA90 File Offset: 0x00009E90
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

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x060005A9 RID: 1449 RVA: 0x0000AAA4 File Offset: 0x00009EA4
		// (set) Token: 0x060005AA RID: 1450 RVA: 0x0000AAB8 File Offset: 0x00009EB8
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

		// Token: 0x0400064B RID: 1611
		private LeadPoint _centerPoint;

		// Token: 0x0400064C RID: 1612
		private int _zValue;

		// Token: 0x0400064D RID: 1613
		private int _distance;

		// Token: 0x0400064E RID: 1614
		private int _planeOffset;

		// Token: 0x0400064F RID: 1615
		private int _repeat;

		// Token: 0x04000650 RID: 1616
		private int _pyramidAngle;

		// Token: 0x04000651 RID: 1617
		private int _stretch;

		// Token: 0x04000652 RID: 1618
		private int _bendFactor;

		// Token: 0x04000653 RID: 1619
		private int _startBright;

		// Token: 0x04000654 RID: 1620
		private int _endBright;

		// Token: 0x04000655 RID: 1621
		private int _brightLength;

		// Token: 0x04000656 RID: 1622
		private RasterColor _brightColor;

		// Token: 0x04000657 RID: 1623
		private RasterColor _fillColor;

		// Token: 0x04000658 RID: 1624
		private PlaneCommandFlags _flags;
	}
}
