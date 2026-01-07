using System;
using System.Collections;
using System.Runtime.CompilerServices;

namespace Aspose.Words.NS067
{
	// Token: 0x02000535 RID: 1333
	internal class c0005b5
	{
		// Token: 0x060032FB RID: 13051 RVA: 0x0011A448 File Offset: 0x00118648
		internal c0005b5()
		{
			this.f001abc = new Queue(32);
		}

		// Token: 0x17000B55 RID: 2901
		// (get) Token: 0x060032FC RID: 13052 RVA: 0x0011A460 File Offset: 0x00118660
		internal bool p00003f
		{
			get
			{
				return 0 >= this.f001abc.Count;
			}
		}

		// Token: 0x17000B56 RID: 2902
		// (get) Token: 0x060032FD RID: 13053 RVA: 0x0011A474 File Offset: 0x00118674
		internal int p000006
		{
			get
			{
				return this.f001abc.Count;
			}
		}

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x060032FE RID: 13054 RVA: 0x0011A484 File Offset: 0x00118684
		// (remove) Token: 0x060032FF RID: 13055 RVA: 0x0011A4A0 File Offset: 0x001186A0
		internal event c0005b6 e000002
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				this.f001aba = (c0005b6)Delegate.Combine(this.f001aba, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				this.f001aba = (c0005b6)Delegate.Remove(this.f001aba, value);
			}
		}

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x06003300 RID: 13056 RVA: 0x0011A4BC File Offset: 0x001186BC
		// (remove) Token: 0x06003301 RID: 13057 RVA: 0x0011A4D8 File Offset: 0x001186D8
		internal event c0005b6 e000003
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				this.f001abb = (c0005b6)Delegate.Combine(this.f001abb, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				this.f001abb = (c0005b6)Delegate.Remove(this.f001abb, value);
			}
		}

		// Token: 0x06003302 RID: 13058 RVA: 0x0011A4F4 File Offset: 0x001186F4
		internal void m000fba(i0005b9 p0, i0005b9 p1, int p2, object p3)
		{
			this.m000fbe(new c0005b8(p0, p1, p2, p3));
		}

		// Token: 0x06003303 RID: 13059 RVA: 0x0011A508 File Offset: 0x00118708
		internal void m000fbb(i0005b9 p0, i0005b9 p1, int p2, object p3)
		{
			bool flag = this.p00003f;
			if (!flag)
			{
				object[] array = this.f001abc.ToArray();
				c0005b8 c0005b = (c0005b8)array[array.Length - 1];
				flag = (c0005b.f000012 != p2 || c0005b.f001abe != p0 || c0005b.f001abf != p1 || c0005b.f001ac0 != p3);
			}
			if (flag)
			{
				this.m000fba(p0, p1, p2, p3);
			}
		}

		// Token: 0x06003304 RID: 13060 RVA: 0x0011A574 File Offset: 0x00118774
		internal void m00019d()
		{
			while (!this.p00003f)
			{
				this.m000fbf(this, EventArgs.Empty);
			}
		}

		// Token: 0x06003305 RID: 13061 RVA: 0x0011A58C File Offset: 0x0011878C
		private void m000fbc(c0005b7 p0)
		{
			if (this.f001aba != null)
			{
				this.f001aba(this, p0);
			}
		}

		// Token: 0x06003306 RID: 13062 RVA: 0x0011A5A4 File Offset: 0x001187A4
		private void m000fbd(c0005b7 p0)
		{
			if (this.f001abb != null)
			{
				this.f001abb(this, p0);
			}
		}

		// Token: 0x06003307 RID: 13063 RVA: 0x0011A5BC File Offset: 0x001187BC
		private void m000fbe(c0005b8 p0)
		{
			this.f001abc.Enqueue(p0);
			this.m000fbc(new c0005b7(p0));
		}

		// Token: 0x06003308 RID: 13064 RVA: 0x0011A5D8 File Offset: 0x001187D8
		private void m000fbf(object p0, EventArgs p1)
		{
			if (!this.p00003f)
			{
				c0005b8 c0005b = this.f001abc.Dequeue() as c0005b8;
				object obj = c0005b.f001abf.m000fc0(c0005b.f001abe, c0005b.f000012, c0005b.f001ac0);
				if (obj != null)
				{
					this.m000fba(c0005b.f001abf, c0005b.f001abe, 1, obj);
				}
				this.m000fbd(new c0005b7(c0005b));
			}
		}

		// Token: 0x04002691 RID: 9873
		internal const int f001ab9 = 10;

		// Token: 0x04002692 RID: 9874
		internal const int f0000e3 = 0;

		// Token: 0x04002693 RID: 9875
		internal const int f001a44 = 1;

		// Token: 0x04002694 RID: 9876
		private c0005b6 f001aba;

		// Token: 0x04002695 RID: 9877
		private c0005b6 f001abb;

		// Token: 0x04002696 RID: 9878
		private readonly Queue f001abc;
	}
}
