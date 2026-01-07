using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using SolrNet.Commands.Parameters;
using SolrNet.Exceptions;
using SolrNet.Mapping.Validation;
using SolrNet.Schema;

namespace SolrNet.Impl
{
	// Token: 0x0200013D RID: 317
	public class SolrServer<T> : ISolrOperations<T>, ISolrReadOnlyOperations<T>, ISolrBasicReadOnlyOperations<T>
	{
		// Token: 0x060006AE RID: 1710 RVA: 0x0001CF66 File Offset: 0x0001B166
		public SolrServer(ISolrBasicOperations<T> basicServer, IReadOnlyMappingManager mappingManager, IMappingValidator _schemaMappingValidator)
		{
			this.basicServer = basicServer;
			this.mappingManager = mappingManager;
			this._schemaMappingValidator = _schemaMappingValidator;
		}

		// Token: 0x060006AF RID: 1711 RVA: 0x0001CF88 File Offset: 0x0001B188
		public SolrQueryResults<T> Query(ISolrQuery query, QueryOptions options)
		{
			return this.basicServer.Query(query, options);
		}

		// Token: 0x060006B0 RID: 1712 RVA: 0x0001CFA8 File Offset: 0x0001B1A8
		public SolrQueryResults<T> QueryString(string query)
		{
			return this.basicServer.QueryString(query);
		}

		// Token: 0x060006B1 RID: 1713 RVA: 0x0001CFC8 File Offset: 0x0001B1C8
		public ResponseHeader Ping()
		{
			return this.basicServer.Ping();
		}

		// Token: 0x060006B2 RID: 1714 RVA: 0x0001CFE8 File Offset: 0x0001B1E8
		public SolrQueryResults<T> Query(string q)
		{
			return this.Query(new SolrQuery(q));
		}

		// Token: 0x060006B3 RID: 1715 RVA: 0x0001D008 File Offset: 0x0001B208
		public SolrQueryResults<T> Query(string q, ICollection<SortOrder> orders)
		{
			return this.Query(new SolrQuery(q), orders);
		}

		// Token: 0x060006B4 RID: 1716 RVA: 0x0001D028 File Offset: 0x0001B228
		public SolrQueryResults<T> Query(string q, QueryOptions options)
		{
			return this.basicServer.Query(new SolrQuery(q), options);
		}

		// Token: 0x060006B5 RID: 1717 RVA: 0x0001D04C File Offset: 0x0001B24C
		public SolrQueryResults<T> Query(ISolrQuery q)
		{
			return this.Query(q, new QueryOptions());
		}

		// Token: 0x060006B6 RID: 1718 RVA: 0x0001D06C File Offset: 0x0001B26C
		public SolrQueryResults<T> Query(ISolrQuery query, ICollection<SortOrder> orders)
		{
			return this.Query(query, new QueryOptions
			{
				OrderBy = orders
			});
		}

		// Token: 0x060006B7 RID: 1719 RVA: 0x0001D094 File Offset: 0x0001B294
		public ICollection<KeyValuePair<string, int>> FacetFieldQuery(SolrFacetFieldQuery facet)
		{
			SolrQueryResults<T> solrQueryResults = this.basicServer.Query(SolrQuery.All, new QueryOptions
			{
				Rows = new int?(0),
				Facet = new FacetParameters
				{
					Queries = new SolrFacetFieldQuery[]
					{
						facet
					}
				}
			});
			return solrQueryResults.FacetFields[facet.Field];
		}

		// Token: 0x060006B8 RID: 1720 RVA: 0x0001D100 File Offset: 0x0001B300
		public ResponseHeader BuildSpellCheckDictionary()
		{
			SolrQueryResults<T> solrQueryResults = this.basicServer.Query(SolrQuery.All, new QueryOptions
			{
				Rows = new int?(0),
				SpellCheck = new SpellCheckingParameters
				{
					Build = new bool?(true)
				}
			});
			return solrQueryResults.Header;
		}

		// Token: 0x060006B9 RID: 1721 RVA: 0x0001D158 File Offset: 0x0001B358
		public ResponseHeader AddWithBoost(T doc, double boost)
		{
			return this.AddWithBoost(doc, boost, null);
		}

		// Token: 0x060006BA RID: 1722 RVA: 0x0001D174 File Offset: 0x0001B374
		public ResponseHeader AddWithBoost(T doc, double boost, AddParameters parameters)
		{
			return ((ISolrOperations<!0>)this).AddRangeWithBoost(new KeyValuePair<T, double?>[]
			{
				new KeyValuePair<T, double?>(doc, new double?(boost))
			}, parameters);
		}

		// Token: 0x060006BB RID: 1723 RVA: 0x0001D1B0 File Offset: 0x0001B3B0
		public ExtractResponse Extract(ExtractParameters parameters)
		{
			return this.basicServer.Extract(parameters);
		}

