using System;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x02000243 RID: 579
	public class PixelateCommand : RasterCommand
	{
		// Token: 0x0600057D RID: 1405 RVA: 0x0000A6D8 File Offset: 0x00009AD8
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				tagPOINT x = this.CenterPoint.X;
				LeadPoint centerPoint = this.CenterPoint;
				*(ref x + 4) = centerPoint.Y;
				result = <Module>.L_PixelateBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), (uint)this.CellWidth, (uint)this.CellHeight, (uint)this.Opacity, x, (uint)this.Flags);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x0600057E RID: 1406 RVA: 0x0000A5C0 File Offset: 0x000099C0
		public PixelateCommand(int cellWidth, int cellHeight, int opacity, LeadPoint centerPoint, PixelateCommandFlags flags)
		{
			this._cellWidth = cellWidth;
			this._cellHeight = cellHeight;
			this._opacity = opacity;
			this._centerPoint = centerPoint;
			this._flags = flags;
		}

		// Token: 0x0600057F RID: 1407 RVA: 0x0000A57C File Offset: 0x0000997C
		public PixelateCommand()
		{
			this._cellWidth = 10;
			this._cellHeight = 10;
			this._opacity = 100;
			LeadPoint empty = LeadPoint.Empty;
			this._centerPoint = empty;
			this._flags = (PixelateCommandFlags.WidthPeriod | PixelateCommandFlags.Rectangle | PixelateCommandFlags.Average);
		}

		// Token: 0x06000580 RID: 1408 RVA: 0x0000A5F8 File Offset: 0x000099F8
		public override string ToString()
		{
			return "Pixelate";
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06000581 RID: 1409 RVA: 0x0000A60C File Offset: 0x00009A0C
		// (set) Token: 0x06000582 RID: 1410 RVA: 0x0000A620 File Offset: 0x00009A20
		public int CellWidth
		{
			get
			{
				return this._cellWidth;
			}
			set
			{
				this._cellWidth = value;
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06000583 RID: 1411 RVA: 0x0000A634 File Offset: 0x00009A34
		// (set) Token: 0x06000584 RID: 1412 RVA: 0x0000A648 File Offset: 0x00009A48
		public int CellHeight
		{
			get
			{
				return this._cellHeight;
			}
			set
			{
				this._cellHeight = value;
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000585 RID: 1413 RVA: 0x0000A65C File Offset: 0x00009A5C
		// (set) Token: 0x06000586 RID: 1414 RVA: 0x0000A670 File Offset: 0x00009A70
		public int Opacity
		{
			get
			{
				return this._opacity;
			}
			set
			{
				this._opacity = value;
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000587 RID: 1415 RVA: 0x0000A684 File Offset: 0x00009A84
		// (set) Token: 0x06000588 RID: 1416 RVA: 0x0000A69C File Offset: 0x00009A9C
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

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000589 RID: 1417 RVA: 0x0000A6B0 File Offset: 0x00009AB0
		// (set) Token: 0x0600058A RID: 1418 RVA: 0x0000A6C4 File Offset: 0x00009AC4
		public PixelateCommandFlags Flags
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

		// Token: 0x0400063C RID: 1596
		private int _cellWidth;

		// Token: 0x0400063D RID: 1597
		private int _cellHeight;

		// Token: 0x0400063E RID: 1598
		private int _opacity;

		// Token: 0x0400063F RID: 1599
		private PixelateCommandFlags _flags;

		// Token: 0x04000640 RID: 1600
		private LeadPoint _centerPoint;
	}
}
