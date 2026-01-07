using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Janus.Windows.TimeLine.Design
{
	// Token: 0x02000059 RID: 89
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class DateTimeEditor : UITypeEditor
	{
		// Token: 0x0600089E RID: 2206 RVA: 0x000320BC File Offset: 0x000302BC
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
					this.a.CurrentDate = (DateTime)value;
					this.a.DropDownControl(this.a);
					value = this.a.CurrentDate;
				}
			}
			return value;
		}

		// Token: 0x0600089F RID: 2207 RVA: 0x00032166 File Offset: 0x00030366
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.DropDown;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x060008A0 RID: 2208 RVA: 0x0003217C File Offset: 0x0003037C
		private void a(object A_1, MouseEventArgs A_2)
		{
			if (this.a != null && this.a.a(A_2.X, A_2.Y, false) != null)
			{
				this.a.CloseDropDown();
			}
		}

		// Token: 0x04000385 RID: 901
		private IWindowsFormsEditorService a;

		// Token: 0x04000386 RID: 902
		private Calendar a;
	}
}
