using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace SolrNet.Mapping
{
	// Token: 0x020000F3 RID: 243
	public class AllPropertiesMappingManager : IReadOnlyMappingManager
	{
		// Token: 0x060004D4 RID: 1236 RVA: 0x0001214C File Offset: 0x0001034C
		public IDictionary<string, SolrFieldModel> GetFields(Type type)
		{
			PropertyInfo[] properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Public);
			return (from prop in properties
			select new SolrFieldModel(prop, prop.Name, null) into m
			select new KeyValuePair<string, SolrFieldModel>(m.FieldName, m)).ToDictionary((KeyValuePair<string, SolrFieldModel> kv) => kv.Key, (KeyValuePair<string, SolrFieldModel> kv) => kv.Value);
		}

		// Token: 0x060004D5 RID: 1237 RVA: 0x000121F8 File Offset: 0x000103F8
		public SolrFieldModel GetUniqueKey(Type type)
		{
			SolrFieldModel result;
			try
			{
				PropertyInfo propertyInfo = this.uniqueKeys[type];
				result = new SolrFieldModel(propertyInfo, propertyInfo.Name, null);
			}
			catch (KeyNotFoundException)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060004D6 RID: 1238 RVA: 0x00012244 File Offset: 0x00010444
		public ICollection<Type> GetRegisteredTypes()
		{
			return new List<Type>();
		}

		// Token: 0x060004D7 RID: 1239 RVA: 0x0001225C File Offset: 0x0001045C
		public void SetUniqueKey(PropertyInfo property)
		{
			if (property == null)
			{
				throw new ArgumentNullException("property");
			}
			Type reflectedType = property.ReflectedType;
			this.uniqueKeys[reflectedType] = property;
		}

		// Token: 0x040001C5 RID: 453
		private readonly IDictionary<Type, PropertyInfo> uniqueKeys = new Dictionary<Type, PropertyInfo>();
	}
}