		// Token: 0x060006BC RID: 1724 RVA: 0x0001D1D0 File Offset: 0x0001B3D0
		[Obsolete("Use AddRange instead")]
		public ResponseHeader Add(IEnumerable<T> docs)
		{
			return this.Add(docs, null);
		}

		// Token: 0x060006BD RID: 1725 RVA: 0x0001D1EC File Offset: 0x0001B3EC
		public ResponseHeader AddRange(IEnumerable<T> docs)
		{
			return this.AddRange(docs, null);
		}

		// Token: 0x060006BE RID: 1726 RVA: 0x0001D228 File Offset: 0x0001B428
		[Obsolete("Use AddRange instead")]
		public ResponseHeader Add(IEnumerable<T> docs, AddParameters parameters)
		{
			return this.basicServer.AddWithBoost(from d in docs
			select new KeyValuePair<T, double?>(d, null), parameters);
		}

		// Token: 0x060006BF RID: 1727 RVA: 0x0001D28C File Offset: 0x0001B48C
		public ResponseHeader AddRange(IEnumerable<T> docs, AddParameters parameters)
		{
			return this.basicServer.AddWithBoost(from d in docs
			select new KeyValuePair<T, double?>(d, null), parameters);
		}

		// Token: 0x060006C0 RID: 1728 RVA: 0x0001D2D0 File Offset: 0x0001B4D0
		[Obsolete("Use AddRangeWithBoost instead")]
		ResponseHeader ISolrOperations<!0>.AddWithBoost(IEnumerable<KeyValuePair<T, double?>> docs)
		{
			return ((ISolrOperations<!0>)this).AddWithBoost(docs, null);
		}

		// Token: 0x060006C1 RID: 1729 RVA: 0x0001D2EC File Offset: 0x0001B4EC
		public ResponseHeader AddRangeWithBoost(IEnumerable<KeyValuePair<T, double?>> docs)
		{
			return ((ISolrOperations<!0>)this).AddRangeWithBoost(docs, null);
		}

		// Token: 0x060006C2 RID: 1730 RVA: 0x0001D308 File Offset: 0x0001B508
		[Obsolete("Use AddRangeWithBoost instead")]
		ResponseHeader ISolrOperations<!0>.AddWithBoost(IEnumerable<KeyValuePair<T, double?>> docs, AddParameters parameters)
		{
			return this.basicServer.AddWithBoost(docs, parameters);
		}

		// Token: 0x060006C3 RID: 1731 RVA: 0x0001D328 File Offset: 0x0001B528
		public ResponseHeader AddRangeWithBoost(IEnumerable<KeyValuePair<T, double?>> docs, AddParameters parameters)
		{
			return this.basicServer.AddWithBoost(docs, parameters);
		}

		// Token: 0x060006C4 RID: 1732 RVA: 0x0001D348 File Offset: 0x0001B548
		public ResponseHeader Delete(IEnumerable<string> ids)
		{
			return this.basicServer.Delete(ids, null, null);
		}

		// Token: 0x060006C5 RID: 1733 RVA: 0x0001D368 File Offset: 0x0001B568
		public ResponseHeader Delete(IEnumerable<string> ids, DeleteParameters parameters)
		{
			return this.basicServer.Delete(ids, null, parameters);
		}

		// Token: 0x060006C6 RID: 1734 RVA: 0x0001D388 File Offset: 0x0001B588
		public ResponseHeader Delete(T doc)
		{
			return this.Delete(doc, null);
		}

		// Token: 0x060006C7 RID: 1735 RVA: 0x0001D3A4 File Offset: 0x0001B5A4
		public ResponseHeader Delete(T doc, DeleteParameters parameters)
		{
			object id = this.GetId(doc);
			return this.Delete(id.ToString(), parameters);
		}

		// Token: 0x060006C8 RID: 1736 RVA: 0x0001D3CC File Offset: 0x0001B5CC
		public ResponseHeader Delete(IEnumerable<T> docs)
		{
			return this.Delete(docs, null);
		}

		// Token: 0x060006C9 RID: 1737 RVA: 0x0001D44C File Offset: 0x0001B64C
		public ResponseHeader Delete(IEnumerable<T> docs, DeleteParameters parameters)
		{
			return this.basicServer.Delete(docs.Select(delegate(T d)
			{
				SolrFieldModel uniqueKey = this.mappingManager.GetUniqueKey(typeof(T));
				if (uniqueKey == null)
				{
					throw new SolrNetException(string.Format("This operation requires a unique key, but type '{0}' has no declared unique key", typeof(T)));
				}
				return Convert.ToString(uniqueKey.Property.GetValue(d, null));
			}), null, parameters);
		}

