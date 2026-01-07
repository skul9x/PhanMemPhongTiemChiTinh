using System;
using Crownwood.Magic.Controls;

namespace Crownwood.Magic.Collections
{
	// Token: 0x0200000F RID: 15
	public class WizardPageCollection : CollectionWithEvents
	{
		// Token: 0x0600008F RID: 143 RVA: 0x00003594 File Offset: 0x00002594
		public WizardPage Add(TabPage value)
		{
			return this.Add(new WizardPage
			{
				Title = value.Title,
				Control = value.Control,
				ImageIndex = value.ImageIndex,
				ImageList = value.ImageList,
				Icon = value.Icon,
				Selected = value.Selected,
				StartFocus = value.StartFocus
			});
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00003608 File Offset: 0x00002608
		public WizardPage Add(WizardPage value)
		{
			base.List.Add(value);
			return value;
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00003628 File Offset: 0x00002628
		public void AddRange(WizardPage[] values)
		{
			foreach (WizardPage value in values)
			{
				this.Add(value);
			}
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00003651 File Offset: 0x00002651
		public void Remove(WizardPage value)
		{
			base.List.Remove(value);
		}

		// Token: 0x06000093 RID: 147 RVA: 0x0000365F File Offset: 0x0000265F
		public void Insert(int index, WizardPage value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00003670 File Offset: 0x00002670
		public bool Contains(WizardPage value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x17000016 RID: 22
		public WizardPage this[int index]
		{
			get
			{
				return base.List[index] as WizardPage;
			}
		}

		// Token: 0x17000017 RID: 23
		public WizardPage this[string title]
		{
			get
			{
				foreach (object obj in base.List)
				{
					WizardPage wizardPage = (WizardPage)obj;
					if (wizardPage.Title == title)
					{
						return wizardPage;
					}
				}
				return null;
			}
		}

		// Token: 0x06000097 RID: 151 RVA: 0x0000372C File Offset: 0x0000272C
		public int IndexOf(WizardPage value)
		{
			return base.List.IndexOf(value);
		}
	}
}
