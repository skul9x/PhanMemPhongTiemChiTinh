using System;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.GridEX.EditControls
{
	// Token: 0x0200004F RID: 79
	internal class JNSCV : JNSBD
	{
		// Token: 0x06000E40 RID: 3648 RVA: 0x0005F4E2 File Offset: 0x0005D6E2
		internal JNSCV(JNSD editContainer) : base(editContainer)
		{
		}

		// Token: 0x06000E41 RID: 3649 RVA: 0x0005F4EB File Offset: 0x0005D6EB
		private new JNSBB a()
		{
			return (JNSBB)this.EditControl;
		}

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x06000E42 RID: 3650 RVA: 0x0005F4F8 File Offset: 0x0005D6F8
		// (set) Token: 0x06000E43 RID: 3651 RVA: 0x0005F50F File Offset: 0x0005D70F
		public override GridEXDropDown EditDropDown
		{
			get
			{
				if (this.a() != null)
				{
					return this.a().a();
				}
				return null;
			}
			set
			{
				this.a().a(value);
			}
		}

		// Token: 0x06000E44 RID: 3652 RVA: 0x0005F520 File Offset: 0x0005D720
		protected override Control CreateEditControl()
		{
			JNSBB jnsbb = new JNSBB(null);
			jnsbb.a(base.a());
			jnsbb.c(new EventHandler(this.a));
			jnsbb.e(new EventHandler(this.b));
			jnsbb.a(new JNSV(this.a));
			return jnsbb;
		}

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x06000E45 RID: 3653 RVA: 0x0005F577 File Offset: 0x0005D777
		// (set) Token: 0x06000E46 RID: 3654 RVA: 0x0005F580 File Offset: 0x0005D780
		public override EditType EditType
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
				EditType editType = this.a;
				if (editType == EditType.TextBox)
				{
					this.a().a(EditStyle.Text);
					return;
				}
				switch (editType)
				{
				case EditType.MultiColumnCombo:
					this.a().a(EditStyle.Combo);
					return;
				case EditType.MultiColumnDropDown:
					this.a().a(EditStyle.DropDownList);
					return;
				default:
					throw new InvalidOperationException();
				}
			}
		}

		// Token: 0x06000E47 RID: 3655 RVA: 0x0005F5E0 File Offset: 0x0005D7E0
		public override void StartEdit(GridEX grid, GridEXColumn column, GridEXFormatStyle style, object value, Image image, bool capture, Control control, bool isFilterCell)
		{
			base.StartEdit(grid, column, style, value, image, capture, control, isFilterCell);
			JNSBB jnsbb = this.a();
			jnsbb.a(column.DropDown);
			if (column.TextAlignment != TextAlignment.Empty)
			{
				jnsbb.a(column.TextAlignment);
			}
			else
			{
				jnsbb.a(style.TextAlignment);
			}
			jnsbb.a(column.AutoComplete);
			jnsbb.b(column.InputMask);
			jnsbb.a(base.a());
			jnsbb.b(column.MaskPrompt);
			jnsbb.i(column.IncludeLiterals);
			jnsbb.a(image);
			jnsbb.a(grid.ag());
			jnsbb.a(column.a(style, !grid.UseCompatibleTextRendering));
			jnsbb.a(style.ImageHorizontalAlignment);
			jnsbb.a(style.ImageVerticalAlignment);
			if (column.ColumnType == ColumnType.Image || column.ColumnType == ColumnType.ImageAndText)
			{
				jnsbb.f(true);
			}
			else
			{
				jnsbb.f(false);
			}
			jnsbb.g(column.ColumnType == ColumnType.Text || column.ColumnType == ColumnType.ImageAndText || column.ColumnType == ColumnType.Link);
			jnsbb.e(column.WordWrap);
			jnsbb.b(column.LineAlignment);
			jnsbb.a(column.LeftMargin, column.TopMargin - 1, column.RightMargin, column.BottomMargin - 1);
			jnsbb.b(value);
			jnsbb.BackColor = JNSD.a(grid, style);
			jnsbb.ForeColor = JNSD.b(grid, style);
			jnsbb.Font = JNSD.c(grid, style);
			jnsbb.a(column.MaxLength);
			jnsbb.b(base.b());
			jnsbb.a(column.CharacterCasing);
		}

		// Token: 0x06000E48 RID: 3656 RVA: 0x0005F785 File Offset: 0x0005D985
		public override void OnDropDownButtonMouseDown()
		{
			this.a().h();
		}

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x06000E49 RID: 3657 RVA: 0x0005F792 File Offset: 0x0005D992
		public override Control DropControl
		{
			get
			{
				return this.a().GetDropControl();
			}
		}

		// Token: 0x06000E4A RID: 3658 RVA: 0x0005F79F File Offset: 0x0005D99F
		public override void DropList()
		{
			this.a().c(true);
		}

		// Token: 0x06000E4B RID: 3659 RVA: 0x0005F7AD File Offset: 0x0005D9AD
		public override void InitEdit(char editChar)
		{
			this.a().a(editChar);
		}

		// Token: 0x06000E4C RID: 3660 RVA: 0x0005F7BB File Offset: 0x0005D9BB
		protected override void OnControlStyleChanged()
		{
			if (this.a() != null)
			{
				this.a().a(base.a());
			}
		}

		// Token: 0x06000E4D RID: 3661 RVA: 0x0005F7D6 File Offset: 0x0005D9D6
		public override void SetComboVirtualWidth(int virtualWidth)
		{
			this.a().a = virtualWidth;
		}

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x06000E4E RID: 3662 RVA: 0x0005F7E4 File Offset: 0x0005D9E4
		// (set) Token: 0x06000E4F RID: 3663 RVA: 0x0005F7F1 File Offset: 0x0005D9F1
		public override object Value
		{
			get
			{
				return this.a().e();
			}
			set
			{
				this.a().a(value);
			}
		}

		// Token: 0x06000E50 RID: 3664 RVA: 0x0005F7FF File Offset: 0x0005D9FF
		public override MaskEdit GetMaskEdit()
		{
			return this.a().H();
		}

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x06000E51 RID: 3665 RVA: 0x0005F80C File Offset: 0x0005DA0C
		public override bool NotInList
		{
			get
			{
				return this.a().g();
			}
		}

		// Token: 0x06000E52 RID: 3666 RVA: 0x0005F819 File Offset: 0x0005DA19
		protected override void OnUseThemesChanged()
		{
			this.a().b(base.b());
		}

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x06000E53 RID: 3667 RVA: 0x0005F82C File Offset: 0x0005DA2C
		public override TextBox EditTextBox
		{
			get
			{
				return this.a().a;
			}
		}

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x06000E54 RID: 3668 RVA: 0x0005F839 File Offset: 0x0005DA39
		// (set) Token: 0x06000E55 RID: 3669 RVA: 0x0005F846 File Offset: 0x0005DA46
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

		// Token: 0x06000E56 RID: 3670 RVA: 0x0005F854 File Offset: 0x0005DA54
		public override void ReevaluateValue()
		{
			this.a().d();
		}

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x06000E57 RID: 3671 RVA: 0x0005F861 File Offset: 0x0005DA61
		public override bool HandlesMouseWheel
		{
			get
			{
				return this.a().F();
			}
		}

		// Token: 0x06000E58 RID: 3672 RVA: 0x0005F86E File Offset: 0x0005DA6E
		public override bool DoMouseWheel(int delta)
		{
			return this.a().b(delta);
		}

		// Token: 0x06000E59 RID: 3673 RVA: 0x0005F87C File Offset: 0x0005DA7C
		public override void Destroy()
		{
			JNSBB jnsbb = this.a();
			if (jnsbb != null)
			{
				jnsbb.d(new EventHandler(this.a));
				jnsbb.f(new EventHandler(this.b));
				jnsbb.b(new JNSV(this.a));
			}
			base.Destroy();
		}

		// Token: 0x06000E5A RID: 3674 RVA: 0x0005F8CF File Offset: 0x0005DACF
		private void a(object A_1, EventArgs A_2)
		{
			this.OnChange(A_2);
		}

		// Token: 0x06000E5B RID: 3675 RVA: 0x0005F8D8 File Offset: 0x0005DAD8
		private void b(object A_1, EventArgs A_2)
		{
			this.OnDroppingList(A_2);
		}

		// Token: 0x06000E5C RID: 3676 RVA: 0x0005F8E1 File Offset: 0x0005DAE1
		private void a(object A_1, JNSU A_2)
		{
			this.OnDropDownHide(A_2);
		}

		// Token: 0x040004BC RID: 1212
		private EditType a;
	}
}
