using System;
using System.Collections;
using System.Drawing;
using Janus.Data;

namespace Janus.Windows.GridEX.Internal
{
	// Token: 0x02000071 RID: 113
	internal class JNSM : JNSL
	{
		// Token: 0x0600105D RID: 4189 RVA: 0x0006AA04 File Offset: 0x00068C04
		internal JNSM(LayoutRowType rowType, GridEXTable table)
		{
			this.a = rowType;
			this.e = -1;
			this.a = table;
			this.a = new ArrayList();
		}

		// Token: 0x17000379 RID: 889
		// (get) Token: 0x0600105E RID: 4190 RVA: 0x0006AA2C File Offset: 0x00068C2C
		IList JNSL.Items
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700037A RID: 890
		// (get) Token: 0x0600105F RID: 4191 RVA: 0x0006AA34 File Offset: 0x00068C34
		public GridEXTable Table
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06001060 RID: 4192 RVA: 0x0006AA3C File Offset: 0x00068C3C
		internal int a()
		{
			if (this.a == LayoutRowType.EmptyRow)
			{
				return this.e;
			}
			int result;
			try
			{
				result = this.a.a();
			}
			catch
			{
				result = 0;
			}
			return result;
		}

		// Token: 0x1700037B RID: 891
		// (get) Token: 0x06001061 RID: 4193 RVA: 0x0006AA80 File Offset: 0x00068C80
		public GridEXRow GridEXRow
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06001062 RID: 4194 RVA: 0x0006AA88 File Offset: 0x00068C88
		public Rectangle GetItemRect(Rectangle rect)
		{
			rect.Offset(this.a);
			return rect;
		}

		// Token: 0x06001063 RID: 4195 RVA: 0x0006AA98 File Offset: 0x00068C98
		internal Point a()
		{
			return this.a;
		}

		// Token: 0x06001064 RID: 4196 RVA: 0x0006AAA0 File Offset: 0x00068CA0
		internal void a(Point A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.a = Rectangle.Empty;
			}
		}

		// Token: 0x06001065 RID: 4197 RVA: 0x0006AAC4 File Offset: 0x00068CC4
		public JNSN a(GridEXColumn A_1)
		{
			foreach (object obj in this.a)
			{
				JNSN jnsn = (JNSN)obj;
				if (jnsn.a == LayoutItemType.Cell && jnsn.a == A_1)
				{
					return jnsn;
				}
			}
			return null;
		}

		// Token: 0x06001066 RID: 4198 RVA: 0x0006AB30 File Offset: 0x00068D30
		public JNSN b(GridEXColumn A_1)
		{
			foreach (object obj in this.a)
			{
				JNSN jnsn = (JNSN)obj;
				if (jnsn.a == A_1 && (jnsn.a == LayoutItemType.Cell || jnsn.a == LayoutItemType.FilterRowCell || jnsn.a == LayoutItemType.GroupTotalCell || jnsn.a == LayoutItemType.TotalRowCell))
				{
					return jnsn;
				}
			}
			return null;
		}

		// Token: 0x06001067 RID: 4199 RVA: 0x0006ABB8 File Offset: 0x00068DB8
		internal Rectangle a()
		{
			if (!this.a.IsEmpty)
			{
				return this.a;
			}
			int num = -1;
			int num2 = -1;
			int num3 = -1;
			int num4 = -1;
			foreach (object obj in this.a)
			{
				JNSN jnsn = (JNSN)obj;
				LayoutItemType layoutItemType = jnsn.a;
				switch (layoutItemType)
				{
				case LayoutItemType.Cell:
				case LayoutItemType.PreviewRow:
				case LayoutItemType.TotalRowCell:
				case LayoutItemType.GroupHeaderRow:
				case LayoutItemType.GroupTotalCell:
				case LayoutItemType.GroupExpandBox:
					break;
				case LayoutItemType.GroupByBoxInfo:
				case LayoutItemType.GroupByBoxHeader:
				case LayoutItemType.ColumnHeader:
				case LayoutItemType.RowHeader:
				case LayoutItemType.ExpandBox:
					continue;
				default:
					switch (layoutItemType)
					{
					case LayoutItemType.EmptyCell:
					case LayoutItemType.FilterRowCell:
						break;
					default:
						continue;
					}
					break;
				}
				if (num3 > jnsn.a.Top || num3 == -1)
				{
					num3 = jnsn.a.Top;
				}
				if (num > jnsn.a.Left || num == -1)
				{
					num = jnsn.a.Left;
				}
				if (num2 < jnsn.a.Right)
				{
					num2 = jnsn.a.Right;
				}
				if (num4 < jnsn.a.Bottom || num4 == -1)
				{
					num4 = jnsn.a.Bottom;
				}
			}
			if (this.a != null && (this.GridEXRow.GridEX.GridLines == GridLines.Horizontal || this.GridEXRow.GridEX.GridLines == GridLines.None))
			{
				num2++;
			}
			Rectangle rect = new Rectangle(num, num3, num2 - num, num4 - num3);
			this.a = this.GetItemRect(rect);
			return this.a;
		}

		// Token: 0x06001068 RID: 4200 RVA: 0x0006AD58 File Offset: 0x00068F58
		internal int a(int A_1)
		{
			int num = -1;
			foreach (object obj in this.a)
			{
				JNSN jnsn = (JNSN)obj;
				LayoutItemType layoutItemType = jnsn.a;
				if (layoutItemType != LayoutItemType.Cell)
				{
					switch (layoutItemType)
					{
					case LayoutItemType.ColumnHeader:
						break;
					case LayoutItemType.TotalRowCell:
					case LayoutItemType.GroupHeaderRow:
					case LayoutItemType.GroupTotalCell:
					case LayoutItemType.GroupExpandBox:
						continue;
					case LayoutItemType.RowHeader:
					case LayoutItemType.ExpandBox:
					case LayoutItemType.GroupIndent:
					case LayoutItemType.Connector:
						if (num < jnsn.a.Right)
						{
							num = jnsn.a.Right;
							continue;
						}
						continue;
					default:
						continue;
					}
				}
				if (jnsn.a.b < A_1 && num < jnsn.a.Right)
				{
					num = jnsn.a.Right;
				}
			}
			if (num == -1)
			{
				num = 0;
			}
			return num + this.a.X;
		}

		// Token: 0x06001069 RID: 4201 RVA: 0x0006AE48 File Offset: 0x00069048
		public void a()
		{
			this.a = null;
			this.a = null;
			if (this.a != null)
			{
				foreach (object obj in this.a)
				{
					JNSN jnsn = (JNSN)obj;
					jnsn.a();
				}
				this.a.Clear();
				this.a = null;
			}
		}

		// Token: 0x0400057E RID: 1406
		internal JanusRow a;

		// Token: 0x0400057F RID: 1407
		internal ArrayList a;

		// Token: 0x04000580 RID: 1408
		internal GridEXTable a;

		// Token: 0x04000581 RID: 1409
		internal bool a;

		// Token: 0x04000582 RID: 1410
		internal int a;

		// Token: 0x04000583 RID: 1411
		internal int b;

		// Token: 0x04000584 RID: 1412
		internal int c;

		// Token: 0x04000585 RID: 1413
		internal int d;

		// Token: 0x04000586 RID: 1414
		internal int e;

		// Token: 0x04000587 RID: 1415
		internal LayoutRowType a;

		// Token: 0x04000588 RID: 1416
		private Point a;

		// Token: 0x04000589 RID: 1417
		internal GridEXRow a;

		// Token: 0x0400058A RID: 1418
		private Rectangle a;
	}
}
