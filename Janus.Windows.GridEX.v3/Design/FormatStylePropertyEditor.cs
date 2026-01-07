using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using Janus.Windows.GridEX.Internal;

namespace Janus.Windows.GridEX.Design
{
	// Token: 0x02000058 RID: 88
	public class FormatStylePropertyEditor : UITypeEditor
	{
		// Token: 0x06000E93 RID: 3731 RVA: 0x000605F4 File Offset: 0x0005E7F4
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (context != null && context.Instance != null && provider != null)
			{
				this.a = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (this.a != null)
				{
					JNSDW jnsdw = new JNSDW();
					jnsdw.CreateControl();
					object obj = context.Instance;
					if (obj is ICustomTypeDescriptor)
					{
						obj = ((ICustomTypeDescriptor)obj).GetPropertyOwner(context.PropertyDescriptor);
					}
					if (!(obj is IFormatStyleOwner))
					{
						return value;
					}
					jnsdw.a(((IFormatStyleOwner)obj).GridEX.FormatStyles);
					jnsdw.a((GridEXFormatStyle)value);
					this.a.ShowDialog(jnsdw);
					if (jnsdw.DialogResult == DialogResult.OK)
					{
						return jnsdw.c();
					}
				}
			}
			return value;
		}

		// Token: 0x06000E94 RID: 3732 RVA: 0x000606B4 File Offset: 0x0005E8B4
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.Modal;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x040004D8 RID: 1240
		private IWindowsFormsEditorService a;
	}
}
