using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using RestSharp.Extensions;

namespace RestSharp
{
	// Token: 0x02000046 RID: 70
	[DebuggerDisplay("{DebuggerDisplay()}")]
	public abstract class RestResponseBase
	{
		// Token: 0x06000448 RID: 1096 RVA: 0x0000CC15 File Offset: 0x0000AE15
		protected RestResponseBase()
		{
			this.ResponseStatus = ResponseStatus.None;
			this.Headers = new List<Parameter>();
			this.Cookies = new List<RestResponseCookie>();
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x06000449 RID: 1097 RVA: 0x0000CC3A File Offset: 0x0000AE3A
		// (set) Token: 0x0600044A RID: 1098 RVA: 0x0000CC42 File Offset: 0x0000AE42
		public IRestRequest Request { get; set; }

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x0600044B RID: 1099 RVA: 0x0000CC4B File Offset: 0x0000AE4B
		// (set) Token: 0x0600044C RID: 1100 RVA: 0x0000CC53 File Offset: 0x0000AE53
		public string ContentType { get; set; }

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x0600044D RID: 1101 RVA: 0x0000CC5C File Offset: 0x0000AE5C
		// (set) Token: 0x0600044E RID: 1102 RVA: 0x0000CC64 File Offset: 0x0000AE64
		public long ContentLength { get; set; }

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x0600044F RID: 1103 RVA: 0x0000CC6D File Offset: 0x0000AE6D
		// (set) Token: 0x06000450 RID: 1104 RVA: 0x0000CC75 File Offset: 0x0000AE75
		public string ContentEncoding { get; set; }

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x06000451 RID: 1105 RVA: 0x0000CC80 File Offset: 0x0000AE80
		// (set) Token: 0x06000452 RID: 1106 RVA: 0x0000CCAB File Offset: 0x0000AEAB
		public string Content
		{
			get
			{
				string result;
				if ((result = this.content) == null)
				{
					result = (this.content = this.RawBytes.AsString());
				}
				return result;
			}
			set
			{
				this.content = value;
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06000453 RID: 1107 RVA: 0x0000CCB4 File Offset: 0x0000AEB4
		// (set) Token: 0x06000454 RID: 1108 RVA: 0x0000CCBC File Offset: 0x0000AEBC
		public HttpStatusCode StatusCode { get; set; }

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000455 RID: 1109 RVA: 0x0000CCC5 File Offset: 0x0000AEC5
		// (set) Token: 0x06000456 RID: 1110 RVA: 0x0000CCCD File Offset: 0x0000AECD
		public string StatusDescription { get; set; }

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000457 RID: 1111 RVA: 0x0000CCD6 File Offset: 0x0000AED6
		// (set) Token: 0x06000458 RID: 1112 RVA: 0x0000CCDE File Offset: 0x0000AEDE
		public byte[] RawBytes { get; set; }

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000459 RID: 1113 RVA: 0x0000CCE7 File Offset: 0x0000AEE7
		// (set) Token: 0x0600045A RID: 1114 RVA: 0x0000CCEF File Offset: 0x0000AEEF
		public Uri ResponseUri { get; set; }

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x0600045B RID: 1115 RVA: 0x0000CCF8 File Offset: 0x0000AEF8
		// (set) Token: 0x0600045C RID: 1116 RVA: 0x0000CD00 File Offset: 0x0000AF00
		public string Server { get; set; }

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x0600045D RID: 1117 RVA: 0x0000CD09 File Offset: 0x0000AF09
		// (set) Token: 0x0600045E RID: 1118 RVA: 0x0000CD11 File Offset: 0x0000AF11
		public IList<RestResponseCookie> Cookies { get; protected internal set; }

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x0600045F RID: 1119 RVA: 0x0000CD1A File Offset: 0x0000AF1A
		// (set) Token: 0x06000460 RID: 1120 RVA: 0x0000CD22 File Offset: 0x0000AF22
		public IList<Parameter> Headers { get; protected internal set; }

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000461 RID: 1121 RVA: 0x0000CD2B File Offset: 0x0000AF2B
		// (set) Token: 0x06000462 RID: 1122 RVA: 0x0000CD33 File Offset: 0x0000AF33
		public ResponseStatus ResponseStatus { get; set; }

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000463 RID: 1123 RVA: 0x0000CD3C File Offset: 0x0000AF3C
		// (set) Token: 0x06000464 RID: 1124 RVA: 0x0000CD44 File Offset: 0x0000AF44
		public string ErrorMessage { get; set; }

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000465 RID: 1125 RVA: 0x0000CD4D File Offset: 0x0000AF4D
		// (set) Token: 0x06000466 RID: 1126 RVA: 0x0000CD55 File Offset: 0x0000AF55
		public Exception ErrorException { get; set; }

		// Token: 0x06000467 RID: 1127 RVA: 0x0000CD5E File Offset: 0x0000AF5E
		protected string DebuggerDisplay()
		{
			return string.Format("StatusCode: {0}, Content-Type: {1}, Content-Length: {2})", this.StatusCode, this.ContentType, this.ContentLength);
		}

		// Token: 0x0400013B RID: 315
		private string content;
	}
}
