using System;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.GridEX.EditControls
{
	// Token: 0x0200004B RID: 75
	internal class JNSDU : JNSBD
	{
		// Token: 0x06000DF4 RID: 3572 RVA: 0x0005E873 File Offset: 0x0005CA73
		internal JNSDU(JNSD editContainer) : base(editContainer)
		{
		}

		// Token: 0x06000DF5 RID: 3573 RVA: 0x0005E87C File Offset: 0x0005CA7C
		private new JNSCW a()
		{
			return (JNSCW)this.EditControl;
		}

		// Token: 0x06000DF6 RID: 3574 RVA: 0x0005E889 File Offset: 0x0005CA89
		public override void InitEdit(char editChar)
		{
			this.a().a(editChar);
		}

		// Token: 0x06000DF7 RID: 3575 RVA: 0x0005E898 File Offset: 0x0005CA98
		public override void StartEdit(GridEX grid, GridEXColumn column, GridEXFormatStyle style, object value, Image image, bool capture, Control control, bool isFilterCell)
		{
			base.StartEdit(grid, column, style, value, image, capture, control, isFilterCell);
			JNSCW jnscw = this.a();
			jnscw.BackColor = JNSD.a(grid, style);
			jnscw.ForeColor = JNSD.b(grid, style);
			jnscw.d(grid.View == View.TableView);
			jnscw.a(base.a());
			if (column.ActAsSelector && grid.RowCheckStateBehavior == RowCheckStateBehavior.CheckStateDependsOnChild)
			{
				jnscw.c(RowCheckState.Mixed);
				jnscw.d(RowCheckState.Checked);
				jnscw.e(RowCheckState.Unchecked);
				jnscw.e(false);
				jnscw.g = true;
			}
			else
			{
				jnscw.c(column.CheckBoxNullValue);
				jnscw.e(column.CheckBoxTriState);
				jnscw.d(column.CheckBoxTrueValue);
				jnscw.e(column.CheckBoxFalseValue);
				jnscw.g = false;
			}
			jnscw.b(value);
			jnscw.a(base.b());
		}

		// Token: 0x06000DF8 RID: 3576 RVA: 0x0005E984 File Offset: 0x0005CB84
		public override void ToggleCheckBoxValue()
		{
			this.a().f();
		}

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x06000DF9 RID: 3577 RVA: 0x0005E991 File Offset: 0x0005CB91
		// (set) Token: 0x06000DFA RID: 3578 RVA: 0x0005E99E File Offset: 0x0005CB9E
		public override object Value
		{
			get
			{
				return this.a().a();
			}
			set
			{
				this.a().a(value);
			}
		}

		// Token: 0x06000DFB RID: 3579 RVA: 0x0005E9AC File Offset: 0x0005CBAC
		protected override Control CreateEditControl()
		{
			if (base.a() != null)
			{
				JNSCW jnscw = new JNSCW(base.a());
				jnscw.c(new EventHandler(this.a));
				jnscw.a(base.a());
				return jnscw;
			}
			return null;
		}

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x06000DFC RID: 3580 RVA: 0x0005E9EE File Offset: 0x0005CBEE
		// (set) Token: 0x06000DFD RID: 3581 RVA: 0x0005E9F1 File Offset: 0x0005CBF1
		public override EditType EditType
		{
			get
			{
				return EditType.CheckBox;
			}
			set
			{
				if (value != EditType.CheckBox)
				{
					throw new InvalidOperationException();
				}
			}
		}

		// Token: 0x06000DFE RID: 3582 RVA: 0x0005E9FD File Offset: 0x0005CBFD
		protected override void OnUseThemesChanged()
		{
			if (this.a() != null)
			{
				this.a().a(base.b());
			}
		}

		// Token: 0x06000DFF RID: 3583 RVA: 0x0005EA18 File Offset: 0x0005CC18
		public override void Destroy()
		{
			if (this.a() != null)
			{
				this.a().d(new EventHandler(this.a));
			}
			base.Destroy();
		}

		// Token: 0x06000E00 RID: 3584 RVA: 0x0005EA3F File Offset: 0x0005CC3F
		private void a(object A_1, EventArgs A_2)
		{
			this.OnChange(A_2);
		}

		// Token: 0x06000E01 RID: 3585 RVA: 0x0005EA48 File Offset: 0x0005CC48
		protected override void OnControlStyleChanged()
		{
			if (this.a() != null)
			{
				this.a().a(base.a());
			}
		}
	}
}
