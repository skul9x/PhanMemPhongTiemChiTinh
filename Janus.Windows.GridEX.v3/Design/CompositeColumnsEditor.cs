using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Janus.Windows.GridEX.Design
{
	// Token: 0x02000195 RID: 405
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[Browsable(false)]
	public class CompositeColumnsEditor : UITypeEditor
	{
		// Token: 0x06001BDA RID: 7130 RVA: 0x000A6D74 File Offset: 0x000A4F74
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
						JNSZ jnsz = new JNSZ();
						jnsz.a(gridEXCustomGroup.a());
						jnsz.a(gridEXCustomGroup.CompositeColumns);
						if (jnsz.ShowDialog() == DialogResult.OK)
						{
							value = jnsz.c();
							if (value != null)
							{
								gridEXCustomGroup.CustomGroupType = CustomGroupType.CompositeColumns;
							}
						}
						jnsz.Dispose();
					}
				}
			}
			return value;
		}

		// Token: 0x06001BDB RID: 7131 RVA: 0x000A6E01 File Offset: 0x000A5001
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.Modal;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x04000BBA RID: 3002
		private IWindowsFormsEditorService a;
	}
}
