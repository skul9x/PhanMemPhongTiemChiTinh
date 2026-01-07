using System;
using System.ComponentModel;
using System.Globalization;
using Janus.Windows.UI.CommandBars;

namespace Janus.Windows.UI.Design
{
	// Token: 0x02000187 RID: 391
	public class ContextMenuConverter : TypeConverter
	{
		// Token: 0x06001F0A RID: 7946 RVA: 0x000C3690 File Offset: 0x000C1890
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(string) || base.CanConvertTo(context, destinationType);
		}

		// Token: 0x06001F0B RID: 7947 RVA: 0x000C36AC File Offset: 0x000C18AC
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (value == null)
			{
				return a.a("ᒑᓗᓘᓗᓎᒒ");
			}
			if (value.GetType() == typeof(UIContextMenu))
			{
				UIContextMenu uicontextMenu = (UIContextMenu)value;
				return uicontextMenu.Key;
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}
