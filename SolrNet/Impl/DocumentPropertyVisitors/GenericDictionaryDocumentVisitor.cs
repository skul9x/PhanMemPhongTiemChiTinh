using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Xml.Linq;
using SolrNet.Utils;

namespace SolrNet.Impl.DocumentPropertyVisitors
{
	// Token: 0x020000A9 RID: 169
	public class GenericDictionaryDocumentVisitor : ISolrDocumentPropertyVisitor
	{
		// Token: 0x060003AC RID: 940 RVA: 0x0000BCF0 File Offset: 0x00009EF0
		public GenericDictionaryDocumentVisitor(IReadOnlyMappingManager mapper, ISolrFieldParser parser)
		{
			this.mapper = mapper;
			this.parser = parser;
			this.memoCanHandleType = Memoizer.Memoize<Type, bool>(new Converter<Type, bool>(this.CanHandleType));
			this.memoGetThisField = Memoizer.Memoize2<Type, string, SolrFieldModel>(new Func<Type, string, SolrFieldModel>(this.GetThisField));
		}

		// Token: 0x060003AD RID: 941 RVA: 0x0000BD44 File Offset: 0x00009F44
		public bool CanHandleType(Type t)
		{
			return TypeHelper.IsGenericAssignableFrom(typeof(IDictionary<, >), t);
		}

		// Token: 0x060003AE RID: 942 RVA: 0x0000BD68 File Offset: 0x00009F68
		private static object NewDictionary(Type[] typeArgs)
		{
			Type type = typeof(Dictionary<, >).MakeGenericType(typeArgs);
			return Activator.CreateInstance(type);
		}

		// Token: 0x060003AF RID: 943 RVA: 0x0000BD94 File Offset: 0x00009F94
		private static void SetKV(object dict, object key, object value)
		{
			dict.GetType().GetMethod("set_Item").Invoke(dict, new object[]
			{
				key,
				value
			});
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x0000BDCC File Offset: 0x00009FCC
		private static object ConvertTo(string s, Type t)
		{
			TypeConverter converter = TypeDescriptor.GetConverter(t);
			return converter.ConvertFrom(s);
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x0000BED8 File Offset: 0x0000A0D8
		public SolrFieldModel GetThisField(Type t, string fieldName)
		{
			ICollection<SolrFieldModel> allFields = this.mapper.GetFields(t).Values;
			IEnumerable<SolrFieldModel> source = from f in allFields
			where this.memoCanHandleType(f.Property.PropertyType)
			select f;
			IEnumerable<SolrFieldModel> source2 = from f in source
			where f.FieldName == "*" || fieldName.StartsWith(f.FieldName)
			select f;
			return source2.FirstOrDefault((SolrFieldModel f) => !allFields.Any((SolrFieldModel x) => x.FieldName == fieldName && !object.Equals(x, f)));
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x0000BF54 File Offset: 0x0000A154
		private static string GetKeyToUse(string k, string fieldName)
		{
			string result;
			if (fieldName == "*")
			{
				result = k;
			}
			else
			{
				result = k.Substring(fieldName.Length);
			}
			return result;
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x0000BF88 File Offset: 0x0000A188
		public void Visit(object doc, string fieldName, XElement field)
		{
			SolrFieldModel solrFieldModel = this.memoGetThisField(doc.GetType(), fieldName);
			if (solrFieldModel != null)
			{
				string fieldName2 = solrFieldModel.FieldName;
				Type[] genericArguments = solrFieldModel.Property.PropertyType.GetGenericArguments();
				Type t = genericArguments[0];
				Type t2 = genericArguments[1];
				object obj = solrFieldModel.Property.GetValue(doc, null) ?? GenericDictionaryDocumentVisitor.NewDictionary(genericArguments);
				string keyToUse = GenericDictionaryDocumentVisitor.GetKeyToUse(field.Attribute("name").Value, fieldName2);
				object value = this.parser.Parse(field, t2);
				GenericDictionaryDocumentVisitor.SetKV(obj, GenericDictionaryDocumentVisitor.ConvertTo(keyToUse, t), value);
				solrFieldModel.Property.SetValue(doc, obj, null);
			}
		}

		// Token: 0x0400017D RID: 381
		private readonly IReadOnlyMappingManager mapper;

		// Token: 0x0400017E RID: 382
		private readonly ISolrFieldParser parser;

		// Token: 0x0400017F RID: 383
		private readonly Converter<Type, bool> memoCanHandleType;

		// Token: 0x04000180 RID: 384
		private readonly Func<Type, string, SolrFieldModel> memoGetThisField;
	}
}
