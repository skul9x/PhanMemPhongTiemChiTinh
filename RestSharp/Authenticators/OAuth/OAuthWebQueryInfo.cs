using System;

namespace RestSharp.Authenticators.OAuth
{
	// Token: 0x02000017 RID: 23
	[Serializable]
	public class OAuthWebQueryInfo
	{
		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600008F RID: 143 RVA: 0x000038FE File Offset: 0x00001AFE
		// (set) Token: 0x06000090 RID: 144 RVA: 0x00003906 File Offset: 0x00001B06
		public virtual string ConsumerKey { get; set; }

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000091 RID: 145 RVA: 0x0000390F File Offset: 0x00001B0F
		// (set) Token: 0x06000092 RID: 146 RVA: 0x00003917 File Offset: 0x00001B17
		public virtual string Token { get; set; }

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000093 RID: 147 RVA: 0x00003920 File Offset: 0x00001B20
		// (set) Token: 0x06000094 RID: 148 RVA: 0x00003928 File Offset: 0x00001B28
		public virtual string Nonce { get; set; }

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000095 RID: 149 RVA: 0x00003931 File Offset: 0x00001B31
		// (set) Token: 0x06000096 RID: 150 RVA: 0x00003939 File Offset: 0x00001B39
		public virtual string Timestamp { get; set; }

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000097 RID: 151 RVA: 0x00003942 File Offset: 0x00001B42
		// (set) Token: 0x06000098 RID: 152 RVA: 0x0000394A File Offset: 0x00001B4A
		public virtual string SignatureMethod { get; set; }

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000099 RID: 153 RVA: 0x00003953 File Offset: 0x00001B53
		// (set) Token: 0x0600009A RID: 154 RVA: 0x0000395B File Offset: 0x00001B5B
		public virtual string Signature { get; set; }

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600009B RID: 155 RVA: 0x00003964 File Offset: 0x00001B64
		// (set) Token: 0x0600009C RID: 156 RVA: 0x0000396C File Offset: 0x00001B6C
		public virtual string Version { get; set; }

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600009D RID: 157 RVA: 0x00003975 File Offset: 0x00001B75
		// (set) Token: 0x0600009E RID: 158 RVA: 0x0000397D File Offset: 0x00001B7D
		public virtual string Callback { get; set; }

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600009F RID: 159 RVA: 0x00003986 File Offset: 0x00001B86
		// (set) Token: 0x060000A0 RID: 160 RVA: 0x0000398E File Offset: 0x00001B8E
		public virtual string Verifier { get; set; }

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060000A1 RID: 161 RVA: 0x00003997 File Offset: 0x00001B97
		// (set) Token: 0x060000A2 RID: 162 RVA: 0x0000399F File Offset: 0x00001B9F
		public virtual string ClientMode { get; set; }

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060000A3 RID: 163 RVA: 0x000039A8 File Offset: 0x00001BA8
		// (set) Token: 0x060000A4 RID: 164 RVA: 0x000039B0 File Offset: 0x00001BB0
		public virtual string ClientUsername { get; set; }

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060000A5 RID: 165 RVA: 0x000039B9 File Offset: 0x00001BB9
		// (set) Token: 0x060000A6 RID: 166 RVA: 0x000039C1 File Offset: 0x00001BC1
		public virtual string ClientPassword { get; set; }

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x000039CA File Offset: 0x00001BCA
		// (set) Token: 0x060000A8 RID: 168 RVA: 0x000039D2 File Offset: 0x00001BD2
		public virtual string UserAgent { get; set; }

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060000A9 RID: 169 RVA: 0x000039DB File Offset: 0x00001BDB
		// (set) Token: 0x060000AA RID: 170 RVA: 0x000039E3 File Offset: 0x00001BE3
		public virtual string WebMethod { get; set; }

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060000AB RID: 171 RVA: 0x000039EC File Offset: 0x00001BEC
		// (set) Token: 0x060000AC RID: 172 RVA: 0x000039F4 File Offset: 0x00001BF4
		public virtual OAuthParameterHandling ParameterHandling { get; set; }

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000AD RID: 173 RVA: 0x000039FD File Offset: 0x00001BFD
		// (set) Token: 0x060000AE RID: 174 RVA: 0x00003A05 File Offset: 0x00001C05
		public virtual OAuthSignatureTreatment SignatureTreatment { get; set; }

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000AF RID: 175 RVA: 0x00003A0E File Offset: 0x00001C0E
		// (set) Token: 0x060000B0 RID: 176 RVA: 0x00003A16 File Offset: 0x00001C16
		internal virtual string ConsumerSecret { get; set; }

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000B1 RID: 177 RVA: 0x00003A1F File Offset: 0x00001C1F
		// (set) Token: 0x060000B2 RID: 178 RVA: 0x00003A27 File Offset: 0x00001C27
		internal virtual string TokenSecret { get; set; }
	}
}
