using System;
using System.Collections.Generic;
using System.Text;

namespace SolrNet.Impl
{
	// Token: 0x02000040 RID: 64
	public class ExplanationModel
	{
		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000108 RID: 264 RVA: 0x00003C58 File Offset: 0x00001E58
		public bool Match
		{
			get
			{
				return this.match;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000109 RID: 265 RVA: 0x00003C70 File Offset: 0x00001E70
		public double Value
		{
			get
			{
				return this.value;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x0600010A RID: 266 RVA: 0x00003C88 File Offset: 0x00001E88
		public string Description
		{
			get
			{
				return this.description;
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x0600010B RID: 267 RVA: 0x00003CA0 File Offset: 0x00001EA0
		public ICollection<ExplanationModel> Details
		{
			get
			{
				return this.details;
			}
		}

		// Token: 0x0600010C RID: 268 RVA: 0x00003CB8 File Offset: 0x00001EB8
		public ExplanationModel(bool match, double value, string description, ICollection<ExplanationModel> details)
		{
			this.match = match;
			this.value = value;
			this.description = description;
			this.details = details;
		}

		// Token: 0x0600010D RID: 269 RVA: 0x00003CE0 File Offset: 0x00001EE0
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(string.Format("Match:{0}", this.Match));
			stringBuilder.AppendLine(string.Format("Value:{0}", this.Value));
			stringBuilder.AppendLine(string.Format("Description:{0}", this.Description));
			stringBuilder.AppendLine(string.Format("Details:", new object[0]));
			foreach (ExplanationModel explanationModel in this.Details)
			{
				stringBuilder.AppendLine(explanationModel.ToString());
			}
			return stringBuilder.ToString();
		}

		// Token: 0x04000083 RID: 131
		private readonly bool match;

		// Token: 0x04000084 RID: 132
		private readonly double value;

		// Token: 0x04000085 RID: 133
		private readonly string description;

		// Token: 0x04000086 RID: 134
		private readonly ICollection<ExplanationModel> details;
	}
}
