using System;
using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Design;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Globalization;
using System.IO;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using Janus.Windows.Common;
using Janus.Windows.Common.Layouts;
using Janus.Windows.ExplorerBar.Design;

namespace Janus.Windows.ExplorerBar
{
	// Token: 0x02000003 RID: 3
	[DefaultProperty("Groups")]
	[Designer(typeof(ExplorerBarDesigner))]
	[DefaultEvent("ItemClick")]
	[LicenseProvider(typeof(ExplorerBarLicenseProvider))]
	public class ExplorerBar : ContainerControl, JNSA, ISupportInitialize, IJanusXmlLayoutsSupport, IMessageFilter, ISupportVisualStyles, IPersistComponentSettings
	{
		// Token: 0x06000002 RID: 2 RVA: 0x000020D0 File Offset: 0x000002D0
		public ExplorerBar()
		{
			this.f();
			base.SetStyle(ControlStyles.Selectable, false);
			base.SetStyle(ControlStyles.ResizeRedraw, true);
			base.SetStyle(ControlStyles.UserPaint, true);
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			this.b();
			this.g();
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000003 RID: 3 RVA: 0x00002214 File Offset: 0x00000414
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public ExplorerBarLayoutCollection Layouts
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000004 RID: 4 RVA: 0x0000221C File Offset: 0x0000041C
		public ExplorerBarLayout FindLayout(string key)
		{
			return this.a(this.Layouts, key);
		}

		// Token: 0x06000005 RID: 5 RVA: 0x0000222C File Offset: 0x0000042C
		private ExplorerBarLayout a(ExplorerBarLayoutCollection A_1, string A_2)
		{
			foreach (object obj in A_1)
			{
				ExplorerBarLayout explorerBarLayout = (ExplorerBarLayout)obj;
				if (string.Compare(explorerBarLayout.Key, A_2, true, CultureInfo.InvariantCulture) == 0)
				{
					return explorerBarLayout;
				}
				ExplorerBarLayout explorerBarLayout2 = this.a(explorerBarLayout.ChildLayouts, A_2);
				if (explorerBarLayout2 != null)
				{
					return explorerBarLayout2;
				}
			}
			return null;
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000006 RID: 6 RVA: 0x000022AC File Offset: 0x000004AC
		// (set) Token: 0x06000007 RID: 7 RVA: 0x000022B4 File Offset: 0x000004B4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[DefaultValue(null)]
		public ExplorerBarLayout CurrentLayout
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
						this.a.a = false;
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
					this.a();
				}
			}
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002364 File Offset: 0x00000564
		private void a()
		{
			this.b = this.a;
			ExplorerBarLayout explorerBarLayout = null;
			if (this.a != null)
			{
				explorerBarLayout = this.a.a();
			}
			if (explorerBarLayout == null || explorerBarLayout.LayoutString == global::a.a(""))
			{
				this.a(new JanusLayoutReader());
			}
			else
			{
				JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromLayout(explorerBarLayout);
				PropertyValue propertyValue = janusLayoutReader[global::a.a("ᒮᓡᓙᓕᓘᓛᓎᓛᒫᓊᓛ")];
				if (propertyValue != null)
				{
					propertyValue.DeserializeObject(this);
				}
				if (!this.a)
				{
					base.Update();
					this.OnLayoutLoad(EventArgs.Empty);
				}
			}
			this.OnCurrentLayoutChanged(EventArgs.Empty);
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002400 File Offset: 0x00000600
		public void LoadLayout(ExplorerBarLayout layout)
		{
			if (layout == null || layout.LayoutString == global::a.a(""))
			{
				throw new ArgumentNullException();
			}
			if (!layout.a())
			{
				throw new InvalidOperationException(global::a.a("ᒲᓗᓌᓛᓎᓖᓎᓗᓝᓊᓕᒉᓕᓊᓢᓘᓞᓝᓜᒉᓌᓊᓗᒉᓋᓎᒉᓕᓘᓊᓍᓎᓍᒉᓘᓗᓕᓢᒉᓠᓑᓎᓗᒉᓝᓑᓎᓢᒉᓊᓛᓎᒉᓌᓘᓗᓝᓊᓒᓗᓎᓍᒉᓒᓗᒉᓝᓑᓎᒉᓕᓊᓢᓘᓞᓝᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓘᓏᒉᓊᒉᓜᓝᓊᓗᓍᓊᓕᓘᓗᓎᒉᓕᓊᓢᓘᓞᓝᒗ"));
			}
			layout = layout.a();
			JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromLayout(layout);
			PropertyValue propertyValue = janusLayoutReader[global::a.a("ᒮᓡᓙᓕᓘᓛᓎᓛᒫᓊᓛ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this);
			}
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002470 File Offset: 0x00000670
		public ExplorerBarLayout GetLayout()
		{
			ExplorerBarLayout explorerBarLayout = new ExplorerBarLayout();
			JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter();
			this.a(janusLayoutWriter);
			JanusLayoutWriter.StoreInLayout(global::a.a("ᒮᓡᓙᓕᓘᓛᓎᓛᒫᓊᓛ"), janusLayoutWriter, explorerBarLayout);
			return explorerBarLayout;
		}

		// Token: 0x0600000B RID: 11 RVA: 0x000024A4 File Offset: 0x000006A4
		private void a(JanusLayoutWriter A_1)
		{
			if (this.ShouldSerializeBackColor())
			{
				A_1.AddValue(global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛ"), this.BackColor);
			}
			if (this.ShouldSerializeBlendColor())
			{
				A_1.AddValue(global::a.a("ᒫᓕᓎᓗᓍᒬᓘᓕᓘᓛ"), this.b);
			}
			if (this.ShouldSerializeFlatBorderColor())
			{
				A_1.AddValue(global::a.a("ᒯᓕᓊᓝᒫᓘᓛᓍᓎᓛᒬᓘᓕᓘᓛ"), this.c);
			}
			if (this.c.ShouldSerialize())
			{
				A_1.AddValue(global::a.a("ᒼᓙᓎᓌᓒᓊᓕᒰᓛᓘᓞᓙᓜᒼᓝᓊᓝᓎᒼᓝᓢᓕᓎᓜ"), this.c);
			}
			if (this.b.ShouldSerialize())
			{
				A_1.AddValue(global::a.a("ᒰᓛᓘᓞᓙᓜᒼᓝᓊᓝᓎᒼᓝᓢᓕᓎᓜ"), this.b);
			}
			if (this.a.ShouldSerialize())
			{
				A_1.AddValue(global::a.a("ᒲᓝᓎᓖᓜᒼᓝᓊᓝᓎᒼᓝᓢᓕᓎᓜ"), this.a);
			}
			if (this.ShouldSerializeBackgroundFormatStyle())
			{
				A_1.AddValue(global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.VisualStyleAreas.a())
			{
				A_1.AddValue(global::a.a("ᒿᓒᓜᓞᓊᓕᒼᓝᓢᓕᓎᒪᓛᓎᓊᓜ"), this.a);
			}
			if (this.a != VisualStyle.Standard)
			{
				A_1.AddValue(global::a.a("ᒿᓒᓜᓞᓊᓕᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.p != -1)
			{
				A_1.AddValue(global::a.a("ᒪᓕᓙᓑᓊ"), this.p);
			}
			if (this.a != AlphaMode.Opaque)
			{
				A_1.AddValue(global::a.a("ᒪᓕᓙᓑᓊᒶᓘᓍᓎ"), this.a);
			}
			if (this.BackColorAlphaMode != AlphaMode.Empty)
			{
				A_1.AddValue(global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛᒪᓕᓙᓑᓊᒶᓘᓍᓎ"), this.BackColorAlphaMode);
			}
			if (this.BackgroundImage != null)
			{
				A_1.AddValue(global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒲᓖᓊᓐᓎ"), this.BackgroundImage);
			}
			if (this.a != ImageDrawMode.Stretched)
			{
				A_1.AddValue(global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒲᓖᓊᓐᓎᒭᓛᓊᓠᒶᓘᓍᓎ"), this.a);
			}
			if (this.a != BorderStyle.SunkenLight3D)
			{
				A_1.AddValue(global::a.a("ᒫᓘᓛᓍᓎᓛᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.Columns != 1)
			{
				A_1.AddValue(global::a.a("ᒬᓘᓕᓞᓖᓗᓜ"), this.i);
			}
			if (this.DefaultBlend != 0f)
			{
				A_1.AddValue(global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒫᓕᓎᓗᓍ"), this.a);
			}
			if (this.m != -1)
			{
				A_1.AddValue(global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒰᓛᓘᓞᓙᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), this.m);
			}
			if (this.d.Length > 0)
			{
				A_1.AddValue(global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒰᓛᓘᓞᓙᒲᓖᓊᓐᓎᒴᓎᓢ"), this.d);
			}
			if (this.l != -1)
			{
				A_1.AddValue(global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒲᓝᓎᓖᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), this.l);
			}
			if (this.c.Length > 0)
			{
				A_1.AddValue(global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒲᓝᓎᓖᒲᓖᓊᓐᓎᒴᓎᓢ"), this.c);
			}
			if (this.a != Effect.Fade)
			{
				A_1.AddValue(global::a.a("ᒮᓏᓏᓎᓌᓝ"), this.a);
			}
			if (this.ForeColor != Control.DefaultForeColor)
			{
				A_1.AddValue(global::a.a("ᒯᓘᓛᓎᒬᓘᓕᓘᓛ"), this.ForeColor);
			}
			if (this.ForeColorAlphaMode != AlphaMode.Empty)
			{
				A_1.AddValue(global::a.a("ᒯᓘᓛᓎᒬᓘᓕᓘᓛᒪᓕᓙᓑᓊᒶᓘᓍᓎ"), this.c);
			}
			if (this.a.Count > 0)
			{
				A_1.AddValue(global::a.a("ᒰᓛᓘᓞᓙᓜ"), this.a);
			}
			if (this.d != -1)
			{
				A_1.AddValue(global::a.a("ᒰᓛᓘᓞᓙᒼᓎᓙᓊᓛᓊᓝᓒᓘᓗ"), this.d);
			}
			if (this.a != Size.Empty)
			{
				A_1.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒼᓒᓣᓎ"), this.a);
			}
			if (this.a != OwnerDrawnArea.None)
			{
				A_1.AddValue(global::a.a("ᒸᓠᓗᓎᓛᒭᓛᓊᓠᒪᓛᓎᓊ"), this.a);
			}
			if (this.f != -1)
			{
				A_1.AddValue(global::a.a("ᒻᓒᓐᓑᓝᒶᓊᓛᓐᓒᓗ"), this.f);
			}
			if (this.e != -1)
			{
				A_1.AddValue(global::a.a("ᒵᓎᓏᓝᒶᓊᓛᓐᓒᓗ"), this.e);
			}
			if (this.g != -1)
			{
				A_1.AddValue(global::a.a("ᒽᓘᓙᒶᓊᓛᓐᓒᓗ"), this.g);
			}
			if (this.ScrollBarStyle.a())
			{
				A_1.AddValue(global::a.a("ᒼᓌᓛᓘᓕᓕᒫᓊᓛᒼᓝᓢᓕᓎ"), this.ScrollBarStyle);
			}
			if (!this.p)
			{
				A_1.AddValue(global::a.a("ᒼᓑᓘᓠᒰᓛᓘᓞᓙᒫᓘᓛᓍᓎᓛ"), this.p);
			}
			if (!this.t)
			{
				A_1.AddValue(global::a.a("ᒼᓑᓘᓠᒽᓘᓘᓕᒽᓒᓙᓜ"), this.t);
			}
			if (this.a != ThemedArea.All)
			{
				A_1.AddValue(global::a.a("ᒽᓑᓎᓖᓎᓍᒪᓛᓎᓊᓜ"), this.a);
			}
			if (this.a != VerticalScrollBar.Automatic)
			{
				A_1.AddValue(global::a.a("ᒿᓎᓛᓝᓒᓌᓊᓕᒼᓌᓛᓘᓕᓕᒫᓊᓛ"), this.a);
			}
			if (this.c != 10)
			{
				A_1.AddValue(global::a.a("ᒬᓘᓕᓞᓖᓗᒼᓎᓙᓊᓛᓊᓝᓒᓘᓗ"), this.c);
			}
			if (this.ShouldSerializeWatermarkImage())
			{
				A_1.AddValue(global::a.a("ᓀᓊᓝᓎᓛᓖᓊᓛᓔᒲᓖᓊᓐᓎ"), this.a);
			}
			if (!this.j)
			{
				A_1.AddValue(global::a.a("ᒾᓜᓎᒶᓗᓎᓖᓘᓗᓒᓌ"), this.j);
			}
			if (this.e)
			{
				A_1.AddValue(global::a.a("ᒼᓑᓘᓠᒯᓘᓌᓞᓜᒻᓎᓌᓝᓊᓗᓐᓕᓎ"), this.e);
			}
			if (this.a != null)
			{
				A_1.AddValue(global::a.a("ᒾᓜᓎᒬᓘᓖᓙᓊᓝᓒᓋᓕᓎᒽᓎᓡᓝᒻᓎᓗᓍᓎᓛᓒᓗᓐ"), this.a);
			}
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002A6D File Offset: 0x00000C6D
		private void a(JanusLayoutReader A_1, string A_2, ExplorerBarFormatStyle A_3)
		{
			A_3.Reset();
			A_1.DeserializeObject(A_2, A_3);
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002A80 File Offset: 0x00000C80
		private void a(JanusLayoutReader A_1)
		{
			this.BackColor = (Color)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛ"), typeof(Color), SystemColors.Window);
			this.b = (Color)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒫᓕᓎᓗᓍᒬᓘᓕᓘᓛ"), typeof(Color), Color.Empty);
			this.c = (Color)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒯᓕᓊᓝᒫᓘᓛᓍᓎᓛᒬᓘᓕᓘᓛ"), typeof(Color), Color.Empty);
			this.a.Reset();
			PropertyValue propertyValue = A_1[global::a.a("ᒲᓝᓎᓖᓜᒼᓝᓊᓝᓎᒼᓝᓢᓕᓎᓜ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.a);
			}
			propertyValue = A_1[global::a.a("ᒲᓝᓎᓖᓜᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.a.FormatStyle);
			}
			propertyValue = A_1[global::a.a("ᒱᓘᓟᓎᓛᒲᓝᓎᓖᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.a.HotFormatStyle);
			}
			propertyValue = A_1[global::a.a("ᒼᓎᓕᓎᓌᓝᓎᓍᒲᓝᓎᓖᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.a.SelectedFormatStyle);
			}
			this.b.Reset();
			propertyValue = A_1[global::a.a("ᒰᓛᓘᓞᓙᓜᒼᓝᓊᓝᓎᒼᓝᓢᓕᓎᓜ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.b);
			}
			propertyValue = A_1[global::a.a("ᒰᓛᓘᓞᓙᓜᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.b.FormatStyle);
			}
			propertyValue = A_1[global::a.a("ᒱᓘᓟᓎᓛᒰᓛᓘᓞᓙᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.b.HotFormatStyle);
			}
			this.c.Reset();
			A_1.DeserializeObject(global::a.a("ᒼᓙᓎᓌᓒᓊᓕᒰᓛᓘᓞᓙᓜᒼᓝᓊᓝᓎᒼᓝᓢᓕᓎᓜ"), this.c);
			propertyValue = A_1[global::a.a("ᒼᓙᓎᓌᓒᓊᓕᒰᓛᓘᓞᓙᓜᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.c.FormatStyle);
			}
			propertyValue = A_1[global::a.a("ᒱᓘᓟᓎᓛᒼᓙᓎᓌᓒᓊᓕᒰᓛᓘᓞᓙᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.c.HotFormatStyle);
			}
			this.a(A_1, global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.BackgroundFormatStyle);
			this.VisualStyle = (VisualStyle)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒿᓒᓜᓞᓊᓕᒼᓝᓢᓕᓎ"), typeof(VisualStyle), VisualStyle.Standard);
			A_1.DeserializeObject(global::a.a("ᒿᓒᓜᓞᓊᓕᒼᓝᓢᓕᓎᒪᓛᓎᓊᓜ"), this.VisualStyleAreas);
			this.p = (int)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒪᓕᓙᓑᓊ"), typeof(int), -1);
			this.a = (AlphaMode)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒪᓕᓙᓑᓊᒶᓘᓍᓎ"), typeof(AlphaMode), AlphaMode.Opaque);
			this.BackColorAlphaMode = (AlphaMode)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛᒪᓕᓙᓑᓊᒶᓘᓍᓎ"), typeof(AlphaMode), AlphaMode.Empty);
			this.BackgroundImage = (Image)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒲᓖᓊᓐᓎ"), typeof(Image), null);
			this.a = (ImageDrawMode)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒲᓖᓊᓐᓎᒭᓛᓊᓠᒶᓘᓍᓎ"), typeof(ImageDrawMode), ImageDrawMode.Stretched);
			this.a = (BorderStyle)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒫᓘᓛᓍᓎᓛᒼᓝᓢᓕᓎ"), typeof(BorderStyle), BorderStyle.SunkenLight3D);
			this.i = (int)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒬᓘᓕᓞᓖᓗᓜ"), typeof(int), 1);
			this.a = (float)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒫᓕᓎᓗᓍ"), typeof(float), 0f);
			this.m = (int)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒰᓛᓘᓞᓙᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), typeof(int), -1);
			this.d = (string)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒰᓛᓘᓞᓙᒲᓖᓊᓐᓎᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.l = (int)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒲᓝᓎᓖᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), typeof(int), -1);
			this.c = (string)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒲᓝᓎᓖᒲᓖᓊᓐᓎᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.a = (Effect)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒮᓏᓏᓎᓌᓝ"), typeof(Effect), Effect.Fade);
			this.ForeColor = (Color)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒯᓘᓛᓎᒬᓘᓕᓘᓛ"), typeof(Color), Control.DefaultForeColor);
			this.c = (AlphaMode)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒯᓘᓛᓎᒬᓘᓕᓘᓛᒪᓕᓙᓑᓊᒶᓘᓍᓎ"), typeof(AlphaMode), AlphaMode.Empty);
			object propertyValue2 = JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒾᓜᓎᒬᓘᓖᓙᓊᓝᓒᓋᓕᓎᒽᓎᓡᓝᒻᓎᓗᓍᓎᓛᓒᓗᓐ"), typeof(bool), null);
			if (propertyValue2 != null)
			{
				this.a = new bool?((bool)propertyValue2);
			}
			PropertyValue propertyValue3 = A_1[global::a.a("ᒰᓛᓘᓞᓙᓜ")];
			this.a.Clear();
			this.a = new ExplorerBarGroupCollection(this);
			if (propertyValue3 != null)
			{
				propertyValue3.DeserializeObject(this.a);
			}
			this.d = (int)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒰᓛᓘᓞᓙᒼᓎᓙᓊᓛᓊᓝᓒᓘᓗ"), typeof(int), -1);
			this.a = (Size)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒲᓖᓊᓐᓎᒼᓒᓣᓎ"), typeof(Size), Size.Empty);
			this.a = (OwnerDrawnArea)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒸᓠᓗᓎᓛᒭᓛᓊᓠᓗᒪᓛᓎᓊ"), typeof(OwnerDrawnArea), OwnerDrawnArea.None);
			this.f = (int)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒻᓒᓐᓑᓝᒶᓊᓛᓐᓒᓗ"), typeof(int), -1);
			this.e = (int)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒵᓎᓏᓝᒶᓊᓛᓐᓒᓗ"), typeof(int), -1);
			this.g = (int)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒽᓘᓙᒶᓊᓛᓐᓒᓗ"), typeof(int), -1);
			this.j = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒾᓜᓎᒶᓗᓎᓖᓘᓗᓒᓌ"), typeof(bool), true);
			this.p = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒼᓑᓘᓠᒰᓛᓘᓞᓙᒫᓘᓛᓍᓎᓛ"), typeof(bool), true);
			this.t = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒼᓑᓘᓠᒽᓘᓘᓕᒽᓒᓙᓜ"), typeof(bool), true);
			this.a = (ThemedArea)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒽᓑᓎᓖᓎᓍᒪᓛᓎᓊᓜ"), typeof(ThemedArea), ThemedArea.All);
			this.a = (VerticalScrollBar)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒿᓎᓛᓝᓒᓌᓊᓕᒼᓌᓛᓘᓕᓕᒫᓊᓛ"), typeof(VerticalScrollBar), VerticalScrollBar.Automatic);
			this.c = (int)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒬᓘᓕᓞᓖᓗᒼᓎᓙᓊᓛᓊᓝᓒᓘᓗ"), typeof(int), 10);
			this.e = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒼᓑᓘᓠᒯᓘᓌᓞᓜᒻᓎᓌᓝᓊᓗᓐᓕᓎ"), typeof(bool), false);
			this.ResetWatermarkImage();
			A_1.DeserializeObject(global::a.a("ᓀᓊᓝᓎᓛᓖᓊᓛᓔᒲᓖᓊᓐᓎ"), this.a);
			A_1.DeserializeObject(global::a.a("ᒼᓌᓛᓘᓕᓕᒫᓊᓛᒼᓝᓢᓕᓎ"), this.ScrollBarStyle);
			this.m();
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00003254 File Offset: 0x00001454
		public void LoadLayoutFile(Stream stream)
		{
			JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromStream(stream);
			PropertyValue propertyValue = janusLayoutReader[global::a.a("ᒮᓡᓙᓕᓘᓛᓎᓛᒫᓊᓛᒵᓊᓢᓘᓞᓝᒯᓒᓕᓎ")];
			if (propertyValue != null)
			{
				this.CurrentLayout = null;
				JanusLayoutReader layoutReader = propertyValue.GetLayoutReader();
				this.a(layoutReader);
				this.a.Clear();
				propertyValue = layoutReader[global::a.a("ᒵᓊᓢᓘᓞᓝᓜ")];
				if (propertyValue != null)
				{
					propertyValue.DeserializeObject(this.a);
				}
				ExplorerBarLayout explorerBarLayout = this.a.b();
				if (explorerBarLayout != null)
				{
					this.CurrentLayout = explorerBarLayout;
					return;
				}
				this.CurrentLayout = null;
				this.OnLayoutLoad(EventArgs.Empty);
			}
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000032E8 File Offset: 0x000014E8
		public void SaveLayoutFile(Stream stream)
		{
			if (this.a != null)
			{
				this.a.Update();
			}
			JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter(new PropertyValue(global::a.a("ᒮᓡᓙᓕᓘᓛᓎᓛᒫᓊᓛᒵᓊᓢᓘᓞᓝᒯᓒᓕᓎ"), this)
			{
				LayoutType = global::a.a("ᒳᓊᓗᓞᓜᒗᓀᓒᓗᓍᓘᓠᓜᒗᒮᓡᓙᓕᓘᓛᓎᓛᒫᓊᓛᒗᒮᓡᓙᓕᓘᓛᓎᓛᒫᓊᓛ")
			}, true);
			janusLayoutWriter.FillStream(stream);
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00003338 File Offset: 0x00001538
		private void b()
		{
			this.a = new Container();
			base.SuspendLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000011 RID: 17 RVA: 0x00003352 File Offset: 0x00001552
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000012 RID: 18 RVA: 0x00003355 File Offset: 0x00001555
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000013 RID: 19 RVA: 0x00003358 File Offset: 0x00001558
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000014 RID: 20 RVA: 0x0000335B File Offset: 0x0000155B
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			this.a(info);
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00003364 File Offset: 0x00001564
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			this.a(info);
			if (this.a.Count > 0)
			{
				info.AddValue(global::a.a("ᒵᓊᓢᓘᓞᓝᓜ"), this.a);
			}
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00003391 File Offset: 0x00001591
		internal bool c()
		{
			return this.a;
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00003399 File Offset: 0x00001599
		void ISupportInitialize.BeginInit()
		{
			this.a = true;
		}

		// Token: 0x06000018 RID: 24 RVA: 0x000033A4 File Offset: 0x000015A4
		void ISupportInitialize.EndInit()
		{
			if (this.a)
			{
				this.a = false;
				if (this.a != null)
				{
					this.a.b();
				}
				this.a = this.a.b();
				if (this.a != null)
				{
					this.a.a(this);
				}
				this.OnLayoutLoad(EventArgs.Empty);
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000019 RID: 25 RVA: 0x00003403 File Offset: 0x00001603
		[Description("The ExplorerBarFormatStyle object used to draw background of the ExplorerBar control.")]
		[Category("Appearance")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		public ExplorerBarFormatStyle BackgroundFormatStyle
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x0600001A RID: 26 RVA: 0x0000340B File Offset: 0x0000160B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBackgroundFormatStyle()
		{
			return this.a.ShouldSerialize();
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00003418 File Offset: 0x00001618
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetBackgroundFormatStyle()
		{
			if (this.a.ShouldSerialize())
			{
				this.a.Reset();
				this.m();
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600001C RID: 28 RVA: 0x00003438 File Offset: 0x00001638
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete("'GroupFormatStyle' is obsolete: This property has been deprecated. Use the GroupsStateStyle.FormatStyle property instead.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Description("The ExplorerBarFormatStyle object used to draw the groups' header in the ExplorerBar control.")]
		[Browsable(false)]
		public ExplorerBarFormatStyle GroupsFormatStyle
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00003440 File Offset: 0x00001640
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeGroupsFormatStyle()
		{
			return this.b.ShouldSerialize();
		}

		// Token: 0x0600001E RID: 30 RVA: 0x0000344D File Offset: 0x0000164D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetGroupsFormatStyle()
		{
			if (this.b.ShouldSerialize())
			{
				this.b.Reset();
				this.m();
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600001F RID: 31 RVA: 0x0000346D File Offset: 0x0000166D
		[Description("Returns the ExplorerBarFormatStyle object used to draw the header of the ExplorerBarGroup marked as special in the ExplorerBar control.")]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[Obsolete("'SpecialGroupsFormatStyle' is obsolete: This property has been deprecated. Use the SpecialGroupsStateStyles.FormatStyle property instead.")]
		public ExplorerBarFormatStyle SpecialGroupsFormatStyle
		{
			get
			{
				return this.c;
			}
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00003475 File Offset: 0x00001675
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeSpecialGroupsFormatStyle()
		{
			return this.c.ShouldSerialize();
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00003482 File Offset: 0x00001682
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetSpecialGroupsFormatStyle()
		{
			if (this.c.ShouldSerialize())
			{
				this.c.Reset();
				this.m();
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000022 RID: 34 RVA: 0x000034A2 File Offset: 0x000016A2
		[Description("Returns the ExplorerBarFormatStyle object used to draw the items in the ExplorerBar control.")]
		[Obsolete("'ItemsFormatStyle' is obsolete: This property has been deprecated. Use the ItemsStateStyles.FormatStyle property instead.")]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		public ExplorerBarFormatStyle ItemsFormatStyle
		{
			get
			{
				return this.d;
			}
		}

		// Token: 0x06000023 RID: 35 RVA: 0x000034AA File Offset: 0x000016AA
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeItemsFormatStyle()
		{
			return this.d.ShouldSerialize();
		}

		// Token: 0x06000024 RID: 36 RVA: 0x000034B7 File Offset: 0x000016B7
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetItemsFormatStyle()
		{
			if (this.d.ShouldSerialize())
			{
				this.d.Reset();
				this.d.Blend = 0.55f;
				this.m();
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000025 RID: 37 RVA: 0x000034E7 File Offset: 0x000016E7
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete("'SelectedItemFormatStyle' is obsolete: This property has been deprecated. Use the ItemsStateStyles.SelectedFormatStyle property instead.")]
		[Description("Returns the ExplorerBarFormatStyle object used to draw the selected item in the ExplorerBar control.")]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public ExplorerBarFormatStyle SelectedItemFormatStyle
		{
			get
			{
				return this.e;
			}
		}

		// Token: 0x06000026 RID: 38 RVA: 0x000034EF File Offset: 0x000016EF
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeSelectedtemFormatStyle()
		{
			return this.e.ShouldSerialize();
		}

		// Token: 0x06000027 RID: 39 RVA: 0x000034FC File Offset: 0x000016FC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetSelectedItemFormatStyle()
		{
			this.e.Reset();
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000028 RID: 40 RVA: 0x00003509 File Offset: 0x00001709
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[Browsable(false)]
		[Description("Returns the ExplorerBarFormatStyle object used to draw the items in the ExplorerBar control when the mouse is over them.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete("'HoverItemFormatStyle' is obsolete: This property has been deprecated. Use the ItemsStateStyles.HotFormatStyle property instead.")]
		public ExplorerBarFormatStyle HoverItemFormatStyle
		{
			get
			{
				return this.f;
			}
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00003511 File Offset: 0x00001711
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeHoverItemFormatStyle()
		{
			return this.f.ShouldSerialize();
		}

		// Token: 0x0600002A RID: 42 RVA: 0x0000351E File Offset: 0x0000171E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetHoverItemFormatStyle()
		{
			this.f.Reset();
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600002B RID: 43 RVA: 0x0000352B File Offset: 0x0000172B
		[Obsolete("'HoverGroupFormatStyle' is obsolete: This property has been deprecated. Use the GroupsStateStyles.HotFormatStyle property instead.")]
		[Description("Returns the ExplorerBarFormatStyle object used to draw the groups' header in the ExplorerBar control when the mouse is over them.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		public ExplorerBarFormatStyle HoverGroupFormatStyle
		{
			get
			{
				return this.g;
			}
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00003533 File Offset: 0x00001733
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetHoverGroupFormatStyle()
		{
			this.g.Reset();
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00003540 File Offset: 0x00001740
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeHoverGroupFormatStyle()
		{
			return this.g.ShouldSerialize();
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600002E RID: 46 RVA: 0x0000354D File Offset: 0x0000174D
		[Obsolete("'HoverSpecialGroupFormatStyle' is obsolete: This property has been deprecated. Use the SpecialGroupsStateStyles.HotFormatStyle property instead.")]
		[Browsable(false)]
		[Description("Returns the ExplorerBarFormatStyle object used to draw the header of ExplorerBarGroup marked as special when the mouse is over them.")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		public ExplorerBarFormatStyle HoverSpecialGroupFormatStyle
		{
			get
			{
				return this.h;
			}
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00003555 File Offset: 0x00001755
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetHoverSpecialGroupFormatStyle()
		{
			this.g.Reset();
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00003562 File Offset: 0x00001762
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeHoverSpecialGroupFormatStyle()
		{
			return this.h.ShouldSerialize();
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000031 RID: 49 RVA: 0x0000356F File Offset: 0x0000176F
		[Category("Appearance")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Represents the object that holds the format styles used to draw the items in their different states.")]
		public ExplorerBarStateStyles ItemsStateStyles
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000032 RID: 50 RVA: 0x00003577 File Offset: 0x00001777
		[Category("Appearance")]
		[Description("Represents the object that holds the format styles used to draw the groups' header in their different states.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public ExplorerBarStateStyles GroupsStateStyles
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000033 RID: 51 RVA: 0x0000357F File Offset: 0x0000177F
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Category("Appearance")]
		[Description("Represents the object that holds the format styles used to draw the special groups' header in their different states.")]
		public ExplorerBarStateStyles SpecialGroupsStateStyles
		{
			get
			{
				return this.c;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000034 RID: 52 RVA: 0x00003587 File Offset: 0x00001787
		// (set) Token: 0x06000035 RID: 53 RVA: 0x0000358F File Offset: 0x0000178F
		string ISupportVisualStyles.ColorScheme
		{
			get
			{
				return this.ColorScheme;
			}
			set
			{
				this.ColorScheme = value;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000036 RID: 54 RVA: 0x00003598 File Offset: 0x00001798
		// (set) Token: 0x06000037 RID: 55 RVA: 0x000035A0 File Offset: 0x000017A0
		VisualStyleManager ISupportVisualStyles.VisualStyleManager
		{
			get
			{
				return this.VisualStyleManager;
			}
			set
			{
				this.VisualStyleManager = value;
			}
		}

		// Token: 0x06000038 RID: 56 RVA: 0x000035AC File Offset: 0x000017AC
		internal JanusApplicationSettings d()
		{
			if (this.a == null)
			{
				this.a = new JanusApplicationSettings(this, this.SettingsKey);
			}
			else if (string.Compare(this.a.SettingsKey, this.SettingsKey, true) != 0)
			{
				this.a = new JanusApplicationSettings(this, this.SettingsKey);
			}
			return this.a;
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00003608 File Offset: 0x00001808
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
				byte[] defaultLayoutSettings = memoryStream.ToArray();
				this.d().DefaultLayoutSettings = defaultLayoutSettings;
				memoryStream.Close();
				memoryStream.Dispose();
			}
			byte[] layoutSettings = this.d().LayoutSettings;
			if (layoutSettings != null && layoutSettings.Length > 0)
			{
				MemoryStream memoryStream2 = new MemoryStream(layoutSettings);
				this.LoadLayoutFile(memoryStream2);
				memoryStream2.Close();
				memoryStream2.Dispose();
			}
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00003685 File Offset: 0x00001885
		public void ResetComponentSettings()
		{
			if (base.DesignMode)
			{
				return;
			}
			this.d().Reset();
			this.LoadComponentSettings();
		}

		// Token: 0x0600003B RID: 59 RVA: 0x000036A4 File Offset: 0x000018A4
		public void SaveComponentSettings()
		{
			MemoryStream memoryStream = new MemoryStream();
			this.SaveLayoutFile(memoryStream);
			byte[] layoutSettings = memoryStream.ToArray();
			this.d().LayoutSettings = layoutSettings;
			this.d().Save();
			memoryStream.Close();
			memoryStream.Dispose();
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600003C RID: 60 RVA: 0x000036EA File Offset: 0x000018EA
		// (set) Token: 0x0600003D RID: 61 RVA: 0x000036F2 File Offset: 0x000018F2
		[Description("Indicates whether the control should automatically persist its application settings properties.")]
		[DefaultValue(false)]
		public bool SaveSettings
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600003E RID: 62 RVA: 0x000036FB File Offset: 0x000018FB
		// (set) Token: 0x0600003F RID: 63 RVA: 0x00003735 File Offset: 0x00001935
		[Description("Gets or sets the value of the application settings key for the current instance of the control.")]
		public string SettingsKey
		{
			get
			{
				if ((this.a == null || this.a.Length == 0) && base.Name != null && base.Name.Length > 0)
				{
					return base.Name;
				}
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x06000040 RID: 64 RVA: 0x0000373E File Offset: 0x0000193E
		internal ExplorerBarLicenseProvider.b e()
		{
			return this.a.a();
		}

		// Token: 0x06000041 RID: 65 RVA: 0x0000374C File Offset: 0x0000194C
		public static string GetExplorerBarVersion()
		{
			string localPath = new Uri(typeof(ExplorerBar).Assembly.EscapedCodeBase).LocalPath;
			FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(localPath);
			return versionInfo.FileVersion;
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00003788 File Offset: 0x00001988
		private void f()
		{
			if (ExplorerBar.c)
			{
				return;
			}
			if (LicenseManager.CurrentContext.UsageMode == LicenseUsageMode.Runtime)
			{
				lock (typeof(LicenseManager))
				{
					LicenseContext currentContext = LicenseManager.CurrentContext;
					try
					{
						LicenseManager.CurrentContext = new JNSH();
						LicenseManager.LockContext(ExplorerBar.a);
						this.a = (ExplorerBarLicenseProvider.a)LicenseManager.Validate(typeof(ExplorerBar), this);
						if (this.a != null)
						{
							ExplorerBar.c = true;
						}
					}
					finally
					{
						LicenseManager.UnlockContext(ExplorerBar.a);
						LicenseManager.CurrentContext = currentContext;
					}
					return;
				}
			}
			this.a = (ExplorerBarLicenseProvider.a)LicenseManager.Validate(typeof(ExplorerBar), this);
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00003850 File Offset: 0x00001A50
		private void g()
		{
			this.d = false;
			this.a = new ExplorerBarGroupCollection(this);
			this.a = BorderStyle.SunkenLight3D;
			this.BackColor = SystemColors.Window;
			this.a = new ExplorerBarLayoutCollection(this);
			this.Selectable = true;
			this.a = new ExplorerBarFormatStyle(this, PredefinedStyle.ControlBackground);
			this.b = new ExplorerBarFormatStyle(this, PredefinedStyle.GroupHeader);
			this.g = new ExplorerBarFormatStyle(this, PredefinedStyle.None);
			this.f = new ExplorerBarFormatStyle(this, PredefinedStyle.Hot);
			this.e = new ExplorerBarFormatStyle(this, PredefinedStyle.Selected);
			this.f.FontUnderline = TriState.True;
			this.d = new ExplorerBarFormatStyle(this, PredefinedStyle.GroupBackground);
			this.h = new ExplorerBarFormatStyle(this, PredefinedStyle.None);
			this.c = new ExplorerBarFormatStyle(this, PredefinedStyle.SpecialGroupHeader);
			this.a = new JNSP(VisualStyle.Office2003);
			this.b = new JNSP(VisualStyle.Standard);
			this.c = new JNSP(VisualStyle.VS2005);
			this.d = new JNSP(VisualStyle.Office2007, this.Office2007ColorScheme, this.Office2007CustomColor);
			this.a = new ExplorerBarStateStyles(this, this.d, this.f, this.e);
			this.b = new ExplorerBarStateStyles(this, this.b, this.g, null);
			this.c = new ExplorerBarStateStyles(this, this.c, this.h, null);
			this.a.DisabledFormatStyle.a(PredefinedStyle.Disabled);
			this.a.PressedFormatStyle.a(PredefinedStyle.Pressed);
			this.b.DisabledFormatStyle.a(PredefinedStyle.Disabled);
			this.c.DisabledFormatStyle.a(PredefinedStyle.Disabled);
			this.a = new ExplorerBarVisualStyleAreas(this);
			this.x();
			this.a = new JNSL(ScrollBarType.Vertical);
			this.a.Visible = false;
			this.a.a(new EventHandler(this.c));
			this.a.a(new ScrollEventHandler(this.a));
			this.a.VisibleChanged += this.b;
			this.a.MouseDown += this.a;
			this.a.MouseMove += this.c;
			this.a.MouseUp += this.b;
			base.Controls.Add(this.a);
			VisualStyleManager.Office2007DefaultChanged += this.a;
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00003AAF File Offset: 0x00001CAF
		private void a(object A_1, EventArgs A_2)
		{
			this.x();
			base.Invalidate(true);
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000045 RID: 69 RVA: 0x00003ABE File Offset: 0x00001CBE
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Returns the ExplorerBarAreasStyle object used to specify the Style for the areas in the ExplorerBar control.")]
		[Category("Appearance")]
		public ExplorerBarVisualStyleAreas VisualStyleAreas
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000046 RID: 70 RVA: 0x00003AC6 File Offset: 0x00001CC6
		// (set) Token: 0x06000047 RID: 71 RVA: 0x00003ACE File Offset: 0x00001CCE
		[Description("Specifies which corner of the groups' header should be rounded")]
		[Category("Appearance")]
		[DefaultValue(HeaderRoundCorners.UseDefault)]
		public HeaderRoundCorners HeaderRoundedCorners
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
					base.Invalidate();
				}
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000048 RID: 72 RVA: 0x00003AE6 File Offset: 0x00001CE6
		// (set) Token: 0x06000049 RID: 73 RVA: 0x00003AEE File Offset: 0x00001CEE
		[DefaultValue(false)]
		[Category("Appearance")]
		[Description("Indicates whether the control should display focus rectangles.")]
		public bool ShowFocusRectangle
		{
			get
			{
				return this.e;
			}
			set
			{
				if (this.e != value)
				{
					this.e = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600004A RID: 74 RVA: 0x00003B06 File Offset: 0x00001D06
		// (set) Token: 0x0600004B RID: 75 RVA: 0x00003B10 File Offset: 0x00001D10
		[Description("Indicates whether the control can recieve focus")]
		[Category("Behavior")]
		[DefaultValue(true)]
		public bool Selectable
		{
			get
			{
				return this.f;
			}
			set
			{
				if (this.f != value)
				{
					this.f = value;
					if (!this.f)
					{
						base.SetStyle(ControlStyles.Selectable, false);
						if (this.ActiveGroup != null)
						{
							this.ActiveGroup = null;
						}
						if (this.ActiveItem != null)
						{
							this.ActiveItem = null;
							return;
						}
					}
					else
					{
						base.SetStyle(ControlStyles.Selectable, true);
					}
				}
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600004C RID: 76 RVA: 0x00003B6C File Offset: 0x00001D6C
		// (set) Token: 0x0600004D RID: 77 RVA: 0x00003BB8 File Offset: 0x00001DB8
		[Category("Appearance")]
		[Description("Specifies the the appearance for the ExplorerBar control.")]
		public VisualStyle VisualStyle
		{
			get
			{
				if (this.i() == null)
				{
					return this.a;
				}
				if (this.i().VisualStyle == Janus.Windows.Common.VisualStyle.Standard)
				{
					return VisualStyle.Standard;
				}
				if (this.i().VisualStyle == Janus.Windows.Common.VisualStyle.VS2005)
				{
					return VisualStyle.VS2005;
				}
				if (this.i().VisualStyle == Janus.Windows.Common.VisualStyle.Office2007)
				{
					return VisualStyle.Office2007;
				}
				return VisualStyle.Office2003;
			}
			set
			{
				if (!Enum.IsDefined(typeof(VisualStyle), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value == VisualStyle.Default)
				{
					value = VisualStyle.Standard;
				}
				if (this.a != value)
				{
					this.a = value;
					this.x();
					this.m();
				}
			}
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00003C04 File Offset: 0x00001E04
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeVisualStyle()
		{
			return this.a != VisualStyle.Standard;
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00003C12 File Offset: 0x00001E12
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetVisualStyle()
		{
			this.VisualStyle = VisualStyle.Standard;
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000050 RID: 80 RVA: 0x00003C1B File Offset: 0x00001E1B
		// (set) Token: 0x06000051 RID: 81 RVA: 0x00003C3C File Offset: 0x00001E3C
		[Localizable(false)]
		[Description("Specifies the color scheme used when VisualStyle of the control is Office2007.")]
		[DefaultValue(Office2007ColorScheme.Default)]
		public Office2007ColorScheme Office2007ColorScheme
		{
			get
			{
				if (this.a != null)
				{
					return JNSE.a(this.a.Office2007ColorScheme);
				}
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(Office2007ColorScheme), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.a)
				{
					this.a = value;
					this.x();
					base.Invalidate(true);
				}
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000052 RID: 82 RVA: 0x00003C78 File Offset: 0x00001E78
		// (set) Token: 0x06000053 RID: 83 RVA: 0x00003C94 File Offset: 0x00001E94
		[Description("Represents the base color used to paint the control when the Office2007ColorScheme property is set to Custom.")]
		public Color Office2007CustomColor
		{
			get
			{
				if (this.i() != null)
				{
					return this.i().Office2007CustomColor;
				}
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.x();
					base.Invalidate(true);
				}
			}
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00003CB8 File Offset: 0x00001EB8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeOffice2007CustomColor()
		{
			return !this.a.IsEmpty;
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00003CC8 File Offset: 0x00001EC8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetOffice2007CustomColor()
		{
			this.Office2007CustomColor = Color.Empty;
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00003CD5 File Offset: 0x00001ED5
		internal JNSK h()
		{
			if (this.a == null)
			{
				this.a = new JNSK(this.Office2007ColorScheme, this.Office2007CustomColor);
			}
			return this.a;
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000057 RID: 87 RVA: 0x00003CFC File Offset: 0x00001EFC
		// (set) Token: 0x06000058 RID: 88 RVA: 0x00003D04 File Offset: 0x00001F04
		[DefaultValue(null)]
		[Description("Represents the VisualStyleManager that defines the appearance of the control.")]
		[Category("Appearance")]
		public VisualStyleManager VisualStyleManager
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					if (this.a != null)
					{
						this.a.ColorSchemeChanged -= this.a;
					}
					this.a = value;
					if (this.a != null)
					{
						this.a.ColorSchemeChanged += this.a;
					}
					this.j();
				}
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000059 RID: 89 RVA: 0x00003D65 File Offset: 0x00001F65
		// (set) Token: 0x0600005A RID: 90 RVA: 0x00003D6D File Offset: 0x00001F6D
		[Editor(typeof(ColorSchemeEditor), typeof(UITypeEditor))]
		[Description("Indicates the name of the ColorScheme in the VisualStyleManager that defines the appearance of the control.")]
		[TypeConverter(typeof(ColorSchemeConverter))]
		[Category("Appearance")]
		[DefaultValue(null)]
		public string ColorScheme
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
					this.j();
				}
			}
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00003D8A File Offset: 0x00001F8A
		internal JanusColorScheme i()
		{
			return this.a;
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00003D92 File Offset: 0x00001F92
		internal void a(JanusColorScheme A_1)
		{
			this.a = A_1;
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00003D9C File Offset: 0x00001F9C
		private void j()
		{
			this.a(this.k());
			this.a.a(this.i());
			this.c.a(this.i());
			this.b.a(this.i());
			this.d.a(this.i());
			this.ScrollBarStyle.a(this.i());
			if ((this.ThemedAreas & ThemedArea.ScrollBar) != ThemedArea.None)
			{
				this.ScrollBarStyle.a(true);
			}
			else
			{
				this.ScrollBarStyle.a(false);
			}
			this.x();
			this.m();
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00003E3A File Offset: 0x0000203A
		internal JanusColorScheme k()
		{
			if (this.a != null)
			{
				return this.a.ColorSchemes[this.b];
			}
			return null;
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00003E5C File Offset: 0x0000205C
		private void a(object A_1, ColorSchemeChangedEventArgs A_2)
		{
			if (A_2.ColorScheme == null || A_2.ColorScheme == this.k())
			{
				this.j();
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000060 RID: 96 RVA: 0x00003E7A File Offset: 0x0000207A
		[Description("Represents the style used to draw the vertical scroll bar.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Category("Appearance")]
		public ControlStyle ScrollBarStyle
		{
			get
			{
				return this.a.r();
			}
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00003E87 File Offset: 0x00002087
		internal BorderStyle l()
		{
			if (this.BorderStyle == BorderStyle.None)
			{
				return this.a;
			}
			if (this.VisualStyleAreas.BorderStyle != VisualStyle.Standard || (this.VisualStyleAreas.BorderStyle == VisualStyle.Default && this.VisualStyle != VisualStyle.Standard))
			{
				return BorderStyle.Flat;
			}
			return this.BorderStyle;
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000062 RID: 98 RVA: 0x00003EC4 File Offset: 0x000020C4
		// (set) Token: 0x06000063 RID: 99 RVA: 0x00003ECC File Offset: 0x000020CC
		[Description("Represents the ExplorerBar's border style.")]
		[DefaultValue(BorderStyle.SunkenLight3D)]
		[Category("Appearance")]
		public BorderStyle BorderStyle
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
					this.m();
				}
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000064 RID: 100 RVA: 0x00003EE4 File Offset: 0x000020E4
		[Editor(typeof(GroupEditor), typeof(UITypeEditor))]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Represents the collection of the ExplorerBarGroup objects contained in this ExplorerBar.")]
		[Category("Data")]
		public ExplorerBarGroupCollection Groups
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000065 RID: 101 RVA: 0x00003EEC File Offset: 0x000020EC
		// (set) Token: 0x06000066 RID: 102 RVA: 0x00003F1B File Offset: 0x0000211B
		[Description("Represents the color that blends with the BackColor and BackColorGradient properties of the ExplorerBarFormatStyle when its Blend or BlendGradient properties are not zero.")]
		[Category("Appearance")]
		public Color BlendColor
		{
			get
			{
				if (!this.b.IsEmpty)
				{
					return this.b;
				}
				if (this.i() != null)
				{
					return this.i().WindowColor;
				}
				return SystemColors.Window;
			}
			set
			{
				if (!this.b.Equals(value))
				{
					this.b = value;
					base.Invalidate(true);
				}
			}
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00003F44 File Offset: 0x00002144
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBlendColor()
		{
			return !this.b.IsEmpty;
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00003F54 File Offset: 0x00002154
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetBlendColor()
		{
			this.BlendColor = Color.Empty;
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000069 RID: 105 RVA: 0x00003F61 File Offset: 0x00002161
		// (set) Token: 0x0600006A RID: 106 RVA: 0x00003F90 File Offset: 0x00002190
		[Description("The color of the control's border when its style is flat.")]
		[Category("Appearance")]
		public Color FlatBorderColor
		{
			get
			{
				if (!this.c.IsEmpty)
				{
					return this.c;
				}
				if (this.i() != null)
				{
					return this.i().ControlDarkColor;
				}
				return SystemColors.ControlDark;
			}
			set
			{
				if (!this.c.Equals(value))
				{
					this.c = value;
					this.ScrollBarStyle.a(this.FlatBorderColor);
					base.Invalidate(true);
				}
			}
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00003FCA File Offset: 0x000021CA
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeFlatBorderColor()
		{
			return !this.c.IsEmpty;
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00003FDA File Offset: 0x000021DA
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetFlatBorderColor()
		{
			this.FlatBorderColor = Color.Empty;
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600006D RID: 109 RVA: 0x00003FE7 File Offset: 0x000021E7
		// (set) Token: 0x0600006E RID: 110 RVA: 0x00003FF0 File Offset: 0x000021F0
		[DefaultValue(0f)]
		[Description("Indicates the default percentage of the BlendColor to use with the ExplorerBarFormatStyle objects associated with this ExplorerBar.")]
		[Category("Appearance")]
		public float DefaultBlend
		{
			get
			{
				return this.a;
			}
			set
			{
				if ((value < 0f || value > 1f) && value != -1f)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (value == -1f)
				{
					value = 0f;
				}
				if (value != this.a)
				{
					this.a = value;
					base.Invalidate(true);
				}
			}
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00004044 File Offset: 0x00002244
		protected override void Dispose(bool disposing)
		{
			if (this.b && !base.DesignMode)
			{
				this.SaveComponentSettings();
			}
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			VisualStyleManager.Office2007DefaultChanged -= this.a;
			if (this.a != null)
			{
				SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
				securityPermission.Assert();
				try
				{
					Application.RemoveMessageFilter(this);
				}
				catch
				{
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
			}
			if (this.a != null)
			{
				this.a.ColorSchemeChanged -= this.a;
				this.a = null;
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00004100 File Offset: 0x00002300
		private void a(ExplorerBarFormatStyle A_1)
		{
			VisualStyle visualStyle = A_1.a();
			if (visualStyle == VisualStyle.Default)
			{
				visualStyle = this.VisualStyle;
			}
			switch (visualStyle)
			{
			case VisualStyle.Standard:
				A_1.a(this.b);
				return;
			case VisualStyle.Office2003:
				A_1.a(this.a);
				return;
			case VisualStyle.VS2005:
				A_1.a(this.c);
				return;
			case VisualStyle.Office2007:
				A_1.a(this.d);
				return;
			default:
				return;
			}
		}

		// Token: 0x06000071 RID: 113 RVA: 0x0000416C File Offset: 0x0000236C
		internal void a(ExplorerArea A_1)
		{
			if (A_1 == ExplorerArea.Border)
			{
				this.m();
				return;
			}
			VisualStyle a_ = this.b(A_1);
			switch (A_1)
			{
			case ExplorerArea.Background:
				this.a.a(a_);
				break;
			case ExplorerArea.GroupHeader:
				this.b.FormatStyle.a(a_);
				this.b.HotFormatStyle.a(a_);
				this.m();
				break;
			case ExplorerArea.Items:
				this.a.FormatStyle.a(a_);
				break;
			case ExplorerArea.HoverItem:
				this.a.HotFormatStyle.a(a_);
				break;
			case ExplorerArea.SelectedItem:
				this.a.SelectedFormatStyle.a(a_);
				break;
			}
			this.x();
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00004221 File Offset: 0x00002421
		internal void m()
		{
			this.b = 30;
			this.g = false;
			this.h(null);
			base.Invalidate(true);
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00004240 File Offset: 0x00002440
		private int a(Graphics A_1, ExplorerBarGroup A_2, ExplorerBarFormatStyle A_3)
		{
			ExplorerBarFormatStyle explorerBarFormatStyle = A_3.a(A_2.StateStyles.FormatStyle);
			if ((A_2.a() & ItemState.Focus) != ItemState.Normal)
			{
				explorerBarFormatStyle = explorerBarFormatStyle.a(this.g);
			}
			Font font = explorerBarFormatStyle.a(this.Font);
			int num = (int)font.GetHeight(A_1);
			switch (this.b(ExplorerArea.GroupHeader))
			{
			case VisualStyle.Office2003:
				return num + 7;
			case VisualStyle.VS2005:
			{
				Image image = this.h(A_2);
				if (A_2.Icon != null || image != null)
				{
					return num + 7;
				}
				JNSB jnsb = new JNSB(!this.UseCompatibleTextRendering);
				return (int)jnsb.a(A_1, A_2.Text, font, 0).Height + 2;
			}
			default:
				return num + 12;
			}
		}

		// Token: 0x06000074 RID: 116 RVA: 0x000042F8 File Offset: 0x000024F8
		private Size a(ExplorerBarItem A_1)
		{
			if (this.a != Size.Empty)
			{
				return this.a;
			}
			if (A_1.Icon != null)
			{
				return A_1.Icon.Size;
			}
			if (A_1.Image != null)
			{
				return A_1.Image.Size;
			}
			if (this.a != null)
			{
				return this.a.ImageSize;
			}
			return new Size(16, 16);
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00004364 File Offset: 0x00002564
		private Size a(ExplorerBarGroup A_1)
		{
			if (A_1.Icon != null)
			{
				return A_1.Icon.Size;
			}
			if (A_1.Image != null)
			{
				return A_1.Image.Size;
			}
			if (this.a != null)
			{
				return this.a.ImageSize;
			}
			return new Size(16, 16);
		}

		// Token: 0x06000076 RID: 118 RVA: 0x000043B8 File Offset: 0x000025B8
		private int a(Graphics A_1, ExplorerBarItem A_2, ExplorerBarFormatStyle A_3, int A_4, bool A_5)
		{
			int num = 0;
			if (A_5)
			{
				A_4 -= 2;
			}
			if (A_2.Indent != 0)
			{
				A_4 -= A_2.Indent;
			}
			Size size = this.a(A_2);
			int height = size.Height;
			A_4 -= 4;
			if (A_2.ImageAlignment != Alignment.Center && (this.g(A_2) != null || A_2.Icon != null))
			{
				A_4 -= size.Width + 9;
			}
			if (A_4 > 0)
			{
				JNSB jnsb = new JNSB(!this.UseCompatibleTextRendering);
				if (this.j)
				{
					jnsb.c(true);
				}
				jnsb.b(StringAlignment.Center);
				Font a_ = A_3.a(this.Font);
				if (A_4 < this.b || !A_2.WordWrap)
				{
					if (A_4 < this.b)
					{
						this.h = true;
					}
					A_2.a(false);
					jnsb.a(false);
					num = (int)jnsb.a(A_1, A_2.Text, a_, 0).Height;
				}
				else
				{
					A_2.a(true);
					jnsb.a(true);
					num = (int)jnsb.a(A_1, A_2.Text, a_, A_4).Height;
				}
			}
			if (height > num)
			{
				num = height;
			}
			return num + 4;
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000077 RID: 119 RVA: 0x000044DF File Offset: 0x000026DF
		// (set) Token: 0x06000078 RID: 120 RVA: 0x000044E7 File Offset: 0x000026E7
		[Category("Appearance")]
		[DefaultValue(ImageDrawMode.Stretched)]
		[Description("Specifies how the background image of the ExplorerBar is drawn.")]
		public ImageDrawMode BackgroundImageDrawMode
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(ImageDrawMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.a)
				{
					this.a = value;
					base.Invalidate(true);
				}
			}
		}

		// Token: 0x06000079 RID: 121 RVA: 0x0000451D File Offset: 0x0000271D
		internal bool a(ThemedArea A_1)
		{
			if (this.q)
			{
				if ((this.ThemedAreas & A_1) != ThemedArea.None)
				{
					return true;
				}
				if (this.VisualStyle == VisualStyle.Office2007)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600007A RID: 122 RVA: 0x0000453F File Offset: 0x0000273F
		internal bool a(OwnerDrawnArea A_1)
		{
			return (this.a & A_1) != OwnerDrawnArea.None;
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00004550 File Offset: 0x00002750
		private void a(Graphics A_1, Rectangle A_2, int A_3)
		{
			Brush brush = null;
			if (A_2.Width <= 0 || A_2.Height <= 0)
			{
				return;
			}
			if (this.a(ThemedArea.Background) && this.BackgroundThemeStyle != BackgroundThemeStyle.None)
			{
				if (this.a == null)
				{
					this.a = new JNSD();
				}
				VisualStyle a_ = this.b(ExplorerArea.Background);
				this.a.a(A_1, A_2, this.a, A_3, a_, this.a);
			}
			else
			{
				ExplorerBarFormatStyle explorerBarFormatStyle = this.w();
				explorerBarFormatStyle = explorerBarFormatStyle.a(this.a);
				Color color = Color.FromArgb(A_3, explorerBarFormatStyle.BackColor);
				Color a_2 = Color.FromArgb(A_3, explorerBarFormatStyle.BackColorGradient);
				if (!a_2.IsEmpty)
				{
					brush = JNSE.a(color, a_2, this.a, explorerBarFormatStyle.BackgroundGradientMode);
				}
				else if (!color.IsEmpty)
				{
					brush = new SolidBrush(Color.FromArgb(A_3, color));
				}
				if (brush != null)
				{
					A_1.FillRectangle(brush, A_2);
				}
			}
			if (brush != null)
			{
				brush.Dispose();
			}
		}

		// Token: 0x0600007C RID: 124 RVA: 0x0000463C File Offset: 0x0000283C
		private void a(Graphics A_1, Rectangle A_2)
		{
			if (this.a(ThemedArea.Background) && this.BackgroundThemeStyle != BackgroundThemeStyle.None)
			{
				if (this.a == null)
				{
					this.a = new JNSD();
				}
				this.a(A_1, this.BackgroundThemeStyle, A_2, A_2, ExplorerArea.Background, false, false, base.Enabled, false);
			}
			else
			{
				Brush brush = this.a.b(base.ClientRectangle);
				if (brush != null)
				{
					A_1.FillRectangle(brush, A_2);
					this.a.d();
				}
			}
			if (this.BackgroundImage != null)
			{
				switch (this.a)
				{
				case ImageDrawMode.Stretched:
					this.c(A_1, this.BackgroundImage, this.a, A_2);
					break;
				case ImageDrawMode.Tiled:
					this.a(A_1, this.BackgroundImage, this.a, A_2);
					break;
				case ImageDrawMode.Centered:
					this.b(A_1, this.BackgroundImage, this.a, A_2);
					break;
				}
			}
			this.WatermarkImage.a(A_1, A_2);
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00004724 File Offset: 0x00002924
		private void n()
		{
			this.a = base.ClientRectangle;
			if (this.l() == BorderStyle.None)
			{
				this.a = 0;
				return;
			}
			if (!this.a(ThemedArea.Border))
			{
				if (this.l() == BorderStyle.Sunken || this.l() == BorderStyle.Raised)
				{
					this.a = -2;
				}
				else
				{
					this.a = -1;
				}
			}
			else if (this.VisualStyleAreas.BorderStyle == VisualStyle.Office2007 || this.VisualStyleAreas.BorderStyle == VisualStyle.Office2003 || (this.VisualStyleAreas.BorderStyle == VisualStyle.Default && (this.VisualStyle == VisualStyle.Office2003 || this.VisualStyle == VisualStyle.Office2007)))
			{
				this.a = -1;
			}
			else
			{
				this.a = -2;
			}
			this.a.Inflate(this.a, this.a);
		}

		// Token: 0x0600007E RID: 126 RVA: 0x000047E8 File Offset: 0x000029E8
		private void a(Graphics A_1, Rectangle A_2, Rectangle A_3)
		{
			Rectangle rectangle = Rectangle.Intersect(A_3, A_2);
			Brush brush = null;
			if (rectangle.Width == 0 || rectangle.Height == 0)
			{
				return;
			}
			ExplorerBarFormatStyle explorerBarFormatStyle = this.w();
			explorerBarFormatStyle = explorerBarFormatStyle.a(this.a);
			if ((this.a(ThemedArea.Background) || this.VisualStyle == VisualStyle.Office2007) && this.BackgroundThemeStyle != BackgroundThemeStyle.None)
			{
				if (this.q && this.a == null)
				{
					this.a = new JNSD();
				}
				if (this.VisualStyleAreas.BackgroundStyle == VisualStyle.Default)
				{
					VisualStyle visualStyle = this.VisualStyle;
				}
				this.a(A_1, this.BackgroundThemeStyle, this.a, rectangle, ExplorerArea.Background, false, false, base.Enabled, false);
			}
			else
			{
				brush = explorerBarFormatStyle.b(base.ClientRectangle);
				if (brush != null)
				{
					A_1.FillRectangle(brush, rectangle);
					this.a.d();
				}
			}
			if (this.BackgroundImage != null)
			{
				switch (this.a)
				{
				case ImageDrawMode.Stretched:
					this.c(A_1, this.BackgroundImage, A_2, rectangle);
					break;
				case ImageDrawMode.Tiled:
					this.a(A_1, this.BackgroundImage, A_2, rectangle);
					break;
				case ImageDrawMode.Centered:
					this.b(A_1, this.BackgroundImage, A_2, rectangle);
					break;
				}
			}
			this.b(A_1);
			this.WatermarkImage.a(A_1, this.a);
			if (brush != null)
			{
				brush.Dispose();
			}
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00004930 File Offset: 0x00002B30
		internal void a(Graphics A_1, ExplorerBarGroup A_2, Rectangle A_3, Brush A_4, Rectangle A_5)
		{
			Rectangle rectangle = Rectangle.Intersect(A_5, A_3);
			if (rectangle.Width <= 0 || rectangle.Height <= 0)
			{
				return;
			}
			if (A_4 != null)
			{
				A_1.FillRectangle(A_4, rectangle);
			}
			if (A_2.BackgroundImage != null)
			{
				switch (A_2.BackgroundImageDrawMode)
				{
				case ImageDrawMode.Stretched:
					this.c(A_1, A_2.BackgroundImage, A_3, rectangle);
					return;
				case ImageDrawMode.Tiled:
					this.a(A_1, A_2.BackgroundImage, A_3, rectangle);
					break;
				case ImageDrawMode.Centered:
					this.b(A_1, A_2.BackgroundImage, A_3, rectangle);
					return;
				default:
					return;
				}
			}
		}

		// Token: 0x06000080 RID: 128 RVA: 0x000049BC File Offset: 0x00002BBC
		private void a(Graphics A_1, Image A_2, Rectangle A_3, Rectangle A_4)
		{
			int i = A_3.X;
			for (int j = A_3.Y; j < A_3.Bottom; j += A_2.Height)
			{
				while (i < A_3.Right)
				{
					Rectangle destRect = new Rectangle(i, j, A_2.Width, A_2.Height);
					A_1.DrawImage(A_2, destRect, 0, 0, A_2.Width, A_2.Height, GraphicsUnit.Pixel);
					i += A_2.Width;
				}
				i = A_3.X;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000081 RID: 129 RVA: 0x00004A35 File Offset: 0x00002C35
		[Category("Appearance")]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[Description("Indicates how to draw a watermark image in the background.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public ExplorerBarWatermarkImage WatermarkImage
		{
			get
			{
				if (this.a == null)
				{
					this.a = new ExplorerBarWatermarkImage(this);
				}
				return this.a;
			}
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00004A51 File Offset: 0x00002C51
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeWatermarkImage()
		{
			return this.a != null && this.a.ShouldSerialize();
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00004A68 File Offset: 0x00002C68
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetWatermarkImage()
		{
			this.WatermarkImage.Reset();
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00004A78 File Offset: 0x00002C78
		private void b(Graphics A_1, Image A_2, Rectangle A_3, Rectangle A_4)
		{
			int x = A_3.X + (A_3.Width - A_2.Width) / 2;
			int y = A_3.Y + (A_3.Height - A_2.Height) / 2;
			A_1.DrawImage(A_2, new Rectangle(x, y, A_2.Width, A_2.Height), 0, 0, A_2.Width, A_2.Height, GraphicsUnit.Pixel);
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00004AE0 File Offset: 0x00002CE0
		private void c(Graphics A_1, Image A_2, Rectangle A_3, Rectangle A_4)
		{
			A_1.DrawImage(A_2, A_3, 0, 0, A_2.Width, A_2.Height, GraphicsUnit.Pixel);
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000086 RID: 134 RVA: 0x00004AF9 File Offset: 0x00002CF9
		// (set) Token: 0x06000087 RID: 135 RVA: 0x00004B01 File Offset: 0x00002D01
		[Category("Appearance")]
		[Localizable(true)]
		[Description("Determines the size that images will have when drawing a group or an item.")]
		public Size ImageSize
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
					this.m();
				}
			}
		}

		// Token: 0x06000088 RID: 136 RVA: 0x00004B1E File Offset: 0x00002D1E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeImageSize()
		{
			return !this.a.Equals(Size.Empty);
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00004B3E File Offset: 0x00002D3E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetImageSize()
		{
			this.ImageSize = Size.Empty;
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600008A RID: 138 RVA: 0x00004B4B File Offset: 0x00002D4B
		// (set) Token: 0x0600008B RID: 139 RVA: 0x00004B53 File Offset: 0x00002D53
		[DefaultValue(null)]
		[Description("The ImageList that contains the Image objects used by the ExplorerBarGroup and ExplorerBarItem objects.")]
		[Category("Appearance")]
		public ImageList ImageList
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
				}
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600008C RID: 140 RVA: 0x00004B65 File Offset: 0x00002D65
		ExplorerBar JNSA.ExplorerBar
		{
			get
			{
				return this;
			}
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00004B68 File Offset: 0x00002D68
		private ExplorerBarItem o()
		{
			return this.a;
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00004B70 File Offset: 0x00002D70
		private void b(ExplorerBarItem A_1)
		{
			this.a = A_1;
			if (A_1 != null)
			{
				base.Invalidate(A_1.Bounds);
			}
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00004B88 File Offset: 0x00002D88
		private ExplorerBarGroup p()
		{
			return this.a;
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00004B90 File Offset: 0x00002D90
		private void b(ExplorerBarGroup A_1)
		{
			this.a = A_1;
			if (A_1 != null)
			{
				Rectangle rc = A_1.c();
				rc.Inflate(1, 1);
				base.Invalidate(rc);
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000091 RID: 145 RVA: 0x00004BBE File Offset: 0x00002DBE
		// (set) Token: 0x06000092 RID: 146 RVA: 0x00004BC6 File Offset: 0x00002DC6
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		[DefaultValue(null)]
		public ExplorerBarItem SelectedItem
		{
			get
			{
				return this.b;
			}
			set
			{
				if (this.b != value)
				{
					if (this.b != null)
					{
						this.b.a = false;
					}
					this.b = value;
					if (this.b != null)
					{
						this.b.a = true;
					}
					base.Invalidate();
				}
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000093 RID: 147 RVA: 0x00004C06 File Offset: 0x00002E06
		// (set) Token: 0x06000094 RID: 148 RVA: 0x00004C0E File Offset: 0x00002E0E
		[Description("Indicates if the ExplorerBarItem appears selected when the user clicks on it.")]
		[Category("Behavior")]
		[DefaultValue(false)]
		public bool KeepSelection
		{
			get
			{
				return this.i;
			}
			set
			{
				if (this.i != value)
				{
					this.i = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000095 RID: 149 RVA: 0x00004C26 File Offset: 0x00002E26
		// (set) Token: 0x06000096 RID: 150 RVA: 0x00004C2E File Offset: 0x00002E2E
		[Category("Behavior")]
		[DefaultValue(10)]
		[Description("The space, in pixels, between columns of groups.")]
		public int ColumnSeparation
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
					if (this.i > 1)
					{
						this.m();
					}
				}
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000097 RID: 151 RVA: 0x00004C4F File Offset: 0x00002E4F
		// (set) Token: 0x06000098 RID: 152 RVA: 0x00004C57 File Offset: 0x00002E57
		[Category("Behavior")]
		[DefaultValue(-1)]
		[Description("The vertical space, in pixels, between groups.")]
		public int GroupSeparation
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
					this.m();
				}
			}
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00004C6F File Offset: 0x00002E6F
		private int q()
		{
			if (this.d != -1)
			{
				return this.d;
			}
			if (this.VisualStyle == VisualStyle.VS2005)
			{
				return 3;
			}
			return 10;
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x0600009A RID: 154 RVA: 0x00004C8E File Offset: 0x00002E8E
		// (set) Token: 0x0600009B RID: 155 RVA: 0x00004C96 File Offset: 0x00002E96
		[Description("The left margin for the ExplorerBar control.")]
		[Category("Layout")]
		[DefaultValue(-1)]
		public int LeftMargin
		{
			get
			{
				return this.e;
			}
			set
			{
				if (this.e != value)
				{
					this.e = value;
					this.m();
				}
			}
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00004CAE File Offset: 0x00002EAE
		private int r()
		{
			if (this.e >= 0)
			{
				return this.e;
			}
			if (this.VisualStyle == VisualStyle.VS2005)
			{
				return 2;
			}
			return 6;
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00004CCC File Offset: 0x00002ECC
		private int s()
		{
			if (this.f >= 0)
			{
				return this.f;
			}
			if (this.VisualStyle == VisualStyle.VS2005)
			{
				return 2;
			}
			return 6;
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00004CEA File Offset: 0x00002EEA
		private int t()
		{
			if (this.g >= 0)
			{
				return this.g;
			}
			if (this.VisualStyle == VisualStyle.VS2005)
			{
				return 2;
			}
			return 6;
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x0600009F RID: 159 RVA: 0x00004D08 File Offset: 0x00002F08
		// (set) Token: 0x060000A0 RID: 160 RVA: 0x00004D10 File Offset: 0x00002F10
		[Description("The left right for the ExplorerBar control.")]
		[Category("Layout")]
		[DefaultValue(-1)]
		public int RightMargin
		{
			get
			{
				return this.f;
			}
			set
			{
				if (this.f != value)
				{
					this.f = value;
					this.m();
				}
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000A1 RID: 161 RVA: 0x00004D28 File Offset: 0x00002F28
		// (set) Token: 0x060000A2 RID: 162 RVA: 0x00004D30 File Offset: 0x00002F30
		[DefaultValue(-1)]
		[Category("Layout")]
		[Description("The top margin for the ExplorerBar control.")]
		public int TopMargin
		{
			get
			{
				return this.g;
			}
			set
			{
				if (this.g != value)
				{
					this.g = value;
					this.m();
				}
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000A3 RID: 163 RVA: 0x00004D48 File Offset: 0x00002F48
		// (set) Token: 0x060000A4 RID: 164 RVA: 0x00004D50 File Offset: 0x00002F50
		[Description("Indicates whether an ampersand (&) is included in the text of the control.")]
		[Category("Behavior")]
		[DefaultValue(true)]
		public bool UseMnemonic
		{
			get
			{
				return this.j;
			}
			set
			{
				if (this.j != value)
				{
					this.j = value;
					this.m();
				}
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000A5 RID: 165 RVA: 0x00004D68 File Offset: 0x00002F68
		// (set) Token: 0x060000A6 RID: 166 RVA: 0x00004D88 File Offset: 0x00002F88
		[Description("Specifies whether the text rendering should be compatible with previous release of Windows Forms.")]
		public bool UseCompatibleTextRendering
		{
			get
			{
				if (this.a == null)
				{
					return VisualStyleManager.DefaultUseCompatibleTextRendering;
				}
				return this.a.Value;
			}
			set
			{
				if (this.a != value)
				{
					this.a = new bool?(value);
					this.m();
				}
			}
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00004DC9 File Offset: 0x00002FC9
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetUseCompatibleTextRendering()
		{
			if (this.a != null)
			{
				this.a = null;
				this.m();
			}
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00004DEA File Offset: 0x00002FEA
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeUseCompatibleTextRendering()
		{
			return this.a != null;
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00004DF8 File Offset: 0x00002FF8
		private void a(object A_1, MouseEventArgs A_2)
		{
			Point point = Cursor.Position;
			point = base.PointToClient(point);
			MouseEventArgs mouseEventArgs = new MouseEventArgs(A_2.Button, A_2.Clicks, point.X, point.Y, A_2.Delta);
			this.OnMouseDown(mouseEventArgs);
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00004E40 File Offset: 0x00003040
		private void b(object A_1, MouseEventArgs A_2)
		{
			Point point = Cursor.Position;
			point = base.PointToClient(point);
			MouseEventArgs mouseEventArgs = new MouseEventArgs(A_2.Button, A_2.Clicks, point.X, point.Y, A_2.Delta);
			this.OnMouseUp(mouseEventArgs);
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00004E88 File Offset: 0x00003088
		private void c(object A_1, MouseEventArgs A_2)
		{
			Point point = Cursor.Position;
			point = base.PointToClient(point);
			MouseEventArgs mouseEventArgs = new MouseEventArgs(A_2.Button, A_2.Clicks, point.X, point.Y, A_2.Delta);
			this.OnMouseMove(mouseEventArgs);
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00004ED0 File Offset: 0x000030D0
		private void b(object A_1, EventArgs A_2)
		{
			int num = 0;
			int num2 = 0;
			if (this.a.Visible)
			{
				num -= this.a.Width;
			}
			else
			{
				num += this.a.Width;
			}
			if (this.RightToLeft == RightToLeft.Yes)
			{
				if (this.a.Visible)
				{
					num2 += this.a.Width;
				}
				else
				{
					num2 -= this.a.Width;
				}
			}
			foreach (object obj in this.a)
			{
				ExplorerBarGroup explorerBarGroup = (ExplorerBarGroup)obj;
				if (explorerBarGroup.Visible)
				{
					Rectangle a_ = explorerBarGroup.c();
					a_.Width += num;
					a_.X += num2;
					explorerBarGroup.c(a_);
					foreach (object obj2 in explorerBarGroup.Items)
					{
						ExplorerBarItem explorerBarItem = (ExplorerBarItem)obj2;
						if (explorerBarGroup.Expanded && explorerBarItem.Visible)
						{
							a_ = explorerBarItem.Bounds;
							a_.Width += num;
							a_.X += num2;
							explorerBarItem.c(a_);
						}
					}
					a_ = explorerBarGroup.d();
					a_.Width += num;
					a_.X += num2;
					explorerBarGroup.d(a_);
				}
			}
			base.Invalidate(true);
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00005084 File Offset: 0x00003284
		public void EnsureVisible(ExplorerBarGroup group)
		{
			if (!this.g)
			{
				base.Update();
			}
			Rectangle rectangle = group.d();
			if (rectangle.IsEmpty)
			{
				rectangle = group.c();
			}
			if (group.c().Y < this.a.Top && this.j > 0)
			{
				int num = group.c().Y;
				int num2 = this.j;
				while (num < this.a.Top || this.j == 0)
				{
					num += 8;
					num2--;
				}
				this.j = num2;
				this.m();
				return;
			}
			if (rectangle.Bottom > this.a.Bottom)
			{
				int num3 = rectangle.Bottom;
				int num4 = this.j;
				while (num3 > this.a.Bottom || this.j == this.a.e())
				{
					num3 -= 8;
					num4++;
				}
				this.j = num4;
				this.m();
			}
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00005180 File Offset: 0x00003380
		public void EnsureVisible(ExplorerBarItem item)
		{
			if (!this.g)
			{
				base.Update();
			}
			if (item.Group != null && !item.Group.Expanded)
			{
				item.Group.Expanded = true;
				base.Update();
			}
			if (item.Bounds.Y < this.a.Top && this.j > 0)
			{
				int num = item.Bounds.Y;
				int num2 = this.j;
				while (num < this.a.Top || this.j == 0)
				{
					num += 8;
					num2--;
				}
				this.j = num2;
				this.m();
				return;
			}
			if (item.Bounds.Bottom > this.a.Bottom)
			{
				int num3 = item.Bounds.Bottom;
				int num4 = this.j;
				while (num3 > this.a.Bottom || this.j == this.a.e())
				{
					num3 -= 8;
					num4++;
				}
				this.j = num4;
				this.m();
			}
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00005298 File Offset: 0x00003498
		private void a(int A_1)
		{
			if (base.Created && base.ClientRectangle.Width > 0 && base.ClientRectangle.Height > 0)
			{
				if (A_1 < 0)
				{
					if (this.a.Visible)
					{
						JNSL jnsl = this.a;
						jnsl.d(jnsl.f() + 1);
						return;
					}
				}
				else if (A_1 > 0 && this.a.Visible)
				{
					JNSL jnsl2 = this.a;
					jnsl2.d(jnsl2.f() - 1);
				}
			}
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00005318 File Offset: 0x00003518
		protected override void OnMouseWheel(MouseEventArgs e)
		{
			base.OnMouseWheel(e);
			this.a(e.Delta);
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00005330 File Offset: 0x00003530
		bool IMessageFilter.PreFilterMessage(ref Message msg)
		{
			if (this.u() == null || !this.u().Enabled || !base.Enabled)
			{
				return false;
			}
			UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
			uipermission.Assert();
			try
			{
				if (this.u() != Form.ActiveForm && (Form.ActiveForm == null || Form.ActiveForm.ActiveMdiChild == null || Form.ActiveForm.ActiveMdiChild != this.u()))
				{
					return false;
				}
			}
			catch
			{
				return false;
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			if (msg.Msg == 256)
			{
				int num = this.a(msg.WParam);
				Shortcut shortcut = (Shortcut)num;
				if (Enum.IsDefined(typeof(Shortcut), shortcut) && this.a(shortcut))
				{
					return true;
				}
			}
			else if (msg.Msg == 260)
			{
				Shortcut shortcut2;
				if ((int)msg.WParam == 121)
				{
					int num2 = this.a(msg.WParam);
					shortcut2 = (Shortcut)num2;
				}
				else
				{
					shortcut2 = (Shortcut)262144 + (int)msg.WParam;
				}
				if (Enum.IsDefined(typeof(Shortcut), shortcut2) && this.a(shortcut2))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00005478 File Offset: 0x00003678
		private int a(IntPtr A_1)
		{
			int num = (int)A_1;
			if ((Control.ModifierKeys & Keys.Alt) != Keys.Alt)
			{
				if ((Control.ModifierKeys & Keys.Shift) == Keys.Shift)
				{
					num += 65536;
				}
				if ((Control.ModifierKeys & Keys.Control) == Keys.Control)
				{
					num += 131072;
				}
			}
			return num;
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x000054D4 File Offset: 0x000036D4
		private bool a(Shortcut A_1)
		{
			foreach (object obj in this.a)
			{
				ExplorerBarGroup explorerBarGroup = (ExplorerBarGroup)obj;
				if (explorerBarGroup.Enabled)
				{
					foreach (object obj2 in explorerBarGroup.Items)
					{
						ExplorerBarItem explorerBarItem = (ExplorerBarItem)obj2;
						if (explorerBarItem.Enabled && explorerBarItem.ItemType == ItemType.LinkButton && explorerBarItem.Shortcut == A_1)
						{
							explorerBarItem.InvokeOnClick();
							return true;
						}
					}
				}
			}
			return false;
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x000055A0 File Offset: 0x000037A0
		private void a(object A_1, ScrollEventArgs A_2)
		{
			this.c(A_1, EventArgs.Empty);
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x000055B0 File Offset: 0x000037B0
		private void c(object A_1, EventArgs A_2)
		{
			int num = (this.j - this.a.f()) * 8;
			this.j = this.a.f();
			foreach (object obj in this.a)
			{
				ExplorerBarGroup explorerBarGroup = (ExplorerBarGroup)obj;
				if (explorerBarGroup.Visible)
				{
					Rectangle a_ = explorerBarGroup.c();
					a_.Y += num;
					explorerBarGroup.c(a_);
					foreach (object obj2 in explorerBarGroup.Items)
					{
						ExplorerBarItem explorerBarItem = (ExplorerBarItem)obj2;
						if (explorerBarGroup.Expanded && explorerBarItem.Visible)
						{
							a_ = explorerBarItem.Bounds;
							a_.Y += num;
							explorerBarItem.c(a_);
						}
					}
					a_ = explorerBarGroup.d();
					a_.Y += num;
					explorerBarGroup.d(a_);
				}
			}
			base.Invalidate(true);
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x000056F8 File Offset: 0x000038F8
		internal void c(ExplorerBarItem A_1)
		{
			if (A_1.ContainerControl != null && base.Controls.Contains(A_1.ContainerControl))
			{
				base.Controls.Remove(A_1.ContainerControl);
			}
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00005728 File Offset: 0x00003928
		internal void d(ExplorerBarItem A_1)
		{
			if (!A_1.Container)
			{
				if (A_1.ContainerControl != null)
				{
					A_1.ContainerControl.Dispose();
					A_1.ContainerControl = null;
					return;
				}
			}
			else
			{
				if (A_1.ContainerControl == null)
				{
					ExplorerBarContainerControl explorerBarContainerControl = new ExplorerBarContainerControl(this, A_1);
					A_1.ContainerControl = explorerBarContainerControl;
					explorerBarContainerControl.e = false;
					explorerBarContainerControl.Bounds = Rectangle.Empty;
					explorerBarContainerControl.e = true;
					if (base.Container != null)
					{
						base.Container.Add(explorerBarContainerControl);
					}
					base.Controls.Add(explorerBarContainerControl);
					return;
				}
				if (A_1.ContainerControl.d == null)
				{
					A_1.ContainerControl.d = A_1;
					A_1.ContainerControl.b = this;
				}
			}
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x000057D4 File Offset: 0x000039D4
		private void d(object A_1, EventArgs A_2)
		{
			ExplorerBarContainerControl explorerBarContainerControl = A_1 as ExplorerBarContainerControl;
			if (explorerBarContainerControl.Item != null)
			{
				this.ActiveItem = explorerBarContainerControl.Item;
			}
			else if (explorerBarContainerControl.Group != null)
			{
				this.ActiveGroup = explorerBarContainerControl.Group;
			}
			this.d = true;
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x0000581C File Offset: 0x00003A1C
		private void e(object A_1, EventArgs A_2)
		{
			ExplorerBarContainerControl explorerBarContainerControl = A_1 as ExplorerBarContainerControl;
			if (explorerBarContainerControl.Item != null)
			{
				if (explorerBarContainerControl.Item == this.ActiveItem)
				{
					this.ActiveItem = null;
					return;
				}
			}
			else if (explorerBarContainerControl.Group != null && this.c == explorerBarContainerControl.c)
			{
				this.ActiveGroup = null;
			}
		}

		// Token: 0x060000BA RID: 186 RVA: 0x0000586C File Offset: 0x00003A6C
		internal void c(ExplorerBarGroup A_1)
		{
			if (!A_1.Container)
			{
				if (A_1.ContainerControl != null)
				{
					A_1.ContainerControl.Dispose();
					A_1.ContainerControl = null;
				}
			}
			else if (A_1.ContainerControl == null)
			{
				ExplorerBarContainerControl explorerBarContainerControl = new ExplorerBarContainerControl(this, A_1);
				A_1.ContainerControl = explorerBarContainerControl;
				explorerBarContainerControl.e = false;
				explorerBarContainerControl.Bounds = Rectangle.Empty;
				explorerBarContainerControl.e = true;
				if (base.Container != null)
				{
					base.Container.Add(explorerBarContainerControl);
				}
				base.Controls.Add(explorerBarContainerControl);
			}
			else if (A_1.ContainerControl.c == null)
			{
				A_1.ContainerControl.c = A_1;
				A_1.ContainerControl.b = this;
			}
			this.m();
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00005920 File Offset: 0x00003B20
		private bool a(bool A_1)
		{
			this.d = true;
			int num = -1;
			ExplorerBarGroup group;
			if (this.c != null)
			{
				if (this.ActiveItem.ContainerControl != null)
				{
					Control control = this.a(this.u().ActiveControl);
					if (!this.ActiveItem.ContainerControl.Controls.Contains(control))
					{
						return false;
					}
					if (this.ActiveItem.ContainerControl.SelectNextControl(control, false, true, true, false))
					{
						return true;
					}
				}
				group = this.c.Group;
				num = this.c.Index - 1;
			}
			else
			{
				if (this.c == null)
				{
					return false;
				}
				group = this.c;
				if (this.ActiveGroup.ContainerControl != null)
				{
					Control control2 = this.a(this.u().ActiveControl);
					if (!this.ActiveGroup.ContainerControl.Controls.Contains(control2))
					{
						return false;
					}
					if (this.ActiveGroup.ContainerControl.SelectNextControl(control2, false, true, true, false))
					{
						return true;
					}
				}
			}
			if (group != null)
			{
				if (group.Expanded)
				{
					for (int i = num; i >= 0; i--)
					{
						ExplorerBarItem explorerBarItem = group.Items[i];
						if ((explorerBarItem.ItemType == ItemType.LinkButton || explorerBarItem.Container) && explorerBarItem.Enabled && explorerBarItem.Visible)
						{
							this.ActiveItem = explorerBarItem;
							return true;
						}
					}
					if (this.c == null)
					{
						this.ActiveGroup = group;
						base.Focus();
						return true;
					}
				}
				for (int j = group.d - 1; j >= 0; j--)
				{
					ExplorerBarGroup explorerBarGroup = this.Groups[j];
					if (explorerBarGroup.Visible && explorerBarGroup.Enabled)
					{
						if (explorerBarGroup.Expanded)
						{
							for (int k = explorerBarGroup.Items.Count - 1; k >= 0; k--)
							{
								ExplorerBarItem explorerBarItem2 = explorerBarGroup.Items[k];
								if ((explorerBarItem2.Container || explorerBarItem2.ItemType == ItemType.LinkButton) && explorerBarItem2.Enabled && explorerBarItem2.Visible)
								{
									this.ActiveItem = explorerBarItem2;
									return true;
								}
							}
						}
						this.ActiveGroup = explorerBarGroup;
						base.Focus();
						return true;
					}
				}
				if (A_1)
				{
					for (int l = this.Groups.Count - 1; l >= group.Index; l--)
					{
						ExplorerBarGroup explorerBarGroup2 = this.Groups[l];
						if (explorerBarGroup2.Visible && explorerBarGroup2.Enabled)
						{
							if (explorerBarGroup2.Expanded)
							{
								for (int m = explorerBarGroup2.Items.Count - 1; m >= 0; m--)
								{
									ExplorerBarItem explorerBarItem3 = explorerBarGroup2.Items[m];
									if ((explorerBarItem3.Container || explorerBarItem3.ItemType == ItemType.LinkButton) && explorerBarItem3.Enabled && explorerBarItem3.Visible)
									{
										this.ActiveItem = explorerBarItem3;
										return true;
									}
								}
							}
							this.ActiveGroup = explorerBarGroup2;
							base.Focus();
							return true;
						}
					}
				}
			}
			return false;
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00005BFC File Offset: 0x00003DFC
		private bool b(bool A_1)
		{
			int num = 0;
			this.d = true;
			ExplorerBarGroup group;
			if (this.c != null)
			{
				if (this.ActiveItem.ContainerControl != null)
				{
					Control ctl = this.a(this.u().ActiveControl);
					if (this.ActiveItem.ContainerControl.SelectNextControl(ctl, true, true, true, false))
					{
						return true;
					}
				}
				group = this.c.Group;
				num = this.c.Index + 1;
			}
			else
			{
				if (this.c == null)
				{
					return false;
				}
				group = this.c;
				if (this.ActiveGroup.ContainerControl != null)
				{
					Control ctl2 = this.a(this.u().ActiveControl);
					if (this.ActiveGroup.ContainerControl.SelectNextControl(ctl2, true, true, true, false))
					{
						return true;
					}
				}
			}
			if (group != null)
			{
				if (group.Expanded)
				{
					for (int i = num; i < group.Items.Count; i++)
					{
						ExplorerBarItem explorerBarItem = group.Items[i];
						if ((explorerBarItem.Container || explorerBarItem.ItemType == ItemType.LinkButton) && explorerBarItem.Enabled && explorerBarItem.Visible)
						{
							this.ActiveItem = explorerBarItem;
							return true;
						}
					}
				}
				for (int j = group.d + 1; j < this.Groups.Count; j++)
				{
					ExplorerBarGroup explorerBarGroup = this.Groups[j];
					if (explorerBarGroup.Visible && explorerBarGroup.Enabled)
					{
						this.ActiveGroup = explorerBarGroup;
						base.Focus();
						return true;
					}
				}
				if (A_1)
				{
					for (int k = 0; k < group.Index; k++)
					{
						ExplorerBarGroup explorerBarGroup2 = this.Groups[k];
						if (explorerBarGroup2.Visible && explorerBarGroup2.Enabled)
						{
							this.ActiveGroup = explorerBarGroup2;
							base.Focus();
							return true;
						}
					}
				}
			}
			return false;
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00005DBC File Offset: 0x00003FBC
		protected override bool IsInputKey(Keys keyData)
		{
			if (this.ActiveGroup != null)
			{
				switch (keyData)
				{
				case Keys.Left:
				case Keys.Up:
				case Keys.Right:
				case Keys.Down:
					return false;
				}
			}
			return base.IsInputKey(keyData);
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00005DF8 File Offset: 0x00003FF8
		protected override void OnKeyDown(KeyEventArgs e)
		{
			base.OnKeyDown(e);
			if (e.Handled)
			{
				return;
			}
			Keys keyData = e.KeyData;
			if (keyData != Keys.Return)
			{
				switch (keyData)
				{
				case Keys.Space:
					break;
				case Keys.Prior:
					if (this.a != null && this.a.Visible)
					{
						JNSL jnsl = this.a;
						jnsl.d(jnsl.f() - this.a.c());
						return;
					}
					return;
				case Keys.Next:
					if (this.a != null && this.a.Visible)
					{
						JNSL jnsl2 = this.a;
						jnsl2.d(jnsl2.f() + this.a.c());
						return;
					}
					return;
				default:
					return;
				}
			}
			if (this.c != null)
			{
				this.c.InvokeOnClick();
			}
			if (this.c != null && this.c.Expandable && this.c.Enabled && this.c.ShowGroupCaption)
			{
				this.c.Expanded = !this.c.Expanded;
			}
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00005F04 File Offset: 0x00004104
		private Control a(Control A_1)
		{
			Control control = A_1;
			while (control is IContainerControl && ((IContainerControl)control).ActiveControl != null)
			{
				control = ((IContainerControl)control).ActiveControl;
			}
			return control;
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00005F38 File Offset: 0x00004138
		[UIPermission(SecurityAction.LinkDemand, Window = UIPermissionWindow.AllWindows)]
		protected override bool ProcessDialogKey(Keys keyData)
		{
			if (base.ContainsFocus)
			{
				if (keyData <= Keys.Return)
				{
					if (keyData != Keys.Tab)
					{
						if (keyData != Keys.Return)
						{
							goto IL_B7;
						}
					}
					else
					{
						if (this.b(false))
						{
							return true;
						}
						goto IL_B7;
					}
				}
				else if (keyData != Keys.Space)
				{
					switch (keyData)
					{
					case Keys.Up:
						if (this.a(true))
						{
							return true;
						}
						goto IL_B7;
					case Keys.Right:
						goto IL_B7;
					case Keys.Down:
						if (this.b(true))
						{
							return true;
						}
						goto IL_B7;
					default:
						if (keyData != (Keys.LButton | Keys.Back | Keys.Shift))
						{
							goto IL_B7;
						}
						if (this.a(false))
						{
							return true;
						}
						goto IL_B7;
					}
				}
				if (this.c != null && this.c == null && this.Focused)
				{
					GroupEventArgs groupEventArgs = new GroupEventArgs(this.c);
					this.OnGroupClick(groupEventArgs);
					this.c.Expanded = !this.c.Expanded;
					return true;
				}
			}
			IL_B7:
			return base.ProcessDialogKey(keyData);
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00006004 File Offset: 0x00004204
		protected override void OnControlRemoved(ControlEventArgs e)
		{
			base.OnControlRemoved(e);
			if (e.Control.GetType() == typeof(ExplorerBarContainerControl))
			{
				ExplorerBarContainerControl explorerBarContainerControl = (ExplorerBarContainerControl)e.Control;
				explorerBarContainerControl.Enter -= this.d;
				explorerBarContainerControl.Leave -= this.e;
				if (explorerBarContainerControl.c != null && explorerBarContainerControl.c.Container)
				{
					explorerBarContainerControl.c.Container = false;
					this.m();
					return;
				}
				if (explorerBarContainerControl.d != null && explorerBarContainerControl.d.f)
				{
					explorerBarContainerControl.d.Container = false;
					this.m();
				}
			}
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x000060AE File Offset: 0x000042AE
		protected override void OnLostFocus(EventArgs e)
		{
			base.OnLostFocus(e);
			this.d = false;
			if (this.ActiveGroup != null || this.ActiveItem != null)
			{
				base.Invalidate();
			}
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x000060D4 File Offset: 0x000042D4
		protected override void OnRightToLeftChanged(EventArgs e)
		{
			foreach (object obj in this.a)
			{
				ExplorerBarGroup explorerBarGroup = (ExplorerBarGroup)obj;
				explorerBarGroup.c(Rectangle.Empty);
			}
			this.m();
			base.OnRightToLeftChanged(e);
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00006140 File Offset: 0x00004340
		protected override void OnGotFocus(EventArgs e)
		{
			base.OnGotFocus(e);
			if (this.ActiveGroup != null || this.ActiveItem != null)
			{
				base.Invalidate();
			}
			else if (this.s && this.ShowFocusRectangle && this.Groups.Count > 0)
			{
				this.ActiveGroup = this.a[0];
				base.Invalidate();
			}
			this.s = true;
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x000061A9 File Offset: 0x000043A9
		protected override void Select(bool directed, bool forward)
		{
			base.Select(directed, forward);
			if (this.ShowFocusRectangle && this.Groups.Count > 0)
			{
				this.ActiveGroup = this.Groups[0];
				this.d = true;
			}
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x000061E4 File Offset: 0x000043E4
		protected override void OnParentChanged(EventArgs e)
		{
			base.OnParentChanged(e);
			UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
			uipermission.Assert();
			try
			{
				this.a(base.FindForm());
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x0000622C File Offset: 0x0000442C
		protected override void OnParentVisibleChanged(EventArgs e)
		{
			base.OnParentVisibleChanged(e);
			if (this.u() != null)
			{
				UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
				uipermission.Assert();
				try
				{
					this.a(base.FindForm());
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
			}
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x0000627C File Offset: 0x0000447C
		private Form u()
		{
			if (this.a == null)
			{
				UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
				uipermission.Assert();
				try
				{
					return base.FindForm();
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
			}
			return this.a;
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x000062C8 File Offset: 0x000044C8
		private void a(Form A_1)
		{
			if (this.a != A_1)
			{
				if (this.a != null)
				{
					this.a.Activated -= this.f;
					this.a.Deactivate -= this.f;
					SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
					securityPermission.Assert();
					try
					{
						Application.RemoveMessageFilter(this);
					}
					catch
					{
					}
					finally
					{
						CodeAccessPermission.RevertAssert();
					}
				}
				this.a = A_1;
				if (this.a != null)
				{
					this.a.Activated += this.f;
					this.a.Deactivate += this.f;
					SecurityPermission securityPermission2 = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
					securityPermission2.Assert();
					try
					{
						Application.AddMessageFilter(this);
					}
					finally
					{
						CodeAccessPermission.RevertAssert();
					}
				}
			}
		}

		// Token: 0x060000CA RID: 202 RVA: 0x000063B8 File Offset: 0x000045B8
		private void f(object A_1, EventArgs A_2)
		{
			if (this.ActiveGroup != null)
			{
				base.Invalidate();
			}
		}

		// Token: 0x060000CB RID: 203 RVA: 0x000063C8 File Offset: 0x000045C8
		protected override void OnControlAdded(ControlEventArgs e)
		{
			base.OnControlAdded(e);
			if (e.Control.GetType() == typeof(ExplorerBarContainerControl))
			{
				ExplorerBarContainerControl explorerBarContainerControl = (ExplorerBarContainerControl)e.Control;
				explorerBarContainerControl.b = this;
				explorerBarContainerControl.Enter += this.d;
				explorerBarContainerControl.Leave += this.e;
			}
		}

		// Token: 0x060000CC RID: 204 RVA: 0x0000642C File Offset: 0x0000462C
		private bool a(string A_1)
		{
			int num = A_1.IndexOf('&');
			return num != -1;
		}

		// Token: 0x060000CD RID: 205 RVA: 0x0000644C File Offset: 0x0000464C
		private char b(string A_1)
		{
			int num = A_1.IndexOf('&');
			char result = '0';
			if (num != -1 && num < A_1.Length - 1)
			{
				result = A_1[num + 1];
			}
			return result;
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00006480 File Offset: 0x00004680
		[UIPermission(SecurityAction.LinkDemand, Window = UIPermissionWindow.AllWindows)]
		protected override bool ProcessMnemonic(char charCode)
		{
			if (base.Enabled && base.Visible)
			{
				foreach (object obj in this.Groups)
				{
					ExplorerBarGroup explorerBarGroup = (ExplorerBarGroup)obj;
					if (explorerBarGroup.Visible && explorerBarGroup.Enabled && explorerBarGroup.ShowGroupCaption)
					{
						if (this.a(explorerBarGroup.Text))
						{
							char c = char.ToLower(this.b(explorerBarGroup.Text));
							if (charCode == c)
							{
								GroupEventArgs groupEventArgs = new GroupEventArgs(explorerBarGroup);
								if (explorerBarGroup.Expandable)
								{
									explorerBarGroup.Expanded = !explorerBarGroup.Expanded;
								}
								this.OnGroupClick(groupEventArgs);
								return true;
							}
						}
						foreach (object obj2 in explorerBarGroup.Items)
						{
							ExplorerBarItem explorerBarItem = (ExplorerBarItem)obj2;
							if (explorerBarItem.Enabled && explorerBarItem.Group.Enabled && explorerBarItem.Visible && this.a(explorerBarItem.Text))
							{
								char c2 = char.ToLower(this.b(explorerBarItem.Text));
								if (charCode == c2)
								{
									explorerBarItem.InvokeOnClick();
									return true;
								}
							}
						}
					}
				}
			}
			return base.ProcessMnemonic(charCode);
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00006620 File Offset: 0x00004820
		private void a(Graphics A_1, int A_2)
		{
			int num = this.i;
			int num2 = 0;
			foreach (object obj in this.a)
			{
				ExplorerBarGroup explorerBarGroup = (ExplorerBarGroup)obj;
				if (explorerBarGroup.Visible)
				{
					num2 += explorerBarGroup.ColumnSpan;
				}
			}
			if (num2 < num)
			{
				num = num2;
			}
			if (num == 0)
			{
				num = 1;
			}
			int num3 = (A_2 - (num - 1) * this.c) / num;
			if (num3 < 0)
			{
				num3 = 0;
			}
			ExplorerBarFormatStyle explorerBarFormatStyle = new ExplorerBarFormatStyle(this.b);
			ExplorerBarFormatStyle explorerBarFormatStyle2 = new ExplorerBarFormatStyle(this.d);
			this.l = false;
			int[] array = new int[num];
			int num4 = this.a.Top + this.t() - this.j * 8;
			for (int i = 0; i < num; i++)
			{
				array.SetValue(num4, i);
			}
			int num5 = num4;
			int num6 = 1;
			int num7 = this.a.Left + this.r();
			int num8 = A_2 - (num - 1) * this.c - num3 * num;
			int num9 = 1;
			int num10 = num3;
			bool flag = false;
			int num15;
			foreach (object obj2 in this.a)
			{
				ExplorerBarGroup explorerBarGroup2 = (ExplorerBarGroup)obj2;
				num3 = num10;
				if (explorerBarGroup2.Visible)
				{
					flag = false;
					int num11 = 0;
					int num12 = 0;
					int num13 = 0;
					int num14 = 0;
					if (num6 > num)
					{
						num6 = 1;
						num3 -= num8;
					}
					else if (num6 == num)
					{
						num3 += num8;
					}
					if (num6 == 1)
					{
						num7 = this.a.Left + this.r();
					}
					else
					{
						num7 += (num3 + this.c) * num9 - num9;
					}
					ExplorerBarFormatStyle explorerBarFormatStyle3 = explorerBarFormatStyle.a(explorerBarGroup2.StateStyles.FormatStyle);
					if (explorerBarGroup2.ColumnSpan == 0)
					{
						num9 = num - (num6 - 1);
					}
					else if (explorerBarGroup2.ColumnSpan > num - (num6 - 1))
					{
						num9 = num - (num6 - 1);
					}
					else
					{
						num9 = explorerBarGroup2.ColumnSpan;
					}
					if (num9 > 1)
					{
						this.n = true;
					}
					num15 = num5;
					for (int j = 0; j < num9; j++)
					{
						num4 = array[num6 + j - 1];
						if (num4 > num15)
						{
							num15 = num4;
						}
					}
					explorerBarGroup2.j = num6;
					num4 = num15;
					num3 = num10 * num9;
					if (num9 > 1)
					{
						num3 += (num9 - 1) * this.c;
					}
					int num16 = explorerBarGroup2.HeaderHeight;
					if (!explorerBarGroup2.ShowGroupCaption)
					{
						num16 = 0;
					}
					if (num16 < 0)
					{
						num16 = this.a(A_1, explorerBarGroup2, explorerBarFormatStyle3);
					}
					if (explorerBarFormatStyle3 != explorerBarFormatStyle)
					{
						explorerBarFormatStyle3.d();
					}
					Rectangle a_ = new Rectangle(num7, num4, num3, num16);
					explorerBarGroup2.c(a_);
					num4 += num16;
					if (explorerBarGroup2.Container)
					{
						this.l = true;
						flag = true;
						if (explorerBarGroup2.ContainerControl == null)
						{
							this.c(explorerBarGroup2);
						}
						ExplorerBarContainerControl containerControl = explorerBarGroup2.ContainerControl;
						if (containerControl.b == null)
						{
							containerControl.b = this;
							containerControl.c = explorerBarGroup2;
						}
						if (explorerBarGroup2.Expanded)
						{
							int num17 = explorerBarGroup2.ContainerHeight;
							containerControl.Visible = true;
							if (num17 < 0)
							{
								num17 = 100;
								explorerBarGroup2.ContainerHeight = 100;
							}
							Rectangle a_2 = new Rectangle(num7, num4, num3, num17);
							explorerBarGroup2.d(a_2);
							containerControl.Visible = true;
							containerControl.Enabled = explorerBarGroup2.Enabled;
							num4 += num17;
						}
						else
						{
							containerControl.Visible = false;
							explorerBarGroup2.d(Rectangle.Empty);
						}
						foreach (object obj3 in explorerBarGroup2.Items)
						{
							ExplorerBarItem explorerBarItem = (ExplorerBarItem)obj3;
							if (explorerBarItem.Container)
							{
								explorerBarItem.c(Rectangle.Empty);
								if (explorerBarItem.ContainerControl != null)
								{
									explorerBarItem.ContainerControl.Visible = false;
								}
							}
						}
						num4 += this.q();
						for (int k = 0; k < num9; k++)
						{
							array.SetValue(num4, num6 + k - 1);
						}
					}
					else
					{
						if (this.d(explorerBarGroup2))
						{
							VisualStyle visualStyle = this.b(ExplorerArea.Items);
							if (visualStyle == VisualStyle.Office2003)
							{
								num11 = 1;
								num12 = 1;
								num13 = 2;
								num14 = 2;
							}
							else
							{
								num11 = 0;
								num12 = 1;
								num13 = 2;
								num14 = 1;
							}
						}
						foreach (object obj4 in explorerBarGroup2.Items)
						{
							ExplorerBarItem explorerBarItem2 = (ExplorerBarItem)obj4;
							if (explorerBarGroup2.Expanded && explorerBarItem2.Visible)
							{
								flag = true;
								if (explorerBarItem2.Container)
								{
									this.l = true;
									if (explorerBarItem2.ContainerControl == null)
									{
										this.d(explorerBarItem2);
									}
									ExplorerBarContainerControl containerControl2 = explorerBarItem2.ContainerControl;
									if (containerControl2.b == null)
									{
										containerControl2.b = this;
										containerControl2.d = explorerBarItem2;
									}
									int num18 = explorerBarItem2.ContainerHeight;
									containerControl2.Visible = true;
									if (num18 < 0)
									{
										num18 = 24;
										explorerBarItem2.ContainerHeight = 24;
									}
									Rectangle a_3 = new Rectangle(num7 + num12, num4 + num11, num3 - num13, num18);
									explorerBarItem2.c(a_3);
									if (!containerControl2.Visible)
									{
										containerControl2.Visible = true;
									}
									containerControl2.Enabled = explorerBarItem2.Enabled;
									num4 += num18;
								}
								else
								{
									ExplorerBarFormatStyle explorerBarFormatStyle4 = explorerBarFormatStyle2.a(explorerBarGroup2.StateStyles.FormatStyle);
									ExplorerBarFormatStyle a_4 = explorerBarFormatStyle4.a(explorerBarItem2.StateStyles.FormatStyle);
									int num19 = explorerBarItem2.Height;
									if (num19 < 0)
									{
										num19 = this.a(A_1, explorerBarItem2, a_4, num3, this.d(explorerBarGroup2));
									}
									Rectangle a_5 = new Rectangle(num7 + num12, num4 + num11, num3 - num13, num19);
									explorerBarItem2.c(a_5);
									num4 += num19;
									explorerBarFormatStyle4.d();
								}
							}
							else
							{
								explorerBarItem2.c(Rectangle.Empty);
								if (explorerBarItem2.ContainerControl != null)
								{
									explorerBarItem2.ContainerControl.Visible = false;
									this.l = true;
								}
							}
						}
						num4 += num14;
						explorerBarGroup2.d(new Rectangle(num7, explorerBarGroup2.c().Bottom, num3, num4 - explorerBarGroup2.c().Bottom));
						if (explorerBarGroup2.d().Height > 1 || explorerBarGroup2.c().Height != 0)
						{
							num4 += this.q();
						}
						if (!flag)
						{
							explorerBarGroup2.d(Rectangle.Empty);
						}
						for (int l = 0; l < num9; l++)
						{
							array.SetValue(num4, num6 + l - 1);
						}
					}
					num6 += num9;
				}
				else
				{
					explorerBarGroup2.c(Rectangle.Empty);
					explorerBarGroup2.d(Rectangle.Empty);
					if (explorerBarGroup2.ContainerControl != null)
					{
						explorerBarGroup2.ContainerControl.Visible = false;
					}
					foreach (object obj5 in explorerBarGroup2.Items)
					{
						ExplorerBarItem explorerBarItem3 = (ExplorerBarItem)obj5;
						explorerBarItem3.c(Rectangle.Empty);
						if (explorerBarItem3.ContainerControl != null)
						{
							explorerBarItem3.ContainerControl.Visible = false;
						}
					}
				}
			}
			num15 = 0;
			for (int m = 0; m < num; m++)
			{
				num4 = array[m];
				if (num4 > num15)
				{
					num15 = num4;
				}
			}
			this.b = 30;
			num4 = num15;
			explorerBarFormatStyle.d();
			this.g = true;
			num4 -= this.q();
			num4 += this.j * 8;
			this.h = num4;
			if (num4 < this.a.Bottom)
			{
				num4 = this.a.Bottom;
			}
			int num20 = this.a.Height / 8;
			int num21 = num4 / 8 - 1;
			if (num21 == num20 && num4 > this.a.Bottom)
			{
				num21++;
			}
			this.a(0, num21, num20, this.j);
			if (num20 >= num21)
			{
				this.a.Enabled = false;
			}
			else
			{
				this.a.Enabled = true;
			}
			if (this.a != VerticalScrollBar.Never)
			{
				if (!this.a.Enabled && this.a == VerticalScrollBar.Automatic)
				{
					if (!this.a.Visible)
					{
						this.a.Visible = false;
						return;
					}
					this.a.Visible = false;
					if (!this.o && !this.a.Visible)
					{
						if (this.h)
						{
							this.b = 30 + this.a.Width + 1;
						}
						this.a(A_1);
						return;
					}
				}
				else if (!this.a.Visible)
				{
					this.a.Visible = true;
					if (!this.o && this.a.Visible)
					{
						if (this.h)
						{
							this.b = 30;
						}
						this.a(A_1);
						return;
					}
				}
				else
				{
					this.a.Visible = true;
				}
				return;
			}
			if (this.a.Visible)
			{
				this.a.Visible = false;
				this.m();
				return;
			}
			this.a.Visible = false;
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000D0 RID: 208 RVA: 0x00006FC8 File Offset: 0x000051C8
		[Browsable(false)]
		[DefaultValue(0)]
		public int InnerHeight
		{
			get
			{
				if (base.DesignMode)
				{
					return 0;
				}
				if (!this.g)
				{
					using (Graphics graphics = base.CreateGraphics())
					{
						this.a(graphics);
					}
				}
				return this.h;
			}
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x00007018 File Offset: 0x00005218
		private void a(Graphics A_1)
		{
			this.h = false;
			this.n = false;
			this.l = false;
			this.n();
			if (this.a == null)
			{
				this.a = new JNSN(this);
			}
			if (!base.Controls.Contains(this.a))
			{
				base.Controls.Add(this.a);
			}
			this.a.a = this.a;
			this.a.Bounds = base.ClientRectangle;
			this.a.Visible = (this.a != 0);
			long num = DateTime.Now.Ticks;
			int verticalScrollBarArrowHeight = SystemInformation.VerticalScrollBarArrowHeight;
			if (this.RightToLeft == RightToLeft.No)
			{
				this.a.SetBounds(this.a.Right - verticalScrollBarArrowHeight, this.a.Top, verticalScrollBarArrowHeight, this.a.Height);
			}
			else
			{
				this.a.SetBounds(this.a.Left, this.a.Top, verticalScrollBarArrowHeight, this.a.Height);
			}
			int num2 = this.a.Top + this.t() - this.j * 8;
			int num3 = this.a.Left + this.r();
			int num4 = 0;
			if (this.a.Visible)
			{
				num4 = this.a.Width - this.r() - this.s() - verticalScrollBarArrowHeight;
				if (this.RightToLeft == RightToLeft.Yes)
				{
					num3 += verticalScrollBarArrowHeight;
				}
			}
			else
			{
				num4 = this.a.Width - this.r() - this.s();
			}
			if (this.i != 1 && this.a.Count > 0)
			{
				this.a(A_1, num4);
				return;
			}
			ExplorerBarFormatStyle explorerBarFormatStyle = new ExplorerBarFormatStyle(this.b.FormatStyle);
			ExplorerBarFormatStyle explorerBarFormatStyle2 = new ExplorerBarFormatStyle(this.a.FormatStyle);
			bool flag = false;
			foreach (object obj in this.a)
			{
				ExplorerBarGroup explorerBarGroup = (ExplorerBarGroup)obj;
				if (explorerBarGroup.Visible)
				{
					flag = false;
					ExplorerBarFormatStyle explorerBarFormatStyle3 = explorerBarFormatStyle.a(explorerBarGroup.StateStyles.FormatStyle);
					int num5 = explorerBarGroup.HeaderHeight;
					if (!explorerBarGroup.ShowGroupCaption)
					{
						num5 = 0;
					}
					if (num5 < 0)
					{
						num5 = this.a(A_1, explorerBarGroup, explorerBarFormatStyle3);
					}
					if (explorerBarFormatStyle3 != explorerBarFormatStyle)
					{
						explorerBarFormatStyle3.d();
					}
					Rectangle a_ = new Rectangle(num3, num2, num4, num5);
					explorerBarGroup.c(a_);
					num2 += num5;
					int num6 = 0;
					int num7 = 0;
					int num8 = 0;
					int num9 = 0;
					if (explorerBarGroup.Container)
					{
						this.l = true;
						flag = true;
						if (explorerBarGroup.ContainerControl == null)
						{
							this.c(explorerBarGroup);
						}
						ExplorerBarContainerControl containerControl = explorerBarGroup.ContainerControl;
						if (containerControl.b == null)
						{
							containerControl.b = this;
							containerControl.c = explorerBarGroup;
						}
						if (explorerBarGroup.Expanded)
						{
							int num10 = explorerBarGroup.ContainerHeight;
							containerControl.Visible = true;
							if (num10 < 0)
							{
								num10 = 100;
								explorerBarGroup.ContainerHeight = 100;
							}
							Rectangle a_2 = new Rectangle(num3, num2, num4, num10);
							explorerBarGroup.d(a_2);
							if (!containerControl.Visible)
							{
								containerControl.Visible = true;
							}
							containerControl.Enabled = explorerBarGroup.Enabled;
							num2 += num10;
						}
						else
						{
							containerControl.Visible = false;
							explorerBarGroup.d(Rectangle.Empty);
						}
						foreach (object obj2 in explorerBarGroup.Items)
						{
							ExplorerBarItem explorerBarItem = (ExplorerBarItem)obj2;
							if (explorerBarItem.Container)
							{
								explorerBarItem.c(Rectangle.Empty);
								if (explorerBarItem.ContainerControl != null)
								{
									explorerBarItem.ContainerControl.Visible = false;
								}
							}
						}
						num2 += this.q();
					}
					else
					{
						if (this.d(explorerBarGroup))
						{
							VisualStyle visualStyle = this.b(ExplorerArea.Items);
							if (visualStyle == VisualStyle.Office2003)
							{
								num6 = 1;
								num7 = 1;
								num8 = 2;
								num9 = 2;
							}
							else if (visualStyle == VisualStyle.Standard)
							{
								num6 = 0;
								num7 = 1;
								num8 = 1;
								num9 = 2;
								if (!explorerBarGroup.ShowGroupCaption || explorerBarGroup.HeaderHeight == 0)
								{
									num6++;
									num8++;
								}
							}
						}
						foreach (object obj3 in explorerBarGroup.Items)
						{
							ExplorerBarItem explorerBarItem2 = (ExplorerBarItem)obj3;
							if (explorerBarGroup.Expanded && explorerBarItem2.Visible)
							{
								flag = true;
								if (explorerBarItem2.Container)
								{
									this.l = true;
									if (explorerBarItem2.ContainerControl == null)
									{
										this.d(explorerBarItem2);
									}
									ExplorerBarContainerControl containerControl2 = explorerBarItem2.ContainerControl;
									if (containerControl2.b == null)
									{
										containerControl2.b = this;
										containerControl2.d = explorerBarItem2;
									}
									int num11 = explorerBarItem2.ContainerHeight;
									containerControl2.Visible = true;
									if (num11 < 0)
									{
										num11 = 24;
										explorerBarItem2.ContainerHeight = 24;
									}
									Rectangle a_3 = new Rectangle(num3 + num7, num2 + num6, num4 - num9, num11);
									explorerBarItem2.c(a_3);
									if (!containerControl2.Visible)
									{
										containerControl2.Visible = true;
									}
									containerControl2.Enabled = explorerBarItem2.Enabled;
									num2 += num11;
								}
								else
								{
									ExplorerBarFormatStyle explorerBarFormatStyle4 = explorerBarFormatStyle2.a(explorerBarGroup.StateStyles.FormatStyle);
									ExplorerBarFormatStyle a_4 = explorerBarFormatStyle4.a(explorerBarItem2.StateStyles.FormatStyle);
									int num12 = explorerBarItem2.Height;
									if (num12 < 0)
									{
										num12 = this.a(A_1, explorerBarItem2, a_4, num4, this.d(explorerBarGroup));
									}
									Rectangle a_5 = new Rectangle(num3 + num7, num2 + num6, num4 - num9, num12);
									explorerBarItem2.c(a_5);
									num2 += num12;
									explorerBarFormatStyle4.d();
								}
							}
							else
							{
								explorerBarItem2.c(Rectangle.Empty);
								if (explorerBarItem2.ContainerControl != null)
								{
									explorerBarItem2.ContainerControl.Visible = false;
									this.l = true;
								}
							}
						}
						num2 += num8;
						explorerBarGroup.d(new Rectangle(num3, explorerBarGroup.c().Bottom, num4, num2 - explorerBarGroup.c().Bottom));
						if (explorerBarGroup.d().Height > 1 || explorerBarGroup.c().Height != 0)
						{
							num2 += this.q();
						}
						if (!flag)
						{
							explorerBarGroup.d(Rectangle.Empty);
						}
					}
				}
				else
				{
					explorerBarGroup.c(Rectangle.Empty);
					explorerBarGroup.d(Rectangle.Empty);
					foreach (object obj4 in explorerBarGroup.Items)
					{
						ExplorerBarItem explorerBarItem3 = (ExplorerBarItem)obj4;
						explorerBarItem3.c(Rectangle.Empty);
						if (explorerBarItem3.ContainerControl != null)
						{
							explorerBarItem3.ContainerControl.Visible = false;
						}
					}
					if (explorerBarGroup.ContainerControl != null)
					{
						explorerBarGroup.ContainerControl.Visible = false;
					}
				}
			}
			this.b = 30;
			explorerBarFormatStyle.d();
			this.g = true;
			num2 -= this.q();
			num2 += this.j * 8;
			this.h = num2;
			if (num2 < this.a.Bottom)
			{
				num2 = this.a.Bottom;
			}
			int num13 = this.a.Height / 8;
			int num14 = num2 / 8 - 1;
			if (num14 == num13 && num2 > this.a.Bottom)
			{
				num14++;
			}
			this.a(0, num14, num13, this.j);
			if (num13 >= num14)
			{
				this.a.Enabled = false;
			}
			else
			{
				this.a.Enabled = true;
			}
			if (this.a == VerticalScrollBar.Never)
			{
				this.j = 0;
				if (this.a.Visible)
				{
					this.a.Visible = false;
					this.m();
				}
				else
				{
					this.a.Visible = false;
				}
			}
			else if (!this.a.Enabled && this.a == VerticalScrollBar.Automatic)
			{
				this.j = 0;
				if (this.a.Visible)
				{
					this.a.Visible = false;
					if (!this.a.Visible)
					{
						if (this.h)
						{
							this.b = 30 + this.a.Width;
						}
						this.a(A_1);
					}
				}
				else
				{
					this.a.Visible = false;
				}
			}
			else if (!this.a.Visible)
			{
				this.a.Visible = true;
				if (this.a.Visible)
				{
					if (this.h)
					{
						this.b = 30;
					}
					this.a(A_1);
				}
			}
			else
			{
				this.a.Visible = true;
			}
			this.a.BringToFront();
			num = DateTime.Now.Ticks - num;
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000D2 RID: 210 RVA: 0x00007940 File Offset: 0x00005B40
		// (set) Token: 0x060000D3 RID: 211 RVA: 0x00007948 File Offset: 0x00005B48
		[Category("Behavior")]
		[Description("Indicates the number of groups displayed horizontally across the ExplorerBar control.")]
		[DefaultValue(1)]
		public int Columns
		{
			get
			{
				return this.i;
			}
			set
			{
				if (this.i != value)
				{
					if (value < 1)
					{
						throw new InvalidOperationException();
					}
					this.i = value;
					this.m();
				}
			}
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x0000796A File Offset: 0x00005B6A
		internal bool v()
		{
			return this.m;
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00007972 File Offset: 0x00005B72
		internal void c(bool A_1)
		{
			if (this.m != A_1)
			{
				this.m = A_1;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000D6 RID: 214 RVA: 0x00007984 File Offset: 0x00005B84
		// (set) Token: 0x060000D7 RID: 215 RVA: 0x0000798C File Offset: 0x00005B8C
		[Category("Behavior")]
		[DefaultValue(VerticalScrollBar.Automatic)]
		[Description("Specifies when the vertical scroll bar will be visible.")]
		public VerticalScrollBar VerticalScrollBar
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(VerticalScrollBar), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					this.m();
				}
			}
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x000079C4 File Offset: 0x00005BC4
		internal void a(int A_1, int A_2, int A_3, int A_4)
		{
			try
			{
				this.a.b(A_1);
				this.a.c(A_2);
				if (A_3 > 0)
				{
					this.a.a(A_3);
				}
				else
				{
					this.a.a(1);
				}
				this.a.d(A_4);
			}
			catch
			{
			}
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00007A2C File Offset: 0x00005C2C
		private ExplorerBarFormatStyle w()
		{
			ExplorerBarFormatStyle explorerBarFormatStyle = new ExplorerBarFormatStyle();
			explorerBarFormatStyle.a(this.p, this.F(), this.G());
			if (explorerBarFormatStyle.BackColor.IsEmpty)
			{
				explorerBarFormatStyle.BackColor = this.A();
			}
			explorerBarFormatStyle.ForeColor = this.z();
			return explorerBarFormatStyle;
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00007A80 File Offset: 0x00005C80
		protected override void OnResize(EventArgs e)
		{
			base.OnResize(e);
			this.m();
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00007A8F File Offset: 0x00005C8F
		protected override void OnFontChanged(EventArgs e)
		{
			base.OnFontChanged(e);
			this.m();
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00007A9E File Offset: 0x00005C9E
		protected override void OnVisibleChanged(EventArgs e)
		{
			base.OnVisibleChanged(e);
			this.m();
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00007AB0 File Offset: 0x00005CB0
		protected override void OnSystemColorsChanged(EventArgs e)
		{
			base.OnSystemColorsChanged(e);
			this.a.a(this.i());
			this.c.a(this.i());
			this.b.a(this.i());
			this.d.a(this.i());
			this.x();
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00007B10 File Offset: 0x00005D10
		private void x()
		{
			this.a = null;
			if (this.a != null)
			{
				this.a.a(this.VisualStyle);
				this.a.a(this.Office2007ColorScheme);
				this.a.a(this.Office2007CustomColor);
			}
			this.d = new JNSP(this.VisualStyle, this.Office2007ColorScheme, this.Office2007CustomColor);
			this.a(this.a);
			this.a(this.b.FormatStyle);
			this.a(this.b.DisabledFormatStyle);
			this.a(this.a.FormatStyle);
			this.a(this.a.HotFormatStyle);
			this.a(this.a.SelectedFormatStyle);
			this.a(this.a.PressedFormatStyle);
			this.a(this.a.DisabledFormatStyle);
			this.a(this.c.FormatStyle);
			this.a(this.c.DisabledFormatStyle);
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00007C21 File Offset: 0x00005E21
		private void b(Graphics A_1, Rectangle A_2)
		{
			if (!this.g)
			{
				this.a(A_1);
			}
			this.c(A_1, A_2);
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00007C3C File Offset: 0x00005E3C
		internal void a(ExplorerBarContainerControl A_1, ExplorerBarGroup A_2, ExplorerBarItem A_3)
		{
			this.C();
			bool flag = this.a(ThemedArea.Items);
			ExplorerBarFormatStyle explorerBarFormatStyle = new ExplorerBarFormatStyle(this.a.FormatStyle);
			explorerBarFormatStyle = explorerBarFormatStyle.a(A_2.ItemsStateStyles.FormatStyle);
			if (A_3 != null)
			{
				explorerBarFormatStyle = explorerBarFormatStyle.a(A_3.StateStyles.FormatStyle);
			}
			A_1.c(explorerBarFormatStyle);
			if (flag && explorerBarFormatStyle.BackgroundThemeStyle != BackgroundThemeStyle.None && this.a == null)
			{
				this.a = new JNSD();
			}
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00007CB8 File Offset: 0x00005EB8
		internal bool d(ExplorerBarGroup A_1)
		{
			VisualStyle visualStyle = this.b(ExplorerArea.Items);
			if (visualStyle == VisualStyle.VS2005)
			{
				return false;
			}
			if (A_1.ShowGroupBorder == TriState.Empty)
			{
				return this.p;
			}
			return A_1.ShowGroupBorder == TriState.True;
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00007CF0 File Offset: 0x00005EF0
		private ExplorerBarFormatStyle a(ExplorerBarItem A_1, ExplorerBarStateStyles A_2)
		{
			ExplorerBarStateStyles explorerBarStateStyles = A_2.a(A_1.StateStyles);
			explorerBarStateStyles.FormatStyle.BackColor = A_1.StateStyles.FormatStyle.BackColor;
			explorerBarStateStyles.FormatStyle.BackColorGradient = A_1.StateStyles.FormatStyle.BackColorGradient;
			explorerBarStateStyles.FormatStyle.BackgroundGradientMode = A_1.StateStyles.FormatStyle.BackgroundGradientMode;
			ExplorerBarFormatStyle explorerBarFormatStyle = new ExplorerBarFormatStyle(explorerBarStateStyles.FormatStyle);
			if (!A_1.Enabled || !base.Enabled || !A_1.Group.Enabled)
			{
				return explorerBarFormatStyle.a(explorerBarStateStyles.DisabledFormatStyle);
			}
			bool flag = false;
			if ((this.i && A_1 == this.b) || (A_1 == this.a && A_1.a == ItemState.Focus))
			{
				flag = true;
			}
			if (flag && A_1.a == ItemState.Focus)
			{
				return explorerBarFormatStyle.a(explorerBarStateStyles.PressedFormatStyle);
			}
			if (A_1.a == ItemState.Focus)
			{
				return explorerBarFormatStyle.a(explorerBarStateStyles.HotFormatStyle);
			}
			if (flag)
			{
				return explorerBarFormatStyle.a(explorerBarStateStyles.SelectedFormatStyle);
			}
			return explorerBarFormatStyle;
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00007DF8 File Offset: 0x00005FF8
		private ExplorerBarFormatStyle e(ExplorerBarGroup A_1)
		{
			ExplorerBarStateStyles explorerBarStateStyles;
			if (A_1.SpecialGroup)
			{
				explorerBarStateStyles = new ExplorerBarStateStyles(this.c);
			}
			else
			{
				explorerBarStateStyles = new ExplorerBarStateStyles(this.b);
			}
			explorerBarStateStyles = explorerBarStateStyles.a(A_1.StateStyles);
			ExplorerBarFormatStyle explorerBarFormatStyle = new ExplorerBarFormatStyle(explorerBarStateStyles.FormatStyle);
			if (!A_1.Enabled || !base.Enabled)
			{
				return explorerBarFormatStyle.a(explorerBarStateStyles.DisabledFormatStyle);
			}
			if (A_1.a() == ItemState.SelectedFocus)
			{
				return explorerBarFormatStyle.a(explorerBarStateStyles.PressedFormatStyle);
			}
			if (A_1.a() == ItemState.Focus)
			{
				return explorerBarFormatStyle.a(explorerBarStateStyles.HotFormatStyle);
			}
			if (A_1.a() == ItemState.Selected)
			{
				return explorerBarFormatStyle.a(explorerBarStateStyles.SelectedFormatStyle);
			}
			return explorerBarFormatStyle;
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00007EA0 File Offset: 0x000060A0
		private void c(Graphics A_1, Rectangle A_2)
		{
			bool flag = this.a(ThemedArea.Items);
			Color color = Color.Empty;
			bool flag2 = this.a(OwnerDrawnArea.GroupHeader);
			this.a(OwnerDrawnArea.Item);
			bool flag3 = false;
			if (this.a == null && this.q)
			{
				this.a = new JNSD();
			}
			foreach (object obj in this.a)
			{
				ExplorerBarGroup explorerBarGroup = (ExplorerBarGroup)obj;
				if (explorerBarGroup.Visible)
				{
					Rectangle rectangle = Rectangle.Intersect(A_2, explorerBarGroup.c());
					ExplorerBarFormatStyle explorerBarFormatStyle = this.e(explorerBarGroup);
					color = explorerBarFormatStyle.BackColor;
					int num = explorerBarFormatStyle.a(explorerBarFormatStyle.Alpha, explorerBarFormatStyle.BackColorAlphaMode);
					if (num != 255)
					{
						color = Color.FromArgb(num, color);
					}
					if (!rectangle.IsEmpty)
					{
						if (flag2)
						{
							DrawExplorerBarAreaEventArgs drawExplorerBarAreaEventArgs = new DrawExplorerBarAreaEventArgs(A_1, this, ExplorerBarArea.GroupHeader, explorerBarGroup.c(), explorerBarGroup);
							this.OnDrawExplorerBarArea(drawExplorerBarAreaEventArgs);
							flag3 = drawExplorerBarAreaEventArgs.Handled;
						}
						if (!flag3)
						{
							this.a(A_1, explorerBarGroup, explorerBarGroup.c(), explorerBarFormatStyle, true);
						}
						if (this.VisualStyle == VisualStyle.VS2005)
						{
							bool flag4 = this.a(ThemedArea.GroupHeader);
							Pen pen = null;
							if (flag4)
							{
								pen = new Pen(JNSE.a(this.a.m, this.a.n, 0.83f));
							}
							else
							{
								Brush brush = explorerBarFormatStyle.b(explorerBarGroup.c());
								if (brush != null)
								{
									pen = new Pen(brush);
								}
							}
							if (pen != null)
							{
								A_1.DrawLine(pen, explorerBarGroup.c().X, explorerBarGroup.c().Bottom + 1, explorerBarGroup.c().Right - 1, explorerBarGroup.c().Bottom + 1);
								pen.Dispose();
							}
						}
					}
					explorerBarFormatStyle.d();
					if (explorerBarGroup.Expanded && explorerBarGroup.Items.Count > 0 && !explorerBarGroup.a && !Rectangle.Intersect(A_2, explorerBarGroup.d()).IsEmpty)
					{
						ExplorerBarStateStyles explorerBarStateStyles = new ExplorerBarStateStyles(this.a);
						explorerBarStateStyles = explorerBarStateStyles.a(explorerBarGroup.ItemsStateStyles);
						if (flag2)
						{
							DrawExplorerBarAreaEventArgs drawExplorerBarAreaEventArgs2 = new DrawExplorerBarAreaEventArgs(A_1, this, ExplorerBarArea.Items, explorerBarGroup.d(), explorerBarGroup);
							this.OnDrawExplorerBarArea(drawExplorerBarAreaEventArgs2);
							flag3 = drawExplorerBarAreaEventArgs2.Handled;
						}
						if (!flag3)
						{
							if (!flag || explorerBarStateStyles.FormatStyle.BackgroundThemeStyle == BackgroundThemeStyle.None)
							{
								this.a(A_1, explorerBarGroup, explorerBarGroup.d(), explorerBarStateStyles.FormatStyle.b(explorerBarGroup.d()), A_2);
							}
							else
							{
								this.a(A_1, explorerBarStateStyles.FormatStyle.BackgroundThemeStyle, explorerBarGroup.d(), explorerBarGroup.d(), ExplorerArea.Items, false, explorerBarGroup.SpecialGroup, explorerBarGroup.Enabled, false);
							}
						}
						if (flag)
						{
							color = Color.White;
						}
						this.a(A_1, explorerBarGroup, A_2, explorerBarStateStyles, color);
						explorerBarGroup.WatermarkImage.a(A_1, explorerBarGroup.d());
						explorerBarStateStyles.a();
					}
					if (explorerBarGroup.Expanded && explorerBarGroup.d() != Rectangle.Empty)
					{
						if (flag)
						{
							color = Color.White;
						}
						this.a(A_1, explorerBarGroup, explorerBarGroup.d(), color);
					}
				}
			}
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00008208 File Offset: 0x00006408
		internal void a(Graphics A_1, ExplorerBarGroup A_2, Rectangle A_3, Color A_4)
		{
			if (this.d(A_2) && A_2.i)
			{
				bool flag = this.a(ThemedArea.Items);
				VisualStyle visualStyle = this.b(ExplorerArea.Items);
				if (flag || visualStyle == VisualStyle.Office2003 || visualStyle == VisualStyle.Office2007)
				{
					if (visualStyle == VisualStyle.Office2007)
					{
						A_4 = this.h().j;
					}
					else
					{
						A_4 = Color.White;
					}
				}
				else if (visualStyle != VisualStyle.Standard)
				{
					A_3.Width++;
				}
				Pen pen = new Pen(A_4);
				if (!A_2.ShowGroupCaption || A_2.HeaderHeight == 0)
				{
					if (A_2.Container)
					{
						A_3.Y--;
						A_3.Height++;
					}
					JNSE.a(A_1, pen, A_3);
				}
				else if (visualStyle == VisualStyle.Office2003)
				{
					A_1.DrawRectangle(pen, A_3.Left, A_3.Top, A_3.Width - 1, A_3.Height - 1);
				}
				else
				{
					A_1.DrawLine(pen, A_3.Left, A_3.Top, A_3.Left, A_3.Top + A_3.Height - 1);
					A_1.DrawLine(pen, A_3.Right - 1, A_3.Top, A_3.Right - 1, A_3.Top + A_3.Height - 1);
					A_1.DrawLine(pen, A_3.Left, A_3.Top + A_3.Height - 1, A_3.Right - 1, A_3.Top + A_3.Height - 1);
				}
				pen.Dispose();
			}
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00008394 File Offset: 0x00006594
		private int f(ExplorerBarGroup A_1)
		{
			if (A_1.Image == null && A_1.Icon == null)
			{
				try
				{
					if (this.ImageList != null)
					{
						if (!A_1.Enabled || !base.Enabled)
						{
							if (A_1.DisabledImageKey.Length > 0 && this.a.Images.ContainsKey(A_1.DisabledImageKey))
							{
								return this.a.Images.IndexOfKey(A_1.DisabledImageKey);
							}
						}
						else if ((A_1.a() == ItemState.Focus || A_1.a() == ItemState.SelectedFocus) && A_1.FocusImageKey.Length > 0 && this.a.Images.ContainsKey(A_1.FocusImageKey))
						{
							return this.a.Images.IndexOfKey(A_1.FocusImageKey);
						}
						if (A_1.ImageKey.Length > 0 && this.a.Images.ContainsKey(A_1.ImageKey))
						{
							return this.a.Images.IndexOfKey(A_1.ImageKey);
						}
					}
				}
				catch
				{
					return -1;
				}
				return -1;
			}
			return -1;
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x000084C4 File Offset: 0x000066C4
		private int g(ExplorerBarGroup A_1)
		{
			if (A_1.Image == null && A_1.Icon == null)
			{
				try
				{
					if (this.a != null)
					{
						if (!A_1.Enabled || !base.Enabled)
						{
							if (A_1.DisabledImageIndex >= 0 && A_1.DisabledImageIndex < this.a.Images.Count)
							{
								return A_1.DisabledImageIndex;
							}
						}
						else if ((A_1.a() == ItemState.Focus || A_1.a() == ItemState.SelectedFocus) && A_1.FocusImageIndex >= 0 && A_1.FocusImageIndex < this.a.Images.Count)
						{
							return A_1.FocusImageIndex;
						}
						if (A_1.ImageIndex >= 0 && A_1.ImageIndex < this.a.Images.Count)
						{
							return A_1.ImageIndex;
						}
						if (this.d.Length > 0 && this.a.Images.ContainsKey(this.d))
						{
							return this.a.Images.IndexOfKey(this.d);
						}
						if (this.m >= 0 && this.m < this.a.Images.Count)
						{
							return this.m;
						}
					}
				}
				catch
				{
					return -1;
				}
				return -1;
			}
			return -1;
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00008628 File Offset: 0x00006828
		private Image h(ExplorerBarGroup A_1)
		{
			if (A_1.Image != null)
			{
				return A_1.Image;
			}
			try
			{
				if (this.a != null)
				{
					int num = this.f(A_1);
					if (num == -1)
					{
						num = this.g(A_1);
					}
					if (num >= 0 && num < this.a.Images.Count)
					{
						return this.a.Images[num];
					}
				}
			}
			catch
			{
				return null;
			}
			return null;
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x000086A8 File Offset: 0x000068A8
		private void a(Graphics A_1, Image A_2, Rectangle A_3, Color A_4)
		{
			ImageAttributes imageAttributes = new ImageAttributes();
			ColorMap[] remapTable = new ColorMap[]
			{
				new ColorMap
				{
					NewColor = A_4,
					OldColor = Color.Black
				}
			};
			imageAttributes.SetRemapTable(remapTable);
			Rectangle destRect = new Rectangle(A_3.Left + (A_3.Width - A_2.Width) / 2, A_3.Top + (A_3.Height - A_2.Height) / 2, A_2.Width, A_2.Height);
			A_1.DrawImage(A_2, destRect, 0, 0, A_2.Width, A_2.Height, GraphicsUnit.Pixel, imageAttributes);
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00008748 File Offset: 0x00006948
		private void b(Graphics A_1, ExplorerBarGroup A_2, ExplorerBarFormatStyle A_3)
		{
			bool flag = A_2.Enabled && base.Enabled;
			bool flag2 = flag && A_2.b();
			if (A_2.ShowCloseButton && A_2.a() != Rectangle.Empty)
			{
				bool flag3 = this.a(ThemedArea.GroupHeader);
				VisualStyle visualStyle = this.b(ExplorerArea.GroupHeader);
				switch (visualStyle)
				{
				case VisualStyle.Office2003:
					if (flag3)
					{
						this.a.a(A_1, A_2.a(), flag2, flag);
					}
					else if (flag2)
					{
						Brush brush = new SolidBrush(this.y());
						if (brush != null)
						{
							A_1.FillRectangle(brush, A_2.a());
						}
						Color color = SystemColors.Highlight;
						if (this.i() != null)
						{
							color = this.i().HighlightColor;
						}
						using (Pen pen = new Pen(color))
						{
							JNSE.a(A_1, pen, A_2.a());
						}
						brush.Dispose();
						brush = null;
					}
					break;
				case VisualStyle.VS2005:
					if (flag2)
					{
						Brush brush2 = new SolidBrush(this.y());
						if (brush2 != null)
						{
							A_1.FillRectangle(brush2, A_2.a());
						}
						Color color2 = SystemColors.Highlight;
						if (this.i() != null)
						{
							color2 = this.i().HighlightColor;
						}
						using (Pen pen2 = new Pen(color2))
						{
							JNSE.a(A_1, pen2, A_2.a());
						}
						brush2.Dispose();
						brush2 = null;
					}
					break;
				case VisualStyle.Office2007:
					this.h().a(A_1, A_2.a(), flag2, flag);
					break;
				default:
					if (flag3)
					{
						this.a.a(A_1, A_2.a(), A_2.a(), flag2, flag);
						return;
					}
					JNSE.a(A_1, A_2.a(), flag2, A_3, A_2.a());
					break;
				}
				Image image = JNSE.a(JNSM.c());
				Rectangle a_ = A_2.a();
				if (image != null)
				{
					Color a_2;
					if (flag)
					{
						if (A_2.SpecialGroup && visualStyle != VisualStyle.VS2005 && flag2)
						{
							if (this.i() != null)
							{
								a_2 = this.i().ControlTextColor;
							}
							else
							{
								a_2 = SystemColors.ControlText;
							}
						}
						else
						{
							a_2 = A_3.ForeColor;
						}
					}
					else if (this.i() != null)
					{
						a_2 = this.i().GrayTextColor;
					}
					else
					{
						a_2 = SystemColors.GrayText;
					}
					this.a(A_1, image, a_, a_2);
				}
			}
		}

		// Token: 0x060000EB RID: 235 RVA: 0x000089B0 File Offset: 0x00006BB0
		private Color y()
		{
			Color a_;
			Color a_2;
			Color a_3;
			if (this.i() != null)
			{
				a_ = this.i().ControlColor;
				a_2 = this.i().HighlightColor;
				a_3 = this.i().WindowColor;
			}
			else
			{
				a_ = SystemColors.Control;
				a_3 = SystemColors.Window;
				a_2 = SystemColors.Highlight;
			}
			Color a_4 = JNSE.a(a_, a_2, 0.1f);
			Color result = JNSE.a(a_4, a_3, 0.33f);
			float num = (float)(result.R + result.G + result.B) / 3f / 255f;
			if (num >= 0.85f)
			{
				float num2 = num - 0.45f;
				return JNSE.a(JNSE.a(a_4, Color.Black, 1f - num2), a_3, 0.33f);
			}
			return result;
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00008A74 File Offset: 0x00006C74
		private void a(Graphics A_1, ExplorerBarGroup A_2, bool A_3, ExplorerBarFormatStyle A_4, bool A_5)
		{
			bool flag = A_2.Enabled && base.Enabled;
			if (A_2.Expandable && A_2.b() != Rectangle.Empty)
			{
				Image image = null;
				if (A_5)
				{
					if (this.a != null)
					{
						if (A_2.ExpandButtonImageKey.Length > 0 && this.a.Images.ContainsKey(A_2.ExpandButtonImageKey))
						{
							image = this.a.Images[A_2.ExpandButtonImageKey];
						}
						else if (A_2.ExpandButtonImageIndex >= 0 && A_2.ExpandButtonImageIndex < this.a.Images.Count)
						{
							image = this.a.Images[A_2.ExpandButtonImageIndex];
						}
					}
				}
				else if (this.a != null)
				{
					if (A_2.CollapsedButtonImageKey.Length > 0 && this.a.Images.ContainsKey(A_2.CollapsedButtonImageKey))
					{
						image = this.a.Images[A_2.CollapsedButtonImageKey];
					}
					else if (A_2.CollapsedButtonImageIndex >= 0 && A_2.CollapsedButtonImageIndex < this.a.Images.Count)
					{
						image = this.a.Images[A_2.CollapsedButtonImageIndex];
					}
				}
				if (image != null)
				{
					A_1.DrawImage(image, A_2.b(), 0, 0, A_2.b().Width, A_2.b().Height, GraphicsUnit.Pixel);
					return;
				}
				VisualStyle visualStyle = this.b(ExplorerArea.GroupHeader);
				bool flag2 = this.a(ThemedArea.GroupHeader);
				switch (visualStyle)
				{
				case VisualStyle.Office2003:
					if (flag2)
					{
						this.a.a(A_1, A_2.b(), A_3, flag);
					}
					else if (A_3)
					{
						Brush brush = new SolidBrush(this.y());
						if (brush != null)
						{
							A_1.FillRectangle(brush, A_2.b());
						}
						Color color = SystemColors.Highlight;
						if (this.i() != null)
						{
							color = this.i().HighlightColor;
						}
						using (Pen pen = new Pen(color))
						{
							JNSE.a(A_1, pen, A_2.b());
						}
						brush.Dispose();
						brush = null;
					}
					break;
				case VisualStyle.VS2005:
					if (flag2)
					{
						VisualStyleElement element;
						if (A_2.Expanded)
						{
							element = VisualStyleElement.TreeView.Glyph.Opened;
						}
						else
						{
							element = VisualStyleElement.TreeView.Glyph.Closed;
						}
						VisualStyleRenderer visualStyleRenderer = new VisualStyleRenderer(element);
						visualStyleRenderer.DrawBackground(A_1, A_2.b());
						return;
					}
					break;
				case VisualStyle.Office2007:
					this.h().a(A_1, A_2.b(), A_3, flag);
					break;
				default:
					if (flag2)
					{
						this.a.a(A_1, A_2.b(), A_2.SpecialGroup, A_5, A_3, flag);
						return;
					}
					JNSE.a(A_1, A_2.b(), A_3, A_4, false);
					break;
				}
				Image image2 = null;
				if (A_5)
				{
					try
					{
						if (this.VisualStyle != VisualStyle.VS2005)
						{
							image2 = JNSE.a(JNSM.b());
						}
						else
						{
							image2 = JNSE.a(JNSM.e());
						}
						goto IL_309;
					}
					catch
					{
						goto IL_309;
					}
				}
				try
				{
					if (this.VisualStyle != VisualStyle.VS2005)
					{
						image2 = JNSE.a(JNSM.a());
					}
					else
					{
						image2 = JNSE.a(JNSM.d());
					}
				}
				catch
				{
				}
				IL_309:
				int x = A_2.b().X;
				A_2.a();
				int y = A_2.b().Y;
				A_2.a();
				if (image2 != null)
				{
					Color a_;
					if (flag)
					{
						if (A_2.SpecialGroup && (A_3 || visualStyle == VisualStyle.VS2005))
						{
							if (this.i() != null)
							{
								a_ = this.i().ControlTextColor;
							}
							else
							{
								a_ = SystemColors.ControlText;
							}
						}
						else
						{
							a_ = A_4.ForeColor;
						}
					}
					else if (this.i() != null)
					{
						a_ = this.i().GrayTextColor;
					}
					else
					{
						a_ = SystemColors.GrayText;
					}
					this.a(A_1, image2, A_2.b(), a_);
				}
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000ED RID: 237 RVA: 0x00008E50 File Offset: 0x00007050
		// (set) Token: 0x060000EE RID: 238 RVA: 0x00008E58 File Offset: 0x00007058
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Description("The background color for the control.")]
		[Browsable(false)]
		public override Color BackColor
		{
			get
			{
				return base.BackColor;
			}
			set
			{
				base.BackColor = value;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000EF RID: 239 RVA: 0x00008E61 File Offset: 0x00007061
		// (set) Token: 0x060000F0 RID: 240 RVA: 0x00008E69 File Offset: 0x00007069
		[Browsable(false)]
		[DefaultValue("")]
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

		// Token: 0x060000F1 RID: 241 RVA: 0x00008E72 File Offset: 0x00007072
		internal Color z()
		{
			if (this.ForeColor == SystemColors.ControlText && this.i() != null)
			{
				return this.i().ControlTextColor;
			}
			return base.ForeColor;
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x00008EA0 File Offset: 0x000070A0
		internal Color A()
		{
			if (!this.ShouldSerializeBackColor() && this.i() != null)
			{
				return this.i().WindowColor;
			}
			return this.BackColor;
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x00008EC4 File Offset: 0x000070C4
		// (set) Token: 0x060000F4 RID: 244 RVA: 0x00008ECC File Offset: 0x000070CC
		[Category("Appearance")]
		[DefaultValue(BackgroundThemeStyle.ControlBackground)]
		[Description("Determines which predefined background is used to draw an area when using Windows XP Visual Styles.")]
		public BackgroundThemeStyle BackgroundThemeStyle
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value == BackgroundThemeStyle.Empty)
				{
					throw new ArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					base.Invalidate(true);
				}
			}
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00008EF0 File Offset: 0x000070F0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBackColor()
		{
			return !this.BackColor.Equals(SystemColors.Window);
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00008F1E File Offset: 0x0000711E
		public override void ResetBackColor()
		{
			this.BackColor = SystemColors.Window;
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00008F2C File Offset: 0x0000712C
		private void a(Graphics A_1, Rectangle A_2, ExplorerBarFormatStyle A_3)
		{
			if (A_2.Width <= 0 || A_2.Height <= 0)
			{
				return;
			}
			Brush brush = A_3.b(A_2);
			VisualStyle visualStyle = this.b(ExplorerArea.GroupHeader);
			int num = 2;
			if (visualStyle == VisualStyle.Office2003)
			{
				num = 4;
			}
			HeaderRoundCorners headerRoundCorners = this.a;
			if (headerRoundCorners == HeaderRoundCorners.UseDefault)
			{
				if (visualStyle == VisualStyle.Office2003)
				{
					headerRoundCorners = HeaderRoundCorners.Left;
				}
				else
				{
					headerRoundCorners = HeaderRoundCorners.None;
				}
			}
			GraphicsPath graphicsPath = JNSE.a(A_2, headerRoundCorners, num);
			if (brush != null)
			{
				A_1.FillPath(brush, graphicsPath);
			}
			if (visualStyle == VisualStyle.Office2003 && brush != null)
			{
				SmoothingMode smoothingMode = A_1.SmoothingMode;
				A_1.SmoothingMode = SmoothingMode.AntiAlias;
				Pen pen = new Pen(brush);
				A_1.DrawPath(pen, graphicsPath);
				if (visualStyle == VisualStyle.Office2003)
				{
					pen.Width = 4f;
				}
				if (headerRoundCorners == HeaderRoundCorners.Left || headerRoundCorners == HeaderRoundCorners.Both)
				{
					A_1.DrawLine(pen, A_2.Left + 1, A_2.Top + num, A_2.Left + num, A_2.Top + 1);
				}
				if (headerRoundCorners == HeaderRoundCorners.Right || headerRoundCorners == HeaderRoundCorners.Both)
				{
					A_1.DrawLine(pen, A_2.Right - num - 1, A_2.Top + 1, A_2.Right - 2, A_2.Top + num);
				}
				pen.Dispose();
				A_1.SmoothingMode = smoothingMode;
			}
			graphicsPath.Dispose();
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00009054 File Offset: 0x00007254
		private Alignment a(Alignment A_1)
		{
			if (this.RightToLeft == RightToLeft.Yes)
			{
				if (A_1 == Alignment.Far)
				{
					A_1 = Alignment.Near;
				}
				else if (A_1 == Alignment.Near)
				{
					A_1 = Alignment.Far;
				}
			}
			return A_1;
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00009070 File Offset: 0x00007270
		private void a(Graphics A_1, ExplorerBarGroup A_2, Rectangle A_3, ExplorerBarFormatStyle A_4, bool A_5)
		{
			if (!A_2.ShowGroupCaption)
			{
				return;
			}
			Rectangle empty = Rectangle.Empty;
			Rectangle rectangle = A_3;
			Rectangle rectangle2 = A_3;
			bool flag = false;
			bool flag2 = this.a(ThemedArea.GroupHeader) || this.b(ExplorerArea.GroupHeader) == VisualStyle.Office2007;
			if (A_2.Expandable && A_2.c().Height > 0 && A_2.b() != Rectangle.Empty)
			{
				rectangle2.Width -= A_2.a();
				if (A_2.b() == ButtonAlignment.Left)
				{
					rectangle2.X += A_2.a();
				}
			}
			if (A_2.ShowCloseButton && A_2.a() != Rectangle.Empty)
			{
				rectangle2.Width -= A_2.a().Width;
				if (A_2.a() == ButtonAlignment.Left)
				{
					rectangle2.X += A_2.a().Width;
				}
			}
			rectangle = rectangle2;
			if (this.VisualStyle != VisualStyle.VS2005)
			{
				rectangle.Inflate(-2, -2);
			}
			else
			{
				rectangle.Inflate(-2, 0);
			}
			if (A_1 == null)
			{
				A_1 = base.CreateGraphics();
				flag = true;
			}
			bool flag3 = base.Enabled && A_2.Enabled;
			bool flag4 = false;
			if (A_4.ForegroundThemeStyle == ForegroundThemeStyle.Empty)
			{
				A_4.ForegroundThemeStyle = this.a;
			}
			if (flag3 && (A_2.a() == ItemState.Focus || A_2.a() == ItemState.SelectedFocus))
			{
				flag4 = true;
				if (flag2 && A_4.ForegroundThemeStyle == ForegroundThemeStyle.Item)
				{
					A_4.c = TriState.True;
				}
			}
			if (!flag2 || A_4.BackgroundThemeStyle == BackgroundThemeStyle.None)
			{
				this.a(A_1, A_3, A_4);
				if (A_2.Expandable)
				{
					this.a(A_1, A_2, flag4, A_4, A_2.Expanded);
				}
				if (A_2.ShowCloseButton)
				{
					this.b(A_1, A_2, A_4);
				}
			}
			Image image = this.h(A_2);
			Rectangle empty2 = Rectangle.Empty;
			if (image != null || A_2.Icon != null)
			{
				Size size = this.a(A_2);
				int height = size.Height;
				int width = size.Width;
				int y;
				if (A_3.Height > height)
				{
					y = (A_3.Height - height) / 2 + A_3.Top;
				}
				else
				{
					y = A_3.Bottom - 2 - height;
				}
				int x = (rectangle2.Width - width) / 2;
				Alignment alignment = this.a(A_2.ImageAlignment);
				if (alignment == Alignment.Near)
				{
					empty2 = new Rectangle(rectangle2.X + 5, y, width, height);
					rectangle.X = empty2.Right + 6;
					rectangle.Width -= empty2.Width + 6;
				}
				else if (alignment == Alignment.Far)
				{
					empty2 = new Rectangle(rectangle2.Right - width - 5, y, width, height);
					rectangle.Width -= empty2.Width + 9;
				}
				else
				{
					empty2 = new Rectangle(x, y, width, height);
				}
				if (!flag2)
				{
					if (A_2.Icon != null)
					{
						if (flag3)
						{
							A_1.DrawIcon(A_2.Icon, empty2);
						}
						else
						{
							Bitmap bitmap = new Bitmap(A_2.Icon.ToBitmap(), empty2.Size);
							ControlPaint.DrawImageDisabled(A_1, bitmap, empty2.X, empty2.Y, A_4.BackColor);
							bitmap.Dispose();
						}
					}
					else if (flag3)
					{
						int num = this.f(A_2);
						if (num == -1)
						{
							num = this.g(A_2);
						}
						if (num >= 0 && this.a != null && num < this.a.Images.Count && this.a.ImageSize == empty2.Size)
						{
							this.a.Draw(A_1, empty2.X, empty2.Y, empty2.Width, empty2.Height, num);
						}
						else
						{
							A_1.DrawImage(image, empty2);
						}
					}
					else
					{
						ControlPaint.DrawImageDisabled(A_1, image, empty2.X, empty2.Y, A_4.BackColor);
					}
				}
			}
			JNSB jnsb = new JNSB(!this.UseCompatibleTextRendering);
			jnsb.c(this.j);
			Alignment alignment2 = this.a(A_2.TextAlignment);
			if (alignment2 == Alignment.Near)
			{
				jnsb.a(StringAlignment.Near);
			}
			else if (alignment2 == Alignment.Far)
			{
				jnsb.a(StringAlignment.Far);
			}
			else
			{
				jnsb.a(StringAlignment.Center);
			}
			jnsb.b(StringAlignment.Center);
			jnsb.a(StringTrimming.EllipsisCharacter);
			Font font = A_4.a(this.Font);
			this.b(ExplorerArea.GroupHeader);
			if (!flag2 && A_5)
			{
				if (A_4.a() != null)
				{
					jnsb.a(A_1, A_2.Text, rectangle, font, A_4.a());
				}
				A_5 = false;
			}
			if (flag2)
			{
				this.a(A_1, A_4.BackgroundThemeStyle, A_3, A_3, ExplorerArea.GroupHeader, flag4, false, flag3, A_2.Expandable);
				if (A_5)
				{
					if (A_4.ForegroundThemeStyle != ForegroundThemeStyle.None)
					{
						this.a(A_1, A_2.Text, font, A_4, rectangle, ExplorerArea.GroupHeader, jnsb, flag4, flag3);
					}
					else if (A_4.a() != null)
					{
						jnsb.a(A_1, A_2.Text, rectangle, font, A_4.a());
					}
				}
				this.a(A_1, A_2, flag4, A_4, A_2.Expanded);
				if (A_2.ShowCloseButton)
				{
					this.b(A_1, A_2, A_4);
				}
				if (A_2.Icon != null)
				{
					if (flag3)
					{
						A_1.DrawIcon(A_2.Icon, empty2);
					}
					else
					{
						Bitmap bitmap2 = new Bitmap(A_2.Icon.ToBitmap(), empty2.Size);
						ControlPaint.DrawImageDisabled(A_1, bitmap2, empty2.X, empty2.Y, A_4.BackColor);
						bitmap2.Dispose();
					}
				}
				else if (image != null)
				{
					if (flag3)
					{
						int num2 = this.f(A_2);
						if (num2 == -1)
						{
							num2 = this.g(A_2);
						}
						if (num2 >= 0 && this.a != null && num2 < this.a.Images.Count && this.a.ImageSize == empty2.Size)
						{
							this.a.Draw(A_1, empty2.X, empty2.Y, empty2.Width, empty2.Height, num2);
						}
						else
						{
							A_1.DrawImage(image, empty2);
						}
					}
					else
					{
						ControlPaint.DrawImageDisabled(A_1, image, empty2.X, empty2.Y, A_4.BackColor);
					}
				}
			}
			if (this.ShowFocusRectangle && base.ContainsFocus && A_2 == this.c && this.d)
			{
				Color color = SystemColors.ControlText;
				if (this.i() != null)
				{
					color = this.i().ControlTextColor;
				}
				Pen pen = new Pen(color);
				pen.DashStyle = DashStyle.Dot;
				Rectangle a_ = A_3;
				a_.Inflate(-2, -2);
				JNSE.a(A_1, pen, a_);
				pen.Dispose();
			}
			jnsb.c();
			A_4.d();
			if (flag)
			{
				A_1.Dispose();
				A_1 = null;
			}
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00009730 File Offset: 0x00007930
		private void i(ExplorerBarGroup A_1)
		{
			this.o = true;
			long ticks = DateTime.Now.Ticks;
			bool flag = false;
			Rectangle a_ = this.a;
			this.a = base.ClientRectangle;
			Graphics graphics = base.CreateGraphics();
			BufferedGraphicsContext bufferedGraphicsContext = BufferedGraphicsManager.Current;
			this.C();
			bool flag2 = true;
			int num = 0;
			if (this.q && this.a == null)
			{
				this.a = new JNSD();
			}
			ExplorerBarFormatStyle explorerBarFormatStyle;
			ExplorerBarFormatStyle explorerBarFormatStyle2;
			if (A_1.SpecialGroup)
			{
				explorerBarFormatStyle = new ExplorerBarFormatStyle(this.c);
				explorerBarFormatStyle2 = explorerBarFormatStyle.a(this.h);
			}
			else
			{
				explorerBarFormatStyle = new ExplorerBarFormatStyle(this.b);
				explorerBarFormatStyle2 = explorerBarFormatStyle.a(this.g);
			}
			if (this.a(ThemedArea.Background) && this.a == null)
			{
				this.a = new JNSD();
			}
			Bitmap bitmap;
			Graphics graphics2;
			BufferedGraphics bufferedGraphics;
			Graphics graphics3;
			BufferedGraphics bufferedGraphics2;
			if (!A_1.Expanded)
			{
				A_1.i = true;
				this.a(graphics, A_1, true, explorerBarFormatStyle2, true);
				if (A_1.ShowCloseButton)
				{
					this.b(graphics, A_1, explorerBarFormatStyle2);
				}
				if (this.a.Width <= 0 && this.a.Height <= 0)
				{
					A_1.i = false;
					return;
				}
				bitmap = new Bitmap(this.a.Width, this.a.Height + A_1.d().Height, graphics);
				bitmap = new Bitmap(this.a.Width, this.a.Height + A_1.d().Height, graphics);
				Bitmap image = new Bitmap(this.a.Width, this.a.Height + A_1.d().Height, graphics);
				graphics2 = Graphics.FromImage(image);
				bufferedGraphics = bufferedGraphicsContext.Allocate(graphics2, new Rectangle(0, 0, this.a.Width, this.a.Height + A_1.d().Height));
				graphics2 = bufferedGraphics.Graphics;
				graphics3 = Graphics.FromImage(bitmap);
				bufferedGraphics2 = bufferedGraphicsContext.Allocate(graphics3, new Rectangle(0, 0, this.a.Width, this.a.Height + A_1.d().Height));
				graphics3 = bufferedGraphics2.Graphics;
				if (this.VisualStyle != VisualStyle.Office2003 && (this.VisualStyle != VisualStyle.Standard || !this.a(ThemedArea.Items)))
				{
					graphics3.TextRenderingHint = TextRenderingHint.AntiAlias;
				}
				Rectangle rectangle = new Rectangle(0, 0, this.a.Width, this.a.Bottom + A_1.d().Height);
				graphics3.FillRectangle(Brushes.Magenta, rectangle);
				this.a(graphics3, rectangle);
				this.b(graphics3, rectangle);
				this.b(graphics2, rectangle);
				bufferedGraphics2.Render();
				bufferedGraphics.Render();
				bitmap.MakeTransparent(Color.Magenta);
				if (this.a == Effect.Fade)
				{
					this.a(graphics3, A_1.d(), 190);
				}
				if (this.Columns <= 1)
				{
					graphics.Clip = new Region(new Rectangle(this.a.X, A_1.c().Bottom, this.a.Width, this.a.Height - A_1.c().Bottom));
				}
				else
				{
					graphics.Clip = new Region(new Rectangle(A_1.d().X, A_1.c().Bottom, A_1.d().Width, this.a.Height - A_1.c().Bottom));
				}
				Rectangle destRect = new Rectangle(base.ClientRectangle.Left, A_1.c().Bottom, base.ClientRectangle.Width, bitmap.Height);
				while (flag2)
				{
					if (this.a(ticks))
					{
						ticks = DateTime.Now.Ticks;
						num += 15;
						destRect.Y -= 15;
						if (num >= A_1.d().Height)
						{
							A_1.i = false;
							destRect.Y = A_1.c().Bottom - A_1.d().Height + 1;
							flag2 = false;
						}
						this.a(graphics2, a_);
						graphics2.DrawImage(bitmap, destRect, destRect.Left, A_1.c().Bottom, destRect.Width, destRect.Height, GraphicsUnit.Pixel);
						bufferedGraphics.Render();
						graphics.DrawImageUnscaled(image, 0, 0);
					}
				}
				this.a.Height = this.a.Height - A_1.d().Height;
				A_1.i = false;
				this.o = false;
				this.a(graphics);
				base.Invalidate(true);
				base.Update();
			}
			else
			{
				bool visible = this.a.Visible;
				this.a(graphics);
				bool visible2 = this.a.Visible;
				if (visible2 != visible && visible2)
				{
					this.a.Visible = false;
					this.g = true;
					flag = true;
				}
				this.a(graphics, A_1, true, explorerBarFormatStyle2, false);
				if (A_1.ShowCloseButton)
				{
					this.b(graphics, A_1, explorerBarFormatStyle2);
				}
				if (this.a.Width <= 0 && this.a.Height <= 0)
				{
					return;
				}
				int top = this.a.Top;
				int height = A_1.d().Height;
				bitmap = new Bitmap(this.a.Width, this.a.Height + A_1.d().Bottom, graphics);
				graphics3 = Graphics.FromImage(bitmap);
				bufferedGraphics2 = bufferedGraphicsContext.Allocate(graphics3, new Rectangle(0, 0, this.a.Width, this.a.Height + A_1.d().Height));
				graphics3 = bufferedGraphics2.Graphics;
				if (this.VisualStyle != VisualStyle.Office2003 && (this.VisualStyle != VisualStyle.Standard || !this.a(ThemedArea.Items)))
				{
					graphics3.TextRenderingHint = TextRenderingHint.AntiAlias;
				}
				Bitmap image = new Bitmap(this.a.Width, this.a.Height + A_1.d().Bottom, graphics);
				graphics2 = Graphics.FromImage(image);
				bufferedGraphics = bufferedGraphicsContext.Allocate(graphics2, new Rectangle(0, 0, this.a.Width, this.a.Height + A_1.d().Height));
				graphics2 = bufferedGraphics.Graphics;
				Rectangle rectangle2 = new Rectangle(0, 0, base.ClientRectangle.Width, this.a.Height + A_1.d().Bottom);
				graphics3.FillRectangle(Brushes.Magenta, rectangle2);
				this.a(graphics3, rectangle2);
				this.b(graphics3, rectangle2);
				this.b(graphics2, rectangle2);
				bufferedGraphics2.Render();
				bufferedGraphics.Render();
				bitmap.MakeTransparent(Color.Magenta);
				if (this.a == Effect.Fade)
				{
					this.a(graphics3, A_1.d(), 190);
				}
				if (this.Columns <= 1)
				{
					graphics.Clip = new Region(new Rectangle(this.a.X, A_1.c().Bottom, this.a.Width, this.a.Height - A_1.c().Bottom));
				}
				else
				{
					graphics.Clip = new Region(new Rectangle(A_1.c().X, A_1.c().Bottom, A_1.c().Width, this.a.Height - A_1.c().Bottom));
				}
				Rectangle destRect2 = new Rectangle(base.ClientRectangle.Left, A_1.c().Bottom - A_1.d().Height, base.ClientRectangle.Width, bitmap.Height);
				while (flag2)
				{
					if (this.a(ticks))
					{
						ticks = DateTime.Now.Ticks;
						destRect2.Y += 15;
						if (num + 15 >= A_1.d().Height)
						{
							destRect2.Y = A_1.c().Bottom;
							flag2 = false;
						}
						num += 15;
						this.a(graphics2, a_);
						graphics2.DrawImage(bitmap, destRect2, destRect2.Left, A_1.c().Bottom, destRect2.Width, destRect2.Height, GraphicsUnit.Pixel);
						bufferedGraphics.Render();
						graphics.DrawImageUnscaled(image, 0, 0);
					}
				}
				this.o = false;
				this.a.Visible = visible2;
				this.a.Height = this.a.Height - A_1.d().Height;
				if (flag)
				{
					this.m();
				}
				else
				{
					base.Invalidate(true);
				}
				base.Update();
			}
			if (bufferedGraphics2 != null)
			{
				bufferedGraphics2.Dispose();
			}
			if (bufferedGraphics != null)
			{
				bufferedGraphics.Dispose();
			}
			if (graphics2 != null)
			{
				graphics2.Dispose();
			}
			if (bitmap != null)
			{
				bitmap.Dispose();
			}
			if (graphics3 != null)
			{
				graphics3.Dispose();
			}
			if (graphics != null)
			{
				graphics.Dispose();
			}
			explorerBarFormatStyle2.d();
			explorerBarFormatStyle.d();
		}

		// Token: 0x060000FB RID: 251 RVA: 0x0000A0C4 File Offset: 0x000082C4
		internal bool a(long A_1)
		{
			long num = DateTime.Now.Ticks - A_1;
			if (num >= (long)this.k * 10000L)
			{
				this.k -= 5;
				return true;
			}
			return false;
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000FC RID: 252 RVA: 0x0000A103 File Offset: 0x00008303
		// (set) Token: 0x060000FD RID: 253 RVA: 0x0000A10B File Offset: 0x0000830B
		[Category("Appearance")]
		[DefaultValue(true)]
		[Description("Indicates whether a border is drawn around a group.")]
		public bool ShowGroupBorder
		{
			get
			{
				return this.p;
			}
			set
			{
				if (this.p != value)
				{
					this.p = value;
					if (this.l)
					{
						this.m();
						return;
					}
					base.Invalidate(true);
				}
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000FE RID: 254 RVA: 0x0000A133 File Offset: 0x00008333
		// (set) Token: 0x060000FF RID: 255 RVA: 0x0000A13B File Offset: 0x0000833B
		[DefaultValue(Effect.Fade)]
		[Description("Indicates which effect to use when groups are expanded/collapsed.")]
		[Category("Behavior")]
		public Effect Effect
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

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000100 RID: 256 RVA: 0x0000A144 File Offset: 0x00008344
		// (set) Token: 0x06000101 RID: 257 RVA: 0x0000A14C File Offset: 0x0000834C
		[Editor(typeof(ImageIndexEditor), typeof(UITypeEditor))]
		[TypeConverter(typeof(Janus.Windows.ExplorerBar.Design.ImageIndexConverter))]
		[Description("Specifies the default image list index value of the image displayed in the items.")]
		[DefaultValue(-1)]
		[Category("Appearance")]
		public int DefaultItemImageIndex
		{
			get
			{
				return this.l;
			}
			set
			{
				if (this.l != value)
				{
					this.l = value;
					this.d = global::a.a("");
					this.m();
				}
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000102 RID: 258 RVA: 0x0000A174 File Offset: 0x00008374
		// (set) Token: 0x06000103 RID: 259 RVA: 0x0000A17C File Offset: 0x0000837C
		[Category("Appearance")]
		[DefaultValue("")]
		[Editor(typeof(ImageKeyEditor), typeof(UITypeEditor))]
		[Description("The key accessor for the default image in the ImageList displayed in the items.")]
		[TypeConverter(typeof(Janus.Windows.ExplorerBar.Design.ImageKeyConverter))]
		public string DefaultItemImageKey
		{
			get
			{
				return this.c;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				if (this.c != value)
				{
					this.c = value;
					this.l = -1;
					this.m();
				}
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000104 RID: 260 RVA: 0x0000A1AF File Offset: 0x000083AF
		// (set) Token: 0x06000105 RID: 261 RVA: 0x0000A1B7 File Offset: 0x000083B7
		[TypeConverter(typeof(Janus.Windows.ExplorerBar.Design.ImageIndexConverter))]
		[Description("Specifies the default image list index value of the image displayed in the groups.")]
		[DefaultValue(-1)]
		[Category("Appearance")]
		[Editor(typeof(ImageIndexEditor), typeof(UITypeEditor))]
		public int DefaultGroupImageIndex
		{
			get
			{
				return this.m;
			}
			set
			{
				if (this.m != value)
				{
					this.m = value;
					this.d = global::a.a("");
					this.m();
				}
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000106 RID: 262 RVA: 0x0000A1DF File Offset: 0x000083DF
		// (set) Token: 0x06000107 RID: 263 RVA: 0x0000A1E7 File Offset: 0x000083E7
		[TypeConverter(typeof(Janus.Windows.ExplorerBar.Design.ImageKeyConverter))]
		[Description("The key accessor for the default image in the ImageList displayed in the groups.")]
		[Category("Appearance")]
		[Editor(typeof(ImageKeyEditor), typeof(UITypeEditor))]
		[DefaultValue("")]
		public string DefaultGroupImageKey
		{
			get
			{
				return this.d;
			}
			set
			{
				if (value == null)
				{
					this.d = global::a.a("");
				}
				if (this.d != value)
				{
					this.d = value;
					this.m = -1;
					this.m();
				}
			}
		}

		// Token: 0x06000108 RID: 264 RVA: 0x0000A220 File Offset: 0x00008420
		private int e(ExplorerBarItem A_1)
		{
			if (A_1.ItemType != ItemType.LinkButton)
			{
				return -1;
			}
			if (A_1.Image == null && A_1.Icon == null)
			{
				try
				{
					if (this.a != null)
					{
						if (!A_1.Enabled || !base.Enabled || !A_1.Group.Enabled)
						{
							if (A_1.ImageDisabledIndex >= 0 && A_1.ImageDisabledIndex < this.a.Images.Count)
							{
								return A_1.ImageDisabledIndex;
							}
						}
						else if (A_1 == this.b)
						{
							if (A_1.ImageSelectedIndex >= 0 && A_1.ImageSelectedIndex < this.a.Images.Count)
							{
								return A_1.ImageSelectedIndex;
							}
						}
						else if ((A_1.a == ItemState.Focus || A_1.a == ItemState.SelectedFocus) && A_1.ImageFocusIndex >= 0 && A_1.ImageFocusIndex < this.a.Images.Count)
						{
							return A_1.ImageFocusIndex;
						}
						if (A_1.ImageIndex >= 0 && A_1.ImageIndex < this.a.Images.Count)
						{
							return A_1.ImageIndex;
						}
						if (this.c.Length > 0 && this.a.Images.ContainsKey(this.c))
						{
							return this.a.Images.IndexOfKey(this.c);
						}
						if (this.l >= 0 && this.l < this.a.Images.Count)
						{
							return this.l;
						}
					}
				}
				catch
				{
					return -1;
				}
				return -1;
			}
			return -1;
		}

		// Token: 0x06000109 RID: 265 RVA: 0x0000A3D8 File Offset: 0x000085D8
		private int f(ExplorerBarItem A_1)
		{
			if (A_1.ItemType != ItemType.LinkButton)
			{
				return -1;
			}
			if (A_1.Image == null && A_1.Icon == null)
			{
				try
				{
					if (this.a != null)
					{
						if (!A_1.Enabled || !base.Enabled || !A_1.Group.Enabled)
						{
							if (A_1.ImageDisabledKey.Length > 0 && this.a.Images.ContainsKey(A_1.ImageDisabledKey))
							{
								return this.a.Images.IndexOfKey(A_1.ImageDisabledKey);
							}
						}
						else if (A_1 == this.b)
						{
							if (A_1.ImageSelectedKey.Length > 0 && this.a.Images.ContainsKey(A_1.ImageSelectedKey))
							{
								return this.a.Images.IndexOfKey(A_1.ImageSelectedKey);
							}
						}
						else if ((A_1.a == ItemState.Focus || A_1.a == ItemState.SelectedFocus) && A_1.ImageFocusKey.Length > 0 && this.a.Images.ContainsKey(A_1.ImageFocusKey))
						{
							return this.a.Images.IndexOfKey(A_1.ImageFocusKey);
						}
						if (A_1.ImageKey.Length > 0 && this.a.Images.ContainsKey(A_1.ImageKey))
						{
							return this.a.Images.IndexOfKey(A_1.ImageKey);
						}
					}
				}
				catch
				{
					return -1;
				}
				return -1;
			}
			return -1;
		}

		// Token: 0x0600010A RID: 266 RVA: 0x0000A57C File Offset: 0x0000877C
		private Image g(ExplorerBarItem A_1)
		{
			if (A_1.ItemType != ItemType.LinkButton)
			{
				return null;
			}
			if (A_1.Image != null)
			{
				return A_1.Image;
			}
			try
			{
				if (this.a != null)
				{
					int num = this.f(A_1);
					if (num == -1)
					{
						num = this.e(A_1);
					}
					if (num >= 0 && num < this.a.Images.Count)
					{
						return this.a.Images[num];
					}
				}
			}
			catch
			{
				return null;
			}
			return null;
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x0600010B RID: 267 RVA: 0x0000A604 File Offset: 0x00008804
		// (set) Token: 0x0600010C RID: 268 RVA: 0x0000A60C File Offset: 0x0000880C
		[DefaultValue(ForegroundThemeStyle.None)]
		[Description("Determines which predefined foreground is as the default used to draw an area when using themes.")]
		[Category("Appearance")]
		public ForegroundThemeStyle DefaultForegroundThemeStlye
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					if (value == ForegroundThemeStyle.Empty)
					{
						throw new ArgumentException();
					}
					this.a = value;
					base.Invalidate(true);
				}
			}
		}

		// Token: 0x0600010D RID: 269 RVA: 0x0000A630 File Offset: 0x00008830
		private void a(Graphics A_1, string A_2, Font A_3, ExplorerBarFormatStyle A_4, Rectangle A_5, ExplorerArea A_6, JNSB A_7, bool A_8, bool A_9)
		{
			Brush brush = null;
			VisualStyle visualStyle = this.b(A_6);
			if (visualStyle == VisualStyle.VS2005 || visualStyle == VisualStyle.Office2007)
			{
				if (A_4.a() != null)
				{
					A_7.a(A_1, A_2, A_5, A_3, A_4.a());
				}
				return;
			}
			switch (A_4.ForegroundThemeStyle)
			{
			case ForegroundThemeStyle.GroupHeader:
				this.a.a(A_1, A_3, A_2, visualStyle, false, A_5, A_7, A_8, A_9);
				break;
			case ForegroundThemeStyle.SpecialGroupHeader:
				this.a.a(A_1, A_3, A_2, visualStyle, true, A_5, A_7, A_8, A_9);
				break;
			case ForegroundThemeStyle.Item:
				if (A_9)
				{
					if (visualStyle == VisualStyle.Office2003)
					{
						brush = new SolidBrush(this.a.x);
					}
					else
					{
						brush = this.a.c(A_8);
					}
					if (brush != null)
					{
						A_7.a(A_1, A_2, A_5, A_3, brush);
					}
				}
				else
				{
					if (this.i() != null)
					{
						brush = new SolidBrush(this.i().GrayTextColor);
					}
					else
					{
						brush = new SolidBrush(SystemColors.GrayText);
					}
					A_7.a(A_1, A_2, A_5, A_3, brush);
				}
				break;
			}
			if (brush != null)
			{
				brush.Dispose();
			}
		}

		// Token: 0x0600010E RID: 270 RVA: 0x0000A740 File Offset: 0x00008940
		internal VisualStyle b(ExplorerArea A_1)
		{
			VisualStyle visualStyle = VisualStyle.Default;
			switch (A_1)
			{
			case ExplorerArea.Border:
				visualStyle = this.VisualStyleAreas.BorderStyle;
				break;
			case ExplorerArea.Background:
				visualStyle = this.VisualStyleAreas.BackgroundStyle;
				break;
			case ExplorerArea.GroupHeader:
				visualStyle = this.VisualStyleAreas.GroupHeaderStyle;
				break;
			case ExplorerArea.Items:
				visualStyle = this.VisualStyleAreas.ItemsStyle;
				break;
			case ExplorerArea.HoverItem:
				visualStyle = this.VisualStyleAreas.HoverItemStyle;
				break;
			case ExplorerArea.SelectedItem:
				visualStyle = this.VisualStyleAreas.SelectedItemStyle;
				break;
			}
			if (visualStyle == VisualStyle.Default)
			{
				visualStyle = this.VisualStyle;
			}
			return visualStyle;
		}

		// Token: 0x0600010F RID: 271 RVA: 0x0000A7D0 File Offset: 0x000089D0
		internal void a(Graphics A_1, BackgroundThemeStyle A_2, Rectangle A_3, Rectangle A_4, ExplorerArea A_5, bool A_6, bool A_7, bool A_8, bool A_9)
		{
			VisualStyle visualStyle = this.b(A_5);
			if (A_4.Width <= 0 || A_4.Height <= 0)
			{
				return;
			}
			switch (A_2)
			{
			case BackgroundThemeStyle.ControlBackground:
				if (visualStyle == VisualStyle.Office2007)
				{
					this.h().a(A_1, A_3, A_4);
					return;
				}
				this.a.a(A_1, A_3, A_4, visualStyle);
				return;
			case BackgroundThemeStyle.GroupHeader:
			case BackgroundThemeStyle.SpecialGroupHeader:
			{
				HeaderRoundCorners headerRoundCorners = this.a;
				if (this.a == HeaderRoundCorners.UseDefault)
				{
					if (visualStyle == VisualStyle.Office2003)
					{
						headerRoundCorners = HeaderRoundCorners.Left;
					}
					else if (visualStyle == VisualStyle.VS2005)
					{
						headerRoundCorners = HeaderRoundCorners.None;
					}
					else
					{
						headerRoundCorners = HeaderRoundCorners.Both;
					}
				}
				if (visualStyle == VisualStyle.Office2007)
				{
					this.h().a(A_1, A_3, A_2 == BackgroundThemeStyle.SpecialGroupHeader, headerRoundCorners);
					return;
				}
				this.a.a(A_1, A_3, A_2 == BackgroundThemeStyle.SpecialGroupHeader, visualStyle, headerRoundCorners);
				return;
			}
			case BackgroundThemeStyle.GroupHeaderInverted:
				this.a.a(A_1, A_3, false);
				return;
			case BackgroundThemeStyle.Items:
				if (visualStyle == VisualStyle.Office2007)
				{
					this.h().a(A_1, A_3, A_4, A_6, A_7);
					return;
				}
				this.a.a(A_1, A_3, A_4, visualStyle, A_6, A_7);
				return;
			default:
				return;
			}
		}

		// Token: 0x06000110 RID: 272 RVA: 0x0000A8C8 File Offset: 0x00008AC8
		private void a(Graphics A_1, ExplorerBarItem A_2, Rectangle A_3, ExplorerBarFormatStyle A_4, bool A_5)
		{
			Rectangle empty = Rectangle.Empty;
			JNSB jnsb = new JNSB(!this.UseCompatibleTextRendering);
			jnsb.c(this.j);
			A_3.Inflate(-1, 0);
			Rectangle rectangle = A_3;
			Rectangle rectangle2 = A_3;
			rectangle.X += 2;
			rectangle.Width -= 2;
			if (A_2.Indent != 0)
			{
				rectangle.X += A_2.Indent;
				rectangle.Width -= A_2.Indent;
			}
			Size size = Size.Empty;
			bool flag = false;
			bool flag2 = false;
			VisualStyle visualStyle = this.b(ExplorerArea.Items);
			bool flag3 = this.a(ThemedArea.Items) && visualStyle != VisualStyle.VS2005;
			if (!flag3 && visualStyle == VisualStyle.Office2007)
			{
				flag3 = true;
			}
			Image image = this.g(A_2);
			bool flag4 = A_2.Enabled && base.Enabled && A_2.Group.Enabled;
			int num = 0;
			int x = A_3.X;
			Alignment alignment = this.a(A_2.TextAlignment);
			Alignment alignment2 = this.a(A_2.ImageAlignment);
			if (A_4.ForegroundThemeStyle == ForegroundThemeStyle.Empty)
			{
				A_4.ForegroundThemeStyle = this.a;
			}
			if (A_2.ItemType == ItemType.LinkButton)
			{
				if (image != null || A_2.Icon != null)
				{
					size = this.a(A_2);
					int height = size.Height;
					int width = size.Width;
					int y;
					if (A_3.Height > height)
					{
						y = (A_3.Height - height) / 2 + A_3.Top;
					}
					else
					{
						y = A_3.Bottom - 2 - height;
					}
					if (alignment2 == Alignment.Near)
					{
						rectangle2 = new Rectangle(A_3.Left + 5 + A_2.Indent, y, width, height);
						if (alignment == Alignment.Near)
						{
							rectangle.X = rectangle2.Right + 4;
							rectangle.Width -= rectangle2.Width + 9;
						}
					}
					else if (alignment2 == Alignment.Far)
					{
						rectangle2 = new Rectangle(A_3.Right - width - 5, y, width, height);
						if (alignment == Alignment.Far)
						{
							rectangle.Width -= rectangle2.Width + 9;
						}
					}
					else
					{
						int x2 = A_3.Left + A_2.Indent + (A_3.Width - width) / 2;
						rectangle2 = new Rectangle(x2, y, width, height);
					}
					x = rectangle2.Left;
					num = rectangle2.Right;
				}
				if (flag4)
				{
					if (A_2.a == ItemState.Focus)
					{
						VisualStyle visualStyle2 = this.b(ExplorerArea.HoverItem);
						if ((!flag3 || A_4.ForegroundThemeStyle == ForegroundThemeStyle.Item) && (visualStyle2 == VisualStyle.Standard || visualStyle2 == VisualStyle.Office2007) && A_4.c == TriState.Empty)
						{
							A_4.c = TriState.True;
						}
						flag = true;
					}
					if ((this.i && A_2 == this.b) || (A_2 == this.a && A_2.a == ItemState.Focus))
					{
						flag2 = true;
					}
				}
			}
			else if (A_2.ItemType == ItemType.Description && A_4.ForeColor == this.a.FormatStyle.d)
			{
				Color foreColor = SystemColors.ControlText;
				if (this.i() != null)
				{
					foreColor = this.i().ControlTextColor;
				}
				A_4.ForeColor = foreColor;
			}
			if (!flag3)
			{
				Brush brush = A_4.b(A_3);
				if (brush == null)
				{
					goto IL_3F4;
				}
				A_1.FillRectangle(brush, A_3);
				if ((!flag && !flag2) || visualStyle == VisualStyle.Standard)
				{
					goto IL_3F4;
				}
				Color color = SystemColors.Highlight;
				if (this.i() != null)
				{
					color = this.i().HighlightColor;
				}
				using (Pen pen = new Pen(color))
				{
					JNSE.a(A_1, pen, A_3);
					goto IL_3F4;
				}
			}
			Rectangle a_ = A_3;
			if (A_4.BackgroundThemeStyle == BackgroundThemeStyle.Items)
			{
				a_ = A_2.Group.d();
				A_3.X--;
				A_3.Width += 2;
			}
			if (visualStyle == VisualStyle.Standard)
			{
				this.a(A_1, A_4.BackgroundThemeStyle, a_, A_3, ExplorerArea.Items, flag, A_2.Group.SpecialGroup, flag4, false);
			}
			else
			{
				this.a(A_1, A_4.BackgroundThemeStyle, a_, A_3, ExplorerArea.Items, flag, flag2, flag4, false);
			}
			IL_3F4:
			if (A_2.Icon != null && A_2.ItemType == ItemType.LinkButton)
			{
				JNSE.a(A_1, A_2.Icon, rectangle2, flag4, A_4.BackColor);
			}
			else if (image != null)
			{
				if (flag4)
				{
					int num2 = this.f(A_2);
					if (num2 == -1)
					{
						num2 = this.e(A_2);
					}
					if (num2 >= 0 && this.a != null && num2 < this.a.Images.Count && this.a.ImageSize == rectangle2.Size)
					{
						this.a.Draw(A_1, rectangle2.X, rectangle2.Y, rectangle2.Width, rectangle2.Height, num2);
					}
					else
					{
						A_1.DrawImage(image, rectangle2);
					}
				}
				else
				{
					Bitmap bitmap = new Bitmap(image, rectangle2.Size);
					ControlPaint.DrawImageDisabled(A_1, bitmap, rectangle2.X, rectangle2.Y, A_4.BackColor);
					bitmap.Dispose();
				}
			}
			if (alignment == Alignment.Near)
			{
				jnsb.a(StringAlignment.Near);
			}
			else if (alignment == Alignment.Far)
			{
				jnsb.a(StringAlignment.Far);
				num = A_3.Right;
			}
			else
			{
				jnsb.a(StringAlignment.Center);
				num = A_3.Right;
			}
			jnsb.b(StringAlignment.Center);
			Font font = A_4.a(this.Font);
			jnsb.a(StringTrimming.EllipsisCharacter);
			jnsb.a(A_2.a());
			if (A_2.ItemType != ItemType.Separator && A_5)
			{
				if (flag4)
				{
					if (!flag3 || A_4.ForegroundThemeStyle == ForegroundThemeStyle.None)
					{
						Brush brush2 = A_4.a();
						if (brush2 != null)
						{
							jnsb.a(A_1, A_2.Text, rectangle, font, brush2);
						}
					}
					else
					{
						if (A_2.ItemType == ItemType.Description)
						{
							A_4.ForegroundThemeStyle = ForegroundThemeStyle.GroupHeader;
						}
						this.a(A_1, A_2.Text, font, A_4, rectangle, ExplorerArea.Items, jnsb, flag, true);
					}
					if (this.ShowFocusRectangle && base.ContainsFocus && A_2 == this.c && this.d)
					{
						Color color2 = SystemColors.ControlText;
						if (this.i() != null)
						{
							color2 = this.i().ControlTextColor;
						}
						Pen pen2 = new Pen(color2);
						int num3 = (int)jnsb.a(A_1, A_2.Text, font, A_2.Bounds.Width).Width;
						Rectangle bounds = A_2.Bounds;
						bounds.Width = num3;
						bounds.X = x;
						if (alignment == Alignment.Near)
						{
							bounds.X = A_3.X + 2;
						}
						else if (alignment == Alignment.Far)
						{
							int num4 = rectangle.Right - num3;
							if (num4 < bounds.X)
							{
								bounds.X = num4;
							}
						}
						else
						{
							bounds = A_2.Bounds;
						}
						if (num > bounds.Right)
						{
							bounds.Width = num - bounds.Left;
						}
						bounds.Inflate(-1, -1);
						pen2.DashStyle = DashStyle.Dot;
						JNSE.a(A_1, pen2, bounds);
						pen2.Dispose();
					}
				}
				else if (!flag3 || A_4.ForegroundThemeStyle == ForegroundThemeStyle.None)
				{
					Brush brush3 = A_4.a();
					if (brush3 != null)
					{
						jnsb.a(A_1, A_2.Text, rectangle, font, brush3);
					}
				}
				else
				{
					this.a(A_1, A_2.Text, font, A_4, rectangle, ExplorerArea.Items, jnsb, flag, false);
				}
			}
			if (A_2.ItemType == ItemType.Separator && (visualStyle == VisualStyle.Office2003 || visualStyle == VisualStyle.Office2007))
			{
				int num5 = A_2.Bounds.Left + 8;
				int num6 = A_2.Bounds.Top + A_2.Bounds.Height / 2;
				A_1.DrawLine(SystemPens.ControlLightLight, num5, num6, num5 + A_2.Bounds.Width - 16, num6);
				if (visualStyle == VisualStyle.Office2007)
				{
					using (Pen pen3 = new Pen(this.h().i))
					{
						A_1.DrawLine(pen3, num5 + 1, num6 + 1, num5 + A_2.Bounds.Width - 15, num6 + 1);
					}
				}
			}
			A_4.d();
			jnsb.c();
		}

		// Token: 0x06000111 RID: 273 RVA: 0x0000B0E4 File Offset: 0x000092E4
		internal void a(DrawExplorerBarAreaEventArgs A_1)
		{
			this.OnDrawExplorerBarArea(A_1);
		}

		// Token: 0x06000112 RID: 274 RVA: 0x0000B0F0 File Offset: 0x000092F0
		private ExplorerBarFormatStyle a(ExplorerArea A_1, object A_2)
		{
			if (A_1 == ExplorerArea.GroupHeader)
			{
				ExplorerBarGroup explorerBarGroup = (ExplorerBarGroup)A_2;
				ExplorerBarFormatStyle explorerBarFormatStyle;
				if (explorerBarGroup.SpecialGroup)
				{
					explorerBarFormatStyle = new ExplorerBarFormatStyle(this.c);
				}
				else
				{
					explorerBarFormatStyle = new ExplorerBarFormatStyle(this.b);
				}
				ExplorerBarFormatStyle explorerBarFormatStyle2 = explorerBarFormatStyle.a(explorerBarGroup.StateStyles.FormatStyle);
				bool flag = base.Enabled && explorerBarGroup.Enabled;
				if ((explorerBarGroup.a() == ItemState.Focus || explorerBarGroup.a() == ItemState.SelectedFocus) && flag)
				{
					if (explorerBarGroup.SpecialGroup)
					{
						explorerBarFormatStyle2 = explorerBarFormatStyle2.a(this.h);
					}
					else
					{
						explorerBarFormatStyle2 = explorerBarFormatStyle2.a(this.g);
					}
				}
				return explorerBarFormatStyle2;
			}
			ExplorerBarItem explorerBarItem = null;
			ExplorerBarGroup explorerBarGroup2;
			if (A_1 == ExplorerArea.Items)
			{
				explorerBarItem = (ExplorerBarItem)A_2;
				explorerBarGroup2 = explorerBarItem.Group;
			}
			else
			{
				explorerBarGroup2 = (ExplorerBarGroup)A_2;
			}
			ExplorerBarFormatStyle explorerBarFormatStyle3 = new ExplorerBarFormatStyle(this.d);
			explorerBarFormatStyle3 = explorerBarFormatStyle3.a(explorerBarGroup2.ItemsStateStyles.FormatStyle);
			if (A_1 == ExplorerArea.Items)
			{
				explorerBarFormatStyle3 = explorerBarFormatStyle3.a(explorerBarItem.StateStyles.FormatStyle);
				bool flag2 = base.Enabled && explorerBarGroup2.Enabled && explorerBarItem.Enabled;
				if ((explorerBarItem.a == ItemState.Focus || explorerBarItem.a == ItemState.SelectedFocus) && flag2)
				{
					explorerBarFormatStyle3 = explorerBarFormatStyle3.a(this.f);
				}
				return explorerBarFormatStyle3;
			}
			return explorerBarFormatStyle3;
		}

		// Token: 0x06000113 RID: 275 RVA: 0x0000B238 File Offset: 0x00009438
		internal Brush b(ExplorerArea A_1, object A_2)
		{
			if (A_1 == ExplorerArea.Background)
			{
				ExplorerBarFormatStyle explorerBarFormatStyle = this.w();
				explorerBarFormatStyle = explorerBarFormatStyle.a(this.a);
				return explorerBarFormatStyle.b(base.ClientRectangle);
			}
			if (A_1 == ExplorerArea.GroupHeader)
			{
				ExplorerBarFormatStyle explorerBarFormatStyle2 = this.a(A_1, A_2);
				ExplorerBarGroup explorerBarGroup = (ExplorerBarGroup)A_2;
				if (explorerBarFormatStyle2 != null)
				{
					return explorerBarFormatStyle2.a(explorerBarGroup.c());
				}
				return null;
			}
			else
			{
				if (A_1 == ExplorerArea.Items)
				{
					ExplorerBarItem explorerBarItem = (ExplorerBarItem)A_2;
					ExplorerBarFormatStyle explorerBarFormatStyle3 = this.a(A_1, A_2);
					return explorerBarFormatStyle3.a(explorerBarItem.Bounds);
				}
				ExplorerBarGroup explorerBarGroup2 = (ExplorerBarGroup)A_2;
				ExplorerBarFormatStyle explorerBarFormatStyle4 = this.a(A_1, A_2);
				return explorerBarFormatStyle4.a(explorerBarGroup2.d());
			}
		}

		// Token: 0x06000114 RID: 276 RVA: 0x0000B2D8 File Offset: 0x000094D8
		internal Color c(ExplorerArea A_1, object A_2)
		{
			if (A_1 == ExplorerArea.Background)
			{
				return this.A();
			}
			if (A_1 == ExplorerArea.GroupHeader)
			{
				ExplorerBarFormatStyle explorerBarFormatStyle = this.a(A_1, A_2);
				ExplorerBarGroup explorerBarGroup = (ExplorerBarGroup)A_2;
				if (explorerBarFormatStyle != null)
				{
					return explorerBarFormatStyle.BackColor;
				}
				return Color.Empty;
			}
			else
			{
				if (A_1 == ExplorerArea.Items)
				{
					ExplorerBarItem explorerBarItem = (ExplorerBarItem)A_2;
					ExplorerBarFormatStyle explorerBarFormatStyle2 = this.a(A_1, A_2);
					return explorerBarFormatStyle2.BackColor;
				}
				ExplorerBarGroup explorerBarGroup2 = (ExplorerBarGroup)A_2;
				ExplorerBarFormatStyle explorerBarFormatStyle3 = this.a(A_1, A_2);
				return explorerBarFormatStyle3.BackColor;
			}
		}

		// Token: 0x06000115 RID: 277 RVA: 0x0000B348 File Offset: 0x00009548
		internal Brush d(ExplorerArea A_1, object A_2)
		{
			if (A_1 == ExplorerArea.GroupHeader)
			{
				ExplorerBarGroup explorerBarGroup = (ExplorerBarGroup)A_2;
				ExplorerBarFormatStyle explorerBarFormatStyle = this.a(A_1, A_2);
				return explorerBarFormatStyle.a(this.z());
			}
			ExplorerBarItem explorerBarItem = (ExplorerBarItem)A_2;
			if (explorerBarItem.ItemType == ItemType.Separator)
			{
				return null;
			}
			ExplorerBarFormatStyle explorerBarFormatStyle2 = this.a(A_1, A_2);
			return explorerBarFormatStyle2.a(this.z());
		}

		// Token: 0x06000116 RID: 278 RVA: 0x0000B3A0 File Offset: 0x000095A0
		internal Color e(ExplorerArea A_1, object A_2)
		{
			if (A_1 == ExplorerArea.GroupHeader)
			{
				ExplorerBarGroup explorerBarGroup = (ExplorerBarGroup)A_2;
				ExplorerBarFormatStyle explorerBarFormatStyle = this.a(A_1, A_2);
				return explorerBarFormatStyle.ForeColor;
			}
			ExplorerBarItem explorerBarItem = (ExplorerBarItem)A_2;
			if (explorerBarItem.ItemType == ItemType.Separator)
			{
				return Color.Empty;
			}
			ExplorerBarFormatStyle explorerBarFormatStyle2 = this.a(A_1, A_2);
			return explorerBarFormatStyle2.ForeColor;
		}

		// Token: 0x06000117 RID: 279 RVA: 0x0000B3F0 File Offset: 0x000095F0
		internal void a(Graphics A_1, ExplorerArea A_2, object A_3)
		{
			if (A_2 == ExplorerArea.Background)
			{
				this.a(A_1, base.ClientRectangle, base.ClientRectangle);
				return;
			}
			ExplorerBarItem explorerBarItem = null;
			ExplorerBarGroup explorerBarGroup;
			if (A_2 == ExplorerArea.Items)
			{
				explorerBarItem = (ExplorerBarItem)A_3;
				explorerBarGroup = explorerBarItem.Group;
			}
			else
			{
				explorerBarGroup = (ExplorerBarGroup)A_3;
			}
			if (A_2 == ExplorerArea.GroupHeader)
			{
				ExplorerBarFormatStyle explorerBarFormatStyle;
				if (explorerBarGroup.SpecialGroup)
				{
					explorerBarFormatStyle = new ExplorerBarFormatStyle(this.c);
				}
				else
				{
					explorerBarFormatStyle = new ExplorerBarFormatStyle(this.b);
				}
				ExplorerBarFormatStyle explorerBarFormatStyle2 = this.e(explorerBarGroup);
				this.a(A_1, explorerBarGroup, explorerBarGroup.c(), explorerBarFormatStyle2, false);
				explorerBarFormatStyle2.d();
				explorerBarFormatStyle.d();
				return;
			}
			ExplorerBarFormatStyle explorerBarFormatStyle3 = new ExplorerBarFormatStyle(this.d);
			explorerBarFormatStyle3 = explorerBarFormatStyle3.a(explorerBarGroup.ItemsStateStyles.FormatStyle);
			if (A_2 == ExplorerArea.Items)
			{
				if (!this.a(ThemedArea.Items))
				{
					this.a(A_1, explorerBarGroup, explorerBarGroup.d(), explorerBarFormatStyle3.b(explorerBarGroup.d()), explorerBarGroup.d());
				}
				else
				{
					if (this.a == null)
					{
						this.a = new JNSD();
					}
					this.a(A_1, explorerBarGroup, explorerBarGroup.d(), this.a.a(), explorerBarGroup.d());
				}
				explorerBarGroup.WatermarkImage.a(A_1, explorerBarGroup.d());
			}
			else
			{
				ExplorerBarStateStyles explorerBarStateStyles = new ExplorerBarStateStyles(this.a);
				this.a = explorerBarStateStyles.a(explorerBarItem.Group.ItemsStateStyles);
				ExplorerBarFormatStyle explorerBarFormatStyle4 = this.a(explorerBarItem, explorerBarStateStyles);
				this.a(A_1, explorerBarItem, explorerBarItem.Bounds, explorerBarFormatStyle4, false);
				explorerBarFormatStyle4.d();
			}
			explorerBarFormatStyle3.d();
		}

		// Token: 0x06000118 RID: 280 RVA: 0x0000B568 File Offset: 0x00009768
		private void a(Graphics A_1, ExplorerBarGroup A_2, Rectangle A_3, ExplorerBarStateStyles A_4, Color A_5)
		{
			if (this.Groups.Count <= 0)
			{
				return;
			}
			bool flag = false;
			Rectangle rectangle = Rectangle.Intersect(A_3, A_2.d());
			int height = A_2.d().Height;
			bool flag2 = this.a(OwnerDrawnArea.Item);
			Region clip = A_1.Clip;
			Region region = new Region(A_2.d());
			A_1.Clip = region;
			this.b(ExplorerArea.Items);
			foreach (object obj in A_2.Items)
			{
				ExplorerBarItem explorerBarItem = (ExplorerBarItem)obj;
				if (explorerBarItem.Visible && !explorerBarItem.Container && !Rectangle.Intersect(rectangle, explorerBarItem.Bounds).IsEmpty)
				{
					ExplorerBarFormatStyle explorerBarFormatStyle = this.a(explorerBarItem, A_4);
					if (flag2)
					{
						DrawExplorerBarAreaEventArgs drawExplorerBarAreaEventArgs = new DrawExplorerBarAreaEventArgs(A_1, this, ExplorerBarArea.Items, explorerBarItem.Bounds, explorerBarItem);
						this.OnDrawExplorerBarArea(drawExplorerBarAreaEventArgs);
						flag = drawExplorerBarAreaEventArgs.Handled;
					}
					if (!flag)
					{
						this.a(A_1, explorerBarItem, explorerBarItem.Bounds, explorerBarFormatStyle, true);
					}
					explorerBarFormatStyle.d();
				}
			}
			region.Dispose();
			region = null;
			A_1.Clip = clip;
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000119 RID: 281 RVA: 0x0000B6AC File Offset: 0x000098AC
		// (set) Token: 0x0600011A RID: 282 RVA: 0x0000B6B4 File Offset: 0x000098B4
		[Category("Behavior")]
		[TypeConverter(typeof(FlagsEnumConverter))]
		[DefaultValue(OwnerDrawnArea.None)]
		[Description("Gets or sets a value specifying which area of a ExplorerBar control needs to be drawn manually.")]
		[Editor(typeof(FlagsEnumEditor), typeof(UITypeEditor))]
		public OwnerDrawnArea OwnerDrawnArea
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

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600011B RID: 283 RVA: 0x0000B6BD File Offset: 0x000098BD
		// (set) Token: 0x0600011C RID: 284 RVA: 0x0000B6DF File Offset: 0x000098DF
		[Description("Specifies which parts of the ExplorerBar will be drawn using Windows XP Visual Styles.")]
		[Category("Appearance")]
		[Editor(typeof(FlagsEnumEditor), typeof(UITypeEditor))]
		[TypeConverter(typeof(FlagsEnumConverter))]
		public ThemedArea ThemedAreas
		{
			get
			{
				if (this.i() == null)
				{
					return this.a;
				}
				if (this.i().UseThemes)
				{
					return ThemedArea.All;
				}
				return ThemedArea.None;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					if ((this.ThemedAreas & ThemedArea.ScrollBar) != ThemedArea.None)
					{
						this.ScrollBarStyle.a(true);
					}
					else
					{
						this.ScrollBarStyle.a(false);
					}
					base.Invalidate(true);
				}
			}
		}

		// Token: 0x0600011D RID: 285 RVA: 0x0000B71C File Offset: 0x0000991C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeThemedAreas()
		{
			return this.a != ThemedArea.All;
		}

		// Token: 0x0600011E RID: 286 RVA: 0x0000B72B File Offset: 0x0000992B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetThemedAreas()
		{
			this.ThemedAreas = ThemedArea.All;
		}

		// Token: 0x0600011F RID: 287 RVA: 0x0000B735 File Offset: 0x00009935
		private bool B()
		{
			return this.q;
		}

		// Token: 0x06000120 RID: 288 RVA: 0x0000B73D File Offset: 0x0000993D
		private void d(bool A_1)
		{
			if (this.q != A_1)
			{
				this.q = A_1;
				this.m();
			}
		}

		// Token: 0x06000121 RID: 289 RVA: 0x0000B758 File Offset: 0x00009958
		protected override void OnPaint(PaintEventArgs e)
		{
			long num = DateTime.Now.Ticks;
			this.C();
			if (this.a == null && this.q)
			{
				this.a = new JNSD();
			}
			Region clip = e.Graphics.Clip;
			this.a = base.ClientRectangle;
			bool flag = false;
			if (this.a(OwnerDrawnArea.Background))
			{
				DrawExplorerBarAreaEventArgs drawExplorerBarAreaEventArgs = new DrawExplorerBarAreaEventArgs(e.Graphics, this, ExplorerBarArea.Background, this.a, null);
				this.OnDrawExplorerBarArea(drawExplorerBarAreaEventArgs);
				flag = drawExplorerBarAreaEventArgs.Handled;
			}
			if (!flag)
			{
				this.a(e.Graphics, this.a, e.ClipRectangle);
			}
			Region region = new Region(this.a);
			e.Graphics.Clip = region;
			this.b(e.Graphics, e.ClipRectangle);
			region.Dispose();
			e.Graphics.Clip = clip;
			this.b(e.Graphics);
			if (this.a != null)
			{
				this.a.a();
				this.a = null;
			}
			base.OnPaint(e);
			num = DateTime.Now.Ticks - num;
		}

		// Token: 0x06000122 RID: 290 RVA: 0x0000B878 File Offset: 0x00009A78
		internal void b(Graphics A_1)
		{
			if (this.l() == BorderStyle.None)
			{
				return;
			}
			if (!this.a(ThemedArea.Border))
			{
				ExplorerBarFormatStyle explorerBarFormatStyle = this.w();
				explorerBarFormatStyle = explorerBarFormatStyle.a(this.a);
				Color backColor = explorerBarFormatStyle.BackColor;
				this.a = JNSE.a(A_1, backColor, this.FlatBorderColor, base.ClientRectangle, this.l());
				return;
			}
			if (this.a == null)
			{
				this.a = new JNSD();
			}
			if (this.VisualStyleAreas.BorderStyle == VisualStyle.Office2007 || (this.VisualStyleAreas.BorderStyle == VisualStyle.Default && this.VisualStyle == VisualStyle.Office2007))
			{
				this.a = this.h().a(A_1, base.ClientRectangle);
				return;
			}
			if (this.VisualStyleAreas.BorderStyle == VisualStyle.Office2003 || (this.VisualStyleAreas.BorderStyle == VisualStyle.Default && this.VisualStyle == VisualStyle.Office2003))
			{
				using (Pen pen = new Pen(this.a.g))
				{
					this.a = JNSE.a(A_1, pen, base.ClientRectangle);
					return;
				}
			}
			if (this.VisualStyleAreas.BorderStyle == VisualStyle.VS2005 || (this.VisualStyleAreas.BorderStyle == VisualStyle.Default && this.VisualStyle == VisualStyle.VS2005))
			{
				using (Pen pen2 = new Pen(this.a.n))
				{
					this.a = JNSE.a(A_1, pen2, base.ClientRectangle);
					return;
				}
			}
			this.a = JNSE.a(A_1, this.a.a(), base.ClientRectangle);
			this.a = JNSE.a(A_1, SystemPens.ControlLightLight, this.a);
		}

		// Token: 0x06000123 RID: 291 RVA: 0x0000BA20 File Offset: 0x00009C20
		private void C()
		{
			if (this.ThemedAreas != ThemedArea.None && JNSD.a(this.VisualStyle == VisualStyle.Office2003))
			{
				this.d(true);
				return;
			}
			this.d(false);
		}

		// Token: 0x06000124 RID: 292 RVA: 0x0000BA4C File Offset: 0x00009C4C
		internal void j(ExplorerBarGroup A_1)
		{
			GroupCancelEventArgs groupCancelEventArgs = new GroupCancelEventArgs(A_1);
			bool a_ = !A_1.i;
			if (A_1.Expanded)
			{
				this.OnGroupCollapsing(groupCancelEventArgs);
			}
			else
			{
				this.OnGroupExpanding(groupCancelEventArgs);
			}
			if (!groupCancelEventArgs.Cancel)
			{
				GroupEventArgs groupEventArgs = new GroupEventArgs(A_1);
				A_1.c(a_);
				if (this.a != Effect.None && !base.DesignMode && !this.l && !this.n)
				{
					if (A_1.Items.Count > 0)
					{
						this.k = true;
						this.i(A_1);
						this.k = false;
					}
				}
				else
				{
					this.b = 30;
					this.g = false;
					this.h(null);
					base.Invalidate();
				}
				if (A_1.Expanded)
				{
					this.OnGroupExpanded(groupEventArgs);
					return;
				}
				this.OnGroupCollapsed(groupEventArgs);
			}
		}

		// Token: 0x06000125 RID: 293 RVA: 0x0000BB14 File Offset: 0x00009D14
		private ExplorerBarItem a(int A_1, int A_2)
		{
			if (this.a.Count > 0)
			{
				foreach (object obj in this.a)
				{
					ExplorerBarGroup explorerBarGroup = (ExplorerBarGroup)obj;
					if (explorerBarGroup.Visible)
					{
						foreach (object obj2 in explorerBarGroup.Items)
						{
							ExplorerBarItem explorerBarItem = (ExplorerBarItem)obj2;
							if (explorerBarItem.Visible && explorerBarItem.Bounds.Contains(A_1, A_2))
							{
								return explorerBarItem;
							}
						}
					}
				}
			}
			return null;
		}

		// Token: 0x06000126 RID: 294 RVA: 0x0000BBEC File Offset: 0x00009DEC
		protected override void OnMouseLeave(EventArgs e)
		{
			base.OnMouseLeave(e);
			this.h(null);
			this.k(null);
		}

		// Token: 0x06000127 RID: 295 RVA: 0x0000BC04 File Offset: 0x00009E04
		protected override void OnMouseUp(MouseEventArgs e)
		{
			base.OnMouseUp(e);
			if (this.D() != null && (this.D().a() || this.D().a() == ItemState.Selected || this.D().a() == ItemState.SelectedFocus) && this.D().Enabled)
			{
				this.D().a(false);
				if (this.r)
				{
					if (this.b.a().Contains(e.X, e.Y))
					{
						ExplorerBarGroup explorerBarGroup = this.b;
						GroupCancelEventArgs groupCancelEventArgs = new GroupCancelEventArgs(explorerBarGroup);
						this.OnGroupClosing(groupCancelEventArgs);
						if (!groupCancelEventArgs.Cancel)
						{
							explorerBarGroup.Visible = false;
							GroupEventArgs groupEventArgs = new GroupEventArgs(explorerBarGroup);
							this.OnGroupClosed(groupEventArgs);
						}
					}
				}
				else if (this.p() == this.D())
				{
					ExplorerBarGroup explorerBarGroup2 = this.D();
					if (!explorerBarGroup2.b().Contains(e.X, e.Y))
					{
						GroupEventArgs groupEventArgs2 = new GroupEventArgs(this.D());
						this.OnGroupClick(groupEventArgs2);
					}
					this.ActiveGroup = explorerBarGroup2;
					if (explorerBarGroup2.Expandable)
					{
						explorerBarGroup2.Expanded = !explorerBarGroup2.Expanded;
						base.Invalidate(explorerBarGroup2.c());
					}
					if (this.b != null)
					{
						this.D().a(ItemState.Focus);
					}
				}
			}
			else if (this.o() != null && this.o() == this.GetItemAt(e.X, e.Y))
			{
				ItemEventArgs itemEventArgs = new ItemEventArgs(this.o());
				this.SelectedItem = this.o();
				this.ActiveItem = this.o();
				itemEventArgs.Item.InvokeOnClick();
			}
			this.r = false;
			this.b(null);
			this.b(null);
		}

		// Token: 0x06000128 RID: 296 RVA: 0x0000BDC4 File Offset: 0x00009FC4
		protected override void OnMouseDown(MouseEventArgs e)
		{
			base.OnMouseDown(e);
			this.s = false;
			if (e.Button == MouseButtons.Left)
			{
				if (this.f)
				{
					JNSE.a(this);
				}
				ExplorerBarGroup explorerBarGroup = this.b(e.X, e.Y);
				if (explorerBarGroup != null && explorerBarGroup.Enabled && base.Enabled)
				{
					this.r = explorerBarGroup.a().Contains(e.X, e.Y);
					if (this.r)
					{
						explorerBarGroup.a(true);
					}
					else
					{
						explorerBarGroup.a(ItemState.SelectedFocus);
						this.k(explorerBarGroup);
					}
					this.b(explorerBarGroup);
					return;
				}
				ExplorerBarItem explorerBarItem = this.a(e.X, e.Y);
				if (explorerBarItem != null && explorerBarItem.Visible && explorerBarItem.ItemType == ItemType.LinkButton && base.Enabled && explorerBarItem.Enabled && explorerBarItem.Group.Enabled && !explorerBarItem.Container)
				{
					this.b(explorerBarItem);
				}
			}
		}

		// Token: 0x06000129 RID: 297 RVA: 0x0000BEBC File Offset: 0x0000A0BC
		private ExplorerBarGroup D()
		{
			return this.b;
		}

		// Token: 0x0600012A RID: 298 RVA: 0x0000BEC4 File Offset: 0x0000A0C4
		private void k(ExplorerBarGroup A_1)
		{
			if (this.b != A_1)
			{
				Rectangle rc = Rectangle.Empty;
				if (this.b != null)
				{
					this.D().a(false);
					this.b.b(false);
					this.b.a(ItemState.Normal);
					rc = this.b.c();
					rc.Inflate(1, 1);
					base.Invalidate(rc);
				}
				this.b = A_1;
				if (this.b != null)
				{
					if (this.b.a() != ItemState.Selected && this.b.a() != ItemState.SelectedFocus && !this.b.b())
					{
						this.b.a(ItemState.Focus);
					}
					rc = this.b.c();
					rc.Inflate(1, 1);
					base.Invalidate(rc);
					return;
				}
			}
			else if (this.b != null && this.b.a() != ItemState.SelectedFocus)
			{
				if (A_1.b() || this.r)
				{
					this.b.a(ItemState.Normal);
					return;
				}
				this.b.a(ItemState.Focus);
				Rectangle rc2 = this.b.c();
				rc2.Inflate(1, 1);
				base.Invalidate(rc2);
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600012B RID: 299 RVA: 0x0000BFEA File Offset: 0x0000A1EA
		// (set) Token: 0x0600012C RID: 300 RVA: 0x0000BFF4 File Offset: 0x0000A1F4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public ExplorerBarItem ActiveItem
		{
			get
			{
				return this.c;
			}
			set
			{
				if (this.c != value)
				{
					if (!this.f && value != null)
					{
						return;
					}
					this.c = value;
					if (this.c != null)
					{
						if (!this.ActiveItem.Container && !this.Focused)
						{
							JNSE.a(this);
						}
						this.c = null;
					}
					this.SelectedItem = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x0600012D RID: 301 RVA: 0x0000C054 File Offset: 0x0000A254
		// (set) Token: 0x0600012E RID: 302 RVA: 0x0000C07A File Offset: 0x0000A27A
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public ExplorerBarGroup ActiveGroup
		{
			get
			{
				if (this.c != null)
				{
					return this.c;
				}
				if (this.c != null)
				{
					return this.c.Group;
				}
				return null;
			}
			set
			{
				if (this.c != value)
				{
					if (!this.f && value != null)
					{
						return;
					}
					this.c = value;
					if (this.c != null)
					{
						this.c = null;
					}
					base.Invalidate();
				}
			}
		}

		// Token: 0x0600012F RID: 303 RVA: 0x0000C0AD File Offset: 0x0000A2AD
		private ExplorerBarItem E()
		{
			return this.d;
		}

		// Token: 0x06000130 RID: 304 RVA: 0x0000C0B8 File Offset: 0x0000A2B8
		private void h(ExplorerBarItem A_1)
		{
			if (A_1 != this.d)
			{
				if (this.d != null)
				{
					this.d.a = ItemState.Normal;
					base.Invalidate(this.d.Bounds);
				}
				this.d = A_1;
				if (this.d != null)
				{
					if (this.d.a != ItemState.SelectedFocus)
					{
						this.d.a = ItemState.Focus;
					}
					base.Invalidate(this.d.Bounds);
				}
			}
		}

		// Token: 0x06000131 RID: 305 RVA: 0x0000C130 File Offset: 0x0000A330
		private void a(Cursor A_1)
		{
			if (A_1 == null)
			{
				if (this.a != null)
				{
					base.Cursor = this.a;
					this.a = null;
					return;
				}
			}
			else if (A_1 != this.Cursor)
			{
				if (this.a == null)
				{
					this.a = this.Cursor;
				}
				base.Cursor = A_1;
			}
		}

		// Token: 0x06000132 RID: 306 RVA: 0x0000C198 File Offset: 0x0000A398
		protected override void OnMouseMove(MouseEventArgs e)
		{
			base.OnMouseMove(e);
			ExplorerBarGroup explorerBarGroup = this.b(e.X, e.Y);
			if (explorerBarGroup != null)
			{
				this.a(explorerBarGroup.Cursor);
				if (explorerBarGroup.ToolTipText != string.Empty)
				{
					if (this.o != explorerBarGroup.d)
					{
						this.o = explorerBarGroup.d;
						this.n = -1;
						this.c(explorerBarGroup.ToolTipText);
					}
				}
				else if (this.a != null)
				{
					this.a.Dispose();
					this.a = null;
					this.n = -1;
					this.o = -1;
				}
				if (e.Button == MouseButtons.Left)
				{
					if (this.r)
					{
						explorerBarGroup.a(explorerBarGroup.a().Contains(e.X, e.Y));
					}
					else
					{
						explorerBarGroup.a(ItemState.SelectedFocus);
					}
				}
				this.h(null);
				explorerBarGroup.b(explorerBarGroup.a().Contains(e.X, e.Y));
				this.k(explorerBarGroup);
				return;
			}
			this.k(null);
			ExplorerBarItem explorerBarItem = this.a(e.X, e.Y);
			if (explorerBarItem == null)
			{
				this.a(null);
				if (this.a != null)
				{
					this.a.Dispose();
					this.a = null;
					this.n = -1;
					this.o = -1;
				}
				this.h(null);
				return;
			}
			this.a(explorerBarItem.Cursor);
			if (explorerBarItem.ToolTipText != string.Empty)
			{
				if (this.n != explorerBarItem.c)
				{
					this.n = explorerBarItem.c;
					this.o = -1;
					this.c(explorerBarItem.ToolTipText);
				}
			}
			else if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
				this.n = -1;
				this.o = -1;
			}
			if (explorerBarItem.ItemType == ItemType.LinkButton)
			{
				this.h(explorerBarItem);
				return;
			}
			this.h(null);
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000133 RID: 307 RVA: 0x0000C38A File Offset: 0x0000A58A
		// (set) Token: 0x06000134 RID: 308 RVA: 0x0000C392 File Offset: 0x0000A592
		[DefaultValue(true)]
		[Description("Indicates whether a ToolTip is shown when the mouse passes over a group or item.")]
		[Category("Behavior")]
		public bool ShowToolTips
		{
			get
			{
				return this.t;
			}
			set
			{
				this.t = value;
			}
		}

		// Token: 0x06000135 RID: 309 RVA: 0x0000C39C File Offset: 0x0000A59C
		private void c(string A_1)
		{
			if ((this.u() == null || this.u().ContainsFocus) && this.t)
			{
				if (this.a != null)
				{
					this.a.Dispose();
					this.a = null;
				}
				this.a = new ToolTip();
				this.a.SetToolTip(this, A_1);
			}
		}

		// Token: 0x06000136 RID: 310 RVA: 0x0000C3F8 File Offset: 0x0000A5F8
		public HitTest HitTest()
		{
			Point pt = Cursor.Position;
			pt = base.PointToClient(pt);
			return this.HitTest(pt);
		}

		// Token: 0x06000137 RID: 311 RVA: 0x0000C41C File Offset: 0x0000A61C
		public HitTest HitTest(int x, int y)
		{
			Point pt = new Point(x, y);
			return this.HitTest(pt);
		}

		// Token: 0x06000138 RID: 312 RVA: 0x0000C43C File Offset: 0x0000A63C
		public HitTest HitTest(Point pt)
		{
			if (this.a.Bounds.Contains(pt) && this.a.Visible)
			{
				return Janus.Windows.ExplorerBar.HitTest.ScrollBar;
			}
			foreach (object obj in this.a)
			{
				ExplorerBarGroup explorerBarGroup = (ExplorerBarGroup)obj;
				if (explorerBarGroup.c().Contains(pt))
				{
					if (explorerBarGroup.b().Contains(pt))
					{
						return Janus.Windows.ExplorerBar.HitTest.CollapseHeaderButton;
					}
					if (explorerBarGroup.a().Contains(pt))
					{
						return Janus.Windows.ExplorerBar.HitTest.CloseHeaderButton;
					}
					return Janus.Windows.ExplorerBar.HitTest.ExplorerBarGroup;
				}
				else if (explorerBarGroup.d().Contains(pt))
				{
					return Janus.Windows.ExplorerBar.HitTest.ExplorerBarItem;
				}
			}
			return Janus.Windows.ExplorerBar.HitTest.None;
		}

		// Token: 0x06000139 RID: 313 RVA: 0x0000C514 File Offset: 0x0000A714
		internal void i(ExplorerBarItem A_1)
		{
			ItemEventArgs itemEventArgs = new ItemEventArgs(A_1);
			this.OnItemClick(itemEventArgs);
		}

		// Token: 0x0600013A RID: 314 RVA: 0x0000C530 File Offset: 0x0000A730
		public ExplorerBarItem GetItemAt()
		{
			Point point = Cursor.Position;
			point = base.PointToClient(point);
			return this.a(point.X, point.Y);
		}

		// Token: 0x0600013B RID: 315 RVA: 0x0000C55F File Offset: 0x0000A75F
		public ExplorerBarItem GetItemAt(int x, int y)
		{
			return this.a(x, y);
		}

		// Token: 0x0600013C RID: 316 RVA: 0x0000C569 File Offset: 0x0000A769
		public ExplorerBarItem GetItemAt(Point point)
		{
			return this.a(point.X, point.Y);
		}

		// Token: 0x0600013D RID: 317 RVA: 0x0000C580 File Offset: 0x0000A780
		public ExplorerBarGroup GetGroupAt()
		{
			Point point = Cursor.Position;
			point = base.PointToClient(point);
			return this.b(point.X, point.Y);
		}

		// Token: 0x0600013E RID: 318 RVA: 0x0000C5AF File Offset: 0x0000A7AF
		public ExplorerBarGroup GetGroupAt(int x, int y)
		{
			return this.b(x, y);
		}

		// Token: 0x0600013F RID: 319 RVA: 0x0000C5B9 File Offset: 0x0000A7B9
		public ExplorerBarGroup GetGroupAt(Point point)
		{
			return this.b(point.X, point.Y);
		}

		// Token: 0x06000140 RID: 320 RVA: 0x0000C5D0 File Offset: 0x0000A7D0
		private ExplorerBarGroup b(int A_1, int A_2)
		{
			foreach (object obj in this.a)
			{
				ExplorerBarGroup explorerBarGroup = (ExplorerBarGroup)obj;
				if (explorerBarGroup.Visible && explorerBarGroup.c().Contains(A_1, A_2))
				{
					return explorerBarGroup;
				}
			}
			return null;
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000141 RID: 321 RVA: 0x0000C648 File Offset: 0x0000A848
		// (set) Token: 0x06000142 RID: 322 RVA: 0x0000C650 File Offset: 0x0000A850
		[Category("Appearance")]
		[DefaultValue(-1)]
		[Description("Gets or sets a value specifying the level of alpha (transparency) used to draw the objects in the ExplorerBar control.")]
		public int Alpha
		{
			get
			{
				return this.p;
			}
			set
			{
				if (value < -1 || value > 255)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (value != this.p)
				{
					this.p = value;
					base.Invalidate(true);
				}
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000143 RID: 323 RVA: 0x0000C67B File Offset: 0x0000A87B
		// (set) Token: 0x06000144 RID: 324 RVA: 0x0000C683 File Offset: 0x0000A883
		[DefaultValue(AlphaMode.Opaque)]
		[Category("Appearance")]
		[Description("Specifies the level of alpha to use in the ExplorerBar control.")]
		public AlphaMode AlphaMode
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
					throw new ArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					base.Invalidate(true);
				}
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000145 RID: 325 RVA: 0x0000C6C2 File Offset: 0x0000A8C2
		// (set) Token: 0x06000146 RID: 326 RVA: 0x0000C6CA File Offset: 0x0000A8CA
		[Category("Appearance")]
		[Description("Specifies the level of alpha (transparency) to use in the background.")]
		[DefaultValue(AlphaMode.Empty)]
		public AlphaMode BackColorAlphaMode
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
				if (value != this.BackColorAlphaMode)
				{
					this.b = value;
					base.Invalidate(true);
				}
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000147 RID: 327 RVA: 0x0000C700 File Offset: 0x0000A900
		// (set) Token: 0x06000148 RID: 328 RVA: 0x0000C708 File Offset: 0x0000A908
		[DefaultValue(AlphaMode.Empty)]
		[Description("Specifyies the level of alpha (transparency) to use in the foreground.")]
		[Category("Appearance")]
		public AlphaMode ForeColorAlphaMode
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
				if (this.c != value)
				{
					this.c = value;
					base.Invalidate(true);
				}
			}
		}

		// Token: 0x06000149 RID: 329 RVA: 0x0000C73E File Offset: 0x0000A93E
		private AlphaMode F()
		{
			if (this.BackColorAlphaMode != AlphaMode.Empty)
			{
				return this.BackColorAlphaMode;
			}
			return this.a;
		}

		// Token: 0x0600014A RID: 330 RVA: 0x0000C755 File Offset: 0x0000A955
		private AlphaMode G()
		{
			if (this.c != AlphaMode.Empty)
			{
				return this.c;
			}
			return this.a;
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x0600014B RID: 331 RVA: 0x0000C76C File Offset: 0x0000A96C
		// (remove) Token: 0x0600014C RID: 332 RVA: 0x0000C77F File Offset: 0x0000A97F
		[Description("Event fired when an ExplorerBarGroup is about to be expanded by either a programmatic modification or user interaction.")]
		public event GroupCancelEventHandler GroupExpanding
		{
			add
			{
				base.Events.AddHandler(ExplorerBar.b, value);
			}
			remove
			{
				base.Events.RemoveHandler(ExplorerBar.b, value);
			}
		}

		// Token: 0x0600014D RID: 333 RVA: 0x0000C794 File Offset: 0x0000A994
		protected virtual void OnGroupExpanding(GroupCancelEventArgs e)
		{
			GroupCancelEventHandler groupCancelEventHandler = base.Events[ExplorerBar.b] as GroupCancelEventHandler;
			if (groupCancelEventHandler != null)
			{
				groupCancelEventHandler(this, e);
			}
		}

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x0600014E RID: 334 RVA: 0x0000C7C2 File Offset: 0x0000A9C2
		// (remove) Token: 0x0600014F RID: 335 RVA: 0x0000C7D5 File Offset: 0x0000A9D5
		[Description("Event fired when an ExplorerBarGroup is about to be closed by user interaction.")]
		public event GroupCancelEventHandler GroupClosing
		{
			add
			{
				base.Events.AddHandler(ExplorerBar.c, value);
			}
			remove
			{
				base.Events.RemoveHandler(ExplorerBar.c, value);
			}
		}

		// Token: 0x06000150 RID: 336 RVA: 0x0000C7E8 File Offset: 0x0000A9E8
		protected virtual void OnGroupClosing(GroupCancelEventArgs e)
		{
			GroupCancelEventHandler groupCancelEventHandler = base.Events[ExplorerBar.c] as GroupCancelEventHandler;
			if (groupCancelEventHandler != null)
			{
				groupCancelEventHandler(this, e);
			}
		}

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06000151 RID: 337 RVA: 0x0000C816 File Offset: 0x0000AA16
		// (remove) Token: 0x06000152 RID: 338 RVA: 0x0000C829 File Offset: 0x0000AA29
		[Description("Event fired when an ExplorerBarGroup is closed by user interaction.")]
		public event GroupEventHandler GroupClosed
		{
			add
			{
				base.Events.AddHandler(ExplorerBar.d, value);
			}
			remove
			{
				base.Events.RemoveHandler(ExplorerBar.d, value);
			}
		}

		// Token: 0x06000153 RID: 339 RVA: 0x0000C83C File Offset: 0x0000AA3C
		protected virtual void OnGroupClosed(GroupEventArgs e)
		{
			GroupEventHandler groupEventHandler = base.Events[ExplorerBar.d] as GroupEventHandler;
			if (groupEventHandler != null)
			{
				groupEventHandler(this, e);
			}
		}

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x06000154 RID: 340 RVA: 0x0000C86A File Offset: 0x0000AA6A
		// (remove) Token: 0x06000155 RID: 341 RVA: 0x0000C87D File Offset: 0x0000AA7D
		[Description("Event fired when an ExplorerBarGroup is about to be collapsed by either a programmatic modification or user interaction.")]
		public event GroupCancelEventHandler GroupCollapsing
		{
			add
			{
				base.Events.AddHandler(ExplorerBar.e, value);
			}
			remove
			{
				base.Events.RemoveHandler(ExplorerBar.e, value);
			}
		}

		// Token: 0x06000156 RID: 342 RVA: 0x0000C890 File Offset: 0x0000AA90
		protected virtual void OnGroupCollapsing(GroupCancelEventArgs e)
		{
			GroupCancelEventHandler groupCancelEventHandler = base.Events[ExplorerBar.e] as GroupCancelEventHandler;
			if (groupCancelEventHandler != null)
			{
				groupCancelEventHandler(this, e);
			}
		}

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x06000157 RID: 343 RVA: 0x0000C8BE File Offset: 0x0000AABE
		// (remove) Token: 0x06000158 RID: 344 RVA: 0x0000C8D1 File Offset: 0x0000AAD1
		[Description("Event fired when an ExplorerBarGroup was expanded by either a programmatic modification or user interaction.")]
		public event GroupEventHandler GroupExpanded
		{
			add
			{
				base.Events.AddHandler(ExplorerBar.f, value);
			}
			remove
			{
				base.Events.RemoveHandler(ExplorerBar.f, value);
			}
		}

		// Token: 0x06000159 RID: 345 RVA: 0x0000C8E4 File Offset: 0x0000AAE4
		protected virtual void OnGroupExpanded(GroupEventArgs e)
		{
			GroupEventHandler groupEventHandler = base.Events[ExplorerBar.f] as GroupEventHandler;
			if (groupEventHandler != null)
			{
				groupEventHandler(this, e);
			}
		}

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x0600015A RID: 346 RVA: 0x0000C912 File Offset: 0x0000AB12
		// (remove) Token: 0x0600015B RID: 347 RVA: 0x0000C925 File Offset: 0x0000AB25
		[Description("Event fired when an ExplorerBarGroup was collapsed by either a programmatic modification or user interaction.")]
		public event GroupEventHandler GroupCollapsed
		{
			add
			{
				base.Events.AddHandler(ExplorerBar.g, value);
			}
			remove
			{
				base.Events.RemoveHandler(ExplorerBar.g, value);
			}
		}

		// Token: 0x0600015C RID: 348 RVA: 0x0000C938 File Offset: 0x0000AB38
		protected virtual void OnGroupCollapsed(GroupEventArgs e)
		{
			GroupEventHandler groupEventHandler = base.Events[ExplorerBar.g] as GroupEventHandler;
			if (groupEventHandler != null)
			{
				groupEventHandler(this, e);
			}
		}

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x0600015D RID: 349 RVA: 0x0000C966 File Offset: 0x0000AB66
		// (remove) Token: 0x0600015E RID: 350 RVA: 0x0000C979 File Offset: 0x0000AB79
		[Description("Occurs after a layout is loaded.")]
		public event EventHandler LayoutLoad
		{
			add
			{
				base.Events.AddHandler(ExplorerBar.h, value);
			}
			remove
			{
				base.Events.AddHandler(ExplorerBar.h, value);
			}
		}

		// Token: 0x0600015F RID: 351 RVA: 0x0000C98C File Offset: 0x0000AB8C
		protected virtual void OnLayoutLoad(EventArgs e)
		{
			EventHandler eventHandler = base.Events[ExplorerBar.h] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x06000160 RID: 352 RVA: 0x0000C9BA File Offset: 0x0000ABBA
		// (remove) Token: 0x06000161 RID: 353 RVA: 0x0000C9CD File Offset: 0x0000ABCD
		[Description("Occurs after the CurrentLayout property has changed.")]
		public event EventHandler CurrentLayoutChanged
		{
			add
			{
				base.Events.AddHandler(ExplorerBar.i, value);
			}
			remove
			{
				base.Events.AddHandler(ExplorerBar.i, value);
			}
		}

		// Token: 0x06000162 RID: 354 RVA: 0x0000C9E0 File Offset: 0x0000ABE0
		protected virtual void OnCurrentLayoutChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[ExplorerBar.i] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x06000163 RID: 355 RVA: 0x0000CA0E File Offset: 0x0000AC0E
		// (remove) Token: 0x06000164 RID: 356 RVA: 0x0000CA21 File Offset: 0x0000AC21
		[Description("Occurs before the CurrentLayout property changes")]
		public event CancelEventHandler CurrentLayoutChanging
		{
			add
			{
				base.Events.AddHandler(ExplorerBar.j, value);
			}
			remove
			{
				base.Events.AddHandler(ExplorerBar.j, value);
			}
		}

		// Token: 0x06000165 RID: 357 RVA: 0x0000CA34 File Offset: 0x0000AC34
		protected virtual void OnCurrentLayoutChanging(CancelEventArgs e)
		{
			CancelEventHandler cancelEventHandler = base.Events[ExplorerBar.j] as CancelEventHandler;
			if (cancelEventHandler != null)
			{
				cancelEventHandler(this, e);
			}
		}

		// Token: 0x1400000A RID: 10
		// (add) Token: 0x06000166 RID: 358 RVA: 0x0000CA62 File Offset: 0x0000AC62
		// (remove) Token: 0x06000167 RID: 359 RVA: 0x0000CA75 File Offset: 0x0000AC75
		[Description("Event fired when the user clicks on an ExplorerBarItem.")]
		public event ItemEventHandler ItemClick
		{
			add
			{
				base.Events.AddHandler(ExplorerBar.k, value);
			}
			remove
			{
				base.Events.RemoveHandler(ExplorerBar.k, value);
			}
		}

		// Token: 0x06000168 RID: 360 RVA: 0x0000CA88 File Offset: 0x0000AC88
		protected virtual void OnItemClick(ItemEventArgs e)
		{
			ItemEventHandler itemEventHandler = base.Events[ExplorerBar.k] as ItemEventHandler;
			if (itemEventHandler != null)
			{
				itemEventHandler(this, e);
			}
		}

		// Token: 0x1400000B RID: 11
		// (add) Token: 0x06000169 RID: 361 RVA: 0x0000CAB6 File Offset: 0x0000ACB6
		// (remove) Token: 0x0600016A RID: 362 RVA: 0x0000CAC9 File Offset: 0x0000ACC9
		public event DrawExplorerBarAreaEventHandler DrawExplorerBarArea
		{
			add
			{
				base.Events.AddHandler(ExplorerBar.l, value);
			}
			remove
			{
				base.Events.RemoveHandler(ExplorerBar.l, value);
			}
		}

		// Token: 0x0600016B RID: 363 RVA: 0x0000CADC File Offset: 0x0000ACDC
		protected virtual void OnDrawExplorerBarArea(DrawExplorerBarAreaEventArgs e)
		{
			DrawExplorerBarAreaEventHandler drawExplorerBarAreaEventHandler = base.Events[ExplorerBar.l] as DrawExplorerBarAreaEventHandler;
			if (drawExplorerBarAreaEventHandler != null)
			{
				drawExplorerBarAreaEventHandler(this, e);
			}
		}

		// Token: 0x1400000C RID: 12
		// (add) Token: 0x0600016C RID: 364 RVA: 0x0000CB0A File Offset: 0x0000AD0A
		// (remove) Token: 0x0600016D RID: 365 RVA: 0x0000CB1D File Offset: 0x0000AD1D
		[Description("Event fired when the user clicks on a ExplorerBarGroup.")]
		public event GroupEventHandler GroupClick
		{
			add
			{
				base.Events.AddHandler(ExplorerBar.m, value);
			}
			remove
			{
				base.Events.RemoveHandler(ExplorerBar.m, value);
			}
		}

		// Token: 0x0600016E RID: 366 RVA: 0x0000CB30 File Offset: 0x0000AD30
		protected virtual void OnGroupClick(GroupEventArgs e)
		{
			GroupEventHandler groupEventHandler = base.Events[ExplorerBar.m] as GroupEventHandler;
			if (groupEventHandler != null)
			{
				groupEventHandler(this, e);
			}
		}

		// Token: 0x04000001 RID: 1
		private const int _Deleted;

		// Token: 0x04000002 RID: 2
		private const int $FD$2;

		// Token: 0x04000003 RID: 3
		public const int AlphaEmpty = -1;

		// Token: 0x04000004 RID: 4
		private IContainer a;

		// Token: 0x04000005 RID: 5
		internal JNSL a;

		// Token: 0x04000006 RID: 6
		private ExplorerBarLicenseProvider.a a;

		// Token: 0x04000007 RID: 7
		private JNSP a;

		// Token: 0x04000008 RID: 8
		private JNSP b;

		// Token: 0x04000009 RID: 9
		private JNSP c;

		// Token: 0x0400000A RID: 10
		private JNSP d;

		// Token: 0x0400000B RID: 11
		private JNSN a;

		// Token: 0x0400000C RID: 12
		private int a;

		// Token: 0x0400000D RID: 13
		private ExplorerBarLayoutCollection a;

		// Token: 0x0400000E RID: 14
		private ExplorerBarLayout a;

		// Token: 0x0400000F RID: 15
		private ExplorerBarLayout b;

		// Token: 0x04000010 RID: 16
		private bool a;

		// Token: 0x04000011 RID: 17
		private ExplorerBarFormatStyle a;

		// Token: 0x04000012 RID: 18
		private ExplorerBarFormatStyle b;

		// Token: 0x04000013 RID: 19
		private ExplorerBarFormatStyle c;

		// Token: 0x04000014 RID: 20
		private ExplorerBarFormatStyle d;

		// Token: 0x04000015 RID: 21
		private ExplorerBarFormatStyle e;

		// Token: 0x04000016 RID: 22
		private ExplorerBarFormatStyle f;

		// Token: 0x04000017 RID: 23
		private ExplorerBarFormatStyle g;

		// Token: 0x04000018 RID: 24
		private ExplorerBarFormatStyle h;

		// Token: 0x04000019 RID: 25
		private ExplorerBarStateStyles a;

		// Token: 0x0400001A RID: 26
		private ExplorerBarStateStyles b;

		// Token: 0x0400001B RID: 27
		private ExplorerBarStateStyles c;

		// Token: 0x0400001C RID: 28
		private JanusApplicationSettings a;

		// Token: 0x0400001D RID: 29
		private bool b;

		// Token: 0x0400001E RID: 30
		private string a;

		// Token: 0x0400001F RID: 31
		private static readonly object a = new object();

		// Token: 0x04000020 RID: 32
		private static bool c;

		// Token: 0x04000021 RID: 33
		private bool d;

		// Token: 0x04000022 RID: 34
		private ExplorerBarVisualStyleAreas a;

		// Token: 0x04000023 RID: 35
		private HeaderRoundCorners a;

		// Token: 0x04000024 RID: 36
		private bool e;

		// Token: 0x04000025 RID: 37
		private bool f;

		// Token: 0x04000026 RID: 38
		private VisualStyle a = VisualStyle.Standard;

		// Token: 0x04000027 RID: 39
		private Office2007ColorScheme a;

		// Token: 0x04000028 RID: 40
		private Color a;

		// Token: 0x04000029 RID: 41
		private JNSK a;

		// Token: 0x0400002A RID: 42
		private VisualStyleManager a;

		// Token: 0x0400002B RID: 43
		private string b;

		// Token: 0x0400002C RID: 44
		private JanusColorScheme a;

		// Token: 0x0400002D RID: 45
		private Rectangle a = Rectangle.Empty;

		// Token: 0x0400002E RID: 46
		private BorderStyle a;

		// Token: 0x0400002F RID: 47
		private ExplorerBarGroupCollection a;

		// Token: 0x04000030 RID: 48
		private Color b = Color.Empty;

		// Token: 0x04000031 RID: 49
		private Color c = Color.Empty;

		// Token: 0x04000032 RID: 50
		private float a;

		// Token: 0x04000033 RID: 51
		private bool g;

		// Token: 0x04000034 RID: 52
		private int b = 30;

		// Token: 0x04000035 RID: 53
		private bool h;

		// Token: 0x04000036 RID: 54
		private ImageDrawMode a;

		// Token: 0x04000037 RID: 55
		private ExplorerBarWatermarkImage a;

		// Token: 0x04000038 RID: 56
		private Size a = Size.Empty;

		// Token: 0x04000039 RID: 57
		private ImageList a;

		// Token: 0x0400003A RID: 58
		private ExplorerBarItem a;

		// Token: 0x0400003B RID: 59
		private ExplorerBarGroup a;

		// Token: 0x0400003C RID: 60
		private ExplorerBarItem b;

		// Token: 0x0400003D RID: 61
		private bool i;

		// Token: 0x0400003E RID: 62
		private int c = 10;

		// Token: 0x0400003F RID: 63
		private int d = -1;

		// Token: 0x04000040 RID: 64
		private int e = -1;

		// Token: 0x04000041 RID: 65
		private int f = -1;

		// Token: 0x04000042 RID: 66
		private int g = -1;

		// Token: 0x04000043 RID: 67
		private bool j = true;

		// Token: 0x04000044 RID: 68
		private bool k;

		// Token: 0x04000045 RID: 69
		private bool? a;

		// Token: 0x04000046 RID: 70
		private bool l;

		// Token: 0x04000047 RID: 71
		private Form a;

		// Token: 0x04000048 RID: 72
		private int h;

		// Token: 0x04000049 RID: 73
		private int i = 1;

		// Token: 0x0400004A RID: 74
		private bool m;

		// Token: 0x0400004B RID: 75
		private VerticalScrollBar a;

		// Token: 0x0400004C RID: 76
		private int j;

		// Token: 0x0400004D RID: 77
		private BackgroundThemeStyle a = BackgroundThemeStyle.ControlBackground;

		// Token: 0x0400004E RID: 78
		internal JNSD a;

		// Token: 0x0400004F RID: 79
		private bool n;

		// Token: 0x04000050 RID: 80
		private bool o;

		// Token: 0x04000051 RID: 81
		private int k = 50;

		// Token: 0x04000052 RID: 82
		private bool p = true;

		// Token: 0x04000053 RID: 83
		private Effect a;

		// Token: 0x04000054 RID: 84
		private int l = -1;

		// Token: 0x04000055 RID: 85
		private string c = global::a.a("");

		// Token: 0x04000056 RID: 86
		private int m = -1;

		// Token: 0x04000057 RID: 87
		private string d = global::a.a("");

		// Token: 0x04000058 RID: 88
		private ForegroundThemeStyle a = ForegroundThemeStyle.None;

		// Token: 0x04000059 RID: 89
		private OwnerDrawnArea a;

		// Token: 0x0400005A RID: 90
		private ThemedArea a = ThemedArea.All;

		// Token: 0x0400005B RID: 91
		private bool q;

		// Token: 0x0400005C RID: 92
		private bool r;

		// Token: 0x0400005D RID: 93
		private bool s = true;

		// Token: 0x0400005E RID: 94
		private ExplorerBarGroup b;

		// Token: 0x0400005F RID: 95
		private ExplorerBarItem c;

		// Token: 0x04000060 RID: 96
		private ExplorerBarGroup c;

		// Token: 0x04000061 RID: 97
		private ExplorerBarItem d;

		// Token: 0x04000062 RID: 98
		private Cursor a;

		// Token: 0x04000063 RID: 99
		private bool t = true;

		// Token: 0x04000064 RID: 100
		private ToolTip a;

		// Token: 0x04000065 RID: 101
		private int n = -1;

		// Token: 0x04000066 RID: 102
		private int o = -1;

		// Token: 0x04000067 RID: 103
		private int p = -1;

		// Token: 0x04000068 RID: 104
		private AlphaMode a = AlphaMode.Opaque;

		// Token: 0x04000069 RID: 105
		private AlphaMode b;

		// Token: 0x0400006A RID: 106
		private AlphaMode c;

		// Token: 0x0400006B RID: 107
		private static readonly object b = new object();

		// Token: 0x0400006C RID: 108
		private static readonly object c = new object();

		// Token: 0x0400006D RID: 109
		private static readonly object d = new object();

		// Token: 0x0400006E RID: 110
		private static readonly object e = new object();

		// Token: 0x0400006F RID: 111
		private static readonly object f = new object();

		// Token: 0x04000070 RID: 112
		private static readonly object g = new object();

		// Token: 0x04000071 RID: 113
		private static readonly object h = new object();

		// Token: 0x04000072 RID: 114
		private static readonly object i = new object();

		// Token: 0x04000073 RID: 115
		private static readonly object j = new object();

		// Token: 0x04000074 RID: 116
		private static readonly object k = new object();

		// Token: 0x04000075 RID: 117
		private static readonly object l = new object();

		// Token: 0x04000076 RID: 118
		private static readonly object m = new object();
	}
}
