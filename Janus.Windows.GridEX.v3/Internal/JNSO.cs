using System;
using System.Drawing;

namespace Janus.Windows.GridEX.Internal
{
	// Token: 0x0200000A RID: 10
	internal class JNSO
	{
		// Token: 0x06000593 RID: 1427 RVA: 0x0002A6D0 File Offset: 0x000288D0
		internal JNSO(ControlStyle owner)
		{
			this.a = SystemColors.Control;
			this.a = true;
			this.a = new Rectangle(0, 0, 100, 100);
			this.a = TextAlignment.Center;
			this.a = owner;
			this.a = new JNSAC[23];
		}

		// Token: 0x06000594 RID: 1428 RVA: 0x0002A724 File Offset: 0x00028924
		internal void a()
		{
			this.c();
			this.e = null;
			this.h = null;
			this.g = null;
			this.f = null;
			this.b = null;
			this.b = null;
			this.a = null;
			this.c = null;
			this.d = null;
			this.i = null;
			this.a = null;
			this.a = null;
		}

		// Token: 0x06000595 RID: 1429 RVA: 0x0002A78C File Offset: 0x0002898C
		internal JNSAZ a()
		{
			if (this.a == null)
			{
				Color color = Color.Empty;
				if (this.i().b)
				{
					color = this.i().a().a(GridColors.Gridline);
				}
				else if (this.a.a is GridEX)
				{
					color = ((GridEX)this.a.a).GridLineColor;
				}
				else if (this.a.a is GridEXPrintDocument)
				{
					color = ((GridEXPrintDocument)this.a.a).GridEX.GridLineColor;
				}
				this.a = new JNSAZ(color, this.a);
			}
			return this.a;
		}

		// Token: 0x06000596 RID: 1430 RVA: 0x0002A83B File Offset: 0x00028A3B
		internal JNSDD a()
		{
			if (this.g == null)
			{
				this.g = this.a.a(GridStyleArea.ControlBorder);
			}
			return this.g;
		}

		// Token: 0x06000597 RID: 1431 RVA: 0x0002A85D File Offset: 0x00028A5D
		internal JNSDD b()
		{
			if (this.i == null)
			{
				this.i = this.a.a(GridStyleArea.TreeGliphs);
			}
			return this.i;
		}

		// Token: 0x06000598 RID: 1432 RVA: 0x0002A87F File Offset: 0x00028A7F
		internal JNSDD c()
		{
			if (this.c == null)
			{
				this.c = this.a.a(GridStyleArea.GroupRows);
			}
			return this.c;
		}

		// Token: 0x06000599 RID: 1433 RVA: 0x0002A8A1 File Offset: 0x00028AA1
		internal JNSDD d()
		{
			if (this.f == null)
			{
				this.f = this.a.a(GridStyleArea.EditControls);
			}
			return this.f;
		}

		// Token: 0x0600059A RID: 1434 RVA: 0x0002A8C3 File Offset: 0x00028AC3
		internal JNSDD e()
		{
			if (this.d == null)
			{
				this.d = this.a.a(GridStyleArea.Headers);
			}
			return this.d;
		}

		// Token: 0x0600059B RID: 1435 RVA: 0x0002A8E5 File Offset: 0x00028AE5
		internal JNSDD f()
		{
			if (this.e == null)
			{
				this.e = this.a.a(GridStyleArea.Cards);
			}
			return this.e;
		}

		// Token: 0x0600059C RID: 1436 RVA: 0x0002A907 File Offset: 0x00028B07
		internal JNSDD g()
		{
			if (this.h == null)
			{
				this.h = this.a.a(GridStyleArea.CheckBoxes);
			}
			return this.h;
		}

		// Token: 0x0600059D RID: 1437 RVA: 0x0002A92A File Offset: 0x00028B2A
		internal JNSDD h()
		{
			if (this.a == null)
			{
				this.a = this.a.a(GridStyleArea.GroupByBox);
			}
			return this.a;
		}

