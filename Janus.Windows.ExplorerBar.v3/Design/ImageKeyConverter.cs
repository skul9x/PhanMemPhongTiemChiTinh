using System;
using System.ComponentModel;
using System.Globalization;

namespace Janus.Windows.ExplorerBar.Design
{
	// Token: 0x02000048 RID: 72
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[Browsable(false)]
	public class ImageKeyConverter : TypeConverter
	{
		// Token: 0x060004F3 RID: 1267 RVA: 0x0001C73F File Offset: 0x0001A93F
		public override bool CanConvertTo(ITypeDescriptorContext context, Type type)
		{
			return type == typeof(string) || base.CanConvertTo(type);
		}

		// Token: 0x060004F4 RID: 1268 RVA: 0x0001C757 File Offset: 0x0001A957
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (value == null || (string)value == a.a(""))
			{
				return a.a("ᒑᓗᓘᓗᓎᒒ");
			}
			return (string)value;
		}
	}
}
