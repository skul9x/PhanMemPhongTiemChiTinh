using System;
using System.Collections;
using System.Globalization;

namespace Janus.Windows.UI.StatusBar
{
	// Token: 0x02000109 RID: 265
	public class UIStatusBarPanelCollection : CollectionBase
	{
		// Token: 0x06001AB1 RID: 6833 RVA: 0x000AC202 File Offset: 0x000AA402
		internal UIStatusBarPanelCollection(UIStatusBar statusBar)
		{
			this.a = statusBar;
		}

		// Token: 0x06001AB2 RID: 6834 RVA: 0x000AC211 File Offset: 0x000AA411
		public bool Contains(UIStatusBarPanel panel)
		{
			return base.List.Contains(panel);
		}

		// Token: 0x06001AB3 RID: 6835 RVA: 0x000AC220 File Offset: 0x000AA420
		public bool Contains(string key)
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			foreach (object obj in this)
			{
				UIStatusBarPanel uistatusBarPanel = (UIStatusBarPanel)obj;
				if (string.Compare(uistatusBarPanel.Key, key, true, invariantCulture) == 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001AB4 RID: 6836 RVA: 0x000AC290 File Offset: 0x000AA490
		public int IndexOf(UIStatusBarPanel panel)
		{
			return base.List.IndexOf(panel);
		}

		// Token: 0x1700048E RID: 1166
		public UIStatusBarPanel this[int index]
		{
			get
			{
				return (UIStatusBarPanel)base.List[index];
			}
		}

		// Token: 0x06001AB6 RID: 6838 RVA: 0x000AC2B4 File Offset: 0x000AA4B4
		public void AddRange(UIStatusBarPanel[] panels)
		{
			foreach (UIStatusBarPanel panel in panels)
			{
				this.Add(panel);
			}
		}

		// Token: 0x06001AB7 RID: 6839 RVA: 0x000AC2DC File Offset: 0x000AA4DC
		public void Insert(int index, UIStatusBarPanel panel)
		{
			base.List.Insert(index, panel);
		}

		// Token: 0x06001AB8 RID: 6840 RVA: 0x000AC2EB File Offset: 0x000AA4EB
		public void Add(UIStatusBarPanel panel)
		{
			base.List.Add(panel);
		}

		// Token: 0x06001AB9 RID: 6841 RVA: 0x000AC2FA File Offset: 0x000AA4FA
		public void Remove(UIStatusBarPanel panel)
		{
			base.List.Remove(panel);
		}

		// Token: 0x06001ABA RID: 6842 RVA: 0x000AC308 File Offset: 0x000AA508
		public new void RemoveAt(int index)
		{
			this.Remove(this[index]);
		}

		// Token: 0x1700048F RID: 1167
		public UIStatusBarPanel this[string key]
		{
			get
			{
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				foreach (object obj in base.List)
				{
					UIStatusBarPanel uistatusBarPanel = (UIStatusBarPanel)obj;
					if (string.Compare(uistatusBarPanel.Key, key, true, invariantCulture) == 0)
					{
						return uistatusBarPanel;
					}
				}
				throw new ArgumentOutOfRangeException(global::a.a("ᒽᓑᓎᓛᓎᒉᓒᓜᒉᓗᓘᒉᓘᓋᓓᓎᓌᓝᒉᓠᓒᓝᓑᒉᒐ") + key + global::a.a("ᒐᒉᓔᓎᓢᒉᓒᓗᒉᓝᓑᓎᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒗ"));
			}
		}

		// Token: 0x06001ABC RID: 6844 RVA: 0x000AC3A8 File Offset: 0x000AA5A8
		protected override void OnInsertComplete(int index, object value)
		{
			UIStatusBarPanel uistatusBarPanel = (UIStatusBarPanel)value;
			uistatusBarPanel.a = this;
			this.a();
		}

		// Token: 0x06001ABD RID: 6845 RVA: 0x000AC3C9 File Offset: 0x000AA5C9
		protected override void OnClear()
		{
			this.a();
		}

		// Token: 0x06001ABE RID: 6846 RVA: 0x000AC3D4 File Offset: 0x000AA5D4
		protected override void OnRemoveComplete(int index, object value)
		{
			UIStatusBarPanel uistatusBarPanel = (UIStatusBarPanel)value;
			if (uistatusBarPanel.Control != null)
			{
				this.a.b(uistatusBarPanel);
			}
			uistatusBarPanel.a = null;
			this.a();
		}

		// Token: 0x06001ABF RID: 6847 RVA: 0x000AC40C File Offset: 0x000AA60C
		public new void Clear()
		{
			for (int i = 0; i < base.List.Count; i++)
			{
				UIStatusBarPanel panel = (UIStatusBarPanel)base.List[i];
				this.Remove(panel);
				i--;
			}
		}

		// Token: 0x06001AC0 RID: 6848 RVA: 0x000AC44C File Offset: 0x000AA64C
		internal void a()
		{
			if (this.a != null)
			{
				this.a.e();
			}
		}

		// Token: 0x04000B35 RID: 2869
		internal UIStatusBar a;
	}
}
