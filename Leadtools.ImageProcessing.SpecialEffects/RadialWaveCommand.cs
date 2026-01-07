using System;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x02000253 RID: 595
	public class RadialWaveCommand : RasterCommand
	{
		// Token: 0x06000613 RID: 1555 RVA: 0x0000BC44 File Offset: 0x0000B044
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
				result = <Module>.L_RadWaveBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), (uint)this.Amplitude, (uint)this.WaveLength, this.Phase, x, num3, (uint)this.Flags);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x06000614 RID: 1556 RVA: 0x0000BAF8 File Offset: 0x0000AEF8
		public RadialWaveCommand(int amplitude, int waveLength, int phase, LeadPoint centerPoint, RasterColor fillColor, RadialWaveCommandFlags flags)
		{
			this._amplitude = amplitude;
			this._waveLength = waveLength;
			this._phase = phase;
			this._centerPoint = centerPoint;
			this._fillColor = fillColor;
			this._flags = flags;
		}

		// Token: 0x06000615 RID: 1557 RVA: 0x0000BAA8 File Offset: 0x0000AEA8
		public RadialWaveCommand()
		{
			this._amplitude = 1;
			this._waveLength = 100;
			this._phase = 0;
			LeadPoint empty = LeadPoint.Empty;
			this._centerPoint = empty;
			RasterColor fillColor = new RasterColor(0, 0, 0);
			this._fillColor = fillColor;
			this._flags = RadialWaveCommandFlags.Period;
		}

		// Token: 0x06000616 RID: 1558 RVA: 0x0000BB38 File Offset: 0x0000AF38
		public override string ToString()
		{
			return "Radial Wave";
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x06000617 RID: 1559 RVA: 0x0000BB4C File Offset: 0x0000AF4C
		// (set) Token: 0x06000618 RID: 1560 RVA: 0x0000BB60 File Offset: 0x0000AF60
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

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x06000619 RID: 1561 RVA: 0x0000BB74 File Offset: 0x0000AF74
		// (set) Token: 0x0600061A RID: 1562 RVA: 0x0000BB88 File Offset: 0x0000AF88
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

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x0600061B RID: 1563 RVA: 0x0000BB9C File Offset: 0x0000AF9C
		// (set) Token: 0x0600061C RID: 1564 RVA: 0x0000BBB0 File Offset: 0x0000AFB0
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

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x0600061D RID: 1565 RVA: 0x0000BBC4 File Offset: 0x0000AFC4
		// (set) Token: 0x0600061E RID: 1566 RVA: 0x0000BBDC File Offset: 0x0000AFDC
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

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x0600061F RID: 1567 RVA: 0x0000BBF0 File Offset: 0x0000AFF0
		// (set) Token: 0x06000620 RID: 1568 RVA: 0x0000BC08 File Offset: 0x0000B008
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

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x06000621 RID: 1569 RVA: 0x0000BC1C File Offset: 0x0000B01C
		// (set) Token: 0x06000622 RID: 1570 RVA: 0x0000BC30 File Offset: 0x0000B030
		public RadialWaveCommandFlags Flags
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

		// Token: 0x040006AC RID: 1708
		private int _amplitude;

		// Token: 0x040006AD RID: 1709
		private int _waveLength;

		// Token: 0x040006AE RID: 1710
		private int _phase;

		// Token: 0x040006AF RID: 1711
		private LeadPoint _centerPoint;

		// Token: 0x040006B0 RID: 1712
		private RasterColor _fillColor;

		// Token: 0x040006B1 RID: 1713
		private RadialWaveCommandFlags _flags;
	}
}
