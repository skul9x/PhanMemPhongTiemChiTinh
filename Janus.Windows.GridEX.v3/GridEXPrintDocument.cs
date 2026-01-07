using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using Janus.Data;
using Janus.Windows.GridEX.Data;
using Janus.Windows.GridEX.Internal;

namespace Janus.Windows.GridEX
{
	// Token: 0x02000084 RID: 132
	public class GridEXPrintDocument : PrintDocument, JNSB
	{
		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x060011BE RID: 4542 RVA: 0x000704AA File Offset: 0x0006E6AA
		// (set) Token: 0x060011BF RID: 4543 RVA: 0x000704B2 File Offset: 0x0006E6B2
		[DefaultValue(null)]
		[Description("The GridEX control that contains the data this instance will print.")]
		public GridEX GridEX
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

		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x060011C0 RID: 4544 RVA: 0x000704BB File Offset: 0x0006E6BB
		// (set) Token: 0x060011C1 RID: 4545 RVA: 0x000704C3 File Offset: 0x0006E6C3
		[Description("Determines whether the background of cells should be printed.")]
		[DefaultValue(true)]
		public bool PrintCellBackground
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

		// Token: 0x170003A6 RID: 934
		// (get) Token: 0x060011C2 RID: 4546 RVA: 0x000704CC File Offset: 0x0006E6CC
		// (set) Token: 0x060011C3 RID: 4547 RVA: 0x000704D4 File Offset: 0x0006E6D4
		[Description("Determines whether column headers should be printed on any page or only in the first page.")]
		[DefaultValue(true)]
		public bool RepeatHeaders
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
			}
		}

		// Token: 0x170003A7 RID: 935
		// (get) Token: 0x060011C4 RID: 4548 RVA: 0x000704DD File Offset: 0x0006E6DD
		// (set) Token: 0x060011C5 RID: 4549 RVA: 0x000704E5 File Offset: 0x0006E6E5
		[Description("Determines whether the background image of the control should be printed.")]
		[DefaultValue(false)]
		public bool PrintBackgroundImage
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

		// Token: 0x170003A8 RID: 936
		// (get) Token: 0x060011C6 RID: 4550 RVA: 0x000704EE File Offset: 0x0006E6EE
		// (set) Token: 0x060011C7 RID: 4551 RVA: 0x000704F6 File Offset: 0x0006E6F6
		[Description("Determines whether the GridEX control should print its hierarchical structure or as a single table.")]
		[DefaultValue(false)]
		public bool PrintHierarchical
		{
			get
			{
				return this.d;
			}
			set
			{
				this.d = value;
			}
		}

		// Token: 0x170003A9 RID: 937
		// (get) Token: 0x060011C8 RID: 4552 RVA: 0x000704FF File Offset: 0x0006E6FF
		// (set) Token: 0x060011C9 RID: 4553 RVA: 0x00070507 File Offset: 0x0006E707
		[DefaultValue(true)]
		[Description("Determines whether collapsed rows should be printed.")]
		public bool PrintCollapsedRows
		{
			get
			{
				return this.e;
			}
			set
			{
				this.e = value;
			}
		}

		// Token: 0x170003AA RID: 938
		// (get) Token: 0x060011CA RID: 4554 RVA: 0x00070510 File Offset: 0x0006E710
		// (set) Token: 0x060011CB RID: 4555 RVA: 0x00070518 File Offset: 0x0006E718
		[Description("Determines how columns sholud be sized to fit in a page.")]
		[DefaultValue(FitColumnsMode.NoFit)]
		public FitColumnsMode FitColumns
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(FitColumnsMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				this.a = value;
			}
		}

		// Token: 0x170003AB RID: 939
		// (get) Token: 0x060011CC RID: 4556 RVA: 0x0007053E File Offset: 0x0006E73E
		// (set) Token: 0x060011CD RID: 4557 RVA: 0x00070546 File Offset: 0x0006E746
		[Description("Specifies the number of card columns to print in a page.")]
		[DefaultValue(2)]
		public int CardColumnsPerPage
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value < 1)
				{
					throw new ArgumentOutOfRangeException();
				}
				this.a = value;
			}
		}

		// Token: 0x170003AC RID: 940
		// (get) Token: 0x060011CE RID: 4558 RVA: 0x00070559 File Offset: 0x0006E759
		// (set) Token: 0x060011CF RID: 4559 RVA: 0x00070561 File Offset: 0x0006E761
		[DefaultValue(true)]
		[Description("Determines whether the last column in a page should be expanded to fit the page client area.")]
		public bool ExpandFarColumn
		{
			get
			{
				return this.f;
			}
			set
			{
				this.f = value;
			}
		}

		// Token: 0x060011D0 RID: 4560 RVA: 0x0007056A File Offset: 0x0006E76A
		private void a()
		{
			this.a = new ControlStyle(this);
			this.a.a(VisualStyle.Standard);
			this.a.b(this.a.a.a());
		}

		// Token: 0x060011D1 RID: 4561 RVA: 0x000705A0 File Offset: 0x0006E7A0
		protected override void OnBeginPrint(PrintEventArgs e)
		{
			base.OnBeginPrint(e);
			this.b = 0;
			if (this.a == null || e.Cancel)
			{
				e.Cancel = true;
				return;
			}
			this.a();
			this.a = this.a.a(this);
			if (this.a.Count == 0 && this.a.View != View.TableView && this.a.RootTable != null)
			{
				e.Cancel = true;
				return;
			}
			e.Cancel = false;
			this.d = 0;
			this.e = 0;
		}

		// Token: 0x060011D2 RID: 4562 RVA: 0x00070630 File Offset: 0x0006E830
		public void PrepareDocument()
		{
			if (this.a == null)
			{
				return;
			}
			Graphics graphics = base.PrinterSettings.CreateMeasurementGraphics();
			PrintEventArgs printEventArgs = new PrintEventArgs();
			base.OnBeginPrint(printEventArgs);
			if (printEventArgs.Cancel)
			{
				return;
			}
			this.a = this.a.a(this);
			this.a(graphics);
			base.PrinterSettings.FromPage = 1;
			base.PrinterSettings.ToPage = this.c;
			GridEXTableCollection tables = this.GridEX.Tables;
			foreach (object obj in tables)
			{
				GridEXTable gridEXTable = (GridEXTable)obj;
				gridEXTable.a = null;
			}
			this.a = 1f;
			graphics.Dispose();
			base.OnEndPrint(printEventArgs);
		}

		// Token: 0x060011D3 RID: 4563 RVA: 0x00070710 File Offset: 0x0006E910
		private Rectangle b()
		{
			QueryPageSettingsEventArgs queryPageSettingsEventArgs = new QueryPageSettingsEventArgs(base.DefaultPageSettings);
			this.OnQueryPageSettings(queryPageSettingsEventArgs);
			Rectangle bounds = queryPageSettingsEventArgs.PageSettings.Bounds;
			Margins margins = queryPageSettingsEventArgs.PageSettings.Margins;
			Rectangle result = new Rectangle(bounds.Left + margins.Left, bounds.Top + margins.Top, bounds.Width, bounds.Height);
			result.Width -= margins.Left + margins.Right;
			result.Height -= margins.Top + margins.Bottom;
			return result;
		}

		// Token: 0x060011D4 RID: 4564 RVA: 0x000707B0 File Offset: 0x0006E9B0
		private void a(Graphics A_1)
		{
			try
			{
				this.d = 0;
				this.e = 0;
				this.c = 0;
				this.a = this.b();
				if (this.a.View == View.TableView)
				{
					this.a(A_1, this.a);
				}
				else
				{
					this.b(A_1, this.a);
				}
				base.PrinterSettings.MinimumPage = 1;
				base.PrinterSettings.MaximumPage = this.c;
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString());
			}
		}

		// Token: 0x060011D5 RID: 4565 RVA: 0x00070848 File Offset: 0x0006EA48
		private void a(Graphics A_1, Rectangle A_2)
		{
			if (this.a == FitColumnsMode.Zooming)
			{
				int num = 0;
				foreach (object obj in this.a)
				{
					JanusRow janusRow = (JanusRow)obj;
					GridEXTable gridEXTable = (GridEXTable)janusRow.Table;
					gridEXTable.a(this, A_2);
					if (gridEXTable.a.a[0].b() > num)
					{
						num = gridEXTable.a.a[0].b();
					}
				}
				if (num > A_2.Width)
				{
					this.a = (float)A_2.Width / (float)num;
				}
				else
				{
					this.a = 1f;
				}
				if ((double)this.a < 0.1)
				{
					this.a = 1f;
				}
			}
			if (this.a != 1f)
			{
				A_1.PageScale = this.a;
			}
			this.c = 1;
			while (this.d(A_1, A_2))
			{
				this.c++;
			}
		}

		// Token: 0x060011D6 RID: 4566 RVA: 0x00070968 File Offset: 0x0006EB68
		private void b(Graphics A_1, Rectangle A_2)
		{
			this.c = 1;
			while (this.c(A_1, A_2))
			{
				this.c++;
			}
		}

		// Token: 0x170003AD RID: 941
		// (get) Token: 0x060011D7 RID: 4567 RVA: 0x0007098B File Offset: 0x0006EB8B
		[Browsable(false)]
		public int TotalPages
		{
			get
			{
				return this.c;
			}
		}

		// Token: 0x170003AE RID: 942
		// (get) Token: 0x060011D8 RID: 4568 RVA: 0x00070993 File Offset: 0x0006EB93
		[Browsable(false)]
		public int Page
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x060011D9 RID: 4569 RVA: 0x0007099C File Offset: 0x0006EB9C
		private bool c(Graphics A_1, Rectangle A_2)
		{
			JNSEC jnsec = this.f(A_1, A_2);
			this.a.w();
			jnsec.a.a();
			return this.e < this.a.Count;
		}

		// Token: 0x060011DA RID: 4570 RVA: 0x000709E4 File Offset: 0x0006EBE4
		private bool d(Graphics A_1, Rectangle A_2)
		{
			A_2 = this.b();
			if (this.a == null)
			{
				this.e(A_1, A_2);
			}
			this.d++;
			bool result;
			if (this.d >= this.a.a())
			{
				result = (this.e < this.a.Count);
				this.d = 0;
				this.a.a.a();
				this.a = null;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x060011DB RID: 4571 RVA: 0x00070A68 File Offset: 0x0006EC68
		protected override void OnEndPrint(PrintEventArgs e)
		{
			try
			{
				base.OnEndPrint(e);
				GridEXTableCollection tables = this.GridEX.Tables;
				foreach (object obj in tables)
				{
					GridEXTable gridEXTable = (GridEXTable)obj;
					gridEXTable.a = null;
				}
				this.a = 1f;
				this.c = 0;
				if (this.a != null)
				{
					this.a.a.a();
					this.a = null;
				}
				this.a.a().c();
				this.a.a = null;
				this.a = null;
			}
			catch
			{
			}
		}

		// Token: 0x060011DC RID: 4572 RVA: 0x00070B34 File Offset: 0x0006ED34
		private void c()
		{
			base.DocumentName = global::a.a("ᒰᓛᓒᓍᒮᓁᒉᒭᓘᓌᓞᓖᓎᓗᓝ");
		}

		// Token: 0x060011DD RID: 4573 RVA: 0x00070B48 File Offset: 0x0006ED48
		protected override void OnPrintPage(PrintPageEventArgs e)
		{
			try
			{
				if (this.b == 0)
				{
					this.a(e.Graphics);
					this.d = 0;
					this.e = 0;
				}
				this.a.a = this;
				this.a = this.b();
				if (this.a.View == View.TableView)
				{
					this.a(e);
				}
				else
				{
					this.b(e);
				}
				e.Graphics.PageScale = 1f;
				this.c(e);
				this.a.a = null;
			}
			catch
			{
			}
		}

		// Token: 0x060011DE RID: 4574 RVA: 0x00070BE4 File Offset: 0x0006EDE4
		private void a(PrintPageEventArgs A_1)
		{
			this.b++;
			if (this.a(this.b))
			{
				base.OnPrintPage(A_1);
			}
			if (this.c && this.a.BackgroundImage != null)
			{
				this.a.a(A_1.Graphics, A_1.MarginBounds, A_1.MarginBounds, false, false);
			}
			if (this.a != 1f)
			{
				A_1.Graphics.PageScale = this.a;
			}
			if (this.a == null)
			{
				this.e(A_1.Graphics, A_1.MarginBounds);
			}
			if (this.a(this.b))
			{
				this.GridEX.a(this.a.a, A_1.Graphics);
				foreach (object obj in this.a.a)
				{
					JNSM a_ = (JNSM)obj;
					this.a(A_1.Graphics, a_, this.d);
				}
			}
			this.d++;
			if (this.d >= this.a.a())
			{
				if (this.e < this.a.Count)
				{
					A_1.HasMorePages = true;
				}
				else
				{
					A_1.HasMorePages = false;
				}
				this.d = 0;
				this.a.a.a();
				this.a = null;
			}
			else
			{
				A_1.HasMorePages = true;
			}
			if (!this.a(this.b) && A_1.HasMorePages)
			{
				this.a(A_1);
			}
			if (base.PrinterSettings.PrintRange == PrintRange.SomePages && this.b == base.PrinterSettings.ToPage)
			{
				A_1.HasMorePages = false;
			}
		}

		// Token: 0x060011DF RID: 4575 RVA: 0x00070DB8 File Offset: 0x0006EFB8
		private bool a(int A_1)
		{
			return base.PrinterSettings.PrintRange != PrintRange.SomePages || (A_1 >= base.PrinterSettings.FromPage && A_1 <= base.PrinterSettings.ToPage);
		}

		// Token: 0x060011E0 RID: 4576 RVA: 0x00070DEC File Offset: 0x0006EFEC
		private GridEXFormatStyle a(GridEXTable A_1)
		{
			GridEXFormatStyle gridEXFormatStyle = new GridEXFormatStyle(null, PredefinedStyle.RowFormatStyle);
			gridEXFormatStyle = gridEXFormatStyle.a(this.a.DefaultAlphaLevel, this.a.bq(), this.a.br(), this.a.BlendColor);
			gridEXFormatStyle = gridEXFormatStyle.a(this.a.RowFormatStyle, false, false);
			if (A_1 != null && A_1.RowFormatStyle != null)
			{
				gridEXFormatStyle = gridEXFormatStyle.a(A_1.RowFormatStyle);
			}
			gridEXFormatStyle.a(this.a);
			return gridEXFormatStyle;
		}

		// Token: 0x060011E1 RID: 4577 RVA: 0x00070E70 File Offset: 0x0006F070
		internal GridEXFormatStyle b(int A_1)
		{
			GridEXFormatStyle gridEXFormatStyle = this.a(this.a.RootTable, A_1);
			return gridEXFormatStyle.a(this.a.CardColumnHeaderFormatStyle);
		}

		// Token: 0x060011E2 RID: 4578 RVA: 0x00070EA4 File Offset: 0x0006F0A4
		private GridEXFormatStyle a(GridEXTable A_1, int A_2)
		{
			GridEXFormatStyle gridEXFormatStyle = this.a(A_1);
			if (!this.a.AlternatingColors || A_2 % 2 == 0)
			{
				return gridEXFormatStyle;
			}
			gridEXFormatStyle = gridEXFormatStyle.a(new GridEXFormatStyle(null, PredefinedStyle.AlternatingRowFormatStyle));
			gridEXFormatStyle = gridEXFormatStyle.a(this.a.AlternatingRowFormatStyle, false, false);
			if (A_1 != null && A_1.AlternatingRowFormatStyle != null)
			{
				gridEXFormatStyle = gridEXFormatStyle.a(A_1.AlternatingRowFormatStyle);
			}
			gridEXFormatStyle.a(this.a);
			return gridEXFormatStyle;
		}

		// Token: 0x060011E3 RID: 4579 RVA: 0x00070F14 File Offset: 0x0006F114
		private GridEXFormatStyle b(GridEXTable A_1)
		{
			GridEXFormatStyle gridEXFormatStyle = this.GridEX.f(A_1);
			gridEXFormatStyle.a(this.a);
			return gridEXFormatStyle;
		}

		// Token: 0x060011E4 RID: 4580 RVA: 0x00070F3C File Offset: 0x0006F13C
		private GridEXFormatStyle c(GridEXTable A_1)
		{
			GridEXFormatStyle gridEXFormatStyle = new GridEXFormatStyle(null, PredefinedStyle.GroupRowFormatStyle);
			gridEXFormatStyle = gridEXFormatStyle.a(this.a.DefaultAlphaLevel, this.a.bq(), this.a.br(), this.a.BlendColor);
			gridEXFormatStyle = gridEXFormatStyle.a(this.a.GroupRowFormatStyle, false, false);
			if (A_1 != null && A_1.GroupRowFormatStyle != null)
			{
				gridEXFormatStyle = gridEXFormatStyle.a(A_1.GroupRowFormatStyle);
			}
			gridEXFormatStyle.a(this.a);
			return gridEXFormatStyle;
		}

		// Token: 0x060011E5 RID: 4581 RVA: 0x00070FC0 File Offset: 0x0006F1C0
		private GridEXFormatStyle d(GridEXTable A_1)
		{
			GridEXFormatStyle gridEXFormatStyle = this.c(A_1);
			gridEXFormatStyle = gridEXFormatStyle.a(this.a.GroupTotalRowFormatStyle, false, false);
			if (A_1 != null && A_1.GroupTotalRowFormatStyle != null)
			{
				gridEXFormatStyle = gridEXFormatStyle.a(A_1.GroupTotalRowFormatStyle, false, false);
			}
			gridEXFormatStyle.a(this.a);
			return gridEXFormatStyle;
		}

		// Token: 0x060011E6 RID: 4582 RVA: 0x00071010 File Offset: 0x0006F210
		internal GridEXFormatStyle e(GridEXTable A_1)
		{
			GridEXFormatStyle gridEXFormatStyle = new GridEXFormatStyle(null, PredefinedStyle.HeaderFormatStyle);
			gridEXFormatStyle = gridEXFormatStyle.a(this.a.DefaultAlphaLevel, this.a.bq(), this.GridEX.br(), this.a.BlendColor);
			gridEXFormatStyle = gridEXFormatStyle.a(this.a.HeaderFormatStyle, false, false);
			if (A_1 != null && !A_1.HeaderFormatStyle.b())
			{
				gridEXFormatStyle = gridEXFormatStyle.a(A_1.HeaderFormatStyle, false, false);
			}
			gridEXFormatStyle.a(this.a);
			return gridEXFormatStyle;
		}

		// Token: 0x060011E7 RID: 4583 RVA: 0x00071098 File Offset: 0x0006F298
		internal GridEXFormatStyle d()
		{
			GridEXFormatStyle gridEXFormatStyle = new GridEXFormatStyle(null, PredefinedStyle.CardCaptionFormatStyle);
			gridEXFormatStyle = gridEXFormatStyle.a(this.a.DefaultAlphaLevel, this.a.bq(), this.GridEX.br(), this.a.BlendColor);
			gridEXFormatStyle = gridEXFormatStyle.a(this.a.CardCaptionFormatStyle, false, false);
			gridEXFormatStyle.a(this.a);
			return gridEXFormatStyle;
		}

		// Token: 0x060011E8 RID: 4584 RVA: 0x00071104 File Offset: 0x0006F304
		private void a(Graphics A_1, JNSM A_2, int A_3)
		{
			switch (A_2.a)
			{
			case LayoutRowType.ColumnHeader:
				this.d(A_1, A_2, A_3);
				return;
			case LayoutRowType.DataRow:
				this.f(A_1, A_2, A_3);
				return;
			case LayoutRowType.NewRow:
			case LayoutRowType.FilterRow:
				break;
			case LayoutRowType.GroupHeaderRow:
				this.e(A_1, A_2, A_3);
				return;
			case LayoutRowType.GroupTotalRow:
				this.c(A_1, A_2, A_3);
				return;
			case LayoutRowType.TotalRow:
				this.b(A_1, A_2, A_3);
				return;
			case LayoutRowType.Space:
			{
				GridEXFormatStyle gridEXFormatStyle = this.a(A_2.Table);
				foreach (object obj in A_2.a)
				{
					JNSN jnsn = (JNSN)obj;
					if (jnsn.a == A_3)
					{
						this.GridEX.a(A_1, this, jnsn, gridEXFormatStyle, jnsn.a());
					}
				}
				gridEXFormatStyle.d();
				break;
			}
			default:
				return;
			}
		}

		// Token: 0x060011E9 RID: 4585 RVA: 0x000711EC File Offset: 0x0006F3EC
		private void b(Graphics A_1, JNSM A_2, int A_3)
		{
			GridEXFormatStyle gridEXFormatStyle = this.b(A_2.Table);
			GridEXFormatStyle gridEXFormatStyle2 = gridEXFormatStyle.a(A_2.a.RowStyle);
			foreach (object obj in A_2.a)
			{
				JNSN jnsn = (JNSN)obj;
				if (jnsn.a == A_3)
				{
					GridEXFormatStyle gridEXFormatStyle3;
					if (jnsn.a != null)
					{
						gridEXFormatStyle3 = gridEXFormatStyle2.a(A_2.a.Cells[jnsn.a.Index].FormatStyle);
					}
					else
					{
						gridEXFormatStyle3 = gridEXFormatStyle2;
					}
					this.GridEX.a(A_1, this, jnsn, gridEXFormatStyle3, jnsn.a());
					if (jnsn.a != null && gridEXFormatStyle3 != gridEXFormatStyle2)
					{
						gridEXFormatStyle3.d();
					}
				}
				gridEXFormatStyle2.d();
				gridEXFormatStyle.d();
			}
		}

		// Token: 0x060011EA RID: 4586 RVA: 0x000712D8 File Offset: 0x0006F4D8
		private void c(Graphics A_1, JNSM A_2, int A_3)
		{
			GridEXFormatStyle gridEXFormatStyle;
			if (this.GridEX.GroupRowVisualStyle == GroupRowVisualStyle.UseRowStyle)
			{
				gridEXFormatStyle = this.a(A_2.a, A_2.a());
			}
			else
			{
				gridEXFormatStyle = this.d(A_2.Table);
			}
			GridEXFormatStyle gridEXFormatStyle2 = gridEXFormatStyle.a(A_2.a.Group.a());
			GridEXFormatStyle gridEXFormatStyle3 = gridEXFormatStyle2.a(A_2.a.RowStyle);
			foreach (object obj in A_2.a)
			{
				JNSN jnsn = (JNSN)obj;
				if (jnsn.a == A_3)
				{
					GridEXFormatStyle gridEXFormatStyle4;
					if (jnsn.a != null)
					{
						gridEXFormatStyle4 = gridEXFormatStyle3.a(A_2.a.Cells[jnsn.a.Index].FormatStyle);
					}
					else
					{
						gridEXFormatStyle4 = gridEXFormatStyle3;
					}
					this.a.a(A_1, this, jnsn, gridEXFormatStyle4, jnsn.a());
					if (jnsn.a != null && gridEXFormatStyle4 != gridEXFormatStyle3)
					{
						gridEXFormatStyle4.d();
					}
				}
				gridEXFormatStyle3.d();
				gridEXFormatStyle2.d();
				gridEXFormatStyle.d();
			}
		}

		// Token: 0x060011EB RID: 4587 RVA: 0x0007140C File Offset: 0x0006F60C
		internal GridEXFormatStyle a(JNSN A_1, bool A_2)
		{
			GridEXFormatStyle gridEXFormatStyle = this.c(A_1.a.Table);
			GridEXRow gridEXRow = this.a.g(A_1.a());
			gridEXFormatStyle = gridEXFormatStyle.a(A_1.a.a());
			if (gridEXRow != null)
			{
				gridEXFormatStyle = gridEXFormatStyle.a(gridEXRow.RowStyle);
				gridEXFormatStyle = gridEXFormatStyle.a(gridEXRow.a());
			}
			return gridEXFormatStyle;
		}

		// Token: 0x060011EC RID: 4588 RVA: 0x00071470 File Offset: 0x0006F670
		private void d(Graphics A_1, JNSM A_2, int A_3)
		{
			GridEXFormatStyle gridEXFormatStyle = this.e(A_2.Table);
			foreach (object obj in A_2.a)
			{
				JNSN jnsn = (JNSN)obj;
				if (jnsn.a == A_3)
				{
					Rectangle a_ = jnsn.a();
					GridEXFormatStyle gridEXFormatStyle2;
					if (jnsn.a != null)
					{
						gridEXFormatStyle2 = gridEXFormatStyle.a(jnsn.a.HeaderStyle);
					}
					else if (jnsn.a != null)
					{
						gridEXFormatStyle2 = gridEXFormatStyle.a(jnsn.a.HeaderStyle);
					}
					else
					{
						gridEXFormatStyle2 = gridEXFormatStyle;
					}
					this.a.a(A_1, this, jnsn, gridEXFormatStyle2, a_);
					if (gridEXFormatStyle2 != gridEXFormatStyle)
					{
						gridEXFormatStyle2.d();
					}
				}
			}
		}

		// Token: 0x060011ED RID: 4589 RVA: 0x0007153C File Offset: 0x0006F73C
		private void e(Graphics A_1, Rectangle A_2)
		{
			this.a = new JNSEB(A_2, this.a);
			JanusRow janusRow = null;
			if (this.a.Count > 0)
			{
				janusRow = (JanusRow)this.a[this.e];
			}
			JanusRow janusRow2 = null;
			GridEXTable gridEXTable = null;
			if (this.e == 0)
			{
				if (janusRow == null)
				{
					gridEXTable = this.a.RootTable;
				}
				else
				{
					gridEXTable = (GridEXTable)janusRow.Table;
				}
				gridEXTable.a(this, A_2);
				if (gridEXTable.d() || (gridEXTable.CellLayoutMode == CellLayoutMode.UseColumnSets && gridEXTable.b()))
				{
					GridEXFormatStyle gridEXFormatStyle = this.e(gridEXTable);
					JNSM jnsm = gridEXTable.a(A_1, this, null, null, gridEXFormatStyle);
					gridEXFormatStyle.d();
					this.a.a(jnsm, true);
				}
			}
			else
			{
				janusRow2 = (JanusRow)this.a[this.e - 1];
				if (janusRow2.Table != janusRow.Table || this.b)
				{
					gridEXTable = (GridEXTable)janusRow.Table;
					gridEXTable.a(this, A_2);
					if (gridEXTable.d() || (gridEXTable.CellLayoutMode == CellLayoutMode.UseColumnSets && gridEXTable.b()))
					{
						GridEXFormatStyle gridEXFormatStyle = this.e(gridEXTable);
						JNSM jnsm = gridEXTable.a(A_1, this, null, null, gridEXFormatStyle);
						gridEXFormatStyle.d();
						this.a.a(jnsm, true);
					}
				}
			}
			bool flag = true;
			bool a_ = true;
			for (int i = this.e; i < this.a.Count; i++)
			{
				janusRow = (JanusRow)this.a[i];
				GridEXTable gridEXTable2 = (GridEXTable)janusRow.Table;
				gridEXTable2.a(this, A_2);
				JNSM jnsm;
				if (gridEXTable != gridEXTable2)
				{
					if (!flag && this.GridEX.TableSpacing > 0)
					{
						jnsm = gridEXTable2.a(A_1, janusRow, janusRow2, this.GridEX.TableSpacing, this.e);
						foreach (object obj in jnsm.a)
						{
							JNSN jnsn = (JNSN)obj;
							jnsn.a = 0;
						}
						if (!this.a.a(jnsm, false))
						{
							return;
						}
					}
					if ((janusRow2 == null || !(janusRow is JanusTotalRow)) && (gridEXTable2.l() || JNSEE.c(janusRow) || janusRow2 == null) && (gridEXTable2.d() || (gridEXTable2.CellLayoutMode == CellLayoutMode.UseColumnSets && gridEXTable2.b())))
					{
						GridEXFormatStyle gridEXFormatStyle = this.e(gridEXTable2);
						jnsm = gridEXTable2.a(A_1, this, janusRow, janusRow2, gridEXFormatStyle);
						gridEXFormatStyle.d();
						if (!this.a.a(jnsm, false))
						{
							return;
						}
					}
					gridEXTable = gridEXTable2;
				}
				flag = false;
				GridEXRow gridEXRow = this.GridEX.g(janusRow);
				this.GridEX.a(gridEXRow, false);
				switch (gridEXRow.RowType)
				{
				case RowType.GroupHeader:
				{
					GridEXFormatStyle gridEXFormatStyle = this.c(gridEXTable2);
					jnsm = gridEXTable2.e(A_1, this, gridEXRow, janusRow2, gridEXFormatStyle);
					gridEXFormatStyle.d();
					break;
				}
				case RowType.GroupFooter:
				{
					GridEXFormatStyle gridEXFormatStyle = this.d(gridEXTable2);
					jnsm = gridEXTable2.d(A_1, this, gridEXRow, janusRow2, gridEXFormatStyle);
					gridEXFormatStyle.d();
					break;
				}
				case RowType.TotalRow:
				{
					GridEXFormatStyle gridEXFormatStyle = this.b(gridEXTable2);
					if (gridEXTable2.a())
					{
						jnsm = gridEXTable2.c(A_1, this, gridEXRow, null, gridEXFormatStyle);
					}
					else
					{
						jnsm = gridEXTable2.c(A_1, this, gridEXRow, janusRow2, gridEXFormatStyle);
					}
					gridEXFormatStyle.d();
					break;
				}
				default:
				{
					int a_2 = janusRow.ParentRow.PositionOfChild(janusRow);
					GridEXFormatStyle gridEXFormatStyle = this.a(gridEXTable2, a_2);
					jnsm = gridEXTable2.a(A_1, this, gridEXRow, janusRow2, gridEXFormatStyle);
					gridEXFormatStyle.d();
					break;
				}
				}
				jnsm.a = gridEXRow;
				if (!this.a.a(jnsm, a_))
				{
					return;
				}
				this.e = i + 1;
				a_ = false;
				janusRow2 = janusRow;
			}
		}

		// Token: 0x060011EE RID: 4590 RVA: 0x00071914 File Offset: 0x0006FB14
		private void e(Graphics A_1, JNSM A_2, int A_3)
		{
			GridEXFormatStyle gridEXFormatStyle;
			if (this.GridEX.GroupRowVisualStyle == GroupRowVisualStyle.UseRowStyle)
			{
				gridEXFormatStyle = this.a(A_2.a, A_2.a());
			}
			else
			{
				gridEXFormatStyle = this.c(A_2.Table);
			}
			GridEXFormatStyle gridEXFormatStyle2 = gridEXFormatStyle.a(A_2.GridEXRow.Group.a());
			GridEXFormatStyle gridEXFormatStyle3 = gridEXFormatStyle2.a(A_2.a.RowStyle);
			GridEXFormatStyle gridEXFormatStyle4 = gridEXFormatStyle3.a(A_2.a.a());
			foreach (object obj in A_2.a)
			{
				JNSN jnsn = (JNSN)obj;
				if (jnsn.a == A_3)
				{
					if (jnsn.a == LayoutItemType.GroupHeaderCell)
					{
						GridEXGroupHeaderTotal gridEXGroupHeaderTotal = A_2.a.Cells[jnsn.a.Index].c as GridEXGroupHeaderTotal;
						if (gridEXGroupHeaderTotal != null)
						{
							GridEXFormatStyle gridEXFormatStyle5 = gridEXFormatStyle4.a(gridEXGroupHeaderTotal.FormatStyle);
							GridEXFormatStyle gridEXFormatStyle6 = gridEXFormatStyle5.a(A_2.a.Cells[jnsn.a.Index].FormatStyle);
							this.a.a(A_1, this, jnsn, gridEXFormatStyle6, jnsn.a());
							gridEXFormatStyle6.d();
							gridEXFormatStyle5.d();
						}
						else
						{
							GridEXFormatStyle gridEXFormatStyle7 = gridEXFormatStyle4.a(A_2.a.Cells[jnsn.a.Index].FormatStyle);
							this.a.a(A_1, this, jnsn, gridEXFormatStyle7, jnsn.a());
							gridEXFormatStyle7.d();
						}
					}
					else
					{
						this.a.a(A_1, this, jnsn, gridEXFormatStyle4, jnsn.a());
					}
				}
			}
			gridEXFormatStyle4.d();
			gridEXFormatStyle3.d();
			gridEXFormatStyle2.d();
			gridEXFormatStyle.d();
		}

		// Token: 0x060011EF RID: 4591 RVA: 0x00071B0C File Offset: 0x0006FD0C
		private void f(Graphics A_1, JNSM A_2, int A_3)
		{
			GridEXFormatStyle gridEXFormatStyle = this.a(A_2.Table, A_2.a());
			GridEXFormatStyle gridEXFormatStyle2 = gridEXFormatStyle.a(A_2.a.RowStyle);
			GridEXFormatStyle gridEXFormatStyle3 = gridEXFormatStyle2.a(A_2.a.a());
			GridEXFormatStyle gridEXFormatStyle4 = null;
			GridEXFormatStyle gridEXFormatStyle5 = null;
			GridEXFormatStyle gridEXFormatStyle6 = null;
			foreach (object obj in A_2.a)
			{
				JNSN jnsn = (JNSN)obj;
				if (jnsn.a == A_3)
				{
					Rectangle a_ = jnsn.a();
					if (jnsn.a != null && jnsn.a != LayoutItemType.PreviewRow)
					{
						gridEXFormatStyle4 = gridEXFormatStyle3.a(jnsn.a.CellStyle);
						gridEXFormatStyle5 = gridEXFormatStyle4.a(A_2.a.Cells[jnsn.a.Index].a());
						gridEXFormatStyle6 = gridEXFormatStyle5.a(A_2.a.Cells[jnsn.a.Index].FormatStyle);
					}
					else if (jnsn.a == LayoutItemType.PreviewRow)
					{
						gridEXFormatStyle4 = gridEXFormatStyle.a(this.a.PreviewRowFormatStyle);
						if (jnsn.a().PreviewRowFormatStyle != null)
						{
							gridEXFormatStyle6 = gridEXFormatStyle4.a(jnsn.a().PreviewRowFormatStyle);
						}
						gridEXFormatStyle6 = gridEXFormatStyle6.a(A_2.a.b());
					}
					else
					{
						gridEXFormatStyle6 = gridEXFormatStyle3;
					}
					this.a.a(A_1, this, jnsn, gridEXFormatStyle6, a_);
					if (jnsn.a != null && jnsn.a != LayoutItemType.PreviewRow)
					{
						if (gridEXFormatStyle6 != gridEXFormatStyle5)
						{
							gridEXFormatStyle6.d();
						}
						if (gridEXFormatStyle5 != gridEXFormatStyle4)
						{
							gridEXFormatStyle5.d();
						}
						if (gridEXFormatStyle4 != gridEXFormatStyle3)
						{
							gridEXFormatStyle4.d();
						}
					}
					if (gridEXFormatStyle3 != gridEXFormatStyle2)
					{
						gridEXFormatStyle3.d();
					}
					if (gridEXFormatStyle2 != gridEXFormatStyle)
					{
						gridEXFormatStyle2.d();
					}
				}
			}
		}

		// Token: 0x060011F0 RID: 4592 RVA: 0x00071CFC File Offset: 0x0006FEFC
		private void b(PrintPageEventArgs A_1)
		{
			this.b++;
			if (this.a(this.b))
			{
				base.OnPrintPage(A_1);
			}
			if (this.c && this.a.BackgroundImage != null)
			{
				this.a.a(A_1.Graphics, A_1.MarginBounds, A_1.MarginBounds, false, false);
			}
			JNSEC jnsec = this.f(A_1.Graphics, A_1.MarginBounds);
			if (this.a(this.b))
			{
				GridEXFormatStyle a_ = this.d();
				foreach (object obj in jnsec.a)
				{
					JNSBX a_2 = (JNSBX)obj;
					this.a(A_1.Graphics, a_2, a_);
				}
			}
			jnsec.a.a();
			jnsec = null;
			if (this.e < this.a.Count)
			{
				A_1.HasMorePages = true;
			}
			else
			{
				A_1.HasMorePages = false;
			}
			if (!this.a(this.b) && A_1.HasMorePages)
			{
				this.b(A_1);
			}
			if (base.PrinterSettings.PrintRange == PrintRange.SomePages && this.b == base.PrinterSettings.ToPage)
			{
				A_1.HasMorePages = false;
			}
		}

		// Token: 0x060011F1 RID: 4593 RVA: 0x00071E54 File Offset: 0x00070054
		private void a(Graphics A_1, JNSBX A_2, GridEXFormatStyle A_3)
		{
			GridEXFormatStyle gridEXFormatStyle = this.a(A_2.Table, A_2.b());
			GridEXFormatStyle gridEXFormatStyle2 = this.b(A_2.b());
			GridEXFormatStyle gridEXFormatStyle3 = gridEXFormatStyle.a(A_2.GridEXRow.RowStyle);
			GridEXFormatStyle gridEXFormatStyle4 = gridEXFormatStyle3.a(A_2.GridEXRow.a());
			foreach (object obj in A_2.a)
			{
				JNSN jnsn = (JNSN)obj;
				switch (jnsn.a)
				{
				case LayoutItemType.CardCaption:
					this.a.a(A_1, this, jnsn, A_3, jnsn.a());
					break;
				case LayoutItemType.CardHeader:
				{
					GridEXFormatStyle gridEXFormatStyle5 = gridEXFormatStyle2.a(jnsn.a.HeaderStyle);
					this.a.a(A_1, this, jnsn, gridEXFormatStyle5, jnsn.a());
					if (gridEXFormatStyle5 != gridEXFormatStyle2)
					{
						gridEXFormatStyle5.d();
					}
					break;
				}
				case LayoutItemType.CardCell:
					if (jnsn.a != null)
					{
						GridEXFormatStyle gridEXFormatStyle6 = gridEXFormatStyle4.a(jnsn.a.CellStyle);
						GridEXFormatStyle gridEXFormatStyle7 = gridEXFormatStyle6.a(A_2.GridEXRow.Cells[jnsn.a.Index].a());
						GridEXFormatStyle gridEXFormatStyle8 = gridEXFormatStyle7.a(A_2.GridEXRow.Cells[jnsn.a.Index].FormatStyle);
						this.a.a(A_1, this, jnsn, gridEXFormatStyle8, jnsn.a());
						if (gridEXFormatStyle8 != gridEXFormatStyle7)
						{
							gridEXFormatStyle8.d();
						}
						if (gridEXFormatStyle7 != gridEXFormatStyle6)
						{
							gridEXFormatStyle7.d();
						}
						if (gridEXFormatStyle6 != gridEXFormatStyle4)
						{
							gridEXFormatStyle6.d();
						}
					}
					else
					{
						this.a.a(A_1, this, jnsn, gridEXFormatStyle4, jnsn.a());
					}
					break;
				}
			}
			if (gridEXFormatStyle4 != gridEXFormatStyle3)
			{
				gridEXFormatStyle4.d();
				gridEXFormatStyle4 = null;
			}
			if (gridEXFormatStyle3 != gridEXFormatStyle)
			{
				gridEXFormatStyle3.d();
				gridEXFormatStyle3 = null;
			}
			if (this.GridEX.CardBorders)
			{
				Pen pen = new Pen(A_3.BackColor);
				Rectangle rectangle = A_2.a();
				rectangle = this.a.a(this, rectangle);
				A_1.DrawRectangle(pen, rectangle);
				pen.Dispose();
			}
		}

		// Token: 0x060011F2 RID: 4594 RVA: 0x000720AC File Offset: 0x000702AC
		private JNSEC f(Graphics A_1, Rectangle A_2)
		{
			JNSEC jnsec = new JNSEC(this.a, this.a.CardSpacing, A_2, 1f);
			GridEXFormatStyle gridEXFormatStyle = this.a.w();
			int i = this.e;
			while (i < this.a.Count)
			{
				JanusRow janusRow = (JanusRow)this.a[i];
				GridEXRow gridEXRow = this.a.g(janusRow);
				this.a.a(gridEXRow, false);
				int num = janusRow.ParentRow.PositionOfChild(janusRow);
				GridEXFormatStyle gridEXFormatStyle2 = this.a((GridEXTable)janusRow.Table, num);
				GridEXFormatStyle gridEXFormatStyle3 = this.a.h(num);
				JNSBX a_ = this.a.a(A_1, this, gridEXRow, A_2, gridEXFormatStyle, gridEXFormatStyle3, gridEXFormatStyle2);
				gridEXFormatStyle2.d();
				gridEXFormatStyle3.d();
				if (!jnsec.a(a_))
				{
					break;
				}
				i++;
				this.e = i;
			}
			gridEXFormatStyle.d();
			return jnsec;
		}

		// Token: 0x170003AF RID: 943
		// (get) Token: 0x060011F3 RID: 4595 RVA: 0x000721A0 File Offset: 0x000703A0
		// (set) Token: 0x060011F4 RID: 4596 RVA: 0x000721A8 File Offset: 0x000703A8
		[DefaultValue("")]
		[Localizable(true)]
		[Description("The text displayed in the header section on the left of the page.")]
		public string PageHeaderLeft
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

		// Token: 0x170003B0 RID: 944
		// (get) Token: 0x060011F5 RID: 4597 RVA: 0x000721B1 File Offset: 0x000703B1
		// (set) Token: 0x060011F6 RID: 4598 RVA: 0x000721B9 File Offset: 0x000703B9
		[Localizable(true)]
		[DefaultValue("")]
		[Description("The text displayed in the header section on the center of the page.")]
		public string PageHeaderCenter
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
			}
		}

		// Token: 0x170003B1 RID: 945
		// (get) Token: 0x060011F7 RID: 4599 RVA: 0x000721C2 File Offset: 0x000703C2
		// (set) Token: 0x060011F8 RID: 4600 RVA: 0x000721CA File Offset: 0x000703CA
		[Localizable(true)]
		[DefaultValue("")]
		[Description("The text displayed in the header section on the right of the page.")]
		public string PageHeaderRight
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

		// Token: 0x170003B2 RID: 946
		// (get) Token: 0x060011F9 RID: 4601 RVA: 0x000721D3 File Offset: 0x000703D3
		// (set) Token: 0x060011FA RID: 4602 RVA: 0x000721DB File Offset: 0x000703DB
		[DefaultValue("")]
		[Description("The text displayed in the footer section on the left of the page.")]
		[Localizable(true)]
		public string PageFooterLeft
		{
			get
			{
				return this.d;
			}
			set
			{
				this.d = value;
			}
		}

		// Token: 0x170003B3 RID: 947
		// (get) Token: 0x060011FB RID: 4603 RVA: 0x000721E4 File Offset: 0x000703E4
		// (set) Token: 0x060011FC RID: 4604 RVA: 0x000721EC File Offset: 0x000703EC
		[DefaultValue("")]
		[Localizable(true)]
		[Description("The text displayed in the footer section on the center of the page.")]
		public string PageFooterCenter
		{
			get
			{
				return this.e;
			}
			set
			{
				this.e = value;
			}
		}

		// Token: 0x170003B4 RID: 948
		// (get) Token: 0x060011FD RID: 4605 RVA: 0x000721F5 File Offset: 0x000703F5
		// (set) Token: 0x060011FE RID: 4606 RVA: 0x000721FD File Offset: 0x000703FD
		[DefaultValue("")]
		[Description("The text displayed in the footer section on the right of the page.")]
		[Localizable(true)]
		public string PageFooterRight
		{
			get
			{
				return this.f;
			}
			set
			{
				this.f = value;
			}
		}

		// Token: 0x170003B5 RID: 949
		// (get) Token: 0x060011FF RID: 4607 RVA: 0x00072206 File Offset: 0x00070406
		// (set) Token: 0x06001200 RID: 4608 RVA: 0x0007220E File Offset: 0x0007040E
		[Localizable(true)]
		[DefaultValue(85)]
		[Description("Represents the distance, in hundredths of an inch, from the top edge of the paper to the top edge of the header.")]
		public int HeaderDistance
		{
			get
			{
				return this.f;
			}
			set
			{
				this.f = value;
			}
		}

		// Token: 0x170003B6 RID: 950
		// (get) Token: 0x06001201 RID: 4609 RVA: 0x00072217 File Offset: 0x00070417
		// (set) Token: 0x06001202 RID: 4610 RVA: 0x0007221F File Offset: 0x0007041F
		[DefaultValue(85)]
		[Description("Represents the distance, in hundredths of an inch, from the bottom edge of the paper to the top edge of the header.")]
		[Localizable(true)]
		public int FooterDistance
		{
			get
			{
				return this.g;
			}
			set
			{
				this.g = value;
			}
		}

		// Token: 0x170003B7 RID: 951
		// (get) Token: 0x06001203 RID: 4611 RVA: 0x00072228 File Offset: 0x00070428
		[Description("The format settings used to draw page headers.")]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public GridEXFormatStyle PageHeaderFormatStyle
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170003B8 RID: 952
		// (get) Token: 0x06001204 RID: 4612 RVA: 0x00072230 File Offset: 0x00070430
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Format settings used to draw page footers.")]
		public GridEXFormatStyle PageFooterFormatStyle
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x06001205 RID: 4613 RVA: 0x00072238 File Offset: 0x00070438
		private void c(PrintPageEventArgs A_1)
		{
			Rectangle r = new Rectangle(A_1.MarginBounds.Left, A_1.PageBounds.Bottom - this.g, A_1.MarginBounds.Width, this.g);
			StringFormat stringFormat = new StringFormat();
			GridEXFormatStyle gridEXFormatStyle = this.a.e(null);
			GridEXFormatStyle gridEXFormatStyle2 = gridEXFormatStyle.a(this.b);
			gridEXFormatStyle2 = gridEXFormatStyle2.a(this);
			Brush brush = gridEXFormatStyle2.a();
			if (brush != null)
			{
				if (this.d.Length != 0)
				{
					stringFormat.Alignment = StringAlignment.Near;
					A_1.Graphics.DrawString(this.a(this.d, this.Page, this.c), gridEXFormatStyle2.a(this.a.Font), brush, r, stringFormat);
				}
				if (this.f.Length != 0)
				{
					stringFormat.Alignment = StringAlignment.Far;
					A_1.Graphics.DrawString(this.a(this.f, this.Page, this.c), gridEXFormatStyle2.a(this.a.Font), brush, r, stringFormat);
				}
				if (this.e.Length != 0)
				{
					stringFormat.Alignment = StringAlignment.Center;
					A_1.Graphics.DrawString(this.a(this.e, this.Page, this.c), gridEXFormatStyle2.a(this.a.Font), brush, r, stringFormat);
				}
			}
			if (gridEXFormatStyle2 != gridEXFormatStyle)
			{
				gridEXFormatStyle2.d();
			}
			r = new Rectangle(A_1.MarginBounds.Left, 0, A_1.MarginBounds.Width, this.f);
			gridEXFormatStyle2 = gridEXFormatStyle.a(this.a);
			gridEXFormatStyle2 = gridEXFormatStyle2.a(this);
			brush = gridEXFormatStyle2.a();
			if (brush != null)
			{
				stringFormat.LineAlignment = StringAlignment.Far;
				if (this.a.Length != 0)
				{
					stringFormat.Alignment = StringAlignment.Near;
					A_1.Graphics.DrawString(this.a(this.a, this.Page, this.c), gridEXFormatStyle2.a(this.a.Font), brush, r, stringFormat);
				}
				if (this.c.Length != 0)
				{
					stringFormat.Alignment = StringAlignment.Far;
					A_1.Graphics.DrawString(this.a(this.c, this.Page, this.c), gridEXFormatStyle2.a(this.a.Font), brush, r, stringFormat);
				}
				if (this.b.Length != 0)
				{
					stringFormat.Alignment = StringAlignment.Center;
					A_1.Graphics.DrawString(this.a(this.b, this.Page, this.c), gridEXFormatStyle2.a(this.a.Font), brush, r, stringFormat);
				}
			}
		}

		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x06001206 RID: 4614 RVA: 0x00072504 File Offset: 0x00070704
		// (set) Token: 0x06001207 RID: 4615 RVA: 0x0007250C File Offset: 0x0007070C
		[Description("Determines whether system colors should be translated to gray scale colors for printing")]
		[DefaultValue(true)]
		public bool TranslateSystemColors
		{
			get
			{
				return this.g;
			}
			set
			{
				this.g = value;
			}
		}

		// Token: 0x06001208 RID: 4616 RVA: 0x00072515 File Offset: 0x00070715
		void JNSB.OnControlStyleChanged()
		{
		}

		// Token: 0x06001209 RID: 4617 RVA: 0x00072518 File Offset: 0x00070718
		JNSDD JNSB.GetDrawingStyle(GridStyleArea styleArea)
		{
			return new JNSDD(null, false);
		}

		// Token: 0x170003BA RID: 954
		// (get) Token: 0x0600120A RID: 4618 RVA: 0x0007252E File Offset: 0x0007072E
		Font JNSB.ControlStyleFont
		{
			get
			{
				return this.a.Font;
			}
		}

		// Token: 0x0600120B RID: 4619 RVA: 0x0007253B File Offset: 0x0007073B
		ImageList JNSB.GetImageList()
		{
			return this.GridEX.ag();
		}

		// Token: 0x170003BB RID: 955
		// (get) Token: 0x0600120C RID: 4620 RVA: 0x00072548 File Offset: 0x00070748
		bool JNSB.IsRightToLeft
		{
			get
			{
				return this.a.RightToLeft == RightToLeft.Yes;
			}
		}

		// Token: 0x0600120D RID: 4621 RVA: 0x00072558 File Offset: 0x00070758
		private string a(string A_1, int A_2, int A_3)
		{
			string text = A_1.Replace(global::a.a("ᓄᒽᓒᓖᓎᒉᒹᓛᓒᓗᓝᓎᓍᓆ"), DateTime.Now.ToShortTimeString());
			text = text.Replace(global::a.a("ᓄᒹᓊᓐᓎᒉᒌᓆ"), A_2.ToString());
			text = text.Replace(global::a.a("ᓄᒽᓘᓝᓊᓕᒉᒹᓊᓐᓎᓜᓆ"), A_3.ToString());
			text = text.Replace(global::a.a("ᓄᒭᓊᓝᓎᒉᒹᓛᓒᓗᓝᓎᓍᓆ"), DateTime.Today.ToShortDateString());
			return text.Replace(global::a.a("ᓄᒾᓜᓎᓛᒉᒷᓊᓖᓎᓆ"), SystemInformation.UserName);
		}

		// Token: 0x0400062F RID: 1583
		internal ControlStyle a;

		// Token: 0x04000630 RID: 1584
		private GridEX a;

		// Token: 0x04000631 RID: 1585
		private bool a = true;

		// Token: 0x04000632 RID: 1586
		private bool b = true;

		// Token: 0x04000633 RID: 1587
		private bool c;

		// Token: 0x04000634 RID: 1588
		private bool d;

		// Token: 0x04000635 RID: 1589
		private bool e = true;

		// Token: 0x04000636 RID: 1590
		private FitColumnsMode a;

		// Token: 0x04000637 RID: 1591
		private int a = 2;

		// Token: 0x04000638 RID: 1592
		private bool f = true;

		// Token: 0x04000639 RID: 1593
		private int b;

		// Token: 0x0400063A RID: 1594
		private ArrayList a;

		// Token: 0x0400063B RID: 1595
		internal Rectangle a;

		// Token: 0x0400063C RID: 1596
		private int c;

		// Token: 0x0400063D RID: 1597
		private JNSEB a;

		// Token: 0x0400063E RID: 1598
		private float a = 1f;

		// Token: 0x0400063F RID: 1599
		private int d;

		// Token: 0x04000640 RID: 1600
		private int e;

		// Token: 0x04000641 RID: 1601
		private string a = global::a.a("");

		// Token: 0x04000642 RID: 1602
		private string b = global::a.a("");

		// Token: 0x04000643 RID: 1603
		private string c = global::a.a("");

		// Token: 0x04000644 RID: 1604
		private string d = global::a.a("");

		// Token: 0x04000645 RID: 1605
		private string e = global::a.a("");

		// Token: 0x04000646 RID: 1606
		private string f = global::a.a("");

		// Token: 0x04000647 RID: 1607
		private int f = 85;

		// Token: 0x04000648 RID: 1608
		private int g = 85;

		// Token: 0x04000649 RID: 1609
		private GridEXFormatStyle a = new GridEXFormatStyle();

		// Token: 0x0400064A RID: 1610
		private GridEXFormatStyle b = new GridEXFormatStyle();

		// Token: 0x0400064B RID: 1611
		private bool g = true;
	}
}
