using System;
using System.ComponentModel;
using System.Drawing;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.UI.Dock
{
	// Token: 0x02000040 RID: 64
	[TypeConverter(typeof(ExpandableObjectConverter))]
	public class PanelPadding : IJanusXmlLayoutsSupport
	{
		// Token: 0x06000D42 RID: 3394 RVA: 0x0004B913 File Offset: 0x00049B13
		internal PanelPadding(UIPanelManager panelManager, int left, int top, int right, int bottom)
		{
			this.a = panelManager;
			this.a(left, top, right, bottom);
			this.a = left;
			this.b = top;
			this.c = right;
			this.d = bottom;
		}

		// Token: 0x06000D43 RID: 3395 RVA: 0x0004B94C File Offset: 0x00049B4C
		private void a(int A_1, int A_2, int A_3, int A_4)
		{
			this.e = A_1;
			this.f = A_2;
			this.g = A_3;
			this.h = A_4;
		}

		// Token: 0x06000D44 RID: 3396 RVA: 0x0004B96B File Offset: 0x00049B6B
		private void a()
		{
			this.a.K();
		}

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x06000D45 RID: 3397 RVA: 0x0004B978 File Offset: 0x00049B78
		// (set) Token: 0x06000D46 RID: 3398 RVA: 0x0004B9AC File Offset: 0x00049BAC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("The padding width for all panels in its container control.")]
		[Localizable(true)]
		public int All
		{
			get
			{
				if (this.a == this.b && this.b == this.c && this.c == this.d)
				{
					return this.a;
				}
				return 0;
			}
			set
			{
				this.a = value;
				this.b = value;
				this.c = value;
				this.d = value;
				this.a();
			}
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x06000D47 RID: 3399 RVA: 0x0004B9D0 File Offset: 0x00049BD0
		// (set) Token: 0x06000D48 RID: 3400 RVA: 0x0004B9D8 File Offset: 0x00049BD8
		[Localizable(true)]
		[Description("The padding width for the left edge of the container control.")]
		public int Left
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

		// Token: 0x06000D49 RID: 3401 RVA: 0x0004B9F0 File Offset: 0x00049BF0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerialize()
		{
			return this.ShouldSerializeBottom() || this.ShouldSerializeLeft() || this.ShouldSerializeRight() || this.ShouldSerializeTop();
		}

		// Token: 0x06000D4A RID: 3402 RVA: 0x0004BA12 File Offset: 0x00049C12
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeLeft()
		{
			return this.a != this.e;
		}

		// Token: 0x06000D4B RID: 3403 RVA: 0x0004BA25 File Offset: 0x00049C25
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetLeft()
		{
			this.Left = this.e;
		}

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x06000D4C RID: 3404 RVA: 0x0004BA33 File Offset: 0x00049C33
		// (set) Token: 0x06000D4D RID: 3405 RVA: 0x0004BA3B File Offset: 0x00049C3B
		[Description("The padding width for the top edge of the container control.")]
		[Localizable(true)]
		public int Top
		{
			get
			{
				return this.b;
			}
			set
			{
				if (this.b != value)
				{
					this.b = value;
					this.a();
				}
			}
		}

		// Token: 0x06000D4E RID: 3406 RVA: 0x0004BA53 File Offset: 0x00049C53
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeTop()
		{
			return this.b != this.f;
		}

		// Token: 0x06000D4F RID: 3407 RVA: 0x0004BA66 File Offset: 0x00049C66
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetTop()
		{
			this.Top = this.f;
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x06000D50 RID: 3408 RVA: 0x0004BA74 File Offset: 0x00049C74
		// (set) Token: 0x06000D51 RID: 3409 RVA: 0x0004BA7C File Offset: 0x00049C7C
		[Localizable(true)]
		[Description("The padding width for the top edge of the container control.")]
		public int Right
		{
			get
			{
				return this.c;
			}
			set
			{
				if (this.c != value)
				{
					this.c = value;
					this.a();
				}
			}
		}

		// Token: 0x06000D52 RID: 3410 RVA: 0x0004BA94 File Offset: 0x00049C94
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeRight()
		{
			return this.c != this.g;
		}

		// Token: 0x06000D53 RID: 3411 RVA: 0x0004BAA7 File Offset: 0x00049CA7
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetRight()
		{
			this.Right = this.g;
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x06000D54 RID: 3412 RVA: 0x0004BAB5 File Offset: 0x00049CB5
		// (set) Token: 0x06000D55 RID: 3413 RVA: 0x0004BABD File Offset: 0x00049CBD
		[Localizable(true)]
		[Description("The padding width for the bottom edge of the container control.")]
		public int Bottom
		{
			get
			{
				return this.d;
			}
			set
			{
				if (this.d != value)
				{
					this.d = value;
					this.a();
				}
			}
		}

		// Token: 0x06000D56 RID: 3414 RVA: 0x0004BAD5 File Offset: 0x00049CD5
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBottom()
		{
			return this.d != this.h;
		}

		// Token: 0x06000D57 RID: 3415 RVA: 0x0004BAE8 File Offset: 0x00049CE8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetBottom()
		{
			this.Bottom = this.h;
		}

		// Token: 0x06000D58 RID: 3416 RVA: 0x0004BAF6 File Offset: 0x00049CF6
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Reset()
		{
			this.ResetBottom();
			this.ResetLeft();
			this.ResetRight();
			this.ResetTop();
		}

		// Token: 0x06000D59 RID: 3417 RVA: 0x0004BB10 File Offset: 0x00049D10
		internal Rectangle a(Rectangle A_1)
		{
			A_1.X += this.a;
			A_1.Y += this.b;
			A_1.Width -= this.c + this.a;
			A_1.Height -= this.b + this.d;
			return A_1;
		}

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x06000D5A RID: 3418 RVA: 0x0004BB7C File Offset: 0x00049D7C
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x06000D5B RID: 3419 RVA: 0x0004BB7F File Offset: 0x00049D7F
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x06000D5C RID: 3420 RVA: 0x0004BB82 File Offset: 0x00049D82
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000D5D RID: 3421 RVA: 0x0004BB88 File Offset: 0x00049D88
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader reader)
		{
			this.d = (int)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒫᓘᓝᓝᓘᓖ"), typeof(int), this.h);
			this.b = (int)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒽᓘᓙ"), typeof(int), this.f);
			this.a = (int)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒵᓎᓏᓝ"), typeof(int), this.e);
			this.c = (int)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒻᓒᓐᓑᓝ"), typeof(int), this.g);
		}

		// Token: 0x06000D5E RID: 3422 RVA: 0x0004BC58 File Offset: 0x00049E58
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.a != this.e)
			{
				info.AddValue(global::a.a("ᒵᓎᓏᓝ"), this.a);
			}
			if (this.b != this.f)
			{
				info.AddValue(global::a.a("ᒽᓘᓙ"), this.b);
			}
			if (this.c != this.g)
			{
				info.AddValue(global::a.a("ᒻᓒᓐᓑᓝ"), this.c);
			}
			if (this.d != this.h)
			{
				info.AddValue(global::a.a("ᒫᓘᓝᓝᓘᓖ"), this.d);
			}
		}

		// Token: 0x040004B5 RID: 1205
		private int a;

		// Token: 0x040004B6 RID: 1206
		private int b;

		// Token: 0x040004B7 RID: 1207
		private int c;

		// Token: 0x040004B8 RID: 1208
		private int d;

		// Token: 0x040004B9 RID: 1209
		private int e;

		// Token: 0x040004BA RID: 1210
		private int f;

		// Token: 0x040004BB RID: 1211
		private int g;

		// Token: 0x040004BC RID: 1212
		private int h;

		// Token: 0x040004BD RID: 1213
		private UIPanelManager a;
	}
}
