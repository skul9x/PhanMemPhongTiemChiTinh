using System;

namespace zlib
{
	// Token: 0x0200000A RID: 10
	internal sealed class zlibConst
	{
		// Token: 0x06000059 RID: 89 RVA: 0x00003E43 File Offset: 0x00002E43
		public static string version()
		{
			return "1.0.2";
		}

		// Token: 0x0400001C RID: 28
		private const string version_Renamed_Field = "1.0.2";

		// Token: 0x0400001D RID: 29
		public const int Z_NO_COMPRESSION = 0;

		// Token: 0x0400001E RID: 30
		public const int Z_BEST_SPEED = 1;

		// Token: 0x0400001F RID: 31
		public const int Z_BEST_COMPRESSION = 9;

		// Token: 0x04000020 RID: 32
		public const int Z_DEFAULT_COMPRESSION = -1;

		// Token: 0x04000021 RID: 33
		public const int Z_FILTERED = 1;

		// Token: 0x04000022 RID: 34
		public const int Z_HUFFMAN_ONLY = 2;

		// Token: 0x04000023 RID: 35
		public const int Z_DEFAULT_STRATEGY = 0;

		// Token: 0x04000024 RID: 36
		public const int Z_NO_FLUSH = 0;

		// Token: 0x04000025 RID: 37
		public const int Z_PARTIAL_FLUSH = 1;

		// Token: 0x04000026 RID: 38
		public const int Z_SYNC_FLUSH = 2;

		// Token: 0x04000027 RID: 39
		public const int Z_FULL_FLUSH = 3;

		// Token: 0x04000028 RID: 40
		public const int Z_FINISH = 4;

		// Token: 0x04000029 RID: 41
		public const int Z_OK = 0;

		// Token: 0x0400002A RID: 42
		public const int Z_STREAM_END = 1;

		// Token: 0x0400002B RID: 43
		public const int Z_NEED_DICT = 2;

		// Token: 0x0400002C RID: 44
		public const int Z_ERRNO = -1;

		// Token: 0x0400002D RID: 45
		public const int Z_STREAM_ERROR = -2;

		// Token: 0x0400002E RID: 46
		public const int Z_DATA_ERROR = -3;

		// Token: 0x0400002F RID: 47
		public const int Z_MEM_ERROR = -4;

		// Token: 0x04000030 RID: 48
		public const int Z_BUF_ERROR = -5;

		// Token: 0x04000031 RID: 49
		public const int Z_VERSION_ERROR = -6;
	}
}
