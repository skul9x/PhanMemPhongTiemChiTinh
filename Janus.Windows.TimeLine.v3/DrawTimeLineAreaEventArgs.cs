using System;
using System.Drawing;
using Janus.Windows.TimeLine.Internal;

namespace Janus.Windows.TimeLine
{
	// Token: 0x02000016 RID: 22
	public class DrawTimeLineAreaEventArgs : EventArgs
	{
		// Token: 0x06000484 RID: 1156 RVA: 0x0001FD78 File Offset: 0x0001DF78
		internal DrawTimeLineAreaEventArgs(Graphics g, TimeLine timeline, OwnerDrawnArea area, Rectangle rect, object itemDrawn, Brush foreBrush, DateTime dateTime)
		{
			this.a = g;
			this.a = area;
			this.a = rect;
			this.a = itemDrawn;
			this.a = timeline;
			this.b = foreBrush;
			this.a = dateTime;
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000485 RID: 1157 RVA: 0x0001FDD6 File Offset: 0x0001DFD6
		public Graphics Graphics
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x06000486 RID: 1158 RVA: 0x0001FDDE File Offset: 0x0001DFDE
		public Rectangle Bounds
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x06000487 RID: 1159 RVA: 0x0001FDE6 File Offset: 0x0001DFE6
		public DateTime DateTime
		{
			get
			{
				if (this.Item != null)
				{
					return this.Item.StartTime;
				}
				return this.a;
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x06000488 RID: 1160 RVA: 0x0001FE02 File Offset: 0x0001E002
		public TimeLineItem Item
		{
			get
			{
				if (this.a is TimeLineItem)
				{
					return this.a as TimeLineItem;
				}
				return null;
			}
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x0001FE1E File Offset: 0x0001E01E
		internal JNSAG a()
		{
			return this.a;
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x0001FE26 File Offset: 0x0001E026
		internal void a(JNSAG A_1)
		{
			this.a = A_1;
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x0600048B RID: 1163 RVA: 0x0001FE30 File Offset: 0x0001E030
		public TimeLineGroupRow GroupRow
		{
			get
			{
				try
				{
					if (this.a != null)
					{
						if (this.OwnerDrawnArea == OwnerDrawnArea.GroupRow)
						{
							JNSAG jnsag = this.a as JNSAG;
							if (jnsag != null)
							{
								return this.a.c(jnsag.a());
							}
						}
						else if (this.OwnerDrawnArea == OwnerDrawnArea.RowHeader)
						{
							JNSAG jnsag2 = this.a as JNSAG;
							if (jnsag2 != null)
							{
								return jnsag2.a();
							}
						}
						else if (this.OwnerDrawnArea == OwnerDrawnArea.Items)
						{
							TimeLineItem timeLineItem = this.a as TimeLineItem;
							if (timeLineItem != null)
							{
								return timeLineItem.ParentRow;
							}
						}
					}
				}
				catch
				{
					return null;
				}
				return null;
			}
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x0001FED0 File Offset: 0x0001E0D0
		public void PaintBackground()
		{
			this.a.a(this, this.a);
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x0600048D RID: 1165 RVA: 0x0001FEE4 File Offset: 0x0001E0E4
		public Brush BackBrush
		{
			get
			{
				if (this.a == null)
				{
					this.a = this.a.c(this);
				}
				return this.a;
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x0600048E RID: 1166 RVA: 0x0001FF06 File Offset: 0x0001E106
		public Brush ForeBrush
		{
			get
			{
				if (this.b == null)
				{
					this.b = this.a.b(this);
				}
				return this.b;
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x0600048F RID: 1167 RVA: 0x0001FF28 File Offset: 0x0001E128
		public TimeLineFormatStyle FormatStyle
		{
			get
			{
				if (this.a == null)
				{
					this.a = this.a.d(this);
				}
				return this.a;
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x06000490 RID: 1168 RVA: 0x0001FF4A File Offset: 0x0001E14A
		public OwnerDrawnArea OwnerDrawnArea
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x06000491 RID: 1169 RVA: 0x0001FF52 File Offset: 0x0001E152
		// (set) Token: 0x06000492 RID: 1170 RVA: 0x0001FF5A File Offset: 0x0001E15A
		public bool Handled
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x040001B0 RID: 432
		private TimeLine a;

		// Token: 0x040001B1 RID: 433
		private object a;

		// Token: 0x040001B2 RID: 434
		private Graphics a;

		// Token: 0x040001B3 RID: 435
		private Rectangle a = Rectangle.Empty;

		// Token: 0x040001B4 RID: 436
		private DateTime a = DateTime.MinValue;

		// Token: 0x040001B5 RID: 437
		private JNSAG a;

		// Token: 0x040001B6 RID: 438
		private Brush a;

		// Token: 0x040001B7 RID: 439
		private Brush b;

		// Token: 0x040001B8 RID: 440
		private TimeLineFormatStyle a;

		// Token: 0x040001B9 RID: 441
		private OwnerDrawnArea a;

		// Token: 0x040001BA RID: 442
		private bool a;
	}
}
