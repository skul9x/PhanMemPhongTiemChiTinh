using System;
using System.Collections;

namespace Aspose.Words.NS013
{
	// Token: 0x020001C6 RID: 454
	internal class c0002ca : ICollection, IEnumerable, IEnumerator, IList
	{
		// Token: 0x060010C0 RID: 4288 RVA: 0x0003EE00 File Offset: 0x0003D000
		internal c0002ca() : this(false)
		{
		}

		// Token: 0x060010C1 RID: 4289 RVA: 0x0003EE0C File Offset: 0x0003D00C
		internal c0002ca(bool isEasy)
		{
			this.f000f48 = new c0002cc(isEasy);
		}

		// Token: 0x060010C2 RID: 4290 RVA: 0x0003EE38 File Offset: 0x0003D038
		internal void Reset()
		{
			this.p00020b = null;
			this.p00020a = null;
			this.f000f49 = -1;
			this.f000b9f = -1;
		}

		// Token: 0x1700047E RID: 1150
		// (get) Token: 0x060010C3 RID: 4291 RVA: 0x0003EE58 File Offset: 0x0003D058
		internal object Current
		{
			get
			{
				return this.p0001fd;
			}
		}

		// Token: 0x060010C4 RID: 4292 RVA: 0x0003EE60 File Offset: 0x0003D060
		internal bool MoveNext()
		{
			if (this.p00003f)
			{
				return false;
			}
			if (this.p000202)
			{
				return false;
			}
			if (this.p000201)
			{
				return this.m0008f6();
			}
			this.f000f49++;
			this.f000b9f += this.p00020a.p00001b;
			this.p00020b = this.p00020a;
			this.p00020a = this.p00020a.p000210;
			return null != this.p00020a;
		}

		// Token: 0x060010C5 RID: 4293 RVA: 0x0003EEE0 File Offset: 0x0003D0E0
		internal bool m0008f5()
		{
			if (this.p00003f)
			{
				return false;
			}
			if (this.p000201 && !this.p000202)
			{
				return false;
			}
			if (this.p00020b == null)
			{
				this.f000f49 = -1;
				this.f000b9f = -1;
				this.p00020a = null;
				return false;
			}
			this.f000f49--;
			this.f000b9f -= this.p00020b.p00001b;
			this.p00020a = this.p00020b;
			this.p00020b = this.p00020b.p000211;
			return true;
		}

		// Token: 0x060010C6 RID: 4294 RVA: 0x0003EF6C File Offset: 0x0003D16C
		internal bool m0008f6()
		{
			if (this.p00003f)
			{
				return false;
			}
			this.p00020a = this.f000f48.m00090d(this.f000f49 = 0, out this.f000b9f);
			this.p00020b = null;
			return true;
		}

		// Token: 0x060010C7 RID: 4295 RVA: 0x0003EFAC File Offset: 0x0003D1AC
		internal bool m0008f7()
		{
			if (this.p00003f)
			{
				return false;
			}
			this.p00020a = this.f000f48.m00090d(this.f000f49 = this.p00016e.p000006 - 1, out this.f000b9f);
			this.p00020b = this.p00020a.p000211;
			return true;
		}

		// Token: 0x060010C8 RID: 4296 RVA: 0x0003F004 File Offset: 0x0003D204
		internal bool m0008f8(object p0)
		{
			this.m0008ff();
			if (!this.p000201 && this.Current == p0)
			{
				return true;
			}
			c0002cb c0002cb = this.m000901(p0);
			if (c0002cb == null)
			{
				return false;
			}
			this.p00020a = c0002cb;
			this.f000f48.m00090e(this.p00020a, out this.f000b9f, out this.f000f49);
			this.p00020b = this.p00020a.p000211;
			return true;
		}

		// Token: 0x060010C9 RID: 4297 RVA: 0x0003F070 File Offset: 0x0003D270
		internal bool m0008f9(c0002ca p0)
		{
			if (p0.f000f48 == this.f000f48 || this.p00003f)
			{
				this.f000f48 = p0.f000f48;
				this.p00020a = p0.p00020a;
				this.p00020b = p0.p00020b;
				this.f000f49 = p0.f000f49;
				this.f000b9f = p0.f000b9f;
				this.f000f4a = p0.f000f4a;
				return true;
			}
			return false;
		}

