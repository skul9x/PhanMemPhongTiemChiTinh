using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using Leadtools.Internal;

namespace Leadtools
{
	/// <summary>Converts <see cref="T:Leadtools.RasterColor" /> objects from one data type to another. Access this class through the <see cref="T:System.ComponentModel.TypeConverter" /><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <remarks>
	///   <para>To convert a <see cref="T:Leadtools.RasterColor" /> to a string value, use the <see cref="M:Leadtools.RasterColor.ToString">RasterColor.ToString</see> method.</para>
	///   <para>You can use the members of this class to convert a string to a <see cref="T:Leadtools.RasterColor" /> value. You can also use the
	///       helper static (Shared) <see cref="M:Leadtools.RasterColorTypeConverter.ConvertFromString(System.String)">RasterColorTypeConverter.ConvertFromString</see> method directly withought
	///       creating a <see cref="T:System.ComponentModel.TypeConverter" /> instance.</para>
	///   <para>Currently, this class supports converting a <see cref="T:Leadtools.RasterColor" /> to and from a string type only. The string can be in an HTML compatible format.</para>
	/// </remarks>
	/// <example>
	///   <para />
	///   <code lang="VB">      Public Sub RasterColorTypeConverterExample()
	///    Dim clr As RasterColor
	///
	///    ' Convert different type of color string representation to RasterColor objects
	///    clr = RasterColorTypeConverter.ConvertFromString("Red")
	///    Console.WriteLine("Red: " + clr.ToString())
	///    clr = RasterColorTypeConverter.ConvertFromString("BLUE")
	///    Console.WriteLine("BLUE: " + clr.ToString())
	///    clr = RasterColorTypeConverter.ConvertFromString("#F3AABBCC")
	///    Console.WriteLine("#F3AABBCC: " + clr.ToString())
	///
	///    ' Convert this last color back to string
	///    Dim temp As String = clr.ToString()
	///    ' Convert it back to color
	///    clr = RasterColorTypeConverter.ConvertFromString(temp)
	///    Console.WriteLine(temp + ": " + clr.ToString())
	/// End Sub</code>
	///   <code lang="CS">      public void RasterColorTypeConverterExample()
	/// {
	///    RasterColor clr;
	///
	///    // Convert different type of color string representation to RasterColor objects
	///    clr = RasterColorTypeConverter.ConvertFromString("Red");
	///    Console.WriteLine("Red: " + clr.ToString());
	///    clr = RasterColorTypeConverter.ConvertFromString("BLUE");
	///    Console.WriteLine("BLUE: " + clr.ToString());
	///    clr = RasterColorTypeConverter.ConvertFromString("#F3AABBCC");
	///    Console.WriteLine("#F3AABBCC: " + clr.ToString());
	///
	///    // Convert this last color back to string
	///    string temp = clr.ToString();
	///    // Convert it back to color
	///    clr = RasterColorTypeConverter.ConvertFromString(temp);
	///    Console.WriteLine(temp + ": " + clr.ToString());
	/// }</code>
	/// </example>
	// Token: 0x0200028E RID: 654
	public class RasterColorTypeConverter : TypeConverter
	{
		/// <summary>Determines if this converter can convert an object in the given source type to the native type of the converter <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that provides a format context. You can use this object to get additional information about the environment from which this converter is being invoked.</param>
		/// <param name="sourceType">The type from which you want to convert.</param>
		/// <returns>
		///   <strong>true</strong> if this object can perform the conversion; otherwise, <strong>false</strong>.</returns>
		/// <remarks>
		///   <para>For more information, refer to <see cref="M:System.ComponentModel.TypeConverter.CanConvertFrom(System.Type)">TypeConverter.CanConvertFrom</see></para>
		/// </remarks>
		/// <noexample />
		// Token: 0x06000920 RID: 2336 RVA: 0x0000FCE8 File Offset: 0x0000F0E8
		[return: MarshalAs(UnmanagedType.U1)]
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return ((sourceType == typeof(string)) ? 1 : 0) != 0;
		}

