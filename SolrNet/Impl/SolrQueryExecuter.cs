using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;
using SolrNet.Commands.Parameters;
using SolrNet.Exceptions;
using SolrNet.Utils;

namespace SolrNet.Impl
{
	// Token: 0x0200012C RID: 300
	public class SolrQueryExecuter<T> : ISolrQueryExecuter<T>
	{
		// Token: 0x17000160 RID: 352
		// (get) Token: 0x06000623 RID: 1571 RVA: 0x00016518 File Offset: 0x00014718
		// (set) Token: 0x06000624 RID: 1572 RVA: 0x0001652F File Offset: 0x0001472F
		public int DefaultRows { get; set; }

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x06000625 RID: 1573 RVA: 0x00016538 File Offset: 0x00014738
		// (set) Token: 0x06000626 RID: 1574 RVA: 0x0001654F File Offset: 0x0001474F
		public string Handler { get; set; }

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x06000627 RID: 1575 RVA: 0x00016558 File Offset: 0x00014758
		// (set) Token: 0x06000628 RID: 1576 RVA: 0x0001656F File Offset: 0x0001476F
		public string MoreLikeThisHandler { get; set; }

		// Token: 0x06000629 RID: 1577 RVA: 0x00016578 File Offset: 0x00014778
		public SolrQueryExecuter(ISolrAbstractResponseParser<T> resultParser, ISolrConnection connection, ISolrQuerySerializer querySerializer, ISolrFacetQuerySerializer facetQuerySerializer, ISolrMoreLikeThisHandlerQueryResultsParser<T> mlthResultParser)
		{
			this.resultParser = resultParser;
			this.mlthResultParser = mlthResultParser;
			this.connection = connection;
			this.querySerializer = querySerializer;
			this.facetQuerySerializer = facetQuerySerializer;
			this.DefaultRows = SolrQueryExecuter<T>.ConstDefaultRows;
			this.Handler = SolrQueryExecuter<T>.DefaultHandler;
			this.MoreLikeThisHandler = SolrQueryExecuter<T>.DefaultMoreLikeThisHandler;
		}

		// Token: 0x0600062A RID: 1578 RVA: 0x00016C50 File Offset: 0x00014E50
		public IEnumerable<KeyValuePair<string, string>> GetCommonParameters(CommonQueryOptions options)
		{
			if (options != null)
			{
				if (options.StartOrCursor != null)
				{
					yield return options.StartOrCursor.Switch<KeyValuePair<string, string>>((StartOrCursor.Start start) => KV.Create<string, string>("start", start.Row.ToString()), (StartOrCursor.Cursor cursor) => KV.Create<string, string>("cursorMark", cursor.ToString()));
				}
				else if (options.Start != null)
				{
					yield return KV.Create<string, string>("start", options.Start.ToString());
				}
				yield return KV.Create<string, string>("rows", ((options.Rows != null) ? options.Rows.Value : this.DefaultRows).ToString());
				if (options.Fields != null && options.Fields.Count > 0)
				{
					yield return KV.Create<string, string>("fl", string.Join(",", options.Fields.ToArray<string>()));
				}
				foreach (KeyValuePair<string, string> p in this.GetFilterQueries(options.FilterQueries))
				{
					yield return p;
				}
				foreach (KeyValuePair<string, string> p2 in this.GetFacetFieldOptions(options.Facet))
				{
					yield return p2;
				}
				if (options.ExtraParams != null)
				{
					foreach (KeyValuePair<string, string> p3 in options.ExtraParams)
					{
						yield return p3;
					}
				}
				if (options.Debug)
				{
					yield return KV.Create<string, string>("debugQuery", "true");
				}
			}
			yield break;
		}