		// Token: 0x060010CA RID: 4298 RVA: 0x0003F0E0 File Offset: 0x0003D2E0
		internal bool m0008fa(int p0)
		{
			if (this.p00003f)
			{
				return false;
			}
			if (0 > p0 || p0 > this.p000047)
			{
				return false;
			}
			c0002cb c0002cb = this.f000f48.m00090c(p0, out this.f000b9f, out this.f000f49);
			if (p0 == this.p000047 && 0 < c0002cb.p00001b)
			{
				return false;
			}
			this.p00020a = c0002cb;
			this.p00020b = this.p00020a.p000211;
			return true;
		}

		// Token: 0x060010CB RID: 4299 RVA: 0x0003F14C File Offset: 0x0003D34C
		internal bool m0008fb(int p0)
		{
			if (this.p00003f)
			{
				return false;
			}
			if (0 > p0 || p0 >= this.Count)
			{
				return false;
			}
			c0002cc c0002cc = this.f000f48;
			this.f000f49 = p0;
			this.p00020a = c0002cc.m00090d(p0, out this.f000b9f);
			this.p00020b = this.p00020a.p000211;
			return true;
		}

		// Token: 0x1700047F RID: 1151
		// (get) Token: 0x060010CC RID: 4300 RVA: 0x0003F1A8 File Offset: 0x0003D3A8
		internal object p0001fd
		{
			get
			{
				this.m000900(false);
				return this.p00020a.p0001fd;
			}
		}

		// Token: 0x17000480 RID: 1152
		// (get) Token: 0x060010CD RID: 4301 RVA: 0x0003F1BC File Offset: 0x0003D3BC
		internal int p00005b
		{
			get
			{
				this.m000900(true);
				return this.f000b9f;
			}
		}

		// Token: 0x17000481 RID: 1153
		// (get) Token: 0x060010CE RID: 4302 RVA: 0x0003F1CC File Offset: 0x0003D3CC
		internal int p00005c
		{
			get
			{
				return this.p00005b + this.p00001b;
			}
		}

		// Token: 0x17000482 RID: 1154
		// (get) Token: 0x060010CF RID: 4303 RVA: 0x0003F1DC File Offset: 0x0003D3DC
		internal int p0001fe
		{
			get
			{
				this.m000900(true);
				return this.f000f49;
			}
		}

		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x060010D0 RID: 4304 RVA: 0x0003F1EC File Offset: 0x0003D3EC
		// (set) Token: 0x060010D1 RID: 4305 RVA: 0x0003F200 File Offset: 0x0003D400
		internal int p00001b
		{
			get
			{
				this.m000900(true);
				return this.p00020a.p00001b;
			}
			set
			{
				this.m000900(true);
				this.m0008a7(value);
			}
		}

		// Token: 0x060010D2 RID: 4306 RVA: 0x0003F210 File Offset: 0x0003D410
		internal void m0008fc(object p0, int p1)
		{
			this.m000900(true);
			this.m000903(this.p00020a);
			this.p00020a.p0001fd = p0;
			this.m0008a7(p1);
			this.m000902(this.p00020a);
		}

		// Token: 0x060010D3 RID: 4307 RVA: 0x0003F244 File Offset: 0x0003D444
		private void m0008a7(int p0)
		{
			this.p00020a.m0008a7(p0);
			this.m0008fe();
		}

		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x060010D4 RID: 4308 RVA: 0x0003F25C File Offset: 0x0003D45C
		internal bool p0001ff
		{
			get
			{
				this.m000900(true);
				return null == this.p00020a.p000211;
			}
		}

		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x060010D5 RID: 4309 RVA: 0x0003F274 File Offset: 0x0003D474
		internal bool p000200
		{
			get
			{
				this.m000900(true);
				return null == this.p00020a.p000210;
			}
		}

		// Token: 0x060010D6 RID: 4310 RVA: 0x0003F28C File Offset: 0x0003D48C
		internal bool Insert(object @object, int length)
		{
			if (0 > length)
			{
				throw new ArgumentOutOfRangeException("length");
			}
			if (this.p00016e.p00003f)
			{
				this.p00020b = this.p00016e;
				this.p00020b.p0001fd = @object;
				this.p00020b.m0008a7(length);
				this.m000902(this.p00020b);
				this.f000b9f = length;
				this.f000f49 = 1;
			}
			else
			{
				if (this.p00020a == null && this.p00020b == null)
				{
					return false;
				}
				if (this.p00020a == null)
				{
					this.p00020b = this.p00020b.m0001d8(@object, length).p000210;
					this.m000902(this.p00020b);
				}
				else
				{
					this.p00020a = this.p00020a.m00006f(@object, length);
					this.p00020b = this.p00020a.p000211;
					this.m000902(this.p00020b);
				}
				this.f000f49++;
				this.f000b9f += length;
			}
			return true;
		}

