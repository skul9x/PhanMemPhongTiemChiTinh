using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Design;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Windows.Forms;
using Janus.Data;
using Janus.Windows.Common;
using Janus.Windows.Common.Layouts;
using Janus.Windows.GridEX.Data;
using Janus.Windows.GridEX.Design;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.GridEX.Internal;

namespace Janus.Windows.GridEX
{
	// Token: 0x02000005 RID: 5
	[Designer(typeof(GridEXDesigner))]
	[DefaultEvent("FormattingRow")]
	[LicenseProvider(typeof(GridEXLicenseProvider))]
	[ToolboxItem(true)]
	[ComplexBindingProperties("DataSource", "DataMember")]
	[DefaultProperty("DataSource")]
	[UIPermission(SecurityAction.InheritanceDemand, Window = UIPermissionWindow.AllWindows)]
	public class GridEX : ScrollableBase, ISupportInitialize, IFormatStyleOwner, IJanusXmlLayoutsSupport, ITextBoxOwner, JNSBY, IJanusContainer, ISupportFilterEditor, IPersistComponentSettings, JNSC
	{
		// Token: 0x06000058 RID: 88 RVA: 0x00003F84 File Offset: 0x00002184
		public GridEX()
		{
			if (!(this is GridEXDropDown))
			{
				this.a = JNSDI.a(this);
			}
			this.d();
			this.k();
			base.SetStyle(ControlStyles.ContainerControl, true);
			base.SetStyle(ControlStyles.Opaque, true);
			base.SetStyle(ControlStyles.ResizeRedraw, true);
			base.SetStyle(ControlStyles.SupportsTransparentBackColor, false);
			base.SetStyle(ControlStyles.UserPaint, true);
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			base.SetStyle(ControlStyles.StandardDoubleClick, true);
			base.SetStyle(ControlStyles.StandardClick, false);
			base.SetStyle(ControlStyles.UserMouse, true);
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00004219 File Offset: 0x00002419
		internal new GridEXLicenseProvider.b a()
		{
			return this.a.a();
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600005A RID: 90 RVA: 0x00004226 File Offset: 0x00002426
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600005B RID: 91 RVA: 0x00004229 File Offset: 0x00002429
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600005C RID: 92 RVA: 0x0000422C File Offset: 0x0000242C
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600005D RID: 93 RVA: 0x0000422F File Offset: 0x0000242F
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			this.a(info, (PersistenceMode)0);
		}

		// Token: 0x0600005E RID: 94 RVA: 0x0000423C File Offset: 0x0000243C
		internal new void a(JanusLayoutReader A_1, PersistenceMode A_2)
		{
			bool flag = this.a;
			this.a = true;
			PersistenceMode persistenceMode = A_2 ?? PersistenceMode.All;
			bool flag2 = true;
			bool flag3 = true;
			bool flag4 = true;
			bool flag5 = true;
			bool flag6 = true;
			bool flag7 = true;
			if (persistenceMode != (PersistenceMode)0)
			{
				flag2 = ((persistenceMode & PersistenceMode.TableStructure) != (PersistenceMode)0);
				flag3 = ((persistenceMode & PersistenceMode.FormatStyles) != (PersistenceMode)0);
				flag4 = ((persistenceMode & PersistenceMode.DropDowns) != (PersistenceMode)0);
				flag5 = ((persistenceMode & PersistenceMode.InternalImageList) != (PersistenceMode)0);
				flag6 = ((persistenceMode & PersistenceMode.AppearanceProperties) != (PersistenceMode)0);
				flag7 = ((persistenceMode & PersistenceMode.OtherProperties) != (PersistenceMode)0);
			}
			if (flag3)
			{
				this.a.Clear();
				A_1.DeserializeObject(global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎᓜ"), this.a);
			}
			if (flag4)
			{
				this.a.Clear();
				A_1.DeserializeObject(global::a.a("ᒭᓛᓘᓙᒭᓘᓠᓗᓜ"), this.a);
			}
			if (flag5)
			{
				this.a(A_1);
			}
			if (flag6)
			{
				this.b(A_1);
			}
			if (flag7)
			{
				this.d(A_1);
			}
			if (flag2)
			{
				PropertyValue propertyValue = A_1[global::a.a("ᒻᓘᓘᓝᒽᓊᓋᓕᓎ")];
				if (propertyValue != null)
				{
					GridEXTable gridEXTable = new GridEXTable();
					gridEXTable.a(this);
					propertyValue.DeserializeObject(gridEXTable);
					this.a(gridEXTable, true);
				}
				else
				{
					this.a(null, true);
				}
				if (this.RootTable != null)
				{
					int num = (int)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒼᓎᓊᓛᓌᓑᒬᓘᓕᓞᓖᓗᒲᓗᓍᓎᓡ"), typeof(int), -1);
					if (num >= 0 && num < this.RootTable.Columns.Count)
					{
						this.c = this.RootTable.Columns[num];
					}
				}
			}
			if (!flag)
			{
				((ISupportInitialize)this).EndInit();
			}
			else
			{
				this.a = flag;
			}
			if (this.M)
			{
				this.aO();
			}
			this.c(A_1);
		}

		// Token: 0x0600005F RID: 95 RVA: 0x000043EE File Offset: 0x000025EE
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			this.a(info);
			if (this.a.Count > 0)
			{
				info.AddValue(global::a.a("ᒵᓊᓢᓘᓞᓝᓜ"), this.a);
			}
		}

		// Token: 0x06000060 RID: 96 RVA: 0x0000441C File Offset: 0x0000261C
		internal new void a(JanusLayoutWriter A_1)
		{
			if (this.a != null)
			{
				this.a.Update();
				if ((this.a.a() & PersistenceMode.TableStructure) == (PersistenceMode)0)
				{
					this.b(A_1);
				}
				if ((this.a.a() & PersistenceMode.FormatStyles) == (PersistenceMode)0)
				{
					this.c(A_1);
				}
				if ((this.a.a() & PersistenceMode.DropDowns) == (PersistenceMode)0)
				{
					this.d(A_1);
				}
				if ((this.a.a() & PersistenceMode.InternalImageList) == (PersistenceMode)0)
				{
					this.e(A_1);
				}
				if ((this.a.a() & PersistenceMode.AppearanceProperties) == (PersistenceMode)0)
				{
					this.f(A_1);
				}
				if ((this.a.a() & PersistenceMode.OtherProperties) == (PersistenceMode)0)
				{
					this.h(A_1);
				}
			}
			else
			{
				this.b(A_1);
				this.c(A_1);
				this.d(A_1);
				this.e(A_1);
				this.f(A_1);
				this.h(A_1);
			}
			if (this.a != FilterMode.None)
			{
				this.g(A_1);
			}
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00004500 File Offset: 0x00002700
		private new string a(PersistenceMode A_1)
		{
			JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter();
			this.a(janusLayoutWriter, A_1);
			PropertyValue root = new PropertyValue(global::a.a("ᒰᓛᓒᓍᒮᓁᒵᓊᓢᓘᓞᓝᒭᓊᓝᓊ"), new RawXML(janusLayoutWriter.ToString()));
			JanusLayoutWriter janusLayoutWriter2 = new JanusLayoutWriter(root, false);
			return janusLayoutWriter2.ToString();
		}

		// Token: 0x06000062 RID: 98 RVA: 0x0000454C File Offset: 0x0000274C
		internal new void a(JanusLayoutWriter A_1, PersistenceMode A_2)
		{
			if ((A_2 & PersistenceMode.TableStructure) != (PersistenceMode)0)
			{
				this.b(A_1);
			}
			if ((A_2 & PersistenceMode.FormatStyles) != (PersistenceMode)0)
			{
				this.c(A_1);
			}
			if ((A_2 & PersistenceMode.DropDowns) != (PersistenceMode)0)
			{
				this.d(A_1);
			}
			if ((A_2 & PersistenceMode.InternalImageList) != (PersistenceMode)0)
			{
				this.e(A_1);
			}
			if ((A_2 & PersistenceMode.AppearanceProperties) != (PersistenceMode)0)
			{
				this.f(A_1);
			}
			if ((A_2 & PersistenceMode.OtherProperties) != (PersistenceMode)0)
			{
				this.h(A_1);
			}
		}

		// Token: 0x06000063 RID: 99 RVA: 0x000045A4 File Offset: 0x000027A4
		private new void b(JanusLayoutWriter A_1)
		{
			if (this.RootTable != null)
			{
				A_1.AddValue(global::a.a("ᒻᓘᓘᓝᒽᓊᓋᓕᓎ"), this.RootTable);
			}
			if (this.c != null)
			{
				A_1.AddValue(global::a.a("ᒼᓎᓊᓛᓌᓑᒬᓘᓕᓞᓖᓗᒲᓗᓍᓎᓡ"), this.c.Index);
			}
		}

		// Token: 0x06000064 RID: 100 RVA: 0x000045F7 File Offset: 0x000027F7
		private void c(JanusLayoutWriter A_1)
		{
			if (this.a.Count > 0)
			{
				A_1.AddValue(global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎᓜ"), this.a);
			}
		}

		// Token: 0x06000065 RID: 101 RVA: 0x0000461D File Offset: 0x0000281D
		private void d(JanusLayoutWriter A_1)
		{
			if (this.a.Count > 0)
			{
				A_1.AddValue(global::a.a("ᒭᓛᓘᓙᒭᓘᓠᓗᓜ"), this.a);
			}
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00004644 File Offset: 0x00002844
		private void e(JanusLayoutWriter A_1)
		{
			if (this.b != null && this.b.Images.Count > 0)
			{
				A_1.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒵᓒᓜᓝᒗᒬᓘᓕᓘᓛᒭᓎᓙᓝᓑ"), this.b.ColorDepth);
				A_1.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒵᓒᓜᓝᒗᒲᓖᓊᓐᓎᒼᓒᓣᓎ"), this.b.ImageSize);
				A_1.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒵᓒᓜᓝᒗᒲᓖᓊᓐᓎᒼᓝᓛᓎᓊᓖ"), this.b.ImageStream);
				A_1.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒵᓒᓜᓝᒗᒽᓛᓊᓗᓜᓙᓊᓛᓎᓗᓝᒬᓘᓕᓘᓛ"), this.b.TransparentColor);
				for (int i = 0; i < this.b.Images.Keys.Count; i++)
				{
					string text = this.b.Images.Keys[i];
					if (text != null && text.Length > 0)
					{
						A_1.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒵᓒᓜᓝᒗᒲᓖᓊᓐᓎᒴᓎᓢ") + i, text);
					}
				}
			}
		}

		// Token: 0x06000067 RID: 103 RVA: 0x0000474C File Offset: 0x0000294C
		private new void a(JanusLayoutReader A_1)
		{
			if (this.b != null)
			{
				this.b = null;
			}
			this.b = new ImageList();
			this.b.ColorDepth = (ColorDepth)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒲᓖᓊᓐᓎᒵᓒᓜᓝᒗᒬᓘᓕᓘᓛᒭᓎᓙᓝᓑ"), typeof(ColorDepth), this.b.ColorDepth);
			this.b.ImageSize = (Size)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒲᓖᓊᓐᓎᒵᓒᓜᓝᒗᒲᓖᓊᓐᓎᒼᓒᓣᓎ"), typeof(Size), this.b.ImageSize);
			try
			{
				this.b.ImageStream = (ImageListStreamer)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒲᓖᓊᓐᓎᒵᓒᓜᓝᒗᒲᓖᓊᓐᓎᒼᓝᓛᓎᓊᓖ"), typeof(ImageListStreamer), this.b.ImageStream);
			}
			catch
			{
			}
			this.b.TransparentColor = (Color)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒲᓖᓊᓐᓎᒵᓒᓜᓝᒗᒽᓛᓊᓗᓜᓙᓊᓛᓎᓗᓝᒬᓘᓕᓘᓛ"), typeof(Color), this.b.TransparentColor);
			for (int i = 0; i < this.b.Images.Count; i++)
			{
				string name = (string)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒲᓖᓊᓐᓎᒵᓒᓜᓝᒗᒲᓖᓊᓐᓎᒴᓎᓢ") + i, typeof(string), global::a.a(""));
				this.b.Images.SetKeyName(i, name);
			}
		}

		// Token: 0x06000068 RID: 104 RVA: 0x000048D0 File Offset: 0x00002AD0
		private void f(JanusLayoutWriter A_1)
		{
			if (!this.g.b())
			{
				A_1.AddValue(global::a.a("ᒽᓊᓋᓕᓎᒱᓎᓊᓍᓎᓛᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.g);
			}
			if (!this.a.b())
			{
				A_1.AddValue(global::a.a("ᒻᓘᓠᓀᓒᓝᓑᒮᓛᓛᓘᓛᓜᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.a);
			}
			if (!this.b.b())
			{
				A_1.AddValue(global::a.a("ᒵᓒᓗᓔᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.b);
			}
			if (!this.h.b())
			{
				A_1.AddValue(global::a.a("ᒪᓕᓝᓎᓛᓗᓊᓝᓒᓗᓐᒻᓘᓠᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.h);
			}
			if (!this.r.b())
			{
				A_1.AddValue(global::a.a("ᒬᓊᓛᓍᒬᓊᓙᓝᓒᓘᓗᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.r);
			}
			if (!this.s.b())
			{
				A_1.AddValue(global::a.a("ᒬᓊᓛᓍᒬᓘᓕᓞᓖᓗᒱᓎᓊᓍᓎᓛᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.s);
			}
			if (!this.t.b())
			{
				A_1.AddValue(global::a.a("ᒯᓒᓕᓝᓎᓛᒻᓘᓠᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.t);
			}
			if (!this.i.b())
			{
				A_1.AddValue(global::a.a("ᒰᓛᓘᓞᓙᒫᓢᒫᓘᓡᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.i);
			}
			if (!this.j.b())
			{
				A_1.AddValue(global::a.a("ᒰᓛᓘᓞᓙᒫᓢᒫᓘᓡᒲᓗᓏᓘᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.j);
			}
			if (!this.k.b())
			{
				A_1.AddValue(global::a.a("ᒰᓛᓘᓞᓙᒻᓘᓠᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.k);
			}
			if (!this.l.b())
			{
				A_1.AddValue(global::a.a("ᒰᓛᓘᓞᓙᒽᓘᓝᓊᓕᒻᓘᓠᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.l);
			}
			if (!this.f.b())
			{
				A_1.AddValue(global::a.a("ᒱᓎᓊᓍᓎᓛᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.f);
			}
			if (!this.e.b())
			{
				A_1.AddValue(global::a.a("ᒻᓘᓠᒱᓎᓊᓍᓎᓛᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.e);
			}
			if (!this.o.b())
			{
				A_1.AddValue(global::a.a("ᒹᓛᓎᓟᓒᓎᓠᒻᓘᓠᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.o);
			}
			if (!this.d.b())
			{
				A_1.AddValue(global::a.a("ᒻᓘᓠᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.d);
			}
			if (!this.p.b())
			{
				A_1.AddValue(global::a.a("ᒼᓎᓕᓎᓌᓝᓎᓍᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.p);
			}
			if (!this.q.b())
			{
				A_1.AddValue(global::a.a("ᒼᓎᓕᓎᓌᓝᓎᓍᒲᓗᓊᓌᓝᓒᓟᓎᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.q);
			}
			if (!this.m.b())
			{
				A_1.AddValue(global::a.a("ᒽᓘᓝᓊᓕᒻᓘᓠᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.m);
			}
			if (!this.c.b())
			{
				A_1.AddValue(global::a.a("ᒯᓘᓌᓞᓜᒬᓎᓕᓕᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.c);
			}
			if (this.a != GroupRowVisualStyle.Standard)
			{
				A_1.AddValue(global::a.a("ᒰᓛᓘᓞᓙᒻᓘᓠᒿᓒᓜᓞᓊᓕᒼᓝᓢᓕᓎ"), this.a);
			}
			A_1.AddValue(global::a.a("ᓀᓊᓝᓎᓛᓖᓊᓛᓔᒲᓖᓊᓐᓎ"), this.a);
			if (this.J)
			{
				A_1.AddValue(global::a.a("ᒪᓕᓝᓎᓛᓗᓊᓝᓒᓗᓐᒬᓘᓕᓘᓛᓜ"), this.J);
			}
			if (this.BackgroundImage != null)
			{
				A_1.AddValue(global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒲᓖᓊᓐᓎ"), this.BackgroundImage);
			}
			if (this.a != BackgroundImageDrawMode.Center)
			{
				A_1.AddValue(global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒲᓖᓊᓐᓎᒭᓛᓊᓠᒶᓘᓍᓎ"), this.a);
			}
			if (this.v != -1)
			{
				A_1.AddValue(global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒪᓕᓙᓑᓊᒵᓎᓟᓎᓕ"), this.v);
			}
			if (this.a != AlphaMode.Opaque)
			{
				A_1.AddValue(global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒪᓕᓙᓑᓊᒶᓘᓍᓎ"), this.a);
			}
			if (this.b != AlphaMode.Empty)
			{
				A_1.AddValue(global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒫᓊᓌᓔᒬᓘᓕᓘᓛᒪᓕᓙᓑᓊᒶᓘᓍᓎ"), this.b);
			}
			if (this.c != AlphaMode.Empty)
			{
				A_1.AddValue(global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒯᓘᓛᓎᒬᓘᓕᓘᓛᒪᓕᓙᓑᓊᒶᓘᓍᓎ"), this.c);
			}
			if (this.a != 0f)
			{
				A_1.AddValue(global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒫᓕᓎᓗᓍ"), this.a);
			}
			if (!this.Q)
			{
				A_1.AddValue(global::a.a("ᒯᓕᓊᓝᒫᓘᓛᓍᓎᓛᓜᒲᓗᒱᓎᓊᓍᓎᓛᓜ"), this.Q);
			}
			if (this.b != SystemColors.ControlDark)
			{
				A_1.AddValue(global::a.a("ᒰᓛᓒᓍᒵᓒᓗᓎᒬᓘᓕᓘᓛ"), this.b);
			}
			if (this.GridLineStyle != GridLineStyle.SmallDots)
			{
				A_1.AddValue(global::a.a("ᒰᓛᓒᓍᒵᓒᓗᓎᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.a != SystemColors.ControlDark)
			{
				A_1.AddValue(global::a.a("ᒽᓛᓎᓎᒵᓒᓗᓎᒬᓘᓕᓘᓛ"), this.a);
			}
			if (this.c != SystemColors.Window)
			{
				A_1.AddValue(global::a.a("ᒫᓕᓎᓗᓍᒬᓘᓕᓘᓛ"), this.c);
			}
			if (base.BorderStyle != BorderStyle.SunkenLight3D)
			{
				A_1.AddValue(global::a.a("ᒫᓘᓛᓍᓎᓛᒼᓝᓢᓕᓎ"), base.BorderStyle);
			}
			if (base.ThemedAreas != ThemedArea.All)
			{
				A_1.AddValue(global::a.a("ᒽᓑᓎᓖᓎᓍᒪᓛᓎᓊᓜ"), base.ThemedAreas);
			}
			if (base.ShouldSerializeFlatBorderColor())
			{
				A_1.AddValue(global::a.a("ᒯᓕᓊᓝᒫᓘᓛᓍᓎᓛᒬᓘᓕᓘᓛ"), base.FlatBorderColor);
			}
			if (!base.BackColor.Equals(SystemColors.Window))
			{
				A_1.AddValue(global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛ"), base.BackColor);
			}
			if (JNSDI.b(this) != null && this.Font != JNSDI.b(this).Font)
			{
				A_1.AddValue(global::a.a("ᒯᓘᓗᓝ"), this.Font);
			}
			if (base.ControlStyle.a())
			{
				A_1.AddValue(global::a.a("ᒬᓘᓗᓝᓛᓘᓕᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.R)
			{
				A_1.AddValue(global::a.a("ᒱᓊᓜᒮᓍᓒᓝᓘᓛᓜᒬᓘᓗᓝᓛᓘᓕᒼᓝᓢᓕᓎ"), this.R);
				if (this.a.a())
				{
					A_1.AddValue(global::a.a("ᒮᓍᓒᓝᓘᓛᓜᒬᓘᓗᓝᓛᓘᓕᒼᓝᓢᓕᓎ"), this.a);
				}
			}
			A_1.AddValue(global::a.a("ᒿᓒᓜᓞᓊᓕᒼᓝᓢᓕᓎ"), base.VisualStyle);
			if (base.ShouldSerializeOffice2007ColorScheme())
			{
				A_1.AddValue(global::a.a("ᒸᓏᓏᓒᓌᓎᒛᒙᒙᒠᒬᓘᓕᓘᓛᒼᓌᓑᓎᓖᓎ"), base.Office2007ColorScheme);
			}
			if (base.ShouldSerializeOffice2007CustomColor())
			{
				A_1.AddValue(global::a.a("ᒸᓏᓏᓒᓌᓎᒛᒙᒙᒠᒬᓞᓜᓝᓘᓖᒬᓘᓕᓘᓛ"), base.Office2007CustomColor);
			}
			if (base.VisualStyleAreas.a())
			{
				A_1.AddValue(global::a.a("ᒿᓒᓜᓞᓊᓕᒼᓝᓢᓕᓎᒪᓛᓎᓊᓜ"), base.VisualStyleAreas);
			}
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00004F60 File Offset: 0x00003160
		private new static void a(JanusLayoutReader A_0, string A_1, GridEXFormatStyle A_2)
		{
			A_2.Reset();
			A_0.DeserializeObject(A_1, A_2);
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00004F74 File Offset: 0x00003174
		private new void b(JanusLayoutReader A_1)
		{
			GridEX.a(A_1, global::a.a("ᒽᓊᓋᓕᓎᒱᓎᓊᓍᓎᓛᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.g);
			GridEX.a(A_1, global::a.a("ᒻᓘᓠᓀᓒᓝᓑᒮᓛᓛᓘᓛᓜᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.a);
			GridEX.a(A_1, global::a.a("ᒵᓒᓗᓔᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.b);
			GridEX.a(A_1, global::a.a("ᒪᓕᓝᓎᓛᓗᓊᓝᓒᓗᓐᒻᓘᓠᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.h);
			GridEX.a(A_1, global::a.a("ᒬᓊᓛᓍᒬᓊᓙᓝᓒᓘᓗᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.r);
			GridEX.a(A_1, global::a.a("ᒬᓊᓛᓍᒬᓘᓕᓞᓖᓗᒱᓎᓊᓍᓎᓛᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.s);
			GridEX.a(A_1, global::a.a("ᒯᓒᓕᓝᓎᓛᒻᓘᓠᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.t);
			GridEX.a(A_1, global::a.a("ᒰᓛᓘᓞᓙᒫᓢᒫᓘᓡᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.i);
			GridEX.a(A_1, global::a.a("ᒰᓛᓘᓞᓙᒫᓢᒫᓘᓡᒲᓗᓏᓘᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.j);
			GridEX.a(A_1, global::a.a("ᒰᓛᓘᓞᓙᒻᓘᓠᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.k);
			GridEX.a(A_1, global::a.a("ᒰᓛᓘᓞᓙᒽᓘᓝᓊᓕᒻᓘᓠᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.l);
			GridEX.a(A_1, global::a.a("ᒱᓎᓊᓍᓎᓛᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.f);
			GridEX.a(A_1, global::a.a("ᒻᓘᓠᒱᓎᓊᓍᓎᓛᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.e);
			GridEX.a(A_1, global::a.a("ᒹᓛᓎᓟᓒᓎᓠᒻᓘᓠᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.o);
			GridEX.a(A_1, global::a.a("ᒻᓘᓠᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.d);
			GridEX.a(A_1, global::a.a("ᒼᓎᓕᓎᓌᓝᓎᓍᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.p);
			GridEX.a(A_1, global::a.a("ᒼᓎᓕᓎᓌᓝᓎᓍᒲᓗᓊᓌᓝᓒᓟᓎᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.q);
			GridEX.a(A_1, global::a.a("ᒽᓘᓝᓊᓕᒻᓘᓠᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.m);
			GridEX.a(A_1, global::a.a("ᒯᓘᓌᓞᓜᒬᓎᓕᓕᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.c);
			this.a = (GroupRowVisualStyle)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒰᓛᓘᓞᓙᒻᓘᓠᒿᓒᓜᓞᓊᓕᒼᓝᓢᓕᓎ"), typeof(GroupRowVisualStyle), GroupRowVisualStyle.Standard);
			this.q();
			A_1.DeserializeObject(global::a.a("ᓀᓊᓝᓎᓛᓖᓊᓛᓔᒲᓖᓊᓐᓎ"), this.a);
			this.J = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒪᓕᓝᓎᓛᓗᓊᓝᓒᓗᓐᒬᓘᓕᓘᓛᓜ"), typeof(bool), false);
			this.BackgroundImage = (Image)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒲᓖᓊᓐᓎ"), typeof(Image), null);
			this.a = (BackgroundImageDrawMode)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒲᓖᓊᓐᓎᒭᓛᓊᓠᒶᓘᓍᓎ"), typeof(BackgroundImageDrawMode), BackgroundImageDrawMode.Center);
			this.v = (int)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒪᓕᓙᓑᓊᒵᓎᓟᓎᓕ"), typeof(int), -1);
			this.a = (AlphaMode)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒪᓕᓙᓑᓊᒶᓘᓍᓎ"), typeof(AlphaMode), AlphaMode.Opaque);
			this.b = (AlphaMode)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒫᓊᓌᓔᒬᓘᓕᓘᓛᒪᓕᓙᓑᓊᒶᓘᓍᓎ"), typeof(AlphaMode), AlphaMode.Empty);
			this.c = (AlphaMode)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒯᓘᓛᓎᒬᓘᓕᓘᓛᒪᓕᓙᓑᓊᒶᓘᓍᓎ"), typeof(AlphaMode), AlphaMode.Empty);
			this.a = (float)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒫᓕᓎᓗᓍ"), typeof(float), 0f);
			this.Q = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒯᓕᓊᓝᒫᓘᓛᓍᓎᓛᓜᒲᓗᒱᓎᓊᓍᓎᓛᓜ"), typeof(bool), true);
			this.b = (Color)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒰᓛᓒᓍᒵᓒᓗᓎᒬᓘᓕᓘᓛ"), typeof(Color), SystemColors.ControlDark);
			this.a = (GridLineStyle)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒰᓛᓒᓍᒵᓒᓗᓎᒼᓝᓢᓕᓎ"), typeof(GridLineStyle), GridLineStyle.SmallDots);
			this.a = (Color)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒽᓛᓎᓎᒵᓒᓗᓎᒬᓘᓕᓘᓛ"), typeof(Color), SystemColors.ControlDark);
			this.c = (Color)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒫᓕᓎᓗᓍᒬᓘᓕᓘᓛ"), typeof(Color), SystemColors.Window);
			base.BorderStyle = (BorderStyle)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒫᓘᓛᓍᓎᓛᒼᓝᓢᓕᓎ"), typeof(BorderStyle), BorderStyle.SunkenLight3D);
			base.ThemedAreas = (ThemedArea)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒽᓑᓎᓖᓎᓍᒪᓛᓎᓊᓜ"), typeof(ThemedArea), ThemedArea.All);
			base.FlatBorderColor = (Color)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒯᓕᓊᓝᒫᓘᓛᓍᓎᓛᒬᓘᓕᓘᓛ"), typeof(Color), SystemColors.WindowFrame);
			base.BackColor = (Color)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛ"), typeof(Color), SystemColors.Window);
			Font defaultValue = Control.DefaultFont;
			if (JNSDI.b(this) != null)
			{
				defaultValue = JNSDI.b(this).Font;
			}
			this.Font = (Font)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒯᓘᓗᓝ"), typeof(Font), defaultValue);
			this.a.Reset();
			A_1.DeserializeObject(global::a.a("ᒬᓘᓗᓝᓛᓘᓕᒼᓝᓢᓕᓎ"), this.a);
			this.R = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒱᓊᓜᒮᓍᓒᓝᓘᓛᓜᒬᓘᓗᓝᓛᓘᓕᒼᓝᓢᓕᓎ"), typeof(bool), false);
			this.a.Reset();
			A_1.DeserializeObject(global::a.a("ᒮᓍᓒᓝᓘᓛᓜᒬᓘᓗᓝᓛᓘᓕᒼᓝᓢᓕᓎ"), this.a);
			PropertyValue propertyValue = A_1[global::a.a("ᒿᓒᓜᓞᓊᓕᒼᓝᓢᓕᓎ")];
			if (propertyValue != null)
			{
				base.VisualStyle = (VisualStyle)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒿᓒᓜᓞᓊᓕᒼᓝᓢᓕᓎ"), typeof(VisualStyle), VisualStyle.Standard);
			}
			propertyValue = A_1[global::a.a("ᒸᓏᓏᓒᓌᓎᒛᒙᒙᒠᒬᓘᓕᓘᓛᒼᓌᓑᓎᓖᓎ")];
			if (propertyValue != null)
			{
				base.Office2007ColorScheme = (Office2007ColorScheme)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒸᓏᓏᓒᓌᓎᒛᒙᒙᒠᒬᓘᓕᓘᓛᒼᓌᓑᓎᓖᓎ"), typeof(Office2007ColorScheme), Office2007ColorScheme.Default);
			}
			propertyValue = A_1[global::a.a("ᒸᓏᓏᓒᓌᓎᒛᒙᒙᒠᒬᓞᓜᓝᓘᓖᒬᓘᓕᓘᓛ")];
			if (propertyValue != null)
			{
				base.Office2007CustomColor = (Color)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒸᓏᓏᓒᓌᓎᒛᒙᒙᒠᒬᓞᓜᓝᓘᓖᒬᓘᓕᓘᓛ"), typeof(Color), Color.Empty);
			}
			propertyValue = A_1[global::a.a("ᒿᓒᓜᓞᓊᓕᒼᓝᓢᓕᓎᒪᓛᓎᓊᓜ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(base.VisualStyleAreas);
				return;
			}
			base.VisualStyleAreas.a();
		}

		// Token: 0x0600006B RID: 107 RVA: 0x000055FC File Offset: 0x000037FC
		private void c(JanusLayoutReader A_1)
		{
			if (this.RootTable != null && this.a != null)
			{
				for (int i = 0; i < this.a.Cells.Count; i++)
				{
					object obj = JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒯᓒᓕᓝᓎᓛᒬᓎᓕᓕ") + i, typeof(string), null);
					if (obj != null)
					{
						if (this.a.Cells[i].Column.Type != null && this.a.Cells[i].Column.CompareTarget == ColumnCompareTarget.Value)
						{
							obj = PropertyValue.ConvertValue((string)obj, this.a.Cells[i].Column.Type);
						}
						this.a.Cells[i].a(obj, true);
						this.L = false;
					}
				}
			}
		}

		// Token: 0x0600006C RID: 108 RVA: 0x000056F0 File Offset: 0x000038F0
		private void g(JanusLayoutWriter A_1)
		{
			if (this.RootTable != null && this.a != null)
			{
				foreach (object obj in ((IEnumerable)this.a.Cells))
				{
					GridEXCell gridEXCell = (GridEXCell)obj;
					if (gridEXCell.Value != null && gridEXCell.Text.Length > 0)
					{
						A_1.AddValue(global::a.a("ᒯᓒᓕᓝᓎᓛᒬᓎᓕᓕ") + gridEXCell.Column.Index, gridEXCell.Value);
					}
				}
			}
		}

		// Token: 0x0600006D RID: 109 RVA: 0x0000579C File Offset: 0x0000399C
		private void h(JanusLayoutWriter A_1)
		{
			if (this.BoundMode != BoundMode.Bound)
			{
				A_1.AddValue(global::a.a("ᒫᓘᓞᓗᓍᒶᓘᓍᓎ"), this.BoundMode);
			}
			if (this.a != InvalidValueAction.DiscardChanges)
			{
				A_1.AddValue(global::a.a("ᒲᓗᓟᓊᓕᓒᓍᒿᓊᓕᓞᓎᒪᓌᓝᓒᓘᓗ"), this.a);
			}
			if (!this.W)
			{
				A_1.AddValue(global::a.a("ᒼᓑᓘᓠᒮᓛᓛᓘᓛᓜ"), this.W);
			}
			if (this.a != UpdateMode.RowUpdate)
			{
				A_1.AddValue(global::a.a("ᒾᓙᓍᓊᓝᓎᒶᓘᓍᓎ"), this.a);
			}
			if (this.a != IncrementalSearchMode.None)
			{
				A_1.AddValue(global::a.a("ᒲᓗᓌᓛᓎᓖᓎᓗᓝᓊᓕᒼᓎᓊᓛᓌᓑᒶᓘᓍᓎ"), this.a);
			}
			if (this.AllowAddNew != InheritableBoolean.False)
			{
				A_1.AddValue(global::a.a("ᒪᓕᓕᓘᓠᒪᓍᓍᒷᓎᓠ"), this.AllowAddNew);
			}
			if (!this.AllowCardSizing)
			{
				A_1.AddValue(global::a.a("ᒪᓕᓕᓘᓠᒬᓊᓛᓍᒼᓒᓣᓒᓗᓐ"), this.G);
			}
			if (!this.P)
			{
				A_1.AddValue(global::a.a("ᒪᓕᓕᓘᓠᒬᓘᓕᓞᓖᓗᒭᓛᓊᓐ"), this.P);
			}
			if (this.d != InheritableBoolean.False)
			{
				A_1.AddValue(global::a.a("ᒪᓕᓕᓘᓠᒭᓎᓕᓎᓝᓎ"), this.d);
			}
			if (this.e != InheritableBoolean.True)
			{
				A_1.AddValue(global::a.a("ᒪᓕᓕᓘᓠᒮᓍᓒᓝ"), this.e);
			}
			if (this.b != InheritableBoolean.False)
			{
				A_1.AddValue(global::a.a("ᒪᓕᓕᓘᓠᒻᓎᓖᓘᓟᓎᒬᓘᓕᓞᓖᓗᓜ"), this.b);
			}
			if (this.B)
			{
				A_1.AddValue(global::a.a("ᒪᓞᓝᓘᒮᓍᓒᓝ"), this.B);
			}
			if (!this.F)
			{
				A_1.AddValue(global::a.a("ᒪᓞᓝᓘᓖᓊᓝᓒᓌᒼᓘᓛᓝ"), this.F);
			}
			if (this.b != string.Empty)
			{
				A_1.AddValue(global::a.a("ᒬᓊᓛᓍᒬᓊᓙᓝᓒᓘᓗᒹᓛᓎᓏᓒᓡ"), this.b);
			}
			if (!this.D)
			{
				A_1.AddValue(global::a.a("ᒬᓊᓛᓍᒫᓘᓛᓍᓎᓛᓜ"), this.D);
			}
			if (!this.I)
			{
				A_1.AddValue(global::a.a("ᒬᓊᓛᓍᒱᓎᓊᓍᓎᓛᓜ"), this.I);
			}
			if (this.s != 12)
			{
				A_1.AddValue(global::a.a("ᒬᓊᓛᓍᒼᓙᓊᓌᓒᓗᓐ"), this.s);
			}
			if (this.t != 0)
			{
				A_1.AddValue(global::a.a("ᒬᓊᓛᓍᒲᓗᓗᓎᓛᒼᓙᓊᓌᓒᓗᓐ"), this.t);
			}
			if (this.a != CardViewGridlines.None)
			{
				A_1.AddValue(global::a.a("ᒬᓊᓛᓍᒿᓒᓎᓠᒰᓛᓒᓍᓕᓒᓗᓎᓜ"), this.a);
			}
			if (this.r != 250)
			{
				A_1.AddValue(global::a.a("ᒬᓊᓛᓍᓀᓒᓍᓝᓑ"), this.r);
			}
			if (this.a != CellToolTip.UseCellToolTipText)
			{
				A_1.AddValue(global::a.a("ᒬᓎᓕᓕᒽᓘᓘᓕᒽᓒᓙ"), this.a);
			}
			if (this.c != global::a.a(""))
			{
				A_1.AddValue(global::a.a("ᒬᓎᓕᓕᒽᓘᓘᓕᒽᓒᓙᒽᓎᓡᓝ"), this.c);
			}
			if (this.M)
			{
				A_1.AddValue(global::a.a("ᒬᓘᓕᓞᓖᓗᒪᓞᓝᓘᒻᓎᓜᓒᓣᓎ"), this.M);
			}
			if (this.f != InheritableBoolean.True)
			{
				A_1.AddValue(global::a.a("ᒬᓘᓕᓞᓖᓗᒱᓎᓊᓍᓎᓛᓜ"), this.f);
			}
			if (this.g != InheritableBoolean.True)
			{
				A_1.AddValue(global::a.a("ᒬᓘᓕᓞᓖᓗᒼᓎᓝᒱᓎᓊᓍᓎᓛᓜ"), this.g);
			}
			if (!this.N)
			{
				A_1.AddValue(global::a.a("ᒬᓘᓗᓝᓒᓗᓞᓘᓞᓜᒼᓌᓛᓘᓕᓕ"), this.N);
			}
			if (this.O)
			{
				A_1.AddValue(global::a.a("ᒮᓖᓙᓝᓢᒻᓘᓠᓜ"), this.O);
			}
			if (!this.y)
			{
				A_1.AddValue(global::a.a("ᒮᓟᓎᓗᓝᒮᓛᓛᓘᓛᒱᓊᓗᓍᓕᓒᓗᓐ"), this.y);
			}
			if (!this.H)
			{
				A_1.AddValue(global::a.a("ᒮᓡᓙᓊᓗᓍᓊᓋᓕᓎᒬᓊᓛᓍᓜ"), this.H);
			}
			if (this.i != InheritableBoolean.True)
			{
				A_1.AddValue(global::a.a("ᒮᓡᓙᓊᓗᓍᓊᓋᓕᓎᒰᓛᓘᓞᓙᓜ"), this.i);
			}
			if (this.a != FilterMode.None)
			{
				A_1.AddValue(global::a.a("ᒯᓒᓕᓝᓎᓛᒶᓘᓍᓎ"), this.a);
			}
			if (this.a != FocusStyle.Dotted)
			{
				A_1.AddValue(global::a.a("ᒯᓘᓌᓞᓜᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.x != 0)
			{
				A_1.AddValue(global::a.a("ᒯᓛᓘᓣᓎᓗᒬᓘᓕᓞᓖᓗᓜ"), this.x);
			}
			if (this.a != GridLines.Both)
			{
				A_1.AddValue(global::a.a("ᒰᓛᓒᓍᒵᓒᓗᓎᓜ"), this.a);
			}
			if (!this.q)
			{
				A_1.AddValue(global::a.a("ᒰᓛᓘᓞᓙᒫᓢᒫᓘᓡᒿᓒᓜᓒᓋᓕᓎ"), this.q);
			}
			if (this.q != 16)
			{
				A_1.AddValue(global::a.a("ᒰᓛᓘᓞᓙᒲᓗᓍᓎᓗᓝ"), this.q);
			}
			if (this.GroupMode != GroupMode.Expanded)
			{
				A_1.AddValue(global::a.a("ᒰᓛᓘᓞᓙᒶᓘᓍᓎ"), this.GroupMode);
			}
			if (this.GroupTotals != GroupTotals.Never)
			{
				A_1.AddValue(global::a.a("ᒰᓛᓘᓞᓙᒽᓘᓝᓊᓕᓜ"), this.GroupTotals);
			}
			if (this.a != InheritableBoolean.False)
			{
				A_1.AddValue(global::a.a("ᒱᓒᓍᓎᒬᓘᓕᓞᓖᓗᓜᓀᓑᓎᓗᒰᓛᓘᓞᓙᓎᓍ"), this.a);
			}
			if (this.a != HideSelection.HideSelection)
			{
				A_1.AddValue(global::a.a("ᒱᓒᓍᓎᒼᓎᓕᓎᓌᓝᓒᓘᓗ"), this.a);
			}
			if (this.s)
			{
				A_1.AddValue(global::a.a("ᒱᓒᓎᓛᓊᓛᓌᓑᓒᓌᓊᓕ"), this.s);
			}
			if (this.p != 18)
			{
				A_1.AddValue(global::a.a("ᒲᓗᓍᓎᓗᓝ"), this.p);
			}
			if (this.NewRowPosition != NewRowPosition.TopRow)
			{
				A_1.AddValue(global::a.a("ᒷᓎᓠᒻᓘᓠᒹᓘᓜᓒᓝᓒᓘᓗ"), this.NewRowPosition);
			}
			if (this.h != InheritableBoolean.True)
			{
				A_1.AddValue(global::a.a("ᒻᓎᓙᓎᓊᓝᒱᓎᓊᓍᓎᓛᓜ"), this.h);
			}
			if (this.c != InheritableBoolean.False)
			{
				A_1.AddValue(global::a.a("ᒻᓘᓠᒱᓎᓊᓍᓎᓛᓜ"), this.c);
			}
			if (this.a != SelectionMode.SingleSelection)
			{
				A_1.AddValue(global::a.a("ᒼᓎᓕᓎᓌᓝᓒᓘᓗᒶᓘᓍᓎ"), this.a);
			}
			if (!this.E)
			{
				A_1.AddValue(global::a.a("ᒼᓑᓘᓠᒮᓖᓙᓝᓢᒯᓒᓎᓕᓍᓜ"), this.E);
			}
			if (this.u != 4)
			{
				A_1.AddValue(global::a.a("ᒽᓊᓋᓕᓎᒼᓙᓊᓌᓒᓗᓐ"), this.u);
			}
			if (this.TotalRow != InheritableBoolean.False)
			{
				A_1.AddValue(global::a.a("ᒽᓘᓝᓊᓕᒻᓘᓠ"), this.TotalRow);
			}
			if (!this.r)
			{
				A_1.AddValue(global::a.a("ᒽᓛᓎᓎᒵᓒᓗᓎᓜ"), this.r);
			}
			if (this.a != View.TableView)
			{
				A_1.AddValue(global::a.a("ᒿᓒᓎᓠ"), this.a);
			}
			if (base.RecordNavigator)
			{
				A_1.AddValue(global::a.a("ᒻᓎᓌᓘᓛᓍᒷᓊᓟᓒᓐᓊᓝᓘᓛ"), base.RecordNavigator);
			}
			if (base.ScrollBars != ScrollBars.Automatic)
			{
				A_1.AddValue(global::a.a("ᒼᓌᓛᓘᓕᓕᒫᓊᓛᓜ"), base.ScrollBars);
			}
			if (this.a != TabKeyBehavior.ColumnNavigation)
			{
				A_1.AddValue(global::a.a("ᒽᓊᓋᒴᓎᓢᒫᓎᓑᓊᓟᓒᓘᓛ"), this.a);
			}
			if (this.a != EnterKeyBehavior.NextRow)
			{
				A_1.AddValue(global::a.a("ᒮᓗᓝᓎᓛᒴᓎᓢᒫᓎᓑᓊᓟᓒᓘᓛ"), this.a);
			}
			if (!this.S)
			{
				A_1.AddValue(global::a.a("ᒪᓌᓌᓎᓙᓝᓜᒮᓜᓌᓊᓙᓎ"), this.S);
			}
			if (this.j != InheritableBoolean.False)
			{
				A_1.AddValue(global::a.a("ᒽᓊᓋᓕᓎᒱᓎᓊᓍᓎᓛᓜ"), this.j);
			}
			if (!this.U)
			{
				A_1.AddValue(global::a.a("ᒾᓙᓍᓊᓝᓎᒸᓗᒵᓎᓊᓟᓎ"), this.U);
			}
			if (this.V)
			{
				A_1.AddValue(global::a.a("ᒭᓎᓕᓊᓢᒮᓍᓒᓝᓒᓘᓗᒸᓗᒬᓕᓒᓌᓔ"), this.V);
			}
			if (this.a != CellSelectionMode.EntireRow)
			{
				A_1.AddValue(global::a.a("ᒬᓎᓕᓕᒼᓎᓕᓎᓌᓝᓒᓘᓗᒶᓘᓍᓎ"), this.a);
			}
			if (this.a.a())
			{
				A_1.AddValue(global::a.a("ᒫᓞᓒᓕᓝᒲᓗᒽᓎᓡᓝᓜ"), this.a);
			}
			if (this.AllowChildTableGroups)
			{
				A_1.AddValue(global::a.a("ᒪᓕᓕᓘᓠᒬᓑᓒᓕᓍᒽᓊᓋᓕᓎᒰᓛᓘᓞᓙᓜ"), this.AllowChildTableGroups);
			}
			if (this.DynamicFiltering)
			{
				A_1.AddValue(global::a.a("ᒭᓢᓗᓊᓖᓒᓌᒯᓒᓕᓝᓎᓛᓒᓗᓐ"), this.DynamicFiltering);
			}
			if (this.a != TotalRowPosition.BottomScrollable)
			{
				A_1.AddValue(global::a.a("ᒽᓘᓝᓊᓕᒻᓘᓠᒹᓘᓜᓒᓝᓒᓘᓗ"), this.a);
			}
			if (this.a != RowHeaderContent.RowHeaderText)
			{
				A_1.AddValue(global::a.a("ᒻᓘᓠᒱᓎᓊᓍᓎᓛᒬᓘᓗᓝᓎᓗᓝ"), this.a);
			}
			if (this.RowCheckStateBehavior != RowCheckStateBehavior.CheckIndividualRows)
			{
				A_1.AddValue(global::a.a("ᒻᓘᓠᒬᓑᓎᓌᓔᒼᓝᓊᓝᓎᒫᓎᓑᓊᓟᓒᓘᓛ"), this.RowCheckStateBehavior);
			}
			if (this.ad)
			{
				A_1.AddValue(global::a.a("ᒾᓜᓎᒰᓛᓘᓞᓙᒻᓘᓠᒼᓎᓕᓎᓌᓝᓘᓛ"), this.ad);
			}
			if (!this.ae)
			{
				A_1.AddValue(global::a.a("ᒼᓎᓕᓎᓌᓝᒸᓗᒮᓡᓙᓊᓗᓍ"), this.ae);
			}
			if (this.a != ColumnAutoSizeMode.AllCellsAndHeader)
			{
				A_1.AddValue(global::a.a("ᒬᓘᓕᓞᓖᓗᒪᓞᓝᓘᒼᓒᓣᓎᒶᓘᓍᓎ"), this.a);
			}
			if (this.a != FilterRowButtonStyle.ClearButton)
			{
				A_1.AddValue(global::a.a("ᒯᓒᓕᓝᓎᓛᒻᓘᓠᒫᓞᓝᓝᓘᓗᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.a != FilterConditionOperator.Default)
			{
				A_1.AddValue(global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒯᓒᓕᓝᓎᓛᒻᓘᓠᒬᓘᓖᓙᓊᓛᓒᓜᓘᓗ"), this.a);
			}
			if (this.a != FilterRowUpdateMode.Default)
			{
				A_1.AddValue(global::a.a("ᒯᓒᓕᓝᓎᓛᒻᓘᓠᒾᓙᓍᓊᓝᓎᒶᓘᓍᓎ"), this.a);
			}
		}

		// Token: 0x0600006E RID: 110 RVA: 0x000061B4 File Offset: 0x000043B4
		private void d(JanusLayoutReader A_1)
		{
			this.BoundMode = (BoundMode)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒫᓘᓞᓗᓍᒶᓘᓍᓎ"), typeof(BoundMode), BoundMode.Bound);
			this.ad = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒾᓜᓎᒰᓛᓘᓞᓙᒻᓘᓠᒼᓎᓕᓎᓌᓝᓘᓛ"), typeof(bool), false);
			this.RowCheckStateBehavior = (RowCheckStateBehavior)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒻᓘᓠᒬᓑᓎᓌᓔᒼᓝᓊᓝᓎᒫᓎᓑᓊᓟᓒᓘᓛ"), typeof(RowCheckStateBehavior), RowCheckStateBehavior.CheckIndividualRows);
			this.a = (RowHeaderContent)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒻᓘᓠᒱᓎᓊᓍᓎᓛᒬᓘᓗᓝᓎᓗᓝ"), typeof(RowHeaderContent), RowHeaderContent.RowHeaderText);
			this.DynamicFiltering = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒭᓢᓗᓊᓖᓒᓌᒯᓒᓕᓝᓎᓛᓒᓗᓐ"), typeof(bool), false);
			this.a = (InvalidValueAction)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒲᓗᓟᓊᓕᓒᓍᒿᓊᓕᓞᓎᒪᓌᓝᓒᓘᓗ"), typeof(InvalidValueAction), InvalidValueAction.DiscardChanges);
			this.W = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒼᓑᓘᓠᒮᓛᓛᓘᓛᓜ"), typeof(bool), true);
			this.a = (UpdateMode)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒾᓙᓍᓊᓝᓎᒶᓘᓍᓎ"), typeof(UpdateMode), UpdateMode.RowUpdate);
			this.a = (IncrementalSearchMode)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒲᓗᓌᓛᓎᓖᓎᓗᓝᓊᓕᒼᓎᓊᓛᓌᓑᒶᓘᓍᓎ"), typeof(IncrementalSearchMode), IncrementalSearchMode.None);
			this.AllowAddNew = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒪᓕᓕᓘᓠᒪᓍᓍᒷᓎᓠ"), typeof(InheritableBoolean), InheritableBoolean.False);
			this.AllowCardSizing = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒪᓕᓕᓘᓠᒬᓊᓛᓍᒼᓒᓣᓒᓗᓐ"), typeof(bool), true);
			this.P = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒪᓕᓕᓘᓠᒬᓘᓕᓞᓖᓗᒭᓛᓊᓐ"), typeof(bool), true);
			this.d = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒪᓕᓕᓘᓠᒭᓎᓕᓎᓝᓎ"), typeof(InheritableBoolean), InheritableBoolean.False);
			this.e = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒪᓕᓕᓘᓠᒮᓍᓒᓝ"), typeof(InheritableBoolean), InheritableBoolean.True);
			this.b = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒪᓕᓕᓘᓠᒻᓎᓖᓘᓟᓎᒬᓘᓕᓞᓖᓗᓜ"), typeof(InheritableBoolean), InheritableBoolean.False);
			this.B = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒪᓞᓝᓘᒮᓍᓒᓝ"), typeof(bool), false);
			this.F = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒪᓞᓝᓘᓖᓊᓝᓒᓌᒼᓘᓛᓝ"), typeof(bool), true);
			this.b = (string)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒬᓊᓛᓍᒬᓊᓙᓝᓒᓘᓗᒹᓛᓎᓏᓒᓡ"), typeof(string), string.Empty);
			this.D = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒬᓊᓛᓍᒫᓘᓛᓍᓎᓛᓜ"), typeof(bool), true);
			this.I = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒬᓊᓛᓍᒱᓎᓊᓍᓎᓛᓜ"), typeof(bool), true);
			this.s = (int)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒬᓊᓛᓍᒼᓙᓊᓌᓒᓗᓐ"), typeof(int), 12);
			this.t = (int)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒬᓊᓛᓍᒲᓗᓗᓎᓛᒼᓙᓊᓌᓒᓗᓐ"), typeof(int), 0);
			this.r = (int)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒬᓊᓛᓍᓀᓒᓍᓝᓑ"), typeof(int), 250);
			this.a = (CardViewGridlines)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒬᓊᓛᓍᒿᓒᓎᓠᒰᓛᓒᓍᓕᓒᓗᓎᓜ"), typeof(CardViewGridlines), CardViewGridlines.None);
			this.a = (CellToolTip)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒬᓎᓕᓕᒽᓘᓘᓕᒽᓒᓙ"), typeof(CellToolTip), CellToolTip.UseCellToolTipText);
			this.c = (string)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒬᓎᓕᓕᒽᓘᓘᓕᒽᓒᓙᒽᓎᓡᓝ"), typeof(string), global::a.a(""));
			this.M = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒬᓘᓕᓞᓖᓗᒪᓞᓝᓘᒻᓎᓜᓒᓣᓎ"), typeof(bool), false);
			this.f = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒬᓘᓕᓞᓖᓗᒱᓎᓊᓍᓎᓛᓜ"), typeof(InheritableBoolean), InheritableBoolean.True);
			this.g = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒬᓘᓕᓞᓖᓗᒼᓎᓝᒱᓎᓊᓍᓎᓛᓜ"), typeof(InheritableBoolean), InheritableBoolean.True);
			this.N = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒬᓘᓗᓝᓒᓗᓞᓘᓞᓜᒼᓌᓛᓘᓕᓕ"), typeof(bool), true);
			this.O = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒮᓖᓙᓝᓢᒻᓘᓠᓜ"), typeof(bool), false);
			this.y = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒮᓟᓎᓗᓝᒮᓛᓛᓘᓛᒱᓊᓗᓍᓕᓒᓗᓐ"), typeof(bool), true);
			this.H = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒮᓡᓙᓊᓗᓍᓊᓋᓕᓎᒬᓊᓛᓍᓜ"), typeof(bool), true);
			this.i = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒮᓡᓙᓊᓗᓍᓊᓋᓕᓎᒰᓛᓘᓞᓙᓜ"), typeof(InheritableBoolean), InheritableBoolean.True);
			this.a = (FilterMode)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒯᓒᓕᓝᓎᓛᒶᓘᓍᓎ"), typeof(FilterMode), FilterMode.None);
			this.c((string)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒯᓒᓕᓝᓎᓛᒻᓘᓠᒲᓗᓏᓘᒽᓎᓡᓝ"), typeof(string), global::a.a("")));
			this.a = (FocusStyle)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒯᓘᓌᓞᓜᒼᓝᓢᓕᓎ"), typeof(FocusStyle), FocusStyle.Dotted);
			this.x = (int)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒯᓛᓘᓣᓎᓗᒬᓘᓕᓞᓖᓗᓜ"), typeof(int), 0);
			this.a = (GridLines)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒰᓛᓒᓍᒵᓒᓗᓎᓜ"), typeof(GridLines), GridLines.Both);
			this.q = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒰᓛᓘᓞᓙᒫᓢᒫᓘᓡᒿᓒᓜᓒᓋᓕᓎ"), typeof(bool), true);
			this.q = (int)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒰᓛᓘᓞᓙᒲᓗᓍᓎᓗᓝ"), typeof(int), 16);
			this.GroupMode = (GroupMode)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒰᓛᓘᓞᓙᒶᓘᓍᓎ"), typeof(GroupMode), GroupMode.Expanded);
			this.GroupTotals = (GroupTotals)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒰᓛᓘᓞᓙᒽᓘᓝᓊᓕᓜ"), typeof(GroupTotals), GroupTotals.Never);
			this.a = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒱᓒᓍᓎᒬᓘᓕᓞᓖᓗᓜᓀᓑᓎᓗᒰᓛᓘᓞᓙᓎᓍ"), typeof(InheritableBoolean), InheritableBoolean.False);
			this.a = (HideSelection)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒱᓒᓍᓎᒼᓎᓕᓎᓌᓝᓒᓘᓗ"), typeof(HideSelection), HideSelection.HideSelection);
			this.s = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒱᓒᓎᓛᓊᓛᓌᓑᓒᓌᓊᓕ"), typeof(bool), false);
			this.p = (int)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒲᓗᓍᓎᓗᓝ"), typeof(int), 18);
			this.NewRowPosition = (NewRowPosition)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒷᓎᓠᒻᓘᓠᒹᓘᓜᓒᓝᓒᓘᓗ"), typeof(NewRowPosition), NewRowPosition.TopRow);
			this.a = (TotalRowPosition)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒽᓘᓝᓊᓕᒻᓘᓠᒹᓘᓜᓒᓝᓒᓘᓗ"), typeof(TotalRowPosition), TotalRowPosition.BottomScrollable);
			this.b((string)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒻᓎᓌᓘᓛᓍᒷᓊᓟᓒᓐᓊᓝᓘᓛᒽᓎᓡᓝ"), typeof(string), global::a.a("ᒻᓎᓌᓘᓛᓍᒣᓥᓘᓏ")));
			this.h = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒻᓎᓙᓎᓊᓝᒱᓎᓊᓍᓎᓛᓜ"), typeof(InheritableBoolean), InheritableBoolean.True);
			this.c = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒻᓘᓠᒱᓎᓊᓍᓎᓛᓜ"), typeof(InheritableBoolean), InheritableBoolean.False);
			this.a = (SelectionMode)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒼᓎᓕᓎᓌᓝᓒᓘᓗᒶᓘᓍᓎ"), typeof(SelectionMode), SelectionMode.SingleSelection);
			this.E = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒼᓑᓘᓠᒮᓖᓙᓝᓢᒯᓒᓎᓕᓍᓜ"), typeof(bool), true);
			this.u = (int)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒽᓊᓋᓕᓎᒼᓙᓊᓌᓒᓗᓐ"), typeof(int), 4);
			this.TotalRow = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒽᓘᓝᓊᓕᒻᓘᓠ"), typeof(InheritableBoolean), InheritableBoolean.False);
			this.r = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒽᓛᓎᓎᒵᓒᓗᓎᓜ"), typeof(bool), true);
			this.a = (View)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒿᓒᓎᓠ"), typeof(View), View.TableView);
			base.RecordNavigator = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒻᓎᓌᓘᓛᓍᒷᓊᓟᓒᓐᓊᓝᓘᓛ"), typeof(bool), false);
			base.ScrollBars = (ScrollBars)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒼᓌᓛᓘᓕᓕᒫᓊᓛᓜ"), typeof(ScrollBars), ScrollBars.Automatic);
			this.a = (TabKeyBehavior)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒽᓊᓋᒴᓎᓢᒫᓎᓑᓊᓟᓒᓘᓛ"), typeof(TabKeyBehavior), TabKeyBehavior.ColumnNavigation);
			this.a = (EnterKeyBehavior)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒮᓗᓝᓎᓛᒴᓎᓢᒫᓎᓑᓊᓟᓒᓘᓛ"), typeof(EnterKeyBehavior), EnterKeyBehavior.NextRow);
			this.S = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒪᓌᓌᓎᓙᓝᓜᒮᓜᓌᓊᓙᓎ"), typeof(bool), true);
			this.a = (ImageSource)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒲᓖᓊᓐᓎᒼᓘᓞᓛᓌᓎ"), typeof(ImageSource), ImageSource.ExternalImageList);
			this.j = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒽᓊᓋᓕᓎᒱᓎᓊᓍᓎᓛᓜ"), typeof(InheritableBoolean), InheritableBoolean.False);
			this.U = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒾᓙᓍᓊᓝᓎᒸᓗᒵᓎᓊᓟᓎ"), typeof(bool), true);
			this.V = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒭᓎᓕᓊᓢᒮᓍᓒᓝᓒᓘᓗᒸᓗᒬᓕᓒᓌᓔ"), typeof(bool), false);
			this.a = (CellSelectionMode)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒬᓎᓕᓕᒼᓎᓕᓎᓌᓝᓒᓘᓗᒶᓘᓍᓎ"), typeof(CellSelectionMode), CellSelectionMode.EntireRow);
			this.AllowChildTableGroups = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒪᓕᓕᓘᓠᒬᓑᓒᓕᓍᒽᓊᓋᓕᓎᒰᓛᓘᓞᓙᓜ"), typeof(bool), false);
			this.ae = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒼᓎᓕᓎᓌᓝᒸᓗᒮᓡᓙᓊᓗᓍ"), typeof(bool), true);
			this.ColumnAutoSizeMode = (ColumnAutoSizeMode)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒬᓘᓕᓞᓖᓗᒪᓞᓝᓘᒼᓒᓣᓎᒶᓘᓍᓎ"), typeof(ColumnAutoSizeMode), ColumnAutoSizeMode.AllCellsAndHeader);
			this.a = (FilterRowUpdateMode)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒯᓒᓕᓝᓎᓛᒻᓘᓠᒾᓙᓍᓊᓝᓎᒶᓘᓍᓎ"), typeof(FilterRowUpdateMode), FilterRowUpdateMode.Default);
			this.a = (FilterRowButtonStyle)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒯᓒᓕᓝᓎᓛᒻᓘᓠᒫᓞᓝᓝᓘᓗᒼᓝᓢᓕᓎ"), typeof(FilterRowButtonStyle), FilterRowButtonStyle.ClearButton);
			this.a = (FilterConditionOperator)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒯᓒᓕᓝᓎᓛᒻᓘᓠᒬᓘᓖᓙᓊᓛᓒᓜᓘᓗ"), typeof(FilterConditionOperator), FilterConditionOperator.Default);
			PropertyValue propertyValue = A_1[global::a.a("ᒫᓞᓒᓕᓝᒲᓗᒽᓎᓡᓝᓜ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.BuiltInTexts);
			}
			else
			{
				this.a.Reset();
			}
			this.bf();
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00006E74 File Offset: 0x00005074
		internal new bool b()
		{
			return this.a;
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00006E7C File Offset: 0x0000507C
		void ISupportInitialize.BeginInit()
		{
			this.a = true;
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00006E88 File Offset: 0x00005088
		void ISupportInitialize.EndInit()
		{
			if (this.a)
			{
				this.a = false;
				this.a = this.a.b();
				if (this.a != null && this.a != this.b)
				{
					this.a.a(this);
					this.l();
				}
				this.bl();
				this.OnLayoutLoad(EventArgs.Empty);
				this.m();
				this.a(this.b, this.a, true);
				this.V();
			}
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00006F10 File Offset: 0x00005110
		protected override void Dispose(bool disposing)
		{
			if (this.SaveSettings && !base.DesignMode)
			{
				this.SaveComponentSettings();
			}
			if (disposing)
			{
				this.aC();
				if (this.a != null)
				{
					this.a.Dispose();
					this.a = null;
				}
				foreach (object obj in this.a)
				{
					GridEXDropDown gridEXDropDown = (GridEXDropDown)obj;
					gridEXDropDown.Dispose();
				}
				if (this.a != null)
				{
					this.a.Close();
				}
				if (this.a != null)
				{
					this.a.a();
				}
				if (this.b != null)
				{
					this.b.Dispose();
					this.b = null;
				}
				this.d(null);
				this.DataSource = null;
				this.a.b();
				base.Controls.Clear();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00007010 File Offset: 0x00005210
		internal void c()
		{
			if (this.d != null)
			{
				this.d.a = null;
				this.d = null;
			}
			if (this.f != null)
			{
				this.f.a = null;
				this.f = null;
			}
			if (this.e != null)
			{
				this.e.a = null;
				this.e = null;
			}
			if (this.h != null)
			{
				this.h.a = null;
				this.h = null;
			}
			if (this.i != null)
			{
				this.i.a = null;
				this.i = null;
			}
			if (this.j != null)
			{
				this.j.a = null;
				this.j = null;
			}
			if (this.k != null)
			{
				this.k.a = null;
				this.k = null;
			}
			if (this.l != null)
			{
				this.l.a = null;
				this.l = null;
			}
			if (this.m != null)
			{
				this.m.a = null;
				this.m = null;
			}
			if (this.n != null)
			{
				this.n.a = null;
				this.n = null;
			}
			if (this.o != null)
			{
				this.o.a = null;
				this.o = null;
			}
			if (this.p != null)
			{
				this.p.a = null;
				this.p = null;
			}
			if (this.q != null)
			{
				this.q.a = null;
				this.q = null;
			}
			if (this.r != null)
			{
				this.r.a = null;
				this.r = null;
			}
			if (this.s != null)
			{
				this.s.a = null;
				this.s = null;
			}
			if (this.t != null)
			{
				this.t.a = null;
				this.t = null;
			}
			if (this.b != null)
			{
				this.b.a = null;
				this.b = null;
			}
			if (this.a != null)
			{
				this.a.a = null;
				this.a = null;
			}
			if (this.g != null)
			{
				this.g.a = null;
				this.g = null;
			}
			if (this.c != null)
			{
				this.c.a = null;
				this.c = null;
			}
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00007239 File Offset: 0x00005439
		private new void d()
		{
			base.Size = new Size(400, 376);
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00007250 File Offset: 0x00005450
		internal new Image a(int A_1)
		{
			return this.c(A_1);
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000076 RID: 118 RVA: 0x00007259 File Offset: 0x00005459
		protected CurrencyManager CurrencyManager
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00007261 File Offset: 0x00005461
		internal CurrencyManager e()
		{
			return this.a;
		}

		// Token: 0x06000078 RID: 120 RVA: 0x0000726C File Offset: 0x0000546C
		internal new void a(CurrencyManager A_1)
		{
			bool flag = false;
			if (this.a != A_1)
			{
				if (this.a != null && this.b)
				{
					this.a.PositionChanged -= this.a;
					this.a.ItemChanged -= this.a;
				}
				this.a = A_1;
				if (this.a != null)
				{
					if (this.BoundMode == BoundMode.Bound)
					{
						this.c = true;
						this.a.BindableRootList = new JNSCT(this.a);
						this.c = false;
						this.a.PositionChanged += this.a;
						this.a.ItemChanged += this.a;
						this.b = true;
						flag = true;
					}
				}
				else
				{
					this.a.BindableRootList = null;
				}
				this.m();
				if (this.a != null)
				{
					this.a.Enabled = (this.a != null);
				}
				if (flag)
				{
					this.f();
				}
			}
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00007373 File Offset: 0x00005573
		private void f()
		{
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00007378 File Offset: 0x00005578
		private void g()
		{
			if (!this.A && this.z && this.CurrencyManager != null)
			{
				if (this.a.Position == -1)
				{
					if (this.a.AllowAddNew)
					{
						this.MoveToNewRecord();
						return;
					}
					this.Row = -3;
					return;
				}
				else
				{
					GridEXRow row = this.GetRow(this.a.Current);
					if (row != null)
					{
						if (this.b != null && this.b.DataRow == row.DataRow)
						{
							return;
						}
						row.a().EnsureVisible();
						this.v(row.Position);
						this.ax();
					}
				}
			}
		}

		// Token: 0x0600007B RID: 123 RVA: 0x0000741D File Offset: 0x0000561D
		private new void a(object A_1, EventArgs A_2)
		{
			if (base.InvokeRequired)
			{
				base.Invoke(new MethodInvoker(this.g));
				return;
			}
			this.g();
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00007444 File Offset: 0x00005644
		private new void a(object A_1, ItemChangedEventArgs A_2)
		{
			if (A_2.Index == -1)
			{
				if (base.InvokeRequired)
				{
					base.Invoke(new MethodInvoker(this.h));
					return;
				}
				this.h();
				return;
			}
			else
			{
				if (base.InvokeRequired)
				{
					base.Invoke(new GridEX.a(this.b), new object[]
					{
						A_2.Index
					});
					return;
				}
				this.b(A_2.Index);
				return;
			}
		}

		// Token: 0x0600007D RID: 125 RVA: 0x000074BC File Offset: 0x000056BC
		private new void b(int A_1)
		{
			if (!this.DataChanged)
			{
				object dataRow = this.a.List[A_1];
				GridEXRow row = this.GetRow(dataRow);
				if (row != null)
				{
					this.b(row.a());
				}
			}
		}

		// Token: 0x0600007E RID: 126 RVA: 0x000074FC File Offset: 0x000056FC
		private new void h()
		{
			if (this.a.RootList != this.e().List)
			{
				this.a.BindableRootList = new JNSCT(this.e());
				this.m();
				this.n();
				return;
			}
			if (this.b != null && this.b.RowType == RowType.NewRecord)
			{
				GridEXColumn currentColumn = this.CurrentColumn;
				this.b.a().CancelEdit();
				this.MoveToNewRecord();
				this.a = currentColumn;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600007F RID: 127 RVA: 0x0000757E File Offset: 0x0000577E
		// (set) Token: 0x06000080 RID: 128 RVA: 0x00007588 File Offset: 0x00005788
		[DefaultValue("")]
		[Category("Data")]
		[Editor("System.Windows.Forms.Design.DataMemberListEditor, System.Design", typeof(UITypeEditor))]
		[Description("The name of a list in a data source for which the control displays its data.")]
		public string DataMember
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value != null && value.Length > 0 && this.BoundMode == BoundMode.Unbound)
				{
					throw new InvalidOperationException(global::a.a("ᒭᓊᓝᓊᒶᓎᓖᓋᓎᓛᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓜᓎᓝᒉᓒᓗᒉᓊᓗᒉᓞᓗᓋᓘᓞᓗᓍᒉᓐᓛᓒᓍᒗ"));
				}
				string text = this.a;
				try
				{
					this.a(this.b, value, false);
					if (this.a != null)
					{
						this.a.b = this.b;
						this.a.c = this.a;
					}
				}
				catch (Exception)
				{
					this.a = text;
				}
			}
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00007618 File Offset: 0x00005818
		private new void b(object A_1, EventArgs A_2)
		{
			this.a(null, global::a.a(""), true);
		}

		// Token: 0x06000082 RID: 130 RVA: 0x0000762C File Offset: 0x0000582C
		internal new void a(object A_1, string A_2, bool A_3)
		{
			if ((this.a && !this.d) || this.a == null)
			{
				this.b = A_1;
				this.a = A_2;
				return;
			}
			this.a.UseSampleRows = base.DesignMode;
			this.i(true);
			this.i(false);
			if (this.BoundMode == BoundMode.Bound)
			{
				this.b = A_1;
				this.a = A_2;
				if (A_1 == null)
				{
					this.a(null);
				}
				else
				{
					CurrencyManager a_ = null;
					try
					{
						a_ = (CurrencyManager)this.a[A_1, A_2];
					}
					catch
					{
						if (A_2 == global::a.a(""))
						{
							this.SetDataBinding(null, global::a.a(""));
						}
						else
						{
							this.SetDataBinding(A_1, global::a.a(""));
						}
						return;
					}
					this.a(a_);
				}
			}
			else
			{
				this.a((CurrencyManager)this.a[this.a.RootList]);
			}
			if (base.DesignMode)
			{
				this.ExpandRecords();
			}
		}

		// Token: 0x06000083 RID: 131 RVA: 0x0000773C File Offset: 0x0000593C
		internal new BindingContext i()
		{
			return this.a;
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00007744 File Offset: 0x00005944
		internal new void a(BindingContext A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				if (this.a == null)
				{
					this.a(null);
				}
				else
				{
					this.a(this.b, this.a, true);
				}
				foreach (object obj in this.a)
				{
					GridEXDropDown gridEXDropDown = (GridEXDropDown)obj;
					gridEXDropDown.a(this.a);
				}
			}
		}

		// Token: 0x06000085 RID: 133 RVA: 0x000077D8 File Offset: 0x000059D8
		protected override void OnBindingContextChanged(EventArgs e)
		{
			base.OnBindingContextChanged(e);
			this.a(this.BindingContext);
		}

		// Token: 0x06000086 RID: 134 RVA: 0x000077F0 File Offset: 0x000059F0
		private new void j()
		{
			if (this.RowCount != this.a && this.aP() != null && !this.aP().IsIndexSuspend)
			{
				this.a = this.RowCount;
				if (this.a > 0 && this.c < 0)
				{
					this.c = 0;
				}
				if (this.a == 0)
				{
					if (this.RootTable != null && this.RootTable.i())
					{
						this.MoveToNewRecord();
					}
					else
					{
						this.Row = -3;
					}
				}
				if (this.a != null)
				{
					this.a.a(this.a.a());
				}
				this.OnRowCountChanged(EventArgs.Empty);
				this.n();
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000087 RID: 135 RVA: 0x000078AA File Offset: 0x00005AAA
		// (set) Token: 0x06000088 RID: 136 RVA: 0x000078B4 File Offset: 0x00005AB4
		[DefaultValue(null)]
		[TypeConverter("System.Windows.Forms.Design.DataSourceConverter, System.Design")]
		[AttributeProvider(typeof(IListSource))]
		[Description("The source of data for the GridEX control.")]
		[Category("Data")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public object DataSource
		{
			get
			{
				return this.b;
			}
			set
			{
				if (value != null && this.BoundMode == BoundMode.Unbound)
				{
					throw new InvalidOperationException(global::a.a("ᒭᓊᓝᓊᒼᓘᓞᓛᓌᓎᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓜᓎᓝᒉᓒᓗᒉᓊᓗᒉᓞᓗᓋᓘᓞᓗᓍᒉᓐᓛᓒᓍᒗ"));
				}
				if (this.b != value)
				{
					if (this.b is IComponent)
					{
						((IComponent)this.b).Disposed -= this.b;
					}
					if (value == null)
					{
						this.a = global::a.a("");
					}
					this.a(value, this.a, false);
					if (this.b is IComponent)
					{
						((IComponent)this.b).Disposed += this.b;
					}
					if (this.a != null)
					{
						this.a.b = this.b;
						this.a.c = this.a;
					}
				}
			}
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00007986 File Offset: 0x00005B86
		public void SetDataBinding(object dataSource, string dataMember)
		{
			this.a(dataSource, dataMember, true);
			this.n();
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00007997 File Offset: 0x00005B97
		public void ClearStructure()
		{
			this.a(null, true);
		}

		// Token: 0x0600008B RID: 139 RVA: 0x000079A1 File Offset: 0x00005BA1
		public void RetrieveStructure()
		{
			this.RetrieveStructure(false);
		}

		// Token: 0x0600008C RID: 140 RVA: 0x000079AC File Offset: 0x00005BAC
		public void RetrieveStructure(bool retrieveChildTables)
		{
			if (this.BoundMode == BoundMode.Unbound)
			{
				return;
			}
			this.d = true;
			if (this.a == null)
			{
				this.a(new BindingContext());
			}
			this.d = false;
			this.a(null, false);
			this.c = true;
			this.a.CreateTableStructure(retrieveChildTables);
			this.c = false;
			if (this.RootTable != null)
			{
				this.RootTable.a(this);
				this.a(true);
			}
			else
			{
				this.OnRootTableChanged(EventArgs.Empty);
			}
			if (!this.s)
			{
				this.s = (this.a.Count > 1);
			}
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00007A4C File Offset: 0x00005C4C
		private new void k()
		{
			this.a = new JNSDG(this);
			this.a = new GridEXBuiltInTextList(this);
			this.a = new ArrayList();
			this.a = new ControlStyle(this);
			this.a = new GridEXSelectedItemCollection(this);
			this.a = new JNSDQ(this);
			this.at();
			this.a = new GridEXFormatStyleCollection(this);
			this.a = new GridEXDropDownCollection(this);
			this.a = new GridEXLayoutCollection(this);
			this.a = new GridEXWatermarkImage(this);
			this.bp();
			this.bf();
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600008E RID: 142 RVA: 0x00007AE2 File Offset: 0x00005CE2
		// (set) Token: 0x0600008F RID: 143 RVA: 0x00007AF4 File Offset: 0x00005CF4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public GridEXTable RootTable
		{
			get
			{
				return (GridEXTable)this.a.RootTable;
			}
			set
			{
				this.a(value, true);
			}
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00007B00 File Offset: 0x00005D00
		internal new void a(GridEXTable A_1, bool A_2)
		{
			if (this.a.RootTable != A_1)
			{
				if (this.RootTable != null)
				{
					this.RootTable.a(null);
				}
				this.a.RootTable = A_1;
				if (A_1 != null)
				{
					A_1.a(this);
				}
			}
			this.a(A_2);
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00007B4C File Offset: 0x00005D4C
		internal new void a(bool A_1)
		{
			this.a = null;
			this.m();
			this.at();
			this.aO();
			this.b = 0;
			this.f = 0;
			if (this.a != null)
			{
				if (this.a == View.TableView)
				{
					this.ShowFieldChooser();
				}
				else
				{
					this.HideFieldChooser();
				}
			}
			if (A_1)
			{
				this.OnRootTableChanged(EventArgs.Empty);
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000092 RID: 146 RVA: 0x00007BAD File Offset: 0x00005DAD
		// (set) Token: 0x06000093 RID: 147 RVA: 0x00007BB5 File Offset: 0x00005DB5
		[Browsable(false)]
		[Description("The collection of GridEXFormatStyle objects used in the GridEX control.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Category("Appearance")]
		public GridEXFormatStyleCollection FormatStyles
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException();
				}
				this.a.a = null;
				this.a = value;
				this.a.a = this;
			}
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00007BE0 File Offset: 0x00005DE0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Reset()
		{
			JanusLayoutReader a_ = new JanusLayoutReader();
			this.a(a_, (PersistenceMode)0);
			this.SetDataBinding(null, global::a.a(""));
			this.n();
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000095 RID: 149 RVA: 0x00007C12 File Offset: 0x00005E12
		// (set) Token: 0x06000096 RID: 150 RVA: 0x00007C1C File Offset: 0x00005E1C
		[Browsable(false)]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public GridEXLayout CurrentLayout
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value != null && value.a() != this)
				{
					throw new InvalidOperationException(global::a.a("ᒽᓑᓎᒉᓕᓊᓢᓘᓞᓝᒉᓖᓞᓜᓝᒉᓋᓎᓕᓘᓗᓐᒉᓝᓘᒉᓝᓑᓎᒉᒵᓊᓢᓘᓞᓝᓜᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓘᓏᒉᓝᓑᓎᒉᓌᓘᓗᓝᓛᓘᓕ"));
				}
				if (value != null && !value.a())
				{
					throw new InvalidOperationException(global::a.a("ᒲᓗᓌᓛᓎᓖᓎᓗᓝᓊᓕᒉᓕᓊᓢᓘᓞᓝᓜᒉᓌᓊᓗᒉᓋᓎᒉᓕᓘᓊᓍᓎᓍᒉᓘᓗᓕᓢᒉᓠᓑᓎᓗᒉᓝᓑᓎᓢᒉᓊᓛᓎᒉᓌᓘᓗᓝᓊᓒᓗᓎᓍᒉᓒᓗᒉᓝᓑᓎᒉᓕᓊᓢᓘᓞᓝᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓘᓏᒉᓊᒉᓜᓝᓊᓗᓍᓊᓕᓘᓗᓎᒉᓕᓊᓢᓘᓞᓝᒗ"));
				}
				if (!this.UpdateData())
				{
					this.DataChanged = false;
				}
				if (this.a != value)
				{
					CancelEventArgs cancelEventArgs = new CancelEventArgs(false);
					this.OnCurrentLayoutChanging(cancelEventArgs);
					if (cancelEventArgs.Cancel)
					{
						return;
					}
					if (this.a != null)
					{
						this.a.a(null);
						this.a.b = false;
					}
					this.a = value;
					if (this.a != null)
					{
						this.a.a(this);
					}
					if (this.a)
					{
						return;
					}
					this.l();
				}
			}
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00007CDC File Offset: 0x00005EDC
		private new void l()
		{
			this.b = null;
			this.b = this.a;
			GridEXLayout gridEXLayout = null;
			if (this.a != null)
			{
				gridEXLayout = this.a.a();
			}
			if (gridEXLayout == null || string.IsNullOrEmpty(gridEXLayout.LayoutString))
			{
				if (gridEXLayout == null)
				{
					this.a(null, global::a.a(""), true);
				}
				else
				{
					this.a(gridEXLayout.DataSource, gridEXLayout.DataMember, true);
				}
				this.a(new JanusLayoutReader(), PersistenceMode.All);
			}
			else
			{
				this.a(this.a.DataSource, this.a.DataMember, true);
				JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromLayout(gridEXLayout);
				PropertyValue propertyValue = janusLayoutReader[global::a.a("ᒰᓛᓒᓍᒮᓁᒵᓊᓢᓘᓞᓝᒭᓊᓝᓊ")];
				if (propertyValue != null)
				{
					propertyValue.DeserializeObject(this);
				}
			}
			if (!this.a)
			{
				this.OnCurrentLayoutChanged(EventArgs.Empty);
			}
			this.l(false);
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00007DB4 File Offset: 0x00005FB4
		public void LoadLayout(GridEXLayout layout)
		{
			if (layout == null || string.IsNullOrEmpty(layout.LayoutString))
			{
				throw new ArgumentNullException();
			}
			if (!this.UpdateData())
			{
				this.DataChanged = false;
			}
			if (!layout.a())
			{
				throw new InvalidOperationException(global::a.a("ᒲᓗᓌᓛᓎᓖᓎᓗᓝᓊᓕᒉᓕᓊᓢᓘᓞᓝᓜᒉᓌᓊᓗᒉᓋᓎᒉᓕᓘᓊᓍᓎᓍᒉᓘᓗᓕᓢᒉᓠᓑᓎᓗᒉᓝᓑᓎᓢᒉᓊᓛᓎᒉᓌᓘᓗᓝᓊᓒᓗᓎᓍᒉᓒᓗᒉᓝᓑᓎᒉᓕᓊᓢᓘᓞᓝᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓘᓏᒉᓊᒉᓜᓝᓊᓗᓍᓊᓕᓘᓗᓎᒉᓕᓊᓢᓘᓞᓝᒗ"));
			}
			layout = layout.a();
			JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromLayout(layout);
			PropertyValue propertyValue = janusLayoutReader[global::a.a("ᒰᓛᓒᓍᒮᓁᒵᓊᓢᓘᓞᓝᒭᓊᓝᓊ")];
			if (propertyValue != null)
			{
				this.b = null;
				if (this is GridEXDropDown)
				{
					propertyValue.DeserializeObject(this);
				}
				else
				{
					this.a(propertyValue.GetLayoutReader(), layout.a());
				}
				this.a(this.b, this.a, true);
				this.n();
			}
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00007E64 File Offset: 0x00006064
		public GridEXLayout FindLayout(string key)
		{
			return this.a(this.a, key);
		}

		// Token: 0x0600009A RID: 154 RVA: 0x00007E74 File Offset: 0x00006074
		private new GridEXLayout a(GridEXLayoutCollection A_1, string A_2)
		{
			foreach (object obj in A_1)
			{
				GridEXLayout gridEXLayout = (GridEXLayout)obj;
				if (string.Compare(gridEXLayout.Key, A_2, true, CultureInfo.InvariantCulture) == 0)
				{
					return gridEXLayout;
				}
				GridEXLayout gridEXLayout2 = this.a(gridEXLayout.ChildLayouts, A_2);
				if (gridEXLayout2 != null)
				{
					return gridEXLayout2;
				}
			}
			return null;
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600009B RID: 155 RVA: 0x00007EF4 File Offset: 0x000060F4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public GridEXLayoutCollection Layouts
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600009C RID: 156 RVA: 0x00007EFC File Offset: 0x000060FC
		// (set) Token: 0x0600009D RID: 157 RVA: 0x00007F76 File Offset: 0x00006176
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[Browsable(false)]
		public GridEXLayout DesignTimeLayout
		{
			get
			{
				if (this.ShouldSerializeDesignTimeLayout())
				{
					GridEXLayout gridEXLayout = new GridEXLayout();
					if (this is GridEXDropDown)
					{
						gridEXLayout.a(PersistenceMode.All);
					}
					else
					{
						gridEXLayout.a(PersistenceMode.TableStructure | PersistenceMode.DropDowns | PersistenceMode.FormatStyles | PersistenceMode.InternalImageList);
					}
					JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter();
					this.a(janusLayoutWriter, gridEXLayout.a());
					JanusLayoutWriter.StoreInLayout(global::a.a("ᒰᓛᓒᓍᒮᓁᒵᓊᓢᓘᓞᓝᒭᓊᓝᓊ"), janusLayoutWriter, gridEXLayout);
					gridEXLayout.DataMember = global::a.a("");
					gridEXLayout.DataSource = null;
					gridEXLayout.a = this;
					return gridEXLayout;
				}
				return null;
			}
			set
			{
				if (value != null)
				{
					if (this is GridEXDropDown)
					{
						value.a(PersistenceMode.All);
					}
					else
					{
						value.a(PersistenceMode.TableStructure | PersistenceMode.DropDowns | PersistenceMode.FormatStyles | PersistenceMode.InternalImageList);
					}
				}
				if (value != null && !string.IsNullOrEmpty(value.LayoutString))
				{
					this.LoadLayout(value);
				}
			}
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00007FAC File Offset: 0x000061AC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeDesignTimeLayout()
		{
			if (this.a != null)
			{
				this.a.Update();
			}
			return (this.RootTable != null && (this.a == null || (this.a.a() & PersistenceMode.TableStructure) == (PersistenceMode)0)) || (this.a.Count > 0 && (this.a == null || (this.a.a() & PersistenceMode.FormatStyles) == (PersistenceMode)0)) || (this.a.Count > 0 && (this.a == null || (this.a.a() & PersistenceMode.DropDowns) == (PersistenceMode)0)) || (this.a == null && this.b != null && this.b.Images.Count > 0);
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00008064 File Offset: 0x00006264
		internal new void m()
		{
			if (this.a)
			{
				return;
			}
			if (this.a != null)
			{
				this.a.c();
			}
			if (this.b != null)
			{
				this.b.a();
			}
			if (this.a != null)
			{
				this.a.a();
			}
			if (this.a != null)
			{
				this.a.a();
			}
			this.u = true;
			if (this.a != null)
			{
				this.a.Clear();
			}
			this.a = null;
			this.c(null);
			this.u = false;
			if (this.a != null && this.FilterMode == FilterMode.Manual)
			{
				this.a.a(this.a.a());
			}
			this.c = 0;
			if (this.a != null && this.a.Count > 0)
			{
				if (this.a.Position == -1)
				{
					this.a.Refresh();
				}
				GridEXRow row = this.GetRow(this.a.Current);
				if (row != null && row.IsVisible)
				{
					this.Row = row.Position;
				}
				else
				{
					this.m(0);
					if (this.Row == -3)
					{
						if (this.RootTable != null && this.RootTable.i())
						{
							this.MoveToNewRecord();
						}
						else if (this.s(-2))
						{
							this.Row = -2;
						}
					}
				}
			}
			else if (this.RootTable != null && this.RootTable.i())
			{
				this.MoveToNewRecord();
			}
			else
			{
				this.Row = -3;
			}
			this.n();
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x000081F0 File Offset: 0x000063F0
		internal void n()
		{
			this.j();
			this.g = false;
			base.Invalidate();
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00008205 File Offset: 0x00006405
		private Rectangle o()
		{
			return this.a;
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x0000820D File Offset: 0x0000640D
		private new void a(Rectangle A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00008216 File Offset: 0x00006416
		private Image c(int A_1)
		{
			if (A_1 < this.a.Count)
			{
				return (Image)this.a[A_1];
			}
			return null;
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x0000823C File Offset: 0x0000643C
		internal void p()
		{
			this.bw();
			this.a.a().a = base.ClientRectangle;
			this.a.a().a = this.a;
			this.a.a().a = this.r;
			if (this.a == View.TableView)
			{
				this.a.a().a = TextAlignment.Center;
			}
			else
			{
				this.a.a().a = TextAlignment.Near;
			}
			if (this.R)
			{
				this.a.a().b = this.a;
			}
			else
			{
				this.a.a().b = null;
			}
			this.a = this.Font;
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x000082FA File Offset: 0x000064FA
		protected override void OnResize(EventArgs e)
		{
			base.OnResize(e);
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00008320 File Offset: 0x00006520
		protected override void OnPaint(PaintEventArgs e)
		{
			long ticks = DateTime.Now.Ticks;
			if (e.ClipRectangle.IsEmpty)
			{
				base.OnPaint(e);
				return;
			}
			if (!this.ag || this.a == null)
			{
				if (this.a == null)
				{
					this.bD();
				}
				if (this.RootTable == null)
				{
					base.a(false);
					base.b(false);
				}
				this.N();
			}
			if (this.ag)
			{
				this.a.Render(e.Graphics);
			}
			if (this.a != null && this.IsCellVisible(this.Row, this.CurrentColumn))
			{
				this.j(false);
			}
			base.OnPaint(e);
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x000083D0 File Offset: 0x000065D0
		protected override void OnPaintBackground(PaintEventArgs e)
		{
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x000083D4 File Offset: 0x000065D4
		internal new void a(Graphics A_1, Rectangle A_2, Rectangle A_3, bool A_4, bool A_5)
		{
			Region clip = A_1.Clip;
			Region region = new Region(this.o());
			A_1.Clip = region;
			if (!A_4 && (this.a & GridEXOwnerDrawnArea.Background) != GridEXOwnerDrawnArea.None)
			{
				DrawGridAreaEventArgs drawGridAreaEventArgs = new DrawGridAreaEventArgs(A_1, base.ClientRectangle, null, this, OwnerDrawnArea.ControlBackground);
				this.OnDrawGridArea(drawGridAreaEventArgs);
				if (drawGridAreaEventArgs.Handled)
				{
					return;
				}
			}
			Brush brush = null;
			if (brush == null)
			{
				brush = new SolidBrush(base.BackColor);
			}
			if (A_5)
			{
				A_1.FillRectangle(brush, A_3);
			}
			brush.Dispose();
			JNSDI.a(A_1, this.BackgroundImage, this.a, A_2, A_3, 255, AlphaMode.Opaque);
			if (this.a.Image != null)
			{
				this.a.a(A_1, base.ClientRectangle);
			}
			A_1.Clip = clip;
			region.Dispose();
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x060000A9 RID: 169 RVA: 0x00008499 File Offset: 0x00006699
		[Description("Represents the GridEXWaterImage that oontains the information used to draw a watermark image in the background.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public GridEXWatermarkImage WatermarkImage
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x060000AA RID: 170 RVA: 0x000084A1 File Offset: 0x000066A1
		private void q()
		{
			if (this.a != null)
			{
				this.a.a();
			}
			this.a = new GridEXWatermarkImage(this);
		}

		// Token: 0x060000AB RID: 171 RVA: 0x000084C2 File Offset: 0x000066C2
		protected override void OnClientResize()
		{
			this.aO();
			this.n();
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x060000AC RID: 172 RVA: 0x000084D0 File Offset: 0x000066D0
		// (set) Token: 0x060000AD RID: 173 RVA: 0x000084D8 File Offset: 0x000066D8
		[DefaultValue(View.TableView)]
		[Description("Determines how GridEX control presents the records.")]
		[Category("Appearance")]
		public View View
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(View), value))
				{
					throw new ArgumentOutOfRangeException();
				}
				if (value != this.a)
				{
					this.UpdateData();
					if (value != View.TableView)
					{
						this.HideFieldChooser();
						if (this.RootTable != null)
						{
							this.RootTable.Groups.Clear();
						}
						if (this.a == null)
						{
							this.a = new JNSBW();
						}
					}
					this.a = value;
					this.b = 0;
					this.f = 0;
					if (this.RootTable != null)
					{
						this.RootTable.ColumnSets.d();
					}
					this.@as();
					this.aO();
					this.n();
					if (this.a != View.TableView && this.b != null && this.b.Table != this.RootTable)
					{
						this.Row = 0;
					}
					this.Y = (this.a == View.TableView);
					this.EnsureVisible();
				}
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x060000AE RID: 174 RVA: 0x000085C7 File Offset: 0x000067C7
		// (set) Token: 0x060000AF RID: 175 RVA: 0x000085DE File Offset: 0x000067DE
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public int HorizontalScrollPosition
		{
			get
			{
				if (this.a == View.TableView)
				{
					return this.r();
				}
				return this.FirstRow;
			}
			set
			{
				if (this.a == View.TableView)
				{
					this.d(value);
					return;
				}
				this.FirstRow = value;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x060000B0 RID: 176 RVA: 0x000085F7 File Offset: 0x000067F7
		// (set) Token: 0x060000B1 RID: 177 RVA: 0x0000860E File Offset: 0x0000680E
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int VerticalScrollPosition
		{
			get
			{
				if (this.a == View.TableView)
				{
					return this.FirstRow;
				}
				return this.u();
			}
			set
			{
				if (this.a == View.TableView)
				{
					this.FirstRow = value;
					return;
				}
				this.f(value);
			}
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00008627 File Offset: 0x00006827
		private int r()
		{
			return this.b;
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00008630 File Offset: 0x00006830
		private void d(int A_1)
		{
			if (A_1 < 0)
			{
				A_1 = 0;
			}
			if (A_1 != this.b)
			{
				if (!this.g)
				{
					this.t();
				}
				if (A_1 + base.ClientRectangle.Width > this.d)
				{
					A_1 = this.d - base.ClientRectangle.Width;
				}
				if (A_1 < 0)
				{
					A_1 = 0;
				}
				long ticks = DateTime.Now.Ticks;
				if (!this.f)
				{
					this.N();
				}
				int num = this.b;
				this.b = A_1;
				base.j().e(this.b);
				this.b = base.j().g();
				if (!this.f && base.j().g() != num)
				{
					if (this.h)
					{
						base.Invalidate();
					}
					else if (!this.b(num, A_1))
					{
						base.Invalidate();
						base.Update();
					}
				}
				if (!this.f && !this.h)
				{
					base.Update();
				}
				this.j(true);
				this.OnScroll(EventArgs.Empty);
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x060000B4 RID: 180 RVA: 0x00008744 File Offset: 0x00006944
		// (set) Token: 0x060000B5 RID: 181 RVA: 0x0000874C File Offset: 0x0000694C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int FirstRow
		{
			get
			{
				return this.c;
			}
			set
			{
				if (value > this.RowCount - 1)
				{
					value = this.RowCount - 1;
				}
				if (value < 0)
				{
					value = 0;
				}
				if (value != this.c)
				{
					if (this.a == View.TableView)
					{
						if (!this.c(this.c, value))
						{
							this.e(value);
							this.n();
							this.t();
						}
					}
					else
					{
						this.e(value);
						this.n();
						this.t();
					}
					this.OnScroll(EventArgs.Empty);
				}
			}
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x000087C8 File Offset: 0x000069C8
		private int s()
		{
			return this.c;
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x000087D0 File Offset: 0x000069D0
		private void e(int A_1)
		{
			if (A_1 > this.RowCount - 1)
			{
				A_1 = this.RowCount - 1;
			}
			if (A_1 < 0)
			{
				A_1 = 0;
			}
			if (A_1 != this.c)
			{
				this.aG();
				this.c = A_1;
				if (this.a == View.SingleCard)
				{
					this.m(this.c);
					this.c = this.Row;
				}
			}
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00008830 File Offset: 0x00006A30
		private new Rectangle a(Rectangle A_1, bool A_2)
		{
			if (!base.d())
			{
				if (this.a == View.TableView)
				{
					if (A_2)
					{
						A_1.Offset(-this.b, 0);
					}
				}
				else if (A_2)
				{
					A_1.Offset(base.ClientRectangle.Left, -this.f);
				}
				return A_1;
			}
			if (this.a == View.TableView)
			{
				A_1.X -= base.ClientRectangle.Left;
				if (A_2)
				{
					A_1.Offset(-this.b, 0);
				}
			}
			else if (A_2)
			{
				A_1.Offset(this.b, -this.f);
			}
			A_1.X = base.ClientRectangle.Right - A_1.Left - A_1.Width;
			return A_1;
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x000088F8 File Offset: 0x00006AF8
		private new Rectangle b(Rectangle A_1, bool A_2)
		{
			if (this.a == View.TableView)
			{
				if (A_2)
				{
					A_1.Offset(-this.b, 0);
				}
			}
			else
			{
				A_1.Offset(base.ClientRectangle.Left, -this.f);
			}
			return A_1;
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00008940 File Offset: 0x00006B40
		internal void t()
		{
			if (!this.e)
			{
				this.g = true;
				return;
			}
			if (base.IsDisposed || base.Disposing || !base.IsHandleCreated)
			{
				this.g = true;
				return;
			}
			Graphics graphics = base.CreateGraphics();
			this.a(graphics);
			graphics.Dispose();
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x060000BB RID: 187 RVA: 0x00008993 File Offset: 0x00006B93
		// (set) Token: 0x060000BC RID: 188 RVA: 0x0000899B File Offset: 0x00006B9B
		[DefaultValue(8)]
		public int TableViewHorizontalScrollIncrement
		{
			get
			{
				return this.e;
			}
			set
			{
				if (this.e < -1)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (this.e != value)
				{
					this.e = value;
					if (this.View == View.TableView)
					{
						this.n();
					}
				}
			}
		}

		// Token: 0x060000BD RID: 189 RVA: 0x000089CC File Offset: 0x00006BCC
		private new void a(Graphics A_1)
		{
			if (this.a == null)
			{
				return;
			}
			this.h = true;
			this.aL();
			if (this.a == View.TableView)
			{
				if (base.j() != null)
				{
					base.j().f(this.e);
				}
				this.d(A_1);
			}
			else if (this.a == View.CardView)
			{
				if (base.j() != null)
				{
					base.j().f(1);
				}
				this.b(A_1);
			}
			else
			{
				if (base.j() != null)
				{
					base.j().f(1);
				}
				this.c(A_1);
			}
			if (this.a != null)
			{
				this.a(null);
				this.a = null;
			}
			this.a(this.b, A_1);
			this.a(this.c, A_1);
			this.a(this.a, A_1);
			this.a(this.a, A_1);
			if (this.a != null && !this.IsCellVisible(this.Row, this.Col))
			{
				this.aG();
			}
			this.a.a(this.a.a());
			if (this.RootTable != null && this.RootTable.i())
			{
				this.a.b(true);
			}
			this.h = false;
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00008B04 File Offset: 0x00006D04
		internal new void a(IEnumerable A_1, Graphics A_2)
		{
			if (A_1 != null)
			{
				foreach (object obj in A_1)
				{
					JNSL jnsl = (JNSL)obj;
					for (int i = 0; i < jnsl.Items.Count; i++)
					{
						JNSN jnsn = (JNSN)jnsl.Items[i];
						jnsn.a(this.a.a().d(), this.RightToLeft == RightToLeft.Yes, A_2, this.Font, !base.UseCompatibleTextRendering);
					}
				}
			}
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00008BB4 File Offset: 0x00006DB4
		private new void b(Graphics A_1)
		{
			this.g = true;
			if (this.a == null)
			{
				this.a = new JNSBW();
			}
			this.a.a();
			int num = 0;
			if (this.a.a(GridStyleArea.Cards).a() != null && this.D)
			{
				num = 5;
			}
			this.g(this.CardWidth + num);
			if (this.RootTable == null)
			{
				return;
			}
			GridEXColumnCollection columns = this.RootTable.Columns;
			GridEXColumn gridEXColumn = columns.a;
			Rectangle clientRectangle = base.ClientRectangle;
			this.a.a();
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			GridEXFormatStyle a_ = this.w();
			JanusRowManager janusRowManager = this.aP();
			Point point = new Point(this.s, this.s);
			int num5 = this.c;
			JanusRow a_2 = null;
			if (num5 >= 0 && num5 < janusRowManager.Count)
			{
				a_2 = janusRowManager[num5];
			}
			while (a_2 != null)
			{
				GridEXRow gridEXRow = this.g(a_2);
				this.a(gridEXRow, false);
				gridEXRow.c = false;
				GridEXFormatStyle gridEXFormatStyle = this.h(gridEXRow.a());
				GridEXFormatStyle gridEXFormatStyle2 = this.a(this.RootTable, gridEXRow.a());
				JNSBX jnsbx = this.a(A_1, false, gridEXRow, a_, gridEXFormatStyle, gridEXFormatStyle2);
				gridEXFormatStyle2.d();
				gridEXFormatStyle.d();
				if (point.Y == this.s)
				{
					jnsbx.a = point;
				}
				else
				{
					if (point.Y - num + jnsbx.c() > clientRectangle.Bottom)
					{
						point.X += this.CardWidth + this.s + num;
						if (point.X > clientRectangle.Right)
						{
							break;
						}
						num3++;
						point.Y = this.s;
					}
					jnsbx.a = point;
				}
				if (point.X == this.CardSpacing || point.X + jnsbx.d() < clientRectangle.Right)
				{
					num2++;
				}
				jnsbx.b = num3;
				if (num3 == 0)
				{
					num4++;
				}
				this.a.a(jnsbx);
				point.Y += jnsbx.c() + this.s + num;
				num5++;
				if (num5 >= 0 && num5 < janusRowManager.Count)
				{
					a_2 = janusRowManager[num5];
				}
				else
				{
					a_2 = null;
				}
			}
			this.a.a(num2);
			this.a.d();
			this.g = 0;
			foreach (object obj in this.a)
			{
				JNSBX jnsbx2 = (JNSBX)obj;
				Rectangle rectangle = jnsbx2.a();
				int num6 = base.ClientRectangle.Right;
				if (!base.h())
				{
					num6 -= SystemInformation.VerticalScrollBarWidth;
				}
				if (rectangle.Left < num6 && jnsbx2.c() > this.g)
				{
					this.g = jnsbx2.c();
				}
			}
			if (this.g + this.s > base.ClientRectangle.Height)
			{
				base.a(true);
				base.b(0, this.g + this.s * 2, base.ClientRectangle.Height, this.f);
				base.k().f(4);
			}
			else
			{
				this.f = 0;
				base.a(false);
			}
			if (num2 < this.RowCount)
			{
				base.a(0, this.RowCount - 1, num2, this.c);
				base.j().f(num4);
				base.b(true);
				return;
			}
			base.b(false);
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00008F78 File Offset: 0x00007178
		private void c(Graphics A_1)
		{
			this.g = true;
			if (this.RootTable == null)
			{
				return;
			}
			if (this.a == null)
			{
				this.a = new JNSBW();
			}
			int num = 0;
			if (this.a.a(GridStyleArea.Cards).a() != null && this.D)
			{
				num = 5;
			}
			this.a.a();
			GridEXColumnCollection columns = this.RootTable.Columns;
			GridEXColumn gridEXColumn = columns.a;
			Rectangle clientRectangle = base.ClientRectangle;
			this.a.a();
			JNSBX jnsbx = null;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			GridEXFormatStyle a_ = this.w();
			JanusRowManager janusRowManager = this.aP();
			Point point = new Point(this.s, this.s);
			if (this.FirstRow != this.Row)
			{
				this.m(this.FirstRow);
			}
			int num5 = this.c;
			JanusRow janusRow = null;
			if (num5 >= 0 && num5 < janusRowManager.Count)
			{
				janusRow = janusRowManager[num5];
			}
			if (janusRow != null)
			{
				GridEXRow gridEXRow = this.g(janusRow);
				this.a(gridEXRow, false);
				gridEXRow.c = false;
				GridEXFormatStyle gridEXFormatStyle = this.h(gridEXRow.a());
				GridEXFormatStyle gridEXFormatStyle2 = this.a(this.RootTable, gridEXRow.a());
				jnsbx = this.a(A_1, false, gridEXRow, a_, gridEXFormatStyle, gridEXFormatStyle2, base.ClientRectangle.Width - this.s * 2 - num);
				gridEXFormatStyle2.d();
				gridEXFormatStyle.d();
				if (point.Y == this.s)
				{
					jnsbx.a = point;
				}
				else
				{
					if (point.Y + jnsbx.c() > clientRectangle.Bottom)
					{
						point.X += this.CardWidth + this.s;
						num3++;
						point.Y = this.s;
					}
					jnsbx.a = point;
				}
				if (point.X == this.CardSpacing || point.X + jnsbx.d() < clientRectangle.Right)
				{
					num2++;
				}
				jnsbx.b = num3;
				if (num3 == 0)
				{
					num4++;
				}
				this.a.a(jnsbx);
				point.Y += jnsbx.c() + this.s;
			}
			this.a.a(1);
			this.a.d();
			this.g = 0;
			foreach (object obj in this.a)
			{
				JNSBX jnsbx2 = (JNSBX)obj;
				if (jnsbx2.c() > this.g)
				{
					this.g = jnsbx2.c();
				}
			}
			if (this.g + this.s + num > base.ClientRectangle.Height)
			{
				base.a(true);
				base.b(0, this.g + this.s * 2 + num, base.ClientRectangle.Height, this.f);
				base.k().f(4);
			}
			else
			{
				if (jnsbx != null && this.g + this.CardSpacing * 2 < base.ClientRectangle.Height && this.T)
				{
					jnsbx.a = new Point(this.s, (base.ClientRectangle.Height - jnsbx.c()) / 2);
				}
				this.f = 0;
				base.a(false);
			}
			base.b(false);
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00009308 File Offset: 0x00007508
		private int u()
		{
			return this.f;
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00009310 File Offset: 0x00007510
		private void f(int A_1)
		{
			if (this.a != View.TableView && !this.g)
			{
				this.t();
			}
			int num = this.g + this.s * 2;
			if (A_1 + base.ClientRectangle.Height > num)
			{
				A_1 = num - base.ClientRectangle.Height;
			}
			if (A_1 < 0)
			{
				A_1 = 0;
			}
			if (A_1 != this.f)
			{
				this.aG();
				this.f = A_1;
				base.k().e(this.f);
				base.Invalidate();
				this.j(true);
				this.OnScroll(EventArgs.Empty);
			}
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x000093B0 File Offset: 0x000075B0
		private void g(int A_1)
		{
			int num = base.ClientRectangle.Width / A_1;
			this.a = new Rectangle[num];
			if (this.G && num > 0)
			{
				int num2 = 0;
				int num3 = this.CardSpacing / 2;
				for (;;)
				{
					num3 += A_1 + this.CardSpacing;
					if (num3 >= base.ClientRectangle.Right)
					{
						break;
					}
					this.a[num2] = new Rectangle(num3, this.CardSpacing, 2, base.ClientRectangle.Height - this.CardSpacing);
					num2++;
				}
			}
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00009448 File Offset: 0x00007648
		internal new JNSBX a(Graphics A_1, GridEXPrintDocument A_2, GridEXRow A_3, Rectangle A_4, GridEXFormatStyle A_5, GridEXFormatStyle A_6, GridEXFormatStyle A_7)
		{
			int a_ = A_4.Width / A_2.CardColumnsPerPage - this.s;
			return this.a(A_1, true, A_3, A_5, A_6, A_7, a_);
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x0000947B File Offset: 0x0000767B
		private new JNSBX a(Graphics A_1, bool A_2, GridEXRow A_3, GridEXFormatStyle A_4, GridEXFormatStyle A_5, GridEXFormatStyle A_6)
		{
			return this.a(A_1, A_2, A_3, A_4, A_5, A_6, this.r);
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00009494 File Offset: 0x00007694
		private new JNSBX a(Graphics A_1, bool A_2, GridEXRow A_3, GridEXFormatStyle A_4, GridEXFormatStyle A_5, GridEXFormatStyle A_6, int A_7)
		{
			if (this.RootTable.CellLayoutMode == CellLayoutMode.UseColumnSets)
			{
				return this.b(A_1, A_2, A_3, A_4, A_5, A_6, A_7);
			}
			int num = 0;
			num = this.ah().Height;
			JNSBX jnsbx = new JNSBX(LayoutRowType.DataRow, this.RootTable);
			jnsbx.a = A_3;
			int num2 = 0;
			if (this.I)
			{
				if (A_3.CardCaptionText.Length > 0 && A_3.Table.Columns.a != null)
				{
					JNSCC jnscc = JNSDI.a(A_4, !base.UseCompatibleTextRendering);
					num2 = JNSDI.a(A_1, A_4.a(this.Font), A_3.CardCaptionText, jnscc, A_7 - 4, this.RootTable.Columns.a.MinLines, this.RootTable.Columns.a.MaxLines) + 8;
					jnscc.c();
				}
				else
				{
					num2 = (int)A_4.a(this.Font).GetHeight(A_1) + 8;
				}
				jnsbx.a = num2;
				JNSN jnsn = new JNSN(LayoutItemType.CardCaption, jnsbx, null, new Rectangle(0, 0, A_7 + 1, num2));
				JNSN jnsn2 = jnsn;
				jnsn.b = 2;
				if (this.RootTable.Columns.b != null)
				{
					jnsn.a = A_3.Cells[this.RootTable.Columns.b.Index].a(this.ag());
				}
				if (this.W && GridEX.a(A_3))
				{
					jnsn.a = this.bt();
				}
				jnsbx.a.Add(jnsn);
				if (this.H)
				{
					jnsn = new JNSN(LayoutItemType.CardExpandBox, jnsbx, null, new Rectangle(A_7 - num2 - 2, 0, num2, num2));
					jnsn2.d = num2 + 4;
					jnsbx.a.Add(jnsn);
				}
				bool flag = false;
				GridEXColumn column = null;
				foreach (object obj in this.RootTable.Columns)
				{
					GridEXColumn gridEXColumn = (GridEXColumn)obj;
					if (gridEXColumn.ActAsSelector)
					{
						flag = gridEXColumn.Visible;
						column = gridEXColumn;
						break;
					}
				}
				if (flag)
				{
					jnsn2.b = jnsn2.a.Height + 4;
					Rectangle rect = jnsn2.a;
					rect.Width = rect.Height;
					rect.X = 2;
					jnsn = new JNSN(LayoutItemType.CardSelector, jnsbx, column, rect);
					jnsbx.a.Add(jnsn);
					jnsbx.a = jnsn;
				}
			}
			int num3 = num2;
			if (A_2 || JNSEE.a(A_3.a()).b() || !this.H)
			{
				num3 += this.t;
				int num4 = 0;
				GridEXColumn[] array = new GridEXColumn[this.RootTable.Columns.Count];
				foreach (object obj2 in this.RootTable.Columns)
				{
					GridEXColumn gridEXColumn2 = (GridEXColumn)obj2;
					array[gridEXColumn2.b] = gridEXColumn2;
					int num5 = 0;
					if (gridEXColumn2.Visible && gridEXColumn2.Caption.Length > 0 && gridEXColumn2.CardViewCaptionVisible && !gridEXColumn2.ActAsSelector)
					{
						Image image = gridEXColumn2.HeaderImage;
						if (image == null)
						{
							image = this.i(gridEXColumn2.HeaderImageIndex);
							if (image == null)
							{
								image = this.a(gridEXColumn2.HeaderImageKey);
							}
						}
						GridEXFormatStyle gridEXFormatStyle = A_5.a(gridEXColumn2.HeaderStyle);
						JNSCC jnscc2 = gridEXColumn2.a(gridEXFormatStyle, !base.UseCompatibleTextRendering);
						num5 = this.a(A_1, gridEXColumn2.Caption, gridEXFormatStyle, jnscc2, image, gridEXColumn2);
						jnscc2.c();
						if (gridEXFormatStyle != A_5)
						{
							gridEXFormatStyle.d();
						}
					}
					if (num5 > num4)
					{
						num4 = num5;
					}
				}
				if (num4 > A_7 - 4)
				{
					num4 = A_7 - 4;
				}
				GridEXFormatStyle gridEXFormatStyle2 = A_6.a(A_3.RowStyle);
				GridEXFormatStyle gridEXFormatStyle3 = gridEXFormatStyle2.a(A_3.a());
				Font font = gridEXFormatStyle3.a(this.Font);
				int num6 = JNSDI.a(font.GetHeight(A_1)) + 2;
				foreach (GridEXColumn gridEXColumn3 in array)
				{
					if (gridEXColumn3.Visible && !gridEXColumn3.ActAsSelector)
					{
						int num7 = num6;
						if (gridEXColumn3.ColumnType == ColumnType.BoundImage)
						{
							if (A_3.Cells[gridEXColumn3.Index].ImageSize.IsEmpty)
							{
								if (gridEXColumn3.BoundImageSize != Size.Empty)
								{
									num7 = gridEXColumn3.BoundImageSize.Height + gridEXColumn3.TopMargin + gridEXColumn3.BottomMargin;
								}
								else
								{
									Image image2 = A_3.Cells[gridEXColumn3.Index].Value as Image;
									if (image2 != null)
									{
										num7 = image2.Size.Height + gridEXColumn3.TopMargin + gridEXColumn3.BottomMargin;
									}
								}
							}
							else
							{
								num7 = A_3.Cells[gridEXColumn3.Index].ImageSize.Height + gridEXColumn3.TopMargin + gridEXColumn3.BottomMargin;
							}
						}
						else if (gridEXColumn3.ColumnType == ColumnType.Text || gridEXColumn3.ColumnType == ColumnType.ImageAndText)
						{
							GridEXFormatStyle gridEXFormatStyle4 = gridEXFormatStyle3.a(gridEXColumn3.CellStyle);
							GridEXFormatStyle gridEXFormatStyle5 = gridEXFormatStyle4.a(A_3.Cells[gridEXColumn3.Index].a());
							GridEXFormatStyle gridEXFormatStyle6 = gridEXFormatStyle5.a(A_3.Cells[gridEXColumn3.Index].FormatStyle);
							Font font2 = gridEXFormatStyle6.a(this.Font);
							if (font2 != font || gridEXColumn3.WordWrap)
							{
								JNSCC jnscc3 = gridEXColumn3.a(gridEXFormatStyle6, !base.UseCompatibleTextRendering);
								num7 = JNSDI.a(A_1, font2, A_3.Cells[gridEXColumn3.Index].Text, jnscc3, A_7 - num4 - gridEXColumn3.LeftMargin - gridEXColumn3.RightMargin - 2, gridEXColumn3.MinLines, gridEXColumn3.MaxLines) - 2;
								jnscc3.c();
							}
							if (gridEXColumn3.ColumnType == ColumnType.ImageAndText && num7 < num)
							{
								num7 = num;
							}
							num7 += gridEXColumn3.TopMargin + gridEXColumn3.BottomMargin;
							if (gridEXFormatStyle6 != gridEXFormatStyle5)
							{
								gridEXFormatStyle6.d();
							}
							if (gridEXFormatStyle5 != gridEXFormatStyle4)
							{
								gridEXFormatStyle5.d();
							}
							if (gridEXFormatStyle4 != gridEXFormatStyle3)
							{
								gridEXFormatStyle4.d();
							}
						}
						else if (gridEXColumn3.ColumnType == ColumnType.Image)
						{
							int num8 = num;
							Image image3 = A_3.Cells[gridEXColumn3.Index].Image;
							if (image3 != null)
							{
								num8 = image3.Height;
							}
							num7 = num8 + gridEXColumn3.TopMargin + gridEXColumn3.BottomMargin;
						}
						else if (gridEXColumn3.ColumnType == ColumnType.CheckBox)
						{
							num7 = 14 + gridEXColumn3.TopMargin + gridEXColumn3.BottomMargin;
						}
						num7++;
						if (this.a == CardViewGridlines.Both || this.a == CardViewGridlines.Horizontal || this.CardViewGridlines == CardViewGridlines.FieldsOnly)
						{
							num7++;
						}
						if (this.E || A_3.Cells[gridEXColumn3.Index].Text.Length > 0)
						{
							int num9 = this.t;
							int num10 = 0;
							if (gridEXColumn3.CardViewCaptionVisible)
							{
								num10 = num4;
								JNSN jnsn = new JNSN(LayoutItemType.CardHeader, jnsbx, gridEXColumn3);
								jnsn.a = new Rectangle(num9, num3, num10, num7);
								if (this.t > 0 && this.a == CardViewGridlines.FieldsOnly)
								{
									jnsn.a = new Rectangle(num9, num3 - 1, num10, num7 + 1);
								}
								switch (this.a)
								{
								case CardViewGridlines.Vertical:
									jnsn.a = BorderFlags.Right;
									if (this.t > 0)
									{
										jnsn.a |= BorderFlags.Left;
									}
									break;
								case CardViewGridlines.Horizontal:
									jnsn.a = BorderFlags.Bottom;
									if (this.t > 0)
									{
										jnsn.a |= BorderFlags.Top;
									}
									break;
								case CardViewGridlines.Both:
									jnsn.a = (BorderFlags.Right | BorderFlags.Bottom);
									if (this.t > 0)
									{
										jnsn.a |= (BorderFlags.Left | BorderFlags.Top);
									}
									break;
								case CardViewGridlines.FieldsOnly:
									if (this.t == 0)
									{
										jnsn.a = BorderFlags.Right;
									}
									break;
								}
								jnsbx.a.Add(jnsn);
								num9 += num4 + this.t;
							}
							if (A_7 > num10)
							{
								JNSN jnsn = new JNSN(LayoutItemType.CardCell, jnsbx, gridEXColumn3);
								jnsn.a(gridEXColumn3);
								switch (this.a)
								{
								case CardViewGridlines.Vertical:
									if (this.s > 0)
									{
										jnsn.a = (BorderFlags.Left | BorderFlags.Right);
									}
									break;
								case CardViewGridlines.Horizontal:
									jnsn.a = BorderFlags.Bottom;
									if (this.t > 0)
									{
										jnsn.a |= BorderFlags.Top;
									}
									break;
								case CardViewGridlines.Both:
								case CardViewGridlines.FieldsOnly:
									jnsn.a = BorderFlags.Bottom;
									if (this.t > 0)
									{
										jnsn.a |= (BorderFlags.Left | BorderFlags.Top | BorderFlags.Right);
									}
									break;
								}
								if (num10 > 0)
								{
									jnsn.a = new Rectangle(num9, num3, A_7 - num10 - this.t * 3, num7);
								}
								else
								{
									jnsn.a = new Rectangle(num9, num3, A_7 - this.t * 2, num7);
								}
								jnsbx.a.Add(jnsn);
							}
							num3 += num7 + this.t;
						}
					}
				}
				if (gridEXFormatStyle3 != gridEXFormatStyle2)
				{
					gridEXFormatStyle3.d();
				}
				if (gridEXFormatStyle2 != A_6)
				{
					gridEXFormatStyle2.d();
				}
			}
			if ((this.a == CardViewGridlines.Both || this.a == CardViewGridlines.Horizontal || this.CardViewGridlines == CardViewGridlines.FieldsOnly) && (A_2 || JNSEE.a(A_3.a()).b() || !this.H))
			{
				num3--;
			}
			jnsbx.a = new Size(A_7, num3);
			return jnsbx;
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x00009E5C File Offset: 0x0000805C
		private new JNSBX b(Graphics A_1, bool A_2, GridEXRow A_3, GridEXFormatStyle A_4, GridEXFormatStyle A_5, GridEXFormatStyle A_6, int A_7)
		{
			int num = 0;
			num = this.ah().Height;
			JNSBX jnsbx = new JNSBX(LayoutRowType.DataRow, this.RootTable);
			jnsbx.a = A_3;
			int num2 = 0;
			if (this.I)
			{
				if (A_3.CardCaptionText.Length > 0 && A_3.Table.Columns.a != null)
				{
					JNSCC jnscc = JNSDI.a(A_4, !base.UseCompatibleTextRendering);
					num2 = JNSDI.a(A_1, A_4.a(this.Font), A_3.CardCaptionText, jnscc, A_7 - 4, this.RootTable.Columns.a.MinLines, this.RootTable.Columns.a.MaxLines) + 8;
					jnscc.c();
				}
				else
				{
					num2 = (int)A_4.a(this.Font).GetHeight(A_1) + 8;
				}
				jnsbx.a = num2;
				JNSN jnsn = new JNSN(LayoutItemType.CardCaption, jnsbx, null, new Rectangle(0, 0, A_7 + 1, num2));
				jnsn.b = 2;
				if (this.RootTable.Columns.b != null)
				{
					jnsn.a = A_3.Cells[this.RootTable.Columns.b.Index].a(this.ag());
				}
				if (this.W && GridEX.a(A_3))
				{
					jnsn.a = this.bt();
				}
				jnsbx.a.Add(jnsn);
				if (this.H)
				{
					JNSN jnsn2 = new JNSN(LayoutItemType.CardExpandBox, jnsbx, null, new Rectangle(A_7 - num2 - 2, 0, num2, num2));
					jnsn.d = num2 + 4;
					jnsbx.a.Add(jnsn2);
				}
				bool flag = false;
				GridEXColumn column = null;
				foreach (object obj in this.RootTable.Columns)
				{
					GridEXColumn gridEXColumn = (GridEXColumn)obj;
					if (gridEXColumn.ActAsSelector)
					{
						flag = gridEXColumn.Visible;
						column = gridEXColumn;
						break;
					}
				}
				if (flag)
				{
					jnsn.b += jnsn.a.Height + 2;
					Rectangle rect = jnsn.a;
					rect.Width = rect.Height;
					rect.X = 2;
					JNSN jnsn2 = new JNSN(LayoutItemType.CardSelector, jnsbx, column, rect);
					jnsbx.a.Add(jnsn2);
					jnsbx.a = jnsn2;
				}
			}
			int num3 = num2 + this.t;
			if (this.a == CardViewGridlines.FieldsOnly)
			{
				num3++;
			}
			int num4 = this.t;
			if (A_2 || JNSEE.a(A_3.a()).b() || !this.H)
			{
				A_7++;
				GridEXFormatStyle gridEXFormatStyle = A_6.a(A_3.RowStyle);
				GridEXFormatStyle gridEXFormatStyle2 = gridEXFormatStyle.a(A_3.a());
				Font font = gridEXFormatStyle2.a(this.Font);
				JNSDI.a(font.GetHeight(A_1));
				GridEXColumnSet[] array = new GridEXColumnSet[this.RootTable.ColumnSets.Count];
				foreach (object obj2 in this.RootTable.ColumnSets)
				{
					GridEXColumnSet gridEXColumnSet = (GridEXColumnSet)obj2;
					array[gridEXColumnSet.d] = gridEXColumnSet;
				}
				foreach (GridEXColumnSet gridEXColumnSet2 in array)
				{
					if (gridEXColumnSet2.Visible)
					{
						int width = gridEXColumnSet2.Width;
						int[] array2 = new int[this.RootTable.ColumnSetRowCount];
						int[] array3 = new int[gridEXColumnSet2.ColumnCount];
						for (int j = 0; j < this.RootTable.ColumnSetRowCount; j++)
						{
							for (int k = 0; k < gridEXColumnSet2.ColumnCount; k++)
							{
								GridEXColumn gridEXColumn2 = gridEXColumnSet2[j, k];
								if (gridEXColumn2 != null && gridEXColumn2.Visible && gridEXColumn2.CardViewCaptionVisible && gridEXColumn2.k == k && gridEXColumn2.j == j)
								{
									Image image = gridEXColumn2.HeaderImage;
									if (image == null)
									{
										image = this.i(gridEXColumn2.HeaderImageIndex);
										if (image == null)
										{
											image = this.a(gridEXColumn2.HeaderImageKey);
										}
									}
									GridEXFormatStyle gridEXFormatStyle3 = A_5.a(gridEXColumn2.HeaderStyle);
									JNSCC jnscc2 = JNSDI.a(gridEXFormatStyle3, !base.UseCompatibleTextRendering);
									int num5 = this.a(A_1, gridEXColumn2.Caption, gridEXFormatStyle3, jnscc2, image, gridEXColumn2);
									jnscc2.c();
									if (gridEXFormatStyle3 != A_5)
									{
										gridEXFormatStyle3.d();
									}
									if (num5 > array3[k])
									{
										array3[k] = num5;
									}
								}
							}
						}
						for (int l = 0; l < this.RootTable.ColumnSetRowCount; l++)
						{
							array2[l] = (int)gridEXFormatStyle2.a(this.Font).GetHeight(A_1);
							for (int m = 0; m < gridEXColumnSet2.ColumnCount; m++)
							{
								GridEXColumn gridEXColumn3 = gridEXColumnSet2[l, m];
								if (gridEXColumn3 != null && gridEXColumn3.Visible && gridEXColumn3.b() == l && gridEXColumn3.k == m)
								{
									int num6 = A_7 / gridEXColumnSet2.ColumnCount * gridEXColumn3.ColSpan;
									if (m + gridEXColumn3.ColSpan == gridEXColumnSet2.ColumnCount)
									{
										num6 += A_7 % gridEXColumnSet2.ColumnCount;
									}
									gridEXColumn3.s = num6;
									int num7 = 0;
									if (gridEXColumn3.RowSpan == 1)
									{
										num7 = array2[l];
									}
									else
									{
										for (int n = l; n >= l - gridEXColumn3.m + 1; n--)
										{
											num7 += array2[n];
										}
									}
									if (gridEXColumn3.ColumnType == ColumnType.BoundImage)
									{
										if (A_3.Cells[gridEXColumn3.Index].ImageSize.IsEmpty)
										{
											if (gridEXColumn3.BoundImageSize != Size.Empty)
											{
												num7 = gridEXColumn3.BoundImageSize.Height + gridEXColumn3.TopMargin + gridEXColumn3.BottomMargin;
											}
											else
											{
												Image image2 = A_3.Cells[gridEXColumn3.Index].Value as Image;
												if (image2 != null)
												{
													num7 = image2.Size.Height + gridEXColumn3.TopMargin + gridEXColumn3.BottomMargin;
												}
											}
										}
										else
										{
											num7 = A_3.Cells[gridEXColumn3.Index].ImageSize.Height + gridEXColumn3.TopMargin + gridEXColumn3.BottomMargin;
										}
									}
									else if (gridEXColumn3.ColumnType == ColumnType.Link || gridEXColumn3.ColumnType == ColumnType.Text || gridEXColumn3.ColumnType == ColumnType.ImageAndText)
									{
										GridEXFormatStyle gridEXFormatStyle4 = gridEXFormatStyle2.a(gridEXColumn3.CellStyle);
										GridEXFormatStyle gridEXFormatStyle5 = gridEXFormatStyle4.a(A_3.Cells[gridEXColumn3.Index].a());
										GridEXFormatStyle gridEXFormatStyle6 = gridEXFormatStyle5.a(A_3.Cells[gridEXColumn3.Index].FormatStyle);
										Font a_ = gridEXFormatStyle6.a(this.Font);
										JNSCC jnscc3 = gridEXColumn3.a(gridEXFormatStyle6, !base.UseCompatibleTextRendering);
										num7 = JNSDI.a(A_1, a_, A_3.Cells[gridEXColumn3.Index].Text, jnscc3, num6 - array3[m] - gridEXColumn3.LeftMargin - gridEXColumn3.RightMargin - 2, gridEXColumn3.MinLines, gridEXColumn3.MaxLines);
										jnscc3.c();
										if (gridEXColumn3.ColumnType == ColumnType.ImageAndText && num7 < num)
										{
											num7 = num;
										}
										num7 += gridEXColumn3.TopMargin + gridEXColumn3.BottomMargin;
										if (gridEXFormatStyle6 != gridEXFormatStyle5)
										{
											gridEXFormatStyle6.d();
										}
										if (gridEXFormatStyle5 != gridEXFormatStyle4)
										{
											gridEXFormatStyle5.d();
										}
										if (gridEXFormatStyle4 != gridEXFormatStyle2)
										{
											gridEXFormatStyle4.d();
										}
									}
									else if (gridEXColumn3.ColumnType == ColumnType.Image)
									{
										int num8 = num;
										Image image3 = A_3.Cells[gridEXColumn3.Index].Image;
										if (image3 != null)
										{
											num8 = image3.Height;
										}
										num7 = num8 + gridEXColumn3.TopMargin + gridEXColumn3.BottomMargin;
									}
									else if (gridEXColumn3.ColumnType == ColumnType.CheckBox)
									{
										num7 = 14 + gridEXColumn3.TopMargin + gridEXColumn3.BottomMargin;
									}
									gridEXColumn3.t = num7 + 2;
									if (gridEXColumn3.m > 1)
									{
										int num9 = 0;
										for (int num10 = gridEXColumn3.j; num10 < gridEXColumn3.j + gridEXColumn3.m - 1; num10++)
										{
											num9 += array2[num10];
										}
										num7 -= num9;
									}
									if (num7 > array2[l])
									{
										array2[l] = num7;
									}
								}
							}
							array2[l] += 2;
						}
						for (int num11 = 0; num11 < this.RootTable.ColumnSetRowCount; num11++)
						{
							num4 = this.t;
							for (int num12 = 0; num12 < gridEXColumnSet2.ColumnCount; num12++)
							{
								GridEXColumn gridEXColumn4 = gridEXColumnSet2[num11, num12];
								if (gridEXColumn4 != null && gridEXColumn4.Visible && gridEXColumn4.k == num12 && gridEXColumn4.j == num11)
								{
									if (gridEXColumn4.m > 1)
									{
										int num13 = 0;
										for (int num14 = num11; num14 < num11 + gridEXColumn4.m; num14++)
										{
											num13 += array2[num14];
										}
										num13 += this.t * (gridEXColumn4.m - 1);
										if (num13 > gridEXColumn4.t)
										{
											gridEXColumn4.t = num13;
										}
									}
									if (gridEXColumn4.CardViewCaptionVisible && num4 < A_7)
									{
										JNSN jnsn2 = new JNSN(LayoutItemType.CardHeader, jnsbx, gridEXColumn4);
										switch (this.a)
										{
										case CardViewGridlines.Vertical:
											jnsn2.a = BorderFlags.Right;
											if (this.t > 0)
											{
												jnsn2.a |= BorderFlags.Left;
											}
											break;
										case CardViewGridlines.Horizontal:
											jnsn2.a = BorderFlags.Bottom;
											if (this.t > 0)
											{
												jnsn2.a |= BorderFlags.Top;
											}
											break;
										case CardViewGridlines.Both:
											jnsn2.a = (BorderFlags.Right | BorderFlags.Bottom);
											if (this.t > 0)
											{
												jnsn2.a |= (BorderFlags.Left | BorderFlags.Top);
											}
											break;
										}
										int num15 = array3[num12];
										if (num4 + num15 > A_7)
										{
											num15 = A_7 - num4;
										}
										if (num15 > 0)
										{
											jnsn2.a = new Rectangle(num4, num3, num15, gridEXColumn4.t);
											if (gridEXColumn4.RowSpan == 1)
											{
												jnsn2.a.Height = array2[num11];
											}
											jnsbx.a.Add(jnsn2);
											num4 += jnsn2.a.Width + this.t;
										}
									}
									if (num4 < A_7)
									{
										JNSN jnsn2 = new JNSN(LayoutItemType.CardCell, jnsbx, gridEXColumn4);
										switch (this.a)
										{
										case CardViewGridlines.Vertical:
											jnsn2.a = BorderFlags.Right;
											if (this.t > 0)
											{
												jnsn2.a |= BorderFlags.Left;
											}
											break;
										case CardViewGridlines.Horizontal:
											jnsn2.a = BorderFlags.Bottom;
											if (this.t > 0)
											{
												jnsn2.a |= BorderFlags.Top;
											}
											break;
										case CardViewGridlines.Both:
											jnsn2.a = (BorderFlags.Right | BorderFlags.Bottom);
											if (this.t > 0)
											{
												jnsn2.a |= (BorderFlags.Left | BorderFlags.Top);
											}
											break;
										case CardViewGridlines.FieldsOnly:
											jnsn2.a = BorderFlags.All;
											break;
										}
										int num16 = gridEXColumn4.s;
										if (gridEXColumn4.CardViewCaptionVisible)
										{
											num16 -= array3[num12] + this.t * 2;
											if (gridEXColumn4.k + gridEXColumn4.l == gridEXColumnSet2.ColumnCount)
											{
												num16 -= this.t;
											}
										}
										else
										{
											num16 -= this.t * 2;
										}
										if (num16 + num4 >= A_7)
										{
											num16 = A_7 - num4 - 1;
										}
										if (num16 > 0)
										{
											jnsn2.a = new Rectangle(num4, num3, num16, gridEXColumn4.t);
											if (gridEXColumn4.RowSpan == 1)
											{
												jnsn2.a.Height = array2[num11];
											}
											jnsn2.a(gridEXColumn4);
											jnsbx.a.Add(jnsn2);
											num4 += jnsn2.a.Width + this.t;
										}
									}
								}
								else if (gridEXColumn4 == null || !gridEXColumn4.Visible || gridEXColumn4.j != num11)
								{
									num4 += A_7 / gridEXColumnSet2.ColumnCount;
								}
							}
							num3 += array2[num11] + this.t;
						}
					}
				}
			}
			if (this.a == CardViewGridlines.Both || this.a == CardViewGridlines.Horizontal || this.CardViewGridlines == CardViewGridlines.FieldsOnly)
			{
				num3--;
			}
			jnsbx.a = new Size(A_7 - 1, num3);
			return jnsbx;
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x0000AB00 File Offset: 0x00008D00
		private new int a(Graphics A_1, Font A_2, string A_3, int A_4, GridEXColumn A_5, GridEXFormatStyle A_6)
		{
			if (!JNSDI.b(A_3))
			{
				A_3 = JNSDI.a(A_3);
			}
			int num = (int)A_2.GetHeight(A_1);
			int num2 = num;
			if (A_5.WordWrap)
			{
				JNSCC jnscc = A_5.a(A_6, !base.UseCompatibleTextRendering);
				num2 = (int)jnscc.a(A_1, A_3, A_2, A_4).Height;
				jnscc.c();
				if (A_5.MinLines > 0 && num * A_5.MinLines > num2)
				{
					num2 = num * A_5.MinLines;
				}
				if (A_5.MaxLines > 0 && num2 > num * A_5.MaxLines)
				{
					num2 = num * A_5.MaxLines;
				}
			}
			return num2;
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x0000ABA0 File Offset: 0x00008DA0
		private void d(Graphics A_1)
		{
			this.a(A_1, false);
		}

		// Token: 0x060000CA RID: 202 RVA: 0x0000ABAC File Offset: 0x00008DAC
		private new void a(Graphics A_1, bool A_2)
		{
			this.h = 0;
			GridEXTable gridEXTable = this.RootTable;
			this.g = true;
			long num = DateTime.Now.Ticks;
			int i = base.ClientRectangle.Top;
			Rectangle clientRectangle = base.ClientRectangle;
			this.i = clientRectangle.Bottom;
			if (this.M)
			{
				foreach (object obj in this.a)
				{
					GridEXTable gridEXTable2 = (GridEXTable)obj;
					if (gridEXTable2.d)
					{
						gridEXTable2.a(clientRectangle.Width);
					}
				}
			}
			if (this.a == null)
			{
				this.a = new JNSK();
			}
			if (this.b == null)
			{
				this.b = new JNSK();
			}
			if (this.c == null)
			{
				this.c = new JNSK();
			}
			this.a.a(this.d == null);
			this.b.a();
			this.c.a();
			if (this.RootTable != null)
			{
				this.d = this.RootTable.a(false);
				if (this.d > clientRectangle.Width)
				{
					int num2 = 0;
					if (this.bu() > 0)
					{
						num2 += this.q * this.RootTable.Groups.Count;
						if (this.RootTable.CellLayoutMode == CellLayoutMode.UseColumns)
						{
							for (int j = 0; j < this.bu(); j++)
							{
								GridEXColumn columnInPosition = this.RootTable.Columns.GetColumnInPosition(j);
								if (columnInPosition.Visible)
								{
									num2 += columnInPosition.Width;
								}
							}
						}
						else
						{
							for (int k = 0; k < this.bu(); k++)
							{
								if (k < this.RootTable.ColumnSets.Count)
								{
									GridEXColumnSet columnSetInPosition = this.RootTable.ColumnSets.GetColumnSetInPosition(k);
									if (columnSetInPosition.Visible)
									{
										num2 += columnSetInPosition.Width;
									}
								}
							}
						}
					}
					int a_ = clientRectangle.Width - num2;
					base.a(0, this.d - num2 - 1, a_, this.b);
					if (!base.i())
					{
						this.g = false;
					}
					base.b(true);
					base.HorizontalScroll.SmallChange = 8;
					if (!this.g)
					{
						return;
					}
				}
				else
				{
					this.d(0);
					if (base.i())
					{
						this.g = false;
					}
					base.b(false);
					if (!this.g)
					{
						return;
					}
				}
				i += this.a(this.b, A_1);
				if (this.RootTable.f())
				{
					GridEXFormatStyle gridEXFormatStyle = this.b(this.RootTable);
					JNSM jnsm = this.RootTable.a(A_1, null, null, gridEXFormatStyle, this.bu(), false);
					gridEXFormatStyle.d();
					jnsm.a(new Point(base.ClientRectangle.Left, i));
					i += jnsm.a;
					this.h = i;
					if (this.q)
					{
						jnsm.a = true;
					}
					this.b.a(jnsm);
				}
				if (this.a != FilterMode.None)
				{
					GridEXFormatStyle gridEXFormatStyle = this.a(this.RootTable);
					JNSM jnsm = this.RootTable.a(A_1, gridEXFormatStyle, this.bu());
					jnsm.a = this.aj();
					gridEXFormatStyle.d();
					jnsm.a(new Point(base.ClientRectangle.Left, i));
					i += jnsm.a;
					this.h = i;
					this.b.a(jnsm);
				}
				int num3 = this.c;
				if (A_2)
				{
					this.c = 0;
				}
				JanusRowManager janusRowManager = this.aP();
				this.a.a();
				if (this.RootTable.i() && this.RootTable.a() == NewRowPosition.TopRow && this.a.a() != null)
				{
					GridEXRow gridEXRow = this.g(this.a.a());
					gridEXRow.c = false;
					this.a(gridEXRow, false);
					GridEXFormatStyle gridEXFormatStyle = this.i(this.RootTable);
					JNSM jnsm = this.RootTable.a(A_1, gridEXRow, null, gridEXFormatStyle, this.bu());
					gridEXFormatStyle.d();
					jnsm.a = gridEXRow;
					jnsm.a(new Point(base.ClientRectangle.Left, i));
					i += jnsm.a;
					this.b.a(jnsm);
					this.h = i;
				}
				if (this.a == TotalRowPosition.BottomFixed && this.a.a() != null)
				{
					GridEXRow gridEXRow = this.g(this.a.a());
					if (gridEXRow.RowType == RowType.TotalRow && gridEXRow.Table == this.RootTable)
					{
						gridEXRow.c = false;
						this.a(gridEXRow, false);
						GridEXFormatStyle gridEXFormatStyle = this.f(this.RootTable);
						JNSM jnsm = this.RootTable.d(A_1, gridEXRow, null, gridEXFormatStyle, this.bu());
						gridEXFormatStyle.d();
						jnsm.a = gridEXRow;
						this.i -= jnsm.a;
						jnsm.a(new Point(base.ClientRectangle.Left, this.i));
						this.c.a(jnsm);
					}
				}
				int num4 = i;
				JanusRow janusRow = null;
				if (num3 >= 0 && num3 < janusRowManager.Count)
				{
					janusRow = janusRowManager[num3];
				}
				JanusRow janusRow2 = null;
				bool flag = true;
				int num5 = -1;
				bool flag2 = false;
				while (janusRow != null && (i < this.i || A_2))
				{
					GridEXTable gridEXTable3 = (GridEXTable)janusRow.Table;
					JNSM jnsm;
					if (gridEXTable != gridEXTable3)
					{
						if (this.u > 0)
						{
							if (janusRow2 == null && num3 > 0)
							{
								janusRow2 = janusRowManager[num3 - 1];
							}
							if (janusRow2 != null)
							{
								flag2 = true;
								if (this.d != null)
								{
									jnsm = this.d.a(LayoutRowType.Space, janusRow, true);
								}
								else
								{
									jnsm = null;
								}
								if (jnsm == null)
								{
									jnsm = gridEXTable3.a(A_1, janusRow, janusRow2, this.u, false);
									jnsm.a = janusRow;
								}
								jnsm.a(new Point(base.ClientRectangle.Left, i));
								this.a.a(jnsm);
								i += jnsm.a;
							}
							if (flag)
							{
								janusRow2 = null;
							}
						}
						if ((gridEXTable3.l() || JNSEE.c(janusRow) || janusRow2 == null) && gridEXTable3.f())
						{
							if (this.d != null)
							{
								jnsm = this.d.a(LayoutRowType.ColumnHeader, janusRow, true);
							}
							else
							{
								jnsm = null;
							}
							if (jnsm == null)
							{
								GridEXFormatStyle gridEXFormatStyle = this.b(gridEXTable3);
								jnsm = gridEXTable3.a(A_1, janusRow, janusRow2, gridEXFormatStyle, this.bu(), false);
								gridEXFormatStyle.d();
								jnsm.a = janusRow;
							}
							jnsm.a(new Point(base.ClientRectangle.Left, i));
							if (flag2)
							{
								jnsm.a = true;
								flag2 = false;
							}
							this.a.a(jnsm);
							i += jnsm.a;
						}
						gridEXTable = gridEXTable3;
					}
					flag = false;
					GridEXRow gridEXRow = this.g(janusRow);
					this.a(gridEXRow, false);
					gridEXRow.c = false;
					switch (gridEXRow.RowType)
					{
					case RowType.NewRecord:
						if (this.d != null)
						{
							jnsm = this.d.a(LayoutRowType.NewRow, janusRow, true);
						}
						else
						{
							jnsm = null;
						}
						if (jnsm == null)
						{
							GridEXFormatStyle gridEXFormatStyle;
							if (gridEXTable3.a() == NewRowPosition.TopRow)
							{
								gridEXFormatStyle = this.i(gridEXTable3);
								jnsm = gridEXTable3.a(A_1, gridEXRow, janusRow2, gridEXFormatStyle, this.bu());
							}
							else
							{
								num5 = janusRow.ParentRow.PositionOfChild(janusRow);
								gridEXFormatStyle = this.a(gridEXTable3, num5);
								jnsm = gridEXTable3.a(A_1, gridEXRow, janusRow2, gridEXFormatStyle, base.ClientRectangle.Width, this.bu());
								jnsm.a = LayoutRowType.NewRow;
							}
							gridEXFormatStyle.d();
						}
						break;
					case RowType.GroupHeader:
						if (this.d != null)
						{
							jnsm = this.d.a(LayoutRowType.GroupHeaderRow, janusRow, true);
						}
						else
						{
							jnsm = null;
						}
						if (jnsm == null)
						{
							GridEXFormatStyle gridEXFormatStyle = this.g(gridEXTable3);
							jnsm = gridEXTable3.g(A_1, gridEXRow, janusRow2, gridEXFormatStyle, this.bu());
							gridEXFormatStyle.d();
						}
						break;
					case RowType.GroupFooter:
						if (this.d != null)
						{
							jnsm = this.d.a(LayoutRowType.GroupTotalRow, janusRow, true);
						}
						else
						{
							jnsm = null;
						}
						if (jnsm == null)
						{
							GridEXFormatStyle gridEXFormatStyle = this.h(gridEXTable3);
							jnsm = gridEXTable3.f(A_1, gridEXRow, janusRow2, gridEXFormatStyle, this.bu());
							gridEXFormatStyle.d();
						}
						break;
					case RowType.TotalRow:
						if (this.d != null)
						{
							jnsm = this.d.a(LayoutRowType.TotalRow, janusRow, true);
						}
						else
						{
							jnsm = null;
						}
						if (jnsm == null)
						{
							GridEXFormatStyle gridEXFormatStyle = this.f(gridEXTable3);
							if (gridEXTable3.a())
							{
								jnsm = gridEXTable3.d(A_1, gridEXRow, null, gridEXFormatStyle, this.bu());
							}
							else
							{
								jnsm = gridEXTable3.d(A_1, gridEXRow, janusRow2, gridEXFormatStyle, this.bu());
							}
							gridEXFormatStyle.d();
						}
						break;
					default:
						if (this.d != null)
						{
							jnsm = this.d.a(LayoutRowType.DataRow, janusRow, true);
						}
						else
						{
							jnsm = null;
						}
						if (jnsm == null)
						{
							num5 = janusRow.ParentRow.PositionOfChild(janusRow);
							GridEXFormatStyle gridEXFormatStyle = this.a(gridEXTable3, num5);
							jnsm = gridEXTable3.a(A_1, gridEXRow, janusRow2, gridEXFormatStyle, base.ClientRectangle.Width, this.bu());
							gridEXFormatStyle.d();
						}
						break;
					}
					if (gridEXRow.Table == this.RootTable)
					{
						num5 = gridEXRow.a();
					}
					jnsm.a = gridEXRow;
					jnsm.e = num3;
					jnsm.a(new Point(base.ClientRectangle.Left, i));
					if (flag2)
					{
						jnsm.a = true;
						flag2 = false;
					}
					jnsm.a = janusRow;
					this.a.a(jnsm);
					i += jnsm.a;
					janusRow2 = janusRow;
					num3++;
					if (num3 < janusRowManager.Count)
					{
						janusRow = janusRowManager[num3];
					}
					else
					{
						janusRow = null;
					}
				}
				if (this.O && i < this.i)
				{
					GridEXRow gridEXRow = new GridEXRow(this.a.a(), this);
					while (i < this.i)
					{
						num5++;
						GridEXFormatStyle gridEXFormatStyle = this.a(this.RootTable, num5);
						JNSM jnsm = this.RootTable.a(A_1, gridEXRow, janusRow2, gridEXFormatStyle, base.ClientRectangle.Width, this.bu());
						gridEXFormatStyle.d();
						jnsm.a = LayoutRowType.EmptyRow;
						janusRow2 = this.a.a();
						jnsm.a = gridEXRow;
						jnsm.e = num5;
						jnsm.a(new Point(base.ClientRectangle.Left, i));
						this.a.a(jnsm);
						i += jnsm.a;
					}
				}
				this.a.a(num4, this.i - num4);
				if (this.RowCount > this.a.c())
				{
					base.b(0, this.RowCount - 1, this.a.c(), this.c);
					base.a(true);
				}
				else
				{
					this.FirstRow = 0;
					base.a(false);
				}
				this.a.d();
				num = (DateTime.Now.Ticks - num) / 10000L;
				return;
			}
			base.a(false);
			base.b(false);
			this.d(0);
			this.d = clientRectangle.Width;
			this.a(this.b, A_1);
		}

		// Token: 0x060000CB RID: 203 RVA: 0x0000B718 File Offset: 0x00009918
		internal new void a(GridEXRow A_1, bool A_2)
		{
			if (A_1 != null && A_1.a() != null && A_1.a().ParentRow != null && (!A_1.e || A_2))
			{
				if (this.W && (A_1.RowType == RowType.Record || A_1.RowType == RowType.NewRecord))
				{
					if (A_1.DataRow != null)
					{
						A_1.j = false;
						GridEX.a(A_1);
					}
					foreach (object obj in ((IEnumerable)A_1.Cells))
					{
						GridEXCell a_ = (GridEXCell)obj;
						this.a(a_);
					}
				}
				if (A_1.RowType == RowType.Record)
				{
					if (A_1.DataRow == null)
					{
						goto IL_22A;
					}
					using (IEnumerator enumerator2 = A_1.Table.FormatConditions.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							object obj2 = enumerator2.Current;
							GridEXFormatCondition gridEXFormatCondition = (GridEXFormatCondition)obj2;
							if (gridEXFormatCondition.Enabled && gridEXFormatCondition.a(A_1.a()))
							{
								if (gridEXFormatCondition.TargetColumn == null)
								{
									A_1.a(gridEXFormatCondition.FormatStyle, gridEXFormatCondition.AllowMerge);
								}
								else
								{
									A_1.Cells[gridEXFormatCondition.TargetColumn.Index].a(gridEXFormatCondition.FormatStyle, gridEXFormatCondition.AllowMerge);
								}
								A_1.b(gridEXFormatCondition.PreviewRowFormatStyle, gridEXFormatCondition.AllowMerge);
							}
						}
						goto IL_22A;
					}
				}
				if (A_1.RowType == RowType.GroupHeader)
				{
					if (A_1.Table.UseGroupCondition && A_1.Table.ShowGroupConditionCount)
					{
						JanusRow[] dataRows = A_1.a().GetDataRows(A_1.Table, A_1.Table.GroupCondition);
						int num = dataRows.Length;
						A_1.a = num;
						if (num > 0)
						{
							A_1.a(A_1.Table.GroupCondition.FormatStyle, false);
						}
					}
					else if (A_1.Table.UseGroupCondition)
					{
						JanusRow[] dataRows2 = A_1.a().GetDataRows(A_1.Table, A_1.Table.GroupCondition);
						int num2 = dataRows2.Length;
						if (num2 > 0)
						{
							A_1.a(A_1.Table.GroupCondition.FormatStyle, false);
						}
					}
					else
					{
						A_1.a = 0;
					}
				}
				IL_22A:
				this.OnFormattingRow(new RowLoadEventArgs(A_1));
				A_1.e = true;
			}
		}

		// Token: 0x060000CC RID: 204 RVA: 0x0000B980 File Offset: 0x00009B80
		internal new void a(JanusRow A_1)
		{
			if (A_1 == null)
			{
				return;
			}
			GridEXRow gridEXRow = null;
			gridEXRow = this.a.a(A_1);
			bool flag = false;
			foreach (object obj in this.a)
			{
				GridEXRow gridEXRow2 = (GridEXRow)obj;
				if (gridEXRow2.a() != null && gridEXRow2.a().IsDescendentOf(A_1))
				{
					flag = true;
					gridEXRow2.c = true;
				}
			}
			if (gridEXRow != null)
			{
				flag = true;
				gridEXRow.c = true;
			}
			if (flag)
			{
				this.a.d();
				this.n();
			}
			bool flag2 = false;
			if (A_1 != null && JNSEE.a(A_1).a() && A_1.DataRow == null)
			{
				this.u(A_1.RowManagerPosition);
			}
			if (this.b != null && this.b.a() != null && (this.b.a() == A_1 || this.b.a().DataSourceManager == null))
			{
				this.i(false);
				flag2 = true;
				this.c(null);
				this.a = null;
			}
			try
			{
				if (flag2)
				{
					if (!this.A)
					{
						if (A_1.RowManagerPosition < this.RowCount)
						{
							this.u = true;
							this.m(A_1.RowManagerPosition);
							this.u = false;
						}
						else
						{
							this.m(A_1.RowManagerPosition - 1);
						}
					}
				}
				else if (this.b != null && !this.a.RowManager.IsIndexSuspend)
				{
					this.m(this.b.Position);
				}
			}
			catch
			{
			}
			this.n();
		}

		// Token: 0x060000CD RID: 205 RVA: 0x0000BB28 File Offset: 0x00009D28
		internal new void b(JanusRow A_1)
		{
			if (A_1 == null)
			{
				return;
			}
			GridEXRow gridEXRow = null;
			gridEXRow = this.a.a(A_1);
			bool flag = false;
			foreach (object obj in this.a)
			{
				GridEXRow gridEXRow2 = (GridEXRow)obj;
				if (gridEXRow2.RowType == RowType.GroupHeader || gridEXRow2.RowType == RowType.TotalRow)
				{
					flag = true;
					gridEXRow2.c = true;
				}
				if (A_1 != null && A_1.IsDescendentOf(gridEXRow2.a()))
				{
					flag = true;
					gridEXRow2.c = true;
				}
			}
			flag |= (gridEXRow != null);
			if (flag)
			{
				this.a.d();
				this.n();
			}
			if (this.b != null && this.b.a() == A_1)
			{
				this.c(A_1);
			}
			this.n();
		}

		// Token: 0x060000CE RID: 206 RVA: 0x0000BC08 File Offset: 0x00009E08
		internal new void a(JanusRow A_1, JanusRow A_2)
		{
			foreach (object obj in ((IEnumerable)this.SelectedItems))
			{
				GridEXSelectedItem gridEXSelectedItem = (GridEXSelectedItem)obj;
				if (gridEXSelectedItem.a == A_1)
				{
					gridEXSelectedItem.a = A_2;
				}
			}
		}

		// Token: 0x060000CF RID: 207 RVA: 0x0000BC6C File Offset: 0x00009E6C
		internal void c(JanusRow A_1)
		{
			if (this.b != null && this.b.a() == A_1 && this.b.a())
			{
				this.b.Format();
				return;
			}
			GridEXRow gridEXRow = this.a.a(A_1);
			bool flag = false;
			bool flag2 = false;
			if (this.b != null && this.b.a() == A_1)
			{
				gridEXRow = this.b;
			}
			if (gridEXRow != null)
			{
				gridEXRow.c = true;
				flag = true;
				if (gridEXRow == this.b)
				{
					flag2 = true;
				}
			}
			if (flag)
			{
				this.a.d();
				this.n();
			}
			if (flag2)
			{
				if (this.EditMode == EditMode.EditOn)
				{
					this.i(false);
				}
				if (this.b.h && !this.b.a())
				{
					this.b.CancelEdit();
				}
				if (!this.b.h)
				{
					this.i = true;
					return;
				}
				foreach (object obj in ((IEnumerable)this.b.Cells))
				{
					GridEXCell gridEXCell = (GridEXCell)obj;
					gridEXCell.b = false;
				}
				this.a(this.b, true);
			}
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x0000BDB8 File Offset: 0x00009FB8
		internal new ArrayList a(GridEXPrintDocument A_1)
		{
			this.aP();
			bool a_ = false;
			if (A_1.PrinterSettings.PrintRange == PrintRange.Selection)
			{
				a_ = true;
			}
			ArrayList arrayList;
			if (A_1.PrintHierarchical && this.a == View.TableView && this.Hierarchical)
			{
				arrayList = this.a.b(A_1.PrintCollapsedRows, a_);
			}
			else if (this.a == View.TableView)
			{
				arrayList = this.a.a(A_1.PrintCollapsedRows, a_);
			}
			else
			{
				arrayList = this.a.a(false, a_);
			}
			if (this.a == View.TableView && this.a == TotalRowPosition.BottomFixed && this.a.a() != null)
			{
				arrayList.Add(this.a.a());
			}
			return arrayList;
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x0000BE68 File Offset: 0x0000A068
		private new int a(JNSK A_1, Graphics A_2)
		{
			int result = 0;
			int top = base.ClientRectangle.Top;
			if (!this.GroupByBoxVisible || this.RootTable == null)
			{
				this.j = 0;
				return result;
			}
			result = this.a(A_1, A_2, this.RootTable, this.s, top);
			this.j = result;
			return result;
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x0000BEC0 File Offset: 0x0000A0C0
		private new int a(JNSK A_1, Graphics A_2, GridEXTable A_3, bool A_4, int A_5)
		{
			int num = 0;
			JNSM jnsm = new JNSM(LayoutRowType.GroupByBox, A_3);
			if (!A_3.r())
			{
				if (!A_3.s())
				{
					string text = this.BuiltInTexts[GridEXBuiltInText.GroupByBoxInfo];
					GridEXFormatStyle gridEXFormatStyle = this.j(A_3);
					if (A_4)
					{
						num = (int)gridEXFormatStyle.a(this.Font).GetHeight(A_2) + 7;
					}
					else
					{
						num = (int)gridEXFormatStyle.a(this.Font).GetHeight(A_2) + 9;
					}
					JNSN jnsn = new JNSN(LayoutItemType.GroupByBoxInfo, jnsm, null);
					jnsn.e = false;
					JNSCC jnscc = jnsn.a(gridEXFormatStyle, !base.UseCompatibleTextRendering);
					int width = (int)jnscc.a(A_2, text, gridEXFormatStyle.a(this.Font), 0).Width + 8;
					int num2 = 5;
					jnsn.a = new Rectangle(4 + A_3.HierarchyLevel * this.p, num2, width, num);
					jnsn.b = 4;
					if (text.Length > 0)
					{
						jnsn.a = jnsm;
						jnsm.a.Add(jnsn);
					}
					num += 11;
					gridEXFormatStyle.d();
				}
				else
				{
					GridEXFormatStyle gridEXFormatStyle2 = this.j(A_3);
					num = (int)gridEXFormatStyle2.a(this.Font).GetHeight(A_2) + 4;
					JNSN jnsn = new JNSN(LayoutItemType.GroupByBoxTableHeader, jnsm, null);
					jnsn.e = false;
					JNSCC jnscc2 = jnsn.a(gridEXFormatStyle2, !base.UseCompatibleTextRendering);
					int num3 = (int)jnscc2.a(A_2, A_3.Caption, gridEXFormatStyle2.a(this.Font), 0).Width + 4;
					jnscc2.c();
					if (A_3.q())
					{
						num3 += this.ah().Width + 4;
						if (num < this.ah().Width + 4)
						{
							num = this.ah().Width + 4;
						}
					}
					int num2;
					if (A_3.a())
					{
						num2 = 5;
					}
					else
					{
						num2 = 0;
					}
					jnsn.a = new Rectangle(4 + A_3.HierarchyLevel * this.p, num2, num3, num);
					jnsn.b = 2;
					jnsn.a = jnsm;
					jnsm.a.Add(jnsn);
					num += num2 + 5;
					gridEXFormatStyle2.d();
				}
			}
			else
			{
				int num4 = 0;
				int num5 = 4 + A_3.HierarchyLevel * this.p;
				int num6;
				if (A_3.a())
				{
					num6 = 5;
				}
				else
				{
					num6 = 0;
				}
				if (A_4)
				{
					GridEXFormatStyle gridEXFormatStyle3 = this.j(A_3);
					num4 = (int)gridEXFormatStyle3.a(this.Font).GetHeight(A_2) + 4;
					JNSN jnsn = new JNSN(LayoutItemType.GroupByBoxTableHeader, jnsm, null);
					jnsn.e = false;
					JNSCC jnscc3 = jnsn.a(gridEXFormatStyle3, !base.UseCompatibleTextRendering);
					int num7 = (int)jnscc3.a(A_2, A_3.Caption, gridEXFormatStyle3.a(this.Font), 0).Width + 4;
					if (A_3.q())
					{
						num7 += this.ah().Width + 4;
						if (num4 < this.ah().Width + 4)
						{
							num4 = this.ah().Width + 4;
						}
					}
					jnsn.a = new Rectangle(num5, num6, num7, num4);
					jnsn.b = 2;
					jnsn.a = jnsm;
					jnsm.a.Add(jnsn);
					num5 += jnsn.a.Width + 8;
					gridEXFormatStyle3.d();
					GridEXFormatStyle gridEXFormatStyle4 = this.b(A_3);
					foreach (object obj in A_3.Groups)
					{
						GridEXGroup a_ = (GridEXGroup)obj;
						jnsn = this.a(A_2, a_, gridEXFormatStyle4);
						jnsn.a = jnsm;
						jnsn.a.Offset(num5, num6);
						jnsm.a.Add(jnsn);
						num5 += jnsn.a.Width + 8;
						if (jnsn.a.Height > num4)
						{
							num4 = jnsn.a.Height;
						}
					}
					gridEXFormatStyle4.d();
					num = num6 + num4;
					num += 5;
					JNSN jnsn2 = null;
					Point point = new Point(0, 0);
					int count = jnsm.a.Count;
					for (int i = 0; i < count; i++)
					{
						JNSN jnsn3 = (JNSN)jnsm.a[i];
						if (jnsn2 != null)
						{
							int height = jnsn2.a.Height;
							if (height > jnsn3.a.Height)
							{
								height = jnsn3.a.Height;
							}
							jnsn = new JNSN(LayoutItemType.GroupByBoxConnector, jnsm, null);
							jnsn.e = false;
							jnsn.a = new Rectangle(point.X, point.Y, 7, height);
							jnsn.a = (BorderFlags.ConnectorLeft | BorderFlags.ConnectorRight);
							jnsn.a = jnsm;
							jnsm.a.Add(jnsn);
						}
						point = new Point(jnsn3.a.Right, jnsn3.a.Top);
						jnsn2 = jnsn3;
					}
				}
				else
				{
					GridEXFormatStyle gridEXFormatStyle5 = this.b(A_3);
					foreach (object obj2 in A_3.Groups)
					{
						GridEXGroup a_2 = (GridEXGroup)obj2;
						JNSN jnsn = this.a(A_2, a_2, gridEXFormatStyle5);
						jnsn.a = jnsm;
						jnsn.a.Offset(num5, num6);
						jnsm.a.Add(jnsn);
						num5 += jnsn.a.Width + 8;
						num6 += jnsn.a.Height / 2;
						num4 = jnsn.a.Bottom;
					}
					gridEXFormatStyle5.d();
					num = num4;
					num += 5;
					JNSN jnsn4 = null;
					Point point2 = new Point(0, 0);
					int count2 = jnsm.a.Count;
					for (int j = 0; j < count2; j++)
					{
						JNSN jnsn5 = (JNSN)jnsm.a[j];
						if (jnsn4 != null)
						{
							int height2 = jnsn5.a.Bottom - jnsn4.a.Bottom;
							JNSN jnsn = new JNSN(LayoutItemType.GroupByBoxConnector, jnsm, null);
							jnsn.e = false;
							jnsn.a = new Rectangle(point2.X, point2.Y, 22, height2);
							jnsn.a = (BorderFlags.ConnectorTop | BorderFlags.ConnectorRight);
							jnsm.a.Add(jnsn);
						}
						point2 = new Point(jnsn5.a.Right - 15, jnsn5.a.Bottom);
						jnsn4 = jnsn5;
					}
				}
			}
			if (!A_3.a())
			{
				JNSN jnsn = new JNSN(LayoutItemType.GroupByBoxConnector, jnsm, null);
				jnsn.e = false;
				jnsn.a = (BorderFlags.ConnectorTop | BorderFlags.ConnectorRight);
				int num8 = 0;
				int num9 = num;
				int num10 = A_1.a() - 1;
				while (num10 >= 0 && A_1.a(num10).Table != jnsm.Table.ParentTable)
				{
					num8 -= A_1.a(num10).a;
					num9 += A_1.a(num10).a;
					num10--;
				}
				jnsn.a = new Rectangle(4 + (A_3.HierarchyLevel - 1) * this.p, -5, this.p - 1, num);
				jnsn.c = num8;
				jnsm.a.Add(jnsn);
			}
			jnsm.a = num;
			jnsm.a(new Point(base.ClientRectangle.Left, A_5));
			A_5 += num;
			A_1.a(jnsm);
			if (this.s)
			{
				foreach (object obj3 in A_3.ChildTables)
				{
					GridEXTable gridEXTable = (GridEXTable)obj3;
					if (gridEXTable.r() || gridEXTable.s())
					{
						int num11 = this.a(A_1, A_2, gridEXTable, true, A_5);
						A_5 += num11;
						num += num11;
					}
				}
			}
			return num;
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x0000C6B4 File Offset: 0x0000A8B4
		private new JNSN a(Graphics A_1, GridEXGroup A_2, GridEXFormatStyle A_3)
		{
			GridEXFormatStyle gridEXFormatStyle;
			if (A_2.Column != null)
			{
				gridEXFormatStyle = A_3.a(A_2.Column.HeaderStyle);
			}
			else
			{
				gridEXFormatStyle = new GridEXFormatStyle(A_3);
			}
			JNSN jnsn = new JNSN(LayoutItemType.GroupByBoxHeader, null, A_2.Column);
			jnsn.a = A_2;
			jnsn.e = false;
			Image image = jnsn.b(this.ag());
			if (image == null)
			{
				image = this.a(jnsn.a());
			}
			if (image == null)
			{
				image = this.i(jnsn.a());
			}
			int num = (int)gridEXFormatStyle.a(this.Font).GetHeight(A_1);
			if (image != null && num < image.Height)
			{
				num = image.Height;
			}
			int num2 = 0;
			if (A_2.Table.HeaderLines > 1)
			{
				num = num * A_2.Table.HeaderLines + 2;
			}
			num += 5;
			if (A_2.HeaderCaption.Length > 0)
			{
				num2 = (int)A_1.MeasureString(A_2.HeaderCaption, gridEXFormatStyle.a(this.Font), new SizeF(0f, (float)num)).Width;
			}
			if (image != null)
			{
				num2 += image.Width + 4;
			}
			num2 += 32;
			jnsn.a = new Rectangle(0, 0, num2, num);
			jnsn.b = 1;
			jnsn.d = 1;
			jnsn.c = 1;
			if (gridEXFormatStyle != A_3)
			{
				gridEXFormatStyle.d();
			}
			return jnsn;
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x0000C800 File Offset: 0x0000AA00
		private new bool a(int A_1, int A_2)
		{
			this.j = true;
			Size dragSize = SystemInformation.DragSize;
			this.a = new Point(A_1, A_2);
			this.b = new Rectangle(A_1 - dragSize.Width / 2, A_2 - dragSize.Height / 2, dragSize.Width, dragSize.Height);
			return true;
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x0000C858 File Offset: 0x0000AA58
		private void e(Graphics A_1)
		{
			while (!this.g)
			{
				this.a(A_1);
			}
			this.p();
			this.a(A_1, base.ClientRectangle, this.o(), false, true);
			if (this.a == View.TableView)
			{
				this.g(A_1);
			}
			else
			{
				this.f(A_1);
			}
			if (this.f != null && !this.f.a(this.a.a()))
			{
				this.h(A_1);
			}
			base.a(A_1);
			if (this.RootTable != null)
			{
				this.RootTable.f();
			}
			this.af();
			this.ag = true;
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x0000C8F8 File Offset: 0x0000AAF8
		private new GridEXFormatStyle a(GridEXTable A_1)
		{
			GridEXFormatStyle gridEXFormatStyle = this.e(A_1);
			GridEXFormatStyle result = gridEXFormatStyle.a(this.t);
			gridEXFormatStyle.d();
			return result;
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x0000C924 File Offset: 0x0000AB24
		internal new GridEXFormatStyle b(GridEXTable A_1)
		{
			GridEXFormatStyle gridEXFormatStyle = this.f.a(this.v, this.bq(), this.br(), this.c);
			if (A_1 != null && !A_1.HeaderFormatStyle.b())
			{
				GridEXFormatStyle gridEXFormatStyle2 = gridEXFormatStyle.a(A_1.HeaderFormatStyle);
				gridEXFormatStyle.d();
				gridEXFormatStyle = gridEXFormatStyle2;
			}
			return gridEXFormatStyle;
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x0000C980 File Offset: 0x0000AB80
		internal GridEXFormatStyle c(GridEXTable A_1)
		{
			GridEXFormatStyle gridEXFormatStyle = this.b(A_1);
			GridEXFormatStyle gridEXFormatStyle2 = gridEXFormatStyle.a(this.g);
			if (A_1 != null && !A_1.TableHeaderFormatStyle.b())
			{
				GridEXFormatStyle gridEXFormatStyle3 = gridEXFormatStyle.a(A_1.TableHeaderFormatStyle);
				if (gridEXFormatStyle3 != gridEXFormatStyle2)
				{
					gridEXFormatStyle2.d();
				}
				gridEXFormatStyle2 = gridEXFormatStyle3;
			}
			if (gridEXFormatStyle2 != gridEXFormatStyle)
			{
				gridEXFormatStyle.d();
			}
			return gridEXFormatStyle2;
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x0000C9D8 File Offset: 0x0000ABD8
		internal GridEXFormatStyle d(GridEXTable A_1)
		{
			GridEXFormatStyle gridEXFormatStyle = this.b(A_1);
			GridEXFormatStyle gridEXFormatStyle2 = gridEXFormatStyle.a(this.e);
			if (A_1 != null && !A_1.RowHeaderFormatStyle.b())
			{
				GridEXFormatStyle gridEXFormatStyle3 = gridEXFormatStyle.a(A_1.RowHeaderFormatStyle);
				if (gridEXFormatStyle3 != gridEXFormatStyle2)
				{
					gridEXFormatStyle2.d();
				}
				gridEXFormatStyle2 = gridEXFormatStyle3;
			}
			if (gridEXFormatStyle2 != gridEXFormatStyle)
			{
				gridEXFormatStyle.d();
			}
			return gridEXFormatStyle2;
		}

		// Token: 0x060000DA RID: 218 RVA: 0x0000CA30 File Offset: 0x0000AC30
		internal GridEXFormatStyle e(GridEXTable A_1)
		{
			GridEXFormatStyle gridEXFormatStyle = this.d.a(this.v, this.bq(), this.br(), this.c);
			if (A_1 != null && A_1.RowFormatStyle != null)
			{
				GridEXFormatStyle gridEXFormatStyle2 = gridEXFormatStyle.a(A_1.RowFormatStyle);
				if (gridEXFormatStyle2 != gridEXFormatStyle)
				{
					gridEXFormatStyle.d();
					gridEXFormatStyle = gridEXFormatStyle2;
				}
			}
			return gridEXFormatStyle;
		}

		// Token: 0x060000DB RID: 219 RVA: 0x0000CA88 File Offset: 0x0000AC88
		internal new GridEXFormatStyle a(GridEXTable A_1, int A_2)
		{
			if (!this.J)
			{
				return this.e(A_1);
			}
			GridEXFormatStyle gridEXFormatStyle;
			if (A_2 % 2 == 0)
			{
				gridEXFormatStyle = this.e(A_1);
			}
			else
			{
				GridEXFormatStyle gridEXFormatStyle2 = this.e(A_1);
				gridEXFormatStyle = gridEXFormatStyle2.a(this.h);
				if (A_1 != null && A_1.AlternatingRowFormatStyle != null)
				{
					GridEXFormatStyle gridEXFormatStyle3 = gridEXFormatStyle.a(A_1.AlternatingRowFormatStyle);
					if (gridEXFormatStyle3 != gridEXFormatStyle)
					{
						gridEXFormatStyle.d();
						gridEXFormatStyle = gridEXFormatStyle3;
					}
				}
				if (gridEXFormatStyle != gridEXFormatStyle2)
				{
					gridEXFormatStyle2.d();
				}
			}
			return gridEXFormatStyle;
		}

		// Token: 0x060000DC RID: 220 RVA: 0x0000CAFC File Offset: 0x0000ACFC
		internal GridEXFormatStyle f(GridEXTable A_1)
		{
			GridEXFormatStyle gridEXFormatStyle = this.e(A_1);
			GridEXFormatStyle gridEXFormatStyle2 = gridEXFormatStyle.a(this.m);
			if (A_1 != null && A_1.TotalRowFormatStyle != null)
			{
				GridEXFormatStyle gridEXFormatStyle3 = gridEXFormatStyle2.a(A_1.TotalRowFormatStyle);
				gridEXFormatStyle2.d();
				gridEXFormatStyle2 = gridEXFormatStyle3;
			}
			gridEXFormatStyle.d();
			return gridEXFormatStyle2;
		}

		// Token: 0x060000DD RID: 221 RVA: 0x0000CB48 File Offset: 0x0000AD48
		internal GridEXFormatStyle g(GridEXTable A_1)
		{
			GridEXFormatStyle gridEXFormatStyle = this.k.a(this.v, this.bq(), this.br(), this.c);
			if (A_1 != null && A_1.GroupRowFormatStyle != null)
			{
				GridEXFormatStyle gridEXFormatStyle2 = gridEXFormatStyle.a(A_1.GroupRowFormatStyle);
				if (gridEXFormatStyle2 != gridEXFormatStyle)
				{
					gridEXFormatStyle.d();
					gridEXFormatStyle = gridEXFormatStyle2;
				}
			}
			return gridEXFormatStyle;
		}

		// Token: 0x060000DE RID: 222 RVA: 0x0000CBA0 File Offset: 0x0000ADA0
		internal GridEXFormatStyle h(GridEXTable A_1)
		{
			GridEXFormatStyle gridEXFormatStyle = this.g(A_1);
			GridEXFormatStyle gridEXFormatStyle2 = gridEXFormatStyle.a(this.l);
			if (A_1 != null && A_1.GroupTotalRowFormatStyle != null)
			{
				GridEXFormatStyle gridEXFormatStyle3 = gridEXFormatStyle2.a(A_1.GroupTotalRowFormatStyle);
				gridEXFormatStyle2.d();
				gridEXFormatStyle2 = gridEXFormatStyle3;
			}
			gridEXFormatStyle.d();
			return gridEXFormatStyle2;
		}

		// Token: 0x060000DF RID: 223 RVA: 0x0000CBEC File Offset: 0x0000ADEC
		private GridEXFormatStyle i(GridEXTable A_1)
		{
			GridEXFormatStyle gridEXFormatStyle = this.e(A_1);
			GridEXFormatStyle gridEXFormatStyle2 = gridEXFormatStyle.a(this.n);
			if (A_1 != null && A_1.NewRowFormatStyle != null)
			{
				GridEXFormatStyle gridEXFormatStyle3 = gridEXFormatStyle2.a(A_1.NewRowFormatStyle);
				gridEXFormatStyle2.d();
				gridEXFormatStyle2 = gridEXFormatStyle3;
			}
			gridEXFormatStyle.d();
			return gridEXFormatStyle2;
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x0000CC38 File Offset: 0x0000AE38
		private GridEXFormatStyle j(GridEXTable A_1)
		{
			GridEXFormatStyle gridEXFormatStyle = this.j.a(this.v, this.bq(), this.br(), this.c);
			if (A_1 != null && A_1.GroupByBoxInfoFormatStyle != null)
			{
				GridEXFormatStyle gridEXFormatStyle2 = gridEXFormatStyle.a(A_1.GroupByBoxInfoFormatStyle);
				gridEXFormatStyle.d();
				gridEXFormatStyle = gridEXFormatStyle2;
			}
			return gridEXFormatStyle;
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x0000CC8C File Offset: 0x0000AE8C
		private GridEXFormatStyle v()
		{
			return this.i.a(this.v, this.bq(), this.br(), this.c);
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x0000CCC0 File Offset: 0x0000AEC0
		internal GridEXFormatStyle w()
		{
			return this.r.a(this.v, this.bq(), this.br(), this.c);
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x0000CCF4 File Offset: 0x0000AEF4
		internal GridEXFormatStyle h(int A_1)
		{
			GridEXFormatStyle gridEXFormatStyle = this.a(this.RootTable, A_1);
			GridEXFormatStyle result = gridEXFormatStyle.a(this.s);
			gridEXFormatStyle.d();
			return result;
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x0000CD24 File Offset: 0x0000AF24
		private void f(Graphics A_1)
		{
			GridEXFormatStyle gridEXFormatStyle = this.w();
			if (this.a != null)
			{
				foreach (object obj in this.a)
				{
					JNSBX jnsbx = (JNSBX)obj;
					Rectangle rectangle = this.a(jnsbx.a(), true);
					if (!Rectangle.Intersect(rectangle, this.o()).IsEmpty)
					{
						this.a(A_1, jnsbx, gridEXFormatStyle);
						if (this.a != null && jnsbx.a() == this.Row)
						{
							foreach (object obj2 in jnsbx.a)
							{
								JNSN jnsn = (JNSN)obj2;
								if (jnsn.a == LayoutItemType.CardCell && jnsn.a == this.a)
								{
									this.a(A_1, jnsn);
									break;
								}
							}
						}
					}
				}
			}
			if (this.a != View.SingleCard)
			{
				Brush brush = new SolidBrush(this.a.a().i().a().a(GridColors.Gridline));
				foreach (Rectangle a_ in this.a)
				{
					A_1.FillRectangle(brush, this.a(a_, false));
				}
				brush.Dispose();
			}
			gridEXFormatStyle.d();
			gridEXFormatStyle = null;
			if (this.RowCount == 0)
			{
				Rectangle clientRectangle = base.ClientRectangle;
				if (this.a == View.CardView)
				{
					clientRectangle.Width = this.CardWidth;
				}
				this.a(A_1, clientRectangle);
			}
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x0000CEEC File Offset: 0x0000B0EC
		private void g(Graphics A_1)
		{
			this.b(A_1, false);
			if (this.b != null)
			{
				foreach (object obj in this.b)
				{
					JNSM a_ = (JNSM)obj;
					this.a(A_1, a_, base.ClientRectangle);
				}
			}
			if (this.a != null)
			{
				Rectangle rectangle = this.x();
				for (int i = 0; i < this.a.a(); i++)
				{
					JNSM jnsm = this.a.a(i);
					if (jnsm.a == LayoutRowType.Space)
					{
						if (i < this.a.a() - 1)
						{
							this.a(A_1, jnsm, this.a.a(i + 1), rectangle);
						}
						else
						{
							this.a(A_1, jnsm, null, rectangle);
						}
					}
					else
					{
						this.a(A_1, jnsm, rectangle);
					}
				}
			}
			if (this.c != null)
			{
				Rectangle rectangle = Rectangle.FromLTRB(base.ClientRectangle.Left, this.h, base.ClientRectangle.Right, base.ClientRectangle.Bottom);
				foreach (object obj2 in this.c)
				{
					JNSM a_2 = (JNSM)obj2;
					this.a(A_1, a_2, rectangle);
				}
			}
			if (this.RowCount == 0)
			{
				this.a(A_1, this.x());
			}
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x0000D088 File Offset: 0x0000B288
		private new void a(Graphics A_1, Rectangle A_2)
		{
			if (this.BuiltInTexts[GridEXBuiltInText.EmptyGridInfo].Length > 0)
			{
				Region region = new Region(this.o());
				Region clip = A_1.Clip;
				A_1.Clip = region;
				JNSCC jnscc = new JNSCC(!base.UseCompatibleTextRendering);
				jnscc.a(StringAlignment.Center);
				GridEXFormatStyle gridEXFormatStyle = this.e(this.RootTable);
				jnscc.a(A_1, this.BuiltInTexts[GridEXBuiltInText.EmptyGridInfo], A_2, gridEXFormatStyle.a(this.Font), gridEXFormatStyle.ForeColor);
				gridEXFormatStyle.d();
				A_1.Clip = clip;
				region.Dispose();
			}
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x0000D120 File Offset: 0x0000B320
		private new void a(Graphics A_1, JNSM A_2)
		{
			if (A_2.GridEXRow != this.b && A_2.Table.NewRowInfoText.Length > 0)
			{
				JNSN jnsn = null;
				foreach (object obj in A_2.a)
				{
					JNSN jnsn2 = (JNSN)obj;
					if (jnsn2.a == LayoutItemType.Cell && jnsn2.a.EditType != EditType.NoEdit && (jnsn2.a.ColumnType == ColumnType.Text || jnsn2.a.ColumnType == ColumnType.ImageAndText))
					{
						jnsn = jnsn2;
						break;
					}
				}
				if (jnsn != null)
				{
					Rectangle rectangle = jnsn.a();
					rectangle.Width = A_2.a().Right - rectangle.Left - 1;
					rectangle = this.a(rectangle, jnsn.e);
					Rectangle rect = Rectangle.Intersect(rectangle, this.o());
					if (rect.IsEmpty)
					{
						return;
					}
					Region region = new Region(rect);
					Region clip = A_1.Clip;
					A_1.Clip = region;
					JNSCC jnscc = new JNSCC(!base.UseCompatibleTextRendering);
					jnscc.a(StringAlignment.Near);
					jnscc.a(StringTrimming.EllipsisCharacter);
					jnscc.b(StringAlignment.Center);
					jnscc.a(A_1, A_2.Table.NewRowInfoText, rectangle, this.Font, this.a.b());
					jnscc.c();
					A_1.Clip = clip;
					region.Dispose();
				}
			}
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x0000D2A4 File Offset: 0x0000B4A4
		private new void b(Graphics A_1, JNSM A_2)
		{
			if (A_2.GridEXRow != null && A_2.GridEXRow != this.b && this.L && this.bj().Length > 0)
			{
				JNSN jnsn = null;
				foreach (object obj in A_2.a)
				{
					JNSN jnsn2 = (JNSN)obj;
					if (jnsn2.a == LayoutItemType.FilterRowCell && jnsn2.a.EditType != EditType.NoEdit && (jnsn2.a.ColumnType == ColumnType.Text || jnsn2.a.ColumnType == ColumnType.ImageAndText))
					{
						jnsn = jnsn2;
						break;
					}
				}
				if (jnsn != null)
				{
					Rectangle rectangle = jnsn.a();
					rectangle.Width = A_2.a().Right - rectangle.Left - 1;
					rectangle = this.a(rectangle, jnsn.e);
					Rectangle rect = Rectangle.Intersect(rectangle, this.o());
					if (rect.IsEmpty)
					{
						return;
					}
					Region region = new Region(rect);
					Region clip = A_1.Clip;
					A_1.Clip = region;
					JNSCC jnscc = new JNSCC(!base.UseCompatibleTextRendering);
					jnscc.a(StringAlignment.Near);
					jnscc.a(StringTrimming.EllipsisCharacter);
					jnscc.b(StringAlignment.Center);
					jnscc.a(A_1, this.bj(), rectangle, this.Font, this.a.b());
					jnscc.c();
					A_1.Clip = clip;
					region.Dispose();
				}
			}
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x0000D438 File Offset: 0x0000B638
		private new void a(Graphics A_1, JNSM A_2, Rectangle A_3)
		{
			if (A_2.a != null && A_2.a.RowType == RowType.NewRecord && this.W)
			{
				if (A_2.a.DataRow != null)
				{
					A_2.a.j = false;
					GridEX.a(A_2.a);
					if (!(A_2.a.DataRow is IDataErrorInfo) && !(A_2.a.DataRow is DataRow))
					{
						goto IL_11E;
					}
					using (IEnumerator enumerator = ((IEnumerable)A_2.a.Cells).GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							object obj = enumerator.Current;
							GridEXCell a_ = (GridEXCell)obj;
							this.a(a_);
						}
						goto IL_11E;
					}
				}
				foreach (object obj2 in ((IEnumerable)A_2.a.Cells))
				{
					GridEXCell gridEXCell = (GridEXCell)obj2;
					gridEXCell.a(global::a.a(""));
					if (gridEXCell.b())
					{
						gridEXCell.Image = null;
						gridEXCell.b(false);
					}
				}
			}
			IL_11E:
			switch (A_2.a)
			{
			case LayoutRowType.GroupByBox:
				this.c(A_1, A_2);
				break;
			case LayoutRowType.ColumnHeader:
				this.g(A_1, A_2, A_3);
				break;
			case LayoutRowType.DataRow:
			case LayoutRowType.EmptyRow:
				this.d(A_1, A_2, A_3);
				break;
			case LayoutRowType.NewRow:
				this.d(A_1, A_2, A_3);
				break;
			case LayoutRowType.GroupHeaderRow:
				this.c(A_1, A_2, A_3);
				break;
			case LayoutRowType.GroupTotalRow:
				this.f(A_1, A_2, A_3);
				break;
			case LayoutRowType.TotalRow:
				this.b(A_1, A_2, A_3);
				break;
			case LayoutRowType.FilterRow:
				this.e(A_1, A_2, A_3);
				break;
			}
			if (A_2.a != null && this.b != null && A_2.a.a() == this.b.a())
			{
				this.d(A_1, A_2);
			}
		}

		// Token: 0x060000EA RID: 234 RVA: 0x0000D640 File Offset: 0x0000B840
		private new void a(Graphics A_1, JNSM A_2, JNSM A_3, Rectangle A_4)
		{
			Rectangle rectangle = new Rectangle(base.ClientRectangle.X, A_2.a().Y, base.ClientRectangle.Width, A_2.a);
			if (!Rectangle.Intersect(this.o(), rectangle).IsEmpty)
			{
				GridEXFormatStyle a_ = new GridEXFormatStyle();
				foreach (object obj in A_2.a)
				{
					JNSN a_2 = (JNSN)obj;
					this.a(A_1, a_2, a_, A_4);
				}
			}
		}

		// Token: 0x060000EB RID: 235 RVA: 0x0000D6FC File Offset: 0x0000B8FC
		private Rectangle x()
		{
			if (this.a == View.TableView)
			{
				return Rectangle.FromLTRB(base.ClientRectangle.Left, this.h, base.ClientRectangle.Right, this.i);
			}
			return base.ClientRectangle;
		}

		// Token: 0x060000EC RID: 236 RVA: 0x0000D748 File Offset: 0x0000B948
		private new void b(Graphics A_1, JNSM A_2, Rectangle A_3)
		{
			Rectangle rectangle = new Rectangle(base.ClientRectangle.X, A_2.a().Y, base.ClientRectangle.Width, A_2.a);
			if (!Rectangle.Intersect(this.o(), rectangle).IsEmpty)
			{
				GridEXFormatStyle gridEXFormatStyle = this.f(A_2.Table);
				GridEXFormatStyle gridEXFormatStyle2 = gridEXFormatStyle.a(A_2.a.RowStyle);
				GridEXFormatStyle a_ = null;
				if (A_2.a.Selected)
				{
					if (this.a == CellSelectionMode.EntireRow)
					{
						a_ = this.z();
					}
					else if (this.a.Count > 1 || this.a == null)
					{
						a_ = this.z();
					}
				}
				else
				{
					a_ = null;
				}
				Rectangle rectangle2 = Rectangle.FromLTRB(this.a(A_2), A_3.Top, A_3.Right, A_3.Bottom);
				Rectangle rectangle3 = Rectangle.FromLTRB(A_3.Left, A_3.Top, rectangle2.Left, A_3.Bottom);
				rectangle2 = this.a(rectangle2, false);
				rectangle3 = this.a(rectangle3, false);
				rectangle2 = Rectangle.Intersect(rectangle2, this.o());
				rectangle3 = Rectangle.Intersect(rectangle3, this.o());
				foreach (object obj in A_2.a)
				{
					JNSN jnsn = (JNSN)obj;
					if (jnsn.a == LayoutItemType.TotalRowSeparator)
					{
						A_3 = this.o();
					}
					else if (!GridEX.i(jnsn))
					{
						A_3 = rectangle2;
					}
					else
					{
						A_3 = rectangle3;
					}
					Rectangle rectangle4 = this.a(jnsn.a(), jnsn.e);
					if (!Rectangle.Intersect(A_3, rectangle4).IsEmpty)
					{
						GridEXFormatStyle gridEXFormatStyle3 = gridEXFormatStyle2;
						GridEXFormatStyle gridEXFormatStyle4;
						if (jnsn.a != null)
						{
							if (jnsn.a.CellStyle != null)
							{
								gridEXFormatStyle3 = gridEXFormatStyle2.a(jnsn.a.CellStyle);
							}
							gridEXFormatStyle4 = gridEXFormatStyle3.a(A_2.a.Cells[jnsn.a.Index].FormatStyle);
						}
						else
						{
							gridEXFormatStyle4 = gridEXFormatStyle3;
						}
						GridEXFormatStyle gridEXFormatStyle5;
						if (A_2.a.Selected && (jnsn.a == LayoutItemType.EmptyCell || jnsn.a == LayoutItemType.TotalRowCell))
						{
							if (A_2.a == this.b)
							{
								if (this.a == null || jnsn.a != this.a)
								{
									gridEXFormatStyle5 = gridEXFormatStyle4.a(a_);
								}
								else
								{
									gridEXFormatStyle5 = gridEXFormatStyle4;
								}
							}
							else
							{
								gridEXFormatStyle5 = gridEXFormatStyle4.a(a_);
							}
						}
						else
						{
							gridEXFormatStyle5 = gridEXFormatStyle4;
						}
						this.a(A_1, jnsn, gridEXFormatStyle5, A_3);
						if (jnsn.a != null && jnsn.a != LayoutItemType.PreviewRow)
						{
							if (gridEXFormatStyle5 != gridEXFormatStyle4)
							{
								gridEXFormatStyle5.d();
							}
							if (gridEXFormatStyle4 != gridEXFormatStyle3)
							{
								gridEXFormatStyle4.d();
							}
							if (gridEXFormatStyle3 != gridEXFormatStyle2)
							{
								gridEXFormatStyle3.d();
							}
						}
					}
				}
			}
		}

		// Token: 0x060000ED RID: 237 RVA: 0x0000DA44 File Offset: 0x0000BC44
		private void c(Graphics A_1, JNSM A_2, Rectangle A_3)
		{
			GridEXFormatStyle gridEXFormatStyle;
			if (this.a == GroupRowVisualStyle.UseRowStyle)
			{
				gridEXFormatStyle = this.a(A_2.a, A_2.a());
			}
			else if (this.a == GroupRowVisualStyle.Outlook2003)
			{
				gridEXFormatStyle = this.g(A_2.Table);
				gridEXFormatStyle = gridEXFormatStyle.a(A_2.GridEXRow.Group.a());
			}
			else
			{
				GridEXFormatStyle gridEXFormatStyle2 = this.g(A_2.Table);
				gridEXFormatStyle = gridEXFormatStyle2.a(A_2.GridEXRow.Group.a());
			}
			GridEXFormatStyle gridEXFormatStyle3 = gridEXFormatStyle.a(A_2.a.RowStyle);
			GridEXFormatStyle gridEXFormatStyle4 = gridEXFormatStyle3.a(A_2.a.a());
			Rectangle rectangle = new Rectangle(base.ClientRectangle.X, A_2.a().Y, base.ClientRectangle.Width, A_2.a);
			if (!Rectangle.Intersect(this.o(), rectangle).IsEmpty)
			{
				GridEXFormatStyle a_2;
				if (A_2.a.Selected)
				{
					GridEXFormatStyle a_ = this.z();
					a_2 = gridEXFormatStyle4.a(a_);
				}
				else
				{
					a_2 = gridEXFormatStyle4;
				}
				Rectangle rectangle2 = Rectangle.FromLTRB(this.a(A_2), A_3.Top, A_3.Right, A_3.Bottom);
				Rectangle rectangle3 = Rectangle.FromLTRB(A_3.Left, A_3.Top, rectangle2.Left, A_3.Bottom);
				rectangle2 = this.a(rectangle2, false);
				rectangle3 = this.a(rectangle3, false);
				rectangle2 = Rectangle.Intersect(rectangle2, this.o());
				rectangle3 = Rectangle.Intersect(rectangle3, this.o());
				foreach (object obj in A_2.a)
				{
					JNSN jnsn = (JNSN)obj;
					if (jnsn.a == LayoutItemType.GroupHeaderCell)
					{
						if (jnsn.b().Length > 0)
						{
							Rectangle rectangle4 = this.a(jnsn.a(), jnsn.e);
							if (!Rectangle.Intersect(this.o(), rectangle4).IsEmpty)
							{
								GridEXGroupHeaderTotal gridEXGroupHeaderTotal = A_2.a.Cells[jnsn.a.Index].c as GridEXGroupHeaderTotal;
								GridEXFormatStyle a_3;
								if (gridEXGroupHeaderTotal != null)
								{
									GridEXFormatStyle gridEXFormatStyle5 = gridEXFormatStyle4.a(gridEXGroupHeaderTotal.FormatStyle);
									GridEXFormatStyle gridEXFormatStyle6 = gridEXFormatStyle5.a(A_2.a.Cells[jnsn.a.Index].FormatStyle);
									if (A_2.a.Selected)
									{
										a_3 = gridEXFormatStyle6.a(this.z());
									}
									else
									{
										a_3 = gridEXFormatStyle6;
									}
								}
								else
								{
									GridEXFormatStyle gridEXFormatStyle6 = gridEXFormatStyle4.a(A_2.a.Cells[jnsn.a.Index].FormatStyle);
									if (A_2.a.Selected)
									{
										a_3 = gridEXFormatStyle6.a(this.z());
									}
									else
									{
										a_3 = gridEXFormatStyle6;
									}
								}
								if (!GridEX.i(jnsn))
								{
									this.a(A_1, jnsn, a_3, rectangle2);
								}
								else
								{
									this.a(A_1, jnsn, a_3, rectangle3);
								}
							}
						}
					}
					else
					{
						Rectangle rectangle5 = this.a(jnsn.a(), jnsn.e);
						if (!Rectangle.Intersect(this.o(), rectangle5).IsEmpty)
						{
							this.a(A_1, jnsn, a_2, A_3);
						}
					}
				}
			}
		}

		// Token: 0x060000EE RID: 238 RVA: 0x0000DDC8 File Offset: 0x0000BFC8
		private new static bool a(GridEXRow A_0)
		{
			bool result;
			try
			{
				if (!A_0.j)
				{
					if (A_0.DataRow is IDataErrorInfo)
					{
						IDataErrorInfo dataErrorInfo = (IDataErrorInfo)A_0.DataRow;
						A_0.a(dataErrorInfo.Error ?? global::a.a(""));
					}
					else if (A_0.DataRow is DataRow)
					{
						A_0.a(((DataRow)A_0.DataRow).RowError ?? global::a.a(""));
					}
				}
				result = (A_0.b().Length > 0);
			}
			catch (Exception ex)
			{
				A_0.a(ex.Message);
				result = true;
			}
			return result;
		}

		// Token: 0x060000EF RID: 239 RVA: 0x0000DE78 File Offset: 0x0000C078
		private new void a(GridEXCell A_1)
		{
			if (!this.W)
			{
				return;
			}
			GridEXRow row = A_1.Row;
			if (row.DataRow is IDataErrorInfo)
			{
				IDataErrorInfo a_ = (IDataErrorInfo)row.DataRow;
				this.a(a_, A_1);
				return;
			}
			if (row.DataRow is DataRow)
			{
				this.a((DataRow)row.DataRow, A_1);
			}
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x0000DED8 File Offset: 0x0000C0D8
		private new void a(DataRow A_1, GridEXCell A_2)
		{
			if (A_2 == null || A_2.Column.BoundMode != ColumnBoundMode.Bound)
			{
				return;
			}
			if (A_1.Table == null || A_1.Table.Columns[A_2.Column.DataMember] == null)
			{
				return;
			}
			string columnError = A_1.GetColumnError(A_2.Column.DataMember);
			if (columnError.Length > 0)
			{
				A_2.a(columnError);
				A_2.Image = this.bt();
				A_2.b(A_2.Image != null);
				return;
			}
			A_2.a(global::a.a(""));
			if (A_2.b())
			{
				A_2.Image = null;
				A_2.b(false);
			}
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x0000DF84 File Offset: 0x0000C184
		private new void a(IDataErrorInfo A_1, GridEXCell A_2)
		{
			if (A_2 == null || A_1 == null || A_2.Column == null || A_2.Column.BoundMode != ColumnBoundMode.Bound)
			{
				return;
			}
			string text = global::a.a("");
			try
			{
				if (A_2.Column.BoundMode == ColumnBoundMode.Bound && A_2.Column.DataMember.Length > 0 && !A_2.Column.MultipleValues && A_2.Column.a() != null)
				{
					text = A_1[A_2.Column.DataMember];
				}
			}
			catch
			{
			}
			if (text != null && text.Length > 0)
			{
				A_2.a(text);
				A_2.Image = this.bt();
				A_2.b(A_2.Image != null);
				return;
			}
			A_2.a(global::a.a(""));
			if (A_2.b())
			{
				A_2.Image = null;
				A_2.b(false);
			}
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x0000E074 File Offset: 0x0000C274
		private new static bool a(GridEXRow A_0, GridEXRow A_1)
		{
			if (A_0 == null)
			{
				return A_1 == null;
			}
			return A_1 != null && A_0.a() == A_1.a();
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x0000E098 File Offset: 0x0000C298
		private void d(Graphics A_1, JNSM A_2, Rectangle A_3)
		{
			JNSN jnsn = null;
			GridEXFormatStyle gridEXFormatStyle;
			if (A_2.a == LayoutRowType.NewRow)
			{
				if (A_2.Table.a() == NewRowPosition.TopRow)
				{
					gridEXFormatStyle = this.i(A_2.Table);
				}
				else
				{
					gridEXFormatStyle = this.a(A_2.Table, A_2.a());
					gridEXFormatStyle = gridEXFormatStyle.a(this.n);
					if (A_2.Table != null && A_2.Table.NewRowFormatStyle != null)
					{
						gridEXFormatStyle = gridEXFormatStyle.a(A_2.Table.NewRowFormatStyle);
					}
				}
			}
			else if (A_2.a == LayoutRowType.EmptyRow)
			{
				gridEXFormatStyle = this.a(A_2.Table, A_2.a());
			}
			else
			{
				gridEXFormatStyle = this.a(A_2.Table, A_2.a());
			}
			Rectangle rectangle = new Rectangle(base.ClientRectangle.X, A_2.a().Y, base.ClientRectangle.Width, A_2.a);
			if (!Rectangle.Intersect(this.o(), rectangle).IsEmpty)
			{
				GridEXFormatStyle a_ = null;
				if (A_2.a.Selected)
				{
					if (this.a == CellSelectionMode.EntireRow)
					{
						a_ = this.z();
					}
					else if (this.a.Count > 1 || this.a == null)
					{
						a_ = this.z();
					}
				}
				GridEXFormatStyle gridEXFormatStyle2 = gridEXFormatStyle.a(A_2.a.RowStyle);
				GridEXFormatStyle gridEXFormatStyle3 = gridEXFormatStyle2.a(A_2.a.a());
				Rectangle rectangle2 = Rectangle.FromLTRB(this.a(A_2), A_3.Top, A_3.Right, A_3.Bottom);
				Rectangle rectangle3 = Rectangle.FromLTRB(A_3.Left, A_3.Top, rectangle2.Left, A_3.Bottom);
				rectangle2 = this.a(rectangle2, false);
				rectangle3 = this.a(rectangle3, false);
				rectangle2 = Rectangle.Intersect(rectangle2, this.o());
				rectangle3 = Rectangle.Intersect(rectangle3, this.o());
				foreach (object obj in A_2.a)
				{
					JNSN jnsn2 = (JNSN)obj;
					if (jnsn2.a == LayoutItemType.PreviewRow)
					{
						jnsn = jnsn2;
					}
					if (jnsn2.a == LayoutItemType.NewRowSeparator)
					{
						A_3 = this.o();
					}
					else if (!GridEX.i(jnsn2))
					{
						A_3 = rectangle2;
					}
					else
					{
						A_3 = rectangle3;
					}
					if (jnsn2 != jnsn)
					{
						Rectangle rectangle4 = this.a(jnsn2.a(), jnsn2.e);
						if (Rectangle.Intersect(this.o(), rectangle4).Height > 0)
						{
							GridEXFormatStyle gridEXFormatStyle7;
							if (jnsn2.a != null && jnsn2.a != LayoutItemType.PreviewRow)
							{
								GridEXFormatStyle gridEXFormatStyle4;
								if (jnsn2.a.ColumnType == ColumnType.Link)
								{
									gridEXFormatStyle4 = gridEXFormatStyle3.a(this.b);
								}
								else
								{
									gridEXFormatStyle4 = gridEXFormatStyle3;
								}
								GridEXFormatStyle gridEXFormatStyle5 = gridEXFormatStyle4.a(jnsn2.a.CellStyle);
								GridEXFormatStyle gridEXFormatStyle6 = gridEXFormatStyle5.a(A_2.a.Cells[jnsn2.a.Index].a());
								gridEXFormatStyle7 = gridEXFormatStyle6.a(A_2.a.Cells[jnsn2.a.Index].FormatStyle);
							}
							else
							{
								gridEXFormatStyle7 = gridEXFormatStyle3;
							}
							GridEXFormatStyle gridEXFormatStyle8;
							if (A_2.a == LayoutRowType.DataRow)
							{
								if (GridEX.a(A_2.a))
								{
									gridEXFormatStyle8 = gridEXFormatStyle7.a(this.a);
								}
								else
								{
									gridEXFormatStyle8 = gridEXFormatStyle7;
								}
							}
							else
							{
								gridEXFormatStyle8 = gridEXFormatStyle7;
							}
							GridEXFormatStyle a_2;
							if (A_2.a.Selected && (jnsn2.a == LayoutItemType.Cell || jnsn2.a == LayoutItemType.EmptyCell))
							{
								if (GridEX.a(A_2.a, this.b))
								{
									if (this.a == null || jnsn2.a != this.a || !base.ContainsFocus)
									{
										a_2 = gridEXFormatStyle8.a(a_);
									}
									else if (base.ContainsFocus)
									{
										if (this.FocusCellDisplayMode == FocusCellDisplayMode.UseFocusCellFormatStyle)
										{
											a_2 = gridEXFormatStyle8.a(this.c);
										}
										else
										{
											a_2 = gridEXFormatStyle8.a(this.p);
										}
									}
									else
									{
										a_2 = gridEXFormatStyle8;
									}
								}
								else
								{
									a_2 = gridEXFormatStyle8.a(a_);
								}
							}
							else
							{
								a_2 = gridEXFormatStyle8;
							}
							this.a(A_1, jnsn2, a_2, A_3);
						}
					}
				}
				if (A_2.a == LayoutRowType.NewRow)
				{
					this.a(A_1, A_2);
				}
			}
			if (jnsn != null)
			{
				gridEXFormatStyle = this.a(A_2.Table, A_2.a());
				GridEXFormatStyle gridEXFormatStyle9 = gridEXFormatStyle.a(this.o);
				if (jnsn.a() != null && jnsn.a().PreviewRowFormatStyle != null)
				{
					gridEXFormatStyle9 = gridEXFormatStyle9.a(jnsn.a().PreviewRowFormatStyle);
				}
				gridEXFormatStyle9 = gridEXFormatStyle9.a(A_2.a.b());
				GridEXFormatStyle a_3;
				if (A_2.GridEXRow.Selected)
				{
					a_3 = gridEXFormatStyle9.a(this.z());
				}
				else
				{
					a_3 = gridEXFormatStyle9;
				}
				this.a(A_1, jnsn, a_3, A_3);
			}
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x0000E590 File Offset: 0x0000C790
		public int LastVisibleRow(bool includePartialRows)
		{
			int result = this.FirstRow;
			if (this.a == View.TableView)
			{
				if (this.a != null)
				{
					for (int i = this.a.a() - 1; i >= 0; i--)
					{
						JNSM jnsm = this.a.a(i);
						Rectangle rectangle = this.a(jnsm.a(), true);
						if (includePartialRows)
						{
							if (rectangle.Top < base.ClientRectangle.Bottom && jnsm.a != null)
							{
								result = jnsm.a.Position;
								break;
							}
						}
						else if (rectangle.Bottom <= base.ClientRectangle.Bottom && jnsm.a != null)
						{
							result = jnsm.a.Position;
							break;
						}
					}
				}
			}
			else if (this.a == View.CardView && this.a != null)
			{
				for (int j = this.a.a() - 1; j >= 0; j--)
				{
					JNSBX jnsbx = this.a.a(j);
					Rectangle rectangle2 = this.a(jnsbx.a(), true);
					if (includePartialRows)
					{
						if (rectangle2.Left < base.ClientRectangle.Right)
						{
							result = jnsbx.a.Position;
							break;
						}
					}
					else if (rectangle2.Right <= base.ClientRectangle.Right)
					{
						result = jnsbx.a.Position;
						break;
					}
				}
			}
			return result;
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x0000E704 File Offset: 0x0000C904
		private void e(Graphics A_1, JNSM A_2, Rectangle A_3)
		{
			GridEXFormatStyle gridEXFormatStyle = this.a(A_2.Table);
			Rectangle rectangle = new Rectangle(base.ClientRectangle.X, A_2.a().Y, base.ClientRectangle.Width, A_2.a);
			if (!Rectangle.Intersect(this.o(), rectangle).IsEmpty)
			{
				GridEXFormatStyle a_ = null;
				if (A_2.GridEXRow.Selected)
				{
					if (this.a == CellSelectionMode.EntireRow)
					{
						a_ = this.z();
					}
					else if (this.a.Count > 1 || this.a == null)
					{
						a_ = this.z();
					}
				}
				Rectangle rectangle2 = Rectangle.FromLTRB(this.a(A_2), A_3.Top, A_3.Right, A_3.Bottom);
				Rectangle rectangle3 = Rectangle.FromLTRB(A_3.Left, A_3.Top, rectangle2.Left, A_3.Bottom);
				rectangle2 = this.a(rectangle2, false);
				rectangle3 = this.a(rectangle3, false);
				rectangle2 = Rectangle.Intersect(rectangle2, this.o());
				rectangle3 = Rectangle.Intersect(rectangle3, this.o());
				foreach (object obj in A_2.a)
				{
					JNSN jnsn = (JNSN)obj;
					if (jnsn.a == LayoutItemType.NewRowSeparator)
					{
						A_3 = this.o();
					}
					else if (!GridEX.i(jnsn))
					{
						A_3 = rectangle2;
					}
					else
					{
						A_3 = rectangle3;
					}
					Rectangle rectangle4 = this.a(jnsn.a(), jnsn.e);
					if (!Rectangle.Intersect(this.o(), rectangle4).IsEmpty)
					{
						GridEXFormatStyle gridEXFormatStyle2;
						if (jnsn.a != null)
						{
							gridEXFormatStyle2 = gridEXFormatStyle.a(jnsn.a.CellStyle);
						}
						else
						{
							gridEXFormatStyle2 = gridEXFormatStyle;
						}
						GridEXFormatStyle a_2;
						if (A_2.a.Selected && (jnsn.a == LayoutItemType.FilterRowCell || jnsn.a == LayoutItemType.EmptyCell))
						{
							if (this.b == A_2.GridEXRow)
							{
								if (this.a == null || jnsn.a != this.a)
								{
									a_2 = gridEXFormatStyle2.a(a_);
								}
								else
								{
									a_2 = gridEXFormatStyle2;
								}
							}
							else
							{
								a_2 = gridEXFormatStyle2.a(a_);
							}
						}
						else
						{
							a_2 = gridEXFormatStyle2;
						}
						this.a(A_1, jnsn, a_2, A_3);
					}
				}
				this.b(A_1, A_2);
			}
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x0000E980 File Offset: 0x0000CB80
		private bool y()
		{
			return base.ContainsFocus || this.CurrentCellDroppedDown;
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x0000E994 File Offset: 0x0000CB94
		private GridEXFormatStyle z()
		{
			if (this.y())
			{
				return this.p;
			}
			switch (this.a)
			{
			case HideSelection.HighlightInactive:
				return this.q;
			case HideSelection.Highlight:
				return this.p;
			default:
				return null;
			}
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x0000E9D8 File Offset: 0x0000CBD8
		private void f(Graphics A_1, JNSM A_2, Rectangle A_3)
		{
			Rectangle rectangle = new Rectangle(base.ClientRectangle.X, A_2.a().Y, base.ClientRectangle.Width, A_2.a);
			if (!Rectangle.Intersect(this.o(), rectangle).IsEmpty)
			{
				GridEXFormatStyle gridEXFormatStyle = this.h(A_2.Table);
				GridEXFormatStyle gridEXFormatStyle2 = gridEXFormatStyle.a(A_2.a.Group.a());
				GridEXFormatStyle gridEXFormatStyle3 = gridEXFormatStyle2.a(A_2.a.RowStyle);
				GridEXFormatStyle a_ = null;
				if (A_2.a.Selected)
				{
					if (this.a == CellSelectionMode.EntireRow)
					{
						a_ = this.z();
					}
					else if (this.a.Count > 1 || this.a == null)
					{
						a_ = this.z();
					}
				}
				else
				{
					a_ = null;
				}
				Rectangle rectangle2 = Rectangle.FromLTRB(this.a(A_2), A_3.Top, A_3.Right, A_3.Bottom);
				Rectangle rectangle3 = Rectangle.FromLTRB(A_3.Left, A_3.Top, rectangle2.Left, A_3.Bottom);
				rectangle2 = this.a(rectangle2, false);
				rectangle3 = this.a(rectangle3, false);
				rectangle2 = Rectangle.Intersect(rectangle2, this.o());
				rectangle3 = Rectangle.Intersect(rectangle3, this.o());
				foreach (object obj in A_2.a)
				{
					JNSN jnsn = (JNSN)obj;
					if (!GridEX.i(jnsn))
					{
						A_3 = rectangle2;
					}
					else
					{
						A_3 = rectangle3;
					}
					Rectangle rectangle4 = this.a(jnsn.a(), jnsn.e);
					if (!Rectangle.Intersect(this.o(), rectangle4).IsEmpty)
					{
						GridEXFormatStyle gridEXFormatStyle4;
						if (jnsn.a != null)
						{
							gridEXFormatStyle4 = gridEXFormatStyle3.a(A_2.a.Cells[jnsn.a.Index].FormatStyle);
						}
						else
						{
							gridEXFormatStyle4 = gridEXFormatStyle3;
						}
						GridEXFormatStyle a_2;
						if (A_2.a.Selected && (jnsn.a == LayoutItemType.EmptyCell || jnsn.a == LayoutItemType.GroupTotalCell))
						{
							a_2 = gridEXFormatStyle4.a(a_);
						}
						else
						{
							a_2 = gridEXFormatStyle4;
						}
						this.a(A_1, jnsn, a_2, A_3);
					}
				}
			}
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x0000EC40 File Offset: 0x0000CE40
		private void g(Graphics A_1, JNSM A_2, Rectangle A_3)
		{
			Rectangle rectangle = A_3;
			GridEXFormatStyle gridEXFormatStyle = this.b(A_2.Table);
			Rectangle rectangle2 = new Rectangle(A_2.a().X, A_2.a().Y, base.ClientRectangle.Width, A_2.a);
			rectangle2 = Rectangle.Intersect(this.o(), rectangle2);
			if (!rectangle2.IsEmpty)
			{
				Rectangle rectangle3 = Rectangle.FromLTRB(this.a(A_2), A_3.Top, A_3.Right, A_3.Bottom);
				Rectangle rectangle4 = Rectangle.FromLTRB(A_3.Left, A_3.Top, rectangle3.Left, A_3.Bottom);
				rectangle3 = this.a(rectangle3, false);
				rectangle4 = this.a(rectangle4, false);
				foreach (object obj in A_2.a)
				{
					JNSN jnsn = (JNSN)obj;
					if (jnsn.a == LayoutItemType.TableHeader)
					{
						A_3 = rectangle;
					}
					else if (!GridEX.i(jnsn))
					{
						A_3 = rectangle3;
					}
					else
					{
						A_3 = rectangle4;
					}
					Rectangle rectangle5 = this.a(jnsn.a(), jnsn.e);
					if (!Rectangle.Intersect(this.o(), rectangle5).IsEmpty)
					{
						GridEXFormatStyle a_;
						if (jnsn.a == LayoutItemType.TableHeader)
						{
							a_ = this.c(jnsn.a());
						}
						else if (jnsn.a != null)
						{
							a_ = gridEXFormatStyle.a(jnsn.a.HeaderStyle);
						}
						else if (jnsn.a != null)
						{
							a_ = gridEXFormatStyle.a(jnsn.a.HeaderStyle);
						}
						else
						{
							a_ = gridEXFormatStyle;
						}
						this.a(A_1, jnsn, a_, A_3);
					}
				}
			}
		}

		// Token: 0x060000FA RID: 250 RVA: 0x0000EE18 File Offset: 0x0000D018
		private new void a(Graphics A_1, JNSBX A_2, GridEXFormatStyle A_3)
		{
			GridEXFormatStyle gridEXFormatStyle;
			if (A_2.GridEXRow.Selected)
			{
				gridEXFormatStyle = A_3.a(this.z());
			}
			else
			{
				gridEXFormatStyle = A_3;
			}
			GridEXFormatStyle gridEXFormatStyle2 = this.a(this.RootTable, A_2.b());
			GridEXFormatStyle gridEXFormatStyle3 = this.h(A_2.b());
			GridEXFormatStyle gridEXFormatStyle4 = gridEXFormatStyle2.a(A_2.GridEXRow.RowStyle);
			GridEXFormatStyle gridEXFormatStyle5 = gridEXFormatStyle4.a(A_2.GridEXRow.a());
			Rectangle a_ = this.a(A_2.b(), true);
			Brush brush = gridEXFormatStyle5.a(a_);
			if (brush != null)
			{
				Rectangle rect = Rectangle.Intersect(this.o(), a_);
				if (!rect.IsEmpty)
				{
					A_1.FillRectangle(brush, rect);
				}
			}
			this.a(A_2.a(), true).Inflate(1, 1);
			foreach (object obj in A_2.a)
			{
				JNSN jnsn = (JNSN)obj;
				Rectangle rectangle = this.a(jnsn.a(), jnsn.e);
				rectangle = Rectangle.Intersect(rectangle, this.o());
				LayoutItemType layoutItemType = jnsn.a;
				switch (layoutItemType)
				{
				case LayoutItemType.CardCaption:
				{
					GridEXFormatStyle a_2 = gridEXFormatStyle.a(A_2.GridEXRow.a());
					this.a(A_1, jnsn, a_2, this.o());
					break;
				}
				case LayoutItemType.CardHeader:
					if (!rectangle.IsEmpty)
					{
						GridEXFormatStyle gridEXFormatStyle6 = gridEXFormatStyle3.a(jnsn.a.HeaderStyle);
						this.a(A_1, jnsn, gridEXFormatStyle6, this.o());
						if (gridEXFormatStyle6 != gridEXFormatStyle3)
						{
							gridEXFormatStyle6.d();
						}
					}
					break;
				case LayoutItemType.CardCell:
					if (!rectangle.IsEmpty)
					{
						if (jnsn.a != null)
						{
							GridEXFormatStyle gridEXFormatStyle7;
							if (jnsn.a.ColumnType == ColumnType.Link)
							{
								gridEXFormatStyle7 = gridEXFormatStyle5.a(this.b);
							}
							else
							{
								gridEXFormatStyle7 = gridEXFormatStyle5;
							}
							GridEXFormatStyle gridEXFormatStyle8 = gridEXFormatStyle7.a(jnsn.a.CellStyle);
							GridEXFormatStyle gridEXFormatStyle9 = gridEXFormatStyle8.a(A_2.GridEXRow.Cells[jnsn.a.Index].a());
							GridEXFormatStyle gridEXFormatStyle10 = gridEXFormatStyle9.a(A_2.GridEXRow.Cells[jnsn.a.Index].FormatStyle);
							GridEXFormatStyle gridEXFormatStyle11;
							if (GridEX.a(A_2.a))
							{
								gridEXFormatStyle11 = gridEXFormatStyle10.a(this.a);
							}
							else
							{
								gridEXFormatStyle11 = gridEXFormatStyle10;
							}
							this.a(A_1, jnsn, gridEXFormatStyle11, this.o());
							if (gridEXFormatStyle11 != gridEXFormatStyle10)
							{
								gridEXFormatStyle11.d();
							}
							if (gridEXFormatStyle10 != gridEXFormatStyle9)
							{
								gridEXFormatStyle10.d();
							}
							if (gridEXFormatStyle9 != gridEXFormatStyle8)
							{
								gridEXFormatStyle9.d();
							}
							if (gridEXFormatStyle8 != gridEXFormatStyle5)
							{
								gridEXFormatStyle8.d();
							}
						}
						else
						{
							this.a(A_1, jnsn, gridEXFormatStyle5, this.o());
						}
					}
					break;
				case LayoutItemType.CardExpandBox:
					this.a(A_1, jnsn, gridEXFormatStyle, this.o());
					break;
				default:
					if (layoutItemType != LayoutItemType.CardSelector)
					{
						this.a(A_1, jnsn, gridEXFormatStyle2, this.o());
					}
					else
					{
						GridEXFormatStyle a_3 = new GridEXFormatStyle();
						this.a(A_1, jnsn, a_3, this.o());
					}
					break;
				}
			}
			if (gridEXFormatStyle5 != gridEXFormatStyle4)
			{
				gridEXFormatStyle5.d();
				gridEXFormatStyle5 = null;
			}
			if (gridEXFormatStyle4 != gridEXFormatStyle2)
			{
				gridEXFormatStyle4.d();
				gridEXFormatStyle4 = null;
			}
			if (this.D)
			{
				if (this.a.a().f().a() != null)
				{
					Pen pen = new Pen(this.a.a().f().a().BorderColor);
					Rectangle a_4 = this.a(A_2.a(), true);
					a_4.Inflate(1, 1);
					JNSDI.a(A_1, pen, a_4);
					pen.Dispose();
				}
				else if (this.a.a().f().b)
				{
					Color color = this.a.a().f().a().a(GridColors.Gridline);
					Pen pen2 = new Pen(color);
					Rectangle rectangle2 = this.a(A_2.b(), true);
					if (rectangle2.Height > 0)
					{
						rectangle2.Width++;
						rectangle2.Height++;
						A_1.DrawLine(pen2, rectangle2.Left, rectangle2.Bottom - 1, rectangle2.Left, rectangle2.Top);
						A_1.DrawLine(pen2, rectangle2.Left, rectangle2.Bottom - 1, rectangle2.Right - 1, rectangle2.Bottom - 1);
						A_1.DrawLine(pen2, rectangle2.Right - 1, rectangle2.Top, rectangle2.Right - 1, rectangle2.Bottom - 1);
						pen2.Dispose();
					}
				}
				else
				{
					Pen pen3 = new Pen(gridEXFormatStyle.BackColor);
					Rectangle a_5 = this.a(A_2.a(), true);
					a_5.Inflate(1, 1);
					JNSDI.a(A_1, pen3, a_5);
					pen3.Dispose();
				}
			}
			if (gridEXFormatStyle != A_3)
			{
				gridEXFormatStyle.d();
			}
			if (this.a.a().f().a() != null && this.D)
			{
				Region region = new Region(this.o());
				Region clip = A_1.Clip;
				A_1.Clip = region;
				Rectangle a_6 = this.a(A_2.a(), true);
				a_6.Inflate(1, 1);
				this.b(A_1, a_6);
				A_1.Clip = clip;
				region.Dispose();
			}
		}

		// Token: 0x060000FB RID: 251 RVA: 0x0000F39C File Offset: 0x0000D59C
		private Bitmap A()
		{
			Bitmap bitmap = new Bitmap(5, 1);
			int num = 100;
			for (int i = 0; i < 5; i++)
			{
				bitmap.SetPixel(i, 0, Color.FromArgb(num, Color.Black));
				num -= 20;
			}
			return bitmap;
		}

		// Token: 0x060000FC RID: 252 RVA: 0x0000F3DC File Offset: 0x0000D5DC
		private Bitmap B()
		{
			Bitmap bitmap = new Bitmap(5, 5);
			int num = 90;
			for (int i = 0; i < 5; i++)
			{
				int num2 = num;
				for (int j = 0; j < 5; j++)
				{
					bitmap.SetPixel(j, i, Color.FromArgb(num2, Color.Black));
					num2 -= num / 5;
				}
				num -= 16;
			}
			return bitmap;
		}

		// Token: 0x060000FD RID: 253 RVA: 0x0000F434 File Offset: 0x0000D634
		private Bitmap C()
		{
			Bitmap bitmap = new Bitmap(5, 5);
			int num = 180;
			for (int i = 0; i < 5; i++)
			{
				int num2 = num;
				for (int j = 0; j < 5; j++)
				{
					bitmap.SetPixel(j, i, Color.FromArgb(num2, Color.Black));
					num2 -= num / 5;
				}
				num -= 20;
			}
			return bitmap;
		}

		// Token: 0x060000FE RID: 254 RVA: 0x0000F48D File Offset: 0x0000D68D
		private JNSBH D()
		{
			if (this.a == null)
			{
				this.a = new JNSBH();
			}
			return this.a;
		}

		// Token: 0x060000FF RID: 255 RVA: 0x0000F4A8 File Offset: 0x0000D6A8
		private new void b(Graphics A_1, Rectangle A_2)
		{
			this.a = this.D();
			this.a.a(A_1, A_2);
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000100 RID: 256 RVA: 0x0000F4C3 File Offset: 0x0000D6C3
		public override bool Focused
		{
			get
			{
				return base.ContainsFocus;
			}
		}

		// Token: 0x06000101 RID: 257 RVA: 0x0000F4CB File Offset: 0x0000D6CB
		private void E()
		{
			if (!this.k)
			{
				this.k = true;
				base.OnGotFocus(EventArgs.Empty);
				this.av();
			}
		}

		// Token: 0x06000102 RID: 258 RVA: 0x0000F4F0 File Offset: 0x0000D6F0
		private void F()
		{
			if (this.k && !base.ContainsFocus)
			{
				if (this.n)
				{
					this.b(true);
				}
				if (this.m)
				{
					this.c(true);
				}
				this.k = false;
				base.OnLostFocus(EventArgs.Empty);
				this.av();
				this.c(null);
			}
		}

		// Token: 0x06000103 RID: 259 RVA: 0x0000F54A File Offset: 0x0000D74A
		protected override void OnGotFocus(EventArgs e)
		{
			this.E();
		}

		// Token: 0x06000104 RID: 260 RVA: 0x0000F552 File Offset: 0x0000D752
		protected override void OnLostFocus(EventArgs e)
		{
			this.F();
		}

		// Token: 0x06000105 RID: 261 RVA: 0x0000F55C File Offset: 0x0000D75C
		protected override void OnEnter(EventArgs e)
		{
			if (this.a == null || !this.a.Visible)
			{
				base.OnGotFocus(e);
			}
			else if (this.a.p() != null)
			{
				this.a.p().Select();
			}
			else
			{
				this.a.Select();
			}
			base.OnEnter(e);
			this.av();
		}

		// Token: 0x06000106 RID: 262 RVA: 0x0000F5BE File Offset: 0x0000D7BE
		protected override void OnLeave(EventArgs e)
		{
			if (this.a == null || this.a.Visible)
			{
				base.OnLostFocus(e);
			}
			base.OnLeave(e);
			this.av();
		}

		// Token: 0x06000107 RID: 263 RVA: 0x0000F5EC File Offset: 0x0000D7EC
		private Rectangle G()
		{
			if (!this.q || this.j < 1)
			{
				return Rectangle.Empty;
			}
			Rectangle clientRectangle = base.ClientRectangle;
			clientRectangle.Height = this.j;
			return clientRectangle;
		}

		// Token: 0x06000108 RID: 264 RVA: 0x0000F628 File Offset: 0x0000D828
		internal new void b(Graphics A_1, bool A_2)
		{
			Rectangle a_ = this.G();
			if (a_.IsEmpty)
			{
				return;
			}
			if (!Rectangle.Intersect(this.o(), a_).IsEmpty)
			{
				GridEXFormatStyle a_2 = this.v();
				this.a(A_1, new JNSN(LayoutItemType.GroupByBoxBackground, null, null), a_2, a_, this.o());
			}
		}

		// Token: 0x06000109 RID: 265 RVA: 0x0000F67C File Offset: 0x0000D87C
		private void c(Graphics A_1, JNSM A_2)
		{
			Rectangle clientRectangle = base.ClientRectangle;
			clientRectangle.Height = A_2.a;
			clientRectangle.Y = A_2.a().Y;
			if (!Rectangle.Intersect(this.o(), clientRectangle).IsEmpty)
			{
				foreach (object obj in A_2.a)
				{
					JNSN jnsn = (JNSN)obj;
					if (jnsn.a == LayoutItemType.GroupByBoxInfo)
					{
						GridEXFormatStyle gridEXFormatStyle = this.j(jnsn.a());
						this.a(A_1, jnsn, gridEXFormatStyle, this.o());
					}
					else if (jnsn.a == LayoutItemType.GroupByBoxHeader)
					{
						GridEXFormatStyle gridEXFormatStyle = this.b(jnsn.a());
						GridEXFormatStyle a_;
						if (jnsn.a.Column != null)
						{
							a_ = gridEXFormatStyle.a(jnsn.a.Column.HeaderStyle);
						}
						else
						{
							a_ = new GridEXFormatStyle(gridEXFormatStyle);
						}
						this.a(A_1, jnsn, a_, this.o());
					}
					else if (jnsn.a == LayoutItemType.GroupByBoxConnector)
					{
						Rectangle a_2 = this.a(jnsn.a(), jnsn.e);
						this.a(A_1, jnsn, a_2, Rectangle.Empty);
					}
					else if (jnsn.a == LayoutItemType.GroupByBoxTableHeader)
					{
						GridEXFormatStyle gridEXFormatStyle = this.j(jnsn.a());
						this.a(jnsn.a(), jnsn.e);
						this.a(A_1, jnsn, gridEXFormatStyle, this.o());
						gridEXFormatStyle.d();
					}
				}
			}
		}

		// Token: 0x0600010A RID: 266 RVA: 0x0000F818 File Offset: 0x0000DA18
		private new void a(Graphics A_1, JNSN A_2, Rectangle A_3, Rectangle A_4)
		{
			Pen pen;
			if (this.a.a(GridStyleArea.GroupByBox).a() != null)
			{
				pen = new Pen(this.a.a(GridStyleArea.GroupByBox).a().a(GridColors.HeaderText));
			}
			else
			{
				pen = new Pen(SystemColors.WindowFrame);
			}
			if (A_4.IsEmpty)
			{
				A_4 = new Rectangle(0, 0, 8, 8);
				A_4.X = A_3.X + (A_3.Width - A_4.Width) / 2;
				A_4.Y = A_3.Y + (A_3.Height - A_4.Height) / 2;
				A_4.X += A_4.Width / 2;
				A_4.Y += A_4.Height / 2;
				A_4.Width = 0;
				A_4.Height = 0;
			}
			if ((A_2.a & BorderFlags.ConnectorLeft) != BorderFlags.None)
			{
				if (this.RightToLeft == RightToLeft.No)
				{
					A_1.DrawLine(pen, A_3.Left, A_4.Top + A_4.Height / 2, A_4.Left - 1, A_4.Top + A_4.Height / 2);
				}
				else
				{
					A_1.DrawLine(pen, A_4.Right, A_4.Top + A_4.Height / 2, A_3.Right, A_4.Top + A_4.Height / 2);
				}
			}
			if ((A_2.a & BorderFlags.ConnectorTop) != BorderFlags.None)
			{
				A_1.DrawLine(pen, A_4.Left + A_4.Width / 2, A_3.Top + A_2.c, A_4.Left + A_4.Width / 2, A_4.Top - 1);
			}
			if ((A_2.a & BorderFlags.ConnectorRight) != BorderFlags.None)
			{
				if (this.RightToLeft == RightToLeft.No)
				{
					A_1.DrawLine(pen, A_4.Right, A_4.Top + A_4.Height / 2, A_3.Right, A_4.Top + A_4.Height / 2);
				}
				else
				{
					A_1.DrawLine(pen, A_3.Left, A_4.Top + A_4.Height / 2, A_4.Left - 1, A_4.Top + A_4.Height / 2);
				}
			}
			if ((A_2.a & BorderFlags.ConnectorBottom) != BorderFlags.None)
			{
				A_1.DrawLine(pen, A_4.Left + A_4.Width / 2, A_4.Bottom, A_4.Left + A_4.Width / 2, A_3.Bottom);
			}
			pen.Dispose();
		}

		// Token: 0x0600010B RID: 267 RVA: 0x0000FA99 File Offset: 0x0000DC99
		private bool H()
		{
			return this.a == null || this.a.PrintCellBackground;
		}

		// Token: 0x0600010C RID: 268 RVA: 0x0000FAB4 File Offset: 0x0000DCB4
		private new void a(Graphics A_1, JNSN A_2, GridEXFormatStyle A_3, Rectangle A_4)
		{
			Rectangle a_ = this.a(A_2.a(), A_2.e);
			this.a(A_1, A_2, A_3, a_, A_4);
		}

		// Token: 0x0600010D RID: 269 RVA: 0x0000FAE4 File Offset: 0x0000DCE4
		internal new Rectangle a(GridEXPrintDocument A_1, Rectangle A_2)
		{
			if (this.RightToLeft == RightToLeft.Yes)
			{
				Rectangle rectangle = A_1.a;
				int num = A_2.X - rectangle.X;
				Rectangle result = new Rectangle(rectangle.Right - num - A_2.Width, A_2.Top, A_2.Width, A_2.Height);
				return result;
			}
			return A_2;
		}

		// Token: 0x0600010E RID: 270 RVA: 0x0000FB44 File Offset: 0x0000DD44
		internal new void a(Graphics A_1, GridEXPrintDocument A_2, JNSN A_3, GridEXFormatStyle A_4, Rectangle A_5)
		{
			A_5 = this.a(A_2, A_5);
			GridEXFormatStyle style = A_4.a(A_2);
			JNSAC jnsac = A_2.a.a().a(A_3);
			if (jnsac != null)
			{
				LayoutItemType layoutItemType = A_3.a;
				if (layoutItemType != LayoutItemType.RowHeader)
				{
					switch (layoutItemType)
					{
					case LayoutItemType.GroupIndent:
						style = A_2.a(A_3, false).a(A_2);
						goto IL_7D;
					case LayoutItemType.Connector:
					case LayoutItemType.GroupByBoxConnector:
						goto IL_7D;
					case LayoutItemType.NewRowSeparator:
					case LayoutItemType.TotalRowSeparator:
						break;
					default:
						goto IL_7D;
					}
				}
				style = A_2.e(A_3.a()).a(A_2);
				IL_7D:
				bool flag = false;
				if (this.a(A_3))
				{
					Font font = (Font)jnsac.GetFont(style).Clone();
					DrawGridAreaEventArgs drawGridAreaEventArgs = new DrawGridAreaEventArgs(A_1, A_5, font, style, jnsac.GetTextRenderer(A_3, style).a(), A_3, this);
					drawGridAreaEventArgs.a = jnsac;
					this.OnDrawGridArea(drawGridAreaEventArgs);
					if (font != null)
					{
						font.Dispose();
					}
					if (drawGridAreaEventArgs.Handled)
					{
						flag = true;
					}
				}
				if (!flag && A_2.PrintCellBackground)
				{
					jnsac.PaintBackground(A_1, A_3, style, A_5, false, false);
				}
				Rectangle foregroundRect = jnsac.GetForegroundRect(A_5, A_3, style);
				if (!flag)
				{
					jnsac.PaintForeground(A_1, A_3, style, foregroundRect, false, false);
				}
				jnsac.PaintAddornments(A_1, A_3, style, A_5);
				jnsac.a = A_2.a.a().a();
				jnsac.PaintGridlines(A_1, A_3, A_5);
			}
		}

		// Token: 0x0600010F RID: 271 RVA: 0x0000FC89 File Offset: 0x0000DE89
		private bool I()
		{
			return this.a != null && this.a.TranslateSystemColors;
		}

		// Token: 0x06000110 RID: 272 RVA: 0x0000FCA4 File Offset: 0x0000DEA4
		private new bool a(JNSN A_1)
		{
			switch (A_1.a)
			{
			case LayoutItemType.Cell:
				if (A_1.a != null && (A_1.a.OwnerDrawnMode & ColumnOwnerDrawnMode.Cells) == ColumnOwnerDrawnMode.Cells)
				{
					return true;
				}
				break;
			case LayoutItemType.PreviewRow:
				if ((this.a & GridEXOwnerDrawnArea.PreviewRows) != GridEXOwnerDrawnArea.None)
				{
					return true;
				}
				break;
			case LayoutItemType.GroupByBoxInfo:
				if ((this.a & GridEXOwnerDrawnArea.GroupByBoxInfoText) != GridEXOwnerDrawnArea.None)
				{
					return true;
				}
				break;
			case LayoutItemType.GroupByBoxHeader:
			case LayoutItemType.ColumnHeader:
				if (A_1.a != null && (A_1.a.OwnerDrawnMode & ColumnOwnerDrawnMode.ColumnHeader) != ColumnOwnerDrawnMode.None)
				{
					return true;
				}
				break;
			case LayoutItemType.TotalRowCell:
				if (A_1.a != null && (A_1.a.OwnerDrawnMode & ColumnOwnerDrawnMode.TotalRowCell) != ColumnOwnerDrawnMode.None)
				{
					return true;
				}
				break;
			case LayoutItemType.GroupHeaderRow:
				return (this.a & GridEXOwnerDrawnArea.GroupRow) != GridEXOwnerDrawnArea.None;
			case LayoutItemType.GroupTotalCell:
				if (A_1.a != null && (A_1.a.OwnerDrawnMode & ColumnOwnerDrawnMode.GroupTotalCell) != ColumnOwnerDrawnMode.None)
				{
					return true;
				}
				break;
			case LayoutItemType.RowHeader:
				if ((this.a & GridEXOwnerDrawnArea.RowHeaders) != GridEXOwnerDrawnArea.None)
				{
					return true;
				}
				break;
			case LayoutItemType.NewRowSeparator:
			case LayoutItemType.TotalRowSeparator:
				if ((this.a & GridEXOwnerDrawnArea.NewAndTotalRowSeparators) != GridEXOwnerDrawnArea.None)
				{
					return true;
				}
				break;
			case LayoutItemType.CardCaption:
				return (this.a & GridEXOwnerDrawnArea.CardCaption) != GridEXOwnerDrawnArea.None;
			case LayoutItemType.CardHeader:
				if (A_1.a != null && (A_1.a.OwnerDrawnMode & ColumnOwnerDrawnMode.CardHeader) != ColumnOwnerDrawnMode.None)
				{
					return true;
				}
				break;
			case LayoutItemType.CardCell:
				if (A_1.a != null && (A_1.a.OwnerDrawnMode & ColumnOwnerDrawnMode.CardCell) == ColumnOwnerDrawnMode.CardCell)
				{
					return true;
				}
				break;
			case LayoutItemType.FilterRowCell:
				if (A_1.a != null && (A_1.a.OwnerDrawnMode & ColumnOwnerDrawnMode.FilterRowCell) != ColumnOwnerDrawnMode.None)
				{
					return true;
				}
				break;
			case LayoutItemType.TableHeader:
				if ((this.a & GridEXOwnerDrawnArea.TableHeaders) != GridEXOwnerDrawnArea.None)
				{
					return true;
				}
				break;
			case LayoutItemType.GroupByBoxTableHeader:
				if ((this.a & GridEXOwnerDrawnArea.GroupByBoxTableInfo) != GridEXOwnerDrawnArea.None)
				{
					return true;
				}
				break;
			case LayoutItemType.GroupByBoxBackground:
				return (this.a & GridEXOwnerDrawnArea.GroupByBoxBackground) != GridEXOwnerDrawnArea.None;
			}
			return false;
		}

		// Token: 0x06000111 RID: 273 RVA: 0x0000FE8E File Offset: 0x0000E08E
		private JNSN J()
		{
			return this.a;
		}

		// Token: 0x06000112 RID: 274 RVA: 0x0000FE98 File Offset: 0x0000E098
		private new void b(JNSN A_1)
		{
			if (this.a != A_1)
			{
				if (this.a != null)
				{
					this.a.d = false;
					this.e(this.a);
				}
				this.a = A_1;
				if (this.a != null)
				{
					this.a.d = true;
					this.e(this.a);
					switch (this.a.a)
					{
					case LayoutItemType.CellDropDownButton:
						if (this.a != null)
						{
							base.Update();
							this.a.b();
							return;
						}
						break;
					case LayoutItemType.CellUpButton:
					case LayoutItemType.CellDownButton:
						if (this.a != null)
						{
							if (this.a.a == LayoutItemType.CellDownButton)
							{
								this.a.a(-1);
								return;
							}
							this.a.a(1);
						}
						break;
					default:
						return;
					}
				}
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000113 RID: 275 RVA: 0x0000FF67 File Offset: 0x0000E167
		// (set) Token: 0x06000114 RID: 276 RVA: 0x0000FF6F File Offset: 0x0000E16F
		[DefaultValue(FocusCellDisplayMode.UseFocusCellFormatStyle)]
		public FocusCellDisplayMode FocusCellDisplayMode
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(FocusCellDisplayMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x06000115 RID: 277 RVA: 0x0000FFA4 File Offset: 0x0000E1A4
		private void h(Graphics A_1)
		{
			if (this.f != null)
			{
				if (this.f.a(this.a.a()))
				{
					this.f.d = true;
					this.e(this.f);
					base.Update();
					return;
				}
				Rectangle rectangle = this.a(this.f.a(), this.f.e);
				rectangle = Rectangle.Intersect(rectangle, base.ClientRectangle);
				rectangle.Location = base.PointToScreen(rectangle.Location);
				ControlPaint.FillReversibleRectangle(rectangle, Color.Black);
			}
		}

		// Token: 0x06000116 RID: 278 RVA: 0x0001003C File Offset: 0x0000E23C
		private void d(Graphics A_1, JNSM A_2)
		{
			if (this.b == null || !this.y())
			{
				return;
			}
			bool flag = false;
			if (A_1 == null)
			{
				if (base.IsDisposed || base.Disposing)
				{
					return;
				}
				flag = true;
				A_1 = base.CreateGraphics();
			}
			if (this.a == CellSelectionMode.EntireRow || this.a == null || this.a.Count > 1 || A_2.a == LayoutRowType.GroupHeaderRow)
			{
				Rectangle a_ = this.a(A_2.a(), this.bu() == 0);
				if (a_.Width > 0 && a_.Height > 0)
				{
					if (a_.Left < base.ClientRectangle.Left)
					{
						a_.Width = a_.Right - base.ClientRectangle.Left;
						a_.X = base.ClientRectangle.Left;
					}
					if (a_.Right > base.ClientRectangle.Right)
					{
						a_.Width = base.ClientRectangle.Right - a_.X;
					}
					if (A_2.Table.a() == GridLines.Both || A_2.Table.a() == GridLines.Horizontal || A_2.Table.a() == GridLines.RowOutline)
					{
						a_.Height--;
					}
					if (A_2.Table.a() == GridLines.None || A_2.Table.a() == GridLines.Horizontal || A_2.Table.a() == GridLines.RowOutline)
					{
						a_.Width--;
					}
					this.a(A_1, a_, this.a, false);
				}
			}
			if (this.a != null && this.a == CellSelectionMode.SingleCell)
			{
				JNSN jnsn = A_2.b(this.a);
				if (jnsn != null)
				{
					Rectangle a_ = this.a(jnsn.a(), jnsn.e);
					if (jnsn.h())
					{
						a_.Width--;
					}
					if (jnsn.g())
					{
						a_.Height--;
					}
					FocusStyle a_2 = this.a;
					this.a(A_1, a_, a_2, true);
				}
			}
			if (flag)
			{
				A_1.Dispose();
				A_1 = null;
			}
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00010258 File Offset: 0x0000E458
		private new void a(Graphics A_1, Rectangle A_2, FocusStyle A_3, bool A_4)
		{
			if (A_3 == FocusStyle.Dotted)
			{
				Color black = Color.Black;
				Color white = Color.White;
				Brush brush = new HatchBrush(HatchStyle.Percent50, black, white);
				Pen pen = new Pen(brush);
				JNSDI.a(A_1, pen, A_2);
				pen.Dispose();
				brush.Dispose();
				return;
			}
			if (A_3 == FocusStyle.Solid)
			{
				Pen pen2;
				if (this.a.a().i().a())
				{
					pen2 = new Pen(this.a.a().i().a().a(GridColors.HotElementBorder));
				}
				else
				{
					pen2 = new Pen(this.p.BackColor);
				}
				JNSDI.a(A_1, pen2, A_2);
				pen2.Dispose();
			}
		}

		// Token: 0x06000118 RID: 280 RVA: 0x00010304 File Offset: 0x0000E504
		private new void a(Graphics A_1, JNSN A_2)
		{
			if (!base.ContainsFocus)
			{
				return;
			}
			bool flag = false;
			if (A_1 == null)
			{
				if (base.IsDisposed || base.Disposing)
				{
					return;
				}
				flag = true;
				A_1 = base.CreateGraphics();
			}
			Rectangle a_ = this.a(A_2.a(), true);
			if (a_.Left < base.ClientRectangle.Left)
			{
				a_.Width = a_.Right - base.ClientRectangle.Left;
				a_.X = base.ClientRectangle.Left;
			}
			if (a_.Right > base.ClientRectangle.Right)
			{
				a_.Width = base.ClientRectangle.Right - a_.X;
			}
			if (this.a == CardViewGridlines.Both || this.a == CardViewGridlines.Horizontal || this.a == CardViewGridlines.FieldsOnly)
			{
				a_.Height--;
				if (this.t != 0)
				{
					a_.Width--;
				}
			}
			this.a(A_1, a_, this.a, true);
			if (flag)
			{
				A_1.Dispose();
				A_1 = null;
			}
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00010424 File Offset: 0x0000E624
		protected internal override void OnScrollBarScroll(int scrollCode)
		{
			if (this.a != View.TableView)
			{
				switch (scrollCode)
				{
				case 0:
				case 1:
					this.f(base.k().g());
					break;
				case 2:
					this.FirstRow = base.j().g();
					return;
				case 3:
					if (this.N)
					{
						this.FirstRow = base.j().g();
						return;
					}
					break;
				default:
					return;
				}
				return;
			}
			switch (scrollCode)
			{
			case 0:
				this.FirstRow = base.k().g();
				return;
			case 1:
				if (this.N)
				{
					this.FirstRow = base.k().g();
					base.Update();
					return;
				}
				base.k().Update();
				return;
			case 2:
				this.d(base.j().g());
				return;
			case 3:
				this.d(base.j().g());
				base.Update();
				return;
			default:
				return;
			}
		}

		// Token: 0x0600011A RID: 282 RVA: 0x00010514 File Offset: 0x0000E714
		private int K()
		{
			int num = -1;
			Graphics graphics = base.CreateGraphics();
			JNSN jnsn = null;
			if (this.RootTable != null)
			{
				GridEXFormatStyle a_ = this.b(this.RootTable);
				JNSM jnsm = this.RootTable.a(graphics, null, null, a_, this.bu(), true);
				int num2 = this.b(jnsm);
				foreach (object obj in jnsm.a)
				{
					JNSN jnsn2 = (JNSN)obj;
					if ((jnsn2.a == LayoutItemType.ColumnHeader || jnsn2.a == LayoutItemType.EmptyHeader) && jnsn2.e)
					{
						Rectangle rectangle = jnsn2.a();
						if (rectangle.X > this.b + num2 && (jnsn == null || jnsn.a().X > rectangle.X))
						{
							jnsn = jnsn2;
							num = rectangle.X - num2;
						}
					}
				}
			}
			graphics.Dispose();
			if (num == -1)
			{
				return this.b + 20;
			}
			return num;
		}

		// Token: 0x0600011B RID: 283 RVA: 0x0001062C File Offset: 0x0000E82C
		private int L()
		{
			int num = -1;
			Graphics graphics = base.CreateGraphics();
			JNSN jnsn = null;
			JNSN jnsn2 = null;
			if (this.RootTable != null)
			{
				GridEXFormatStyle a_ = this.b(this.RootTable);
				JNSM jnsm = this.RootTable.a(graphics, null, null, a_, this.bu(), true);
				int num2 = this.b(jnsm);
				foreach (object obj in jnsm.a)
				{
					JNSN jnsn3 = (JNSN)obj;
					if ((jnsn3.a == LayoutItemType.ColumnHeader || jnsn3.a == LayoutItemType.EmptyHeader) && jnsn3.e)
					{
						Rectangle rectangle = jnsn3.a();
						if (rectangle.Right > this.b)
						{
							jnsn2 = jnsn3;
						}
						if (rectangle.X < this.b + num2 && (jnsn == null || jnsn.a().X < rectangle.X))
						{
							jnsn = jnsn3;
							num = rectangle.X - num2;
						}
					}
				}
				if (jnsn == null)
				{
					num = 0;
				}
				else if (jnsn2 == null)
				{
					num = -1;
				}
			}
			graphics.Dispose();
			if (num == -1)
			{
				return this.b - 20;
			}
			return num;
		}

		// Token: 0x0600011C RID: 284 RVA: 0x0001076C File Offset: 0x0000E96C
		protected internal override void OnScrollBarScrollEvent(ScrollEventArgs e)
		{
			base.OnScrollBarScrollEvent(e);
			if (e.ScrollOrientation == ScrollOrientation.HorizontalScroll && this.View == View.TableView && this.e == -1)
			{
				if (e.Type == ScrollEventType.SmallIncrement)
				{
					e.NewValue = this.K();
					return;
				}
				if (e.Type == ScrollEventType.SmallDecrement)
				{
					e.NewValue = this.L();
				}
			}
		}

		// Token: 0x0600011D RID: 285 RVA: 0x000107C4 File Offset: 0x0000E9C4
		private bool M()
		{
			if (this.f)
			{
				return false;
			}
			if (this.a == null)
			{
				return false;
			}
			if (this.a.Image != null)
			{
				return false;
			}
			if (this.BackgroundImage != null)
			{
				return false;
			}
			if ((this.OwnerDrawnAreas & GridEXOwnerDrawnArea.Background) != GridEXOwnerDrawnArea.None)
			{
				return false;
			}
			if (this.RowCount == 0 && this.a[GridEXBuiltInText.EmptyGridInfo].Length > 0)
			{
				return false;
			}
			if (this.a != null)
			{
				foreach (object obj in this.a)
				{
					JNSM jnsm = (JNSM)obj;
					if (jnsm.a == LayoutRowType.GroupHeaderRow || jnsm.a == LayoutRowType.GroupTotalRow)
					{
						return false;
					}
				}
				return true;
			}
			return true;
		}

		// Token: 0x0600011E RID: 286 RVA: 0x00010894 File Offset: 0x0000EA94
		private new bool b(int A_1, int A_2)
		{
			if (!this.M() || this.bu() != 0 || base.d())
			{
				return false;
			}
			Rectangle clientRectangle = base.ClientRectangle;
			if (this.b != null)
			{
				foreach (object obj in this.b)
				{
					JNSM jnsm = (JNSM)obj;
					if (jnsm.a == LayoutRowType.GroupByBox)
					{
						int num = jnsm.a().Y + jnsm.a;
						if (num > clientRectangle.Y)
						{
							clientRectangle.Height = clientRectangle.Bottom - num;
							clientRectangle.Y = num;
						}
					}
				}
			}
			int a_ = A_1 - A_2;
			this.a(a_, 0, clientRectangle, true);
			this.bF();
			return true;
		}

		// Token: 0x0600011F RID: 287 RVA: 0x00010970 File Offset: 0x0000EB70
		private void N()
		{
			if (this.bE().IsEmpty || this.a == null)
			{
				return;
			}
			this.a(this.bE());
			this.f = true;
			this.e(this.a.Graphics);
			this.f = false;
			this.b(Rectangle.Empty);
		}

		// Token: 0x06000120 RID: 288 RVA: 0x000109CC File Offset: 0x0000EBCC
		private bool c(int A_1, int A_2)
		{
			if (!this.M())
			{
				return false;
			}
			int num = this.LastVisibleRow(false);
			int num2 = num - A_1;
			int value = A_2 - A_1;
			if (Math.Abs(value) >= num2 || this.a == null || A_2 < 0 || A_2 >= this.RowCount)
			{
				return false;
			}
			long ticks = DateTime.Now.Ticks;
			Rectangle clientRectangle = base.ClientRectangle;
			if (A_2 > A_1)
			{
				if (!this.p(A_2))
				{
					return false;
				}
				long ticks2 = DateTime.Now.Ticks;
				this.N();
				GridEXRow row = this.GetRow(A_2);
				JNSM jnsm = null;
				switch (row.RowType)
				{
				case RowType.Record:
					jnsm = this.a.a(LayoutRowType.DataRow, row.a(), false);
					break;
				case RowType.NewRecord:
					jnsm = this.a.a(LayoutRowType.NewRow, row.a(), false);
					break;
				case RowType.GroupHeader:
					jnsm = this.a.a(LayoutRowType.GroupHeaderRow, row.a(), false);
					break;
				case RowType.GroupFooter:
					jnsm = this.a.a(LayoutRowType.GroupTotalRow, row.a(), false);
					break;
				case RowType.TotalRow:
					jnsm = this.a.a(LayoutRowType.TotalRow, row.a(), false);
					break;
				}
				if (jnsm == null)
				{
					return false;
				}
				int num3 = -1;
				if (jnsm.Table != this.RootTable)
				{
					int num4 = this.a.a(jnsm.Table);
					if (num4 != -1)
					{
						JNSM jnsm2 = this.a.a(num4);
						int num5 = jnsm2.a().Y;
						num3 = jnsm2.a().Y + jnsm2.a;
					}
				}
				int num6 = jnsm.a().Y;
				if (num3 == -1 || num3 == num6)
				{
				}
				this.d = this.a.a();
				this.e(A_2);
				this.g = false;
				long ticks3 = DateTime.Now.Ticks;
				this.Q();
				this.a(this.a.Graphics);
				if (this.d != null)
				{
					this.d.a();
					this.d = null;
				}
				int num7 = jnsm.a().Y;
				int num8 = num6 - num7;
				int num9 = this.h;
				if (num8 <= 0)
				{
					return false;
				}
				this.Q();
				Rectangle clientRectangle2 = base.ClientRectangle;
				clientRectangle2.Y = num9;
				clientRectangle2.Height = this.i - num9;
				this.a(0, -num8, clientRectangle2, true);
				if (num7 != this.h)
				{
					Rectangle clientRectangle3 = base.ClientRectangle;
					clientRectangle3.Y = this.h;
					clientRectangle3.Height = num7 - this.h;
					base.Invalidate(clientRectangle3);
					this.N();
				}
				if (this.c != null && this.c.a() > 0)
				{
					Rectangle clientRectangle3 = base.ClientRectangle;
					clientRectangle3.Y = this.i;
					clientRectangle3.Height = base.Height - this.i;
					base.Invalidate(clientRectangle3);
					this.N();
				}
				this.bF();
			}
			else if (A_2 < A_1)
			{
				if (!this.p(A_1))
				{
					return false;
				}
				this.N();
				GridEXRow row2 = this.GetRow(A_1);
				JNSM jnsm3 = null;
				switch (row2.RowType)
				{
				case RowType.Record:
					jnsm3 = this.a.a(LayoutRowType.DataRow, row2.a(), false);
					break;
				case RowType.NewRecord:
					jnsm3 = this.a.a(LayoutRowType.NewRow, row2.a(), false);
					break;
				case RowType.GroupHeader:
					jnsm3 = this.a.a(LayoutRowType.GroupHeaderRow, row2.a(), false);
					break;
				case RowType.GroupFooter:
					jnsm3 = this.a.a(LayoutRowType.GroupTotalRow, row2.a(), false);
					break;
				case RowType.TotalRow:
					jnsm3 = this.a.a(LayoutRowType.TotalRow, row2.a(), false);
					break;
				}
				if (jnsm3 == null)
				{
					return false;
				}
				int num10 = jnsm3.a().Y;
				this.d = this.a.a();
				this.e(A_2);
				this.g = false;
				this.t();
				if (this.d != null)
				{
					this.d.a();
					this.d = null;
				}
				int num11 = jnsm3.a().Y;
				int num12 = num11 - num10;
				int num13 = this.h;
				if (num10 != num13)
				{
					num13 = num10;
				}
				if (num12 <= 0)
				{
					return false;
				}
				this.Q();
				Rectangle clientRectangle4 = base.ClientRectangle;
				clientRectangle4.Y = num13;
				clientRectangle4.Height = this.i - num13;
				this.a(0, num12, clientRectangle4, true);
				if (num10 != this.h)
				{
					Rectangle clientRectangle5 = base.ClientRectangle;
					clientRectangle5.Y = this.h;
					clientRectangle5.Height = num10 - this.h;
					base.Invalidate(clientRectangle5);
					this.N();
				}
				if (this.c != null && this.c.a() > 0)
				{
					Rectangle clientRectangle5 = base.ClientRectangle;
					clientRectangle5.Y = this.i;
					clientRectangle5.Height = base.Height - this.i;
					base.Invalidate(clientRectangle5);
					this.N();
				}
				this.bF();
			}
			if (clientRectangle != base.ClientRectangle)
			{
				base.Invalidate();
			}
			return true;
		}

		// Token: 0x06000121 RID: 289 RVA: 0x00010F08 File Offset: 0x0000F108
		private new Rectangle a(int A_1, int A_2, Rectangle A_3, bool A_4)
		{
			if (A_2 == 0 && A_1 == 0)
			{
				return Rectangle.Empty;
			}
			SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
			securityPermission.Assert();
			try
			{
				JNSDB.e e = new JNSDB.e
				{
					a = A_3.Left,
					b = A_3.Top,
					c = A_3.Right,
					d = A_3.Bottom
				};
				JNSDB.e e2 = e;
				Graphics graphics = this.a.Graphics;
				IntPtr hdc = graphics.GetHdc();
				JNSDB.a(hdc, A_1, A_2, ref e, ref e2, IntPtr.Zero, ref e);
				graphics.ReleaseHdc(hdc);
				if (A_2 % 2 != 0)
				{
					this.O();
				}
				if (A_1 % 2 != 0)
				{
					this.P();
				}
				if (A_2 != 0)
				{
					if (A_2 < 0)
					{
						A_3.Y = A_3.Bottom + A_2;
						A_3.Height = -A_2;
					}
					else
					{
						A_3.Height = A_2;
					}
				}
				else if (A_1 != 0)
				{
					if (A_1 < 0)
					{
						A_1 -= 2;
						A_3.X = A_3.Right + A_1;
						A_3.Width = -A_1;
					}
					else
					{
						A_1 += 2;
						A_3.Width = A_1;
					}
				}
				if (A_4)
				{
					base.Invalidate(A_3);
					this.N();
				}
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			return A_3;
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00011044 File Offset: 0x0000F244
		private void O()
		{
			if (this.a != null)
			{
				Point renderingOrigin = this.a.Graphics.RenderingOrigin;
				if (renderingOrigin.Y == 0)
				{
					renderingOrigin.Y = 1;
				}
				else
				{
					renderingOrigin.Y = 0;
				}
				this.a.Graphics.RenderingOrigin = renderingOrigin;
			}
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00011098 File Offset: 0x0000F298
		private void P()
		{
			if (this.a != null)
			{
				Point renderingOrigin = this.a.Graphics.RenderingOrigin;
				if (renderingOrigin.X == 0)
				{
					renderingOrigin.X = 1;
				}
				else
				{
					renderingOrigin.X = 0;
				}
				this.a.Graphics.RenderingOrigin = renderingOrigin;
			}
		}

		// Token: 0x06000124 RID: 292 RVA: 0x000110EC File Offset: 0x0000F2EC
		private void Q()
		{
			SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
			securityPermission.Assert();
			try
			{
				JNSDB.e e = default(JNSDB.e);
				Rectangle bounds = base.Bounds;
				e.a = 0;
				e.b = 0;
				e.d = bounds.Bottom;
				e.c = bounds.Right;
				JNSDB.a(base.Handle, ref e);
				this.b(Rectangle.Empty);
				this.ag = true;
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
		}

		// Token: 0x06000125 RID: 293 RVA: 0x0001117C File Offset: 0x0000F37C
		private new void a(GridEXColumn A_1)
		{
			if (A_1 != null)
			{
				this.OnColumnHeaderClick(new ColumnActionEventArgs(A_1));
				if (this.F)
				{
					this.t = true;
					bool flag = (Control.ModifierKeys & Keys.Shift) != Keys.None;
					bool flag2 = (Control.ModifierKeys & Keys.Control) != Keys.None;
					bool flag3 = false;
					foreach (object obj in this.a)
					{
						GridEXTable gridEXTable = (GridEXTable)obj;
						GridEXGroup gridEXGroup = gridEXTable.a(A_1);
						if (gridEXGroup != null)
						{
							flag3 = true;
							GroupsChangingEventArgs groupsChangingEventArgs = new GroupsChangingEventArgs(gridEXGroup, A_1.Table, GroupChangeAction.SortOrderChange, gridEXGroup.Index);
							this.OnGroupsChanging(groupsChangingEventArgs);
							if (!groupsChangingEventArgs.Cancel)
							{
								if (gridEXGroup.SortOrder == Janus.Windows.GridEX.SortOrder.Ascending)
								{
									gridEXGroup.SortOrder = Janus.Windows.GridEX.SortOrder.Descending;
								}
								else
								{
									gridEXGroup.SortOrder = Janus.Windows.GridEX.SortOrder.Ascending;
								}
								this.OnGroupsChanged(new GroupsChangedEventArgs(gridEXGroup.Table));
							}
						}
					}
					foreach (object obj2 in A_1.Table.SortKeys)
					{
						GridEXSortKey gridEXSortKey = (GridEXSortKey)obj2;
						if (gridEXSortKey.Column == A_1 && A_1.AllowSort)
						{
							flag3 = true;
							if (flag2)
							{
								A_1.Table.SortKeys.Remove(gridEXSortKey);
							}
							else if (flag)
							{
								if (gridEXSortKey.SortOrder == Janus.Windows.GridEX.SortOrder.Ascending)
								{
									gridEXSortKey.SortOrder = Janus.Windows.GridEX.SortOrder.Descending;
								}
								else
								{
									gridEXSortKey.SortOrder = Janus.Windows.GridEX.SortOrder.Ascending;
								}
							}
							else
							{
								A_1.Table.o();
								A_1.Table.SortKeys.Clear();
								if (gridEXSortKey.SortOrder == Janus.Windows.GridEX.SortOrder.Ascending)
								{
									A_1.Table.SortKeys.Add(new GridEXSortKey(A_1, Janus.Windows.GridEX.SortOrder.Descending));
								}
								else
								{
									A_1.Table.SortKeys.Add(new GridEXSortKey(A_1, Janus.Windows.GridEX.SortOrder.Ascending));
								}
								A_1.Table.p();
							}
							this.OnSortKeysChanged(EventArgs.Empty);
							break;
						}
					}
					if (!flag3 && !flag2 && A_1.AllowSort)
					{
						if (!flag)
						{
							A_1.Table.SortKeys.Clear();
						}
						A_1.Table.SortKeys.Add(new GridEXSortKey(A_1));
						this.OnSortKeysChanged(EventArgs.Empty);
					}
					this.t = false;
					this.EnsureVisible(this.Row);
				}
			}
		}

		// Token: 0x06000126 RID: 294 RVA: 0x000113F4 File Offset: 0x0000F5F4
		private new void a(GridEXGroup A_1)
		{
			if (A_1 != null)
			{
				this.OnGroupByBoxHeaderClick(new GroupActionEventArgs(A_1));
				if (this.F)
				{
					GroupsChangingEventArgs groupsChangingEventArgs = new GroupsChangingEventArgs(A_1, A_1.Table, GroupChangeAction.SortOrderChange, A_1.Index);
					this.OnGroupsChanging(groupsChangingEventArgs);
					if (!groupsChangingEventArgs.Cancel)
					{
						if (A_1.SortOrder == Janus.Windows.GridEX.SortOrder.Ascending)
						{
							A_1.SortOrder = Janus.Windows.GridEX.SortOrder.Descending;
						}
						else
						{
							A_1.SortOrder = Janus.Windows.GridEX.SortOrder.Ascending;
						}
						this.OnGroupsChanged(new GroupsChangedEventArgs(A_1.Table));
					}
				}
			}
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00011468 File Offset: 0x0000F668
		private new void a(MouseEventArgs A_1)
		{
			Point point = base.PointToClient(Cursor.Position);
			if (this.a(this.J().a(), this.J().e).Contains(point.X, point.Y) && this.J().d())
			{
				this.J().d = false;
				this.a.c = false;
				if ((this.a.a == LayoutItemType.CellDownButton || this.a.a == LayoutItemType.CellUpButton) && this.a != null)
				{
					this.a.d();
				}
				JNSN a_ = this.J();
				this.b(null);
				JNSDI.a(this, false);
				this.h(a_);
			}
			this.b(null);
		}

		// Token: 0x06000128 RID: 296 RVA: 0x00011530 File Offset: 0x0000F730
		private void d(JanusRow A_1)
		{
			if (A_1 == null)
			{
				if (this.a.RootRow != null)
				{
					RowCheckState rowCheckState = JNSDA.a(this.a.RootRow.CheckedState);
					RowCheckState rowCheckState2 = RowCheckState.Checked;
					if (rowCheckState == RowCheckState.Checked)
					{
						rowCheckState2 = RowCheckState.Unchecked;
					}
					if (this.a(null, CheckStateChangeType.ColumnHeaderChange, rowCheckState, rowCheckState2))
					{
						this.a.RootRow.IsChecked = !this.a.RootRow.IsChecked;
						this.n();
						this.OnRowCheckStateChanged(new RowCheckStateChangeEventArgs(null, CheckStateChangeType.ColumnHeaderChange, rowCheckState, rowCheckState2));
						return;
					}
				}
			}
			else if (this.aC())
			{
				JanusTableRow janusTableRow = JNSEE.a(A_1);
				RowCheckState rowCheckState3 = JNSDA.a(janusTableRow.CheckedState);
				RowCheckState rowCheckState4 = RowCheckState.Checked;
				if (rowCheckState3 == RowCheckState.Checked)
				{
					rowCheckState4 = RowCheckState.Unchecked;
				}
				if (this.a(this.g(janusTableRow.ParentRow), CheckStateChangeType.ColumnHeaderChange, rowCheckState3, rowCheckState4))
				{
					janusTableRow.IsChecked = !janusTableRow.IsChecked;
					this.n();
					this.OnRowCheckStateChanged(new RowCheckStateChangeEventArgs(this.g(janusTableRow.ParentRow), CheckStateChangeType.ColumnHeaderChange, rowCheckState3, rowCheckState4));
				}
			}
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00011624 File Offset: 0x0000F824
		protected override void OnMouseUp(MouseEventArgs e)
		{
			this.c = Rectangle.Empty;
			if (this.J() != null)
			{
				this.a(e);
			}
			if (this.CurrentCellDroppedDown)
			{
				Control control = this.a.e();
				if (control != null && !control.Capture)
				{
					JNSDI.a(control, true);
				}
			}
			this.l = -1;
			this.T();
			if (this.m)
			{
				this.c(false);
			}
			if (this.l)
			{
				this.d(false);
			}
			if (this.n)
			{
				this.b(false);
			}
			if (this.j)
			{
				this.j = false;
			}
			if (this.f != null)
			{
				if (this.a(this.f.a(), this.f.e).Contains(e.X, e.Y))
				{
					if (this.f.a == LayoutItemType.ColumnHeader)
					{
						if (this.f.a.ActAsSelector && this.f.a.UseHeaderSelector)
						{
							this.d(this.f.a());
							this.OnColumnHeaderClick(new ColumnActionEventArgs(this.f.a));
						}
						else
						{
							this.a(this.f.a);
						}
					}
					else if (this.f.a == LayoutItemType.GroupByBoxHeader)
					{
						this.a(this.f.a);
					}
				}
				this.f.d = false;
				this.f = null;
				this.h(null);
				base.Invalidate();
			}
			if (this.e != null)
			{
				JNSN jnsn = this.e(e.X, e.Y);
				if (this.e.a == jnsn.a && this.e.a.GridEXRow == jnsn.a.GridEXRow && this.e.a == jnsn.a)
				{
					this.a(jnsn, MouseButtons.Left, true);
				}
				this.e = null;
			}
			if (this.n == 2)
			{
				this.n = 0;
				this.OnDoubleClick(EventArgs.Empty);
				this.OnMouseDoubleClick(e);
			}
			else if (this.n == 1)
			{
				this.n = 0;
				this.OnClick(EventArgs.Empty);
				this.OnMouseClick(e);
			}
			base.OnMouseUp(e);
			if (this.c != null && (this.c.a == LayoutItemType.CardSelector || this.c.a == LayoutItemType.RowSelector))
			{
				this.c.d = false;
				Rectangle rc = this.a(this.c.a(), this.c.e);
				if (rc.Contains(e.X, e.Y))
				{
					if (this.c.a is JNSM && ((JNSM)this.c.a).a == LayoutRowType.ColumnHeader)
					{
						this.d(this.c.a());
					}
					else
					{
						RowCheckState checkState = this.c.a.GridEXRow.CheckState;
						RowCheckState rowCheckState = RowCheckState.Checked;
						if (checkState == RowCheckState.Checked)
						{
							rowCheckState = RowCheckState.Unchecked;
						}
						CheckStateChangeType checkStateChangeType = CheckStateChangeType.RowChange;
						if (this.c.a.GridEXRow.RowType == RowType.GroupHeader)
						{
							checkStateChangeType = CheckStateChangeType.GroupRowChange;
						}
						if (this.a(this.c.a.GridEXRow, checkStateChangeType, checkState, rowCheckState))
						{
							this.c.a.GridEXRow.IsChecked = !this.c.a.GridEXRow.IsChecked;
							this.n();
							this.OnRowCheckStateChanged(new RowCheckStateChangeEventArgs(this.c.a.GridEXRow, checkStateChangeType, checkState, rowCheckState));
						}
					}
				}
				this.c = null;
				base.Invalidate(rc);
			}
			if (this.b != null)
			{
				JNSN jnsn2 = this.g(e.X, e.Y);
				if (jnsn2 == this.b)
				{
					this.OnLinkClicked(new ColumnActionEventArgs(jnsn2.a));
				}
				this.b = null;
			}
		}

		// Token: 0x0600012A RID: 298 RVA: 0x00011A14 File Offset: 0x0000FC14
		private void R()
		{
			UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
			uipermission.Assert();
			try
			{
				if (this.a != null && this.b == null)
				{
					if (this.a.Visible)
					{
						this.a.Select();
					}
					else
					{
						base.Select();
					}
				}
				else
				{
					base.Select();
				}
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
		}

		// Token: 0x0600012B RID: 299 RVA: 0x00011A80 File Offset: 0x0000FC80
		private void S()
		{
			if (this.a == null)
			{
				this.a = new Timer();
				this.a.Interval = 150;
				this.a.Tick += this.c;
				this.a.Start();
			}
		}

		// Token: 0x0600012C RID: 300 RVA: 0x00011AD2 File Offset: 0x0000FCD2
		private void T()
		{
			if (this.a != null)
			{
				this.a.Stop();
				this.a.Dispose();
				this.a = null;
			}
		}

		// Token: 0x0600012D RID: 301 RVA: 0x00011AFC File Offset: 0x0000FCFC
		private void c(object A_1, EventArgs A_2)
		{
			Timer timer = (Timer)A_1;
			timer.Stop();
			Point point = Cursor.Position;
			point = base.PointToClient(point);
			this.d(point.X, point.Y);
			if (this.a != null)
			{
				timer.Interval = 50;
				timer.Start();
			}
		}

		// Token: 0x0600012E RID: 302 RVA: 0x00011B50 File Offset: 0x0000FD50
		private void d(int A_1, int A_2)
		{
			bool flag = false;
			int num;
			if (A_2 < this.h)
			{
				this.FirstRow = this.c - 1;
				num = this.c;
				flag = true;
			}
			else if (A_2 > base.ClientRectangle.Bottom)
			{
				if (!this.p(this.RowCount - 1))
				{
					this.FirstRow = this.c + 1;
				}
				num = this.RowPositionFromPoint(A_1, base.ClientRectangle.Bottom - 1);
				if (num == -1)
				{
					num = this.RowCount - 1;
				}
				flag = true;
			}
			else
			{
				num = this.RowPositionFromPoint(A_1, A_2);
			}
			if (num < 0)
			{
				return;
			}
			if (this.l == -1)
			{
				this.l = num;
				this.m = num;
				return;
			}
			if (this.a != SelectionMode.SingleSelection && this.m != num)
			{
				this.m = num;
				this.a(this.l, this.m, this.a == SelectionMode.MultipleSelectionSameTable);
				if (this.GetRow(num).Selected)
				{
					this.v(num);
				}
				base.Update();
				if (flag)
				{
					this.S();
				}
			}
			if (!flag)
			{
				this.T();
			}
		}

		// Token: 0x0600012F RID: 303 RVA: 0x00011C64 File Offset: 0x0000FE64
		private new void b(MouseEventArgs A_1)
		{
			this.n = A_1.Clicks;
			if (A_1.Clicks == 2)
			{
				base.OnMouseDown(A_1);
				return;
			}
			while (!this.g)
			{
				this.t();
			}
			this.a = A_1.Button;
			this.c = Rectangle.Empty;
			if (!base.ContainsFocus)
			{
				this.R();
			}
			if (base.ContainsFocus || base.DesignMode || this is GridEXDropDown)
			{
				if (this.a == View.TableView)
				{
					if (this.d(A_1))
					{
						goto IL_3A9;
					}
				}
				else if (this.c(A_1))
				{
					goto IL_3A9;
				}
				if (A_1.Button == MouseButtons.Left && this.f(A_1.X, A_1.Y) && Control.ModifierKeys == Keys.None)
				{
					this.l = this.RowPositionFromPoint(A_1.X, A_1.Y);
					if (this.l < 0)
					{
						this.l = -1;
					}
				}
				JNSN jnsn = this.e(A_1.X, A_1.Y);
				if (jnsn.a(this))
				{
					this.e = null;
					this.a(jnsn, A_1.Button, false);
					this.c = Rectangle.Empty;
					if (this.e != null)
					{
						if (!this.e.d())
						{
							this.c = new Rectangle(A_1.X - SystemInformation.DragSize.Width, A_1.Y - SystemInformation.DragSize.Height, SystemInformation.DragSize.Width * 2, SystemInformation.DragSize.Height * 2);
						}
					}
					else if ((A_1.Button == MouseButtons.Right || this.EditMode == EditMode.EditOff) && jnsn != null && !jnsn.d())
					{
						this.c = new Rectangle(A_1.X - SystemInformation.DragSize.Width, A_1.Y - SystemInformation.DragSize.Height, SystemInformation.DragSize.Width * 2, SystemInformation.DragSize.Height * 2);
					}
				}
				if (jnsn.a == LayoutItemType.CardSelector || jnsn.a == LayoutItemType.RowSelector)
				{
					jnsn.d = true;
					this.c = jnsn;
					base.Invalidate(this.a(jnsn.a(), jnsn.e));
				}
				if (jnsn.d())
				{
					jnsn = this.e(A_1.X, A_1.Y);
					if (jnsn.d())
					{
						this.b(jnsn);
					}
					else
					{
						this.b(null);
					}
				}
				if (A_1.Button == MouseButtons.Left)
				{
					if (this.a == View.TableView)
					{
						int num = this.j(A_1.X, A_1.Y);
						if (num != -1)
						{
							JanusRow janusRow = this.aP()[num];
							if (this.b != null && this.b.a() == janusRow)
							{
								janusRow.Expanded = !janusRow.Expanded;
							}
							else if (!this.SelectOnExpand)
							{
								janusRow.Expanded = !janusRow.Expanded;
								if (this.b != null && !this.b.IsVisible)
								{
									this.Row = num;
								}
							}
							if (jnsn.a == LayoutItemType.SelfReferencingExpandBox && jnsn.a != null && jnsn.a.Table.SelfReferencingSettings.AutoSizeColumnOnExpand)
							{
								this.a(jnsn.a, true);
								goto IL_3A9;
							}
							goto IL_3A9;
						}
					}
					else
					{
						int num2 = this.k(A_1.X, A_1.Y);
						if (num2 != -1)
						{
							if (!this.DataChanged || this.UpdateData())
							{
								GridEXRow row = this.GetRow(num2);
								row.Expanded = !row.Expanded;
								this.n();
								goto IL_3A9;
							}
							goto IL_3A9;
						}
					}
					this.b = this.g(A_1.X, A_1.Y);
				}
			}
			IL_3A9:
			base.OnMouseDown(A_1);
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00012021 File Offset: 0x00010221
		protected override void OnMouseDown(MouseEventArgs e)
		{
			this.b(e);
		}

		// Token: 0x06000131 RID: 305 RVA: 0x0001202A File Offset: 0x0001022A
		private bool c(MouseEventArgs A_1)
		{
			this.a.a = this.i(A_1.X, A_1.Y);
			if (this.a.a != -1)
			{
				this.W();
				return true;
			}
			return false;
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00012060 File Offset: 0x00010260
		private bool d(MouseEventArgs A_1)
		{
			JNSN jnsn = this.h(A_1.X, A_1.Y);
			if (jnsn != null && A_1.Button == MouseButtons.Left)
			{
				Rectangle rectangle = this.a(jnsn.a(), jnsn.e);
				this.d = jnsn;
				this.a.d = -1;
				this.m = true;
				if (jnsn.a == LayoutItemType.ColumnHeader)
				{
					if (this.RightToLeft == RightToLeft.No)
					{
						this.a.b = rectangle.Right - jnsn.a.Width + 8;
					}
					else
					{
						this.a.b = rectangle.Left + jnsn.a.Width - 8;
					}
				}
				else if (this.RightToLeft == RightToLeft.No)
				{
					this.a.b = rectangle.Right - jnsn.a.Width + 8;
				}
				else
				{
					this.a.b = rectangle.Left + jnsn.a.Width - 8;
				}
				return true;
			}
			jnsn = this.e(A_1.X, A_1.Y);
			if (jnsn.b())
			{
				this.a(A_1, jnsn);
				return true;
			}
			return false;
		}

		// Token: 0x06000133 RID: 307 RVA: 0x0001218C File Offset: 0x0001038C
		private new void a(JNSN A_1, MouseButtons A_2, bool A_3)
		{
			if (A_1.a.GridEXRow != null && A_1.a.GridEXRow.Selected && A_2 == MouseButtons.Right)
			{
				return;
			}
			bool flag = false;
			if ((A_1.a == LayoutItemType.Cell || A_1.a == LayoutItemType.CardCell || A_1.a == LayoutItemType.FilterRowCell || A_1.a == LayoutItemType.GroupTotalCell || A_1.a == LayoutItemType.TotalRowCell) && !GridEX.c(A_1.a.GridEXRow, A_1.a))
			{
				flag = true;
			}
			if (A_1.d())
			{
				flag = true;
			}
			if (flag)
			{
				this.t = true;
			}
			switch (this.a)
			{
			case SelectionMode.SingleSelection:
				if (!A_1.d() && !A_3 && A_1.a.GridEXRow != null && A_1.a.GridEXRow.Selected)
				{
					this.e = A_1;
					this.t = false;
					return;
				}
				if (this.a(A_1, true))
				{
					this.ax();
					if (A_1.a == this.a && A_2 == MouseButtons.Left)
					{
						bool a_ = true;
						if (A_1.a == LayoutItemType.CardHeader)
						{
							a_ = false;
						}
						else if (A_1.c())
						{
							a_ = false;
						}
						this.a(a_, '\0', this.V && !A_1.c());
					}
				}
				break;
			case SelectionMode.MultipleSelectionSameTable:
				if (!A_1.d() && !A_3 && A_1.a.GridEXRow != null && A_1.a.GridEXRow.Selected)
				{
					this.e = A_1;
					this.t = false;
					return;
				}
				if (Control.ModifierKeys == Keys.Shift)
				{
					if (A_1.a() != this.CurrentTable)
					{
						this.t = false;
						return;
					}
					if (this.a(A_1, true))
					{
						if (this.k < 0)
						{
							this.k = this.Row;
						}
						this.a(this.k, this.Row, true);
					}
				}
				else if (Control.ModifierKeys == Keys.Control)
				{
					if (A_1.a() != this.CurrentTable)
					{
						this.t = false;
						return;
					}
					if (A_1.a.GridEXRow != null && this.a(A_1, true))
					{
						this.k = this.Row;
						if (A_1.a.GridEXRow.Selected)
						{
							this.u(this.Row);
						}
						else
						{
							this.t(this.Row);
						}
					}
				}
				else if (this.a(A_1, true))
				{
					this.k = this.Row;
					this.ax();
					if (A_1.a == this.a && A_2 == MouseButtons.Left)
					{
						this.a(true, '\0', this.V && !A_1.c());
					}
				}
				break;
			case SelectionMode.MultipleSelection:
				if (!A_1.d() && !A_3 && A_1.a.GridEXRow != null && A_1.a.GridEXRow.Selected && !A_1.d())
				{
					this.e = A_1;
					this.t = false;
					return;
				}
				if (A_1.a.GridEXRow != null && this.a(A_1, true))
				{
					if (Control.ModifierKeys == Keys.Shift)
					{
						this.a(this.k, this.Row, false);
					}
					else if (Control.ModifierKeys == Keys.Control)
					{
						this.k = this.Row;
						if (A_1.a.GridEXRow.Selected)
						{
							this.u(this.Row);
						}
						else
						{
							this.t(this.Row);
						}
					}
					else
					{
						this.k = this.Row;
						this.ax();
						if (A_1.a == this.a && A_2 == MouseButtons.Left)
						{
							this.a(true, '\0', this.V && !A_1.c());
						}
					}
				}
				break;
			}
			if (flag)
			{
				this.t = false;
				this.EnsureVisible(this.Row);
			}
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00012574 File Offset: 0x00010774
		private new void a(MouseEventArgs A_1, JNSN A_2)
		{
			if (A_1.Button != MouseButtons.Left)
			{
				return;
			}
			if (this.n)
			{
				this.b(true);
				return;
			}
			bool flag = false;
			bool flag2 = false;
			if (this.P && A_2.a == LayoutItemType.ColumnHeader)
			{
				flag = A_2.a.AllowDrag;
				if (flag)
				{
					ColumnActionCancelEventArgs columnActionCancelEventArgs = new ColumnActionCancelEventArgs(A_2.a, false);
					this.OnDraggingColumn(columnActionCancelEventArgs);
					flag2 = columnActionCancelEventArgs.Cancel;
				}
			}
			else if (A_2.a == LayoutItemType.ColumnSetHeader)
			{
				flag = A_2.a.AllowDrag;
				if (this.P && flag)
				{
					ColumnSetActionCancelEventArgs columnSetActionCancelEventArgs = new ColumnSetActionCancelEventArgs(A_2.a, false);
					this.OnDraggingColumnSet(columnSetActionCancelEventArgs);
					flag2 = columnSetActionCancelEventArgs.Cancel;
				}
			}
			else if (A_2.a == LayoutItemType.GroupByBoxHeader)
			{
				if (!A_2.a.AllowRemove)
				{
					flag2 = true;
				}
				else
				{
					flag = true;
					GroupActionCancelEventArgs groupActionCancelEventArgs = new GroupActionCancelEventArgs(A_2.a, false);
					this.OnDraggingGroup(groupActionCancelEventArgs);
					flag2 = groupActionCancelEventArgs.Cancel;
				}
			}
			if (flag2)
			{
				return;
			}
			if (!this.aC())
			{
				return;
			}
			this.f = A_2;
			this.h(null);
			if (flag)
			{
				this.o = 1;
				this.a(A_1.X, A_1.Y);
			}
		}

		// Token: 0x06000135 RID: 309 RVA: 0x00012694 File Offset: 0x00010894
		private void U()
		{
			JNSN jnsn = this.f;
			Rectangle rectangle = this.a(jnsn.a(), jnsn.e);
			GridEXFormatStyle gridEXFormatStyle = this.b(jnsn.a());
			GridEXFormatStyle gridEXFormatStyle2;
			if (jnsn.a == LayoutItemType.GroupByBoxHeader)
			{
				if (jnsn.a.Column == null)
				{
					gridEXFormatStyle2 = gridEXFormatStyle.a(null);
				}
				else
				{
					gridEXFormatStyle2 = gridEXFormatStyle.a(jnsn.a.Column.HeaderStyle);
				}
			}
			else if (jnsn.a == LayoutItemType.ColumnHeader)
			{
				gridEXFormatStyle2 = gridEXFormatStyle.a(jnsn.a.HeaderStyle);
			}
			else
			{
				gridEXFormatStyle2 = gridEXFormatStyle.a(jnsn.a.HeaderStyle);
			}
			this.n = true;
			Graphics graphics = base.CreateGraphics();
			this.a = GridEX.a(graphics, jnsn, rectangle.Width, rectangle.Height);
			graphics.Dispose();
			base.Update();
			this.a.a(true);
			graphics = this.a.GetGraphics();
			Point point = this.a;
			this.a.b = new Point(point.X - rectangle.X, point.Y - rectangle.Y);
			rectangle.Offset(-rectangle.X, -rectangle.Y);
			jnsn.d = false;
			jnsn.c = false;
			this.a(rectangle);
			this.p();
			this.a(graphics, jnsn, gridEXFormatStyle2, rectangle, rectangle);
			jnsn.d = true;
			gridEXFormatStyle2.d();
			gridEXFormatStyle.d();
		}

		// Token: 0x06000136 RID: 310 RVA: 0x0001280C File Offset: 0x00010A0C
		private new static JNSP a(Graphics A_0, JNSN A_1, int A_2, int A_3)
		{
			SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
			securityPermission.Assert();
			JNSP result;
			try
			{
				result = new JNSAA(A_0, A_1, A_2, A_3);
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			return result;
		}

		// Token: 0x06000137 RID: 311 RVA: 0x0001284C File Offset: 0x00010A4C
		internal new void a(JNSN A_1, int A_2, int A_3)
		{
			Rectangle rectangle = A_1.a();
			GridEXFormatStyle gridEXFormatStyle = this.b(A_1.a());
			this.n = true;
			Graphics graphics = base.CreateGraphics();
			this.a = GridEX.a(graphics, A_1, rectangle.Width, rectangle.Height);
			graphics.Dispose();
			base.Update();
			this.a.a(true);
			graphics = this.a.GetGraphics();
			this.a.b = new Point(A_2, A_3);
			rectangle.Offset(-rectangle.X, -rectangle.Y);
			this.p();
			A_1.d = false;
			this.a(graphics, A_1, gridEXFormatStyle, rectangle, rectangle);
			A_1.d = true;
			gridEXFormatStyle.d();
			JNSDI.a(this, true);
		}

		// Token: 0x06000138 RID: 312 RVA: 0x00012912 File Offset: 0x00010B12
		protected override void OnQueryContinueDrag(QueryContinueDragEventArgs e)
		{
			base.OnQueryContinueDrag(e);
		}

		// Token: 0x06000139 RID: 313 RVA: 0x0001291C File Offset: 0x00010B1C
		internal int i(Graphics A_1)
		{
			if (this.RootTable == null)
			{
				return 0;
			}
			GridEXFormatStyle gridEXFormatStyle = this.b(this.RootTable);
			int result = this.RootTable.a(A_1, gridEXFormatStyle, false);
			gridEXFormatStyle.d();
			return result;
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00012958 File Offset: 0x00010B58
		internal int j(Graphics A_1)
		{
			if (this.RootTable == null)
			{
				return (int)this.Font.GetHeight() + 4;
			}
			if (this.RootTable.RowHeight == -1)
			{
				GridEXFormatStyle gridEXFormatStyle = this.e(this.RootTable);
				GridEXRow a_;
				if (this.RecordCount == 0)
				{
					a_ = this.g(this.a.a());
				}
				else
				{
					a_ = this.GetRow(0);
				}
				JNSM jnsm = this.RootTable.a(A_1, a_, null, gridEXFormatStyle, base.ClientRectangle.Width, this.bu());
				int result = jnsm.a;
				jnsm.a();
				gridEXFormatStyle.d();
				return result;
			}
			return this.RootTable.RowHeight;
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00012A00 File Offset: 0x00010C00
		private new void b(bool A_1)
		{
			Point point = base.PointToClient(Cursor.Position);
			if (this.a != null && !this.o)
			{
				this.o = true;
				if (this.f != null)
				{
					this.f.d = false;
					this.f = null;
				}
				this.a.EraseArrows();
				this.a.EraseHeader();
				if (!A_1)
				{
					if (this.a != null && this.a.Visible && this.a.c())
					{
						if (this.a.a.a == LayoutItemType.ColumnHeader)
						{
							if (this.a.a.a.c() && this.a.a.a.Table.CellLayoutMode == CellLayoutMode.UseColumns)
							{
								this.a.a.a.Visible = false;
								goto IL_C56;
							}
						}
						else if (this.a.a.a == LayoutItemType.ColumnSetHeader)
						{
							this.a.a.a.Visible = false;
							goto IL_C56;
						}
					}
					if (this.a.a())
					{
						if (this.a.a != null && this.a.a != -1)
						{
							if (this.a.a.a == LayoutRowType.ColumnHeader)
							{
								if (this.a.a.a == LayoutItemType.GroupByBoxHeader)
								{
									GroupsChangingEventArgs groupsChangingEventArgs = new GroupsChangingEventArgs(this.a.a.a, this.a.a.a(), GroupChangeAction.Remove, -1);
									this.OnGroupsChanging(groupsChangingEventArgs);
									if (!groupsChangingEventArgs.Cancel)
									{
										groupsChangingEventArgs.Table.Groups.Remove(groupsChangingEventArgs.Group);
										this.OnGroupsChanged(new GroupsChangedEventArgs(groupsChangingEventArgs.Table));
									}
									if (this.a.a.a != null && this.a.a.a.Column != null)
									{
										GridEXColumn column = this.a.a.a.Column;
										if (column.Table.CellLayoutMode == CellLayoutMode.UseColumns && this.a.a != column.b)
										{
											MovingColumnEventArgs movingColumnEventArgs = new MovingColumnEventArgs(column, this.a.a);
											this.OnMovingColumn(movingColumnEventArgs);
											if (!movingColumnEventArgs.Cancel)
											{
												if (movingColumnEventArgs.ProposedPosition < column.Position)
												{
													column.Position = movingColumnEventArgs.ProposedPosition;
												}
												else if (movingColumnEventArgs.ProposedPosition > column.b)
												{
													column.Position = movingColumnEventArgs.ProposedPosition - 1;
												}
												column.Visible = true;
												this.OnColumnMoved(new ColumnActionEventArgs(column));
											}
										}
									}
								}
								else if (this.a.a.a == LayoutItemType.ColumnSetHeader)
								{
									if (this.a.a <= this.a.a.a.Position)
									{
										this.a.a.a.Position = this.a.a;
									}
									else
									{
										this.a.a.a.Position = this.a.a - 1;
									}
									this.a.a.a.Visible = true;
								}
								else if (this.a.a.a.Table.CellLayoutMode == CellLayoutMode.UseColumns && (this.a.a != this.a.a.a.b || !this.a.a.a.Visible))
								{
									MovingColumnEventArgs movingColumnEventArgs2 = new MovingColumnEventArgs(this.a.a.a, this.a.a);
									this.OnMovingColumn(movingColumnEventArgs2);
									if (!movingColumnEventArgs2.Cancel)
									{
										if (movingColumnEventArgs2.ProposedPosition < this.a.a.a.Position)
										{
											this.a.a.a.Position = movingColumnEventArgs2.ProposedPosition;
										}
										else if (movingColumnEventArgs2.ProposedPosition > this.a.a.a.b)
										{
											this.a.a.a.Position = movingColumnEventArgs2.ProposedPosition - 1;
										}
										this.a.a.a.Visible = true;
										this.OnColumnMoved(new ColumnActionEventArgs(this.a.a.a));
									}
								}
							}
							else if (this.a.a.a == LayoutRowType.GroupByBox)
							{
								if (this.a.a.a == LayoutItemType.ColumnHeader && this.a.a.a.CustomGroup != null)
								{
									this.a.a.a = LayoutItemType.GroupByBoxHeader;
									this.a.a.a = new GridEXGroup(this.a.a.a.CustomGroup);
									this.a.a.a = null;
								}
								if (this.a.a.a == LayoutItemType.ColumnHeader)
								{
									GridEXGroup gridEXGroup = new GridEXGroup(this.a.a.a);
									if (this.a.a.a.SortOrder != Janus.Windows.GridEX.SortOrder.Unsorted)
									{
										gridEXGroup.SortOrder = this.a.a.a.SortOrder;
									}
									GridEXTable table = this.a.a.Table;
									if (!table.CanGroupBy(this.a.a.a))
									{
										table = this.a.a.a.Table;
									}
									GroupsChangingEventArgs groupsChangingEventArgs2 = new GroupsChangingEventArgs(gridEXGroup, table, GroupChangeAction.Add, this.a.a);
									this.OnGroupsChanging(groupsChangingEventArgs2);
									if (!groupsChangingEventArgs2.Cancel)
									{
										table.Groups.Insert(groupsChangingEventArgs2.ProposedPosition, gridEXGroup);
										this.OnGroupsChanged(new GroupsChangedEventArgs(table));
									}
								}
								else if (this.a.a.a == LayoutItemType.GroupByBoxHeader)
								{
									if (this.a.a.a.Table == null && this.a.a.a.CustomGroup != null)
									{
										GroupsChangingEventArgs groupsChangingEventArgs3 = new GroupsChangingEventArgs(this.a.a.a, this.a.a.a, GroupChangeAction.Add, this.a.a);
										this.OnGroupsChanging(groupsChangingEventArgs3);
										if (!groupsChangingEventArgs3.Cancel)
										{
											this.a.a.a.Groups.Insert(groupsChangingEventArgs3.ProposedPosition, this.a.a.a);
											this.OnGroupsChanged(new GroupsChangedEventArgs(groupsChangingEventArgs3.Table));
										}
									}
									else if (this.a.a.a.Table == this.a.a.a)
									{
										GroupsChangingEventArgs groupsChangingEventArgs4 = new GroupsChangingEventArgs(this.a.a.a, this.a.a.a, GroupChangeAction.Move, this.a.a);
										this.OnGroupsChanging(groupsChangingEventArgs4);
										if (!groupsChangingEventArgs4.Cancel)
										{
											this.a.a.a.Groups.a(groupsChangingEventArgs4.ProposedPosition, this.a.a.a);
											this.OnGroupsChanged(new GroupsChangedEventArgs(groupsChangingEventArgs4.Table));
										}
									}
									else
									{
										GridEXGroup group = new GridEXGroup(this.a.a.a, this.a.a.a.SortOrder);
										GroupsChangingEventArgs groupsChangingEventArgs5 = new GroupsChangingEventArgs(this.a.a.a, this.a.a.a.a().a(), GroupChangeAction.Remove, -1);
										this.OnGroupsChanging(groupsChangingEventArgs5);
										if (!groupsChangingEventArgs5.Cancel)
										{
											this.a.a.a.a().Remove(this.a.a.a);
											this.OnGroupsChanged(new GroupsChangedEventArgs(groupsChangingEventArgs5.Table));
										}
										groupsChangingEventArgs5 = new GroupsChangingEventArgs(group, this.a.a.a, GroupChangeAction.Add, this.a.a);
										this.OnGroupsChanging(groupsChangingEventArgs5);
										if (!groupsChangingEventArgs5.Cancel)
										{
											this.a.a.a.Groups.Insert(groupsChangingEventArgs5.ProposedPosition, group);
											this.OnGroupsChanged(new GroupsChangedEventArgs(groupsChangingEventArgs5.Table));
										}
									}
								}
							}
						}
						else if (this.a.a.a == LayoutItemType.GroupByBoxHeader)
						{
							GroupsChangingEventArgs groupsChangingEventArgs6 = new GroupsChangingEventArgs(this.a.a.a, this.a.a.a.Table, GroupChangeAction.Remove, -1);
							this.OnGroupsChanging(groupsChangingEventArgs6);
							if (!groupsChangingEventArgs6.Cancel)
							{
								if (this.a.a.a != null)
								{
									this.a.a.a.Visible = true;
								}
								if (this.a.a.a != null && this.a.a.a.a() != null)
								{
									this.a.a.a.a().Remove(this.a.a.a);
									this.OnGroupsChanged(new GroupsChangedEventArgs(groupsChangingEventArgs6.Table));
								}
							}
						}
						else if (this.a.a.a == LayoutItemType.ColumnHeader && this.a.a.a.c() && this.a.a.a.Table.CellLayoutMode == CellLayoutMode.UseColumns && this.HitTest(point.X, point.Y) != GridArea.ColumnHeader)
						{
							this.a.a.a.Visible = false;
						}
					}
					else if (this.a.a.a == LayoutItemType.GroupByBoxHeader)
					{
						GroupsChangingEventArgs groupsChangingEventArgs7 = new GroupsChangingEventArgs(this.a.a.a, this.a.a.a.Table, GroupChangeAction.Remove, -1);
						this.OnGroupsChanging(groupsChangingEventArgs7);
						if (!groupsChangingEventArgs7.Cancel)
						{
							if (groupsChangingEventArgs7.Group.Column != null && groupsChangingEventArgs7.Group.Column.c())
							{
								groupsChangingEventArgs7.Group.Column.Visible = true;
							}
							groupsChangingEventArgs7.Table.Groups.Remove(groupsChangingEventArgs7.Group);
							this.OnGroupsChanged(new GroupsChangedEventArgs(groupsChangingEventArgs7.Table));
						}
					}
					else if (this.a.a.a == LayoutItemType.ColumnHeader && this.a.a.a.c() && this.HitTest(point.X, point.Y) != GridArea.ColumnHeader)
					{
						this.a.a.a.Visible = false;
					}
				}
				else if (this.a.a.a == LayoutItemType.GroupByBoxHeader)
				{
					GroupsChangingEventArgs groupsChangingEventArgs8 = new GroupsChangingEventArgs(this.a.a.a, this.a.a.a.Table, GroupChangeAction.Remove, -1);
					this.OnGroupsChanging(groupsChangingEventArgs8);
					if (!groupsChangingEventArgs8.Cancel)
					{
						if (!this.a.a.a.c())
						{
							this.a.a.a.Visible = true;
						}
						this.a.a.a.a().Remove(this.a.a.a);
						this.OnGroupsChanged(new GroupsChangedEventArgs(groupsChangingEventArgs8.Table));
					}
				}
				else if (this.a.a.a.c() && this.HitTest(point.X, point.Y) != GridArea.ColumnHeader)
				{
					this.a.a.a.Visible = false;
				}
				IL_C56:
				if (this.a != null)
				{
					this.a.Dispose();
					this.a = null;
				}
				this.n = false;
				base.Invalidate();
				this.V();
				this.o = false;
			}
		}

		// Token: 0x0600013C RID: 316 RVA: 0x00013698 File Offset: 0x00011898
		internal void V()
		{
			if (!this.a && this.a != null)
			{
				foreach (JNSQ jnsq in this.a)
				{
					jnsq.Refresh();
				}
			}
		}

		// Token: 0x0600013D RID: 317 RVA: 0x000136FC File Offset: 0x000118FC
		private void W()
		{
			this.aG();
			this.l = true;
			if (this.RightToLeft == RightToLeft.No)
			{
				this.a.b = (24 + this.CardSpacing) * (this.a.a + 1) + this.CardSpacing / 2;
				this.a.c = base.ClientRectangle.Right;
			}
			else
			{
				this.a.b = base.ClientRectangle.Left;
				Rectangle a_ = new Rectangle((24 + this.CardSpacing) * (this.a.a + 1) + this.CardSpacing / 2, 0, 0, 0);
				this.a.c = this.a(a_, false).Right;
			}
			this.a.d = -1;
		}

		// Token: 0x0600013E RID: 318 RVA: 0x000137D0 File Offset: 0x000119D0
		private void X()
		{
			Point position = Cursor.Position;
			int num = base.PointToClient(position).X;
			if (num < this.a.b)
			{
				num = this.a.b;
			}
			if (num > this.a.c)
			{
				num = this.a.c;
			}
			if (num == this.a.d)
			{
				return;
			}
			if (this.a.d != -1)
			{
				foreach (Rectangle a_ in this.a)
				{
					Rectangle rectangle = this.a(a_, false);
					Point a_2 = base.PointToScreen(rectangle.Location);
					Point a_3 = base.PointToScreen(new Point(rectangle.Left, rectangle.Bottom));
					JNSDI.a(this, a_2, a_3, Color.Black);
				}
			}
			int a_4;
			if (this.RightToLeft == RightToLeft.Yes)
			{
				a_4 = (base.ClientRectangle.Right - num - this.s / 2) / (this.a.a + 1) - this.CardSpacing;
			}
			else
			{
				a_4 = (num - this.s / 2) / (this.a.a + 1) - this.CardSpacing;
			}
			this.g(a_4);
			this.a.d = num;
			foreach (Rectangle a_5 in this.a)
			{
				Rectangle rectangle2 = this.a(a_5, false);
				Point a_6 = base.PointToScreen(rectangle2.Location);
				Point a_7 = base.PointToScreen(new Point(rectangle2.Left, rectangle2.Bottom));
				JNSDI.a(this, a_6, a_7, Color.Black);
			}
		}

		// Token: 0x0600013F RID: 319 RVA: 0x00013990 File Offset: 0x00011B90
		private void Y()
		{
			Point position = Cursor.Position;
			int num = base.PointToClient(position).X;
			if (this.RightToLeft == RightToLeft.No)
			{
				if (num < this.a.b)
				{
					num = this.a.b;
				}
			}
			else if (num > this.a.b)
			{
				num = this.a.b;
			}
			if (num == this.a.d)
			{
				return;
			}
			Rectangle rectangle = this.a(this.d.a(), this.d.e);
			Point a_;
			Point a_2;
			if (this.a.d != -1)
			{
				a_ = base.PointToScreen(new Point(this.a.d, rectangle.Top));
				a_2 = base.PointToScreen(new Point(this.a.d, base.ClientRectangle.Bottom));
				JNSDI.a(this, a_, a_2, Color.Black);
			}
			this.a.d = num;
			a_ = base.PointToScreen(new Point(this.a.d, rectangle.Top));
			a_2 = base.PointToScreen(new Point(this.a.d, base.ClientRectangle.Bottom));
			JNSDI.a(this, a_, a_2, Color.Black);
		}

		// Token: 0x06000140 RID: 320 RVA: 0x00013AE0 File Offset: 0x00011CE0
		private new void c(bool A_1)
		{
			this.m = false;
			Point position = Cursor.Position;
			int num = base.PointToClient(position).X;
			if (this.RightToLeft == RightToLeft.No)
			{
				if (num < this.a.b)
				{
					num = this.a.b;
				}
			}
			else if (num > this.a.b)
			{
				num = this.a.b;
			}
			Rectangle rectangle = this.a(this.d.a(), this.d.e);
			if (this.a.d != -1)
			{
				Point a_ = base.PointToScreen(new Point(this.a.d, rectangle.Top));
				Point a_2 = base.PointToScreen(new Point(this.a.d, base.ClientRectangle.Bottom));
				JNSDI.a(this, a_, a_2, Color.Black);
			}
			if (!A_1)
			{
				if (this.d.a == LayoutItemType.ColumnHeader)
				{
					int proposedWidth;
					if (this.RightToLeft == RightToLeft.No)
					{
						proposedWidth = this.d.a.Width + (num - rectangle.Right + 1);
					}
					else
					{
						proposedWidth = this.d.a.i + (rectangle.Left - num + 1);
					}
					SizingColumnEventArgs sizingColumnEventArgs = new SizingColumnEventArgs(this.d.a, proposedWidth, false);
					this.OnSizingColumn(sizingColumnEventArgs);
					if (!sizingColumnEventArgs.Cancel)
					{
						if (this.M)
						{
							if (this.d.a.Table.CellLayoutMode == CellLayoutMode.UseColumns)
							{
								GridEXTable table = this.d.a.Table;
								table.a(this.d.a, sizingColumnEventArgs.ProposedWidth);
								table.d = true;
								this.n();
							}
							else
							{
								this.d.a.Width = sizingColumnEventArgs.ProposedWidth;
							}
						}
						else
						{
							this.d.a.Width = sizingColumnEventArgs.ProposedWidth;
						}
					}
				}
				else if (this.d.a == LayoutItemType.ColumnSetHeader)
				{
					int proposedWidth2;
					if (this.RightToLeft == RightToLeft.No)
					{
						proposedWidth2 = this.d.a.Width + (num - rectangle.Right + 1);
					}
					else
					{
						proposedWidth2 = this.d.a.Width + (rectangle.Left - num + 1);
					}
					SizingColumnSetEventArgs sizingColumnSetEventArgs = new SizingColumnSetEventArgs(this.d.a, proposedWidth2, false);
					this.OnSizingColumnSet(sizingColumnSetEventArgs);
					if (!sizingColumnSetEventArgs.Cancel)
					{
						this.d.a.Width = sizingColumnSetEventArgs.ProposedWidth;
					}
				}
				this.j(true);
			}
		}

		// Token: 0x06000141 RID: 321 RVA: 0x00013D84 File Offset: 0x00011F84
		private void d(bool A_1)
		{
			Point position = Cursor.Position;
			int num = base.PointToClient(position).X;
			if (num < this.a.b)
			{
				num = this.a.b;
			}
			if (num > this.a.c)
			{
				num = this.a.c;
			}
			if (this.a.d != -1)
			{
				foreach (Rectangle a_ in this.a)
				{
					Rectangle rectangle = this.a(a_, false);
					Point a_2 = base.PointToScreen(rectangle.Location);
					Point a_3 = base.PointToScreen(new Point(rectangle.Left, rectangle.Bottom));
					JNSDI.a(this, a_2, a_3, Color.Black);
				}
			}
			if (!A_1)
			{
				int proposedWidth;
				if (this.RightToLeft == RightToLeft.No)
				{
					proposedWidth = (num - this.s / 2) / (this.a.a + 1) - this.CardSpacing;
				}
				else
				{
					num = base.ClientRectangle.Right - num;
					proposedWidth = (num - this.s / 2) / (this.a.a + 1) - this.CardSpacing;
				}
				SizingCardsEventArgs sizingCardsEventArgs = new SizingCardsEventArgs(proposedWidth, false);
				this.OnSizingCards(sizingCardsEventArgs);
				if (!sizingCardsEventArgs.Cancel)
				{
					this.CardWidth = sizingCardsEventArgs.ProposedWidth;
				}
			}
			else
			{
				this.g(this.r);
			}
			this.a.a = -1;
			this.l = false;
			this.Cursor = Cursors.Default;
		}

		// Token: 0x06000142 RID: 322 RVA: 0x00013F10 File Offset: 0x00012110
		private new bool a(Control A_1, Point A_2)
		{
			return A_1.Visible && A_1.TopLevelControl != null && A_1.TopLevelControl is Form && A_1.ClientRectangle.Contains(A_1.PointToClient(A_2));
		}

		// Token: 0x06000143 RID: 323 RVA: 0x00013F54 File Offset: 0x00012154
		private void Z()
		{
			Point point = Control.MousePosition;
			this.a.Move();
			point = base.PointToClient(point);
			if (this.a != null)
			{
				foreach (JNSQ jnsq in this.a)
				{
					GridEXFieldChooserControl gridEXFieldChooserControl = jnsq as GridEXFieldChooserControl;
					if (gridEXFieldChooserControl != null && this.a(gridEXFieldChooserControl, Control.MousePosition))
					{
						this.a.a(true);
						return;
					}
				}
			}
			JNSM jnsm = this.a(point);
			this.a.a = jnsm;
			if (jnsm != null)
			{
				switch (jnsm.a)
				{
				case LayoutRowType.GroupByBox:
					if (this.a.a.a == LayoutItemType.ColumnHeader || this.a.a.a == LayoutItemType.GroupByBoxHeader)
					{
						this.a.a(this.a.a.a().AllowGroup);
						if (this.a.a.a == LayoutItemType.ColumnHeader && !this.a.a.a.AllowGroup)
						{
							this.a.a(false);
						}
						if (this.a.a.a().r() || this.a.a.a().s())
						{
							if (jnsm.Table != this.a.a.a())
							{
								this.a.a(false);
							}
						}
						else
						{
							GridEXTable gridEXTable = this.a.a.a().a();
							if (gridEXTable == null)
							{
								gridEXTable = this.RootTable;
							}
							if (gridEXTable != jnsm.Table)
							{
								this.a.a(false);
							}
						}
					}
					else
					{
						this.a.a(false);
					}
					if (jnsm != null && jnsm.Table != null && this.a.a.a == LayoutItemType.ColumnHeader && !jnsm.Table.CanGroupBy(this.a.a.a))
					{
						GridEXTable gridEXTable2 = this.a.a.a().a();
						if (gridEXTable2 == null || gridEXTable2 == jnsm.Table)
						{
							if (gridEXTable2 == null)
							{
								gridEXTable2 = jnsm.a;
							}
							if (gridEXTable2.AllowChildTableGroups == InheritableBoolean.False || (gridEXTable2.AllowChildTableGroups == InheritableBoolean.Default && !this.AllowChildTableGroups))
							{
								if (gridEXTable2 != this.a.a.a.Table)
								{
									this.a.a(this.a.a.a().AllowGroup && this.a.a.a.AllowGroup);
								}
								else
								{
									this.a.a(false);
								}
							}
							else
							{
								this.a.a(false);
							}
						}
						else
						{
							this.a.a(false);
						}
					}
					if (this.a.a())
					{
						Rectangle rect = Rectangle.Empty;
						this.a.a = -1;
						foreach (object obj in jnsm.a)
						{
							JNSN jnsn = (JNSN)obj;
							if (this.RightToLeft != RightToLeft.Yes)
							{
								rect = this.a(jnsn.a(), jnsn.e);
								if (rect.Right > point.X && jnsn.a == LayoutItemType.GroupByBoxHeader)
								{
									if (point.X - rect.X >= rect.Width / 2)
									{
										rect = new Rectangle(rect.Right, rect.Top, 0, rect.Height);
										this.a.a = jnsn.a.Index + 1;
										break;
									}
									rect = new Rectangle(rect.Left, rect.Top, 0, rect.Height);
									if (jnsn.a == LayoutItemType.GroupByBoxHeader)
									{
										this.a.a = jnsn.a.Index;
										break;
									}
									break;
								}
							}
							else
							{
								rect = this.a(jnsn.a(), jnsn.e);
								if (rect.X < point.X && jnsn.a == LayoutItemType.GroupByBoxHeader)
								{
									if (point.X - rect.X >= rect.Width / 2)
									{
										rect = new Rectangle(rect.Right, rect.Top, 0, rect.Height);
										this.a.a = jnsn.a.Index;
										break;
									}
									rect = new Rectangle(rect.Left, rect.Top, 0, rect.Height);
									if (jnsn.a == LayoutItemType.GroupByBoxHeader)
									{
										this.a.a = jnsn.a.Index + 1;
										break;
									}
									break;
								}
							}
						}
						if (this.a.a == -1)
						{
							this.a.a = this.a.a.a.Groups.Count;
							GridEXGroup gridEXGroup = null;
							LayoutItemType layoutItemType = LayoutItemType.GroupByBoxInfo;
							if (this.a.a.a.Groups.Count > 0)
							{
								gridEXGroup = this.a.a.a.Groups[this.a.a.a.Groups.Count - 1];
								layoutItemType = LayoutItemType.GroupByBoxHeader;
								this.a.a = gridEXGroup.Index + 1;
							}
							else
							{
								this.a.a = 0;
							}
							foreach (object obj2 in this.a.a.a)
							{
								JNSN jnsn2 = (JNSN)obj2;
								if (jnsn2.a == layoutItemType && jnsn2.a == gridEXGroup)
								{
									rect = this.a(jnsn2.a(), jnsn2.e);
									if (gridEXGroup == null)
									{
										rect = new Rectangle(rect.Left, rect.Top, 0, rect.Height);
									}
									else if (this.RightToLeft != RightToLeft.Yes)
									{
										rect = new Rectangle(rect.Right, rect.Top, 0, rect.Height);
									}
									else
									{
										rect = new Rectangle(rect.Left, rect.Top, 0, rect.Height);
									}
								}
							}
						}
						if (this.a.a != -1)
						{
							if (this.a.a.a == LayoutItemType.ColumnHeader)
							{
								if (rect.X < 0)
								{
									rect.X = 0;
								}
								if (rect.X > base.ClientRectangle.Right)
								{
									rect.X = base.ClientRectangle.Right;
								}
								rect.Location = base.PointToScreen(rect.Location);
								this.a.DrawArrows(rect);
								return;
							}
							if (this.a.a.a == LayoutItemType.GroupByBoxHeader)
							{
								if (this.a.a.a() == this.a.a.a && this.a.a.a.Index != this.a.a && (this.a.a.a.Index + 1 != this.a.a || this.a.a.a.Index == -1))
								{
									Rectangle rectangle = this.a(this.a.a.a(), this.a.a.e);
									if (rect.X != rectangle.X && rect.X != rectangle.Right)
									{
										if (rect.X < 0)
										{
											rect.X = 0;
										}
										if (rect.X > base.ClientRectangle.Right)
										{
											rect.X = base.ClientRectangle.Right;
										}
										rect.Location = base.PointToScreen(rect.Location);
										this.a.DrawArrows(rect);
										return;
									}
									this.a.EraseArrows();
									return;
								}
								else
								{
									if (this.a.a.a() != this.a.a.a)
									{
										if (rect.X < 0)
										{
											rect.X = 0;
										}
										if (rect.X > base.ClientRectangle.Right)
										{
											rect.X = base.ClientRectangle.Right;
										}
										rect.Location = base.PointToScreen(rect.Location);
										this.a.DrawArrows(rect);
										return;
									}
									this.a.EraseArrows();
									return;
								}
							}
						}
					}
					break;
				case LayoutRowType.ColumnHeader:
					if (this.a.a.a == LayoutItemType.GroupByBoxHeader)
					{
						this.a.a(this.a.a.a != null && jnsm.a == this.a.a.a.Table);
					}
					else if (this.a.a.a == LayoutItemType.ColumnHeader)
					{
						if (this.a.a.a.Position < this.bu())
						{
							this.a.a(!this.a.a.a.Visible);
						}
						else
						{
							this.a.a(jnsm.a == this.a.a.a.Table);
						}
					}
					else
					{
						this.a.a(jnsm.a == this.a.a.a.Table);
					}
					if (this.a.a())
					{
						int num = 0;
						if (this.bu() != 0)
						{
							num = jnsm.a(this.bu()) - 8;
						}
						bool flag;
						if (this.RightToLeft != RightToLeft.Yes)
						{
							flag = (point.X < num + 8);
						}
						else
						{
							num = base.ClientRectangle.Right - num;
							flag = (point.X > num - 8);
						}
						if (flag)
						{
							if (point.X > 0 && this.r() > 0)
							{
								this.a.EraseArrows();
								this.a.EraseHeader();
								this.d(this.b - 80);
								base.Update();
								this.a.Move();
							}
						}
						else
						{
							bool flag2;
							if (this.RightToLeft != RightToLeft.Yes)
							{
								flag2 = (point.X > base.ClientRectangle.Right - 8);
							}
							else
							{
								flag2 = (point.X < base.ClientRectangle.Left + 8);
							}
							if (flag2)
							{
								int num2 = jnsm.a.b();
								if (num2 - this.b > base.ClientRectangle.Width)
								{
									this.a.EraseArrows();
									this.a.EraseHeader();
									int num3 = this.b + 80;
									if (num2 - num3 < base.ClientRectangle.Width)
									{
										num3 = num2 - base.ClientRectangle.Width;
									}
									this.d(num3);
									base.Update();
									this.a.Move();
								}
							}
						}
						Rectangle rect2 = Rectangle.Empty;
						this.a.a = -1;
						foreach (object obj3 in jnsm.a)
						{
							JNSN jnsn3 = (JNSN)obj3;
							rect2 = this.a(jnsn3.a(), jnsn3.e);
							if (this.a.a.a == LayoutItemType.ColumnHeader || this.a.a.a == LayoutItemType.GroupByBoxHeader)
							{
								if (jnsn3.a == LayoutItemType.ColumnHeader && rect2.Contains(point))
								{
									if (jnsn3 == this.a.a)
									{
										break;
									}
									if (this.RightToLeft != RightToLeft.Yes)
									{
										if (point.X - rect2.X > rect2.Right - point.X)
										{
											rect2 = new Rectangle(rect2.Right, rect2.Top, 0, rect2.Height);
											if (this.a.a.a.Table.CellLayoutMode != CellLayoutMode.UseColumns)
											{
												this.a.a = -1;
												this.a.a(false);
												break;
											}
											this.a.a = jnsn3.a.b + 1;
											if (this.a.a < this.bu())
											{
												this.a.a = -1;
												this.a.a(false);
												break;
											}
											break;
										}
										else
										{
											rect2 = new Rectangle(rect2.Left, rect2.Top, 0, rect2.Height);
											if (this.a.a.a.Table.CellLayoutMode != CellLayoutMode.UseColumns)
											{
												this.a.a = -1;
												this.a.a(false);
												break;
											}
											this.a.a = jnsn3.a.b;
											if (this.a.a < this.bu())
											{
												this.a.a = -1;
												this.a.a(false);
												break;
											}
											if (this.bu() == 0)
											{
												break;
											}
											Rectangle empty = Rectangle.Empty;
											empty.X = jnsm.a(this.bu());
											if (this.a(empty, false).X > rect2.X)
											{
												this.a.a = -1;
												this.a.a(false);
												break;
											}
											break;
										}
									}
									else if (rect2.Right - point.X > point.X - rect2.X)
									{
										rect2 = new Rectangle(rect2.X, rect2.Top, 0, rect2.Height);
										if (this.a.a.a.Table.CellLayoutMode != CellLayoutMode.UseColumns)
										{
											this.a.a = -1;
											this.a.a(false);
											break;
										}
										this.a.a = jnsn3.a.b + 1;
										if (this.a.a < this.bu())
										{
											this.a.a = -1;
											this.a.a(false);
											break;
										}
										break;
									}
									else
									{
										rect2 = new Rectangle(rect2.Right, rect2.Top, 0, rect2.Height);
										if (this.a.a.a.Table.CellLayoutMode != CellLayoutMode.UseColumns)
										{
											this.a.a = -1;
											this.a.a(false);
											break;
										}
										this.a.a = jnsn3.a.b;
										if (this.a.a < this.bu())
										{
											this.a.a = -1;
											this.a.a(false);
											break;
										}
										if (this.bu() == 0)
										{
											break;
										}
										Rectangle empty2 = Rectangle.Empty;
										empty2.X = jnsm.a(this.bu());
										if (this.a(empty2, false).X > rect2.X)
										{
											this.a.a = -1;
											this.a.a(false);
											break;
										}
										break;
									}
								}
							}
							else if (this.a.a.a == LayoutItemType.ColumnSetHeader && jnsn3.a == LayoutItemType.ColumnSetHeader && rect2.Contains(point))
							{
								if (jnsn3 == this.a.a)
								{
									this.a.a = -1;
									break;
								}
								if (this.RightToLeft != RightToLeft.Yes)
								{
									if (point.X - rect2.X > rect2.Right - point.X)
									{
										rect2 = new Rectangle(rect2.Right, rect2.Top, 0, rect2.Height);
										this.a.a = jnsn3.a.Position + 1;
										break;
									}
									rect2 = new Rectangle(rect2.Left, rect2.Top, 0, rect2.Height);
									this.a.a = jnsn3.a.Position;
									break;
								}
								else
								{
									if (rect2.Right - point.X > point.X - rect2.X)
									{
										rect2 = new Rectangle(rect2.Left, rect2.Top, 0, rect2.Height);
										this.a.a = jnsn3.a.Position + 1;
										break;
									}
									rect2 = new Rectangle(rect2.Right, rect2.Top, 0, rect2.Height);
									this.a.a = jnsn3.a.Position;
									break;
								}
							}
						}
						if (this.a.a == -1)
						{
							if (this.a.a.a.CellLayoutMode == CellLayoutMode.UseColumns && this.a.a.Table.Columns.a() == null)
							{
								this.a.a = 0;
								rect2 = this.a.a.a();
								rect2.Height = this.a.a.a.Height;
							}
							else if (this.a.a.a.CellLayoutMode == CellLayoutMode.UseColumnSets)
							{
								int num4 = 0;
								foreach (object obj4 in this.a.a.a.ColumnSets)
								{
									GridEXColumnSet gridEXColumnSet = (GridEXColumnSet)obj4;
									if (gridEXColumnSet.Visible)
									{
										num4++;
									}
								}
								if (num4 == 0)
								{
									this.a.a = 0;
									rect2 = this.a.a.a();
									rect2.Height = this.a.a.a.Height;
								}
							}
						}
						if (this.a.a == -1)
						{
							this.a.EraseArrows();
							return;
						}
						Rectangle rectangle2 = this.a(this.a.a.a(), this.a.a.e);
						if ((rect2.X != rectangle2.X && rect2.X != rectangle2.Right) || rect2.Y != rectangle2.Y)
						{
							if (rect2.X < 0)
							{
								rect2.X = 0;
							}
							if (rect2.X > base.ClientRectangle.Right)
							{
								rect2.X = base.ClientRectangle.Right;
							}
							rect2.Location = base.PointToScreen(rect2.Location);
							this.a.DrawArrows(rect2);
							return;
						}
						this.a.EraseArrows();
						return;
					}
					break;
				default:
					this.a.a(false);
					return;
				}
			}
			else
			{
				this.a.a(false);
			}
		}

		// Token: 0x06000144 RID: 324 RVA: 0x00015370 File Offset: 0x00013570
		public GridEXColumn ColumnFromPoint()
		{
			Point point = base.PointToClient(Cursor.Position);
			return this.ColumnFromPoint(point.X, point.Y);
		}

		// Token: 0x06000145 RID: 325 RVA: 0x000153A0 File Offset: 0x000135A0
		public GridEXColumn ColumnFromPoint(int x, int y)
		{
			JNSN jnsn = this.e(x, y);
			LayoutItemType layoutItemType = jnsn.a;
			if (layoutItemType <= LayoutItemType.GroupTotalCell)
			{
				if (layoutItemType != LayoutItemType.Cell)
				{
					switch (layoutItemType)
					{
					case LayoutItemType.ColumnHeader:
					case LayoutItemType.TotalRowCell:
					case LayoutItemType.GroupTotalCell:
						break;
					case LayoutItemType.GroupHeaderRow:
						goto IL_79;
					default:
						goto IL_79;
					}
				}
			}
			else
			{
				switch (layoutItemType)
				{
				case LayoutItemType.CardHeader:
				case LayoutItemType.CardCell:
					break;
				default:
					switch (layoutItemType)
					{
					case LayoutItemType.FilterRowCell:
					case LayoutItemType.CellColumnButton:
					case LayoutItemType.CellDropDownButton:
					case LayoutItemType.CellUpButton:
					case LayoutItemType.CellDownButton:
						break;
					case LayoutItemType.TableHeader:
					case LayoutItemType.GroupByBoxTableHeader:
					case LayoutItemType.CardSelector:
					case LayoutItemType.GroupByBoxBackground:
						goto IL_79;
					default:
						goto IL_79;
					}
					break;
				}
			}
			return jnsn.a;
			IL_79:
			return null;
		}

		// Token: 0x06000146 RID: 326 RVA: 0x00015427 File Offset: 0x00013627
		protected override void OnVisibleChanged(EventArgs e)
		{
			base.OnVisibleChanged(e);
			this.aa();
		}

		// Token: 0x06000147 RID: 327 RVA: 0x00015436 File Offset: 0x00013636
		protected override void OnParentVisibleChanged(EventArgs e)
		{
			base.OnParentVisibleChanged(e);
			this.aa();
		}

		// Token: 0x06000148 RID: 328 RVA: 0x00015445 File Offset: 0x00013645
		private void aa()
		{
			if (this.a != null)
			{
				this.a.Visible = base.Visible;
			}
			this.c(null);
			base.Invalidate();
			this.CurrentCellDroppedDown = false;
		}

		// Token: 0x06000149 RID: 329 RVA: 0x00015474 File Offset: 0x00013674
		public GridEXColumnSet ColumnSetFromPoint()
		{
			Point point = base.PointToClient(Cursor.Position);
			return this.ColumnSetFromPoint(point.X, point.Y);
		}

		// Token: 0x0600014A RID: 330 RVA: 0x000154A4 File Offset: 0x000136A4
		public GridEXColumnSet ColumnSetFromPoint(int x, int y)
		{
			JNSN jnsn = this.e(x, y);
			LayoutItemType layoutItemType = jnsn.a;
			if (layoutItemType == LayoutItemType.ColumnSetHeader)
			{
				return jnsn.a;
			}
			return null;
		}

		// Token: 0x0600014B RID: 331 RVA: 0x000154D0 File Offset: 0x000136D0
		public GridEXGroup GroupByBoxHeaderFromPoint(int x, int y)
		{
			JNSN jnsn = this.e(x, y);
			if (jnsn.a == LayoutItemType.GroupByBoxHeader)
			{
				return jnsn.a;
			}
			return null;
		}

		// Token: 0x0600014C RID: 332 RVA: 0x000154F8 File Offset: 0x000136F8
		public int RowPositionFromPoint()
		{
			Point point = base.PointToClient(Cursor.Position);
			return this.RowPositionFromPoint(point.X, point.Y);
		}

		// Token: 0x0600014D RID: 333 RVA: 0x00015528 File Offset: 0x00013728
		public int RowPositionFromPoint(int x, int y)
		{
			if (this.a == View.TableView)
			{
				JNSM jnsm = this.a(new Point(x, y));
				if (jnsm != null)
				{
					switch (jnsm.a)
					{
					case LayoutRowType.ColumnHeader:
						return -3;
					case LayoutRowType.DataRow:
					case LayoutRowType.NewRow:
					case LayoutRowType.GroupHeaderRow:
					case LayoutRowType.GroupTotalRow:
					case LayoutRowType.TotalRow:
						return jnsm.e;
					default:
						return -3;
					}
				}
			}
			else
			{
				JNSBX jnsbx = this.b(new Point(x, y));
				if (jnsbx != null)
				{
					return jnsbx.a();
				}
			}
			return -3;
		}

		// Token: 0x0600014E RID: 334 RVA: 0x000155A0 File Offset: 0x000137A0
		public GridArea HitTest()
		{
			Point point = base.PointToClient(Control.MousePosition);
			return this.HitTest(point.X, point.Y);
		}

		// Token: 0x0600014F RID: 335 RVA: 0x000155D0 File Offset: 0x000137D0
		public GridArea HitTest(int x, int y)
		{
			if (!base.ClientRectangle.Contains(x, y))
			{
				return GridArea.None;
			}
			JNSN jnsn = this.e(x, y);
			if (jnsn != null && jnsn.a != LayoutItemType.EmptyItem)
			{
				if (this.a != View.TableView)
				{
					LayoutItemType layoutItemType = jnsn.a;
					switch (layoutItemType)
					{
					case LayoutItemType.CardCaption:
						return GridArea.CardCaption;
					case LayoutItemType.CardHeader:
						return GridArea.CardColumnHeader;
					case LayoutItemType.CardCell:
						break;
					case LayoutItemType.CardExpandBox:
						return GridArea.ExpandBox;
					default:
						switch (layoutItemType)
						{
						case LayoutItemType.CellColumnButton:
							return GridArea.CellButton;
						case LayoutItemType.CellDropDownButton:
						case LayoutItemType.CellUpButton:
						case LayoutItemType.CellDownButton:
							break;
						default:
							return GridArea.BackGround;
						}
						break;
					}
					try
					{
						if (jnsn.a.GridEXRow.RowType == RowType.NewRecord)
						{
							return GridArea.NewRowCell;
						}
					}
					catch
					{
					}
					return GridArea.Cell;
				}
				switch (jnsn.a)
				{
				case LayoutItemType.Cell:
				case LayoutItemType.EmptyCell:
				case LayoutItemType.CellDropDownButton:
				case LayoutItemType.CellUpButton:
				case LayoutItemType.CellDownButton:
					try
					{
						if (jnsn.a.GridEXRow.RowType == RowType.NewRecord)
						{
							return GridArea.NewRowCell;
						}
					}
					catch
					{
					}
					return GridArea.Cell;
				case LayoutItemType.PreviewRow:
					return GridArea.PreviewRow;
				case LayoutItemType.GroupByBoxInfo:
					return GridArea.GroupByBoxInfoText;
				case LayoutItemType.GroupByBoxHeader:
					return GridArea.GroupByBoxHeader;
				case LayoutItemType.ColumnHeader:
				case LayoutItemType.EmptyHeader:
					return GridArea.ColumnHeader;
				case LayoutItemType.TotalRowCell:
					return GridArea.TotalRow;
				case LayoutItemType.GroupHeaderRow:
					return GridArea.GroupRow;
				case LayoutItemType.GroupTotalCell:
					return GridArea.GroupTotalRow;
				case LayoutItemType.RowHeader:
					return GridArea.RowHeader;
				case LayoutItemType.ExpandBox:
				case LayoutItemType.GroupExpandBox:
				case LayoutItemType.CardExpandBox:
				case LayoutItemType.SelfReferencingExpandBox:
					return GridArea.ExpandBox;
				case LayoutItemType.GroupIndent:
					return GridArea.GroupIndent;
				case LayoutItemType.GroupByBoxConnector:
					return GridArea.GroupByBox;
				case LayoutItemType.ColumnSetHeader:
					return GridArea.ColumnSetHeader;
				case LayoutItemType.EmptyItem:
					return GridArea.BackGround;
				case LayoutItemType.FilterRowCell:
					return GridArea.FilterRow;
				case LayoutItemType.TableHeader:
					return GridArea.TableHeader;
				case LayoutItemType.CellColumnButton:
					return GridArea.CellButton;
				case LayoutItemType.RowSelector:
					if (((JNSM)jnsn.a).a == LayoutRowType.GroupHeaderRow)
					{
						return GridArea.GroupRowCheckBox;
					}
					return GridArea.Cell;
				}
				if (((JNSM)jnsn.a).a == LayoutRowType.GroupByBox)
				{
					return GridArea.GroupByBox;
				}
				return GridArea.BackGround;
			}
			if (this.G().Contains(x, y))
			{
				return GridArea.GroupByBox;
			}
			return GridArea.BackGround;
		}

		// Token: 0x06000150 RID: 336 RVA: 0x000157E4 File Offset: 0x000139E4
		private new JNSN a(JNSK A_1, int A_2, int A_3)
		{
			if (A_1 != null)
			{
				foreach (object obj in A_1)
				{
					JNSM jnsm = (JNSM)obj;
					if (A_3 >= jnsm.a().Y && A_3 <= jnsm.a().Y + jnsm.a)
					{
						for (int i = 0; i < jnsm.a.Count; i++)
						{
							JNSN jnsn = (JNSN)jnsm.a[i];
							if (jnsn.f)
							{
								Rectangle rectangle = this.a(jnsn.a(), jnsn.e);
								if (jnsn.a == LayoutItemType.PreviewRow)
								{
									if (this.RightToLeft == RightToLeft.Yes)
									{
										if (rectangle.X > base.ClientRectangle.X)
										{
											rectangle.X = base.ClientRectangle.X;
										}
									}
									else if (rectangle.X < base.ClientRectangle.X)
									{
										rectangle.X = base.ClientRectangle.X;
									}
								}
								if (rectangle.Contains(A_2, A_3))
								{
									if (jnsn.a != null)
									{
										foreach (JNSN jnsn2 in jnsn.a)
										{
											if (jnsn2.f && this.a(jnsn2.a(), jnsn2.e).Contains(A_2, A_3))
											{
												return jnsn2;
											}
										}
									}
									return jnsn;
								}
							}
						}
					}
				}
			}
			return null;
		}

		// Token: 0x06000151 RID: 337 RVA: 0x000159AC File Offset: 0x00013BAC
		private JNSN e(int A_1, int A_2)
		{
			if (this.a == View.TableView)
			{
				JNSN jnsn = this.a(this.b, A_1, A_2);
				if (jnsn != null)
				{
					return jnsn;
				}
				jnsn = this.a(this.c, A_1, A_2);
				if (jnsn != null)
				{
					return jnsn;
				}
				jnsn = this.a(this.a, A_1, A_2);
				if (jnsn != null)
				{
					return jnsn;
				}
			}
			else if (this.a != null)
			{
				foreach (object obj in this.a)
				{
					JNSBX jnsbx = (JNSBX)obj;
					if (this.a(jnsbx.a(), false).Contains(A_1, A_2))
					{
						for (int i = jnsbx.a.Count - 1; i >= 0; i--)
						{
							JNSN jnsn2 = (JNSN)jnsbx.a[i];
							if (jnsn2.f && this.a(jnsn2.a(), jnsn2.e).Contains(A_1, A_2))
							{
								if (jnsn2.a != null)
								{
									foreach (JNSN jnsn3 in jnsn2.a)
									{
										if (jnsn3.f && this.a(jnsn3.a(), jnsn3.e).Contains(A_1, A_2))
										{
											return jnsn3;
										}
									}
								}
								return jnsn2;
							}
						}
					}
				}
			}
			return JNSN.a();
		}

		// Token: 0x06000152 RID: 338 RVA: 0x00015B38 File Offset: 0x00013D38
		private new JNSM a(Point A_1)
		{
			if (!base.ClientRectangle.Contains(A_1))
			{
				return null;
			}
			if (this.b != null)
			{
				foreach (object obj in this.b)
				{
					JNSM jnsm = (JNSM)obj;
					if (A_1.Y >= jnsm.a().Y && A_1.Y < jnsm.a().Y + jnsm.a)
					{
						return jnsm;
					}
				}
			}
			if (this.a != null)
			{
				foreach (object obj2 in this.a)
				{
					JNSM jnsm2 = (JNSM)obj2;
					if (A_1.Y >= jnsm2.a().Y && A_1.Y < jnsm2.a().Y + jnsm2.a)
					{
						return jnsm2;
					}
				}
			}
			return null;
		}

		// Token: 0x06000153 RID: 339 RVA: 0x00015C78 File Offset: 0x00013E78
		private new JNSBX b(Point A_1)
		{
			if (!base.ClientRectangle.Contains(A_1))
			{
				return null;
			}
			if (this.a != null)
			{
				foreach (object obj in this.a)
				{
					JNSBX jnsbx = (JNSBX)obj;
					if (jnsbx.a().Contains(A_1))
					{
						return jnsbx;
					}
				}
			}
			return null;
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00015D04 File Offset: 0x00013F04
		private void c(JNSN A_1)
		{
			if (this.g != A_1)
			{
				this.g = A_1;
				if (this.g == null || (this.g == this.a(this.b, this.a) && this.EditMode == EditMode.EditOn))
				{
					this.ab();
					return;
				}
				this.ac();
				string a_ = global::a.a("");
				Point point = Point.Empty;
				this.a.a(false);
				this.a.a(new Size(0, 0));
				LayoutItemType layoutItemType = A_1.a;
				switch (layoutItemType)
				{
				case LayoutItemType.Cell:
				case LayoutItemType.TotalRowCell:
				case LayoutItemType.GroupTotalCell:
					break;
				case LayoutItemType.PreviewRow:
				case LayoutItemType.GroupByBoxInfo:
				case LayoutItemType.GroupByBoxHeader:
				case LayoutItemType.GroupHeaderRow:
					goto IL_27D;
				case LayoutItemType.ColumnHeader:
					goto IL_243;
				case LayoutItemType.RowHeader:
					goto IL_25F;
				default:
					switch (layoutItemType)
					{
					case LayoutItemType.ColumnSetHeader:
						a_ = A_1.a.HeaderToolTip;
						goto IL_27D;
					case LayoutItemType.CardCaption:
						goto IL_25F;
					case LayoutItemType.CardHeader:
						goto IL_243;
					case LayoutItemType.CardCell:
						break;
					default:
						if (layoutItemType == LayoutItemType.CellColumnButton && A_1.a != null)
						{
							a_ = A_1.a.ButtonToolTipText;
							goto IL_27D;
						}
						goto IL_27D;
					}
					break;
				}
				if (A_1.a.GridEXRow.Cells[A_1.a].b().Length > 0)
				{
					a_ = A_1.a.GridEXRow.Cells[A_1.a].b();
					goto IL_27D;
				}
				if (A_1.a == null)
				{
					goto IL_27D;
				}
				switch (A_1.a.a())
				{
				case CellToolTip.UseCellToolTipText:
					a_ = A_1.a.GridEXRow.Cells[A_1.a].a();
					goto IL_27D;
				case CellToolTip.UseHeaderToolTip:
					a_ = A_1.a.HeaderToolTip;
					goto IL_27D;
				case CellToolTip.TruncatedText:
				{
					Size size = A_1.a().Size;
					if (A_1.a().Width <= size.Width && A_1.a().Height <= size.Height)
					{
						goto IL_27D;
					}
					point = this.a(A_1.a(), A_1.e).Location;
					point = base.PointToScreen(point);
					a_ = A_1.b();
					if (A_1.a.WordWrap)
					{
						this.a.a(true);
						this.a.a(new Size(size.Width, 0));
						goto IL_27D;
					}
					goto IL_27D;
				}
				default:
					goto IL_27D;
				}
				IL_243:
				a_ = A_1.a.HeaderToolTip;
				goto IL_27D;
				IL_25F:
				if (A_1.a.GridEXRow != null)
				{
					a_ = A_1.a.GridEXRow.b();
				}
				IL_27D:
				this.a.b = point;
				this.a.a(global::a.a(""));
				Rectangle rectangle = this.a(this.g.a(), this.g.e);
				rectangle.Location = base.PointToScreen(rectangle.Location);
				this.a.a = rectangle;
				this.a.a(this.GetColorScheme());
				this.a.a(a_);
			}
		}

		// Token: 0x06000155 RID: 341 RVA: 0x00016009 File Offset: 0x00014209
		private void ab()
		{
			if (this.a != null)
			{
				this.a.a(global::a.a(""));
			}
		}

		// Token: 0x06000156 RID: 342 RVA: 0x00016028 File Offset: 0x00014228
		private void ac()
		{
			if (this.a == null)
			{
				this.a = new JNSEG(this, base.UseCompatibleTextRendering);
			}
		}

		// Token: 0x06000157 RID: 343 RVA: 0x00016044 File Offset: 0x00014244
		private void d(JNSN A_1)
		{
			try
			{
				if (A_1 != this.h)
				{
					if (this.h != null)
					{
						this.h.c = false;
						this.e(this.h);
					}
					if (A_1 != null)
					{
						this.c(A_1);
						if (A_1.a(this.a.a()))
						{
							this.h = A_1;
							this.h.c = true;
							this.e(this.h);
						}
						else
						{
							this.h = null;
						}
					}
					else
					{
						this.c(null);
						this.h = null;
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000158 RID: 344 RVA: 0x000160E4 File Offset: 0x000142E4
		internal bool e(MouseEventArgs A_1)
		{
			if (!this.g)
			{
				base.OnMouseMove(A_1);
				return true;
			}
			if (A_1.Button != MouseButtons.None)
			{
				if (this.J() != null)
				{
					this.f(A_1);
				}
				if (this.l != -1)
				{
					int num = A_1.X;
					if (num < base.ClientRectangle.X || num > base.ClientRectangle.Right)
					{
						num = base.ClientRectangle.X + 1;
					}
					this.d(num, A_1.Y);
				}
				else if (!this.c.IsEmpty && !this.c.Contains(A_1.X, A_1.Y))
				{
					this.OnRowDrag(new RowDragEventArgs(this.a));
					this.c = Rectangle.Empty;
				}
			}
			else
			{
				this.b(null);
			}
			if (this.m)
			{
				this.Y();
				return true;
			}
			if (this.l)
			{
				this.X();
				return true;
			}
			if (this.n)
			{
				this.Z();
				return true;
			}
			if (this.j && !this.b.Contains(A_1.X, A_1.Y))
			{
				this.j = false;
				int num2 = this.o;
				if (num2 == 1)
				{
					this.U();
				}
				this.b = Rectangle.Empty;
				this.o = 0;
				return true;
			}
			if (A_1.Button == MouseButtons.None)
			{
				JNSN a_ = this.e(A_1.X, A_1.Y);
				this.d(a_);
			}
			base.OnMouseMove(A_1);
			return false;
		}

		// Token: 0x06000159 RID: 345 RVA: 0x00016263 File Offset: 0x00014463
		protected override void OnMouseMove(MouseEventArgs e)
		{
			this.e(e);
		}

		// Token: 0x0600015A RID: 346 RVA: 0x00016270 File Offset: 0x00014470
		private void f(MouseEventArgs A_1)
		{
			if (this.J().d())
			{
				if (this.a(this.J().a(), this.J().e).Contains(A_1.X, A_1.Y))
				{
					if (!this.a.d)
					{
						this.J().d = true;
						if ((this.a.a == LayoutItemType.CellDownButton || this.a.a == LayoutItemType.CellUpButton) && this.a != null)
						{
							this.a.g();
						}
						this.e(this.a);
						return;
					}
				}
				else if (this.a.d)
				{
					this.J().d = false;
					if ((this.a.a == LayoutItemType.CellDownButton || this.a.a == LayoutItemType.CellUpButton) && this.a != null)
					{
						this.a.f();
					}
					this.e(this.a);
				}
			}
		}

		// Token: 0x0600015B RID: 347 RVA: 0x00016370 File Offset: 0x00014570
		private bool f(int A_1, int A_2)
		{
			JNSN jnsn = this.e(A_1, A_2);
			LayoutItemType layoutItemType = jnsn.a;
			if (layoutItemType != LayoutItemType.Cell)
			{
				switch (layoutItemType)
				{
				case LayoutItemType.RowHeader:
				case LayoutItemType.GroupIndent:
				case LayoutItemType.Connector:
					return true;
				}
				return false;
			}
			return !this.p && 7 - (A_1 + this.b) > 0 && jnsn.a.GridEXRow != null;
		}

		// Token: 0x0600015C RID: 348 RVA: 0x000163D8 File Offset: 0x000145D8
		protected override void OnMouseLeave(EventArgs e)
		{
			base.OnMouseLeave(e);
			this.d(null);
		}

		// Token: 0x0600015D RID: 349 RVA: 0x000163E8 File Offset: 0x000145E8
		private JNSN g(int A_1, int A_2)
		{
			JNSN jnsn = this.e(A_1, A_2);
			if (jnsn != null && (jnsn.a == LayoutItemType.Cell || jnsn.a == LayoutItemType.CardCell) && jnsn.a != null && jnsn.a.ColumnType == ColumnType.Link)
			{
				return jnsn;
			}
			return null;
		}

		// Token: 0x0600015E RID: 350 RVA: 0x0001642C File Offset: 0x0001462C
		private JNSN h(int A_1, int A_2)
		{
			Point point = new Point(A_1, A_2);
			JNSM jnsm = this.a(point);
			if (jnsm != null && jnsm.a == LayoutRowType.ColumnHeader)
			{
				foreach (object obj in jnsm.a)
				{
					JNSN jnsn = (JNSN)obj;
					Rectangle rectangle = this.a(jnsn.a(), jnsn.e);
					if (jnsn.a == LayoutItemType.ColumnHeader || jnsn.a == LayoutItemType.ColumnSetHeader)
					{
						Rectangle rectangle2;
						if (this.RightToLeft == RightToLeft.No)
						{
							rectangle2 = new Rectangle(rectangle.Right - 3, rectangle.Top, 5, rectangle.Height);
						}
						else
						{
							rectangle2 = new Rectangle(rectangle.Left - 3, rectangle.Top, 5, rectangle.Height);
						}
						if (rectangle2.Contains(point))
						{
							if (jnsn.a == LayoutItemType.ColumnHeader)
							{
								bool allowSize = jnsn.a.AllowSize;
								if (allowSize)
								{
									return jnsn;
								}
								return null;
							}
							else if (jnsn.a == LayoutItemType.ColumnSetHeader)
							{
								bool allowSize = jnsn.a.AllowSize;
								if (allowSize)
								{
									return jnsn;
								}
								return null;
							}
						}
					}
				}
			}
			return null;
		}

		// Token: 0x0600015F RID: 351 RVA: 0x00016578 File Offset: 0x00014778
		private int i(int A_1, int A_2)
		{
			if (this.a != null)
			{
				for (int i = 0; i < this.a.Length; i++)
				{
					if (this.a(this.a[i], false).Contains(A_1, A_2))
					{
						return i;
					}
				}
			}
			return -1;
		}

		// Token: 0x06000160 RID: 352 RVA: 0x000165C8 File Offset: 0x000147C8
		private int j(int A_1, int A_2)
		{
			if (this.a == null)
			{
				return -1;
			}
			JNSN jnsn = this.e(A_1, A_2);
			if (jnsn.a == LayoutItemType.ExpandBox || jnsn.a == LayoutItemType.GroupExpandBox || jnsn.a == LayoutItemType.SelfReferencingExpandBox)
			{
				return jnsn.a.GridEXRow.Position;
			}
			return -1;
		}

		// Token: 0x06000161 RID: 353 RVA: 0x00016618 File Offset: 0x00014818
		private int k(int A_1, int A_2)
		{
			if (this.a == null)
			{
				return -1;
			}
			foreach (object obj in this.a)
			{
				JNSBX jnsbx = (JNSBX)obj;
				foreach (object obj2 in jnsbx.a)
				{
					JNSN jnsn = (JNSN)obj2;
					if (jnsn.a == LayoutItemType.CardExpandBox && this.a(jnsn.a(), jnsn.e).Contains(A_1, A_2))
					{
						return jnsbx.a();
					}
				}
			}
			return -1;
		}

		// Token: 0x06000162 RID: 354 RVA: 0x000166FC File Offset: 0x000148FC
		internal new void a(JanusRow A_1, bool A_2)
		{
			if (this.a == View.TableView)
			{
				if (A_1.Expanded != A_2)
				{
					this.e(A_1);
					return;
				}
			}
			else if (JNSEE.a(A_1).b() != A_2)
			{
				this.f(A_1);
			}
		}

		// Token: 0x06000163 RID: 355 RVA: 0x0001672C File Offset: 0x0001492C
		internal void e(JanusRow A_1)
		{
			GridEXTable gridEXTable = (GridEXTable)A_1.Table;
			if (gridEXTable.o() || A_1 is JanusDataRow)
			{
				A_1.Expanded = !A_1.Expanded;
				this.n();
			}
		}

		// Token: 0x06000164 RID: 356 RVA: 0x0001676C File Offset: 0x0001496C
		internal void f(JanusRow A_1)
		{
			if (this.H)
			{
				if (!this.aC())
				{
					return;
				}
				JNSBV jnsbv = JNSEE.a(A_1);
				if (jnsbv.b())
				{
					if (!this.k(A_1))
					{
						return;
					}
				}
				else if (!this.j(A_1))
				{
					return;
				}
				jnsbv.b(!jnsbv.b());
				this.n();
				GridEXRow row = this.g(A_1);
				if (jnsbv.b())
				{
					this.OnRowExpanded(new RowActionEventArgs(row));
					return;
				}
				this.OnRowCollapsed(new RowActionEventArgs(row));
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000165 RID: 357 RVA: 0x000167EB File Offset: 0x000149EB
		// (set) Token: 0x06000166 RID: 358 RVA: 0x000167F9 File Offset: 0x000149F9
		[Browsable(false)]
		[Obsolete("'GroupByBoxInfoText' will be removed in future versions. Use GridEX.BuiltInTexts(GridEXBuiltInText.GroupByBoxInfo) instead.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string GroupByBoxInfoText
		{
			get
			{
				return this.BuiltInTexts[GridEXBuiltInText.GroupByBoxInfo];
			}
			set
			{
				this.BuiltInTexts[GridEXBuiltInText.GroupByBoxInfo] = value;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000167 RID: 359 RVA: 0x00016808 File Offset: 0x00014A08
		// (set) Token: 0x06000168 RID: 360 RVA: 0x00016810 File Offset: 0x00014A10
		[DefaultValue(true)]
		[Category("Table View")]
		[Description("Determines whether the 'Group By Box' should be drawn.")]
		public bool GroupByBoxVisible
		{
			get
			{
				return this.q;
			}
			set
			{
				if (value != this.q)
				{
					this.q = value;
					this.n();
				}
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000169 RID: 361 RVA: 0x00016828 File Offset: 0x00014A28
		// (set) Token: 0x0600016A RID: 362 RVA: 0x00016830 File Offset: 0x00014A30
		[DefaultValue(18)]
		[Category("Table View")]
		[Description("The distance, in pixels, to indent each of the child tables.")]
		public int Indent
		{
			get
			{
				return this.p;
			}
			set
			{
				if (value < 9)
				{
					throw new ArgumentOutOfRangeException(global::a.a("ᒲᓗᓍᓎᓗᓝᒉᓙᓛᓘᓙᓎᓛᓝᓢᒉᓖᓞᓜᓝᒉᓋᓎᒉᓐᓛᓎᓊᓝᓎᓛᒉᓝᓑᓊᓗᒉᓘᓛᒉᓎᓚᓞᓊᓕᒉᓝᓘᒉᒢᒗ"));
				}
				if (value != this.p)
				{
					this.p = value;
					this.n();
				}
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600016B RID: 363 RVA: 0x0001685D File Offset: 0x00014A5D
		// (set) Token: 0x0600016C RID: 364 RVA: 0x00016865 File Offset: 0x00014A65
		[Description("The distance, in pixels, to indent group levels.")]
		[DefaultValue(16)]
		[Category("Table View")]
		public int GroupIndent
		{
			get
			{
				return this.q;
			}
			set
			{
				if (value < 9)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (value != this.q)
				{
					this.q = value;
					this.n();
				}
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x0600016D RID: 365 RVA: 0x00016888 File Offset: 0x00014A88
		// (set) Token: 0x0600016E RID: 366 RVA: 0x00016890 File Offset: 0x00014A90
		[Description("Determines how the user can select rows in the control.")]
		[Category("Behavior")]
		[DefaultValue(SelectionMode.SingleSelection)]
		public SelectionMode SelectionMode
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value != this.a)
				{
					this.a = value;
				}
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600016F RID: 367 RVA: 0x000168A2 File Offset: 0x00014AA2
		// (set) Token: 0x06000170 RID: 368 RVA: 0x000168AA File Offset: 0x00014AAA
		[Category("Behavior")]
		[Description("Determines how the selected cell is highlighted.")]
		[DefaultValue(CellSelectionMode.EntireRow)]
		public CellSelectionMode CellSelectionMode
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
				this.n();
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000171 RID: 369 RVA: 0x000168B9 File Offset: 0x00014AB9
		// (set) Token: 0x06000172 RID: 370 RVA: 0x000168C1 File Offset: 0x00014AC1
		[Category("Appearance")]
		[DefaultValue(true)]
		[Description("Indicates whether tree lines should be drawn in hierarchical mode.")]
		public bool TreeLines
		{
			get
			{
				return this.r;
			}
			set
			{
				if (value != this.r)
				{
					this.r = value;
					this.n();
				}
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000173 RID: 371 RVA: 0x000168D9 File Offset: 0x00014AD9
		// (set) Token: 0x06000174 RID: 372 RVA: 0x000168E1 File Offset: 0x00014AE1
		[Description("The color of tree lines in hierarchical mode.")]
		[Category("Appearance")]
		public Color TreeLineColor
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value != this.a)
				{
					this.a = value;
					this.n();
				}
			}
		}

		// Token: 0x06000175 RID: 373 RVA: 0x000168FE File Offset: 0x00014AFE
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetTreeLineColor()
		{
			this.TreeLineColor = SystemColors.ControlDark;
		}

		// Token: 0x06000176 RID: 374 RVA: 0x0001690B File Offset: 0x00014B0B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeTreeLineColor()
		{
			return !this.a.Equals(SystemColors.ControlDark);
		}

		// Token: 0x06000177 RID: 375 RVA: 0x0001692B File Offset: 0x00014B2B
		private Pen ad()
		{
			if (this.a == null)
			{
				this.a = new Pen(this.a);
			}
			return this.a;
		}

		// Token: 0x06000178 RID: 376 RVA: 0x0001694C File Offset: 0x00014B4C
		private Pen ae()
		{
			if (this.b == null)
			{
				this.b = JNSDI.a(this.a, Color.Empty);
			}
			return this.b;
		}

		// Token: 0x06000179 RID: 377 RVA: 0x00016974 File Offset: 0x00014B74
		private void af()
		{
			if (this.a != null)
			{
				this.a.a();
				this.a = null;
			}
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
			if (this.b != null)
			{
				this.b.Dispose();
				this.b = null;
			}
			if (this.RootTable != null)
			{
				this.RootTable.f();
			}
			this.a = null;
			this.a.b();
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x0600017A RID: 378 RVA: 0x000169F4 File Offset: 0x00014BF4
		// (set) Token: 0x0600017B RID: 379 RVA: 0x000169FC File Offset: 0x00014BFC
		[Category("Behavior")]
		[DefaultValue(false)]
		[Description("Indicates whether the control should display hierarchical tables.")]
		public bool Hierarchical
		{
			get
			{
				return this.s;
			}
			set
			{
				if (value != this.s)
				{
					this.s = value;
					this.CollapseRecords();
					if (this.a != null)
					{
						this.ShowFieldChooser();
					}
					this.aO();
				}
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x0600017C RID: 380 RVA: 0x00016A29 File Offset: 0x00014C29
		// (set) Token: 0x0600017D RID: 381 RVA: 0x00016A31 File Offset: 0x00014C31
		[Obsolete("ExternalImageList is no longer supported. Use ImageList property instead.")]
		[Category("Appearance")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[DefaultValue(null)]
		[Description("The ImageList that contains the images used in the control.")]
		public ImageList ExternalImageList
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value != this.a)
				{
					this.a = value;
					this.n();
				}
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600017E RID: 382 RVA: 0x00016A49 File Offset: 0x00014C49
		// (set) Token: 0x0600017F RID: 383 RVA: 0x00016A51 File Offset: 0x00014C51
		[DefaultValue(null)]
		[Category("Appearance")]
		[Description("The ImageList that contains the images used in the control.")]
		public ImageList ImageList
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value != this.a)
				{
					this.a = value;
					this.n();
				}
			}
		}

		// Token: 0x06000180 RID: 384 RVA: 0x00016A69 File Offset: 0x00014C69
		protected override ImageList GetControlImageList()
		{
			return this.ag();
		}

		// Token: 0x06000181 RID: 385 RVA: 0x00016A74 File Offset: 0x00014C74
		internal ImageList ag()
		{
			if (this is GridEXDropDown)
			{
				GridEXDropDown gridEXDropDown = (GridEXDropDown)this;
				if (gridEXDropDown.a != null)
				{
					return gridEXDropDown.a.GridEX.ag();
				}
			}
			if (this.a == ImageSource.InternalImageList)
			{
				return this.bh();
			}
			return this.a;
		}

		// Token: 0x06000182 RID: 386 RVA: 0x00016AC0 File Offset: 0x00014CC0
		private Image i(int A_1)
		{
			if (A_1 != -1)
			{
				ImageList imageList = this.ag();
				if (imageList != null && A_1 >= 0 && A_1 < imageList.Images.Count)
				{
					return imageList.Images[A_1];
				}
			}
			return null;
		}

		// Token: 0x06000183 RID: 387 RVA: 0x00016AFC File Offset: 0x00014CFC
		private new Image a(string A_1)
		{
			if (A_1.Length > 0)
			{
				ImageList imageList = this.ag();
				if (imageList != null && imageList.Images.ContainsKey(A_1))
				{
					return imageList.Images[A_1];
				}
			}
			return null;
		}

		// Token: 0x06000184 RID: 388 RVA: 0x00016B38 File Offset: 0x00014D38
		internal Size ah()
		{
			if (this.a == ImageSource.InternalImageList)
			{
				return this.bh().ImageSize;
			}
			if (this.a != null)
			{
				return this.a.ImageSize;
			}
			return new Size(0, 0);
		}

		// Token: 0x06000185 RID: 389 RVA: 0x00016B69 File Offset: 0x00014D69
		internal void k(GridEXTable A_1)
		{
			this.l(false);
			this.n();
		}

		// Token: 0x06000186 RID: 390 RVA: 0x00016B78 File Offset: 0x00014D78
		internal void ai()
		{
			this.a.RowManager.Refresh();
			foreach (object obj in this.a)
			{
				GridEXRow gridEXRow = (GridEXRow)obj;
				if (gridEXRow.RowType == RowType.GroupFooter || gridEXRow.RowType == RowType.TotalRow)
				{
					gridEXRow.c = true;
				}
			}
			this.a.d();
			if (this.b != null && (this.b.RowType == RowType.GroupFooter || this.b.RowType == RowType.TotalRow))
			{
				int row = this.Row;
				this.c(null);
				this.c(this.GetRow(row));
			}
			this.n();
		}

		// Token: 0x06000187 RID: 391 RVA: 0x00016C44 File Offset: 0x00014E44
		public GridEXRow GetRow()
		{
			GridEXRow result;
			try
			{
				if (this.Row != -3)
				{
					result = this.GetRow(this.Row);
				}
				else
				{
					result = null;
				}
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000188 RID: 392 RVA: 0x00016C84 File Offset: 0x00014E84
		public GridEXRow GetRow(int rowPosition)
		{
			JanusRow a_ = this.a.a(rowPosition);
			return this.g(a_);
		}

		// Token: 0x06000189 RID: 393 RVA: 0x00016CA8 File Offset: 0x00014EA8
		private GridEXRow j(int A_1)
		{
			if (A_1 < 0)
			{
				if (A_1 == -2 && this.a != FilterMode.None)
				{
					return this.aj();
				}
				if (A_1 == -1 && this.al())
				{
					return this.g(this.a.a());
				}
				return null;
			}
			else
			{
				if (this.aP().IsIndexSuspend)
				{
					return null;
				}
				if (A_1 == this.aw())
				{
					return this.g(this.a.a());
				}
				if (A_1 <= this.RowCount - 1)
				{
					return this.g(this.aP()[A_1]);
				}
				return null;
			}
		}

		// Token: 0x0600018A RID: 394 RVA: 0x00016D38 File Offset: 0x00014F38
		public GridEXRow GetRow(object dataRow)
		{
			JanusRow janusRow = this.a.FindDataRow(dataRow);
			if (janusRow == null)
			{
				return null;
			}
			return this.g(janusRow);
		}

		// Token: 0x0600018B RID: 395 RVA: 0x00016D60 File Offset: 0x00014F60
		public GridEXRow[] GetRows()
		{
			if (this.a != null && this.a.RootRow != null)
			{
				JanusRowCollection rows = this.a.RootRow.Rows;
				List<GridEXRow> list = new List<GridEXRow>();
				for (int i = 0; i < rows.Count; i++)
				{
					if (rows[i].IsRowVisible())
					{
						list.Add(this.g(rows[i]));
					}
				}
				return list.ToArray();
			}
			return new GridEXRow[0];
		}

		// Token: 0x0600018C RID: 396 RVA: 0x00016DD8 File Offset: 0x00014FD8
		public GridEXRow[] GetDataRows()
		{
			if (this.a != null && this.a.RootRow != null)
			{
				JanusRow[] dataRows = this.a.RootRow.GetDataRows(this.RootTable);
				GridEXRow[] array = new GridEXRow[dataRows.Length];
				for (int i = 0; i < dataRows.Length; i++)
				{
					array[i] = this.g(dataRows[i]);
				}
				return array;
			}
			return new GridEXRow[0];
		}

		// Token: 0x0600018D RID: 397 RVA: 0x00016E3C File Offset: 0x0001503C
		public GridEXRow GetTotalRow()
		{
			JanusTableRow rootRow = this.a.RootRow;
			if (rootRow != null)
			{
				JanusRow totalRow = rootRow.TotalRow;
				if (totalRow != null)
				{
					return this.g(totalRow);
				}
			}
			return null;
		}

		// Token: 0x0600018E RID: 398 RVA: 0x00016E6B File Offset: 0x0001506B
		internal new GridEXRow b(JanusRow A_1, bool A_2)
		{
			if (A_2)
			{
				this.a(A_1);
			}
			return this.g(A_1);
		}

		// Token: 0x0600018F RID: 399 RVA: 0x00016E80 File Offset: 0x00015080
		internal new void b(GridEXRow A_1)
		{
			GridEXRow gridEXRow = this.a.a(A_1.a());
			if (gridEXRow == A_1)
			{
				A_1.c = true;
				this.a.d();
				this.n();
			}
		}

		// Token: 0x06000190 RID: 400 RVA: 0x00016EBC File Offset: 0x000150BC
		internal GridEXRow c(JanusRow A_1, bool A_2)
		{
			if (A_1 == null)
			{
				return null;
			}
			GridEXRow gridEXRow = new GridEXRow(A_1, this);
			if (!(A_1 is JanusNewDataRow))
			{
				this.OnLoadingRow(new RowLoadEventArgs(gridEXRow));
			}
			if (A_2)
			{
				this.a(gridEXRow, false);
			}
			return gridEXRow;
		}

		// Token: 0x06000191 RID: 401 RVA: 0x00016EF8 File Offset: 0x000150F8
		internal GridEXRow g(JanusRow A_1)
		{
			if (this.b != null && A_1 == this.b.a())
			{
				if (this.i)
				{
					int position = this.b.Position;
					this.c(null);
					this.c(this.GetRow(position));
					this.i = false;
				}
				return this.b;
			}
			if (A_1 == null)
			{
				return null;
			}
			GridEXRow gridEXRow = this.a.a(A_1);
			if (gridEXRow == null)
			{
				if (A_1 is JNSCB)
				{
					gridEXRow = this.aj();
				}
				else if (this.b != null && A_1 == this.b.a())
				{
					gridEXRow = this.b;
				}
				else
				{
					gridEXRow = new GridEXRow(A_1, this);
					this.a.a(gridEXRow);
					if (!(A_1 is JanusNewDataRow))
					{
						this.OnLoadingRow(new RowLoadEventArgs(gridEXRow));
					}
					this.a(gridEXRow, false);
				}
			}
			return gridEXRow;
		}

		// Token: 0x06000192 RID: 402 RVA: 0x00016FC8 File Offset: 0x000151C8
		internal GridEXRow aj()
		{
			if (this.a == null && this.FilterMode != FilterMode.None && this.a.a() != null && this.a.a().Table != null)
			{
				this.a = new GridEXRow(this.a.a(), this);
			}
			return this.a;
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000193 RID: 403 RVA: 0x00017021 File Offset: 0x00015221
		[Browsable(false)]
		public GridEXRow FilterRow
		{
			get
			{
				return this.aj();
			}
		}

		// Token: 0x06000194 RID: 404 RVA: 0x00017029 File Offset: 0x00015229
		private int ak()
		{
			if (base.k().d() <= 0)
			{
				return 1;
			}
			return base.k().d();
		}

		// Token: 0x06000195 RID: 405 RVA: 0x00017048 File Offset: 0x00015248
		[UIPermission(SecurityAction.Assert, Window = UIPermissionWindow.AllWindows)]
		protected override bool IsInputKey(Keys keyData)
		{
			switch (keyData)
			{
			case Keys.End:
			case Keys.Home:
			case Keys.Left:
			case Keys.Up:
			case Keys.Right:
			case Keys.Down:
				return true;
			default:
				if (keyData == Keys.F2)
				{
					return (this.a != null && this.b != null && this.a.EditType != EditType.NoEdit) || base.IsInputKey(keyData);
				}
				return base.IsInputKey(keyData);
			}
		}

		// Token: 0x06000196 RID: 406 RVA: 0x000170B0 File Offset: 0x000152B0
		protected override void OnKeyDown(KeyEventArgs e)
		{
			base.OnKeyDown(e);
			if (this.w)
			{
				return;
			}
			if (!e.Handled)
			{
				Keys keys = e.KeyCode;
				if (this.RightToLeft == RightToLeft.Yes)
				{
					if (this.a == View.TableView)
					{
						if (keys == Keys.Left)
						{
							keys = Keys.Right;
						}
						else if (keys == Keys.Right)
						{
							keys = Keys.Left;
						}
					}
					else if (keys == Keys.Left)
					{
						keys = Keys.Down;
					}
					else if (keys == Keys.Right)
					{
						keys = Keys.Up;
					}
				}
				if (e.KeyCode == Keys.Down && e.Alt)
				{
					this.a(false, '\0', false);
					if (this.a != null)
					{
						this.a.h();
					}
					return;
				}
				Keys keys2 = keys;
				switch (keys2)
				{
				case Keys.Space:
					this.ax();
					if (this.a != null || this.b == null || this.b.Table == null || (this.b.RowType != RowType.Record && this.b.RowType != RowType.NewRecord))
					{
						goto IL_6FD;
					}
					using (IEnumerator enumerator = this.b.Table.Columns.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							object obj = enumerator.Current;
							GridEXColumn gridEXColumn = (GridEXColumn)obj;
							if (gridEXColumn.ActAsSelector && gridEXColumn.Visible)
							{
								this.g(!this.b.IsChecked);
								this.OnCellValueChanged(new ColumnActionEventArgs(gridEXColumn));
							}
						}
						goto IL_6FD;
					}
					break;
				case Keys.Prior:
					if (e.Shift)
					{
						if (this.SelectionMode == SelectionMode.MultipleSelection)
						{
							if (this.v(this.aq()))
							{
								this.a(this.Row, this.k, false);
								base.Update();
								goto IL_6FD;
							}
							goto IL_6FD;
						}
						else
						{
							if (this.SelectionMode != SelectionMode.MultipleSelectionSameTable)
							{
								goto IL_6FD;
							}
							JanusRow janusRow = this.b(this.aq() + 1, this.CurrentTable);
							if (janusRow == null)
							{
								janusRow = this.a(0, this.CurrentTable);
							}
							if (janusRow != null && this.v(janusRow.RowManagerPosition))
							{
								this.a(this.Row, this.k, true);
								base.Update();
								goto IL_6FD;
							}
							goto IL_6FD;
						}
					}
					else if (e.Control)
					{
						if (this.SelectionMode == SelectionMode.MultipleSelection)
						{
							if (this.v(this.aq()))
							{
								base.Update();
								goto IL_6FD;
							}
							goto IL_6FD;
						}
						else
						{
							if (this.a != SelectionMode.MultipleSelectionSameTable)
							{
								goto IL_6FD;
							}
							JanusRow janusRow2 = this.b(this.aq() + 1, this.CurrentTable);
							if (janusRow2 == null)
							{
								janusRow2 = this.a(0, this.CurrentTable);
							}
							if (janusRow2 != null && this.v(janusRow2.RowManagerPosition))
							{
								base.Update();
								goto IL_6FD;
							}
							goto IL_6FD;
						}
					}
					else
					{
						this.t = true;
						if (this.v(this.aq()))
						{
							this.ax();
							this.t = false;
							this.EnsureVisible();
							base.Update();
							goto IL_6FD;
						}
						this.t = false;
						goto IL_6FD;
					}
					break;
				case Keys.Next:
					if (e.Shift)
					{
						if (this.SelectionMode == SelectionMode.MultipleSelection)
						{
							if (this.v(this.ap()))
							{
								this.a(this.Row, this.k, false);
								base.Update();
								goto IL_6FD;
							}
							goto IL_6FD;
						}
						else
						{
							if (this.SelectionMode != SelectionMode.MultipleSelectionSameTable)
							{
								goto IL_6FD;
							}
							JanusRow janusRow3 = this.a(this.ap() - 1, this.CurrentTable);
							if (janusRow3 != null && this.v(janusRow3.RowManagerPosition))
							{
								this.a(this.Row, this.k, true);
								base.Update();
								goto IL_6FD;
							}
							goto IL_6FD;
						}
					}
					else if (e.Control)
					{
						if (this.SelectionMode == SelectionMode.MultipleSelection)
						{
							if (this.v(this.ap()))
							{
								base.Update();
								goto IL_6FD;
							}
							goto IL_6FD;
						}
						else
						{
							if (this.a != SelectionMode.MultipleSelectionSameTable)
							{
								goto IL_6FD;
							}
							JanusRow janusRow4 = this.a(this.ap() - 1, this.CurrentTable);
							if (janusRow4 != null && this.v(janusRow4.RowManagerPosition))
							{
								base.Update();
								goto IL_6FD;
							}
							goto IL_6FD;
						}
					}
					else
					{
						this.t = true;
						if (this.v(this.ap()))
						{
							this.ax();
							this.t = false;
							this.EnsureVisible();
							base.Update();
							goto IL_6FD;
						}
						this.t = false;
						goto IL_6FD;
					}
					break;
				case Keys.End:
					this.k(this.Row);
					goto IL_6FD;
				case Keys.Home:
					this.d(0);
					this.Col = 0;
					goto IL_6FD;
				case Keys.Left:
					if (this.a != View.TableView)
					{
						this.ar();
						goto IL_6FD;
					}
					if (this.b == null)
					{
						goto IL_6FD;
					}
					if (this.b.RowType == RowType.GroupHeader)
					{
						if (this.b.Expanded)
						{
							this.d(0);
							this.e(this.b.a());
							goto IL_6FD;
						}
						if (this.s(this.Row - 1))
						{
							this.Row--;
							goto IL_6FD;
						}
						goto IL_6FD;
					}
					else
					{
						if (!JNSEE.e(this.b.a()) || !this.b.Expanded)
						{
							this.ar();
							goto IL_6FD;
						}
						GridEXColumn gridEXColumn2 = GridEX.e(this.b);
						if (this.CurrentColumn == null || gridEXColumn2 == null || this.a == gridEXColumn2)
						{
							this.b.Expanded = false;
							goto IL_6FD;
						}
						this.ar();
						goto IL_6FD;
					}
					break;
				case Keys.Up:
					this.an();
					goto IL_6FD;
				case Keys.Right:
					if (this.a != View.TableView)
					{
						this.ao();
						goto IL_6FD;
					}
					if (this.b != null)
					{
						if (this.b.RowType == RowType.GroupHeader)
						{
							if (!this.b.Expanded)
							{
								this.d(0);
								this.e(this.b.a());
								goto IL_6FD;
							}
							this.Row++;
							goto IL_6FD;
						}
						else
						{
							if (!JNSEE.e(this.b.a()) || this.b.Expanded)
							{
								this.ao();
								goto IL_6FD;
							}
							GridEXColumn gridEXColumn3 = this.d(this.b);
							if (gridEXColumn3 == null || this.a == gridEXColumn3)
							{
								this.b.Expanded = true;
								goto IL_6FD;
							}
							this.ao();
							goto IL_6FD;
						}
					}
					else
					{
						if (this.l(0, 0))
						{
							this.ax();
							goto IL_6FD;
						}
						goto IL_6FD;
					}
					break;
				case Keys.Down:
					this.am();
					goto IL_6FD;
				case Keys.Select:
				case Keys.Print:
				case Keys.Execute:
				case Keys.Snapshot:
				case Keys.Insert:
					break;
				case Keys.Delete:
					if (this.CurrentRow != null && this.CurrentRow.RowType == RowType.FilterRow && this.CurrentColumn != null)
					{
						this.SetValue(this.CurrentColumn, null);
						this.UpdateData();
						e.Handled = true;
						return;
					}
					this.Delete();
					goto IL_6FD;
				default:
					switch (keys2)
					{
					case Keys.F2:
						this.a(false, '\0', false);
						goto IL_6FD;
					case Keys.F3:
						break;
					case Keys.F4:
						if (e.KeyCode != e.KeyData)
						{
							return;
						}
						this.EnsureVisible();
						this.a(false, '\0', false);
						base.Update();
						if (this.a != null)
						{
							this.a.h();
							goto IL_6FD;
						}
						goto IL_6FD;
					default:
						return;
					}
					break;
				}
				return;
				IL_6FD:
				e.Handled = true;
			}
		}

		// Token: 0x06000197 RID: 407 RVA: 0x000177D4 File Offset: 0x000159D4
		private bool al()
		{
			return this.RootTable.i() && this.RootTable.a() == NewRowPosition.TopRow;
		}

		// Token: 0x06000198 RID: 408 RVA: 0x000177F4 File Offset: 0x000159F4
		private new JanusRow a(int A_1, GridEXTable A_2)
		{
			if (A_1 < 0)
			{
				if (this.al())
				{
					A_1 = -1;
				}
				else
				{
					A_1 = 0;
				}
			}
			if (A_1 > this.RowCount - 1)
			{
				A_1 = this.RowCount - 1;
			}
			JanusRowManager janusRowManager = this.aP();
			for (int i = A_1 + 1; i < this.RowCount; i++)
			{
				if (janusRowManager[i].Table == A_2)
				{
					return janusRowManager[i];
				}
			}
			return null;
		}

		// Token: 0x06000199 RID: 409 RVA: 0x0001785C File Offset: 0x00015A5C
		private new JanusRow b(int A_1, GridEXTable A_2)
		{
			if (A_1 < 0)
			{
				if (this.al())
				{
					A_1 = -1;
				}
				else
				{
					A_1 = 0;
				}
			}
			else if (A_1 == 0)
			{
				return null;
			}
			JanusRowManager janusRowManager = this.aP();
			for (int i = A_1 - 1; i >= 0; i--)
			{
				if (janusRowManager[i].Table == A_2)
				{
					return janusRowManager[i];
				}
			}
			return null;
		}

		// Token: 0x0600019A RID: 410 RVA: 0x000178B4 File Offset: 0x00015AB4
		private new void a(int A_1, int A_2, bool A_3)
		{
			this.u = true;
			this.a.Clear();
			if (A_1 > A_2)
			{
				int num = A_1;
				A_1 = A_2;
				A_2 = num;
			}
			if (A_3)
			{
				JanusRowManager janusRowManager = this.aP();
				for (int i = A_1; i <= A_2; i++)
				{
					if (janusRowManager[i].Table == this.b.Table)
					{
						this.t(i);
					}
				}
			}
			else
			{
				for (int j = A_1; j <= A_2; j++)
				{
					this.t(j);
				}
			}
			this.u = false;
			this.OnSelectionChanged(EventArgs.Empty);
		}

		// Token: 0x0600019B RID: 411 RVA: 0x0001793C File Offset: 0x00015B3C
		protected override void OnKeyPress(KeyPressEventArgs e)
		{
			base.OnKeyPress(e);
			if (this.w)
			{
				return;
			}
			if (this.a == null && !e.Handled)
			{
				if (this.b != null)
				{
					if (this.b.RowType == RowType.GroupHeader && this.CurrentTable.o())
					{
						if (e.KeyChar == '+')
						{
							this.b.Expanded = true;
						}
						else if (e.KeyChar == '-')
						{
							this.b.Expanded = false;
						}
					}
					else if (this.a != View.TableView && this.a == null && (e.KeyChar == '+' || e.KeyChar == '-'))
					{
						this.f(this.b.a());
					}
				}
				if (!this.a(e.KeyChar) && !char.IsControl(e.KeyChar))
				{
					this.a(false, e.KeyChar, false);
					if (this.a != null && !char.IsControl(e.KeyChar))
					{
						try
						{
							this.a.a(e.KeyChar);
						}
						catch
						{
						}
					}
				}
			}
		}

		// Token: 0x0600019C RID: 412 RVA: 0x00017A60 File Offset: 0x00015C60
		[UIPermission(SecurityAction.Assert, Window = UIPermissionWindow.AllWindows)]
		protected override bool ProcessDialogKey(Keys keyData)
		{
			return this.a(keyData) || base.ProcessDialogKey(keyData);
		}

		// Token: 0x0600019D RID: 413 RVA: 0x00017A84 File Offset: 0x00015C84
		private void am()
		{
			if (this.a == View.TableView)
			{
				if (this.CurrentTable == null)
				{
					this.f(true);
					base.Update();
					return;
				}
				if (this.CurrentTable.CellLayoutMode == CellLayoutMode.UseColumns)
				{
					this.e(true);
					base.Update();
					return;
				}
				if (this.a == null)
				{
					this.e(true);
					base.Update();
					return;
				}
				GridEXColumn gridEXColumn = null;
				for (int i = this.a.j + 1; i < this.CurrentTable.ColumnSetRowCount; i++)
				{
					gridEXColumn = this.a.a[i, this.a.k];
					if (gridEXColumn != null && gridEXColumn != this.a)
					{
						break;
					}
					gridEXColumn = null;
				}
				if (gridEXColumn != null)
				{
					this.d(gridEXColumn);
					this.ax();
					base.Update();
					return;
				}
				int j = 0;
				while (j < this.CurrentTable.ColumnSetRowCount)
				{
					gridEXColumn = this.a.a[j, this.a.k];
					if (gridEXColumn != null)
					{
						if (this.Row < this.RowCount - 1)
						{
							this.c(this.Row + 1, gridEXColumn);
							this.ax();
							base.Update();
							return;
						}
						return;
					}
					else
					{
						j++;
					}
				}
				return;
			}
			else
			{
				if (this.b == null)
				{
					this.l(0, 0);
					this.ax();
					base.Update();
					return;
				}
				if (this.a == null)
				{
					bool flag = JNSEE.a(this.b.a()).b();
					if (flag)
					{
						this.l(this.Row, 0);
						return;
					}
					this.c(this.Row + 1, null);
					this.ax();
					return;
				}
				else
				{
					this.ao();
				}
			}
		}

		// Token: 0x0600019E RID: 414 RVA: 0x00017C20 File Offset: 0x00015E20
		private void an()
		{
			if (this.a == View.TableView)
			{
				if (this.CurrentTable == null)
				{
					this.f(true);
					base.Update();
					return;
				}
				if (this.CurrentTable.CellLayoutMode == CellLayoutMode.UseColumns)
				{
					this.f(true);
					base.Update();
					return;
				}
				if (this.a == null)
				{
					this.f(true);
					base.Update();
					return;
				}
				GridEXColumn gridEXColumn = null;
				for (int i = this.a.j - 1; i >= 0; i--)
				{
					gridEXColumn = this.a.a[i, this.a.k];
					if (gridEXColumn != null && gridEXColumn != this.a)
					{
						break;
					}
					gridEXColumn = null;
				}
				if (gridEXColumn != null)
				{
					this.d(gridEXColumn);
					this.ax();
					base.Update();
					return;
				}
				int j = this.CurrentTable.ColumnSetRowCount - 1;
				while (j >= 0)
				{
					gridEXColumn = this.a.a[j, this.a.k];
					if (gridEXColumn != null)
					{
						if (this.Row == 0)
						{
							if (this.al())
							{
								this.c(-1, gridEXColumn);
								this.ax();
								base.Update();
								return;
							}
							return;
						}
						else
						{
							if (this.Row > 0)
							{
								this.c(this.Row - 1, gridEXColumn);
								this.ax();
								base.Update();
								return;
							}
							return;
						}
					}
					else
					{
						j--;
					}
				}
				return;
			}
			else
			{
				if (this.b == null)
				{
					this.l(0, 0);
					this.ax();
					base.Update();
					return;
				}
				this.ar();
			}
		}

		// Token: 0x0600019F RID: 415 RVA: 0x00017D88 File Offset: 0x00015F88
		private void ao()
		{
			if (this.b == null)
			{
				this.l(0, 0);
				this.ax();
				return;
			}
			if (this.b.RowType == RowType.GroupHeader)
			{
				this.d(0);
				this.l(this.Row + 1, 0);
				this.ax();
				return;
			}
			GridEXColumn gridEXColumn = this.d(this.b);
			if (this.a != gridEXColumn)
			{
				this.l(this.Row, this.Col + 1);
				this.ax();
				return;
			}
			if (this.a != View.SingleCard)
			{
				if (this.Row != this.RowCount - 1)
				{
					if (this.l(this.Row + 1, 0))
					{
						this.ax();
						if (this.a == View.TableView)
						{
							this.d(0);
							return;
						}
						this.f(0);
						return;
					}
				}
				else if (this.b != null && this.b.RowType == RowType.NewRecord && this.DataChanged && this.UpdateData())
				{
					this.Col = 0;
				}
			}
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x00017E80 File Offset: 0x00016080
		private void k(int A_1)
		{
			if (!this.s(A_1))
			{
				return;
			}
			GridEXRow row = this.GetRow(A_1);
			if (row.RowType == RowType.GroupHeader)
			{
				this.v(A_1);
				this.ax();
				return;
			}
			GridEXColumn a_ = this.d(row);
			this.c(A_1, a_);
			this.ax();
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x00017ED0 File Offset: 0x000160D0
		private void e(bool A_1)
		{
			if (this.a == View.SingleCard)
			{
				return;
			}
			if (this.b == null)
			{
				this.v(0);
				if (A_1)
				{
					this.ax();
					return;
				}
			}
			else if (this.Row < this.RowCount - 1)
			{
				this.t = true;
				if (this.Row == -2)
				{
					if (this.s(-1))
					{
						this.v(-1);
					}
					else
					{
						this.v(0);
					}
				}
				else
				{
					this.v(this.Row + 1);
				}
				if (A_1)
				{
					this.ax();
				}
				this.t = false;
				this.EnsureVisible();
			}
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x00017F64 File Offset: 0x00016164
		private void f(bool A_1)
		{
			if (this.a == View.SingleCard)
			{
				return;
			}
			if (this.b != null)
			{
				if (this.Row == 0)
				{
					if (this.a == View.TableView)
					{
						if (this.al())
						{
							this.v(-1);
							if (A_1)
							{
								this.ax();
								return;
							}
						}
						else if (this.a != FilterMode.None)
						{
							this.v(-2);
							if (A_1)
							{
								this.ax();
								return;
							}
						}
					}
				}
				else
				{
					if (this.Row > 0)
					{
						this.t = true;
						this.v(this.Row - 1);
						if (A_1)
						{
							this.ax();
						}
						this.t = false;
						this.EnsureVisible();
						return;
					}
					if (this.Row == -1 && this.a != FilterMode.None)
					{
						this.v(-2);
						if (A_1)
						{
							this.ax();
						}
					}
				}
				return;
			}
			if (this.s(-1))
			{
				this.Row = -1;
				return;
			}
			if (this.s(0))
			{
				this.Row = 0;
			}
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x00018048 File Offset: 0x00016248
		private int ap()
		{
			int num;
			if (this.View != View.TableView)
			{
				num = this.Row + 1;
			}
			else
			{
				if (!base.h())
				{
					return this.RowCount - 1;
				}
				num = this.Row + this.ak() - 1;
			}
			if (num >= this.RowCount)
			{
				num = this.RowCount - 1;
			}
			return num;
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x000180A0 File Offset: 0x000162A0
		private int aq()
		{
			if (this.View != View.TableView)
			{
				int num = this.Row - 1;
				if (num < 0)
				{
					num = 0;
				}
				if (num > this.RowCount - 1)
				{
					num = -1;
				}
				return num;
			}
			if (base.h())
			{
				int num = this.Row - this.ak() + 1;
				if (num < 0 && this.Row > 0)
				{
					return 0;
				}
				if (num > -1)
				{
					return num;
				}
				if (this.al())
				{
					return -1;
				}
				return 0;
			}
			else
			{
				if (this.Row <= 0 && this.al())
				{
					return -1;
				}
				return 0;
			}
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x00018124 File Offset: 0x00016324
		private void ar()
		{
			if (this.b == null)
			{
				return;
			}
			if (this.b.RowType == RowType.GroupHeader)
			{
				this.k(this.Row - 1);
				return;
			}
			GridEXColumn gridEXColumn = GridEX.e(this.b);
			GridEXColumn a_ = null;
			if (this.a != null && this.a != gridEXColumn)
			{
				for (int i = this.Col - 1; i >= 0; i--)
				{
					GridEXColumn columnInPosition = this.CurrentTable.Columns.GetColumnInPosition(i);
					if (GridEX.c(this.b, columnInPosition))
					{
						a_ = columnInPosition;
						break;
					}
				}
				this.d(a_);
				return;
			}
			if (this.a != View.SingleCard)
			{
				this.k(this.Row - 1);
			}
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x000181CD File Offset: 0x000163CD
		internal void l(int A_1)
		{
			if (A_1 < -1)
			{
				A_1 = -1;
			}
			if (A_1 == -1 && this.a.a() == null && this.RowCount > 0)
			{
				A_1 = 0;
			}
			if (A_1 >= this.RowCount)
			{
				A_1 = this.RowCount - 1;
			}
			this.Row = A_1;
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x0001820D File Offset: 0x0001640D
		private void m(int A_1)
		{
			if (!this.s(A_1) && A_1 != -3)
			{
				A_1 = -3;
			}
			this.v(A_1);
			this.ax();
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060001A8 RID: 424 RVA: 0x0001822F File Offset: 0x0001642F
		// (set) Token: 0x060001A9 RID: 425 RVA: 0x00018247 File Offset: 0x00016447
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public int Row
		{
			get
			{
				if (this.b != null)
				{
					return this.b.Position;
				}
				return -3;
			}
			set
			{
				if (!this.s(value) && value != -3)
				{
					throw new ArgumentOutOfRangeException();
				}
				this.t = true;
				this.v(value);
				this.ax();
				this.t = false;
				this.EnsureVisible();
			}
		}

		// Token: 0x060001AA RID: 426 RVA: 0x00018280 File Offset: 0x00016480
		private void c(GridEXRow A_1)
		{
			if (this.b != A_1)
			{
				if (this.b != null && this.b.a())
				{
					this.b.CancelEdit();
				}
				if (A_1 != null && A_1.RowType == RowType.NewRecord)
				{
					A_1.h();
				}
				this.b = A_1;
				this.aL();
			}
		}

		// Token: 0x060001AB RID: 427 RVA: 0x000182D8 File Offset: 0x000164D8
		private new void a(int A_1, bool A_2)
		{
			if (A_1 == -1)
			{
				return;
			}
			if (A_1 >= 0 && A_1 < this.aP().Count)
			{
				JanusRow a_ = this.a.a(A_1);
				JNSEE.a(a_).a(A_2);
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060001AC RID: 428 RVA: 0x00018315 File Offset: 0x00016515
		// (set) Token: 0x060001AD RID: 429 RVA: 0x0001832C File Offset: 0x0001652C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public int Col
		{
			get
			{
				if (this.a == null)
				{
					return -1;
				}
				return this.a.Position;
			}
			set
			{
				if (value < -1)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (value == this.Col)
				{
					return;
				}
				if (value == -1)
				{
					this.a = null;
					return;
				}
				if (this.CurrentTable == null)
				{
					return;
				}
				GridEXColumn gridEXColumn = this.d(this.b);
				if (gridEXColumn != null)
				{
					if (value < gridEXColumn.Position)
					{
						GridEXColumn columnInPosition = this.CurrentTable.Columns.GetColumnInPosition(value);
						if (GridEX.c(this.b, columnInPosition))
						{
							this.CurrentColumn = columnInPosition;
							return;
						}
						this.Col = value + 1;
						return;
					}
					else
					{
						this.CurrentColumn = gridEXColumn;
					}
				}
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060001AE RID: 430 RVA: 0x000183B4 File Offset: 0x000165B4
		[Browsable(false)]
		public GridEXTable CurrentTable
		{
			get
			{
				if (this.b == null)
				{
					return this.RootTable;
				}
				return this.b.Table;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060001AF RID: 431 RVA: 0x000183D0 File Offset: 0x000165D0
		// (set) Token: 0x060001B0 RID: 432 RVA: 0x000183D8 File Offset: 0x000165D8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public GridEXColumn CurrentColumn
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value != this.a)
				{
					if (this.b != null && value != null && this.b.Table != value.Table)
					{
						this.Col = value.Position;
						return;
					}
					CurrentCellChangingEventArgs currentCellChangingEventArgs = new CurrentCellChangingEventArgs(this.b, value, false);
					if (!this.ab)
					{
						this.OnCurrentCellChanging(currentCellChangingEventArgs);
					}
					if (currentCellChangingEventArgs.Cancel)
					{
						return;
					}
					if (!this.aC())
					{
						return;
					}
					this.a = value;
					if (this.b != null && this.b.RowType != RowType.GroupHeader)
					{
						this.EnsureVisible();
					}
					this.f(this.b);
					if (!this.ab)
					{
						this.OnCurrentCellChanged(EventArgs.Empty);
					}
				}
			}
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x0001848D File Offset: 0x0001668D
		public void EnsureVisible()
		{
			this.EnsureVisible(this.Row, this.a);
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x000184A1 File Offset: 0x000166A1
		public void EnsureVisible(int rowPosition)
		{
			this.EnsureVisible(rowPosition, null);
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x000184AC File Offset: 0x000166AC
		public void EnsureVisible(int rowPosition, GridEXColumn column)
		{
			if (this.t || !base.IsHandleCreated)
			{
				return;
			}
			if (this.a == View.TableView)
			{
				this.a(rowPosition, column);
				return;
			}
			if (this.a == View.CardView || this.a == View.SingleCard)
			{
				this.b(rowPosition, column);
				return;
			}
			this.FirstRow = rowPosition;
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x00018500 File Offset: 0x00016700
		private new int a(JNSM A_1)
		{
			int num = 0;
			if (this.bu() != 0)
			{
				foreach (object obj in A_1.a)
				{
					JNSN jnsn = (JNSN)obj;
					if (GridEX.i(jnsn) && jnsn.a != LayoutItemType.GroupHeaderRow)
					{
						Rectangle rectangle = this.b(jnsn.a(), jnsn.e);
						if (rectangle.Right > num)
						{
							num = rectangle.Right;
						}
					}
				}
			}
			return num;
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x00018598 File Offset: 0x00016798
		private new void a(int A_1, GridEXColumn A_2)
		{
			if (base.IsDisposed || base.Disposing)
			{
				return;
			}
			if ((A_1 < -1 || A_1 >= this.RowCount) && (A_1 != -2 || this.a == FilterMode.None))
			{
				return;
			}
			while (!this.g)
			{
				this.t();
			}
			if (A_1 != -1 && A_1 != -2 && !this.p(A_1))
			{
				if (A_1 <= this.c)
				{
					this.FirstRow = A_1;
				}
				else
				{
					this.n(A_1);
				}
			}
			if (A_2 != null && A_2.Visible)
			{
				if (A_2.Table.GridEX != this)
				{
					return;
				}
				GridEXFormatStyle gridEXFormatStyle = this.b(A_2.Table);
				Graphics graphics = base.CreateGraphics();
				JNSM jnsm = A_2.Table.a(graphics, null, null, gridEXFormatStyle, this.bu(), true);
				int num = jnsm.a(this.bu()) - base.ClientRectangle.Left + this.b;
				graphics.Dispose();
				if (!A_2.Table.a())
				{
					Point a_ = jnsm.a();
					a_.X = A_2.Table.b(true);
					jnsm.a(a_);
				}
				foreach (object obj in jnsm.a)
				{
					JNSN jnsn = (JNSN)obj;
					if (jnsn.a == A_2 && !GridEX.i(jnsn))
					{
						Rectangle rectangle = this.b(jnsn.a(), jnsn.e);
						if (rectangle.Left <= num)
						{
							if (A_2.Position == 0)
							{
								this.d(0);
								break;
							}
							this.d(jnsn.a().Left - num);
							break;
						}
						else
						{
							if (rectangle.Right > base.ClientRectangle.Right - base.ClientRectangle.Left)
							{
								rectangle = jnsn.a();
								int num2 = rectangle.Right - base.ClientRectangle.Width;
								if (num2 <= 0)
								{
									num2 = 0;
								}
								if (rectangle.Left - num2 < num)
								{
									num2 = rectangle.Left - num;
								}
								this.d(num2);
								break;
							}
							break;
						}
					}
				}
				gridEXFormatStyle.d();
			}
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x000187E8 File Offset: 0x000169E8
		private new void b(int A_1, GridEXColumn A_2)
		{
			if (A_1 < 0 || A_1 >= this.RowCount)
			{
				return;
			}
			while (!this.g)
			{
				this.t();
			}
			if (!this.q(A_1))
			{
				if (A_1 < this.c)
				{
					this.FirstRow = A_1;
				}
				else
				{
					this.o(A_1);
				}
			}
			if (A_2 != null && A_2.Visible)
			{
				if (A_2 == GridEX.e(this.b) && this.u() != 0)
				{
					this.f(0);
				}
				if (A_2.Table.GridEX != this)
				{
					return;
				}
				foreach (object obj in this.a)
				{
					JNSBX jnsbx = (JNSBX)obj;
					if (jnsbx.a() == A_1)
					{
						foreach (object obj2 in jnsbx.a)
						{
							JNSN jnsn = (JNSN)obj2;
							if (jnsn.a == LayoutItemType.CardCell && jnsn.a == A_2)
							{
								Rectangle right = this.a(jnsn.a(), jnsn.e);
								if (!(Rectangle.Intersect(base.ClientRectangle, right) != right))
								{
									break;
								}
								right = jnsn.a();
								if (right.Top - this.u() < 0)
								{
									this.f(right.Top - 4);
									break;
								}
								if (right.Bottom > base.ClientRectangle.Bottom)
								{
									this.f(right.Bottom + 4 - base.ClientRectangle.Bottom);
									break;
								}
								break;
							}
						}
					}
				}
			}
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x000189D4 File Offset: 0x00016BD4
		internal GridEXColumn d(GridEXRow A_1)
		{
			GridEXTable gridEXTable = this.CurrentTable;
			if (A_1 != null)
			{
				gridEXTable = A_1.Table;
			}
			int num;
			if (gridEXTable == null || gridEXTable.CellLayoutMode == CellLayoutMode.UseColumns)
			{
				num = gridEXTable.Columns.Count;
			}
			else
			{
				num = gridEXTable.ColumnSets.a();
			}
			for (int i = num - 1; i >= 0; i--)
			{
				GridEXColumn columnInPosition = gridEXTable.Columns.GetColumnInPosition(i);
				if (GridEX.c(A_1, columnInPosition))
				{
					return columnInPosition;
				}
			}
			return null;
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x00018A40 File Offset: 0x00016C40
		internal static GridEXColumn e(GridEXRow A_0)
		{
			if (A_0 == null || A_0.Table == null)
			{
				return null;
			}
			GridEXColumn[] array;
			if (A_0.Table.CellLayoutMode == CellLayoutMode.UseColumns)
			{
				array = new GridEXColumn[A_0.Table.Columns.Count];
			}
			else
			{
				array = new GridEXColumn[A_0.Table.ColumnSets.a()];
			}
			foreach (object obj in A_0.Table.Columns)
			{
				GridEXColumn gridEXColumn = (GridEXColumn)obj;
				if (gridEXColumn.Position != -1)
				{
					array[gridEXColumn.Position] = gridEXColumn;
				}
			}
			foreach (GridEXColumn gridEXColumn2 in array)
			{
				if (GridEX.c(A_0, gridEXColumn2))
				{
					return gridEXColumn2;
				}
			}
			return null;
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x00018B24 File Offset: 0x00016D24
		private void n(int A_1)
		{
			if (base.IsDisposed || base.Disposing)
			{
				return;
			}
			Graphics graphics = base.CreateGraphics();
			int firstRow = this.b(graphics, A_1);
			graphics.Dispose();
			this.FirstRow = firstRow;
		}

		// Token: 0x060001BA RID: 442 RVA: 0x00018B64 File Offset: 0x00016D64
		private void o(int A_1)
		{
			if (base.IsDisposed || base.Disposing)
			{
				return;
			}
			if (this.a == View.CardView)
			{
				Graphics graphics = base.CreateGraphics();
				int firstRow = this.a(graphics, A_1);
				graphics.Dispose();
				this.FirstRow = firstRow;
				return;
			}
			this.FirstRow = A_1;
		}

		// Token: 0x060001BB RID: 443 RVA: 0x00018BB4 File Offset: 0x00016DB4
		private new int a(Graphics A_1, int A_2)
		{
			while (!this.g)
			{
				this.t();
			}
			JNSBX jnsbx = null;
			if (this.a != null)
			{
				foreach (object obj in this.a)
				{
					JNSBX jnsbx2 = (JNSBX)obj;
					if (jnsbx2.a() == A_2)
					{
						jnsbx = jnsbx2;
						break;
					}
				}
			}
			if (jnsbx != null)
			{
				if (jnsbx.b == 0)
				{
					return this.c;
				}
				foreach (object obj2 in this.a)
				{
					JNSBX jnsbx3 = (JNSBX)obj2;
					if (jnsbx3.b == 1 && jnsbx3.a.Y == this.s)
					{
						return jnsbx3.a();
					}
				}
			}
			if (this.a == null)
			{
				this.a = new JNSBW();
			}
			this.a.a();
			GridEXColumnCollection columns = this.RootTable.Columns;
			GridEXColumn gridEXColumn = columns.a;
			Rectangle clientRectangle = base.ClientRectangle;
			this.a.a();
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			GridEXFormatStyle a_ = this.w();
			JanusRowManager janusRowManager = this.aP();
			Point point = new Point(this.s, this.s);
			int num4 = 0;
			if (this.a.a(GridStyleArea.Cards).a() != null && this.D)
			{
				num4 = 5;
			}
			int num5 = A_2;
			JanusRow a_2 = null;
			if (num5 >= 0 && num5 < janusRowManager.Count)
			{
				a_2 = janusRowManager[num5];
			}
			while (a_2 != null)
			{
				GridEXRow gridEXRow = this.g(a_2);
				this.a(gridEXRow, false);
				gridEXRow.c = false;
				GridEXFormatStyle gridEXFormatStyle = this.h(gridEXRow.a());
				GridEXFormatStyle gridEXFormatStyle2 = this.a(this.RootTable, gridEXRow.a());
				JNSBX jnsbx4 = this.a(A_1, false, gridEXRow, a_, gridEXFormatStyle, gridEXFormatStyle2);
				gridEXFormatStyle2.d();
				gridEXFormatStyle.d();
				if (point.Y == this.s)
				{
					jnsbx4.a = point;
				}
				else
				{
					if (point.Y - num4 + jnsbx4.c() > clientRectangle.Bottom)
					{
						point.X += this.r + this.s + num4;
						if (point.X + jnsbx4.d() > clientRectangle.Right)
						{
							return num5 + 1;
						}
						num2++;
						point.Y = this.s;
					}
					jnsbx4.a = point;
				}
				if (point.X == this.CardSpacing || point.X + jnsbx4.d() < clientRectangle.Right)
				{
					num++;
				}
				jnsbx4.b = num2;
				if (num2 == 0)
				{
					num3++;
				}
				this.a.a(jnsbx4);
				point.Y += jnsbx4.c() + this.s + num4;
				num5--;
				if (num5 >= 0 && num5 < janusRowManager.Count)
				{
					a_2 = janusRowManager[num5];
				}
				else
				{
					a_2 = null;
				}
			}
			return num5;
		}

		// Token: 0x060001BC RID: 444 RVA: 0x00018F00 File Offset: 0x00017100
		private new int b(Graphics A_1, int A_2)
		{
			Rectangle clientRectangle = base.ClientRectangle;
			int num = this.i - this.h;
			if (num <= 0 || this.aP() == null)
			{
				return A_2;
			}
			JanusRowManager janusRowManager = this.aP();
			int[] array = new int[janusRowManager.Count];
			for (int i = 0; i < janusRowManager.Count; i++)
			{
				array[i] = -1;
			}
			int num2 = A_2;
			int result = A_2;
			for (;;)
			{
				GridEXTable gridEXTable = this.RootTable;
				int num3 = 0;
				int num4 = this.h;
				JanusRow janusRow = null;
				int num5 = num2;
				if (num5 >= 0 && num5 < janusRowManager.Count)
				{
					janusRow = janusRowManager[num5];
				}
				JanusRow janusRow2 = null;
				while (janusRow != null && num4 < base.ClientRectangle.Bottom && num5 <= A_2)
				{
					GridEXTable gridEXTable2 = (GridEXTable)janusRow.Table;
					int num6;
					if (gridEXTable != gridEXTable2)
					{
						if (this.u > 0)
						{
							num3 += this.u;
							num4 += this.u;
						}
						if (gridEXTable2.l() || JNSEE.c(janusRow) || janusRow2 == null)
						{
							GridEXFormatStyle gridEXFormatStyle = this.b(gridEXTable2);
							num6 = gridEXTable2.a(A_1, gridEXFormatStyle, false);
							if (gridEXTable2.p())
							{
								num6 += gridEXTable2.a(A_1);
							}
							gridEXFormatStyle.d();
							num3 += num6;
							num4 += num6;
						}
						gridEXTable = gridEXTable2;
					}
					if (array[num5] == -1)
					{
						GridEXRow gridEXRow = this.g(janusRow);
						this.a(gridEXRow, false);
						gridEXRow.c = false;
						JNSM jnsm;
						switch (gridEXRow.RowType)
						{
						case RowType.NewRecord:
						{
							GridEXFormatStyle gridEXFormatStyle;
							if (gridEXTable2.a() == NewRowPosition.TopRow)
							{
								gridEXFormatStyle = this.i(gridEXTable2);
								jnsm = gridEXTable2.a(A_1, gridEXRow, janusRow2, gridEXFormatStyle, this.bu());
							}
							else
							{
								int a_ = janusRow.ParentRow.PositionOfChild(janusRow);
								gridEXFormatStyle = this.a(gridEXTable2, a_);
								jnsm = gridEXTable2.a(A_1, gridEXRow, janusRow2, gridEXFormatStyle, base.ClientRectangle.Width, this.bu());
							}
							gridEXFormatStyle.d();
							break;
						}
						case RowType.GroupHeader:
						{
							GridEXFormatStyle gridEXFormatStyle = this.g(gridEXTable2);
							jnsm = gridEXTable2.g(A_1, gridEXRow, janusRow2, gridEXFormatStyle, this.bu());
							gridEXFormatStyle.d();
							break;
						}
						case RowType.GroupFooter:
						{
							GridEXFormatStyle gridEXFormatStyle = this.h(gridEXTable2);
							jnsm = gridEXTable2.f(A_1, gridEXRow, janusRow2, gridEXFormatStyle, this.bu());
							gridEXFormatStyle.d();
							break;
						}
						case RowType.TotalRow:
						{
							GridEXFormatStyle gridEXFormatStyle = this.f(gridEXTable2);
							if (gridEXTable2.a())
							{
								jnsm = gridEXTable2.d(A_1, gridEXRow, null, gridEXFormatStyle, this.bu());
							}
							else
							{
								jnsm = gridEXTable2.d(A_1, gridEXRow, janusRow2, gridEXFormatStyle, this.bu());
							}
							gridEXFormatStyle.d();
							break;
						}
						default:
						{
							int a_ = janusRow.ParentRow.PositionOfChild(janusRow);
							GridEXFormatStyle gridEXFormatStyle = this.a(gridEXTable2, a_);
							jnsm = gridEXTable2.a(A_1, gridEXRow, janusRow2, gridEXFormatStyle, base.ClientRectangle.Width, this.bu());
							gridEXFormatStyle.d();
							break;
						}
						}
						jnsm.a = gridEXRow;
						num6 = jnsm.a;
						array[num5] = num6;
						jnsm.a();
					}
					else
					{
						num6 = array[num5];
					}
					num3 += num6;
					if (num3 > num)
					{
						break;
					}
					janusRow2 = janusRow;
					num5++;
					if (num5 < janusRowManager.Count)
					{
						janusRow = janusRowManager[num5];
					}
					else
					{
						janusRow = null;
					}
				}
				if (num3 >= num + 1)
				{
					break;
				}
				result = num2;
				if (num2 <= 0)
				{
					break;
				}
				num2--;
			}
			return result;
		}

		// Token: 0x060001BD RID: 445 RVA: 0x00019256 File Offset: 0x00017456
		private bool p(int A_1)
		{
			if (this.a == null)
			{
				return true;
			}
			while (!this.g)
			{
				this.t();
			}
			return A_1 >= this.c && A_1 < this.c + this.a.c();
		}

		// Token: 0x060001BE RID: 446 RVA: 0x00019291 File Offset: 0x00017491
		private bool q(int A_1)
		{
			while (!this.g)
			{
				this.t();
			}
			return this.a != null && A_1 >= this.c && A_1 < this.c + this.a.b();
		}

		// Token: 0x060001BF RID: 447 RVA: 0x000192CC File Offset: 0x000174CC
		internal void l(GridEXTable A_1)
		{
			if (this.a)
			{
				return;
			}
			this.aC();
			this.V();
			if (this.a != FilterMode.None)
			{
				this.a = null;
				this.RootTable.RemoveFilter();
			}
			if (this.a == null)
			{
				return;
			}
			this.l(true);
			this.n();
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x0001931F File Offset: 0x0001751F
		internal void m(GridEXTable A_1)
		{
			this.aC();
			this.n();
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x0001932E File Offset: 0x0001752E
		internal void @as()
		{
			this.a.Refresh(false);
			if (this.RootTable != null && this.a != null)
			{
				this.a.b(this.RootTable.i());
			}
			this.n();
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x00019368 File Offset: 0x00017568
		internal static GridEXTableCollection n(GridEXTable A_0)
		{
			GridEXTableCollection gridEXTableCollection = new GridEXTableCollection();
			if (A_0 != null)
			{
				gridEXTableCollection.a(A_0);
			}
			return gridEXTableCollection;
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x00019386 File Offset: 0x00017586
		internal void at()
		{
			this.a = GridEX.n(this.RootTable);
			this.n();
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060001C4 RID: 452 RVA: 0x0001939F File Offset: 0x0001759F
		[Browsable(false)]
		public GridEXTableCollection Tables
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x000193A8 File Offset: 0x000175A8
		internal GridEXSelectedItem r(int A_1)
		{
			if (this.a == SelectionMode.SingleSelection && this.a.Count > 0)
			{
				throw new InvalidOperationException();
			}
			if (!this.s(A_1))
			{
				throw new ArgumentNullException();
			}
			JanusRow janusRow = this.a.a(A_1);
			if (this.a == SelectionMode.MultipleSelectionSameTable)
			{
				foreach (object obj in ((IEnumerable)this.a))
				{
					GridEXSelectedItem gridEXSelectedItem = (GridEXSelectedItem)obj;
					GridEXRow row = gridEXSelectedItem.GetRow();
					if (row.Table != janusRow.Table)
					{
						throw new InvalidOperationException();
					}
				}
			}
			GridEXSelectedItem gridEXSelectedItem2 = null;
			if (!JNSEE.a(janusRow).a())
			{
				gridEXSelectedItem2 = new GridEXSelectedItem(this, janusRow);
				JNSEE.a(janusRow).a(true);
				this.h(janusRow);
				this.a.a(gridEXSelectedItem2);
			}
			if (!this.u)
			{
				this.OnSelectionChanged(EventArgs.Empty);
			}
			return gridEXSelectedItem2;
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x000194A8 File Offset: 0x000176A8
		public void ExpandGroups()
		{
			this.a.ExpandGroups();
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x000194B5 File Offset: 0x000176B5
		internal new void b(GridEXGroup A_1)
		{
			this.a.ExpandGroup(A_1);
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x000194C3 File Offset: 0x000176C3
		internal void c(GridEXGroup A_1)
		{
			this.a.CollapseGroup(A_1);
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x000194D1 File Offset: 0x000176D1
		public void CollapseGroups()
		{
			this.a.CollapseGroups();
		}

		// Token: 0x060001CA RID: 458 RVA: 0x000194DE File Offset: 0x000176DE
		public void ExpandRecords()
		{
			this.a.ExpandDataRows(null);
		}

		// Token: 0x060001CB RID: 459 RVA: 0x000194EC File Offset: 0x000176EC
		public void ExpandRecords(GridEXTable table)
		{
			if (table != null && table.GridEX != this)
			{
				throw new InvalidOperationException(global::a.a("ᒽᓑᓎᒉᓝᓊᓋᓕᓎᒉᓍᓘᓎᓜᓗᒐᓝᒉᓋᓎᓕᓘᓗᓐᒉᓝᓘᒉᓝᓑᓎᒉᓌᓘᓗᓝᓛᓘᓕᒗ"));
			}
			this.a.ExpandDataRows(table);
		}

		// Token: 0x060001CC RID: 460 RVA: 0x00019516 File Offset: 0x00017716
		public void CollapseRecords()
		{
			this.a.CollapseDataRows(null);
		}

		// Token: 0x060001CD RID: 461 RVA: 0x00019524 File Offset: 0x00017724
		public void CollapseRecords(GridEXTable table)
		{
			if (table != null && table.GridEX != this)
			{
				throw new InvalidOperationException(global::a.a("ᒽᓑᓎᒉᓝᓊᓋᓕᓎᒉᓍᓘᓎᓜᓗᒐᓝᒉᓋᓎᓕᓘᓗᓐᒉᓝᓘᒉᓝᓑᓎᒉᓌᓘᓗᓝᓛᓘᓕᒗ"));
			}
			this.a.CollapseDataRows(table);
		}

		// Token: 0x060001CE RID: 462 RVA: 0x0001954E File Offset: 0x0001774E
		internal new void a(GridEXSelectedItem A_1)
		{
			JNSEE.a(A_1.a).a(false);
			A_1.a = false;
			this.h(A_1.a);
			if (!this.u)
			{
				this.OnSelectionChanged(EventArgs.Empty);
			}
		}

		// Token: 0x060001CF RID: 463 RVA: 0x00019588 File Offset: 0x00017788
		internal void au()
		{
			if (this.a.Count == 0)
			{
				return;
			}
			foreach (object obj in ((IEnumerable)this.a))
			{
				GridEXSelectedItem gridEXSelectedItem = (GridEXSelectedItem)obj;
				JNSEE.a(gridEXSelectedItem.a).a(false);
				this.h(gridEXSelectedItem.a);
				gridEXSelectedItem.a = false;
			}
			this.a.a();
			if (!this.u)
			{
				this.OnSelectionChanged(EventArgs.Empty);
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060001D0 RID: 464 RVA: 0x0001962C File Offset: 0x0001782C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public GridEXSelectedItemCollection SelectedItems
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x00019634 File Offset: 0x00017834
		private void h(JanusRow A_1)
		{
			if (A_1 == null)
			{
				return;
			}
			if (this.a == View.TableView)
			{
				JNSM jnsm = null;
				if (this.a != null)
				{
					foreach (object obj in this.a)
					{
						JNSM jnsm2 = (JNSM)obj;
						if (jnsm2.a != null && jnsm2.a.a() == A_1)
						{
							jnsm = jnsm2;
							break;
						}
					}
				}
				if (jnsm == null && this.b != null)
				{
					foreach (object obj2 in this.b)
					{
						JNSM jnsm3 = (JNSM)obj2;
						if (jnsm3.a != null && jnsm3.a.a() == A_1)
						{
							jnsm = jnsm3;
							break;
						}
					}
				}
				if (jnsm == null && this.c != null)
				{
					foreach (object obj3 in this.c)
					{
						JNSM jnsm4 = (JNSM)obj3;
						if (jnsm4.a != null && jnsm4.a.a() == A_1)
						{
							jnsm = jnsm4;
							break;
						}
					}
				}
				if (jnsm != null)
				{
					Rectangle rc = new Rectangle(base.ClientRectangle.Left, jnsm.a().Y, base.ClientRectangle.Width, jnsm.a);
					rc.Inflate(1, 1);
					base.Invalidate(rc);
					return;
				}
			}
			else
			{
				base.Invalidate();
			}
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x000197F0 File Offset: 0x000179F0
		private void e(JNSN A_1)
		{
			if (A_1 == null)
			{
				return;
			}
			Rectangle rc = this.a(A_1.a(), A_1.e);
			rc.Inflate(1, 1);
			base.Invalidate(rc);
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x00019824 File Offset: 0x00017A24
		internal void f(GridEXRow A_1)
		{
			if (A_1 == null)
			{
				return;
			}
			if (this.a == View.TableView)
			{
				JNSM jnsm = null;
				if (this.a != null)
				{
					foreach (object obj in this.a)
					{
						JNSM jnsm2 = (JNSM)obj;
						if (GridEX.a(jnsm2.a, A_1))
						{
							jnsm = jnsm2;
							break;
						}
					}
				}
				if (jnsm == null && this.b != null)
				{
					foreach (object obj2 in this.b)
					{
						JNSM jnsm3 = (JNSM)obj2;
						if (GridEX.a(jnsm3.a, A_1))
						{
							jnsm = jnsm3;
							break;
						}
					}
				}
				if (jnsm == null && this.c != null)
				{
					foreach (object obj3 in this.c)
					{
						JNSM jnsm4 = (JNSM)obj3;
						if (GridEX.a(jnsm4.a, A_1))
						{
							jnsm = jnsm4;
							break;
						}
					}
				}
				if (jnsm != null)
				{
					Rectangle rc = new Rectangle(base.ClientRectangle.Left, jnsm.a().Y, base.ClientRectangle.Width, jnsm.a);
					rc.Inflate(1, 1);
					base.Invalidate(rc);
					return;
				}
			}
			else
			{
				base.Invalidate();
			}
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x000199C8 File Offset: 0x00017BC8
		private void av()
		{
			if (!this.g)
			{
				return;
			}
			if (this.View == View.TableView)
			{
				if (this.a != null)
				{
					foreach (object obj in this.a)
					{
						JNSM jnsm = (JNSM)obj;
						if (jnsm.a != null && jnsm.a.Selected)
						{
							Rectangle rc = new Rectangle(base.ClientRectangle.Left, jnsm.a().Y, base.ClientRectangle.Width, jnsm.a);
							base.Invalidate(rc);
						}
					}
				}
				if (this.b == null)
				{
					return;
				}
				using (IEnumerator enumerator2 = this.b.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						object obj2 = enumerator2.Current;
						JNSM jnsm2 = (JNSM)obj2;
						if (jnsm2.a != null && jnsm2.a.Selected)
						{
							Rectangle rc2 = new Rectangle(base.ClientRectangle.Left, jnsm2.a().Y, base.ClientRectangle.Width, jnsm2.a);
							base.Invalidate(rc2);
						}
					}
					return;
				}
			}
			base.Invalidate();
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x00019B48 File Offset: 0x00017D48
		private bool s(int A_1)
		{
			if (A_1 == -3)
			{
				return false;
			}
			if (A_1 == -2)
			{
				return this.a != FilterMode.None;
			}
			if (A_1 == -1)
			{
				return this.RootTable != null && this.RootTable.i() && this.RootTable.a() == NewRowPosition.TopRow && this.a == View.TableView;
			}
			int num = this.aw();
			return (num != -1 && A_1 == num) || (A_1 >= -1 && A_1 < this.aP().Count);
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x00019BC9 File Offset: 0x00017DC9
		private int aw()
		{
			if (this.RootTable != null)
			{
				if (this.RootTable.TotalRow == InheritableBoolean.True)
				{
					return this.RowCount;
				}
				if (this.RootTable.TotalRow == InheritableBoolean.Default && this.TotalRow == InheritableBoolean.True)
				{
					return this.RowCount;
				}
			}
			return -3;
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x00019C07 File Offset: 0x00017E07
		private void t(int A_1)
		{
			if (this.s(A_1))
			{
				this.a.Add(A_1);
			}
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x00019C20 File Offset: 0x00017E20
		private void u(int A_1)
		{
			foreach (object obj in ((IEnumerable)this.a))
			{
				GridEXSelectedItem gridEXSelectedItem = (GridEXSelectedItem)obj;
				if (gridEXSelectedItem.Position == A_1)
				{
					this.a.Remove(gridEXSelectedItem);
					break;
				}
			}
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x00019C8C File Offset: 0x00017E8C
		private void ax()
		{
			if (this.Row == -3 && this.a.Count == 0)
			{
				return;
			}
			if (this.a.Count == 1 && this.a[0].Position == this.Row && this.b != null && this.b.a() == this.a[0].a)
			{
				return;
			}
			this.u = true;
			this.a.Clear();
			this.t(this.Row);
			if (this.Row == -2)
			{
				this.k = 0;
			}
			else
			{
				this.k = this.Row;
			}
			if (this.v)
			{
				this.OnSelectionChanged(EventArgs.Empty);
			}
			this.u = false;
		}

		// Token: 0x060001DA RID: 474 RVA: 0x00019D58 File Offset: 0x00017F58
		private new JNSN a(GridEXRow A_1, GridEXColumn A_2)
		{
			if (A_1 == null || A_2 == null)
			{
				return null;
			}
			if (this.a == View.TableView)
			{
				LayoutItemType layoutItemType = LayoutItemType.Cell;
				if (this.b != null)
				{
					foreach (object obj in this.b)
					{
						JNSM jnsm = (JNSM)obj;
						if (jnsm.GridEXRow != null && jnsm.GridEXRow.a() == A_1.a())
						{
							foreach (object obj2 in jnsm.a)
							{
								JNSN jnsn = (JNSN)obj2;
								if (jnsn.a == A_2 && jnsn.a == layoutItemType)
								{
									return jnsn;
								}
							}
						}
					}
				}
				if (this.a == null)
				{
					goto IL_23F;
				}
				using (IEnumerator enumerator3 = this.a.GetEnumerator())
				{
					while (enumerator3.MoveNext())
					{
						object obj3 = enumerator3.Current;
						JNSM jnsm2 = (JNSM)obj3;
						if (jnsm2.GridEXRow != null && jnsm2.GridEXRow.a() == A_1.a())
						{
							foreach (object obj4 in jnsm2.a)
							{
								JNSN jnsn2 = (JNSN)obj4;
								if (jnsn2.a == A_2 && jnsn2.a == LayoutItemType.Cell)
								{
									return jnsn2;
								}
							}
						}
					}
					goto IL_23F;
				}
			}
			if (this.a != null)
			{
				foreach (object obj5 in this.a)
				{
					JNSBX jnsbx = (JNSBX)obj5;
					if (jnsbx.a == A_1)
					{
						foreach (object obj6 in jnsbx.a)
						{
							JNSN jnsn3 = (JNSN)obj6;
							if (jnsn3.a == A_2 && jnsn3.a == LayoutItemType.CardCell)
							{
								return jnsn3;
							}
						}
					}
				}
			}
			IL_23F:
			return null;
		}

		// Token: 0x060001DB RID: 475 RVA: 0x00019FF4 File Offset: 0x000181F4
		private new JNSN b(GridEXRow A_1, GridEXColumn A_2)
		{
			if (A_1 == null || A_2 == null)
			{
				return null;
			}
			if (this.a == View.TableView && this.b != null)
			{
				foreach (object obj in this.b)
				{
					JNSM jnsm = (JNSM)obj;
					if (jnsm.a == A_1)
					{
						foreach (object obj2 in jnsm.a)
						{
							JNSN jnsn = (JNSN)obj2;
							if (jnsn.a == A_2 && jnsn.a == LayoutItemType.FilterRowCell)
							{
								return jnsn;
							}
						}
					}
				}
			}
			return null;
		}

		// Token: 0x060001DC RID: 476 RVA: 0x0001A0D4 File Offset: 0x000182D4
		private GridEXFormatStyle f(JNSN A_1)
		{
			GridEXRow gridEXRow = A_1.a.GridEXRow;
			GridEXFormatStyle gridEXFormatStyle;
			if (A_1.a().a() == NewRowPosition.TopRow && gridEXRow.RowType == RowType.NewRecord)
			{
				gridEXFormatStyle = this.i(A_1.a());
			}
			else
			{
				gridEXFormatStyle = this.a(A_1.a(), gridEXRow.a());
			}
			GridEXFormatStyle gridEXFormatStyle2 = gridEXFormatStyle.a(gridEXRow.RowStyle);
			GridEXFormatStyle gridEXFormatStyle3 = gridEXFormatStyle2.a(gridEXRow.a());
			GridEXFormatStyle gridEXFormatStyle4 = gridEXFormatStyle3.a(A_1.a.CellStyle);
			GridEXFormatStyle gridEXFormatStyle5 = gridEXFormatStyle4.a(gridEXRow.Cells[A_1.a.Index].a());
			GridEXFormatStyle gridEXFormatStyle6 = gridEXFormatStyle5.a(gridEXRow.Cells[A_1.a.Index].FormatStyle);
			GridEXFormatStyle gridEXFormatStyle7;
			if (GridEX.a(A_1.a.GridEXRow))
			{
				gridEXFormatStyle7 = gridEXFormatStyle6.a(this.a);
			}
			else
			{
				gridEXFormatStyle7 = gridEXFormatStyle6;
			}
			GridEXFormatStyle gridEXFormatStyle8;
			if (base.ContainsFocus)
			{
				if (this.FocusCellDisplayMode == FocusCellDisplayMode.UseFocusCellFormatStyle)
				{
					gridEXFormatStyle8 = gridEXFormatStyle7.a(this.c);
				}
				else
				{
					gridEXFormatStyle8 = gridEXFormatStyle7.a(this.p);
				}
			}
			else
			{
				gridEXFormatStyle8 = gridEXFormatStyle7;
			}
			if (gridEXFormatStyle != gridEXFormatStyle2)
			{
				gridEXFormatStyle.d();
			}
			if (gridEXFormatStyle3 != gridEXFormatStyle2)
			{
				gridEXFormatStyle3.d();
			}
			if (gridEXFormatStyle4 != gridEXFormatStyle3)
			{
				gridEXFormatStyle4.d();
			}
			if (gridEXFormatStyle5 != gridEXFormatStyle4)
			{
				gridEXFormatStyle5.d();
			}
			if (gridEXFormatStyle6 != gridEXFormatStyle5)
			{
				gridEXFormatStyle6.d();
			}
			if (gridEXFormatStyle7 != gridEXFormatStyle8)
			{
				gridEXFormatStyle7.d();
			}
			return gridEXFormatStyle8;
		}

		// Token: 0x060001DD RID: 477 RVA: 0x0001A244 File Offset: 0x00018444
		private void ay()
		{
			if (this.b != null)
			{
				this.b.Tick -= this.d;
				this.b.Dispose();
				this.b = null;
			}
			this.b = new Timer();
			this.b.Interval = SystemInformation.DoubleClickTime;
			this.b.Tick += this.d;
			this.b.Enabled = true;
		}

		// Token: 0x060001DE RID: 478 RVA: 0x0001A2C0 File Offset: 0x000184C0
		private void d(object A_1, EventArgs A_2)
		{
			this.b.Stop();
			this.b.Tick -= this.d;
			this.b.Dispose();
			this.b = null;
			this.j(true);
		}

		// Token: 0x060001DF RID: 479 RVA: 0x0001A300 File Offset: 0x00018500
		private static bool g(JNSN A_0)
		{
			if (A_0 == null)
			{
				return false;
			}
			if (A_0.a == null || A_0.a.GridEXRow == null)
			{
				return false;
			}
			if (A_0.a.ColumnType == ColumnType.Link || A_0.a.ButtonStyle == ButtonStyle.ButtonCell)
			{
				return false;
			}
			if (A_0.a.GridEXRow.RowType == RowType.FilterRow)
			{
				return (A_0.a.EditType != EditType.NoEdit || A_0.a.FilterEditType != FilterEditType.SameAsEditType) && A_0.a.FilterEditType != FilterEditType.NoEdit;
			}
			if (A_0.a.ActAsSelector)
			{
				return true;
			}
			if (A_0.a.GridEXRow.RowType == RowType.NewRecord)
			{
				return A_0.a.EditType != EditType.NoEdit && A_0.a().i();
			}
			return A_0.a.EditType != EditType.NoEdit && A_0.a().j();
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x0001A3E4 File Offset: 0x000185E4
		private new void a(bool A_1, char A_2, bool A_3)
		{
			if (this.a != null)
			{
				return;
			}
			this.EnsureVisible();
			if (!this.g)
			{
				try
				{
					this.t();
				}
				catch
				{
				}
			}
			JNSN jnsn = this.a(this.b, this.a);
			if (GridEX.g(jnsn))
			{
				this.C = jnsn.a.GridEXRow.Cells[jnsn.a].DataChanged;
				this.az();
				bool flag = false;
				object obj = jnsn.a();
				if (this.a.MultipleValues && this.a.IsGrouped && !this.b.Cells[this.a].DataChanged)
				{
					obj = this.a.b(this.b.a());
				}
				if (jnsn.a.EditTarget == EditTarget.Text && (!jnsn.a.HasValueList || !jnsn.a.ValueList.ReplaceValues) && (jnsn.a.DropDown == null || !jnsn.a.DropDown.ReplaceValues) && jnsn.a.EditType != EditType.CheckBox)
				{
					obj = jnsn.b();
				}
				if (this.a != null)
				{
					EditingCellEventArgs editingCellEventArgs = new EditingCellEventArgs(this.a, obj);
					this.OnEditingCell(editingCellEventArgs);
					flag = editingCellEventArgs.Cancel;
					obj = editingCellEventArgs.Value;
				}
				jnsn = this.a(this.b, this.a);
				if (!GridEX.g(jnsn))
				{
					return;
				}
				if (!flag)
				{
					this.ab();
					this.b.A();
					this.a = this.b;
					this.a.RightToLeft = jnsn.a.RightToLeft;
					if (this.R)
					{
						this.a.a(this.EditorsControlStyle);
					}
					else
					{
						this.a.a(this.a);
					}
					if (!base.Controls.Contains(this.a))
					{
						base.Controls.Add(this.a);
					}
					if (jnsn.a.EditType == EditType.Custom)
					{
						this.a(jnsn, obj, A_2);
					}
					else
					{
						GridEXFormatStyle a_ = this.f(jnsn);
						Image image = jnsn.b(this.ag());
						if (image == null)
						{
							image = this.a(jnsn.a());
						}
						if (image == null)
						{
							image = this.i(jnsn.a());
						}
						this.a.a(this, jnsn.a, a_, obj, image, A_1, null);
						if (this.EditTextBox != null)
						{
							this.EditTextBox.SelectAll();
						}
						this.a.b(jnsn.b(jnsn.a, this.RightToLeft == RightToLeft.Yes).Width);
					}
					this.aD();
					if (A_1 && A_3)
					{
						this.ay();
					}
					else
					{
						this.j(true);
						if (this.a != null && this.k)
						{
							if (this.a.p() != null)
							{
								this.a.p().Select();
							}
							else
							{
								this.a.Select();
							}
						}
					}
				}
			}
			else
			{
				jnsn = this.b(this.b, this.a);
				if (jnsn != null && jnsn.a.FilterEditType != FilterEditType.NoEdit)
				{
					if (jnsn.a != null)
					{
						this.k(jnsn);
						this.e(jnsn);
					}
					if (jnsn.a.FilterEditType != FilterEditType.SameAsEditType || jnsn.a.EditType != EditType.NoEdit)
					{
						this.b.A();
						this.a(jnsn, A_2, A_1, A_3);
						if (this.a != null)
						{
							this.a.b(jnsn.b(jnsn.a, this.RightToLeft == RightToLeft.Yes).Width);
						}
					}
				}
			}
			if (A_1 && this.a != null)
			{
				this.a.j();
			}
			if (this.a != null)
			{
				this.OnEditModeChanged(EventArgs.Empty);
			}
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x0001A7D0 File Offset: 0x000189D0
		private void az()
		{
			if (this.UpdateMode == UpdateMode.CellUpdate && this.b != null && (this.b.RowType == RowType.Record || this.b.RowType == RowType.NewRecord) && !this.b.h)
			{
				this.aI();
				this.b.g();
				this.f(this.b);
			}
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x0001A834 File Offset: 0x00018A34
		private new void a(JNSN A_1, object A_2, char A_3)
		{
			GridEXFormatStyle gridEXFormatStyle = this.f(A_1);
			if (gridEXFormatStyle.Font == null)
			{
				gridEXFormatStyle.Font = (Font)gridEXFormatStyle.a(this.Font).Clone();
			}
			InitCustomEditEventArgs initCustomEditEventArgs = new InitCustomEditEventArgs(this.b, A_1.a, gridEXFormatStyle, A_2, A_3);
			this.OnInitCustomEdit(initCustomEditEventArgs);
			if (initCustomEditEventArgs.EditControl != null)
			{
				this.a.a(this, A_1.a, gridEXFormatStyle, A_2, A_1.b(this.ag()), false, initCustomEditEventArgs.EditControl);
				return;
			}
			this.a = null;
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x0001A8C0 File Offset: 0x00018AC0
		private new void a(JNSN A_1, char A_2, bool A_3, bool A_4)
		{
			if (A_1.a.ActAsSelector)
			{
				return;
			}
			this.a = this.b;
			if (this.HasEditorsControlStyle)
			{
				this.a.a(this.EditorsControlStyle);
			}
			else
			{
				this.a.a(this.a);
			}
			base.Controls.Add(this.a);
			GridEXFormatStyle gridEXFormatStyle = this.a(null);
			GridEXFormatStyle a_ = gridEXFormatStyle.a(A_1.a.CellStyle);
			object obj = A_1.a();
			if ((A_1.a.FilterEditType == FilterEditType.SameAsEditType && A_1.a.EditType == EditType.Custom) || A_1.a.FilterEditType == FilterEditType.Custom)
			{
				GridEXFormatStyle gridEXFormatStyle2 = this.f(A_1);
				if (gridEXFormatStyle2.Font == null)
				{
					gridEXFormatStyle2.Font = (Font)gridEXFormatStyle2.a(this.Font).Clone();
				}
				InitCustomEditEventArgs initCustomEditEventArgs = new InitCustomEditEventArgs(this.b, A_1.a, gridEXFormatStyle2, obj, A_2);
				this.OnInitCustomEdit(initCustomEditEventArgs);
				this.a.a(this, A_1.a, gridEXFormatStyle2, obj, this.a, false, initCustomEditEventArgs.EditControl);
			}
			else
			{
				this.a.a(this, A_1.a, a_, obj, this.a, A_3, null);
			}
			this.aD();
			if (A_3 && A_4)
			{
				this.ay();
				return;
			}
			this.j(true);
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x0001AA15 File Offset: 0x00018C15
		internal new GridEXValueListItemCollection b(GridEXColumn A_1)
		{
			if (A_1.Table != this.RootTable)
			{
				return null;
			}
			return (GridEXValueListItemCollection)this.a.GetNonDuplicatedList(A_1.Table, A_1, true);
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x0001AA40 File Offset: 0x00018C40
		private new void a(object A_1, JNSU A_2)
		{
			if (A_1 == this.a)
			{
				this.b(null);
				if (this.b.RowType != RowType.FilterRow)
				{
					this.OnDropDownHide(new DropDownHideEventArgs(this.a.c(), A_2.a()));
					return;
				}
				this.OnDropDownHide(new DropDownHideEventArgs(this.a.c(), A_2.a()));
				switch (this.a)
				{
				case FilterRowUpdateMode.Default:
					if (A_2.a())
					{
						this.aC();
						this.m(false);
						this.a(false, '\0', false);
						return;
					}
					break;
				case FilterRowUpdateMode.WhenReturnKeyIsPressed:
					break;
				case FilterRowUpdateMode.WhenValueChanges:
					this.aA();
					break;
				default:
					return;
				}
			}
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x0001AAE8 File Offset: 0x00018CE8
		private void aA()
		{
			if (this.a == FilterRowUpdateMode.WhenReturnKeyIsPressed)
			{
				return;
			}
			this.b = this.CurrentColumn;
			int num = -1;
			int selectionLength = -1;
			if (this.EditTextBox != null)
			{
				num = this.EditTextBox.SelectionStart;
				selectionLength = this.EditTextBox.SelectionLength;
			}
			this.m(false);
			this.CurrentColumn = this.b;
			this.b = null;
			this.aH();
			if (num >= 0 && this.EditTextBox != null)
			{
				this.EditTextBox.SelectionStart = num;
				this.EditTextBox.SelectionLength = selectionLength;
			}
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x0001AB74 File Offset: 0x00018D74
		private new void a(object A_1, MouseEventArgs A_2)
		{
			base.OnMouseDown(JNSDI.a((Control)A_1, this, A_2));
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x0001AB89 File Offset: 0x00018D89
		private new void b(object A_1, MouseEventArgs A_2)
		{
			if (!base.IsHandleCreated)
			{
				return;
			}
			base.OnMouseUp(JNSDI.a((Control)A_1, this, A_2));
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x0001ABA7 File Offset: 0x00018DA7
		private void c(object A_1, MouseEventArgs A_2)
		{
			base.OnMouseMove(JNSDI.a((Control)A_1, this, A_2));
		}

		// Token: 0x060001EA RID: 490 RVA: 0x0001ABBC File Offset: 0x00018DBC
		private void d(object A_1, MouseEventArgs A_2)
		{
			base.OnMouseClick(JNSDI.a((Control)A_1, this, A_2));
		}

		// Token: 0x060001EB RID: 491 RVA: 0x0001ABD1 File Offset: 0x00018DD1
		private void e(object A_1, MouseEventArgs A_2)
		{
			base.OnMouseDoubleClick(JNSDI.a((Control)A_1, this, A_2));
		}

		// Token: 0x060001EC RID: 492 RVA: 0x0001ABE6 File Offset: 0x00018DE6
		private void e(object A_1, EventArgs A_2)
		{
			base.OnClick(A_2);
		}

		// Token: 0x060001ED RID: 493 RVA: 0x0001ABF0 File Offset: 0x00018DF0
		private void f(object A_1, EventArgs A_2)
		{
			Point point = base.PointToClient(Control.MousePosition);
			GridEXRow gridEXRow = null;
			switch (this.HitTest(point.X, point.Y))
			{
			case GridArea.RowHeader:
			case GridArea.CardCaption:
			case GridArea.CardColumnHeader:
			case GridArea.Cell:
			case GridArea.GroupRow:
			case GridArea.GroupTotalRow:
			case GridArea.TotalRow:
			case GridArea.NewRowCell:
			case GridArea.FilterRow:
			case GridArea.GroupIndent:
			case GridArea.PreviewRow:
			case GridArea.CellButton:
			{
				int num = this.RowPositionFromPoint(point.X, point.Y);
				if (num != -3)
				{
					gridEXRow = this.GetRow(num);
				}
				break;
			}
			}
			base.OnDoubleClick(A_2);
			if (gridEXRow != null)
			{
				this.OnRowDoubleClick(new RowActionEventArgs(gridEXRow));
			}
		}

		// Token: 0x060001EE RID: 494 RVA: 0x0001ACAC File Offset: 0x00018EAC
		private void h(JNSN A_1)
		{
			if (A_1.a == LayoutItemType.CellColumnButton)
			{
				GridEXRow gridEXRow = A_1.a.GridEXRow;
				if (gridEXRow != null)
				{
					this.OnColumnButtonClick(new ColumnActionEventArgs(A_1.a));
					return;
				}
			}
			else
			{
				if (A_1.a == LayoutItemType.FilterClearButton)
				{
					this.a(A_1.a, A_1.a.GridEXRow);
					return;
				}
				if (A_1.a == LayoutItemType.FilterRowDropDown)
				{
					GridEXValueListItemCollection gridEXValueListItemCollection = this.c(A_1.a);
					this.a = new JNSW();
					this.a.a(gridEXValueListItemCollection);
					this.a.c = gridEXValueListItemCollection.Count;
					ImageList imageList = new ImageList();
					imageList.ImageSize = new Size(16, 16);
					this.a.a(imageList);
					this.a.a(gridEXValueListItemCollection[A_1.a.FilterRowComparison]);
					Rectangle a_ = this.a(A_1.a(), A_1.e);
					a_.Location = base.PointToScreen(a_.Location);
					this.a.a(a_, this);
					JNSDI.a(this.a, true);
				}
			}
		}

		// Token: 0x060001EF RID: 495 RVA: 0x0001ADD0 File Offset: 0x00018FD0
		private new void a(GridEXColumn A_1, GridEXRow A_2)
		{
			this.aC();
			this.Row = -2;
			if (A_1.FilterRowComparison == ConditionOperator.NotIsEmpty || A_1.FilterRowComparison == ConditionOperator.IsEmpty)
			{
				A_2.Cells[A_1].DataChanged = true;
			}
			A_1.ResetFilterRowComparison();
			this.b.Cells[A_1].a(null, true);
			this.m(true);
			try
			{
				this.Row = -2;
			}
			catch
			{
			}
			if (A_2 != null)
			{
				this.OnClearFilterButtonClick(new ColumnActionEventArgs(A_1));
			}
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x0001AE64 File Offset: 0x00019064
		private GridEXValueListItemCollection c(GridEXColumn A_1)
		{
			GridEXValueListItemCollection gridEXValueListItemCollection = new GridEXValueListItemCollection();
			gridEXValueListItemCollection.Add(DBNull.Value, this.a[GridEXBuiltInText.FilterRowConditionClear], JNSDI.a(JNSCD.I(), Color.Magenta));
			gridEXValueListItemCollection.Add(ConditionOperator.Equal, this.a[GridEXBuiltInText.FilterRowConditionEqual]);
			gridEXValueListItemCollection.Add(ConditionOperator.NotEqual, this.a[GridEXBuiltInText.FilterRowConditionNotEqual]);
			if (A_1.ColumnType != ColumnType.CheckBox && A_1.DataTypeCode != TypeCode.Boolean)
			{
				if (A_1.CompareTarget == ColumnCompareTarget.Text || A_1.DataTypeCode == TypeCode.String)
				{
					gridEXValueListItemCollection.Add(ConditionOperator.BeginsWith, this.a[GridEXBuiltInText.FilterRowConditionBeginsWith]);
					gridEXValueListItemCollection.Add(ConditionOperator.EndsWith, this.a[GridEXBuiltInText.FilterRowConditionEndsWith]);
					gridEXValueListItemCollection.Add(ConditionOperator.Contains, this.a[GridEXBuiltInText.FilterRowConditionContains]);
				}
				else
				{
					gridEXValueListItemCollection.Add(ConditionOperator.GreaterThan, this.a[GridEXBuiltInText.FilterRowConditionGreaterThan]);
					gridEXValueListItemCollection.Add(ConditionOperator.GreaterThanOrEqualTo, this.a[GridEXBuiltInText.FilterRowConditionGreaterThanOrEqual]);
					gridEXValueListItemCollection.Add(ConditionOperator.LessThan, this.a[GridEXBuiltInText.FilterRowConditionLessThan]);
					gridEXValueListItemCollection.Add(ConditionOperator.LessThanOrEqualTo, this.a[GridEXBuiltInText.FilterRowConditionLessThanOrEqual]);
				}
			}
			gridEXValueListItemCollection.Add(ConditionOperator.IsEmpty, this.a[GridEXBuiltInText.FilterRowConditionIsEmpty]);
			gridEXValueListItemCollection.Add(ConditionOperator.NotIsEmpty, this.a[GridEXBuiltInText.FilterRowConditionNotIsEmpty]);
			foreach (object obj in ((IEnumerable)gridEXValueListItemCollection))
			{
				GridEXValueListItem gridEXValueListItem = (GridEXValueListItem)obj;
				if (gridEXValueListItem.Value != DBNull.Value)
				{
					gridEXValueListItem.Image = JNSN.a((ConditionOperator)gridEXValueListItem.Value);
				}
			}
			return gridEXValueListItemCollection;
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x0001B054 File Offset: 0x00019254
		void JNSC.OnComputeRows()
		{
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x0001B058 File Offset: 0x00019258
		void JNSC.OnDropListHide(bool cancel)
		{
			if (this.a != null)
			{
				this.a.c(cancel);
				if (!cancel)
				{
					GridEXValueListItem gridEXValueListItem = this.a.k();
					if (gridEXValueListItem.Value == DBNull.Value)
					{
						this.a(this.a, this.a);
					}
					else
					{
						EditType editType = JNSD.a(this.a);
						if (editType == EditType.CheckBox && this.a.Cells[this.a].Value == null && this.a != null)
						{
							this.a.a(false);
						}
						this.a.FilterRowComparison = (ConditionOperator)gridEXValueListItem.Value;
						this.a.Cells[this.a].DataChanged = true;
						this.aA();
					}
				}
				this.Cursor = Cursors.Default;
				this.a.Dispose();
				this.a = null;
			}
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x0001B14C File Offset: 0x0001934C
		internal void g(bool A_1)
		{
			RowCheckState checkState = this.b.CheckState;
			if (this.RowCheckStateBehavior == RowCheckStateBehavior.CheckStateDependsOnChild)
			{
				RowCheckState rowCheckState = RowCheckState.Checked;
				if (!A_1)
				{
					rowCheckState = RowCheckState.Unchecked;
				}
				if (!this.a(this.b, CheckStateChangeType.RowChange, checkState, rowCheckState))
				{
					this.i(this.b);
					return;
				}
				this.b.CheckState = rowCheckState;
				this.i(this.b);
			}
			else
			{
				RowCheckState a_ = RowCheckState.Unchecked;
				if (A_1)
				{
					a_ = RowCheckState.Checked;
				}
				if (!this.a(this.b, CheckStateChangeType.RowChange, checkState, a_))
				{
					this.i(this.b);
					return;
				}
				this.b.IsChecked = A_1;
			}
			this.OnRowCheckStateChanged(new RowCheckStateChangeEventArgs(this.b, CheckStateChangeType.RowChange, checkState, this.b.CheckState));
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x0001B1FC File Offset: 0x000193FC
		private void g(object A_1, EventArgs A_2)
		{
			if (this.a != null && this.b != null)
			{
				if (this.a.ActAsSelector)
				{
					object obj = this.a.k();
					bool a_ = false;
					if (obj is RowCheckState)
					{
						if ((RowCheckState)obj == RowCheckState.Checked)
						{
							a_ = true;
						}
					}
					else
					{
						a_ = (bool)obj;
					}
					this.g(a_);
				}
				else
				{
					this.EnsureVisible();
					if (!this.b.a())
					{
						if (this.b.RowType == RowType.NewRecord && this.b.Table.a() == NewRowPosition.BottomRow)
						{
							((JanusNewDataRow)this.b.a()).AddExtraNewRow();
							base.Invalidate();
							base.Update();
							this.j(true);
						}
						if (this.b.RowType != RowType.FilterRow)
						{
							this.b.Cells[this.a].DataChanged = true;
							this.OnFirstChange(new RowActionEventArgs(this.b));
						}
						this.f(this.b);
					}
					this.b.Cells[this.a].DataChanged = true;
				}
				if (this.b.RowType != RowType.FilterRow)
				{
					this.OnCellValueChanged(new ColumnActionEventArgs(this.a));
					return;
				}
				if (this.a == FilterRowUpdateMode.WhenValueChanges)
				{
					this.aA();
				}
			}
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x0001B354 File Offset: 0x00019554
		private new void a(object A_1, KeyEventArgs A_2)
		{
			this.w = true;
			this.OnKeyDown(A_2);
			this.w = false;
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x0001B36B File Offset: 0x0001956B
		private new void b(object A_1, KeyEventArgs A_2)
		{
			this.w = true;
			this.OnKeyUp(A_2);
			this.w = false;
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x0001B382 File Offset: 0x00019582
		private new void a(object A_1, KeyPressEventArgs A_2)
		{
			this.w = true;
			this.OnKeyPress(A_2);
			this.w = false;
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x0001B39C File Offset: 0x0001959C
		public void Delete()
		{
			if (this.a.Count > 0)
			{
				long num = DateTime.Now.Ticks;
				int num2 = this.Row;
				this.a.Sort();
				ArrayList arrayList = new ArrayList(this.a.Count);
				foreach (object obj in ((IEnumerable)this.a))
				{
					GridEXSelectedItem gridEXSelectedItem = (GridEXSelectedItem)obj;
					if (gridEXSelectedItem.a is JanusDataRow && gridEXSelectedItem.Table.k())
					{
						arrayList.Add(gridEXSelectedItem.a);
						if (gridEXSelectedItem.Position >= 0 && gridEXSelectedItem.Position < num2)
						{
							num2 = gridEXSelectedItem.Position;
						}
					}
				}
				if (arrayList.Count == 0)
				{
					return;
				}
				CancelEventArgs cancelEventArgs = new CancelEventArgs(false);
				this.OnDeletingRecords(cancelEventArgs);
				if (cancelEventArgs.Cancel)
				{
					return;
				}
				int num3 = 0;
				this.u = true;
				this.v = false;
				try
				{
					arrayList.Reverse();
					if (this.b)
					{
						this.a.PositionChanged -= this.a;
					}
					for (int i = 0; i < arrayList.Count; i++)
					{
						JanusDataRow janusDataRow = (JanusDataRow)arrayList[i];
						if (janusDataRow.CanDelete())
						{
							GridEXRow gridEXRow = this.g(janusDataRow);
							gridEXRow.b(false);
							RowActionCancelEventArgs rowActionCancelEventArgs = new RowActionCancelEventArgs(gridEXRow);
							this.OnDeletingRecord(rowActionCancelEventArgs);
							if (!rowActionCancelEventArgs.Cancel)
							{
								janusDataRow.Delete();
								num3++;
							}
						}
					}
				}
				catch (Exception a_)
				{
					this.a(a_, true);
				}
				finally
				{
					num = DateTime.Now.Ticks - num;
					if (num2 < this.RecordCount)
					{
						this.y = num2;
					}
					else
					{
						this.y = num2 - 1;
					}
					if (this.b)
					{
						this.a.PositionChanged += this.a;
					}
					this.u = false;
					if (num2 < this.RowCount)
					{
						this.m(num2);
					}
					else
					{
						this.m(num2 - 1);
					}
				}
				this.v = true;
				if (num3 > 0)
				{
					this.OnRecordsDeleted(EventArgs.Empty);
					this.EnsureVisible();
					this.OnSelectionChanged(EventArgs.Empty);
				}
				this.Refresh();
			}
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x0001B5FC File Offset: 0x000197FC
		protected override void OnValidating(CancelEventArgs e)
		{
			this.x = true;
			EditMode editMode = this.EditMode;
			if (!this.aC())
			{
				e.Cancel = true;
			}
			if (!e.Cancel && this.U)
			{
				if (this.DataChanged)
				{
					if (!this.UpdateData())
					{
						this.EditMode = editMode;
						e.Cancel = true;
					}
				}
				else if (this.b != null && this.b.RowType == RowType.FilterRow)
				{
					this.UpdateData();
				}
			}
			base.OnValidating(e);
			if (!e.Cancel)
			{
				this.i(false);
			}
			this.x = false;
		}

		// Token: 0x060001FA RID: 506 RVA: 0x0001B694 File Offset: 0x00019894
		private new void a(Exception A_1, bool A_2)
		{
			if (this.y)
			{
				ErrorEventArgs errorEventArgs = new ErrorEventArgs(A_1);
				errorEventArgs.DisplayErrorMessage = A_2;
				this.OnError(errorEventArgs);
				if (errorEventArgs.DisplayErrorMessage)
				{
					bool containsFocus = base.ContainsFocus;
					MessageBox.Show(errorEventArgs.ErrorMessage);
					if (containsFocus)
					{
						JNSDI.a(this);
						return;
					}
				}
			}
			else if (A_2)
			{
				throw A_1;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060001FB RID: 507 RVA: 0x0001B6E8 File Offset: 0x000198E8
		// (set) Token: 0x060001FC RID: 508 RVA: 0x0001B6F0 File Offset: 0x000198F0
		[Description("Indicates whether the Error event should be raised when an exception occurs.")]
		[DefaultValue(true)]
		public bool EventErrorHandling
		{
			get
			{
				return this.y;
			}
			set
			{
				this.y = value;
			}
		}

		// Token: 0x060001FD RID: 509 RVA: 0x0001B6F9 File Offset: 0x000198F9
		private void h(object A_1, EventArgs A_2)
		{
			this.E();
		}

		// Token: 0x060001FE RID: 510 RVA: 0x0001B701 File Offset: 0x00019901
		private void i(object A_1, EventArgs A_2)
		{
			this.F();
		}

		// Token: 0x060001FF RID: 511 RVA: 0x0001B709 File Offset: 0x00019909
		private bool v(int A_1)
		{
			return this.c(A_1, this.a);
		}

		// Token: 0x06000200 RID: 512 RVA: 0x0001B718 File Offset: 0x00019918
		private bool d(GridEXColumn A_1)
		{
			return this.c(this.b.Position, A_1);
		}

		// Token: 0x06000201 RID: 513 RVA: 0x0001B72C File Offset: 0x0001992C
		private bool l(int A_1, int A_2)
		{
			GridEXColumn a_ = null;
			GridEXRow gridEXRow;
			if (A_1 < -2 || (A_1 == -1 && !this.al()))
			{
				gridEXRow = null;
			}
			else if (A_1 == this.aw())
			{
				gridEXRow = this.g(this.a.a());
			}
			else if (A_1 > this.RowCount - 1)
			{
				gridEXRow = null;
			}
			else
			{
				gridEXRow = this.g(this.a.a(A_1));
			}
			if (gridEXRow != null && A_2 >= 0 && A_2 < gridEXRow.Table.Columns.Count)
			{
				GridEXColumn gridEXColumn = this.d(gridEXRow);
				if (gridEXColumn != null)
				{
					if (A_2 < gridEXColumn.Position)
					{
						GridEXColumn columnInPosition = gridEXRow.Table.Columns.GetColumnInPosition(A_2);
						bool flag = columnInPosition.Visible;
						if (columnInPosition.ColumnSet != null && !columnInPosition.ColumnSet.Visible)
						{
							flag = false;
						}
						if (!GridEX.c(gridEXRow, columnInPosition) || !flag)
						{
							return this.l(A_1, A_2 + 1);
						}
						a_ = columnInPosition;
					}
					else
					{
						a_ = gridEXColumn;
					}
				}
			}
			else
			{
				a_ = null;
			}
			return this.c(A_1, a_);
		}

		// Token: 0x06000202 RID: 514 RVA: 0x0001B81C File Offset: 0x00019A1C
		private new bool a(JNSN A_1, bool A_2)
		{
			if (A_1 == null || A_1.a.GridEXRow == null || A_1.a.GridEXRow.a() == null)
			{
				return true;
			}
			if (A_1.a.GridEXRow.RowType == RowType.FilterRow)
			{
				return this.a(-2, A_1.a, A_2);
			}
			if (A_1.a == LayoutItemType.SelfReferencingExpandBox)
			{
				return this.c(A_1.a.GridEXRow.Position, null);
			}
			if (A_1.a != LayoutItemType.GroupHeaderRow)
			{
				return this.a(A_1.a.GridEXRow.Position, A_1.a, A_2);
			}
			return this.c(A_1.a.GridEXRow.Position, null);
		}

		// Token: 0x06000203 RID: 515 RVA: 0x0001B8D9 File Offset: 0x00019AD9
		internal bool aB()
		{
			return this.z;
		}

		// Token: 0x06000204 RID: 516 RVA: 0x0001B8E1 File Offset: 0x00019AE1
		internal void h(bool A_1)
		{
			this.z = A_1;
		}

		// Token: 0x06000205 RID: 517 RVA: 0x0001B8EA File Offset: 0x00019AEA
		private bool c(int A_1, GridEXColumn A_2)
		{
			return this.a(A_1, A_2, false);
		}

		// Token: 0x06000206 RID: 518 RVA: 0x0001B8F8 File Offset: 0x00019AF8
		private static bool c(GridEXRow A_0, GridEXColumn A_1)
		{
			if (A_0 == null || A_1 == null || !A_1.Selectable || !A_1.Visible)
			{
				return false;
			}
			if (A_1.Table != null && A_1.Table.CellLayoutMode == CellLayoutMode.UseColumnSets && (A_1.a == null || !A_1.ColumnSet.Visible))
			{
				return false;
			}
			switch (A_0.RowType)
			{
			case RowType.Record:
				return (A_1.SelectableCells & SelectableCells.RowCells) != SelectableCells.None;
			case RowType.NewRecord:
				return (A_1.SelectableCells & SelectableCells.NewRowCells) != SelectableCells.None;
			case RowType.GroupHeader:
				return true;
			case RowType.GroupFooter:
				return (A_1.SelectableCells & SelectableCells.GroupTotalRowCells) != SelectableCells.None;
			case RowType.TotalRow:
				return (A_1.SelectableCells & SelectableCells.TotalRowCells) != SelectableCells.None;
			case RowType.FilterRow:
				return (A_1.SelectableCells & SelectableCells.FilterRowCells) != SelectableCells.None;
			default:
				return false;
			}
		}

		// Token: 0x06000207 RID: 519 RVA: 0x0001B9C0 File Offset: 0x00019BC0
		private new bool a(int A_1, GridEXColumn A_2, bool A_3)
		{
			GridEXRow gridEXRow = this.j(A_1);
			GridEXColumn gridEXColumn;
			if (A_2 != null && gridEXRow != null)
			{
				if (gridEXRow != null && A_2.Table == gridEXRow.Table)
				{
					gridEXColumn = A_2;
					if (!GridEX.c(gridEXRow, gridEXColumn))
					{
						if (A_2.Table.CellLayoutMode == CellLayoutMode.UseColumns)
						{
							return this.l(A_1, gridEXColumn.b);
						}
						return this.l(A_1, gridEXColumn.c);
					}
				}
				else
				{
					gridEXColumn = GridEX.e(gridEXRow);
				}
				if (gridEXColumn != null && this.a != View.TableView && !JNSEE.a(gridEXRow.a()).b())
				{
					gridEXColumn = null;
				}
			}
			else
			{
				gridEXColumn = null;
			}
			if (gridEXRow == this.b && gridEXColumn == this.a)
			{
				return true;
			}
			if (this.b != null && this.b == this.a && gridEXRow != this.b && this.a == FilterRowUpdateMode.WhenReturnKeyIsPressed && this.b.a())
			{
				return false;
			}
			CurrentCellChangingEventArgs currentCellChangingEventArgs = new CurrentCellChangingEventArgs(gridEXRow, gridEXColumn, false);
			if (!this.ab)
			{
				this.OnCurrentCellChanging(currentCellChangingEventArgs);
			}
			if (currentCellChangingEventArgs.Cancel)
			{
				return false;
			}
			if (!this.aC())
			{
				return false;
			}
			if (this.l != -1)
			{
				gridEXColumn = null;
			}
			if (gridEXRow != this.b)
			{
				if (!this.UpdateData())
				{
					return false;
				}
				if (!this.s(A_1) && A_1 != -3)
				{
					A_1 = this.RowCount - 1;
				}
				if (A_1 != -3)
				{
					if (gridEXRow == null || gridEXRow.a() == null || gridEXRow.Position != A_1 || gridEXRow.a().DataSourceManager == null || !gridEXRow.IsVisible)
					{
						gridEXRow = this.j(A_1);
					}
					else if (gridEXRow.a() is JanusTotalRow)
					{
						gridEXRow = this.j(A_1);
					}
					this.f(this.b);
					this.c(gridEXRow);
					this.f(this.b);
				}
				else
				{
					this.f(this.b);
					this.c(null);
				}
			}
			else if (this.a != gridEXColumn)
			{
				this.f(this.b);
			}
			this.aC();
			if (this.b != null && gridEXColumn != null && this.b.Table == gridEXColumn.Table)
			{
				this.a = gridEXColumn;
			}
			else
			{
				this.a = null;
			}
			if (gridEXRow != null)
			{
				if (gridEXRow.Position == -1)
				{
					gridEXRow = this.b;
				}
				if (this.a != null && this.z)
				{
					JanusDataRow janusDataRow = JNSEE.a(gridEXRow.a());
					int num = -1;
					if (janusDataRow != null)
					{
						num = janusDataRow.DataRowIndex;
					}
					else if (this.a.Count > 0)
					{
						num = 0;
					}
					if (num != -1 && this.a.Position != num)
					{
						this.A = true;
						if (gridEXRow.a().ParentCollection != null)
						{
							try
							{
								this.a.Position = num;
							}
							catch (Exception a_)
							{
								this.a(a_, true);
								this.A = false;
								this.a(this.a, EventArgs.Empty);
							}
						}
						this.A = false;
					}
				}
			}
			if (this.b != null && this.b.RowType == RowType.FilterRow && this.a == FilterRowUpdateMode.Default)
			{
				this.UpdateData();
			}
			this.EnsureVisible();
			if (this.B)
			{
				if (this.a != A_2)
				{
					A_3 = false;
				}
				this.a(A_3, '\0', false);
			}
			if (!this.ab)
			{
				this.OnCurrentCellChanged(EventArgs.Empty);
			}
			return true;
		}

		// Token: 0x06000208 RID: 520 RVA: 0x0001BCF4 File Offset: 0x00019EF4
		private bool aC()
		{
			return this.i(true);
		}

		// Token: 0x06000209 RID: 521 RVA: 0x0001BD00 File Offset: 0x00019F00
		private bool i(bool A_1)
		{
			if (this.a != null && this.b == null)
			{
				JNSD jnsd = this.a;
				this.c = jnsd;
				this.a = null;
				if (this.b != null && this.b.a() != null && this.a != null)
				{
					jnsd.d(false);
					GridEXColumn gridEXColumn = this.a;
					object obj = null;
					bool flag = false;
					bool flag2 = false;
					Exception ex = null;
					if (this.CurrentColumn.ActAsSelector)
					{
						A_1 = false;
					}
					if (jnsd.m() == EditType.Custom)
					{
						EndCustomEditEventArgs endCustomEditEventArgs = new EndCustomEditEventArgs(this.b, jnsd.c(), jnsd.p(), jnsd.n());
						endCustomEditEventArgs.CancelUpdate = !A_1;
						this.OnEndCustomEdit(endCustomEditEventArgs);
						if (endCustomEditEventArgs.DataChanged)
						{
							this.g(jnsd, EventArgs.Empty);
						}
						if (endCustomEditEventArgs.CancelUpdate && A_1)
						{
							this.a = jnsd;
							this.c = null;
							JNSDI.a(this.a);
							return false;
						}
						flag = endCustomEditEventArgs.DataChanged;
						obj = endCustomEditEventArgs.Value;
					}
					else if (jnsd.l() && A_1)
					{
						bool flag3 = false;
						if (A_1)
						{
							MaskEdit maskEdit = jnsd.o();
							if (maskEdit != null && !maskEdit.IsTextValid())
							{
								InputMaskErrorEventArgs inputMaskErrorEventArgs = new InputMaskErrorEventArgs(jnsd.c(), maskEdit.Text, InputMaskErrorAction.CancelUpdate);
								this.OnInputMaskError(inputMaskErrorEventArgs);
								switch (inputMaskErrorEventArgs.Action)
								{
								case InputMaskErrorAction.CancelUpdate:
									this.a = jnsd;
									JNSDI.a(this.a);
									return false;
								case InputMaskErrorAction.DiscardChanges:
									A_1 = false;
									break;
								case InputMaskErrorAction.ContinueUpdate:
									obj = inputMaskErrorEventArgs.Text;
									flag3 = true;
									break;
								}
							}
						}
						if (A_1 && jnsd.c().LimitToList && jnsd.q() && this.b.RowType != RowType.FilterRow)
						{
							if (jnsd.c().MultipleValues)
							{
								if (!(jnsd.k() is IList))
								{
									goto IL_332;
								}
								IList list = (IList)jnsd.k();
								ILookUpTable lookUpTable;
								if (jnsd.c().HasValueList)
								{
									if (jnsd.c().EditValueList != null)
									{
										lookUpTable = jnsd.c().EditValueList;
									}
									else
									{
										lookUpTable = jnsd.c().ValueList;
									}
								}
								else
								{
									lookUpTable = jnsd.c().DropDown;
								}
								using (IEnumerator enumerator = list.GetEnumerator())
								{
									while (enumerator.MoveNext())
									{
										object obj2 = enumerator.Current;
										string text = string.Concat(obj2);
										if (lookUpTable != null && lookUpTable.GetItemFromValue(obj2) == null)
										{
											NotInListEventArgs notInListEventArgs = new NotInListEventArgs(jnsd.c(), text, true);
											this.OnNotInList(notInListEventArgs);
											if (notInListEventArgs.Cancel)
											{
												this.a = jnsd;
												this.c = null;
												JNSDI.a(this.a);
												return false;
											}
											jnsd.v();
										}
									}
									goto IL_332;
								}
							}
							string text2 = global::a.a("");
							if (jnsd.k() != null)
							{
								text2 = JNSDI.a(jnsd.k());
							}
							NotInListEventArgs notInListEventArgs2 = new NotInListEventArgs(jnsd.c(), text2, true);
							this.OnNotInList(notInListEventArgs2);
							if (notInListEventArgs2.Cancel)
							{
								this.a = jnsd;
								this.c = null;
								this.a.Select();
								return false;
							}
							jnsd.v();
						}
						IL_332:
						if (!flag3)
						{
							obj = jnsd.k();
							NumericEdit numericEdit = jnsd.t() as NumericEdit;
							if (numericEdit != null && numericEdit.a())
							{
								obj = numericEdit.Text;
							}
							if (this.b.RowType == RowType.FilterRow && jnsd.c().CompareTarget == ColumnCompareTarget.Text && !jnsd.c().MultipleValues && jnsd.p() != null)
							{
								obj = jnsd.p().Text;
							}
						}
						object obj3 = null;
						try
						{
							Type type = jnsd.c().Type;
							if (this.b.RowType == RowType.FilterRow && jnsd.c().CompareTarget == ColumnCompareTarget.Text)
							{
								type = typeof(string);
							}
							if (!jnsd.c().MultipleValues)
							{
								if (obj != null && obj != DBNull.Value && obj.GetType() != type)
								{
									string text3 = obj as string;
									if (text3 != null)
									{
										if (text3.Length == 0)
										{
											obj3 = jnsd.c().b(this.b.DataRow);
										}
										else
										{
											if (type == typeof(DateTime))
											{
												try
												{
													obj3 = DateTime.ParseExact((string)obj, jnsd.c().FormatString, CultureInfo.CurrentCulture, DateTimeStyles.AllowLeadingWhite | DateTimeStyles.AllowTrailingWhite | DateTimeStyles.AllowInnerWhite | DateTimeStyles.NoCurrentDateDefault);
													goto IL_4EE;
												}
												catch
												{
													obj3 = DateTime.Parse((string)obj, null, DateTimeStyles.AllowLeadingWhite | DateTimeStyles.AllowTrailingWhite | DateTimeStyles.AllowInnerWhite | DateTimeStyles.NoCurrentDateDefault);
													goto IL_4EE;
												}
											}
											obj3 = JNSDI.a(text3, type, JNSDI.a());
										}
									}
									else if (type.IsAssignableFrom(obj.GetType()))
									{
										obj3 = obj;
									}
									else
									{
										obj3 = JNSDI.a(obj, type);
										if (obj3 == null && obj != null)
										{
											obj3 = Convert.ChangeType(obj, type);
										}
									}
								}
								else if (obj == null)
								{
									obj3 = jnsd.c().b(this.b.DataRow);
								}
								else
								{
									obj3 = obj;
								}
							}
							else
							{
								obj3 = obj;
							}
							IL_4EE:;
						}
						catch (Exception ex2)
						{
							ex = ex2;
						}
						if (obj3 == null)
						{
							obj3 = this.CurrentColumn.b(this.b.DataRow);
						}
						ParseEditValueEventArgs parseEditValueEventArgs = new ParseEditValueEventArgs(this.b, jnsd.c(), obj3, obj);
						parseEditValueEventArgs.ParseException = ex;
						this.OnParseEditValue(parseEditValueEventArgs);
						obj = parseEditValueEventArgs.ConvertedValue;
						ex = parseEditValueEventArgs.ParseException;
						flag = true;
					}
					if (flag && A_1)
					{
						string text4 = obj as string;
						if (text4 != null && text4.Length == 0)
						{
							obj = gridEXColumn.b(this.b.DataRow);
						}
						UpdatingCellEventArgs updatingCellEventArgs = new UpdatingCellEventArgs(jnsd.c(), jnsd.n(), obj);
						if (this.b.RowType != RowType.FilterRow)
						{
							this.a = updatingCellEventArgs;
							this.OnUpdatingCell(updatingCellEventArgs);
							this.a = null;
							if (updatingCellEventArgs.Value != null && !updatingCellEventArgs.Value.Equals(obj))
							{
								ex = null;
							}
						}
						if (!updatingCellEventArgs.Cancel)
						{
							if (this.a == UpdateMode.CellUpdate && this.b.RowType != RowType.FilterRow)
							{
								if (ex == null)
								{
									try
									{
										if (!this.b.h && (this.b.RowType == RowType.Record || this.b.RowType == RowType.NewRecord))
										{
											this.aI();
											this.b.g();
										}
										if (gridEXColumn.BoundMode != ColumnBoundMode.UnboundFetch)
										{
											this.b.Cells[gridEXColumn].Value = updatingCellEventArgs.Value;
											this.b.Cells[gridEXColumn.Index].a(this.b.Cells[gridEXColumn].Value, true);
											this.b.h();
											this.b.Cells[gridEXColumn.Index].c();
										}
										else
										{
											this.b.Cells[gridEXColumn.Index].a(updatingCellEventArgs.Value, true);
										}
									}
									catch (Exception ex3)
									{
										ex = ex3;
									}
								}
								if (ex != null && gridEXColumn != null)
								{
									switch (gridEXColumn.a())
									{
									case InvalidValueAction.DiscardChanges:
										this.a(ex, false);
										break;
									case InvalidValueAction.DiscardChangesAndShowErrorMessage:
										this.a(ex, true);
										break;
									case InvalidValueAction.CancelUpdate:
										this.a(ex, false);
										this.a = jnsd;
										this.c = null;
										return false;
									case InvalidValueAction.CancelUpdateAndShowErrorMessage:
										this.a(ex, true);
										this.a = jnsd;
										this.c = null;
										return false;
									}
								}
							}
							else
							{
								if (ex != null && this.a == UpdateMode.RowUpdate)
								{
									bool flag4 = false;
									switch (gridEXColumn.a())
									{
									case InvalidValueAction.DiscardChanges:
									case InvalidValueAction.Continue:
										this.a(ex, false);
										break;
									case InvalidValueAction.DiscardChangesAndShowErrorMessage:
									case InvalidValueAction.ContinueAndShowErrorMessage:
										this.a(ex, true);
										break;
									case InvalidValueAction.CancelUpdate:
										this.a(ex, false);
										flag4 = true;
										break;
									case InvalidValueAction.CancelUpdateAndShowErrorMessage:
										this.a(ex, true);
										flag4 = true;
										break;
									}
									if (flag4 && jnsd != null)
									{
										try
										{
											jnsd.a(updatingCellEventArgs.Value);
										}
										catch
										{
										}
										this.a = jnsd;
										this.c = null;
										JNSDI.a(this.a);
										return false;
									}
									flag2 = (jnsd.c().a() == InvalidValueAction.DiscardChanges || jnsd.c().a() == InvalidValueAction.DiscardChangesAndShowErrorMessage);
								}
								if (!flag2 || (this.b.RowType == RowType.FilterRow && this.a == FilterMode.Manual))
								{
									this.b.Cells[gridEXColumn.Index].a(updatingCellEventArgs.Value, true);
								}
							}
							if (this.b.RowType != RowType.FilterRow)
							{
								this.OnCellUpdated(new ColumnActionEventArgs(jnsd.c()));
							}
						}
						else if (jnsd != null)
						{
							try
							{
								jnsd.a(updatingCellEventArgs.Value);
							}
							catch
							{
							}
							this.a = jnsd;
							this.c = null;
							return false;
						}
					}
				}
				if (jnsd == null)
				{
					return true;
				}
				this.a = null;
				if (jnsd.m() == EditType.Custom)
				{
					jnsd.x();
				}
				if (this.b != null && this.b.RowType != RowType.FilterRow)
				{
					this.OnCellEdited(new ColumnActionEventArgs(jnsd.c()));
				}
				this.a(jnsd);
				if (base.ContainsFocus)
				{
					jnsd.Hide();
					JNSDI.a(this);
				}
				else
				{
					jnsd.Hide();
				}
				if (!this.x)
				{
					jnsd.A();
				}
				jnsd = null;
				this.c = null;
				if (this.a == null)
				{
					this.OnEditModeChanged(EventArgs.Empty);
				}
			}
			return true;
		}

		// Token: 0x0600020A RID: 522 RVA: 0x0001C6F4 File Offset: 0x0001A8F4
		private new void a(JNSD A_1)
		{
			if (A_1 != null)
			{
				A_1.GotFocus -= this.h;
				A_1.LostFocus -= this.i;
				A_1.MouseWheel -= this.f;
				A_1.d(new EventHandler(this.j));
				A_1.b(new JNSV(this.a));
				A_1.b(new EventHandler(this.g));
				A_1.KeyPress -= this.a;
				A_1.KeyDown -= this.a;
				A_1.KeyUp -= this.b;
				A_1.MouseDown -= this.a;
				A_1.MouseUp -= this.b;
				A_1.MouseMove -= this.c;
				A_1.MouseClick -= this.d;
				A_1.MouseDoubleClick -= this.e;
				A_1.Click -= this.e;
				A_1.DoubleClick -= this.f;
			}
		}

		// Token: 0x0600020B RID: 523 RVA: 0x0001C828 File Offset: 0x0001AA28
		private void aD()
		{
			if (this.a != null)
			{
				this.a.GotFocus += this.h;
				this.a.LostFocus += this.i;
				this.a.MouseWheel += this.f;
				this.a.c(new EventHandler(this.j));
				this.a.a(new JNSV(this.a));
				this.a.a(new EventHandler(this.g));
				this.a.KeyPress += this.a;
				this.a.KeyDown += this.a;
				this.a.KeyUp += this.b;
				this.a.MouseDown += this.a;
				this.a.MouseUp += this.b;
				this.a.MouseClick += this.d;
				this.a.MouseDoubleClick += this.e;
				this.a.MouseMove += this.c;
				this.a.Click += this.e;
				this.a.DoubleClick += this.f;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600020C RID: 524 RVA: 0x0001C9B0 File Offset: 0x0001ABB0
		// (set) Token: 0x0600020D RID: 525 RVA: 0x0001C9B8 File Offset: 0x0001ABB8
		[DefaultValue(false)]
		[Category("Behavior")]
		[Description("Indicates whether the control should enter into edit mode when a cell is selected.")]
		public bool AutoEdit
		{
			get
			{
				return this.B;
			}
			set
			{
				if (value != this.B)
				{
					this.B = value;
					if (this.B && this.a == null)
					{
						this.a(false, '\0', false);
					}
				}
			}
		}

		// Token: 0x0600020E RID: 526 RVA: 0x0001C9E4 File Offset: 0x0001ABE4
		private void aE()
		{
			if (this.b != null)
			{
				switch (this.b.RowType)
				{
				case RowType.Record:
				{
					int col = this.Col;
					GridEXRow gridEXRow = null;
					if (this.Row < this.RowCount - 1)
					{
						gridEXRow = this.GetRow(this.Row + 1);
					}
					if (this.UpdateData())
					{
						if (this.a == View.TableView)
						{
							if (gridEXRow != null && gridEXRow.a() != null && gridEXRow.a().DataSourceManager != null)
							{
								this.MoveTo(gridEXRow);
							}
							else
							{
								this.e(true);
							}
							this.Col = col;
							base.Update();
							return;
						}
						if (col == -1 && this.ExpandableCards)
						{
							this.b.Expanded = !this.b.Expanded;
							return;
						}
						this.e(true);
						this.Col = col;
						base.Update();
						return;
					}
					break;
				}
				case RowType.NewRecord:
					if (!this.aC())
					{
						return;
					}
					if (!this.DataChanged)
					{
						return;
					}
					if (this.Row != -1)
					{
						int col2 = this.Col;
						if (this.UpdateData() && this.b != null && this.b.Table.a() == NewRowPosition.BottomRow)
						{
							int num = this.Row + 1;
							if (this.s(num))
							{
								this.Row = num;
								return;
							}
							this.MoveLast();
							return;
						}
					}
					else
					{
						if (this.b != null)
						{
							this.aI();
						}
						object obj = this.b.DataRow;
						if (obj is DataRowView)
						{
							obj = ((DataRowView)obj).Row;
						}
						if (this.UpdateData())
						{
							switch (this.a)
							{
							case NewRowEnterKeyBehavior.Default:
							case NewRowEnterKeyBehavior.AddRowAndStayInCurrentCell:
							case NewRowEnterKeyBehavior.AddRowAndMoveToFirstCellInNewRow:
							{
								GridEXRow row = this.GetRow(obj);
								if (row != null)
								{
									JanusRow janusRow = row.a();
									bool flag = JNSEE.a(janusRow).a();
									if (!flag)
									{
										janusRow.EnsureVisible();
										this.EnsureVisible(janusRow.RowManagerPosition);
										JNSEE.a(janusRow).a(true);
										base.Invalidate();
										base.Update();
										JNSEE.a(janusRow).a(flag);
										base.Invalidate();
										base.Update();
									}
								}
								if (this.a == NewRowEnterKeyBehavior.AddRowAndMoveToFirstCellInNewRow)
								{
									this.Col = 0;
								}
								break;
							}
							case NewRowEnterKeyBehavior.AddRowAndMoveToAddedRow:
							{
								GridEXRow row = this.GetRow(obj);
								if (row != null)
								{
									this.MoveTo(row);
								}
								break;
							}
							}
						}
						if (this.B)
						{
							this.a(false, '\0', false);
							return;
						}
					}
					break;
				case RowType.GroupHeader:
					this.e(this.b.a());
					break;
				case RowType.GroupFooter:
				case RowType.TotalRow:
					break;
				case RowType.FilterRow:
					this.aC();
					this.m(true);
					return;
				default:
					return;
				}
			}
		}

		// Token: 0x0600020F RID: 527 RVA: 0x0001CC6C File Offset: 0x0001AE6C
		private void aF()
		{
			if (this.b != null && (this.b.RowType == RowType.Record || this.b.RowType == RowType.NewRecord))
			{
				if (this.EditMode == EditMode.EditOn)
				{
					bool flag = true;
					foreach (object obj in ((IEnumerable)this.b.Cells))
					{
						GridEXCell gridEXCell = (GridEXCell)obj;
						if (gridEXCell.DataChanged && gridEXCell.Column != this.a)
						{
							flag = false;
							break;
						}
					}
					ColumnActionCancelEventArgs columnActionCancelEventArgs = new ColumnActionCancelEventArgs(this.a, false);
					this.OnCancelingCellEdit(columnActionCancelEventArgs);
					if (columnActionCancelEventArgs.Cancel)
					{
						return;
					}
					if (flag)
					{
						RowActionCancelEventArgs rowActionCancelEventArgs = new RowActionCancelEventArgs(this.b);
						this.OnCancelingRowEdit(rowActionCancelEventArgs);
						if (rowActionCancelEventArgs.Cancel)
						{
							return;
						}
					}
					if (this.i(false))
					{
						if (this.b != null && this.a != null)
						{
							this.b.Cells[this.a].DataChanged = this.C;
						}
						this.b.d();
						if (!this.b.a())
						{
							int row = this.Row;
							int col = this.Col;
							this.A = true;
							this.b.b(false);
							this.b.CancelEdit();
							this.b = null;
							this.m(row);
							this.Col = col;
							this.n();
							this.A = false;
						}
						else
						{
							this.f(this.b);
						}
						this.f(this.b);
					}
					this.OnCellEditCanceled(new ColumnActionEventArgs(this.a));
					if (flag)
					{
						this.OnRowEditCanceled(new RowActionEventArgs(this.b));
					}
					if (this.AutoEdit)
					{
						this.a(false, '\0', false);
					}
				}
				else if (this.DataChanged)
				{
					RowActionCancelEventArgs rowActionCancelEventArgs2 = new RowActionCancelEventArgs(this.b);
					this.OnCancelingRowEdit(rowActionCancelEventArgs2);
					if (rowActionCancelEventArgs2.Cancel)
					{
						return;
					}
					if (this.b.h)
					{
						this.A = true;
						int row2 = this.Row;
						this.b.b(false);
						this.b.CancelEdit();
						this.b = null;
						this.m(row2);
						this.n();
						this.A = false;
					}
					else if (this.b.DataRow != null)
					{
						int row3 = this.Row;
						this.A = true;
						this.b.b(false);
						this.b.CancelEdit();
						this.b = null;
						this.m(row3);
						this.n();
						this.A = false;
					}
					this.DataChanged = false;
					this.OnRowEditCanceled(new RowActionEventArgs(this.b));
				}
				this.bd();
			}
		}

		// Token: 0x06000210 RID: 528 RVA: 0x0001CF40 File Offset: 0x0001B140
		private void aG()
		{
			if (this.a != null)
			{
				this.a.d();
				if (base.ContainsFocus)
				{
					this.a.Hide();
					JNSDI.a(this);
					return;
				}
				this.a.Hide();
			}
		}

		// Token: 0x06000211 RID: 529 RVA: 0x0001CF7A File Offset: 0x0001B17A
		private void aH()
		{
			this.j(false);
		}

		// Token: 0x06000212 RID: 530 RVA: 0x0001CF84 File Offset: 0x0001B184
		private void j(bool A_1)
		{
			if (this.b != null || !this.g)
			{
				return;
			}
			if (this.a != null && this.b != null && this.a != null)
			{
				JNSN jnsn;
				if (this.b.RowType == RowType.FilterRow)
				{
					jnsn = this.b(this.b, this.a);
				}
				else
				{
					jnsn = this.a(this.b, this.a);
				}
				if (jnsn != null)
				{
					if (A_1 && jnsn.a != null)
					{
						this.k(jnsn);
						this.e(jnsn);
					}
					Rectangle a_ = this.a(jnsn.a(), jnsn.e);
					a_ = jnsn.a(a_, this.RightToLeft == RightToLeft.Yes);
					Rectangle clientRectangle = base.ClientRectangle;
					if (this.bu() != 0 && jnsn.e)
					{
						int num = this.a((JNSM)jnsn.a);
						if (num != 0)
						{
							clientRectangle = new Rectangle(clientRectangle.Left + num - 1, clientRectangle.Top, clientRectangle.Width - num, clientRectangle.Height);
							if (this.RightToLeft == RightToLeft.Yes)
							{
								clientRectangle.X = base.ClientRectangle.Left;
								clientRectangle.Width += base.ClientRectangle.Left;
							}
						}
					}
					if (this.a == View.TableView && this.Row >= 0 && this.Row < this.RowCount)
					{
						clientRectangle.Height = this.i - clientRectangle.Top;
					}
					this.a.a(a_, clientRectangle);
					this.a.b(jnsn.b(jnsn.a, this.RightToLeft == RightToLeft.Yes).Width);
					if (!this.a.Visible)
					{
						this.a.Show();
						if (base.ContainsFocus)
						{
							if (this.a.p() == null)
							{
								this.a.Focus();
							}
							else
							{
								this.a.SelectNextControl(null, true, true, true, true);
							}
						}
					}
					this.a.Update();
				}
			}
		}

		// Token: 0x06000213 RID: 531 RVA: 0x0001D194 File Offset: 0x0001B394
		public bool UpdateData()
		{
			if (this.b == null)
			{
				return true;
			}
			int num = this.Row;
			if (!this.aC())
			{
				return false;
			}
			if (this.DataChanged)
			{
				bool flag = this.B;
				bool flag2 = this.aJ();
				this.B = flag;
				if (flag2)
				{
					if (num >= this.RowCount)
					{
						num = this.RowCount - 1;
					}
					this.b = null;
					this.t = true;
					try
					{
						this.b = this.GetRow(num);
						this.ax();
					}
					catch
					{
					}
					this.t = false;
				}
				return flag2;
			}
			if (this.b != null && this.b.RowType == RowType.FilterRow)
			{
				this.aC();
				return this.m(false);
			}
			if (this.b.h)
			{
				if (this.b.RowType == RowType.NewRecord)
				{
					this.b.CancelEdit();
				}
				else
				{
					this.b.EndEdit();
				}
			}
			return true;
		}

		// Token: 0x06000214 RID: 532 RVA: 0x0001D288 File Offset: 0x0001B488
		private bool g(GridEXRow A_1)
		{
			if (A_1 != null)
			{
				if (!A_1.a())
				{
					this.A = true;
					A_1.CancelEdit();
					this.A = false;
					return true;
				}
				this.aI();
				object obj = A_1.DataRow;
				if (obj is DataRowView)
				{
					obj = ((DataRowView)obj).Row;
				}
				if (!this.h(A_1))
				{
					return false;
				}
				if (!this.DataChanged)
				{
					return true;
				}
				this.A = true;
				A_1.EndEdit();
				this.A = false;
				GridEXRow gridEXRow = this.b;
				GridEXRow row = this.GetRow(obj);
				if (row == null)
				{
					row = this.b;
				}
				this.b = row;
				if (A_1.RowType == RowType.NewRecord)
				{
					this.OnRecordAdded(EventArgs.Empty);
				}
				else
				{
					this.OnRecordUpdated(EventArgs.Empty);
				}
				if (this.b == row)
				{
					this.b = gridEXRow;
				}
			}
			return true;
		}

		// Token: 0x06000215 RID: 533 RVA: 0x0001D35C File Offset: 0x0001B55C
		private bool h(GridEXRow A_1)
		{
			CancelEventArgs cancelEventArgs = new CancelEventArgs(false);
			if (A_1.RowType == RowType.NewRecord)
			{
				this.OnAddingRecord(cancelEventArgs);
			}
			else
			{
				this.OnUpdatingRecord(cancelEventArgs);
			}
			return !cancelEventArgs.Cancel;
		}

		// Token: 0x06000216 RID: 534 RVA: 0x0001D394 File Offset: 0x0001B594
		private void aI()
		{
			if (this.b)
			{
				this.a.PositionChanged -= this.a;
				this.a.ItemChanged -= this.a;
			}
			this.b.BeginEdit();
			if (this.b)
			{
				this.a.PositionChanged += this.a;
				this.a.ItemChanged += this.a;
			}
		}

		// Token: 0x06000217 RID: 535 RVA: 0x0001D418 File Offset: 0x0001B618
		private bool aJ()
		{
			try
			{
				if (!this.aC())
				{
					return false;
				}
				if (this.b.RowType == RowType.FilterRow)
				{
					return this.m(false);
				}
				if (!this.b.a())
				{
					this.A = true;
					this.b.CancelEdit();
					this.A = false;
					return true;
				}
				if (this.b.a() is JanusDataRow || this.b.a() is JanusNewDataRow)
				{
					GridEXRow a_ = this.b;
					this.aI();
					this.b = a_;
					if (!this.h(a_))
					{
						this.f(this.b);
						return false;
					}
					if (!this.DataChanged)
					{
						return true;
					}
					object obj = this.b.DataRow;
					if (obj is DataRowView)
					{
						obj = ((DataRowView)obj).Row;
					}
					this.A = true;
					if (this.UpdateMode == UpdateMode.RowUpdate)
					{
						foreach (object obj2 in ((IEnumerable)this.b.Cells))
						{
							GridEXCell gridEXCell = (GridEXCell)obj2;
							if (gridEXCell.Column.BoundMode != ColumnBoundMode.UnboundFetch)
							{
								if (gridEXCell.DataChanged)
								{
									gridEXCell.Column.a(this.b.a(), gridEXCell.Value);
								}
								else if (this.b.RowType == RowType.NewRecord && gridEXCell.Column.DefaultValue != null)
								{
									gridEXCell.Column.a(this.b.a(), gridEXCell.Column.DefaultValue);
								}
							}
						}
					}
					GridEXRow gridEXRow = this.b;
					this.b.EndEdit();
					this.A = false;
					GridEXRow row = this.GetRow(obj);
					if (row == null)
					{
						row = this.b;
					}
					this.b = row;
					if (gridEXRow.RowType == RowType.NewRecord)
					{
						this.OnRecordAdded(EventArgs.Empty);
					}
					else
					{
						this.OnRecordUpdated(EventArgs.Empty);
					}
				}
			}
			catch (Exception a_2)
			{
				this.t = false;
				this.A = false;
				this.a(a_2, true);
				return false;
			}
			return true;
		}

		// Token: 0x06000218 RID: 536 RVA: 0x0001D680 File Offset: 0x0001B880
		internal new object a(JanusNewDataRow A_1)
		{
			GetNewRowEventArgs getNewRowEventArgs = new GetNewRowEventArgs();
			this.OnGetNewRow(getNewRowEventArgs);
			return getNewRowEventArgs.NewRow;
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000219 RID: 537 RVA: 0x0001D6A0 File Offset: 0x0001B8A0
		// (set) Token: 0x0600021A RID: 538 RVA: 0x0001D6D4 File Offset: 0x0001B8D4
		[Category("Card View")]
		[Description("The width, in pixels, of cards.")]
		[DefaultValue(250)]
		public int CardWidth
		{
			get
			{
				if (this.a == View.SingleCard)
				{
					return base.ClientRectangle.Width - this.CardSpacing * 2;
				}
				return this.r;
			}
			set
			{
				if (value != this.r)
				{
					this.r = value;
					if (this.View == View.CardView)
					{
						this.n();
					}
				}
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600021B RID: 539 RVA: 0x0001D6F5 File Offset: 0x0001B8F5
		// (set) Token: 0x0600021C RID: 540 RVA: 0x0001D6FD File Offset: 0x0001B8FD
		[Description("Text used as prefix in card captions.")]
		[Localizable(true)]
		[Category("Card View")]
		[DefaultValue("")]
		public string CardCaptionPrefix
		{
			get
			{
				return this.b;
			}
			set
			{
				if (value != this.b)
				{
					this.b = value;
					if (this.a == View.CardView)
					{
						this.n();
					}
				}
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600021D RID: 541 RVA: 0x0001D723 File Offset: 0x0001B923
		// (set) Token: 0x0600021E RID: 542 RVA: 0x0001D72B File Offset: 0x0001B92B
		[Category("Card View")]
		[DefaultValue(12)]
		[Description("The space, in pixels, between cards.")]
		public int CardSpacing
		{
			get
			{
				return this.s;
			}
			set
			{
				if (value != this.s)
				{
					this.s = value;
					if (this.a != View.TableView)
					{
						this.n();
					}
				}
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x0600021F RID: 543 RVA: 0x0001D74B File Offset: 0x0001B94B
		// (set) Token: 0x06000220 RID: 544 RVA: 0x0001D753 File Offset: 0x0001B953
		[Description("Specifies the space between fields inside a card.")]
		[DefaultValue(0)]
		public int CardInnerSpacing
		{
			get
			{
				return this.t;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (this.t != value)
				{
					this.t = value;
					if (this.a != View.TableView)
					{
						this.n();
					}
				}
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000221 RID: 545 RVA: 0x0001D77D File Offset: 0x0001B97D
		// (set) Token: 0x06000222 RID: 546 RVA: 0x0001D785 File Offset: 0x0001B985
		[Description("Indicates whether cards have borders.")]
		[DefaultValue(true)]
		[Category("Card View")]
		public bool CardBorders
		{
			get
			{
				return this.D;
			}
			set
			{
				if (value != this.D)
				{
					this.D = value;
					if (this.a != View.TableView)
					{
						base.Invalidate();
					}
				}
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000223 RID: 547 RVA: 0x0001D7A5 File Offset: 0x0001B9A5
		// (set) Token: 0x06000224 RID: 548 RVA: 0x0001D7AD File Offset: 0x0001B9AD
		[DefaultValue(CardViewGridlines.None)]
		[Category("Card View")]
		[Description("Specfies how grid lines are drawn inside a card.")]
		public CardViewGridlines CardViewGridlines
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(CardViewGridlines), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					if (this.a != View.TableView)
					{
						this.n();
					}
				}
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000225 RID: 549 RVA: 0x0001D7EA File Offset: 0x0001B9EA
		// (set) Token: 0x06000226 RID: 550 RVA: 0x0001D7F2 File Offset: 0x0001B9F2
		[Category("Card View")]
		[DefaultValue(true)]
		[Description("Indicates whether empty fields should be shown in a card.")]
		public bool ShowEmptyFields
		{
			get
			{
				return this.E;
			}
			set
			{
				if (value != this.E)
				{
					this.E = value;
					if (this.a == View.CardView)
					{
						this.n();
					}
				}
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000227 RID: 551 RVA: 0x0001D813 File Offset: 0x0001BA13
		// (set) Token: 0x06000228 RID: 552 RVA: 0x0001D81B File Offset: 0x0001BA1B
		[Category("Behavior")]
		[Description("Indicates whether the control should sort rows when user clicks in a column header.")]
		[DefaultValue(true)]
		public bool AutomaticSort
		{
			get
			{
				return this.F;
			}
			set
			{
				if (value != this.F)
				{
					this.F = value;
				}
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000229 RID: 553 RVA: 0x0001D82D File Offset: 0x0001BA2D
		// (set) Token: 0x0600022A RID: 554 RVA: 0x0001D835 File Offset: 0x0001BA35
		[DefaultValue(true)]
		[Category("Card View")]
		[Description("Indicates whether the user can resize cards.")]
		public bool AllowCardSizing
		{
			get
			{
				return this.G;
			}
			set
			{
				if (value != this.G)
				{
					this.G = value;
					if (this.a == View.CardView)
					{
						this.n();
					}
				}
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600022B RID: 555 RVA: 0x0001D856 File Offset: 0x0001BA56
		// (set) Token: 0x0600022C RID: 556 RVA: 0x0001D85E File Offset: 0x0001BA5E
		[Category("Card View")]
		[DefaultValue(true)]
		[Description("Indicates whether cards can be expanded and collapsed")]
		public bool ExpandableCards
		{
			get
			{
				return this.H;
			}
			set
			{
				if (value != this.H)
				{
					this.H = value;
					if (!this.H)
					{
						this.ExpandCards();
					}
					if (this.a != View.TableView)
					{
						this.n();
					}
				}
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600022D RID: 557 RVA: 0x0001D88C File Offset: 0x0001BA8C
		// (set) Token: 0x0600022E RID: 558 RVA: 0x0001D894 File Offset: 0x0001BA94
		[Category("Card View")]
		[Description("Indicates whether card caption bars are shown.")]
		[DefaultValue(true)]
		public bool CardHeaders
		{
			get
			{
				return this.I;
			}
			set
			{
				if (value != this.I)
				{
					this.I = value;
					if (this.a != View.SingleCard)
					{
						this.n();
					}
				}
			}
		}

		// Token: 0x0600022F RID: 559 RVA: 0x0001D8B8 File Offset: 0x0001BAB8
		public void CollapseCards()
		{
			if (this.a != View.TableView)
			{
				for (int i = 0; i < this.aP().Count; i++)
				{
					JanusRow a_ = this.aP()[i];
					JNSEE.a(a_).b(false);
				}
			}
			this.n();
		}

		// Token: 0x06000230 RID: 560 RVA: 0x0001D904 File Offset: 0x0001BB04
		public void ExpandCards()
		{
			if (this.a != null)
			{
				for (int i = 0; i < this.aP().Count; i++)
				{
					JanusRow a_ = this.aP()[i];
					JNSEE.a(a_).b(true);
				}
			}
			this.n();
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000231 RID: 561 RVA: 0x0001D94E File Offset: 0x0001BB4E
		// (set) Token: 0x06000232 RID: 562 RVA: 0x0001D956 File Offset: 0x0001BB56
		[DefaultValue(HideSelection.HideSelection)]
		[Description("Indicates how selected items will be displayed when the GridEX control is not focused.")]
		[Category("Appearance")]
		public HideSelection HideSelection
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(HideSelection), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.a)
				{
					this.a = value;
					if (!base.ContainsFocus)
					{
						this.av();
					}
				}
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000233 RID: 563 RVA: 0x0001D993 File Offset: 0x0001BB93
		// (set) Token: 0x06000234 RID: 564 RVA: 0x0001D99B File Offset: 0x0001BB9B
		[DefaultValue(BackgroundImageDrawMode.Center)]
		[Description("Indicates how the background image should be drawn.")]
		[Category("Appearance")]
		public BackgroundImageDrawMode BackgroundImageDrawMode
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(BackgroundImageDrawMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.a)
				{
					this.a = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000235 RID: 565 RVA: 0x0001D9D0 File Offset: 0x0001BBD0
		// (set) Token: 0x06000236 RID: 566 RVA: 0x0001D9D8 File Offset: 0x0001BBD8
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new ImageLayout BackgroundImageLayout
		{
			get
			{
				return base.BackgroundImageLayout;
			}
			set
			{
			}
		}

		// Token: 0x06000237 RID: 567 RVA: 0x0001D9DA File Offset: 0x0001BBDA
		protected override void OnFontChanged(EventArgs e)
		{
			base.OnFontChanged(e);
			this.n();
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000238 RID: 568 RVA: 0x0001D9E9 File Offset: 0x0001BBE9
		// (set) Token: 0x06000239 RID: 569 RVA: 0x0001D9F1 File Offset: 0x0001BBF1
		[Description("Indicates whether the control should paint every other row using the AlternatingRowFormatStyle settings")]
		[Category("Appearance")]
		[DefaultValue(false)]
		public bool AlternatingColors
		{
			get
			{
				return this.J;
			}
			set
			{
				if (value != this.J)
				{
					this.J = value;
					this.n();
				}
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600023A RID: 570 RVA: 0x0001DA09 File Offset: 0x0001BC09
		// (set) Token: 0x0600023B RID: 571 RVA: 0x0001DA11 File Offset: 0x0001BC11
		[Description("The distance, in pixels, between tables in hierarchical mode.")]
		[DefaultValue(4)]
		[Category("Table View")]
		public int TableSpacing
		{
			get
			{
				return this.u;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (value != this.TableSpacing)
				{
					this.u = value;
				}
			}
		}

		// Token: 0x0600023C RID: 572 RVA: 0x0001DA30 File Offset: 0x0001BC30
		internal void k(bool A_1)
		{
			if (this.b != null && this.b.a() != null && this.aP() != null && !this.aP().IsIndexSuspend)
			{
				if (this.b.a().DataSourceManager == this.a)
				{
					if (A_1)
					{
						GridEXSelectedItem gridEXSelectedItem = null;
						for (int i = 0; i < this.a.Count; i++)
						{
							GridEXSelectedItem gridEXSelectedItem2 = this.a[i];
							if (gridEXSelectedItem2.Position == this.Row)
							{
								gridEXSelectedItem = gridEXSelectedItem2;
								break;
							}
						}
						int row = this.Row;
						this.b = null;
						if (!this.s(row))
						{
							this.m(-3);
							return;
						}
						this.b = this.GetRow(row);
						if (gridEXSelectedItem != null)
						{
							gridEXSelectedItem.a = false;
						}
						this.a.b();
						if (this.b != null && this.b.Selected)
						{
							JNSEE.a(this.b.a()).a(true);
							this.a.a(new GridEXSelectedItem(this, this.b.a()));
							this.a.Sort();
						}
						this.n();
						return;
					}
				}
				else
				{
					this.b = null;
					if (this.a != null && this.a != null && this.a.Position >= 0)
					{
						JanusRow janusRow = this.a.FindDataRow(this.a.Current);
						if (janusRow != null)
						{
							if (janusRow.RowManagerPosition != -1)
							{
								this.m(janusRow.RowManagerPosition);
								return;
							}
							while (janusRow != null && janusRow.RowManagerPosition == -1)
							{
								janusRow = janusRow.ParentRow;
							}
							if (janusRow != null && janusRow.RowManagerPosition != -1)
							{
								this.m(janusRow.RowManagerPosition);
								return;
							}
						}
					}
					this.m(0);
				}
			}
		}

		// Token: 0x0600023D RID: 573 RVA: 0x0001DBFC File Offset: 0x0001BDFC
		internal void i(JanusRow A_1)
		{
			JanusRow janusRow = null;
			if (A_1 is JanusTableRow)
			{
				janusRow = ((JanusTableRow)A_1).TotalRow;
			}
			else if (A_1 is JanusGroupRow)
			{
				this.c(A_1);
				janusRow = ((JanusGroupRow)A_1).TotalRow;
			}
			if (janusRow != null)
			{
				this.c(janusRow);
			}
		}

		// Token: 0x0600023E RID: 574 RVA: 0x0001DC48 File Offset: 0x0001BE48
		internal void l(bool A_1)
		{
			if (this.b != null && (this.b.a() == null || this.b.a().DataSourceManager != this.a))
			{
				A_1 = true;
			}
			this.a.c();
			this.n();
			this.k(A_1);
			Hashtable hashtable = null;
			if (this.a != null && this.FilterMode != FilterMode.None)
			{
				if (this.RootTable != null && this.RootTable.Columns.Count > 0)
				{
					hashtable = new Hashtable();
					for (int i = 0; i < this.a.Cells.Count; i++)
					{
						hashtable.Add(this.a.Cells[i].Column, this.a.Cells[i].Value);
					}
				}
				this.a = null;
				this.a = this.aj();
				for (int j = 0; j < this.RootTable.Columns.Count; j++)
				{
					GridEXCell gridEXCell = this.a.Cells[j];
					if (hashtable.ContainsKey(gridEXCell.Column))
					{
						gridEXCell.a(hashtable[gridEXCell.Column], false);
					}
				}
			}
			this.n();
		}

		// Token: 0x0600023F RID: 575 RVA: 0x0001DD8A File Offset: 0x0001BF8A
		internal void aK()
		{
			this.n();
		}

		// Token: 0x06000240 RID: 576 RVA: 0x0001DD92 File Offset: 0x0001BF92
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal new void a(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Combine(this.a, A_1);
		}

		// Token: 0x06000241 RID: 577 RVA: 0x0001DDAB File Offset: 0x0001BFAB
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal new void b(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Remove(this.a, A_1);
		}

		// Token: 0x06000242 RID: 578 RVA: 0x0001DDC4 File Offset: 0x0001BFC4
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected virtual void OnResetDataSource(EventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x06000243 RID: 579 RVA: 0x0001DDDB File Offset: 0x0001BFDB
		public void RemoveFilters()
		{
			this.a = null;
			if (this.RootTable != null)
			{
				this.RootTable.k();
			}
		}

		// Token: 0x06000244 RID: 580 RVA: 0x0001DDF8 File Offset: 0x0001BFF8
		private bool m(bool A_1)
		{
			if (!this.K && this.b != null && this.b.RowType == RowType.FilterRow && this.b.a())
			{
				if (this.FilterRowUpdateMode == FilterRowUpdateMode.WhenReturnKeyIsPressed && !A_1)
				{
					return false;
				}
				this.K = true;
				CancelEventArgs cancelEventArgs = new CancelEventArgs(false);
				this.OnApplyingFilter(cancelEventArgs);
				this.K = false;
				if (cancelEventArgs.Cancel)
				{
					return false;
				}
			}
			if (this.a == FilterMode.Automatic && this.b != null && this.b.RowType == RowType.FilterRow && this.b.a())
			{
				GridEXFilterCondition gridEXFilterCondition = new GridEXFilterCondition();
				foreach (object obj in ((IEnumerable)this.a.Cells))
				{
					GridEXCell gridEXCell = (GridEXCell)obj;
					object obj2 = this.GetValue(gridEXCell.Column);
					string text;
					if (gridEXCell.Column == this.CurrentColumn)
					{
						if (this.EditTextBox != null)
						{
							text = this.EditTextBox.Text;
						}
						else if (gridEXCell.Column.CompareTarget == ColumnCompareTarget.Value)
						{
							text = gridEXCell.Column.a(obj2, true);
						}
						else
						{
							text = gridEXCell.Text;
						}
					}
					else
					{
						text = gridEXCell.Text;
					}
					if ((!JNSDI.a(obj2) && !string.IsNullOrEmpty(text)) || gridEXCell.Column.FilterRowComparison == ConditionOperator.NotIsEmpty || gridEXCell.Column.FilterRowComparison == ConditionOperator.IsEmpty)
					{
						bool flag = false;
						if (obj2 is Array)
						{
							flag = true;
						}
						else if (gridEXCell.Column.CompareTarget == ColumnCompareTarget.Text)
						{
							obj2 = text;
						}
						string text2 = obj2 as string;
						if (flag)
						{
							if (gridEXCell.Column.CompareTarget == ColumnCompareTarget.Text)
							{
								string[] array = gridEXCell.Text.Split(new char[]
								{
									','
								});
								for (int i = 0; i < array.Length; i++)
								{
									array[i] = array[i].Trim();
								}
								obj2 = array;
							}
							GridEXFilterCondition condition = new GridEXFilterCondition(gridEXCell.Column, ConditionOperator.In, obj2);
							gridEXFilterCondition.AddCondition(LogicalOperator.And, condition);
						}
						else if (text2 != null)
						{
							if (text2 == global::a.a("ᒓ"))
							{
								text2 = global::a.a("ᒓᒓ");
							}
							if (text2.StartsWith(global::a.a("ᒓ")) && text2.EndsWith(global::a.a("ᒓ")))
							{
								text2 = text2.Substring(1, text2.Length - 2);
								GridEXFilterCondition condition = new GridEXFilterCondition(gridEXCell.Column, ConditionOperator.Contains, text2);
								gridEXFilterCondition.AddCondition(LogicalOperator.And, condition);
							}
							else if (text2.EndsWith(global::a.a("ᒓ")))
							{
								GridEXFilterCondition condition = new GridEXFilterCondition(gridEXCell.Column, ConditionOperator.BeginsWith, text2.Substring(0, text2.Length - 1));
								gridEXFilterCondition.AddCondition(LogicalOperator.And, condition);
							}
							else if (text2.StartsWith(global::a.a("ᒓ")))
							{
								text2 = text2.Substring(1);
								GridEXFilterCondition condition = new GridEXFilterCondition(gridEXCell.Column, ConditionOperator.EndsWith, text2);
								gridEXFilterCondition.AddCondition(LogicalOperator.And, condition);
							}
							else
							{
								GridEXFilterCondition condition = new GridEXFilterCondition(gridEXCell.Column, gridEXCell.Column.FilterRowComparison, text2);
								gridEXFilterCondition.AddCondition(LogicalOperator.And, condition);
							}
						}
						else if (obj2 is DateTime && ((DateTime)obj2).TimeOfDay.TotalMilliseconds == 0.0)
						{
							if (gridEXCell.Column.FilterRowComparison == ConditionOperator.Equal)
							{
								GridEXFilterCondition condition = new GridEXFilterCondition(gridEXCell.Column, ConditionOperator.Between, obj2, ((DateTime)obj2).Add(new TimeSpan(0, 23, 59, 59, 59)));
								gridEXFilterCondition.AddCondition(LogicalOperator.And, condition);
							}
							else if (gridEXCell.Column.FilterRowComparison == ConditionOperator.NotEqual)
							{
								GridEXFilterCondition condition = new GridEXFilterCondition(gridEXCell.Column, ConditionOperator.NotBetween, obj2, ((DateTime)obj2).Add(new TimeSpan(0, 23, 59, 59, 59)));
								gridEXFilterCondition.AddCondition(LogicalOperator.And, condition);
							}
							else
							{
								GridEXFilterCondition condition = new GridEXFilterCondition(gridEXCell.Column, gridEXCell.Column.FilterRowComparison, obj2);
								gridEXFilterCondition.AddCondition(LogicalOperator.And, condition);
							}
						}
						else
						{
							GridEXFilterCondition condition = new GridEXFilterCondition(gridEXCell.Column, gridEXCell.Column.FilterRowComparison, obj2);
							gridEXFilterCondition.AddCondition(LogicalOperator.And, condition);
						}
					}
				}
				if (this.a != null)
				{
					foreach (object obj3 in ((IEnumerable)this.a.Cells))
					{
						GridEXCell gridEXCell2 = (GridEXCell)obj3;
						if (gridEXCell2.DataChanged)
						{
							gridEXCell2.a(false);
						}
					}
					this.a.c(false);
				}
				if (gridEXFilterCondition.Conditions.Count > 0)
				{
					this.L = false;
					this.RootTable.ApplyFilter(gridEXFilterCondition);
					this.c(this.a);
					this.FirstRow = 0;
					this.Row = -2;
					this.t();
				}
				else
				{
					this.L = true;
					this.RootTable.RemoveFilter();
					this.FirstRow = 0;
				}
				this.OnFilterApplied(EventArgs.Empty);
			}
			else if (this.FilterMode == FilterMode.Manual && this.a != null && this.a.a() && this.a != null)
			{
				foreach (object obj4 in ((IEnumerable)this.a.Cells))
				{
					GridEXCell gridEXCell3 = (GridEXCell)obj4;
					if (gridEXCell3.DataChanged)
					{
						gridEXCell3.a(false);
					}
				}
				this.a.c(false);
			}
			return true;
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000245 RID: 581 RVA: 0x0001E3F0 File Offset: 0x0001C5F0
		// (set) Token: 0x06000246 RID: 582 RVA: 0x0001E3F8 File Offset: 0x0001C5F8
		[Category("Behavior")]
		[Description("Determines if a filter row should be displayed and whether it filters row automatically.")]
		[DefaultValue(FilterMode.None)]
		public FilterMode FilterMode
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value != this.a)
				{
					if (this.b != null && this.b.RowType == RowType.FilterRow)
					{
						this.aC();
					}
					this.a = value;
					if (this.a == FilterMode.None)
					{
						this.RemoveFilters();
					}
					this.n();
				}
			}
		}

		// Token: 0x06000247 RID: 583 RVA: 0x0001E448 File Offset: 0x0001C648
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected internal override void OnNavigatorButtonClick(int button)
		{
			switch (button)
			{
			case 0:
				this.MoveFirst();
				break;
			case 1:
				this.MovePrevious();
				break;
			case 2:
				this.MoveNext();
				break;
			case 3:
				this.MoveLast();
				break;
			case 4:
				this.MoveToNewRecord();
				break;
			}
			this.R();
		}

		// Token: 0x06000248 RID: 584 RVA: 0x0001E4A0 File Offset: 0x0001C6A0
		protected internal override void OnNavigatorMoveToRow(int row)
		{
			try
			{
				this.MoveTo(row);
			}
			catch
			{
				this.aL();
				this.a(new Exception(this.BuiltInTexts[GridEXBuiltInText.RecordNavigatorError]), true);
			}
			base.ActiveControl = null;
			this.R();
		}

		// Token: 0x06000249 RID: 585 RVA: 0x0001E4F4 File Offset: 0x0001C6F4
		private void aL()
		{
			if (this.a != null)
			{
				if (this.b != null && this.b.Table != null)
				{
					if (this.b.Table == this.RootTable)
					{
						this.a.b(this.b.a().RecordPosition);
						this.a.c(this.b.RowType == RowType.NewRecord);
						return;
					}
					this.a.c(false);
					this.a.b(JNSEE.a(this.b.a()).RecordPosition);
					return;
				}
				else
				{
					this.a.b(-1);
				}
			}
		}

		// Token: 0x0600024A RID: 586 RVA: 0x0001E5A5 File Offset: 0x0001C7A5
		public void MoveToRowIndex(int rowIndex)
		{
			if (this.a.Position != rowIndex)
			{
				this.a.Position = rowIndex;
				return;
			}
			this.a(this.a, EventArgs.Empty);
		}

		// Token: 0x0600024B RID: 587 RVA: 0x0001E5D4 File Offset: 0x0001C7D4
		public void MoveTo(int recordPosition)
		{
			if (recordPosition == 0)
			{
				this.MoveFirst();
				return;
			}
			if (this.RootTable != null && this.a.RootRow != null)
			{
				JanusRow[] dataRows = this.a.RootRow.GetDataRows(this.RootTable);
				if (recordPosition < 0 || recordPosition >= dataRows.Length)
				{
					throw new ArgumentOutOfRangeException();
				}
				JanusRow janusRow = dataRows[recordPosition];
				if (janusRow != null)
				{
					this.MoveTo(this.g(janusRow));
				}
			}
		}

		// Token: 0x0600024C RID: 588 RVA: 0x0001E63C File Offset: 0x0001C83C
		public void MoveTo(GridEXRow row)
		{
			if (row != null)
			{
				if (row.GridEX == this)
				{
					if (row.a() != null)
					{
						if (row.a().DataRow != null)
						{
							row = this.GetRow(row.a().DataRow);
						}
						row.a().EnsureVisible();
						this.v(row.Position);
						this.ax();
						return;
					}
				}
				else if (row.GridEX != null)
				{
					throw new InvalidOperationException();
				}
			}
			else
			{
				this.Row = -3;
			}
		}

		// Token: 0x0600024D RID: 589 RVA: 0x0001E6B4 File Offset: 0x0001C8B4
		public void MoveFirst()
		{
			if (this.RootTable != null && this.a.RootRow != null)
			{
				this.FirstRow = 0;
				JanusRow[] dataRows = this.a.RootRow.GetDataRows(this.RootTable);
				if (dataRows.Length > 0)
				{
					JanusRow janusRow = dataRows[0];
					if (janusRow != null)
					{
						this.MoveTo(this.g(janusRow));
					}
				}
			}
		}

		// Token: 0x0600024E RID: 590 RVA: 0x0001E710 File Offset: 0x0001C910
		public void MovePrevious()
		{
			if (this.RootTable != null && this.Row >= 0 && this.b != null)
			{
				JanusRow janusRow = this.b.a();
				while (janusRow != null)
				{
					janusRow = janusRow.PreviousRowLoaded;
					if (janusRow != null && janusRow.Visible && (janusRow is JanusDataRow || janusRow is JanusNewDataRow) && janusRow.Table == this.RootTable)
					{
						break;
					}
				}
				if (janusRow != null)
				{
					this.MoveTo(this.g(janusRow));
				}
			}
		}

		// Token: 0x0600024F RID: 591 RVA: 0x0001E788 File Offset: 0x0001C988
		public void MoveNext()
		{
			if (this.RootTable != null)
			{
				if (this.Row >= 0)
				{
					if (this.b != null)
					{
						JanusRow janusRow = this.b.a();
						while (janusRow != null)
						{
							janusRow = janusRow.NextRowLoaded;
							if (janusRow != null && janusRow.Visible && (janusRow is JanusDataRow || janusRow is JanusNewDataRow) && janusRow.Table == this.RootTable)
							{
								break;
							}
						}
						if (janusRow != null)
						{
							this.MoveTo(this.g(janusRow));
							return;
						}
					}
				}
				else
				{
					this.MoveFirst();
				}
			}
		}

		// Token: 0x06000250 RID: 592 RVA: 0x0001E808 File Offset: 0x0001CA08
		public void MoveLast()
		{
			if (this.RootTable != null && this.aQ() != null)
			{
				JanusRow[] dataRows = this.a.RootRow.GetDataRows(this.RootTable);
				if (dataRows.Length > 0)
				{
					JanusRow janusRow = dataRows[dataRows.Length - 1];
					if (janusRow != null)
					{
						this.MoveTo(this.g(janusRow));
					}
				}
			}
		}

		// Token: 0x06000251 RID: 593 RVA: 0x0001E85C File Offset: 0x0001CA5C
		public void MoveToNewRecord()
		{
			if (this.b != null && this.b.Table != null && this.b.Table.a() && this.b.RowType == RowType.NewRecord)
			{
				return;
			}
			if (this.UpdateData() && this.RootTable != null && this.RootTable.i())
			{
				int num = -1;
				if (this.RootTable.a() == NewRowPosition.TopRow)
				{
					num = -1;
				}
				else
				{
					if (this.a.a() != null)
					{
						num = this.a.a().RowManagerPosition;
					}
					if (num == -1)
					{
						return;
					}
				}
				if (this.c(num, this.a))
				{
					this.ax();
				}
			}
		}

		// Token: 0x06000252 RID: 594 RVA: 0x0001E908 File Offset: 0x0001CB08
		public GridEXFieldChooser ShowFieldChooser()
		{
			if (this.a != View.TableView)
			{
				throw new InvalidOperationException();
			}
			this.aM();
			this.a.a(this, this.RootTable, true);
			return this.a;
		}

		// Token: 0x06000253 RID: 595 RVA: 0x0001E937 File Offset: 0x0001CB37
		public GridEXFieldChooser ShowFieldChooser(Form owner)
		{
			if (this.a != View.TableView)
			{
				throw new InvalidOperationException();
			}
			this.aM();
			this.a.Owner = owner;
			this.a.a(this, this.RootTable, true);
			return this.a;
		}

		// Token: 0x06000254 RID: 596 RVA: 0x0001E974 File Offset: 0x0001CB74
		public GridEXFieldChooser ShowFieldChooser(Form owner, string caption)
		{
			if (this.a != View.TableView)
			{
				throw new InvalidOperationException();
			}
			this.aM();
			this.a.Owner = owner;
			this.a.Text = caption;
			this.a.a(this, this.RootTable, true);
			return this.a;
		}

		// Token: 0x06000255 RID: 597 RVA: 0x0001E9C8 File Offset: 0x0001CBC8
		public GridEXFieldChooser ShowFieldChooser(Form owner, string caption, GridEXTable table, bool showTableList)
		{
			if (table != null && table.GridEX != this)
			{
				throw new ArgumentException();
			}
			if (this.a != View.TableView)
			{
				throw new InvalidOperationException();
			}
			this.aM();
			this.a.Owner = owner;
			this.a.Text = caption;
			this.a.a(this, table, showTableList);
			return this.a;
		}

		// Token: 0x06000256 RID: 598 RVA: 0x0001EA28 File Offset: 0x0001CC28
		public void HideFieldChooser()
		{
			if (this.a != null)
			{
				this.a.Close();
			}
		}

		// Token: 0x06000257 RID: 599 RVA: 0x0001EA3D File Offset: 0x0001CC3D
		private void aM()
		{
			if (this.a == null)
			{
				this.a = new GridEXFieldChooser();
				this.a.ShowInTaskbar = false;
			}
		}

		// Token: 0x06000258 RID: 600 RVA: 0x0001EA5E File Offset: 0x0001CC5E
		public bool IsFieldChooserVisible()
		{
			return this.a != null && this.a.Visible;
		}

		// Token: 0x06000259 RID: 601 RVA: 0x0001EA78 File Offset: 0x0001CC78
		internal void aN()
		{
			this.OnFieldChooserClosed(EventArgs.Empty);
			if (this.a != null)
			{
				this.a.Dispose();
			}
			this.a = null;
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x0600025A RID: 602 RVA: 0x0001EA9F File Offset: 0x0001CC9F
		// (set) Token: 0x0600025B RID: 603 RVA: 0x0001EAA7 File Offset: 0x0001CCA7
		[Description("Indicates whether columns are automatically sized to fit on the client width.")]
		[Category("Table View")]
		[DefaultValue(false)]
		public bool ColumnAutoResize
		{
			get
			{
				return this.M;
			}
			set
			{
				if (this.M != value)
				{
					this.M = value;
					this.aO();
				}
			}
		}

		// Token: 0x0600025C RID: 604 RVA: 0x0001EAC0 File Offset: 0x0001CCC0
		private void aO()
		{
			if (this.a == View.TableView && this.M)
			{
				foreach (object obj in this.a)
				{
					GridEXTable gridEXTable = (GridEXTable)obj;
					gridEXTable.d = true;
				}
				this.n();
			}
		}

		// Token: 0x0600025D RID: 605 RVA: 0x0001EB30 File Offset: 0x0001CD30
		internal JanusRowManager aP()
		{
			if (this.a == null)
			{
				return null;
			}
			return this.a.RowManager;
		}

		// Token: 0x0600025E RID: 606 RVA: 0x0001EB47 File Offset: 0x0001CD47
		internal JNSDG aQ()
		{
			return this.a;
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600025F RID: 607 RVA: 0x0001EB4F File Offset: 0x0001CD4F
		// (set) Token: 0x06000260 RID: 608 RVA: 0x0001EB57 File Offset: 0x0001CD57
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new Color ForeColor
		{
			get
			{
				return base.ForeColor;
			}
			set
			{
				base.ForeColor = value;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000261 RID: 609 RVA: 0x0001EB60 File Offset: 0x0001CD60
		// (set) Token: 0x06000262 RID: 610 RVA: 0x0001EB68 File Offset: 0x0001CD68
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Bindable(BindableSupport.No)]
		public override string Text
		{
			get
			{
				return base.Text;
			}
			set
			{
				base.Text = value;
			}
		}

		// Token: 0x06000263 RID: 611 RVA: 0x0001EB71 File Offset: 0x0001CD71
		private void j(object A_1, EventArgs A_2)
		{
			if (A_1 == this.a)
			{
				this.EnsureVisible();
				this.OnDropDown(new ColumnActionEventArgs(this.a.c()));
			}
		}

		// Token: 0x06000264 RID: 612 RVA: 0x0001EB98 File Offset: 0x0001CD98
		public bool IsCellVisible(int rowPosition, int colPosition)
		{
			GridEXColumn columnInPosition = this.RootTable.Columns.GetColumnInPosition(colPosition);
			return this.IsCellVisible(rowPosition, columnInPosition);
		}

		// Token: 0x06000265 RID: 613 RVA: 0x0001EBC0 File Offset: 0x0001CDC0
		public bool IsCellVisible(int rowPosition, GridEXColumn column)
		{
			while (!this.g)
			{
				this.t();
			}
			GridEXRow row = this.GetRow(rowPosition);
			JNSN jnsn = null;
			if (row != null)
			{
				if (row.RowType == RowType.FilterRow)
				{
					jnsn = this.b(row, this.a);
				}
				else
				{
					jnsn = this.a(row, this.a);
				}
			}
			if (jnsn != null && jnsn.a != LayoutItemType.EmptyItem)
			{
				Rectangle a_ = jnsn.a();
				a_ = this.a(a_, jnsn.e);
				Rectangle clientRectangle = base.ClientRectangle;
				return a_.Left <= clientRectangle.Right && a_.Right >= clientRectangle.Left;
			}
			return false;
		}

		// Token: 0x06000266 RID: 614 RVA: 0x0001EC60 File Offset: 0x0001CE60
		public Rectangle GetCellBounds(int rowPosition, int colPosition)
		{
			GridEXRow row = this.GetRow(rowPosition);
			GridEXColumn columnInPosition = row.Table.Columns.GetColumnInPosition(colPosition);
			return this.GetCellBounds(rowPosition, columnInPosition);
		}

		// Token: 0x06000267 RID: 615 RVA: 0x0001EC90 File Offset: 0x0001CE90
		public Rectangle GetCellBounds(int rowPosition, GridEXColumn column)
		{
			while (!this.g)
			{
				this.t();
			}
			GridEXRow row = this.GetRow(rowPosition);
			if (column == null)
			{
				JNSM jnsm = null;
				foreach (object obj in this.a)
				{
					JNSM jnsm2 = (JNSM)obj;
					if (jnsm2.a == row)
					{
						jnsm = jnsm2;
						break;
					}
				}
				if (jnsm == null)
				{
					return Rectangle.Empty;
				}
				Rectangle a_ = jnsm.a();
				return this.a(a_, true);
			}
			else
			{
				JNSN jnsn = this.a(row, column);
				if (jnsn == null || jnsn.a == LayoutItemType.EmptyItem)
				{
					return Rectangle.Empty;
				}
				Rectangle rectangle = jnsn.a();
				rectangle = this.a(rectangle, jnsn.e);
				Rectangle clientRectangle = base.ClientRectangle;
				if (rectangle.Left > clientRectangle.Right || rectangle.Right < clientRectangle.Left)
				{
					return Rectangle.Empty;
				}
				return rectangle;
			}
		}

		// Token: 0x06000268 RID: 616 RVA: 0x0001ED98 File Offset: 0x0001CF98
		private bool d(int A_1, GridEXColumn A_2)
		{
			if (base.IsDisposed || base.Disposing)
			{
				return false;
			}
			if (A_2 == null || !A_2.Visible)
			{
				return false;
			}
			if (A_1 != -1 && !this.p(A_1))
			{
				return false;
			}
			if (A_2.Table.GridEX != this)
			{
				throw new InvalidOperationException();
			}
			GridEXFormatStyle gridEXFormatStyle = this.b(A_2.Table);
			Graphics graphics = base.CreateGraphics();
			JNSM jnsm = A_2.Table.a(graphics, null, null, gridEXFormatStyle, this.bu(), true);
			graphics.Dispose();
			foreach (object obj in jnsm.a)
			{
				JNSN jnsn = (JNSN)obj;
				if (jnsn.a == A_2)
				{
					Rectangle rect = this.a(jnsn.a(), jnsn.e);
					if (!base.ClientRectangle.Contains(rect))
					{
						return false;
					}
					break;
				}
			}
			gridEXFormatStyle.d();
			return true;
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000269 RID: 617 RVA: 0x0001EEA8 File Offset: 0x0001D0A8
		// (set) Token: 0x0600026A RID: 618 RVA: 0x0001EEB0 File Offset: 0x0001D0B0
		[Description("Indicates whether columns are hidden when grouping by them.")]
		[Category("Behavior")]
		[DefaultValue(InheritableBoolean.False)]
		public InheritableBoolean HideColumnsWhenGrouped
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(InheritableBoolean), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value == InheritableBoolean.Default)
				{
					value = InheritableBoolean.False;
				}
				this.a = value;
				this.n();
			}
		}

		// Token: 0x0600026B RID: 619 RVA: 0x0001EEE4 File Offset: 0x0001D0E4
		internal bool aR()
		{
			InheritableBoolean inheritableBoolean = this.a;
			return inheritableBoolean == InheritableBoolean.True;
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x0600026C RID: 620 RVA: 0x0001EEFF File Offset: 0x0001D0FF
		// (set) Token: 0x0600026D RID: 621 RVA: 0x0001EF07 File Offset: 0x0001D107
		[DefaultValue(InheritableBoolean.False)]
		[Description("Indicates whether columns are hidden when the user drops them outside the control.")]
		[Category("Behavior")]
		public InheritableBoolean AllowRemoveColumns
		{
			get
			{
				return this.b;
			}
			set
			{
				if (!Enum.IsDefined(typeof(InheritableBoolean), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value == InheritableBoolean.Default)
				{
					value = InheritableBoolean.False;
				}
				this.b = value;
			}
		}

		// Token: 0x0600026E RID: 622 RVA: 0x0001EF34 File Offset: 0x0001D134
		internal bool aS()
		{
			InheritableBoolean inheritableBoolean = this.b;
			return inheritableBoolean == InheritableBoolean.True;
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x0600026F RID: 623 RVA: 0x0001EF4F File Offset: 0x0001D14F
		// (set) Token: 0x06000270 RID: 624 RVA: 0x0001EF61 File Offset: 0x0001D161
		[DefaultValue(InheritableBoolean.False)]
		[Category("Edit")]
		[Description("Indicates whether the user can add rows.")]
		public InheritableBoolean AllowAddNew
		{
			get
			{
				return JNSDA.a(this.a.AllowAddNew);
			}
			set
			{
				this.a.AllowAddNew = JNSDA.a(value, false);
			}
		}

		// Token: 0x06000271 RID: 625 RVA: 0x0001EF78 File Offset: 0x0001D178
		internal bool o(GridEXTable A_1)
		{
			if (this.b == null || this.b.RowType != RowType.NewRecord || this.CurrentTable.i() || (A_1 != null && A_1 != this.CurrentTable))
			{
				return true;
			}
			if (this.UpdateData())
			{
				this.m(0);
				return true;
			}
			return false;
		}

		// Token: 0x06000272 RID: 626 RVA: 0x0001EFC8 File Offset: 0x0001D1C8
		internal bool aT()
		{
			return this.a.AllowAddNew;
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000273 RID: 627 RVA: 0x0001EFD5 File Offset: 0x0001D1D5
		// (set) Token: 0x06000274 RID: 628 RVA: 0x0001EFE0 File Offset: 0x0001D1E0
		[DefaultValue(InheritableBoolean.False)]
		[Category("Table View")]
		[Description("Determines whether row headers are shown.")]
		public InheritableBoolean RowHeaders
		{
			get
			{
				return this.c;
			}
			set
			{
				if (!Enum.IsDefined(typeof(InheritableBoolean), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.c != value)
				{
					this.c = value;
					if (this.M && this.a != null)
					{
						foreach (object obj in this.a)
						{
							GridEXTable gridEXTable = (GridEXTable)obj;
							gridEXTable.d = true;
						}
					}
					this.n();
				}
			}
		}

		// Token: 0x06000275 RID: 629 RVA: 0x0001F07C File Offset: 0x0001D27C
		internal bool aU()
		{
			InheritableBoolean inheritableBoolean = this.c;
			return inheritableBoolean == InheritableBoolean.True;
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000276 RID: 630 RVA: 0x0001F097 File Offset: 0x0001D297
		// (set) Token: 0x06000277 RID: 631 RVA: 0x0001F09F File Offset: 0x0001D29F
		[Description("Indicates whether the user can delete rows.")]
		[Category("Edit")]
		[DefaultValue(InheritableBoolean.False)]
		public InheritableBoolean AllowDelete
		{
			get
			{
				return this.d;
			}
			set
			{
				if (!Enum.IsDefined(typeof(InheritableBoolean), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value == InheritableBoolean.Default)
				{
					value = InheritableBoolean.False;
				}
				if (this.d != value)
				{
					this.d = value;
				}
			}
		}

		// Token: 0x06000278 RID: 632 RVA: 0x0001F0D4 File Offset: 0x0001D2D4
		internal bool aV()
		{
			InheritableBoolean inheritableBoolean = this.d;
			return inheritableBoolean == InheritableBoolean.True;
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000279 RID: 633 RVA: 0x0001F0EF File Offset: 0x0001D2EF
		// (set) Token: 0x0600027A RID: 634 RVA: 0x0001F0F8 File Offset: 0x0001D2F8
		[Category("Edit")]
		[DefaultValue(InheritableBoolean.True)]
		[Description("Indicates whether the user can edit rows.")]
		public InheritableBoolean AllowEdit
		{
			get
			{
				return this.e;
			}
			set
			{
				if (!Enum.IsDefined(typeof(InheritableBoolean), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value == InheritableBoolean.Default)
				{
					value = InheritableBoolean.True;
				}
				if (this.e != value)
				{
					if (value == InheritableBoolean.False && !this.UpdateData())
					{
						throw new InvalidOperationException();
					}
					this.e = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x0600027B RID: 635 RVA: 0x0001F150 File Offset: 0x0001D350
		// (set) Token: 0x0600027C RID: 636 RVA: 0x0001F15D File Offset: 0x0001D35D
		[DefaultValue(false)]
		[Description("Determines whether the user can group rows in a table using a column from one of its child tables.")]
		public bool AllowChildTableGroups
		{
			get
			{
				return this.aQ().AllowChildTableGroups;
			}
			set
			{
				this.aQ().AllowChildTableGroups = value;
			}
		}

		// Token: 0x0600027D RID: 637 RVA: 0x0001F16C File Offset: 0x0001D36C
		internal bool aW()
		{
			InheritableBoolean inheritableBoolean = this.e;
			return inheritableBoolean != InheritableBoolean.False;
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x0600027E RID: 638 RVA: 0x0001F187 File Offset: 0x0001D387
		// (set) Token: 0x0600027F RID: 639 RVA: 0x0001F18F File Offset: 0x0001D38F
		[Description("Indicates whether column headers are visible or hidden.")]
		[DefaultValue(InheritableBoolean.True)]
		[Category("Table View")]
		public InheritableBoolean ColumnHeaders
		{
			get
			{
				return this.f;
			}
			set
			{
				if (!Enum.IsDefined(typeof(InheritableBoolean), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value == InheritableBoolean.Default)
				{
					value = InheritableBoolean.True;
				}
				if (this.f != value)
				{
					this.f = value;
					this.n();
				}
			}
		}

		// Token: 0x06000280 RID: 640 RVA: 0x0001F1CC File Offset: 0x0001D3CC
		internal bool aX()
		{
			InheritableBoolean inheritableBoolean = this.f;
			return inheritableBoolean != InheritableBoolean.False;
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000281 RID: 641 RVA: 0x0001F1E7 File Offset: 0x0001D3E7
		// (set) Token: 0x06000282 RID: 642 RVA: 0x0001F1EF File Offset: 0x0001D3EF
		[DefaultValue(InheritableBoolean.True)]
		[Category("Table View")]
		[Description("Indicates whether column set headers are visible or hiddden.")]
		public InheritableBoolean ColumnSetHeaders
		{
			get
			{
				return this.g;
			}
			set
			{
				if (!Enum.IsDefined(typeof(InheritableBoolean), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value == InheritableBoolean.Default)
				{
					value = InheritableBoolean.True;
				}
				if (this.g != value)
				{
					this.g = value;
					this.n();
				}
			}
		}

		// Token: 0x06000283 RID: 643 RVA: 0x0001F22C File Offset: 0x0001D42C
		internal bool aY()
		{
			InheritableBoolean inheritableBoolean = this.g;
			return inheritableBoolean != InheritableBoolean.False;
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000284 RID: 644 RVA: 0x0001F247 File Offset: 0x0001D447
		// (set) Token: 0x06000285 RID: 645 RVA: 0x0001F250 File Offset: 0x0001D450
		[Description("Determines the navigation mode in tables using column sets.")]
		[Category("Table View")]
		[DefaultValue(ColumnSetNavigation.Row)]
		public ColumnSetNavigation ColumnSetNavigation
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(ColumnSetNavigation), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.a)
				{
					this.a = value;
					foreach (object obj in this.a)
					{
						GridEXTable gridEXTable = (GridEXTable)obj;
						gridEXTable.ColumnSets.d();
					}
				}
			}
		}

		// Token: 0x06000286 RID: 646 RVA: 0x0001F2DC File Offset: 0x0001D4DC
		internal Color aZ()
		{
			if (this.a.a().i().b)
			{
				return this.a.a().i().a().a(GridColors.Gridline);
			}
			if (this.a.a().i().a() != null)
			{
				return this.a.a().i().a().a(GridColors.Gridline);
			}
			return this.b;
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000287 RID: 647 RVA: 0x0001F357 File Offset: 0x0001D557
		// (set) Token: 0x06000288 RID: 648 RVA: 0x0001F35F File Offset: 0x0001D55F
		[Category("Appearance")]
		[Description("The color used to draw grid lines.")]
		public Color GridLineColor
		{
			get
			{
				return this.b;
			}
			set
			{
				if (value.A != 255)
				{
					throw new ArgumentException();
				}
				if (!this.b.Equals(value))
				{
					this.b = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x06000289 RID: 649 RVA: 0x0001F39B File Offset: 0x0001D59B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetGridLineColor()
		{
			this.GridLineColor = SystemColors.ControlDark;
		}

		// Token: 0x0600028A RID: 650 RVA: 0x0001F3A8 File Offset: 0x0001D5A8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeGridLineColor()
		{
			return !this.b.Equals(SystemColors.ControlDark);
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x0600028B RID: 651 RVA: 0x0001F3C8 File Offset: 0x0001D5C8
		// (set) Token: 0x0600028C RID: 652 RVA: 0x0001F3D0 File Offset: 0x0001D5D0
		[Description("Indicates how lines lines between cells are drawn.")]
		[Category("Appearance")]
		[DefaultValue(GridLines.Both)]
		public GridLines GridLines
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(GridLines), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					this.n();
				}
			}
		}

		// Token: 0x0600028D RID: 653 RVA: 0x0001F405 File Offset: 0x0001D605
		internal GridLines ba()
		{
			if (this.a == GridLines.Default)
			{
				return GridLines.Both;
			}
			return this.a;
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x0600028E RID: 654 RVA: 0x0001F417 File Offset: 0x0001D617
		// (set) Token: 0x0600028F RID: 655 RVA: 0x0001F41F File Offset: 0x0001D61F
		[Category("Appearance")]
		[Description("Determines how grid lines are drawn.")]
		[DefaultValue(GridLineStyle.SmallDots)]
		public GridLineStyle GridLineStyle
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(GridLineStyle), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value == GridLineStyle.Default)
				{
					value = GridLineStyle.SmallDots;
				}
				if (this.a != value)
				{
					this.a = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000290 RID: 656 RVA: 0x0001F45A File Offset: 0x0001D65A
		// (set) Token: 0x06000291 RID: 657 RVA: 0x0001F46C File Offset: 0x0001D66C
		[Description("Determines when group total rows should be shown.")]
		[Category("Table View")]
		[DefaultValue(GroupTotals.Never)]
		public GroupTotals GroupTotals
		{
			get
			{
				return JNSDA.a(this.a.GroupTotalRows);
			}
			set
			{
				this.a.GroupTotalRows = JNSDA.a(value);
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000292 RID: 658 RVA: 0x0001F47F File Offset: 0x0001D67F
		// (set) Token: 0x06000293 RID: 659 RVA: 0x0001F491 File Offset: 0x0001D691
		[Description("Indicates whether the new row should appear as the last row or in top of rows.")]
		[DefaultValue(NewRowPosition.TopRow)]
		[Category("Appearance")]
		public NewRowPosition NewRowPosition
		{
			get
			{
				return JNSDA.a(this.a.NewRowPosition);
			}
			set
			{
				this.a.NewRowPosition = JNSDA.a(value);
			}
		}

		// Token: 0x06000294 RID: 660 RVA: 0x0001F4A4 File Offset: 0x0001D6A4
		internal NewRowPosition bb()
		{
			if (this.NewRowPosition == NewRowPosition.Default)
			{
				return NewRowPosition.TopRow;
			}
			return this.NewRowPosition;
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000295 RID: 661 RVA: 0x0001F4B6 File Offset: 0x0001D6B6
		// (set) Token: 0x06000296 RID: 662 RVA: 0x0001F4BE File Offset: 0x0001D6BE
		[DefaultValue(InheritableBoolean.True)]
		[Description("Indicates whether column headers should be drawn again in a table when the previous record is from another table.")]
		[Category("Table View")]
		public InheritableBoolean RepeatHeaders
		{
			get
			{
				return this.h;
			}
			set
			{
				if (!Enum.IsDefined(typeof(InheritableBoolean), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value == InheritableBoolean.Default)
				{
					value = InheritableBoolean.True;
				}
				if (this.h != value)
				{
					this.h = value;
					this.n();
				}
			}
		}

		// Token: 0x06000297 RID: 663 RVA: 0x0001F4F9 File Offset: 0x0001D6F9
		internal bool bc()
		{
			return this.h != InheritableBoolean.False;
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000298 RID: 664 RVA: 0x0001F507 File Offset: 0x0001D707
		// (set) Token: 0x06000299 RID: 665 RVA: 0x0001F519 File Offset: 0x0001D719
		[Description("Indicates whether a total row should be displayed at the end of the list.")]
		[DefaultValue(InheritableBoolean.False)]
		[Category("Table View")]
		public InheritableBoolean TotalRow
		{
			get
			{
				return JNSDA.a(this.a.TableTotalRows);
			}
			set
			{
				if (!Enum.IsDefined(typeof(InheritableBoolean), value))
				{
					throw new InvalidEnumArgumentException();
				}
				this.a.TableTotalRows = JNSDA.a(value, false);
			}
		}

		// Token: 0x0600029A RID: 666 RVA: 0x0001F54C File Offset: 0x0001D74C
		internal void p(GridEXTable A_1)
		{
			foreach (object obj in this.a)
			{
				GridEXRow gridEXRow = (GridEXRow)obj;
				if (A_1 == null || gridEXRow.Table == A_1)
				{
					gridEXRow.e();
					gridEXRow.e = false;
				}
			}
			this.n();
		}

		// Token: 0x0600029B RID: 667 RVA: 0x0001F5C0 File Offset: 0x0001D7C0
		internal void bd()
		{
			bool flag = false;
			GridEXRow[] array = new GridEXRow[this.a.Count];
			int num = 0;
			foreach (object obj in this.a)
			{
				GridEXRow gridEXRow = (GridEXRow)obj;
				array[num] = gridEXRow;
				num++;
			}
			foreach (GridEXRow gridEXRow2 in array)
			{
				if (gridEXRow2.RowType == RowType.GroupFooter || gridEXRow2.RowType == RowType.TotalRow)
				{
					gridEXRow2.c();
					flag = true;
				}
				if (gridEXRow2.RowType == RowType.GroupHeader)
				{
					gridEXRow2.c = true;
					flag = true;
				}
			}
			this.a.d();
			if (flag)
			{
				this.n();
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x0600029C RID: 668 RVA: 0x0001F698 File Offset: 0x0001D898
		// (set) Token: 0x0600029D RID: 669 RVA: 0x0001F6C0 File Offset: 0x0001D8C0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public bool DataChanged
		{
			get
			{
				return this.b != null && this.b.RowType != RowType.FilterRow && this.b.a();
			}
			set
			{
				if (this.b != null && value != this.b.a())
				{
					if (this.a != null)
					{
						this.a.b(false);
					}
					if (!value && !this.i(value))
					{
						return;
					}
					this.b.b(value);
					if (!value)
					{
						bool flag = this.B;
						this.B = false;
						if (this.b.RowType == RowType.NewRecord)
						{
							int row = this.Row;
							this.A = true;
							this.b.b(false);
							this.b.a().CancelEdit();
							this.m(row);
							this.A = false;
						}
						this.B = flag;
					}
					this.f(this.b);
					this.bd();
				}
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x0600029E RID: 670 RVA: 0x0001F786 File Offset: 0x0001D986
		// (set) Token: 0x0600029F RID: 671 RVA: 0x0001F794 File Offset: 0x0001D994
		[Obsolete("'CalendarNoneText' will be removed in future versions. Use GridEX.BuiltInTexts(GridEXBuiltInText.CalendarNoneButton) instead.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public string CalendarNoneText
		{
			get
			{
				return this.BuiltInTexts[GridEXBuiltInText.CalendarNoneButton];
			}
			set
			{
				this.BuiltInTexts[GridEXBuiltInText.CalendarNoneButton] = value;
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060002A0 RID: 672 RVA: 0x0001F7A3 File Offset: 0x0001D9A3
		// (set) Token: 0x060002A1 RID: 673 RVA: 0x0001F7B1 File Offset: 0x0001D9B1
		[Obsolete("'CalendarTodayText' will be removed in future versions. Use GridEX.BuiltInTexts(GridEXBuiltInText.CalendarTodayButton) instead.")]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string CalendarTodayText
		{
			get
			{
				return this.BuiltInTexts[GridEXBuiltInText.CalendarTodayButton];
			}
			set
			{
				this.BuiltInTexts[GridEXBuiltInText.CalendarTodayButton] = value;
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060002A2 RID: 674 RVA: 0x0001F7C0 File Offset: 0x0001D9C0
		// (set) Token: 0x060002A3 RID: 675 RVA: 0x0001F7D2 File Offset: 0x0001D9D2
		[Category("Table View")]
		[DefaultValue(GroupMode.Expanded)]
		[Description("Determines whether groups are collapsed or expanded by default.")]
		public GroupMode GroupMode
		{
			get
			{
				return JNSDA.a(this.a.GroupMode);
			}
			set
			{
				this.a.GroupMode = JNSDA.a(value);
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060002A4 RID: 676 RVA: 0x0001F7E5 File Offset: 0x0001D9E5
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int RecordCount
		{
			get
			{
				return this.a.a();
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060002A5 RID: 677 RVA: 0x0001F7F2 File Offset: 0x0001D9F2
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public int RowCount
		{
			get
			{
				if (this.aP() == null)
				{
					return 0;
				}
				if (this.aP().IsIndexSuspend)
				{
					return this.a;
				}
				return this.aP().Count;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060002A6 RID: 678 RVA: 0x0001F81D File Offset: 0x0001DA1D
		// (set) Token: 0x060002A7 RID: 679 RVA: 0x0001F825 File Offset: 0x0001DA25
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Obsolete("'RecordNavigatorText' will be removed in future versions. Use GridEX.BuiltInTexts(GridEXBuiltInText.RecordNavigator) instead.")]
		public string RecordNavigatorText
		{
			get
			{
				return this.be();
			}
			set
			{
				this.b(value);
			}
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x0001F82E File Offset: 0x0001DA2E
		private string be()
		{
			if (this.a != null)
			{
				return this.a.j() + global::a.a("ᓥ") + this.a.k();
			}
			return string.Empty;
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x0001F864 File Offset: 0x0001DA64
		private new void b(string A_1)
		{
			if (A_1 == null || A_1.IndexOf(global::a.a("ᓥ")) == -1)
			{
				A_1 += global::a.a("ᓥ");
			}
			int num = A_1.IndexOf(global::a.a("ᓥ"));
			string a_ = A_1.Substring(0, num);
			string a_2 = A_1.Substring(num + 1);
			if (this.a != null)
			{
				this.a.a(a_);
				this.a.b(a_2);
			}
		}

		// Token: 0x060002AA RID: 682 RVA: 0x0001F8DD File Offset: 0x0001DADD
		internal void bf()
		{
			if (this.a != null)
			{
				this.b(this.a[GridEXBuiltInText.RecordNavigator]);
			}
			this.n();
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060002AB RID: 683 RVA: 0x0001F8FF File Offset: 0x0001DAFF
		// (set) Token: 0x060002AC RID: 684 RVA: 0x0001F914 File Offset: 0x0001DB14
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public EditMode EditMode
		{
			get
			{
				if (this.a != null || this.c != null)
				{
					return EditMode.EditOn;
				}
				return EditMode.EditOff;
			}
			set
			{
				if (!Enum.IsDefined(typeof(EditMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.EditMode != value)
				{
					if (value == EditMode.EditOn)
					{
						this.a(false, '\0', false);
						return;
					}
					this.aC();
				}
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060002AD RID: 685 RVA: 0x0001F950 File Offset: 0x0001DB50
		// (set) Token: 0x060002AE RID: 686 RVA: 0x0001F958 File Offset: 0x0001DB58
		[Description("Determines whether the control should scroll its contents while the user drags the scroll thumb along the vertical scroll bar.")]
		[Category("Behavior")]
		[DefaultValue(true)]
		public bool ContinuousScroll
		{
			get
			{
				return this.N;
			}
			set
			{
				this.N = value;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060002AF RID: 687 RVA: 0x0001F961 File Offset: 0x0001DB61
		// (set) Token: 0x060002B0 RID: 688 RVA: 0x0001F969 File Offset: 0x0001DB69
		[DefaultValue(false)]
		[Description("Indicates whether the control displays empty rows below the last row.")]
		[Category("Appearance")]
		public bool EmptyRows
		{
			get
			{
				return this.O;
			}
			set
			{
				if (this.O != value)
				{
					this.O = value;
					this.n();
				}
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060002B1 RID: 689 RVA: 0x0001F981 File Offset: 0x0001DB81
		// (set) Token: 0x060002B2 RID: 690 RVA: 0x0001F989 File Offset: 0x0001DB89
		[DefaultValue(true)]
		[Category("Behavior")]
		[Description("Indicates whether the user can drag columns.")]
		public bool AllowColumnDrag
		{
			get
			{
				return this.P;
			}
			set
			{
				this.P = value;
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060002B3 RID: 691 RVA: 0x0001F992 File Offset: 0x0001DB92
		// (set) Token: 0x060002B4 RID: 692 RVA: 0x0001F99A File Offset: 0x0001DB9A
		[Category("Table View")]
		[Description("Indicates whether groups can be expanded and collapsed.")]
		[DefaultValue(InheritableBoolean.True)]
		public InheritableBoolean ExpandableGroups
		{
			get
			{
				return this.i;
			}
			set
			{
				if (!Enum.IsDefined(typeof(InheritableBoolean), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.i != value)
				{
					this.i = value;
					this.n();
				}
			}
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x0001F9CF File Offset: 0x0001DBCF
		internal bool bg()
		{
			return this.i != InheritableBoolean.False;
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060002B6 RID: 694 RVA: 0x0001F9DD File Offset: 0x0001DBDD
		// (set) Token: 0x060002B7 RID: 695 RVA: 0x0001F9E5 File Offset: 0x0001DBE5
		[DefaultValue(0f)]
		[Description("The default percentage used in format styles with Blend empty. Valid values are from 0 to 1")]
		[Category("Predefined Styles")]
		public float DefaultBlend
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value < 0f || value > 1f)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (this.a != value)
				{
					this.a = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060002B8 RID: 696 RVA: 0x0001FA13 File Offset: 0x0001DC13
		// (set) Token: 0x060002B9 RID: 697 RVA: 0x0001FA1B File Offset: 0x0001DC1B
		[Description("The color that blends with the BackColor of format styles with Blend greater than 0")]
		[Category("Appearance")]
		public Color BlendColor
		{
			get
			{
				return this.c;
			}
			set
			{
				if (value.IsEmpty)
				{
					throw new ArgumentException();
				}
				if (!this.c.Equals(value))
				{
					this.c = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x060002BA RID: 698 RVA: 0x0001FA52 File Offset: 0x0001DC52
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetBlendColor()
		{
			this.BlendColor = SystemColors.Window;
		}

		// Token: 0x060002BB RID: 699 RVA: 0x0001FA5F File Offset: 0x0001DC5F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBlendColor()
		{
			return !this.c.Equals(SystemColors.Window);
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060002BC RID: 700 RVA: 0x0001FA7F File Offset: 0x0001DC7F
		// (set) Token: 0x060002BD RID: 701 RVA: 0x0001FA87 File Offset: 0x0001DC87
		[Category("Appearance")]
		[Description("Determines the style of the focus rectangle around the active row.")]
		[DefaultValue(FocusStyle.Dotted)]
		public FocusStyle FocusStyle
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(FocusStyle), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.a)
				{
					this.a = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060002BE RID: 702 RVA: 0x0001FABC File Offset: 0x0001DCBC
		// (set) Token: 0x060002BF RID: 703 RVA: 0x0001FAC4 File Offset: 0x0001DCC4
		[Description("Determines whether borders should be drawn in flat headers.")]
		[DefaultValue(true)]
		[Category("Appearance")]
		public bool FlatBorderInHeaders
		{
			get
			{
				return this.Q;
			}
			set
			{
				if (value != this.Q)
				{
					this.Q = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060002C0 RID: 704 RVA: 0x0001FADC File Offset: 0x0001DCDC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public GridEXDropDownCollection DropDowns
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060002C1 RID: 705 RVA: 0x0001FAE4 File Offset: 0x0001DCE4
		// (set) Token: 0x060002C2 RID: 706 RVA: 0x0001FAEC File Offset: 0x0001DCEC
		[Description("Indicates whether the EditorsControlStyle should be used to draw buttons and scroll bars in cell editors.")]
		[DefaultValue(false)]
		[Category("Appearance")]
		public bool HasEditorsControlStyle
		{
			get
			{
				return this.R;
			}
			set
			{
				this.R = value;
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060002C3 RID: 707 RVA: 0x0001FAF5 File Offset: 0x0001DCF5
		[Description("The ControlStyle object used to draw buttons and drop down in cell editors.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Category("Appearance")]
		public ControlStyle EditorsControlStyle
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060002C4 RID: 708 RVA: 0x0001FAFD File Offset: 0x0001DCFD
		// (set) Token: 0x060002C5 RID: 709 RVA: 0x0001FB05 File Offset: 0x0001DD05
		[DefaultValue(TabKeyBehavior.ColumnNavigation)]
		[Category("Behavior")]
		[Description("Determines how GridEX behaves when Tab key is pressed.")]
		public TabKeyBehavior TabKeyBehavior
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(TabKeyBehavior), value))
				{
					throw new InvalidEnumArgumentException();
				}
				this.a = value;
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060002C6 RID: 710 RVA: 0x0001FB2B File Offset: 0x0001DD2B
		// (set) Token: 0x060002C7 RID: 711 RVA: 0x0001FB33 File Offset: 0x0001DD33
		[Description("Determines how GridEX acts when the enter key is pressed.")]
		[Category("Behavior")]
		[DefaultValue(EnterKeyBehavior.NextRow)]
		public EnterKeyBehavior EnterKeyBehavior
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060002C8 RID: 712 RVA: 0x0001FB3C File Offset: 0x0001DD3C
		// (set) Token: 0x060002C9 RID: 713 RVA: 0x0001FB44 File Offset: 0x0001DD44
		[Category("Behavior")]
		[Description("Indicates whether escape key is handled by the control to cancel edition.")]
		[DefaultValue(true)]
		public bool AcceptsEscape
		{
			get
			{
				return this.S;
			}
			set
			{
				this.S = value;
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060002CA RID: 714 RVA: 0x0001FB4D File Offset: 0x0001DD4D
		// (set) Token: 0x060002CB RID: 715 RVA: 0x0001FB55 File Offset: 0x0001DD55
		[Obsolete("ImageListSource is no longer supported. ExternalImageList and InternalImageList are deprecated. use ImageList property instead.")]
		[Category("Behavior")]
		[DefaultValue(ImageSource.ExternalImageList)]
		[Description("Indicates whether an external or the internal image list should be used.")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		public ImageSource ImageSource
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060002CC RID: 716 RVA: 0x0001FB5E File Offset: 0x0001DD5E
		[Obsolete("InternalImageList is no longer supported. Use ImageList property instead.")]
		[Description("Represents the ImageList used when ImageSource is equal to InternalImageList.")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public ImageList InternalImageList
		{
			get
			{
				return this.bh();
			}
		}

		// Token: 0x060002CD RID: 717 RVA: 0x0001FB66 File Offset: 0x0001DD66
		private ImageList bh()
		{
			if (this.b == null)
			{
				this.b = new ImageList();
			}
			return this.b;
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060002CE RID: 718 RVA: 0x0001FB81 File Offset: 0x0001DD81
		// (set) Token: 0x060002CF RID: 719 RVA: 0x0001FB89 File Offset: 0x0001DD89
		[DefaultValue(true)]
		[Description("Indicates whether cards should be centered in single card view.")]
		[Category("Card View")]
		public bool CenterSingleCard
		{
			get
			{
				return this.T;
			}
			set
			{
				if (value != this.T)
				{
					this.T = value;
					if (this.a == View.SingleCard)
					{
						this.n();
					}
				}
			}
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x0001FBAA File Offset: 0x0001DDAA
		internal Image bi()
		{
			if (base.a(ThemedArea.EditControls))
			{
				return this.c(14);
			}
			return this.c(2);
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x0001FBC5 File Offset: 0x0001DDC5
		private void f(object A_1, MouseEventArgs A_2)
		{
			this.OnMouseWheel(A_2);
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x0001FBD0 File Offset: 0x0001DDD0
		protected override void OnMouseWheel(MouseEventArgs e)
		{
			if (this.a != null)
			{
				if (this.a.w())
				{
					return;
				}
				if (this.a.c(e.Delta))
				{
					return;
				}
			}
			if (this.a == View.CardView)
			{
				if (base.i())
				{
					if (e.Delta < 0)
					{
						JNSDR jnsdr = base.j();
						jnsdr.e(jnsdr.g() + base.j().h());
					}
					else if (e.Delta > 0)
					{
						JNSDR jnsdr2 = base.j();
						jnsdr2.e(jnsdr2.g() - base.j().h());
					}
				}
				base.OnMouseWheel(e);
				return;
			}
			base.OnMouseWheel(e);
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060002D3 RID: 723 RVA: 0x0001FC75 File Offset: 0x0001DE75
		// (set) Token: 0x060002D4 RID: 724 RVA: 0x0001FC7D File Offset: 0x0001DE7D
		[DefaultValue("")]
		[Browsable(false)]
		[Localizable(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Description("The text displayed in an empty filter row.")]
		[Category("Localization")]
		[Obsolete("'FilterRowInfoText' will be removed in future versions. Use GridEX.BuiltInTexts(GridEXBuiltInText.FilterRowInfo) instead.")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string FilterRowInfoText
		{
			get
			{
				return this.bj();
			}
			set
			{
				this.c(value);
			}
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x0001FC86 File Offset: 0x0001DE86
		internal string bj()
		{
			return this.a[GridEXBuiltInText.FilterRowInfoText];
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x0001FC95 File Offset: 0x0001DE95
		internal void c(string A_1)
		{
			if (this.bj() != A_1)
			{
				this.a[GridEXBuiltInText.FilterRowInfoText] = A_1;
			}
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x0001FCB3 File Offset: 0x0001DEB3
		public object GetValue(int columnIndex)
		{
			return this.GetValue(this.CurrentTable.Columns[columnIndex]);
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x0001FCCC File Offset: 0x0001DECC
		public object GetValue(GridEXColumn column)
		{
			if (this.a != null && this.a.Column == column)
			{
				return this.a.Value;
			}
			if (this.b != null)
			{
				if (this.a == column && this.a != null && column != null)
				{
					EditType editType = column.EditType;
					if (this.b.RowType == RowType.FilterRow && column.FilterEditType != FilterEditType.SameAsEditType)
					{
						if (column.FilterEditType == FilterEditType.NoEdit)
						{
							editType = EditType.NoEdit;
						}
						else
						{
							editType = EditType.TextBox;
						}
					}
					if (editType != EditType.NoEdit)
					{
						return this.a.k();
					}
				}
				return this.b.Cells[column].Value;
			}
			return null;
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x0001FD6C File Offset: 0x0001DF6C
		public object GetValue(string columnKey)
		{
			return this.GetValue(this.CurrentTable.Columns[columnKey]);
		}

		// Token: 0x060002DA RID: 730 RVA: 0x0001FD85 File Offset: 0x0001DF85
		public void SetValue(int columnIndex, object value)
		{
			this.SetValue(this.CurrentTable.Columns[columnIndex], value);
		}

		// Token: 0x060002DB RID: 731 RVA: 0x0001FDA0 File Offset: 0x0001DFA0
		public void SetValue(GridEXColumn column, object value)
		{
			if (this.b == null || (this.b.RowType != RowType.Record && this.b.RowType != RowType.NewRecord && this.b.RowType != RowType.FilterRow))
			{
				throw new InvalidOperationException(global::a.a("ᒾᓗᓊᓋᓕᓎᒉᓝᓘᒉᓜᓎᓝᒉᓟᓊᓕᓞᓎᒉᓋᓎᓌᓊᓞᓜᓎᒉᓝᓑᓎᓛᓎᒉᓒᓜᒉᓗᓘᒉᓛᓘᓠᒉᓜᓎᓕᓎᓌᓝᓎᓍ"));
			}
			if (this.a != column || this.a == null || column.EditType == EditType.NoEdit)
			{
				if (value is string && column.Type != typeof(string) && column.BoundMode != ColumnBoundMode.UnboundFetch)
				{
					try
					{
						value = PropertyValue.ConvertValue((string)value, column.Type);
					}
					catch
					{
					}
				}
				bool dataChanged = this.DataChanged;
				if (this.a == UpdateMode.CellUpdate && this.b.RowType != RowType.FilterRow)
				{
					if (!this.b.h && (this.b.RowType == RowType.Record || this.b.RowType == RowType.NewRecord))
					{
						this.aI();
						this.b.g();
					}
					GridEXCell gridEXCell = this.b.Cells[column];
					if (gridEXCell.Column.ColumnType == ColumnType.BoundImage)
					{
						if (value == null)
						{
							gridEXCell.Value = null;
						}
						else if (value is Image)
						{
							MemoryStream memoryStream = new MemoryStream();
							Image image = (Image)value;
							image = JNSDI.a(image, gridEXCell.Column.BoundImageMaskColor);
							image.Save(memoryStream, ImageFormat.Bmp);
							image.Dispose();
							memoryStream.Flush();
							memoryStream.Position = 0L;
							byte[] array = new byte[memoryStream.Length];
							memoryStream.Read(array, 0, (int)memoryStream.Length);
							memoryStream.Close();
							gridEXCell.Value = array;
						}
						else
						{
							gridEXCell.Value = value;
						}
					}
					else
					{
						gridEXCell.Value = value;
					}
				}
				this.b.Cells[column].a(value, true);
				if (!dataChanged)
				{
					if (this.b.RowType == RowType.NewRecord && this.b.Table.a() == NewRowPosition.BottomRow)
					{
						JanusNewDataRow janusNewDataRow = (JanusNewDataRow)this.b.a();
						janusNewDataRow.AddExtraNewRow();
					}
					if (this.b.RowType != RowType.FilterRow)
					{
						this.OnFirstChange(new RowActionEventArgs(this.b));
					}
				}
				if (this.a == column && this.a != null && this.a.EditType == EditType.NoEdit)
				{
					this.a.a(this.b.Cells[column].Text);
				}
				base.Invalidate();
				return;
			}
			this.a.a(value);
			if (this.a != null)
			{
				this.a.b(true);
				return;
			}
		}

		// Token: 0x060002DC RID: 732 RVA: 0x0002004C File Offset: 0x0001E24C
		public void SetValue(string columnKey, object value)
		{
			this.SetValue(this.CurrentTable.Columns[columnKey], value);
		}

		// Token: 0x060002DD RID: 733 RVA: 0x00020066 File Offset: 0x0001E266
		public override void Refresh()
		{
			if (this.CurrentRow != null)
			{
				this.CurrentRow.Format();
			}
			this.l(!this.DataChanged);
		}

		// Token: 0x060002DE RID: 734 RVA: 0x0002008C File Offset: 0x0001E28C
		public void Refetch()
		{
			this.DataChanged = false;
			object[] array = null;
			if (this.a != null && this.FilterMode != FilterMode.None && this.RootTable != null && this.RootTable.Columns.Count > 0)
			{
				array = new object[this.RootTable.Columns.Count];
				for (int i = 0; i < this.RootTable.Columns.Count; i++)
				{
					array[i] = this.a.Cells[i].Value;
				}
			}
			this.a.Refresh(true);
			this.m();
			try
			{
				if (array != null && this.a == FilterMode.Automatic)
				{
					this.a = this.aj();
					for (int j = 0; j < array.Length; j++)
					{
						GridEXCell gridEXCell = this.a.Cells[j];
						gridEXCell.a(array[j], true);
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060002DF RID: 735 RVA: 0x00020180 File Offset: 0x0001E380
		// (set) Token: 0x060002E0 RID: 736 RVA: 0x00020188 File Offset: 0x0001E388
		[Category("Table View")]
		[Description("Indicates whether table headers should be displayed.")]
		[DefaultValue(InheritableBoolean.False)]
		public InheritableBoolean TableHeaders
		{
			get
			{
				return this.j;
			}
			set
			{
				if (!Enum.IsDefined(typeof(InheritableBoolean), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.j != value)
				{
					this.j = value;
					this.n();
				}
			}
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x000201BD File Offset: 0x0001E3BD
		internal bool bk()
		{
			return this.j == InheritableBoolean.True;
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060002E2 RID: 738 RVA: 0x000201CB File Offset: 0x0001E3CB
		// (set) Token: 0x060002E3 RID: 739 RVA: 0x000201D3 File Offset: 0x0001E3D3
		[Category("Appearance")]
		[Description("Determines which areas of the control should be drawn by the developer.")]
		[DefaultValue(GridEXOwnerDrawnArea.None)]
		[TypeConverter(typeof(FlagsEnumConverter))]
		[Editor(typeof(FlagsEnumEditor), typeof(UITypeEditor))]
		public GridEXOwnerDrawnArea OwnerDrawnAreas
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
					this.n();
				}
			}
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x000201EC File Offset: 0x0001E3EC
		private new int a(Graphics A_1, object A_2, GridEXFormatStyle A_3, JNSCC A_4, Image A_5, GridEXColumn A_6)
		{
			ILookUpTable a_ = null;
			if (A_6.ValueList != null && A_6.ValueList.ReplaceValues)
			{
				a_ = A_6.ValueList;
			}
			else if (A_6.DropDown != null && A_6.DropDown.ReplaceValues)
			{
				a_ = A_6.DropDown;
			}
			int num = JNSAD.a(A_1, A_2, a_, this.ag(), A_3.a(this.Font), A_4);
			if (A_6 != null)
			{
				num += A_6.LeftMargin + A_6.RightMargin;
			}
			else
			{
				num += 2;
			}
			if (num < 8)
			{
				num = 8;
			}
			return num + 3;
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x00020280 File Offset: 0x0001E480
		private new int a(Graphics A_1, string A_2, GridEXFormatStyle A_3, JNSCC A_4, Image A_5, GridEXColumn A_6)
		{
			if (!JNSDI.b(A_2))
			{
				A_2 = JNSDI.a(A_2);
			}
			int num = 0;
			if (A_5 != null && A_5.Width > 8 && (A_3.ImageHorizontalAlignment == ImageHorizontalAlignment.AfterText || A_3.ImageHorizontalAlignment == ImageHorizontalAlignment.BeforeText || A_3.ImageHorizontalAlignment == ImageHorizontalAlignment.Empty))
			{
				num += A_5.Width + 2;
			}
			if (A_2 != null && A_2.Length > 0)
			{
				bool a_ = false;
				if (A_6 != null)
				{
					a_ = A_6.WordWrap;
				}
				int num2 = (int)A_4.a(A_1, A_2, A_3.a(this.Font), 0, a_).Width;
				num += num2;
			}
			if (A_6 != null)
			{
				num += A_6.LeftMargin + A_6.RightMargin;
			}
			else
			{
				num += 2;
			}
			if (num < 8)
			{
				num = 8;
			}
			return num + 3;
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x00020338 File Offset: 0x0001E538
		private new void a(ArrayList A_1, GridEXTable A_2, JanusRow A_3, bool A_4)
		{
			if (!A_3.IsVirtualRow() && A_3.Table == A_2)
			{
				A_1.Add(A_3);
				JanusGroupRow janusGroupRow = A_3 as JanusGroupRow;
				if (janusGroupRow != null && janusGroupRow.TotalRow != null && (A_4 || janusGroupRow.TotalRow.IsRowVisible()))
				{
					A_1.Add(janusGroupRow.TotalRow);
				}
			}
			if (A_3.ChildrenLoaded)
			{
				if (A_3.Expanded || A_4 || A_3 is JanusGroupRow)
				{
					foreach (object obj in ((IEnumerable)A_3.Rows))
					{
						JanusRow a_ = (JanusRow)obj;
						this.a(A_1, A_2, a_, A_4);
					}
				}
				JanusTableRow janusTableRow = A_3 as JanusTableRow;
				if (janusTableRow != null && janusTableRow.TotalRow != null && (A_4 || janusTableRow.TotalRow.IsRowVisible()))
				{
					A_1.Add(janusTableRow.TotalRow);
				}
			}
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x00020430 File Offset: 0x0001E630
		internal new void a(GridEXColumn A_1, bool A_2)
		{
			if (base.IsDisposed || base.Disposing || this.i() == null)
			{
				return;
			}
			if (this.View != View.TableView)
			{
				return;
			}
			if (A_1 == null)
			{
				return;
			}
			ArrayList arrayList = new ArrayList();
			Graphics a_ = base.CreateGraphics();
			ColumnAutoSizeMode columnAutoSizeMode = A_1.a(this);
			switch (columnAutoSizeMode)
			{
			case ColumnAutoSizeMode.AllCellsAndHeader:
			case ColumnAutoSizeMode.AllCells:
				if (this.a != null && this.a.RootRow != null)
				{
					if (A_1.Table.a() == A_1)
					{
						this.a(arrayList, A_1.Table, this.a.RootRow, false);
					}
					else
					{
						this.a(arrayList, A_1.Table, this.a.RootRow, false);
					}
				}
				break;
			case ColumnAutoSizeMode.DiaplayedCells:
			case ColumnAutoSizeMode.DisplayedCellsAndHeader:
				while (!this.g)
				{
					this.a(a_);
				}
				foreach (object obj in this.a)
				{
					JNSM jnsm = (JNSM)obj;
					if (jnsm.Table == A_1.Table && jnsm.GridEXRow != null && jnsm.GridEXRow.a() != null)
					{
						arrayList.Add(jnsm.GridEXRow.a());
					}
				}
				break;
			}
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			if (columnAutoSizeMode == ColumnAutoSizeMode.AllCellsAndHeader || columnAutoSizeMode == ColumnAutoSizeMode.ColumnHeader || columnAutoSizeMode == ColumnAutoSizeMode.DisplayedCellsAndHeader)
			{
				GridEXFormatStyle gridEXFormatStyle = this.b(A_1.Table);
				GridEXFormatStyle gridEXFormatStyle2 = gridEXFormatStyle.a(A_1.HeaderStyle);
				Image a_2 = null;
				if (A_1.HeaderImage != null)
				{
					a_2 = A_1.HeaderImage;
				}
				else
				{
					ImageList imageList = this.ag();
					if (A_1.HeaderImageKey.Length > 0)
					{
						if (imageList.Images.ContainsKey(A_1.HeaderImageKey))
						{
							a_2 = imageList.Images[A_1.HeaderImageKey];
						}
					}
					else if (A_1.HeaderImageIndex >= 0 && A_1.HeaderImageIndex < imageList.Images.Count)
					{
						a_2 = imageList.Images[A_1.HeaderImageIndex];
					}
				}
				JNSCC jnscc = A_1.b(gridEXFormatStyle2, !base.UseCompatibleTextRendering);
				num2 = this.a(a_, A_1.Caption, gridEXFormatStyle2, jnscc, a_2, null) + 3;
				jnscc.c();
				if (A_1.SortOrder != Janus.Windows.GridEX.SortOrder.Unsorted)
				{
					num2 += 12;
				}
				gridEXFormatStyle2.d();
				gridEXFormatStyle.d();
			}
			if (columnAutoSizeMode != ColumnAutoSizeMode.ColumnHeader && A_1.ColumnType == ColumnType.BoundImage && !A_1.BoundImageSize.IsEmpty)
			{
				int num4 = A_1.BoundImageSize.Width + A_1.LeftMargin + A_1.RightMargin + 2;
				if (num2 < num4)
				{
					A_1.Width = num4;
				}
			}
			else
			{
				this.aP();
				foreach (object obj2 in arrayList)
				{
					JanusRow janusRow = (JanusRow)obj2;
					if (janusRow.Table == A_1.Table && (janusRow is JanusDataRow || janusRow is JanusTotalRow || janusRow is JanusGroupRow))
					{
						GridEXRow gridEXRow = this.g(janusRow);
						switch (gridEXRow.RowType)
						{
						case RowType.Record:
						{
							GridEXFormatStyle a_3 = this.a(gridEXRow.Table, gridEXRow.Position);
							num3 = this.a(a_, gridEXRow, a_3, A_1);
							break;
						}
						case RowType.GroupHeader:
						{
							GridEXFormatStyle a_3 = this.g(gridEXRow.Table);
							num3 = this.c(a_, gridEXRow, a_3, A_1);
							break;
						}
						case RowType.GroupFooter:
						{
							GridEXFormatStyle a_3 = this.h(gridEXRow.Table);
							num3 = this.b(a_, gridEXRow, a_3, A_1);
							break;
						}
						case RowType.TotalRow:
						{
							GridEXFormatStyle a_3 = this.f(gridEXRow.Table);
							num3 = this.d(a_, gridEXRow, a_3, A_1);
							break;
						}
						}
						if (num3 > num2)
						{
							num2 = num3;
						}
						num++;
					}
				}
				if (A_1.a() != ButtonStyle.NoButton)
				{
					num2 += SystemInformation.VerticalScrollBarWidth;
				}
				num2 += 2;
			}
			num2 += 2;
			if (A_1.Table == this.RootTable && A_1.Table.a() == A_1 && A_1.Visible && A_1.a().a() == 1)
			{
				int num5 = base.ClientRectangle.Width;
				if (A_1.Table.e())
				{
					num5 -= A_1.Table.RowHeaderWidth;
				}
				if (num2 < num5)
				{
					num2 = num5;
				}
			}
			if (A_2)
			{
				SizingColumnEventArgs sizingColumnEventArgs = new SizingColumnEventArgs(A_1, num2, false);
				this.OnSizingColumn(sizingColumnEventArgs);
				if (sizingColumnEventArgs.Cancel)
				{
					return;
				}
				num2 = sizingColumnEventArgs.ProposedWidth;
			}
			if (this.M)
			{
				bool allowSize = A_1.AllowSize;
				A_1.AllowSize = false;
				A_1.Width = num2;
				this.t();
				A_1.AllowSize = allowSize;
				A_1.Table.d = true;
				this.n();
			}
			else
			{
				A_1.Width = num2;
			}
			if (A_2)
			{
				this.OnColumnAutoSize(new ColumnActionEventArgs(A_1));
			}
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x00020960 File Offset: 0x0001EB60
		private new int a(Graphics A_1, GridEXRow A_2, GridEXFormatStyle A_3, GridEXColumn A_4)
		{
			if (A_4.ColumnType == ColumnType.CheckBox)
			{
				return 18;
			}
			if (A_4.ColumnType == ColumnType.BoundImage)
			{
				if (!A_4.BoundImageSize.IsEmpty)
				{
					try
					{
						Image image = (Image)A_2.Cells[A_4.Index].Value;
						if (image != null)
						{
							return image.Width + A_4.LeftMargin + A_4.RightMargin + 2;
						}
						return 0;
					}
					catch
					{
						return 0;
					}
				}
				return A_4.BoundImageSize.Width;
			}
			GridEXFormatStyle gridEXFormatStyle = A_3.a(A_2.RowStyle);
			GridEXFormatStyle gridEXFormatStyle2 = gridEXFormatStyle.a(A_2.a());
			GridEXFormatStyle gridEXFormatStyle3;
			if (A_4.ColumnType == ColumnType.Link)
			{
				gridEXFormatStyle3 = gridEXFormatStyle2.a(this.b);
			}
			else
			{
				gridEXFormatStyle3 = gridEXFormatStyle2;
			}
			GridEXFormatStyle gridEXFormatStyle4 = gridEXFormatStyle3.a(A_4.CellStyle);
			GridEXFormatStyle gridEXFormatStyle5 = gridEXFormatStyle4.a(A_2.Cells[A_4.Index].a());
			GridEXFormatStyle gridEXFormatStyle6 = gridEXFormatStyle5.a(A_2.Cells[A_4.Index].FormatStyle);
			Image a_ = null;
			if (A_4.ColumnType == ColumnType.Image || A_4.ColumnType == ColumnType.ImageAndText)
			{
				a_ = A_2.Cells[A_4.Index].a(this.ag());
			}
			string a_2 = global::a.a("");
			if (A_4.ColumnType == ColumnType.Text || A_4.ColumnType == ColumnType.ImageAndText || A_4.ColumnType == ColumnType.Link || A_4.MultipleValues)
			{
				a_2 = A_2.Cells[A_4.Index].Text;
			}
			JNSCC jnscc = A_4.a(gridEXFormatStyle6, !base.UseCompatibleTextRendering);
			int num = -1;
			if (A_4.MultipleValues)
			{
				num = this.a(A_1, A_2.Cells[A_4.Index].Value, gridEXFormatStyle6, jnscc, a_, A_4);
			}
			if (num == -1)
			{
				num = this.a(A_1, a_2, gridEXFormatStyle6, jnscc, a_, A_4);
			}
			jnscc.c();
			if (A_4.Table.a() == A_4)
			{
				int num2 = JNSEE.a(A_2.a()) + 1;
				num2 *= A_4.Table.c();
				num += num2 - 4;
			}
			if (A_4.ShowRowSelector)
			{
				num += 16;
			}
			if (gridEXFormatStyle6 != gridEXFormatStyle5)
			{
				gridEXFormatStyle6.d();
			}
			if (gridEXFormatStyle5 != gridEXFormatStyle4)
			{
				gridEXFormatStyle5.d();
			}
			if (gridEXFormatStyle4 != gridEXFormatStyle3)
			{
				gridEXFormatStyle4.d();
			}
			if (gridEXFormatStyle3 != gridEXFormatStyle2)
			{
				gridEXFormatStyle3.d();
			}
			if (gridEXFormatStyle2 != gridEXFormatStyle)
			{
				gridEXFormatStyle2.d();
			}
			if (gridEXFormatStyle != A_3)
			{
				gridEXFormatStyle.d();
			}
			return num;
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x00020C14 File Offset: 0x0001EE14
		private new int b(Graphics A_1, GridEXRow A_2, GridEXFormatStyle A_3, GridEXColumn A_4)
		{
			GridEXFormatStyle gridEXFormatStyle = A_3.a(A_2.Group.a());
			GridEXFormatStyle gridEXFormatStyle2 = gridEXFormatStyle.a(A_2.RowStyle);
			GridEXFormatStyle gridEXFormatStyle3 = gridEXFormatStyle2.a(A_2.Cells[A_4.Index].FormatStyle);
			Image a_ = A_2.Cells[A_4.Index].a(this.ag());
			string a_2 = global::a.a("");
			a_2 = A_2.Cells[A_4.Index].Text;
			JNSCC jnscc = A_4.a(gridEXFormatStyle3, !base.UseCompatibleTextRendering);
			int result = this.a(A_1, a_2, gridEXFormatStyle3, jnscc, a_, A_4);
			jnscc.c();
			gridEXFormatStyle3.d();
			gridEXFormatStyle2.d();
			gridEXFormatStyle.d();
			return result;
		}

		// Token: 0x060002EA RID: 746 RVA: 0x00020CE0 File Offset: 0x0001EEE0
		private int c(Graphics A_1, GridEXRow A_2, GridEXFormatStyle A_3, GridEXColumn A_4)
		{
			GridEXFormatStyle gridEXFormatStyle = A_3.a(A_2.Group.a());
			GridEXFormatStyle gridEXFormatStyle2 = gridEXFormatStyle.a(A_2.RowStyle);
			GridEXGroupHeaderTotal gridEXGroupHeaderTotal = A_2.Cells[A_4].c as GridEXGroupHeaderTotal;
			GridEXFormatStyle gridEXFormatStyle3 = null;
			GridEXFormatStyle gridEXFormatStyle4;
			if (gridEXGroupHeaderTotal != null)
			{
				gridEXFormatStyle3 = gridEXFormatStyle2.a(gridEXGroupHeaderTotal.FormatStyle);
				gridEXFormatStyle4 = gridEXFormatStyle3.a(A_2.Cells[A_4.Index].FormatStyle);
			}
			else
			{
				gridEXFormatStyle4 = gridEXFormatStyle2.a(A_2.Cells[A_4.Index].FormatStyle);
			}
			Image a_ = A_2.Cells[A_4.Index].a(this.ag());
			string a_2 = global::a.a("");
			a_2 = A_2.Cells[A_4.Index].Text;
			JNSCC jnscc = A_4.a(gridEXFormatStyle4, !base.UseCompatibleTextRendering);
			int result = this.a(A_1, a_2, gridEXFormatStyle4, jnscc, a_, A_4);
			jnscc.c();
			gridEXFormatStyle4.d();
			gridEXFormatStyle2.d();
			gridEXFormatStyle.d();
			if (gridEXFormatStyle3 != null)
			{
				gridEXFormatStyle3.d();
			}
			return result;
		}

		// Token: 0x060002EB RID: 747 RVA: 0x00020E08 File Offset: 0x0001F008
		private int d(Graphics A_1, GridEXRow A_2, GridEXFormatStyle A_3, GridEXColumn A_4)
		{
			GridEXFormatStyle gridEXFormatStyle = A_3.a(A_2.RowStyle);
			GridEXFormatStyle gridEXFormatStyle2 = gridEXFormatStyle.a(A_2.Cells[A_4.Index].FormatStyle);
			Image a_ = A_2.Cells[A_4.Index].a(this.ag());
			string a_2 = global::a.a("");
			a_2 = A_2.Cells[A_4.Index].Text;
			JNSCC jnscc = A_4.a(gridEXFormatStyle2, !base.UseCompatibleTextRendering);
			int result = this.a(A_1, a_2, gridEXFormatStyle2, jnscc, a_, A_4);
			jnscc.c();
			gridEXFormatStyle2.d();
			gridEXFormatStyle.d();
			return result;
		}

		// Token: 0x060002EC RID: 748 RVA: 0x00020EBC File Offset: 0x0001F0BC
		protected override void OnDoubleClick(EventArgs e)
		{
			Point point = base.PointToClient(Control.MousePosition);
			this.j = false;
			if (this.a == MouseButtons.Left)
			{
				Point point2 = base.PointToClient(Control.MousePosition);
				JNSN jnsn = this.h(point2.X, point2.Y);
				if (jnsn != null && jnsn.a != null)
				{
					this.a(jnsn.a, true);
					return;
				}
				if (this.b != null)
				{
					GridArea gridArea = this.HitTest(point2.X, point2.Y);
					if (gridArea == GridArea.GroupRow)
					{
						this.e(this.b.a());
					}
					else if (gridArea == GridArea.CardCaption && this.H)
					{
						this.f(this.b.a());
					}
				}
			}
			GridEXRow gridEXRow = null;
			switch (this.HitTest(point.X, point.Y))
			{
			case GridArea.RowHeader:
			case GridArea.CardCaption:
			case GridArea.CardColumnHeader:
			case GridArea.Cell:
			case GridArea.GroupRow:
			case GridArea.GroupTotalRow:
			case GridArea.TotalRow:
			case GridArea.NewRowCell:
			case GridArea.FilterRow:
			case GridArea.GroupIndent:
			case GridArea.PreviewRow:
			case GridArea.CellButton:
			{
				int num = this.RowPositionFromPoint(point.X, point.Y);
				if (num != -3)
				{
					gridEXRow = this.GetRow(num);
				}
				break;
			}
			}
			base.OnDoubleClick(e);
			if (gridEXRow != null)
			{
				this.OnRowDoubleClick(new RowActionEventArgs(gridEXRow));
			}
		}

		// Token: 0x060002ED RID: 749 RVA: 0x00021022 File Offset: 0x0001F222
		public void AutoSizeColumns()
		{
			this.AutoSizeColumns(this.RootTable);
		}

		// Token: 0x060002EE RID: 750 RVA: 0x00021030 File Offset: 0x0001F230
		public void AutoSizeColumns(GridEXTable table)
		{
			if (table != null)
			{
				foreach (object obj in table.Columns)
				{
					GridEXColumn gridEXColumn = (GridEXColumn)obj;
					if (gridEXColumn.AllowSize)
					{
						gridEXColumn.AutoSize();
					}
				}
			}
		}

		// Token: 0x060002EF RID: 751 RVA: 0x00021094 File Offset: 0x0001F294
		public bool Find(GridEXColumn column, ConditionOperator conditionOperator, object value, int start, int direction)
		{
			return this.Find(column, conditionOperator, value, null, start, direction);
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x000210A4 File Offset: 0x0001F2A4
		public bool Find(GridEXColumn column, ConditionOperator conditionOperator, object value1, object value2, int start, int direction)
		{
			if (column == null || column.GridEX != this)
			{
				throw new ArgumentException(global::a.a("ᓙᓊᓛᓊᓖᓎᓝᓎᓛᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓗᓞᓕᓕ"), global::a.a("ᓌᓘᓕᓞᓖᓗ"));
			}
			GridEXFilterCondition condition = new GridEXFilterCondition(column, conditionOperator, value1, value2);
			return this.Find(condition, start, direction);
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x000210F0 File Offset: 0x0001F2F0
		public bool Find(GridEXFilterCondition condition, int start, int direction)
		{
			if (direction != -1 && direction != 1)
			{
				throw new ArgumentOutOfRangeException(global::a.a("ᓍᓒᓛᓎᓌᓝᓒᓘᓗ"), direction, global::a.a("ᓍᓒᓛᓎᓌᓝᓒᓘᓗᒉᓖᓞᓜᓝᒉᓋᓎᒉᓎᓒᓝᓑᓎᓛᒉᒚᒉᓘᓛᒉᒖᒚ"));
			}
			if ((start > this.RowCount || start < 0) && start != -1)
			{
				throw new ArgumentException(global::a.a("ᒐᓜᓝᓊᓛᓝᒐᒉᓙᓊᓛᓊᓖᓎᓝᓎᓛᒉᓖᓞᓜᓝᒉᓋᓎᒉᓋᓎᓝᓠᓎᓎᓗᒉᒙᒉᓊᓗᓍᒉᒻᓘᓠᒬᓘᓞᓗᓝᒉᓘᓛᒉᓖᓞᓜᓝᒉᓋᓎᒉᓎᓚᓞᓊᓕᒉᓝᓘᒉᒖᒚᒉᓝᓘᒉᓏᓒᓗᓍᒉᓝᓑᓎᒉᓏᓒᓛᓜᓝᒉᓛᓎᓌᓘᓛᓍ"), global::a.a("ᓜᓝᓊᓛᓝ"));
			}
			JanusRow start2 = null;
			if (start != -1)
			{
				start2 = this.aP()[start];
			}
			JanusRow janusRow = this.a.FindRow(condition, start2, direction, false);
			if (janusRow != null)
			{
				this.MoveTo(this.g(janusRow));
				return true;
			}
			return false;
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x00021186 File Offset: 0x0001F386
		public int FindAll(GridEXColumn column, ConditionOperator conditionOperator, object value)
		{
			return this.FindAll(column, conditionOperator, value, null);
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x00021194 File Offset: 0x0001F394
		public int FindAll(GridEXColumn column, ConditionOperator conditionOperator, object value1, object value2)
		{
			if (column == null || column.GridEX != this)
			{
				throw new ArgumentException(global::a.a("ᓙᓊᓛᓊᓖᓎᓝᓎᓛᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓗᓞᓕᓕ"), global::a.a("ᓌᓘᓕᓞᓖᓗ"));
			}
			GridEXFilterCondition condition = new GridEXFilterCondition(column, conditionOperator, value1, value2);
			return this.FindAll(condition);
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x000211DC File Offset: 0x0001F3DC
		public int FindAll(GridEXFilterCondition condition)
		{
			JanusRow[] array = this.a.FindAll(condition);
			if (array.Length == 0)
			{
				return 0;
			}
			List<JanusRow> list = new List<JanusRow>();
			foreach (JanusRow janusRow in array)
			{
				janusRow.EnsureVisible();
				if (janusRow.RowManagerPosition >= 0)
				{
					list.Add(janusRow);
				}
			}
			if (list.Count > 0)
			{
				this.Row = list[0].RowManagerPosition;
				if (this.a != SelectionMode.SingleSelection)
				{
					for (int j = 1; j < list.Count; j++)
					{
						this.SelectedItems.Add(list[j].RowManagerPosition);
					}
				}
				return this.SelectedItems.Count;
			}
			this.Row = -3;
			return 0;
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x00021296 File Offset: 0x0001F496
		public string GetClipString()
		{
			return this.GetClipString(true, true, '\t', '\r');
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x000212A4 File Offset: 0x0001F4A4
		public string GetClipString(bool includeParentRows, bool includeHeaders, char columnDelimeter, char rowDelimeter)
		{
			ArrayList arrayList = new ArrayList();
			JanusRowManager janusRowManager = this.aP();
			if (this.a.Count == 0)
			{
				return global::a.a("");
			}
			this.a.Sort();
			foreach (object obj in ((IEnumerable)this.SelectedItems))
			{
				GridEXSelectedItem gridEXSelectedItem = (GridEXSelectedItem)obj;
				JanusRow janusRow = janusRowManager[gridEXSelectedItem.Position];
				if (!(janusRow is JNSCB) && !(janusRow is JanusNewDataRow))
				{
					if (includeParentRows)
					{
						JanusRow parentRow = janusRow.ParentRow;
						while (!(parentRow is JanusRootRow))
						{
							if (!parentRow.IsVirtualRow() && !JNSEE.a(parentRow).a() && !arrayList.Contains(parentRow))
							{
								arrayList.Add(parentRow);
							}
							parentRow = parentRow.ParentRow;
						}
					}
					arrayList.Add(janusRow);
				}
			}
			StringBuilder stringBuilder = new StringBuilder();
			GridEXTable gridEXTable = null;
			bool flag = true;
			foreach (object obj2 in arrayList)
			{
				JanusRow janusRow2 = (JanusRow)obj2;
				if (!flag)
				{
					stringBuilder.Append(rowDelimeter);
				}
				else
				{
					flag = false;
				}
				if (includeHeaders && janusRow2.Table != gridEXTable)
				{
					gridEXTable = (GridEXTable)janusRow2.Table;
					if (gridEXTable.a(stringBuilder, columnDelimeter, rowDelimeter))
					{
						stringBuilder.Append(rowDelimeter);
					}
				}
				GridEXRow gridEXRow = this.g(janusRow2);
				this.a(gridEXRow, false);
				gridEXRow.a(stringBuilder, columnDelimeter, rowDelimeter);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060002F7 RID: 759 RVA: 0x0002145C File Offset: 0x0001F65C
		private void bl()
		{
			this.bm();
			this.bn();
			this.bo();
		}

		// Token: 0x060002F8 RID: 760 RVA: 0x00021470 File Offset: 0x0001F670
		internal void bm()
		{
			if (!this.a && this.RootTable != null)
			{
				this.RootTable.n();
			}
		}

		// Token: 0x060002F9 RID: 761 RVA: 0x0002148D File Offset: 0x0001F68D
		internal void bn()
		{
			if (!this.a && this.RootTable != null)
			{
				this.RootTable.b();
			}
		}

		// Token: 0x060002FA RID: 762 RVA: 0x000214AC File Offset: 0x0001F6AC
		internal bool e(GridEXColumn A_1)
		{
			ColumnActionCancelEventArgs columnActionCancelEventArgs = new ColumnActionCancelEventArgs(A_1, false);
			this.OnColumnVisibleChanging(columnActionCancelEventArgs);
			return !columnActionCancelEventArgs.Cancel;
		}

		// Token: 0x060002FB RID: 763 RVA: 0x000214D4 File Offset: 0x0001F6D4
		internal void f(GridEXColumn A_1)
		{
			ColumnActionEventArgs columnActionEventArgs = new ColumnActionEventArgs(A_1);
			this.OnColumnVisibleChanged(columnActionEventArgs);
		}

		// Token: 0x060002FC RID: 764 RVA: 0x000214F0 File Offset: 0x0001F6F0
		internal new object a(GridEXColumn A_1, object A_2)
		{
			CreateMultipleValueItemEventArgs createMultipleValueItemEventArgs = new CreateMultipleValueItemEventArgs(A_1, A_2);
			this.OnCreateMultipleValueItem(createMultipleValueItemEventArgs);
			return createMultipleValueItemEventArgs.Item;
		}

		// Token: 0x060002FD RID: 765 RVA: 0x00021512 File Offset: 0x0001F712
		internal void bo()
		{
			if (!this.a && this.RootTable != null)
			{
				this.RootTable.c();
			}
		}

		// Token: 0x060002FE RID: 766 RVA: 0x00021530 File Offset: 0x0001F730
		private new bool a(GridEXRow A_1, CheckStateChangeType A_2, RowCheckState A_3, RowCheckState A_4)
		{
			RowCheckStateChangingEventArgs rowCheckStateChangingEventArgs = new RowCheckStateChangingEventArgs(A_1, A_2, A_3, A_4);
			this.OnRowCheckStateChanging(rowCheckStateChangingEventArgs);
			return !rowCheckStateChangingEventArgs.Cancel;
		}

		// Token: 0x060002FF RID: 767 RVA: 0x00021558 File Offset: 0x0001F758
		private void bp()
		{
			this.d = new GridEXFormatStyle(this, PredefinedStyle.RowFormatStyle);
			this.f = new GridEXFormatStyle(this, PredefinedStyle.HeaderFormatStyle);
			this.e = new GridEXFormatStyle(this, PredefinedStyle.RowHeaderFormatStyle);
			this.h = new GridEXFormatStyle(this, PredefinedStyle.AlternatingRowFormatStyle);
			this.i = new GridEXFormatStyle(this, PredefinedStyle.GroupByBoxFormatStyle);
			this.j = new GridEXFormatStyle(this, PredefinedStyle.GroupByBoxInfoFormatStyle);
			this.k = new GridEXFormatStyle(this, PredefinedStyle.GroupRowFormatStyle);
			this.l = new GridEXFormatStyle(this, PredefinedStyle.GroupTotalRowFormatStyle);
			this.m = new GridEXFormatStyle(this, PredefinedStyle.TotalRowFormatStyle);
			this.n = new GridEXFormatStyle(this, PredefinedStyle.NewRowFormatStyle);
			this.o = new GridEXFormatStyle(this, PredefinedStyle.PreviewRowFormatStyle);
			this.p = new GridEXFormatStyle(this, PredefinedStyle.SelectedFormatStyle);
			this.q = new GridEXFormatStyle(this, PredefinedStyle.SelectedInactiveFormatStyle);
			this.r = new GridEXFormatStyle(this, PredefinedStyle.CardCaptionFormatStyle);
			this.s = new GridEXFormatStyle(this, PredefinedStyle.CardColumnHeaderFormatStyle);
			this.t = new GridEXFormatStyle(this, PredefinedStyle.FilterRowFormatStyle);
			this.b = new GridEXFormatStyle(this, PredefinedStyle.LinkFormatStyle);
			this.a = new GridEXFormatStyle(this, PredefinedStyle.RowWithErrorsFormatStyle);
			this.g = new GridEXFormatStyle(this, PredefinedStyle.TableHeaderFormatStyle);
			this.c = new GridEXFormatStyle(this, PredefinedStyle.FocusCellFormatStyle);
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000300 RID: 768 RVA: 0x00021675 File Offset: 0x0001F875
		// (set) Token: 0x06000301 RID: 769 RVA: 0x0002167D File Offset: 0x0001F87D
		[Category("Predefined Styles")]
		[DefaultValue(-1)]
		[Description("Determines the default alpha level used in format styles with Alpha property empty.")]
		public int DefaultAlphaLevel
		{
			get
			{
				return this.v;
			}
			set
			{
				if (value < -1 || value > 255)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (value != this.v)
				{
					this.v = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000302 RID: 770 RVA: 0x000216A7 File Offset: 0x0001F8A7
		// (set) Token: 0x06000303 RID: 771 RVA: 0x000216B0 File Offset: 0x0001F8B0
		[Description("Determines the default AlphaMode used in format styles with AlphaMode empty.")]
		[DefaultValue(AlphaMode.Opaque)]
		[Category("Predefined Styles")]
		public AlphaMode DefaultAlphaMode
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(AlphaMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value == AlphaMode.Empty)
				{
					throw new InvalidOperationException(global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒪᓕᓙᓑᓊᒶᓘᓍᓎᒉᓙᓛᓘᓙᓎᓛᓝᓢᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓎᓖᓙᓝᓢ"));
				}
				if (value != this.a)
				{
					this.a = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000304 RID: 772 RVA: 0x00021703 File Offset: 0x0001F903
		// (set) Token: 0x06000305 RID: 773 RVA: 0x0002170B File Offset: 0x0001F90B
		[Description("Determines the default BackColorAlphaMode used in format styles with BackColorAlphaMode empty.")]
		[Category("Predefined Styles")]
		[DefaultValue(AlphaMode.Empty)]
		public AlphaMode DefaultBackColorAlphaMode
		{
			get
			{
				return this.b;
			}
			set
			{
				if (!Enum.IsDefined(typeof(AlphaMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.b)
				{
					this.b = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000306 RID: 774 RVA: 0x00021740 File Offset: 0x0001F940
		// (set) Token: 0x06000307 RID: 775 RVA: 0x00021748 File Offset: 0x0001F948
		[Description("Determines the default ForeColorAlphaMode used in format styles with ForeColorAlphaMode empty.")]
		[Category("Predefined Styles")]
		[DefaultValue(AlphaMode.Empty)]
		public AlphaMode DefaultForeColorAlphaMode
		{
			get
			{
				return this.c;
			}
			set
			{
				if (!Enum.IsDefined(typeof(AlphaMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.c)
				{
					this.c = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x06000308 RID: 776 RVA: 0x0002177D File Offset: 0x0001F97D
		internal AlphaMode bq()
		{
			if (this.b == AlphaMode.Empty)
			{
				return this.a;
			}
			return this.b;
		}

		// Token: 0x06000309 RID: 777 RVA: 0x00021794 File Offset: 0x0001F994
		internal AlphaMode br()
		{
			if (this.c == AlphaMode.Empty)
			{
				return this.a;
			}
			return this.c;
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x0600030A RID: 778 RVA: 0x000217AB File Offset: 0x0001F9AB
		[Description("Format settings used to draw rows with errors.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Category("Predefined Styles")]
		public GridEXFormatStyle RowWithErrorsFormatStyle
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x0600030B RID: 779 RVA: 0x000217B3 File Offset: 0x0001F9B3
		[Category("Predefined Styles")]
		[Description("Format setting used to draw link columns.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public GridEXFormatStyle LinkFormatStyle
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x0600030C RID: 780 RVA: 0x000217BB File Offset: 0x0001F9BB
		[Description("Format settings used to draw the selected cell in a GridEX control.")]
		[Category("Predefined Styles")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public GridEXFormatStyle FocusCellFormatStyle
		{
			get
			{
				return this.c;
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x0600030D RID: 781 RVA: 0x000217C3 File Offset: 0x0001F9C3
		[Description("Format settings used to draw cells in grid rows.")]
		[Category("Predefined Styles")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public GridEXFormatStyle RowFormatStyle
		{
			get
			{
				return this.d;
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x0600030E RID: 782 RVA: 0x000217CB File Offset: 0x0001F9CB
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Format settings used to draw column and row headers.")]
		[Category("Predefined Styles")]
		public GridEXFormatStyle RowHeaderFormatStyle
		{
			get
			{
				return this.e;
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x0600030F RID: 783 RVA: 0x000217D3 File Offset: 0x0001F9D3
		[Category("Predefined Styles")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Format settings used to draw column and row headers.")]
		public GridEXFormatStyle HeaderFormatStyle
		{
			get
			{
				return this.f;
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000310 RID: 784 RVA: 0x000217DB File Offset: 0x0001F9DB
		[Description("Format settings used to draw table headers.")]
		[Category("Predefined Styles")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public GridEXFormatStyle TableHeaderFormatStyle
		{
			get
			{
				return this.g;
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000311 RID: 785 RVA: 0x000217E3 File Offset: 0x0001F9E3
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Category("Predefined Styles")]
		[Description("Format settings used to draw every other row when AlternatingRows property is true.")]
		public GridEXFormatStyle AlternatingRowFormatStyle
		{
			get
			{
				return this.h;
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000312 RID: 786 RVA: 0x000217EB File Offset: 0x0001F9EB
		[Category("Predefined Styles")]
		[Description("Format settings used to draw every the 'Group By Box'.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public GridEXFormatStyle GroupByBoxFormatStyle
		{
			get
			{
				return this.i;
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000313 RID: 787 RVA: 0x000217F3 File Offset: 0x0001F9F3
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Format settings used to draw the box with the info text in the 'Group By Box'.")]
		[Category("Predefined Styles")]
		public GridEXFormatStyle GroupByBoxInfoFormatStyle
		{
			get
			{
				return this.j;
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000314 RID: 788 RVA: 0x000217FB File Offset: 0x0001F9FB
		[Description("Format setting used to draw group header rows.")]
		[Category("Predefined Styles")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public GridEXFormatStyle GroupRowFormatStyle
		{
			get
			{
				return this.k;
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000315 RID: 789 RVA: 0x00021803 File Offset: 0x0001FA03
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Category("Predefined Styles")]
		[Description("Format settings used to draw group total rows.")]
		public GridEXFormatStyle GroupTotalRowFormatStyle
		{
			get
			{
				return this.l;
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000316 RID: 790 RVA: 0x0002180B File Offset: 0x0001FA0B
		[Description("Format settings used to draw cells in total rows.")]
		[Category("Predefined Styles")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public GridEXFormatStyle TotalRowFormatStyle
		{
			get
			{
				return this.m;
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000317 RID: 791 RVA: 0x00021813 File Offset: 0x0001FA13
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Format settings used to draw cells in the new row at the top of the control.")]
		[Category("Predefined Styles")]
		public GridEXFormatStyle NewRowFormatStyle
		{
			get
			{
				return this.n;
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000318 RID: 792 RVA: 0x0002181B File Offset: 0x0001FA1B
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Category("Predefined Styles")]
		[Description("format settings used to draw preview rows.")]
		public GridEXFormatStyle PreviewRowFormatStyle
		{
			get
			{
				return this.o;
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000319 RID: 793 RVA: 0x00021823 File Offset: 0x0001FA23
		[Description("Format settings used to draw selected rows.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Category("Predefined Styles")]
		public GridEXFormatStyle SelectedFormatStyle
		{
			get
			{
				return this.p;
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x0600031A RID: 794 RVA: 0x0002182B File Offset: 0x0001FA2B
		[Category("Predefined Styles")]
		[Description("Format settings used to draw selected rows when GridEX control is not focused.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public GridEXFormatStyle SelectedInactiveFormatStyle
		{
			get
			{
				return this.q;
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x0600031B RID: 795 RVA: 0x00021833 File Offset: 0x0001FA33
		[Category("Predefined Styles")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Format settings used to draw captions in cards.")]
		public GridEXFormatStyle CardCaptionFormatStyle
		{
			get
			{
				return this.r;
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x0600031C RID: 796 RVA: 0x0002183B File Offset: 0x0001FA3B
		[Description("Format settings used to draw column headers in cards.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Category("Predefined Styles")]
		public GridEXFormatStyle CardColumnHeaderFormatStyle
		{
			get
			{
				return this.s;
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x0600031D RID: 797 RVA: 0x00021843 File Offset: 0x0001FA43
		[Category("Predefined Styles")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Format settings used to draw cells in the filter row.")]
		public GridEXFormatStyle FilterRowFormatStyle
		{
			get
			{
				return this.t;
			}
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x0600031E RID: 798 RVA: 0x0002184B File Offset: 0x0001FA4B
		// (remove) Token: 0x0600031F RID: 799 RVA: 0x0002185E File Offset: 0x0001FA5E
		public event ColumnActionEventHandler ColumnAutoSize
		{
			add
			{
				base.Events.AddHandler(GridEX.au, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.au, value);
			}
		}

		// Token: 0x06000320 RID: 800 RVA: 0x00021874 File Offset: 0x0001FA74
		protected virtual void OnColumnAutoSize(ColumnActionEventArgs e)
		{
			ColumnActionEventHandler columnActionEventHandler = base.Events[GridEX.au] as ColumnActionEventHandler;
			if (columnActionEventHandler != null)
			{
				columnActionEventHandler(this, e);
			}
		}

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000321 RID: 801 RVA: 0x000218A2 File Offset: 0x0001FAA2
		// (remove) Token: 0x06000322 RID: 802 RVA: 0x000218B5 File Offset: 0x0001FAB5
		public event EventHandler RootTableChanged
		{
			add
			{
				base.Events.AddHandler(GridEX.at, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.at, value);
			}
		}

		// Token: 0x06000323 RID: 803 RVA: 0x000218C8 File Offset: 0x0001FAC8
		protected virtual void OnRootTableChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[GridEX.at] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06000324 RID: 804 RVA: 0x000218F6 File Offset: 0x0001FAF6
		// (remove) Token: 0x06000325 RID: 805 RVA: 0x00021909 File Offset: 0x0001FB09
		public event RowCheckStateChangingEventHandler RowCheckStateChanging
		{
			add
			{
				base.Events.AddHandler(GridEX.@as, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.@as, value);
			}
		}

		// Token: 0x06000326 RID: 806 RVA: 0x0002191C File Offset: 0x0001FB1C
		protected virtual void OnRowCheckStateChanging(RowCheckStateChangingEventArgs e)
		{
			RowCheckStateChangingEventHandler rowCheckStateChangingEventHandler = base.Events[GridEX.@as] as RowCheckStateChangingEventHandler;
			if (rowCheckStateChangingEventHandler != null)
			{
				rowCheckStateChangingEventHandler(this, e);
			}
		}

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x06000327 RID: 807 RVA: 0x0002194A File Offset: 0x0001FB4A
		// (remove) Token: 0x06000328 RID: 808 RVA: 0x0002195D File Offset: 0x0001FB5D
		public event RowCheckStateChangeEventHandler RowCheckStateChanged
		{
			add
			{
				base.Events.AddHandler(GridEX.ar, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.ar, value);
			}
		}

		// Token: 0x06000329 RID: 809 RVA: 0x00021970 File Offset: 0x0001FB70
		protected virtual void OnRowCheckStateChanged(RowCheckStateChangeEventArgs e)
		{
			RowCheckStateChangeEventHandler rowCheckStateChangeEventHandler = base.Events[GridEX.ar] as RowCheckStateChangeEventHandler;
			if (rowCheckStateChangeEventHandler != null)
			{
				rowCheckStateChangeEventHandler(this, e);
			}
		}

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x0600032A RID: 810 RVA: 0x0002199E File Offset: 0x0001FB9E
		// (remove) Token: 0x0600032B RID: 811 RVA: 0x000219B1 File Offset: 0x0001FBB1
		public event RowActionCancelEventHandler DeletingRecord
		{
			add
			{
				base.Events.AddHandler(GridEX.aq, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.aq, value);
			}
		}

		// Token: 0x0600032C RID: 812 RVA: 0x000219C4 File Offset: 0x0001FBC4
		protected virtual void OnDeletingRecord(RowActionCancelEventArgs e)
		{
			RowActionCancelEventHandler rowActionCancelEventHandler = base.Events[GridEX.aq] as RowActionCancelEventHandler;
			if (rowActionCancelEventHandler != null)
			{
				rowActionCancelEventHandler(this, e);
			}
		}

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x0600032D RID: 813 RVA: 0x000219F2 File Offset: 0x0001FBF2
		// (remove) Token: 0x0600032E RID: 814 RVA: 0x00021A05 File Offset: 0x0001FC05
		public event CreateMultipleValueItemEventHandler CreateMultipleValueItem
		{
			add
			{
				base.Events.AddHandler(GridEX.ap, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.ap, value);
			}
		}

		// Token: 0x0600032F RID: 815 RVA: 0x00021A18 File Offset: 0x0001FC18
		protected virtual void OnCreateMultipleValueItem(CreateMultipleValueItemEventArgs e)
		{
			CreateMultipleValueItemEventHandler createMultipleValueItemEventHandler = base.Events[GridEX.ap] as CreateMultipleValueItemEventHandler;
			if (createMultipleValueItemEventHandler != null)
			{
				createMultipleValueItemEventHandler(this, e);
			}
		}

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x06000330 RID: 816 RVA: 0x00021A46 File Offset: 0x0001FC46
		// (remove) Token: 0x06000331 RID: 817 RVA: 0x00021A59 File Offset: 0x0001FC59
		public event ParseEditValueEventHandler ParseEditValue
		{
			add
			{
				base.Events.AddHandler(GridEX.ao, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.ao, value);
			}
		}

		// Token: 0x06000332 RID: 818 RVA: 0x00021A6C File Offset: 0x0001FC6C
		protected virtual void OnParseEditValue(ParseEditValueEventArgs e)
		{
			ParseEditValueEventHandler parseEditValueEventHandler = base.Events[GridEX.ao] as ParseEditValueEventHandler;
			if (parseEditValueEventHandler != null)
			{
				parseEditValueEventHandler(this, e);
			}
		}

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x06000333 RID: 819 RVA: 0x00021A9A File Offset: 0x0001FC9A
		// (remove) Token: 0x06000334 RID: 820 RVA: 0x00021AAD File Offset: 0x0001FCAD
		public event ColumnActionCancelEventHandler ColumnVisibleChanging
		{
			add
			{
				base.Events.AddHandler(GridEX.an, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.an, value);
			}
		}

		// Token: 0x06000335 RID: 821 RVA: 0x00021AC0 File Offset: 0x0001FCC0
		protected virtual void OnColumnVisibleChanging(ColumnActionCancelEventArgs e)
		{
			ColumnActionCancelEventHandler columnActionCancelEventHandler = base.Events[GridEX.an] as ColumnActionCancelEventHandler;
			if (columnActionCancelEventHandler != null)
			{
				columnActionCancelEventHandler(this, e);
			}
		}

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x06000336 RID: 822 RVA: 0x00021AEE File Offset: 0x0001FCEE
		// (remove) Token: 0x06000337 RID: 823 RVA: 0x00021B01 File Offset: 0x0001FD01
		public event ColumnActionEventHandler ColumnVisibleChanged
		{
			add
			{
				base.Events.AddHandler(GridEX.am, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.am, value);
			}
		}

		// Token: 0x06000338 RID: 824 RVA: 0x00021B14 File Offset: 0x0001FD14
		protected virtual void OnColumnVisibleChanged(ColumnActionEventArgs e)
		{
			ColumnActionEventHandler columnActionEventHandler = base.Events[GridEX.am] as ColumnActionEventHandler;
			if (columnActionEventHandler != null)
			{
				columnActionEventHandler(this, e);
			}
		}

		// Token: 0x1400000A RID: 10
		// (add) Token: 0x06000339 RID: 825 RVA: 0x00021B42 File Offset: 0x0001FD42
		// (remove) Token: 0x0600033A RID: 826 RVA: 0x00021B55 File Offset: 0x0001FD55
		public event EventHandler FieldChooserClosed
		{
			add
			{
				base.Events.AddHandler(GridEX.al, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.al, value);
			}
		}

		// Token: 0x0600033B RID: 827 RVA: 0x00021B68 File Offset: 0x0001FD68
		protected virtual void OnFieldChooserClosed(EventArgs e)
		{
			EventHandler eventHandler = base.Events[GridEX.al] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x1400000B RID: 11
		// (add) Token: 0x0600033C RID: 828 RVA: 0x00021B96 File Offset: 0x0001FD96
		// (remove) Token: 0x0600033D RID: 829 RVA: 0x00021BA9 File Offset: 0x0001FDA9
		public event RowActionEventHandler RowDoubleClick
		{
			add
			{
				base.Events.AddHandler(GridEX.ak, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.ak, value);
			}
		}

		// Token: 0x0600033E RID: 830 RVA: 0x00021BBC File Offset: 0x0001FDBC
		protected virtual void OnRowDoubleClick(RowActionEventArgs e)
		{
			RowActionEventHandler rowActionEventHandler = base.Events[GridEX.ak] as RowActionEventHandler;
			if (rowActionEventHandler != null)
			{
				rowActionEventHandler(this, e);
			}
		}

		// Token: 0x1400000C RID: 12
		// (add) Token: 0x0600033F RID: 831 RVA: 0x00021BEA File Offset: 0x0001FDEA
		// (remove) Token: 0x06000340 RID: 832 RVA: 0x00021BFD File Offset: 0x0001FDFD
		public event EventHandler EditModeChanged
		{
			add
			{
				base.Events.AddHandler(GridEX.aj, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.aj, value);
			}
		}

		// Token: 0x06000341 RID: 833 RVA: 0x00021C10 File Offset: 0x0001FE10
		protected virtual void OnEditModeChanged(EventArgs e)
		{
			if (!this.Z && this.EditTextBox != null)
			{
				this.EditTextBox.ContextMenu = new ContextMenu();
			}
			EventHandler eventHandler = base.Events[GridEX.aj] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x1400000D RID: 13
		// (add) Token: 0x06000342 RID: 834 RVA: 0x00021C5E File Offset: 0x0001FE5E
		// (remove) Token: 0x06000343 RID: 835 RVA: 0x00021C71 File Offset: 0x0001FE71
		[Description("Event fired when a row is loading the list of one of its child tables")]
		public event GetChildListEventHandler GetChildList
		{
			add
			{
				base.Events.AddHandler(GridEX.ai, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.ai, value);
			}
		}

		// Token: 0x06000344 RID: 836 RVA: 0x00021C84 File Offset: 0x0001FE84
		protected virtual void OnGetChildList(GetChildListEventArgs e)
		{
			GetChildListEventHandler getChildListEventHandler = base.Events[GridEX.ai] as GetChildListEventHandler;
			if (getChildListEventHandler != null)
			{
				getChildListEventHandler(this, e);
			}
		}

		// Token: 0x06000345 RID: 837 RVA: 0x00021CB4 File Offset: 0x0001FEB4
		internal new IList a(JanusRow A_1, GridEXTable A_2)
		{
			GridEXRow parentRow = this.g(A_1);
			GetChildListEventArgs getChildListEventArgs = new GetChildListEventArgs(parentRow, A_2);
			this.OnGetChildList(getChildListEventArgs);
			if (getChildListEventArgs.ChildList is DataTable)
			{
				return new DataView((DataTable)getChildListEventArgs.ChildList);
			}
			return (IList)getChildListEventArgs.ChildList;
		}

		// Token: 0x1400000E RID: 14
		// (add) Token: 0x06000346 RID: 838 RVA: 0x00021D01 File Offset: 0x0001FF01
		// (remove) Token: 0x06000347 RID: 839 RVA: 0x00021D14 File Offset: 0x0001FF14
		[Description("Event fired when a row is dragged in the control")]
		public event RowDragEventHandler RowDrag
		{
			add
			{
				base.Events.AddHandler(GridEX.ah, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.ah, value);
			}
		}

		// Token: 0x06000348 RID: 840 RVA: 0x00021D28 File Offset: 0x0001FF28
		protected virtual void OnRowDrag(RowDragEventArgs e)
		{
			RowDragEventHandler rowDragEventHandler = base.Events[GridEX.ah] as RowDragEventHandler;
			if (rowDragEventHandler != null)
			{
				rowDragEventHandler(this, e);
			}
		}

		// Token: 0x1400000F RID: 15
		// (add) Token: 0x06000349 RID: 841 RVA: 0x00021D56 File Offset: 0x0001FF56
		// (remove) Token: 0x0600034A RID: 842 RVA: 0x00021D69 File Offset: 0x0001FF69
		[Description("Event fired when the control can not commit changes in a cell because the text entered by the user does not match the input mask defined for the cell.")]
		public event InputMaskErrorEventHandler InputMaskError
		{
			add
			{
				base.Events.AddHandler(GridEX.ag, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.ag, value);
			}
		}

		// Token: 0x0600034B RID: 843 RVA: 0x00021D7C File Offset: 0x0001FF7C
		protected virtual void OnInputMaskError(InputMaskErrorEventArgs e)
		{
			InputMaskErrorEventHandler inputMaskErrorEventHandler = base.Events[GridEX.ag] as InputMaskErrorEventHandler;
			if (inputMaskErrorEventHandler != null)
			{
				inputMaskErrorEventHandler(this, e);
			}
		}

		// Token: 0x14000010 RID: 16
		// (add) Token: 0x0600034C RID: 844 RVA: 0x00021DAA File Offset: 0x0001FFAA
		// (remove) Token: 0x0600034D RID: 845 RVA: 0x00021DBD File Offset: 0x0001FFBD
		[Description("Event fired when the value in the current cell has changed.")]
		public event ColumnActionEventHandler CellValueChanged
		{
			add
			{
				base.Events.AddHandler(GridEX.ae, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.ae, value);
			}
		}

		// Token: 0x0600034E RID: 846 RVA: 0x00021DD0 File Offset: 0x0001FFD0
		protected virtual void OnCellValueChanged(ColumnActionEventArgs e)
		{
			ColumnActionEventHandler columnActionEventHandler = base.Events[GridEX.ae] as ColumnActionEventHandler;
			if (columnActionEventHandler != null)
			{
				columnActionEventHandler(this, e);
			}
		}

		// Token: 0x14000011 RID: 17
		// (add) Token: 0x0600034F RID: 847 RVA: 0x00021DFE File Offset: 0x0001FFFE
		// (remove) Token: 0x06000350 RID: 848 RVA: 0x00021E11 File Offset: 0x00020011
		[Description("Event fired when the changes in a cell are about to be canceled by the user.")]
		public event ColumnActionCancelEventHandler CancelingCellEdit
		{
			add
			{
				base.Events.AddHandler(GridEX.ac, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.ac, value);
			}
		}

		// Token: 0x06000351 RID: 849 RVA: 0x00021E24 File Offset: 0x00020024
		protected virtual void OnCancelingCellEdit(ColumnActionCancelEventArgs e)
		{
			ColumnActionCancelEventHandler columnActionCancelEventHandler = base.Events[GridEX.ac] as ColumnActionCancelEventHandler;
			if (columnActionCancelEventHandler != null)
			{
				columnActionCancelEventHandler(this, e);
			}
		}

		// Token: 0x14000012 RID: 18
		// (add) Token: 0x06000352 RID: 850 RVA: 0x00021E52 File Offset: 0x00020052
		// (remove) Token: 0x06000353 RID: 851 RVA: 0x00021E65 File Offset: 0x00020065
		[Description("Event fired when the changes in a cell are canceled by the user.")]
		public event ColumnActionEventHandler CellEditCanceled
		{
			add
			{
				base.Events.AddHandler(GridEX.ad, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.ad, value);
			}
		}

		// Token: 0x06000354 RID: 852 RVA: 0x00021E78 File Offset: 0x00020078
		protected virtual void OnCellEditCanceled(ColumnActionEventArgs e)
		{
			ColumnActionEventHandler columnActionEventHandler = base.Events[GridEX.ad] as ColumnActionEventHandler;
			if (columnActionEventHandler != null)
			{
				columnActionEventHandler(this, e);
			}
		}

		// Token: 0x14000013 RID: 19
		// (add) Token: 0x06000355 RID: 853 RVA: 0x00021EA6 File Offset: 0x000200A6
		// (remove) Token: 0x06000356 RID: 854 RVA: 0x00021EB9 File Offset: 0x000200B9
		[Description("Event fired when the changes in a row are about to be canceled by the user.")]
		public event RowActionCancelEventHandler CancelingRowEdit
		{
			add
			{
				base.Events.AddHandler(GridEX.aa, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.aa, value);
			}
		}

		// Token: 0x06000357 RID: 855 RVA: 0x00021ECC File Offset: 0x000200CC
		protected virtual void OnCancelingRowEdit(RowActionCancelEventArgs e)
		{
			RowActionCancelEventHandler rowActionCancelEventHandler = base.Events[GridEX.aa] as RowActionCancelEventHandler;
			if (rowActionCancelEventHandler != null)
			{
				rowActionCancelEventHandler(this, e);
			}
		}

		// Token: 0x14000014 RID: 20
		// (add) Token: 0x06000358 RID: 856 RVA: 0x00021EFA File Offset: 0x000200FA
		// (remove) Token: 0x06000359 RID: 857 RVA: 0x00021F0D File Offset: 0x0002010D
		[Description("Event fired when the changes in a row are canceled by the user.")]
		public event RowActionEventHandler RowEditCanceled
		{
			add
			{
				base.Events.AddHandler(GridEX.ab, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.ab, value);
			}
		}

		// Token: 0x0600035A RID: 858 RVA: 0x00021F20 File Offset: 0x00020120
		protected virtual void OnRowEditCanceled(RowActionEventArgs e)
		{
			RowActionEventHandler rowActionEventHandler = base.Events[GridEX.ab] as RowActionEventHandler;
			if (rowActionEventHandler != null)
			{
				rowActionEventHandler(this, e);
			}
		}

		// Token: 0x14000015 RID: 21
		// (add) Token: 0x0600035B RID: 859 RVA: 0x00021F4E File Offset: 0x0002014E
		// (remove) Token: 0x0600035C RID: 860 RVA: 0x00021F61 File Offset: 0x00020161
		[Description("Event fired when the GridEX control is about to add a new row.")]
		public event GetNewRowEventHandler GetNewRow
		{
			add
			{
				base.Events.AddHandler(GridEX.Y, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.Y, value);
			}
		}

		// Token: 0x0600035D RID: 861 RVA: 0x00021F74 File Offset: 0x00020174
		protected virtual void OnGetNewRow(GetNewRowEventArgs e)
		{
			GetNewRowEventHandler getNewRowEventHandler = base.Events[GridEX.Y] as GetNewRowEventHandler;
			if (getNewRowEventHandler != null)
			{
				getNewRowEventHandler(this, e);
			}
		}

		// Token: 0x14000016 RID: 22
		// (add) Token: 0x0600035E RID: 862 RVA: 0x00021FA2 File Offset: 0x000201A2
		// (remove) Token: 0x0600035F RID: 863 RVA: 0x00021FB5 File Offset: 0x000201B5
		[Description("Occurs when the GridEX control is about to add a new row.")]
		public event RowActionEventHandler FirstChange
		{
			add
			{
				base.Events.AddHandler(GridEX.Z, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.Z, value);
			}
		}

		// Token: 0x06000360 RID: 864 RVA: 0x00021FC8 File Offset: 0x000201C8
		protected virtual void OnFirstChange(RowActionEventArgs e)
		{
			RowActionEventHandler rowActionEventHandler = base.Events[GridEX.Z] as RowActionEventHandler;
			if (rowActionEventHandler != null)
			{
				rowActionEventHandler(this, e);
			}
		}

		// Token: 0x14000017 RID: 23
		// (add) Token: 0x06000361 RID: 865 RVA: 0x00021FF6 File Offset: 0x000201F6
		// (remove) Token: 0x06000362 RID: 866 RVA: 0x00022009 File Offset: 0x00020209
		[Description("Occurs when the RowCount property changes.")]
		public event EventHandler RowCountChanged
		{
			add
			{
				base.Events.AddHandler(GridEX.R, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.R, value);
			}
		}

		// Token: 0x06000363 RID: 867 RVA: 0x0002201C File Offset: 0x0002021C
		protected virtual void OnRowCountChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[GridEX.R] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x14000018 RID: 24
		// (add) Token: 0x06000364 RID: 868 RVA: 0x0002204A File Offset: 0x0002024A
		// (remove) Token: 0x06000365 RID: 869 RVA: 0x0002205D File Offset: 0x0002025D
		[Description("Occurs each time a GridEXRow is loaded for display")]
		public event RowLoadEventHandler FormattingRow
		{
			add
			{
				base.Events.AddHandler(GridEX.c, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.c, value);
			}
		}

		// Token: 0x06000366 RID: 870 RVA: 0x00022070 File Offset: 0x00020270
		protected virtual void OnFormattingRow(RowLoadEventArgs e)
		{
			RowLoadEventHandler rowLoadEventHandler = base.Events[GridEX.c] as RowLoadEventHandler;
			if (rowLoadEventHandler != null)
			{
				try
				{
					e.Row.g = true;
					rowLoadEventHandler(this, e);
				}
				catch
				{
				}
				finally
				{
					e.Row.g = false;
				}
			}
		}

		// Token: 0x14000019 RID: 25
		// (add) Token: 0x06000367 RID: 871 RVA: 0x000220DC File Offset: 0x000202DC
		// (remove) Token: 0x06000368 RID: 872 RVA: 0x000220EF File Offset: 0x000202EF
		[Description("Occurs each time a GridEXRow is loaded.")]
		public event RowLoadEventHandler LoadingRow
		{
			add
			{
				base.Events.AddHandler(GridEX.d, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.d, value);
			}
		}

		// Token: 0x06000369 RID: 873 RVA: 0x00022104 File Offset: 0x00020304
		protected virtual void OnLoadingRow(RowLoadEventArgs e)
		{
			RowLoadEventHandler rowLoadEventHandler = base.Events[GridEX.d] as RowLoadEventHandler;
			if (rowLoadEventHandler != null)
			{
				try
				{
					e.Row.f = true;
					rowLoadEventHandler(this, e);
					e.Row.f = false;
				}
				catch
				{
				}
			}
		}

		// Token: 0x1400001A RID: 26
		// (add) Token: 0x0600036A RID: 874 RVA: 0x00022160 File Offset: 0x00020360
		// (remove) Token: 0x0600036B RID: 875 RVA: 0x00022173 File Offset: 0x00020373
		[Description("Occurs after cell edition ends.")]
		public event ColumnActionEventHandler CellEdited
		{
			add
			{
				base.Events.AddHandler(GridEX.f, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.f, value);
			}
		}

		// Token: 0x0600036C RID: 876 RVA: 0x00022188 File Offset: 0x00020388
		protected virtual void OnCellEdited(ColumnActionEventArgs e)
		{
			ColumnActionEventHandler columnActionEventHandler = base.Events[GridEX.f] as ColumnActionEventHandler;
			if (columnActionEventHandler != null)
			{
				columnActionEventHandler(this, e);
			}
		}

		// Token: 0x1400001B RID: 27
		// (add) Token: 0x0600036D RID: 877 RVA: 0x000221B6 File Offset: 0x000203B6
		// (remove) Token: 0x0600036E RID: 878 RVA: 0x000221C9 File Offset: 0x000203C9
		[Description("Occurs before the user enters edit mode by typing a character or clicking in a cell.")]
		public event EditingCellEventHandler EditingCell
		{
			add
			{
				base.Events.AddHandler(GridEX.e, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.e, value);
			}
		}

		// Token: 0x0600036F RID: 879 RVA: 0x000221DC File Offset: 0x000203DC
		protected virtual void OnEditingCell(EditingCellEventArgs e)
		{
			EditingCellEventHandler editingCellEventHandler = base.Events[GridEX.e] as EditingCellEventHandler;
			if (editingCellEventHandler != null)
			{
				editingCellEventHandler(this, e);
			}
		}

		// Token: 0x1400001C RID: 28
		// (add) Token: 0x06000370 RID: 880 RVA: 0x0002220A File Offset: 0x0002040A
		// (remove) Token: 0x06000371 RID: 881 RVA: 0x0002221D File Offset: 0x0002041D
		[Description("Occurs before a column is moved by the user.")]
		public event MovingColumnEventHandler MovingColumn
		{
			add
			{
				base.Events.AddHandler(GridEX.g, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.g, value);
			}
		}

		// Token: 0x06000372 RID: 882 RVA: 0x00022230 File Offset: 0x00020430
		protected virtual void OnMovingColumn(MovingColumnEventArgs e)
		{
			MovingColumnEventHandler movingColumnEventHandler = base.Events[GridEX.g] as MovingColumnEventHandler;
			if (movingColumnEventHandler != null)
			{
				movingColumnEventHandler(this, e);
			}
		}

		// Token: 0x1400001D RID: 29
		// (add) Token: 0x06000373 RID: 883 RVA: 0x0002225E File Offset: 0x0002045E
		// (remove) Token: 0x06000374 RID: 884 RVA: 0x00022271 File Offset: 0x00020471
		[Description("Occurs after a column has been moved by the user.")]
		public event ColumnActionEventHandler ColumnMoved
		{
			add
			{
				base.Events.AddHandler(GridEX.h, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.h, value);
			}
		}

		// Token: 0x06000375 RID: 885 RVA: 0x00022284 File Offset: 0x00020484
		protected virtual void OnColumnMoved(ColumnActionEventArgs e)
		{
			ColumnActionEventHandler columnActionEventHandler = base.Events[GridEX.h] as ColumnActionEventHandler;
			if (columnActionEventHandler != null)
			{
				columnActionEventHandler(this, e);
			}
		}

		// Token: 0x1400001E RID: 30
		// (add) Token: 0x06000376 RID: 886 RVA: 0x000222B2 File Offset: 0x000204B2
		// (remove) Token: 0x06000377 RID: 887 RVA: 0x000222C5 File Offset: 0x000204C5
		[Description("Occurs after changes in a cell are copied into the row's buffer.")]
		public event ColumnActionEventHandler CellUpdated
		{
			add
			{
				base.Events.AddHandler(GridEX.i, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.i, value);
			}
		}

		// Token: 0x06000378 RID: 888 RVA: 0x000222D8 File Offset: 0x000204D8
		protected virtual void OnCellUpdated(ColumnActionEventArgs e)
		{
			ColumnActionEventHandler columnActionEventHandler = base.Events[GridEX.i] as ColumnActionEventHandler;
			if (columnActionEventHandler != null)
			{
				columnActionEventHandler(this, e);
			}
		}

		// Token: 0x1400001F RID: 31
		// (add) Token: 0x06000379 RID: 889 RVA: 0x00022306 File Offset: 0x00020506
		// (remove) Token: 0x0600037A RID: 890 RVA: 0x00022319 File Offset: 0x00020519
		[Description("Occurs before updating the changes in a cell to the row's buffer")]
		public event UpdatingCellEventHandler UpdatingCell
		{
			add
			{
				base.Events.AddHandler(GridEX.j, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.j, value);
			}
		}

		// Token: 0x0600037B RID: 891 RVA: 0x0002232C File Offset: 0x0002052C
		protected virtual void OnUpdatingCell(UpdatingCellEventArgs e)
		{
			UpdatingCellEventHandler updatingCellEventHandler = base.Events[GridEX.j] as UpdatingCellEventHandler;
			if (updatingCellEventHandler != null)
			{
				updatingCellEventHandler(this, e);
			}
		}

		// Token: 0x14000020 RID: 32
		// (add) Token: 0x0600037C RID: 892 RVA: 0x0002235A File Offset: 0x0002055A
		// (remove) Token: 0x0600037D RID: 893 RVA: 0x0002236D File Offset: 0x0002056D
		[Description("Occurs as the result of an error when updating a row.")]
		public event ErrorEventHandler Error
		{
			add
			{
				base.Events.AddHandler(GridEX.k, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.k, value);
			}
		}

		// Token: 0x0600037E RID: 894 RVA: 0x00022380 File Offset: 0x00020580
		protected virtual void OnError(ErrorEventArgs e)
		{
			ErrorEventHandler errorEventHandler = base.Events[GridEX.k] as ErrorEventHandler;
			if (errorEventHandler != null)
			{
				errorEventHandler(this, e);
			}
		}

		// Token: 0x14000021 RID: 33
		// (add) Token: 0x0600037F RID: 895 RVA: 0x000223AE File Offset: 0x000205AE
		// (remove) Token: 0x06000380 RID: 896 RVA: 0x000223C1 File Offset: 0x000205C1
		[Description("Occurs before one or more rows are about to be deleted.")]
		public event CancelEventHandler DeletingRecords
		{
			add
			{
				base.Events.AddHandler(GridEX.l, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.l, value);
			}
		}

		// Token: 0x06000381 RID: 897 RVA: 0x000223D4 File Offset: 0x000205D4
		protected virtual void OnDeletingRecords(CancelEventArgs e)
		{
			CancelEventHandler cancelEventHandler = base.Events[GridEX.l] as CancelEventHandler;
			if (cancelEventHandler != null)
			{
				cancelEventHandler(this, e);
			}
		}

		// Token: 0x14000022 RID: 34
		// (add) Token: 0x06000382 RID: 898 RVA: 0x00022402 File Offset: 0x00020602
		// (remove) Token: 0x06000383 RID: 899 RVA: 0x00022415 File Offset: 0x00020615
		[Description("Occurs after one or more records have been deleted")]
		public event EventHandler RecordsDeleted
		{
			add
			{
				base.Events.AddHandler(GridEX.m, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.m, value);
			}
		}

		// Token: 0x06000384 RID: 900 RVA: 0x00022428 File Offset: 0x00020628
		protected virtual void OnRecordsDeleted(EventArgs e)
		{
			EventHandler eventHandler = base.Events[GridEX.m] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x14000023 RID: 35
		// (add) Token: 0x06000385 RID: 901 RVA: 0x00022456 File Offset: 0x00020656
		// (remove) Token: 0x06000386 RID: 902 RVA: 0x00022469 File Offset: 0x00020669
		[Description("Occurs before changes in the groups collection are applied.")]
		public event GroupsChangingEventHandler GroupsChanging
		{
			add
			{
				base.Events.AddHandler(GridEX.n, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.n, value);
			}
		}

		// Token: 0x06000387 RID: 903 RVA: 0x0002247C File Offset: 0x0002067C
		protected virtual void OnGroupsChanging(GroupsChangingEventArgs e)
		{
			GroupsChangingEventHandler groupsChangingEventHandler = base.Events[GridEX.n] as GroupsChangingEventHandler;
			if (groupsChangingEventHandler != null)
			{
				groupsChangingEventHandler(this, e);
			}
		}

		// Token: 0x14000024 RID: 36
		// (add) Token: 0x06000388 RID: 904 RVA: 0x000224AA File Offset: 0x000206AA
		// (remove) Token: 0x06000389 RID: 905 RVA: 0x000224BD File Offset: 0x000206BD
		[Description("Occurs after a change in the groups collection has been commited.")]
		public event GroupsChangedEventHandler GroupsChanged
		{
			add
			{
				base.Events.AddHandler(GridEX.o, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.o, value);
			}
		}

		// Token: 0x0600038A RID: 906 RVA: 0x000224D0 File Offset: 0x000206D0
		protected virtual void OnGroupsChanged(GroupsChangedEventArgs e)
		{
			GroupsChangedEventHandler groupsChangedEventHandler = base.Events[GridEX.o] as GroupsChangedEventHandler;
			if (groupsChangedEventHandler != null)
			{
				groupsChangedEventHandler(this, e);
			}
		}

		// Token: 0x14000025 RID: 37
		// (add) Token: 0x0600038B RID: 907 RVA: 0x000224FE File Offset: 0x000206FE
		// (remove) Token: 0x0600038C RID: 908 RVA: 0x00022511 File Offset: 0x00020711
		[Description("Occurs after a change in the SortKeys collection has been commited.")]
		public event EventHandler SortKeysChanged
		{
			add
			{
				base.Events.AddHandler(GridEX.af, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.af, value);
			}
		}

		// Token: 0x0600038D RID: 909 RVA: 0x00022524 File Offset: 0x00020724
		protected virtual void OnSortKeysChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[GridEX.af] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x14000026 RID: 38
		// (add) Token: 0x0600038E RID: 910 RVA: 0x00022552 File Offset: 0x00020752
		// (remove) Token: 0x0600038F RID: 911 RVA: 0x00022565 File Offset: 0x00020765
		[Description("Occurs after a record changes in a record have been passed to the datasource.")]
		public event EventHandler RecordUpdated
		{
			add
			{
				base.Events.AddHandler(GridEX.p, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.p, value);
			}
		}

		// Token: 0x06000390 RID: 912 RVA: 0x00022578 File Offset: 0x00020778
		protected virtual void OnRecordUpdated(EventArgs e)
		{
			EventHandler eventHandler = base.Events[GridEX.p] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x14000027 RID: 39
		// (add) Token: 0x06000391 RID: 913 RVA: 0x000225A6 File Offset: 0x000207A6
		// (remove) Token: 0x06000392 RID: 914 RVA: 0x000225B9 File Offset: 0x000207B9
		[Description("Occurs after a new record has been added to the datasource.")]
		public event EventHandler RecordAdded
		{
			add
			{
				base.Events.AddHandler(GridEX.q, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.q, value);
			}
		}

		// Token: 0x06000393 RID: 915 RVA: 0x000225CC File Offset: 0x000207CC
		protected virtual void OnRecordAdded(EventArgs e)
		{
			EventHandler eventHandler = base.Events[GridEX.q] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x14000028 RID: 40
		// (add) Token: 0x06000394 RID: 916 RVA: 0x000225FA File Offset: 0x000207FA
		// (remove) Token: 0x06000395 RID: 917 RVA: 0x0002260D File Offset: 0x0002080D
		[Description("Occurs before the changes made by the user are committed to the datasource.")]
		public event CancelEventHandler UpdatingRecord
		{
			add
			{
				base.Events.AddHandler(GridEX.r, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.r, value);
			}
		}

		// Token: 0x06000396 RID: 918 RVA: 0x00022620 File Offset: 0x00020820
		protected virtual void OnUpdatingRecord(CancelEventArgs e)
		{
			CancelEventHandler cancelEventHandler = base.Events[GridEX.r] as CancelEventHandler;
			if (cancelEventHandler != null)
			{
				cancelEventHandler(this, e);
			}
		}

		// Token: 0x14000029 RID: 41
		// (add) Token: 0x06000397 RID: 919 RVA: 0x0002264E File Offset: 0x0002084E
		// (remove) Token: 0x06000398 RID: 920 RVA: 0x00022661 File Offset: 0x00020861
		[Description("Occurs before adding a new record to the data source.")]
		public event CancelEventHandler AddingRecord
		{
			add
			{
				base.Events.AddHandler(GridEX.s, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.s, value);
			}
		}

		// Token: 0x06000399 RID: 921 RVA: 0x00022674 File Offset: 0x00020874
		protected virtual void OnAddingRecord(CancelEventArgs e)
		{
			CancelEventHandler cancelEventHandler = base.Events[GridEX.s] as CancelEventHandler;
			if (cancelEventHandler != null)
			{
				cancelEventHandler(this, e);
			}
		}

		// Token: 0x1400002A RID: 42
		// (add) Token: 0x0600039A RID: 922 RVA: 0x000226A2 File Offset: 0x000208A2
		// (remove) Token: 0x0600039B RID: 923 RVA: 0x000226B5 File Offset: 0x000208B5
		[Description("Occurs before a column header drag operation begins.")]
		public event ColumnActionCancelEventHandler DraggingColumn
		{
			add
			{
				base.Events.AddHandler(GridEX.t, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.t, value);
			}
		}

		// Token: 0x0600039C RID: 924 RVA: 0x000226C8 File Offset: 0x000208C8
		protected virtual void OnDraggingColumn(ColumnActionCancelEventArgs e)
		{
			ColumnActionCancelEventHandler columnActionCancelEventHandler = base.Events[GridEX.t] as ColumnActionCancelEventHandler;
			if (columnActionCancelEventHandler != null)
			{
				columnActionCancelEventHandler(this, e);
			}
		}

		// Token: 0x1400002B RID: 43
		// (add) Token: 0x0600039D RID: 925 RVA: 0x000226F6 File Offset: 0x000208F6
		// (remove) Token: 0x0600039E RID: 926 RVA: 0x00022709 File Offset: 0x00020909
		[Description("Occurs before a group header drag operation begins.")]
		public event GroupActionCancelEventHandler DraggingGroup
		{
			add
			{
				base.Events.AddHandler(GridEX.u, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.u, value);
			}
		}

		// Token: 0x0600039F RID: 927 RVA: 0x0002271C File Offset: 0x0002091C
		protected virtual void OnDraggingGroup(GroupActionCancelEventArgs e)
		{
			GroupActionCancelEventHandler groupActionCancelEventHandler = base.Events[GridEX.u] as GroupActionCancelEventHandler;
			if (groupActionCancelEventHandler != null)
			{
				groupActionCancelEventHandler(this, e);
			}
		}

		// Token: 0x1400002C RID: 44
		// (add) Token: 0x060003A0 RID: 928 RVA: 0x0002274A File Offset: 0x0002094A
		// (remove) Token: 0x060003A1 RID: 929 RVA: 0x0002275D File Offset: 0x0002095D
		[Description("Occurs before a column set header drag operation begins.")]
		public event ColumnSetActionCancelEventHandler DraggingColumnSet
		{
			add
			{
				base.Events.AddHandler(GridEX.v, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.v, value);
			}
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x00022770 File Offset: 0x00020970
		protected virtual void OnDraggingColumnSet(ColumnSetActionCancelEventArgs e)
		{
			ColumnSetActionCancelEventHandler columnSetActionCancelEventHandler = base.Events[GridEX.v] as ColumnSetActionCancelEventHandler;
			if (columnSetActionCancelEventHandler != null)
			{
				columnSetActionCancelEventHandler(this, e);
			}
		}

		// Token: 0x1400002D RID: 45
		// (add) Token: 0x060003A3 RID: 931 RVA: 0x0002279E File Offset: 0x0002099E
		// (remove) Token: 0x060003A4 RID: 932 RVA: 0x000227B1 File Offset: 0x000209B1
		[Description("Occurs when the user resizes cards.")]
		public event SizingCardsEventHandler SizingCards
		{
			add
			{
				base.Events.AddHandler(GridEX.w, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.w, value);
			}
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x000227C4 File Offset: 0x000209C4
		protected virtual void OnSizingCards(SizingCardsEventArgs e)
		{
			SizingCardsEventHandler sizingCardsEventHandler = base.Events[GridEX.w] as SizingCardsEventHandler;
			if (sizingCardsEventHandler != null)
			{
				sizingCardsEventHandler(this, e);
			}
		}

		// Token: 0x1400002E RID: 46
		// (add) Token: 0x060003A6 RID: 934 RVA: 0x000227F2 File Offset: 0x000209F2
		// (remove) Token: 0x060003A7 RID: 935 RVA: 0x00022805 File Offset: 0x00020A05
		[Description("Occurs when user clicks in a button on a cell.")]
		public event ColumnActionEventHandler ColumnButtonClick
		{
			add
			{
				base.Events.AddHandler(GridEX.x, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.x, value);
			}
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x00022818 File Offset: 0x00020A18
		protected virtual void OnColumnButtonClick(ColumnActionEventArgs e)
		{
			ColumnActionEventHandler columnActionEventHandler = base.Events[GridEX.x] as ColumnActionEventHandler;
			if (columnActionEventHandler != null)
			{
				columnActionEventHandler(this, e);
			}
		}

		// Token: 0x1400002F RID: 47
		// (add) Token: 0x060003A9 RID: 937 RVA: 0x00022846 File Offset: 0x00020A46
		// (remove) Token: 0x060003AA RID: 938 RVA: 0x00022859 File Offset: 0x00020A59
		[Description("Occurs when user clicks in the clear button on a filter row cell.")]
		public event ColumnActionEventHandler ClearFilterButtonClick
		{
			add
			{
				base.Events.AddHandler(GridEX.y, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.y, value);
			}
		}

		// Token: 0x060003AB RID: 939 RVA: 0x0002286C File Offset: 0x00020A6C
		protected virtual void OnClearFilterButtonClick(ColumnActionEventArgs e)
		{
			ColumnActionEventHandler columnActionEventHandler = base.Events[GridEX.y] as ColumnActionEventHandler;
			if (columnActionEventHandler != null)
			{
				columnActionEventHandler(this, e);
			}
		}

		// Token: 0x14000030 RID: 48
		// (add) Token: 0x060003AC RID: 940 RVA: 0x0002289A File Offset: 0x00020A9A
		// (remove) Token: 0x060003AD RID: 941 RVA: 0x000228AD File Offset: 0x00020AAD
		[Description("Occurs when the user sizes a column.")]
		public event SizingColumnEventHandler SizingColumn
		{
			add
			{
				base.Events.AddHandler(GridEX.z, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.z, value);
			}
		}

		// Token: 0x060003AE RID: 942 RVA: 0x000228C0 File Offset: 0x00020AC0
		protected virtual void OnSizingColumn(SizingColumnEventArgs e)
		{
			SizingColumnEventHandler sizingColumnEventHandler = base.Events[GridEX.z] as SizingColumnEventHandler;
			if (sizingColumnEventHandler != null)
			{
				sizingColumnEventHandler(this, e);
			}
		}

		// Token: 0x14000031 RID: 49
		// (add) Token: 0x060003AF RID: 943 RVA: 0x000228EE File Offset: 0x00020AEE
		// (remove) Token: 0x060003B0 RID: 944 RVA: 0x00022901 File Offset: 0x00020B01
		[Description("Occurs when the user sizes a ColumnSet.")]
		public event SizingColumnSetEventHandler SizingColumnSet
		{
			add
			{
				base.Events.AddHandler(GridEX.A, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.A, value);
			}
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x00022914 File Offset: 0x00020B14
		protected virtual void OnSizingColumnSet(SizingColumnSetEventArgs e)
		{
			SizingColumnSetEventHandler sizingColumnSetEventHandler = base.Events[GridEX.A] as SizingColumnSetEventHandler;
			if (sizingColumnSetEventHandler != null)
			{
				sizingColumnSetEventHandler(this, e);
			}
		}

		// Token: 0x14000032 RID: 50
		// (add) Token: 0x060003B2 RID: 946 RVA: 0x00022942 File Offset: 0x00020B42
		// (remove) Token: 0x060003B3 RID: 947 RVA: 0x00022955 File Offset: 0x00020B55
		[Description("Occurs when the user clicks in a column header.")]
		public event ColumnActionEventHandler ColumnHeaderClick
		{
			add
			{
				base.Events.AddHandler(GridEX.B, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.B, value);
			}
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x00022968 File Offset: 0x00020B68
		protected virtual void OnColumnHeaderClick(ColumnActionEventArgs e)
		{
			ColumnActionEventHandler columnActionEventHandler = base.Events[GridEX.B] as ColumnActionEventHandler;
			if (columnActionEventHandler != null)
			{
				columnActionEventHandler(this, e);
			}
		}

		// Token: 0x14000033 RID: 51
		// (add) Token: 0x060003B5 RID: 949 RVA: 0x00022996 File Offset: 0x00020B96
		// (remove) Token: 0x060003B6 RID: 950 RVA: 0x000229A9 File Offset: 0x00020BA9
		[Description("Occurs when the user clicks in a group by box header.")]
		public event GroupActionEventHandler GroupByBoxHeaderClick
		{
			add
			{
				base.Events.AddHandler(GridEX.C, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.C, value);
			}
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x000229BC File Offset: 0x00020BBC
		protected virtual void OnGroupByBoxHeaderClick(GroupActionEventArgs e)
		{
			GroupActionEventHandler groupActionEventHandler = base.Events[GridEX.C] as GroupActionEventHandler;
			if (groupActionEventHandler != null)
			{
				groupActionEventHandler(this, e);
			}
		}

		// Token: 0x14000034 RID: 52
		// (add) Token: 0x060003B8 RID: 952 RVA: 0x000229EA File Offset: 0x00020BEA
		// (remove) Token: 0x060003B9 RID: 953 RVA: 0x000229FD File Offset: 0x00020BFD
		[Description("Occurs before a dropdown list or calendar dropdown is shown.")]
		public event ColumnActionEventHandler DropDown
		{
			add
			{
				base.Events.AddHandler(GridEX.D, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.D, value);
			}
		}

		// Token: 0x060003BA RID: 954 RVA: 0x00022A10 File Offset: 0x00020C10
		protected virtual void OnDropDown(ColumnActionEventArgs e)
		{
			ColumnActionEventHandler columnActionEventHandler = base.Events[GridEX.D] as ColumnActionEventHandler;
			if (columnActionEventHandler != null)
			{
				columnActionEventHandler(this, e);
			}
		}

		// Token: 0x14000035 RID: 53
		// (add) Token: 0x060003BB RID: 955 RVA: 0x00022A3E File Offset: 0x00020C3E
		// (remove) Token: 0x060003BC RID: 956 RVA: 0x00022A51 File Offset: 0x00020C51
		[Description("Occurs when the user scroll the GridEX control.")]
		public new event EventHandler Scroll
		{
			add
			{
				base.Events.AddHandler(GridEX.E, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.E, value);
			}
		}

		// Token: 0x060003BD RID: 957 RVA: 0x00022A64 File Offset: 0x00020C64
		protected virtual void OnScroll(EventArgs e)
		{
			EventHandler eventHandler = base.Events[GridEX.E] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x14000036 RID: 54
		// (add) Token: 0x060003BE RID: 958 RVA: 0x00022A92 File Offset: 0x00020C92
		// (remove) Token: 0x060003BF RID: 959 RVA: 0x00022AA5 File Offset: 0x00020CA5
		[Description("Occurs when a dropdown list or calendar dropdown is hidden.")]
		public event DropDownHideEventHandler DropDownHide
		{
			add
			{
				base.Events.AddHandler(GridEX.F, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.F, value);
			}
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x00022AB8 File Offset: 0x00020CB8
		protected virtual void OnDropDownHide(DropDownHideEventArgs e)
		{
			DropDownHideEventHandler dropDownHideEventHandler = base.Events[GridEX.F] as DropDownHideEventHandler;
			if (dropDownHideEventHandler != null)
			{
				dropDownHideEventHandler(this, e);
			}
		}

		// Token: 0x14000037 RID: 55
		// (add) Token: 0x060003C1 RID: 961 RVA: 0x00022AE6 File Offset: 0x00020CE6
		// (remove) Token: 0x060003C2 RID: 962 RVA: 0x00022AF9 File Offset: 0x00020CF9
		[Description("Occurs when a value typed by the user is not present in the ValueList or DropDown associated with a column.")]
		public event NotInListEventHandler NotInList
		{
			add
			{
				base.Events.AddHandler(GridEX.G, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.G, value);
			}
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x00022B0C File Offset: 0x00020D0C
		protected virtual void OnNotInList(NotInListEventArgs e)
		{
			NotInListEventHandler notInListEventHandler = base.Events[GridEX.G] as NotInListEventHandler;
			if (notInListEventHandler != null)
			{
				notInListEventHandler(this, e);
			}
		}

		// Token: 0x14000038 RID: 56
		// (add) Token: 0x060003C4 RID: 964 RVA: 0x00022B3A File Offset: 0x00020D3A
		// (remove) Token: 0x060003C5 RID: 965 RVA: 0x00022B4D File Offset: 0x00020D4D
		[Description("Occurs after a cell is selected.")]
		public event EventHandler CurrentCellChanged
		{
			add
			{
				base.Events.AddHandler(GridEX.I, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.I, value);
			}
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x00022B60 File Offset: 0x00020D60
		protected virtual void OnCurrentCellChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[GridEX.I] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x14000039 RID: 57
		// (add) Token: 0x060003C7 RID: 967 RVA: 0x00022B8E File Offset: 0x00020D8E
		// (remove) Token: 0x060003C8 RID: 968 RVA: 0x00022BA1 File Offset: 0x00020DA1
		[Description("Occurs before a cell is selected.")]
		public event CurrentCellChangingEventHandler CurrentCellChanging
		{
			add
			{
				base.Events.AddHandler(GridEX.H, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.H, value);
			}
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x00022BB4 File Offset: 0x00020DB4
		protected virtual void OnCurrentCellChanging(CurrentCellChangingEventArgs e)
		{
			CurrentCellChangingEventHandler currentCellChangingEventHandler = base.Events[GridEX.H] as CurrentCellChangingEventHandler;
			if (currentCellChangingEventHandler != null)
			{
				currentCellChangingEventHandler(this, e);
			}
		}

		// Token: 0x1400003A RID: 58
		// (add) Token: 0x060003CA RID: 970 RVA: 0x00022BE2 File Offset: 0x00020DE2
		// (remove) Token: 0x060003CB RID: 971 RVA: 0x00022BF5 File Offset: 0x00020DF5
		[Description("Occurs when the selected row(s) change.")]
		public event EventHandler SelectionChanged
		{
			add
			{
				base.Events.AddHandler(GridEX.J, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.J, value);
			}
		}

		// Token: 0x060003CC RID: 972 RVA: 0x00022C08 File Offset: 0x00020E08
		protected virtual void OnSelectionChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[GridEX.J] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x1400003B RID: 59
		// (add) Token: 0x060003CD RID: 973 RVA: 0x00022C36 File Offset: 0x00020E36
		// (remove) Token: 0x060003CE RID: 974 RVA: 0x00022C49 File Offset: 0x00020E49
		[Description("Occurs before the rows in the control are filtered.")]
		public event CancelEventHandler ApplyingFilter
		{
			add
			{
				base.Events.AddHandler(GridEX.K, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.K, value);
			}
		}

		// Token: 0x060003CF RID: 975 RVA: 0x00022C5C File Offset: 0x00020E5C
		protected virtual void OnApplyingFilter(CancelEventArgs e)
		{
			CancelEventHandler cancelEventHandler = base.Events[GridEX.K] as CancelEventHandler;
			if (cancelEventHandler != null)
			{
				cancelEventHandler(this, e);
			}
		}

		// Token: 0x1400003C RID: 60
		// (add) Token: 0x060003D0 RID: 976 RVA: 0x00022C8A File Offset: 0x00020E8A
		// (remove) Token: 0x060003D1 RID: 977 RVA: 0x00022C9D File Offset: 0x00020E9D
		[Description("Occurs after filter has been applied.")]
		public event EventHandler FilterApplied
		{
			add
			{
				base.Events.AddHandler(GridEX.L, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.L, value);
			}
		}

		// Token: 0x060003D2 RID: 978 RVA: 0x00022CB0 File Offset: 0x00020EB0
		protected virtual void OnFilterApplied(EventArgs e)
		{
			EventHandler eventHandler = base.Events[GridEX.L] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x1400003D RID: 61
		// (add) Token: 0x060003D3 RID: 979 RVA: 0x00022CDE File Offset: 0x00020EDE
		// (remove) Token: 0x060003D4 RID: 980 RVA: 0x00022CF1 File Offset: 0x00020EF1
		[Description("Occurs after a layout is loaded.")]
		public event EventHandler LayoutLoad
		{
			add
			{
				base.Events.AddHandler(GridEX.M, value);
			}
			remove
			{
				base.Events.AddHandler(GridEX.M, value);
			}
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x00022D04 File Offset: 0x00020F04
		protected virtual void OnLayoutLoad(EventArgs e)
		{
			EventHandler eventHandler = base.Events[GridEX.M] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x1400003E RID: 62
		// (add) Token: 0x060003D6 RID: 982 RVA: 0x00022D32 File Offset: 0x00020F32
		// (remove) Token: 0x060003D7 RID: 983 RVA: 0x00022D45 File Offset: 0x00020F45
		[Description("Occurs after the CurrentLayout property has changed.")]
		public event EventHandler CurrentLayoutChanged
		{
			add
			{
				base.Events.AddHandler(GridEX.O, value);
			}
			remove
			{
				base.Events.AddHandler(GridEX.O, value);
			}
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x00022D58 File Offset: 0x00020F58
		protected virtual void OnCurrentLayoutChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[GridEX.O] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x1400003F RID: 63
		// (add) Token: 0x060003D9 RID: 985 RVA: 0x00022D86 File Offset: 0x00020F86
		// (remove) Token: 0x060003DA RID: 986 RVA: 0x00022D99 File Offset: 0x00020F99
		[Description("Occurs before the CurrentLayout property changes")]
		public event CancelEventHandler CurrentLayoutChanging
		{
			add
			{
				base.Events.AddHandler(GridEX.N, value);
			}
			remove
			{
				base.Events.AddHandler(GridEX.N, value);
			}
		}

		// Token: 0x060003DB RID: 987 RVA: 0x00022DAC File Offset: 0x00020FAC
		protected virtual void OnCurrentLayoutChanging(CancelEventArgs e)
		{
			CancelEventHandler cancelEventHandler = base.Events[GridEX.N] as CancelEventHandler;
			if (cancelEventHandler != null)
			{
				cancelEventHandler(this, e);
			}
		}

		// Token: 0x14000040 RID: 64
		// (add) Token: 0x060003DC RID: 988 RVA: 0x00022DDA File Offset: 0x00020FDA
		// (remove) Token: 0x060003DD RID: 989 RVA: 0x00022DED File Offset: 0x00020FED
		[Description("Occurs when a link column is clicked.")]
		public event ColumnActionEventHandler LinkClicked
		{
			add
			{
				base.Events.AddHandler(GridEX.P, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.P, value);
			}
		}

		// Token: 0x060003DE RID: 990 RVA: 0x00022E00 File Offset: 0x00021000
		protected virtual void OnLinkClicked(ColumnActionEventArgs e)
		{
			ColumnActionEventHandler columnActionEventHandler = base.Events[GridEX.P] as ColumnActionEventHandler;
			if (columnActionEventHandler != null)
			{
				columnActionEventHandler(this, e);
			}
		}

		// Token: 0x14000041 RID: 65
		// (add) Token: 0x060003DF RID: 991 RVA: 0x00022E2E File Offset: 0x0002102E
		// (remove) Token: 0x060003E0 RID: 992 RVA: 0x00022E41 File Offset: 0x00021041
		[Description("Occurs when an owner drawn area needs to be painted.")]
		public event DrawGridAreaEventHandler DrawGridArea
		{
			add
			{
				base.Events.AddHandler(GridEX.Q, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.Q, value);
			}
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x00022E54 File Offset: 0x00021054
		protected virtual void OnDrawGridArea(DrawGridAreaEventArgs e)
		{
			DrawGridAreaEventHandler drawGridAreaEventHandler = base.Events[GridEX.Q] as DrawGridAreaEventHandler;
			if (drawGridAreaEventHandler != null)
			{
				drawGridAreaEventHandler(this, e);
			}
		}

		// Token: 0x14000042 RID: 66
		// (add) Token: 0x060003E2 RID: 994 RVA: 0x00022E82 File Offset: 0x00021082
		// (remove) Token: 0x060003E3 RID: 995 RVA: 0x00022E95 File Offset: 0x00021095
		[Description("Occurs when a custom edit column is about to be edited.")]
		public event InitCustomEditEventHandler InitCustomEdit
		{
			add
			{
				base.Events.AddHandler(GridEX.S, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.S, value);
			}
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x00022EA8 File Offset: 0x000210A8
		protected virtual void OnInitCustomEdit(InitCustomEditEventArgs e)
		{
			InitCustomEditEventHandler initCustomEditEventHandler = base.Events[GridEX.S] as InitCustomEditEventHandler;
			if (initCustomEditEventHandler != null)
			{
				initCustomEditEventHandler(this, e);
			}
		}

		// Token: 0x14000043 RID: 67
		// (add) Token: 0x060003E5 RID: 997 RVA: 0x00022ED6 File Offset: 0x000210D6
		// (remove) Token: 0x060003E6 RID: 998 RVA: 0x00022EE9 File Offset: 0x000210E9
		[Description("Occurs when edition in a custom edit column ends.")]
		public event EndCustomEditEventHandler EndCustomEdit
		{
			add
			{
				base.Events.AddHandler(GridEX.T, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.T, value);
			}
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x00022EFC File Offset: 0x000210FC
		protected virtual void OnEndCustomEdit(EndCustomEditEventArgs e)
		{
			EndCustomEditEventHandler endCustomEditEventHandler = base.Events[GridEX.T] as EndCustomEditEventHandler;
			if (endCustomEditEventHandler != null)
			{
				endCustomEditEventHandler(this, e);
			}
		}

		// Token: 0x14000044 RID: 68
		// (add) Token: 0x060003E8 RID: 1000 RVA: 0x00022F2A File Offset: 0x0002112A
		// (remove) Token: 0x060003E9 RID: 1001 RVA: 0x00022F3D File Offset: 0x0002113D
		[Description("Occurs before a row is expanded.")]
		public event RowActionCancelEventHandler ExpandingRow
		{
			add
			{
				base.Events.AddHandler(GridEX.U, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.U, value);
			}
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x00022F50 File Offset: 0x00021150
		protected virtual void OnExpandingRow(RowActionCancelEventArgs e)
		{
			RowActionCancelEventHandler rowActionCancelEventHandler = base.Events[GridEX.U] as RowActionCancelEventHandler;
			if (rowActionCancelEventHandler != null)
			{
				rowActionCancelEventHandler(this, e);
			}
		}

		// Token: 0x14000045 RID: 69
		// (add) Token: 0x060003EB RID: 1003 RVA: 0x00022F7E File Offset: 0x0002117E
		// (remove) Token: 0x060003EC RID: 1004 RVA: 0x00022F91 File Offset: 0x00021191
		[Description("Occurs before a row is collapsed.")]
		public event RowActionCancelEventHandler CollapsingRow
		{
			add
			{
				base.Events.AddHandler(GridEX.W, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.W, value);
			}
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x00022FA4 File Offset: 0x000211A4
		protected virtual void OnCollapsingRow(RowActionCancelEventArgs e)
		{
			RowActionCancelEventHandler rowActionCancelEventHandler = base.Events[GridEX.W] as RowActionCancelEventHandler;
			if (rowActionCancelEventHandler != null)
			{
				rowActionCancelEventHandler(this, e);
			}
		}

		// Token: 0x14000046 RID: 70
		// (add) Token: 0x060003EE RID: 1006 RVA: 0x00022FD2 File Offset: 0x000211D2
		// (remove) Token: 0x060003EF RID: 1007 RVA: 0x00022FE5 File Offset: 0x000211E5
		[Description("Occurs after a row is expanded.")]
		public event RowActionEventHandler RowExpanded
		{
			add
			{
				base.Events.AddHandler(GridEX.V, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.V, value);
			}
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x00022FF8 File Offset: 0x000211F8
		protected virtual void OnRowExpanded(RowActionEventArgs e)
		{
			RowActionEventHandler rowActionEventHandler = base.Events[GridEX.V] as RowActionEventHandler;
			if (rowActionEventHandler != null)
			{
				rowActionEventHandler(this, e);
			}
		}

		// Token: 0x14000047 RID: 71
		// (add) Token: 0x060003F1 RID: 1009 RVA: 0x00023026 File Offset: 0x00021226
		// (remove) Token: 0x060003F2 RID: 1010 RVA: 0x00023039 File Offset: 0x00021239
		[Description("Occurs after a row is collapsed.")]
		public event RowActionEventHandler RowCollapsed
		{
			add
			{
				base.Events.AddHandler(GridEX.X, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridEX.X, value);
			}
		}

		// Token: 0x060003F3 RID: 1011 RVA: 0x0002304C File Offset: 0x0002124C
		protected virtual void OnRowCollapsed(RowActionEventArgs e)
		{
			RowActionEventHandler rowActionEventHandler = base.Events[GridEX.X] as RowActionEventHandler;
			if (rowActionEventHandler != null)
			{
				rowActionEventHandler(this, e);
			}
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x0002307C File Offset: 0x0002127C
		public GridEXLayout GetLayout()
		{
			GridEXLayout gridEXLayout = new GridEXLayout();
			JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter();
			if (this is GridEXDropDown)
			{
				((IJanusXmlLayoutsSupport)this).Serialize(janusLayoutWriter);
			}
			else
			{
				this.a(janusLayoutWriter, gridEXLayout.a());
			}
			JanusLayoutWriter.StoreInLayout(global::a.a("ᒰᓛᓒᓍᒮᓁᒵᓊᓢᓘᓞᓝᒭᓊᓝᓊ"), janusLayoutWriter, gridEXLayout);
			gridEXLayout.DataMember = this.DataMember;
			gridEXLayout.DataSource = this.DataSource;
			return gridEXLayout;
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x000230E0 File Offset: 0x000212E0
		public void LoadLayoutFile(Stream stream)
		{
			if (!this.UpdateData())
			{
				this.DataChanged = false;
			}
			JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromStream(stream);
			PropertyValue propertyValue = janusLayoutReader[global::a.a("ᒰᓛᓒᓍᒮᓁᒵᓊᓢᓘᓞᓝᒯᓒᓕᓎ")];
			if (propertyValue != null)
			{
				this.b = null;
				JanusLayoutReader layoutReader = propertyValue.GetLayoutReader();
				this.a(layoutReader, (PersistenceMode)0);
				this.a.Clear();
				propertyValue = layoutReader[global::a.a("ᒵᓊᓢᓘᓞᓝᓜ")];
				if (propertyValue != null)
				{
					propertyValue.DeserializeObject(this.a);
				}
				GridEXLayout gridEXLayout = this.a.b();
				if (gridEXLayout != null)
				{
					gridEXLayout.b = this.b;
					gridEXLayout.c = this.a;
					this.CurrentLayout = gridEXLayout;
					this.c(layoutReader);
				}
				else
				{
					this.CurrentLayout = null;
					this.OnLayoutLoad(EventArgs.Empty);
				}
				this.n();
			}
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x000231AC File Offset: 0x000213AC
		public void SaveLayoutFile(Stream stream)
		{
			if (this.a != null)
			{
				this.a.Update();
			}
			JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter(new PropertyValue(global::a.a("ᒰᓛᓒᓍᒮᓁᒵᓊᓢᓘᓞᓝᒯᓒᓕᓎ"), this)
			{
				LayoutType = global::a.a("ᒳᓊᓗᓞᓜᒗᓀᓒᓗᓍᓘᓠᓜᒗᒰᓛᓒᓍᒮᓁᒗᒰᓛᓒᓍᒮᓁ")
			}, true);
			janusLayoutWriter.FillStream(stream);
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x000231FC File Offset: 0x000213FC
		void IFormatStyleOwner.InvalidateFormatStyleLayout()
		{
			this.n();
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x060003F8 RID: 1016 RVA: 0x00023204 File Offset: 0x00021404
		GridEX IFormatStyleOwner.GridEX
		{
			get
			{
				return this;
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x060003F9 RID: 1017 RVA: 0x00023207 File Offset: 0x00021407
		// (set) Token: 0x060003FA RID: 1018 RVA: 0x0002320F File Offset: 0x0002140F
		[Description("Indicates whether the control should update the current row when users moves to another control.")]
		[DefaultValue(true)]
		[Category("Behavior")]
		public bool UpdateOnLeave
		{
			get
			{
				return this.U;
			}
			set
			{
				this.U = value;
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x060003FB RID: 1019 RVA: 0x00023218 File Offset: 0x00021418
		// (set) Token: 0x060003FC RID: 1020 RVA: 0x00023220 File Offset: 0x00021420
		[Description("Indicates whether the should should wait for presenting the edit control in a cell when the user clicks in it.")]
		[DefaultValue(false)]
		[Category("Behavior")]
		public bool DelayEditionOnClick
		{
			get
			{
				return this.V;
			}
			set
			{
				this.V = value;
			}
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x00023229 File Offset: 0x00021429
		protected override void OnSystemColorsChanged(EventArgs e)
		{
			base.OnSystemColorsChanged(e);
			this.V();
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x00023238 File Offset: 0x00021438
		internal void i(GridEXRow A_1)
		{
			if (this.b != null && A_1.a() == this.b.a() && this.a != null && this.a.ActAsSelector && this.a != null)
			{
				if (this.RowCheckStateBehavior == RowCheckStateBehavior.CheckStateDependsOnChild)
				{
					this.a.a(A_1.CheckState);
				}
				else
				{
					this.a.a(A_1.IsChecked);
				}
			}
			this.a(A_1, true);
			base.Invalidate();
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x000232C4 File Offset: 0x000214C4
		public void CheckAllRecords()
		{
			if (this.aC() && this.a.RootRow != null)
			{
				CheckedBehavior checkedBehavior = this.a.CheckedBehavior;
				this.a.CheckedBehavior = CheckedBehavior.CheckChildRows;
				this.a.RootRow.IsChecked = true;
				this.a.CheckedBehavior = checkedBehavior;
				this.n();
			}
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x00023324 File Offset: 0x00021524
		public void UnCheckAllRecords()
		{
			if (this.aC() && this.a.RootRow != null)
			{
				CheckedBehavior checkedBehavior = this.a.CheckedBehavior;
				this.a.CheckedBehavior = CheckedBehavior.CheckChildRows;
				this.a.RootRow.IsChecked = false;
				this.a.CheckedBehavior = checkedBehavior;
				this.n();
			}
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x00023384 File Offset: 0x00021584
		public GridEXRow[] GetCheckedRows()
		{
			ArrayList arrayList = this.a.a();
			GridEXRow[] array = new GridEXRow[arrayList.Count];
			for (int i = 0; i < arrayList.Count; i++)
			{
				array[i] = this.g((JanusRow)arrayList[i]);
			}
			return array;
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x000233D0 File Offset: 0x000215D0
		public GridEXRow[] GetUncheckedRows()
		{
			ArrayList arrayList = this.a.b();
			GridEXRow[] array = new GridEXRow[arrayList.Count];
			for (int i = 0; i < arrayList.Count; i++)
			{
				array[i] = this.g((JanusRow)arrayList[i]);
			}
			return array;
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x0002341C File Offset: 0x0002161C
		internal bool j(JanusRow A_1)
		{
			if (A_1 is JanusRootRow)
			{
				return true;
			}
			GridEXRow row = this.g(A_1);
			RowActionCancelEventArgs rowActionCancelEventArgs = new RowActionCancelEventArgs(row);
			this.OnExpandingRow(rowActionCancelEventArgs);
			return !rowActionCancelEventArgs.Cancel;
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x00023454 File Offset: 0x00021654
		internal bool k(JanusRow A_1)
		{
			if (A_1 is JanusRootRow)
			{
				return true;
			}
			GridEXRow row = this.g(A_1);
			RowActionCancelEventArgs rowActionCancelEventArgs = new RowActionCancelEventArgs(row);
			this.OnCollapsingRow(rowActionCancelEventArgs);
			return !rowActionCancelEventArgs.Cancel;
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x0002348C File Offset: 0x0002168C
		internal void l(JanusRow A_1)
		{
			if (!(A_1 is JanusRootRow))
			{
				GridEXRow row = this.g(A_1);
				RowActionEventArgs rowActionEventArgs = new RowActionEventArgs(row);
				this.OnRowExpanded(rowActionEventArgs);
				this.n();
			}
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x000234C0 File Offset: 0x000216C0
		internal void m(JanusRow A_1)
		{
			if (!(A_1 is JanusRootRow))
			{
				GridEXRow row = this.g(A_1);
				RowActionEventArgs rowActionEventArgs = new RowActionEventArgs(row);
				this.OnRowCollapsed(rowActionEventArgs);
			}
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x000234EB File Offset: 0x000216EB
		protected override void OnThemedAreasChanged()
		{
			base.OnThemedAreasChanged();
			if (this.a != null)
			{
				this.a.Invalidate(true);
			}
			if (this.a != null)
			{
				this.a.c((base.ThemedAreas & ThemedArea.EditControls) != ThemedArea.None);
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000408 RID: 1032 RVA: 0x00023528 File Offset: 0x00021728
		// (set) Token: 0x06000409 RID: 1033 RVA: 0x00023530 File Offset: 0x00021730
		[DefaultValue("")]
		[Description("Text used as tool tip for cells")]
		public string CellToolTipText
		{
			get
			{
				return this.c;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException();
				}
				this.c = value;
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x0600040A RID: 1034 RVA: 0x00023542 File Offset: 0x00021742
		// (set) Token: 0x0600040B RID: 1035 RVA: 0x0002354A File Offset: 0x0002174A
		[DefaultValue(CellToolTip.UseCellToolTipText)]
		[Description("Indicates which tool tip text is used in cells.")]
		[Category("Behavior")]
		public CellToolTip CellToolTip
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(CellToolTip), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value == CellToolTip.Default)
				{
					value = CellToolTip.UseCellToolTipText;
				}
				this.a = value;
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x0600040C RID: 1036 RVA: 0x00023576 File Offset: 0x00021776
		// (set) Token: 0x0600040D RID: 1037 RVA: 0x0002357E File Offset: 0x0002177E
		[Description("Specifies how the control will search records when the user types the control")]
		[DefaultValue(IncrementalSearchMode.None)]
		public IncrementalSearchMode IncrementalSearchMode
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(IncrementalSearchMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				this.a = value;
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x0600040E RID: 1038 RVA: 0x000235A4 File Offset: 0x000217A4
		// (set) Token: 0x0600040F RID: 1039 RVA: 0x000235AC File Offset: 0x000217AC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[DefaultValue(null)]
		[Description("Represents the column in the RootTable the control should search for values when it is in incremental search mode.")]
		[Editor(typeof(ColumnEditor), typeof(UITypeEditor))]
		[TypeConverter(typeof(ColumnConverter))]
		public GridEXColumn SearchColumn
		{
			get
			{
				return this.c;
			}
			set
			{
				if (value != null && value.Table != this.RootTable)
				{
					throw new ArgumentException(global::a.a("ᒼᓎᓊᓛᓌᓑᒬᓘᓕᓞᓖᓗᒉᓖᓞᓜᓝᒉᓋᓎᓕᓘᓗᓐᒉᓝᓘᒉᓝᓑᓎᒉᓛᓘᓘᓝᒉᓝᓊᓋᓕᓎᒉᓘᓏᒉᓝᓑᓎᒉᓌᓘᓗᓝᓛᓘᓕᒗ"));
				}
				this.c = value;
			}
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x000235D8 File Offset: 0x000217D8
		private GridEXColumn bs()
		{
			if (this.RootTable != null && this.a != IncrementalSearchMode.None)
			{
				if (this.c != null)
				{
					return this.c;
				}
				if (this.RootTable.SortKeys.Count > 0)
				{
					return this.RootTable.SortKeys[0].Column;
				}
			}
			return null;
		}

		// Token: 0x06000411 RID: 1041 RVA: 0x00023630 File Offset: 0x00021830
		private new bool a(char A_1)
		{
			GridEXColumn gridEXColumn = this.bs();
			if (gridEXColumn == null || this.RowCount == 0)
			{
				return false;
			}
			if (this.a == IncrementalSearchMode.FirstCharacter)
			{
				this.d = string.Concat(A_1);
				int num = this.Row;
				if (num < 0)
				{
					num = -1;
				}
				if (!this.Find(gridEXColumn, ConditionOperator.BeginsWith, this.d, num, 1))
				{
					this.Find(gridEXColumn, ConditionOperator.BeginsWith, this.d, -1, 1);
				}
			}
			else
			{
				if (this.c != null)
				{
					this.c.Stop();
				}
				if (this.c == null)
				{
					this.c = new Timer();
					this.c.Interval = 5000;
					this.c.Tick += this.k;
				}
				this.d += A_1;
				bool flag = this.RootTable.Groups.Count == 0 && this.RootTable.SortKeys.Count > 0 && this.RootTable.SortKeys[0].Column == gridEXColumn;
				if (flag)
				{
					if (!this.Find(gridEXColumn, ConditionOperator.BeginsWith, this.d, -1, 1))
					{
						this.d = global::a.a("");
					}
				}
				else
				{
					int num2 = this.Row;
					if (num2 < 0)
					{
						num2 = -1;
					}
					if (!this.Find(gridEXColumn, ConditionOperator.BeginsWith, this.d, num2, 1) && !this.Find(gridEXColumn, ConditionOperator.BeginsWith, this.d, -1, 1))
					{
						this.d = global::a.a("");
					}
				}
				if (this.c != null)
				{
					if (this.d.Length == 0)
					{
						this.c.Dispose();
						this.c = null;
					}
					else
					{
						this.c.Start();
					}
				}
			}
			return true;
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x000237ED File Offset: 0x000219ED
		private void k(object A_1, EventArgs A_2)
		{
			this.d = global::a.a("");
			this.c.Stop();
			this.c.Dispose();
			this.c = null;
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x0002381C File Offset: 0x00021A1C
		public object GetTotal(GridEXColumn column, AggregateFunction aggregateFunction)
		{
			return this.GetTotal(column, aggregateFunction, null);
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x00023827 File Offset: 0x00021A27
		public object GetTotal(GridEXColumn column, AggregateFunction aggregateFunction, GridEXFilterCondition filterCondition)
		{
			if (this.a.RootRow != null)
			{
				return this.a.RootRow.GetTotal(column, JNSDA.a(aggregateFunction), filterCondition);
			}
			return null;
		}

		// Token: 0x06000415 RID: 1045 RVA: 0x00023850 File Offset: 0x00021A50
		public static string GetGridEXVersionString()
		{
			string localPath = new Uri(typeof(GridEX).Assembly.EscapedCodeBase).LocalPath;
			FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(localPath);
			return versionInfo.FileVersion;
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000416 RID: 1046 RVA: 0x00023889 File Offset: 0x00021A89
		// (set) Token: 0x06000417 RID: 1047 RVA: 0x00023894 File Offset: 0x00021A94
		[Description("Determines when the control updates the data source.")]
		[DefaultValue(UpdateMode.RowUpdate)]
		public UpdateMode UpdateMode
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(UpdateMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					if (this.a == UpdateMode.CellUpdate)
					{
						this.UpdateData();
					}
					this.a = value;
					if (this.a == UpdateMode.CellUpdate)
					{
						if (this.a == InvalidValueAction.Continue)
						{
							this.a = InvalidValueAction.DiscardChanges;
							return;
						}
						if (this.a == InvalidValueAction.ContinueAndShowErrorMessage)
						{
							this.a = InvalidValueAction.DiscardChangesAndShowErrorMessage;
						}
					}
				}
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000418 RID: 1048 RVA: 0x00023908 File Offset: 0x00021B08
		// (set) Token: 0x06000419 RID: 1049 RVA: 0x00023910 File Offset: 0x00021B10
		[Description("Indicates whether the error image is show in cells with errors.")]
		[DefaultValue(true)]
		public bool ShowErrors
		{
			get
			{
				return this.W;
			}
			set
			{
				if (value != this.W)
				{
					this.W = value;
					this.n();
				}
			}
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x00023928 File Offset: 0x00021B28
		internal Image bt()
		{
			if (this.e.Length > 0)
			{
				return this.a(this.e);
			}
			if (this.w == -2)
			{
				Bitmap bitmap = JNSCD.i();
				bitmap.MakeTransparent(Color.Magenta);
				return bitmap;
			}
			return this.i(this.w);
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x0600041B RID: 1051 RVA: 0x00023979 File Offset: 0x00021B79
		// (set) Token: 0x0600041C RID: 1052 RVA: 0x00023981 File Offset: 0x00021B81
		[Description("The image list index value of the image displayed in rows and cells with errors.")]
		[DefaultValue(-2)]
		[TypeConverter(typeof(Janus.Windows.GridEX.Design.ImageIndexConverter))]
		[Editor(typeof(ImageIndexEditor), typeof(UITypeEditor))]
		public int ErrorImageIndex
		{
			get
			{
				return this.w;
			}
			set
			{
				if (value < -2)
				{
					throw new ArgumentException();
				}
				if (this.w != value)
				{
					this.w = value;
					if (this.w != -1)
					{
						this.e = global::a.a("");
					}
					this.n();
				}
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x0600041D RID: 1053 RVA: 0x000239BD File Offset: 0x00021BBD
		// (set) Token: 0x0600041E RID: 1054 RVA: 0x000239C8 File Offset: 0x00021BC8
		[Editor(typeof(ImageIndexEditor), typeof(UITypeEditor))]
		[TypeConverter(typeof(Janus.Windows.GridEX.Design.ImageIndexConverter))]
		[Description("The key accessor for the error image in the ImageList.")]
		[DefaultValue("")]
		public string ErrorImageKey
		{
			get
			{
				return this.e;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				if (this.e != value)
				{
					this.e = value;
					if (this.e.Length > 0)
					{
						this.w = -1;
					}
					this.n();
				}
			}
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x00023A14 File Offset: 0x00021C14
		public Rectangle GetCardBounds(int rowPosition)
		{
			while (!this.g)
			{
				this.t();
			}
			if (this.a != View.TableView)
			{
				foreach (object obj in this.a)
				{
					JNSBX jnsbx = (JNSBX)obj;
					if (jnsbx.a.Position == rowPosition)
					{
						return this.a(jnsbx.a(), true);
					}
				}
			}
			return Rectangle.Empty;
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x00023AA4 File Offset: 0x00021CA4
		public void SelectCurrentCellText()
		{
			if (this.c != null)
			{
				if (this.c.t() != null)
				{
					this.c.t().SelectAll();
					return;
				}
			}
			else
			{
				if (this.EditMode != EditMode.EditOn)
				{
					this.a(false, '\0', false);
				}
				if (this.a != null && this.EditTextBox != null)
				{
					this.EditTextBox.SelectAll();
				}
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000421 RID: 1057 RVA: 0x00023B03 File Offset: 0x00021D03
		// (set) Token: 0x06000422 RID: 1058 RVA: 0x00023B0C File Offset: 0x00021D0C
		[Description("Determines the behavior of the control when an invalid value has been entered by the user in a cell.")]
		[DefaultValue(InvalidValueAction.DiscardChanges)]
		public InvalidValueAction InvalidValueAction
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(InvalidValueAction), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a == UpdateMode.CellUpdate && !this.a && (value == InvalidValueAction.Continue || value == InvalidValueAction.ContinueAndShowErrorMessage))
				{
					throw new InvalidOperationException(global::a.a("ᒬᓘᓗᓝᓒᓗᓞᓎᒉᓘᓛᒉᒬᓘᓗᓝᓒᓗᓞᓎᒪᓗᓍᒼᓑᓘᓠᒮᓛᓛᓘᓛᒶᓎᓜᓜᓊᓐᓎᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓞᓜᓎᓍᒉᓠᓑᓎᓗᒉᒾᓙᓍᓊᓝᓎᒶᓘᓍᓎᒉᓒᓜᒉᓎᓚᓞᓊᓕᒉᓝᓘᒉᒬᓎᓕᓕᒾᓙᓍᓊᓝᓎᒗ"));
				}
				if (value == InvalidValueAction.Default)
				{
					value = InvalidValueAction.DiscardChanges;
				}
				this.a = value;
			}
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x00023B6C File Offset: 0x00021D6C
		[UIPermission(SecurityAction.Assert, Window = UIPermissionWindow.AllWindows)]
		protected override bool IsInputChar(char charCode)
		{
			return char.IsLetterOrDigit(charCode) || base.IsInputChar(charCode);
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000424 RID: 1060 RVA: 0x00023B7F File Offset: 0x00021D7F
		// (set) Token: 0x06000425 RID: 1061 RVA: 0x00023B87 File Offset: 0x00021D87
		[DefaultValue(0)]
		[Description("Specifies the number of columns at the left that are fixed in the control.\n\r Setting this property to -1 will make just the row header fixed.")]
		public int FrozenColumns
		{
			get
			{
				return this.x;
			}
			set
			{
				if (value < -1)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (value != this.x)
				{
					this.x = value;
					this.n();
				}
			}
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x00023BA9 File Offset: 0x00021DA9
		private int bu()
		{
			if (this.a != View.TableView)
			{
				return 0;
			}
			if (this.s && this.a.Count > 1)
			{
				return 0;
			}
			return this.x;
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x00023BD3 File Offset: 0x00021DD3
		private static bool i(JNSN A_0)
		{
			return !A_0.e && A_0.a != LayoutItemType.PreviewRow && A_0.a != LayoutItemType.TableHeader;
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x00023BF4 File Offset: 0x00021DF4
		private new int b(JNSM A_1)
		{
			if (this.a != View.TableView || this.bu() == 0)
			{
				return 0;
			}
			if (A_1.a.CellLayoutMode == CellLayoutMode.UseColumns)
			{
				int num = 0;
				foreach (object obj in A_1.a)
				{
					JNSN jnsn = (JNSN)obj;
					if (!jnsn.e)
					{
						Rectangle rectangle = jnsn.a();
						if (rectangle.Right > num)
						{
							num = rectangle.Right;
						}
					}
				}
				return num;
			}
			return 0;
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000429 RID: 1065 RVA: 0x00023C90 File Offset: 0x00021E90
		// (set) Token: 0x0600042A RID: 1066 RVA: 0x00023CA8 File Offset: 0x00021EA8
		[DefaultValue(false)]
		[Browsable(false)]
		public bool CurrentCellDroppedDown
		{
			get
			{
				return this.a != null && this.a.u();
			}
			set
			{
				if (this.CurrentCellDroppedDown != value)
				{
					this.EnsureVisible();
					this.a(false, '\0', false);
					if (this.a != null)
					{
						this.a.d(value);
						if (Control.MouseButtons == MouseButtons.None)
						{
							Control control = this.a.e();
							if (control != null && !control.Capture)
							{
								JNSDI.a(control, true);
							}
						}
					}
				}
			}
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x00023D08 File Offset: 0x00021F08
		internal Cursor bv()
		{
			Cursor result = null;
			Point point = base.PointToClient(Cursor.Position);
			if (this.a == View.TableView)
			{
				if (this.f(point.X, point.Y))
				{
					result = JNSDI.a();
				}
				JNSN jnsn = this.h(point.X, point.Y);
				if (jnsn != null)
				{
					result = Cursors.VSplit;
				}
				else
				{
					JNSN jnsn2 = this.g(point.X, point.Y);
					if (jnsn2 != null && (jnsn2.b().Length > 0 || jnsn2.a(this.ag()) != null))
					{
						result = Cursors.Hand;
					}
				}
			}
			else
			{
				int num = this.i(point.X, point.Y);
				if (num != -1)
				{
					result = Cursors.SizeWE;
				}
				else
				{
					JNSN jnsn3 = this.g(point.X, point.Y);
					if (jnsn3 != null && (jnsn3.b().Length > 0 || jnsn3.b(this.ag()) != null))
					{
						result = Cursors.Hand;
					}
				}
			}
			return result;
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x0600042C RID: 1068 RVA: 0x00023E0C File Offset: 0x0002200C
		// (set) Token: 0x0600042D RID: 1069 RVA: 0x00023E40 File Offset: 0x00022040
		public override Cursor Cursor
		{
			get
			{
				if (!this.g)
				{
					return base.Cursor;
				}
				Cursor cursor = this.bv();
				if (cursor == null)
				{
					return base.Cursor;
				}
				return cursor;
			}
			set
			{
				base.Cursor = value;
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x0600042E RID: 1070 RVA: 0x00023E49 File Offset: 0x00022049
		// (set) Token: 0x0600042F RID: 1071 RVA: 0x00023E4C File Offset: 0x0002204C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[DefaultValue(null)]
		[Obsolete("LayoutStream property will be removed in future versions. Use DesignTimeLayout property instead.")]
		public Stream LayoutStream
		{
			get
			{
				return null;
			}
			set
			{
				if (value != null)
				{
					this.LoadLayoutFile(value);
				}
			}
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x00023E58 File Offset: 0x00022058
		protected override void OnVisualStyleAreaChanged()
		{
			base.OnVisualStyleAreaChanged();
			this.g.b();
			this.a.b();
			this.b.b();
			this.h.b();
			this.r.b();
			this.s.b();
			this.t.b();
			this.i.b();
			this.j.b();
			this.k.b();
			this.l.b();
			this.f.b();
			this.e.b();
			this.o.b();
			this.d.b();
			this.p.b();
			this.q.b();
			this.m.b();
			this.c.b();
			this.n();
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x00023F44 File Offset: 0x00022144
		internal new Color a(PredefinedStyle A_1)
		{
			switch (A_1)
			{
			case PredefinedStyle.RowFormatStyle:
				return this.a.a().i().a().a(GridColors.WindowColor);
			case PredefinedStyle.AlternatingRowFormatStyle:
				return this.a.a().i().a().a(GridColors.AlternatingRow);
			case PredefinedStyle.NewRowFormatStyle:
			case PredefinedStyle.GroupTotalRowFormatStyle:
			case PredefinedStyle.TotalRowFormatStyle:
			case PredefinedStyle.PreviewRowFormatStyle:
			case PredefinedStyle.FilterRowFormatStyle:
			case PredefinedStyle.CardColumnHeaderFormatStyle:
			case PredefinedStyle.LinkFormatStyle:
			case PredefinedStyle.RowWithErrorsFormatStyle:
			case PredefinedStyle.TableHeaderFormatStyle:
			case PredefinedStyle.FocusCellFormatStyle:
				return Color.Empty;
			case PredefinedStyle.HeaderFormatStyle:
				return this.a.a().e().a().a(GridColors.Header);
			case PredefinedStyle.GroupByBoxFormatStyle:
				return this.a.a().h().a().a(GridColors.GroupByBox);
			case PredefinedStyle.GroupByBoxInfoFormatStyle:
				return this.a.a().h().a().a(GridColors.GroupByBoxInfo);
			case PredefinedStyle.GroupRowFormatStyle:
				return this.a.a().c().a().a(GridColors.GroupRow);
			case PredefinedStyle.CardCaptionFormatStyle:
				return this.a.a().f().a().a(GridColors.CardCaption);
			case PredefinedStyle.SelectedFormatStyle:
				return this.a.a().i().a().a(GridColors.HighlightColor);
			case PredefinedStyle.SelectedInactiveFormatStyle:
				return this.a.a().i().a().a(GridColors.SelectedInactive);
			default:
				return Color.Empty;
			}
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x000240BC File Offset: 0x000222BC
		internal new Color b(PredefinedStyle A_1)
		{
			switch (A_1)
			{
			case PredefinedStyle.HeaderFormatStyle:
				return this.a.a().e().a().a(GridColors.HeaderGradient);
			case PredefinedStyle.GroupByBoxFormatStyle:
				return this.a.a().h().a().a(GridColors.GroupByBoxGradient);
			case PredefinedStyle.GroupByBoxInfoFormatStyle:
				return this.a.a().h().a().a(GridColors.GroupByBoxInfoGradient);
			case PredefinedStyle.GroupRowFormatStyle:
				return this.a.a().c().a().a(GridColors.GroupRowGradient);
			case PredefinedStyle.CardCaptionFormatStyle:
				return this.a.a().f().a().a(GridColors.CardCaptionGradient);
			}
			return Color.Empty;
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x00024190 File Offset: 0x00022390
		internal Color c(PredefinedStyle A_1)
		{
			switch (A_1)
			{
			case PredefinedStyle.RowFormatStyle:
				return this.a.a().i().a().a(GridColors.WindowTextColor);
			case PredefinedStyle.AlternatingRowFormatStyle:
			case PredefinedStyle.NewRowFormatStyle:
			case PredefinedStyle.GroupByBoxFormatStyle:
				break;
			case PredefinedStyle.HeaderFormatStyle:
				return this.a.a().e().a().a(GridColors.HeaderText);
			case PredefinedStyle.GroupByBoxInfoFormatStyle:
				return this.a.a().h().a().a(GridColors.GroupByBoxInfoText);
			case PredefinedStyle.GroupRowFormatStyle:
				if (this.GroupRowVisualStyle != GroupRowVisualStyle.Outlook2003)
				{
					return this.a.a().c().a().a(GridColors.GroupRowText);
				}
				if (this.a.a().c().a() != null)
				{
					return this.a.a().c().a().GlyphColor;
				}
				if (this.a.a().c().b)
				{
					return SystemColors.Highlight;
				}
				return SystemColors.ControlDark;
			default:
				switch (A_1)
				{
				case PredefinedStyle.CardCaptionFormatStyle:
					return this.a.a().f().a().a(GridColors.CardCaptionText);
				case PredefinedStyle.SelectedFormatStyle:
					return this.a.a().i().a().a(GridColors.HighlightTextColor);
				}
				break;
			}
			return Color.Empty;
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x000242EC File Offset: 0x000224EC
		public void CancelCurrentEdit()
		{
			this.DataChanged = false;
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x000242F5 File Offset: 0x000224F5
		private void bw()
		{
			if (base.ContainsFocus)
			{
				this.X = true;
				return;
			}
			this.X = (this.a != HideSelection.HideSelection);
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x0002431C File Offset: 0x0002251C
		private static bool j(JNSN A_0)
		{
			LayoutItemType layoutItemType = A_0.a;
			if (layoutItemType <= LayoutItemType.GroupExpandBox)
			{
				if (layoutItemType != LayoutItemType.Cell)
				{
					switch (layoutItemType)
					{
					case LayoutItemType.GroupHeaderRow:
					case LayoutItemType.GroupTotalCell:
					case LayoutItemType.GroupExpandBox:
						break;
					case LayoutItemType.RowHeader:
					case LayoutItemType.ExpandBox:
						return false;
					default:
						return false;
					}
				}
			}
			else if (layoutItemType != LayoutItemType.CardCaption && layoutItemType != LayoutItemType.CardExpandBox)
			{
				return false;
			}
			return A_0.a != null && A_0.a.GridEXRow != null && A_0.a.GridEXRow.Selected;
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x0002438C File Offset: 0x0002258C
		private void k(JNSN A_1)
		{
			if (A_1.a != null)
			{
				foreach (JNSN jnsn in A_1.a)
				{
					if (A_1.a != LayoutItemType.RowSelector)
					{
						if (A_1.a == LayoutItemType.FilterRowCell)
						{
							if (jnsn.a == LayoutItemType.FilterRowDropDown)
							{
								if (A_1.a != null && A_1.a.GridEXRow != null)
								{
									bool flag = this.a(jnsn, CellButtonDisplayMode.CurrentCell);
									if (!flag)
									{
										GridEXCell gridEXCell = A_1.a.GridEXRow.Cells[A_1.a];
										if (gridEXCell.Value != null)
										{
											flag = true;
										}
										else if (gridEXCell.Column.FilterRowComparison == ConditionOperator.IsEmpty || gridEXCell.Column.FilterRowComparison == ConditionOperator.NotIsEmpty)
										{
											flag = true;
										}
									}
									jnsn.f = flag;
								}
								else
								{
									jnsn.f = false;
								}
							}
							else
							{
								jnsn.f = this.a(jnsn, CellButtonDisplayMode.CurrentCell);
							}
						}
						else if (jnsn.a == LayoutItemType.CellColumnButton)
						{
							jnsn.f = this.a(jnsn, jnsn.a.ButtonDisplayMode);
						}
						else if (jnsn.d())
						{
							jnsn.f = this.a(jnsn, jnsn.a.EditButtonDisplayMode);
						}
					}
				}
			}
		}

		// Token: 0x06000438 RID: 1080 RVA: 0x000244BC File Offset: 0x000226BC
		private new bool a(JNSN A_1, CellButtonDisplayMode A_2)
		{
			switch (A_2)
			{
			case CellButtonDisplayMode.EditingCell:
				if (this.a != null && this.b == null)
				{
					return A_1.a.GridEXRow == this.b && A_1.a == this.a;
				}
				return this.a != null && this.a.EditType == EditType.NoEdit && A_1.a.GridEXRow == this.b && A_1.a == this.a;
			case CellButtonDisplayMode.CurrentRow:
				return A_1.a.GridEXRow == this.b;
			case CellButtonDisplayMode.Always:
				if (A_1.a.GridEXRow.RowType == RowType.NewRecord)
				{
					return A_1.a.GridEXRow == this.b;
				}
				if (A_1.a.GridEXRow.RowType == RowType.FilterRow)
				{
					return A_1.a.GridEXRow == this.b;
				}
				return !(A_1.a.GridEXRow.a() is JNSCZ);
			}
			return A_1.a.GridEXRow == this.b && A_1.a == this.a;
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x000245F8 File Offset: 0x000227F8
		private new Rectangle a(JNSN A_1, Rectangle A_2)
		{
			if (A_1.f())
			{
				A_2.Y--;
				A_2.Height++;
			}
			if (A_1.e())
			{
				A_2.X--;
				A_2.Width++;
			}
			return A_2;
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x00024654 File Offset: 0x00022854
		internal new bool a(Graphics A_1, JNSN A_2, GridEXFormatStyle A_3, Rectangle A_4, Rectangle A_5)
		{
			if (!A_2.f)
			{
				return true;
			}
			this.k(A_2);
			JNSAC jnsac = this.a.a().a(A_2);
			bool flag = this.Y;
			if (A_2.a == LayoutItemType.PreviewRow)
			{
				if (this.RightToLeft == RightToLeft.Yes)
				{
					if (A_4.X > base.ClientRectangle.X)
					{
						A_4.X = base.ClientRectangle.X;
					}
				}
				else if (A_4.X < base.ClientRectangle.X)
				{
					A_4.X = base.ClientRectangle.X;
				}
				A_5.X = base.ClientRectangle.X;
				A_5.Width = base.ClientRectangle.Width;
			}
			if (this.a(A_2))
			{
				flag = true;
			}
			else
			{
				Rectangle right = this.a(A_2, A_4);
				Rectangle left = Rectangle.Intersect(A_5, right);
				if (left != right)
				{
					flag = true;
				}
			}
			if (!flag && (A_3.d() || A_2.a == LayoutItemType.GroupHeaderCell || A_2.a == LayoutItemType.GroupHeaderRow))
			{
				flag = true;
			}
			if (jnsac != null)
			{
				if (jnsac.a)
				{
					flag = true;
				}
				Region region = null;
				Region clip = null;
				if (flag)
				{
					Rectangle rect = Rectangle.Intersect(A_5, this.a(A_2, A_4));
					if (A_3.d() || A_2.a == LayoutItemType.GroupHeaderCell || A_2.a == LayoutItemType.GroupHeaderRow)
					{
						rect = Rectangle.Intersect(rect, this.o());
					}
					if (rect.IsEmpty)
					{
						return true;
					}
					region = new Region(rect);
					clip = A_1.Clip;
					A_1.Clip = region;
				}
				bool flag2 = GridEX.j(A_2);
				bool focused = this.X;
				LayoutItemType layoutItemType = A_2.a;
				if (layoutItemType != LayoutItemType.RowHeader)
				{
					switch (layoutItemType)
					{
					case LayoutItemType.GroupIndent:
						A_3 = this.b(A_2, flag2);
						break;
					case LayoutItemType.NewRowSeparator:
					case LayoutItemType.TotalRowSeparator:
						A_3 = this.b(A_2.a());
						break;
					}
				}
				else
				{
					A_3 = this.d(A_2.a());
				}
				bool flag3 = false;
				JNSCC textRenderer = jnsac.GetTextRenderer(A_2, A_3);
				if (this.a(A_2))
				{
					Font font = (Font)jnsac.GetFont(A_3).Clone();
					DrawGridAreaEventArgs drawGridAreaEventArgs = new DrawGridAreaEventArgs(A_1, A_4, font, A_3, textRenderer.a(), A_2, this);
					drawGridAreaEventArgs.a = jnsac;
					drawGridAreaEventArgs.b = focused;
					drawGridAreaEventArgs.a = flag2;
					this.OnDrawGridArea(drawGridAreaEventArgs);
					if (font != null)
					{
						font.Dispose();
					}
					if (drawGridAreaEventArgs.Handled)
					{
						flag3 = true;
					}
				}
				if (!flag3)
				{
					jnsac.PaintBackground(A_1, A_2, A_3, A_4, flag2, focused);
				}
				Rectangle foregroundRect = jnsac.GetForegroundRect(A_4, A_2, A_3);
				if ((A_2.a == LayoutItemType.Cell || A_2.a == LayoutItemType.CardCell) && A_2.a.GridEXRow != null && A_2.a.GridEXRow.RowType == RowType.NewRecord && A_2.a.GridEXRow != this.b)
				{
					flag3 = true;
				}
				if (!flag3)
				{
					jnsac.PaintForeground(A_1, A_2, A_3, foregroundRect, flag2, focused);
				}
				jnsac.PaintAddornments(A_1, A_2, A_3, A_4);
				jnsac.a = this.a.a().a();
				jnsac.PaintGridlines(A_1, A_2, A_4);
				if (!A_2.a())
				{
					LayoutItemType layoutItemType2 = A_2.a;
					if (layoutItemType2 <= LayoutItemType.GroupTotalCell)
					{
						switch (layoutItemType2)
						{
						case LayoutItemType.Cell:
							break;
						case LayoutItemType.PreviewRow:
							textRenderer.b(true);
							if (A_2.a().a() == CellToolTip.TruncatedText)
							{
								A_2.a(JNSDI.a(A_1, null, A_2.b(), null, foregroundRect, A_3.ImageHorizontalAlignment, A_3.ImageVerticalAlignment, textRenderer, A_3.a(this.Font), this.RightToLeft == RightToLeft.Yes));
								goto IL_4AE;
							}
							goto IL_4AE;
						default:
							switch (layoutItemType2)
							{
							case LayoutItemType.TotalRowCell:
							case LayoutItemType.GroupTotalCell:
								break;
							case LayoutItemType.GroupHeaderRow:
								goto IL_4A1;
							default:
								goto IL_4A1;
							}
							break;
						}
					}
					else if (layoutItemType2 != LayoutItemType.CardCell && layoutItemType2 != LayoutItemType.FilterRowCell)
					{
						goto IL_4A1;
					}
					if (A_2.a.a() == CellToolTip.TruncatedText && (A_2.a.ColumnType == ColumnType.Text || A_2.a.ColumnType == ColumnType.ImageAndText || A_2.a.ColumnType == ColumnType.Link))
					{
						if (A_2.a == LayoutItemType.GroupTotalCell || A_2.a == LayoutItemType.TotalRowCell)
						{
							textRenderer.b(false);
						}
						Image image = A_2.b(null);
						if (image == null && this.ag() != null && A_2.a() >= 0 && A_2.a() < this.ag().Images.Count)
						{
							image = this.ag().Images[A_2.a()];
						}
						A_2.a(JNSDI.a(A_1, A_2.a, A_2.b(), image, foregroundRect, A_3.ImageHorizontalAlignment, A_3.ImageVerticalAlignment, textRenderer, A_3.a(this.Font), this.RightToLeft == RightToLeft.Yes));
						goto IL_4AE;
					}
					goto IL_4AE;
					IL_4A1:
					A_2.a(new Size(0, 0));
				}
				IL_4AE:
				if (flag)
				{
					A_1.Clip = clip;
					region.Dispose();
				}
			}
			if (A_2.a != null)
			{
				for (int i = A_2.a.Length - 1; i >= 0; i--)
				{
					this.a(A_1, A_2.a[i], A_3, A_5);
				}
			}
			return true;
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x00024B5C File Offset: 0x00022D5C
		private new GridEXFormatStyle b(JNSN A_1, bool A_2)
		{
			if (this.a != GroupRowVisualStyle.UseRowStyle && this.a.a().c().b)
			{
				return this.g(A_1.a.Table);
			}
			GridEXRow gridEXRow = this.g(A_1.a());
			GridEXFormatStyle gridEXFormatStyle;
			if (this.a == GroupRowVisualStyle.UseRowStyle)
			{
				gridEXFormatStyle = this.a(gridEXRow.Table, gridEXRow.a());
			}
			else
			{
				GridEXFormatStyle gridEXFormatStyle2 = this.g(A_1.a.Table);
				gridEXFormatStyle = gridEXFormatStyle2.a(A_1.a.a());
			}
			GridEXFormatStyle gridEXFormatStyle4;
			if (gridEXRow != null)
			{
				GridEXFormatStyle gridEXFormatStyle3 = gridEXFormatStyle.a(gridEXRow.RowStyle);
				gridEXFormatStyle4 = gridEXFormatStyle3.a(gridEXRow.a());
			}
			else
			{
				gridEXFormatStyle4 = gridEXFormatStyle;
			}
			GridEXFormatStyle result;
			if (A_2 && A_1.a == LayoutItemType.GroupExpandBox && A_1.a.GridEXRow.Selected)
			{
				result = gridEXFormatStyle4.a(this.z());
			}
			else
			{
				result = gridEXFormatStyle4;
			}
			return result;
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x0600043C RID: 1084 RVA: 0x00024C45 File Offset: 0x00022E45
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public TextBox EditTextBox
		{
			get
			{
				if (this.EditMode == EditMode.EditOn && this.a != null)
				{
					return this.a.t();
				}
				return null;
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x0600043D RID: 1085 RVA: 0x00024C64 File Offset: 0x00022E64
		TextBox ITextBoxOwner.TextBoxControl
		{
			get
			{
				return this.EditTextBox;
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x0600043E RID: 1086 RVA: 0x00024C6C File Offset: 0x00022E6C
		// (set) Token: 0x0600043F RID: 1087 RVA: 0x00024C74 File Offset: 0x00022E74
		bool ITextBoxOwner.UseDefaultMenu
		{
			get
			{
				return this.Z;
			}
			set
			{
				if (this.Z != value)
				{
					this.Z = value;
					if (this.EditTextBox != null)
					{
						if (!this.Z)
						{
							this.EditTextBox.ContextMenu = new ContextMenu();
							return;
						}
						this.EditTextBox.ContextMenu = null;
					}
				}
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x06000440 RID: 1088 RVA: 0x00024CB3 File Offset: 0x00022EB3
		// (set) Token: 0x06000441 RID: 1089 RVA: 0x00024CBB File Offset: 0x00022EBB
		[Description("The style to use when drawing group rows.")]
		[DefaultValue(GroupRowVisualStyle.Standard)]
		public GroupRowVisualStyle GroupRowVisualStyle
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(GroupRowVisualStyle), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					this.OnVisualStyleAreaChanged();
					this.n();
				}
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000442 RID: 1090 RVA: 0x00024CF6 File Offset: 0x00022EF6
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Localizable(true)]
		public GridEXBuiltInTextList BuiltInTexts
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000443 RID: 1091 RVA: 0x00024CFE File Offset: 0x00022EFE
		// (set) Token: 0x06000444 RID: 1092 RVA: 0x00024D0B File Offset: 0x00022F0B
		[Localizable(true)]
		[Browsable(false)]
		public string BuiltInTextsData
		{
			get
			{
				return this.BuiltInTexts.b();
			}
			set
			{
				this.BuiltInTexts.a(value);
			}
		}

		// Token: 0x06000445 RID: 1093 RVA: 0x00024D19 File Offset: 0x00022F19
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBuiltInTextsData()
		{
			return this.a == null && this.BuiltInTexts.a();
		}

		// Token: 0x06000446 RID: 1094 RVA: 0x00024D30 File Offset: 0x00022F30
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetBuiltInTextsData()
		{
			this.BuiltInTexts.Reset();
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000447 RID: 1095 RVA: 0x00024D3D File Offset: 0x00022F3D
		// (set) Token: 0x06000448 RID: 1096 RVA: 0x00024D4A File Offset: 0x00022F4A
		[Description("Determines whether the FilterCondition of a table is evaludated only when it is set or dinamically (every time a row is updated)")]
		[DefaultValue(false)]
		public bool DynamicFiltering
		{
			get
			{
				return this.a.DynamicFiltering;
			}
			set
			{
				this.a.DynamicFiltering = value;
			}
		}

		// Token: 0x06000449 RID: 1097 RVA: 0x00024D58 File Offset: 0x00022F58
		private new GridEXRow a(object A_1)
		{
			JanusDataRow[] rowsOfDataRow = this.a.GetRowsOfDataRow(A_1);
			if (rowsOfDataRow != null)
			{
				JanusDataRow janusDataRow = null;
				foreach (JanusDataRow janusDataRow2 in rowsOfDataRow)
				{
					if (janusDataRow2.IsRowVisible())
					{
						if (janusDataRow == null)
						{
							janusDataRow = janusDataRow2;
						}
						else if (janusDataRow.RowManagerPosition > janusDataRow2.RowManagerPosition)
						{
							janusDataRow = janusDataRow2;
						}
					}
				}
				if (janusDataRow != null)
				{
					return this.g(janusDataRow);
				}
			}
			return null;
		}

		// Token: 0x0600044A RID: 1098 RVA: 0x00024DBC File Offset: 0x00022FBC
		internal void bx()
		{
			this.aa = (this.Row == -3);
			this.a = null;
			this.a = null;
			this.y = 0;
			if (this.b != null)
			{
				if (this.b.RowType == RowType.NewRecord)
				{
					this.y = -1;
					return;
				}
				if (this.b.RowType == RowType.Record)
				{
					this.a = this.b.DataRow;
					return;
				}
				if (this.b.RowType == RowType.FilterRow)
				{
					this.y = -2;
					return;
				}
				if (this.b != null)
				{
					this.a = this.b.a();
				}
			}
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x00024E5C File Offset: 0x0002305C
		internal void by()
		{
			this.a.c();
			if (this.aa)
			{
				this.Row = -3;
				return;
			}
			this.b = null;
			if (this.a != null)
			{
				if (this.a.DataSourceManager == this.a && this.a.IsRowVisible())
				{
					GridEXRow gridEXRow = this.g(this.a);
					if (gridEXRow != null)
					{
						gridEXRow.a().EnsureVisible();
					}
					if (gridEXRow.a().IsRowVisible())
					{
						this.MoveTo(gridEXRow);
						return;
					}
					if (this.RowCount > 0)
					{
						this.Row = 0;
					}
					return;
				}
			}
			else if (this.a != null)
			{
				GridEXRow row = this.GetRow(this.a);
				if (row != null && row.a().IsRowVisible())
				{
					List<JanusRow> list = new List<JanusRow>();
					foreach (object obj in ((IEnumerable)this.SelectedItems))
					{
						GridEXSelectedItem gridEXSelectedItem = (GridEXSelectedItem)obj;
						if (gridEXSelectedItem.a != row.a() && gridEXSelectedItem.a.RowManagerPosition >= 0 && gridEXSelectedItem.a.DataSourceManager == this.aQ())
						{
							list.Add(gridEXSelectedItem.a);
						}
					}
					this.ab = true;
					this.u = true;
					this.b = null;
					this.a.Clear();
					this.u = false;
					this.v = false;
					this.a(row.Position, this.a, false);
					this.ax();
					if (this.SelectionMode != SelectionMode.SingleSelection)
					{
						foreach (JanusRow janusRow in list)
						{
							if (janusRow.Visible && janusRow.RowManagerPosition >= 0)
							{
								this.SelectedItems.Add(janusRow.RowManagerPosition);
							}
						}
					}
					this.ab = false;
					this.v = true;
					this.OnSelectionChanged(EventArgs.Empty);
					return;
				}
				if (this.RowCount > 0)
				{
					this.Row = 0;
					return;
				}
			}
			if (this.y == 0 && this.a != null)
			{
				GridEXRow gridEXRow2 = this.a(this.a);
				if (gridEXRow2 != null)
				{
					this.MoveTo(gridEXRow2);
					this.EnsureVisible();
					return;
				}
			}
			if (this.y == -1)
			{
				if (this.RootTable != null && this.RootTable.i())
				{
					int num = -1;
					if (this.RootTable.a() == NewRowPosition.TopRow)
					{
						num = -1;
					}
					else
					{
						if (this.a.a() != null)
						{
							num = this.a.a().RowManagerPosition;
						}
						if (num == -1)
						{
							return;
						}
					}
					bool flag = this.B;
					this.B = false;
					if (this.v(num))
					{
						this.ax();
					}
					this.B = flag;
				}
			}
			else
			{
				this.m(this.y);
			}
			this.n();
			this.EnsureVisible();
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x0002515C File Offset: 0x0002335C
		internal void bz()
		{
		}

		// Token: 0x0600044D RID: 1101 RVA: 0x0002515E File Offset: 0x0002335E
		internal void bA()
		{
			this.aO();
		}

		// Token: 0x0600044E RID: 1102 RVA: 0x00025166 File Offset: 0x00023366
		void JNSBY.AddListener(JNSQ listener)
		{
			if (listener == null)
			{
				throw new ArgumentNullException();
			}
			if (this.a == null)
			{
				this.a = new List<JNSQ>();
			}
			this.a.Add(listener);
		}

		// Token: 0x0600044F RID: 1103 RVA: 0x00025190 File Offset: 0x00023390
		void JNSBY.RemoveListener(JNSQ listener)
		{
			if (this.a != null)
			{
				this.a.Remove(listener);
			}
		}

		// Token: 0x06000450 RID: 1104 RVA: 0x000251A7 File Offset: 0x000233A7
		void JNSBY.StartDrag(JNSN item, int offsetX, int offsetY)
		{
			this.a(item, offsetX, offsetY);
		}

		// Token: 0x06000451 RID: 1105 RVA: 0x000251B2 File Offset: 0x000233B2
		public void SuspendBinding()
		{
			this.a.RowManager.SuspendIndex();
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x000251C4 File Offset: 0x000233C4
		public void ResumeBinding()
		{
			this.a.RowManager.ResumeIndex();
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000453 RID: 1107 RVA: 0x000251D6 File Offset: 0x000233D6
		// (set) Token: 0x06000454 RID: 1108 RVA: 0x000251E0 File Offset: 0x000233E0
		[Description("Determines the position of the total row in GridEX control")]
		[DefaultValue(TotalRowPosition.BottomScrollable)]
		public TotalRowPosition TotalRowPosition
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(TotalRowPosition), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					if (this.a != null)
					{
						this.aP().Refresh();
					}
					this.n();
				}
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000455 RID: 1109 RVA: 0x00025233 File Offset: 0x00023433
		// (set) Token: 0x06000456 RID: 1110 RVA: 0x0002523B File Offset: 0x0002343B
		[DefaultValue(RowHeaderContent.RowHeaderText)]
		[Description("Determines what is rendered in row headers.")]
		public RowHeaderContent RowHeaderContent
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(RowHeaderContent), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value == RowHeaderContent.Default)
				{
					value = RowHeaderContent.RowHeaderText;
				}
				if (this.a != value)
				{
					this.a = value;
					this.n();
				}
			}
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x00025278 File Offset: 0x00023478
		private GridEXFormatStyle j(GridEXRow A_1)
		{
			GridEXFormatStyle gridEXFormatStyle = null;
			switch (A_1.RowType)
			{
			case RowType.Record:
				gridEXFormatStyle = this.a(A_1.Table, A_1.a());
				break;
			case RowType.NewRecord:
				if (A_1.Table.a() == NewRowPosition.TopRow)
				{
					gridEXFormatStyle = this.i(A_1.Table);
				}
				else
				{
					gridEXFormatStyle = this.a(A_1.Table, A_1.a());
					gridEXFormatStyle = gridEXFormatStyle.a(this.n);
					if (A_1.Table != null && A_1.Table.NewRowFormatStyle != null)
					{
						gridEXFormatStyle = gridEXFormatStyle.a(A_1.Table.NewRowFormatStyle);
					}
				}
				break;
			case RowType.GroupHeader:
				gridEXFormatStyle = this.g(A_1.Table);
				if (A_1.Group != null && A_1.Group.Column != null)
				{
					gridEXFormatStyle = gridEXFormatStyle.a(A_1.Group.Column.GroupRowStyle);
				}
				break;
			case RowType.GroupFooter:
				gridEXFormatStyle = this.h(A_1.Table);
				if (A_1.Group != null && A_1.Group.Column != null)
				{
					gridEXFormatStyle = gridEXFormatStyle.a(A_1.Group.Column.GroupRowStyle);
				}
				break;
			case RowType.TotalRow:
				gridEXFormatStyle = this.f(A_1.Table);
				break;
			case RowType.FilterRow:
				gridEXFormatStyle = this.a(A_1.Table);
				break;
			}
			gridEXFormatStyle = gridEXFormatStyle.a(A_1.RowStyle);
			return gridEXFormatStyle.a(A_1.a());
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x000253EC File Offset: 0x000235EC
		private new static void a(GridEXFormatStyle A_0, Font A_1)
		{
			A_0.Font = null;
			if (A_1.Bold)
			{
				A_0.FontBold = TriState.True;
			}
			else
			{
				A_0.FontBold = TriState.False;
			}
			if (A_1.Italic)
			{
				A_0.FontItalic = TriState.True;
			}
			else
			{
				A_0.FontItalic = TriState.False;
			}
			A_0.FontName = A_1.Name;
			A_0.FontSize = A_1.Size;
			if (A_1.Strikeout)
			{
				A_0.FontStrikeout = TriState.True;
			}
			else
			{
				A_0.FontStrikeout = TriState.False;
			}
			if (A_1.Underline)
			{
				A_0.FontUnderline = TriState.True;
				return;
			}
			A_0.FontUnderline = TriState.False;
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x00025478 File Offset: 0x00023678
		public GridEXFormatStyle GetRowFormatStyle(GridEXRow row)
		{
			GridEXFormatStyle gridEXFormatStyle = this.j(row);
			GridEX.a(gridEXFormatStyle, gridEXFormatStyle.a(this.Font));
			gridEXFormatStyle.a(true);
			return gridEXFormatStyle;
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x000254A8 File Offset: 0x000236A8
		public GridEXFormatStyle GetCellFormatStyle(GridEXCell cell)
		{
			GridEXFormatStyle gridEXFormatStyle = this.j(cell.Row);
			if (cell.Row.RowType != RowType.GroupFooter)
			{
				gridEXFormatStyle = gridEXFormatStyle.a(cell.Column.CellStyle);
			}
			if (cell.Row.RowType == RowType.Record)
			{
				gridEXFormatStyle = gridEXFormatStyle.a(cell.a());
			}
			GridEX.a(gridEXFormatStyle, gridEXFormatStyle.a(this.Font));
			gridEXFormatStyle.a(true);
			return gridEXFormatStyle;
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x0600045B RID: 1115 RVA: 0x00025516 File Offset: 0x00023716
		// (set) Token: 0x0600045C RID: 1116 RVA: 0x00025519 File Offset: 0x00023719
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public override bool AutoSize
		{
			get
			{
				return false;
			}
			set
			{
				throw new Exception(global::a.a("ᒽᓑᓎᒉᓖᓎᓝᓑᓘᓍᒉᓘᓛᒉᓘᓙᓎᓛᓊᓝᓒᓘᓗᒉᓒᓜᒉᓗᓘᓝᒉᓒᓖᓙᓕᓎᓖᓎᓗᓝᓎᓍᒗ"));
			}
		}

		// Token: 0x14000048 RID: 72
		// (add) Token: 0x0600045D RID: 1117 RVA: 0x0002552A File Offset: 0x0002372A
		// (remove) Token: 0x0600045E RID: 1118 RVA: 0x0002552C File Offset: 0x0002372C
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler AutoSizeChanged
		{
			add
			{
			}
			remove
			{
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x0600045F RID: 1119 RVA: 0x0002552E File Offset: 0x0002372E
		[Browsable(false)]
		public GridEXRow CurrentRow
		{
			get
			{
				return this.GetRow();
			}
		}

		// Token: 0x06000460 RID: 1120 RVA: 0x00025536 File Offset: 0x00023736
		bool IJanusContainer.PreProcessDialogKey(Keys keyData)
		{
			return this.a(keyData);
		}

		// Token: 0x06000461 RID: 1121 RVA: 0x00025540 File Offset: 0x00023740
		private new bool a(Keys A_1)
		{
			KeyEventArgs keyEventArgs = new KeyEventArgs(A_1);
			if ((A_1 & Keys.Shift) != Keys.None)
			{
				if (A_1 == (Keys.LButton | Keys.MButton | Keys.Space | Keys.Shift))
				{
					base.OnKeyDown(keyEventArgs);
					if (!keyEventArgs.Handled && this.b != null && JNSEE.a(this.b.a()) && this.b.Expanded)
					{
						this.e(this.b.a());
					}
					return true;
				}
				if (A_1 == (Keys.LButton | Keys.RButton | Keys.MButton | Keys.Space | Keys.Shift))
				{
					base.OnKeyDown(keyEventArgs);
					if (!keyEventArgs.Handled && this.b != null && JNSEE.a(this.b.a()) && !this.b.Expanded)
					{
						this.e(this.b.a());
					}
					return true;
				}
				if (A_1 == (Keys.LButton | Keys.Back | Keys.Shift) && this.a == TabKeyBehavior.ColumnNavigation)
				{
					base.OnKeyDown(keyEventArgs);
					if (!keyEventArgs.Handled)
					{
						this.ar();
					}
					return true;
				}
				if (this.a == SelectionMode.MultipleSelection)
				{
					if (A_1 == (Keys.Back | Keys.Space | Keys.Shift))
					{
						base.OnKeyDown(keyEventArgs);
						if (!keyEventArgs.Handled)
						{
							this.e(false);
							this.a(this.Row, this.k, false);
							base.Update();
						}
						return true;
					}
					if (A_1 == (Keys.RButton | Keys.MButton | Keys.Space | Keys.Shift))
					{
						base.OnKeyDown(keyEventArgs);
						if (!keyEventArgs.Handled)
						{
							this.f(false);
							this.a(this.Row, this.k, false);
							base.Update();
						}
						return true;
					}
				}
				else if (this.a == SelectionMode.MultipleSelectionSameTable)
				{
					if (A_1 == (Keys.Back | Keys.Space | Keys.Shift))
					{
						base.OnKeyDown(keyEventArgs);
						if (!keyEventArgs.Handled)
						{
							JanusRow janusRow = this.a(this.Row, this.CurrentTable);
							if (janusRow != null && this.v(janusRow.RowManagerPosition))
							{
								this.a(this.Row, this.k, true);
								base.Update();
							}
						}
						return true;
					}
					if (A_1 == (Keys.RButton | Keys.MButton | Keys.Space | Keys.Shift))
					{
						base.OnKeyDown(keyEventArgs);
						if (!keyEventArgs.Handled)
						{
							JanusRow janusRow2 = this.b(this.Row, this.CurrentTable);
							if (janusRow2 != null && this.v(janusRow2.RowManagerPosition))
							{
								this.a(this.Row, this.k, true);
								base.Update();
							}
						}
						return true;
					}
				}
				else if (A_1 == (Keys.Back | Keys.Space | Keys.Shift) || A_1 == (Keys.RButton | Keys.MButton | Keys.Space | Keys.Shift))
				{
					base.OnKeyDown(keyEventArgs);
					return true;
				}
			}
			else if ((A_1 & Keys.Control) != Keys.None)
			{
				if (A_1 == (Keys.MButton | Keys.Space | Keys.Control))
				{
					base.OnKeyDown(keyEventArgs);
					if (!keyEventArgs.Handled)
					{
						this.MoveFirst();
					}
					return true;
				}
				if (A_1 == (Keys.LButton | Keys.RButton | Keys.Space | Keys.Control))
				{
					base.OnKeyDown(keyEventArgs);
					if (!keyEventArgs.Handled)
					{
						this.MoveLast();
					}
					return true;
				}
				if (A_1 == (Keys.LButton | Keys.Back | Keys.Control))
				{
					base.OnKeyDown(keyEventArgs);
					if (!keyEventArgs.Handled && base.TopLevelControl != null)
					{
						base.TopLevelControl.SelectNextControl(this, true, true, true, true);
					}
					return true;
				}
				if (A_1 == (Keys.Space | Keys.Control) && this.a != SelectionMode.SingleSelection && this.b != null)
				{
					base.OnKeyDown(keyEventArgs);
					if (!keyEventArgs.Handled)
					{
						if (this.b.Selected)
						{
							this.u(this.Row);
						}
						else
						{
							this.t(this.Row);
						}
					}
					return true;
				}
				if (this.a == SelectionMode.MultipleSelection)
				{
					if (A_1 == (Keys.Back | Keys.Space | Keys.Control))
					{
						base.OnKeyDown(keyEventArgs);
						if (!keyEventArgs.Handled)
						{
							this.e(false);
							this.k = this.Row;
							base.Update();
						}
						return true;
					}
					if (A_1 == (Keys.RButton | Keys.MButton | Keys.Space | Keys.Control))
					{
						base.OnKeyDown(keyEventArgs);
						if (!keyEventArgs.Handled)
						{
							this.f(false);
							this.k = this.Row;
							base.Update();
						}
						return true;
					}
				}
				else if (this.SelectionMode == SelectionMode.MultipleSelectionSameTable)
				{
					if (A_1 == (Keys.Back | Keys.Space | Keys.Control))
					{
						base.OnKeyDown(keyEventArgs);
						if (!keyEventArgs.Handled)
						{
							JanusRow janusRow3 = this.a(this.Row, this.CurrentTable);
							if (janusRow3 != null && this.v(janusRow3.RowManagerPosition))
							{
								base.Update();
							}
						}
						return true;
					}
					if (A_1 == (Keys.RButton | Keys.MButton | Keys.Space | Keys.Control))
					{
						base.OnKeyDown(keyEventArgs);
						if (!keyEventArgs.Handled)
						{
							JanusRow janusRow4 = this.b(this.Row, this.CurrentTable);
							if (janusRow4 != null && this.v(janusRow4.RowManagerPosition))
							{
								base.Update();
							}
						}
						return true;
					}
				}
			}
			else if (A_1 <= Keys.Return)
			{
				if (A_1 != Keys.Tab)
				{
					if (A_1 == Keys.Return)
					{
						if (this.Row == -1)
						{
							switch (this.NewRowEnterKeyBehavior)
							{
							case NewRowEnterKeyBehavior.AddRowAndStayInCurrentCell:
							case NewRowEnterKeyBehavior.AddRowAndMoveToFirstCellInNewRow:
							case NewRowEnterKeyBehavior.AddRowAndMoveToAddedRow:
								base.OnKeyDown(keyEventArgs);
								if (!keyEventArgs.Handled)
								{
									this.aE();
								}
								return true;
							}
						}
						if (this.a == EnterKeyBehavior.NextRow)
						{
							base.OnKeyDown(keyEventArgs);
							if (!keyEventArgs.Handled)
							{
								this.aE();
							}
							return true;
						}
						if (this.a == EnterKeyBehavior.NextCell)
						{
							base.OnKeyDown(keyEventArgs);
							if (!keyEventArgs.Handled)
							{
								if (this.Row == -1)
								{
									if (this.CurrentColumn != null && this.CurrentColumn == this.d(this.b))
									{
										if (this.UpdateData())
										{
											this.Col = 0;
										}
									}
									else
									{
										this.ao();
									}
								}
								else
								{
									this.ao();
								}
							}
							return true;
						}
					}
				}
				else
				{
					if (this.a == TabKeyBehavior.ColumnNavigation)
					{
						base.OnKeyDown(keyEventArgs);
						if (!keyEventArgs.Handled)
						{
							this.ao();
						}
						return true;
					}
					this.i(true);
					if (base.TopLevelControl != null)
					{
						base.TopLevelControl.SelectNextControl(this, true, true, true, true);
						return true;
					}
				}
			}
			else if (A_1 != Keys.Escape)
			{
				switch (A_1)
				{
				case Keys.End:
				case Keys.Home:
				case Keys.Left:
				case Keys.Up:
				case Keys.Right:
				case Keys.Down:
					this.OnKeyDown(keyEventArgs);
					return true;
				}
			}
			else
			{
				if (this.m)
				{
					this.c(true);
					return true;
				}
				if (this.l)
				{
					this.d(true);
					return true;
				}
				if (this.n)
				{
					this.b(true);
					return true;
				}
				if (this.S && (this.DataChanged || (!this.AutoEdit && this.EditMode == EditMode.EditOn)))
				{
					base.OnKeyDown(keyEventArgs);
					if (!keyEventArgs.Handled)
					{
						this.aF();
					}
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x00025B1B File Offset: 0x00023D1B
		internal new void a(JanusRow A_1, RowChangeType A_2)
		{
			this.OnDataSourceManagerRowChange(A_1, A_2);
			if (!this.c && (A_2 == RowChangeType.ChildRowReset || A_2 == RowChangeType.Add) && this.b == null)
			{
				this.g();
			}
		}

		// Token: 0x06000463 RID: 1123 RVA: 0x00025B43 File Offset: 0x00023D43
		protected virtual void OnDataSourceManagerRowChange(JanusRow row, RowChangeType change)
		{
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000464 RID: 1124 RVA: 0x00025B45 File Offset: 0x00023D45
		// (set) Token: 0x06000465 RID: 1125 RVA: 0x00025B4D File Offset: 0x00023D4D
		[Description("Determines whether row and cell settings should be preserved when a row is scrolled out of view.")]
		[DefaultValue(false)]
		public bool KeepRowSettings
		{
			get
			{
				return this.ac;
			}
			set
			{
				if (this.ac != value)
				{
					if (this.ac)
					{
						this.bB();
					}
					this.ac = value;
					if (!this.ac)
					{
						this.Refresh();
					}
				}
			}
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x00025B7B File Offset: 0x00023D7B
		private void bB()
		{
			this.a.b();
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000467 RID: 1127 RVA: 0x00025B88 File Offset: 0x00023D88
		// (set) Token: 0x06000468 RID: 1128 RVA: 0x00025B9C File Offset: 0x00023D9C
		[DefaultValue(BoundMode.Bound)]
		[Description("Determines whether the control acts as a bound or unbound control.")]
		public BoundMode BoundMode
		{
			get
			{
				return JNSDA.a(this.a.BoundMode);
			}
			set
			{
				if (!Enum.IsDefined(typeof(BoundMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.BoundMode != value)
				{
					this.a.BoundMode = JNSDA.a(value);
					if (this.BoundMode == BoundMode.Unbound)
					{
						this.b = null;
						this.a = global::a.a("");
					}
					this.a(this.b, this.a, true);
				}
			}
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x00025C14 File Offset: 0x00023E14
		public void ClearItems()
		{
			if (this.BoundMode == BoundMode.Bound)
			{
				throw new InvalidOperationException(global::a.a("ᒬᓕᓎᓊᓛᒲᓝᓎᓖᓜᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓞᓜᓎᓍᒉᓠᓑᓎᓗᒉᒫᓘᓞᓗᓍᒶᓘᓍᓎᒉᓒᓜᒉᒫᓘᓞᓗᓍᒗᒉᒬᓕᓎᓊᓛᒉᓝᓑᓎᒉᓒᓝᓎᓖᓜᒉᓍᓒᓛᓎᓌᓝᓕᓢᒉᓒᓗᒉᓝᓑᓎᒉᓍᓊᓝᓊᓜᓘᓞᓛᓌᓎᒉᓘᓛᒉᓌᓑᓊᓗᓐᓎᒉᒫᓘᓞᓗᓍᒶᓘᓍᓎᒉᓝᓘᒉᒾᓗᓋᓘᓞᓗᓍᒗ"));
			}
			this.CancelCurrentEdit();
			CurrencyManager currencyManager = this.e();
			if (currencyManager != null)
			{
				currencyManager.SuspendBinding();
			}
			this.a.ClearItems();
			if (currencyManager != null)
			{
				currencyManager.ResumeBinding();
			}
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x00025C64 File Offset: 0x00023E64
		public GridEXRow AddItem(params object[] rowValues)
		{
			if (this.BoundMode == BoundMode.Bound)
			{
				throw new InvalidOperationException(global::a.a("ᒲᓝᓎᓖᓜᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓊᓍᓍᓎᓍᒉᓒᓗᒉᓊᒉᓐᓛᓒᓍᒉᓠᓑᓎᓗᒉᒫᓘᓞᓗᓍᒶᓘᓍᓎᒉᓒᓜᒉᒫᓘᓞᓗᓍᒗᒉᒪᓍᓍᒉᓝᓑᓎᒉᓒᓝᓎᓖᓜᒉᓍᓒᓛᓎᓌᓝᓕᓢᒉᓒᓗᒉᓝᓑᓎᒉᓍᓊᓝᓊᓜᓘᓞᓛᓌᓎᒉᓘᓛᒉᓌᓑᓊᓗᓐᓎᒉᒫᓘᓞᓗᓍᒶᓘᓍᓎᒉᓝᓘᒉᒾᓗᓋᓘᓞᓗᓍᒗ"));
			}
			JanusDataRow a_ = this.a.AddItem();
			GridEXRow gridEXRow = this.g(a_);
			if (rowValues != null)
			{
				gridEXRow.BeginEdit();
				for (int i = 0; i < rowValues.Length; i++)
				{
					GridEXColumn gridEXColumn = this.RootTable.Columns[i];
					gridEXRow.Cells[i].Value = rowValues[i];
				}
				gridEXRow.EndEdit();
			}
			return gridEXRow;
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x00025CE1 File Offset: 0x00023EE1
		public GridEXRow AddItem()
		{
			if (this.BoundMode == BoundMode.Bound)
			{
				throw new InvalidOperationException(global::a.a("ᒲᓝᓎᓖᓜᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓊᓍᓍᓎᓍᒉᓒᓗᒉᓊᒉᓐᓛᓒᓍᒉᓠᓑᓎᓗᒉᒫᓘᓞᓗᓍᒶᓘᓍᓎᒉᓒᓜᒉᒫᓘᓞᓗᓍᒗᒉᒪᓍᓍᒉᓝᓑᓎᒉᓒᓝᓎᓖᓜᒉᓍᓒᓛᓎᓌᓝᓕᓢᒉᓒᓗᒉᓝᓑᓎᒉᓍᓊᓝᓊᓜᓘᓞᓛᓌᓎᒉᓘᓛᒉᓌᓑᓊᓗᓐᓎᒉᒫᓘᓞᓗᓍᒶᓘᓍᓎᒉᓝᓘᒉᒾᓗᓋᓘᓞᓗᓍᒗ"));
			}
			return this.g(this.a.AddItem());
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x00025D0C File Offset: 0x00023F0C
		public GridEXRow AddItem(int index)
		{
			if (this.BoundMode == BoundMode.Bound)
			{
				throw new InvalidOperationException(global::a.a("ᒲᓝᓎᓖᓜᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓊᓍᓍᓎᓍᒉᓒᓗᒉᓊᒉᓐᓛᓒᓍᒉᓠᓑᓎᓗᒉᒫᓘᓞᓗᓍᒶᓘᓍᓎᒉᓒᓜᒉᒫᓘᓞᓗᓍᒗᒉᒪᓍᓍᒉᓝᓑᓎᒉᓒᓝᓎᓖᓜᒉᓍᓒᓛᓎᓌᓝᓕᓢᒉᓒᓗᒉᓝᓑᓎᒉᓍᓊᓝᓊᓜᓘᓞᓛᓌᓎᒉᓘᓛᒉᓌᓑᓊᓗᓐᓎᒉᒫᓘᓞᓗᓍᒶᓘᓍᓎᒉᓝᓘᒉᒾᓗᓋᓘᓞᓗᓍᒗ"));
			}
			return this.g(this.a.AddItem(index));
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x00025D38 File Offset: 0x00023F38
		public GridEXRow AddItem(GridEXRow parent)
		{
			return this.AddItem(parent, null);
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x00025D44 File Offset: 0x00023F44
		public GridEXRow AddItem(GridEXRow parent, GridEXTable table)
		{
			if (this.BoundMode == BoundMode.Bound)
			{
				throw new InvalidOperationException(global::a.a("ᒲᓝᓎᓖᓜᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓊᓍᓍᓎᓍᒉᓒᓗᒉᓊᒉᓐᓛᓒᓍᒉᓠᓑᓎᓗᒉᒫᓘᓞᓗᓍᒶᓘᓍᓎᒉᓒᓜᒉᒫᓘᓞᓗᓍᒗᒉᒪᓍᓍᒉᓝᓑᓎᒉᓒᓝᓎᓖᓜᒉᓍᓒᓛᓎᓌᓝᓕᓢᒉᓒᓗᒉᓝᓑᓎᒉᓍᓊᓝᓊᓜᓘᓞᓛᓌᓎᒉᓘᓛᒉᓌᓑᓊᓗᓐᓎᒉᒫᓘᓞᓗᓍᒶᓘᓍᓎᒉᓝᓘᒉᒾᓗᓋᓘᓞᓗᓍᒗ"));
			}
			if (parent == null)
			{
				if (table == null || table == this.RootTable)
				{
					return this.AddItem();
				}
				throw new ArgumentNullException(global::a.a("ᓝᓊᓋᓕᓎᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓗᓞᓕᓕᒗ"));
			}
			else
			{
				if (parent.GridEX != this)
				{
					throw new InvalidOperationException(global::a.a("ᒹᓊᓛᓎᓗᓝᒉᓛᓘᓠᒉᓍᓘᓎᓜᒉᓗᓘᓝᒉᓋᓎᓕᓘᓗᓐᒉᓝᓘᒉᓝᓑᓎᒉᓐᓛᓒᓍᒗ"));
				}
				if (parent.RowType != RowType.Record)
				{
					throw new InvalidOperationException(global::a.a("ᒻᓘᓠᓜᒉᓌᓊᓗᒉᓘᓗᓕᓢᒉᓋᓎᒉᓊᓍᓍᓎᓍᒉᓝᓘᒉᓊᒉᒰᓛᓒᓍᒮᓁᒻᓘᓠᒉᓠᓒᓝᓑᒉᒻᓘᓠᒽᓢᓙᓎᒉᒦᒉᒻᓘᓠᒽᓢᓙᓎᒗᒻᓎᓌᓘᓛᓍ"));
				}
				if (table == null)
				{
					if (parent.Table.t())
					{
						table = parent.Table;
					}
					else
					{
						if (parent.Table.ChildTables.Count == 0)
						{
							throw new InvalidOperationException(global::a.a("ᒬᓊᓗᒉᓗᓘᓝᒉᓊᓍᓍᒉᓌᓑᓒᓕᓍᒉᓛᓘᓠᓜᒉᓠᓑᓎᓗᒉᓝᓊᓋᓕᓎᒉᓑᓊᓜᒉᓗᓘᒉᓌᓑᓒᓕᓍᓝᓊᓋᓕᓎᓜᒉᓍᓎᓏᓒᓗᓎᓍᒗ"));
						}
						table = parent.Table.ChildTables[0];
					}
				}
				JanusTableRow janusTableRow = null;
				foreach (object obj in ((IEnumerable)parent.a().Rows))
				{
					JanusTableRow janusTableRow2 = (JanusTableRow)obj;
					if (janusTableRow2.Table == table)
					{
						janusTableRow = janusTableRow2;
						break;
					}
				}
				if (janusTableRow == null)
				{
					throw new InvalidEnumArgumentException(global::a.a("ᓝᓊᓋᓕᓎᒉᓒᓜᒉᓗᓘᓝᒉᓊᒉᓌᓑᓒᓕᓍᒉᓘᓏᒉᓝᓑᓎᒉᓝᓊᓋᓕᓎᒉᓒᓗᒉᓙᓊᓛᓎᓗᓝᒉᓛᓘᓠᒗ"));
				}
				JanusDataRow a_ = this.a.AddItem((JanusDataRow)parent.a(), table);
				return this.g(a_);
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x0600046F RID: 1135 RVA: 0x00025EA0 File Offset: 0x000240A0
		IJanusTable ISupportFilterEditor.RootTable
		{
			get
			{
				return this.RootTable;
			}
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x00025EA8 File Offset: 0x000240A8
		IJanusCondition ISupportFilterEditor.CreateCondition()
		{
			return new GridEXFilterCondition();
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000471 RID: 1137 RVA: 0x00025EAF File Offset: 0x000240AF
		// (set) Token: 0x06000472 RID: 1138 RVA: 0x00025EC1 File Offset: 0x000240C1
		[Description("Determines how rows are checked in a hierarchical grid.")]
		[DefaultValue(RowCheckStateBehavior.CheckIndividualRows)]
		public RowCheckStateBehavior RowCheckStateBehavior
		{
			get
			{
				return JNSDA.a(this.aQ().CheckedBehavior);
			}
			set
			{
				if (value != this.RowCheckStateBehavior)
				{
					this.aQ().CheckedBehavior = JNSDA.a(value);
					this.n();
				}
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000473 RID: 1139 RVA: 0x00025EE3 File Offset: 0x000240E3
		// (set) Token: 0x06000474 RID: 1140 RVA: 0x00025EEB File Offset: 0x000240EB
		[DefaultValue(false)]
		[Description("Determines whether chec box selectors are shown in group rows.")]
		public bool UseGroupRowSelector
		{
			get
			{
				return this.ad;
			}
			set
			{
				if (this.ad != value)
				{
					this.ad = value;
					this.n();
				}
			}
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x00025F03 File Offset: 0x00024103
		protected override void OnUseCompatibleTextRenderingChanged()
		{
			base.OnUseCompatibleTextRenderingChanged();
			this.n();
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000476 RID: 1142 RVA: 0x00025F11 File Offset: 0x00024111
		// (set) Token: 0x06000477 RID: 1143 RVA: 0x00025F19 File Offset: 0x00024119
		[Description("Determines whether a row should be selected when the user clicks in its expand box.")]
		[DefaultValue(true)]
		public bool SelectOnExpand
		{
			get
			{
				return this.ae;
			}
			set
			{
				this.ae = value;
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000478 RID: 1144 RVA: 0x00025F22 File Offset: 0x00024122
		// (set) Token: 0x06000479 RID: 1145 RVA: 0x00025F2A File Offset: 0x0002412A
		[Description("Determines how the size of column is calculated when its AutoSize method is used.")]
		[DefaultValue(ColumnAutoSizeMode.AllCellsAndHeader)]
		public ColumnAutoSizeMode ColumnAutoSizeMode
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(ColumnAutoSizeMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value == ColumnAutoSizeMode.Default)
				{
					value = ColumnAutoSizeMode.AllCellsAndHeader;
				}
				if (this.a != value)
				{
					this.a = value;
				}
			}
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x00025F60 File Offset: 0x00024160
		private JanusApplicationSettings bC()
		{
			if (this.a == null)
			{
				this.a = new JanusApplicationSettings(this, this.SettingsKey);
			}
			else if (this.a.SettingsKey != this.SettingsKey)
			{
				this.a = new JanusApplicationSettings(this, this.SettingsKey);
			}
			return this.a;
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x00025FBC File Offset: 0x000241BC
		public void LoadComponentSettings()
		{
			if (base.DesignMode)
			{
				return;
			}
			if (this.a)
			{
				MemoryStream memoryStream = new MemoryStream();
				this.SaveLayoutFile(memoryStream);
				memoryStream.Flush();
				memoryStream.Position = 0L;
				this.bC().DefaultLayoutSettings = memoryStream.ToArray();
				memoryStream.Close();
				memoryStream.Dispose();
			}
			byte[] layoutSettings = this.bC().LayoutSettings;
			if (layoutSettings != null && layoutSettings.Length > 0)
			{
				MemoryStream memoryStream2 = new MemoryStream(layoutSettings);
				this.LoadLayoutFile(memoryStream2);
				memoryStream2.Close();
				memoryStream2.Dispose();
			}
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x00026045 File Offset: 0x00024245
		public void ResetComponentSettings()
		{
			if (base.DesignMode)
			{
				return;
			}
			this.bC().Reset();
			this.LoadComponentSettings();
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x00026064 File Offset: 0x00024264
		public void SaveComponentSettings()
		{
			MemoryStream memoryStream = new MemoryStream();
			this.SaveLayoutFile(memoryStream);
			memoryStream.Flush();
			memoryStream.Position = 0L;
			this.bC().LayoutSettings = memoryStream.ToArray();
			this.bC().Save();
			memoryStream.Close();
			memoryStream.Dispose();
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x0600047E RID: 1150 RVA: 0x000260B6 File Offset: 0x000242B6
		// (set) Token: 0x0600047F RID: 1151 RVA: 0x000260BE File Offset: 0x000242BE
		[DefaultValue(false)]
		[Description("Indicates whether the control should automatically persist its application settings properties.")]
		public bool SaveSettings
		{
			get
			{
				return this.af;
			}
			set
			{
				this.af = value;
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000480 RID: 1152 RVA: 0x000260C7 File Offset: 0x000242C7
		// (set) Token: 0x06000481 RID: 1153 RVA: 0x000260F1 File Offset: 0x000242F1
		[Description("Gets or sets the value of the application settings key for the current instance of the control.")]
		public string SettingsKey
		{
			get
			{
				if (string.IsNullOrEmpty(this.f) && base.Name.Length > 0)
				{
					return base.Name;
				}
				return this.f;
			}
			set
			{
				this.f = value;
			}
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x000260FC File Offset: 0x000242FC
		private void bD()
		{
			this.DoubleBuffered = false;
			if (!base.IsHandleCreated)
			{
				return;
			}
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
			Rectangle bounds = base.Bounds;
			if (bounds.Width <= 0 || bounds.Height <= 0)
			{
				return;
			}
			BufferedGraphicsManager.Current.MaximumBuffer = new Size(base.Bounds.Width + 1, base.Bounds.Height + 1);
			bounds.Location = new Point(0, 0);
			this.a = BufferedGraphicsManager.Current.Allocate(base.CreateGraphics(), bounds);
			this.ag = false;
			this.b(new Rectangle(0, 0, base.Width, base.Height));
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x000261C3 File Offset: 0x000243C3
		private Rectangle bE()
		{
			return this.d;
		}

		// Token: 0x06000484 RID: 1156 RVA: 0x000261CB File Offset: 0x000243CB
		private new void b(Rectangle A_1)
		{
			this.d = A_1;
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x000261D4 File Offset: 0x000243D4
		private void bF()
		{
			if (this.ag && this.bE().IsEmpty)
			{
				base.Invalidate();
				this.b(Rectangle.Empty);
				this.ag = true;
				return;
			}
			base.Invalidate();
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x00026218 File Offset: 0x00024418
		protected override void OnInvalidated(InvalidateEventArgs e)
		{
			this.ag = false;
			Rectangle a_ = Rectangle.Intersect(base.ClientRectangle, e.InvalidRect);
			if (this.bE().IsEmpty)
			{
				this.b(a_);
			}
			else
			{
				this.b(Rectangle.Union(this.bE(), a_));
			}
			if (this.f)
			{
				this.a(this.bE());
			}
			base.OnInvalidated(e);
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000487 RID: 1159 RVA: 0x00026284 File Offset: 0x00024484
		// (set) Token: 0x06000488 RID: 1160 RVA: 0x0002628C File Offset: 0x0002448C
		[DefaultValue(NewRowEnterKeyBehavior.Default)]
		[Description("Indicates the behavior of the control when the enter key is pressed in the add new row.")]
		public NewRowEnterKeyBehavior NewRowEnterKeyBehavior
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(NewRowEnterKeyBehavior), value))
				{
					throw new InvalidEnumArgumentException();
				}
				this.a = value;
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000489 RID: 1161 RVA: 0x000262B2 File Offset: 0x000244B2
		// (set) Token: 0x0600048A RID: 1162 RVA: 0x000262BA File Offset: 0x000244BA
		[DefaultValue(FilterRowUpdateMode.Default)]
		public FilterRowUpdateMode FilterRowUpdateMode
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(FilterRowUpdateMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				this.a = value;
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x0600048B RID: 1163 RVA: 0x000262E0 File Offset: 0x000244E0
		// (set) Token: 0x0600048C RID: 1164 RVA: 0x000262E8 File Offset: 0x000244E8
		[DefaultValue(FilterConditionOperator.Default)]
		public FilterConditionOperator DefaultFilterRowComparison
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(FilterConditionOperator), value))
				{
					throw new InvalidEnumArgumentException();
				}
				this.a = value;
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x0600048D RID: 1165 RVA: 0x0002630E File Offset: 0x0002450E
		// (set) Token: 0x0600048E RID: 1166 RVA: 0x00026318 File Offset: 0x00024518
		[DefaultValue(FilterRowButtonStyle.ClearButton)]
		public FilterRowButtonStyle FilterRowButtonStyle
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(FilterRowButtonStyle), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value == FilterRowButtonStyle.Default)
				{
					value = FilterRowButtonStyle.ClearButton;
				}
				if (this.a != value)
				{
					this.a = value;
					if (this.FilterMode != FilterMode.None)
					{
						this.n();
					}
				}
			}
		}

		// Token: 0x04000025 RID: 37
		internal new const string _Deleted;

		// Token: 0x04000026 RID: 38
		internal const string $FD$37B;

		// Token: 0x04000027 RID: 39
		internal const string $FD$37C;

		// Token: 0x04000028 RID: 40
		internal const string $FD$37D;

		// Token: 0x04000029 RID: 41
		internal const string $FD$37E;

		// Token: 0x0400002A RID: 42
		internal const string $FD$37F;

		// Token: 0x0400002B RID: 43
		internal const string $FD$380;

		// Token: 0x0400002C RID: 44
		internal const string $FD$381;

		// Token: 0x0400002D RID: 45
		public const int alphaEmpty = -1;

		// Token: 0x0400002E RID: 46
		public const int filterRowPosition = -2;

		// Token: 0x0400002F RID: 47
		public const int newTopRowPosition = -1;

		// Token: 0x04000030 RID: 48
		public const int emptyCurrentRow = -3;

		// Token: 0x04000031 RID: 49
		private new const int _Deleted;

		// Token: 0x04000032 RID: 50
		private const int $FD$387;

		// Token: 0x04000033 RID: 51
		private const int $FD$388;

		// Token: 0x04000034 RID: 52
		private new JNSDG a;

		// Token: 0x04000035 RID: 53
		private new object a;

		// Token: 0x04000036 RID: 54
		private new GridEXLicenseProvider.a a;

		// Token: 0x04000037 RID: 55
		private new ArrayList a;

		// Token: 0x04000038 RID: 56
		private new bool a;

		// Token: 0x04000039 RID: 57
		private new CurrencyManager a;

		// Token: 0x0400003A RID: 58
		private new bool b;

		// Token: 0x0400003B RID: 59
		private bool c;

		// Token: 0x0400003C RID: 60
		private new string a = global::a.a("");

		// Token: 0x0400003D RID: 61
		private new bool d;

		// Token: 0x0400003E RID: 62
		private new BindingContext a;

		// Token: 0x0400003F RID: 63
		private new int a;

		// Token: 0x04000040 RID: 64
		private new object b;

		// Token: 0x04000041 RID: 65
		private bool e = true;

		// Token: 0x04000042 RID: 66
		private new GridEXFormatStyleCollection a;

		// Token: 0x04000043 RID: 67
		private new GridEXLayout a;

		// Token: 0x04000044 RID: 68
		private new GridEXLayout b;

		// Token: 0x04000045 RID: 69
		private new GridEXLayoutCollection a;

		// Token: 0x04000046 RID: 70
		private new Rectangle a;

		// Token: 0x04000047 RID: 71
		private bool f;

		// Token: 0x04000048 RID: 72
		internal new GridEXPrintDocument a;

		// Token: 0x04000049 RID: 73
		private new GridEXWatermarkImage a;

		// Token: 0x0400004A RID: 74
		private new View a;

		// Token: 0x0400004B RID: 75
		private new int b;

		// Token: 0x0400004C RID: 76
		private int c;

		// Token: 0x0400004D RID: 77
		private new int d;

		// Token: 0x0400004E RID: 78
		private bool g;

		// Token: 0x0400004F RID: 79
		private new JNSBW a;

		// Token: 0x04000050 RID: 80
		private new JNSK a;

		// Token: 0x04000051 RID: 81
		private new JNSK b;

		// Token: 0x04000052 RID: 82
		private JNSK c;

		// Token: 0x04000053 RID: 83
		private bool h;

		// Token: 0x04000054 RID: 84
		private int e = 8;

		// Token: 0x04000055 RID: 85
		private int f;

		// Token: 0x04000056 RID: 86
		private int g;

		// Token: 0x04000057 RID: 87
		private int h;

		// Token: 0x04000058 RID: 88
		private int i;

		// Token: 0x04000059 RID: 89
		private new JNSK d;

		// Token: 0x0400005A RID: 90
		private bool i;

		// Token: 0x0400005B RID: 91
		private int j;

		// Token: 0x0400005C RID: 92
		private bool j;

		// Token: 0x0400005D RID: 93
		private new Rectangle b;

		// Token: 0x0400005E RID: 94
		private new Point a;

		// Token: 0x0400005F RID: 95
		private new JNSBH a;

		// Token: 0x04000060 RID: 96
		private bool k;

		// Token: 0x04000061 RID: 97
		private new JNSN a;

		// Token: 0x04000062 RID: 98
		private new FocusCellDisplayMode a;

		// Token: 0x04000063 RID: 99
		private int k;

		// Token: 0x04000064 RID: 100
		private bool l;

		// Token: 0x04000065 RID: 101
		private new JNSDK a;

		// Token: 0x04000066 RID: 102
		private new JNSN b;

		// Token: 0x04000067 RID: 103
		private new Timer a;

		// Token: 0x04000068 RID: 104
		private new MouseButtons a;

		// Token: 0x04000069 RID: 105
		private int l = -1;

		// Token: 0x0400006A RID: 106
		private new int m = -1;

		// Token: 0x0400006B RID: 107
		private int n;

		// Token: 0x0400006C RID: 108
		private JNSN c;

		// Token: 0x0400006D RID: 109
		private Rectangle c;

		// Token: 0x0400006E RID: 110
		private new JNSN d;

		// Token: 0x0400006F RID: 111
		private new bool m;

		// Token: 0x04000070 RID: 112
		private JNSN e;

		// Token: 0x04000071 RID: 113
		private new JNSP a;

		// Token: 0x04000072 RID: 114
		private JNSN f;

		// Token: 0x04000073 RID: 115
		private int o;

		// Token: 0x04000074 RID: 116
		private bool n;

		// Token: 0x04000075 RID: 117
		private bool o;

		// Token: 0x04000076 RID: 118
		private JNSN g;

		// Token: 0x04000077 RID: 119
		private new JNSEG a;

		// Token: 0x04000078 RID: 120
		private JNSN h;

		// Token: 0x04000079 RID: 121
		internal bool p;

		// Token: 0x0400007A RID: 122
		private bool q = true;

		// Token: 0x0400007B RID: 123
		private int p = 18;

		// Token: 0x0400007C RID: 124
		private int q = 16;

		// Token: 0x0400007D RID: 125
		private new SelectionMode a;

		// Token: 0x0400007E RID: 126
		private new CellSelectionMode a;

		// Token: 0x0400007F RID: 127
		private bool r = true;

		// Token: 0x04000080 RID: 128
		private new Color a = SystemColors.ControlDark;

		// Token: 0x04000081 RID: 129
		private new Pen a;

		// Token: 0x04000082 RID: 130
		private new Pen b;

		// Token: 0x04000083 RID: 131
		private bool s;

		// Token: 0x04000084 RID: 132
		private new ImageList a;

		// Token: 0x04000085 RID: 133
		private new JNSDQ a;

		// Token: 0x04000086 RID: 134
		private new GridEXRow a;

		// Token: 0x04000087 RID: 135
		private new GridEXRow b;

		// Token: 0x04000088 RID: 136
		private new GridEXColumn a;

		// Token: 0x04000089 RID: 137
		private bool t;

		// Token: 0x0400008A RID: 138
		private new GridEXTableCollection a;

		// Token: 0x0400008B RID: 139
		private new GridEXSelectedItemCollection a;

		// Token: 0x0400008C RID: 140
		private bool u;

		// Token: 0x0400008D RID: 141
		private bool v = true;

		// Token: 0x0400008E RID: 142
		private new JNSD a;

		// Token: 0x0400008F RID: 143
		private new Timer b;

		// Token: 0x04000090 RID: 144
		private new JNSD b = new JNSD();

		// Token: 0x04000091 RID: 145
		private new JNSW a;

		// Token: 0x04000092 RID: 146
		private new GridEXColumn b;

		// Token: 0x04000093 RID: 147
		private bool w;

		// Token: 0x04000094 RID: 148
		private bool x;

		// Token: 0x04000095 RID: 149
		private bool y = true;

		// Token: 0x04000096 RID: 150
		private bool z = true;

		// Token: 0x04000097 RID: 151
		private bool A;

		// Token: 0x04000098 RID: 152
		private new UpdatingCellEventArgs a;

		// Token: 0x04000099 RID: 153
		private bool B;

		// Token: 0x0400009A RID: 154
		private bool C;

		// Token: 0x0400009B RID: 155
		private int r = 250;

		// Token: 0x0400009C RID: 156
		private new string b = global::a.a("");

		// Token: 0x0400009D RID: 157
		private int s = 12;

		// Token: 0x0400009E RID: 158
		private int t;

		// Token: 0x0400009F RID: 159
		private bool D = true;

		// Token: 0x040000A0 RID: 160
		private new CardViewGridlines a;

		// Token: 0x040000A1 RID: 161
		private bool E = true;

		// Token: 0x040000A2 RID: 162
		private bool F = true;

		// Token: 0x040000A3 RID: 163
		private bool G = true;

		// Token: 0x040000A4 RID: 164
		private new Rectangle[] a;

		// Token: 0x040000A5 RID: 165
		private bool H = true;

		// Token: 0x040000A6 RID: 166
		private bool I = true;

		// Token: 0x040000A7 RID: 167
		private new HideSelection a;

		// Token: 0x040000A8 RID: 168
		private new BackgroundImageDrawMode a = BackgroundImageDrawMode.Center;

		// Token: 0x040000A9 RID: 169
		private bool J;

		// Token: 0x040000AA RID: 170
		private int u = 4;

		// Token: 0x040000AB RID: 171
		private new EventHandler a;

		// Token: 0x040000AC RID: 172
		private bool K;

		// Token: 0x040000AD RID: 173
		private bool L = true;

		// Token: 0x040000AE RID: 174
		private new FilterMode a;

		// Token: 0x040000AF RID: 175
		private new GridEXFieldChooser a;

		// Token: 0x040000B0 RID: 176
		private bool M;

		// Token: 0x040000B1 RID: 177
		private new InheritableBoolean a = InheritableBoolean.False;

		// Token: 0x040000B2 RID: 178
		private new InheritableBoolean b = InheritableBoolean.False;

		// Token: 0x040000B3 RID: 179
		private InheritableBoolean c = InheritableBoolean.False;

		// Token: 0x040000B4 RID: 180
		private new InheritableBoolean d = InheritableBoolean.False;

		// Token: 0x040000B5 RID: 181
		private InheritableBoolean e = InheritableBoolean.True;

		// Token: 0x040000B6 RID: 182
		private InheritableBoolean f = InheritableBoolean.True;

		// Token: 0x040000B7 RID: 183
		private InheritableBoolean g = InheritableBoolean.True;

		// Token: 0x040000B8 RID: 184
		private new ColumnSetNavigation a;

		// Token: 0x040000B9 RID: 185
		private new Color b = SystemColors.ControlDark;

		// Token: 0x040000BA RID: 186
		private new GridLines a = GridLines.Both;

		// Token: 0x040000BB RID: 187
		private new GridLineStyle a = GridLineStyle.SmallDots;

		// Token: 0x040000BC RID: 188
		private InheritableBoolean h = InheritableBoolean.True;

		// Token: 0x040000BD RID: 189
		private bool N = true;

		// Token: 0x040000BE RID: 190
		private bool O;

		// Token: 0x040000BF RID: 191
		private bool P = true;

		// Token: 0x040000C0 RID: 192
		private InheritableBoolean i = InheritableBoolean.True;

		// Token: 0x040000C1 RID: 193
		private new float a;

		// Token: 0x040000C2 RID: 194
		private Color c = SystemColors.Window;

		// Token: 0x040000C3 RID: 195
		private new FocusStyle a;

		// Token: 0x040000C4 RID: 196
		private bool Q = true;

		// Token: 0x040000C5 RID: 197
		private new GridEXDropDownCollection a;

		// Token: 0x040000C6 RID: 198
		private bool R;

		// Token: 0x040000C7 RID: 199
		private new ControlStyle a;

		// Token: 0x040000C8 RID: 200
		private new TabKeyBehavior a;

		// Token: 0x040000C9 RID: 201
		private new EnterKeyBehavior a;

		// Token: 0x040000CA RID: 202
		private bool S = true;

		// Token: 0x040000CB RID: 203
		private new ImageSource a = ImageSource.ExternalImageList;

		// Token: 0x040000CC RID: 204
		private new ImageList b;

		// Token: 0x040000CD RID: 205
		private bool T = true;

		// Token: 0x040000CE RID: 206
		private InheritableBoolean j = InheritableBoolean.False;

		// Token: 0x040000CF RID: 207
		private new GridEXOwnerDrawnArea a;

		// Token: 0x040000D0 RID: 208
		private int v = -1;

		// Token: 0x040000D1 RID: 209
		private new AlphaMode a = AlphaMode.Opaque;

		// Token: 0x040000D2 RID: 210
		private new AlphaMode b;

		// Token: 0x040000D3 RID: 211
		private AlphaMode c;

		// Token: 0x040000D4 RID: 212
		private new GridEXFormatStyle a;

		// Token: 0x040000D5 RID: 213
		private new GridEXFormatStyle b;

		// Token: 0x040000D6 RID: 214
		private GridEXFormatStyle c;

		// Token: 0x040000D7 RID: 215
		private new GridEXFormatStyle d;

		// Token: 0x040000D8 RID: 216
		private GridEXFormatStyle e;

		// Token: 0x040000D9 RID: 217
		private GridEXFormatStyle f;

		// Token: 0x040000DA RID: 218
		private GridEXFormatStyle g;

		// Token: 0x040000DB RID: 219
		private GridEXFormatStyle h;

		// Token: 0x040000DC RID: 220
		private GridEXFormatStyle i;

		// Token: 0x040000DD RID: 221
		private GridEXFormatStyle j;

		// Token: 0x040000DE RID: 222
		private GridEXFormatStyle k;

		// Token: 0x040000DF RID: 223
		private GridEXFormatStyle l;

		// Token: 0x040000E0 RID: 224
		private new GridEXFormatStyle m;

		// Token: 0x040000E1 RID: 225
		private GridEXFormatStyle n;

		// Token: 0x040000E2 RID: 226
		private GridEXFormatStyle o;

		// Token: 0x040000E3 RID: 227
		private GridEXFormatStyle p;

		// Token: 0x040000E4 RID: 228
		private GridEXFormatStyle q;

		// Token: 0x040000E5 RID: 229
		private GridEXFormatStyle r;

		// Token: 0x040000E6 RID: 230
		private GridEXFormatStyle s;

		// Token: 0x040000E7 RID: 231
		private GridEXFormatStyle t;

		// Token: 0x040000E8 RID: 232
		private static readonly object c = new object();

		// Token: 0x040000E9 RID: 233
		private new static readonly object d = new object();

		// Token: 0x040000EA RID: 234
		private static readonly object e = new object();

		// Token: 0x040000EB RID: 235
		private static readonly object f = new object();

		// Token: 0x040000EC RID: 236
		private static readonly object g = new object();

		// Token: 0x040000ED RID: 237
		private static readonly object h = new object();

		// Token: 0x040000EE RID: 238
		private static readonly object i = new object();

		// Token: 0x040000EF RID: 239
		private static readonly object j = new object();

		// Token: 0x040000F0 RID: 240
		private static readonly object k = new object();

		// Token: 0x040000F1 RID: 241
		private static readonly object l = new object();

		// Token: 0x040000F2 RID: 242
		private new static readonly object m = new object();

		// Token: 0x040000F3 RID: 243
		private static readonly object n = new object();

		// Token: 0x040000F4 RID: 244
		private static readonly object o = new object();

		// Token: 0x040000F5 RID: 245
		private static readonly object p = new object();

		// Token: 0x040000F6 RID: 246
		private static readonly object q = new object();

		// Token: 0x040000F7 RID: 247
		private static readonly object r = new object();

		// Token: 0x040000F8 RID: 248
		private static readonly object s = new object();

		// Token: 0x040000F9 RID: 249
		private static readonly object t = new object();

		// Token: 0x040000FA RID: 250
		private static readonly object u = new object();

		// Token: 0x040000FB RID: 251
		private static readonly object v = new object();

		// Token: 0x040000FC RID: 252
		private static readonly object w = new object();

		// Token: 0x040000FD RID: 253
		private static readonly object x = new object();

		// Token: 0x040000FE RID: 254
		private static readonly object y = new object();

		// Token: 0x040000FF RID: 255
		private static readonly object z = new object();

		// Token: 0x04000100 RID: 256
		private static readonly object A = new object();

		// Token: 0x04000101 RID: 257
		private static readonly object B = new object();

		// Token: 0x04000102 RID: 258
		private static readonly object C = new object();

		// Token: 0x04000103 RID: 259
		private static readonly object D = new object();

		// Token: 0x04000104 RID: 260
		private static readonly object E = new object();

		// Token: 0x04000105 RID: 261
		private static readonly object F = new object();

		// Token: 0x04000106 RID: 262
		private static readonly object G = new object();

		// Token: 0x04000107 RID: 263
		private static readonly object H = new object();

		// Token: 0x04000108 RID: 264
		private static readonly object I = new object();

		// Token: 0x04000109 RID: 265
		private static readonly object J = new object();

		// Token: 0x0400010A RID: 266
		private static readonly object K = new object();

		// Token: 0x0400010B RID: 267
		private static readonly object L = new object();

		// Token: 0x0400010C RID: 268
		private static readonly object M = new object();

		// Token: 0x0400010D RID: 269
		private static readonly object N = new object();

		// Token: 0x0400010E RID: 270
		private static readonly object O = new object();

		// Token: 0x0400010F RID: 271
		private static readonly object P = new object();

		// Token: 0x04000110 RID: 272
		private static readonly object Q = new object();

		// Token: 0x04000111 RID: 273
		private static readonly object R = new object();

		// Token: 0x04000112 RID: 274
		private static readonly object S = new object();

		// Token: 0x04000113 RID: 275
		private static readonly object T = new object();

		// Token: 0x04000114 RID: 276
		private static readonly object U = new object();

		// Token: 0x04000115 RID: 277
		private static readonly object V = new object();

		// Token: 0x04000116 RID: 278
		private static readonly object W = new object();

		// Token: 0x04000117 RID: 279
		private static readonly object X = new object();

		// Token: 0x04000118 RID: 280
		private static readonly object Y = new object();

		// Token: 0x04000119 RID: 281
		private static readonly object Z = new object();

		// Token: 0x0400011A RID: 282
		private static readonly object aa = new object();

		// Token: 0x0400011B RID: 283
		private static readonly object ab = new object();

		// Token: 0x0400011C RID: 284
		private static readonly object ac = new object();

		// Token: 0x0400011D RID: 285
		private static readonly object ad = new object();

		// Token: 0x0400011E RID: 286
		private static readonly object ae = new object();

		// Token: 0x0400011F RID: 287
		private static readonly object af = new object();

		// Token: 0x04000120 RID: 288
		private static readonly object ag = new object();

		// Token: 0x04000121 RID: 289
		private static readonly object ah = new object();

		// Token: 0x04000122 RID: 290
		private static readonly object ai = new object();

		// Token: 0x04000123 RID: 291
		private static readonly object aj = new object();

		// Token: 0x04000124 RID: 292
		private static readonly object ak = new object();

		// Token: 0x04000125 RID: 293
		private static readonly object al = new object();

		// Token: 0x04000126 RID: 294
		private static readonly object am = new object();

		// Token: 0x04000127 RID: 295
		private static readonly object an = new object();

		// Token: 0x04000128 RID: 296
		private static readonly object ao = new object();

		// Token: 0x04000129 RID: 297
		private static readonly object ap = new object();

		// Token: 0x0400012A RID: 298
		private static readonly object aq = new object();

		// Token: 0x0400012B RID: 299
		private static readonly object ar = new object();

		// Token: 0x0400012C RID: 300
		private static readonly object @as = new object();

		// Token: 0x0400012D RID: 301
		private static readonly object at = new object();

		// Token: 0x0400012E RID: 302
		private static readonly object au = new object();

		// Token: 0x0400012F RID: 303
		private bool U = true;

		// Token: 0x04000130 RID: 304
		private bool V;

		// Token: 0x04000131 RID: 305
		private string c = global::a.a("");

		// Token: 0x04000132 RID: 306
		private new CellToolTip a = CellToolTip.UseCellToolTipText;

		// Token: 0x04000133 RID: 307
		private new IncrementalSearchMode a;

		// Token: 0x04000134 RID: 308
		private GridEXColumn c;

		// Token: 0x04000135 RID: 309
		private new string d = global::a.a("");

		// Token: 0x04000136 RID: 310
		private Timer c;

		// Token: 0x04000137 RID: 311
		private new UpdateMode a;

		// Token: 0x04000138 RID: 312
		private bool W = true;

		// Token: 0x04000139 RID: 313
		private int w = -2;

		// Token: 0x0400013A RID: 314
		private string e = global::a.a("");

		// Token: 0x0400013B RID: 315
		private JNSD c;

		// Token: 0x0400013C RID: 316
		private new InvalidValueAction a = InvalidValueAction.DiscardChanges;

		// Token: 0x0400013D RID: 317
		private int x;

		// Token: 0x0400013E RID: 318
		private bool X;

		// Token: 0x0400013F RID: 319
		private bool Y;

		// Token: 0x04000140 RID: 320
		private bool Z = true;

		// Token: 0x04000141 RID: 321
		private new GroupRowVisualStyle a;

		// Token: 0x04000142 RID: 322
		private new GridEXBuiltInTextList a;

		// Token: 0x04000143 RID: 323
		private int y;

		// Token: 0x04000144 RID: 324
		private new JanusRow a;

		// Token: 0x04000145 RID: 325
		private bool aa;

		// Token: 0x04000146 RID: 326
		private bool ab;

		// Token: 0x04000147 RID: 327
		private new List<JNSQ> a;

		// Token: 0x04000148 RID: 328
		private new TotalRowPosition a;

		// Token: 0x04000149 RID: 329
		private new RowHeaderContent a = RowHeaderContent.RowHeaderText;

		// Token: 0x0400014A RID: 330
		private bool ac;

		// Token: 0x0400014B RID: 331
		private bool ad;

		// Token: 0x0400014C RID: 332
		private bool ae = true;

		// Token: 0x0400014D RID: 333
		private new ColumnAutoSizeMode a;

		// Token: 0x0400014E RID: 334
		private new JanusApplicationSettings a;

		// Token: 0x0400014F RID: 335
		private bool af;

		// Token: 0x04000150 RID: 336
		private string f = global::a.a("");

		// Token: 0x04000151 RID: 337
		private new BufferedGraphics a;

		// Token: 0x04000152 RID: 338
		private bool ag;

		// Token: 0x04000153 RID: 339
		private new Rectangle d;

		// Token: 0x04000154 RID: 340
		private new NewRowEnterKeyBehavior a;

		// Token: 0x04000155 RID: 341
		private new FilterRowUpdateMode a;

		// Token: 0x04000156 RID: 342
		private new FilterConditionOperator a;

		// Token: 0x04000157 RID: 343
		private new FilterRowButtonStyle a = FilterRowButtonStyle.ClearButton;

		// Token: 0x02000116 RID: 278
		// (Invoke) Token: 0x060018B5 RID: 6325
		private new delegate void a(int index);
	}
}
