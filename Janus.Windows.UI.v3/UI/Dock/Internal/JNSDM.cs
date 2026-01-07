using System;
using System.Collections;
using System.Reflection;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.UI.Dock.Internal
{
	// Token: 0x02000009 RID: 9
	[DefaultMember("Item")]
	internal class JNSDM : IEnumerable, IJanusXmlLayoutsSupport
	{
		// Token: 0x0600020F RID: 527 RVA: 0x0000C55A File Offset: 0x0000A75A
		internal JNSDM(JNSDL owner)
		{
			this.a = owner;
			this.a = new ArrayList();
		}

		// Token: 0x06000210 RID: 528 RVA: 0x0000C574 File Offset: 0x0000A774
		internal void a(JNSDL A_1, JNSDL A_2)
		{
			int num = this.a.IndexOf(A_1);
			if (num >= 0)
			{
				this.b(A_1);
				if (!this.a.Contains(A_2))
				{
					this.a.Insert(num, A_2);
					this.a.c(A_2);
				}
			}
		}

		// Token: 0x06000211 RID: 529 RVA: 0x0000C5C0 File Offset: 0x0000A7C0
		internal void a(JNSDL A_1)
		{
			if (!this.a.Contains(A_1))
			{
				if (!this.a.b(A_1))
				{
					return;
				}
				this.a.Add(A_1);
			}
			this.a.c(A_1);
		}

		// Token: 0x06000212 RID: 530 RVA: 0x0000C5F8 File Offset: 0x0000A7F8
		internal void a(int A_1, JNSDL A_2)
		{
			if (!this.a.Contains(A_2))
			{
				if (!this.a.b(A_2))
				{
					return;
				}
				this.a.Insert(A_1, A_2);
			}
			this.a.c(A_2);
		}

		// Token: 0x06000213 RID: 531 RVA: 0x0000C630 File Offset: 0x0000A830
		internal void b(int A_1, JNSDL A_2)
		{
			this.a.Remove(A_2);
			if (A_1 > this.a() || A_1 == -1)
			{
				A_1 = this.a();
			}
			this.a.Insert(A_1, A_2);
		}

		// Token: 0x06000214 RID: 532 RVA: 0x0000C660 File Offset: 0x0000A860
		internal void b(JNSDL A_1)
		{
			if (!this.a.a(A_1))
			{
				return;
			}
			this.a.Remove(A_1);
			this.a.d(A_1);
		}

		// Token: 0x06000215 RID: 533 RVA: 0x0000C689 File Offset: 0x0000A889
		internal int a()
		{
			return this.a.Count;
		}

		// Token: 0x06000216 RID: 534 RVA: 0x0000C698 File Offset: 0x0000A898
		internal JNSDL a(Guid A_1)
		{
			foreach (object obj in this.a)
			{
				JNSDL jnsdl = (JNSDL)obj;
				JNSDL jnsdl2 = jnsdl.a(A_1);
				if (jnsdl2 != null)
				{
					return jnsdl2;
				}
			}
			return null;
		}

		// Token: 0x06000217 RID: 535 RVA: 0x0000C700 File Offset: 0x0000A900
		internal JNSDL a(int A_1)
		{
			return (JNSDL)this.a[A_1];
		}

		// Token: 0x06000218 RID: 536 RVA: 0x0000C713 File Offset: 0x0000A913
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.a.GetEnumerator();
		}

		// Token: 0x06000219 RID: 537 RVA: 0x0000C720 File Offset: 0x0000A920
		internal int a(Guid A_1)
		{
			int num = 0;
			for (int i = 0; i < this.a.Count; i++)
			{
				JNSDL jnsdl = this.a(i);
				if (jnsdl.b())
				{
					if (jnsdl.a() == A_1)
					{
						return num;
					}
					num++;
				}
			}
			return -1;
		}

		// Token: 0x0600021A RID: 538 RVA: 0x0000C76C File Offset: 0x0000A96C
		internal void a(Guid A_1, int A_2)
		{
			int num = this.a(A_1);
			if (num != -1 && num != A_2)
			{
				JNSDL jnsdl = this.a(A_1);
				this.a.Remove(jnsdl);
				if (A_2 == 0)
				{
					this.a.Insert(0, jnsdl);
					return;
				}
				int num2 = 0;
				for (int i = 0; i < this.a.Count; i++)
				{
					JNSDL jnsdl2 = this.a(i);
					if (jnsdl2.b())
					{
						if (A_2 == num2)
						{
							this.a.Insert(i, jnsdl);
							return;
						}
						num2++;
					}
				}
				this.a.Add(jnsdl);
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x0600021B RID: 539 RVA: 0x0000C7FB File Offset: 0x0000A9FB
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x0600021C RID: 540 RVA: 0x0000C7FE File Offset: 0x0000A9FE
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x0600021D RID: 541 RVA: 0x0000C801 File Offset: 0x0000AA01
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒲᓝᓎᓖ");
			}
		}

		// Token: 0x0600021E RID: 542 RVA: 0x0000C810 File Offset: 0x0000AA10
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader reader)
		{
			int num = 0;
			for (PropertyValue propertyValue = reader[global::a.a("ᒲᓝᓎᓖ") + num]; propertyValue != null; propertyValue = reader[global::a.a("ᒲᓝᓎᓖ") + num])
			{
				JNSDL jnsdl = new JNSDL(Guid.Empty);
				jnsdl.a = this.a;
				this.a.Add(jnsdl);
				num++;
				propertyValue.DeserializeObject(jnsdl);
			}
		}

		// Token: 0x0600021F RID: 543 RVA: 0x0000C88C File Offset: 0x0000AA8C
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			for (int i = 0; i < this.a.Count; i++)
			{
				info.AddValue(global::a.a("ᒲᓝᓎᓖ") + i, this.a[i]);
			}
		}

		// Token: 0x04000082 RID: 130
		private JNSDL a;

		// Token: 0x04000083 RID: 131
		private ArrayList a;
	}
}
