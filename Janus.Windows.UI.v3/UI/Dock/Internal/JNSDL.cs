using System;
using System.Collections;
using System.Drawing;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.UI.Dock.Internal
{
	// Token: 0x02000008 RID: 8
	internal class JNSDL : IJanusXmlLayoutsSupport
	{
		// Token: 0x060001E5 RID: 485 RVA: 0x0000BD0B File Offset: 0x00009F0B
		private PanelDockState a()
		{
			if (this.a != null)
			{
				return this.a.a();
			}
			return this.a;
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x0000BD28 File Offset: 0x00009F28
		internal void a(JNSDL A_1)
		{
			A_1.a = this.a;
			A_1.a = this.a;
			A_1.a = this.a;
			A_1.b = this.b;
			A_1.a = this.a;
			A_1.a = this.a;
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x0000BD7D File Offset: 0x00009F7D
		internal JNSDL(Guid id)
		{
			this.a();
			this.a = id;
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x0000BD92 File Offset: 0x00009F92
		internal JNSDL(UIPanelBase panel)
		{
			this.a();
			if (panel != null)
			{
				this.a = panel.Id;
				if (panel is UIPanelGroup)
				{
					this.b = true;
					this.c = ((UIPanelGroup)panel).StaticGroup;
				}
			}
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x0000BDD0 File Offset: 0x00009FD0
		private void a()
		{
			this.a = Guid.Empty;
			this.b = false;
			this.a = PanelDockStyle.Left;
			this.a = new Point(-1, -1);
			this.a = new Size(-1, -1);
			this.a = -1;
			this.a = new JNSDM(this);
			this.a = PanelGroupStyle.HorizontalTiles;
		}

		// Token: 0x060001EA RID: 490 RVA: 0x0000BE2A File Offset: 0x0000A02A
		internal int a()
		{
			return this.a;
		}

		// Token: 0x060001EB RID: 491 RVA: 0x0000BE32 File Offset: 0x0000A032
		internal void a(int A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060001EC RID: 492 RVA: 0x0000BE3B File Offset: 0x0000A03B
		internal bool a()
		{
			return this.c;
		}

		// Token: 0x060001ED RID: 493 RVA: 0x0000BE43 File Offset: 0x0000A043
		internal void a(bool A_1)
		{
			this.c = A_1;
		}

		// Token: 0x060001EE RID: 494 RVA: 0x0000BE4C File Offset: 0x0000A04C
		internal Guid a()
		{
			return this.a;
		}

		// Token: 0x060001EF RID: 495 RVA: 0x0000BE54 File Offset: 0x0000A054
		internal void a(Guid A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x0000BE5D File Offset: 0x0000A05D
		internal Size a()
		{
			return this.a;
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x0000BE65 File Offset: 0x0000A065
		internal void a(Size A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x0000BE70 File Offset: 0x0000A070
		internal JNSDL a()
		{
			JNSDL jnsdl = this;
			while (jnsdl.b() != null && jnsdl.b().a != Guid.Empty)
			{
				jnsdl = jnsdl.b();
			}
			return jnsdl;
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x0000BEA8 File Offset: 0x0000A0A8
		internal JNSDL a(JNSDL A_1)
		{
			JNSDL jnsdl = this;
			while (jnsdl.b() != null && jnsdl.b() != A_1)
			{
				jnsdl = jnsdl.b();
			}
			return jnsdl;
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x0000BED4 File Offset: 0x0000A0D4
		internal void b()
		{
			for (int i = this.a.a() - 1; i >= 0; i--)
			{
				this.a.a(i).d();
			}
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x0000BF0A File Offset: 0x0000A10A
		internal bool b()
		{
			return this.a;
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x0000BF12 File Offset: 0x0000A112
		internal void b(bool A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				if (this.a != null && this.a.a != Guid.Empty)
				{
					this.a.c();
				}
			}
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x0000BF50 File Offset: 0x0000A150
		internal void c()
		{
			if (this.a.a() > 0)
			{
				foreach (object obj in ((IEnumerable)this.a))
				{
					JNSDL jnsdl = (JNSDL)obj;
					if (jnsdl.b())
					{
						this.b(true);
						return;
					}
				}
				this.b(false);
			}
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x0000BFC8 File Offset: 0x0000A1C8
		internal int b()
		{
			int num = 0;
			foreach (object obj in ((IEnumerable)this.a))
			{
				JNSDL jnsdl = (JNSDL)obj;
				if (jnsdl.a)
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x0000C02C File Offset: 0x0000A22C
		internal void d()
		{
			if (this.b && !this.c)
			{
				for (int i = this.a.a() - 1; i >= 0; i--)
				{
					this.a.a(i).d();
				}
				if (this.a.a() == 0)
				{
					this.b(null);
					return;
				}
				if (this.a.a() == 1)
				{
					this.a.a(0).a = this.a;
					this.a.a(0).a = this.a;
					this.a.a(0).a = this.a;
					this.a.a(0).a = this.a;
					this.b().a.a(this, this.a.a(0));
				}
			}
		}

		// Token: 0x060001FA RID: 506 RVA: 0x0000C114 File Offset: 0x0000A314
		internal bool c()
		{
			return this.b;
		}

		// Token: 0x060001FB RID: 507 RVA: 0x0000C11C File Offset: 0x0000A31C
		internal void c(bool A_1)
		{
			this.b = true;
		}

		// Token: 0x060001FC RID: 508 RVA: 0x0000C125 File Offset: 0x0000A325
		internal PanelDockStyle a()
		{
			return this.a;
		}

		// Token: 0x060001FD RID: 509 RVA: 0x0000C12D File Offset: 0x0000A32D
		internal void a(PanelDockStyle A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060001FE RID: 510 RVA: 0x0000C136 File Offset: 0x0000A336
		internal Point a()
		{
			return this.a;
		}

		// Token: 0x060001FF RID: 511 RVA: 0x0000C13E File Offset: 0x0000A33E
		internal void a(Point A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000200 RID: 512 RVA: 0x0000C147 File Offset: 0x0000A347
		internal PanelGroupStyle a()
		{
			return this.a;
		}

		// Token: 0x06000201 RID: 513 RVA: 0x0000C14F File Offset: 0x0000A34F
		internal void a(PanelGroupStyle A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000202 RID: 514 RVA: 0x0000C158 File Offset: 0x0000A358
		internal JNSDL b()
		{
			return this.a;
		}

		// Token: 0x06000203 RID: 515 RVA: 0x0000C160 File Offset: 0x0000A360
		internal void b(JNSDL A_1)
		{
			if (A_1 != this.a)
			{
				if (this.a != null)
				{
					this.a.a.b(this);
				}
				if (A_1 != null)
				{
					A_1.a.a(this);
				}
			}
		}

		// Token: 0x06000204 RID: 516 RVA: 0x0000C193 File Offset: 0x0000A393
		internal JNSDM a()
		{
			return this.a;
		}

		// Token: 0x06000205 RID: 517 RVA: 0x0000C19B File Offset: 0x0000A39B
		internal bool a(JNSDL A_1)
		{
			return A_1.a == this;
		}

		// Token: 0x06000206 RID: 518 RVA: 0x0000C1A9 File Offset: 0x0000A3A9
		internal bool b(JNSDL A_1)
		{
			if (A_1.a == this)
			{
				return false;
			}
			if (A_1.b() != null)
			{
				A_1.b(null);
			}
			return A_1.b() == null;
		}

		// Token: 0x06000207 RID: 519 RVA: 0x0000C1CE File Offset: 0x0000A3CE
		internal void c(JNSDL A_1)
		{
			A_1.a = this;
		}

		// Token: 0x06000208 RID: 520 RVA: 0x0000C1D7 File Offset: 0x0000A3D7
		internal void d(JNSDL A_1)
		{
			A_1.a = null;
			A_1.a = -1;
		}

		// Token: 0x06000209 RID: 521 RVA: 0x0000C1E7 File Offset: 0x0000A3E7
		internal JNSDL a(Guid A_1)
		{
			if (A_1 == this.a)
			{
				return this;
			}
			return this.a.a(A_1);
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x0600020A RID: 522 RVA: 0x0000C205 File Offset: 0x0000A405
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600020B RID: 523 RVA: 0x0000C208 File Offset: 0x0000A408
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600020C RID: 524 RVA: 0x0000C20B File Offset: 0x0000A40B
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600020D RID: 525 RVA: 0x0000C210 File Offset: 0x0000A410
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader reader)
		{
			this.a = (Guid)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓍ"), typeof(Guid), Guid.Empty);
			this.a = (PanelDockStyle)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒭᓘᓌᓔᒼᓝᓢᓕᓎ"), typeof(PanelDockStyle), PanelDockStyle.Left);
			this.a = (Point)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒵᓘᓌᓊᓝᓒᓘᓗ"), typeof(Point), new Point(-1, -1));
			this.a = (PanelGroupStyle)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒰᓛᓘᓞᓙᒼᓝᓢᓕᓎ"), typeof(PanelGroupStyle), PanelGroupStyle.HorizontalTiles);
			this.b = (bool)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓜᒰᓛᓘᓞᓙ"), typeof(bool), false);
			this.a = (Size)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒼᓒᓣᓎ"), typeof(Size), new Size(-1, -1));
			this.a = (int)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒽᓒᓕᓎᒼᓒᓣᓎ"), typeof(int), -1);
			this.a = new JNSDM(this);
			this.a = (bool)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓜᒬᓞᓛᓛᓎᓗᓝ"), typeof(bool), true);
			this.c = (bool)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓜᒼᓝᓊᓝᓒᓌ"), typeof(bool), false);
			PropertyValue propertyValue = reader[global::a.a("ᒹᓊᓗᓎᓕᓜ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.a);
			}
		}

		// Token: 0x0600020E RID: 526 RVA: 0x0000C3DC File Offset: 0x0000A5DC
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			info.AddValue(global::a.a("ᒲᓍ"), this.a);
			if (this.b)
			{
				info.AddValue(global::a.a("ᒲᓜᒰᓛᓘᓞᓙ"), this.b);
				if (this.a != PanelGroupStyle.HorizontalTiles)
				{
					info.AddValue(global::a.a("ᒰᓛᓘᓞᓙᒼᓝᓢᓕᓎ"), this.a);
				}
			}
			if (this.c)
			{
				info.AddValue(global::a.a("ᒲᓜᒼᓝᓊᓝᓒᓌ"), this.c);
			}
			if (this.a() == this)
			{
				if (this.a() == PanelDockState.Docked)
				{
					if (this.a != PanelDockStyle.Left)
					{
						info.AddValue(global::a.a("ᒭᓘᓌᓔᒼᓝᓢᓕᓎ"), this.a);
					}
				}
				else if (this.a != new Point(-1, -1))
				{
					info.AddValue(global::a.a("ᒵᓘᓌᓊᓝᓒᓘᓗ"), this.a);
				}
				info.AddValue(global::a.a("ᒼᓒᓣᓎ"), this.a);
			}
			else if (this.a != -1)
			{
				info.AddValue(global::a.a("ᒽᓒᓕᓎᒼᓒᓣᓎ"), this.a);
			}
			if (this.a.a() > 0)
			{
				info.AddValue(global::a.a("ᒹᓊᓗᓎᓕᓜ"), this.a);
			}
			if (!this.a)
			{
				info.AddValue(global::a.a("ᒲᓜᒬᓞᓛᓛᓎᓗᓝ"), this.a);
			}
		}

		// Token: 0x04000076 RID: 118
		internal PanelDockState a;

		// Token: 0x04000077 RID: 119
		private bool a;

		// Token: 0x04000078 RID: 120
		private Guid a;

		// Token: 0x04000079 RID: 121
		private bool b;

		// Token: 0x0400007A RID: 122
		private bool c;

		// Token: 0x0400007B RID: 123
		private PanelDockStyle a;

		// Token: 0x0400007C RID: 124
		private Point a;

		// Token: 0x0400007D RID: 125
		private Size a;

		// Token: 0x0400007E RID: 126
		private int a;

		// Token: 0x0400007F RID: 127
		internal JNSDL a;

		// Token: 0x04000080 RID: 128
		private JNSDM a;

		// Token: 0x04000081 RID: 129
		private PanelGroupStyle a;
	}
}
