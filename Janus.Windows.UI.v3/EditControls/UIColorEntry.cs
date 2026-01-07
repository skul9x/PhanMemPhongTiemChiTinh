using System;
using System.ComponentModel;
using System.Drawing;

namespace Janus.Windows.EditControls
{
	// Token: 0x02000158 RID: 344
	public class UIColorEntry
	{
		// Token: 0x06001D4F RID: 7503 RVA: 0x000B85AC File Offset: 0x000B67AC
		public UIColorEntry(Color color)
		{
			this.a = color;
		}

		// Token: 0x06001D50 RID: 7504 RVA: 0x000B85C6 File Offset: 0x000B67C6
		public UIColorEntry(Color color, string colorName)
		{
			this.a = color;
			this.a = colorName;
		}

		// Token: 0x170004F9 RID: 1273
		// (get) Token: 0x06001D51 RID: 7505 RVA: 0x000B85E7 File Offset: 0x000B67E7
		// (set) Token: 0x06001D52 RID: 7506 RVA: 0x000B85EF File Offset: 0x000B67EF
		public Color Color
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.a();
				}
			}
		}

		// Token: 0x170004FA RID: 1274
		// (get) Token: 0x06001D53 RID: 7507 RVA: 0x000B860C File Offset: 0x000B680C
		// (set) Token: 0x06001D54 RID: 7508 RVA: 0x000B8640 File Offset: 0x000B6840
		[DefaultValue(null)]
		[Localizable(true)]
		public string ColorName
		{
			get
			{
				if (this.a != null)
				{
					return this.a;
				}
				if (this.a.IsNamedColor)
				{
					return this.a.Name;
				}
				return global::a.a("");
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.a();
				}
			}
		}

		// Token: 0x06001D55 RID: 7509 RVA: 0x000B865D File Offset: 0x000B685D
		private void a()
		{
			if (this.a != null)
			{
				this.a.a();
			}
		}

		// Token: 0x04000C80 RID: 3200
		private Color a = Color.Empty;

		// Token: 0x04000C81 RID: 3201
		private string a;

		// Token: 0x04000C82 RID: 3202
		internal UIColorEntryCollection a;

		// Token: 0x04000C83 RID: 3203
		internal bool a;

		// Token: 0x04000C84 RID: 3204
		internal Rectangle a;

		// Token: 0x04000C85 RID: 3205
		internal bool b;

		// Token: 0x04000C86 RID: 3206
		internal bool c;
	}
}
