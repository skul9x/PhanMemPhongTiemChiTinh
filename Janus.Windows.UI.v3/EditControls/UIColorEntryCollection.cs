using System;
using System.Collections;
using System.Drawing;
using Janus.Windows.UI;

namespace Janus.Windows.EditControls
{
	// Token: 0x02000157 RID: 343
	public class UIColorEntryCollection : CollectionBase
	{
		// Token: 0x06001D44 RID: 7492 RVA: 0x000B840D File Offset: 0x000B660D
		internal UIColorEntryCollection(UIColorPicker colorPicker)
		{
			this.a = colorPicker;
		}

		// Token: 0x06001D45 RID: 7493 RVA: 0x000B841C File Offset: 0x000B661C
		internal void a()
		{
			this.a.Invalidate();
		}

		// Token: 0x06001D46 RID: 7494 RVA: 0x000B8429 File Offset: 0x000B6629
		internal void b()
		{
			this.a.d();
		}

		// Token: 0x06001D47 RID: 7495 RVA: 0x000B8436 File Offset: 0x000B6636
		public void Add(UIColorEntry colorEntry)
		{
			if (colorEntry.a != null)
			{
				throw new InvalidOperationException(global::a.a("ᒽᓑᓎᒉᓒᓝᓎᓖᒉᓢᓘᓞᒉᓊᓛᓎᒉᓝᓛᓢᓒᓗᓐᒉᓝᓘᒉᓊᓍᓍᒕᒉᓊᓕᓛᓎᓊᓍᓢᒉᓋᓎᓕᓘᓗᓐᓜᒉᓝᓘᒉᓊᒉᒾᒲᒬᓘᓕᓘᓛᒮᓗᓝᓛᓢᒬᓘᓕᓕᓎᓌᓝᓒᓘᓗ"));
			}
			colorEntry.a = this;
			base.List.Add(colorEntry);
			this.b();
		}

		// Token: 0x06001D48 RID: 7496 RVA: 0x000B846C File Offset: 0x000B666C
		public UIColorEntry Add(Color color)
		{
			UIColorEntry uicolorEntry = new UIColorEntry(color);
			this.Add(uicolorEntry);
			return uicolorEntry;
		}

		// Token: 0x06001D49 RID: 7497 RVA: 0x000B8488 File Offset: 0x000B6688
		public new void Clear()
		{
			foreach (object obj in base.List)
			{
				UIColorEntry uicolorEntry = (UIColorEntry)obj;
				uicolorEntry.a = null;
			}
			base.Clear();
			this.b();
		}

		// Token: 0x06001D4A RID: 7498 RVA: 0x000B84F0 File Offset: 0x000B66F0
		protected override void OnRemoveComplete(int index, object value)
		{
			((UIColorEntry)value).a = null;
			this.b();
		}

		// Token: 0x06001D4B RID: 7499 RVA: 0x000B8504 File Offset: 0x000B6704
		public bool Contains(UIColorEntry colorEntry)
		{
			return base.List.Contains(colorEntry);
		}

		// Token: 0x06001D4C RID: 7500 RVA: 0x000B8512 File Offset: 0x000B6712
		public void Remove(UIColorEntry colorEntry)
		{
			if (base.List.Contains(colorEntry))
			{
				base.List.Remove(colorEntry);
			}
		}

		// Token: 0x170004F7 RID: 1271
		public UIColorEntry this[int index]
		{
			get
			{
				return (UIColorEntry)base.List[index];
			}
		}

		// Token: 0x170004F8 RID: 1272
		public UIColorEntry this[Color color]
		{
			get
			{
				foreach (object obj in base.List)
				{
					UIColorEntry uicolorEntry = (UIColorEntry)obj;
					if (JNSBD.a(uicolorEntry.Color, color))
					{
						return uicolorEntry;
					}
				}
				return null;
			}
		}

		// Token: 0x04000C7F RID: 3199
		private UIColorPicker a;
	}
}
