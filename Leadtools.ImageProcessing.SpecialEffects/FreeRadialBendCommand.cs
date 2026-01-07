using System;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x0200022A RID: 554
	public class FreeRadialBendCommand : RasterCommand
	{
		// Token: 0x06000498 RID: 1176 RVA: 0x00007FCC File Offset: 0x000073CC
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			ref int int32& = (this.Curve == null) ? 0L : ref this.Curve[0];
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
				int[] curve = this._curve;
				int num4;
				if (curve != null)
				{
					num4 = curve.Length;
				}
				else
				{
					num4 = 0;
				}
				result = <Module>.L_FreeRadBendBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), ref int32&, (uint)num4, (uint)this.Scale, x, num3, (uint)this.Flags);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x00007EB0 File Offset: 0x000072B0
		public FreeRadialBendCommand(int[] curve, int scale, LeadPoint centerPoint, RasterColor fillColor, FreeRadialBendCommandFlags flags)
		{
			this._curve = curve;
			this._scale = scale;
			this._centerPoint = centerPoint;
			this._flags = flags;
			this._fillColor = fillColor;
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x00007E60 File Offset: 0x00007260
		public FreeRadialBendCommand()
		{
			this._curve = new int[100];
			this._scale = 100;
			LeadPoint empty = LeadPoint.Empty;
			this._centerPoint = empty;
			this._flags = FreeRadialBendCommandFlags.WithoutRotate;
			RasterColor fillColor = new RasterColor(0, 0, 0);
			this._fillColor = fillColor;
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x00007EE8 File Offset: 0x000072E8
		public override string ToString()
		{
			return "Free Radial Bend";
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x0600049C RID: 1180 RVA: 0x00007EFC File Offset: 0x000072FC
		// (set) Token: 0x0600049D RID: 1181 RVA: 0x00007F10 File Offset: 0x00007310
		public int[] Curve
		{
			get
			{
				return this._curve;
			}
			set
			{
				this._curve = value;
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x0600049E RID: 1182 RVA: 0x00007F24 File Offset: 0x00007324
		// (set) Token: 0x0600049F RID: 1183 RVA: 0x00007F38 File Offset: 0x00007338
		public int Scale
		{
			get
			{
				return this._scale;
			}
			set
			{
				this._scale = value;
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060004A0 RID: 1184 RVA: 0x00007F4C File Offset: 0x0000734C
		// (set) Token: 0x060004A1 RID: 1185 RVA: 0x00007F64 File Offset: 0x00007364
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

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060004A2 RID: 1186 RVA: 0x00007F78 File Offset: 0x00007378
		// (set) Token: 0x060004A3 RID: 1187 RVA: 0x00007F90 File Offset: 0x00007390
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

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060004A4 RID: 1188 RVA: 0x00007FA4 File Offset: 0x000073A4
		// (set) Token: 0x060004A5 RID: 1189 RVA: 0x00007FB8 File Offset: 0x000073B8
		public FreeRadialBendCommandFlags Flags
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

		// Token: 0x040005AF RID: 1455
		private int[] _curve;

		// Token: 0x040005B0 RID: 1456
		private int _scale;

		// Token: 0x040005B1 RID: 1457
		private LeadPoint _centerPoint;

		// Token: 0x040005B2 RID: 1458
		private RasterColor _fillColor;

		// Token: 0x040005B3 RID: 1459
		private FreeRadialBendCommandFlags _flags;
	}
}