		// Token: 0x060006CA RID: 1738 RVA: 0x0001D480 File Offset: 0x0001B680
		private object GetId(T doc)
		{
			SolrFieldModel uniqueKey = this.mappingManager.GetUniqueKey(typeof(T));
			if (uniqueKey == null)
			{
				throw new SolrNetException(string.Format("This operation requires a unique key, but type '{0}' has no declared unique key", typeof(T)));
			}
			PropertyInfo property = uniqueKey.Property;
			return property.GetValue(doc, null);
		}

		// Token: 0x060006CB RID: 1739 RVA: 0x0001D4E4 File Offset: 0x0001B6E4
		ResponseHeader ISolrOperations<!0>.Delete(ISolrQuery q)
		{
			return this.basicServer.Delete(null, q, null);
		}

		// Token: 0x060006CC RID: 1740 RVA: 0x0001D504 File Offset: 0x0001B704
		public ResponseHeader Delete(ISolrQuery q, DeleteParameters parameters)
		{
			return this.basicServer.Delete(null, q, parameters);
		}

		// Token: 0x060006CD RID: 1741 RVA: 0x0001D524 File Offset: 0x0001B724
		public ResponseHeader Delete(string id)
		{
			return this.basicServer.Delete(new string[]
			{
				id
			}, null, null);
		}

		// Token: 0x060006CE RID: 1742 RVA: 0x0001D550 File Offset: 0x0001B750
		public ResponseHeader Delete(string id, DeleteParameters parameters)
		{
			return this.basicServer.Delete(new string[]
			{
				id
			}, null, parameters);
		}

		// Token: 0x060006CF RID: 1743 RVA: 0x0001D57C File Offset: 0x0001B77C
		ResponseHeader ISolrOperations<!0>.Delete(IEnumerable<string> ids, ISolrQuery q)
		{
			return this.basicServer.Delete(ids, q, null);
		}

		// Token: 0x060006D0 RID: 1744 RVA: 0x0001D59C File Offset: 0x0001B79C
		ResponseHeader ISolrOperations<!0>.Delete(IEnumerable<string> ids, ISolrQuery q, DeleteParameters parameters)
		{
			return this.basicServer.Delete(ids, q, parameters);
		}

		// Token: 0x060006D1 RID: 1745 RVA: 0x0001D5BC File Offset: 0x0001B7BC
		public ResponseHeader Commit()
		{
			return this.basicServer.Commit(null);
		}

		// Token: 0x060006D2 RID: 1746 RVA: 0x0001D5DC File Offset: 0x0001B7DC
		public ResponseHeader Rollback()
		{
			return this.basicServer.Rollback();
		}

		// Token: 0x060006D3 RID: 1747 RVA: 0x0001D5FC File Offset: 0x0001B7FC
		public ResponseHeader Optimize()
		{
			return this.basicServer.Optimize(null);
		}

		// Token: 0x060006D4 RID: 1748 RVA: 0x0001D61C File Offset: 0x0001B81C
		public ResponseHeader Add(T doc)
		{
			return this.Add(doc, null);
		}

		// Token: 0x060006D5 RID: 1749 RVA: 0x0001D638 File Offset: 0x0001B838
		public ResponseHeader Add(T doc, AddParameters parameters)
		{
			return this.AddRange(new T[]
			{
				doc
			}, parameters);
		}

		// Token: 0x060006D6 RID: 1750 RVA: 0x0001D664 File Offset: 0x0001B864
		public SolrSchema GetSchema()
		{
			return this.basicServer.GetSchema("schema.xml");
		}

		// Token: 0x060006D7 RID: 1751 RVA: 0x0001D688 File Offset: 0x0001B888
		public SolrSchema GetSchema(string schemaFileName)
		{
			return this.basicServer.GetSchema(schemaFileName);
		}

		// Token: 0x060006D8 RID: 1752 RVA: 0x0001D6A8 File Offset: 0x0001B8A8
		public IEnumerable<ValidationResult> EnumerateValidationResults()
		{
			SolrSchema schema = this.GetSchema();
			return this._schemaMappingValidator.EnumerateValidationResults(typeof(T), schema);
		}

		// Token: 0x060006D9 RID: 1753 RVA: 0x0001D6D8 File Offset: 0x0001B8D8
		public SolrDIHStatus GetDIHStatus(KeyValuePair<string, string> options)
		{
			return this.basicServer.GetDIHStatus(options);
		}

		// Token: 0x060006DA RID: 1754 RVA: 0x0001D6F8 File Offset: 0x0001B8F8
		public SolrMoreLikeThisHandlerResults<T> MoreLikeThis(SolrMLTQuery query, MoreLikeThisHandlerQueryOptions options)
		{
			return this.basicServer.MoreLikeThis(query, options);
		}

		// Token: 0x0400027F RID: 639
		private readonly ISolrBasicOperations<T> basicServer;

		// Token: 0x04000280 RID: 640
		private readonly IReadOnlyMappingManager mappingManager;

		// Token: 0x04000281 RID: 641
		private readonly IMappingValidator _schemaMappingValidator;
	}
}
