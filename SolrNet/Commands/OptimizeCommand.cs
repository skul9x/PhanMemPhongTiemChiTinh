using System;
using System.Collections.Generic;
using System.Xml.Linq;

namespace SolrNet.Commands
{
	// Token: 0x020000FC RID: 252
	public class OptimizeCommand : ISolrCommand
	{
		// Token: 0x17000133 RID: 307
		// (get) Token: 0x0600052D RID: 1325 RVA: 0x00012E54 File Offset: 0x00011054
		// (set) Token: 0x0600052E RID: 1326 RVA: 0x00012E6B File Offset: 0x0001106B
		public bool? WaitFlush { get; set; }

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x0600052F RID: 1327 RVA: 0x00012E74 File Offset: 0x00011074
		// (set) Token: 0x06000530 RID: 1328 RVA: 0x00012E8B File Offset: 0x0001108B
		public bool? WaitSearcher { get; set; }

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x06000531 RID: 1329 RVA: 0x00012E94 File Offset: 0x00011094
		// (set) Token: 0x06000532 RID: 1330 RVA: 0x00012EAB File Offset: 0x000110AB
		public bool? ExpungeDeletes { get; set; }

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x06000533 RID: 1331 RVA: 0x00012EB4 File Offset: 0x000110B4
		// (set) Token: 0x06000534 RID: 1332 RVA: 0x00012ECB File Offset: 0x000110CB
		public int? MaxSegments { get; set; }

		// Token: 0x06000535 RID: 1333 RVA: 0x00012ED4 File Offset: 0x000110D4
		public string Execute(ISolrConnection connection)
		{
			XElement xelement = new XElement("optimize");
			KeyValuePair<bool?, string>[] array = new KeyValuePair<bool?, string>[]
			{
				new KeyValuePair<bool?, string>(this.WaitSearcher, "waitSearcher"),
				new KeyValuePair<bool?, string>(this.WaitFlush, "waitFlush"),
				new KeyValuePair<bool?, string>(this.ExpungeDeletes, "expungeDeletes")
			};
			foreach (KeyValuePair<bool?, string> keyValuePair in array)
			{
				if (keyValuePair.Key != null)
				{
					XAttribute content = new XAttribute(keyValuePair.Value, keyValuePair.Key.Value.ToString().ToLower());
					xelement.Add(content);
				}
			}
			if (this.MaxSegments != null)
			{
				XAttribute content = new XAttribute("maxSegments", this.MaxSegments.ToString());
				xelement.Add(content);
			}
			return connection.Post("/update", xelement.ToString(SaveOptions.DisableFormatting));
		}
	}
}
