using System;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x0200026B RID: 619
	public class ZoomWaveCommand : RasterCommand
	{
		// Token: 0x060006E8 RID: 1768 RVA: 0x0000DA6C File Offset: 0x0000CE6C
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
				result = <Module>.L_ZoomWaveBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), (uint)this.Amplitude, (uint)this.Frequency, this.Phase, (uint)this.ZoomFactor, x, num3, (uint)this.Type);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x060006E9 RID: 1769 RVA: 0x0000D8F0 File Offset: 0x0000CCF0
		public ZoomWaveCommand(int amplitude, int frequency, int phase, int zoomFactor, LeadPoint centerPoint, RasterColor fillColor, ZoomWaveCommandType type)
		{
			this._amplitude = amplitude;
			this._frequency = frequency;
			this._phase = phase;
			this._zoomFactor = zoomFactor;
			this._centerPoint = centerPoint;
			this._fillColor = fillColor;
			this._type = type;
		}

		// Token: 0x060006EA RID: 1770 RVA: 0x0000D89C File Offset: 0x0000CC9C
		public ZoomWaveCommand()
		{
			this._amplitude = 1;
			this._frequency = 1;
			this._phase = 0;
			this._zoomFactor = 0;
			LeadPoint empty = LeadPoint.Empty;
			this._centerPoint = empty;
			RasterColor fillColor = new RasterColor(0, 0, 0);
			this._fillColor = fillColor;
			this._type = ZoomWaveCommandType.Color;
		}

		// Token: 0x060006EB RID: 1771 RVA: 0x0000D938 File Offset: 0x0000CD38
		public override string ToString()
		{
			return "Zoom Wave";
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x060006EC RID: 1772 RVA: 0x0000D94C File Offset: 0x0000CD4C
		// (set) Token: 0x060006ED RID: 1773 RVA: 0x0000D960 File Offset: 0x0000CD60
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

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x060006EE RID: 1774 RVA: 0x0000D974 File Offset: 0x0000CD74
		// (set) Token: 0x060006EF RID: 1775 RVA: 0x0000D988 File Offset: 0x0000CD88
		public int Frequency
		{
			get
			{
				return this._frequency;
			}
			set
			{
				this._frequency = value;
			}
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x060006F0 RID: 1776 RVA: 0x0000D99C File Offset: 0x0000CD9C
		// (set) Token: 0x060006F1 RID: 1777 RVA: 0x0000D9B0 File Offset: 0x0000CDB0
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

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x060006F2 RID: 1778 RVA: 0x0000D9C4 File Offset: 0x0000CDC4
		// (set) Token: 0x060006F3 RID: 1779 RVA: 0x0000D9D8 File Offset: 0x0000CDD8
		public int ZoomFactor
		{
			get
			{
				return this._zoomFactor;
			}
			set
			{
				this._zoomFactor = value;
			}
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x060006F4 RID: 1780 RVA: 0x0000D9EC File Offset: 0x0000CDEC
		// (set) Token: 0x060006F5 RID: 1781 RVA: 0x0000DA04 File Offset: 0x0000CE04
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

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x060006F6 RID: 1782 RVA: 0x0000DA18 File Offset: 0x0000CE18
		// (set) Token: 0x060006F7 RID: 1783 RVA: 0x0000DA30 File Offset: 0x0000CE30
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

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x060006F8 RID: 1784 RVA: 0x0000DA44 File Offset: 0x0000CE44
		// (set) Token: 0x060006F9 RID: 1785 RVA: 0x0000DA58 File Offset: 0x0000CE58
		public ZoomWaveCommandType Type
		{
			get
			{
				return this._type;
			}
			set
			{
				this._type = value;
			}
		}

		// Token: 0x04000738 RID: 1848
		private int _amplitude;

		// Token: 0x04000739 RID: 1849
		private int _frequency;

		// Token: 0x0400073A RID: 1850
		private int _phase;

		// Token: 0x0400073B RID: 1851
		private int _zoomFactor;

		// Token: 0x0400073C RID: 1852
		private LeadPoint _centerPoint;

		// Token: 0x0400073D RID: 1853
		private RasterColor _fillColor;

		// Token: 0x0400073E RID: 1854
		private ZoomWaveCommandType _type;
	}
}
