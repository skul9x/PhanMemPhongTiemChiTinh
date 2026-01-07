using System;
using System.Collections.Generic;
using System.Xml.Linq;

namespace SolrNet.Commands
{
	// Token: 0x020000FA RID: 250
	public class CommitCommand : ISolrCommand
	{
		// Token: 0x1700012D RID: 301
		// (get) Token: 0x0600051D RID: 1309 RVA: 0x00012A94 File Offset: 0x00010C94
		// (set) Token: 0x0600051E RID: 1310 RVA: 0x00012AAB File Offset: 0x00010CAB
		public bool? WaitFlush { get; set; }

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x0600051F RID: 1311 RVA: 0x00012AB4 File Offset: 0x00010CB4
		// (set) Token: 0x06000520 RID: 1312 RVA: 0x00012ACB File Offset: 0x00010CCB
		public bool? WaitSearcher { get; set; }

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000521 RID: 1313 RVA: 0x00012AD4 File Offset: 0x00010CD4
		// (set) Token: 0x06000522 RID: 1314 RVA: 0x00012AEB File Offset: 0x00010CEB
		public bool? ExpungeDeletes { get; set; }

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06000523 RID: 1315 RVA: 0x00012AF4 File Offset: 0x00010CF4
		// (set) Token: 0x06000524 RID: 1316 RVA: 0x00012B0B File Offset: 0x00010D0B
		public int? MaxSegments { get; set; }

		// Token: 0x06000525 RID: 1317 RVA: 0x00012B14 File Offset: 0x00010D14
		public string Execute(ISolrConnection connection)
		{
			XElement xelement = new XElement("commit");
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
