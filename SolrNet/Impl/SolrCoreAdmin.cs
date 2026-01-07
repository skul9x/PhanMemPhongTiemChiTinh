using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using SolrNet.Commands.Cores;

namespace SolrNet.Impl
{
	// Token: 0x0200007E RID: 126
	public class SolrCoreAdmin : ISolrCoreAdmin
	{
		// Token: 0x060002C9 RID: 713 RVA: 0x000082DE File Offset: 0x000064DE
		public SolrCoreAdmin(ISolrConnection connection, ISolrHeaderResponseParser headerParser, ISolrStatusResponseParser resultParser)
		{
			this.connection = connection;
			this.headerParser = headerParser;
			this.resultParser = resultParser;
		}

		// Token: 0x060002CA RID: 714 RVA: 0x00008300 File Offset: 0x00006500
		public ResponseHeader Alias(string coreName, string otherName)
		{
			return this.SendAndParseHeader(new AliasCommand(coreName, otherName));
		}

		// Token: 0x060002CB RID: 715 RVA: 0x00008320 File Offset: 0x00006520
		public ResponseHeader Create(string coreName, string instanceDir)
		{
			return this.SendAndParseHeader(new CreateCommand(coreName, instanceDir));
		}

		// Token: 0x060002CC RID: 716 RVA: 0x00008340 File Offset: 0x00006540
		public ResponseHeader Create(string coreName, string instanceDir, string configFile, string schemaFile, string dataDir)
		{
			return this.SendAndParseHeader(new CreateCommand(coreName, instanceDir, configFile, schemaFile, dataDir));
		}

		// Token: 0x060002CD RID: 717 RVA: 0x00008364 File Offset: 0x00006564
		public ResponseHeader Reload(string coreName)
		{
			return this.SendAndParseHeader(new ReloadCommand(coreName));
		}

		// Token: 0x060002CE RID: 718 RVA: 0x00008384 File Offset: 0x00006584
		public ResponseHeader Rename(string coreName, string otherName)
		{
			return this.SendAndParseHeader(new RenameCommand(coreName, otherName));
		}

		// Token: 0x060002CF RID: 719 RVA: 0x000083A4 File Offset: 0x000065A4
		public List<CoreResult> Status()
		{
			return this.ParseStatusResponse(this.Send(new StatusCommand()));
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x000083C8 File Offset: 0x000065C8
		public CoreResult Status(string coreName)
		{
			return this.ParseStatusResponse(this.Send(new StatusCommand(coreName))).FirstOrDefault<CoreResult>();
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x000083F4 File Offset: 0x000065F4
		public ResponseHeader Swap(string coreName, string otherName)
		{
			return this.SendAndParseHeader(new SwapCommand(coreName, otherName));
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x00008414 File Offset: 0x00006614
		public ResponseHeader Unload(string coreName)
		{
			return this.SendAndParseHeader(new UnloadCommand(coreName, null));
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x00008434 File Offset: 0x00006634
		[Obsolete("Use Unload(string coreName, UnloadCommand.Delete delete) instead")]
		public ResponseHeader Unload(string coreName, bool deleteIndex)
		{
			return this.Unload(coreName, UnloadCommand.Delete.Index);
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x00008454 File Offset: 0x00006654
		public ResponseHeader Unload(string coreName, UnloadCommand.Delete delete)
		{
			return this.SendAndParseHeader(new UnloadCommand(coreName, delete));
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x00008474 File Offset: 0x00006674
		public ResponseHeader Merge(string destinationCore, MergeCommand.SrcCore srcCore, params MergeCommand.SrcCore[] srcCores)
		{
			return this.SendAndParseHeader(new MergeCommand(destinationCore, srcCore, srcCores));
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x00008494 File Offset: 0x00006694
		public ResponseHeader Merge(string destinationCore, MergeCommand.IndexDir indexDir, params MergeCommand.IndexDir[] indexDirs)
		{
			return this.SendAndParseHeader(new MergeCommand(destinationCore, indexDir, indexDirs));
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x000084B4 File Offset: 0x000066B4
		public ResponseHeader SendAndParseHeader(ISolrCommand cmd)
		{
			string text = this.Send(cmd);
			XDocument response = XDocument.Parse(text);
			return this.headerParser.Parse(response);
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x000084E4 File Offset: 0x000066E4
		public string Send(ISolrCommand command)
		{
			return command.Execute(this.connection);
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x00008504 File Offset: 0x00006704
		protected List<CoreResult> ParseStatusResponse(string responseXml)
		{
			XDocument xml = XDocument.Parse(responseXml);
			return this.resultParser.Parse(xml);
		}

		// Token: 0x04000128 RID: 296
		private readonly ISolrConnection connection;

		// Token: 0x04000129 RID: 297
		private readonly ISolrHeaderResponseParser headerParser;

		// Token: 0x0400012A RID: 298
		private readonly ISolrStatusResponseParser resultParser;
	}
}
