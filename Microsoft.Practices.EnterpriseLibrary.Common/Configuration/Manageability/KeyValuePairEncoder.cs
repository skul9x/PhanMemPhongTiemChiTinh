using System;
using System.Text;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability
{
	// Token: 0x0200005B RID: 91
	public class KeyValuePairEncoder
	{
		// Token: 0x06000222 RID: 546 RVA: 0x00006CAC File Offset: 0x00005CAC
		public KeyValuePairEncoder()
		{
			this.builder = new StringBuilder();
		}

		// Token: 0x06000223 RID: 547 RVA: 0x00006CBF File Offset: 0x00005CBF
		public void AppendKeyValuePair(string key, string value)
		{
			this.builder.Append(KeyValuePairEncoder.EncodeKeyValuePair(key, value, true));
			this.builder.Append(';');
		}

		// Token: 0x06000224 RID: 548 RVA: 0x00006CE3 File Offset: 0x00005CE3
		public string GetEncodedKeyValuePairs()
		{
			return this.builder.ToString();
		}

		// Token: 0x06000225 RID: 549 RVA: 0x00006CF0 File Offset: 0x00005CF0
		public static string EncodeKeyValuePair(string key, string value)
		{
			return KeyValuePairEncoder.EncodeKeyValuePair(key, value, false);
		}

		// Token: 0x06000226 RID: 550 RVA: 0x00006CFA File Offset: 0x00005CFA
		public static string EncodeKeyValuePair(string key, string value, bool escapeSemicolons)
		{
			return key + "=" + (escapeSemicolons ? value.Replace(";", ";;") : value);
		}

		// Token: 0x040000AB RID: 171
		private StringBuilder builder;
	}
}
