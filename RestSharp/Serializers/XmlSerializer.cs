using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Xml.Linq;
using RestSharp.Extensions;

namespace RestSharp.Serializers
{
	// Token: 0x02000050 RID: 80
	public class XmlSerializer : ISerializer
	{
		// Token: 0x060004B8 RID: 1208 RVA: 0x0000D170 File Offset: 0x0000B370
		public XmlSerializer()
		{
			this.ContentType = "text/xml";
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x0000D183 File Offset: 0x0000B383
		public XmlSerializer(string @namespace)
		{
			this.Namespace = @namespace;
			this.ContentType = "text/xml";
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x0000D1A0 File Offset: 0x0000B3A0
		public string Serialize(object obj)
		{
			XDocument xdocument = new XDocument();
			Type type = obj.GetType();
			string text = type.Name;
			SerializeAsAttribute attribute = type.GetAttribute<SerializeAsAttribute>();
			if (attribute != null)
			{
				text = attribute.TransformName(attribute.Name ?? text);
			}
			XElement xelement = new XElement(text.AsNamespaced(this.Namespace));
			if (obj is IList)
			{
				string text2 = "";
				using (IEnumerator enumerator = ((IList)obj).GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj2 = enumerator.Current;
						Type type2 = obj2.GetType();
						SerializeAsAttribute attribute2 = type2.GetAttribute<SerializeAsAttribute>();
						if (attribute2 != null)
						{
							text2 = attribute2.TransformName(attribute2.Name ?? text);
						}
						if (text2 == "")
						{
							text2 = type2.Name;
						}
						XElement xelement2 = new XElement(text2.AsNamespaced(this.Namespace));
						this.Map(xelement2, obj2);
						xelement.Add(xelement2);
					}
					goto IL_FF;
				}
			}
			this.Map(xelement, obj);
			IL_FF:
			if (this.RootElement.HasValue())
			{
				XElement content = new XElement(this.RootElement.AsNamespaced(this.Namespace), xelement);
				xdocument.Add(content);
			}
			else
			{
				xdocument.Add(xelement);
			}
			return xdocument.ToString();
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x0000D464 File Offset: 0x0000B664
		private void Map(XContainer root, object obj)
		{
			Type type = obj.GetType();
			IEnumerable<PropertyInfo> enumerable = from <>h__TransparentIdentifier0 in (from p in type.GetProperties()
			let indexAttribute = p.GetAttribute<SerializeAsAttribute>()
			where p.CanRead && p.CanWrite
			select <>h__TransparentIdentifier0).OrderBy(delegate(<>h__TransparentIdentifier0)
			{
				if (<>h__TransparentIdentifier0.indexAttribute != null)
				{
					return <>h__TransparentIdentifier0.indexAttribute.Index;
				}
				return int.MaxValue;
			})
			select <>h__TransparentIdentifier0.p;
			SerializeAsAttribute attribute = type.GetAttribute<SerializeAsAttribute>();
			foreach (PropertyInfo propertyInfo in enumerable)
			{
				string text = propertyInfo.Name;
				object value = propertyInfo.GetValue(obj, null);
				if (value != null)
				{
					string serializedValue = this.GetSerializedValue(value);
					Type propertyType = propertyInfo.PropertyType;
					bool flag = false;
					SerializeAsAttribute attribute2 = propertyInfo.GetAttribute<SerializeAsAttribute>();
					if (attribute2 != null)
					{
						text = (attribute2.Name.HasValue() ? attribute2.Name : text);
						flag = attribute2.Attribute;
					}
					SerializeAsAttribute attribute3 = propertyInfo.GetAttribute<SerializeAsAttribute>();
					if (attribute3 != null)
					{
						text = attribute3.TransformName(text);
					}
					else if (attribute != null)
					{
						text = attribute.TransformName(text);
					}
					XName name = text.AsNamespaced(this.Namespace);
					XElement xelement = new XElement(name);
					if (propertyType.IsPrimitive || propertyType.IsValueType || propertyType == typeof(string))
					{
						if (flag)
						{
							root.Add(new XAttribute(text, serializedValue));
							continue;
						}
						xelement.Value = serializedValue;
					}
					else
					{
						if (value is IList)
						{
							string text2 = "";
							using (IEnumerator enumerator2 = ((IList)value).GetEnumerator())
							{
								while (enumerator2.MoveNext())
								{
									object obj2 = enumerator2.Current;
									if (text2 == "")
									{
										Type type2 = obj2.GetType();
										SerializeAsAttribute attribute4 = type2.GetAttribute<SerializeAsAttribute>();
										text2 = ((attribute4 != null && attribute4.Name.HasValue()) ? attribute4.Name : type2.Name);
									}
									XElement xelement2 = new XElement(text2.AsNamespaced(this.Namespace));
									this.Map(xelement2, obj2);
									xelement.Add(xelement2);
								}
								goto IL_25F;
							}
						}
						this.Map(xelement, value);
					}
					IL_25F:
					root.Add(xelement);
				}
			}
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x0000D728 File Offset: 0x0000B928
		private string GetSerializedValue(object obj)
		{
			object obj2 = obj;
			if (obj is DateTime && this.DateFormat.HasValue())
			{
				obj2 = ((DateTime)obj).ToString(this.DateFormat, CultureInfo.InvariantCulture);
			}
			if (obj is bool)
			{
				obj2 = ((bool)obj).ToString(CultureInfo.InvariantCulture).ToLower();
			}
			if (XmlSerializer.IsNumeric(obj))
			{
				return XmlSerializer.SerializeNumber(obj);
			}
			return obj2.ToString();
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x0000D79C File Offset: 0x0000B99C
		private static string SerializeNumber(object number)
		{
			if (number is long)
			{
				return ((long)number).ToString(CultureInfo.InvariantCulture);
			}
			if (number is ulong)
			{
				return ((ulong)number).ToString(CultureInfo.InvariantCulture);
			}
			if (number is int)
			{
				return ((int)number).ToString(CultureInfo.InvariantCulture);
			}
			if (number is uint)
			{
				return ((uint)number).ToString(CultureInfo.InvariantCulture);
			}
			if (number is decimal)
			{
				return ((decimal)number).ToString(CultureInfo.InvariantCulture);
			}
			if (number is float)
			{
				return ((float)number).ToString(CultureInfo.InvariantCulture);
			}
			return Convert.ToDouble(number, CultureInfo.InvariantCulture).ToString("r", CultureInfo.InvariantCulture);
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x0000D874 File Offset: 0x0000BA74
		private static bool IsNumeric(object value)
		{
			return value is sbyte || value is byte || value is short || value is ushort || value is int || value is uint || value is long || value is ulong || value is float || value is double || value is decimal;
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x060004BF RID: 1215 RVA: 0x0000D8F0 File Offset: 0x0000BAF0
		// (set) Token: 0x060004C0 RID: 1216 RVA: 0x0000D8F8 File Offset: 0x0000BAF8
		public string RootElement { get; set; }

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x060004C1 RID: 1217 RVA: 0x0000D901 File Offset: 0x0000BB01
		// (set) Token: 0x060004C2 RID: 1218 RVA: 0x0000D909 File Offset: 0x0000BB09
		public string Namespace { get; set; }

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x060004C3 RID: 1219 RVA: 0x0000D912 File Offset: 0x0000BB12
		// (set) Token: 0x060004C4 RID: 1220 RVA: 0x0000D91A File Offset: 0x0000BB1A
		public string DateFormat { get; set; }

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x060004C5 RID: 1221 RVA: 0x0000D923 File Offset: 0x0000BB23
		// (set) Token: 0x060004C6 RID: 1222 RVA: 0x0000D92B File Offset: 0x0000BB2B
		public string ContentType { get; set; }
	}
}
