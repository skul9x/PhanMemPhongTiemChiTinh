using System;
using System.Collections;
using Aspose.Words.Drawing;
using Aspose.Words.NS019;
using Aspose.Words.Tables;

namespace Aspose.Words.NS020
{
	// Token: 0x0200028C RID: 652
	internal class c000072
	{
		// Token: 0x0600163F RID: 5695 RVA: 0x0005F908 File Offset: 0x0005DB08
		internal c000072(Table table)
		{
			this.f00014e = table;
		}

		// Token: 0x06001640 RID: 5696 RVA: 0x0005F920 File Offset: 0x0005DB20
		internal c00006a m0000f6()
		{
			this.m0000f7();
			this.m000104();
			this.m000105();
			this.m000106();
			this.m000112();
			this.m000114();
			this.m000115();
			return this.p000035;
		}

		// Token: 0x06001641 RID: 5697 RVA: 0x0005F954 File Offset: 0x0005DB54
		internal void m0000f7()
		{
			if (!this.f000150)
			{
				return;
			}
			this.m0000f8();
			this.m0000f9();
			this.m0000fc();
			this.m000102();
			this.f000150 = false;
		}

		// Token: 0x06001642 RID: 5698 RVA: 0x0005F980 File Offset: 0x0005DB80
		private void m0000f8()
		{
			this.f000154 = new c000073();
			this.f000155 = new ArrayList();
			this.f00015d = new ArrayList();
			this.f00014a = null;
			this.f00014b = null;
			this.f00014c = false;
			this.f000153 = new c00006a();
			this.f000157 = 0;
			this.f000158 = 0;
			this.f000159 = 0;
			this.f00014f = new c000071[this.f00014e.m00139f()];
			for (int i = 0; i < this.f00014f.Length; i++)
			{
				this.f00014f[i] = new c000071();
			}
		}

		// Token: 0x06001643 RID: 5699 RVA: 0x0005FA1C File Offset: 0x0005DC1C
		private void m0000f9()
		{
			for (int i = 0; i < this.f00014f.Length; i++)
			{
				c000071 c = this.f00014f[i];
				for (int j = 0; j < this.f00014e.Rows.Count; j++)
				{
					Cell cell = this.f00014e.m000fe3(i, j);
					if (cell != null)
					{
						CellFormat cellFormat = cell.CellFormat;
						if (cellFormat.VerticalMerge != CellMerge.Previous)
						{
							switch (cellFormat.HorizontalMerge)
							{
							case CellMerge.None:
								c.m0000f5();
								this.m0000fb(cell, c);
								break;
							case CellMerge.First:
								c.m0000f5();
								if (c000075.m00011b(cell) > 1)
								{
									this.m0000fa(cell, i);
								}
								else
								{
									this.m0000fb(cell, c);
								}
								break;
							case CellMerge.Previous:
								break;
							default:
								throw new InvalidOperationException(string.Intern("Unknown cell merge."));
							}
						}
					}
				}
				if (c.p000030.p000105 && c.p000031.p000024 > c.p000030.p0004a2 && this.f00014a != this.f00014b)
				{
					c.p000030 = new c0001b8();
					this.f00014a = null;
				}
				c.p000031.p000024 = Math.Max(c.p000031.p000023, c.p000031.p000024);
			}
		}

		// Token: 0x06001644 RID: 5700 RVA: 0x0005FB60 File Offset: 0x0005DD60
		private void m0000fa(Cell p0, int p1)
		{
			this.f000155.Add(new c000074(p0, p1));
		}

