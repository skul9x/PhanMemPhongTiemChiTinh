using System;
using System.Collections.Generic;
using System.Xml.Linq;
using SolrNet.Commands;
using SolrNet.Commands.Parameters;
using SolrNet.Schema;

namespace SolrNet.Impl
{
	// Token: 0x0200013B RID: 315
	public class SolrBasicServer<T> : ISolrBasicOperations<T>, ISolrBasicReadOnlyOperations<T>
	{
		// Token: 0x0600069B RID: 1691 RVA: 0x0001CBDC File Offset: 0x0001ADDC
		public SolrBasicServer(ISolrConnection connection, ISolrQueryExecuter<T> queryExecuter, ISolrDocumentSerializer<T> documentSerializer, ISolrSchemaParser schemaParser, ISolrHeaderResponseParser headerParser, ISolrQuerySerializer querySerializer, ISolrDIHStatusParser dihStatusParser, ISolrExtractResponseParser extractResponseParser)
		{
			this.connection = connection;
			this.extractResponseParser = extractResponseParser;
			this.queryExecuter = queryExecuter;
			this.documentSerializer = documentSerializer;
			this.schemaParser = schemaParser;
			this.headerParser = headerParser;
			this.querySerializer = querySerializer;
			this.dihStatusParser = dihStatusParser;
		}

		// Token: 0x0600069C RID: 1692 RVA: 0x0001CC30 File Offset: 0x0001AE30
		public ResponseHeader Commit(CommitOptions options)
		{
			options = (options ?? new CommitOptions());
			CommitCommand cmd = new CommitCommand
			{
				WaitFlush = options.WaitFlush,
				WaitSearcher = options.WaitSearcher,
				ExpungeDeletes = options.ExpungeDeletes,
				MaxSegments = options.MaxSegments
			};
			return this.SendAndParseHeader(cmd);
		}

		// Token: 0x0600069D RID: 1693 RVA: 0x0001CC94 File Offset: 0x0001AE94
		public ResponseHeader Optimize(CommitOptions options)
		{
			options = (options ?? new CommitOptions());
			OptimizeCommand cmd = new OptimizeCommand
			{
				WaitFlush = options.WaitFlush,
				WaitSearcher = options.WaitSearcher,
				ExpungeDeletes = options.ExpungeDeletes,
				MaxSegments = options.MaxSegments
			};
			return this.SendAndParseHeader(cmd);
		}

		// Token: 0x0600069E RID: 1694 RVA: 0x0001CCF8 File Offset: 0x0001AEF8
		public ResponseHeader Rollback()
		{
			return this.SendAndParseHeader(new RollbackCommand());
		}

		// Token: 0x0600069F RID: 1695 RVA: 0x0001CD18 File Offset: 0x0001AF18
		public ResponseHeader AddWithBoost(IEnumerable<KeyValuePair<T, double?>> docs, AddParameters parameters)
		{
			AddCommand<T> cmd = new AddCommand<T>(docs, this.documentSerializer, parameters);
			return this.SendAndParseHeader(cmd);
		}

		// Token: 0x060006A0 RID: 1696 RVA: 0x0001CD40 File Offset: 0x0001AF40
		public ExtractResponse Extract(ExtractParameters parameters)
		{
			ExtractCommand cmd = new ExtractCommand(parameters);
			return this.SendAndParseExtract(cmd);
		}

		// Token: 0x060006A1 RID: 1697 RVA: 0x0001CD60 File Offset: 0x0001AF60
		public ResponseHeader Delete(IEnumerable<string> ids, ISolrQuery q, DeleteParameters parameters)
		{
			DeleteCommand cmd = new DeleteCommand(new DeleteByIdAndOrQueryParam(ids, q, this.querySerializer), parameters);
			return this.SendAndParseHeader(cmd);
		}