		// Token: 0x0600062B RID: 1579 RVA: 0x000178B8 File Offset: 0x00015AB8
		public IEnumerable<KeyValuePair<string, string>> GetAllParameters(ISolrQuery Query, QueryOptions options)
		{
			yield return KV.Create<string, string>("q", this.querySerializer.Serialize(Query));
			if (options != null)
			{
				foreach (KeyValuePair<string, string> p in this.GetCommonParameters(options))
				{
					yield return p;
				}
				if (options.OrderBy != null && options.OrderBy.Count > 0)
				{
					yield return KV.Create<string, string>("sort", string.Join(",", (from x in options.OrderBy
					select x.ToString()).ToArray<string>()));
				}
				foreach (KeyValuePair<string, string> p2 in this.GetHighlightingParameters(options))
				{
					yield return p2;
				}
				foreach (KeyValuePair<string, string> p3 in this.GetSpellCheckingParameters(options))
				{
					yield return p3;
				}
				foreach (KeyValuePair<string, string> p4 in SolrQueryExecuter<T>.GetTermsParameters(options))
				{
					yield return p4;
				}
				if (options.MoreLikeThis != null)
				{
					foreach (KeyValuePair<string, string> p5 in this.GetMoreLikeThisParameters(options.MoreLikeThis))
					{
						yield return p5;
					}
				}
				foreach (KeyValuePair<string, string> p6 in this.GetStatsQueryOptions(options))
				{
					yield return p6;
				}
				foreach (KeyValuePair<string, string> p7 in this.GetCollapseQueryOptions(options))
				{
					yield return p7;
				}
				foreach (KeyValuePair<string, string> p8 in SolrQueryExecuter<T>.GetTermVectorQueryOptions(options))
				{
					yield return p8;
				}
				foreach (KeyValuePair<string, string> p9 in this.GetGroupingQueryOptions(options))
				{
					yield return p9;
				}
				foreach (KeyValuePair<string, string> p10 in SolrQueryExecuter<T>.GetCollapseExpandOptions(options.CollapseExpand, new Func<ISolrQuery, string>(this.querySerializer.Serialize)))
				{
					yield return p10;
				}
				foreach (KeyValuePair<string, string> p11 in this.GetClusteringParameters(options))
				{
					yield return p11;
				}
			}
			yield break;
		}

		// Token: 0x0600062C RID: 1580 RVA: 0x00017CFC File Offset: 0x00015EFC
		public IEnumerable<KeyValuePair<string, string>> GetAllMoreLikeThisHandlerParameters(SolrMLTQuery query, MoreLikeThisHandlerQueryOptions options)
		{
			yield return query.Switch<KeyValuePair<string, string>>((ISolrQuery q) => KV.Create<string, string>("q", this.querySerializer.Serialize(q)), (string body) => KV.Create<string, string>("stream.body", body), (Uri url) => KV.Create<string, string>("stream.url", url.ToString()));
			if (options != null)
			{
				foreach (KeyValuePair<string, string> p in this.GetCommonParameters(options))
				{
					yield return p;
				}
				foreach (KeyValuePair<string, string> p2 in this.GetMoreLikeThisHandlerParameters(options.Parameters))
				{
					yield return p2;
				}
			}
			yield break;
		}

		// Token: 0x0600062D RID: 1581 RVA: 0x00018390 File Offset: 0x00016590
		public IEnumerable<KeyValuePair<string, string>> GetFacetFieldOptions(FacetParameters fp)
		{
			if (fp != null)
			{
				if (fp.Queries != null && fp.Queries.Count != 0)
				{
					yield return KV.Create<string, string>("facet", "true");
					foreach (ISolrFacetQuery fq in fp.Queries)
					{
						foreach (KeyValuePair<string, string> fqv in this.facetQuerySerializer.Serialize(fq))
						{
							yield return fqv;
						}
					}
					if (fp.Prefix != null)
					{
						yield return KV.Create<string, string>("facet.prefix", fp.Prefix);
					}
					if (fp.EnumCacheMinDf != null)
					{
						yield return KV.Create<string, string>("facet.enum.cache.minDf", fp.EnumCacheMinDf.ToString());
					}
					if (fp.Limit != null)
					{
						yield return KV.Create<string, string>("facet.limit", fp.Limit.ToString());
					}
					if (fp.MinCount != null)
					{
						yield return KV.Create<string, string>("facet.mincount", fp.MinCount.ToString());
					}
					if (fp.Missing != null)
					{
						yield return KV.Create<string, string>("facet.missing", fp.Missing.ToString().ToLowerInvariant());
					}
					if (fp.Offset != null)
					{
						yield return KV.Create<string, string>("facet.offset", fp.Offset.ToString());
					}
					if (fp.Sort != null)
					{
						yield return KV.Create<string, string>("facet.sort", fp.Sort.ToString().ToLowerInvariant());
					}
					if (fp.Threads != null)
					{
						yield return KV.Create<string, string>("facet.threads", fp.Threads.ToString().ToLowerInvariant());
					}
				}
			}
			yield break;
		}