		// Token: 0x06001645 RID: 5701 RVA: 0x0005FB7C File Offset: 0x0005DD7C
		private void m0000fb(Cell p0, c000071 p1)
		{
			c00006a c00006a = this.m000111(p0);
			if (c00006a.p000024 > p1.p000031.p000024)
			{
				this.f00014b = p0;
			}
			p1.p000031.m000024(c00006a);
			c0001b8 p2 = p0.CellFormat.p000030;
			switch (p2.p00000a)
			{
			case enum0001bb.f000922:
				this.f00014c = true;
				if (p2.p0004a1 && (!p1.p000030.p000106 || p2.p0004a4 > p1.p000030.p0004a4))
				{
					p1.p000030 = c0001b8.m001084(p2.p0004a4);
				}
				break;
			case enum0001bb.f000923:
				if (p2.p0004a1 && !p1.p000030.p000106)
				{
					double num = p2.p0004a2 + p0.CellFormat.LeftPadding + p0.CellFormat.RightPadding;
					if (!p1.p000030.p000105)
					{
						p1.p000030 = c0001b8.m001085(num);
						this.f00014a = p0;
						return;
					}
					if (num > p1.p000030.p0004a2 || (num > p1.p000030.p0004a2 && p0 == this.f00014b))
					{
						p1.p000030 = c0001b8.m001085(num);
						this.f00014a = p0;
						return;
					}
				}
				break;
			default:
				return;
			}
		}

		// Token: 0x06001646 RID: 5702 RVA: 0x0005FCB0 File Offset: 0x0005DEB0
		private void m0000fc()
		{
			this.m0000fd();
			for (int i = 0; i < this.f000155.Count; i++)
			{
				c000070 c = new c000070();
				c000074 c2 = (c000074)this.f000155[i];
				Cell p = c2.p000036;
				c.p000027 = c2.p000027;
				c.p000025 = c2.p000037;
				c.p000026 = c.p000025;
				c.p000028 = p.CellFormat.p000030;
				if (!c.p000028.p0004a1)
				{
					c.p000028 = new c0001b8();
				}
				c.p00002e = this.m000111(p);
				c.p00002e.p000023 += this.f00014e.FirstRow.RowFormat.CellSpacing;
				c.p00002e.p000024 += this.f00014e.FirstRow.RowFormat.CellSpacing;
				c.p00002f = new c00006a();
				this.m0000fe(c);
				this.m0000ff(c);
				this.m000100(c);
				this.m000101(c);
			}
		}

		// Token: 0x06001647 RID: 5703 RVA: 0x0005FDD0 File Offset: 0x0005DFD0
		private void m0000fd()
		{
			this.f00014d = 0.0;
			this.f000155.Sort(new c00006c());
			for (int i = 0; i < this.f00014f.Length; i++)
			{
				this.f00014f[i].m0000f4();
			}
		}

		// Token: 0x06001648 RID: 5704 RVA: 0x0005FE1C File Offset: 0x0005E01C
		private void m0000fe(c000070 p0)
		{
			while (p0.p000026 < this.f00014f.Length && p0.p000027 > 0)
			{
				c000071 c = this.f00014f[p0.p000026];
				switch (c.p000030.p00000a)
				{
				case enum0001bb.f0000e3:
					p0.p00002b = true;
					p0.p000029 = false;
					p0.p00002a = false;
					c.p000032 = new c0001b8();
					break;
				case enum0001bb.f000922:
					p0.p00002c += c.p000030.p0004a4;
					p0.p000029 = false;
					break;
				case enum0001bb.f000923:
					if (c.p000030.p0004a1)
					{
						p0.p00002d += c.p000030.p0004a2;
						p0.p00002a = false;
					}
					else
					{
						p0.p00002b = true;
						p0.p000029 = false;
						p0.p00002a = false;
						c.p000032 = new c0001b8();
					}
					break;
				default:
					throw new InvalidOperationException(string.Intern("Unknown length type."));
				}
				p0.p00002f.p000023 += c.p000033.p000023;
				p0.p00002f.p000024 += c.p000033.p000024;
				p0.p00002e.p000023 -= this.f00014e.FirstRow.RowFormat.CellSpacing;
				p0.p00002e.p000024 -= this.f00014e.FirstRow.RowFormat.CellSpacing;
				p0.p000027--;
				p0.p000026++;
			}
		}

