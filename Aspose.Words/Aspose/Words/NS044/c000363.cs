using System;
using System.Drawing;
using Aspose.Words.NS013;
using Aspose.Words.NS019;
using Aspose.Words.Tables;

namespace Aspose.Words.NS044
{
	// Token: 0x020003BC RID: 956
	internal class c000363
	{
		// Token: 0x060021F2 RID: 8690 RVA: 0x000B458C File Offset: 0x000B278C
		internal c000363(Table tableNode, bool resolveInheritedBorders, bool populateEmptyPadBorders)
		{
			this.f00137a = tableNode;
			this.f00137b = resolveInheritedBorders;
			this.f00137c = populateEmptyPadBorders;
			this.m000a24();
			this.m000a25();
			this.m000a28();
			this.m000a29();
			if (this.f001389)
			{
				this.m000a2a();
			}
		}

		// Token: 0x060021F3 RID: 8691 RVA: 0x000B45F0 File Offset: 0x000B27F0
		internal void m000a1d()
		{
			this.f001386 = 0;
		}

		// Token: 0x060021F4 RID: 8692 RVA: 0x000B45FC File Offset: 0x000B27FC
		internal void m000a1e()
		{
			this.f001386++;
		}

		// Token: 0x060021F5 RID: 8693 RVA: 0x000B460C File Offset: 0x000B280C
		internal void m000a1f()
		{
			this.f001387 = -1;
			this.m000a20();
		}

		// Token: 0x060021F6 RID: 8694 RVA: 0x000B461C File Offset: 0x000B281C
		internal void m000a20()
		{
			do
			{
				this.f001387++;
			}
			while (this.p00026f != null && this.p00026f.p000180.p0006b2);
		}

		// Token: 0x1700078E RID: 1934
		// (get) Token: 0x060021F7 RID: 8695 RVA: 0x000B4648 File Offset: 0x000B2848
		// (set) Token: 0x060021F8 RID: 8696 RVA: 0x000B4650 File Offset: 0x000B2850
		internal int p00026c
		{
			get
			{
				return this.f001387;
			}
			set
			{
				this.f001387 = value;
			}
		}

		// Token: 0x060021F9 RID: 8697 RVA: 0x000B465C File Offset: 0x000B285C
		internal int m000a21(int p0)
		{
			return this.m000a21(p0, 1);
		}

		// Token: 0x060021FA RID: 8698 RVA: 0x000B4668 File Offset: 0x000B2868
		internal int m000a21(int p0, int p1)
		{
			return this.m000a23(p0 + p1) - this.m000a23(p0);
		}

		// Token: 0x060021FB RID: 8699 RVA: 0x000B467C File Offset: 0x000B287C
		internal int[] m000a22()
		{
			int[] array = new int[this.f001384.p000006 - 1];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = this.m000a21(i);
			}
			return array;
		}

		// Token: 0x060021FC RID: 8700 RVA: 0x000B46B8 File Offset: 0x000B28B8
		internal int m000a23(int p0)
		{
			return this.f001384.m00006c(p0);
		}

		// Token: 0x1700078F RID: 1935
		// (get) Token: 0x060021FD RID: 8701 RVA: 0x000B46C8 File Offset: 0x000B28C8
		internal Table p00026d
		{
			get
			{
				return this.f00137a;
			}
		}

		// Token: 0x17000790 RID: 1936
		// (get) Token: 0x060021FE RID: 8702 RVA: 0x000B46D0 File Offset: 0x000B28D0
		internal int p0000b9
		{
			get
			{
				return this.f001384.p000006 - 1;
			}
		}

		// Token: 0x17000791 RID: 1937
		// (get) Token: 0x060021FF RID: 8703 RVA: 0x000B46E0 File Offset: 0x000B28E0
		internal int p00026e
		{
			get
			{
				return this.m000a21(0, this.p0000b9);
			}
		}

		// Token: 0x17000792 RID: 1938
		// (get) Token: 0x06002200 RID: 8704 RVA: 0x000B46F0 File Offset: 0x000B28F0
		internal c000365 p000269
		{
			get
			{
				if (this.f001386 >= this.f001385.Count)
				{
					return null;
				}
				return this.f001385.get_p000013(this.f001386);
			}
		}

