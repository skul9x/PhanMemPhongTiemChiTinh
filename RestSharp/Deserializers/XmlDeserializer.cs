using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Xml;
using System.Xml.Linq;
using RestSharp.Extensions;

namespace RestSharp.Deserializers
{
	// Token: 0x02000020 RID: 32
	public class XmlDeserializer : IDeserializer
	{
		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000132 RID: 306 RVA: 0x00005007 File Offset: 0x00003207
		// (set) Token: 0x06000133 RID: 307 RVA: 0x0000500F File Offset: 0x0000320F
		public string RootElement { get; set; }

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000134 RID: 308 RVA: 0x00005018 File Offset: 0x00003218
		// (set) Token: 0x06000135 RID: 309 RVA: 0x00005020 File Offset: 0x00003220
		public string Namespace { get; set; }

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000136 RID: 310 RVA: 0x00005029 File Offset: 0x00003229
		// (set) Token: 0x06000137 RID: 311 RVA: 0x00005031 File Offset: 0x00003231
		public string DateFormat { get; set; }

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000138 RID: 312 RVA: 0x0000503A File Offset: 0x0000323A
		// (set) Token: 0x06000139 RID: 313 RVA: 0x00005042 File Offset: 0x00003242
		public CultureInfo Culture { get; set; }