		// Token: 0x06001649 RID: 5705 RVA: 0x0005FFCC File Offset: 0x0005E1CC
		private void m0000ff(c000070 p0)
		{
			if (p0.p000028.p000106)
			{
				if (p0.p00002c > p0.p000028.p0004a4 || p0.p00002a)
				{
					p0.p000028 = new c0001b8();
					return;
				}
				double num = Math.Max(p0.p00002f.p000024, p0.p00002e.p000024);
				this.f00014d = Math.Max(this.f00014d, num * 100.0 / p0.p000028.p0004a4);
				double num2 = p0.p000028.p0004a4 - p0.p00002c;
				double num3 = 0.0;
				for (int i = p0.p000025; i < p0.p000026; i++)
				{
					c000071 c = this.f00014f[i];
					if (!c.p000030.p000106)
					{
						num3 += c.p000033.p000024;
					}
				}
				int num4 = p0.p000025;
				while (num4 < p0.p000026 && num3 > 0.0)
				{
					c000071 c2 = this.f00014f[num4];
					if (!c2.p000030.p000106)
					{
						int num5 = (int)(num2 * c2.p000033.p000024 / num3);
						num3 -= c2.p000033.p000024;
						num2 -= (double)num5;
						if (num5 > 0)
						{
							c2.p000032 = c0001b8.m001084((double)num5);
						}
						else
						{
							c2.p000032 = c0001b8.m0012dc();
						}
					}
					num4++;
				}
			}
		}

		// Token: 0x0600164A RID: 5706 RVA: 0x0006013C File Offset: 0x0005E33C
		private void m000100(c000070 p0)
		{
			if (p0.p00002e.p000023 > p0.p00002f.p000023)
			{
				if (p0.p000029)
				{
					for (int i = p0.p000025; i < p0.p000026; i++)
					{
						if (p0.p00002d <= 0.0)
						{
							return;
						}
						c000071 c = this.f00014f[i];
						double num = Math.Max(c.p000033.p000023, p0.p00002e.p000023 * c.p000030.p0004a2 / p0.p00002d);
						p0.p00002d -= c.p000030.p0004a2;
						p0.p00002e.p000023 -= num;
						c.p000033.p000023 = num;
					}
				}
				else
				{
					double num2 = p0.p00002f.p000023;
					double num3 = p0.p00002f.p000024;
					int num4 = p0.p000025;
					while (num4 < p0.p000026 && num3 > 0.0)
					{
						c000071 c2 = this.f00014f[num4];
						if (c2.p000030.p000105 && p0.p00002b && p0.p00002d <= p0.p00002e.p000023)
						{
							double num5 = Math.Max(c2.p000033.p000023, c2.p000030.p0004a2);
							p0.p00002d -= c2.p000030.p0004a2;
							num2 -= c2.p000033.p000023;
							num3 -= c2.p000033.p000024;
							p0.p00002e.p000023 -= num5;
							c2.p000033.p000023 = num5;
						}
						num4++;
					}
					int num6 = p0.p000025;
					while (num6 < p0.p000026 && num2 < p0.p00002e.p000023 && num3 > 0.0)
					{
						c000071 c3 = this.f00014f[num6];
						if (!c3.p000030.p000105 || !p0.p00002b || p0.p00002d > p0.p00002e.p000023)
						{
							double num7 = Math.Max(c3.p000033.p000023, p0.p00002e.p000023 * c3.p000033.p000024 / num3);
							num7 = Math.Min(num7, c3.p000033.p000023 + (p0.p00002e.p000023 - num2));
							num2 -= c3.p000033.p000023;
							num3 -= c3.p000033.p000024;
							p0.p00002e.p000023 -= num7;
							c3.p000033.p000023 = num7;
						}
						num6++;
					}
				}
			}
		}