		// Token: 0x0600059E RID: 1438 RVA: 0x0002A94C File Offset: 0x00028B4C
		internal JNSDD i()
		{
			if (this.b == null)
			{
				this.b = this.a.a(GridStyleArea.Gridlines);
			}
			return this.b;
		}

		// Token: 0x0600059F RID: 1439 RVA: 0x0002A970 File Offset: 0x00028B70
		internal void b()
		{
			this.a = null;
			this.b = null;
			this.c = null;
			this.d = null;
			this.e = null;
			this.f = null;
			this.g = null;
			this.h = null;
			this.i = null;
			this.c();
		}

		// Token: 0x060005A0 RID: 1440 RVA: 0x0002A9C4 File Offset: 0x00028BC4
		internal void c()
		{
			for (int i = 0; i < this.a.Length; i++)
			{
				if (this.a[i] != null)
				{
					this.a[i].a();
					this.a[i] = null;
				}
			}
			if (this.a != null)
			{
				this.a.a();
				this.a = null;
			}
		}

		// Token: 0x060005A1 RID: 1441 RVA: 0x0002AA20 File Offset: 0x00028C20
		internal JNSAC a(JNSN A_1)
		{
			switch (A_1.a)
			{
			case LayoutItemType.Cell:
			case LayoutItemType.CardCell:
				if (A_1.a != null)
				{
					if (A_1.a.ColumnType == ColumnType.CheckBox)
					{
						return this.l();
					}
					if (A_1.a.ColumnType == ColumnType.BoundImage)
					{
						return this.q();
					}
					if (A_1.a.MultipleValues)
					{
						return this.s();
					}
				}
				return this.b();
			case LayoutItemType.PreviewRow:
				return this.v();
			case LayoutItemType.GroupByBoxInfo:
			case LayoutItemType.GroupByBoxTableHeader:
				return this.a();
			case LayoutItemType.GroupByBoxHeader:
				return this.g();
			case LayoutItemType.ColumnHeader:
				if (A_1.a != null && A_1.a.ActAsSelector && A_1.a.UseHeaderSelector)
				{
					return this.m();
				}
				return this.f();
			case LayoutItemType.TotalRowCell:
			case LayoutItemType.CardHeader:
			case LayoutItemType.EmptyCell:
				return this.b();
			case LayoutItemType.GroupHeaderRow:
				return this.c();
			case LayoutItemType.GroupTotalCell:
			case LayoutItemType.GroupIndent:
				return this.d();
			case LayoutItemType.RowHeader:
				return this.h();
			case LayoutItemType.ExpandBox:
			case LayoutItemType.SelfReferencingExpandBox:
				return this.j();
			case LayoutItemType.GroupExpandBox:
				return this.b(A_1);
			case LayoutItemType.Connector:
				return this.i();
			case LayoutItemType.NewRowSeparator:
			case LayoutItemType.TotalRowSeparator:
			case LayoutItemType.ColumnSetHeader:
			case LayoutItemType.EmptyHeader:
			case LayoutItemType.TableHeader:
				return this.e();
			case LayoutItemType.CardCaption:
				return this.o();
			case LayoutItemType.CardExpandBox:
				return this.n();
			case LayoutItemType.FilterRowCell:
				if (A_1.a != null)
				{
					if (A_1.a.ColumnType == ColumnType.CheckBox)
					{
						if (((A_1.a.EditType == EditType.CheckBox && A_1.a.FilterEditType == FilterEditType.SameAsEditType) || A_1.a.FilterEditType == FilterEditType.CheckBox) && !JNSDI.a(A_1.a()))
						{
							return this.l();
						}
					}
					else if (A_1.a.MultipleValues)
					{
						return this.s();
					}
				}
				return this.b();
			case LayoutItemType.CardSelector:
				return this.l();
			case LayoutItemType.GroupByBoxBackground:
				return this.u();
			case LayoutItemType.CellColumnButton:
			case LayoutItemType.CellDropDownButton:
			case LayoutItemType.FilterClearButton:
			case LayoutItemType.FilterRowDropDown:
			case LayoutItemType.FreeButton:
				return this.p();
			case LayoutItemType.CellUpButton:
			case LayoutItemType.CellDownButton:
			case LayoutItemType.CellUpDownBackground:
				return this.t();
			case LayoutItemType.GroupHeaderCell:
				return this.r();
			case LayoutItemType.RowSelector:
				return this.k();
			}
			return null;
		}

