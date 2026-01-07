using System;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x0200025C RID: 604
	public class ShadowCommand : RasterCommand
	{
		// Token: 0x06000661 RID: 1633 RVA: 0x0000C65C File Offset: 0x0000BA5C
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				result = <Module>.L_AddShadowBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), (uint)this.Angle, (uint)this.Threshold, (uint)this.Type);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x06000662 RID: 1634 RVA: 0x0000C5A8 File Offset: 0x0000B9A8
		public ShadowCommand(ShadowCommandAngle angle, int threshold, ShadowCommandType type)
		{
			this._angle = angle;
			this._threshold = threshold;
			this._type = type;
		}

		// Token: 0x06000663 RID: 1635 RVA: 0x0000C580 File Offset: 0x0000B980
		public ShadowCommand()
		{
			this._angle = ShadowCommandAngle.East;
			this._threshold = 0;
			this._type = ShadowCommandType.ColoredShadow;
		}

		// Token: 0x06000664 RID: 1636 RVA: 0x0000C5D0 File Offset: 0x0000B9D0
		public override string ToString()
		{
			return "Shadow Effect";
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000665 RID: 1637 RVA: 0x0000C5E4 File Offset: 0x0000B9E4
		// (set) Token: 0x06000666 RID: 1638 RVA: 0x0000C620 File Offset: 0x0000BA20
		public ShadowCommandAngle Angle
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

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000667 RID: 1639 RVA: 0x0000C5F8 File Offset: 0x0000B9F8
		// (set) Token: 0x06000668 RID: 1640 RVA: 0x0000C634 File Offset: 0x0000BA34
		public int Threshold
		{
			get
			{
				return this._threshold;
			}
			set
			{
				this._threshold = value;
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000669 RID: 1641 RVA: 0x0000C60C File Offset: 0x0000BA0C
		// (set) Token: 0x0600066A RID: 1642 RVA: 0x0000C648 File Offset: 0x0000BA48
		public ShadowCommandType Type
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

		// Token: 0x040006E1 RID: 1761
		private ShadowCommandAngle _angle;

		// Token: 0x040006E2 RID: 1762
		private int _threshold;

		// Token: 0x040006E3 RID: 1763
		private ShadowCommandType _type;
	}
}
