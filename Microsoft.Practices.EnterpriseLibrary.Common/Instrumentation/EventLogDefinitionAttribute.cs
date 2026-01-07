using System;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Instrumentation
{
	// Token: 0x020000BB RID: 187
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = false)]
	public sealed class EventLogDefinitionAttribute : Attribute
	{
		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x06000416 RID: 1046 RVA: 0x0000BAEB File Offset: 0x0000AAEB
		public string LogName
		{
			get
			{
				return this.logName;
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x06000417 RID: 1047 RVA: 0x0000BAF3 File Offset: 0x0000AAF3
		public string SourceName
		{
			get
			{
				return this.sourceName;
			}
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x06000418 RID: 1048 RVA: 0x0000BAFB File Offset: 0x0000AAFB
		// (set) Token: 0x06000419 RID: 1049 RVA: 0x0000BB03 File Offset: 0x0000AB03
		public int CategoryCount
		{
			get
			{
				return this.categoryCount;
			}
			set
			{
				this.categoryCount = value;
			}
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x0600041A RID: 1050 RVA: 0x0000BB0C File Offset: 0x0000AB0C
		// (set) Token: 0x0600041B RID: 1051 RVA: 0x0000BB14 File Offset: 0x0000AB14
		public string CategoryResourceFile
		{
			get
			{
				return this.categoryResourceFile;
			}
			set
			{
				this.categoryResourceFile = value;
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x0600041C RID: 1052 RVA: 0x0000BB1D File Offset: 0x0000AB1D
		// (set) Token: 0x0600041D RID: 1053 RVA: 0x0000BB25 File Offset: 0x0000AB25
		public string MessageResourceFile
		{
			get
			{
				return this.messageResourceFile;
			}
			set
			{
				this.messageResourceFile = value;
			}
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x0600041E RID: 1054 RVA: 0x0000BB2E File Offset: 0x0000AB2E
		// (set) Token: 0x0600041F RID: 1055 RVA: 0x0000BB36 File Offset: 0x0000AB36
		public string ParameterResourceFile
		{
			get
			{
				return this.parameterResourceFile;
			}
			set
			{
				this.parameterResourceFile = value;
			}
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x0000BB3F File Offset: 0x0000AB3F
		public EventLogDefinitionAttribute(string logName, string sourceName)
		{
			this.logName = logName;
			this.sourceName = sourceName;
		}

		// Token: 0x0400012F RID: 303
		private string logName;

		// Token: 0x04000130 RID: 304
		private string sourceName;

		// Token: 0x04000131 RID: 305
		private int categoryCount;

		// Token: 0x04000132 RID: 306
		private string categoryResourceFile;

		// Token: 0x04000133 RID: 307
		private string messageResourceFile;

		// Token: 0x04000134 RID: 308
		private string parameterResourceFile;
	}
}
