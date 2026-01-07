using System;
using System.Collections;
using System.Globalization;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.UI.CommandBars
{
	// Token: 0x020000AB RID: 171
	public class UICommandBarCollection : CollectionBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x17000327 RID: 807
		// (get) Token: 0x06001325 RID: 4901 RVA: 0x00073EE4 File Offset: 0x000720E4
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x06001326 RID: 4902 RVA: 0x00073EE7 File Offset: 0x000720E7
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x06001327 RID: 4903 RVA: 0x00073EEA File Offset: 0x000720EA
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒫᓊᓛ");
			}
		}

		// Token: 0x06001328 RID: 4904 RVA: 0x00073EF8 File Offset: 0x000720F8
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader reader)
		{
			int num = 0;
			for (PropertyValue propertyValue = reader[global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒫᓊᓛ") + num]; propertyValue != null; propertyValue = reader[global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒫᓊᓛ") + num])
			{
				UICommandBar uicommandBar = new UICommandBar();
				this.a(uicommandBar);
				num++;
				propertyValue.DeserializeObject(uicommandBar);
			}
		}

		// Token: 0x06001329 RID: 4905 RVA: 0x00073F5C File Offset: 0x0007215C
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			foreach (object obj in this)
			{
				UICommandBar uicommandBar = (UICommandBar)obj;
				info.AddValue(uicommandBar.Key, uicommandBar);
			}
			if (this.a != null)
			{
				info.AddValue(global::a.a("ᒶᓎᓛᓐᓎᓍᒫᓊᓛᓜ"), this.a);
			}
		}

		// Token: 0x0600132A RID: 4906 RVA: 0x00073FD4 File Offset: 0x000721D4
		internal UICommandBarCollection(JNSS owner, bool validateBars)
		{
			this.a = validateBars;
			this.a = owner;
		}

		// Token: 0x0600132B RID: 4907 RVA: 0x00073FF1 File Offset: 0x000721F1
		internal UICommandBarCollection(JNSS owner)
		{
			this.a = owner;
		}

		// Token: 0x0600132C RID: 4908 RVA: 0x00074007 File Offset: 0x00072207
		internal UICommandManager a()
		{
			return this.a.GetCommandManagerOwner();
		}

		// Token: 0x0600132D RID: 4909 RVA: 0x00074014 File Offset: 0x00072214
		public bool Contains(UICommandBar commandBar)
		{
			return base.List.Contains(commandBar);
		}

		// Token: 0x0600132E RID: 4910 RVA: 0x00074024 File Offset: 0x00072224
		public bool Contains(string key)
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			foreach (object obj in this)
			{
				UICommandBar uicommandBar = (UICommandBar)obj;
				if (string.Compare(uicommandBar.Key, key, true, invariantCulture) == 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600132F RID: 4911 RVA: 0x00074094 File Offset: 0x00072294
		public int IndexOf(UICommandBar commandBar)
		{
			return base.List.IndexOf(commandBar);
		}

		// Token: 0x1700032A RID: 810
		public UICommandBar this[int index]
		{
			get
			{
				return (UICommandBar)base.List[index];
			}
		}

		// Token: 0x06001331 RID: 4913 RVA: 0x000740B8 File Offset: 0x000722B8
		public void AddRange(UICommandBar[] commandBars)
		{
			foreach (UICommandBar commandBar in commandBars)
			{
				this.Add(commandBar);
			}
		}

		// Token: 0x06001332 RID: 4914 RVA: 0x000740E0 File Offset: 0x000722E0
		public void Add(UICommandBar commandBar)
		{
			if (base.List.Contains(commandBar))
			{
				if (this.a.GetCommandManagerOwner() == null || this.a.IsInitializing || this.a.GetCommandManagerOwner().f())
				{
					return;
				}
				throw new InvalidOperationException(global::a.a("ᒽᓑᓎᒉᒬᓘᓖᓖᓊᓗᓍᒫᓊᓛᒉᓒᓜᒉᓊᓕᓛᓎᓊᓍᓢᒉᓒᓗᒉᓝᓑᓎᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗ"));
			}
			else
			{
				if (this.a is UICommandManager && !this.a().b(commandBar))
				{
					return;
				}
				base.List.Add(commandBar);
				return;
			}
		}

		// Token: 0x06001333 RID: 4915 RVA: 0x00074161 File Offset: 0x00072361
		internal void a(UICommandBar A_1)
		{
			base.InnerList.Add(A_1);
		}

		// Token: 0x06001334 RID: 4916 RVA: 0x00074170 File Offset: 0x00072370
		public void Remove(UICommandBar commandBar)
		{
			if (this.a is UICommandManager && !this.a().c(commandBar))
			{
				return;
			}
			base.List.Remove(commandBar);
		}

		// Token: 0x06001335 RID: 4917 RVA: 0x0007419A File Offset: 0x0007239A
		public new void RemoveAt(int index)
		{
			this.Remove(this[index]);
		}

		// Token: 0x1700032B RID: 811
		public UICommandBar this[string key]
		{
			get
			{
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				foreach (object obj in base.List)
				{
					UICommandBar uicommandBar = (UICommandBar)obj;
					if (string.Compare(uicommandBar.Key, key, true, invariantCulture) == 0)
					{
						return uicommandBar;
					}
				}
				throw new ArgumentOutOfRangeException(global::a.a("ᒽᓑᓎᓛᓎᒉᓒᓜᒉᓗᓘᒉᓘᓋᓓᓎᓌᓝᒉᓠᓒᓝᓑᒉᒐ") + key + global::a.a("ᒐᒉᓔᓎᓢᒉᓒᓗᒉᓝᓑᓎᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒗ"));
			}
		}

		// Token: 0x06001337 RID: 4919 RVA: 0x0007423C File Offset: 0x0007243C
		internal UICommandBar a(string A_1)
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			foreach (object obj in base.List)
			{
				UICommandBar uicommandBar = (UICommandBar)obj;
				if (string.Compare(uicommandBar.Key, A_1, true, invariantCulture) == 0)
				{
					return uicommandBar;
				}
			}
			return null;
		}

		// Token: 0x06001338 RID: 4920 RVA: 0x000742B0 File Offset: 0x000724B0
		internal UICommandBar a(string A_1, Guid A_2)
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			foreach (object obj in base.List)
			{
				UICommandBar uicommandBar = (UICommandBar)obj;
				if (string.Compare(uicommandBar.Key, A_1, true, invariantCulture) == 0 && A_2 == uicommandBar.O())
				{
					return uicommandBar;
				}
			}
			return null;
		}

		// Token: 0x06001339 RID: 4921 RVA: 0x00074330 File Offset: 0x00072530
		internal UICommandBar a(UICommand A_1)
		{
			foreach (object obj in base.List)
			{
				UICommandBar uicommandBar = (UICommandBar)obj;
				if (uicommandBar.J() != null && uicommandBar.J().BaseCommand == A_1)
				{
					return uicommandBar;
				}
			}
			return null;
		}

		// Token: 0x0600133A RID: 4922 RVA: 0x000743A0 File Offset: 0x000725A0
		protected override void OnInsertComplete(int index, object value)
		{
			UICommandBar toolBar = (UICommandBar)value;
			this.b();
			this.a.OnBarAdded(toolBar);
		}

		// Token: 0x0600133B RID: 4923 RVA: 0x000743C8 File Offset: 0x000725C8
		protected override void OnRemoveComplete(int index, object value)
		{
			UICommandBar uicommandBar = (UICommandBar)value;
			if (this.a is UICommandManager)
			{
				uicommandBar.a = -1;
			}
			if (this.a != null)
			{
				this.a.OnBarRemoved(uicommandBar);
			}
			this.b();
		}

		// Token: 0x0600133C RID: 4924 RVA: 0x0007440A File Offset: 0x0007260A
		protected override void OnInsert(int index, object value)
		{
			this.b((UICommandBar)value);
			base.OnInsert(index, value);
		}

		// Token: 0x0600133D RID: 4925 RVA: 0x00074420 File Offset: 0x00072620
		public new void Clear()
		{
			for (int i = 0; i < base.List.Count; i++)
			{
				UICommandBar commandBar = (UICommandBar)base.List[i];
				this.Remove(commandBar);
				i--;
			}
		}

		// Token: 0x0600133E RID: 4926 RVA: 0x00074460 File Offset: 0x00072660
		internal void a()
		{
			base.InnerList.Clear();
		}

		// Token: 0x0600133F RID: 4927 RVA: 0x0007446D File Offset: 0x0007266D
		internal void b(UICommandBar A_1)
		{
			if (this.a && A_1.CommandManager != null && this.a() != null && A_1.CommandManager != this.a())
			{
				throw new InvalidOperationException(global::a.a("ᒽᓘᒉᓊᓍᓍᒉᓝᓑᓎᒉᒬᓘᓖᓖᓊᓗᓍᒫᓊᓛᒉᓢᓘᓞᒉᓖᓞᓜᓝᒉᓏᓒᓛᓜᓝᒉᓛᓎᓖᓘᓟᓎᒉᓒᓝᒉᓏᓛᓘᓖᒉᓒᓝᓜᒉᓌᓞᓛᓛᓎᓗᓝᒉᒬᓘᓖᓖᓊᓗᓍᒶᓊᓗᓊᓐᓎᓛ"));
			}
		}

		// Token: 0x06001340 RID: 4928 RVA: 0x000744A8 File Offset: 0x000726A8
		internal void a(UICommandManager A_1, bool A_2)
		{
			for (int i = 0; i < base.List.Count; i++)
			{
				UICommandBar uicommandBar = (UICommandBar)base.List[i];
				uicommandBar.MergeRowOrder = uicommandBar.RowIndex;
				uicommandBar.a(uicommandBar.Location);
				if (uicommandBar.ap())
				{
					uicommandBar.ae();
					int num = 0;
					if (this.a != null)
					{
						foreach (object obj in this.a)
						{
							UICommandBar uicommandBar2 = (UICommandBar)obj;
							if (string.Compare(uicommandBar2.Key, uicommandBar.Key) == 0 && uicommandBar2.O() == A_1.Id)
							{
								this.a.List[num] = uicommandBar;
								break;
							}
							num++;
						}
					}
					if (A_1.CommandBars.Contains(uicommandBar))
					{
						this.Remove(uicommandBar);
						if (A_2)
						{
							uicommandBar.a = A_1;
							if (!A_1.g)
							{
								uicommandBar.k = true;
								uicommandBar.DockStyle = uicommandBar.DockStyle;
								A_1.r();
							}
						}
						i--;
					}
				}
				else
				{
					try
					{
						uicommandBar.aL();
						if (A_2)
						{
							UICommandBar uicommandBar3 = A_1.CommandBars.a(uicommandBar.Key);
							if (uicommandBar3 != null)
							{
								uicommandBar3.Visible = true;
							}
						}
					}
					catch (Exception ex)
					{
						throw ex;
					}
				}
			}
			if (this.a() != null && !this.a().KeepMergeSettings && this.a != null)
			{
				this.a.a();
				this.a = null;
			}
			ArrayList arrayList = this.a(true, true, true);
			foreach (object obj2 in arrayList)
			{
				UICommandBar uicommandBar4 = (UICommandBar)obj2;
				if (!uicommandBar4.aa().IsEmpty)
				{
					uicommandBar4.f(true);
				}
			}
		}

		// Token: 0x06001341 RID: 4929 RVA: 0x000746BC File Offset: 0x000728BC
		internal void a(UICommandManager A_1)
		{
			foreach (object obj in this)
			{
				UICommandBar uicommandBar = (UICommandBar)obj;
				if (uicommandBar.ao())
				{
					UICommandBar uicommandBar2 = A_1.CommandBars.a(uicommandBar.Key);
					if (uicommandBar2 != null)
					{
						uicommandBar2.Visible = false;
						uicommandBar.au();
						uicommandBar.Commands.a(uicommandBar2.Commands, A_1);
					}
					else
					{
						uicommandBar.Commands.a(null, A_1);
						if (uicommandBar.MergeRowOrder == -1)
						{
							uicommandBar.MergeRowOrder = uicommandBar.RowIndex;
						}
					}
				}
			}
			foreach (object obj2 in A_1.CommandBars)
			{
				UICommandBar uicommandBar3 = (UICommandBar)obj2;
				uicommandBar3.a(A_1.Id);
				if (uicommandBar3.ao())
				{
					UICommandBar uicommandBar4 = this.a(uicommandBar3.Key);
					if (uicommandBar4 == null)
					{
						if (this.a != null)
						{
							uicommandBar4 = this.a.a(uicommandBar3.Key, A_1.Id);
						}
						else
						{
							this.a = new UICommandBarCollection(this.a, false);
						}
						if (uicommandBar4 == null)
						{
							this.a.Add(uicommandBar3);
							if (uicommandBar3.MergeRowOrder < 0)
							{
								uicommandBar3.MergeRowOrder = base.Count;
							}
						}
						else
						{
							uicommandBar3.MergeRowOrder = uicommandBar4.MergeRowOrder;
							uicommandBar3.a(uicommandBar4.aa());
						}
						uicommandBar3.a = null;
						uicommandBar3.g(true);
						this.Add(uicommandBar3);
						if (uicommandBar4 != null)
						{
							uicommandBar3.a(uicommandBar4, A_1);
						}
						else
						{
							uicommandBar3.k = true;
							uicommandBar3.DockStyle = uicommandBar3.DockStyle;
						}
					}
				}
			}
			ArrayList arrayList = this.a(true, true, true);
			foreach (object obj3 in arrayList)
			{
				UICommandBar uicommandBar5 = (UICommandBar)obj3;
				if (uicommandBar5.MergeRowOrder >= 0)
				{
					if (uicommandBar5.RowIndex != uicommandBar5.MergeRowOrder)
					{
						uicommandBar5.b(uicommandBar5.MergeRowOrder);
					}
					else
					{
						uicommandBar5.f(true);
					}
				}
				else
				{
					uicommandBar5.f(true);
				}
			}
			foreach (object obj4 in arrayList)
			{
				UICommandBar uicommandBar6 = (UICommandBar)obj4;
				if (!uicommandBar6.aa().IsEmpty && uicommandBar6.L() != null)
				{
					if (uicommandBar6.L().e())
					{
						uicommandBar6.e(uicommandBar6.aa().X);
					}
					else
					{
						uicommandBar6.d(uicommandBar6.aa().Y);
					}
					uicommandBar6.Location = uicommandBar6.aa();
				}
			}
		}

		// Token: 0x06001342 RID: 4930 RVA: 0x000749C8 File Offset: 0x00072BC8
		internal void b()
		{
			if (this.a is UICommandManager)
			{
				for (int i = 0; i < base.Count; i++)
				{
					this[i].a = i;
				}
			}
		}

		// Token: 0x06001343 RID: 4931 RVA: 0x00074A00 File Offset: 0x00072C00
		internal ArrayList a(bool A_1, bool A_2)
		{
			return this.a(A_1, A_2, false);
		}

		// Token: 0x06001344 RID: 4932 RVA: 0x00074A0C File Offset: 0x00072C0C
		internal ArrayList a(bool A_1, bool A_2, bool A_3)
		{
			JNSCA jnsca = new JNSCA(A_2, A_3, this.a());
			jnsca.c = A_1;
			ArrayList arrayList = new ArrayList();
			foreach (object obj in base.List)
			{
				UICommandBar value = (UICommandBar)obj;
				arrayList.Add(value);
			}
			arrayList.Sort(jnsca);
			return arrayList;
		}

		// Token: 0x06001345 RID: 4933 RVA: 0x00074A8C File Offset: 0x00072C8C
		internal ArrayList a(bool A_1)
		{
			JNSCB comparer = new JNSCB(A_1);
			ArrayList arrayList = new ArrayList();
			foreach (object obj in base.List)
			{
				UICommandBar value = (UICommandBar)obj;
				arrayList.Add(value);
			}
			arrayList.Sort(comparer);
			return arrayList;
		}

		// Token: 0x04000742 RID: 1858
		private bool a = true;

		// Token: 0x04000743 RID: 1859
		internal JNSS a;

		// Token: 0x04000744 RID: 1860
		internal UICommandBarCollection a;
	}
}