		// Token: 0x17000793 RID: 1939
		// (get) Token: 0x06002201 RID: 8705 RVA: 0x000B4718 File Offset: 0x000B2918
		internal c000366 p00026f
		{
			get
			{
				if (this.p000269 == null || this.f001387 >= this.p0000b9)
				{
					return null;
				}
				return this.p000269.p000273[this.f001387];
			}
		}

		// Token: 0x06002202 RID: 8706 RVA: 0x000B4744 File Offset: 0x000B2944
		private void m000a24()
		{
			RowCollection rows = this.f00137a.Rows;
			for (int i = 0; i < rows.Count; i++)
			{
				Row row = rows[i];
				int num = c000363.m000a2d(row);
				this.f001384.set_p000013(num, null);
				CellCollection cells = row.Cells;
				for (int j = 0; j < cells.Count; j++)
				{
					c000068 p = cells[j].p000180;
					num += p.p0000e9;
					this.f001384.set_p000013(num, null);
				}
			}
		}

		// Token: 0x06002203 RID: 8707 RVA: 0x000B47D0 File Offset: 0x000B29D0
		private void m000a25()
		{
			RowCollection rows = this.f00137a.Rows;
			int count = rows.Count;
			for (int i = 0; i < count; i++)
			{
				c000365 c = new c000365(this.p0000b9, rows[i]);
				this.f001385.Add(c);
				this.m000a27(c);
				CellCollection cells = c.p000272.Cells;
				int count2 = cells.Count;
				for (int j = 0; j < count2; j++)
				{
					Cell cell = cells[j];
					c000068 p = cell.p000180;
					int p0000e = p.p0000e9;
					if (!p.p0006b2 || p0000e != 0)
					{
						c000366 c2 = c000366.m000a30(p);
						int num = c000363.m000a2e(c.p000272, j);
						int num2 = this.f001384.m00006d(num);
						int p2 = num + p0000e;
						int num3 = this.f001384.m00006d(p2);
						c.p000273[num2] = c2;
						Cell p3 = cell;
						Cell p4 = cell;
						if (p.p0000b7 == CellMerge.First)
						{
							for (int k = j + 1; k < count2; k++)
							{
								Cell cell2 = cells[k];
								if (cell2.p000180.p0000b7 != CellMerge.Previous)
								{
									break;
								}
								p3 = cell2;
							}
						}
						if (p.p0000b8 == CellMerge.First)
						{
							for (int l = i + 1; l < count; l++)
							{
								Cell cell3 = c000363.m000a2f(rows[l], num);
								if (cell3 == null || cell3.p000180.p0000b8 != CellMerge.Previous)
								{
									break;
								}
								p4 = cell3;
							}
						}
						c000068 p5 = c2.p000180;
						p5.p0000c4 = this.m000a26(cell, 3110);
						p5.p0000c6 = this.m000a26(cell, 3120);
						p5.p0000c5 = this.m000a26(p4, 3130);
						p5.p0000c7 = this.m000a26(p3, 3140);
						p5.p0006b5 = this.m000a26(cell, 3150);
						p5.p0006b6 = this.m000a26(cell, 3160);
						for (int m = num2 + 1; m < num3; m++)
						{
							c.p000273[m] = c000366.m000a31(p5);
						}
						if (num3 - num2 > 1)
						{
							this.f001388 = true;
						}
					}
				}
			}
		}

		// Token: 0x06002204 RID: 8708 RVA: 0x000B4A08 File Offset: 0x000B2C08
		private Border m000a26(Cell p0, int p1)
		{
			return (Border)(this.f00137b ? p0.m00139d(p1) : p0.m0005b5(p1));
		}

		// Token: 0x06002205 RID: 8709 RVA: 0x000B4A28 File Offset: 0x000B2C28
		private void m000a27(c000365 p0)
		{
			int p = c000363.m000a2d(p0.p000272);
			int num = this.f001384.m00006d(p);
			for (int i = 0; i < num; i++)
			{
				p0.p000273[i] = c000366.m000a32();
			}
			int p2 = c000363.m000a2e(p0.p000272, p0.p000272.Cells.Count);
			int num2 = this.f001384.m00006d(p2);
			for (int j = num2; j < this.p0000b9; j++)
			{
				p0.p000273[j] = c000366.m000a32();
			}
			if (num > 0 || num2 < this.p0000b9)
			{
				this.f001388 = true;
				this.f001389 = true;
			}
		}