		// Token: 0x060006A2 RID: 1698 RVA: 0x0001CD90 File Offset: 0x0001AF90
		public ResponseHeader Delete(IEnumerable<string> ids, ISolrQuery q)
		{
			DeleteCommand cmd = new DeleteCommand(new DeleteByIdAndOrQueryParam(ids, q, this.querySerializer), null);
			return this.SendAndParseHeader(cmd);
		}

		// Token: 0x060006A3 RID: 1699 RVA: 0x0001CDC0 File Offset: 0x0001AFC0
		public SolrQueryResults<T> Query(ISolrQuery query, QueryOptions options)
		{
			return this.queryExecuter.Execute(query, options);
		}

		// Token: 0x060006A4 RID: 1700 RVA: 0x0001CDE0 File Offset: 0x0001AFE0
		public SolrQueryResults<T> QueryString(string query)
		{
			return this.queryExecuter.ExecuteString(query);
		}

		// Token: 0x060006A5 RID: 1701 RVA: 0x0001CE00 File Offset: 0x0001B000
		public string Send(ISolrCommand cmd)
		{
			return cmd.Execute(this.connection);
		}

		// Token: 0x060006A6 RID: 1702 RVA: 0x0001CE20 File Offset: 0x0001B020
		public ExtractResponse SendAndParseExtract(ISolrCommand cmd)
		{
			string text = this.Send(cmd);
			XDocument response = XDocument.Parse(text);
			return this.extractResponseParser.Parse(response);
		}

		// Token: 0x060006A7 RID: 1703 RVA: 0x0001CE50 File Offset: 0x0001B050
		public ResponseHeader SendAndParseHeader(ISolrCommand cmd)
		{
			string text = this.Send(cmd);
			XDocument response = XDocument.Parse(text);
			return this.headerParser.Parse(response);
		}

		// Token: 0x060006A8 RID: 1704 RVA: 0x0001CE80 File Offset: 0x0001B080
		public ResponseHeader Ping()
		{
			return this.SendAndParseHeader(new PingCommand());
		}

		// Token: 0x060006A9 RID: 1705 RVA: 0x0001CEA0 File Offset: 0x0001B0A0
		public SolrSchema GetSchema(string schemaFileName)
		{
			string text = this.connection.Get("/admin/file", new KeyValuePair<string, string>[]
			{
				new KeyValuePair<string, string>("file", schemaFileName)
			});
			XDocument solrSchemaXml = XDocument.Parse(text);
			return this.schemaParser.Parse(solrSchemaXml);
		}

		// Token: 0x060006AA RID: 1706 RVA: 0x0001CEF8 File Offset: 0x0001B0F8
		public SolrDIHStatus GetDIHStatus(KeyValuePair<string, string> options)
		{
			string text = this.connection.Get("/dataimport", null);
			XDocument solrDIHStatusXml = XDocument.Parse(text);
			return this.dihStatusParser.Parse(solrDIHStatusXml);
		}

		// Token: 0x060006AB RID: 1707 RVA: 0x0001CF30 File Offset: 0x0001B130
		public SolrMoreLikeThisHandlerResults<T> MoreLikeThis(SolrMLTQuery query, MoreLikeThisHandlerQueryOptions options)
		{
			return this.queryExecuter.Execute(query, options);
		}

		// Token: 0x04000277 RID: 631
		private readonly ISolrConnection connection;

		// Token: 0x04000278 RID: 632
		private readonly ISolrQueryExecuter<T> queryExecuter;

		// Token: 0x04000279 RID: 633
		private readonly ISolrDocumentSerializer<T> documentSerializer;

		// Token: 0x0400027A RID: 634
		private readonly ISolrSchemaParser schemaParser;

		// Token: 0x0400027B RID: 635
		private readonly ISolrHeaderResponseParser headerParser;

		// Token: 0x0400027C RID: 636
		private readonly ISolrQuerySerializer querySerializer;

		// Token: 0x0400027D RID: 637
		private readonly ISolrDIHStatusParser dihStatusParser;

		// Token: 0x0400027E RID: 638
		private readonly ISolrExtractResponseParser extractResponseParser;
	}
}
