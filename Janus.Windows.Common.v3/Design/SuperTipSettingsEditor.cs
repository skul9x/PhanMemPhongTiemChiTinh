using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing.Design;
using System.Windows.Forms;

namespace Janus.Windows.Common.Design
{
	// Token: 0x0200000F RID: 15
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public class SuperTipSettingsEditor : UITypeEditor
	{
		// Token: 0x060000D7 RID: 215 RVA: 0x00005194 File Offset: 0x00004194
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.Modal;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x000051AC File Offset: 0x000041AC
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (context != null && context.Instance != null && provider != null)
			{
				IExtenderListService extenderListService = provider.GetService(typeof(IExtenderListService)) as IExtenderListService;
				JanusSuperTip janusSuperTip = null;
				if (extenderListService != null)
				{
					IExtenderProvider[] extenderProviders = extenderListService.GetExtenderProviders();
					string text = context.PropertyDescriptor.DisplayName;
					text = text.ToUpper();
					foreach (IExtenderProvider extenderProvider in extenderProviders)
					{
						janusSuperTip = (extenderProvider as JanusSuperTip);
						if (janusSuperTip != null && text.EndsWith(janusSuperTip.Site.Name.ToUpper()))
						{
							break;
						}
					}
				}
				JNSK jnsk = new JNSK();
				SuperTipSettings superTipSettings = value as SuperTipSettings;
				if (superTipSettings == null)
				{
					superTipSettings = new SuperTipSettings();
				}
				if (janusSuperTip == null)
				{
					janusSuperTip = new JanusSuperTip();
					janusSuperTip.ImageList = superTipSettings.ImageListProvider.ImageList;
				}
				if (jnsk.a(context, provider, janusSuperTip, superTipSettings) == DialogResult.OK)
				{
					value = superTipSettings;
					if (context.OnComponentChanging())
					{
						context.OnComponentChanged();
					}
				}
				return value;
			}
			return value;
		}
	}
}