		// Token: 0x0600164B RID: 5707 RVA: 0x0006040C File Offset: 0x0005E60C
		private void m000101(c000070 p0)
		{
			if (!p0.p000028.p000106)
			{
				if (p0.p00002e.p000024 > p0.p00002f.p000024)
				{
					for (int i = p0.p000025; i < p0.p000026; i++)
					{
						if (p0.p00002f.p000024 <= 0.0)
						{
							return;
						}
						c000071 c = this.f00014f[i];
						double num = Math.Max(c.p000033.p000024, p0.p00002e.p000024 * c.p000033.p000024 / p0.p00002f.p000024);
						p0.p00002f.p000024 -= c.p000033.p000024;
						p0.p00002e.p000024 -= num;
						c.p000033.p000024 = num;
					}
				}
			}
			else
			{
				for (int j = p0.p000025; j < p0.p000026; j++)
				{
					c000071 c2 = this.f00014f[j];
					c2.p000031.p000024 = Math.Max(c2.p000031.p000023, c2.p000031.p000024);
				}
			}
		}

		// Token: 0x0600164C RID: 5708 RVA: 0x00060538 File Offset: 0x0005E738
		private void m000102()
		{
			double num = 0.0;
			double num2 = 0.0;
			double num3 = 100.0;
			for (int i = 0; i < this.f00014f.Length; i++)
			{
				c000071 c = this.f00014f[i];
				this.f000153.p000023 += c.p000033.p000023;
				this.f000153.p000024 += c.p000033.p000024;
				if (c.p000032.p000106)
				{
					double num4 = Math.Min(c.p000032.p0004a4, num3);
					double val = c.p000033.p000024 * 100.0 / Math.Max(num4, 1.0);
					num3 -= num4;
					num = Math.Max(num, val);
				}
				else
				{
					num2 += c.p000033.p000024;
				}
			}
			if (this.m000103())
			{
				num2 = (num2 * 100.0 + 50.0) / Math.Max(num3, 1.0);
				this.f000153.p000024 = Math.Max(this.f000153.p000024, num2);
				this.f000153.p000024 = Math.Max(this.f000153.p000024, num);
			}
			this.f000153.p000024 = Math.Max(this.f000153.p000024, this.f00014d);
			double num5 = c000075.m00011d(this.f00014e);
			this.f000153.p000023 += num5;
			this.f000153.p000024 += num5;
			if (this.f00014e.p000030.p000105 && this.f00014e.p000030.p0004a1)
			{
				this.f000153.p000023 = Math.Max(this.f000153.p000023, this.f00014e.p000030.p0004a2);
				this.f000153.p000024 = this.f000153.p000023;
			}
			this.f000153.p000023 = Math.Min(this.f000153.p000023, 1584.0);
			this.f000153.p000024 = Math.Min(this.f000153.p000024, 1584.0);
		}

		// Token: 0x0600164D RID: 5709 RVA: 0x00060798 File Offset: 0x0005E998
		private bool m000103()
		{
			bool result = true;
			Table table = this.f00014e;
			while (table != null)
			{
				c0001b8 p = table.p000030;
				if (!p.p000105)
				{
					Node parentNode = this.f00014e.ParentNode;
					while (parentNode != null && parentNode.NodeType != NodeType.Cell)
					{
						parentNode = parentNode.ParentNode;
					}
					table = null;
					if (parentNode != null && parentNode.NodeType == NodeType.Cell)
					{
						Cell cell = (Cell)parentNode;
						c0001b8 p2 = cell.CellFormat.p000030;
						if (!p2.p000105)
						{
							if (p.p000106)
							{
								result = false;
							}
							else if (c000075.m00011b(cell) > 1 || cell.p00063e.p000030.p000442)
							{
								result = false;
							}
							else
							{
								table = cell.p00063e;
							}
						}
					}
				}
				else
				{
					table = null;
				}
			}
			return result;
		}

