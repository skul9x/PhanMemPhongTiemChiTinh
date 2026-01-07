using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;

namespace System.Windows.Forms
{
	/// <summary>Provides a type converter for <see cref="T:System.Windows.Forms.LinkLabel.Link" /> objects.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x020002C3 RID: 707
	public class LinkConverter : TypeConverter
	{
		/// <summary>Retrieves a value that determines if this <see cref="T:System.Windows.Forms.LinkConverter" /> can convert an object having the specified context and source type to the native type of the <see cref="T:System.Windows.Forms.LinkConverter" />.</summary>
		/// <returns>true if this <see cref="T:System.Windows.Forms.LinkConverter" /> can convert the specified object; otherwise, false. </returns>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> providing contextual information about the object to be converted.</param>
		/// <param name="sourceType">The type of the object to be converted.</param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06002B3C RID: 11068 RVA: 0x000C2238 File Offset: 0x000C0438
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		/// <summary>Retrieves a value that determines if this <see cref="T:System.Windows.Forms.LinkConverter" /> can convert an object having the specified context to the specified type.</summary>
		/// <returns>true if this <see cref="T:System.Windows.Forms.LinkConverter" /> can convert the specified object; otherwise, false. </returns>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> providing contextual information about the object to be converted.</param>
		/// <param name="destinationType">The type to convert the object to.</param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06002B3D RID: 11069 RVA: 0x000C2256 File Offset: 0x000C0456
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(InstanceDescriptor) || destinationType == typeof(string) || base.CanConvertTo(context, destinationType);
		}

		/// <summary>Converts the specified object to the native type of the <see cref="T:System.Windows.Forms.LinkConverter" />.</summary>
		/// <returns>The converted object.</returns>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> providing contextual information about the object to be converted.</param>
		/// <param name="culture">Cultural attributes of the object to be converted. If this parameter is null, the <see cref="P:System.Globalization.CultureInfo.CurrentCulture" /> property value is used.</param>
		/// <param name="value">The object to be converted.</param>
		/// <exception cref="T:System.ArgumentException">The text of the object to be converted could not be parsed.</exception>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06002B3E RID: 11070 RVA: 0x000C2288 File Offset: 0x000C0488
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (!(value is string))
			{
				return base.ConvertFrom(context, culture, value);
			}
			string text = ((string)value).Trim();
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
			if (array2.Length == 2)
			{
				return new LinkLabel.Link(array2[0], array2[1]);
			}
			throw new ArgumentException(SR.GetString("TextParseFailedFormat", new object[]
			{
				text,
				"Start, Length"
			}));
		}

		/// <summary>Converts the specified object to another type.</summary>
		/// <returns>The converted object.</returns>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> providing contextual information about the object to be converted.</param>
		/// <param name="culture">Cultural attributes of the object to be converted. If this parameter is null, the <see cref="P:System.Globalization.CultureInfo.CurrentCulture" /> property value is used.</param>
		/// <param name="value">The object to be converted.</param>
		/// <param name="destinationType">The type to convert the object to.</param>
		/// <exception cref="T:System.NotSupportedException">The object cannot be converted to the destination type.</exception>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="destinationType" /> is null.</exception>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06002B3F RID: 11071 RVA: 0x000C2364 File Offset: 0x000C0564
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == null)
			{
				throw new ArgumentNullException("destinationType");
			}
			if (value is LinkLabel.Link)
			{
				if (destinationType == typeof(string))
				{
					LinkLabel.Link link = (LinkLabel.Link)value;
					if (culture == null)
					{
						culture = CultureInfo.CurrentCulture;
					}
					string separator = culture.TextInfo.ListSeparator + " ";
					TypeConverter converter = TypeDescriptor.GetConverter(typeof(int));
					string[] array = new string[2];
					int num = 0;
					array[num++] = converter.ConvertToString(context, culture, link.Start);
					array[num++] = converter.ConvertToString(context, culture, link.Length);
					return string.Join(separator, array);
				}
				if (destinationType == typeof(InstanceDescriptor))
				{
					LinkLabel.Link link2 = (LinkLabel.Link)value;
					if (link2.LinkData == null)
					{
						MemberInfo constructor = typeof(LinkLabel.Link).GetConstructor(new Type[]
						{
							typeof(int),
							typeof(int)
						});
						if (constructor != null)
						{
							return new InstanceDescriptor(constructor, new object[]
							{
								link2.Start,
								link2.Length
							}, true);
						}
					}
					else
					{
						MemberInfo constructor = typeof(LinkLabel.Link).GetConstructor(new Type[]
						{
							typeof(int),
							typeof(int),
							typeof(object)
						});
						if (constructor != null)
						{
							return new InstanceDescriptor(constructor, new object[]
							{
								link2.Start,
								link2.Length,
								link2.LinkData
							}, true);
						}
					}
				}
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}
