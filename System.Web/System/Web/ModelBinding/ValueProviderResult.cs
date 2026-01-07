using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;

namespace System.Web.ModelBinding
{
	// Token: 0x0200066F RID: 1647
	[Serializable]
	public class ValueProviderResult
	{
		// Token: 0x0600505A RID: 20570 RVA: 0x000030B5 File Offset: 0x000012B5
		protected ValueProviderResult()
		{
		}

		// Token: 0x0600505B RID: 20571 RVA: 0x0011535B File Offset: 0x0011355B
		public ValueProviderResult(object rawValue, string attemptedValue, CultureInfo culture)
		{
			this.RawValue = rawValue;
			this.AttemptedValue = attemptedValue;
			this.Culture = culture;
		}

		// Token: 0x17001727 RID: 5927
		// (get) Token: 0x0600505C RID: 20572 RVA: 0x00115378 File Offset: 0x00113578
		// (set) Token: 0x0600505D RID: 20573 RVA: 0x00115380 File Offset: 0x00113580
		public string AttemptedValue { get; protected set; }

		// Token: 0x17001728 RID: 5928
		// (get) Token: 0x0600505E RID: 20574 RVA: 0x00115389 File Offset: 0x00113589
		// (set) Token: 0x0600505F RID: 20575 RVA: 0x001153A4 File Offset: 0x001135A4
		public CultureInfo Culture
		{
			get
			{
				if (this._instanceCulture == null)
				{
					this._instanceCulture = ValueProviderResult._staticCulture;
				}
				return this._instanceCulture;
			}
			protected set
			{
				this._instanceCulture = value;
			}
		}

		// Token: 0x17001729 RID: 5929
		// (get) Token: 0x06005060 RID: 20576 RVA: 0x001153AD File Offset: 0x001135AD
		// (set) Token: 0x06005061 RID: 20577 RVA: 0x001153B5 File Offset: 0x001135B5
		public object RawValue { get; protected set; }

		// Token: 0x06005062 RID: 20578 RVA: 0x001153C0 File Offset: 0x001135C0
		private static object ConvertSimpleType(CultureInfo culture, object value, Type destinationType)
		{
			if (value == null || destinationType.IsInstanceOfType(value))
			{
				return value;
			}
			string text = value as string;
			if (text != null && text.Trim().Length == 0)
			{
				return null;
			}
			TypeConverter converter = TypeDescriptor.GetConverter(destinationType);
			bool flag = converter.CanConvertFrom(value.GetType());
			if (!flag)
			{
				converter = TypeDescriptor.GetConverter(value.GetType());
			}
			if (flag || converter.CanConvertTo(destinationType))
			{
				object result;
				try
				{
					object obj = flag ? converter.ConvertFrom(null, culture, value) : converter.ConvertTo(null, culture, value, destinationType);
					result = obj;
				}
				catch (Exception innerException)
				{
					string message = string.Format(CultureInfo.CurrentCulture, SR.GetString("ValueProviderResult_ConversionThrew"), new object[]
					{
						value.GetType().FullName,
						destinationType.FullName
					});
					throw new InvalidOperationException(message, innerException);
				}
				return result;
			}
			if (destinationType.IsEnum && value is int)
			{
				return Enum.ToObject(destinationType, (int)value);
			}
			Type underlyingType = Nullable.GetUnderlyingType(destinationType);
			if (underlyingType != null)
			{
				return ValueProviderResult.ConvertSimpleType(culture, value, underlyingType);
			}
			string message2 = string.Format(CultureInfo.CurrentCulture, SR.GetString("ValueProviderResult_NoConverterExists"), new object[]
			{
				value.GetType().FullName,
				destinationType.FullName
			});
			throw new InvalidOperationException(message2);
		}

		// Token: 0x06005063 RID: 20579 RVA: 0x00115508 File Offset: 0x00113708
		public object ConvertTo(Type type)
		{
			return this.ConvertTo(type, null);
		}

		// Token: 0x06005064 RID: 20580 RVA: 0x00115514 File Offset: 0x00113714
		public virtual object ConvertTo(Type type, CultureInfo culture)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			CultureInfo culture2 = culture ?? this.Culture;
			return ValueProviderResult.UnwrapPossibleArrayType(culture2, this.RawValue, type);
		}

		// Token: 0x06005065 RID: 20581 RVA: 0x00115550 File Offset: 0x00113750
		private static object UnwrapPossibleArrayType(CultureInfo culture, object value, Type destinationType)
		{
			if (value == null || destinationType.IsInstanceOfType(value))
			{
				return value;
			}
			Array array = value as Array;
			if (destinationType.IsArray)
			{
				Type elementType = destinationType.GetElementType();
				if (array != null)
				{
					IList list = Array.CreateInstance(elementType, array.Length);
					for (int i = 0; i < array.Length; i++)
					{
						list[i] = ValueProviderResult.ConvertSimpleType(culture, array.GetValue(i), elementType);
					}
					return list;
				}
				object value2 = ValueProviderResult.ConvertSimpleType(culture, value, elementType);
				IList list2 = Array.CreateInstance(elementType, 1);
				list2[0] = value2;
				return list2;
			}
			else
			{
				if (array == null)
				{
					return ValueProviderResult.ConvertSimpleType(culture, value, destinationType);
				}
				if (array.Length > 0)
				{
					value = array.GetValue(0);
					return ValueProviderResult.ConvertSimpleType(culture, value, destinationType);
				}
				return null;
			}
		}

		// Token: 0x04002ABB RID: 10939
		private static readonly CultureInfo _staticCulture = CultureInfo.InvariantCulture;

		// Token: 0x04002ABC RID: 10940
		private CultureInfo _instanceCulture;
	}
}
