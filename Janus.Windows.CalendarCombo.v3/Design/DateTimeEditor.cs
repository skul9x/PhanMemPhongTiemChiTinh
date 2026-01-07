using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Janus.Windows.CalendarCombo.Design
{
	// Token: 0x02000041 RID: 65
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class DateTimeEditor : UITypeEditor
	{
		// Token: 0x060003CF RID: 975 RVA: 0x000153A4 File Offset: 0x000135A4
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (context != null && context.Instance != null && provider != null)
			{
				this.a = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (this.a != null)
				{
					this.a = new Calendar();
					this.a.MouseUp += this.a;
					this.a.BorderStyle = BorderStyle.None;
					this.a.e((DateTime)value);
					this.a.DropDownControl(this.a);
					value = this.a.v();
				}
			}
			return value;
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x0001544E File Offset: 0x0001364E
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.DropDown;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x00015464 File Offset: 0x00013664
		private void a(object A_1, MouseEventArgs A_2)
		{
			if (this.a != null && this.a.a(A_2.X, A_2.Y, false) != null)
			{
				this.a.CloseDropDown();
			}
		}

		// Token: 0x040001E7 RID: 487
		private IWindowsFormsEditorService a;

		// Token: 0x040001E8 RID: 488
		private Calendar a;
	}
}