		// Token: 0x0600062E RID: 1582 RVA: 0x0001870C File Offset: 0x0001690C
		public IEnumerable<KeyValuePair<string, string>> GetMoreLikeThisHandlerParameters(MoreLikeThisHandlerParameters mlt)
		{
			if (mlt.MatchInclude != null)
			{
				yield return KV.Create<string, string>("mlt.match.include", mlt.MatchInclude.Value.ToString().ToLowerInvariant());
			}
			if (mlt.MatchOffset != null)
			{
				yield return KV.Create<string, string>("mlt.match.offset", mlt.MatchOffset.Value.ToString());
			}
			if (mlt.ShowTerms != null)
			{
				yield return KV.Create<string, string>("mlt.interestingTerms", mlt.ShowTerms.ToString().ToLowerInvariant());
			}
			foreach (KeyValuePair<string, string> p in this.GetMoreLikeThisParameters(mlt))
			{
				yield return p;
			}
			yield break;
		}

		// Token: 0x0600062F RID: 1583 RVA: 0x00018C5C File Offset: 0x00016E5C
		public IEnumerable<KeyValuePair<string, string>> GetMoreLikeThisParameters(MoreLikeThisParameters mlt)
		{
			yield return KV.Create<string, string>("mlt", "true");
			if (mlt.Fields != null)
			{
				yield return KV.Create<string, string>("mlt.fl", string.Join(",", mlt.Fields.ToArray<string>()));
			}
			if (mlt.Boost != null)
			{
				yield return KV.Create<string, string>("mlt.boost", mlt.Boost.ToString().ToLowerInvariant());
			}
			if (mlt.Count != null)
			{
				yield return KV.Create<string, string>("mlt.count", mlt.Count.ToString());
			}
			if (mlt.MaxQueryTerms != null)
			{
				yield return KV.Create<string, string>("mlt.maxqt", mlt.MaxQueryTerms.ToString());
			}
			if (mlt.MaxTokens != null)
			{
				yield return KV.Create<string, string>("mlt.maxntp", mlt.MaxTokens.ToString());
			}
			if (mlt.MaxWordLength != null)
			{
				yield return KV.Create<string, string>("mlt.maxwl", mlt.MaxWordLength.ToString());
			}
			if (mlt.MinDocFreq != null)
			{
				yield return KV.Create<string, string>("mlt.mindf", mlt.MinDocFreq.ToString());
			}
			if (mlt.MinTermFreq != null)
			{
				yield return KV.Create<string, string>("mlt.mintf", mlt.MinTermFreq.ToString());
			}
			if (mlt.MinWordLength != null)
			{
				yield return KV.Create<string, string>("mlt.minwl", mlt.MinWordLength.ToString());
			}
			if (mlt.QueryFields != null && mlt.QueryFields.Count > 0)
			{
				yield return KV.Create<string, string>("mlt.qf", string.Join(",", mlt.QueryFields.ToArray<string>()));
			}
			yield break;
		}

		// Token: 0x06000630 RID: 1584 RVA: 0x00018ED0 File Offset: 0x000170D0
		public IEnumerable<KeyValuePair<string, string>> GetFilterQueries(ICollection<ISolrQuery> filterQueries)
		{
			if (filterQueries != null && filterQueries.Count != 0)
			{
				foreach (ISolrQuery fq in filterQueries)
				{
					yield return new KeyValuePair<string, string>("fq", this.querySerializer.Serialize(fq));
				}
			}
			yield break;
		}

