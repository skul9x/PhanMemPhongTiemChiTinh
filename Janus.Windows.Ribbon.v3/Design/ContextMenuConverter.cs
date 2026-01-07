using System;
using System.ComponentModel;
using System.Globalization;

namespace Janus.Windows.Ribbon.Design
{
	// Token: 0x02000068 RID: 104
	public class ContextMenuConverter : TypeConverter
	{
		// Token: 0x06000A5D RID: 2653 RVA: 0x00044B5D File Offset: 0x00042D5D
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(string) || base.CanConvertTo(context, destinationType);
		}

		// Token: 0x06000A5E RID: 2654 RVA: 0x00044B78 File Offset: 0x00042D78
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (value == null)
			{
				return a.a("ᒑᓗᓘᓗᓎᒒ");
			}
			if (value.GetType() == typeof(RibbonContextMenu))
			{
				RibbonContextMenu ribbonContextMenu = (RibbonContextMenu)value;
				return ribbonContextMenu.Key;
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}
