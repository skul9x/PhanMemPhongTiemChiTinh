using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;

namespace Janus.Data
{
	// Token: 0x0200005B RID: 91
	internal class JNSF : JNSE
	{
		// Token: 0x06000704 RID: 1796 RVA: 0x000142D0 File Offset: 0x000132D0
		internal JNSF(DataSourceManager dataSourceManager, JanusTableBase table, BindableList sourceList)
		{
			this.a = dataSourceManager;
			this.b = string.Empty;
			this.a = string.Empty;
			this.a = new JNSS(this, null);
			this.a = table;
			this.a(sourceList);
		}

		// Token: 0x06000705 RID: 1797 RVA: 0x00014310 File Offset: 0x00013310
		internal DataSourceManager a()
		{
			return this.a;
		}

		// Token: 0x06000706 RID: 1798 RVA: 0x00014318 File Offset: 0x00013318
		internal void a(List<JanusRowCache> A_1, object[] A_2)
		{
			if (A_1 != null)
			{
				this.a = new BindableList(A_1);
				this.a = new ArrayList(this.a.Count);
				this.b = new ArrayList(this.a.Count);
				this.a.a();
				JNSI[] array = new JNSI[this.a.Count];
				for (int i = 0; i < this.a.Count; i++)
				{
					JanusRowCache janusRowCache = A_1[i];
					JNSI jnsi = new JNSI(this, i);
					A_2[janusRowCache.e()] = jnsi;
					jnsi.b(janusRowCache.b());
					jnsi.a(janusRowCache.a());
					this.b.Add(jnsi);
					int num = janusRowCache.b();
					if (num != -1)
					{
						array[num] = jnsi;
					}
				}
				for (int j = 0; j < array.Length; j++)
				{
					this.a.Add(array[j]);
					JanusRowCache janusRowCache2 = A_1[j];
					int num2 = janusRowCache2.a();
					if (num2 == -1)
					{
						((JNSI)this.b[j]).a(this, false);
					}
					else if (num2 != -2)
					{
						((JNSI)this.b[j]).a((JNSI)A_2[num2], false);
					}
				}
				return;
			}
			this.a = null;
			this.a = null;
			this.b = null;
			this.a.a();
		}

		// Token: 0x06000707 RID: 1799 RVA: 0x00014484 File Offset: 0x00013484
		internal void a(object A_1)
		{
			int a_ = this.a.List.Add(A_1);
			if (!this.a.SupportsChangeNotification)
			{
				this.a(a_);
			}
		}

		// Token: 0x06000708 RID: 1800 RVA: 0x000144B7 File Offset: 0x000134B7
		internal BindableList a()
		{
			return this.a;
		}

		// Token: 0x06000709 RID: 1801 RVA: 0x000144BF File Offset: 0x000134BF
		internal void a(BindableList A_1)
		{
			if (this.a != A_1)
			{
				this.c();
				this.a = A_1;
				this.b();
				this.d();
			}
		}

		// Token: 0x0600070A RID: 1802 RVA: 0x000144E4 File Offset: 0x000134E4
		internal PropertyDescriptorCollection a()
		{
			JNSV jnsv = new JNSV(this.a.List, this.a);
			return jnsv.a(null);
		}

		// Token: 0x0600070B RID: 1803 RVA: 0x00014510 File Offset: 0x00013510
		private void a()
		{
			if (this.a != null)
			{
				IJanusSelfReferencingSettings selfReferencingSettings = ((IJanusTable)this.a).SelfReferencingSettings;
				this.a = selfReferencingSettings.ParentMember;
				this.b = selfReferencingSettings.ChildMember;
				this.a = this.a.a(this.a);
				if (this.a == null && this.a().BoundMode == BoundMode.Unbound)
				{
					this.a = (((IJanusTable)this.a).Fields[this.a] as JanusFieldBase);
				}
				this.b = this.a.a(this.b);
				if (this.b == null && this.a().BoundMode == BoundMode.Unbound)
				{
					this.b = (((IJanusTable)this.a).Fields[this.b] as JanusFieldBase);
				}
				JNSV jnsv = new JNSV(this.a.List, this.a);
				PropertyDescriptorCollection propertyDescriptorCollection = jnsv.a(null);
				if (propertyDescriptorCollection != null)
				{
					if (this.a.Length > 0)
					{
						if (this.a == null)
						{
							this.a = propertyDescriptorCollection.Find(this.a, true);
						}
					}
					else
					{
						this.a = null;
					}
					if (this.b.Length <= 0)
					{
						this.b = null;
						return;
					}
					if (this.b == null)
					{
						this.b = propertyDescriptorCollection.Find(this.b, true);
						return;
					}
				}
				else
				{
					this.a = null;
					this.b = null;
				}
			}
		}