		// Token: 0x06002206 RID: 8710 RVA: 0x000B4AD4 File Offset: 0x000B2CD4
		private void m000a28()
		{
			for (int i = 0; i < this.f001385.Count; i++)
			{
				int num = 1;
				for (int j = this.p0000b9 - 1; j >= 0; j--)
				{
					c000366 c = this.f001385.get_p000013(i).p000273[j];
					switch (c.p000180.p0000b7)
					{
					case CellMerge.None:
					case CellMerge.First:
						c.p000180.p0000e9 = this.m000a21(j, num);
						c.p0000b5 = num;
						num = 1;
						break;
					case CellMerge.Previous:
						num++;
						break;
					}
				}
			}
		}

		// Token: 0x06002207 RID: 8711 RVA: 0x000B4B68 File Offset: 0x000B2D68
		private void m000a29()
		{
			for (int i = 0; i < this.p0000b9; i++)
			{
				int num = 1;
				for (int j = this.f001385.Count - 1; j >= 0; j--)
				{
					c000366 c = this.f001385.get_p000013(j).p000273[i];
					switch (c.p000180.p0000b8)
					{
					case CellMerge.None:
					case CellMerge.First:
						c.p0000b6 = num;
						num = 1;
						break;
					case CellMerge.Previous:
						num++;
						break;
					}
				}
			}
		}

		// Token: 0x06002208 RID: 8712 RVA: 0x000B4BE8 File Offset: 0x000B2DE8
		private void m000a2a()
		{
			if (this.f00137c)
			{
				c000066 p0000ba = this.f00137a.FirstRow.p0000ba;
				this.f00137d = p0000ba.m000067(4060);
				this.f00137e = p0000ba.m000067(4080);
				this.f00137f = p0000ba.m000067(4050);
				this.f001380 = p0000ba.m000067(4070);
				this.f001381 = p0000ba.m000067(4090);
				this.f001382 = p0000ba.m000067(4100);
				this.f001383 = ((this.f00137d || this.f00137e || this.f00137f || this.f001380 || this.f001381 || this.f001382) ? new Border(LineStyle.None, 0, Color.Empty) : null);
			}
			for (int i = 0; i < this.f001385.Count; i++)
			{
				c000365 c = this.f001385.get_p000013(i);
				int num = 0;
				while (this.m000a2b(c.p000273[num], i, num))
				{
					num++;
				}
				int num2 = this.p0000b9 - 1;
				while (this.m000a2b(c.p000273[num2], i, num2))
				{
					num2--;
				}
			}
		}

		// Token: 0x06002209 RID: 8713 RVA: 0x000B4D2C File Offset: 0x000B2F2C
		private bool m000a2b(c000366 p0, int p1, int p2)
		{
			bool p3 = p0.p000274;
			if (p3)
			{
				c000068 p4 = p0.p000180;
				bool flag = p1 == 0;
				bool flag2 = p1 == this.f001385.Count - 1;
				bool flag3 = !flag && c000363.m000a2c(p4, 3110, this.f001385.get_p000013(p1 - 1).p000273[p2].p000180, 3130);
				bool flag4 = !flag2 && c000363.m000a2c(p4, 3130, this.f001385.get_p000013(p1 + 1).p000273[p2].p000180, 3110);
				if (this.f001383 != null)
				{
					if ((flag && this.f00137f) || (!flag && this.f001381 && !flag3))
					{
						p4.p0000c4 = this.f001383;
					}
					if ((flag2 && this.f001380) || (!flag2 && this.f001381 && !flag4))
					{
						p4.p0000c5 = this.f001383;
					}
					bool flag5 = p2 == 0;
					bool flag6 = p2 == this.p0000b9 - 1;
					bool flag7 = !flag5 && c000363.m000a2c(p4, 3120, this.f001385.get_p000013(p1).p000273[p2 - 1].p000180, 3140);
					bool flag8 = !flag6 && c000363.m000a2c(p4, 3140, this.f001385.get_p000013(p1).p000273[p2 + 1].p000180, 3120);
					if ((flag5 && this.f00137d) || (!flag5 && this.f001382 && !flag7))
					{
						p4.p0000c6 = this.f001383;
					}
					if ((flag6 && this.f00137e) || (!flag6 && this.f001382 && !flag8))
					{
						p4.p0000c7 = this.f001383;
					}
				}
			}
			return p3;
		}

