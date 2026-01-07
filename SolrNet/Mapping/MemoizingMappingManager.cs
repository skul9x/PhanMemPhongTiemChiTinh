using System;
using System.Collections.Generic;
using SolrNet.Utils;

namespace SolrNet.Mapping
{
	// Token: 0x02000107 RID: 263
	public class MemoizingMappingManager : IReadOnlyMappingManager
	{
		// Token: 0x06000591 RID: 1425 RVA: 0x000136A0 File Offset: 0x000118A0
		public MemoizingMappingManager(IReadOnlyMappingManager mapper)
		{
			this.memoGetFields = Memoizer.Memoize<Type, IDictionary<string, SolrFieldModel>>(new Converter<Type, IDictionary<string, SolrFieldModel>>(mapper.GetFields));
			this.memoGetUniqueKey = Memoizer.Memoize<Type, SolrFieldModel>(new Converter<Type, SolrFieldModel>(mapper.GetUniqueKey));
			this.mapper = mapper;
		}

		// Token: 0x06000592 RID: 1426 RVA: 0x000136F8 File Offset: 0x000118F8
		public IDictionary<string, SolrFieldModel> GetFields(Type type)
		{
			return this.memoGetFields(type);
		}

		// Token: 0x06000593 RID: 1427 RVA: 0x00013718 File Offset: 0x00011918
		public SolrFieldModel GetUniqueKey(Type type)
		{
			return this.memoGetUniqueKey(type);
		}

		// Token: 0x06000594 RID: 1428 RVA: 0x00013738 File Offset: 0x00011938
		public ICollection<Type> GetRegisteredTypes()
		{
			ICollection<Type> result;
			lock (this.registeredTypesLock)
			{
				if (this.registeredTypes == null)
				{
					this.registeredTypes = this.mapper.GetRegisteredTypes();
				}
				result = new List<Type>(this.registeredTypes);
			}
			return result;
		}

		// Token: 0x04000200 RID: 512
		private readonly Converter<Type, IDictionary<string, SolrFieldModel>> memoGetFields;

		// Token: 0x04000201 RID: 513
		private readonly Converter<Type, SolrFieldModel> memoGetUniqueKey;

		// Token: 0x04000202 RID: 514
		private readonly IReadOnlyMappingManager mapper;

		// Token: 0x04000203 RID: 515
		private ICollection<Type> registeredTypes;

		// Token: 0x04000204 RID: 516
		private readonly object registeredTypesLock = new object();
	}
}