		// Token: 0x06000631 RID: 1585 RVA: 0x00018EF8 File Offset: 0x000170F8
		public IDictionary<string, string> GetHighlightingParameters(QueryOptions Options)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			if (Options.Highlight != null)
			{
				HighlightingParameters highlight = Options.Highlight;
				dictionary["hl"] = "true";
				if (highlight.Fields != null)
				{
					dictionary["hl.fl"] = string.Join(",", highlight.Fields.ToArray<string>());
				}
				if (highlight.Snippets != null)
				{
					dictionary["hl.snippets"] = highlight.Snippets.Value.ToString();
				}
				if (highlight.Fragsize != null)
				{
					dictionary["hl.fragsize"] = highlight.Fragsize.Value.ToString();
				}
				if (highlight.RequireFieldMatch != null)
				{
					dictionary["hl.requireFieldMatch"] = highlight.RequireFieldMatch.Value.ToString().ToLowerInvariant();
				}
				if (highlight.AlternateField != null)
				{
					dictionary["hl.alternateField"] = highlight.AlternateField;
				}
				if (highlight.BeforeTerm != null)
				{
					dictionary[(highlight.UseFastVectorHighlighter == true) ? "hl.tag.pre" : "hl.simple.pre"] = highlight.BeforeTerm;
				}
				if (highlight.AfterTerm != null)
				{
					dictionary[(highlight.UseFastVectorHighlighter == true) ? "hl.tag.post" : "hl.simple.post"] = highlight.AfterTerm;
				}
				if (highlight.Query != null)
				{
					dictionary["hl.q"] = this.querySerializer.Serialize(highlight.Query);
				}
				if (highlight.RegexSlop != null)
				{
					dictionary["hl.regex.slop"] = Convert.ToString(highlight.RegexSlop.Value, CultureInfo.InvariantCulture);
				}
				if (highlight.RegexPattern != null)
				{
					dictionary["hl.regex.pattern"] = highlight.RegexPattern;
				}
				if (highlight.RegexMaxAnalyzedChars != null)
				{
					dictionary["hl.regex.maxAnalyzedChars"] = highlight.RegexMaxAnalyzedChars.Value.ToString();
				}
				if (highlight.UsePhraseHighlighter != null)
				{
					dictionary["hl.usePhraseHighlighter"] = highlight.UsePhraseHighlighter.Value.ToString().ToLowerInvariant();
				}
				if (highlight.UseFastVectorHighlighter != null)
				{
					dictionary["hl.useFastVectorHighlighter"] = highlight.UseFastVectorHighlighter.Value.ToString().ToLowerInvariant();
				}
				if (highlight.HighlightMultiTerm != null)
				{
					dictionary["hl.highlightMultiTerm"] = highlight.HighlightMultiTerm.Value.ToString().ToLowerInvariant();
				}
				if (highlight.MergeContiguous != null)
				{
					dictionary["hl.mergeContiguous"] = highlight.MergeContiguous.Value.ToString().ToLowerInvariant();
				}
				if (highlight.MaxAnalyzedChars != null)
				{
					dictionary["hl.maxAnalyzedChars"] = highlight.MaxAnalyzedChars.Value.ToString();
				}
				if (highlight.MaxAlternateFieldLength != null)
				{
					dictionary["hl.maxAlternateFieldLength"] = highlight.MaxAlternateFieldLength.Value.ToString();
				}
				if (highlight.Fragmenter != null)
				{
					dictionary["hl.fragmenter"] = ((highlight.Fragmenter.Value == SolrHighlightFragmenter.Regex) ? "regex" : "gap");
				}
			}
			return dictionary;
		}

		// Token: 0x06000632 RID: 1586 RVA: 0x00019730 File Offset: 0x00017930
		public IEnumerable<KeyValuePair<string, string>> GetSpellCheckingParameters(QueryOptions Options)
		{
			SpellCheckingParameters spellCheck = Options.SpellCheck;
			if (spellCheck != null)
			{
				yield return KV.Create<string, string>("spellcheck", "true");
				if (!string.IsNullOrEmpty(spellCheck.Query))
				{
					yield return KV.Create<string, string>("spellcheck.q", spellCheck.Query);
				}
				if (spellCheck.Build != null)
				{
					yield return KV.Create<string, string>("spellcheck.build", spellCheck.Build.ToString().ToLowerInvariant());
				}
				if (spellCheck.Collate != null)
				{
					yield return KV.Create<string, string>("spellcheck.collate", spellCheck.Collate.ToString().ToLowerInvariant());
				}
				if (spellCheck.Count != null)
				{
					yield return KV.Create<string, string>("spellcheck.count", spellCheck.Count.ToString());
				}
				if (!string.IsNullOrEmpty(spellCheck.Dictionary))
				{
					yield return KV.Create<string, string>("spellcheck.dictionary", spellCheck.Dictionary);
				}
				if (spellCheck.OnlyMorePopular != null)
				{
					yield return KV.Create<string, string>("spellcheck.onlyMorePopular", spellCheck.OnlyMorePopular.ToString().ToLowerInvariant());
				}
				if (spellCheck.Reload != null)
				{
					yield return KV.Create<string, string>("spellcheck.reload", spellCheck.Reload.ToString().ToLowerInvariant());
				}
			}
			yield break;
		}

