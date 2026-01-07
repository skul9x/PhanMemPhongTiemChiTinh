using System;
using System.Collections;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.ExplorerBar
{
	// Token: 0x02000013 RID: 19
	[Serializable]
	public class ExplorerBarGroupCollection : CollectionBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x17000085 RID: 133
		// (get) Token: 0x0600029F RID: 671 RVA: 0x00012DA0 File Offset: 0x00010FA0
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060002A0 RID: 672 RVA: 0x00012DA3 File Offset: 0x00010FA3
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060002A1 RID: 673 RVA: 0x00012DA6 File Offset: 0x00010FA6
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒰᓛᓘᓞᓙ");
			}
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x00012DB4 File Offset: 0x00010FB4
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			base.Clear();
			int num = 0;
			for (PropertyValue propertyValue = info[global::a.a("ᒰᓛᓘᓞᓙ") + num]; propertyValue != null; propertyValue = info[global::a.a("ᒰᓛᓘᓞᓙ") + num])
			{
				ExplorerBarGroup explorerBarGroup = new ExplorerBarGroup();
				base.InnerList.Add(explorerBarGroup);
				explorerBarGroup.a = this;
				explorerBarGroup.d = num;
				num++;
				propertyValue.DeserializeObject(explorerBarGroup);
			}
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x00012E34 File Offset: 0x00011034
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			int num = 0;
			foreach (object obj in this)
			{
				ExplorerBarGroup value = (ExplorerBarGroup)obj;
				info.AddValue(global::a.a("ᒰᓛᓘᓞᓙ") + num, value);
				num++;
			}
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x00012EA4 File Offset: 0x000110A4
		internal ExplorerBarGroupCollection(ExplorerBar ExplorerBar)
		{
			if (ExplorerBar == null)
			{
				throw new ArgumentNullException();
			}
			this.b(ExplorerBar);
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x00012EC3 File Offset: 0x000110C3
		public bool Contains(ExplorerBarGroup group)
		{
			return base.InnerList.Contains(group);
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x00012ED1 File Offset: 0x000110D1
		internal ExplorerBar a()
		{
			return this.a;
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x00012ED9 File Offset: 0x000110D9
		internal void b(ExplorerBar A_1)
		{
			this.a = A_1;
			if (this.a != null)
			{
				this.e();
			}
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x00012EF0 File Offset: 0x000110F0
		internal void c(ExplorerBarGroup A_1)
		{
			if (this.a != null)
			{
				this.a.c(A_1);
			}
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x00012F08 File Offset: 0x00011108
		public void Insert(int index, ExplorerBarGroup group)
		{
			if (group.a != null)
			{
				throw new InvalidOperationException();
			}
			for (int i = index; i < base.Count; i++)
			{
				this[i].d++;
			}
			group.d = index;
			base.InnerList.Insert(index, group);
			group.a = this;
			this.e();
		}

		// Token: 0x060002AA RID: 682 RVA: 0x00012F69 File Offset: 0x00011169
		internal void d(ExplorerBarGroup A_1)
		{
			if (this.a() != null)
			{
				this.a().j(A_1);
			}
		}

		// Token: 0x060002AB RID: 683 RVA: 0x00012F7F File Offset: 0x0001117F
		internal void e()
		{
			if (this.a() != null)
			{
				this.a().m();
			}
		}

		// Token: 0x060002AC RID: 684 RVA: 0x00012F94 File Offset: 0x00011194
		internal void f()
		{
			if (this.a() != null)
			{
				this.a().Invalidate(true);
			}
		}

		// Token: 0x060002AD RID: 685 RVA: 0x00012FAC File Offset: 0x000111AC
		public void AddRange(ExplorerBarGroup[] groups)
		{
			foreach (ExplorerBarGroup group in groups)
			{
				this.Add(group);
			}
			this.e();
		}

		// Token: 0x060002AE RID: 686 RVA: 0x00012FD8 File Offset: 0x000111D8
		public void Add(ExplorerBarGroup group)
		{
			if (group.a != null)
			{
				throw new InvalidOperationException();
			}
			group.d = base.Count;
			group.a = this;
			base.InnerList.Add(group);
			if (group.Container)
			{
				this.c(group);
			}
			this.e();
		}

		// Token: 0x060002AF RID: 687 RVA: 0x00013028 File Offset: 0x00011228
		public void Add(string text)
		{
			ExplorerBarGroup group = new ExplorerBarGroup(text);
			this.Add(group);
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x00013044 File Offset: 0x00011244
		public void Remove(ExplorerBarGroup group)
		{
			if (base.InnerList.Contains(group))
			{
				for (int i = group.d + 1; i < base.Count; i++)
				{
					this[i].d--;
				}
				base.InnerList.Remove(group);
				if (this.b)
				{
					group.Container = false;
				}
				group.a = null;
				this.e();
			}
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x000130B4 File Offset: 0x000112B4
		public new void RemoveAt(int index)
		{
			ExplorerBarGroup group = this[index];
			this.Remove(group);
		}

		// Token: 0x17000088 RID: 136
		public ExplorerBarGroup this[int index]
		{
			get
			{
				return (ExplorerBarGroup)base.InnerList[index];
			}
		}

		// Token: 0x17000089 RID: 137
		public ExplorerBarGroup this[string key]
		{
			get
			{
				foreach (object obj in this)
				{
					ExplorerBarGroup explorerBarGroup = (ExplorerBarGroup)obj;
					if (string.Compare(explorerBarGroup.Key, key, true) == 0)
					{
						return explorerBarGroup;
					}
				}
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x0001314C File Offset: 0x0001134C
		public void MoveAt(int index, ExplorerBarGroup group)
		{
			if (!base.InnerList.Contains(group))
			{
				throw new InvalidOperationException();
			}
			int d = group.d;
			ExplorerBarGroup explorerBarGroup = (ExplorerBarGroup)base.InnerList[index];
			base.InnerList.RemoveAt(index);
			base.InnerList.Insert(index, group);
			group.d = index;
			base.InnerList.RemoveAt(d);
			base.InnerList.Insert(d, explorerBarGroup);
			explorerBarGroup.d = d;
			this.e();
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x000131CC File Offset: 0x000113CC
		protected override void OnClear()
		{
			foreach (object obj in this)
			{
				ExplorerBarGroup explorerBarGroup = (ExplorerBarGroup)obj;
				if (this.b)
				{
					explorerBarGroup.Container = false;
				}
				explorerBarGroup.a = null;
			}
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x00013230 File Offset: 0x00011430
		internal void g()
		{
			this.b = false;
			base.List.Clear();
			this.b = true;
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x0001324B File Offset: 0x0001144B
		protected override void OnClearComplete()
		{
			this.e();
		}

		// Token: 0x0400010F RID: 271
		private ExplorerBar a;

		// Token: 0x04000110 RID: 272
		private bool b = true;
	}
}