		// Token: 0x060010D7 RID: 4311 RVA: 0x0003F38C File Offset: 0x0003D58C
		internal bool m0001d8(object p0, int p1)
		{
			if (0 > p1)
			{
				throw new ArgumentOutOfRangeException("length");
			}
			if (this.p00016e.p00003f)
			{
				this.p00016e.p0001fd = p0;
				this.p00016e.m0008a7(p1);
				this.m000902(this.p00016e);
			}
			else
			{
				if (this.p00020a == null && this.p00020b != null)
				{
					return false;
				}
				if (this.p00020a == null)
				{
					int num;
					this.m000902(this.f000f48.m00090d(0, out num).m00006f(p0, p1).p000211);
				}
				else
				{
					this.p00020a = this.p00020a.m0001d8(p0, p1);
					this.m000902(this.p00020a.p000210);
				}
			}
			return true;
		}

		// Token: 0x060010D8 RID: 4312 RVA: 0x0003F440 File Offset: 0x0003D640
		internal bool Remove()
		{
			this.m000900(true);
			this.m000903(this.p00020a);
			if (this.p00020a != null)
			{
				this.p00020a = this.p00020a.m00085f();
			}
			if (this.p00003f)
			{
				this.Reset();
			}
			if (this.p00020a == null)
			{
				return false;
			}
			this.p00020b = this.p00020a.p000211;
			return true;
		}

		// Token: 0x17000486 RID: 1158
		// (get) Token: 0x060010D9 RID: 4313 RVA: 0x0003F4A4 File Offset: 0x0003D6A4
		internal bool p000201
		{
			get
			{
				return null == this.p00020a;
			}
		}

		// Token: 0x17000487 RID: 1159
		// (get) Token: 0x060010DA RID: 4314 RVA: 0x0003F4B0 File Offset: 0x0003D6B0
		internal bool p00003f
		{
			get
			{
				return this.p00016e.p00003f;
			}
		}

		// Token: 0x17000488 RID: 1160
		// (get) Token: 0x060010DB RID: 4315 RVA: 0x0003F4C0 File Offset: 0x0003D6C0
		internal bool p0001ba
		{
			get
			{
				this.m000900(false);
				return this.p00020a.p0001ba;
			}
		}

		// Token: 0x17000489 RID: 1161
		// (get) Token: 0x060010DC RID: 4316 RVA: 0x0003F4D4 File Offset: 0x0003D6D4
		internal bool p000202
		{
			get
			{
				return this.p000201 && null != this.p00020b;
			}
		}

		// Token: 0x1700048A RID: 1162
		// (get) Token: 0x060010DD RID: 4317 RVA: 0x0003F4EC File Offset: 0x0003D6EC
		internal int Count
		{
			get
			{
				if (!this.p00003f)
				{
					return this.p00016e.p000006;
				}
				return 0;
			}
		}

		// Token: 0x1700048B RID: 1163
		// (get) Token: 0x060010DE RID: 4318 RVA: 0x0003F504 File Offset: 0x0003D704
		internal int p000047
		{
			get
			{
				if (!this.p00003f)
				{
					return this.p00016e.p00001b;
				}
				return 0;
			}
		}

		// Token: 0x060010DF RID: 4319 RVA: 0x0003F51C File Offset: 0x0003D71C
		internal c0002ca m0000f3()
		{
			c0002ca c0002ca = new c0002ca();
			c0002ca.m0008f9(this);
			return c0002ca;
		}

		// Token: 0x060010E0 RID: 4320 RVA: 0x0003F538 File Offset: 0x0003D738
		internal static bool m0008fd(c0002ca p0, c0002ca p1)
		{
			return p0 != null && p1 != null && p0.p00020a == p1.p00020a && p0.f000f49 == p1.f000f49;
		}

		// Token: 0x060010E1 RID: 4321 RVA: 0x0003F560 File Offset: 0x0003D760
		void IEnumerator.Reset()
		{
			this.Reset();
		}

		// Token: 0x1700048C RID: 1164
		// (get) Token: 0x060010E2 RID: 4322 RVA: 0x0003F568 File Offset: 0x0003D768
		object IEnumerator.p000203
		{
			get
			{
				return this.p0001fd;
			}
		}

