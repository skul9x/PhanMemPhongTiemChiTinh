using System;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.GridEX.Internal;

namespace Janus.Windows.GridEX.EditControls
{
	// Token: 0x0200004D RID: 77
	internal class JNSEJ : JNSBD
	{
		// Token: 0x06000E1A RID: 3610 RVA: 0x0005EE6A File Offset: 0x0005D06A
		internal JNSEJ(JNSD editContainer) : base(editContainer)
		{
		}

		// Token: 0x06000E1B RID: 3611 RVA: 0x0005EE73 File Offset: 0x0005D073
		private new IntegerUpDown a()
		{
			return (IntegerUpDown)this.EditControl;
		}

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x06000E1C RID: 3612 RVA: 0x0005EE80 File Offset: 0x0005D080
		public override bool HandlesMouseWheel
		{
			get
			{
				return this.a().c();
			}
		}

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x06000E1D RID: 3613 RVA: 0x0005EE90 File Offset: 0x0005D090
		public override bool IsValid
		{
			get
			{
				return JNSDI.a(this.a().BindableValue) || (this.a().Value >= this.a().Minimum && this.a().Value <= this.a().Maximum);
			}
		}

		// Token: 0x06000E1E RID: 3614 RVA: 0x0005EEE8 File Offset: 0x0005D0E8
		protected override Control CreateEditControl()
		{
			IntegerUpDown integerUpDown = new IntegerUpDown();
			integerUpDown.ValueChanged += this.a;
			return integerUpDown;
		}

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x06000E1F RID: 3615 RVA: 0x0005EF0E File Offset: 0x0005D10E
		// (set) Token: 0x06000E20 RID: 3616 RVA: 0x0005EF18 File Offset: 0x0005D118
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
				case EditType.IntegerUpDown:
					this.a().UpDownStyle = UpDownStyle.UpDownList;
					return;
				case EditType.IntegerUpDownCombo:
					this.a().UpDownStyle = UpDownStyle.UpDownCombo;
					return;
				default:
					throw new InvalidOperationException();
				}
			}
		}

		// Token: 0x06000E21 RID: 3617 RVA: 0x0005EF68 File Offset: 0x0005D168
		public override void StartEdit(GridEX grid, GridEXColumn column, GridEXFormatStyle style, object value, Image image, bool capture, Control control, bool isFilterCell)
		{
			base.StartEdit(grid, column, style, value, image, capture, control, isFilterCell);
			IntegerUpDown integerUpDown = this.a();
			integerUpDown.AutoSize = false;
			integerUpDown.a(false);
			integerUpDown.b(false);
			integerUpDown.AutoSize = false;
			integerUpDown.BorderStyle = BorderStyle.None;
			this.OnUseThemesChanged();
			if (column.TextAlignment != TextAlignment.Empty)
			{
				integerUpDown.TextAlignment = column.TextAlignment;
			}
			else
			{
				integerUpDown.TextAlignment = style.TextAlignment;
			}
			if (integerUpDown.Maximum < column.UpDownMinimum)
			{
				integerUpDown.Maximum = column.UpDownMaximum;
				integerUpDown.Minimum = column.UpDownMinimum;
			}
			else
			{
				integerUpDown.Minimum = column.UpDownMinimum;
				integerUpDown.Maximum = column.UpDownMaximum;
			}
			integerUpDown.Increment = column.UpDownIncrement;
			integerUpDown.NullBehavior = NumericEditNullBehavior.AllowNull;
			integerUpDown.ImageHorizontalAlignment = style.ImageHorizontalAlignment;
			integerUpDown.ImageVerticalAlignment = style.ImageVerticalAlignment;
			integerUpDown.Image = image;
			integerUpDown.ImageList = grid.ag();
			if (column.ColumnType == ColumnType.Image || column.ColumnType == ColumnType.ImageAndText)
			{
				integerUpDown.HasImage = true;
			}
			else
			{
				integerUpDown.HasImage = false;
			}
			integerUpDown.HasText = (column.ColumnType == ColumnType.Text || column.ColumnType == ColumnType.ImageAndText || column.ColumnType == ColumnType.Link);
			try
			{
				integerUpDown.a(value);
			}
			catch
			{
			}
			integerUpDown.BackColor = JNSD.a(grid, style);
			integerUpDown.ForeColor = JNSD.b(grid, style);
			integerUpDown.Font = JNSD.c(grid, style);
			integerUpDown.MaxLength = column.MaxLength;
		}

		// Token: 0x06000E22 RID: 3618 RVA: 0x0005F0F0 File Offset: 0x0005D2F0
		public override void InitEdit(char editChar)
		{
			this.a().a(editChar);
		}

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x06000E23 RID: 3619 RVA: 0x0005F0FE File Offset: 0x0005D2FE
		// (set) Token: 0x06000E24 RID: 3620 RVA: 0x0005F10B File Offset: 0x0005D30B
		public override object Value
		{
			get
			{
				return this.a().BindableValue;
			}
			set
			{
				this.a().BindableValue = value;
			}
		}

		// Token: 0x06000E25 RID: 3621 RVA: 0x0005F119 File Offset: 0x0005D319
		protected override void OnUseThemesChanged()
		{
			if (base.b())
			{
				this.a().ControlThemedAreas = ControlThemedAreas.All;
				return;
			}
			this.a().ControlThemedAreas = ControlThemedAreas.None;
		}

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x06000E26 RID: 3622 RVA: 0x0005F13D File Offset: 0x0005D33D
		public override TextBox EditTextBox
		{
			get
			{
				return this.a().TextBox;
			}
		}

		// Token: 0x06000E27 RID: 3623 RVA: 0x0005F14C File Offset: 0x0005D34C
		public override void Destroy()
		{
			IntegerUpDown integerUpDown = this.a();
			if (integerUpDown != null)
			{
				integerUpDown.ValueChanged -= this.a;
			}
			base.Destroy();
		}

		// Token: 0x06000E28 RID: 3624 RVA: 0x0005F17B File Offset: 0x0005D37B
		private void a(object A_1, EventArgs A_2)
		{
			this.OnChange(A_2);
		}

		// Token: 0x06000E29 RID: 3625 RVA: 0x0005F184 File Offset: 0x0005D384
		public override void OnUpDownButtonClick(int button)
		{
			if (button == 1)
			{
				this.a().t();
				return;
			}
			this.a().u();
		}

		// Token: 0x06000E2A RID: 3626 RVA: 0x0005F1A1 File Offset: 0x0005D3A1
		public override void OnButtonMouseUp()
		{
			this.a().v();
		}

		// Token: 0x06000E2B RID: 3627 RVA: 0x0005F1AE File Offset: 0x0005D3AE
		public override void ResumeUpDownRepeater()
		{
			this.a().x();
		}

		// Token: 0x06000E2C RID: 3628 RVA: 0x0005F1BB File Offset: 0x0005D3BB
		public override void SuspendUpDownRepeater()
		{
			this.a().w();
		}

		// Token: 0x040004BA RID: 1210
		private EditType a;
	}
}
