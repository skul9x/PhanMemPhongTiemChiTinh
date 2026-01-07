using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Xml;
using RestSharp.Extensions;

namespace RestSharp.Deserializers
{
	// Token: 0x0200001F RID: 31
	public class JsonDeserializer : IDeserializer
	{
		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000120 RID: 288 RVA: 0x000048E4 File Offset: 0x00002AE4
		// (set) Token: 0x06000121 RID: 289 RVA: 0x000048EC File Offset: 0x00002AEC
		public string RootElement { get; set; }

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000122 RID: 290 RVA: 0x000048F5 File Offset: 0x00002AF5
		// (set) Token: 0x06000123 RID: 291 RVA: 0x000048FD File Offset: 0x00002AFD
		public string Namespace { get; set; }

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000124 RID: 292 RVA: 0x00004906 File Offset: 0x00002B06
		// (set) Token: 0x06000125 RID: 293 RVA: 0x0000490E File Offset: 0x00002B0E
		public string DateFormat { get; set; }

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000126 RID: 294 RVA: 0x00004917 File Offset: 0x00002B17
		// (set) Token: 0x06000127 RID: 295 RVA: 0x0000491F File Offset: 0x00002B1F
		public CultureInfo Culture { get; set; }

		// Token: 0x06000128 RID: 296 RVA: 0x00004928 File Offset: 0x00002B28
		public JsonDeserializer()
		{
			this.Culture = CultureInfo.InvariantCulture;
		}

		// Token: 0x06000129 RID: 297 RVA: 0x0000493C File Offset: 0x00002B3C
		public T Deserialize<T>(IRestResponse response)
		{
			object value = this.FindRoot(response.Content);
			return (T)((object)this.ConvertValue(typeof(T), value));
		}

		// Token: 0x0600012A RID: 298 RVA: 0x0000496C File Offset: 0x00002B6C
		private object FindRoot(string content)
		{
			object obj = SimpleJson.DeserializeObject(content);
			if (this.RootElement.HasValue())
			{
				IDictionary<string, object> dictionary = obj as IDictionary<string, object>;
				object result;
				if (dictionary != null && dictionary.TryGetValue(this.RootElement, out result))
				{
					return result;
				}
			}
			return obj;
		}

		// Token: 0x0600012B RID: 299 RVA: 0x000049B4 File Offset: 0x00002BB4
		private object Map(object target, IDictionary<string, object> data)
		{
			Type type = target.GetType();
			List<PropertyInfo> list = (from p in type.GetProperties()
			where p.CanWrite
			select p).ToList<PropertyInfo>();
			foreach (PropertyInfo propertyInfo in list)
			{
				Type propertyType = propertyInfo.PropertyType;
				object[] customAttributes = propertyInfo.GetCustomAttributes(typeof(DeserializeAsAttribute), false);
				string name;
				if (customAttributes.Length > 0)
				{
					DeserializeAsAttribute deserializeAsAttribute = (DeserializeAsAttribute)customAttributes[0];
					name = deserializeAsAttribute.Name;
				}
				else
				{
					name = propertyInfo.Name;
				}
				string[] array = name.Split(new char[]
				{
					'.'
				});
				IDictionary<string, object> dictionary = data;
				object obj = null;
				for (int i = 0; i < array.Length; i++)
				{
					string text = array[i].GetNameVariants(this.Culture).FirstOrDefault(new Func<string, bool>(dictionary.ContainsKey));
					if (text == null)
					{
						break;
					}
					if (i == array.Length - 1)
					{
						obj = dictionary[text];
					}
					else
					{
						dictionary = (IDictionary<string, object>)dictionary[text];
					}
				}
				if (obj != null)
				{
					propertyInfo.SetValue(target, this.ConvertValue(propertyType, obj), null);
				}
			}
			return target;
		}

		// Token: 0x0600012C RID: 300 RVA: 0x00004B10 File Offset: 0x00002D10
		private IDictionary BuildDictionary(Type type, object parent)
		{
			IDictionary dictionary = (IDictionary)Activator.CreateInstance(type);
			Type type2 = type.GetGenericArguments()[0];
			Type type3 = type.GetGenericArguments()[1];
			foreach (KeyValuePair<string, object> keyValuePair in ((IDictionary<string, object>)parent))
			{
				object key = (type2 != typeof(string)) ? Convert.ChangeType(keyValuePair.Key, type2, CultureInfo.InvariantCulture) : keyValuePair.Key;
				object value;
				if (type3.IsGenericType && type3.GetGenericTypeDefinition() == typeof(List<>))
				{
					value = this.BuildList(type3, keyValuePair.Value);
				}
				else
				{
					value = this.ConvertValue(type3, keyValuePair.Value);
				}
				dictionary.Add(key, value);
			}
			return dictionary;
		}