		// Token: 0x060010E3 RID: 4323 RVA: 0x0003F570 File Offset: 0x0003D770
		bool IEnumerator.MoveNext()
		{
			return this.MoveNext();
		}

		// Token: 0x060010E4 RID: 4324 RVA: 0x0003F578 File Offset: 0x0003D778
		IEnumerator IEnumerable.GetEnumerator()
		{
			c0002ca c0002ca = this.m0000f3();
			c0002ca.Reset();
			return c0002ca;
		}

		// Token: 0x060010E5 RID: 4325 RVA: 0x0003F594 File Offset: 0x0003D794
		int IList.Add(object p0)
		{
			this.m0008f7();
			this.m0001d8(p0, 1);
			return this.Count - 1;
		}

		// Token: 0x060010E6 RID: 4326 RVA: 0x0003F5B0 File Offset: 0x0003D7B0
		bool IList.Contains(object p0)
		{
			this.m0008ff();
			return null != this.m000901(p0);
		}

		// Token: 0x060010E7 RID: 4327 RVA: 0x0003F5C8 File Offset: 0x0003D7C8
		void IList.Clear()
		{
			this.m0008f6();
			while (this.Remove())
			{
			}
		}

		// Token: 0x060010E8 RID: 4328 RVA: 0x0003F5DC File Offset: 0x0003D7DC
		int IList.IndexOf(object p0)
		{
			this.m0008ff();
			c0002cb c0002cb = this.m000901(p0);
			if (c0002cb == null)
			{
				return -1;
			}
			int num;
			int result;
			this.f000f48.m00090e(c0002cb, out num, out result);
			return result;
		}

		// Token: 0x060010E9 RID: 4329 RVA: 0x0003F610 File Offset: 0x0003D810
		void IList.Insert(int p0, object p1)
		{
			if (!this.m0008fb(p0))
			{
				throw new ArgumentOutOfRangeException("index");
			}
			this.Insert(p1, 1);
		}

		// Token: 0x060010EA RID: 4330 RVA: 0x0003F630 File Offset: 0x0003D830
		void IList.Remove(object p0)
		{
			this.m0008ff();
			this.m0008f8(p0);
			this.Remove();
		}

		// Token: 0x060010EB RID: 4331 RVA: 0x0003F648 File Offset: 0x0003D848
		void IList.RemoveAt(int p0)
		{
			if (!this.m0008fb(p0))
			{
				throw new ArgumentOutOfRangeException("index");
			}
			this.Remove();
		}

		// Token: 0x1700048D RID: 1165
		object IList.this[int p0]
		{
			get
			{
				if (0 > p0 || p0 >= this.Count)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				if (p0 == this.p0001fe)
				{
					return this.p0001fd;
				}
				int num;
				return this.f000f48.m00090d(p0, out num).p0001fd;
			}
			set
			{
				if (!this.m0008fb(p0))
				{
					throw new ArgumentOutOfRangeException("index");
				}
				this.m0008fc(value, 1);
			}
		}

		// Token: 0x1700048E RID: 1166
		// (get) Token: 0x060010EE RID: 4334 RVA: 0x0003F6D0 File Offset: 0x0003D8D0
		bool IList.p000205
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x060010EF RID: 4335 RVA: 0x0003F6D4 File Offset: 0x0003D8D4
		bool IList.p000206
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060010F0 RID: 4336 RVA: 0x0003F6D8 File Offset: 0x0003D8D8
		void ICollection.CopyTo(Array p0, int p1)
		{
			ArrayList arrayList = new ArrayList();
			this.Reset();
			while (this.MoveNext())
			{
				arrayList.Add(this.p0001fd);
			}
			arrayList.CopyTo(p0, p1);
		}

		// Token: 0x17000490 RID: 1168
		// (get) Token: 0x060010F1 RID: 4337 RVA: 0x0003F710 File Offset: 0x0003D910
		int ICollection.p000207
		{
			get
			{
				return this.Count;
			}
		}

		// Token: 0x17000491 RID: 1169
		// (get) Token: 0x060010F2 RID: 4338 RVA: 0x0003F718 File Offset: 0x0003D918
		object ICollection.p000208
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000492 RID: 1170
		// (get) Token: 0x060010F3 RID: 4339 RVA: 0x0003F71C File Offset: 0x0003D91C
		bool ICollection.p000209
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060010F4 RID: 4340 RVA: 0x0003F720 File Offset: 0x0003D920
		private bool m0008fe()
		{
			return this.f000f48.m0008fe(ref this.f000f4a);
		}

