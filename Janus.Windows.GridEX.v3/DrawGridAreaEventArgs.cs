using System;
using System.Drawing;
using Janus.Windows.GridEX.Internal;

namespace Janus.Windows.GridEX
{
	// Token: 0x02000130 RID: 304
	public class DrawGridAreaEventArgs : EventArgs
	{
		// Token: 0x06001901 RID: 6401 RVA: 0x0009A0D4 File Offset: 0x000982D4
		internal DrawGridAreaEventArgs(Graphics graphics, Rectangle bounds, Font font, GridEXFormatStyle style, StringFormat stringFormat, JNSN item, GridEX gridEX)
		{
			LayoutItemType layoutItemType = item.a;
			switch (layoutItemType)
			{
			case LayoutItemType.Cell:
			case LayoutItemType.CardCell:
				if (item.a.GridEXRow.RowType == RowType.NewRecord)
				{
					if (gridEX.View == View.TableView)
					{
						this.a = OwnerDrawnArea.NewRowCell;
					}
					else
					{
						this.a = OwnerDrawnArea.NewCardCell;
					}
				}
				else if (gridEX.View == View.TableView)
				{
					this.a = OwnerDrawnArea.Cell;
				}
				else
				{
					this.a = OwnerDrawnArea.CardCell;
				}
				break;
			case LayoutItemType.PreviewRow:
				this.a = OwnerDrawnArea.PreviewRow;
				break;
			case LayoutItemType.GroupByBoxInfo:
				this.a = OwnerDrawnArea.GroupByBoxInfoText;
				break;
			case LayoutItemType.GroupByBoxHeader:
			case LayoutItemType.ExpandBox:
			case LayoutItemType.GroupExpandBox:
			case LayoutItemType.GroupIndent:
			case LayoutItemType.Connector:
			case LayoutItemType.GroupByBoxConnector:
			case LayoutItemType.ColumnSetHeader:
				break;
			case LayoutItemType.ColumnHeader:
				this.a = OwnerDrawnArea.ColumnHeader;
				break;
			case LayoutItemType.TotalRowCell:
				this.a = OwnerDrawnArea.TotalRowCell;
				break;
			case LayoutItemType.GroupHeaderRow:
				this.a = OwnerDrawnArea.GroupRow;
				break;
			case LayoutItemType.GroupTotalCell:
				this.a = OwnerDrawnArea.GroupTotalCell;
				break;
			case LayoutItemType.RowHeader:
				this.a = OwnerDrawnArea.RowHeader;
				break;
			case LayoutItemType.NewRowSeparator:
				this.a = OwnerDrawnArea.NewRowSeparator;
				break;
			case LayoutItemType.TotalRowSeparator:
				this.a = OwnerDrawnArea.TotalRowSeparator;
				break;
			case LayoutItemType.CardCaption:
				this.a = OwnerDrawnArea.CardCaption;
				break;
			case LayoutItemType.CardHeader:
				this.a = OwnerDrawnArea.CardColumnHeader;
				break;
			default:
				if (layoutItemType == LayoutItemType.GroupByBoxBackground)
				{
					this.a = OwnerDrawnArea.GroupByBoxBackground;
				}
				break;
			}
			this.a = item;
			this.a = graphics;
			this.a = bounds;
			this.a = font;
			this.a = style;
			this.a = stringFormat;
			this.a = gridEX;
		}

		// Token: 0x06001902 RID: 6402 RVA: 0x0009A248 File Offset: 0x00098448
		internal DrawGridAreaEventArgs(Graphics graphics, Rectangle bounds, GridEXFormatStyle style, GridEX gridEX, OwnerDrawnArea area)
		{
			this.a = area;
			this.a = graphics;
			this.a = bounds;
			this.a = style;
			this.a = gridEX;
		}

		// Token: 0x170004AB RID: 1195
		// (get) Token: 0x06001903 RID: 6403 RVA: 0x0009A275 File Offset: 0x00098475
		public GridEXTable Table
		{
			get
			{
				if (this.a == null)
				{
					return null;
				}
				return this.a.a();
			}
		}

		// Token: 0x170004AC RID: 1196
		// (get) Token: 0x06001904 RID: 6404 RVA: 0x0009A28C File Offset: 0x0009848C
		public GridEXColumn Column
		{
			get
			{
				if (this.a == null)
				{
					return null;
				}
				return this.a.a;
			}
		}

