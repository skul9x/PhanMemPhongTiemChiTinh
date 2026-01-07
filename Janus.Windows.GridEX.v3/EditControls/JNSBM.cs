using System;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.GridEX.EditControls
{
	// Token: 0x0200004E RID: 78
	internal class JNSBM : JNSBD
	{
		// Token: 0x06000E2D RID: 3629 RVA: 0x0005F1C8 File Offset: 0x0005D3C8
		internal JNSBM(JNSD editContainer) : base(editContainer)
		{
		}

		// Token: 0x06000E2E RID: 3630 RVA: 0x0005F1D1 File Offset: 0x0005D3D1
		private new ValueListUpDown a()
		{
			return (ValueListUpDown)this.EditControl;
		}

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x06000E2F RID: 3631 RVA: 0x0005F1DE File Offset: 0x0005D3DE
		public override bool NotInList
		{
			get
			{
				return this.a().NotInList;
			}
		}

		// Token: 0x06000E30 RID: 3632 RVA: 0x0005F1EC File Offset: 0x0005D3EC
		protected override Control CreateEditControl()
		{
			ValueListUpDown valueListUpDown = new ValueListUpDown();
			valueListUpDown.ValueChanged += this.a;
			return valueListUpDown;
		}

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x06000E31 RID: 3633 RVA: 0x0005F212 File Offset: 0x0005D412
		// (set) Token: 0x06000E32 RID: 3634 RVA: 0x0005F21C File Offset: 0x0005D41C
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
				case EditType.ValueListUpDown:
					this.a().UpDownStyle = UpDownStyle.UpDownList;
					return;
				case EditType.ValueListUpDownCombo:
					this.a().UpDownStyle = UpDownStyle.UpDownCombo;
					return;
				default:
					throw new InvalidOperationException();
				}
			}
		}

		// Token: 0x06000E33 RID: 3635 RVA: 0x0005F26C File Offset: 0x0005D46C
		public override void StartEdit(GridEX grid, GridEXColumn column, GridEXFormatStyle style, object value, Image image, bool capture, Control control, bool isFilterCell)
		{
			base.StartEdit(grid, column, style, value, image, capture, control, isFilterCell);
			ValueListUpDown valueListUpDown = this.a();
			valueListUpDown.AutoSize = false;
			valueListUpDown.a(false);
			valueListUpDown.b(false);
			valueListUpDown.AutoSize = false;
			valueListUpDown.BorderStyle = BorderStyle.None;
			this.OnUseThemesChanged();
			if (column.TextAlignment != TextAlignment.Empty)
			{
				valueListUpDown.TextAlignment = column.TextAlignment;
			}
			else
			{
				valueListUpDown.TextAlignment = style.TextAlignment;
			}
			valueListUpDown.ImageHorizontalAlignment = style.ImageHorizontalAlignment;
			valueListUpDown.ImageVerticalAlignment = style.ImageVerticalAlignment;
			valueListUpDown.Image = image;
			valueListUpDown.ImageList = grid.ag();
			if (column.EditValueList != null)
			{
				valueListUpDown.a(column.EditValueList);
			}
			else if (column.ValueList != null)
			{
				valueListUpDown.a(column.ValueList);
			}
			if (column.ColumnType == ColumnType.Image || column.ColumnType == ColumnType.ImageAndText)
			{
				valueListUpDown.HasImage = true;
			}
			else
			{
				valueListUpDown.HasImage = false;
			}
			valueListUpDown.HasText = (column.ColumnType == ColumnType.Text || column.ColumnType == ColumnType.ImageAndText || column.ColumnType == ColumnType.Link);
			try
			{
				valueListUpDown.Value = value;
				valueListUpDown.b(false);
			}
			catch
			{
			}
			valueListUpDown.BackColor = JNSD.a(grid, style);
			valueListUpDown.ForeColor = JNSD.b(grid, style);
			valueListUpDown.Font = JNSD.c(grid, style);
			valueListUpDown.MaxLength = column.MaxLength;
			valueListUpDown.CharacterCasing = column.CharacterCasing;
		}

		// Token: 0x06000E34 RID: 3636 RVA: 0x0005F3DC File Offset: 0x0005D5DC
		public override void InitEdit(char editChar)
		{
			this.a().a(editChar);
		}

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x06000E35 RID: 3637 RVA: 0x0005F3EA File Offset: 0x0005D5EA
		// (set) Token: 0x06000E36 RID: 3638 RVA: 0x0005F3F7 File Offset: 0x0005D5F7
		public override object Value
		{
			get
			{
				return this.a().Value;
			}
			set
			{
				this.a().Value = value;
			}
		}

		// Token: 0x06000E37 RID: 3639 RVA: 0x0005F405 File Offset: 0x0005D605
		protected override void OnUseThemesChanged()
		{
			if (base.b())
			{
				this.a().ControlThemedAreas = ControlThemedAreas.All;
				return;
			}
			this.a().ControlThemedAreas = ControlThemedAreas.None;
		}

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x06000E38 RID: 3640 RVA: 0x0005F429 File Offset: 0x0005D629
		public override TextBox EditTextBox
		{
			get
			{
				return this.a().TextBox;
			}
		}

		// Token: 0x06000E39 RID: 3641 RVA: 0x0005F438 File Offset: 0x0005D638
		public override void Destroy()
		{
			ValueListUpDown valueListUpDown = this.a();
			if (valueListUpDown != null)
			{
				valueListUpDown.ValueChanged -= this.a;
			}
			base.Destroy();
		}

		// Token: 0x06000E3A RID: 3642 RVA: 0x0005F467 File Offset: 0x0005D667
		private void a(object A_1, EventArgs A_2)
		{
			this.OnChange(A_2);
		}

		// Token: 0x06000E3B RID: 3643 RVA: 0x0005F470 File Offset: 0x0005D670
		public override void OnUpDownButtonClick(int button)
		{
			if (button == 1)
			{
				this.a().t();
				return;
			}
			this.a().u();
		}

		// Token: 0x06000E3C RID: 3644 RVA: 0x0005F48D File Offset: 0x0005D68D
		public override void OnButtonMouseUp()
		{
			this.a().v();
		}

		// Token: 0x06000E3D RID: 3645 RVA: 0x0005F49A File Offset: 0x0005D69A
		public override void ResumeUpDownRepeater()
		{
			this.a().x();
		}

		// Token: 0x06000E3E RID: 3646 RVA: 0x0005F4A7 File Offset: 0x0005D6A7
		public override void SuspendUpDownRepeater()
		{
			this.a().w();
		}

		// Token: 0x06000E3F RID: 3647 RVA: 0x0005F4B4 File Offset: 0x0005D6B4
		public override MaskEdit GetMaskEdit()
		{
			if (this.a() != null && this.a().TextBox is MaskEdit)
			{
				return (MaskEdit)this.a().TextBox;
			}
			return null;
		}

		// Token: 0x040004BB RID: 1211
		private EditType a;
	}
}
