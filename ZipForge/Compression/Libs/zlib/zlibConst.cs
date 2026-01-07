using System;

namespace ComponentAce.Compression.Libs.zlib
{
	// Token: 0x02000090 RID: 144
	public sealed class zlibConst
	{
		// Token: 0x06000559 RID: 1369 RVA: 0x00020C9A File Offset: 0x0001FC9A
		public static string version()
		{
			return "1.0.2";
		}

		// Token: 0x040004AF RID: 1199
		private const string a = "1.0.2";

		// Token: 0x040004B0 RID: 1200
		public const int Z_NO_COMPRESSION = 0;

		// Token: 0x040004B1 RID: 1201
		public const int Z_BEST_SPEED = 1;

		// Token: 0x040004B2 RID: 1202
		public const int Z_BEST_COMPRESSION = 9;

		// Token: 0x040004B3 RID: 1203
		public const int Z_DEFAULT_COMPRESSION = -1;

		// Token: 0x040004B4 RID: 1204
		public const int Z_FILTERED = 1;

		// Token: 0x040004B5 RID: 1205
		public const int Z_HUFFMAN_ONLY = 2;

		// Token: 0x040004B6 RID: 1206
		public const int Z_DEFAULT_STRATEGY = 0;

		// Token: 0x040004B7 RID: 1207
		public const int Z_NO_FLUSH = 0;

		// Token: 0x040004B8 RID: 1208
		public const int Z_PARTIAL_FLUSH = 1;

		// Token: 0x040004B9 RID: 1209
		public const int Z_SYNC_FLUSH = 2;

		// Token: 0x040004BA RID: 1210
		public const int Z_FULL_FLUSH = 3;

		// Token: 0x040004BB RID: 1211
		public const int Z_FINISH = 4;

		// Token: 0x040004BC RID: 1212
		public const int Z_OK = 0;

		// Token: 0x040004BD RID: 1213
		public const int Z_STREAM_END = 1;

		// Token: 0x040004BE RID: 1214
		public const int Z_NEED_DICT = 2;

		// Token: 0x040004BF RID: 1215
		public const int Z_ERRNO = -1;

		// Token: 0x040004C0 RID: 1216
		public const int Z_STREAM_ERROR = -2;

		// Token: 0x040004C1 RID: 1217
		public const int Z_DATA_ERROR = -3;

		// Token: 0x040004C2 RID: 1218
		public const int Z_MEM_ERROR = -4;

		// Token: 0x040004C3 RID: 1219
		public const int Z_BUF_ERROR = -5;

		// Token: 0x040004C4 RID: 1220
		public const int Z_VERSION_ERROR = -6;
	}
}