		// Token: 0x0600220A RID: 8714 RVA: 0x000B4EE8 File Offset: 0x000B30E8
		private static bool m000a2c(c000068 p0, int p1, c000068 p2, int p3)
		{
			object obj = p2.m0006ed(p3);
			bool flag = obj != null;
			if (flag)
			{
				p0.SetAttr(p1, obj);
			}
			return flag;
		}

		// Token: 0x17000794 RID: 1940
		// (get) Token: 0x0600220B RID: 8715 RVA: 0x000B4F14 File Offset: 0x000B3114
		internal bool p000270
		{
			get
			{
				return this.f001388;
			}
		}

		// Token: 0x17000795 RID: 1941
		// (get) Token: 0x0600220C RID: 8716 RVA: 0x000B4F1C File Offset: 0x000B311C
		// (set) Token: 0x0600220D RID: 8717 RVA: 0x000B4F24 File Offset: 0x000B3124
		internal bool p000271
		{
			get
			{
				return this.f00138a;
			}
			set
			{
				this.f00138a = value;
			}
		}

		// Token: 0x0600220E RID: 8718 RVA: 0x000B4F30 File Offset: 0x000B3130
		private static int m000a2d(Row p0)
		{
			Cell firstCell = p0.FirstCell;
			c000068 p = (firstCell != null) ? firstCell.p000180 : null;
			return c000066.m0013f9(p0.p0000ba, p);
		}

		// Token: 0x0600220F RID: 8719 RVA: 0x000B4F60 File Offset: 0x000B3160
		private static int m000a2e(Row p0, int p1)
		{
			int num = c000363.m000a2d(p0);
			CellCollection cells = p0.Cells;
			for (int i = 0; i < p1; i++)
			{
				num += cells[i].p000180.p0000e9;
			}
			return num;
		}

		// Token: 0x06002210 RID: 8720 RVA: 0x000B4F9C File Offset: 0x000B319C
		private static Cell m000a2f(Row p0, int p1)
		{
			int num = c000363.m000a2d(p0);
			if (num <= p1)
			{
				CellCollection cells = p0.Cells;
				foreach (object obj in cells)
				{
					Cell cell = (Cell)obj;
					if (num == p1)
					{
						return cell;
					}
					num += cell.p000180.p0000e9;
				}
			}
			return null;
		}

		// Token: 0x04001D5D RID: 7517
		private readonly Table f00137a;

		// Token: 0x04001D5E RID: 7518
		private readonly bool f00137b;

		// Token: 0x04001D5F RID: 7519
		private readonly bool f00137c;

		// Token: 0x04001D60 RID: 7520
		private bool f00137d;

		// Token: 0x04001D61 RID: 7521
		private bool f00137e;

		// Token: 0x04001D62 RID: 7522
		private bool f00137f;

		// Token: 0x04001D63 RID: 7523
		private bool f001380;

		// Token: 0x04001D64 RID: 7524
		private bool f001381;

		// Token: 0x04001D65 RID: 7525
		private bool f001382;

		// Token: 0x04001D66 RID: 7526
		private Border f001383;

		// Token: 0x04001D67 RID: 7527
		private readonly c00002f f001384 = new c00002f();

		// Token: 0x04001D68 RID: 7528
		private readonly c000364 f001385 = new c000364();

		// Token: 0x04001D69 RID: 7529
		private int f001386;

		// Token: 0x04001D6A RID: 7530
		private int f001387;

		// Token: 0x04001D6B RID: 7531
		private bool f001388;

		// Token: 0x04001D6C RID: 7532
		private bool f001389;

		// Token: 0x04001D6D RID: 7533
		private bool f00138a;
	}
}