		// Token: 0x0600070C RID: 1804 RVA: 0x0001467C File Offset: 0x0001367C
		private void a(JNSI A_1)
		{
			if (this.a.Length > 0 && this.b.Length > 0)
			{
				object obj = A_1.c();
				if (this.b != null)
				{
					A_1.b(this.b.a(obj));
				}
				else
				{
					A_1.b(JNSA.a(obj, this.b, this.b));
				}
				object a_;
				if (this.a != null)
				{
					a_ = this.a.a(obj);
				}
				else
				{
					a_ = JNSA.a(obj, this.a, this.a);
				}
				if (JNSA.a(this.a.CurrentCulture, a_, A_1.a(), null, true, true) != 0)
				{
					int num;
					if (this.a.Contains(A_1))
					{
						num = this.a.BinarySearch(A_1);
						if (num >= 0 && num < this.a.Count)
						{
							this.a.RemoveAt(num);
						}
					}
					A_1.a(a_);
					num = this.a.BinarySearch(A_1);
					if (num < 0)
					{
						num = -num;
						num--;
						this.a.Insert(num, A_1);
					}
					foreach (object obj2 in this.b)
					{
						JNSI jnsi = (JNSI)obj2;
						if (JNSA.a(this.a.CurrentCulture, jnsi.b(), A_1.a(), null, true, true) == 0)
						{
							if (jnsi == A_1)
							{
								jnsi.a(this, true);
							}
							else
							{
								jnsi.a(A_1, true);
							}
						}
					}
				}
			}
		}

		// Token: 0x0600070D RID: 1805 RVA: 0x0001481C File Offset: 0x0001381C
		private bool a(JNSI A_1)
		{
			IJanusSelfReferencingSettings selfReferencingSettings = ((IJanusTable)this.a).SelfReferencingSettings;
			switch (selfReferencingSettings.ParentRootMode)
			{
			case ParentRootMode.NullValue:
				return JNSA.c(A_1.b());
			case ParentRootMode.SelfReferencingNode:
				return JNSA.a(this.a.CurrentCulture, A_1.a(), A_1.b(), null, true, true) == 0;
			case ParentRootMode.UseParentRootValue:
				return JNSA.a(this.a.CurrentCulture, A_1.b(), selfReferencingSettings.ParentRootValue, null, true, true) == 0;
			default:
				return false;
			}
		}

		// Token: 0x0600070E RID: 1806 RVA: 0x000148AC File Offset: 0x000138AC
		private void a(JNSI A_1, bool A_2)
		{
			JNSE jnse = null;
			if (this.a(A_1))
			{
				jnse = this;
			}
			else
			{
				int num = this.a.BinarySearch(A_1.b());
				if (num >= 0)
				{
					JNSI jnsi = (JNSI)this.a[num];
					if (jnsi != A_1)
					{
						jnse = jnsi;
					}
				}
				if (jnse == null && ((IJanusTable)this.a).SelfReferencingSettings.TreatOrphanRowsAsRoot)
				{
					jnse = this;
				}
			}
			A_1.a(jnse, A_2);
		}

		// Token: 0x0600070F RID: 1807 RVA: 0x00014918 File Offset: 0x00013918
		private void b()
		{
			this.a();
			if (this.a != null)
			{
				this.a = new ArrayList();
				this.b = new ArrayList();
				this.a.a();
				for (int i = 0; i < this.a.Count; i++)
				{
					object obj = this.a[i];
					JNSI jnsi = new JNSI(this, i);
					if (this.b != null)
					{
						jnsi.b(this.b.a(obj));
					}
					else
					{
						jnsi.b(JNSA.a(obj, this.b, this.b));
					}
					if (this.a != null)
					{
						jnsi.a(this.a.a(obj));
					}
					else
					{
						jnsi.a(JNSA.a(obj, this.a, this.a));
					}
					this.a.Add(jnsi);
					this.b.Add(jnsi);
				}
				this.a.Sort();
				foreach (object obj2 in this.b)
				{
					JNSI a_ = (JNSI)obj2;
					this.a(a_, false);
				}
				this.a.b();
				return;
			}
			this.a = null;
			this.b = null;
			this.a.a();
		}

