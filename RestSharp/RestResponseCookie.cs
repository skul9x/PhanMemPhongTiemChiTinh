using System;

namespace RestSharp
{
	// Token: 0x02000049 RID: 73
	public class RestResponseCookie
	{
		// Token: 0x17000129 RID: 297
		// (get) Token: 0x0600046D RID: 1133 RVA: 0x0000CE64 File Offset: 0x0000B064
		// (set) Token: 0x0600046E RID: 1134 RVA: 0x0000CE6C File Offset: 0x0000B06C
		public string Comment { get; set; }

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x0600046F RID: 1135 RVA: 0x0000CE75 File Offset: 0x0000B075
		// (set) Token: 0x06000470 RID: 1136 RVA: 0x0000CE7D File Offset: 0x0000B07D
		public Uri CommentUri { get; set; }

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000471 RID: 1137 RVA: 0x0000CE86 File Offset: 0x0000B086
		// (set) Token: 0x06000472 RID: 1138 RVA: 0x0000CE8E File Offset: 0x0000B08E
		public bool Discard { get; set; }

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000473 RID: 1139 RVA: 0x0000CE97 File Offset: 0x0000B097
		// (set) Token: 0x06000474 RID: 1140 RVA: 0x0000CE9F File Offset: 0x0000B09F
		public string Domain { get; set; }

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000475 RID: 1141 RVA: 0x0000CEA8 File Offset: 0x0000B0A8
		// (set) Token: 0x06000476 RID: 1142 RVA: 0x0000CEB0 File Offset: 0x0000B0B0
		public bool Expired { get; set; }

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000477 RID: 1143 RVA: 0x0000CEB9 File Offset: 0x0000B0B9
		// (set) Token: 0x06000478 RID: 1144 RVA: 0x0000CEC1 File Offset: 0x0000B0C1
		public DateTime Expires { get; set; }

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000479 RID: 1145 RVA: 0x0000CECA File Offset: 0x0000B0CA
		// (set) Token: 0x0600047A RID: 1146 RVA: 0x0000CED2 File Offset: 0x0000B0D2
		public bool HttpOnly { get; set; }

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x0600047B RID: 1147 RVA: 0x0000CEDB File Offset: 0x0000B0DB
		// (set) Token: 0x0600047C RID: 1148 RVA: 0x0000CEE3 File Offset: 0x0000B0E3
		public string Name { get; set; }

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x0600047D RID: 1149 RVA: 0x0000CEEC File Offset: 0x0000B0EC
		// (set) Token: 0x0600047E RID: 1150 RVA: 0x0000CEF4 File Offset: 0x0000B0F4
		public string Path { get; set; }

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x0600047F RID: 1151 RVA: 0x0000CEFD File Offset: 0x0000B0FD
		// (set) Token: 0x06000480 RID: 1152 RVA: 0x0000CF05 File Offset: 0x0000B105
		public string Port { get; set; }

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06000481 RID: 1153 RVA: 0x0000CF0E File Offset: 0x0000B10E
		// (set) Token: 0x06000482 RID: 1154 RVA: 0x0000CF16 File Offset: 0x0000B116
		public bool Secure { get; set; }

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06000483 RID: 1155 RVA: 0x0000CF1F File Offset: 0x0000B11F
		// (set) Token: 0x06000484 RID: 1156 RVA: 0x0000CF27 File Offset: 0x0000B127
		public DateTime TimeStamp { get; set; }

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x06000485 RID: 1157 RVA: 0x0000CF30 File Offset: 0x0000B130
		// (set) Token: 0x06000486 RID: 1158 RVA: 0x0000CF38 File Offset: 0x0000B138
		public string Value { get; set; }

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x06000487 RID: 1159 RVA: 0x0000CF41 File Offset: 0x0000B141
		// (set) Token: 0x06000488 RID: 1160 RVA: 0x0000CF49 File Offset: 0x0000B149
		public int Version { get; set; }
	}
}
