using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using SolrNet.Attributes;

namespace SolrNet.Mapping
{
	// Token: 0x020000F4 RID: 244
	public class AttributesMappingManager : IReadOnlyMappingManager
	{
		// Token: 0x060004DD RID: 1245 RVA: 0x000122EC File Offset: 0x000104EC
		public virtual IEnumerable<KeyValuePair<PropertyInfo, T[]>> GetPropertiesWithAttribute<T>(Type type) where T : Attribute
		{
			PropertyInfo[] properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Public);
			IEnumerable<KeyValuePair<PropertyInfo, T[]>> source = from prop in properties
			select new KeyValuePair<PropertyInfo, T[]>(prop, this.GetCustomAttributes<T>(prop));
			return from kv in source
			where kv.Value.Length > 0
			select kv;
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x000123D0 File Offset: 0x000105D0
		public IDictionary<string, SolrFieldModel> GetFields(Type type)
		{
			IEnumerable<KeyValuePair<PropertyInfo, SolrFieldAttribute[]>> propertiesWithAttribute = this.GetPropertiesWithAttribute<SolrFieldAttribute>(type);
			return (from kv in propertiesWithAttribute
			select new SolrFieldModel(kv.Key, kv.Value[0].FieldName ?? kv.Key.Name, new float?(kv.Value[0].Boost)) into m
			select new KeyValuePair<string, SolrFieldModel>(m.FieldName, m)).ToDictionary((KeyValuePair<string, SolrFieldModel> kv) => kv.Key, (KeyValuePair<string, SolrFieldModel> kv) => kv.Value);
		}

		// Token: 0x060004DF RID: 1247 RVA: 0x00012478 File Offset: 0x00010678
		public virtual T[] GetCustomAttributes<T>(PropertyInfo prop) where T : Attribute
		{
			return (T[])prop.GetCustomAttributes(typeof(T), true);
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x000124E4 File Offset: 0x000106E4
		public SolrFieldModel GetUniqueKey(Type type)
		{
			IEnumerable<KeyValuePair<PropertyInfo, SolrUniqueKeyAttribute[]>> propertiesWithAttribute = this.GetPropertiesWithAttribute<SolrUniqueKeyAttribute>(type);
			IEnumerable<SolrFieldModel> source = from kv in propertiesWithAttribute
			select new SolrFieldModel(kv.Key, kv.Value[0].FieldName ?? kv.Key.Name, null);
			return source.FirstOrDefault<SolrFieldModel>();
		}

		// Token: 0x060004E1 RID: 1249 RVA: 0x0001252C File Offset: 0x0001072C
		public ICollection<Type> GetRegisteredTypes()
		{
			List<Type> list = new List<Type>();
			foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
			{
				try
				{
					foreach (Type type in assembly.GetTypes())
					{
						if (this.GetFields(type).Count > 0)
						{
							list.Add(type);
						}
					}
				}
				catch (ReflectionTypeLoadException)
				{
				}
			}
			return list;
		}
	}
}
