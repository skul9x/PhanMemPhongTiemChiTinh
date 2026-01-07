using System;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x02000258 RID: 600
	public class RippleCommand : RasterCommand
	{
		// Token: 0x0600063D RID: 1597 RVA: 0x0000C254 File Offset: 0x0000B654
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
				result = <Module>.L_RippleBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), (uint)this.Amplitude, (uint)this.Frequency, this.Phase, (uint)this.Attenuation, x, num3, (uint)this.Type);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x0600063E RID: 1598 RVA: 0x0000C0D8 File Offset: 0x0000B4D8
		public RippleCommand(int amplitude, int frequency, int phase, int attenuation, LeadPoint centerPoint, RasterColor fillColor, RippleCommandType type)
		{
			this._amplitude = amplitude;
			this._frequency = frequency;
			this._phase = phase;
			this._attenuation = attenuation;
			this._centerPoint = centerPoint;
			this._fillColor = fillColor;
			this._type = type;
		}

		// Token: 0x0600063F RID: 1599 RVA: 0x0000C084 File Offset: 0x0000B484
		public RippleCommand()
		{
			this._amplitude = 0;
			this._frequency = 0;
			this._phase = 0;
			this._attenuation = 0;
			LeadPoint empty = LeadPoint.Empty;
			this._centerPoint = empty;
			RasterColor fillColor = new RasterColor(0, 0, 0);
			this._fillColor = fillColor;
			this._type = RippleCommandType.Color;
		}

		// Token: 0x06000640 RID: 1600 RVA: 0x0000C120 File Offset: 0x0000B520
		public override string ToString()
		{
			return "Ripple";
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x06000641 RID: 1601 RVA: 0x0000C134 File Offset: 0x0000B534
		// (set) Token: 0x06000642 RID: 1602 RVA: 0x0000C148 File Offset: 0x0000B548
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

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x06000643 RID: 1603 RVA: 0x0000C15C File Offset: 0x0000B55C
		// (set) Token: 0x06000644 RID: 1604 RVA: 0x0000C170 File Offset: 0x0000B570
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

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x06000645 RID: 1605 RVA: 0x0000C184 File Offset: 0x0000B584
		// (set) Token: 0x06000646 RID: 1606 RVA: 0x0000C198 File Offset: 0x0000B598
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

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x06000647 RID: 1607 RVA: 0x0000C1AC File Offset: 0x0000B5AC
		// (set) Token: 0x06000648 RID: 1608 RVA: 0x0000C1C0 File Offset: 0x0000B5C0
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

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x06000649 RID: 1609 RVA: 0x0000C1D4 File Offset: 0x0000B5D4
		// (set) Token: 0x0600064A RID: 1610 RVA: 0x0000C1EC File Offset: 0x0000B5EC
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

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x0600064B RID: 1611 RVA: 0x0000C200 File Offset: 0x0000B600
		// (set) Token: 0x0600064C RID: 1612 RVA: 0x0000C218 File Offset: 0x0000B618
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

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x0600064D RID: 1613 RVA: 0x0000C22C File Offset: 0x0000B62C
		// (set) Token: 0x0600064E RID: 1614 RVA: 0x0000C240 File Offset: 0x0000B640
		public RippleCommandType Type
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

		// Token: 0x040006C8 RID: 1736
		private int _amplitude;

		// Token: 0x040006C9 RID: 1737
		private int _frequency;

		// Token: 0x040006CA RID: 1738
		private int _phase;

		// Token: 0x040006CB RID: 1739
		private int _attenuation;

		// Token: 0x040006CC RID: 1740
		private LeadPoint _centerPoint;

		// Token: 0x040006CD RID: 1741
		private RasterColor _fillColor;

		// Token: 0x040006CE RID: 1742
		private RippleCommandType _type;
	}
}
