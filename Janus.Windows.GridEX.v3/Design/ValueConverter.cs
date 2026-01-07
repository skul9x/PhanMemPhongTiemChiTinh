using System;
using System.ComponentModel;
using System.Globalization;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.GridEX.Design
{
	// Token: 0x020001A8 RID: 424
	public class ValueConverter : TypeConverter
	{
		// Token: 0x06001C1A RID: 7194 RVA: 0x000A8E80 File Offset: 0x000A7080
		public override bool CanConvertTo(ITypeDescriptorContext context, Type type)
		{
			return type == typeof(string) || base.CanConvertTo(type);
		}

		// Token: 0x06001C1B RID: 7195 RVA: 0x000A8E98 File Offset: 0x000A7098
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (value == null)
			{
				return a.a("");
			}
			return value.ToString();
		}

		// Token: 0x06001C1C RID: 7196 RVA: 0x000A8EAE File Offset: 0x000A70AE
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(sourceType);
		}

		// Token: 0x06001C1D RID: 7197 RVA: 0x000A8EC8 File Offset: 0x000A70C8
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (!(value is string) || !((string)value == a.a("")))
			{
				if (value is string)
				{
					string text = '"'.ToString();
					text += '"';
					if ((string)value == text)
					{
						value = a.a("");
					}
					if (context != null && context.Instance is GridEXColumn)
					{
						GridEXColumn gridEXColumn = (GridEXColumn)context.Instance;
						if (gridEXColumn.Type != null && gridEXColumn.Type != typeof(object))
						{
							return PropertyValue.ConvertValue((string)value, gridEXColumn.Type);
						}
					}
				}
				return value;
			}
			if (context == null || context.PropertyDescriptor == null)
			{
				return null;
			}
			if (context.PropertyDescriptor.Name == a.a("ᒬᓑᓎᓌᓔᒫᓘᓡᒽᓛᓞᓎᒿᓊᓕᓞᓎ"))
			{
				return true;
			}
			if (context.PropertyDescriptor.Name == a.a("ᒬᓑᓎᓌᓔᒫᓘᓡᒯᓊᓕᓜᓎᒿᓊᓕᓞᓎ"))
			{
				return false;
			}
			return null;
		}
	}
}