		/// <summary>Returns a value indicating whether this converter can convert an object to the given destination type using the context. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that provides a format context.</param>
		/// <param name="destinationType">A <see cref="T:System.Type" /> that represents the type to which you want to convert.</param>
		/// <returns>
		///   <strong>true</strong> if this converter can perform the operation; otherwise, <strong>false</strong>.</returns>
		/// <remarks>
		///   <para>For more information, refer to <see cref="M:System.ComponentModel.TypeConverter.CanConvertTo(System.Type)">TypeConverter.CanConvertFrom</see></para>
		/// </remarks>
		/// <noexample />
		// Token: 0x06000921 RID: 2337 RVA: 0x0000FD04 File Offset: 0x0000F104
		[return: MarshalAs(UnmanagedType.U1)]
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			int num;
			if (destinationType != typeof(InstanceDescriptor) && !base.CanConvertTo(context, destinationType))
			{
				num = 0;
			}
			else
			{
				num = 1;
			}
			return (byte)num != 0;
		}

		/// <summary>Converts the given object to the converter's native type. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="context">A <see cref="T:System.ComponentModel.TypeConverter" /> that provides a format context. You can use this object to get additional information about the environment from which this converter is being invoked.</param>
		/// <param name="culture">A <see cref="T:System.Globalization.CultureInfo" /> that specifies the culture to represent the color.</param>
		/// <param name="value">The object to convert.</param>
		/// <returns>An <see cref="T:System.Object" /> representing the converted value.</returns>
		/// <remarks>
		///   <para>For more information, refer to <see cref="M:System.ComponentModel.TypeConverter.ConvertFrom(System.Object)">TypeConverter.ConvertFrom</see></para>
		/// </remarks>
		/// <noexample />
		// Token: 0x06000922 RID: 2338 RVA: 0x0000FD30 File Offset: 0x0000F130
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value == null)
			{
				throw base.GetConvertFromException(value);
			}
			if (value.GetType() != typeof(string))
			{
				throw new ArgumentException("Cannot convert to color from type " + value.GetType().FullName);
			}
			return ColorParser.ParseColor(value as string);
		}

		/// <summary>Converts the specified text to a <see cref="T:Leadtools.RasterColor" /> object. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="value">A <see cref="T:System.String" /> containing the text value. This must be an HTML compatible string representation of a color.</param>
		/// <returns>The <see cref="T:Leadtools.RasterColor" /> this method creates. If the string is null (Nothing in Visual Basic), then an empty <see cref="T:Leadtools.RasterColor" /> will be returned with all color components set to zero.</returns>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterColorTypeConverter" />.</example>
		// Token: 0x06000923 RID: 2339 RVA: 0x0000FD88 File Offset: 0x0000F188
		public static RasterColor ConvertFromString(string value)
		{
			if (value == null)
			{
				RasterColor result = new RasterColor(0, 0, 0, 0);
				return result;
			}
			return ColorParser.ParseColor(value);
		}

		/// <summary>Converts the specified object to another type. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="context">A formatter context. Use this object to extract additional information about the environment from which this converter is being invoked. Always check whether this value is nullNothingnullptra null reference (Nothing in Visual Basic). Also, properties on the context object may return nullNothingnullptra null reference (Nothing in Visual Basic)</param>
		/// <param name="culture">A <see cref="T:System.Globalization.CultureInfo" /> that specifies the culture to represent the color.</param>
		/// <param name="value">The object to convert.</param>
		/// <param name="destinationType">The type to convert the object to.</param>
		/// <returns>An Object representing the converted value.</returns>
		/// <remarks>
		///   <para>For more information, refer to <see cref="M:System.ComponentModel.TypeConverter.ConvertFrom(System.Object)">TypeConverter.ConvertFrom</see></para>
		/// </remarks>
		/// <noexample />
		// Token: 0x06000924 RID: 2340 RVA: 0x0000FDB4 File Offset: 0x0000F1B4
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType != null && value != null && value.GetType() == typeof(RasterColor))
			{
				if (destinationType == typeof(InstanceDescriptor))
				{
					Type[] types = new Type[]
					{
						typeof(int),
						typeof(int),
						typeof(int),
						typeof(int)
					};
					MemberInfo method = typeof(RasterColor).GetMethod("RasterColor", types);
					RasterColor rasterColor = (RasterColor)value;
					return new InstanceDescriptor(method, new object[]
					{
						(int)rasterColor.A,
						(int)rasterColor.R,
						(int)rasterColor.G,
						(int)rasterColor.B
					});
				}
				if (destinationType == typeof(string))
				{
					RasterColor rasterColor2 = (RasterColor)value;
					return rasterColor2.ToString();
				}
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}