		// Token: 0x06000710 RID: 1808 RVA: 0x00014A90 File Offset: 0x00013A90
		private void c()
		{
			if (this.a != null && this.a.SupportsChangeNotification)
			{
				this.a.ListChanged -= this.a;
			}
		}

		// Token: 0x06000711 RID: 1809 RVA: 0x00014ABE File Offset: 0x00013ABE
		private void d()
		{
			if (this.a != null && this.a.SupportsChangeNotification)
			{
				this.a.ListChanged += this.a;
			}
		}

		// Token: 0x06000712 RID: 1810 RVA: 0x00014AEC File Offset: 0x00013AEC
		internal void b(JNSI A_1)
		{
			if (!this.a.SupportsChangeNotification)
			{
				this.b(A_1.a());
			}
		}

		// Token: 0x06000713 RID: 1811 RVA: 0x00014B07 File Offset: 0x00013B07
		internal object a()
		{
			return this.a.AddNew();
		}

		// Token: 0x06000714 RID: 1812 RVA: 0x00014B14 File Offset: 0x00013B14
		private void a(object A_1, ListChangedEventArgs A_2)
		{
			if (this.a != null)
			{
				if (this.a.InvokeRequired)
				{
					JNSB method = new JNSB(this.a);
					this.a.Invoke(method, new object[]
					{
						A_2
					});
					return;
				}
				this.a(A_2);
			}
		}

		// Token: 0x06000715 RID: 1813 RVA: 0x00014B64 File Offset: 0x00013B64
		private void a(ListChangedEventArgs A_1)
		{
			switch (A_1.ListChangedType)
			{
			case ListChangedType.Reset:
				this.e();
				return;
			case ListChangedType.ItemAdded:
				this.a(A_1.NewIndex);
				return;
			case ListChangedType.ItemDeleted:
				this.c(A_1.NewIndex);
				return;
			case ListChangedType.ItemMoved:
				this.a(A_1.NewIndex, A_1.OldIndex);
				return;
			case ListChangedType.ItemChanged:
				this.b(A_1.NewIndex);
				return;
			default:
				return;
			}
		}

		// Token: 0x06000716 RID: 1814 RVA: 0x00014BD3 File Offset: 0x00013BD3
		private void a(int A_1, int A_2)
		{
			if (A_2 >= 0 && A_2 < this.a.Count)
			{
				this.c(A_2);
			}
			if (A_1 >= 0 && A_1 < this.a.Count)
			{
				this.a(A_1);
			}
		}

		// Token: 0x06000717 RID: 1815 RVA: 0x00014C07 File Offset: 0x00013C07
		private void e()
		{
			this.b();
		}

		// Token: 0x06000718 RID: 1816 RVA: 0x00014C10 File Offset: 0x00013C10
		private void a(int A_1)
		{
			DataRowView dataRowView = this.a[A_1] as DataRowView;
			if (dataRowView != null && dataRowView.IsNew)
			{
				return;
			}
			JNSI jnsi = new JNSI(this, A_1);
			this.b.Insert(A_1, jnsi);
			for (int i = A_1 + 1; i < this.b.Count; i++)
			{
				((JNSI)this.b[i]).a(i);
			}
			this.a(jnsi);
			this.a(jnsi, true);
		}

		// Token: 0x06000719 RID: 1817 RVA: 0x00014C90 File Offset: 0x00013C90
		private void b(int A_1)
		{
			JNSI jnsi = (JNSI)this.b[A_1];
			this.a(jnsi);
			JNSE jnse = jnsi.a();
			this.a(jnsi, true);
			if (jnsi.a() != null && jnsi.a() == jnse)
			{
				jnsi.a().ChildRows.b(jnsi);
			}
		}

