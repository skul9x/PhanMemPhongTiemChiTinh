using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;

namespace System.Windows.Forms
{
	/// <summary>Provides a type converter to convert <see cref="T:System.Windows.Forms.Padding" /> values to and from various other representations.</summary>
	// Token: 0x02000316 RID: 790
	public class PaddingConverter : TypeConverter
	{
		/// <summary>Returns whether this converter can convert an object of one type to the type of this converter.</summary>
		/// <returns>true if this object can perform the conversion; otherwise, false.</returns>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that provides a format context.</param>
		/// <param name="sourceType">A <see cref="T:System.Type" /> that represents the type you wish to convert from.</param>
		// Token: 0x06003250 RID: 12880 RVA: 0x000C2238 File Offset: 0x000C0438
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		/// <param name="context"></param>
		/// <param name="destinationType"></param>
		// Token: 0x06003251 RID: 12881 RVA: 0x0002792C File Offset: 0x00025B2C
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(InstanceDescriptor) || base.CanConvertTo(context, destinationType);
		}

		/// <param name="context"></param>
		/// <param name="culture"></param>
		/// <param name="value"></param>
		// Token: 0x06003252 RID: 12882 RVA: 0x000E1F1C File Offset: 0x000E011C
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			string text = value as string;
			if (text == null)
			{
				return base.ConvertFrom(context, culture, value);
			}
			text = text.Trim();
			if (text.Length == 0)
			{
				return null;
			}
			if (culture == null)
			{
				culture = CultureInfo.CurrentCulture;
			}
			char c = culture.TextInfo.ListSeparator[0];
			string[] array = text.Split(new char[]
			{
				c
			});
			int[] array2 = new int[array.Length];
			TypeConverter converter = TypeDescriptor.GetConverter(typeof(int));
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i] = (int)converter.ConvertFromString(context, culture, array[i]);
			}
			if (array2.Length == 4)
			{
				return new Padding(array2[0], array2[1], array2[2], array2[3]);
			}
			throw new ArgumentException(SR.GetString("TextParseFailedFormat", new object[]
			{
				"value",
				text,
				"left, top, right, bottom"
			}));
		}

		/// <param name="context"></param>
		/// <param name="culture"></param>
		/// <param name="value"></param>
		/// <param name="destinationType"></param>
		// Token: 0x06003253 RID: 12883 RVA: 0x000E2008 File Offset: 0x000E0208
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == null)
			{
				throw new ArgumentNullException("destinationType");
			}
			if (value is Padding)
			{
				if (destinationType == typeof(string))
				{
					Padding padding = (Padding)value;
					if (culture == null)
					{
						culture = CultureInfo.CurrentCulture;
					}
					string separator = culture.TextInfo.ListSeparator + " ";
					TypeConverter converter = TypeDescriptor.GetConverter(typeof(int));
					string[] array = new string[4];
					int num = 0;
					array[num++] = converter.ConvertToString(context, culture, padding.Left);
					array[num++] = converter.ConvertToString(context, culture, padding.Top);
					array[num++] = converter.ConvertToString(context, culture, padding.Right);
					array[num++] = converter.ConvertToString(context, culture, padding.Bottom);
					return string.Join(separator, array);
				}
				if (destinationType == typeof(InstanceDescriptor))
				{
					Padding padding2 = (Padding)value;
					if (padding2.ShouldSerializeAll())
					{
						return new InstanceDescriptor(typeof(Padding).GetConstructor(new Type[]
						{
							typeof(int)
						}), new object[]
						{
							padding2.All
						});
					}
					return new InstanceDescriptor(typeof(Padding).GetConstructor(new Type[]
					{
						typeof(int),
						typeof(int),
						typeof(int),
						typeof(int)
					}), new object[]
					{
						padding2.Left,
						padding2.Top,
						padding2.Right,
						padding2.Bottom
					});
				}
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}

		/// <param name="context"></param>
		/// <param name="propertyValues"></param>
		// Token: 0x06003254 RID: 12884 RVA: 0x000E2208 File Offset: 0x000E0408
		public override object CreateInstance(ITypeDescriptorContext context, IDictionary propertyValues)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			if (propertyValues == null)
			{
				throw new ArgumentNullException("propertyValues");
			}
			Padding padding = (Padding)context.PropertyDescriptor.GetValue(context.Instance);
			int num = (int)propertyValues["All"];
			if (padding.All != num)
			{
				return new Padding(num);
			}
			return new Padding((int)propertyValues["Left"], (int)propertyValues["Top"], (int)propertyValues["Right"], (int)propertyValues["Bottom"]);
		}

		/// <param name="context"></param>
		// Token: 0x06003255 RID: 12885 RVA: 0x00012E4E File Offset: 0x0001104E
		public override bool GetCreateInstanceSupported(ITypeDescriptorContext context)
		{
			return true;
		}

		/// <param name="context"></param>
		/// <param name="value"></param>
		/// <param name="attributes"></param>
		// Token: 0x06003256 RID: 12886 RVA: 0x000E22BC File Offset: 0x000E04BC
		public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value, Attribute[] attributes)
		{
			PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(typeof(Padding), attributes);
			return properties.Sort(new string[]
			{
				"All",
				"Left",
				"Top",
				"Right",
				"Bottom"
			});
		}

		/// <param name="context"></param>
		// Token: 0x06003257 RID: 12887 RVA: 0x00012E4E File Offset: 0x0001104E
		public override bool GetPropertiesSupported(ITypeDescriptorContext context)
		{
			return true;
		}
	}
}
