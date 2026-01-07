using System;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x02000265 RID: 613
	public class WaveCommand : RasterCommand
	{
		// Token: 0x060006B0 RID: 1712 RVA: 0x0000D2DC File Offset: 0x0000C6DC
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				RasterColor fillColor = this.FillColor;
				RasterColor fillColor2 = this.FillColor;
				RasterColor fillColor3 = this.FillColor;
				uint num = (uint)((uint)fillColor2.G << 8);
				uint num2 = (uint)((int)fillColor3.B << 16 | (int)num);
				uint num3 = (uint)fillColor.R | num2;
				result = <Module>.L_WaveBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), (uint)this.Amplitude, (uint)this.WaveLength, this.Angle, (uint)this.HorizontalFactor, (uint)this.VerticalFactor, num3, (uint)this.Flags);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x060006B1 RID: 1713 RVA: 0x0000D164 File Offset: 0x0000C564
		public WaveCommand(int amplitude, int waveLength, int angle, int horizontalFactor, int verticalFactor, RasterColor fillColor, WaveCommandFlags flags)
		{
			this._amplitude = amplitude;
			this._waveLength = waveLength;
			this._angle = angle;
			this._horizontalFactor = horizontalFactor;
			this._verticalFactor = verticalFactor;
			this._fillColor = fillColor;
			this._flags = flags;
		}

		// Token: 0x060006B2 RID: 1714 RVA: 0x0000D110 File Offset: 0x0000C510
		public WaveCommand()
		{
			this._amplitude = 1;
			this._waveLength = 100;
			this._angle = 0;
			this._horizontalFactor = 100;
			this._verticalFactor = 100;
			RasterColor fillColor = new RasterColor(0, 0, 0);
			this._fillColor = fillColor;
			this._flags = WaveCommandFlags.SinWave;
		}

		// Token: 0x060006B3 RID: 1715 RVA: 0x0000D1AC File Offset: 0x0000C5AC
		public override string ToString()
		{
			return "Wave";
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x060006B4 RID: 1716 RVA: 0x0000D1C0 File Offset: 0x0000C5C0
		// (set) Token: 0x060006B5 RID: 1717 RVA: 0x0000D1D4 File Offset: 0x0000C5D4
		public int Amplitude
		{
			get
			{
				return this._amplitude;
			}
			set
			{
				this._amplitude = value;
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x060006B6 RID: 1718 RVA: 0x0000D1E8 File Offset: 0x0000C5E8
		// (set) Token: 0x060006B7 RID: 1719 RVA: 0x0000D1FC File Offset: 0x0000C5FC
		public int WaveLength
		{
			get
			{
				return this._waveLength;
			}
			set
			{
				this._waveLength = value;
			}
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x060006B8 RID: 1720 RVA: 0x0000D210 File Offset: 0x0000C610
		// (set) Token: 0x060006B9 RID: 1721 RVA: 0x0000D224 File Offset: 0x0000C624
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

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x060006BA RID: 1722 RVA: 0x0000D238 File Offset: 0x0000C638
		// (set) Token: 0x060006BB RID: 1723 RVA: 0x0000D24C File Offset: 0x0000C64C
		public int HorizontalFactor
		{
			get
			{
				return this._horizontalFactor;
			}
			set
			{
				this._horizontalFactor = value;
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x060006BC RID: 1724 RVA: 0x0000D260 File Offset: 0x0000C660
		// (set) Token: 0x060006BD RID: 1725 RVA: 0x0000D274 File Offset: 0x0000C674
		public int VerticalFactor
		{
			get
			{
				return this._verticalFactor;
			}
			set
			{
				this._verticalFactor = value;
			}
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x060006BE RID: 1726 RVA: 0x0000D288 File Offset: 0x0000C688
		// (set) Token: 0x060006BF RID: 1727 RVA: 0x0000D2A0 File Offset: 0x0000C6A0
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

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x060006C0 RID: 1728 RVA: 0x0000D2B4 File Offset: 0x0000C6B4
		// (set) Token: 0x060006C1 RID: 1729 RVA: 0x0000D2C8 File Offset: 0x0000C6C8
		public WaveCommandFlags Flags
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

		// Token: 0x04000714 RID: 1812
		private int _amplitude;

		// Token: 0x04000715 RID: 1813
		private int _waveLength;

		// Token: 0x04000716 RID: 1814
		private int _angle;

		// Token: 0x04000717 RID: 1815
		private int _horizontalFactor;

		// Token: 0x04000718 RID: 1816
		private int _verticalFactor;

		// Token: 0x04000719 RID: 1817
		private RasterColor _fillColor;

		// Token: 0x0400071A RID: 1818
		private WaveCommandFlags _flags;
	}
}