		// Token: 0x0600012D RID: 301 RVA: 0x00004C20 File Offset: 0x00002E20
		private IList BuildList(Type type, object parent)
		{
			IList list = (IList)Activator.CreateInstance(type);
			Type type2 = type.GetInterfaces().First((Type x) => x.IsGenericType && x.GetGenericTypeDefinition() == typeof(IList<>));
			Type type3 = type2.GetGenericArguments()[0];
			if (parent is IList)
			{
				using (IEnumerator enumerator = ((IList)parent).GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						if (type3.IsPrimitive)
						{
							object value = this.ConvertValue(type3, obj);
							list.Add(value);
						}
						else if (type3 == typeof(string))
						{
							if (obj == null)
							{
								list.Add(null);
							}
							else
							{
								list.Add(obj.ToString());
							}
						}
						else if (obj == null)
						{
							list.Add(null);
						}
						else
						{
							object value2 = this.ConvertValue(type3, obj);
							list.Add(value2);
						}
					}
					return list;
				}
			}
			list.Add(this.ConvertValue(type3, parent));
			return list;
		}

		// Token: 0x0600012E RID: 302 RVA: 0x00004D38 File Offset: 0x00002F38
		private object ConvertValue(Type type, object value)
		{
			string text = Convert.ToString(value, this.Culture);
			if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>))
			{
				if (string.IsNullOrEmpty(text))
				{
					return null;
				}
				type = type.GetGenericArguments()[0];
			}
			if (type == typeof(object))
			{
				if (value == null)
				{
					return null;
				}
				type = value.GetType();
			}
			if (type.IsPrimitive)
			{
				return value.ChangeType(type, this.Culture);
			}
			if (type.IsEnum)
			{
				return type.FindEnumValue(text, this.Culture);
			}
			if (type == typeof(Uri))
			{
				return new Uri(text, UriKind.RelativeOrAbsolute);
			}
			if (type == typeof(string))
			{
				return text;
			}
			if (type == typeof(DateTime) || type == typeof(DateTimeOffset))
			{
				DateTime dateTime;
				if (this.DateFormat.HasValue())
				{
					dateTime = DateTime.ParseExact(text, this.DateFormat, this.Culture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal);
				}
				else
				{
					dateTime = text.ParseJsonDate(this.Culture);
				}
				if (type == typeof(DateTime))
				{
					return dateTime;
				}
				if (type == typeof(DateTimeOffset))
				{
					return dateTime;
				}
				return null;
			}
			else if (type == typeof(decimal))
			{
				if (value is double)
				{
					return (decimal)((double)value);
				}
				if (text.Contains("e"))
				{
					return decimal.Parse(text, NumberStyles.Float, this.Culture);
				}
				return decimal.Parse(text, this.Culture);
			}
			else
			{
				if (type == typeof(Guid))
				{
					return string.IsNullOrEmpty(text) ? Guid.Empty : new Guid(text);
				}
				if (type == typeof(TimeSpan))
				{
					TimeSpan timeSpan;
					if (TimeSpan.TryParse(text, out timeSpan))
					{
						return timeSpan;
					}
					return XmlConvert.ToTimeSpan(text);
				}
				else if (type.IsGenericType)
				{
					Type genericTypeDefinition = type.GetGenericTypeDefinition();
					if (genericTypeDefinition == typeof(List<>))
					{
						return this.BuildList(type, value);
					}
					if (genericTypeDefinition == typeof(Dictionary<, >))
					{
						return this.BuildDictionary(type, value);
					}
					return this.CreateAndMap(type, value);
				}
				else
				{
					if (type.IsSubclassOfRawGeneric(typeof(List<>)))
					{
						return this.BuildList(type, value);
					}
					if (type == typeof(JsonObject))
					{
						return this.BuildDictionary(typeof(Dictionary<string, object>), value);
					}
					return this.CreateAndMap(type, value);
				}
			}
		}

		// Token: 0x0600012F RID: 303 RVA: 0x00004FE4 File Offset: 0x000031E4
		private object CreateAndMap(Type type, object element)
		{
			object obj = Activator.CreateInstance(type);
			this.Map(obj, (IDictionary<string, object>)element);
			return obj;
		}
	}
}
