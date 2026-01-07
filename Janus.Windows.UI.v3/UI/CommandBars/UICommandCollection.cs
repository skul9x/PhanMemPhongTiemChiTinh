using System;
using System.Collections;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using Janus.Windows.Common.Layouts;
using Janus.Windows.UI.Internal;

namespace Janus.Windows.UI.CommandBars
{
	// Token: 0x02000020 RID: 32
	public class UICommandCollection : CollectionBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x17000147 RID: 327
		// (get) Token: 0x06000748 RID: 1864 RVA: 0x000235DC File Offset: 0x000217DC
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x06000749 RID: 1865 RVA: 0x000235DF File Offset: 0x000217DF
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x0600074A RID: 1866 RVA: 0x000235E2 File Offset: 0x000217E2
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒬᓘᓖᓖᓊᓗᓍ");
			}
		}

		// Token: 0x0600074B RID: 1867 RVA: 0x000235F0 File Offset: 0x000217F0
		internal void a(PropertyValue A_1)
		{
			JanusLayoutReader layoutReader = A_1.GetLayoutReader();
			PropertyValue propertyValue = layoutReader[global::a.a("ᒶᓎᓛᓐᓎᓍᒬᓘᓖᓖᓊᓗᓍᓜ")];
			if (this.a != null)
			{
				this.a.InnerList.Clear();
				this.a.a = this.a;
			}
			if (propertyValue != null)
			{
				if (this.a == null)
				{
					this.a = new UICommandCollection(this.a, true);
				}
				JanusLayoutReader layoutReader2 = propertyValue.GetLayoutReader();
				int num = 0;
				for (PropertyValue propertyValue2 = layoutReader2[global::a.a("ᒬᓘᓖᓖᓊᓗᓍ") + num]; propertyValue2 != null; propertyValue2 = layoutReader2[global::a.a("ᒬᓘᓖᓖᓊᓗᓍ") + num])
				{
					UICommand uicommand = new UICommand();
					propertyValue2.DeserializeObject(uicommand);
					if (this.a.GetCommandManager() != null)
					{
						uicommand.a(this.a.GetCommandManager().Id, true);
					}
					else
					{
						uicommand.c(true);
					}
					this.a.InnerList.Add(uicommand);
					num++;
					uicommand.a(propertyValue2, this.a.GetCommandManager());
				}
			}
		}

		// Token: 0x0600074C RID: 1868 RVA: 0x00023718 File Offset: 0x00021918
		internal void b(PropertyValue A_1)
		{
			JanusLayoutReader layoutReader = A_1.GetLayoutReader();
			PropertyValue propertyValue = layoutReader[global::a.a("ᒸᓛᓒᓐᓒᓗᓊᓕᒬᓘᓖᓖᓊᓗᓍᓜ")];
			if (this.b != null)
			{
				this.b.InnerList.Clear();
				this.b.a = this.a;
			}
			if (propertyValue != null)
			{
				if (this.b == null)
				{
					this.b = new UICommandCollection(this.a);
				}
				JanusLayoutReader layoutReader2 = propertyValue.GetLayoutReader();
				int num = 0;
				for (PropertyValue propertyValue2 = layoutReader2[global::a.a("ᒬᓘᓖᓖᓊᓗᓍ") + num]; propertyValue2 != null; propertyValue2 = layoutReader2[global::a.a("ᒬᓘᓖᓖᓊᓗᓍ") + num])
				{
					UICommand uicommand = new UICommand();
					propertyValue2.DeserializeObject(uicommand);
					this.b.InnerList.Add(uicommand);
					uicommand.c(num);
					num++;
					uicommand.a(propertyValue2, this.a.GetCommandManager());
				}
			}
		}

		// Token: 0x0600074D RID: 1869 RVA: 0x00023814 File Offset: 0x00021A14
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader reader)
		{
			int num = 0;
			PropertyValue propertyValue = reader[global::a.a("ᒬᓘᓖᓖᓊᓗᓍ") + num];
			ArrayList arrayList = new ArrayList();
			while (propertyValue != null)
			{
				JanusLayoutReader layoutReader = propertyValue.GetLayoutReader();
				string a_ = (string)JanusLayoutReader.GetPropertyValue(layoutReader, global::a.a("ᒷᓊᓖᓎ"), typeof(string), global::a.a(""));
				UICommand uicommand = this.a(a_);
				if (uicommand == null)
				{
					uicommand = new UICommand();
				}
				propertyValue.DeserializeObject(uicommand);
				arrayList.Add(uicommand);
				uicommand.c(num);
				num++;
				propertyValue = reader[global::a.a("ᒬᓘᓖᓖᓊᓗᓍ") + num];
			}
			JNSA jnsa = this.a;
			this.g();
			this.a = jnsa;
			foreach (object obj in arrayList)
			{
				UICommand a_2 = (UICommand)obj;
				this.c(a_2);
			}
		}

		// Token: 0x0600074E RID: 1870 RVA: 0x00023938 File Offset: 0x00021B38
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			int num = 0;
			foreach (object obj in this)
			{
				UICommand uicommand = (UICommand)obj;
				if (!this.a && this.a is UICommandManager)
				{
					info.AddValue(uicommand.Key, uicommand);
				}
				else
				{
					info.AddValue(global::a.a("ᒬᓘᓖᓖᓊᓗᓍ") + num, uicommand);
				}
				num++;
			}
			if (this.b != null)
			{
				info.AddValue(global::a.a("ᒸᓛᓒᓐᓒᓗᓊᓕᒬᓘᓖᓖᓊᓗᓍᓜ"), this.b);
			}
			if (this.a != null)
			{
				info.AddValue(global::a.a("ᒶᓎᓛᓐᓎᓍᒬᓘᓖᓖᓊᓗᓍᓜ"), this.a);
			}
		}

		// Token: 0x0600074F RID: 1871 RVA: 0x00023A08 File Offset: 0x00021C08
		internal UICommandCollection(JNSA owner, bool mergedCollection)
		{
			this.a = owner;
			this.a = mergedCollection;
		}

		// Token: 0x06000750 RID: 1872 RVA: 0x00023A25 File Offset: 0x00021C25
		internal UICommandCollection(JNSA owner)
		{
			this.a = owner;
		}

		// Token: 0x06000751 RID: 1873 RVA: 0x00023A3B File Offset: 0x00021C3B
		internal void a(UICommand A_1)
		{
			if (this.a != null && this.a.Contains(A_1))
			{
				this.a.Remove(A_1);
			}
		}

		// Token: 0x06000752 RID: 1874 RVA: 0x00023A60 File Offset: 0x00021C60
		private void a()
		{
			for (int i = 0; i < base.List.Count; i++)
			{
				UICommand uicommand = (UICommand)base.List[i];
				uicommand.b(i);
			}
		}

		// Token: 0x06000753 RID: 1875 RVA: 0x00023A9C File Offset: 0x00021C9C
		internal void a(Guid A_1)
		{
			foreach (object obj in base.List)
			{
				UICommand uicommand = (UICommand)obj;
				if (uicommand.BaseCommand == null)
				{
					uicommand.Commands.a(A_1);
				}
				if (uicommand.l())
				{
					uicommand.a(A_1, false);
				}
			}
		}

		// Token: 0x06000754 RID: 1876 RVA: 0x00023B14 File Offset: 0x00021D14
		internal void a(UICommand A_1, UICommandManager A_2)
		{
			foreach (object obj in A_1.Commands)
			{
				UICommand uicommand = (UICommand)obj;
				UICommand uicommand2 = A_2.Commands.b(uicommand.Key);
				if (uicommand2 != null)
				{
					uicommand.a(uicommand2);
				}
			}
		}

		// Token: 0x06000755 RID: 1877 RVA: 0x00023B84 File Offset: 0x00021D84
		internal void a(UICommandCollection A_1, UICommandManager A_2)
		{
			if (this.b)
			{
				return;
			}
			this.b = true;
			UICommandCollection uicommandCollection = new UICommandCollection(this.a);
			if (this.a != null)
			{
				using (IEnumerator enumerator = this.a.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						UICommand uicommand = (UICommand)obj;
						UICommand uicommand2 = A_2.Commands.b(uicommand.Key);
						if (uicommand2 != null && !uicommand.ag())
						{
							uicommand.a(uicommand2);
							uicommand.a(this.a.GetCommandManager().Id, true);
							uicommandCollection.InnerList.Add(uicommand);
						}
						else if (uicommand.ag() && A_1 == null)
						{
							uicommand.a(this.a.GetCommandManager().Id, true);
							uicommandCollection.InnerList.Add(uicommand);
						}
					}
					goto IL_134;
				}
			}
			if (A_1 != null && A_1.Count > 0)
			{
				using (IEnumerator enumerator2 = A_1.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						object obj2 = enumerator2.Current;
						UICommand a_ = (UICommand)obj2;
						this.b(a_);
					}
					goto IL_134;
				}
			}
			this.b = false;
			return;
			IL_134:
			if (A_1 != null)
			{
				foreach (object obj3 in A_1)
				{
					UICommand uicommand3 = (UICommand)obj3;
					UICommand uicommand4 = uicommandCollection.b(uicommand3.Key);
					if (uicommand4 == null || uicommand3.ag())
					{
						if (uicommand3.ag() && uicommand3.c && this.Contains(uicommand3))
						{
							this.c = false;
							this.Remove(uicommand3);
							this.c = true;
						}
						uicommand3.a(this.a.GetCommandManager().Id, true);
						int num = A_1.IndexOf(uicommand3);
						if (num < 0 || num >= uicommandCollection.Count)
						{
							uicommandCollection.InnerList.Add(uicommand3);
						}
						else
						{
							uicommandCollection.InnerList.Insert(A_1.IndexOf(uicommand3), uicommand3);
						}
					}
					else
					{
						uicommand3.a(this.a.GetCommandManager().Id, true);
						uicommandCollection.a(uicommand4, uicommand3);
					}
				}
			}
			this.a();
			this.c = false;
			foreach (object obj4 in uicommandCollection)
			{
				UICommand uicommand5 = (UICommand)obj4;
				CommandMergeType commandMergeType = uicommand5.MergeType;
				UICommand uicommand6 = this.b(uicommand5.Key);
				if (uicommand6 != null)
				{
					if (commandMergeType == CommandMergeType.Default)
					{
						commandMergeType = uicommand6.MergeType;
					}
				}
				else
				{
					uicommand5.a(this.a.GetCommandManager().Id, true);
				}
				if (uicommand5.ag())
				{
					commandMergeType = CommandMergeType.Add;
					uicommand5.a(this.a.GetCommandManager().Id, true);
				}
				switch (commandMergeType)
				{
				case CommandMergeType.Add:
					base.List.Add(uicommand5);
					continue;
				case CommandMergeType.MergeItems:
					if (uicommand6 != null)
					{
						uicommand6.Commands.a(uicommand5.Commands, A_2);
						continue;
					}
					base.List.Add(uicommand5);
					continue;
				case CommandMergeType.Hide:
					if (uicommand6 != null && !this.Contains(uicommand5))
					{
						uicommand6.d(true);
						uicommand5.b(uicommand6);
						continue;
					}
					continue;
				}
				if (uicommand6 != null)
				{
					if (!this.Contains(uicommand5))
					{
						uicommand5.b(uicommand6);
						this.a(uicommand6, uicommand5);
					}
				}
				else
				{
					base.List.Add(uicommand5);
				}
			}
			this.c = true;
			JNSBL comparer = new JNSBL(this);
			base.InnerList.Sort(comparer);
			this.j();
			JNSBK comparer2 = new JNSBK(this);
			base.InnerList.Sort(comparer2);
			this.j();
			JNSBM comparer3 = new JNSBM(this);
			base.InnerList.Sort(comparer3);
		}

		// Token: 0x06000756 RID: 1878 RVA: 0x00023FE8 File Offset: 0x000221E8
		internal void b()
		{
			JNSBK comparer = new JNSBK(this);
			base.InnerList.Sort(comparer);
			this.j();
		}

		// Token: 0x06000757 RID: 1879 RVA: 0x00024010 File Offset: 0x00022210
		internal ArrayList a()
		{
			JNSBN comparer = new JNSBN();
			ArrayList arrayList = new ArrayList();
			foreach (object obj in base.List)
			{
				UICommand value = (UICommand)obj;
				arrayList.Add(value);
			}
			arrayList.Sort(comparer);
			return arrayList;
		}

		// Token: 0x06000758 RID: 1880 RVA: 0x00024084 File Offset: 0x00022284
		public int IndexOf(UICommand cmd)
		{
			return base.List.IndexOf(cmd);
		}

		// Token: 0x06000759 RID: 1881 RVA: 0x00024094 File Offset: 0x00022294
		public UICommand GetDefaultCommand()
		{
			foreach (object obj in base.List)
			{
				UICommand uicommand = (UICommand)obj;
				if (uicommand.P())
				{
					return uicommand;
				}
			}
			return null;
		}

		// Token: 0x0600075A RID: 1882 RVA: 0x000240F8 File Offset: 0x000222F8
		internal UICommandCollection a()
		{
			this.b = false;
			UICommandCollection uicommandCollection = new UICommandCollection(this.a);
			uicommandCollection.c = false;
			for (int i = 0; i < base.Count; i++)
			{
				UICommand uicommand = (UICommand)base.List[i];
				if (!uicommand.l())
				{
					uicommand.d(false);
					uicommandCollection.Add(uicommand);
				}
				else if (uicommand.j() != null)
				{
					if (uicommand.j().CommandManager.Id == this.a.GetCommandManager().Id)
					{
						if (uicommand.MergeType == CommandMergeType.Hide)
						{
							uicommand.j().d(false);
						}
						else
						{
							uicommandCollection.Add(uicommand.j());
						}
						uicommand.b(null);
					}
					uicommand.a(this.a.GetCommandManager().Id, false);
				}
				else
				{
					uicommand.a(this.a.GetCommandManager().Id, false);
				}
			}
			uicommandCollection.c = false;
			uicommandCollection.a = this.a;
			JNSBJ comparer = new JNSBJ(this);
			uicommandCollection.InnerList.Sort(comparer);
			uicommandCollection.j();
			if (this.a != null && this.a != null && this.a.GetCommandManager() != null && !this.a.GetCommandManager().KeepMergeSettings)
			{
				this.a.e();
				this.a = null;
			}
			return uicommandCollection;
		}

		// Token: 0x0600075B RID: 1883 RVA: 0x0002425C File Offset: 0x0002245C
		internal void c()
		{
			if (this.b != null)
			{
				if (this.a is UICommandBar)
				{
					((UICommandBar)this.a).Controls.Clear();
				}
				this.g();
				this.a = this.b.a;
				if (this.a.GetCommandManager() != null)
				{
					this.a.GetCommandManager().g = true;
				}
				foreach (object obj in this.b)
				{
					UICommand a_ = (UICommand)obj;
					this.c(a_);
				}
				if (this.a.GetCommandManager() != null)
				{
					this.a.GetCommandManager().g = false;
					this.a.GetCommandManager().r();
				}
			}
		}

		// Token: 0x0600075C RID: 1884 RVA: 0x00024348 File Offset: 0x00022548
		internal void d()
		{
			this.b = this.b();
		}

		// Token: 0x0600075D RID: 1885 RVA: 0x00024358 File Offset: 0x00022558
		public new void Clear()
		{
			for (int i = 0; i < base.List.Count; i++)
			{
				UICommand command = (UICommand)base.List[i];
				this.Remove(command);
				i--;
			}
		}

		// Token: 0x0600075E RID: 1886 RVA: 0x00024398 File Offset: 0x00022598
		internal void e()
		{
			foreach (object obj in base.List)
			{
				UICommand uicommand = (UICommand)obj;
				uicommand.Click -= this.c;
				uicommand.ControlValueChanged -= this.i;
				uicommand.f(new CommandEventHandler(this.i));
				uicommand.MouseHover -= this.a;
				uicommand.MouseLeave -= this.b;
				uicommand.Popup -= this.d;
				uicommand.CloseUp -= this.e;
				uicommand.Closing -= this.a;
				uicommand.h(new CommandEventHandler(this.c));
				uicommand.j(new CommandEventHandler(this.g));
				uicommand.l(new CommandEventHandler(this.f));
				uicommand.b(new CommandEventHandler(this.a));
				uicommand.d(new CommandEventHandler(this.b));
				uicommand.p(new CommandEventHandler(this.d));
				uicommand.n(new CommandEventHandler(this.e));
				uicommand.b(new CommandClosingEventHandler(this.a));
				uicommand.b(new EventHandler(this.a));
				uicommand.d(new JNSCJ(this.a));
				uicommand.b(new JNSCJ(this.b));
				uicommand.t(new CommandEventHandler(this.g));
				uicommand.v(new CommandEventHandler(this.f));
				uicommand.b(new EventHandler(this.a));
				uicommand.r(new CommandEventHandler(this.h));
			}
			base.InnerList.Clear();
		}

		// Token: 0x0600075F RID: 1887 RVA: 0x000245A8 File Offset: 0x000227A8
		internal UICommandCollection b()
		{
			UICommandCollection uicommandCollection = new UICommandCollection(this.a);
			foreach (object obj in this)
			{
				UICommand uicommand = (UICommand)obj;
				UICommand value = uicommand.Clone();
				uicommandCollection.InnerList.Add(value);
			}
			return uicommandCollection;
		}

		// Token: 0x06000760 RID: 1888 RVA: 0x0002461C File Offset: 0x0002281C
		public void AddRange(UICommand[] commands)
		{
			foreach (UICommand command in commands)
			{
				this.Add(command);
			}
		}

		// Token: 0x06000761 RID: 1889 RVA: 0x00024644 File Offset: 0x00022844
		internal void b(UICommand A_1)
		{
			if (this.a == null)
			{
				this.a = new UICommandCollection(this.a, true);
			}
			if (this.a.Contains(A_1))
			{
				return;
			}
			this.a.InnerList.Add(A_1);
		}

		// Token: 0x06000762 RID: 1890 RVA: 0x00024684 File Offset: 0x00022884
		public UICommand AddSeparator()
		{
			UICommand uicommand = new UICommand();
			uicommand.CommandType = CommandType.Separator;
			this.Add(uicommand);
			return uicommand;
		}

		// Token: 0x06000763 RID: 1891 RVA: 0x000246A8 File Offset: 0x000228A8
		public void Add(UICommand command)
		{
			if (this.Contains(command))
			{
				throw new InvalidOperationException(global::a.a("ᒽᓑᓎᒉᓒᓝᓎᓖᒉᓒᓜᒉᓊᓕᓛᓎᓊᓍᓢᒉᓒᓗᒉᓝᓑᓎᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗ"));
			}
			if (this.a is UICommand)
			{
				UICommand uicommand = (UICommand)this.a;
				if (uicommand == command.BaseCommand || uicommand == command)
				{
					throw new InvalidOperationException(global::a.a("ᒪᒉᓌᓘᓖᓖᓊᓗᓍᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓌᓑᓒᓕᓍᒉᓘᓏᒉᓒᓝᓜᒉᓋᓊᓜᓎᒉᓌᓘᓖᓖᓊᓗᓍ"));
				}
				if (uicommand != null)
				{
					foreach (object obj in command.Commands)
					{
						UICommand uicommand2 = (UICommand)obj;
						if (uicommand2.BaseCommand == uicommand)
						{
							throw new InvalidOperationException(string.Concat(new string[]
							{
								global::a.a("ᒽᓑᓎᒉᓌᓘᓖᓖᓊᓗᓍᒉᓌᓊᓗᓗᓘᓝᒉᓋᓎᒉᓊᓍᓍᓎᓍᒉᓋᓎᓌᓊᓞᓜᓎᒉᓌᓘᓖᓖᓊᓗᓍᒉᒐ"),
								uicommand.Key,
								global::a.a("ᒐᒉᓒᓜᒉᓊᓕᓛᓎᓊᓍᓢᒉᓊᒉᓌᓑᓒᓕᓍᒉᓘᓏᒉᓌᓘᓖᓖᓊᓗᓍᒉᒐ"),
								command.Key,
								global::a.a("ᒐᒗ")
							}));
						}
					}
				}
			}
			if (command.l() && !(this.a is UIContextMenu))
			{
				this.b(command);
			}
			else if (!this.a.IsInitializing)
			{
				if (this.a is UICommandManager)
				{
					if (!((UICommandManager)this.a).b(command, command.Key))
					{
						throw new ArgumentException(string.Format(global::a.a("ᒪᒉᒬᓘᓖᓖᓊᓗᓍᒉᓠᓒᓝᓑᒉᓔᓎᓢᒉᒐᓤᒙᓦᒐᒉᓊᓕᓛᓎᓊᓍᓢᒉᓎᓡᓒᓜᓝᒗ"), command.Key));
					}
					if (command.BaseCommand != null)
					{
						throw new InvalidOperationException(global::a.a("ᒪᒉᓌᓘᓖᓖᓊᓗᓍᒉᓠᓒᓝᓑᒉᓊᒉᒫᓊᓜᓎᒬᓘᓖᓖᓊᓗᓍᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓊᓍᓍᓎᓍᒉᓝᓘᒉᓝᓑᓎᒉᒾᒲᒬᓘᓖᓖᓊᓗᓍᒶᓊᓗᓊᓐᓎᓛ"));
					}
					using (IEnumerator enumerator2 = command.Commands.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							object obj2 = enumerator2.Current;
							UICommand uicommand3 = (UICommand)obj2;
							if (uicommand3.BaseCommand == null)
							{
								if (uicommand3.CommandType == CommandType.Separator)
								{
									uicommand3.a(this.a.GetCommandManager().w());
								}
							}
							else if (uicommand3.BaseCommand.CommandManager == null)
							{
								this.Add(uicommand3.BaseCommand);
							}
						}
						goto IL_2D2;
					}
				}
				if (command.BaseCommand != null)
				{
					if (command.BaseCommand.CommandManager == null && this.a.GetCommandManager() != null)
					{
						this.a.GetCommandManager().Commands.Add(command.BaseCommand);
					}
				}
				else if (this.a.GetCommandManager() != null)
				{
					if (command.CommandType == CommandType.Separator)
					{
						command.a(this.a.GetCommandManager().w());
					}
					else
					{
						if (command.Key.Length <= 0)
						{
							UICommand command2 = new UICommand(command);
							this.Add(command2);
							return;
						}
						UICommand uicommand4 = this.a.GetCommandManager().Commands.b(command.Key);
						if (uicommand4 == null || uicommand4 == command)
						{
							UICommand command3 = new UICommand(command);
							this.Add(command3);
							return;
						}
						command.a(uicommand4);
					}
				}
			}
			IL_2D2:
			base.List.Add(command);
		}

		// Token: 0x06000764 RID: 1892 RVA: 0x000249B0 File Offset: 0x00022BB0
		internal void c(UICommand A_1)
		{
			this.c = false;
			base.List.Add(A_1);
			this.c = true;
		}

		// Token: 0x06000765 RID: 1893 RVA: 0x000249CD File Offset: 0x00022BCD
		internal void d(UICommand A_1)
		{
			base.InnerList.Add(A_1);
		}

		// Token: 0x06000766 RID: 1894 RVA: 0x000249DC File Offset: 0x00022BDC
		private void a(UICommand A_1, int A_2)
		{
			if (!this.a.IsInitializing)
			{
				if (this.a is UICommandManager)
				{
					if (!((UICommandManager)this.a).b(A_1, A_1.Key))
					{
						throw new ArgumentException(string.Format(global::a.a("ᒪᒉᒬᓘᓖᓖᓊᓗᓍᒉᓠᓒᓝᓑᒉᓔᓎᓢᒉᒐᓤᒙᓦᒐᒉᓊᓕᓛᓎᓊᓍᓢᒉᓎᓡᓒᓜᓝᒗ"), A_1.Key));
					}
					if (A_1.BaseCommand != null)
					{
						throw new InvalidOperationException(global::a.a("ᒪᒉᓌᓘᓖᓖᓊᓗᓍᒉᓠᓒᓝᓑᒉᓊᒉᒫᓊᓜᓎᒬᓘᓖᓖᓊᓗᓍᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓊᓍᓍᓎᓍᒉᓝᓘᒉᓝᓑᓎᒉᒾᒲᒬᓘᓖᓖᓊᓗᓍᒶᓊᓗᓊᓐᓎᓛ"));
					}
					using (IEnumerator enumerator = A_1.Commands.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							object obj = enumerator.Current;
							UICommand uicommand = (UICommand)obj;
							if (A_1.BaseCommand == null)
							{
								if (A_1.CommandType == CommandType.Separator)
								{
									A_1.a(this.a.GetCommandManager().w());
								}
							}
							else if (uicommand.BaseCommand.CommandManager == null)
							{
								this.Add(uicommand.BaseCommand);
							}
						}
						return;
					}
				}
				if (A_1.BaseCommand != null)
				{
					if (A_1.BaseCommand.CommandManager == null && this.a.GetCommandManager() != null)
					{
						this.a.GetCommandManager().Commands.Add(A_1.BaseCommand);
						return;
					}
				}
				else if (A_1.CommandType == CommandType.Separator)
				{
					if (this.a.GetCommandManager() != null)
					{
						A_1.a(this.a.GetCommandManager().w());
						return;
					}
				}
				else if (this.a.GetCommandManager() != null && A_1.Key.Length > 0)
				{
					UICommand uicommand2 = this.a.GetCommandManager().Commands.b(A_1.Key);
					if (uicommand2 != null && A_1 != uicommand2)
					{
						A_1.a(uicommand2);
						return;
					}
					UICommand command = new UICommand(A_1);
					this.Insert(A_2, command);
					return;
				}
				else
				{
					UICommand command2 = new UICommand(A_1);
					this.Insert(A_2, command2);
				}
			}
		}

		// Token: 0x06000767 RID: 1895 RVA: 0x00024BC0 File Offset: 0x00022DC0
		internal void f()
		{
			foreach (object obj in base.List)
			{
				UICommand uicommand = (UICommand)obj;
				uicommand.Click -= this.c;
				uicommand.ControlValueChanged -= this.i;
				uicommand.MouseHover -= this.a;
				uicommand.MouseLeave -= this.b;
				uicommand.Popup -= this.d;
				uicommand.CloseUp -= this.e;
				uicommand.Closing -= this.a;
				uicommand.h(new CommandEventHandler(this.c));
				uicommand.j(new CommandEventHandler(this.g));
				uicommand.l(new CommandEventHandler(this.f));
				uicommand.f(new CommandEventHandler(this.i));
				uicommand.b(new CommandEventHandler(this.a));
				uicommand.d(new CommandEventHandler(this.b));
				uicommand.p(new CommandEventHandler(this.d));
				uicommand.n(new CommandEventHandler(this.e));
				uicommand.b(new CommandClosingEventHandler(this.a));
				uicommand.b(new EventHandler(this.a));
				uicommand.d(new JNSCJ(this.a));
				uicommand.b(new JNSCJ(this.b));
				uicommand.b(new EventHandler(this.a));
				uicommand.r(new CommandEventHandler(this.h));
				uicommand.t(new CommandEventHandler(this.g));
				uicommand.v(new CommandEventHandler(this.f));
			}
		}

		// Token: 0x06000768 RID: 1896 RVA: 0x00024DC4 File Offset: 0x00022FC4
		internal void g()
		{
			foreach (object obj in base.List)
			{
				UICommand uicommand = (UICommand)obj;
				uicommand.Click -= this.c;
				uicommand.ControlValueChanged -= this.i;
				uicommand.MouseHover -= this.a;
				uicommand.MouseLeave -= this.b;
				uicommand.Popup -= this.d;
				uicommand.CloseUp -= this.e;
				uicommand.Closing -= this.a;
				uicommand.h(new CommandEventHandler(this.c));
				uicommand.j(new CommandEventHandler(this.g));
				uicommand.l(new CommandEventHandler(this.f));
				uicommand.f(new CommandEventHandler(this.i));
				uicommand.b(new CommandEventHandler(this.a));
				uicommand.d(new CommandEventHandler(this.b));
				uicommand.p(new CommandEventHandler(this.d));
				uicommand.n(new CommandEventHandler(this.e));
				uicommand.b(new CommandClosingEventHandler(this.a));
				uicommand.b(new EventHandler(this.a));
				uicommand.d(new JNSCJ(this.a));
				uicommand.b(new JNSCJ(this.b));
				uicommand.b(new EventHandler(this.a));
				uicommand.r(new CommandEventHandler(this.h));
				uicommand.t(new CommandEventHandler(this.g));
				uicommand.v(new CommandEventHandler(this.f));
			}
			this.a = null;
			this.a = null;
			base.InnerList.Clear();
		}

		// Token: 0x06000769 RID: 1897 RVA: 0x00024FE0 File Offset: 0x000231E0
		public void Insert(int index, UICommand command)
		{
			if (this.Contains(command))
			{
				throw new InvalidOperationException(global::a.a("ᒽᓑᓎᒉᓒᓝᓎᓖᒉᓒᓜᒉᓊᓕᓛᓎᓊᓍᓢᒉᓒᓗᒉᓝᓑᓎᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗ"));
			}
			if (this.a is UICommand)
			{
				UICommand uicommand = (UICommand)this.a;
				if (uicommand == command.BaseCommand || uicommand == command)
				{
					throw new InvalidOperationException(global::a.a("ᒪᒉᓌᓘᓖᓖᓊᓗᓍᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓌᓑᓒᓕᓍᒉᓘᓏᒉᓒᓝᓜᒉᓋᓊᓜᓎᒉᓌᓘᓖᓖᓊᓗᓍ"));
				}
				if (uicommand != null)
				{
					foreach (object obj in command.Commands)
					{
						UICommand uicommand2 = (UICommand)obj;
						if (uicommand2.BaseCommand == uicommand)
						{
							throw new InvalidOperationException(string.Concat(new string[]
							{
								global::a.a("ᒽᓑᓎᒉᓌᓘᓖᓖᓊᓗᓍᒉᓌᓊᓗᓗᓘᓝᒉᓋᓎᒉᓊᓍᓍᓎᓍᒉᓋᓎᓌᓊᓞᓜᓎᒉᓌᓘᓖᓖᓊᓗᓍᒉᒐ"),
								uicommand.Key,
								global::a.a("ᒐᒉᓒᓜᒉᓊᓕᓛᓎᓊᓍᓢᒉᓊᒉᓌᓑᓒᓕᓍᒉᓘᓏᒉᓌᓘᓖᓖᓊᓗᓍᒉᒐ"),
								command.Key,
								global::a.a("ᒐᒗ")
							}));
						}
					}
				}
			}
			if (command.l() && !(this.a is UIContextMenu))
			{
				this.b(command);
			}
			else if (!this.a.IsInitializing)
			{
				if (this.a is UICommandManager)
				{
					if (!((UICommandManager)this.a).b(command, command.Key))
					{
						throw new ArgumentException(string.Format(global::a.a("ᒪᒉᒬᓘᓖᓖᓊᓗᓍᒉᓠᓒᓝᓑᒉᓔᓎᓢᒉᒐᓤᒙᓦᒐᒉᓊᓕᓛᓎᓊᓍᓢᒉᓎᓡᓒᓜᓝᒗ"), command.Key));
					}
					if (command.BaseCommand != null)
					{
						throw new InvalidOperationException(global::a.a("ᒪᒉᓌᓘᓖᓖᓊᓗᓍᒉᓠᓒᓝᓑᒉᓊᒉᒫᓊᓜᓎᒬᓘᓖᓖᓊᓗᓍᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓊᓍᓍᓎᓍᒉᓝᓘᒉᓝᓑᓎᒉᒾᒲᒬᓘᓖᓖᓊᓗᓍᒶᓊᓗᓊᓐᓎᓛ"));
					}
					using (IEnumerator enumerator2 = command.Commands.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							object obj2 = enumerator2.Current;
							UICommand uicommand3 = (UICommand)obj2;
							if (command.BaseCommand == null)
							{
								if (command.CommandType == CommandType.Separator)
								{
									command.a(this.a.GetCommandManager().w());
								}
							}
							else if (uicommand3.BaseCommand.CommandManager == null)
							{
								this.Add(uicommand3.BaseCommand);
							}
						}
						goto IL_2D7;
					}
				}
				if (command.BaseCommand != null)
				{
					if (command.BaseCommand.CommandManager == null && this.a.GetCommandManager() != null)
					{
						this.a.GetCommandManager().Commands.Add(command.BaseCommand);
					}
				}
				else if (this.a.GetCommandManager() != null)
				{
					if (command.CommandType == CommandType.Separator)
					{
						command.a(this.a.GetCommandManager().w());
					}
					else
					{
						if (command.Key.Length <= 0)
						{
							UICommand command2 = new UICommand(command);
							this.Insert(index, command2);
							return;
						}
						UICommand uicommand4 = this.a.GetCommandManager().Commands.b(command.Key);
						if (uicommand4 == null || uicommand4 == command)
						{
							UICommand command3 = new UICommand(command);
							this.Insert(index, command3);
							return;
						}
						command.a(uicommand4);
					}
				}
			}
			IL_2D7:
			if (index > base.List.Count)
			{
				index = base.List.Count;
			}
			base.List.Insert(index, command);
		}

		// Token: 0x0600076A RID: 1898 RVA: 0x00025308 File Offset: 0x00023508
		internal void a(UICommand A_1, UICommand A_2)
		{
			this.f(A_1);
			int index = base.List.IndexOf(A_1);
			base.List[index] = A_2;
			this.e(A_2);
		}

		// Token: 0x0600076B RID: 1899 RVA: 0x0002533D File Offset: 0x0002353D
		public void Remove(UICommand command)
		{
			base.List.Remove(command);
		}

		// Token: 0x0600076C RID: 1900 RVA: 0x0002534B File Offset: 0x0002354B
		public new void RemoveAt(int index)
		{
			this.Remove(this[index]);
		}

		// Token: 0x0600076D RID: 1901 RVA: 0x0002535A File Offset: 0x0002355A
		public bool Contains(UICommand command)
		{
			return base.List.Contains(command);
		}

		// Token: 0x0600076E RID: 1902 RVA: 0x00025368 File Offset: 0x00023568
		public bool Contains(string key)
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			foreach (object obj in this)
			{
				UICommand uicommand = (UICommand)obj;
				if (string.Compare(uicommand.Key, key, true, invariantCulture) == 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x1700014A RID: 330
		public UICommand this[int index]
		{
			get
			{
				return (UICommand)base.List[index];
			}
		}

		// Token: 0x1700014B RID: 331
		public UICommand this[string key]
		{
			get
			{
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				foreach (object obj in base.List)
				{
					UICommand uicommand = (UICommand)obj;
					if (string.Compare(key, uicommand.Key, true, invariantCulture) == 0)
					{
						return uicommand;
					}
				}
				throw new ArgumentOutOfRangeException(global::a.a("ᒽᓑᓎᓛᓎᒉᓒᓜᒉᓗᓘᒉᓘᓋᓓᓎᓌᓝᒉᓠᓒᓝᓑᒉᒐ") + key + global::a.a("ᒐᒉᓔᓎᓢᒉᓒᓗᒉᓝᓑᓎᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒗ"));
			}
		}

		// Token: 0x06000771 RID: 1905 RVA: 0x0002547C File Offset: 0x0002367C
		internal UICommand a(string A_1)
		{
			if (A_1.Length == 0)
			{
				return null;
			}
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			foreach (object obj in base.List)
			{
				UICommand uicommand = (UICommand)obj;
				if (string.Compare(A_1, uicommand.Name, true, invariantCulture) == 0)
				{
					return uicommand;
				}
			}
			return null;
		}

		// Token: 0x06000772 RID: 1906 RVA: 0x000254F8 File Offset: 0x000236F8
		internal UICommand a(UICommand A_1)
		{
			foreach (object obj in base.List)
			{
				UICommand uicommand = (UICommand)obj;
				if (uicommand.Equals(A_1))
				{
					return uicommand;
				}
			}
			return null;
		}

		// Token: 0x06000773 RID: 1907 RVA: 0x0002555C File Offset: 0x0002375C
		internal UICommand b(string A_1)
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			foreach (object obj in base.List)
			{
				UICommand uicommand = (UICommand)obj;
				if (string.Compare(A_1, uicommand.Key, true, invariantCulture) == 0)
				{
					return uicommand;
				}
			}
			return null;
		}

		// Token: 0x06000774 RID: 1908 RVA: 0x000255D0 File Offset: 0x000237D0
		internal UICommand c(string A_1)
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			foreach (object obj in base.List)
			{
				UICommand uicommand = (UICommand)obj;
				if (string.Compare(A_1, uicommand.ab(), true, invariantCulture) == 0)
				{
					return uicommand;
				}
			}
			return null;
		}

		// Token: 0x06000775 RID: 1909 RVA: 0x00025644 File Offset: 0x00023844
		internal UICommand a(object A_1)
		{
			foreach (object obj in base.List)
			{
				UICommand uicommand = (UICommand)obj;
				if (A_1 == uicommand.Tag)
				{
					return uicommand;
				}
			}
			return null;
		}

		// Token: 0x06000776 RID: 1910 RVA: 0x000256A8 File Offset: 0x000238A8
		protected override void OnInsertComplete(int index, object value)
		{
			UICommand uicommand = (UICommand)value;
			if (this.a is UICommandManager)
			{
				uicommand.a = (UICommandManager)this.a;
			}
			this.e(uicommand);
			UICommand parentCommand = null;
			if (this.a is UICommand)
			{
				parentCommand = (this.a as UICommand);
			}
			JNSCI e = new JNSCI(uicommand, parentCommand);
			this.a.OnCommandAdded(e);
			if (uicommand.Container == null && this.a.OwnerSite != null && this.a.OwnerSite.Container != null)
			{
				string text = this.a(uicommand);
				UICommandManager commandManager = this.a.GetCommandManager();
				if (commandManager == null || commandManager.J())
				{
					if (text.Length > 0)
					{
						this.a.OwnerSite.Container.Add(uicommand, text);
					}
					else
					{
						this.a.OwnerSite.Container.Add(uicommand);
					}
				}
			}
			if (uicommand.Site != null && uicommand.Site.Name != null && uicommand.Site.Name.Length > 0)
			{
				uicommand.Name = uicommand.Site.Name;
			}
			this.j();
			this.a(index, uicommand, false);
		}

		// Token: 0x06000777 RID: 1911 RVA: 0x000257DC File Offset: 0x000239DC
		private string a(UICommand A_1)
		{
			string text = A_1.Key;
			if (text.Length == 0)
			{
				if (A_1.ag())
				{
					text = global::a.a("ᒼᓎᓙᓊᓛᓊᓝᓘᓛ");
				}
				else if (A_1.Name.Length > 0)
				{
					text = A_1.Name;
				}
				else
				{
					text = global::a.a("ᒬᓘᓖᓖᓊᓗᓍ");
				}
			}
			string text2 = text;
			INameCreationService nameCreationService = (INameCreationService)this.a.OwnerSite.GetService(typeof(INameCreationService));
			if (nameCreationService == null)
			{
				return global::a.a("");
			}
			if (char.IsNumber(text, 0))
			{
				return nameCreationService.CreateName(this.a.OwnerSite.Container, typeof(UICommand));
			}
			for (int i = 0; i < text.Length; i++)
			{
				char c = text[i];
				if (!char.IsLetterOrDigit(text, i))
				{
					string text3 = text.Substring(i, 1);
					if (text3 != global::a.a("ᓈ"))
					{
						return nameCreationService.CreateName(this.a.OwnerSite.Container, typeof(UICommand));
					}
				}
			}
			if (text.IndexOf(global::a.a("ᒉ"), 0, text.Length) != -1)
			{
				return nameCreationService.CreateName(this.a.OwnerSite.Container, typeof(UICommand));
			}
			if (text.IndexOf(global::a.a("ᒏ"), 0, text.Length) != -1)
			{
				return nameCreationService.CreateName(this.a.OwnerSite.Container, typeof(UICommand));
			}
			if (text.IndexOf(global::a.a("ᒗ"), 0, text.Length) != -1)
			{
				return nameCreationService.CreateName(this.a.OwnerSite.Container, typeof(UICommand));
			}
			int num = 1;
			if (!(this.a is UICommandManager))
			{
				text2 += global::a.a("ᒚ");
			}
			try
			{
				while (!nameCreationService.IsValidName(text2))
				{
					num++;
					text2 = text + num.ToString();
				}
				goto IL_202;
			}
			catch
			{
				goto IL_202;
			}
			IL_1EE:
			num++;
			text2 = text + num.ToString();
			IL_202:
			if (this.a.GetCommandManager().a(A_1, text2))
			{
				return text2;
			}
			goto IL_1EE;
		}

		// Token: 0x06000778 RID: 1912 RVA: 0x00025A20 File Offset: 0x00023C20
		internal bool a(UICommand A_1, string A_2, bool A_3)
		{
			foreach (object obj in this)
			{
				UICommand uicommand = (UICommand)obj;
				if (A_1 != uicommand)
				{
					if (string.Compare(uicommand.Name, A_2, true) == 0)
					{
						return false;
					}
					if (A_3 && !uicommand.Commands.a(A_1, A_2, false))
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x06000779 RID: 1913 RVA: 0x00025AA0 File Offset: 0x00023CA0
		internal void h()
		{
			foreach (object obj in base.List)
			{
				UICommand uicommand = (UICommand)obj;
				uicommand.r(new CommandEventHandler(this.h));
				if (uicommand.Container != null)
				{
					uicommand.Container.Remove(uicommand);
				}
			}
		}

		// Token: 0x0600077A RID: 1914 RVA: 0x00025B18 File Offset: 0x00023D18
		internal void i()
		{
			foreach (object obj in base.List)
			{
				UICommand uicommand = (UICommand)obj;
				uicommand.q(new CommandEventHandler(this.h));
			}
		}

		// Token: 0x0600077B RID: 1915 RVA: 0x00025B7C File Offset: 0x00023D7C
		private void e(UICommand A_1)
		{
			A_1.Click += this.c;
			A_1.ControlValueChanged += this.i;
			A_1.MouseHover += this.a;
			A_1.MouseLeave += this.b;
			A_1.Popup += this.d;
			A_1.CloseUp += this.e;
			A_1.Closing += this.a;
			A_1.a(new EventHandler(this.a));
			if (!A_1.l())
			{
				A_1.q(new CommandEventHandler(this.h));
			}
			if (!(this.a is UICommandManager))
			{
				A_1.g(new CommandEventHandler(this.c));
				A_1.a(new CommandEventHandler(this.a));
				A_1.c(new CommandEventHandler(this.b));
				A_1.o(new CommandEventHandler(this.d));
				A_1.m(new CommandEventHandler(this.e));
				A_1.b(new CommandClosingEventHandler(this.a));
				A_1.e(new CommandEventHandler(this.i));
				A_1.s(new CommandEventHandler(this.g));
				A_1.u(new CommandEventHandler(this.f));
				A_1.i(new CommandEventHandler(this.g));
				A_1.k(new CommandEventHandler(this.f));
			}
			A_1.c(new JNSCJ(this.a));
			A_1.a(new JNSCJ(this.b));
		}

		// Token: 0x0600077C RID: 1916 RVA: 0x00025D30 File Offset: 0x00023F30
		private void f(UICommand A_1)
		{
			A_1.Click -= this.c;
			A_1.ControlValueChanged -= this.i;
			A_1.MouseHover -= this.a;
			A_1.MouseLeave -= this.b;
			A_1.Popup -= this.d;
			A_1.CloseUp -= this.e;
			A_1.Closing -= this.a;
			A_1.h(new CommandEventHandler(this.c));
			A_1.j(new CommandEventHandler(this.g));
			A_1.l(new CommandEventHandler(this.f));
			A_1.f(new CommandEventHandler(this.i));
			A_1.b(new CommandEventHandler(this.a));
			A_1.d(new CommandEventHandler(this.b));
			A_1.p(new CommandEventHandler(this.d));
			A_1.n(new CommandEventHandler(this.e));
			A_1.b(new CommandClosingEventHandler(this.a));
			A_1.b(new EventHandler(this.a));
			A_1.d(new JNSCJ(this.a));
			A_1.b(new JNSCJ(this.b));
			A_1.r(new CommandEventHandler(this.h));
			A_1.t(new CommandEventHandler(this.g));
			A_1.v(new CommandEventHandler(this.f));
		}

		// Token: 0x0600077D RID: 1917 RVA: 0x00025ECC File Offset: 0x000240CC
		protected override void OnRemoveComplete(int index, object value)
		{
			UICommand uicommand = (UICommand)value;
			if (uicommand.BaseCommand == null && uicommand.a != null)
			{
				uicommand.Dispose();
				return;
			}
			if (this.a is UICommandManager)
			{
				uicommand.a = null;
			}
			this.f(uicommand);
			UICommand parentCommand = null;
			if (this.a is UICommand)
			{
				parentCommand = (this.a as UICommand);
			}
			JNSCI e = new JNSCI(uicommand, parentCommand);
			this.a.OnCommandRemoved(e);
			if (uicommand.Container != null)
			{
				uicommand.Container.Remove(uicommand);
			}
			this.j();
			this.a(index, uicommand, true);
		}

		// Token: 0x0600077E RID: 1918 RVA: 0x00025F64 File Offset: 0x00024164
		private void a(int A_1, UICommand A_2, bool A_3)
		{
			if (this.c)
			{
				foreach (object obj in base.List)
				{
					UICommand uicommand = (UICommand)obj;
					if (uicommand.h() != -1)
					{
						if (A_3)
						{
							if (uicommand.h() >= A_1 && A_2 != uicommand)
							{
								UICommand uicommand2 = uicommand;
								uicommand2.a(uicommand2.h() - 1);
							}
						}
						else if (uicommand.h() >= A_1 && A_2 != uicommand)
						{
							UICommand uicommand3 = uicommand;
							uicommand3.a(uicommand3.h() + 1);
						}
					}
				}
				if (this.b)
				{
					A_2.a(A_1);
				}
			}
		}

		// Token: 0x0600077F RID: 1919 RVA: 0x00026014 File Offset: 0x00024214
		internal void j()
		{
			for (int i = 0; i < base.Count; i++)
			{
				((UICommand)base.List[i]).c(i);
			}
		}

		// Token: 0x06000780 RID: 1920 RVA: 0x00026049 File Offset: 0x00024249
		private void a(object A_1, CommandEventArgs A_2)
		{
			this.a.OnCommandHover(A_2);
		}

		// Token: 0x06000781 RID: 1921 RVA: 0x00026057 File Offset: 0x00024257
		private void b(object A_1, CommandEventArgs A_2)
		{
			this.a.OnCommandMouseLeave(A_2);
		}

		// Token: 0x06000782 RID: 1922 RVA: 0x00026065 File Offset: 0x00024265
		private void c(object A_1, CommandEventArgs A_2)
		{
			if (this.a != null)
			{
				this.a.OnCommandClicked(A_2);
			}
		}

		// Token: 0x06000783 RID: 1923 RVA: 0x0002607B File Offset: 0x0002427B
		private void d(object A_1, CommandEventArgs A_2)
		{
			this.a.OnCommandPopUp(A_2);
		}

		// Token: 0x06000784 RID: 1924 RVA: 0x00026089 File Offset: 0x00024289
		private void e(object A_1, CommandEventArgs A_2)
		{
			this.a.OnCommandCloseUp(A_2);
		}

		// Token: 0x06000785 RID: 1925 RVA: 0x00026097 File Offset: 0x00024297
		private void a(object A_1, CommandClosingEventArgs A_2)
		{
			this.a.OnCommandClosing(A_2);
		}

		// Token: 0x06000786 RID: 1926 RVA: 0x000260A5 File Offset: 0x000242A5
		private void a(object A_1, EventArgs A_2)
		{
			this.a.OnInvalidateCommand();
		}

		// Token: 0x06000787 RID: 1927 RVA: 0x000260B2 File Offset: 0x000242B2
		private void f(object A_1, CommandEventArgs A_2)
		{
			this.a.OnCommandCollapsed(A_2);
		}

		// Token: 0x06000788 RID: 1928 RVA: 0x000260C0 File Offset: 0x000242C0
		private void g(object A_1, CommandEventArgs A_2)
		{
			this.a.OnCommandExpanded(A_2);
		}

		// Token: 0x06000789 RID: 1929 RVA: 0x000260CE File Offset: 0x000242CE
		private void h(object A_1, CommandEventArgs A_2)
		{
			if (this.Contains(A_2.Command))
			{
				this.c = false;
				base.List.Remove(A_2.Command);
				this.c = true;
			}
		}

		// Token: 0x0600078A RID: 1930 RVA: 0x000260FD File Offset: 0x000242FD
		private void i(object A_1, CommandEventArgs A_2)
		{
			this.a.OnCommandControlValueChanged(A_2);
		}

		// Token: 0x0600078B RID: 1931 RVA: 0x0002610B File Offset: 0x0002430B
		private void a(object A_1, JNSCI A_2)
		{
			if (this.a != null)
			{
				this.a.OnCommandAdded(A_2);
			}
		}

		// Token: 0x0600078C RID: 1932 RVA: 0x00026121 File Offset: 0x00024321
		private void b(object A_1, JNSCI A_2)
		{
			if (this.a != null)
			{
				this.a.OnCommandRemoved(A_2);
			}
		}

		// Token: 0x0600078D RID: 1933 RVA: 0x00026138 File Offset: 0x00024338
		public UICommand[] GetCommandsByCategory(UICommandCategory category)
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			ArrayList arrayList = new ArrayList();
			string categoryName = category.CategoryName;
			foreach (object obj in this)
			{
				UICommand uicommand = (UICommand)obj;
				if (category != null)
				{
					if (string.Compare(uicommand.CategoryName, category.CategoryName, true, invariantCulture) == 0)
					{
						arrayList.Add(uicommand);
					}
				}
				else
				{
					arrayList.Add(uicommand);
				}
			}
			UICommand[] array = new UICommand[arrayList.Count];
			arrayList.CopyTo(array, 0);
			return array;
		}

		// Token: 0x0600078E RID: 1934 RVA: 0x000261E0 File Offset: 0x000243E0
		internal void a(int A_1)
		{
			if (A_1 > 0)
			{
				UICommand value = (UICommand)base.List[A_1];
				int index = A_1 - 1;
				base.List[A_1] = base.List[index];
				base.List[index] = value;
			}
		}

		// Token: 0x0600078F RID: 1935 RVA: 0x0002622C File Offset: 0x0002442C
		internal void b(int A_1)
		{
			if (A_1 >= 0 && A_1 < base.List.Count - 1)
			{
				UICommand value = (UICommand)base.List[A_1];
				int index = A_1 + 1;
				base.List[A_1] = base.List[index];
				base.List[index] = value;
			}
		}

		// Token: 0x04000202 RID: 514
		private bool a;

		// Token: 0x04000203 RID: 515
		internal bool b;

		// Token: 0x04000204 RID: 516
		internal UICommandCollection a;

		// Token: 0x04000205 RID: 517
		private bool c = true;

		// Token: 0x04000206 RID: 518
		internal UICommandCollection b;

		// Token: 0x04000207 RID: 519
		internal JNSA a;
	}
}
