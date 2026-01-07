using System;

namespace ComponentAce.Compression.Libs.zlib
{
	// Token: 0x0200008F RID: 143
	public sealed class ZStream
	{
		// Token: 0x06000548 RID: 1352 RVA: 0x0002096E File Offset: 0x0001F96E
		public int inflateInit()
		{
			return this.inflateInit(ZStream.q);
		}

		// Token: 0x06000549 RID: 1353 RVA: 0x0002097B File Offset: 0x0001F97B
		public int inflateInit(int w)
		{
			this.s = new b4();
			return this.s.b(this, w);
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x00020995 File Offset: 0x0001F995
		public int inflate(int f)
		{
			if (this.s == null)
			{
				return -2;
			}
			return this.s.a(this, f);
		}

		// Token: 0x0600054B RID: 1355 RVA: 0x000209B0 File Offset: 0x0001F9B0
		public int inflateEnd()
		{
			if (this.s == null)
			{
				return -2;
			}
			int result = this.s.a(this);
			this.s = null;
			return result;
		}

		// Token: 0x0600054C RID: 1356 RVA: 0x000209DD File Offset: 0x0001F9DD
		public int inflateSync()
		{
			if (this.s == null)
			{
				return -2;
			}
			return this.s.c(this);
		}

		// Token: 0x0600054D RID: 1357 RVA: 0x000209F6 File Offset: 0x0001F9F6
		public int inflateSetDictionary(byte[] dictionary, int dictLength)
		{
			if (this.s == null)
			{
				return -2;
			}
			return this.s.a(this, dictionary, dictLength);
		}

		// Token: 0x0600054E RID: 1358 RVA: 0x00020A11 File Offset: 0x0001FA11
		public int deflateInit(int level)
		{
			return this.deflateInit(level, 15);
		}

		// Token: 0x0600054F RID: 1359 RVA: 0x00020A1C File Offset: 0x0001FA1C
		public int deflateInit(int level, int bits)
		{
			this.r = new Deflate();
			return this.r.a(this, level, bits);
		}

		// Token: 0x06000550 RID: 1360 RVA: 0x00020A37 File Offset: 0x0001FA37
		public int deflate(int flush)
		{
			if (this.r == null)
			{
				return -2;
			}
			return this.r.b(this, flush);
		}

		// Token: 0x06000551 RID: 1361 RVA: 0x00020A54 File Offset: 0x0001FA54
		public int deflateEnd()
		{
			if (this.r == null)
			{
				return -2;
			}
			int result = this.r.c();
			this.r = null;
			return result;
		}

		// Token: 0x06000552 RID: 1362 RVA: 0x00020A80 File Offset: 0x0001FA80
		public int deflateParams(int level, int strategy)
		{
			if (this.r == null)
			{
				return -2;
			}
			return this.r.b(this, level, strategy);
		}

		// Token: 0x06000553 RID: 1363 RVA: 0x00020A9B File Offset: 0x0001FA9B
		public int deflateSetDictionary(byte[] dictionary, int dictLength)
		{
			if (this.r == null)
			{
				return -2;
			}
			return this.r.a(this, dictionary, dictLength);
		}

		// Token: 0x06000554 RID: 1364 RVA: 0x00020AB8 File Offset: 0x0001FAB8
		internal void a()
		{
			int a = this.r.a9;
			if (a > this.avail_out)
			{
				a = this.avail_out;
			}
			if (a == 0)
			{
				return;
			}
			if (this.r.a6.Length > this.r.a8 && this.next_out.Length > this.next_out_index && this.r.a6.Length >= this.r.a8 + a)
			{
				int num = this.next_out.Length;
				int num2 = this.next_out_index + a;
			}
			Array.Copy(this.r.a6, this.r.a8, this.next_out, this.next_out_index, a);
			this.next_out_index += a;
			this.r.a8 += a;
			this.total_out += (long)a;
			this.avail_out -= a;
			this.r.a9 -= a;
			if (this.r.a9 == 0)
			{
				this.r.a8 = 0;
			}
		}

		// Token: 0x06000555 RID: 1365 RVA: 0x00020BD0 File Offset: 0x0001FBD0
		internal int a(byte[] A_0, int A_1, int A_2)
		{
			int num = this.avail_in;
			if (num > A_2)
			{
				num = A_2;
			}
			if (num == 0)
			{
				return 0;
			}
			this.avail_in -= num;
			if (this.r.ba == 0)
			{
				this.adler = this.u.a(this.adler, this.next_in, this.next_in_index, num);
			}
			Array.Copy(this.next_in, this.next_in_index, A_0, A_1, num);
			this.next_in_index += num;
			this.total_in += (long)num;
			return num;
		}

		// Token: 0x06000556 RID: 1366 RVA: 0x00020C60 File Offset: 0x0001FC60
		public void free()
		{
			this.next_in = null;
			this.next_out = null;
			this.msg = null;
			this.u = null;
		}

		// Token: 0x04000490 RID: 1168
		private const int a = 15;

		// Token: 0x04000491 RID: 1169
		private const int b = 0;

		// Token: 0x04000492 RID: 1170
		private const int c = 1;

		// Token: 0x04000493 RID: 1171
		private const int d = 2;

		// Token: 0x04000494 RID: 1172
		private const int e = 3;

		// Token: 0x04000495 RID: 1173
		private const int f = 4;

		// Token: 0x04000496 RID: 1174
		private const int g = 9;

		// Token: 0x04000497 RID: 1175
		private const int h = 0;

		// Token: 0x04000498 RID: 1176
		private const int i = 1;

		// Token: 0x04000499 RID: 1177
		private const int j = 2;

		// Token: 0x0400049A RID: 1178
		private const int k = -1;

		// Token: 0x0400049B RID: 1179
		private const int l = -2;

		// Token: 0x0400049C RID: 1180
		private const int m = -3;

		// Token: 0x0400049D RID: 1181
		private const int n = -4;

		// Token: 0x0400049E RID: 1182
		private const int o = -5;

		// Token: 0x0400049F RID: 1183
		private const int p = -6;

		// Token: 0x040004A0 RID: 1184
		private static readonly int q = 15;

		// Token: 0x040004A1 RID: 1185
		public byte[] next_in;

		// Token: 0x040004A2 RID: 1186
		public int next_in_index;

		// Token: 0x040004A3 RID: 1187
		public int avail_in;

		// Token: 0x040004A4 RID: 1188
		public long total_in;

		// Token: 0x040004A5 RID: 1189
		public byte[] next_out;

		// Token: 0x040004A6 RID: 1190
		public int next_out_index;

		// Token: 0x040004A7 RID: 1191
		public int avail_out;

		// Token: 0x040004A8 RID: 1192
		public long total_out;

		// Token: 0x040004A9 RID: 1193
		public string msg;

		// Token: 0x040004AA RID: 1194
		internal Deflate r;

		// Token: 0x040004AB RID: 1195
		internal b4 s;

		// Token: 0x040004AC RID: 1196
		internal int t;

		// Token: 0x040004AD RID: 1197
		public long adler;

		// Token: 0x040004AE RID: 1198
		internal ao u = new ao();
	}
}
