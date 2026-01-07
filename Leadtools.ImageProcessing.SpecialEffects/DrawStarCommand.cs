using System;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x02000220 RID: 544
	public class DrawStarCommand : RasterCommand
	{
		// Token: 0x06000440 RID: 1088 RVA: 0x000074F8 File Offset: 0x000068F8
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				_STARINFO starinfo = 68;
				LeadPoint centerPoint = this.CenterPoint;
				*(ref starinfo + 4) = centerPoint.X;
				LeadPoint centerPoint2 = this.CenterPoint;
				*(ref starinfo + 8) = centerPoint2.Y;
				*(ref starinfo + 12) = this.Spoke;
				*(ref starinfo + 16) = this.StarWidth;
				*(ref starinfo + 20) = this.StarHeight;
				*(ref starinfo + 24) = this.HoleSize;
				*(ref starinfo + 28) = this.Phase;
				*(ref starinfo + 32) = this.Angle;
				*(ref starinfo + 36) = this.DistanceOpacity;
				*(ref starinfo + 40) = this.SpokeDivision;
				*(ref starinfo + 44) = this.AngleOpacity;
				*(ref starinfo + 48) = this.BorderOpacity;
				RasterColor lowerColorFill = this.LowerColorFill;
				RasterColor lowerColorFill2 = this.LowerColorFill;
				RasterColor lowerColorFill3 = this.LowerColorFill;
				uint num = (uint)((uint)lowerColorFill2.G << 8);
				uint num2 = (uint)((int)lowerColorFill3.B << 16 | (int)num);
				*(ref starinfo + 52) = (int)((uint)lowerColorFill.R | num2);
				RasterColor upperColorFill = this.UpperColorFill;
				RasterColor upperColorFill2 = this.UpperColorFill;
				RasterColor upperColorFill3 = this.UpperColorFill;
				uint num3 = (uint)((uint)upperColorFill2.G << 8);
				uint num4 = (uint)((int)upperColorFill3.B << 16 | (int)num3);
				*(ref starinfo + 56) = (int)((uint)upperColorFill.R | num4);
				*(ref starinfo + 60) = this.Opacity;
				*(ref starinfo + 64) = (int)this.Flags;
				result = <Module>.L_DrawStarBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), &starinfo, 0U);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x000071F8 File Offset: 0x000065F8
		public DrawStarCommand(LeadPoint centerPoint, int spoke, int starWidth, int starHeight, int holeSize, int phase, int angle, int distanceOpacity, int spokeDivision, int angleOpacity, int borderOpacity, RasterColor lowerColorFill, RasterColor upperColorFill, int opacity, DrawStarCommandFlags flags)
		{
			this._centerPoint = centerPoint;
			this._spoke = spoke;
			this._starWidth = starWidth;
			this._starHeight = starHeight;
			this._holeSize = holeSize;
			this._phase = phase;
			this._angle = angle;
			this._distanceOpacity = distanceOpacity;
			this._spokeDivision = spokeDivision;
			this._angleOpacity = angleOpacity;
			this._borderOpacity = borderOpacity;
			this._lowerColorFill = lowerColorFill;
			this._upperColorFill = upperColorFill;
			this._opacity = opacity;
			this._flags = flags;
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x0000714C File Offset: 0x0000654C
		public DrawStarCommand()
		{
			LeadPoint empty = LeadPoint.Empty;
			this._centerPoint = empty;
			this._spoke = 20;
			this._starWidth = 300;
			this._starHeight = 300;
			this._holeSize = 50;
			this._phase = 0;
			this._angle = 0;
			this._distanceOpacity = 0;
			this._spokeDivision = 0;
			this._angleOpacity = 0;
			this._borderOpacity = 0;
			RasterColor lowerColorFill = new RasterColor(255, 0, 0);
			this._lowerColorFill = lowerColorFill;
			RasterColor upperColorFill = new RasterColor(0, 0, 255);
			this._upperColorFill = upperColorFill;
			this._opacity = 100;
			this._flags = DrawStarCommandFlags.Inside;
		}

		// Token: 0x06000443 RID: 1091 RVA: 0x000074E4 File Offset: 0x000068E4
		public override string ToString()
		{
			return "Draw Star";
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000444 RID: 1092 RVA: 0x00007280 File Offset: 0x00006680
		// (set) Token: 0x06000445 RID: 1093 RVA: 0x00007298 File Offset: 0x00006698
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

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000446 RID: 1094 RVA: 0x000072AC File Offset: 0x000066AC
		// (set) Token: 0x06000447 RID: 1095 RVA: 0x000072C0 File Offset: 0x000066C0
		public int Spoke
		{
			get
			{
				return this._spoke;
			}
			set
			{
				this._spoke = value;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000448 RID: 1096 RVA: 0x000072D4 File Offset: 0x000066D4
		// (set) Token: 0x06000449 RID: 1097 RVA: 0x000072E8 File Offset: 0x000066E8
		public int StarWidth
		{
			get
			{
				return this._starWidth;
			}
			set
			{
				this._starWidth = value;
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x0600044A RID: 1098 RVA: 0x000072FC File Offset: 0x000066FC
		// (set) Token: 0x0600044B RID: 1099 RVA: 0x00007310 File Offset: 0x00006710
		public int StarHeight
		{
			get
			{
				return this._starHeight;
			}
			set
			{
				this._starHeight = value;
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x0600044C RID: 1100 RVA: 0x00007324 File Offset: 0x00006724
		// (set) Token: 0x0600044D RID: 1101 RVA: 0x00007338 File Offset: 0x00006738
		public int HoleSize
		{
			get
			{
				return this._holeSize;
			}
			set
			{
				this._holeSize = value;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x0600044E RID: 1102 RVA: 0x0000734C File Offset: 0x0000674C
		// (set) Token: 0x0600044F RID: 1103 RVA: 0x00007360 File Offset: 0x00006760
		public int Phase
		{
			get
			{
				return this._phase;
			}
			set
			{
				this._phase = value;
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000450 RID: 1104 RVA: 0x00007374 File Offset: 0x00006774
		// (set) Token: 0x06000451 RID: 1105 RVA: 0x00007388 File Offset: 0x00006788
		public int Angle
		{
			get
			{
				return this._angle;
			}
			set
			{
				this._angle = value;
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000452 RID: 1106 RVA: 0x0000739C File Offset: 0x0000679C
		// (set) Token: 0x06000453 RID: 1107 RVA: 0x000073B0 File Offset: 0x000067B0
		public int DistanceOpacity
		{
			get
			{
				return this._distanceOpacity;
			}
			set
			{
				this._distanceOpacity = value;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000454 RID: 1108 RVA: 0x000073C4 File Offset: 0x000067C4
		// (set) Token: 0x06000455 RID: 1109 RVA: 0x000073D8 File Offset: 0x000067D8
		public int SpokeDivision
		{
			get
			{
				return this._spokeDivision;
			}
			set
			{
				this._spokeDivision = value;
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000456 RID: 1110 RVA: 0x000073EC File Offset: 0x000067EC
		// (set) Token: 0x06000457 RID: 1111 RVA: 0x00007400 File Offset: 0x00006800
		public int AngleOpacity
		{
			get
			{
				return this._angleOpacity;
			}
			set
			{
				this._angleOpacity = value;
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000458 RID: 1112 RVA: 0x00007414 File Offset: 0x00006814
		// (set) Token: 0x06000459 RID: 1113 RVA: 0x00007428 File Offset: 0x00006828
		public int BorderOpacity
		{
			get
			{
				return this._borderOpacity;
			}
			set
			{
				this._borderOpacity = value;
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x0600045A RID: 1114 RVA: 0x0000743C File Offset: 0x0000683C
		// (set) Token: 0x0600045B RID: 1115 RVA: 0x00007454 File Offset: 0x00006854
		public RasterColor LowerColorFill
		{
			get
			{
				return this._lowerColorFill;
			}
			set
			{
				this._lowerColorFill = value;
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x0600045C RID: 1116 RVA: 0x00007468 File Offset: 0x00006868
		// (set) Token: 0x0600045D RID: 1117 RVA: 0x00007480 File Offset: 0x00006880
		public RasterColor UpperColorFill
		{
			get
			{
				return this._upperColorFill;
			}
			set
			{
				this._upperColorFill = value;
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x0600045E RID: 1118 RVA: 0x00007494 File Offset: 0x00006894
		// (set) Token: 0x0600045F RID: 1119 RVA: 0x000074A8 File Offset: 0x000068A8
		public int Opacity
		{
			get
			{
				return this._opacity;
			}
			set
			{
				this._opacity = value;
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000460 RID: 1120 RVA: 0x000074BC File Offset: 0x000068BC
		// (set) Token: 0x06000461 RID: 1121 RVA: 0x000074D0 File Offset: 0x000068D0
		public DrawStarCommandFlags Flags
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

		// Token: 0x04000578 RID: 1400
		private LeadPoint _centerPoint;

		// Token: 0x04000579 RID: 1401
		private int _spoke;

		// Token: 0x0400057A RID: 1402
		private int _starWidth;

		// Token: 0x0400057B RID: 1403
		private int _starHeight;

		// Token: 0x0400057C RID: 1404
		private int _holeSize;

		// Token: 0x0400057D RID: 1405
		private int _phase;

		// Token: 0x0400057E RID: 1406
		private int _angle;

		// Token: 0x0400057F RID: 1407
		private int _distanceOpacity;

		// Token: 0x04000580 RID: 1408
		private int _spokeDivision;

		// Token: 0x04000581 RID: 1409
		private int _angleOpacity;

		// Token: 0x04000582 RID: 1410
		private int _borderOpacity;

		// Token: 0x04000583 RID: 1411
		private RasterColor _lowerColorFill;

		// Token: 0x04000584 RID: 1412
		private RasterColor _upperColorFill;

		// Token: 0x04000585 RID: 1413
		private int _opacity;

		// Token: 0x04000586 RID: 1414
		private DrawStarCommandFlags _flags;
	}
}
