using System;
using System.Collections;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.ButtonBar
{
	// Token: 0x0200000C RID: 12
	public class ButtonBarGroupCollection : CollectionBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000289 RID: 649 RVA: 0x000141F8 File Offset: 0x000123F8
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x0600028A RID: 650 RVA: 0x000141FB File Offset: 0x000123FB
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600028B RID: 651 RVA: 0x00014200 File Offset: 0x00012400
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			base.Clear();
			int num = 0;
			PropertyValue propertyValue = info[global::a.a("ᒰᓛᓘᓞᓙ") + num];
			while (propertyValue != null)
			{
				ButtonBarGroup buttonBarGroup = new ButtonBarGroup();
				base.InnerList.Add(buttonBarGroup);
				buttonBarGroup.a = this;
				buttonBarGroup.a = num;
				num++;
				propertyValue.DeserializeObject(buttonBarGroup);
				propertyValue = info[global::a.a("ᒰᓛᓘᓞᓙ") + num];
				if (buttonBarGroup.Selected)
				{
					this.a.d = buttonBarGroup;
				}
			}
		}

		// Token: 0x0600028C RID: 652 RVA: 0x00014294 File Offset: 0x00012494
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			int num = 0;
			foreach (object obj in this)
			{
				ButtonBarGroup value = (ButtonBarGroup)obj;
				info.AddValue(global::a.a("ᒰᓛᓘᓞᓙ") + num, value);
				num++;
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x0600028D RID: 653 RVA: 0x00014304 File Offset: 0x00012504
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒰᓛᓘᓞᓙ");
			}
		}

		// Token: 0x0600028E RID: 654 RVA: 0x00014310 File Offset: 0x00012510
		internal ButtonBarGroupCollection(ButtonBar buttonBar)
		{
			if (buttonBar == null)
			{
				throw new ArgumentNullException();
			}
			this.a = buttonBar;
		}

		// Token: 0x0600028F RID: 655 RVA: 0x0001432F File Offset: 0x0001252F
		public bool Contains(ButtonBarGroup group)
		{
			return base.InnerList.Contains(group);
		}

		// Token: 0x06000290 RID: 656 RVA: 0x0001433D File Offset: 0x0001253D
		internal ButtonBar a()
		{
			return this.a;
		}

		// Token: 0x06000291 RID: 657 RVA: 0x00014345 File Offset: 0x00012545
		internal void a(ButtonBar A_1)
		{
			this.a = A_1;
			if (this.a != null)
			{
				this.a();
				if (base.Count > 0)
				{
					this.a.SelectedGroup = this[0];
					return;
				}
				this.a.SelectedGroup = null;
			}
		}

		// Token: 0x06000292 RID: 658 RVA: 0x00014384 File Offset: 0x00012584
		public void Insert(int index, ButtonBarGroup group)
		{
			if (group.a != null)
			{
				throw new InvalidOperationException();
			}
			for (int i = index; i < base.Count; i++)
			{
				this[i].a++;
			}
			group.a = index;
			base.InnerList.Insert(index, group);
			group.a = this;
			this.a();
		}

		// Token: 0x06000293 RID: 659 RVA: 0x000143E5 File Offset: 0x000125E5
		internal void a(ButtonBarGroup A_1)
		{
			if (this.a != null)
			{
				this.a.f(A_1);
			}
		}

		// Token: 0x06000294 RID: 660 RVA: 0x000143FB File Offset: 0x000125FB
		internal void a()
		{
			if (this.a != null)
			{
				this.a.a(true);
			}
		}

		// Token: 0x06000295 RID: 661 RVA: 0x00014411 File Offset: 0x00012611
		internal void b()
		{
			if (this.a != null)
			{
				this.a.y();
			}
		}

		// Token: 0x06000296 RID: 662 RVA: 0x00014426 File Offset: 0x00012626
		internal void c()
		{
			if (this.a != null)
			{
				this.a.z();
			}
		}

		// Token: 0x06000297 RID: 663 RVA: 0x0001443C File Offset: 0x0001263C
		public void AddRange(ButtonBarGroup[] groups)
		{
			foreach (ButtonBarGroup buttonBarGroup in groups)
			{
				buttonBarGroup.a = base.Count;
				buttonBarGroup.a = this;
				base.InnerList.Add(buttonBarGroup);
			}
			if (this.a.SelectedGroup == null && base.Count > 0)
			{
				this.a.SelectedGroup = this[0];
			}
			this.a();
		}

		// Token: 0x06000298 RID: 664 RVA: 0x000144AC File Offset: 0x000126AC
		public void Add(ButtonBarGroup group)
		{
			if (group.a != null)
			{
				throw new InvalidOperationException();
			}
			group.a = base.Count;
			group.a = this;
			base.InnerList.Add(group);
			if (this.a.SelectedGroup == null)
			{
				this.a.SelectedGroup = group;
			}
			this.a();
		}

		// Token: 0x06000299 RID: 665 RVA: 0x00014508 File Offset: 0x00012708
		public void Add(string text)
		{
			ButtonBarGroup group = new ButtonBarGroup(text);
			this.Add(group);
		}

		// Token: 0x0600029A RID: 666 RVA: 0x00014524 File Offset: 0x00012724
		public void Remove(ButtonBarGroup group)
		{
			if (base.InnerList.Contains(group))
			{
				for (int i = group.a + 1; i < base.Count; i++)
				{
					this[i].a--;
				}
				base.InnerList.Remove(group);
				if (this.a)
				{
					group.Container = false;
				}
				group.a = null;
				if (group.Selected)
				{
					if (base.Count == 0)
					{
						this.a.SelectedGroup = null;
					}
					else
					{
						this.a.SelectedGroup = (ButtonBarGroup)base.InnerList[0];
					}
				}
				this.a();
			}
		}

		// Token: 0x1700009F RID: 159
		public ButtonBarGroup this[string key]
		{
			get
			{
				foreach (object obj in this)
				{
					ButtonBarGroup buttonBarGroup = (ButtonBarGroup)obj;
					if (string.Compare(buttonBarGroup.Key, key, true) == 0)
					{
						return buttonBarGroup;
					}
				}
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x0600029C RID: 668 RVA: 0x00014638 File Offset: 0x00012838
		internal void a(int A_1, ButtonBarGroup A_2)
		{
			if (!base.InnerList.Contains(A_2))
			{
				throw new InvalidOperationException();
			}
			int index = A_2.a;
			ButtonBarGroup buttonBarGroup = (ButtonBarGroup)base.InnerList[A_1];
			base.InnerList.RemoveAt(A_1);
			base.InnerList.Insert(A_1, A_2);
			A_2.a = A_1;
			base.InnerList.RemoveAt(index);
			base.InnerList.Insert(index, buttonBarGroup);
			buttonBarGroup.a = index;
			this.a();
		}

		// Token: 0x0600029D RID: 669 RVA: 0x000146B8 File Offset: 0x000128B8
		protected override void OnClear()
		{
			foreach (object obj in this)
			{
				ButtonBarGroup buttonBarGroup = (ButtonBarGroup)obj;
				if (this.a)
				{
					buttonBarGroup.Container = false;
				}
				buttonBarGroup.a = null;
			}
		}

		// Token: 0x0600029E RID: 670 RVA: 0x0001471C File Offset: 0x0001291C
		internal void d()
		{
			this.a = false;
			base.List.Clear();
			this.a = true;
		}

		// Token: 0x0600029F RID: 671 RVA: 0x00014737 File Offset: 0x00012937
		protected override void OnClearComplete()
		{
			this.a.SelectedGroup = null;
			this.a();
		}

		// Token: 0x170000A0 RID: 160
		public ButtonBarGroup this[int index]
		{
			get
			{
				return (ButtonBarGroup)base.InnerList[index];
			}
		}

		// Token: 0x040000F4 RID: 244
		private ButtonBar a;

		// Token: 0x040000F5 RID: 245
		internal bool a = true;
	}
}