		// Token: 0x0600164E RID: 5710 RVA: 0x00060854 File Offset: 0x0005EA54
		private void m000104()
		{
			Node parentNode = this.f00014e.ParentNode;
			NodeType nodeType = parentNode.NodeType;
			switch (nodeType)
			{
			case NodeType.Body:
			case NodeType.HeaderFooter:
			{
				Section section = (Section)parentNode.ParentNode;
				PageSetup pageSetup = section.PageSetup;
				this.f000151 = pageSetup.PageWidth - (pageSetup.LeftMargin + pageSetup.RightMargin);
				goto IL_F7;
			}
			case NodeType.Table:
			case NodeType.Row:
				break;
			case NodeType.Cell:
			{
				Cell cell = (Cell)parentNode;
				this.f000151 = cell.CellFormat.Width - c000075.m00011c(cell);
				goto IL_F7;
			}
			default:
				if (nodeType == NodeType.Shape)
				{
					Shape shape = (Shape)parentNode;
					TextBox textBox = new TextBox(shape);
					this.f000151 = shape.Width - (textBox.InternalMarginLeft + textBox.InternalMarginRight);
					Stroke stroke = shape.Stroke;
					if (stroke.On)
					{
						this.f000151 -= stroke.Weight;
						goto IL_F7;
					}
					goto IL_F7;
				}
				break;
			}
			throw new InvalidOperationException(string.Intern("Unexpected table parent."));
			IL_F7:
			this.f000151 -= this.f00014e.FirstRow.RowFormat.LeftIndent;
		}

		// Token: 0x0600164F RID: 5711 RVA: 0x0006097C File Offset: 0x0005EB7C
		private void m000105()
		{
			c0001b8 p = this.f00014e.p000030;
			switch (p.p00000a)
			{
			case enum0001bb.f0000e3:
				this.f000152 = Math.Min(this.f000151, this.f000153.p000024);
				break;
			case enum0001bb.f000922:
				if (p.p0004a1)
				{
					this.f000152 = this.f000151 * p.p0004a4 / 100.0;
				}
				else
				{
					this.f000152 = Math.Min(this.f000151, this.f000153.p000024);
				}
				break;
			case enum0001bb.f000923:
				if (p.p0004a1)
				{
					this.f000152 = p.p0004a2;
				}
				else
				{
					this.f000152 = Math.Min(this.f000151, this.f000153.p000024);
				}
				break;
			default:
				throw new InvalidOperationException(string.Intern("Unknown length type."));
			}
			this.f000152 = Math.Max(this.f000152, this.f000153.p000023);
		}

		// Token: 0x06001650 RID: 5712 RVA: 0x00060A80 File Offset: 0x0005EC80
		private void m000106()
		{
			this.m000107();
			this.m000108();
			this.m000109();
			this.m00010a();
			this.m00010b();
			this.m00010c();
			this.m00010d();
			if (this.f000156 < 0.0)
			{
				this.m00010e();
				this.m00010f();
				this.m000110();
			}
		}

		// Token: 0x06001651 RID: 5713 RVA: 0x00060ADC File Offset: 0x0005ECDC
		private void m000107()
		{
			this.f000156 = this.f000152 - c000075.m00011d(this.f00014e);
			for (int i = 0; i < this.f00014f.Length; i++)
			{
				c000071 c = this.f00014f[i];
				c.p000033.p000024 = Math.Max(c.p000033.p000023, c.p000033.p000024);
				c.p000034 = c.p000033.p000023;
				this.f000156 -= c.p000033.p000023;
				switch (c.p000032.p00000a)
				{
				case enum0001bb.f0000e3:
					this.f000157++;
					this.f00015a += c.p000033.p000023;
					this.f00015b += c.p000033.p000024;
					break;
				case enum0001bb.f000922:
					this.f000159++;
					this.f000140 += c.p000032.p0004a4;
					break;
				case enum0001bb.f000923:
					this.f000158++;
					this.f00015c += c.p000033.p000024;
					break;
				}
			}
		}