		// Token: 0x060010F5 RID: 4341 RVA: 0x0003F734 File Offset: 0x0003D934
		private void m0008ff()
		{
			if (this.f000f48.p000213)
			{
				throw new InvalidOperationException("Collection doesn't support this method.");
			}
		}

		// Token: 0x060010F6 RID: 4342 RVA: 0x0003F750 File Offset: 0x0003D950
		private void m000900(bool p0)
		{
			if (this.p000201)
			{
				throw new InvalidOperationException(string.Intern("There is no current object."));
			}
			if (p0 && this.p0001ba)
			{
				throw new InvalidOperationException(string.Intern("Current object is no longer in the collection."));
			}
		}

		// Token: 0x060010F7 RID: 4343 RVA: 0x0003F78C File Offset: 0x0003D98C
		private c0002cb m000901(object p0)
		{
			return this.f000f48.m000901(p0);
		}

		// Token: 0x060010F8 RID: 4344 RVA: 0x0003F79C File Offset: 0x0003D99C
		private void m000902(c0002cb p0)
		{
			this.f000f48.m000902(p0);
		}

		// Token: 0x060010F9 RID: 4345 RVA: 0x0003F7AC File Offset: 0x0003D9AC
		private void m000903(c0002cb p0)
		{
			this.f000f48.m000903(p0);
		}

		// Token: 0x17000493 RID: 1171
		// (get) Token: 0x060010FA RID: 4346 RVA: 0x0003F7BC File Offset: 0x0003D9BC
		// (set) Token: 0x060010FB RID: 4347 RVA: 0x0003F7CC File Offset: 0x0003D9CC
		private c0002cb p00020a
		{
			get
			{
				this.m000904();
				return this.f000f46;
			}
			set
			{
				this.m0008fe();
				this.f000f46 = value;
			}
		}

		// Token: 0x060010FC RID: 4348 RVA: 0x0003F7DC File Offset: 0x0003D9DC
		private void m000904()
		{
			if (this.m0008fe())
			{
				if (this.p00003f)
				{
					this.f000f46 = null;
					this.f000f47 = null;
					this.f000f49 = -1;
					this.f000b9f = -1;
					this.m0008fe();
					return;
				}
				if (this.f000f46 == null)
				{
					if (this.f000f47 != null)
					{
						if (0 >= this.Count)
						{
							this.f000f46 = null;
							this.f000f47 = null;
							this.f000f49 = -1;
							this.f000b9f = -1;
							return;
						}
						this.f000f47 = this.f000f48.m00090d(this.Count - 1, out this.f000b9f);
						this.f000b9f += this.f000f47.p00001b;
						this.f000f49++;
						return;
					}
				}
				else
				{
					if (this.f000f49 > this.Count - 1)
					{
						this.f000f46 = null;
						this.f000f47 = this.f000f48.m00090d(this.Count - 1, out this.f000b9f);
						this.f000b9f += this.f000f47.p00001b;
						this.f000f49++;
						return;
					}
					this.f000f46 = this.f000f48.m00090d(this.f000f49, out this.f000b9f);
					this.f000f47 = ((0 >= this.f000f49) ? null : this.f000f46.p000211);
				}
			}
		}

		// Token: 0x17000494 RID: 1172
		// (get) Token: 0x060010FD RID: 4349 RVA: 0x0003F938 File Offset: 0x0003DB38
		// (set) Token: 0x060010FE RID: 4350 RVA: 0x0003F948 File Offset: 0x0003DB48
		private c0002cb p00020b
		{
			get
			{
				this.m000904();
				return this.f000f47;
			}
			set
			{
				this.m0008fe();
				this.f000f47 = value;
			}
		}

		// Token: 0x17000495 RID: 1173
		// (get) Token: 0x060010FF RID: 4351 RVA: 0x0003F958 File Offset: 0x0003DB58
		private c0002cb p00016e
		{
			get
			{
				return this.f000f48.p00016e;
			}
		}

		// Token: 0x04000F33 RID: 3891
		private c0002cb f000f46;

		// Token: 0x04000F34 RID: 3892
		private c0002cb f000f47;

		// Token: 0x04000F35 RID: 3893
		private c0002cc f000f48;

		// Token: 0x04000F36 RID: 3894
		private int f000b9f = -1;

		// Token: 0x04000F37 RID: 3895
		private int f000f49 = -1;

		// Token: 0x04000F38 RID: 3896
		private int f000f4a = -1;
	}
}
