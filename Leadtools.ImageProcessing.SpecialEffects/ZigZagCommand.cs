using System;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x02000268 RID: 616
	public class ZigZagCommand : RasterCommand
	{
		// Token: 0x060006CC RID: 1740 RVA: 0x0000D684 File Offset: 0x0000CA84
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
				result = <Module>.L_ZigZagBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), (uint)this.Amplitude, (uint)this.Attenuation, (uint)this.Frequency, this.Phase, x, num3, (uint)this.Flags);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x060006CD RID: 1741 RVA: 0x0000D508 File Offset: 0x0000C908
		public ZigZagCommand(int amplitude, int attenuation, int frequency, int phase, LeadPoint centerPoint, RasterColor fillColor, ZigZagCommandFlags flags)
		{
			this._amplitude = amplitude;
			this._attenuation = attenuation;
			this._frequency = frequency;
			this._phase = phase;
			this._centerPoint = centerPoint;
			this._fillColor = fillColor;
			this._flags = flags;
		}

		// Token: 0x060006CE RID: 1742 RVA: 0x0000D4B0 File Offset: 0x0000C8B0
		public ZigZagCommand()
		{
			this._amplitude = 0;
			this._attenuation = 0;
			this._frequency = 0;
			this._phase = 0;
			LeadPoint empty = LeadPoint.Empty;
			this._centerPoint = empty;
			RasterColor fillColor = new RasterColor(0, 0, 0);
			this._fillColor = fillColor;
			this._flags = ZigZagCommandFlags.PondRippleWave;
		}

		// Token: 0x060006CF RID: 1743 RVA: 0x0000D550 File Offset: 0x0000C950
		public override string ToString()
		{
			return "ZigZag";
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x060006D0 RID: 1744 RVA: 0x0000D564 File Offset: 0x0000C964
		// (set) Token: 0x060006D1 RID: 1745 RVA: 0x0000D578 File Offset: 0x0000C978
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

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x060006D2 RID: 1746 RVA: 0x0000D58C File Offset: 0x0000C98C
		// (set) Token: 0x060006D3 RID: 1747 RVA: 0x0000D5A0 File Offset: 0x0000C9A0
		public int Attenuation
		{
			get
			{
				return this._attenuation;
			}
			set
			{
				this._attenuation = value;
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x060006D4 RID: 1748 RVA: 0x0000D5B4 File Offset: 0x0000C9B4
		// (set) Token: 0x060006D5 RID: 1749 RVA: 0x0000D5C8 File Offset: 0x0000C9C8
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

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x060006D6 RID: 1750 RVA: 0x0000D5DC File Offset: 0x0000C9DC
		// (set) Token: 0x060006D7 RID: 1751 RVA: 0x0000D5F0 File Offset: 0x0000C9F0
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

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x060006D8 RID: 1752 RVA: 0x0000D604 File Offset: 0x0000CA04
		// (set) Token: 0x060006D9 RID: 1753 RVA: 0x0000D61C File Offset: 0x0000CA1C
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

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x060006DA RID: 1754 RVA: 0x0000D630 File Offset: 0x0000CA30
		// (set) Token: 0x060006DB RID: 1755 RVA: 0x0000D648 File Offset: 0x0000CA48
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

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x060006DC RID: 1756 RVA: 0x0000D65C File Offset: 0x0000CA5C
		// (set) Token: 0x060006DD RID: 1757 RVA: 0x0000D670 File Offset: 0x0000CA70
		public ZigZagCommandFlags Flags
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

		// Token: 0x04000728 RID: 1832
		private int _amplitude;

		// Token: 0x04000729 RID: 1833
		private int _attenuation;

		// Token: 0x0400072A RID: 1834
		private int _frequency;

		// Token: 0x0400072B RID: 1835
		private int _phase;

		// Token: 0x0400072C RID: 1836
		private LeadPoint _centerPoint;

		// Token: 0x0400072D RID: 1837
		private RasterColor _fillColor;

		// Token: 0x0400072E RID: 1838
		private ZigZagCommandFlags _flags;
	}
}
