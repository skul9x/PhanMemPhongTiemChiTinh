using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;

namespace Janus.Windows.TimeLine.Design
{
	// Token: 0x020000BC RID: 188
	public class DateRangeConverter : TypeConverter
	{
		// Token: 0x06000BF6 RID: 3062 RVA: 0x00047E77 File Offset: 0x00046077
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x06000BF7 RID: 3063 RVA: 0x00047E90 File Offset: 0x00046090
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(InstanceDescriptor) || base.CanConvertTo(context, destinationType);
		}

		// Token: 0x06000BF8 RID: 3064 RVA: 0x00047EAC File Offset: 0x000460AC
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value is string)
			{
				string text = (string)value;
				if (text.Length == 0)
				{
					return null;
				}
				char c = culture.TextInfo.ListSeparator[0];
				char[] separator = new char[]
				{
					c
				};
				string[] array = text.Split(separator);
				DateTime[] array2 = new DateTime[array.Length];
				TypeConverter converter = TypeDescriptor.GetConverter(typeof(DateTime));
				for (int i = 0; i < array2.Length; i++)
				{
					array2[i] = (DateTime)converter.ConvertFromString(context, culture, array[i]);
				}
				if (array2.Length == 2)
				{
					return new DateRange(array2[0], array2[1]);
				}
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x06000BF9 RID: 3065 RVA: 0x00047F84 File Offset: 0x00046184
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == null)
			{
				throw new ArgumentNullException(a.a("ᓍᓎᓜᓝᓒᓗᓊᓝᓒᓘᓗᒽᓢᓙᓎ"));
			}
			if (destinationType == typeof(string) && value is DateRange)
			{
				DateRange dateRange = (DateRange)value;
				if (culture == null)
				{
					culture = CultureInfo.CurrentCulture;
				}
				string separator = culture.TextInfo.ListSeparator + a.a("ᒉ");
				TypeConverter converter = TypeDescriptor.GetConverter(typeof(DateTime));
				string[] array = new string[2];
				int num = 0;
				array[num++] = converter.ConvertToString(context, culture, dateRange.Start);
				array[num++] = converter.ConvertToString(context, culture, dateRange.End);
				return string.Join(separator, array);
			}
			if (destinationType == typeof(InstanceDescriptor) && value is DateRange)
			{
				DateRange dateRange2 = (DateRange)value;
				Type[] types = new Type[]
				{
					typeof(DateTime),
					typeof(DateTime)
				};
				ConstructorInfo constructor = typeof(DateRange).GetConstructor(types);
				if (constructor != null)
				{
					object[] arguments = new object[]
					{
						dateRange2.Start,
						dateRange2.End
					};
					return new InstanceDescriptor(constructor, arguments);
				}
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}

		// Token: 0x06000BFA RID: 3066 RVA: 0x000480EA File Offset: 0x000462EA
		public override object CreateInstance(ITypeDescriptorContext context, IDictionary propertyValues)
		{
			return new DateRange((DateTime)propertyValues[a.a("ᒼᓝᓊᓛᓝ")], (DateTime)propertyValues[a.a("ᒮᓗᓍ")]);
		}

		// Token: 0x06000BFB RID: 3067 RVA: 0x00048120 File Offset: 0x00046320
		public override bool GetCreateInstanceSupported(ITypeDescriptorContext context)
		{
			return true;
		}

		// Token: 0x06000BFC RID: 3068 RVA: 0x00048124 File Offset: 0x00046324
		public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value, Attribute[] attributes)
		{
			PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(typeof(DateRange), attributes);
			string[] names = new string[]
			{
				a.a("ᒼᓝᓊᓛᓝ"),
				a.a("ᒮᓗᓍ")
			};
			return properties.Sort(names);
		}

		// Token: 0x06000BFD RID: 3069 RVA: 0x0004816C File Offset: 0x0004636C
		public override bool GetPropertiesSupported(ITypeDescriptorContext context)
		{
			return true;
		}
	}
}
