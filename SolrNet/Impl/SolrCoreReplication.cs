using System;
using System.Collections.Generic;
using System.Xml.Linq;
using SolrNet.Commands.Replication;

namespace SolrNet.Impl
{
	// Token: 0x0200004F RID: 79
	public class SolrCoreReplication : ISolrCoreReplication
	{
		// Token: 0x0600015F RID: 351 RVA: 0x00004D9C File Offset: 0x00002F9C
		public SolrCoreReplication(ISolrConnection connection, ISolrReplicationStatusResponseParser statusParser, ISolrReplicationIndexVersionResponseParser indexversionParser, ISolrReplicationDetailsResponseParser detailsParser)
		{
			this.connection = connection;
			this.statusParser = statusParser;
			this.indexversionParser = indexversionParser;
			this.detailsParser = detailsParser;
		}

		// Token: 0x06000160 RID: 352 RVA: 0x00004DC4 File Offset: 0x00002FC4
		public ReplicationStatusResponse EnableReplication()
		{
			return this.SendAndParseStatus(new EnableReplicationCommand());
		}

		// Token: 0x06000161 RID: 353 RVA: 0x00004DE4 File Offset: 0x00002FE4
		public ReplicationStatusResponse DisableReplication()
		{
			return this.SendAndParseStatus(new DisableReplicationCommand());
		}

		// Token: 0x06000162 RID: 354 RVA: 0x00004E04 File Offset: 0x00003004
		public ReplicationIndexVersionResponse IndexVersion()
		{
			return this.SendAndParseIndexVersion(new IndexVersionCommand());
		}

		// Token: 0x06000163 RID: 355 RVA: 0x00004E24 File Offset: 0x00003024
		public ReplicationDetailsResponse Details()
		{
			return this.SendAndParseDetails(new DetailsCommand());
		}

		// Token: 0x06000164 RID: 356 RVA: 0x00004E44 File Offset: 0x00003044
		public ReplicationStatusResponse EnablePoll()
		{
			return this.SendAndParseStatus(new EnablePollCommand());
		}

		// Token: 0x06000165 RID: 357 RVA: 0x00004E64 File Offset: 0x00003064
		public ReplicationStatusResponse DisablePoll()
		{
			return this.SendAndParseStatus(new DisablePollCommand());
		}

		// Token: 0x06000166 RID: 358 RVA: 0x00004E84 File Offset: 0x00003084
		public ReplicationStatusResponse FetchIndex()
		{
			return this.FetchIndex(null);
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00004EA0 File Offset: 0x000030A0
		public ReplicationStatusResponse FetchIndex(IEnumerable<KeyValuePair<string, string>> parameters)
		{
			return this.SendAndParseStatus(new FetchIndexCommand(parameters));
		}

		// Token: 0x06000168 RID: 360 RVA: 0x00004EC0 File Offset: 0x000030C0
		public ReplicationStatusResponse AbortFetch()
		{
			return this.SendAndParseStatus(new AbortFetchCommand());
		}

		// Token: 0x06000169 RID: 361 RVA: 0x00004EE0 File Offset: 0x000030E0
		public ReplicationStatusResponse SendAndParseStatus(ISolrCommand cmd)
		{
			string text = this.Send(cmd);
			XDocument xml = XDocument.Parse(text);
			return this.statusParser.Parse(xml);
		}

		// Token: 0x0600016A RID: 362 RVA: 0x00004F10 File Offset: 0x00003110
		public ReplicationIndexVersionResponse SendAndParseIndexVersion(ISolrCommand cmd)
		{
			string text = this.Send(cmd);
			XDocument xml = XDocument.Parse(text);
			return this.indexversionParser.Parse(xml);
		}

		// Token: 0x0600016B RID: 363 RVA: 0x00004F40 File Offset: 0x00003140
		public ReplicationDetailsResponse SendAndParseDetails(ISolrCommand cmd)
		{
			string text = this.Send(cmd);
			XDocument xml = XDocument.Parse(text);
			return this.detailsParser.Parse(xml);
		}

		// Token: 0x0600016C RID: 364 RVA: 0x00004F70 File Offset: 0x00003170
		public string Send(ISolrCommand command)
		{
			return command.Execute(this.connection);
		}

		// Token: 0x0400009D RID: 157
		private readonly ISolrConnection connection;

		// Token: 0x0400009E RID: 158
		private readonly ISolrReplicationStatusResponseParser statusParser;

		// Token: 0x0400009F RID: 159
		private readonly ISolrReplicationIndexVersionResponseParser indexversionParser;

		// Token: 0x040000A0 RID: 160
		private readonly ISolrReplicationDetailsResponseParser detailsParser;
	}
}
