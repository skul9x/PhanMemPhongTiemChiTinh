using System;
using System.ComponentModel;

namespace Janus.Data
{
	// Token: 0x0200005A RID: 90
	internal class JNSI : IComparable, IEditableObject, JNSE
	{
		// Token: 0x060006F0 RID: 1776 RVA: 0x00014104 File Offset: 0x00013104
		internal JNSI(JNSF selfReferencingManager, int dataRowIndex)
		{
			this.a = new JNSS(selfReferencingManager, this);
			this.b = dataRowIndex;
			this.a = selfReferencingManager;
		}

		// Token: 0x060006F1 RID: 1777 RVA: 0x00014127 File Offset: 0x00013127
		internal void a(JanusRowCache A_1)
		{
			this.a = A_1.b[0];
		}

		// Token: 0x060006F2 RID: 1778 RVA: 0x00014137 File Offset: 0x00013137
		internal JNSE a()
		{
			return this.a;
		}

		// Token: 0x060006F3 RID: 1779 RVA: 0x0001413F File Offset: 0x0001313F
		internal JNSS a()
		{
			return this.a;
		}

		// Token: 0x060006F4 RID: 1780 RVA: 0x00014147 File Offset: 0x00013147
		internal int a()
		{
			return this.b;
		}

		// Token: 0x060006F5 RID: 1781 RVA: 0x0001414F File Offset: 0x0001314F
		internal void a(int A_1)
		{
			this.b = A_1;
		}

		// Token: 0x060006F6 RID: 1782 RVA: 0x00014158 File Offset: 0x00013158
		internal object a()
		{
			return this.a;
		}

		// Token: 0x060006F7 RID: 1783 RVA: 0x00014160 File Offset: 0x00013160
		internal void a(object A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060006F8 RID: 1784 RVA: 0x00014169 File Offset: 0x00013169
		internal object b()
		{
			return this.b;
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x00014171 File Offset: 0x00013171
		internal void b(object A_1)
		{
			this.b = A_1;
		}

		// Token: 0x060006FA RID: 1786 RVA: 0x0001417A File Offset: 0x0001317A
		internal object c()
		{
			if (this.b >= 0 && this.b < this.a.a().Count)
			{
				return this.a.a()[this.b];
			}
			return null;
		}

		// Token: 0x060006FB RID: 1787 RVA: 0x000141B8 File Offset: 0x000131B8
		int IComparable.CompareTo(object o)
		{
			JNSI jnsi = o as JNSI;
			object a_;
			if (jnsi != null)
			{
				a_ = jnsi.a();
			}
			else
			{
				a_ = o;
			}
			return JNSA.a(this.a.a().CurrentCulture, this.a, a_, null, true, true);
		}

		// Token: 0x060006FC RID: 1788 RVA: 0x000141FC File Offset: 0x000131FC
		void IEditableObject.BeginEdit()
		{
			IEditableObject editableObject = this.c() as IEditableObject;
			if (editableObject != null)
			{
				editableObject.BeginEdit();
			}
		}

		// Token: 0x060006FD RID: 1789 RVA: 0x00014220 File Offset: 0x00013220
		void IEditableObject.EndEdit()
		{
			IEditableObject editableObject = this.c() as IEditableObject;
			if (editableObject != null)
			{
				editableObject.EndEdit();
			}
			this.a.b(this);
		}

		// Token: 0x060006FE RID: 1790 RVA: 0x00014250 File Offset: 0x00013250
		void IEditableObject.CancelEdit()
		{
			IEditableObject editableObject = this.c() as IEditableObject;
			if (editableObject != null)
			{
				editableObject.CancelEdit();
			}
		}

		// Token: 0x060006FF RID: 1791 RVA: 0x00014272 File Offset: 0x00013272
		internal void a(JNSE A_1, bool A_2)
		{
			if (A_1 != this.a)
			{
				if (this.a != null)
				{
					this.a.RemoveNode(this);
				}
				this.a = A_1;
				if (A_1 != null)
				{
					A_1.AddNode(this, A_2);
				}
			}
		}

		// Token: 0x06000700 RID: 1792 RVA: 0x000142A3 File Offset: 0x000132A3
		void JNSE.AddNode(JNSI node, bool notify)
		{
			this.a.a(node, notify);
		}

		// Token: 0x06000701 RID: 1793 RVA: 0x000142B2 File Offset: 0x000132B2
		void JNSE.RemoveNode(JNSI node)
		{
			this.a.a(node);
		}

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x06000702 RID: 1794 RVA: 0x000142C0 File Offset: 0x000132C0
		JNSF JNSE.SelfReferencingManager
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x06000703 RID: 1795 RVA: 0x000142C8 File Offset: 0x000132C8
		JNSS JNSE.ChildRows
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x04000196 RID: 406
		internal int a;

		// Token: 0x04000197 RID: 407
		private JNSE a;

		// Token: 0x04000198 RID: 408
		private int b;

		// Token: 0x04000199 RID: 409
		private object a;

		// Token: 0x0400019A RID: 410
		private object b;

		// Token: 0x0400019B RID: 411
		private JNSF a;

		// Token: 0x0400019C RID: 412
		private JNSS a;
	}
}
