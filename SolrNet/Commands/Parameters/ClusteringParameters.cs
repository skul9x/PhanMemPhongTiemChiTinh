using System;

namespace SolrNet.Commands.Parameters
{
	// Token: 0x02000026 RID: 38
	public class ClusteringParameters
	{
		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600006D RID: 109 RVA: 0x000030DC File Offset: 0x000012DC
		// (set) Token: 0x0600006E RID: 110 RVA: 0x000030F3 File Offset: 0x000012F3
		public string Engine { get; set; }

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600006F RID: 111 RVA: 0x000030FC File Offset: 0x000012FC
		// (set) Token: 0x06000070 RID: 112 RVA: 0x00003113 File Offset: 0x00001313
		public bool? Results { get; set; }

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000071 RID: 113 RVA: 0x0000311C File Offset: 0x0000131C
		// (set) Token: 0x06000072 RID: 114 RVA: 0x00003133 File Offset: 0x00001333
		public bool? Collection { get; set; }

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000073 RID: 115 RVA: 0x0000313C File Offset: 0x0000133C
		// (set) Token: 0x06000074 RID: 116 RVA: 0x00003153 File Offset: 0x00001353
		public string Algorithm { get; set; }

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000075 RID: 117 RVA: 0x0000315C File Offset: 0x0000135C
		// (set) Token: 0x06000076 RID: 118 RVA: 0x00003173 File Offset: 0x00001373
		public string Title { get; set; }

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000077 RID: 119 RVA: 0x0000317C File Offset: 0x0000137C
		// (set) Token: 0x06000078 RID: 120 RVA: 0x00003193 File Offset: 0x00001393
		public string Snippet { get; set; }

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000079 RID: 121 RVA: 0x0000319C File Offset: 0x0000139C
		// (set) Token: 0x0600007A RID: 122 RVA: 0x000031B3 File Offset: 0x000013B3
		public string Url { get; set; }

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600007B RID: 123 RVA: 0x000031BC File Offset: 0x000013BC
		// (set) Token: 0x0600007C RID: 124 RVA: 0x000031D3 File Offset: 0x000013D3
		public bool? ProduceSummary { get; set; }

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600007D RID: 125 RVA: 0x000031DC File Offset: 0x000013DC
		// (set) Token: 0x0600007E RID: 126 RVA: 0x000031F3 File Offset: 0x000013F3
		public int? FragSize { get; set; }

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600007F RID: 127 RVA: 0x000031FC File Offset: 0x000013FC
		// (set) Token: 0x06000080 RID: 128 RVA: 0x00003213 File Offset: 0x00001413
		public int? NumDescriptions { get; set; }

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000081 RID: 129 RVA: 0x0000321C File Offset: 0x0000141C
		// (set) Token: 0x06000082 RID: 130 RVA: 0x00003233 File Offset: 0x00001433
		public bool? SubClusters { get; set; }

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000083 RID: 131 RVA: 0x0000323C File Offset: 0x0000143C
		// (set) Token: 0x06000084 RID: 132 RVA: 0x00003253 File Offset: 0x00001453
		public string LexicalResources { get; set; }
	}
}
