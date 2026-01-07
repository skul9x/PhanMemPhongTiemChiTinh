using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms.Design;
using Janus.Windows.GridEX.EditControls;

namespace Janus.Windows.GridEX.Design
{
	// Token: 0x020001A7 RID: 423
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public class ValueListEditor : UITypeEditor
	{
		// Token: 0x06001C17 RID: 7191 RVA: 0x000A8DE4 File Offset: 0x000A6FE4
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (context != null && context.Instance != null && provider != null)
			{
				this.a = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (this.a != null)
				{
					ValueListDesigner valueListDesigner = new ValueListDesigner();
					ValueListUpDown valueListUpDown = (ValueListUpDown)context.Instance;
					valueListDesigner.a(valueListUpDown.ValueList, null, valueListUpDown.ImageList);
					this.a.ShowDialog(valueListDesigner);
					context.OnComponentChanging();
					context.OnComponentChanged();
				}
			}
			return value;
		}

		// Token: 0x06001C18 RID: 7192 RVA: 0x000A8E62 File Offset: 0x000A7062
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.Modal;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x04000BED RID: 3053
		private IWindowsFormsEditorService a;
	}
}
