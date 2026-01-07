using System;
using System.ComponentModel;
using System.Globalization;

namespace Janus.Windows.TimeLine.Design
{
	// Token: 0x020000CD RID: 205
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[Browsable(false)]
	public class FieldConverter : TypeConverter
	{
		// Token: 0x06000C41 RID: 3137 RVA: 0x000496D0 File Offset: 0x000478D0
		public override bool CanConvertTo(ITypeDescriptorContext context, Type type)
		{
			return type == typeof(string) || base.CanConvertTo(type);
		}

		// Token: 0x06000C42 RID: 3138 RVA: 0x000496E8 File Offset: 0x000478E8
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (value == null)
			{
				return a.a("ᒑᓗᓘᓗᓎᒒ");
			}
			TimeLineField timeLineField = (TimeLineField)value;
			return string.Concat(new object[]
			{
				a.a("ᓄ"),
				timeLineField.Index,
				a.a("ᓆᒉᒖᒉᒐ"),
				timeLineField.Key,
				a.a("ᒐ")
			});
		}
	}
}