		// Token: 0x060005A2 RID: 1442 RVA: 0x0002AC58 File Offset: 0x00028E58
		private JNSAC a()
		{
			if (this.a[1] == null)
			{
				JNSAI jnsai = new JNSAI(this.a, this.h());
				this.a[1] = jnsai;
			}
			return this.a[1];
		}

		// Token: 0x060005A3 RID: 1443 RVA: 0x0002AC94 File Offset: 0x00028E94
		private JNSAC b()
		{
			if (this.a[0] == null)
			{
				JNSAC jnsac = new JNSAC(this.a, this.i());
				this.a[0] = jnsac;
			}
			return this.a[0];
		}

		// Token: 0x060005A4 RID: 1444 RVA: 0x0002ACD0 File Offset: 0x00028ED0
		private JNSAC c()
		{
			if (this.a[2] == null)
			{
				JNSAK jnsak = new JNSAK(this.a, this.c());
				jnsak.a = this.a;
				this.a[2] = jnsak;
			}
			return this.a[2];
		}

		// Token: 0x060005A5 RID: 1445 RVA: 0x0002AD18 File Offset: 0x00028F18
		private JNSAC d()
		{
			if (this.a[3] == null)
			{
				JNSAJ jnsaj = new JNSAJ(this.a, this.c());
				jnsaj.a = this.a;
				this.a[3] = jnsaj;
			}
			return this.a[3];
		}

		// Token: 0x060005A6 RID: 1446 RVA: 0x0002AD60 File Offset: 0x00028F60
		private JNSAC b(JNSN A_1)
		{
			JNSAL jnsal = (JNSAL)this.a[4];
			if (jnsal == null)
			{
				jnsal = new JNSAL(this.a, this.c());
				jnsal.a = this.a;
				this.a[4] = jnsal;
			}
			if (jnsal.a != A_1.a())
			{
				if (A_1.a() != null)
				{
					jnsal.a = A_1.a().a(((JNSAB)this.a).IsPrinting());
					if (this.a.a is GridEXPrintDocument)
					{
						jnsal.a = jnsal.a.a((GridEXPrintDocument)this.a.a);
					}
				}
				jnsal.a = A_1.a();
			}
			return jnsal;
		}

		// Token: 0x060005A7 RID: 1447 RVA: 0x0002AE18 File Offset: 0x00029018
		private JNSAC e()
		{
			if (this.a[5] == null)
			{
				JNSAU jnsau = new JNSAU(this.a, this.e());
				jnsau.a = this.a.c();
				this.a[5] = jnsau;
			}
			return this.a[5];
		}

		// Token: 0x060005A8 RID: 1448 RVA: 0x0002AE64 File Offset: 0x00029064
		private JNSAC f()
		{
			if (this.a[6] == null)
			{
				JNSAV jnsav = new JNSAV(this.a, this.e());
				jnsav.a = this.a.c();
				this.a[6] = jnsav;
			}
			return this.a[6];
		}

		// Token: 0x060005A9 RID: 1449 RVA: 0x0002AEB0 File Offset: 0x000290B0
		private JNSAC g()
		{
			if (this.a[22] == null)
			{
				JNSAX jnsax = new JNSAX(this.a, this.e());
				jnsax.a = this.a.c();
				this.a[22] = jnsax;
			}
			return this.a[22];
		}

		// Token: 0x060005AA RID: 1450 RVA: 0x0002AF00 File Offset: 0x00029100
		private JNSAC h()
		{
			if (this.a[7] == null)
			{
				JNSAY jnsay = new JNSAY(this.a, this.e());
				jnsay.a = this.a.c();
				this.a[7] = jnsay;
			}
			return this.a[7];
		}