		// Token: 0x06001652 RID: 5714 RVA: 0x00060C28 File Offset: 0x0005EE28
		private void m000108()
		{
			if (this.f000156 > 0.0 && this.f000159 > 0)
			{
				double num = this.f000152 - c000075.m00011d(this.f00014e);
				for (int i = 0; i < this.f00014f.Length; i++)
				{
					c000071 c = this.f00014f[i];
					c0001b8 p = c.p000032;
					if (p.p000106)
					{
						double num2 = Math.Max(c.p000033.p000023, p.p0004a4 * num / 100.0);
						this.f000156 += c.p000034 - num2;
						c.p000034 = num2;
					}
				}
			}
		}

		// Token: 0x06001653 RID: 5715 RVA: 0x00060CD8 File Offset: 0x0005EED8
		private void m000109()
		{
			if (this.f000156 > 0.0)
			{
				for (int i = 0; i < this.f00014f.Length; i++)
				{
					c000071 c = this.f00014f[i];
					c0001b8 p = c.p000032;
					if (p.p000105 && p.p0004a2 > c.p000034)
					{
						this.f000156 += c.p000034 - p.p0004a2;
						c.p000034 = p.p0004a2;
					}
				}
			}
		}

		// Token: 0x06001654 RID: 5716 RVA: 0x00060D58 File Offset: 0x0005EF58
		private void m00010a()
		{
			if (this.f000156 > 0.0 && this.f000157 > 0)
			{
				this.f000156 += this.f00015a;
				for (int i = 0; i < this.f00014f.Length; i++)
				{
					c000071 c = this.f00014f[i];
					c0001b8 p = c.p000032;
					if (p.p000442 && this.f00015b != 0.0)
					{
						double num = Math.Max(c.p000034, this.f000156 * c.p000033.p000024 / this.f00015b);
						this.f000156 -= num;
						this.f00015b -= c.p000033.p000024;
						c.p000034 = num;
					}
				}
			}
		}

		// Token: 0x06001655 RID: 5717 RVA: 0x00060E2C File Offset: 0x0005F02C
		private void m00010b()
		{
			if (this.f000156 > 0.0 && this.f00014c && this.f000140 < 100.0)
			{
				for (int i = 0; i < this.f00014f.Length; i++)
				{
					c000071 c = this.f00014f[i];
					c0001b8 p = c.p000032;
					if (p.p000106)
					{
						double num = this.f000156 * p.p0004a4 / this.f000140;
						this.f000156 -= num;
						this.f000140 -= p.p0004a4;
						c.p000034 += num;
						if (this.f000156 == 0.0)
						{
							break;
						}
						if (this.f000140 == 0.0)
						{
							return;
						}
					}
				}
			}
		}

		// Token: 0x06001656 RID: 5718 RVA: 0x00060F04 File Offset: 0x0005F104
		private void m00010c()
		{
			if (this.f000156 > 0.0 && this.f000158 > 0)
			{
				for (int i = 0; i < this.f00014f.Length; i++)
				{
					c000071 c = this.f00014f[i];
					c0001b8 p = c.p000032;
					if (p.p000105)
					{
						double num = this.f000156 * c.p000033.p000024 / this.f00015c;
						this.f000156 -= num;
						this.f00015c -= c.p000033.p000024;
						c.p000034 += num;
					}
				}
			}
		}

		// Token: 0x06001657 RID: 5719 RVA: 0x00060FAC File Offset: 0x0005F1AC
		private void m00010d()
		{
			if (this.f000156 > 0.0)
			{
				int num = this.f00014f.Length;
				int num2 = num;
				while (num2-- > 0)
				{
					double num3 = this.f000156 / (double)num;
					this.f000156 -= num3;
					num--;
					this.f00014f[num2].p000034 += num3;
				}
			}
		}

