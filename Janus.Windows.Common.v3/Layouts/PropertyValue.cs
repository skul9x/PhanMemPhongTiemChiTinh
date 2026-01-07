using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Windows.Forms;
using System.Xml;

namespace Janus.Windows.Common.Layouts
{
	// Token: 0x0200001A RID: 26
	[ComVisible(false)]
	public class PropertyValue
	{
		// Token: 0x060001AB RID: 427 RVA: 0x00016104 File Offset: 0x00015104
		public static PropertyValue FromXmlNode(XmlNode node, IJanusLayout layout)
		{
			return new PropertyValue(XmlConvert.DecodeName(node.Name), null)
			{
				a = layout,
				a = node.CloneNode(true)
			};
		}

		// Token: 0x060001AC RID: 428 RVA: 0x00016138 File Offset: 0x00015138
		public PropertyValue(string name, object value)
		{
			this.b = name;
			this.a = value;
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060001AD RID: 429 RVA: 0x0001615E File Offset: 0x0001515E
		// (set) Token: 0x060001AE RID: 430 RVA: 0x00016166 File Offset: 0x00015166
		public string LayoutType
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060001AF RID: 431 RVA: 0x0001616F File Offset: 0x0001516F
		// (set) Token: 0x060001B0 RID: 432 RVA: 0x00016177 File Offset: 0x00015177
		public string Name
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060001B1 RID: 433 RVA: 0x00016180 File Offset: 0x00015180
		// (set) Token: 0x060001B2 RID: 434 RVA: 0x00016188 File Offset: 0x00015188
		public object Value
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x00016194 File Offset: 0x00015194
		public void DeserializeObject(object targetInstance)
		{
			if (this.a == null || targetInstance == null)
			{
				return;
			}
			if (typeof(IJanusXmlLayoutsSupport).IsAssignableFrom(targetInstance.GetType()))
			{
				JanusLayoutReader janusReader;
				if (this.a == null && targetInstance is IJanusLayout)
				{
					janusReader = JanusLayoutReader.a(this.a, (IJanusLayout)targetInstance);
				}
				else
				{
					janusReader = JanusLayoutReader.a(this.a, this.a);
				}
				((IJanusXmlLayoutsSupport)targetInstance).Deserialize(janusReader);
			}
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x00016206 File Offset: 0x00015206
		public JanusLayoutReader GetLayoutReader()
		{
			if (this.a == null)
			{
				return null;
			}
			return JanusLayoutReader.a(this.a, this.a);
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x00016224 File Offset: 0x00015224
		private object a(XmlNode A_1)
		{
			if (A_1 == null)
			{
				return null;
			}
			string value = A_1.Value;
			if (this.a != null && this.a.LayoutReferences[value] != null)
			{
				return this.a.LayoutReferences[value].Instance;
			}
			return null;
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x00016270 File Offset: 0x00015270
		internal object a()
		{
			if (this.a == null)
			{
				return null;
			}
			XmlNode namedItem = this.a.Attributes.GetNamedItem(global::a.a("ᒼᓝᓛᓎᓊᓖᒽᓢᓙᓎ"));
			if (namedItem == null)
			{
				return null;
			}
			string value;
			if ((value = namedItem.Value) != null)
			{
				if (value == global::a.a("ᒲᓖᓊᓐᓎ"))
				{
					return this.a(this.a);
				}
				if (value == global::a.a("ᒲᓌᓘᓗ"))
				{
					return this.a(this.a.FirstChild.Value);
				}
				if (value == global::a.a("ᒼᓎᓛᓒᓊᓕᓒᓣᓊᓋᓕᓎ"))
				{
					return PropertyValue.a(this.a.FirstChild.Value);
				}
			}
			return null;
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x00016324 File Offset: 0x00015324
		public object GetValue(Type destinationType)
		{
			if (this.a == null)
			{
				return null;
			}
			XmlNode namedItem = this.a.Attributes.GetNamedItem(global::a.a("ᒻᓎᓏᓎᓛᓎᓗᓌᓎ"));
			if (namedItem != null)
			{
				return this.a(namedItem);
			}
			if (typeof(IJanusXmlLayoutsSupport).IsAssignableFrom(destinationType))
			{
				ReflectionPermission reflectionPermission = new ReflectionPermission(ReflectionPermissionFlag.AllFlags);
				try
				{
					reflectionPermission.Demand();
					IJanusXmlLayoutsSupport janusXmlLayoutsSupport = (IJanusXmlLayoutsSupport)Activator.CreateInstance(destinationType, false);
					this.DeserializeObject(janusXmlLayoutsSupport);
					return janusXmlLayoutsSupport;
				}
				catch
				{
					return null;
				}
			}
			if (destinationType == typeof(RawXML))
			{
				return new RawXML(this.a.InnerXml);
			}
			if (typeof(Image).IsAssignableFrom(destinationType))
			{
				return this.a(this.a);
			}
			if (destinationType == typeof(Icon))
			{
				return this.a(this.a.FirstChild.Value);
			}
			if (destinationType == typeof(char))
			{
				if (this.a.FirstChild == null)
				{
					return null;
				}
				string text = (string)PropertyValue.ConvertValue(this.a.FirstChild.Value, typeof(string));
				if (text.StartsWith(global::a.a("ᒐ")) && text.EndsWith(global::a.a("ᒐ")) && text.Length > 1)
				{
					return PropertyValue.ConvertValue(text.Substring(1, 1), destinationType);
				}
				return PropertyValue.ConvertValue(text, destinationType);
			}
			else
			{
				if (this.a.FirstChild != null)
				{
					return PropertyValue.ConvertValue(this.a.FirstChild.Value, destinationType);
				}
				if (destinationType == typeof(string))
				{
					return global::a.a("");
				}
				if (destinationType == typeof(Color))
				{
					return Color.Empty;
				}
				return null;
			}
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x000164F8 File Offset: 0x000154F8
		internal void a(XmlWriter A_1, IJanusLayout A_2)
		{
			if (A_2 == null)
			{
				this.a = true;
			}
			A_1.WriteStartElement(XmlConvert.EncodeLocalName(this.b));
			if (this.a != null)
			{
				A_1.WriteStartAttribute(global::a.a("ᒵᓊᓢᓘᓞᓝᒽᓢᓙᓎ"), null);
				A_1.WriteString(this.a);
				A_1.WriteEndAttribute();
				A_1.WriteStartAttribute(global::a.a("ᒵᓊᓢᓘᓞᓝᒿᓎᓛᓜᓒᓘᓗ"), null);
				A_1.WriteString(global::a.a("ᒚᒗᒚ"));
				A_1.WriteEndAttribute();
			}
			try
			{
				if (this.a != null)
				{
					if (this.a is IJanusXmlLayoutsSupport)
					{
						IJanusXmlLayoutsSupport janusXmlLayoutsSupport = (IJanusXmlLayoutsSupport)this.a;
						if (!string.IsNullOrEmpty(janusXmlLayoutsSupport.Identifier))
						{
							A_1.WriteStartAttribute(global::a.a("ᒲᒭ"), null);
							A_1.WriteString(janusXmlLayoutsSupport.Identifier);
							A_1.WriteEndAttribute();
						}
						if (janusXmlLayoutsSupport.IsCollection)
						{
							A_1.WriteStartAttribute(global::a.a("ᒬᓘᓕᓕᓎᓌᓝᓒᓘᓗ"), null);
							A_1.WriteString(global::a.a("ᓝᓛᓞᓎ"));
							A_1.WriteEndAttribute();
							if (janusXmlLayoutsSupport.CollectionElementName != null)
							{
								A_1.WriteStartAttribute(global::a.a("ᒮᓕᓎᓖᓎᓗᓝᒷᓊᓖᓎ"), null);
								A_1.WriteString(janusXmlLayoutsSupport.CollectionElementName);
								A_1.WriteEndAttribute();
							}
						}
						JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter();
						((IJanusXmlLayoutsSupport)this.a).Serialize(janusLayoutWriter);
						janusLayoutWriter.a(A_1, A_2);
					}
					else if (this.a.GetType() == typeof(RawXML))
					{
						A_1.WriteRaw(((RawXML)this.a).XML);
					}
					else
					{
						if (Type.GetTypeCode(this.a.GetType()) != TypeCode.Object)
						{
							try
							{
								if (this.a is DateTime)
								{
									A_1.WriteString(((DateTime)this.a).ToString(CultureInfo.InvariantCulture));
								}
								else if (this.a is bool)
								{
									if ((bool)this.a)
									{
										A_1.WriteString(bool.TrueString);
									}
									else
									{
										A_1.WriteString(bool.FalseString);
									}
								}
								else if (this.a is char)
								{
									A_1.WriteString(global::a.a("ᒐ") + Convert.ToString(this.a, CultureInfo.InvariantCulture) + global::a.a("ᒐ"));
								}
								else if (this.a is IConvertible)
								{
									A_1.WriteString(((IConvertible)this.a).ToString(CultureInfo.InvariantCulture));
								}
								else
								{
									A_1.WriteString(Convert.ToString(this.a, CultureInfo.InvariantCulture));
								}
								goto IL_528;
							}
							catch
							{
								A_1.WriteString(Convert.ToString(this.a, CultureInfo.InvariantCulture));
								goto IL_528;
							}
						}
						if (this.a is TimeSpan)
						{
							A_1.WriteString(this.a.ToString());
						}
						else if (this.a is Guid)
						{
							A_1.WriteString(this.a.ToString());
						}
						else if (this.a && this.a is Image)
						{
							A_1.WriteStartAttribute(global::a.a("ᒼᓝᓛᓎᓊᓖᒽᓢᓙᓎ"), null);
							A_1.WriteString(global::a.a("ᒲᓖᓊᓐᓎ"));
							A_1.WriteEndAttribute();
							MemoryStream memoryStream = new MemoryStream();
							MemoryStream memoryStream2 = this.a((Image)this.a, memoryStream);
							if (memoryStream2 != null)
							{
								if (memoryStream.Length > 0L)
								{
									A_1.WriteStartElement(global::a.a("ᒽᓛᓊᓗᓜᓙᓊᓛᓎᓗᓌᓢᒭᓊᓝᓊ"));
									A_1.WriteBase64(memoryStream.ToArray(), 0, (int)memoryStream.Length);
									A_1.WriteEndElement();
								}
								A_1.WriteStartElement(global::a.a("ᒲᓖᓊᓐᓎᒭᓊᓝᓊ"));
								A_1.WriteBase64(memoryStream2.ToArray(), 0, (int)memoryStream2.Length);
								A_1.WriteEndElement();
								memoryStream2.Close();
							}
							memoryStream.Close();
						}
						else if (this.a && this.a is Icon)
						{
							A_1.WriteStartAttribute(global::a.a("ᒼᓝᓛᓎᓊᓖᒽᓢᓙᓎ"), null);
							A_1.WriteString(global::a.a("ᒲᓌᓘᓗ"));
							A_1.WriteEndAttribute();
							MemoryStream memoryStream3 = new MemoryStream();
							try
							{
								((Icon)this.a).Save(memoryStream3);
								A_1.WriteBase64(memoryStream3.ToArray(), 0, (int)memoryStream3.Length);
								memoryStream3.Flush();
								memoryStream3.Close();
							}
							catch
							{
							}
						}
						else
						{
							string text = PropertyValue.a(this.a);
							if (text != null)
							{
								A_1.WriteString(text);
							}
							else
							{
								if (this.a)
								{
									if (!(this.a is ISerializable))
									{
										goto IL_528;
									}
									A_1.WriteStartAttribute(global::a.a("ᒼᓝᓛᓎᓊᓖᒽᓢᓙᓎ"), null);
									A_1.WriteString(global::a.a("ᒼᓎᓛᓒᓊᓕᓒᓣᓊᓋᓕᓎ"));
									A_1.WriteEndAttribute();
									SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.SerializationFormatter);
									try
									{
										securityPermission.Assert();
										BinaryFormatter binaryFormatter = new BinaryFormatter();
										MemoryStream memoryStream4 = new MemoryStream();
										binaryFormatter.Serialize(memoryStream4, this.a);
										memoryStream4.Flush();
										A_1.WriteBase64(memoryStream4.ToArray(), 0, (int)memoryStream4.Length);
										memoryStream4.Close();
										CodeAccessPermission.RevertAssert();
										goto IL_528;
									}
									catch
									{
										goto IL_528;
									}
								}
								JanusLayoutReference janusLayoutReference = A_2.LayoutReferences.Add(this.a);
								A_1.WriteStartAttribute(global::a.a("ᒻᓎᓏᓎᓛᓎᓗᓌᓎ"), null);
								A_1.WriteString(janusLayoutReference.ReferenceId);
								A_1.WriteEndAttribute();
							}
						}
					}
				}
				IL_528:;
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString());
			}
			A_1.WriteEndElement();
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x00016AAC File Offset: 0x00015AAC
		private Image a(Stream A_1, byte[] A_2)
		{
			if (A_2 != null && A_2.Length > 0)
			{
				return this.b(A_1, A_2);
			}
			return Image.FromStream(A_1);
		}

		// Token: 0x060001BA RID: 442 RVA: 0x00016AC8 File Offset: 0x00015AC8
		private Image b(Stream A_1, byte[] A_2)
		{
			Bitmap bitmap = (Bitmap)Image.FromStream(A_1);
			Image result = this.a(bitmap, A_2);
			bitmap.Dispose();
			return result;
		}

		// Token: 0x060001BB RID: 443 RVA: 0x00016AF4 File Offset: 0x00015AF4
		private Image a(Bitmap A_1, byte[] A_2)
		{
			Bitmap bitmap = new Bitmap(A_1.Width, A_1.Height);
			int height = A_1.Height;
			for (int i = 0; i < height; i++)
			{
				for (int j = 0; j < A_1.Width; j++)
				{
					int num = i * height + j;
					bitmap.SetPixel(j, i, Color.FromArgb((int)A_2[num], A_1.GetPixel(j, i)));
				}
			}
			return bitmap;
		}

		// Token: 0x060001BC RID: 444 RVA: 0x00016B58 File Offset: 0x00015B58
		private MemoryStream a(Image A_1, MemoryStream A_2)
		{
			MemoryStream memoryStream;
			try
			{
				if (Image.IsAlphaPixelFormat(A_1.PixelFormat))
				{
					memoryStream = this.b(A_1, A_2);
				}
				else
				{
					memoryStream = new MemoryStream();
					A_1.Save(memoryStream, A_1.RawFormat);
				}
			}
			catch
			{
				memoryStream = new MemoryStream();
				A_1.Save(memoryStream, ImageFormat.Bmp);
			}
			memoryStream.Flush();
			memoryStream.Position = 0L;
			return memoryStream;
		}

		// Token: 0x060001BD RID: 445 RVA: 0x00016BC8 File Offset: 0x00015BC8
		private MemoryStream b(Image A_1, MemoryStream A_2)
		{
			MemoryStream memoryStream = new MemoryStream();
			bool flag = false;
			if (A_1.RawFormat.Guid == ImageFormat.Png.Guid)
			{
				try
				{
					A_1.Save(memoryStream, ImageFormat.Png);
					flag = true;
					goto IL_4F;
				}
				catch
				{
					A_1.Save(memoryStream, ImageFormat.Jpeg);
					goto IL_4F;
				}
			}
			A_1.Save(memoryStream, ImageFormat.Bmp);
			IL_4F:
			memoryStream.Flush();
			memoryStream.Position = 0L;
			if (!flag)
			{
				this.a(A_1, A_2);
			}
			return memoryStream;
		}

		// Token: 0x060001BE RID: 446 RVA: 0x00016C50 File Offset: 0x00015C50
		private void a(Image A_1, Stream A_2)
		{
			Bitmap bitmap = new Bitmap(A_1);
			bool flag = false;
			for (int i = 0; i < bitmap.Height; i++)
			{
				for (int j = 0; j < bitmap.Width; j++)
				{
					byte b = bitmap.GetPixel(j, i).A;
					A_2.WriteByte(b);
					if (b < 255)
					{
						flag = true;
					}
				}
			}
			bitmap.Dispose();
			if (!flag)
			{
				A_2.SetLength(0L);
			}
		}

		// Token: 0x060001BF RID: 447 RVA: 0x00016CC0 File Offset: 0x00015CC0
		private static string a(object A_0)
		{
			try
			{
				Type type = A_0.GetType();
				object[] customAttributes = type.GetCustomAttributes(typeof(TypeConverterAttribute), true);
				if (customAttributes.Length > 0)
				{
					TypeConverterAttribute typeConverterAttribute = (TypeConverterAttribute)customAttributes[0];
					Type type2 = Type.GetType(((TypeConverterAttribute)customAttributes[0]).ConverterTypeName);
					TypeConverter typeConverter = (TypeConverter)Activator.CreateInstance(type2, false);
					if (typeConverter.CanConvertFrom(typeof(string)) && typeConverter.CanConvertTo(typeof(string)))
					{
						return (string)typeConverter.ConvertTo(null, CultureInfo.InvariantCulture, A_0, typeof(string));
					}
				}
			}
			catch
			{
			}
			return null;
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x00016D78 File Offset: 0x00015D78
		private static string b(object A_0)
		{
			try
			{
				Type type = A_0.GetType();
				object[] customAttributes = type.GetCustomAttributes(typeof(TypeConverterAttribute), true);
				if (customAttributes.Length > 0)
				{
					TypeConverterAttribute typeConverterAttribute = (TypeConverterAttribute)customAttributes[0];
					Type type2 = Type.GetType(((TypeConverterAttribute)customAttributes[0]).ConverterTypeName);
					TypeConverter typeConverter = (TypeConverter)Activator.CreateInstance(type2, false);
					if (typeConverter.CanConvertFrom(typeof(string)) && typeConverter.CanConvertTo(typeof(string)))
					{
						return (string)typeConverter.ConvertTo(null, CultureInfo.InvariantCulture, A_0, typeof(string));
					}
				}
			}
			catch
			{
			}
			throw new InvalidCastException();
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x00016E34 File Offset: 0x00015E34
		private static object a(string A_0, Type A_1)
		{
			try
			{
				object[] customAttributes = A_1.GetCustomAttributes(typeof(TypeConverterAttribute), false);
				if (customAttributes.Length > 0)
				{
					TypeConverterAttribute typeConverterAttribute = (TypeConverterAttribute)customAttributes[0];
					Type type = Type.GetType(((TypeConverterAttribute)customAttributes[0]).ConverterTypeName);
					TypeConverter typeConverter = (TypeConverter)Activator.CreateInstance(type, false);
					if (typeConverter.CanConvertFrom(typeof(string)))
					{
						return typeConverter.ConvertFrom(null, CultureInfo.InvariantCulture, A_0);
					}
				}
			}
			catch
			{
			}
			throw new InvalidCastException();
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x00016EC4 File Offset: 0x00015EC4
		private static bool a(object A_0)
		{
			return A_0 == null || Convert.IsDBNull(A_0);
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x00016ED8 File Offset: 0x00015ED8
		public static string ConvertObjectToString(object value)
		{
			if (PropertyValue.a(value))
			{
				return global::a.a("ᓤᓗᓞᓕᓕᓦ");
			}
			if (Type.GetTypeCode(value.GetType()) != TypeCode.Object)
			{
				try
				{
					if (value is DateTime)
					{
						return ((DateTime)value).ToString(CultureInfo.InvariantCulture);
					}
					if (value is bool)
					{
						if ((bool)value)
						{
							return bool.TrueString;
						}
						return bool.FalseString;
					}
					else
					{
						if (value is IConvertible)
						{
							return ((IConvertible)value).ToString(CultureInfo.InvariantCulture);
						}
						return Convert.ToString(value, CultureInfo.InvariantCulture);
					}
				}
				catch
				{
					return Convert.ToString(value, CultureInfo.InvariantCulture);
				}
			}
			if (value is Guid)
			{
				return value.ToString();
			}
			if (value is TimeSpan)
			{
				return value.ToString();
			}
			if (value is IList)
			{
				StringBuilder stringBuilder = new StringBuilder();
				IList list = value as IList;
				for (int i = 0; i < list.Count; i++)
				{
					object value2 = list[i];
					if (i > 0)
					{
						stringBuilder.Append(global::a.a("ᒕᒉ"));
					}
					stringBuilder.Append(PropertyValue.ConvertObjectToString(value2));
				}
				return stringBuilder.ToString();
			}
			string result;
			try
			{
				string text = PropertyValue.b(value);
				result = text;
			}
			catch
			{
				throw new Exception(string.Format(global::a.a("ᒾᓗᓊᓋᓕᓎᒉᓝᓘᒉᓜᓝᓘᓛᓎᒉᓝᓢᓙᓎᒉᓤᒙᓦᒉᓒᓗᓝᓘᒉᓁᓖᓕ"), value.GetType()));
			}
			return result;
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x00017058 File Offset: 0x00016058
		public static object ConvertValue(string value, Type destinationType)
		{
			return PropertyValue.ConvertValue(value, destinationType, CultureInfo.InvariantCulture);
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x00017068 File Offset: 0x00016068
		public static object ConvertValue(string value, Type destinationType, CultureInfo cultureInfo)
		{
			if (value == null)
			{
				return null;
			}
			object result;
			if (Type.GetTypeCode(destinationType) != TypeCode.Object)
			{
				if (destinationType.IsEnum)
				{
					return Enum.Parse(destinationType, value, true);
				}
				try
				{
					switch (Type.GetTypeCode(destinationType))
					{
					case TypeCode.Boolean:
						if (string.Compare(value, bool.TrueString, true) == 0)
						{
							return true;
						}
						return false;
					case TypeCode.Byte:
						return ((IConvertible)value).ToByte(cultureInfo);
					case TypeCode.Int16:
						return ((IConvertible)value).ToInt16(cultureInfo);
					case TypeCode.Int32:
						return ((IConvertible)value).ToInt32(cultureInfo);
					case TypeCode.Int64:
						return ((IConvertible)value).ToInt64(cultureInfo);
					case TypeCode.Single:
						return ((IConvertible)value).ToSingle(cultureInfo);
					case TypeCode.Double:
						return ((IConvertible)value).ToDouble(cultureInfo);
					case TypeCode.Decimal:
						return ((IConvertible)value).ToDecimal(cultureInfo);
					case TypeCode.DateTime:
						return ((IConvertible)value).ToDateTime(cultureInfo);
					}
				}
				catch
				{
				}
				return Convert.ChangeType(value, Type.GetTypeCode(destinationType), cultureInfo);
			}
			else
			{
				if (destinationType == typeof(TimeSpan))
				{
					try
					{
						return TimeSpan.Parse(value);
					}
					catch
					{
						return TimeSpan.Zero;
					}
				}
				if (destinationType == typeof(Guid))
				{
					try
					{
						return new Guid(value);
					}
					catch
					{
						return Guid.Empty;
					}
				}
				if (destinationType == typeof(Guid))
				{
					return new Guid(value);
				}
				if (destinationType == typeof(Color))
				{
					if (value.Length == 0)
					{
						return Color.Empty;
					}
					return PropertyValue.a(value, destinationType);
				}
				else
				{
					try
					{
						if (destinationType == typeof(object))
						{
							result = value;
						}
						else
						{
							result = PropertyValue.a(value, destinationType);
						}
					}
					catch
					{
						result = PropertyValue.a(value);
					}
				}
			}
			return result;
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x000172D8 File Offset: 0x000162D8
		private Icon a(string A_1)
		{
			byte[] array = Convert.FromBase64String(A_1);
			MemoryStream memoryStream = new MemoryStream(array, 0, array.Length);
			Icon result = null;
			try
			{
				result = new Icon(memoryStream);
			}
			catch
			{
				result = (Icon)PropertyValue.a(A_1);
			}
			finally
			{
				memoryStream.Close();
			}
			return result;
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x0001733C File Offset: 0x0001633C
		private Image a(XmlNode A_1)
		{
			Image result;
			try
			{
				if (!A_1.FirstChild.HasChildNodes)
				{
					result = (Image)PropertyValue.a(A_1.FirstChild.Value);
				}
				else
				{
					XmlNode xmlNode = JanusLayoutMerger.a(A_1, global::a.a("ᒽᓛᓊᓗᓜᓙᓊᓛᓎᓗᓌᓢᒭᓊᓝᓊ"), null);
					XmlNode xmlNode2 = JanusLayoutMerger.a(A_1, global::a.a("ᒲᓖᓊᓐᓎᒭᓊᓝᓊ"), null);
					byte[] a_ = null;
					MemoryStream memoryStream = null;
					if (xmlNode != null)
					{
						a_ = Convert.FromBase64String(xmlNode.FirstChild.Value);
					}
					if (xmlNode2 != null)
					{
						byte[] array = Convert.FromBase64String(xmlNode2.FirstChild.Value);
						memoryStream = new MemoryStream(array, 0, array.Length);
					}
					if (memoryStream != null)
					{
						result = this.a(memoryStream, a_);
					}
					else
					{
						result = null;
					}
				}
			}
			catch
			{
				result = (Image)PropertyValue.a(A_1.FirstChild.Value);
			}
			return result;
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x00017414 File Offset: 0x00016414
		private static object a(string A_0)
		{
			SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.SerializationFormatter);
			object result;
			try
			{
				securityPermission.Assert();
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				byte[] buffer = Convert.FromBase64String(A_0);
				MemoryStream memoryStream = new MemoryStream(buffer);
				object obj = binaryFormatter.Deserialize(memoryStream);
				memoryStream.Close();
				CodeAccessPermission.RevertAssert();
				result = obj;
			}
			catch
			{
				result = A_0;
			}
			return result;
		}

		// Token: 0x04000211 RID: 529
		internal XmlNode a;

		// Token: 0x04000212 RID: 530
		internal bool a;

		// Token: 0x04000213 RID: 531
		private IJanusLayout a;

		// Token: 0x04000214 RID: 532
		private string a;

		// Token: 0x04000215 RID: 533
		private string b = global::a.a("");

		// Token: 0x04000216 RID: 534
		private object a;
	}
}