		// Token: 0x170004AD RID: 1197
		// (get) Token: 0x06001905 RID: 6405 RVA: 0x0009A2A3 File Offset: 0x000984A3
		public GridEXRow Row
		{
			get
			{
				if (this.a == null)
				{
					return null;
				}
				return this.a.a.GridEXRow;
			}
		}

		// Token: 0x170004AE RID: 1198
		// (get) Token: 0x06001906 RID: 6406 RVA: 0x0009A2BF File Offset: 0x000984BF
		public Graphics Graphics
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170004AF RID: 1199
		// (get) Token: 0x06001907 RID: 6407 RVA: 0x0009A2C7 File Offset: 0x000984C7
		// (set) Token: 0x06001908 RID: 6408 RVA: 0x0009A2CF File Offset: 0x000984CF
		public bool Handled
		{
			get
			{
				return this.c;
			}
			set
			{
				this.c = value;
			}
		}

		// Token: 0x170004B0 RID: 1200
		// (get) Token: 0x06001909 RID: 6409 RVA: 0x0009A2D8 File Offset: 0x000984D8
		public OwnerDrawnArea GridArea
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170004B1 RID: 1201
		// (get) Token: 0x0600190A RID: 6410 RVA: 0x0009A2E0 File Offset: 0x000984E0
		public Rectangle Bounds
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170004B2 RID: 1202
		// (get) Token: 0x0600190B RID: 6411 RVA: 0x0009A2E8 File Offset: 0x000984E8
		public Font Font
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170004B3 RID: 1203
		// (get) Token: 0x0600190C RID: 6412 RVA: 0x0009A2F0 File Offset: 0x000984F0
		public Color BackColor
		{
			get
			{
				if (this.a != null)
				{
					return this.a.i();
				}
				return this.a.BackColor;
			}
		}

		// Token: 0x170004B4 RID: 1204
		// (get) Token: 0x0600190D RID: 6413 RVA: 0x0009A314 File Offset: 0x00098514
		public Brush BackBrush
		{
			get
			{
				if (this.a == null)
				{
					return new SolidBrush(this.a.BackColor);
				}
				Brush brush = this.a.a(this.a);
				if (brush == null)
				{
					return new SolidBrush(Color.Transparent);
				}
				return brush;
			}
		}

		// Token: 0x170004B5 RID: 1205
		// (get) Token: 0x0600190E RID: 6414 RVA: 0x0009A35B File Offset: 0x0009855B
		public Color ForeColor
		{
			get
			{
				if (this.a != null)
				{
					return this.a.ForeColor;
				}
				return Color.Empty;
			}
		}

		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x0600190F RID: 6415 RVA: 0x0009A376 File Offset: 0x00098576
		public Brush ForeBrush
		{
			get
			{
				if (this.a != null)
				{
					return this.a.a();
				}
				return null;
			}
		}

		// Token: 0x170004B7 RID: 1207
		// (get) Token: 0x06001910 RID: 6416 RVA: 0x0009A38D File Offset: 0x0009858D
		public StringFormat StringFormat
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06001911 RID: 6417 RVA: 0x0009A398 File Offset: 0x00098598
		public void PaintBackground()
		{
			OwnerDrawnArea ownerDrawnArea = this.a;
			if (ownerDrawnArea == OwnerDrawnArea.GroupByBoxBackground)
			{
				this.a.b(this.a, true);
				return;
			}
			if (ownerDrawnArea != OwnerDrawnArea.ControlBackground)
			{
				if (this.a != null)
				{
					this.a.PaintBackground(this.a, this.a, this.a, this.a, this.a, this.b);
				}
				return;
			}
			this.a.a(this.a, this.a, this.a, true, true);
		}

		// Token: 0x04000A10 RID: 2576
		internal JNSAC a;

		// Token: 0x04000A11 RID: 2577
		internal bool a;

		// Token: 0x04000A12 RID: 2578
		internal bool b;

		// Token: 0x04000A13 RID: 2579
		private readonly GridEX a;

		// Token: 0x04000A14 RID: 2580
		private readonly JNSN a;

		// Token: 0x04000A15 RID: 2581
		private readonly Graphics a;

		// Token: 0x04000A16 RID: 2582
		private bool c;

		// Token: 0x04000A17 RID: 2583
		private readonly OwnerDrawnArea a;

		// Token: 0x04000A18 RID: 2584
		private readonly Rectangle a;

		// Token: 0x04000A19 RID: 2585
		private readonly Font a;

		// Token: 0x04000A1A RID: 2586
		private GridEXFormatStyle a;

		// Token: 0x04000A1B RID: 2587
		private readonly StringFormat a;
	}
}
