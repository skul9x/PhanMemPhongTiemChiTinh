using System;
using System.Collections;
using System.Net;
using System.Text;
using log4net.Layout;

namespace log4net.Util.TypeConverters
{
	// Token: 0x0200006C RID: 108
	public sealed class ConverterRegistry
	{
		// Token: 0x060002DA RID: 730 RVA: 0x00008844 File Offset: 0x00007844
		private ConverterRegistry()
		{
		}

		// Token: 0x060002DB RID: 731 RVA: 0x0000884C File Offset: 0x0000784C
		static ConverterRegistry()
		{
			ConverterRegistry.AddConverter(typeof(bool), typeof(BooleanConverter));
			ConverterRegistry.AddConverter(typeof(Encoding), typeof(EncodingConverter));
			ConverterRegistry.AddConverter(typeof(Type), typeof(TypeConverter));
			ConverterRegistry.AddConverter(typeof(PatternLayout), typeof(PatternLayoutConverter));
			ConverterRegistry.AddConverter(typeof(PatternString), typeof(PatternStringConverter));
			ConverterRegistry.AddConverter(typeof(IPAddress), typeof(IPAddressConverter));
		}

		// Token: 0x060002DC RID: 732 RVA: 0x000088FC File Offset: 0x000078FC
		public static void AddConverter(Type destinationType, object converter)
		{
			if (destinationType != null && converter != null)
			{
				lock (ConverterRegistry.s_type2converter)
				{
					ConverterRegistry.s_type2converter[destinationType] = converter;
				}
			}
		}

		// Token: 0x060002DD RID: 733 RVA: 0x00008940 File Offset: 0x00007940
		public static void AddConverter(Type destinationType, Type converterType)
		{
			ConverterRegistry.AddConverter(destinationType, ConverterRegistry.CreateConverterInstance(converterType));
		}

		// Token: 0x060002DE RID: 734 RVA: 0x00008950 File Offset: 0x00007950
		public static IConvertTo GetConvertTo(Type sourceType, Type destinationType)
		{
			IConvertTo result;
			lock (ConverterRegistry.s_type2converter)
			{
				IConvertTo convertTo = ConverterRegistry.s_type2converter[sourceType] as IConvertTo;
				if (convertTo == null)
				{
					convertTo = (ConverterRegistry.GetConverterFromAttribute(sourceType) as IConvertTo);
					if (convertTo != null)
					{
						ConverterRegistry.s_type2converter[sourceType] = convertTo;
					}
				}
				result = convertTo;
			}
			return result;
		}

		// Token: 0x060002DF RID: 735 RVA: 0x000089B4 File Offset: 0x000079B4
		public static IConvertFrom GetConvertFrom(Type destinationType)
		{
			IConvertFrom result;
			lock (ConverterRegistry.s_type2converter)
			{
				IConvertFrom convertFrom = ConverterRegistry.s_type2converter[destinationType] as IConvertFrom;
				if (convertFrom == null)
				{
					convertFrom = (ConverterRegistry.GetConverterFromAttribute(destinationType) as IConvertFrom);
					if (convertFrom != null)
					{
						ConverterRegistry.s_type2converter[destinationType] = convertFrom;
					}
				}
				result = convertFrom;
			}
			return result;
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x00008A18 File Offset: 0x00007A18
		private static object GetConverterFromAttribute(Type destinationType)
		{
			object[] customAttributes = destinationType.GetCustomAttributes(typeof(TypeConverterAttribute), true);
			if (customAttributes != null && customAttributes.Length > 0)
			{
				TypeConverterAttribute typeConverterAttribute = customAttributes[0] as TypeConverterAttribute;
				if (typeConverterAttribute != null)
				{
					Type typeFromString = SystemInfo.GetTypeFromString(destinationType, typeConverterAttribute.ConverterTypeName, false, true);
					return ConverterRegistry.CreateConverterInstance(typeFromString);
				}
			}
			return null;
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x00008A64 File Offset: 0x00007A64
		private static object CreateConverterInstance(Type converterType)
		{
			if (converterType == null)
			{
				throw new ArgumentNullException("converterType", "CreateConverterInstance cannot create instance, converterType is null");
			}
			if (!typeof(IConvertFrom).IsAssignableFrom(converterType))
			{
				if (!typeof(IConvertTo).IsAssignableFrom(converterType))
				{
					goto IL_5E;
				}
			}
			try
			{
				return Activator.CreateInstance(converterType);
			}
			catch (Exception exception)
			{
				LogLog.Error("ConverterRegistry: Cannot CreateConverterInstance of type [" + converterType.FullName + "], Exception in call to Activator.CreateInstance", exception);
				goto IL_78;
			}
			IL_5E:
			LogLog.Error("ConverterRegistry: Cannot CreateConverterInstance of type [" + converterType.FullName + "], type does not implement IConvertFrom or IConvertTo");
			IL_78:
			return null;
		}

		// Token: 0x040000E8 RID: 232
		private static Hashtable s_type2converter = new Hashtable();
	}
}
