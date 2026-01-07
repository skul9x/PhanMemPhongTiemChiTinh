using System;
using System.ComponentModel;
using System.Globalization;

namespace Janus.Windows.TimeLine.Design
{
	// Token: 0x02000053 RID: 83
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[Browsable(false)]
	public class FilterConditionConverter : TypeConverter
	{
		// Token: 0x0600085F RID: 2143 RVA: 0x000313A1 File Offset: 0x0002F5A1
		public override bool CanConvertTo(ITypeDescriptorContext context, Type type)
		{
			return type == typeof(string) || base.CanConvertTo(type);
		}

		// Token: 0x06000860 RID: 2144 RVA: 0x000313BC File Offset: 0x0002F5BC
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (value == null)
			{
				return a.a("ᒑᓗᓘᓗᓎᒒ");
			}
			TimeLineFilterCondition timeLineFilterCondition = (TimeLineFilterCondition)value;
			return timeLineFilterCondition.ToString();
		}
	}
}