		// Token: 0x06000633 RID: 1587 RVA: 0x00019C9C File Offset: 0x00017E9C
		public IEnumerable<KeyValuePair<string, string>> GetStatsQueryOptions(QueryOptions options)
		{
			if (options.Stats != null && options.Stats.FieldsWithFacets.Count != 0)
			{
				yield return KV.Create<string, string>("stats", "true");
				foreach (KeyValuePair<string, ICollection<string>> fieldAndFacet in options.Stats.FieldsWithFacets)
				{
					KeyValuePair<string, ICollection<string>> keyValuePair = fieldAndFacet;
					string field = keyValuePair.Key;
					if (!string.IsNullOrEmpty(field))
					{
						keyValuePair = fieldAndFacet;
						ICollection<string> facets = keyValuePair.Value;
						yield return KV.Create<string, string>("stats.field", field);
						if (facets != null && facets.Count > 0)
						{
							foreach (string facet in facets)
							{
								if (!string.IsNullOrEmpty(facet))
								{
									yield return KV.Create<string, string>(string.Format("f.{0}.stats.facet", field), facet);
								}
							}
						}
					}
				}
				if (options.Stats.Facets != null && options.Stats.Facets.Count != 0)
				{
					foreach (string facet2 in options.Stats.Facets)
					{
						if (!string.IsNullOrEmpty(facet2))
						{
							yield return KV.Create<string, string>("stats.facet", facet2);
						}
					}
				}
			}
			yield break;
		}