		// Token: 0x060005AB RID: 1451 RVA: 0x0002AF4C File Offset: 0x0002914C
		private JNSAC i()
		{
			if (this.a[9] == null)
			{
				JNSAS jnsas = new JNSAS(this.a, this.i(), this.a, this.a);
				this.a[9] = jnsas;
			}
			return this.a[9];
		}

		// Token: 0x060005AC RID: 1452 RVA: 0x0002AF98 File Offset: 0x00029198
		private JNSAC j()
		{
			if (this.a[8] == null)
			{
				JNSAT jnsat = new JNSAT(this.a, this.b(), this.a, this.a);
				this.a[8] = jnsat;
			}
			return this.a[8];
		}

		// Token: 0x060005AD RID: 1453 RVA: 0x0002AFE0 File Offset: 0x000291E0
		private JNSAC k()
		{
			if (this.a[21] == null)
			{
				JNSAG jnsag = new JNSAG(this.a, this.g());
				this.a[21] = jnsag;
			}
			return this.a[21];
		}

		// Token: 0x060005AE RID: 1454 RVA: 0x0002B020 File Offset: 0x00029220
		private JNSAC l()
		{
			if (this.a[10] == null)
			{
				JNSAH jnsah = new JNSAH(this.a, this.g());
				jnsah.a(this.a);
				this.a[10] = jnsah;
			}
			return this.a[10];
		}

		// Token: 0x060005AF RID: 1455 RVA: 0x0002B06C File Offset: 0x0002926C
		private JNSAC m()
		{
			if (this.a[11] == null)
			{
				JNSAW jnsaw = new JNSAW(this.a, this.e(), this.g());
				jnsaw.a = this.a.c();
				this.a[11] = jnsaw;
			}
			return this.a[11];
		}

		// Token: 0x060005B0 RID: 1456 RVA: 0x0002B0C0 File Offset: 0x000292C0
		private JNSAC n()
		{
			if (this.a[12] == null)
			{
				JNSAR jnsar = new JNSAR(this.a, this.f());
				this.a[12] = jnsar;
			}
			return this.a[12];
		}

