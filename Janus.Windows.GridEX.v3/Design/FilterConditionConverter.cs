using System;
using System.ComponentModel;
using System.Globalization;

namespace Janus.Windows.GridEX.Design
{
	// Token: 0x020001A0 RID: 416
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[Browsable(false)]
	public class FilterConditionConverter : TypeConverter
	{
		// Token: 0x06001BFA RID: 7162 RVA: 0x000A8203 File Offset: 0x000A6403
		public override bool CanConvertTo(ITypeDescriptorContext context, Type type)
		{
			return type == typeof(string) || base.CanConvertTo(type);
		}

		// Token: 0x06001BFB RID: 7163 RVA: 0x000A821C File Offset: 0x000A641C
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (value == null)
			{
				return a.a("ᒑᓗᓘᓗᓎᒒ");
			}
			GridEXFilterCondition gridEXFilterCondition = (GridEXFilterCondition)value;
			return gridEXFilterCondition.ToString();
		}
	}
}
