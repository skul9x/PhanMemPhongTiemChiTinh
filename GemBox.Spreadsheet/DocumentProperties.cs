using System;
using System.Collections.Generic;
using System.Text;

namespace GemBox.Spreadsheet
{
	// Token: 0x02000144 RID: 324
	public class DocumentProperties
	{
		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x06000AE8 RID: 2792 RVA: 0x000437E7 File Offset: 0x000427E7
		public IDictionary<BuiltInDocumentProperties, string> BuiltIn
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000AE9 RID: 2793 RVA: 0x000437EF File Offset: 0x000427EF
		public IDictionary<string, object> Custom
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x06000AEA RID: 2794 RVA: 0x000437F7 File Offset: 0x000427F7
		internal DocumentProperties()
		{
		}

		// Token: 0x06000AEB RID: 2795 RVA: 0x00043818 File Offset: 0x00042818
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("BuiltInProperties:");
			foreach (KeyValuePair<BuiltInDocumentProperties, string> keyValuePair in this.a)
			{
				stringBuilder.AppendFormat("\tName: {0}, Value: {1}", keyValuePair.Key, keyValuePair.Value);
				stringBuilder.AppendLine();
			}
			stringBuilder.AppendLine("CustomProperties:");
			foreach (KeyValuePair<string, object> keyValuePair2 in this.b)
			{
				stringBuilder.AppendFormat("\tName: {0}, Value: {1}, Type: {2}", keyValuePair2.Key, keyValuePair2.Value, keyValuePair2.Value.GetType().Name);
				stringBuilder.AppendLine();
			}
			return stringBuilder.ToString();
		}

		// Token: 0x04000763 RID: 1891
		private IDictionary<BuiltInDocumentProperties, string> a = new Dictionary<BuiltInDocumentProperties, string>();

		// Token: 0x04000764 RID: 1892
		private IDictionary<string, object> b = new Dictionary<string, object>();
	}
}
