using System;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x0200025E RID: 606
	public class SphereCommand : RasterCommand
	{
		// Token: 0x0600066B RID: 1643 RVA: 0x0000C7DC File Offset: 0x0000BBDC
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
				result = <Module>.L_SpherizeBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), this.Value, x, num3, (uint)this.Flags);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x0600066C RID: 1644 RVA: 0x0000C6F0 File Offset: 0x0000BAF0
		public SphereCommand(int value, LeadPoint centerPoint, RasterColor fillColor, SphereCommandFlags flags)
		{
			this._value = value;
			this._centerPoint = centerPoint;
			this._flags = flags;
			this._fillColor = fillColor;
		}

		// Token: 0x0600066D RID: 1645 RVA: 0x0000C6B0 File Offset: 0x0000BAB0
		public SphereCommand()
		{
			this._value = 0;
			LeadPoint empty = LeadPoint.Empty;
			this._centerPoint = empty;
			this._flags = SphereCommandFlags.WithoutRotate;
			RasterColor fillColor = new RasterColor(0, 0, 0);
			this._fillColor = fillColor;
		}

		// Token: 0x0600066E RID: 1646 RVA: 0x0000C720 File Offset: 0x0000BB20
		public override string ToString()
		{
			return "Sphere";
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x0600066F RID: 1647 RVA: 0x0000C734 File Offset: 0x0000BB34
		// (set) Token: 0x06000670 RID: 1648 RVA: 0x0000C748 File Offset: 0x0000BB48
		public int Value
		{
			get
			{
				return this._value;
			}
			set
			{
				this._value = value;
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000671 RID: 1649 RVA: 0x0000C75C File Offset: 0x0000BB5C
		// (set) Token: 0x06000672 RID: 1650 RVA: 0x0000C774 File Offset: 0x0000BB74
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

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000673 RID: 1651 RVA: 0x0000C788 File Offset: 0x0000BB88
		// (set) Token: 0x06000674 RID: 1652 RVA: 0x0000C7A0 File Offset: 0x0000BBA0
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

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000675 RID: 1653 RVA: 0x0000C7B4 File Offset: 0x0000BBB4
		// (set) Token: 0x06000676 RID: 1654 RVA: 0x0000C7C8 File Offset: 0x0000BBC8
		public SphereCommandFlags Flags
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

		// Token: 0x040006E7 RID: 1767
		private int _value;

		// Token: 0x040006E8 RID: 1768
		private LeadPoint _centerPoint;

		// Token: 0x040006E9 RID: 1769
		private SphereCommandFlags _flags;

		// Token: 0x040006EA RID: 1770
		private RasterColor _fillColor;
	}
}