		// Token: 0x060005B1 RID: 1457 RVA: 0x0002B100 File Offset: 0x00029300
		private JNSAC o()
		{
			if (this.a[13] == null)
			{
				JNSAQ jnsaq = new JNSAQ(this.a, this.f());
				this.a[13] = jnsaq;
			}
			return this.a[13];
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x0002B140 File Offset: 0x00029340
		internal JNSAC p()
		{
			if (this.a[14] == null)
			{
				JNSAO jnsao = new JNSAO(this.a, this.d());
				if (this.b != null)
				{
					jnsao.a = this.b;
				}
				else
				{
					jnsao.a = this.a;
				}
				this.a[14] = jnsao;
			}
			return this.a[14];
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x0002B1A0 File Offset: 0x000293A0
		private JNSAC q()
		{
			if (this.a[18] == null)
			{
				JNSAE jnsae = new JNSAE(this.a, this.i());
				this.a[18] = jnsae;
			}
			return this.a[18];
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x0002B1E0 File Offset: 0x000293E0
		private JNSAC r()
		{
			if (this.a[20] == null)
			{
				JNSAM jnsam = new JNSAM(this.a, this.i());
				this.a[20] = jnsam;
			}
			return this.a[20];
		}

		// Token: 0x060005B5 RID: 1461 RVA: 0x0002B220 File Offset: 0x00029420
		private JNSAC s()
		{
			if (this.a[19] == null)
			{
				JNSAD jnsad = new JNSAD(this.a, this.i());
				this.a[19] = jnsad;
			}
			return this.a[19];
		}

		// Token: 0x060005B6 RID: 1462 RVA: 0x0002B260 File Offset: 0x00029460
		private JNSAC t()
		{
			if (this.a[17] == null)
			{
				JNSAP jnsap = new JNSAP(this.a, this.d());
				if (this.b != null)
				{
					jnsap.a = this.b;
				}
				else
				{
					jnsap.a = this.a;
				}
				this.a[17] = jnsap;
			}
			return this.a[17];
		}

		// Token: 0x060005B7 RID: 1463 RVA: 0x0002B2C0 File Offset: 0x000294C0
		private JNSAC u()
		{
			if (this.a[15] == null)
			{
				JNSAN jnsan = new JNSAN(this.a, this.h());
				this.a[15] = jnsan;
			}
			return this.a[15];
		}

		// Token: 0x060005B8 RID: 1464 RVA: 0x0002B300 File Offset: 0x00029500
		private JNSAC v()
		{
			if (this.a[16] == null)
			{
				JNSAF jnsaf = new JNSAF(this.a, this.i());
				this.a[16] = jnsaf;
			}
			return this.a[16];
		}

		// Token: 0x040001A0 RID: 416
		private const int _Deleted;

		// Token: 0x040001A1 RID: 417
		private const int $FD$11B;

		// Token: 0x040001A2 RID: 418
		private const int $FD$11C;

		// Token: 0x040001A3 RID: 419
		private const int $FD$11D;

		// Token: 0x040001A4 RID: 420
		private const int $FD$11E;

		// Token: 0x040001A5 RID: 421
		private const int $FD$11F;

		// Token: 0x040001A6 RID: 422
		private const int $FD$120;

		// Token: 0x040001A7 RID: 423
		private const int $FD$121;

		// Token: 0x040001A8 RID: 424
		private const int $FD$122;

		// Token: 0x040001A9 RID: 425
		private const int $FD$123;

		// Token: 0x040001AA RID: 426
		private const int $FD$124;

		// Token: 0x040001AB RID: 427
		private const int $FD$125;

		// Token: 0x040001AC RID: 428
		private const int $FD$126;

		// Token: 0x040001AD RID: 429
		private const int $FD$127;

		// Token: 0x040001AE RID: 430
		private const int $FD$128;

		// Token: 0x040001AF RID: 431
		private const int $FD$129;

		// Token: 0x040001B0 RID: 432
		private const int $FD$12A;

		// Token: 0x040001B1 RID: 433
		private const int $FD$12B;

		// Token: 0x040001B2 RID: 434
		private const int $FD$12C;

		// Token: 0x040001B3 RID: 435
		private const int $FD$12D;

		// Token: 0x040001B4 RID: 436
		private const int $FD$12E;

		// Token: 0x040001B5 RID: 437
		private const int $FD$12F;

		// Token: 0x040001B6 RID: 438
		private const int $FD$130;

		// Token: 0x040001B7 RID: 439
		private const int $FD$131;

		// Token: 0x040001B8 RID: 440
		private JNSDD a;

		// Token: 0x040001B9 RID: 441
		private JNSDD b;

		// Token: 0x040001BA RID: 442
		private JNSDD c;

		// Token: 0x040001BB RID: 443
		private JNSDD d;

		// Token: 0x040001BC RID: 444
		private JNSDD e;

		// Token: 0x040001BD RID: 445
		private JNSDD f;

		// Token: 0x040001BE RID: 446
		private JNSDD g;

		// Token: 0x040001BF RID: 447
		private JNSDD h;

		// Token: 0x040001C0 RID: 448
		private JNSDD i;

		// Token: 0x040001C1 RID: 449
		private JNSAC[] a;

		// Token: 0x040001C2 RID: 450
		private ControlStyle a;

		// Token: 0x040001C3 RID: 451
		private JNSAZ a;

		// Token: 0x040001C4 RID: 452
		internal Rectangle a;

		// Token: 0x040001C5 RID: 453
		internal TextAlignment a;

		// Token: 0x040001C6 RID: 454
		internal ControlStyle b;

		// Token: 0x040001C7 RID: 455
		internal Color a;

		// Token: 0x040001C8 RID: 456
		internal bool a;
	}
}