		// Token: 0x06000634 RID: 1588 RVA: 0x00019FAC File Offset: 0x000181AC
		public IEnumerable<KeyValuePair<string, string>> GetCollapseQueryOptions(QueryOptions options)
		{
			if (options.Collapse != null && !string.IsNullOrEmpty(options.Collapse.Field))
			{
				yield return KV.Create<string, string>("collapse.field", options.Collapse.Field);
				if (options.Collapse.Threshold != null)
				{
					yield return KV.Create<string, string>("collapse.threshold", options.Collapse.Threshold.ToString());
				}
				yield return KV.Create<string, string>("collapse.type", options.Collapse.Type.ToString());
				yield return KV.Create<string, string>("collapse.facet", options.Collapse.FacetMode.ToString().ToLowerInvariant());
				if (options.Collapse.MaxDocs != null)
				{
					yield return KV.Create<string, string>("collapse.maxdocs", options.Collapse.MaxDocs.ToString());
				}
			}
			yield break;
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x0001A28C File Offset: 0x0001848C
		public static IEnumerable<string> GetTermVectorParameterOptions(TermVectorParameterOptions o)
		{
			if ((o & TermVectorParameterOptions.All) == TermVectorParameterOptions.All)
			{
				yield return "tv.all";
			}
			else
			{
				if ((o & TermVectorParameterOptions.TermFrequency_InverseDocumentFrequency) == TermVectorParameterOptions.TermFrequency_InverseDocumentFrequency)
				{
					yield return "tv.tf";
					yield return "tv.df";
					yield return "tv.tf_idf";
				}
				if ((o & TermVectorParameterOptions.Offsets) == TermVectorParameterOptions.Offsets)
				{
					yield return "tv.offsets";
				}
				if ((o & TermVectorParameterOptions.Positions) == TermVectorParameterOptions.Positions)
				{
					yield return "tv.positions";
				}
				if ((o & TermVectorParameterOptions.DocumentFrequency) == TermVectorParameterOptions.DocumentFrequency)
				{
					yield return "tv.df";
				}
				if ((o & TermVectorParameterOptions.TermFrequency) == TermVectorParameterOptions.TermFrequency)
				{
					yield return "tv.tf";
				}
			}
			yield break;
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x0001A5BC File Offset: 0x000187BC
		public static IEnumerable<KeyValuePair<string, string>> GetTermVectorQueryOptions(QueryOptions options)
		{
			if (options.TermVector != null && options.TermVector.Fields.Any<string>())
			{
				yield return KV.Create<string, string>("tv", "true");
				if (options.TermVector.Fields != null)
				{
					string fields = string.Join(",", options.TermVector.Fields.ToArray<string>());
					if (!string.IsNullOrEmpty(fields))
					{
						yield return KV.Create<string, string>("tv.fl", fields);
					}
				}
				foreach (string o in SolrQueryExecuter<T>.GetTermVectorParameterOptions(options.TermVector.Options).Distinct<string>())
				{
					yield return KV.Create<string, string>(o, "true");
				}
			}
			yield break;
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x0001ADEC File Offset: 0x00018FEC
		public IEnumerable<KeyValuePair<string, string>> GetGroupingQueryOptions(QueryOptions options)
		{
			if (options.Grouping != null)
			{
				yield return KV.Create<string, string>("group", true.ToString().ToLowerInvariant());
				if (options.Grouping.Fields != null)
				{
					foreach (string groupfield in options.Grouping.Fields)
					{
						if (!string.IsNullOrEmpty(groupfield))
						{
							yield return KV.Create<string, string>("group.field", groupfield);
						}
					}
				}
				if (options.Grouping.Limit != null)
				{
					yield return KV.Create<string, string>("group.limit", options.Grouping.Limit.ToString());
				}
				if (options.Grouping.Offset != null)
				{
					yield return KV.Create<string, string>("group.offset", options.Grouping.Offset.ToString());
				}
				if (options.Grouping.Main != null)
				{
					yield return KV.Create<string, string>("group.main", options.Grouping.Main.ToString().ToLowerInvariant());
				}
				if (options.Grouping.Query != null)
				{
					foreach (ISolrQuery query2 in from query in options.Grouping.Query
					where query != null
					select query)
					{
						yield return KV.Create<string, string>("group.query", this.querySerializer.Serialize(query2));
					}
				}
				if (!string.IsNullOrEmpty(options.Grouping.Func))
				{
					yield return KV.Create<string, string>("group.func", options.Grouping.Func);
				}
				if (options.Grouping.OrderBy != null && options.Grouping.OrderBy.Count > 0)
				{
					yield return KV.Create<string, string>("group.sort", string.Join(",", (from x in options.Grouping.OrderBy
					select x.ToString()).ToArray<string>()));
				}
				if (options.Grouping.Ngroups != null)
				{
					yield return KV.Create<string, string>("group.ngroups", options.Grouping.Ngroups.ToString().ToLowerInvariant());
				}
				if (options.Grouping.Truncate != null)
				{
					yield return KV.Create<string, string>("group.truncate", options.Grouping.Truncate.ToString().ToLowerInvariant());
				}
				if (options.Grouping.CachePercent != null)
				{
					yield return KV.Create<string, string>("group.cache.percent", options.Grouping.CachePercent.ToString());
				}
				yield return KV.Create<string, string>("group.format", options.Grouping.Format.ToString().ToLowerInvariant());
			}
			yield break;
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x0001B08C File Offset: 0x0001928C
		public static IEnumerable<KeyValuePair<string, string>> GetCollapseOptions(CollapseExpandParameters options)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			yield return KV.Create<string, string>("field", options.Field);
			if (options.NullPolicy != null)
			{
				yield return KV.Create<string, string>("nullPolicy", options.NullPolicy.Policy);
			}
			if (options.MinOrMaxField != null)
			{
				yield return options.MinOrMaxField.Switch<KeyValuePair<string, string>>((CollapseExpandParameters.MinOrMax.Min x) => KV.Create<string, string>("min", x.Field), (CollapseExpandParameters.MinOrMax.Max x) => KV.Create<string, string>("max", x.Field));
			}
			yield break;
		}

		// Token: 0x06000639 RID: 1593 RVA: 0x0001B37C File Offset: 0x0001957C
		public static IEnumerable<KeyValuePair<string, string>> GetExpandOptions(ExpandParameters parameters, Func<ISolrQuery, string> serializer)
		{
			if (parameters != null)
			{
				yield return KV.Create<string, string>("expand", "true");
				if (parameters.Rows != null)
				{
					yield return KV.Create<string, string>("expand.rows", parameters.Rows.Value.ToString());
				}
				if (parameters.Sort != null)
				{
					yield return KV.Create<string, string>("expand.sort", parameters.Sort.ToString());
				}
				if (serializer == null)
				{
					throw new ArgumentNullException("serializer");
				}
				if (parameters.Query != null)
				{
					yield return KV.Create<string, string>("expand.q", serializer(parameters.Query));
				}
				if (parameters.FilterQuery != null)
				{
					yield return KV.Create<string, string>("expand.fq", serializer(parameters.FilterQuery));
				}
			}
			yield break;
		}

		// Token: 0x0600063A RID: 1594 RVA: 0x0001B694 File Offset: 0x00019894
		public static IEnumerable<KeyValuePair<string, string>> GetCollapseExpandOptions(CollapseExpandParameters options, Func<ISolrQuery, string> serializer)
		{
			if (options != null)
			{
				string[] collapseValues = (from x in SolrQueryExecuter<T>.GetCollapseOptions(options)
				select x.Key + "=" + x.Value).ToArray<string>();
				yield return KV.Create<string, string>("fq", "{!collapse " + string.Join(" ", collapseValues) + "}");
				foreach (KeyValuePair<string, string> kv in SolrQueryExecuter<T>.GetExpandOptions(options.Expand, serializer))
				{
					yield return kv;
				}
			}
			yield break;
		}

		// Token: 0x0600063B RID: 1595 RVA: 0x0001BC5C File Offset: 0x00019E5C
		public IEnumerable<KeyValuePair<string, string>> GetClusteringParameters(QueryOptions options)
		{
			if (options.Clustering != null)
			{
				ClusteringParameters clst = options.Clustering;
				yield return KV.Create<string, string>("clustering", true.ToString().ToLowerInvariant());
				if (clst.Engine != null)
				{
					yield return KV.Create<string, string>("clustering.engine", clst.Engine);
				}
				if (clst.Results != null)
				{
					yield return KV.Create<string, string>("clustering.results", clst.Results.ToString().ToLowerInvariant());
				}
				if (clst.Collection != null)
				{
					yield return KV.Create<string, string>("clustering.collection", clst.Collection.ToString().ToLowerInvariant());
				}
				if (clst.Algorithm != null)
				{
					yield return KV.Create<string, string>("carrot.algorithm", clst.Algorithm);
				}
				if (clst.Title != null)
				{
					yield return KV.Create<string, string>("carrot.title", clst.Title);
				}
				if (clst.Snippet != null)
				{
					yield return KV.Create<string, string>("carrot.snippet", clst.Snippet);
				}
				if (clst.Url != null)
				{
					yield return KV.Create<string, string>("carrot.url", clst.Url);
				}
				if (clst.ProduceSummary != null)
				{
					yield return KV.Create<string, string>("carrot.produceSummary", clst.ProduceSummary.ToString().ToLowerInvariant());
				}
				if (clst.FragSize != null)
				{
					yield return KV.Create<string, string>("carrot.fragSize", clst.FragSize.ToString());
				}
				if (clst.NumDescriptions != null)
				{
					yield return KV.Create<string, string>("carrot.numDescriptions", clst.NumDescriptions.ToString());
				}
				if (clst.SubClusters != null)
				{
					yield return KV.Create<string, string>("carrot.outputSubClusters", clst.SubClusters.ToString().ToLowerInvariant());
				}
				if (clst.LexicalResources != null)
				{
					yield return KV.Create<string, string>("carrot.lexicalResourcesDir", clst.LexicalResources);
				}
			}
			yield break;
		}

		// Token: 0x0600063C RID: 1596 RVA: 0x0001C410 File Offset: 0x0001A610
		public static IEnumerable<KeyValuePair<string, string>> GetTermsParameters(QueryOptions Options)
		{
			TermsParameters terms = Options.Terms;
			if (terms != null)
			{
				if (terms.Fields == null || !terms.Fields.Any<string>())
				{
					throw new SolrNetException("Terms field can't be empty or null");
				}
				yield return KV.Create<string, string>("terms", "true");
				foreach (string field in terms.Fields)
				{
					yield return KV.Create<string, string>("terms.fl", field);
				}
				if (!string.IsNullOrEmpty(terms.Prefix))
				{
					yield return KV.Create<string, string>("terms.prefix", terms.Prefix);
				}
				if (terms.Sort != null)
				{
					yield return KV.Create<string, string>("terms.sort", terms.Sort.ToString());
				}
				if (terms.Limit != null)
				{
					yield return KV.Create<string, string>("terms.limit", terms.Limit.ToString());
				}
				if (!string.IsNullOrEmpty(terms.Lower))
				{
					yield return KV.Create<string, string>("terms.lower", terms.Lower);
				}
				if (terms.LowerInclude != null)
				{
					yield return KV.Create<string, string>("terms.lower.incl", terms.LowerInclude.ToString().ToLowerInvariant());
				}
				if (!string.IsNullOrEmpty(terms.Upper))
				{
					yield return KV.Create<string, string>("terms.upper", terms.Upper);
				}
				if (terms.UpperInclude != null)
				{
					yield return KV.Create<string, string>("terms.upper.incl", terms.UpperInclude.ToString().ToLowerInvariant());
				}
				if (terms.MaxCount != null)
				{
					yield return KV.Create<string, string>("terms.maxcount", terms.MaxCount.ToString());
				}
				if (terms.MinCount != null)
				{
					yield return KV.Create<string, string>("terms.mincount", terms.MinCount.ToString());
				}
				if (terms.Raw != null)
				{
					yield return KV.Create<string, string>("terms.raw", terms.Raw.ToString().ToLowerInvariant());
				}
				if (!string.IsNullOrEmpty(terms.Regex))
				{
					yield return KV.Create<string, string>("terms.regex", terms.Regex);
				}
				if (terms.RegexFlag != null)
				{
					foreach (RegexFlag flag in terms.RegexFlag)
					{
						yield return KV.Create<string, string>("terms.regex.flag", flag.ToString());
					}
				}
			}
			yield break;
		}

		// Token: 0x0600063D RID: 1597 RVA: 0x0001C434 File Offset: 0x0001A634
		public SolrQueryResults<T> Execute(ISolrQuery q, QueryOptions options)
		{
			IEnumerable<KeyValuePair<string, string>> allParameters = this.GetAllParameters(q, options);
			SolrQueryResults<T> solrQueryResults = new SolrQueryResults<T>();
			string text = this.connection.Get(this.Handler, allParameters);
			XDocument xml = XDocument.Parse(text);
			this.resultParser.Parse(xml, solrQueryResults);
			return solrQueryResults;
		}

		// Token: 0x0600063E RID: 1598 RVA: 0x0001C480 File Offset: 0x0001A680
		public SolrQueryResults<T> ExecuteString(string query)
		{
			SolrQueryResults<T> solrQueryResults = new SolrQueryResults<T>();
			string @string = this.connection.GetString(query);
			XDocument xml = XDocument.Parse(@string);
			this.resultParser.Parse(xml, solrQueryResults);
			return solrQueryResults;
		}

		// Token: 0x0600063F RID: 1599 RVA: 0x0001C4BC File Offset: 0x0001A6BC
		public SolrMoreLikeThisHandlerResults<T> Execute(SolrMLTQuery q, MoreLikeThisHandlerQueryOptions options)
		{
			List<KeyValuePair<string, string>> parameters = this.GetAllMoreLikeThisHandlerParameters(q, options).ToList<KeyValuePair<string, string>>();
			string r = this.connection.Get(this.MoreLikeThisHandler, parameters);
			return this.mlthResultParser.Parse(r);
		}

		// Token: 0x0400023B RID: 571
		private readonly ISolrAbstractResponseParser<T> resultParser;

		// Token: 0x0400023C RID: 572
		private readonly ISolrMoreLikeThisHandlerQueryResultsParser<T> mlthResultParser;

		// Token: 0x0400023D RID: 573
		private readonly ISolrConnection connection;

		// Token: 0x0400023E RID: 574
		private readonly ISolrQuerySerializer querySerializer;

		// Token: 0x0400023F RID: 575
		private readonly ISolrFacetQuerySerializer facetQuerySerializer;

		// Token: 0x04000240 RID: 576
		public static readonly int ConstDefaultRows = 100000000;

		// Token: 0x04000241 RID: 577
		public static readonly string DefaultHandler = "/select";

		// Token: 0x04000242 RID: 578
		public static readonly string DefaultMoreLikeThisHandler = "/mlt";
	}
}
