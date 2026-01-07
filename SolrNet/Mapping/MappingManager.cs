using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace SolrNet.Mapping
{
	// Token: 0x02000106 RID: 262
	public class MappingManager : IMappingManager, IReadOnlyMappingManager
	{
		// Token: 0x06000583 RID: 1411 RVA: 0x00013130 File Offset: 0x00011330
		public void Add(PropertyInfo property)
		{
			if (property == null)
			{
				throw new ArgumentNullException("property");
			}
			this.Add(property, property.Name);
		}

		// Token: 0x06000584 RID: 1412 RVA: 0x00013168 File Offset: 0x00011368
		public void Add(PropertyInfo property, string fieldName)
		{
			if (property == null)
			{
				throw new ArgumentNullException("property");
			}
			if (fieldName == null)
			{
				throw new ArgumentNullException("fieldName");
			}
			this.Add(property, fieldName, null);
		}

		// Token: 0x06000585 RID: 1413 RVA: 0x000131E8 File Offset: 0x000113E8
		public void Add(PropertyInfo property, string fieldName, float? boost)
		{
			if (property == null)
			{
				throw new ArgumentNullException("property");
			}
			if (fieldName == null)
			{
				throw new ArgumentNullException("fieldName");
			}
			Type key = property.DeclaringType ?? property.ReflectedType;
			Dictionary<string, SolrFieldModel> dictionary;
			if (!this.mappings.ContainsKey(key))
			{
				dictionary = new Dictionary<string, SolrFieldModel>();
				this.mappings[key] = dictionary;
			}
			else
			{
				dictionary = this.mappings[key];
			}
			KeyValuePair<string, SolrFieldModel> keyValuePair = dictionary.FirstOrDefault((KeyValuePair<string, SolrFieldModel> k) => k.Value.Property == property);
			if (keyValuePair.Key != null)
			{
				dictionary.Remove(keyValuePair.Key);
			}
			SolrFieldModel value = new SolrFieldModel(property, fieldName, boost);
			dictionary[fieldName] = value;
		}

		// Token: 0x06000586 RID: 1414 RVA: 0x00013358 File Offset: 0x00011558
		public IDictionary<string, SolrFieldModel> GetFields(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			return (from m in this.mappings
			where m.Key.IsAssignableFrom(type)
			select m).SelectMany((KeyValuePair<Type, Dictionary<string, SolrFieldModel>> kvp) => kvp.Value).ToDictionary((KeyValuePair<string, SolrFieldModel> pair) => pair.Key, (KeyValuePair<string, SolrFieldModel> pair) => pair.Value);
		}

		// Token: 0x06000587 RID: 1415 RVA: 0x0001345C File Offset: 0x0001165C
		public void SetUniqueKey(PropertyInfo property)
		{
			if (property == null)
			{
				throw new ArgumentNullException("property");
			}
			Type type = property.DeclaringType ?? property.ReflectedType;
			if (!this.mappings.ContainsKey(type))
			{
				throw new ArgumentException(string.Format("Property '{0}.{1}' not mapped. Please use Add() to map it first", type, property.Name));
			}
			Dictionary<string, SolrFieldModel> source = this.mappings[type];
			SolrFieldModel solrFieldModel = (from kvp in source
			where kvp.Value.Property == property
			select kvp.Value).FirstOrDefault<SolrFieldModel>();
			if (solrFieldModel == null)
			{
				throw new ArgumentException(string.Format("Property '{0}.{1}' not mapped. Please use Add() to map it first", type, property.Name));
			}
			this.uniqueKeys[type] = solrFieldModel;
		}

		// Token: 0x06000588 RID: 1416 RVA: 0x000135A8 File Offset: 0x000117A8
		public SolrFieldModel GetUniqueKey(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			return (from k in this.uniqueKeys
			where k.Key.IsAssignableFrom(type)
			select k into x
			select x.Value).FirstOrDefault<SolrFieldModel>();
		}

		// Token: 0x06000589 RID: 1417 RVA: 0x00013640 File Offset: 0x00011840
		public ICollection<Type> GetRegisteredTypes()
		{
			return (from k in this.mappings
			select k.Key).ToList<Type>();
		}

		// Token: 0x040001F8 RID: 504
		private readonly IDictionary<Type, Dictionary<string, SolrFieldModel>> mappings = new Dictionary<Type, Dictionary<string, SolrFieldModel>>();

		// Token: 0x040001F9 RID: 505
		private readonly IDictionary<Type, SolrFieldModel> uniqueKeys = new Dictionary<Type, SolrFieldModel>();
	}
}
