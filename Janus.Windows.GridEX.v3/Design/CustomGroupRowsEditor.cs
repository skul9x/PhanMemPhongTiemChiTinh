using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms.Design;

namespace Janus.Windows.GridEX.Design
{
	// Token: 0x02000179 RID: 377
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[Browsable(false)]
	public class CustomGroupRowsEditor : UITypeEditor
	{
		// Token: 0x06001A5B RID: 6747 RVA: 0x0009C688 File Offset: 0x0009A888
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (context != null && context.Instance != null && provider != null)
			{
				this.a = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (this.a != null)
				{
					GridEXCustomGroup gridEXCustomGroup = context.Instance as GridEXCustomGroup;
					if (gridEXCustomGroup != null)
					{
						JNSY jnsy = new JNSY();
						jnsy.a(gridEXCustomGroup.GroupRows);
						jnsy.ShowDialog();
						jnsy.Dispose();
					}
				}
			}
			return value;
		}

		// Token: 0x06001A5C RID: 6748 RVA: 0x0009C6F5 File Offset: 0x0009A8F5
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.Modal;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x04000AEC RID: 2796
		private IWindowsFormsEditorService a;
	}
}
