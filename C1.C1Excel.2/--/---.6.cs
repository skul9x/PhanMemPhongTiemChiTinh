using System;

namespace \u0007\u0004\u0002
{
	// Token: 0x020000A9 RID: 169
	[Obsolete("This is no longer used, just remove it.", true)]
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class, Inherited = false, AllowMultiple = true)]
	internal class \u0013\u0004\u0002 : Attribute
	{
		// Token: 0x06000692 RID: 1682 RVA: 0x00034BB4 File Offset: 0x000313B4
		public \u0013\u0004\u0002(string supportURL, string newsgroupURL, string updatesURL)
		{
			this.\u0001 = (string.IsNullOrEmpty(supportURL) ? string.Empty : supportURL);
			this.\u0002 = (string.IsNullOrEmpty(newsgroupURL) ? string.Empty : newsgroupURL);
			this.\u0003 = (string.IsNullOrEmpty(updatesURL) ? string.Empty : updatesURL);
		}

		// Token: 0x04000632 RID: 1586
		internal readonly string \u0001;

		// Token: 0x04000633 RID: 1587
		internal readonly string \u0002;

		// Token: 0x04000634 RID: 1588
		internal readonly string \u0003;
	}
}