		// Token: 0x0600013A RID: 314 RVA: 0x0000504B File Offset: 0x0000324B
		public XmlDeserializer()
		{
			this.Culture = CultureInfo.InvariantCulture;
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00005060 File Offset: 0x00003260
		public virtual T Deserialize<T>(IRestResponse response)
		{
			if (string.IsNullOrEmpty(response.Content))
			{
				return default(T);
			}
			XDocument xdocument = XDocument.Parse(response.Content);
			XElement root = xdocument.Root;
			if (this.RootElement.HasValue() && xdocument.Root != null)
			{
				root = xdocument.Root.Element(this.RootElement.AsNamespaced(this.Namespace));
			}
			if (!this.Namespace.HasValue())
			{
				XmlDeserializer.RemoveNamespace(xdocument);
			}
			T t = Activator.CreateInstance<T>();
			Type type = t.GetType();
			if (type.IsSubclassOfRawGeneric(typeof(List<>)))
			{
				t = (T)((object)this.HandleListDerivative(root, type.Name, type));
			}
			else
			{
				t = (T)((object)this.Map(t, root));
			}
			return t;
		}

		// Token: 0x0600013C RID: 316 RVA: 0x000051A0 File Offset: 0x000033A0
		private static void RemoveNamespace(XDocument xdoc)
		{
			if (xdoc.Root != null)
			{
				foreach (XElement xelement in xdoc.Root.DescendantsAndSelf())
				{
					if (xelement.Name.Namespace != XNamespace.None)
					{
						xelement.Name = XNamespace.None.GetName(xelement.Name.LocalName);
					}
					if (xelement.Attributes().Any((XAttribute a) => a.IsNamespaceDeclaration || a.Name.Namespace != XNamespace.None))
					{
						xelement.ReplaceAttributes(xelement.Attributes().Select(delegate(XAttribute a)
						{
							if (a.IsNamespaceDeclaration)
							{
								return null;
							}
							if (!(a.Name.Namespace != XNamespace.None))
							{
								return a;
							}
							return new XAttribute(XNamespace.None.GetName(a.Name.LocalName), a.Value);
						}));
					}
				}
			}
		}

		// Token: 0x0600013D RID: 317 RVA: 0x00005288 File Offset: 0x00003488
		protected virtual object Map(object x, XElement root)
		{
			Type type = x.GetType();
			PropertyInfo[] properties = type.GetProperties();
			foreach (PropertyInfo propertyInfo in properties)
			{
				Type type2 = propertyInfo.PropertyType;
				bool flag = type2.IsPublic || type2.IsNestedPublic;
				if (flag && propertyInfo.CanWrite)
				{
					object[] customAttributes = propertyInfo.GetCustomAttributes(typeof(DeserializeAsAttribute), false);
					XName name;
					if (customAttributes.Length > 0)
					{
						DeserializeAsAttribute deserializeAsAttribute = (DeserializeAsAttribute)customAttributes[0];
						name = deserializeAsAttribute.Name.AsNamespaced(this.Namespace);
					}
					else
					{
						name = propertyInfo.Name.AsNamespaced(this.Namespace);
					}
					object obj = this.GetValueFromXml(root, name, propertyInfo);
					if (obj == null)
					{
						if (type2.IsGenericType)
						{
							Type type3 = type2.GetGenericArguments()[0];
							XElement elementByName = this.GetElementByName(root, type3.Name);
							IList list = (IList)Activator.CreateInstance(type2);
							if (elementByName != null && root != null)
							{
								IEnumerable<XElement> elements = root.Elements(elementByName.Name);
								this.PopulateListFromElements(type3, elements, list);
							}
							propertyInfo.SetValue(x, list, null);
						}
					}
					else
					{
						if (type2.IsGenericType && type2.GetGenericTypeDefinition() == typeof(Nullable<>))
						{
							if (string.IsNullOrEmpty(obj.ToString()))
							{
								propertyInfo.SetValue(x, null, null);
								goto IL_4B2;
							}
							type2 = type2.GetGenericArguments()[0];
						}
						if (type2 == typeof(bool))
						{
							string s = obj.ToString().ToLower();
							propertyInfo.SetValue(x, XmlConvert.ToBoolean(s), null);
						}
						else if (type2.IsPrimitive)
						{
							propertyInfo.SetValue(x, obj.ChangeType(type2, this.Culture), null);
						}
						else if (type2.IsEnum)
						{
							object value = type2.FindEnumValue(obj.ToString(), this.Culture);
							propertyInfo.SetValue(x, value, null);
						}
						else if (type2 == typeof(Uri))
						{
							Uri value2 = new Uri(obj.ToString(), UriKind.RelativeOrAbsolute);
							propertyInfo.SetValue(x, value2, null);
						}
						else if (type2 == typeof(string))
						{
							propertyInfo.SetValue(x, obj, null);
						}
						else if (type2 == typeof(DateTime))
						{
							obj = (this.DateFormat.HasValue() ? DateTime.ParseExact(obj.ToString(), this.DateFormat, this.Culture) : DateTime.Parse(obj.ToString(), this.Culture));
							propertyInfo.SetValue(x, obj, null);
						}
						else
						{
							if (type2 == typeof(DateTimeOffset))
							{
								string text = obj.ToString();
								if (string.IsNullOrEmpty(text))
								{
									goto IL_4B2;
								}
								try
								{
									DateTimeOffset dateTimeOffset = XmlConvert.ToDateTimeOffset(text);
									propertyInfo.SetValue(x, dateTimeOffset, null);
									goto IL_4B2;
								}
								catch (Exception)
								{
									object value3;
									if (XmlDeserializer.TryGetFromString(text, out value3, type2))
									{
										propertyInfo.SetValue(x, value3, null);
									}
									else
									{
										DateTimeOffset dateTimeOffset = DateTimeOffset.Parse(text);
										propertyInfo.SetValue(x, dateTimeOffset, null);
									}
									goto IL_4B2;
								}
							}
							object value6;
							if (type2 == typeof(decimal))
							{
								obj = decimal.Parse(obj.ToString(), this.Culture);
								propertyInfo.SetValue(x, obj, null);
							}
							else if (type2 == typeof(Guid))
							{
								string value4 = obj.ToString();
								obj = (string.IsNullOrEmpty(value4) ? Guid.Empty : new Guid(obj.ToString()));
								propertyInfo.SetValue(x, obj, null);
							}
							else if (type2 == typeof(TimeSpan))
							{
								TimeSpan timeSpan = XmlConvert.ToTimeSpan(obj.ToString());
								propertyInfo.SetValue(x, timeSpan, null);
							}
							else if (type2.IsGenericType)
							{
								Type t = type2.GetGenericArguments()[0];
								IList list2 = (IList)Activator.CreateInstance(type2);
								XElement elementByName2 = this.GetElementByName(root, propertyInfo.Name.AsNamespaced(this.Namespace));
								if (elementByName2.HasElements)
								{
									XElement xelement = elementByName2.Elements().FirstOrDefault<XElement>();
									if (xelement != null)
									{
										IEnumerable<XElement> elements2 = elementByName2.Elements(xelement.Name);
										this.PopulateListFromElements(t, elements2, list2);
									}
								}
								propertyInfo.SetValue(x, list2, null);
							}
							else if (type2.IsSubclassOfRawGeneric(typeof(List<>)))
							{
								object value5 = this.HandleListDerivative(root, propertyInfo.Name, type2);
								propertyInfo.SetValue(x, value5, null);
							}
							else if (XmlDeserializer.TryGetFromString(obj.ToString(), out value6, type2))
							{
								propertyInfo.SetValue(x, value6, null);
							}
							else if (root != null)
							{
								XElement elementByName3 = this.GetElementByName(root, name);
								if (elementByName3 != null)
								{
									object value7 = this.CreateAndMap(type2, elementByName3);
									propertyInfo.SetValue(x, value7, null);
								}
							}
						}
					}
				}
				IL_4B2:;
			}
			return x;
		}

		// Token: 0x0600013E RID: 318 RVA: 0x0000576C File Offset: 0x0000396C
		private static bool TryGetFromString(string inputString, out object result, Type type)
		{
			TypeConverter converter = TypeDescriptor.GetConverter(type);
			if (converter.CanConvertFrom(typeof(string)))
			{
				result = converter.ConvertFromInvariantString(inputString);
				return true;
			}
			result = null;
			return false;
		}

		// Token: 0x0600013F RID: 319 RVA: 0x000057C0 File Offset: 0x000039C0
		private void PopulateListFromElements(Type t, IEnumerable<XElement> elements, IList list)
		{
			foreach (object value in from element in elements
			select this.CreateAndMap(t, element))
			{
				list.Add(value);
			}
		}

		// Token: 0x06000140 RID: 320 RVA: 0x00005880 File Offset: 0x00003A80
		private object HandleListDerivative(XElement root, string propName, Type type)
		{
			Type type2 = type.IsGenericType ? type.GetGenericArguments()[0] : type.BaseType.GetGenericArguments()[0];
			IList list = (IList)Activator.CreateInstance(type);
			IList<XElement> list2 = root.Descendants(type2.Name.AsNamespaced(this.Namespace)).ToList<XElement>();
			string name = type2.Name;
			DeserializeAsAttribute attribute = type2.GetAttribute<DeserializeAsAttribute>();
			if (attribute != null)
			{
				name = attribute.Name;
			}
			if (!list2.Any<XElement>())
			{
				XName name3 = name.ToLower().AsNamespaced(this.Namespace);
				list2 = root.Descendants(name3).ToList<XElement>();
			}
			if (!list2.Any<XElement>())
			{
				XName name2 = name.ToCamelCase(this.Culture).AsNamespaced(this.Namespace);
				list2 = root.Descendants(name2).ToList<XElement>();
			}
			if (!list2.Any<XElement>())
			{
				list2 = (from e in root.Descendants()
				where e.Name.LocalName.RemoveUnderscoresAndDashes() == name
				select e).ToList<XElement>();
			}
			if (!list2.Any<XElement>())
			{
				XName lowerName = name.ToLower().AsNamespaced(this.Namespace);
				list2 = (from e in root.Descendants()
				where e.Name.LocalName.RemoveUnderscoresAndDashes() == lowerName
				select e).ToList<XElement>();
			}
			this.PopulateListFromElements(type2, list2, list);
			if (!type.IsGenericType)
			{
				this.Map(list, root.Element(propName.AsNamespaced(this.Namespace)) ?? root);
			}
			return list;
		}

		// Token: 0x06000141 RID: 321 RVA: 0x00005A1C File Offset: 0x00003C1C
		protected virtual object CreateAndMap(Type t, XElement element)
		{
			object obj;
			if (t == typeof(string))
			{
				obj = element.Value;
			}
			else if (t.IsPrimitive)
			{
				obj = element.Value.ChangeType(t, this.Culture);
			}
			else
			{
				obj = Activator.CreateInstance(t);
				this.Map(obj, element);
			}
			return obj;
		}

		// Token: 0x06000142 RID: 322 RVA: 0x00005A74 File Offset: 0x00003C74
		protected virtual object GetValueFromXml(XElement root, XName name, PropertyInfo prop)
		{
			object result = null;
			if (root != null)
			{
				XElement elementByName = this.GetElementByName(root, name);
				if (elementByName == null)
				{
					XAttribute attributeByName = this.GetAttributeByName(root, name);
					if (attributeByName != null)
					{
						result = attributeByName.Value;
					}
				}
				else if (!elementByName.IsEmpty || elementByName.HasElements || elementByName.HasAttributes)
				{
					result = elementByName.Value;
				}
			}
			return result;
		}

		// Token: 0x06000143 RID: 323 RVA: 0x00005B34 File Offset: 0x00003D34
		protected virtual XElement GetElementByName(XElement root, XName name)
		{
			XName name2 = name.LocalName.ToLower().AsNamespaced(name.NamespaceName);
			XName name3 = name.LocalName.ToCamelCase(this.Culture).AsNamespaced(name.NamespaceName);
			if (root.Element(name) != null)
			{
				return root.Element(name);
			}
			if (root.Element(name2) != null)
			{
				return root.Element(name2);
			}
			if (root.Element(name3) != null)
			{
				return root.Element(name3);
			}
			if (name == "Value".AsNamespaced(name.NamespaceName))
			{
				return root;
			}
			XElement result;
			if ((result = (from d in root.Descendants()
			orderby d.Ancestors().Count<XElement>()
			select d).FirstOrDefault((XElement d) => d.Name.LocalName.RemoveUnderscoresAndDashes() == name.LocalName)) == null)
			{
				result = (from d in root.Descendants()
				orderby d.Ancestors().Count<XElement>()
				select d).FirstOrDefault((XElement d) => d.Name.LocalName.RemoveUnderscoresAndDashes() == name.LocalName.ToLower());
			}
			return result;
		}

		// Token: 0x06000144 RID: 324 RVA: 0x00005CA4 File Offset: 0x00003EA4
		protected virtual XAttribute GetAttributeByName(XElement root, XName name)
		{
			List<XName> names = new List<XName>
			{
				name.LocalName,
				name.LocalName.ToLower().AsNamespaced(name.NamespaceName),
				name.LocalName.ToCamelCase(this.Culture).AsNamespaced(name.NamespaceName)
			};
			return (from d in root.DescendantsAndSelf()
			orderby d.Ancestors().Count<XElement>()
			select d).Attributes().FirstOrDefault((XAttribute d) => names.Contains(d.Name.LocalName.RemoveUnderscoresAndDashes()));
		}
	}
}
