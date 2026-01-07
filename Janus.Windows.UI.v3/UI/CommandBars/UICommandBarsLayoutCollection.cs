using System;
using System.Collections;
using System.Globalization;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.UI.CommandBars
{
	// Token: 0x020000A4 RID: 164
	public class UICommandBarsLayoutCollection : CollectionBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x0600122F RID: 4655 RVA: 0x0006DAF0 File Offset: 0x0006BCF0
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x06001230 RID: 4656 RVA: 0x0006DAF3 File Offset: 0x0006BCF3
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x06001231 RID: 4657 RVA: 0x0006DAF6 File Offset: 0x0006BCF6
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒵᓊᓢᓘᓞᓝ");
			}
		}

		// Token: 0x06001232 RID: 4658 RVA: 0x0006DB04 File Offset: 0x0006BD04
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			base.Clear();
			int num = 0;
			for (PropertyValue propertyValue = info[global::a.a("ᒵᓊᓢᓘᓞᓝ") + num]; propertyValue != null; propertyValue = info[global::a.a("ᒵᓊᓢᓘᓞᓝ") + num])
			{
				UICommandBarsLayout uicommandBarsLayout = new UICommandBarsLayout();
				propertyValue.DeserializeObject(uicommandBarsLayout);
				this.Add(uicommandBarsLayout);
				num++;
			}
			foreach (object obj in this)
			{
				UICommandBarsLayout uicommandBarsLayout2 = (UICommandBarsLayout)obj;
				if (uicommandBarsLayout2.a && this.CommandManager != null)
				{
					this.CommandManager.CurrentLayout = uicommandBarsLayout2;
				}
			}
		}

		// Token: 0x06001233 RID: 4659 RVA: 0x0006DBD4 File Offset: 0x0006BDD4
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			int num = 0;
			foreach (object obj in this)
			{
				UICommandBarsLayout value = (UICommandBarsLayout)obj;
				info.AddValue(global::a.a("ᒵᓊᓢᓘᓞᓝ") + num, value);
				num++;
			}
		}

		// Token: 0x06001234 RID: 4660 RVA: 0x0006DC44 File Offset: 0x0006BE44
		internal UICommandBarsLayoutCollection(UICommandManager manager)
		{
			this.a = manager;
		}

		// Token: 0x06001235 RID: 4661 RVA: 0x0006DC53 File Offset: 0x0006BE53
		internal UICommandBarsLayoutCollection(UICommandBarsLayout parentLayout)
		{
			this.a = parentLayout;
		}

		// Token: 0x06001236 RID: 4662 RVA: 0x0006DC62 File Offset: 0x0006BE62
		internal UICommandBarsLayout a()
		{
			return this.a;
		}

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x06001237 RID: 4663 RVA: 0x0006DC6A File Offset: 0x0006BE6A
		public UICommandManager CommandManager
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06001238 RID: 4664 RVA: 0x0006DC72 File Offset: 0x0006BE72
		internal UICommandManager a()
		{
			if (this.a == null)
			{
				return this.a;
			}
			return this.a.b();
		}

		// Token: 0x06001239 RID: 4665 RVA: 0x0006DC8E File Offset: 0x0006BE8E
		public void Add(UICommandBarsLayout layout)
		{
			base.List.Add(layout);
		}

		// Token: 0x0600123A RID: 4666 RVA: 0x0006DCA0 File Offset: 0x0006BEA0
		public void AddRange(UICommandBarsLayout[] layouts)
		{
			foreach (UICommandBarsLayout layout in layouts)
			{
				this.Add(layout);
			}
		}

		// Token: 0x0600123B RID: 4667 RVA: 0x0006DCC8 File Offset: 0x0006BEC8
		protected override void OnInsert(int index, object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException();
			}
			if (value.GetType() != typeof(UICommandBarsLayout))
			{
				throw new InvalidCastException();
			}
			UICommandBarsLayout uicommandBarsLayout = (UICommandBarsLayout)value;
			if (uicommandBarsLayout.a() != null)
			{
				throw new InvalidOperationException();
			}
			if (this.a == null && !uicommandBarsLayout.StandAlone)
			{
				throw new InvalidOperationException(global::a.a("ᒸᓗᓕᓢᒉᓜᓝᓊᓗᓍᓊᓕᓘᓗᓎᒉᓕᓊᓢᓘᓞᓝᓜᒉᓌᓊᓗᒉᓋᓎᒉᓊᓍᓍᓎᓍᒉᓝᓘᒉᓝᓑᓎᒉᓛᓘᓘᓝᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓘᓏᒉᓕᓊᓢᓘᓞᓝᓜᒗ"));
			}
		}

		// Token: 0x0600123C RID: 4668 RVA: 0x0006DD2C File Offset: 0x0006BF2C
		protected override void OnInsertComplete(int index, object value)
		{
			UICommandBarsLayout uicommandBarsLayout = (UICommandBarsLayout)value;
			uicommandBarsLayout.a(this);
			uicommandBarsLayout.a();
		}

		// Token: 0x0600123D RID: 4669 RVA: 0x0006DD4D File Offset: 0x0006BF4D
		public void Remove(UICommandBarsLayout layout)
		{
			base.List.Remove(layout);
		}

		// Token: 0x0600123E RID: 4670 RVA: 0x0006DD5C File Offset: 0x0006BF5C
		protected override void OnRemoveComplete(int index, object value)
		{
			UICommandManager uicommandManager = this.a();
			if (uicommandManager != null && uicommandManager.CurrentLayout == (UICommandBarsLayout)value)
			{
				uicommandManager.CurrentLayout = null;
			}
			((UICommandBarsLayout)value).a(null);
		}

		// Token: 0x0600123F RID: 4671 RVA: 0x0006DD94 File Offset: 0x0006BF94
		protected override void OnClear()
		{
			foreach (object obj in this)
			{
				UICommandBarsLayout uicommandBarsLayout = (UICommandBarsLayout)obj;
				uicommandBarsLayout.a(null);
			}
		}

		// Token: 0x06001240 RID: 4672 RVA: 0x0006DDE8 File Offset: 0x0006BFE8
		public int IndexOf(UICommandBarsLayout layout)
		{
			return base.List.IndexOf(layout);
		}

		// Token: 0x170002F9 RID: 761
		public UICommandBarsLayout this[int index]
		{
			get
			{
				return (UICommandBarsLayout)base.List[index];
			}
		}

		// Token: 0x170002FA RID: 762
		public UICommandBarsLayout this[string key]
		{
			get
			{
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				foreach (object obj in this)
				{
					UICommandBarsLayout uicommandBarsLayout = (UICommandBarsLayout)obj;
					if (string.Compare(uicommandBarsLayout.Key, key, true, invariantCulture) == 0)
					{
						return uicommandBarsLayout;
					}
				}
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x06001243 RID: 4675 RVA: 0x0006DE80 File Offset: 0x0006C080
		public bool Contains(UICommandBarsLayout layout)
		{
			return base.List.Contains(layout);
		}

		// Token: 0x06001244 RID: 4676 RVA: 0x0006DE90 File Offset: 0x0006C090
		public bool Contains(string layoutKey)
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			foreach (object obj in this)
			{
				UICommandBarsLayout uicommandBarsLayout = (UICommandBarsLayout)obj;
				if (string.Compare(uicommandBarsLayout.Key, layoutKey, true, invariantCulture) == 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001245 RID: 4677 RVA: 0x0006DF00 File Offset: 0x0006C100
		internal UICommandBarsLayout b()
		{
			foreach (object obj in this)
			{
				UICommandBarsLayout uicommandBarsLayout = (UICommandBarsLayout)obj;
				UICommandBarsLayout uicommandBarsLayout2 = uicommandBarsLayout.b();
				if (uicommandBarsLayout2 != null)
				{
					return uicommandBarsLayout2;
				}
			}
			return null;
		}

		// Token: 0x0400070F RID: 1807
		private UICommandBarsLayout a;

		// Token: 0x04000710 RID: 1808
		internal UICommandManager a;
	}
}
