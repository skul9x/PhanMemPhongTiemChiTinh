using System;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x0200024A RID: 586
	public class IntensityDetectCommand : RasterCommand
	{
		// Token: 0x060004CE RID: 1230 RVA: 0x0000918C File Offset: 0x0000858C
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				RasterColor outColor = this.OutColor;
				RasterColor outColor2 = this.OutColor;
				RasterColor outColor3 = this.OutColor;
				RasterColor inColor = this.InColor;
				RasterColor inColor2 = this.InColor;
				RasterColor inColor3 = this.InColor;
				uint num = (uint)((uint)outColor2.G << 8);
				uint num2 = (uint)((int)outColor3.B << 16 | (int)num);
				uint num3 = (uint)((uint)inColor2.G << 8);
				uint num4 = (uint)((int)inColor3.B << 16 | (int)num3);
				result = <Module>.L_IntensityDetectBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), (uint)this.LowThreshold, (uint)this.HighThreshold, (uint)inColor.R | num4, (uint)outColor.R | num2, (uint)this.Channel, 0U);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x060004CF RID: 1231 RVA: 0x00009070 File Offset: 0x00008470
		public IntensityDetectCommand(int low, int high, RasterColor inColor, RasterColor outColor, IntensityDetectCommandFlags channel)
		{
			this._low = low;
			this._high = high;
			this._inColor = inColor;
			this._outColor = outColor;
			this._channel = channel;
		}

		// Token: 0x060004D0 RID: 1232 RVA: 0x00008FC8 File Offset: 0x000083C8
		public IntensityDetectCommand()
		{
			this._low = 0;
			this._high = 0;
			this._inColor.A = byte.MaxValue;
			this._inColor.R = 128;
			this._inColor.G = 128;
			this._inColor.B = 128;
			this._outColor.A = byte.MaxValue;
			this._outColor.R = byte.MaxValue;
			this._outColor.G = byte.MaxValue;
			this._outColor.B = byte.MaxValue;
			this._channel = IntensityDetectCommandFlags.Master;
		}

		// Token: 0x060004D1 RID: 1233 RVA: 0x000090A8 File Offset: 0x000084A8
		public override string ToString()
		{
			return "Intensity Detect";
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060004D2 RID: 1234 RVA: 0x000090BC File Offset: 0x000084BC
		// (set) Token: 0x060004D3 RID: 1235 RVA: 0x00009128 File Offset: 0x00008528
		public int LowThreshold
		{
			get
			{
				return this._low;
			}
			set
			{
				this._low = value;
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060004D4 RID: 1236 RVA: 0x000090D0 File Offset: 0x000084D0
		// (set) Token: 0x060004D5 RID: 1237 RVA: 0x0000913C File Offset: 0x0000853C
		public int HighThreshold
		{
			get
			{
				return this._high;
			}
			set
			{
				this._high = value;
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060004D6 RID: 1238 RVA: 0x000090F8 File Offset: 0x000084F8
		// (set) Token: 0x060004D7 RID: 1239 RVA: 0x00009164 File Offset: 0x00008564
		public RasterColor InColor
		{
			get
			{
				return this._inColor;
			}
			set
			{
				this._inColor = value;
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060004D8 RID: 1240 RVA: 0x00009110 File Offset: 0x00008510
		// (set) Token: 0x060004D9 RID: 1241 RVA: 0x00009178 File Offset: 0x00008578
		public RasterColor OutColor
		{
			get
			{
				return this._outColor;
			}
			set
			{
				this._outColor = value;
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060004DA RID: 1242 RVA: 0x000090E4 File Offset: 0x000084E4
		// (set) Token: 0x060004DB RID: 1243 RVA: 0x00009150 File Offset: 0x00008550
		public IntensityDetectCommandFlags Channel
		{
			get
			{
				return this._channel;
			}
			set
			{
				this._channel = value;
			}
		}

		// Token: 0x040005B2 RID: 1458
		private int _low;

		// Token: 0x040005B3 RID: 1459
		private int _high;

		// Token: 0x040005B4 RID: 1460
		private RasterColor _inColor;

		// Token: 0x040005B5 RID: 1461
		private RasterColor _outColor;

		// Token: 0x040005B6 RID: 1462
		private IntensityDetectCommandFlags _channel;
	}
}
