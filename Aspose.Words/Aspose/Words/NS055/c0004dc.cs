using System;
using System.Collections;
using System.Runtime.CompilerServices;
using Aspose.Words.Fields;

namespace Aspose.Words.NS055
{
	// Token: 0x02000463 RID: 1123
	internal class c0004dc : DocumentVisitor
	{
		// Token: 0x06002853 RID: 10323 RVA: 0x000DEBA0 File Offset: 0x000DCDA0
		internal static c0004db m000ca9(Node p0)
		{
			c0004c8 c0004c = new c0004c8();
			c0004c.m000cab(p0);
			return c0004c.p000079;
		}

		// Token: 0x06002854 RID: 10324 RVA: 0x000DEBC0 File Offset: 0x000DCDC0
		internal static c0004db m000ca9(ArrayList p0)
		{
			c0004c8 c0004c = new c0004c8();
			for (int i = 0; i < p0.Count; i++)
			{
				c0004c.m000cab((Node)p0[i]);
			}
			return c0004c.p000079;
		}

		// Token: 0x06002855 RID: 10325 RVA: 0x000DEBFC File Offset: 0x000DCDFC
		internal static Hashtable m000caa(Node p0)
		{
			c0004dd c0004dd = new c0004dd();
			c0004dd.m000cab(p0);
			return c0004dd.p000079;
		}

		// Token: 0x06002856 RID: 10326 RVA: 0x000DEC1C File Offset: 0x000DCE1C
		internal void m000cab(Node p0)
		{
			p0.Accept(this);
		}

		// Token: 0x06002857 RID: 10327 RVA: 0x000DEC28 File Offset: 0x000DCE28
		public override VisitorAction VisitFieldStart(FieldStart fieldStart)
		{
			this.f001753.Push(fieldStart);
			return VisitorAction.Continue;
		}

		// Token: 0x06002858 RID: 10328 RVA: 0x000DEC38 File Offset: 0x000DCE38
		public override VisitorAction VisitFieldSeparator(FieldSeparator fieldSeparator)
		{
			this.f001753.Push(fieldSeparator);
			return VisitorAction.Continue;
		}

		// Token: 0x06002859 RID: 10329 RVA: 0x000DEC48 File Offset: 0x000DCE48
		public override VisitorAction VisitFieldEnd(FieldEnd fieldEnd)
		{
			if (this.f001753.Count == 0)
			{
				return VisitorAction.Continue;
			}
			FieldSeparator p = fieldEnd.HasSeparator ? ((FieldSeparator)this.f001753.Pop()) : null;
			FieldStart p2 = (FieldStart)this.f001753.Pop();
			Field field = c0004ca.m000c9a(p2, p, fieldEnd);
			this.OnFieldExtracted(field);
			return VisitorAction.Continue;
		}

		// Token: 0x0600285A RID: 10330 RVA: 0x000DECA4 File Offset: 0x000DCEA4
		protected virtual void OnFieldExtracted(Field field)
		{
			if (this.f001752 != null)
			{
				this.f001752(field);
			}
		}

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x0600285B RID: 10331 RVA: 0x000DECBC File Offset: 0x000DCEBC
		// (remove) Token: 0x0600285C RID: 10332 RVA: 0x000DECD8 File Offset: 0x000DCED8
		internal event c0004c9 e000001
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				this.f001752 = (c0004c9)Delegate.Combine(this.f001752, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				this.f001752 = (c0004c9)Delegate.Remove(this.f001752, value);
			}
		}

		// Token: 0x040020E7 RID: 8423
		private c0004c9 f001752;

		// Token: 0x040020E8 RID: 8424
		private readonly Stack f001753 = new Stack();
	}
}
