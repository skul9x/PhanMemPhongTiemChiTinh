using System;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x0200024E RID: 590
	public class PunchCommand : RasterCommand
	{
		// Token: 0x060005ED RID: 1517 RVA: 0x0000B6A8 File Offset: 0x0000AAA8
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
				result = <Module>.L_PunchBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), this.Value, (uint)this.Stress, x, num3, (uint)this.Flags);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x060005EE RID: 1518 RVA: 0x0000B58C File Offset: 0x0000A98C
		public PunchCommand(int value, int stress, LeadPoint centerPoint, RasterColor fillColor, PunchCommandFlags flags)
		{
			this._value = value;
			this._stress = stress;
			this._centerPoint = centerPoint;
			this._flags = flags;
			this._fillColor = fillColor;
		}

		// Token: 0x060005EF RID: 1519 RVA: 0x0000B544 File Offset: 0x0000A944
		public PunchCommand()
		{
			this._value = 0;
			this._stress = 0;
			LeadPoint empty = LeadPoint.Empty;
			this._centerPoint = empty;
			this._flags = PunchCommandFlags.WithoutRotate;
			RasterColor fillColor = new RasterColor(0, 0, 0);
			this._fillColor = fillColor;
		}

		// Token: 0x060005F0 RID: 1520 RVA: 0x0000B5C4 File Offset: 0x0000A9C4
		public override string ToString()
		{
			return "Punch";
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x060005F1 RID: 1521 RVA: 0x0000B5D8 File Offset: 0x0000A9D8
		// (set) Token: 0x060005F2 RID: 1522 RVA: 0x0000B5EC File Offset: 0x0000A9EC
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

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x060005F3 RID: 1523 RVA: 0x0000B600 File Offset: 0x0000AA00
		// (set) Token: 0x060005F4 RID: 1524 RVA: 0x0000B614 File Offset: 0x0000AA14
		public int Stress
		{
			get
			{
				return this._stress;
			}
			set
			{
				this._stress = value;
			}
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x060005F5 RID: 1525 RVA: 0x0000B628 File Offset: 0x0000AA28
		// (set) Token: 0x060005F6 RID: 1526 RVA: 0x0000B640 File Offset: 0x0000AA40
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

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x060005F7 RID: 1527 RVA: 0x0000B654 File Offset: 0x0000AA54
		// (set) Token: 0x060005F8 RID: 1528 RVA: 0x0000B66C File Offset: 0x0000AA6C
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

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x060005F9 RID: 1529 RVA: 0x0000B680 File Offset: 0x0000AA80
		// (set) Token: 0x060005FA RID: 1530 RVA: 0x0000B694 File Offset: 0x0000AA94
		public PunchCommandFlags Flags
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

		// Token: 0x04000692 RID: 1682
		private int _value;

		// Token: 0x04000693 RID: 1683
		private int _stress;

		// Token: 0x04000694 RID: 1684
		private LeadPoint _centerPoint;

		// Token: 0x04000695 RID: 1685
		private PunchCommandFlags _flags;

		// Token: 0x04000696 RID: 1686
		private RasterColor _fillColor;
	}
}
