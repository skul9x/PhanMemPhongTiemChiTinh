using System;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x02000226 RID: 550
	public class FreeHandWaveCommand : RasterCommand
	{
		// Token: 0x0600047C RID: 1148 RVA: 0x00007BB0 File Offset: 0x00006FB0
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			ref int int32& = (this.Amplitudes == null) ? 0L : ref this.Amplitudes[0];
			int result;
			try
			{
				RasterColor fillColor = this.FillColor;
				RasterColor fillColor2 = this.FillColor;
				RasterColor fillColor3 = this.FillColor;
				uint num = (uint)((uint)fillColor2.G << 8);
				uint num2 = (uint)((int)fillColor3.B << 16 | (int)num);
				uint num3 = (uint)fillColor.R | num2;
				int num4;
				if (this.Amplitudes != null)
				{
					num4 = this.Amplitudes.Length;
				}
				else
				{
					num4 = 0;
				}
				result = <Module>.L_FreeHandWaveBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), ref int32&, (uint)num4, (uint)this.Scale, (uint)this.WaveLength, this.Angle, num3, (uint)this.Flags);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x00007A68 File Offset: 0x00006E68
		public FreeHandWaveCommand(int[] amplitudes, int scale, int waveLength, int angle, RasterColor fillColor, FreeHandWaveCommandFlags flags)
		{
			this._amplitudes = amplitudes;
			this._scale = scale;
			this._waveLength = waveLength;
			this._angle = angle;
			this._fillColor = fillColor;
			this._flags = flags;
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x00007A18 File Offset: 0x00006E18
		public FreeHandWaveCommand()
		{
			this._amplitudes = new int[100];
			this._scale = 100;
			this._waveLength = 100;
			this._angle = 0;
			RasterColor fillColor = new RasterColor(0, 0, 0);
			this._fillColor = fillColor;
			this._flags = FreeHandWaveCommandFlags.Period;
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x00007AA8 File Offset: 0x00006EA8
		public override string ToString()
		{
			return "Free Hand Wave";
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000480 RID: 1152 RVA: 0x00007ABC File Offset: 0x00006EBC
		// (set) Token: 0x06000481 RID: 1153 RVA: 0x00007AD0 File Offset: 0x00006ED0
		public int[] Amplitudes
		{
			get
			{
				return this._amplitudes;
			}
			set
			{
				this._amplitudes = value;
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000482 RID: 1154 RVA: 0x00007AE4 File Offset: 0x00006EE4
		// (set) Token: 0x06000483 RID: 1155 RVA: 0x00007AF8 File Offset: 0x00006EF8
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

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000484 RID: 1156 RVA: 0x00007B0C File Offset: 0x00006F0C
		// (set) Token: 0x06000485 RID: 1157 RVA: 0x00007B20 File Offset: 0x00006F20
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

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x06000486 RID: 1158 RVA: 0x00007B34 File Offset: 0x00006F34
		// (set) Token: 0x06000487 RID: 1159 RVA: 0x00007B48 File Offset: 0x00006F48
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

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000488 RID: 1160 RVA: 0x00007B5C File Offset: 0x00006F5C
		// (set) Token: 0x06000489 RID: 1161 RVA: 0x00007B74 File Offset: 0x00006F74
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

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x0600048A RID: 1162 RVA: 0x00007B88 File Offset: 0x00006F88
		// (set) Token: 0x0600048B RID: 1163 RVA: 0x00007B9C File Offset: 0x00006F9C
		public FreeHandWaveCommandFlags Flags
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

		// Token: 0x04000598 RID: 1432
		private int[] _amplitudes;

		// Token: 0x04000599 RID: 1433
		private int _scale;

		// Token: 0x0400059A RID: 1434
		private int _waveLength;

		// Token: 0x0400059B RID: 1435
		private int _angle;

		// Token: 0x0400059C RID: 1436
		private RasterColor _fillColor;

		// Token: 0x0400059D RID: 1437
		private FreeHandWaveCommandFlags _flags;
	}
}