		// Token: 0x06001658 RID: 5720 RVA: 0x00061010 File Offset: 0x0005F210
		private void m00010e()
		{
			if (this.f000156 < 0.0)
			{
				double num = 0.0;
				for (int i = this.f00014f.Length - 1; i >= 0; i--)
				{
					c000071 c = this.f00014f[i];
					if (c.p000032.p000442)
					{
						num += c.p000034 - c.p000033.p000023;
					}
				}
				int num2 = this.f00014f.Length - 1;
				while (num2 >= 0 && num > 0.0)
				{
					c000071 c2 = this.f00014f[num2];
					if (c2.p000032.p000442)
					{
						double num3 = c2.p000034 - c2.p000033.p000023;
						double num4 = this.f000156 * num3 / num;
						c2.p000034 += num4;
						this.f000156 -= num4;
						num -= num3;
						if (this.f000156 >= 0.0)
						{
							return;
						}
					}
					num2--;
				}
			}
		}

		// Token: 0x06001659 RID: 5721 RVA: 0x00061110 File Offset: 0x0005F310
		private void m00010f()
		{
			if (this.f000156 < 0.0)
			{
				double num = 0.0;
				for (int i = this.f00014f.Length - 1; i >= 0; i--)
				{
					c000071 c = this.f00014f[i];
					if (c.p000032.p000105)
					{
						num += c.p000034 - c.p000033.p000023;
					}
				}
				int num2 = this.f00014f.Length - 1;
				while (num2 >= 0 && num > 0.0)
				{
					c000071 c2 = this.f00014f[num2];
					if (c2.p000032.p000105)
					{
						double num3 = c2.p000034 - c2.p000033.p000023;
						double num4 = this.f000156 * num3 / num;
						c2.p000034 += num4;
						this.f000156 -= num4;
						num -= num3;
						if (this.f000156 >= 0.0)
						{
							return;
						}
					}
					num2--;
				}
			}
		}

		// Token: 0x0600165A RID: 5722 RVA: 0x00061210 File Offset: 0x0005F410
		private void m000110()
		{
			if (this.f000156 < 0.0)
			{
				double num = 0.0;
				for (int i = this.f00014f.Length - 1; i >= 0; i--)
				{
					c000071 c = this.f00014f[i];
					if (c.p000032.p000106)
					{
						num += c.p000034 - c.p000033.p000023;
					}
				}
				int num2 = this.f00014f.Length - 1;
				while (num2 >= 0 && num > 0.0)
				{
					c000071 c2 = this.f00014f[num2];
					if (c2.p000032.p000106)
					{
						double num3 = c2.p000034 - c2.p000033.p000023;
						double num4 = this.f000156 * num3 / num;
						c2.p000034 += num4;
						this.f000156 -= num4;
						num -= num3;
						if (this.f000156 >= 0.0)
						{
							return;
						}
					}
					num2--;
				}
			}
		}

		// Token: 0x0600165B RID: 5723 RVA: 0x00061310 File Offset: 0x0005F510
		private c00006a m000111(Cell p0)
		{
			c00006a c00006a = new c00006a();
			for (int i = 0; i < p0.ChildNodes.Count; i++)
			{
				Node node = p0.ChildNodes[i];
				NodeType nodeType = node.NodeType;
				if (nodeType != NodeType.Table)
				{
					if (nodeType == NodeType.Paragraph)
					{
						Paragraph p = (Paragraph)node;
						c00006a.m000024(this.f000154.m000116(p));
					}
				}
				else
				{
					Table table = (Table)node;
					c00006a p2 = table.m0013a0();
					c00006a.m000024(p2);
					this.f00015d.Add(table);
				}
			}
			c00006a.p000024 = Math.Max(c00006a.p000023, c00006a.p000024);
			c0001b8 p3 = p0.CellFormat.p000030;
			if (p3.p000105 && p3.p0004a1)
			{
				c00006a.p000024 = Math.Max(c00006a.p000023, p3.p0004a2);
			}
			c00006a.m000063(c000075.m00011c(p0));
			return c00006a;
		}

