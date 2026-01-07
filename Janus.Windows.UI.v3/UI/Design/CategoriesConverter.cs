using System;
using System.ComponentModel;
using System.Globalization;
using Janus.Windows.UI.CommandBars;

namespace Janus.Windows.UI.Design
{
	// Token: 0x0200010E RID: 270
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public class CategoriesConverter : TypeConverter
	{
		// Token: 0x06001B51 RID: 6993 RVA: 0x000AF6C7 File Offset: 0x000AD8C7
		public override bool CanConvertTo(ITypeDescriptorContext context, Type type)
		{
			return type == typeof(string) || base.CanConvertTo(context, type);
		}

		// Token: 0x06001B52 RID: 6994 RVA: 0x000AF6E0 File Offset: 0x000AD8E0
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (value == null)
			{
				return a.a("ᒑᓗᓘᓗᓎᒒ");
			}
			if (value.GetType() == typeof(UICommandCategory))
			{
				UICommandCategory uicommandCategory = (UICommandCategory)value;
				return uicommandCategory.CategoryName;
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}
