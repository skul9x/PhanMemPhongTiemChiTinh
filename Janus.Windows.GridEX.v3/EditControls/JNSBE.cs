using System;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.GridEX.EditControls
{
	// Token: 0x02000049 RID: 73
	internal class JNSBE : JNSBD
	{
		// Token: 0x06000DBC RID: 3516 RVA: 0x0005DF95 File Offset: 0x0005C195
		internal JNSBE(JNSD editContainer) : base(editContainer)
		{
		}

		// Token: 0x06000DBD RID: 3517 RVA: 0x0005DF9E File Offset: 0x0005C19E
		private new JNSDM a()
		{
			return (JNSDM)this.EditControl;
		}

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x06000DBE RID: 3518 RVA: 0x0005DFAB File Offset: 0x0005C1AB
		public override bool HandlesMouseWheel
		{
			get
			{
				return this.a().F();
			}
		}

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x06000DBF RID: 3519 RVA: 0x0005DFB8 File Offset: 0x0005C1B8
		// (set) Token: 0x06000DC0 RID: 3520 RVA: 0x0005DFCF File Offset: 0x0005C1CF
		public override GridEXValueListItemCollection EditValueList
		{
			get
			{
				if (this.a() != null)
				{
					return this.a().e();
				}
				return null;
			}
			set
			{
				if (this.a() != null)
				{
					this.a().a(value);
				}
			}
		}

		// Token: 0x06000DC1 RID: 3521 RVA: 0x0005DFE8 File Offset: 0x0005C1E8
		protected override Control CreateEditControl()
		{
			JNSDM jnsdm = new JNSDM();
			if (base.a() != null)
			{
				jnsdm.a(base.a().a());
			}
			jnsdm.a(base.a());
			jnsdm.c(new EventHandler(this.b));
			jnsdm.e(new EventHandler(this.c));
			jnsdm.a(new JNSV(this.a));
			jnsdm.a(new EventHandler(this.a));
			return jnsdm;
		}

		// Token: 0x06000DC2 RID: 3522 RVA: 0x0005E069 File Offset: 0x0005C269
		private void a(object A_1, EventArgs A_2)
		{
			this.OnChange(EventArgs.Empty);
		}

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x06000DC3 RID: 3523 RVA: 0x0005E076 File Offset: 0x0005C276
		// (set) Token: 0x06000DC4 RID: 3524 RVA: 0x0005E080 File Offset: 0x0005C280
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
				case EditType.NoEdit:
					this.a().a(EditStyle.None);
					return;
				case EditType.TextBox:
					this.a().a(EditStyle.Text);
					return;
				case EditType.Combo:
					this.a().a(EditStyle.Combo);
					return;
				case EditType.DropDownList:
					this.a().a(EditStyle.DropDownList);
					return;
				}
				throw new InvalidOperationException();
			}
		}

		// Token: 0x06000DC5 RID: 3525 RVA: 0x0005E0F4 File Offset: 0x0005C2F4
		public override void StartEdit(GridEX grid, GridEXColumn column, GridEXFormatStyle style, object value, Image image, bool capture, Control control, bool isFilterCell)
		{
			base.StartEdit(grid, column, style, value, image, capture, control, isFilterCell);
			JNSDM jnsdm = this.a();
			jnsdm.c(column.PasswordChar);
			if (column.TextAlignment != TextAlignment.Empty)
			{
				jnsdm.a(column.TextAlignment);
			}
			else
			{
				jnsdm.a(style.TextAlignment);
			}
			jnsdm.a(column.a(style, !grid.UseCompatibleTextRendering));
			jnsdm.b(column.AutoComplete);
			jnsdm.a(style.ImageHorizontalAlignment);
			jnsdm.a(style.ImageVerticalAlignment);
			jnsdm.a = grid.SelectedFormatStyle;
			jnsdm.b(column.InputMask);
			jnsdm.b(column.MaskPrompt);
			jnsdm.i(column.IncludeLiterals);
			jnsdm.a(image);
			jnsdm.a(grid.ag());
			bool flag = column.HasValueList;
			if (isFilterCell && this.a == EditType.TextBox)
			{
				flag = false;
			}
			if (flag)
			{
				if (column.EditValueList != null)
				{
					jnsdm.a(column.EditValueList);
				}
				else if (column.ValueList != null)
				{
					jnsdm.a(column.ValueList);
				}
			}
			else
			{
				jnsdm.a(null);
			}
			if (column.ColumnType == ColumnType.Image || column.ColumnType == ColumnType.ImageAndText)
			{
				jnsdm.f(true);
			}
			else
			{
				jnsdm.f(false);
			}
			jnsdm.g(column.ColumnType == ColumnType.Text || column.ColumnType == ColumnType.ImageAndText || column.ColumnType == ColumnType.Link);
			jnsdm.e(column.WordWrap);
			jnsdm.b(column.LineAlignment);
			jnsdm.a(column.LeftMargin, column.TopMargin, column.RightMargin, column.BottomMargin);
			jnsdm.BackColor = JNSD.a(grid, style);
			jnsdm.ForeColor = JNSD.b(grid, style);
			jnsdm.Font = JNSD.c(grid, style);
			jnsdm.a(grid.Font);
			jnsdm.a(column.MaxLength);
			jnsdm.b(grid.a(ThemedArea.EditControls));
			jnsdm.a(column.CharacterCasing);
			jnsdm.a(base.a().Type);
			jnsdm.b(value);
		}

		// Token: 0x06000DC6 RID: 3526 RVA: 0x0005E2FF File Offset: 0x0005C4FF
		public override void OnDropDownButtonMouseDown()
		{
			this.a().h();
		}

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x06000DC7 RID: 3527 RVA: 0x0005E30C File Offset: 0x0005C50C
		public override Control DropControl
		{
			get
			{
				return this.a().GetDropControl();
			}
		}

		// Token: 0x06000DC8 RID: 3528 RVA: 0x0005E319 File Offset: 0x0005C519
		public override void DropList()
		{
			this.a().c(true);
		}

		// Token: 0x06000DC9 RID: 3529 RVA: 0x0005E327 File Offset: 0x0005C527
		public override void InitEdit(char editChar)
		{
			this.a().a(editChar);
		}

		// Token: 0x06000DCA RID: 3530 RVA: 0x0005E335 File Offset: 0x0005C535
		protected override void OnControlStyleChanged()
		{
			if (this.a() != null)
			{
				this.a().a(base.a());
			}
		}

		// Token: 0x06000DCB RID: 3531 RVA: 0x0005E350 File Offset: 0x0005C550
		public override void SetComboVirtualWidth(int virtualWidth)
		{
			this.a().a = virtualWidth;
		}

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x06000DCC RID: 3532 RVA: 0x0005E35E File Offset: 0x0005C55E
		// (set) Token: 0x06000DCD RID: 3533 RVA: 0x0005E36B File Offset: 0x0005C56B
		public override object Value
		{
			get
			{
				return this.a().i();
			}
			set
			{
				this.a().a(value);
			}
		}

		// Token: 0x06000DCE RID: 3534 RVA: 0x0005E379 File Offset: 0x0005C579
		public override MaskEdit GetMaskEdit()
		{
			return this.a().H();
		}

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x06000DCF RID: 3535 RVA: 0x0005E386 File Offset: 0x0005C586
		public override bool NotInList
		{
			get
			{
				return this.a().k();
			}
		}

		// Token: 0x06000DD0 RID: 3536 RVA: 0x0005E393 File Offset: 0x0005C593
		protected override void OnUseThemesChanged()
		{
			this.a().b(base.b());
		}

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x06000DD1 RID: 3537 RVA: 0x0005E3A6 File Offset: 0x0005C5A6
		public override TextBox EditTextBox
		{
			get
			{
				return this.a().a;
			}
		}

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x06000DD2 RID: 3538 RVA: 0x0005E3B3 File Offset: 0x0005C5B3
		// (set) Token: 0x06000DD3 RID: 3539 RVA: 0x0005E3C0 File Offset: 0x0005C5C0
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

		// Token: 0x06000DD4 RID: 3540 RVA: 0x0005E3CE File Offset: 0x0005C5CE
		public override void ReevaluateValue()
		{
			this.a().d();
		}

		// Token: 0x06000DD5 RID: 3541 RVA: 0x0005E3DB File Offset: 0x0005C5DB
		public override bool DoMouseWheel(int delta)
		{
			return this.a().b(delta);
		}

		// Token: 0x06000DD6 RID: 3542 RVA: 0x0005E3EC File Offset: 0x0005C5EC
		public override void Destroy()
		{
			JNSDM jnsdm = this.a();
			if (jnsdm != null)
			{
				jnsdm.d(new EventHandler(this.b));
				jnsdm.f(new EventHandler(this.c));
				jnsdm.b(new JNSV(this.a));
				jnsdm.b(new EventHandler(this.a));
			}
			base.Destroy();
		}

		// Token: 0x06000DD7 RID: 3543 RVA: 0x0005E451 File Offset: 0x0005C651
		private void b(object A_1, EventArgs A_2)
		{
			this.OnChange(A_2);
		}

		// Token: 0x06000DD8 RID: 3544 RVA: 0x0005E45A File Offset: 0x0005C65A
		private void c(object A_1, EventArgs A_2)
		{
			this.OnDroppingList(A_2);
		}

		// Token: 0x06000DD9 RID: 3545 RVA: 0x0005E463 File Offset: 0x0005C663
		private void a(object A_1, JNSU A_2)
		{
			this.OnDropDownHide(A_2);
		}

		// Token: 0x040004B7 RID: 1207
		private EditType a;
	}
}
