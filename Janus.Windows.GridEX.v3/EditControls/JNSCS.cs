using System;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.GridEX.EditControls.Calendar;

namespace Janus.Windows.GridEX.EditControls
{
	// Token: 0x0200004C RID: 76
	internal class JNSCS : JNSBD
	{
		// Token: 0x06000E02 RID: 3586 RVA: 0x0005EA63 File Offset: 0x0005CC63
		internal JNSCS(JNSD editContainer) : base(editContainer)
		{
		}

		// Token: 0x06000E03 RID: 3587 RVA: 0x0005EA6C File Offset: 0x0005CC6C
		private new JNSCG a()
		{
			return (JNSCG)this.EditControl;
		}

		// Token: 0x06000E04 RID: 3588 RVA: 0x0005EA7C File Offset: 0x0005CC7C
		protected override Control CreateEditControl()
		{
			JNSCG jnscg = new JNSCG();
			jnscg.a(base.a());
			jnscg.c(new EventHandler(this.a));
			jnscg.e(new EventHandler(this.b));
			jnscg.a(new JNSV(this.a));
			return jnscg;
		}

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x06000E05 RID: 3589 RVA: 0x0005EAD2 File Offset: 0x0005CCD2
		// (set) Token: 0x06000E06 RID: 3590 RVA: 0x0005EADC File Offset: 0x0005CCDC
		public override EditType EditType
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
				switch (this.a)
				{
				case EditType.CalendarDropDown:
					this.a().a(EditStyle.DropDownList);
					return;
				case EditType.CalendarCombo:
					this.a().a(EditStyle.Combo);
					return;
				default:
					throw new InvalidOperationException();
				}
			}
		}

		// Token: 0x06000E07 RID: 3591 RVA: 0x0005EB28 File Offset: 0x0005CD28
		public override void StartEdit(GridEX grid, GridEXColumn column, GridEXFormatStyle style, object value, Image image, bool capture, Control control, bool isFilterCell)
		{
			base.StartEdit(grid, column, style, value, image, capture, control, isFilterCell);
			JNSCG jnscg = this.a();
			if (column.TextAlignment != TextAlignment.Empty)
			{
				jnscg.a(column.TextAlignment);
			}
			else
			{
				jnscg.a(style.TextAlignment);
			}
			jnscg.a(column.a(style, !grid.UseCompatibleTextRendering));
			jnscg.a(style.ImageHorizontalAlignment);
			jnscg.a(style.ImageVerticalAlignment);
			jnscg.a = grid.SelectedFormatStyle;
			if (column.CalendarTodayButtonVisible != TriState.False)
			{
				jnscg.a(grid.BuiltInTexts[GridEXBuiltInText.CalendarTodayButton]);
			}
			else
			{
				jnscg.a(global::a.a(""));
			}
			if (column.CalendarNoneButtonVisible != TriState.False || isFilterCell)
			{
				jnscg.b(grid.BuiltInTexts[GridEXBuiltInText.CalendarNoneButton]);
			}
			else
			{
				jnscg.b(global::a.a(""));
			}
			jnscg.b(column.InputMask);
			jnscg.b(column.MaskPrompt);
			jnscg.i(column.IncludeLiterals);
			jnscg.a(image);
			jnscg.a(grid.ag());
			if (column.ColumnType == ColumnType.Image || column.ColumnType == ColumnType.ImageAndText)
			{
				jnscg.f(true);
			}
			else
			{
				jnscg.f(false);
			}
			jnscg.c(column.FormatString);
			jnscg.g(column.ColumnType == ColumnType.Text || column.ColumnType == ColumnType.ImageAndText || column.ColumnType == ColumnType.Link);
			jnscg.a(base.a());
			jnscg.e(column.WordWrap);
			jnscg.b(column.LineAlignment);
			jnscg.a(column.LeftMargin, column.TopMargin - 1, column.RightMargin, column.BottomMargin - 1);
			jnscg.b(value);
			jnscg.BackColor = JNSD.a(grid, style);
			jnscg.ForeColor = JNSD.b(grid, style);
			jnscg.Font = JNSD.c(grid, style);
			jnscg.a(column.MaxLength);
			jnscg.b(base.b());
			jnscg.a(column.CharacterCasing);
		}

		// Token: 0x06000E08 RID: 3592 RVA: 0x0005ED2B File Offset: 0x0005CF2B
		public override void OnDropDownButtonMouseDown()
		{
			this.a().h();
		}

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x06000E09 RID: 3593 RVA: 0x0005ED38 File Offset: 0x0005CF38
		public override Control DropControl
		{
			get
			{
				return this.a().GetDropControl();
			}
		}

		// Token: 0x06000E0A RID: 3594 RVA: 0x0005ED45 File Offset: 0x0005CF45
		public override void DropList()
		{
			this.a().c(true);
		}

		// Token: 0x06000E0B RID: 3595 RVA: 0x0005ED53 File Offset: 0x0005CF53
		public override void InitEdit(char editChar)
		{
			this.a().a(editChar);
		}

		// Token: 0x06000E0C RID: 3596 RVA: 0x0005ED61 File Offset: 0x0005CF61
		protected override void OnControlStyleChanged()
		{
			if (this.a() != null)
			{
				this.a().a(base.a());
			}
		}

		// Token: 0x06000E0D RID: 3597 RVA: 0x0005ED7C File Offset: 0x0005CF7C
		public override void SetComboVirtualWidth(int virtualWidth)
		{
			this.a().a = virtualWidth;
		}

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x06000E0E RID: 3598 RVA: 0x0005ED8A File Offset: 0x0005CF8A
		// (set) Token: 0x06000E0F RID: 3599 RVA: 0x0005ED97 File Offset: 0x0005CF97
		public override object Value
		{
			get
			{
				return this.a().b();
			}
			set
			{
				this.a().a(value);
			}
		}

		// Token: 0x06000E10 RID: 3600 RVA: 0x0005EDA5 File Offset: 0x0005CFA5
		public override MaskEdit GetMaskEdit()
		{
			return this.a().H();
		}

		// Token: 0x06000E11 RID: 3601 RVA: 0x0005EDB2 File Offset: 0x0005CFB2
		protected override void OnUseThemesChanged()
		{
			this.a().b(base.b());
		}

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x06000E12 RID: 3602 RVA: 0x0005EDC5 File Offset: 0x0005CFC5
		public override TextBox EditTextBox
		{
			get
			{
				return this.a().a;
			}
		}

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x06000E13 RID: 3603 RVA: 0x0005EDD2 File Offset: 0x0005CFD2
		// (set) Token: 0x06000E14 RID: 3604 RVA: 0x0005EDDF File Offset: 0x0005CFDF
		public override bool DroppedDown
		{
			get
			{
				return this.a().i();
			}
			set
			{
				this.a().c(value);
			}
		}

		// Token: 0x06000E15 RID: 3605 RVA: 0x0005EDED File Offset: 0x0005CFED
		public override bool DoMouseWheel(int delta)
		{
			return this.a().b(delta);
		}

		// Token: 0x06000E16 RID: 3606 RVA: 0x0005EDFC File Offset: 0x0005CFFC
		public override void Destroy()
		{
			JNSCG jnscg = this.a();
			if (jnscg != null)
			{
				jnscg.d(new EventHandler(this.a));
				jnscg.f(new EventHandler(this.b));
				jnscg.b(new JNSV(this.a));
			}
			base.Destroy();
		}

		// Token: 0x06000E17 RID: 3607 RVA: 0x0005EE4F File Offset: 0x0005D04F
		private void a(object A_1, EventArgs A_2)
		{
			this.OnChange(A_2);
		}

		// Token: 0x06000E18 RID: 3608 RVA: 0x0005EE58 File Offset: 0x0005D058
		private void b(object A_1, EventArgs A_2)
		{
			this.OnDroppingList(A_2);
		}

		// Token: 0x06000E19 RID: 3609 RVA: 0x0005EE61 File Offset: 0x0005D061
		private void a(object A_1, JNSU A_2)
		{
			this.OnDropDownHide(A_2);
		}

		// Token: 0x040004B9 RID: 1209
		private EditType a;
	}
}
