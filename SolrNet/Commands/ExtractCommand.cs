using System;
using System.Collections.Generic;
using SolrNet.Utils;

namespace SolrNet.Commands
{
	// Token: 0x02000063 RID: 99
	public class ExtractCommand : ISolrCommand
	{
		// Token: 0x060001CE RID: 462 RVA: 0x00005B30 File Offset: 0x00003D30
		public ExtractCommand(ExtractParameters parameters)
		{
			this.parameters = parameters;
		}

		// Token: 0x060001CF RID: 463 RVA: 0x00005B44 File Offset: 0x00003D44
		public string Execute(ISolrConnection connection)
		{
			IEnumerable<KeyValuePair<string, string>> getParameters = this.ConvertToQueryParameters();
			return connection.PostStream("/update/extract", this.parameters.StreamType, this.parameters.Content, getParameters);
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x00005B80 File Offset: 0x00003D80
		private IEnumerable<KeyValuePair<string, string>> ConvertToQueryParameters()
		{
			List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>
			{
				KV.Create<string, string>("literal.id", this.parameters.Id),
				KV.Create<string, string>("resource.name", this.parameters.ResourceName)
			};
			if (this.parameters.Fields != null)
			{
				foreach (ExtractField extractField in this.parameters.Fields)
				{
					if (extractField.FieldName == "id")
					{
						throw new ArgumentException("ExtractField named 'id' is not permitted in ExtractParameters.Fields - use ExtractParameters.Id instead");
					}
					list.Add(KV.Create<string, string>("literal." + extractField.FieldName, extractField.Value));
				}
			}
			if (this.parameters.StreamType != null)
			{
				list.Add(KV.Create<string, string>("stream.type", this.parameters.StreamType));
			}
			if (this.parameters.AutoCommit)
			{
				list.Add(KV.Create<string, string>("commit", "true"));
			}
			if (!string.IsNullOrEmpty(this.parameters.Prefix))
			{
				list.Add(KV.Create<string, string>("uprefix", this.parameters.Prefix));
			}
			if (!string.IsNullOrEmpty(this.parameters.DefaultField))
			{
				list.Add(KV.Create<string, string>("defaultField", this.parameters.DefaultField));
			}
			if (this.parameters.ExtractOnly)
			{
				list.Add(KV.Create<string, string>("extractOnly", "true"));
				if (this.parameters.ExtractFormat == ExtractFormat.Text)
				{
					list.Add(KV.Create<string, string>("extractFormat", "text"));
				}
			}
			if (!string.IsNullOrEmpty(this.parameters.Capture))
			{
				list.Add(KV.Create<string, string>("capture", this.parameters.Capture));
			}
			if (this.parameters.CaptureAttributes)
			{
				list.Add(KV.Create<string, string>("captureAttr", "true"));
			}
			if (!string.IsNullOrEmpty(this.parameters.XPath))
			{
				list.Add(KV.Create<string, string>("xpath", this.parameters.XPath));
			}
			if (this.parameters.LowerNames)
			{
				list.Add(KV.Create<string, string>("lowernames", "true"));
			}
			return list;
		}

		// Token: 0x040000BE RID: 190
		private readonly ExtractParameters parameters;
	}
}
