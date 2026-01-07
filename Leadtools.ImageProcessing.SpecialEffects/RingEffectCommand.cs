using System;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x02000256 RID: 598
	public class RingEffectCommand : RasterCommand
	{
		// Token: 0x0600062B RID: 1579 RVA: 0x0000BFCC File Offset: 0x0000B3CC
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			RasterColor color = this.Color;
			RasterColor color2 = this.Color;
			RasterColor color3 = this.Color;
			uint num = (uint)((uint)color2.G << 8);
			uint num2 = (uint)((int)color3.B << 16 | (int)num);
			uint num3 = (uint)color.R | num2;
			int result;
			try
			{
				LeadPoint origin = this.Origin;
				LeadPoint origin2 = this.Origin;
				result = <Module>.L_RingEffectBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), origin2.X, origin.Y, (uint)this.Radius, (uint)this.RingCount, (uint)this.Randomize, num3, this.Angle, (uint)this.Flags);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x0600062C RID: 1580 RVA: 0x0000BE50 File Offset: 0x0000B250
		public RingEffectCommand(LeadPoint origin, int radius, int ringCount, int randomize, RasterColor color, int angle, RingEffectCommandFlags flags)
		{
			this._origin = origin;
			this._radius = radius;
			this._ringCount = ringCount;
			this._randomize = randomize;
			this._color = color;
			this._angle = angle;
			this._flags = flags;
		}

		// Token: 0x0600062D RID: 1581 RVA: 0x0000BDFC File Offset: 0x0000B1FC
		public RingEffectCommand()
		{
			LeadPoint empty = LeadPoint.Empty;
			this._origin = empty;
			this._radius = 1;
			this._ringCount = 1;
			this._randomize = 1;
			RasterColor color = new RasterColor(0, 0, 0);
			this._color = color;
			this._angle = 0;
			this._flags = RingEffectCommandFlags.Color;
		}

		// Token: 0x0600062E RID: 1582 RVA: 0x0000BE98 File Offset: 0x0000B298
		public override string ToString()
		{
			return "Ring Effect";
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x0600062F RID: 1583 RVA: 0x0000BEAC File Offset: 0x0000B2AC
		// (set) Token: 0x06000630 RID: 1584 RVA: 0x0000BF40 File Offset: 0x0000B340
		public LeadPoint Origin
		{
			get
			{
				return this._origin;
			}
			set
			{
				this._origin = value;
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x06000631 RID: 1585 RVA: 0x0000BEC4 File Offset: 0x0000B2C4
		// (set) Token: 0x06000632 RID: 1586 RVA: 0x0000BF54 File Offset: 0x0000B354
		public int Radius
		{
			get
			{
				return this._radius;
			}
			set
			{
				this._radius = value;
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x06000633 RID: 1587 RVA: 0x0000BED8 File Offset: 0x0000B2D8
		// (set) Token: 0x06000634 RID: 1588 RVA: 0x0000BF68 File Offset: 0x0000B368
		public int RingCount
		{
			get
			{
				return this._ringCount;
			}
			set
			{
				this._ringCount = value;
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x06000635 RID: 1589 RVA: 0x0000BEEC File Offset: 0x0000B2EC
		// (set) Token: 0x06000636 RID: 1590 RVA: 0x0000BF7C File Offset: 0x0000B37C
		public int Randomize
		{
			get
			{
				return this._randomize;
			}
			set
			{
				this._randomize = value;
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x06000637 RID: 1591 RVA: 0x0000BF00 File Offset: 0x0000B300
		// (set) Token: 0x06000638 RID: 1592 RVA: 0x0000BF90 File Offset: 0x0000B390
		public RasterColor Color
		{
			get
			{
				return this._color;
			}
			set
			{
				this._color = value;
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x06000639 RID: 1593 RVA: 0x0000BF18 File Offset: 0x0000B318
		// (set) Token: 0x0600063A RID: 1594 RVA: 0x0000BFA4 File Offset: 0x0000B3A4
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

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x0600063B RID: 1595 RVA: 0x0000BF2C File Offset: 0x0000B32C
		// (set) Token: 0x0600063C RID: 1596 RVA: 0x0000BFB8 File Offset: 0x0000B3B8
		public RingEffectCommandFlags Flags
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

		// Token: 0x040006BA RID: 1722
		private LeadPoint _origin;

		// Token: 0x040006BB RID: 1723
		private int _radius;

		// Token: 0x040006BC RID: 1724
		private int _ringCount;

		// Token: 0x040006BD RID: 1725
		private int _randomize;

		// Token: 0x040006BE RID: 1726
		private RasterColor _color;

		// Token: 0x040006BF RID: 1727
		private int _angle;

		// Token: 0x040006C0 RID: 1728
		private RingEffectCommandFlags _flags;
	}
}
