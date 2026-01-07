using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Janus.Windows.Schedule.Design
{
	// Token: 0x02000094 RID: 148
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class DateTimeEditor : UITypeEditor
	{
		// Token: 0x06000D4E RID: 3406 RVA: 0x0006202C File Offset: 0x0006022C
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

		// Token: 0x06000D4F RID: 3407 RVA: 0x000620D6 File Offset: 0x000602D6
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.DropDown;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x06000D50 RID: 3408 RVA: 0x000620EC File Offset: 0x000602EC
		private void a(object A_1, MouseEventArgs A_2)
		{
			if (this.a != null && this.a.a(A_2.X, A_2.Y, false) != null)
			{
				this.a.CloseDropDown();
			}
		}

		// Token: 0x0400061D RID: 1565
		private IWindowsFormsEditorService a;

		// Token: 0x0400061E RID: 1566
		private Calendar a;
	}
}
