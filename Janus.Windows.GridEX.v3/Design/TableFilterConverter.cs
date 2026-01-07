using System;
using System.ComponentModel;
using System.Globalization;

namespace Janus.Windows.GridEX.Design
{
	// Token: 0x0200018B RID: 395
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[Browsable(false)]
	public class TableFilterConverter : TypeConverter
	{
		// Token: 0x06001B59 RID: 7001 RVA: 0x000A264D File Offset: 0x000A084D
		public override bool CanConvertTo(ITypeDescriptorContext context, Type type)
		{
			return type == typeof(string) || base.CanConvertTo(type);
		}

		// Token: 0x06001B5A RID: 7002 RVA: 0x000A2668 File Offset: 0x000A0868
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (value is GridEXFilterCondition)
			{
				return ((GridEXFilterCondition)value).ToString();
			}
			if (value is GridEXStoredFilter)
			{
				GridEXStoredFilter gridEXStoredFilter = (GridEXStoredFilter)value;
				return string.Concat(new object[]
				{
					a.a("ᓄ"),
					gridEXStoredFilter.a().IndexOf(gridEXStoredFilter),
					a.a("ᓆᒉᒖᒉᒐ"),
					gridEXStoredFilter.Key,
					a.a("ᒐ")
				});
			}
			return a.a("ᒑᓗᓘᓗᓎᒒ");
		}
	}
}
