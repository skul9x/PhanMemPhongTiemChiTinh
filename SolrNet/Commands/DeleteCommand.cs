using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;
using SolrNet.Commands.Parameters;
using SolrNet.Utils;

namespace SolrNet.Commands
{
	// Token: 0x020000FB RID: 251
	public class DeleteCommand : ISolrCommand
	{
		// Token: 0x06000527 RID: 1319 RVA: 0x00012C79 File Offset: 0x00010E79
		public DeleteCommand(DeleteByIdAndOrQueryParam deleteParam, DeleteParameters parameters)
		{
			this.deleteParam = deleteParam;
			this.parameters = parameters;
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x06000528 RID: 1320 RVA: 0x00012C94 File Offset: 0x00010E94
		// (set) Token: 0x06000529 RID: 1321 RVA: 0x00012CAB File Offset: 0x00010EAB
		public bool? FromPending { get; set; }

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x0600052A RID: 1322 RVA: 0x00012CB4 File Offset: 0x00010EB4
		// (set) Token: 0x0600052B RID: 1323 RVA: 0x00012CCB File Offset: 0x00010ECB
		public bool? FromCommitted { get; set; }

		// Token: 0x0600052C RID: 1324 RVA: 0x00012CD4 File Offset: 0x00010ED4
		public string Execute(ISolrConnection connection)
		{
			XElement xelement = new XElement("delete");
			if (this.parameters != null)
			{
				if (this.parameters.CommitWithin != null)
				{
					XAttribute content = new XAttribute("commitWithin", this.parameters.CommitWithin.Value.ToString(CultureInfo.InvariantCulture));
					xelement.Add(content);
				}
			}
			KeyValuePair<bool?, string>[] array = new KeyValuePair<bool?, string>[]
			{
				KV.Create<bool?, string>(this.FromPending, "fromPending"),
				KV.Create<bool?, string>(this.FromCommitted, "fromCommitted")
			};
			foreach (KeyValuePair<bool?, string> keyValuePair in array)
			{
				if (keyValuePair.Key != null)
				{
					XAttribute content2 = new XAttribute(keyValuePair.Value, keyValuePair.Key.Value.ToString().ToLower());
					xelement.Add(content2);
				}
			}
			xelement.Add(this.deleteParam.ToXmlNode().ToArray<XElement>());
			return connection.Post("/update", xelement.ToString(SaveOptions.DisableFormatting));
		}

		// Token: 0x040001EF RID: 495
		private readonly DeleteByIdAndOrQueryParam deleteParam;

		// Token: 0x040001F0 RID: 496
		private readonly DeleteParameters parameters;
	}
}
