using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;

namespace Janus.Windows.Schedule.Design
{
	// Token: 0x02000044 RID: 68
	public class DateRangeConverter : TypeConverter
	{
		// Token: 0x060008E1 RID: 2273 RVA: 0x00046E71 File Offset: 0x00045071
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x060008E2 RID: 2274 RVA: 0x00046E8A File Offset: 0x0004508A
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(InstanceDescriptor) || base.CanConvertTo(context, destinationType);
		}

		// Token: 0x060008E3 RID: 2275 RVA: 0x00046EA4 File Offset: 0x000450A4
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

		// Token: 0x060008E4 RID: 2276 RVA: 0x00046F7C File Offset: 0x0004517C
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

		// Token: 0x060008E5 RID: 2277 RVA: 0x000470E2 File Offset: 0x000452E2
		public override object CreateInstance(ITypeDescriptorContext context, IDictionary propertyValues)
		{
			return new DateRange((DateTime)propertyValues[a.a("ᒼᓝᓊᓛᓝ")], (DateTime)propertyValues[a.a("ᒮᓗᓍ")]);
		}

		// Token: 0x060008E6 RID: 2278 RVA: 0x00047118 File Offset: 0x00045318
		public override bool GetCreateInstanceSupported(ITypeDescriptorContext context)
		{
			return true;
		}

		// Token: 0x060008E7 RID: 2279 RVA: 0x0004711C File Offset: 0x0004531C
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

		// Token: 0x060008E8 RID: 2280 RVA: 0x00047164 File Offset: 0x00045364
		public override bool GetPropertiesSupported(ITypeDescriptorContext context)
		{
			return true;
		}
	}
}