		// Token: 0x0600165C RID: 5724 RVA: 0x000613F4 File Offset: 0x0005F5F4
		private void m000112()
		{
			for (int i = 0; i < this.f00014e.Rows.Count; i++)
			{
				for (int j = 0; j < this.f00014f.Length; j++)
				{
					Cell cell = this.f00014e.m000fe3(j, i);
					if (cell != null)
					{
						double num = this.m000113(cell, j);
						num = Math.Min(num, 1584.0);
						cell.CellFormat.p00034b = num;
					}
				}
			}
		}

		// Token: 0x0600165D RID: 5725 RVA: 0x00061468 File Offset: 0x0005F668
		private double m000113(Cell p0, int p1)
		{
			switch (p0.CellFormat.HorizontalMerge)
			{
			case CellMerge.None:
				return this.f00014f[p1].p000034;
			case CellMerge.First:
			{
				double num = 0.0;
				for (int i = 0; i < c000075.m00011b(p0); i++)
				{
					num += this.f00014f[p1 + i].p000034;
				}
				return num;
			}
			case CellMerge.Previous:
				return 0.0;
			default:
				throw new InvalidOperationException(string.Intern("Unknown cell merge."));
			}
		}

		// Token: 0x0600165E RID: 5726 RVA: 0x000614F0 File Offset: 0x0005F6F0
		private void m000114()
		{
			for (int i = 0; i < this.f00015d.Count; i++)
			{
				Table table = (Table)this.f00015d[i];
				table.m0013a0();
			}
		}

		// Token: 0x0600165F RID: 5727 RVA: 0x0006152C File Offset: 0x0005F72C
		private void m000115()
		{
			if (this.f000154 != null)
			{
				this.f000154.Dispose();
				this.f000154 = null;
			}
		}

		// Token: 0x170005C8 RID: 1480
		// (get) Token: 0x06001660 RID: 5728 RVA: 0x00061548 File Offset: 0x0005F748
		internal c00006a p000035
		{
			get
			{
				return this.f000153;
			}
		}

		// Token: 0x040015C4 RID: 5572
		private const double f000149 = 1584.0;

		// Token: 0x040015C5 RID: 5573
		private Cell f00014a;

		// Token: 0x040015C6 RID: 5574
		private Cell f00014b;

		// Token: 0x040015C7 RID: 5575
		private bool f00014c;

		// Token: 0x040015C8 RID: 5576
		private double f00014d;

		// Token: 0x040015C9 RID: 5577
		private readonly Table f00014e;

		// Token: 0x040015CA RID: 5578
		private c000071[] f00014f;

		// Token: 0x040015CB RID: 5579
		private bool f000150 = true;

		// Token: 0x040015CC RID: 5580
		private double f000151;

		// Token: 0x040015CD RID: 5581
		private double f000152;

		// Token: 0x040015CE RID: 5582
		private c00006a f000153;

		// Token: 0x040015CF RID: 5583
		private c000073 f000154;

		// Token: 0x040015D0 RID: 5584
		private ArrayList f000155;

		// Token: 0x040015D1 RID: 5585
		private double f000156;

		// Token: 0x040015D2 RID: 5586
		private int f000157;

		// Token: 0x040015D3 RID: 5587
		private int f000158;

		// Token: 0x040015D4 RID: 5588
		private int f000159;

		// Token: 0x040015D5 RID: 5589
		private double f00015a;

		// Token: 0x040015D6 RID: 5590
		private double f00015b;

		// Token: 0x040015D7 RID: 5591
		private double f00015c;

		// Token: 0x040015D8 RID: 5592
		private double f000140;

		// Token: 0x040015D9 RID: 5593
		private ArrayList f00015d;
	}
}
