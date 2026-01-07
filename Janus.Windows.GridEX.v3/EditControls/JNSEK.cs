using System;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.GridEX.EditControls
{
	// Token: 0x0200004A RID: 74
	internal class JNSEK : JNSBD
	{
		// Token: 0x06000DDA RID: 3546 RVA: 0x0005E46C File Offset: 0x0005C66C
		internal JNSEK(JNSD editContainer) : base(editContainer)
		{
		}

		// Token: 0x06000DDB RID: 3547 RVA: 0x0005E475 File Offset: 0x0005C675
		private new JNSCF a()
		{
			return (JNSCF)this.EditControl;
		}

		// Token: 0x06000DDC RID: 3548 RVA: 0x0005E484 File Offset: 0x0005C684
		protected override Control CreateEditControl()
		{
			JNSCF jnscf = new JNSCF();
			jnscf.a(base.a());
			jnscf.c(new EventHandler(this.a));
			jnscf.e(new EventHandler(this.b));
			jnscf.a(new JNSV(this.a));
			return jnscf;
		}

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x06000DDD RID: 3549 RVA: 0x0005E4DA File Offset: 0x0005C6DA
		// (set) Token: 0x06000DDE RID: 3550 RVA: 0x0005E4E4 File Offset: 0x0005C6E4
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
				case EditType.Combo:
				case EditType.MultiColumnCombo:
					this.a().a(EditStyle.Combo);
					return;
				case EditType.DropDownList:
				case EditType.MultiColumnDropDown:
					this.a().a(EditStyle.DropDownList);
					return;
				default:
					throw new InvalidOperationException();
				}
			}
		}

		// Token: 0x06000DDF RID: 3551 RVA: 0x0005E538 File Offset: 0x0005C738
		public override void StartEdit(GridEX grid, GridEXColumn column, GridEXFormatStyle style, object value, Image image, bool capture, Control control, bool isFilterCell)
		{
			base.StartEdit(grid, column, style, value, image, capture, control, isFilterCell);
			JNSCF jnscf = this.a();
			jnscf.a(grid.BuiltInTexts[GridEXBuiltInText.DropDownOkButton]);
			jnscf.b(grid.BuiltInTexts[GridEXBuiltInText.DropDownCancelButton]);
			jnscf.a(grid.ag());
			if (column.EditType == EditType.MultiColumnCombo || column.EditType == EditType.MultiColumnDropDown)
			{
				jnscf.a(column.DropDown);
			}
			else if (column.EditValueList != null)
			{
				jnscf.a(column.EditValueList);
			}
			else
			{
				jnscf.a(column.ValueList);
			}
			if (column.TextAlignment != TextAlignment.Empty)
			{
				jnscf.a(column.TextAlignment);
			}
			else
			{
				jnscf.a(style.TextAlignment);
			}
			jnscf.a(base.a());
			jnscf.a(grid.VisualStyleManager);
			jnscf.c(grid.ColorScheme);
			jnscf.b(column.MaskPrompt);
			jnscf.i(column.IncludeLiterals);
			jnscf.a(image);
			jnscf.a(grid.ag());
			jnscf.a(column.a(style, !grid.UseCompatibleTextRendering));
			jnscf.a(style.ImageHorizontalAlignment);
			jnscf.a(style.ImageVerticalAlignment);
			if (jnscf.k() == EditStyle.Combo)
			{
				jnscf.f(false);
			}
			else
			{
				jnscf.f(true);
			}
			jnscf.e(column.WordWrap);
			jnscf.b(column.LineAlignment);
			jnscf.a(column.LeftMargin, column.TopMargin - 1, column.RightMargin, column.BottomMargin - 1);
			jnscf.b(value);
			jnscf.BackColor = JNSD.a(grid, style);
			jnscf.ForeColor = JNSD.b(grid, style);
			jnscf.Font = JNSD.c(grid, style);
			jnscf.a(column.MaxLength);
			jnscf.b(base.b());
			jnscf.a(column.CharacterCasing);
		}

		// Token: 0x06000DE0 RID: 3552 RVA: 0x0005E719 File Offset: 0x0005C919
		public override void OnDropDownButtonMouseDown()
		{
			this.a().h();
		}

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x06000DE1 RID: 3553 RVA: 0x0005E726 File Offset: 0x0005C926
		public override Control DropControl
		{
			get
			{
				return this.a().GetDropControl();
			}
		}

		// Token: 0x06000DE2 RID: 3554 RVA: 0x0005E733 File Offset: 0x0005C933
		public override void DropList()
		{
			this.a().c(true);
		}

		// Token: 0x06000DE3 RID: 3555 RVA: 0x0005E741 File Offset: 0x0005C941
		public override void InitEdit(char editChar)
		{
			this.a().a(editChar);
		}

		// Token: 0x06000DE4 RID: 3556 RVA: 0x0005E74F File Offset: 0x0005C94F
		protected override void OnControlStyleChanged()
		{
			if (this.a() != null)
			{
				this.a().a(base.a());
			}
		}

		// Token: 0x06000DE5 RID: 3557 RVA: 0x0005E76A File Offset: 0x0005C96A
		public override void SetComboVirtualWidth(int virtualWidth)
		{
			this.a().a = virtualWidth;
		}

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x06000DE6 RID: 3558 RVA: 0x0005E778 File Offset: 0x0005C978
		// (set) Token: 0x06000DE7 RID: 3559 RVA: 0x0005E785 File Offset: 0x0005C985
		public override object Value
		{
			get
			{
				return this.a().g();
			}
			set
			{
				this.a().a(value);
			}
		}

		// Token: 0x06000DE8 RID: 3560 RVA: 0x0005E793 File Offset: 0x0005C993
		public override MaskEdit GetMaskEdit()
		{
			return this.a().H();
		}

		// Token: 0x06000DE9 RID: 3561 RVA: 0x0005E7A0 File Offset: 0x0005C9A0
		protected override void OnUseThemesChanged()
		{
			this.a().b(base.b());
		}

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x06000DEA RID: 3562 RVA: 0x0005E7B3 File Offset: 0x0005C9B3
		public override TextBox EditTextBox
		{
			get
			{
				return this.a().a;
			}
		}

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x06000DEB RID: 3563 RVA: 0x0005E7C0 File Offset: 0x0005C9C0
		// (set) Token: 0x06000DEC RID: 3564 RVA: 0x0005E7CD File Offset: 0x0005C9CD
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

		// Token: 0x06000DED RID: 3565 RVA: 0x0005E7DB File Offset: 0x0005C9DB
		public override void ReevaluateValue()
		{
			this.a().d();
		}

		// Token: 0x06000DEE RID: 3566 RVA: 0x0005E7E8 File Offset: 0x0005C9E8
		public override bool DoMouseWheel(int delta)
		{
			return this.a().b(delta);
		}

		// Token: 0x06000DEF RID: 3567 RVA: 0x0005E7F8 File Offset: 0x0005C9F8
		public override void Destroy()
		{
			JNSCF jnscf = this.a();
			if (jnscf != null)
			{
				jnscf.d(new EventHandler(this.a));
				jnscf.f(new EventHandler(this.b));
				jnscf.b(new JNSV(this.a));
			}
			base.Destroy();
		}

		// Token: 0x06000DF0 RID: 3568 RVA: 0x0005E84B File Offset: 0x0005CA4B
		private void a(object A_1, EventArgs A_2)
		{
			this.OnChange(A_2);
		}

		// Token: 0x06000DF1 RID: 3569 RVA: 0x0005E854 File Offset: 0x0005CA54
		private void b(object A_1, EventArgs A_2)
		{
			this.OnDroppingList(A_2);
		}

		// Token: 0x06000DF2 RID: 3570 RVA: 0x0005E85D File Offset: 0x0005CA5D
		private void a(object A_1, JNSU A_2)
		{
			this.OnDropDownHide(A_2);
		}

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x06000DF3 RID: 3571 RVA: 0x0005E866 File Offset: 0x0005CA66
		public override bool NotInList
		{
			get
			{
				return this.a().i();
			}
		}

		// Token: 0x040004B8 RID: 1208
		private EditType a;
	}
}