		// Token: 0x0600071A RID: 1818 RVA: 0x00014CE8 File Offset: 0x00013CE8
		private void c(int A_1)
		{
			JNSI jnsi = (JNSI)this.b[A_1];
			this.a.Remove(jnsi);
			this.b.RemoveAt(A_1);
			if (jnsi.a() != null)
			{
				jnsi.a().RemoveNode(jnsi);
			}
			for (int i = A_1; i < this.b.Count; i++)
			{
				((JNSI)this.b[i]).a(i);
			}
		}

		// Token: 0x0600071B RID: 1819 RVA: 0x00014D60 File Offset: 0x00013D60
		internal IList a()
		{
			return this.a;
		}

		// Token: 0x0600071C RID: 1820 RVA: 0x00014D68 File Offset: 0x00013D68
		internal void f()
		{
			this.a(null);
		}

		// Token: 0x0600071D RID: 1821 RVA: 0x00014D71 File Offset: 0x00013D71
		internal void d(int A_1)
		{
			this.a.List.RemoveAt(A_1);
			if (!this.a.SupportsChangeNotification)
			{
				this.c(A_1);
			}
		}

		// Token: 0x0600071E RID: 1822 RVA: 0x00014D98 File Offset: 0x00013D98
		void JNSE.AddNode(JNSI node, bool notify)
		{
			this.a.a(node, notify);
		}

		// Token: 0x0600071F RID: 1823 RVA: 0x00014DA7 File Offset: 0x00013DA7
		void JNSE.RemoveNode(JNSI node)
		{
			this.a.a(node);
		}

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x06000720 RID: 1824 RVA: 0x00014DB5 File Offset: 0x00013DB5
		JNSF JNSE.SelfReferencingManager
		{
			get
			{
				return this;
			}
		}

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x06000721 RID: 1825 RVA: 0x00014DB8 File Offset: 0x00013DB8
		JNSS JNSE.ChildRows
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000722 RID: 1826 RVA: 0x00014DC0 File Offset: 0x00013DC0
		internal void a(DataSourceManager A_1, List<JanusRowCache> A_2, int A_3)
		{
			int count = A_2.Count;
			foreach (object obj in this.b)
			{
				JNSI a_ = (JNSI)obj;
				this.a(A_1, A_2, a_, A_3);
			}
			foreach (object obj2 in this.b)
			{
				JNSI a_2 = (JNSI)obj2;
				this.a(A_2, a_2);
			}
		}

		// Token: 0x06000723 RID: 1827 RVA: 0x00014E74 File Offset: 0x00013E74
		private void a(DataSourceManager A_1, List<JanusRowCache> A_2, JNSI A_3, int A_4)
		{
			JanusRowCache janusRowCache = A_1.a(null);
			janusRowCache.c(5);
			janusRowCache.e(A_4);
			janusRowCache.f(A_2.Count);
			A_3.a = janusRowCache.e();
			A_2.Add(janusRowCache);
		}

		// Token: 0x06000724 RID: 1828 RVA: 0x00014EB8 File Offset: 0x00013EB8
		private void a(List<JanusRowCache> A_1, JNSI A_2)
		{
			JanusRowCache janusRowCache = A_1[A_2.a];
			int num = this.a.BinarySearch(A_2);
			if (num < 0)
			{
				num = -1;
			}
			janusRowCache.a(this.a, A_2, num);
		}

		// Token: 0x0400019D RID: 413
		private ArrayList a;

		// Token: 0x0400019E RID: 414
		private ArrayList b;

		// Token: 0x0400019F RID: 415
		private JNSS a;

		// Token: 0x040001A0 RID: 416
		private JanusTableBase a;

		// Token: 0x040001A1 RID: 417
		private BindableList a;

		// Token: 0x040001A2 RID: 418
		private PropertyDescriptor a;

		// Token: 0x040001A3 RID: 419
		private PropertyDescriptor b;

		// Token: 0x040001A4 RID: 420
		private string a;

		// Token: 0x040001A5 RID: 421
		private string b;

		// Token: 0x040001A6 RID: 422
		private JanusFieldBase a;

		// Token: 0x040001A7 RID: 423
		private JanusFieldBase b;

		// Token: 0x040001A8 RID: 424
		private DataSourceManager a;
	}
}
