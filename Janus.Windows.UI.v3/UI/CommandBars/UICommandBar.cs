using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.Windows.Forms;
using Janus.Windows.Common;
using Janus.Windows.Common.Layouts;
using Janus.Windows.EditControls;
using Janus.Windows.UI.Design;
using Janus.Windows.UI.Internal;

namespace Janus.Windows.UI.CommandBars
{
	// Token: 0x02000035 RID: 53
	[DefaultEvent("CommandClick")]
	[Designer(typeof(CommandBarDesigner))]
	[ToolboxItem(false)]
	[DefaultProperty("CommandBarType")]
	public class UICommandBar : Control, JNSA, JNSAO, IFormatStyleOwner, JNSY, ISupportInitialize, IJanusXmlLayoutsSupport, ISupportVisualStyles
	{
		// Token: 0x06000AA5 RID: 2725 RVA: 0x000358D2 File Offset: 0x00033AD2
		public UICommandBar() : this(null, global::a.a(""))
		{
		}

		// Token: 0x06000AA6 RID: 2726 RVA: 0x000358E5 File Offset: 0x00033AE5
		public UICommandBar(string key) : this(null, key)
		{
		}

		// Token: 0x06000AA7 RID: 2727 RVA: 0x000358F0 File Offset: 0x00033AF0
		public UICommandBar(UICommandManager commandManager, string key)
		{
			this.h();
			this.i();
			this.Text = key;
			base.SetStyle(ControlStyles.UserPaint, true);
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			base.SetStyle(ControlStyles.SupportsTransparentBackColor, true);
			base.SetStyle(ControlStyles.Selectable, false);
			this.BackColor = Color.Transparent;
			this.TabStop = false;
			this.CommandManager = commandManager;
			this.Key = key;
		}

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x06000AA8 RID: 2728 RVA: 0x00035A2F File Offset: 0x00033C2F
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x06000AA9 RID: 2729 RVA: 0x00035A37 File Offset: 0x00033C37
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x06000AAA RID: 2730 RVA: 0x00035A3A File Offset: 0x00033C3A
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000AAB RID: 2731 RVA: 0x00035A40 File Offset: 0x00033C40
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader reader)
		{
			this.a = true;
			this.au();
			this.s = (bool)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓜᒶᓎᓛᓐᓎᓍᒬᓘᓖᓖᓊᓗᓍᒫᓊᓛ"), typeof(bool), false);
			this.a = (VisualStyle)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒿᓒᓜᓞᓊᓕᒼᓝᓢᓕᓎ"), typeof(VisualStyle), VisualStyle.Default);
			this.a = (TextAlign)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒽᓎᓡᓝᒪᓕᓒᓐᓗ"), typeof(TextAlign), TextAlign.Default);
			this.a = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒾᓜᓎᒽᓑᓎᓖᓎᓜ"), typeof(InheritableBoolean), InheritableBoolean.Default);
			this.b = (View)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒿᓒᓎᓠ"), typeof(View), View.Default);
			this.c = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒪᓕᓕᓘᓠᒬᓕᓘᓜᓎ"), typeof(InheritableBoolean), InheritableBoolean.Default);
			this.b = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒪᓕᓕᓘᓠᒬᓞᓜᓝᓘᓖᓒᓣᓎ"), typeof(InheritableBoolean), InheritableBoolean.Default);
			this.d = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒼᓑᓘᓠᒬᓞᓜᓝᓘᓖᓒᓣᓎᒫᓞᓝᓝᓘᓗ"), typeof(InheritableBoolean), InheritableBoolean.Default);
			this.a = (DropDownAnimation)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒪᓗᓒᓖᓊᓝᓒᓘᓗ"), typeof(DropDownAnimation), DropDownAnimation.Default);
			this.r = (bool)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒪᓕᓕᓘᓠᒭᓎᓕᓎᓝᓎ"), typeof(bool), false);
			this.q = (bool)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒪᓕᓕᓘᓠᒻᓎᓗᓊᓖᓎ"), typeof(bool), false);
			this.i = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒪᓕᓕᓘᓠᒶᓎᓛᓐᓎ"), typeof(InheritableBoolean), InheritableBoolean.Default);
			this.a = (CommandBarType)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒫᓊᓛᒽᓢᓙᓎ"), typeof(CommandBarType), CommandBarType.ToolBar);
			PropertyValue propertyValue = reader[global::a.a("ᒬᓘᓖᓖᓊᓗᓍᓜ")];
			UICommandCollection uicommandCollection = new UICommandCollection(this);
			if (propertyValue != null)
			{
				JanusLayoutReader layoutReader = propertyValue.GetLayoutReader();
				if (layoutReader != null)
				{
					int num = 0;
					int num2 = 0;
					PropertyValue a_ = layoutReader[global::a.a("ᒬᓘᓖᓖᓊᓗᓍ") + num];
					while (a_ != null)
					{
						PropertyValue propertyValue2 = layoutReader[num2];
						num2++;
						if (!(propertyValue2.Name == global::a.a("ᒸᓛᓒᓐᓒᓗᓊᓕᒬᓘᓖᓖᓊᓗᓍᓜ")) && !(propertyValue2.Name == global::a.a("ᒶᓎᓛᓐᓎᓍᒬᓘᓖᓖᓊᓗᓍᓜ")))
						{
							JanusLayoutReader layoutReader2 = propertyValue2.GetLayoutReader();
							string a_2 = (string)JanusLayoutReader.GetPropertyValue(layoutReader2, global::a.a("ᒷᓊᓖᓎ"), typeof(string), global::a.a(""));
							UICommand uicommand = this.a.a(a_2);
							if (uicommand == null)
							{
								uicommand = new UICommand(propertyValue2.Name);
							}
							propertyValue2.DeserializeObject(uicommand);
							if (this.CommandManager != null)
							{
								uicommand.a(a_, this.CommandManager);
							}
							num++;
							a_ = layoutReader[global::a.a("ᒬᓘᓖᓖᓊᓗᓍ") + num];
							uicommandCollection.c(uicommand);
						}
					}
					this.a.g();
					this.a = uicommandCollection;
					this.a.b(propertyValue);
					this.a.a(propertyValue);
				}
				else
				{
					this.a.a(propertyValue);
				}
			}
			else
			{
				this.a.g();
				this.a = uicommandCollection;
			}
			this.a = null;
			PropertyValue propertyValue3 = reader[global::a.a("ᒬᓘᓖᓖᓊᓗᓍᓜᒼᓝᓊᓝᓎᒼᓝᓢᓕᓎᓜ")];
			if (propertyValue3 != null)
			{
				propertyValue3.DeserializeObject(this.CommandsStateStyles);
			}
			if (this.a != null)
			{
				this.a.a = this;
			}
			this.a = (CommandStyle)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒬᓘᓖᓖᓊᓗᓍᓜᒼᓝᓢᓕᓎ"), typeof(CommandStyle), CommandStyle.Default);
			this.g = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒵᓘᓌᓔᒬᓘᓖᓖᓊᓗᓍᒫᓊᓛ"), typeof(InheritableBoolean), InheritableBoolean.Default);
			this.k = true;
			this.d((bool)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒬᓕᓘᓜᓎᓍ"), typeof(bool), false));
			this.FloatingLocation = (Point)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒯᓕᓘᓊᓝᓒᓗᓐᒵᓘᓌᓊᓝᓒᓘᓗ"), typeof(Point), Point.Empty);
			this.FloatingSize = (Size)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒯᓕᓘᓊᓝᓒᓗᓐᒼᓒᓣᓎ"), typeof(Size), Size.Empty);
			base.Bounds = Rectangle.Empty;
			this.DockStyle = (BarsDockStyle)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒭᓘᓌᓔᒼᓝᓢᓕᓎ"), typeof(BarsDockStyle), BarsDockStyle.Top);
			Point location = (Point)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒵᓘᓌᓊᓝᓒᓘᓗ"), typeof(Point), Point.Empty);
			if (!location.IsEmpty)
			{
				this.Location = location;
			}
			this.a = (UIFormatStyle)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), typeof(UIFormatStyle), null);
			if (this.a != null)
			{
				this.a.a = this;
			}
			if (this.CommandManager != null)
			{
				this.ae();
			}
			this.b = (BarsDockStyle)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒭᓘᓌᓔᓎᓍᒭᓘᓌᓔᒼᓝᓢᓕᓎ"), typeof(BarsDockStyle), BarsDockStyle.Top);
			this.c = (int)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒭᓘᓌᓔᓎᓍᒻᓘᓠᒲᓗᓍᓎᓡ"), typeof(int), -1);
			this.d = (Point)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒭᓘᓌᓔᓎᓍᒵᓘᓌᓊᓝᓒᓘᓗ"), typeof(Point), Point.Empty);
			if (this.c != -1 && this.CommandManager != null)
			{
				switch (this.b)
				{
				case BarsDockStyle.Left:
					this.CommandManager.LeftRebar.a(this, this.c);
					break;
				case BarsDockStyle.Top:
					this.CommandManager.TopRebar.a(this, this.c);
					break;
				case BarsDockStyle.Bottom:
					this.CommandManager.BottomRebar.a(this, this.c);
					break;
				case BarsDockStyle.Right:
					this.CommandManager.RightRebar.a(this, this.c);
					break;
				}
			}
			this.Key = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.f = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᓀᓛᓊᓙᓙᓊᓋᓕᓎ"), typeof(InheritableBoolean), InheritableBoolean.Default);
			this.i = (bool)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒯᓞᓕᓕᒻᓘᓠ"), typeof(bool), false);
			this.e = (Point)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒹᓘᓜᓒᓝᓒᓘᓗ"), typeof(Point), Point.Empty);
			this.a = (UIPopupSettings)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒹᓘᓙᓞᓙᒼᓎᓝᓝᓒᓗᓐᓜ"), typeof(UIPopupSettings), null);
			if (this.a != null)
			{
				this.a.a = this;
			}
			this.a = (View)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒹᓘᓙᓞᓙᒿᓒᓎᓠ"), typeof(View), View.Default);
			this.h = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒼᓑᓘᓠᒽᓘᓘᓕᒽᓒᓙᓜ"), typeof(InheritableBoolean), InheritableBoolean.Default);
			this.a = (Guid)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒹᓊᓛᓎᓗᓝᒲᒭ"), typeof(Guid), Guid.Empty);
			if (this.s)
			{
				this.Location = (Point)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒵᓘᓌᓊᓝᓒᓘᓗ"), typeof(Point), Point.Empty);
				this.e = (int)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒻᓘᓠᒲᓗᓍᓎᓡ"), typeof(int), -1);
			}
			this.a = false;
			this.c = (Point)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒶᓎᓛᓐᓎᓍᒵᓘᓌᓊᓝᓒᓘᓗ"), typeof(Point), Point.Empty);
			this.b = (int)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒶᓎᓛᓐᓎᒻᓘᓠᒸᓛᓍᓎᓛ"), typeof(int), -1);
			this.d((bool)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒬᓕᓘᓜᓎᓍ"), typeof(bool), false));
			if (this.CommandManager != null && !this.ap())
			{
				this.c();
			}
		}

		// Token: 0x06000AAC RID: 2732 RVA: 0x0003638C File Offset: 0x0003458C
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.b != InheritableBoolean.Default)
			{
				info.AddValue(global::a.a("ᒪᓕᓕᓘᓠᒬᓞᓜᓝᓘᓖᓒᓣᓎ"), this.b);
			}
			if (this.c != InheritableBoolean.Default)
			{
				info.AddValue(global::a.a("ᒪᓕᓕᓘᓠᒬᓕᓘᓜᓎ"), this.c);
			}
			if (this.a != DropDownAnimation.Default)
			{
				info.AddValue(global::a.a("ᒪᓗᓒᓖᓊᓝᓒᓘᓗ"), this.a);
			}
			if (this.r)
			{
				info.AddValue(global::a.a("ᒪᓕᓕᓘᓠᒭᓎᓕᓎᓝᓎ"), this.r);
			}
			if (this.i != InheritableBoolean.Default)
			{
				info.AddValue(global::a.a("ᒪᓕᓕᓘᓠᒶᓎᓛᓐᓎ"), this.i);
			}
			if (this.q)
			{
				info.AddValue(global::a.a("ᒪᓕᓕᓘᓠᒻᓎᓗᓊᓖᓎ"), this.q);
			}
			if (this.a != CommandBarType.ToolBar)
			{
				info.AddValue(global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒫᓊᓛᒽᓢᓙᓎ"), this.a);
			}
			if (this.a != null && (this.a.Count > 0 || this.a.a != null))
			{
				info.AddValue(global::a.a("ᒬᓘᓖᓖᓊᓗᓍᓜ"), this.a);
			}
			if (this.a != null && this.a.ShouldSerialize())
			{
				info.AddValue(global::a.a("ᒬᓘᓖᓖᓊᓗᓍᓜᒼᓝᓊᓝᓎᒼᓝᓢᓕᓎᓜ"), this.a);
			}
			if (this.a != CommandStyle.Default)
			{
				info.AddValue(global::a.a("ᒬᓘᓖᓖᓊᓗᓍᓜᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.a != BarsDockStyle.Top)
			{
				info.AddValue(global::a.a("ᒭᓘᓌᓔᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.b != BarsDockStyle.Top)
			{
				info.AddValue(global::a.a("ᒭᓘᓌᓔᓎᓍᒭᓘᓌᓔᒼᓝᓢᓕᓎ"), this.b);
			}
			if (this.c != -1)
			{
				info.AddValue(global::a.a("ᒭᓘᓌᓔᓎᓍᒻᓘᓠᒲᓗᓍᓎᓡ"), this.c);
			}
			if (!this.d.IsEmpty)
			{
				info.AddValue(global::a.a("ᒭᓘᓌᓔᓎᓍᒵᓘᓌᓊᓝᓒᓘᓗ"), this.d);
			}
			if (!this.Location.IsEmpty)
			{
				info.AddValue(global::a.a("ᒵᓘᓌᓊᓝᓒᓘᓗ"), this.Location);
			}
			if (!this.b.IsEmpty)
			{
				info.AddValue(global::a.a("ᒯᓕᓘᓊᓝᓒᓗᓐᒵᓘᓌᓊᓝᓒᓘᓗ"), this.b);
			}
			if (!this.a.IsEmpty)
			{
				info.AddValue(global::a.a("ᒯᓕᓘᓊᓝᓒᓗᓐᒼᓒᓣᓎ"), this.a);
			}
			if (this.a != null && !this.a.b())
			{
				info.AddValue(global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.s)
			{
				info.AddValue(global::a.a("ᒲᓜᒶᓎᓛᓐᓎᓍᒬᓘᓖᓖᓊᓗᓍᒫᓊᓛ"), this.s);
			}
			if (this.a.Length > 0)
			{
				info.AddValue(global::a.a("ᒴᓎᓢ"), this.a);
			}
			if (this.g != InheritableBoolean.Default)
			{
				info.AddValue(global::a.a("ᒵᓘᓌᓔᒬᓘᓖᓖᓊᓗᓍᒫᓊᓛ"), this.g);
			}
			if (this.s && this.a != Guid.Empty)
			{
				info.AddValue(global::a.a("ᒹᓊᓛᓎᓗᓝᒲᒭ"), this.a);
			}
			if (!this.aa().IsEmpty)
			{
				info.AddValue(global::a.a("ᒶᓎᓛᓐᓎᓍᒵᓘᓌᓊᓝᓒᓘᓗ"), this.aa());
			}
			if (this.MergeRowOrder != -1)
			{
				info.AddValue(global::a.a("ᒶᓎᓛᓐᓎᒻᓘᓠᒸᓛᓍᓎᓛ"), this.MergeRowOrder);
			}
			if (!this.e.IsEmpty)
			{
				info.AddValue(global::a.a("ᒹᓘᓜᓒᓝᓒᓘᓗ"), this.e);
			}
			if (this.a != null && this.a.ShouldSerialize())
			{
				info.AddValue(global::a.a("ᒹᓘᓙᓞᓙᒼᓎᓝᓝᓒᓗᓐᓜ"), this.a);
			}
			if (this.a != View.Default)
			{
				info.AddValue(global::a.a("ᒹᓘᓙᓞᓙᒿᓒᓎᓠ"), this.a);
			}
			if (this.RowIndex != -1)
			{
				info.AddValue(global::a.a("ᒻᓘᓠᒲᓗᓍᓎᓡ"), this.RowIndex);
			}
			if (this.d != InheritableBoolean.Default)
			{
				info.AddValue(global::a.a("ᒼᓑᓘᓠᒬᓞᓜᓝᓘᓖᓒᓣᓎᒫᓞᓝᓝᓘᓗ"), this.d);
			}
			if (this.h != InheritableBoolean.Default)
			{
				info.AddValue(global::a.a("ᒼᓑᓘᓠᒽᓘᓘᓕᒽᓒᓙᓜ"), this.h);
			}
			if (this.a != VisualStyle.Default)
			{
				info.AddValue(global::a.a("ᒿᓒᓜᓞᓊᓕᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.a != TextAlign.Default)
			{
				info.AddValue(global::a.a("ᒽᓎᓡᓝᒪᓕᓒᓐᓗ"), this.a);
			}
			if (this.a != InheritableBoolean.Default)
			{
				info.AddValue(global::a.a("ᒾᓜᓎᒽᓑᓎᓖᓎᓜ"), this.a);
			}
			if (this.b != View.Default)
			{
				info.AddValue(global::a.a("ᒿᓒᓎᓠ"), this.b);
			}
			if (this.l)
			{
				info.AddValue(global::a.a("ᒬᓕᓘᓜᓎᓍ"), this.N());
			}
			if (this.i)
			{
				info.AddValue(global::a.a("ᒯᓞᓕᓕᒻᓘᓠ"), this.i);
			}
			if (this.f != InheritableBoolean.Default)
			{
				info.AddValue(global::a.a("ᓀᓛᓊᓙᓙᓊᓋᓕᓎ"), this.f);
			}
		}

		// Token: 0x06000AAD RID: 2733 RVA: 0x00036912 File Offset: 0x00034B12
		internal bool a()
		{
			return (this.a != null && this.a.f()) || this.f;
		}

		// Token: 0x06000AAE RID: 2734 RVA: 0x00036931 File Offset: 0x00034B31
		void ISupportInitialize.BeginInit()
		{
			this.f = true;
		}

		// Token: 0x06000AAF RID: 2735 RVA: 0x0003693C File Offset: 0x00034B3C
		void ISupportInitialize.EndInit()
		{
			try
			{
				if (this.f && (this.a == null || !this.a.f()))
				{
					this.f = false;
					if (this.CommandManager != null)
					{
						this.d();
					}
				}
				this.X();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		// Token: 0x06000AB0 RID: 2736 RVA: 0x00036998 File Offset: 0x00034B98
		internal void b()
		{
			this.f = false;
			this.c();
			this.k = true;
			this.DockStyle = this.a;
			this.X();
		}

		// Token: 0x06000AB1 RID: 2737 RVA: 0x000369C0 File Offset: 0x00034BC0
		void IFormatStyleOwner.PropertyChange()
		{
			this.X();
		}

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x06000AB2 RID: 2738 RVA: 0x000369C8 File Offset: 0x00034BC8
		Control IFormatStyleOwner.Owner
		{
			get
			{
				return this;
			}
		}

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x06000AB3 RID: 2739 RVA: 0x000369CB File Offset: 0x00034BCB
		Form JNSY.FindForm
		{
			get
			{
				return JNSBD.a(this);
			}
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x06000AB4 RID: 2740 RVA: 0x000369D3 File Offset: 0x00034BD3
		// (set) Token: 0x06000AB5 RID: 2741 RVA: 0x000369DB File Offset: 0x00034BDB
		Point JNSY.MousePoint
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

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x06000AB6 RID: 2742 RVA: 0x000369E4 File Offset: 0x00034BE4
		// (set) Token: 0x06000AB7 RID: 2743 RVA: 0x000369FC File Offset: 0x00034BFC
		UICommand JNSY.SelectedCommand
		{
			get
			{
				if (this.T() != null)
				{
					return this.T().a;
				}
				return null;
			}
			set
			{
				JNSE jnse = this.a.a(value);
				if (jnse != null)
				{
					this.c(jnse);
					return;
				}
				if (value != null && this.e != null && value == this.e.a)
				{
					this.c(this.e);
					return;
				}
				this.c(null);
			}
		}

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x06000AB8 RID: 2744 RVA: 0x00036A4E File Offset: 0x00034C4E
		bool JNSY.CanUseThemes
		{
			get
			{
				return this.t();
			}
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x06000AB9 RID: 2745 RVA: 0x00036A56 File Offset: 0x00034C56
		UICommandCollection JNSY.Commands
		{
			get
			{
				return this.Commands;
			}
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06000ABA RID: 2746 RVA: 0x00036A5E File Offset: 0x00034C5E
		// (set) Token: 0x06000ABB RID: 2747 RVA: 0x00036A66 File Offset: 0x00034C66
		JNSCZ JNSY.ChildMenu
		{
			get
			{
				return this.P();
			}
			set
			{
				this.a(value);
			}
		}

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x06000ABC RID: 2748 RVA: 0x00036A6F File Offset: 0x00034C6F
		bool JNSY.ShowToolTips
		{
			get
			{
				return this.CommandManager != null && this.CommandManager.ShowToolTipOnMenus;
			}
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x06000ABD RID: 2749 RVA: 0x00036A86 File Offset: 0x00034C86
		// (set) Token: 0x06000ABE RID: 2750 RVA: 0x00036A8E File Offset: 0x00034C8E
		bool JNSY.ShowInfrequentItems
		{
			get
			{
				return this.R();
			}
			set
			{
				this.e(value);
			}
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x06000ABF RID: 2751 RVA: 0x00036A97 File Offset: 0x00034C97
		UICommandManager JNSY.CommandManagerOwner
		{
			get
			{
				return this.CommandManager;
			}
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x06000AC0 RID: 2752 RVA: 0x00036A9F File Offset: 0x00034C9F
		DropDownAnimation JNSY.RealAnimation
		{
			get
			{
				return this.H();
			}
		}

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x06000AC1 RID: 2753 RVA: 0x00036AA7 File Offset: 0x00034CA7
		Font JNSY.Font
		{
			get
			{
				return this.Font;
			}
		}

		// Token: 0x06000AC2 RID: 2754 RVA: 0x00036AB0 File Offset: 0x00034CB0
		ImageList JNSY.ImageList(UICommand cmd)
		{
			ImageList imageList = this.a(this.B(), cmd);
			if (imageList == null && this.B() == View.LargeIcons)
			{
				return this.a(View.SmallIcons, cmd);
			}
			return imageList;
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x06000AC3 RID: 2755 RVA: 0x00036AE1 File Offset: 0x00034CE1
		Size JNSY.SmallImageSize
		{
			get
			{
				if (this.CommandManager != null)
				{
					return this.CommandManager.SmallImageSize;
				}
				return Size.Empty;
			}
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x06000AC4 RID: 2756 RVA: 0x00036AFC File Offset: 0x00034CFC
		Size JNSY.LargeImageSize
		{
			get
			{
				if (this.CommandManager != null && !this.CommandManager.LargeImageSize.IsEmpty)
				{
					return this.CommandManager.LargeImageSize;
				}
				return new Size(24, 24);
			}
		}

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x06000AC5 RID: 2757 RVA: 0x00036B3B File Offset: 0x00034D3B
		bool JNSY.UseSmallImages
		{
			get
			{
				return this.B() != View.LargeIcons || this.a(View.LargeIcons, null) == null;
			}
		}

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x06000AC6 RID: 2758 RVA: 0x00036B53 File Offset: 0x00034D53
		VisualStyle JNSY.RealStyle
		{
			get
			{
				return this.D();
			}
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x06000AC7 RID: 2759 RVA: 0x00036B5B File Offset: 0x00034D5B
		Office2007ColorScheme JNSY.Office2007ColorScheme
		{
			get
			{
				return this.E();
			}
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x06000AC8 RID: 2760 RVA: 0x00036B63 File Offset: 0x00034D63
		Color JNSY.Office2007CustomColor
		{
			get
			{
				return this.F();
			}
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x06000AC9 RID: 2761 RVA: 0x00036B6B File Offset: 0x00034D6B
		Control JNSAO.Control
		{
			get
			{
				return this;
			}
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x06000ACA RID: 2762 RVA: 0x00036B6E File Offset: 0x00034D6E
		JNSCE JNSAO.LayoutItems
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x06000ACB RID: 2763 RVA: 0x00036B76 File Offset: 0x00034D76
		// (set) Token: 0x06000ACC RID: 2764 RVA: 0x00036B7E File Offset: 0x00034D7E
		UICommand JNSAO.SelectedCommand
		{
			get
			{
				return this.aT();
			}
			set
			{
				this.h(value);
			}
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x06000ACD RID: 2765 RVA: 0x00036B87 File Offset: 0x00034D87
		UICommandCollection JNSAO.Commands
		{
			get
			{
				return this.Commands;
			}
		}

		// Token: 0x06000ACE RID: 2766 RVA: 0x00036B8F File Offset: 0x00034D8F
		ImageList JNSA.GetImageList(bool smallIcons, UICommand cmd)
		{
			if (smallIcons)
			{
				return this.a(View.SmallIcons, cmd);
			}
			return this.a(View.LargeIcons, cmd);
		}

		// Token: 0x06000ACF RID: 2767 RVA: 0x00036BA5 File Offset: 0x00034DA5
		void JNSA.OnInvalidateCommand()
		{
			if (!this.a() && this.CommandManager != null && !this.CommandManager.g && !this.CommandManager.h)
			{
				this.f(true);
				base.Invalidate();
				return;
			}
			this.X();
		}

		// Token: 0x06000AD0 RID: 2768 RVA: 0x00036BE5 File Offset: 0x00034DE5
		UICommandManager JNSA.GetCommandManager()
		{
			return this.CommandManager;
		}

		// Token: 0x06000AD1 RID: 2769 RVA: 0x00036BF0 File Offset: 0x00034DF0
		void JNSA.OnCommandAdded(JNSCI e)
		{
			if (e.a() != null && e.a().CommandType == CommandType.ComboBoxCommand)
			{
				e.a().GetUIComboBox().BindingContext = this.BindingContext;
			}
			if (!this.a() && this.CommandManager != null && !this.CommandManager.g && !this.CommandManager.h)
			{
				this.f(true);
				return;
			}
			this.X();
		}

		// Token: 0x06000AD2 RID: 2770 RVA: 0x00036C64 File Offset: 0x00034E64
		void JNSA.OnCommandRemoved(JNSCI e)
		{
			if (e.a().S() != null)
			{
				this.e(e.a());
			}
			if (!this.a() && this.CommandManager != null && !this.CommandManager.g && !this.CommandManager.h)
			{
				this.f(true);
				return;
			}
			this.X();
		}

		// Token: 0x06000AD3 RID: 2771 RVA: 0x00036CC2 File Offset: 0x00034EC2
		void JNSA.OnCommandHover(CommandEventArgs e)
		{
			if (this.P() == null && !this.a.Contains(e.Command))
			{
				return;
			}
			if (!e.Command.l())
			{
				this.OnCommandMouseHover(e);
			}
		}

		// Token: 0x06000AD4 RID: 2772 RVA: 0x00036CF4 File Offset: 0x00034EF4
		void JNSA.OnCommandMouseLeave(CommandEventArgs e)
		{
			if (this.P() == null && !this.a.Contains(e.Command))
			{
				return;
			}
			if (!e.Command.l())
			{
				this.OnCommandMouseLeave(e);
			}
		}

		// Token: 0x06000AD5 RID: 2773 RVA: 0x00036D26 File Offset: 0x00034F26
		void JNSA.OnCommandControlValueChanged(CommandEventArgs e)
		{
			if (this.P() == null && !this.a.Contains(e.Command))
			{
				return;
			}
			if (!e.Command.l())
			{
				this.OnCommandControlValueChanged(e);
			}
			base.Invalidate();
		}

		// Token: 0x06000AD6 RID: 2774 RVA: 0x00036D60 File Offset: 0x00034F60
		void JNSA.OnCommandClicked(CommandEventArgs e)
		{
			if (!this.v && this.P() == null && !this.a.Contains(e.Command) && !e.Command.h)
			{
				return;
			}
			this.v = false;
			if (!e.Command.IsParent)
			{
				this.a(CommandCloseReason.CommandClicked);
				this.c = false;
				if (e.Command.Control != null && e.Command.R())
				{
					if (!e.Command.l())
					{
						this.OnCommandClick(e);
					}
					return;
				}
				this.m = false;
			}
			if (!e.Command.l())
			{
				this.OnCommandClick(e);
			}
		}

		// Token: 0x06000AD7 RID: 2775 RVA: 0x00036E0B File Offset: 0x0003500B
		void JNSA.OnCommandPopUp(CommandEventArgs e)
		{
			if (!this.Commands.Contains(e.Command) && this.P() == null)
			{
				return;
			}
			if (!e.Command.l())
			{
				this.OnCommandPopup(e);
			}
		}

		// Token: 0x06000AD8 RID: 2776 RVA: 0x00036E3D File Offset: 0x0003503D
		void JNSA.OnCommandCloseUp(CommandEventArgs e)
		{
			if (!this.Commands.Contains(e.Command) && this.P() == null)
			{
				return;
			}
			if (!e.Command.l())
			{
				this.OnCommandCloseUp(e);
			}
		}

		// Token: 0x06000AD9 RID: 2777 RVA: 0x00036E6F File Offset: 0x0003506F
		void JNSA.OnCommandClosing(CommandClosingEventArgs e)
		{
			if (!this.Commands.Contains(e.Command) && this.P() == null)
			{
				return;
			}
			if (!e.Command.l())
			{
				this.OnCommandClosing(e);
			}
		}

		// Token: 0x06000ADA RID: 2778 RVA: 0x00036EA1 File Offset: 0x000350A1
		void JNSA.OnCommandExpanded(CommandEventArgs e)
		{
			if (base.Visible && this.a != null)
			{
				this.f(e.Command);
			}
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x06000ADB RID: 2779 RVA: 0x00036EBF File Offset: 0x000350BF
		bool JNSA.IsInitializing
		{
			get
			{
				return this.a();
			}
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x06000ADC RID: 2780 RVA: 0x00036EC7 File Offset: 0x000350C7
		ISite JNSA.OwnerSite
		{
			get
			{
				if (this.Site != null)
				{
					return this.Site;
				}
				if (this.a != null)
				{
					return this.a.Site;
				}
				return this.Site;
			}
		}

		// Token: 0x06000ADD RID: 2781 RVA: 0x00036EF2 File Offset: 0x000350F2
		void JNSA.OnCommandCollapsed(CommandEventArgs e)
		{
			if (this.P() != null)
			{
				this.P().c(e.Command);
			}
		}

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x06000ADE RID: 2782 RVA: 0x00036F0D File Offset: 0x0003510D
		// (set) Token: 0x06000ADF RID: 2783 RVA: 0x00036F15 File Offset: 0x00035115
		string ISupportVisualStyles.ColorScheme
		{
			get
			{
				return this.y();
			}
			set
			{
				this.a(value);
			}
		}

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x06000AE0 RID: 2784 RVA: 0x00036F1E File Offset: 0x0003511E
		// (set) Token: 0x06000AE1 RID: 2785 RVA: 0x00036F26 File Offset: 0x00035126
		VisualStyleManager ISupportVisualStyles.VisualStyleManager
		{
			get
			{
				return this.x();
			}
			set
			{
				this.a(value);
			}
		}

		// Token: 0x06000AE2 RID: 2786 RVA: 0x00036F30 File Offset: 0x00035130
		internal void c()
		{
			if (this.f || this.a == null)
			{
				return;
			}
			this.d();
			foreach (object obj in this.a)
			{
				UICommand uicommand = (UICommand)obj;
				if (uicommand.BaseCommand == null)
				{
					throw new InvalidOperationException(global::a.a("ᒽᓑᓎᒉᓌᓘᓖᓖᓊᓗᓍᓜᒉᓒᓗᒉᓝᓑᓎᒉᒬᓘᓖᓖᓊᓗᓍᒬᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓖᓞᓜᓝᒉᓑᓊᓟᓎᒉᓊᒉᒫᓊᓜᓎᒬᓘᓖᓖᓊᓗᓍᒉᓕᓘᓌᓊᓝᓎᓍᒉᓒᓗᒉᓝᓑᓎᒉᒾᒲᒬᓘᓖᓖᓊᓗᓍᒶᓊᓗᓊᓐᓎᓛ"));
				}
			}
		}

		// Token: 0x06000AE3 RID: 2787 RVA: 0x00036FB4 File Offset: 0x000351B4
		private void d()
		{
			for (int i = 0; i < this.a.Count; i++)
			{
				UICommand uicommand = this.a[i];
				if (uicommand.BaseCommand != null)
				{
					if (uicommand.BaseCommand.CommandManager == null && this.CommandManager != null)
					{
						this.CommandManager.Commands.Add(uicommand.BaseCommand);
					}
				}
				else if (uicommand.CommandType == CommandType.Separator)
				{
					if (this.CommandManager != null)
					{
						uicommand.a(this.CommandManager.w());
					}
				}
				else if (uicommand.Key.Length > 0 && this.CommandManager != null)
				{
					UICommand uicommand2 = this.CommandManager.Commands.b(uicommand.Key);
					if (uicommand2 != null)
					{
						uicommand.a(uicommand2);
					}
				}
			}
		}

		// Token: 0x06000AE4 RID: 2788 RVA: 0x0003707C File Offset: 0x0003527C
		internal bool e()
		{
			if (base.Container == null)
			{
				return true;
			}
			IInheritanceService inheritanceService = (IInheritanceService)this.GetService(typeof(IInheritanceService));
			return inheritanceService != null && inheritanceService.GetInheritanceAttribute(this) != InheritanceAttribute.InheritedReadOnly;
		}

		// Token: 0x06000AE5 RID: 2789 RVA: 0x000370C0 File Offset: 0x000352C0
		internal bool f()
		{
			if (base.Container == null)
			{
				return true;
			}
			IInheritanceService inheritanceService = (IInheritanceService)this.GetService(typeof(IInheritanceService));
			return inheritanceService != null && inheritanceService.GetInheritanceAttribute(this) == InheritanceAttribute.NotInherited;
		}

		// Token: 0x06000AE6 RID: 2790 RVA: 0x00037104 File Offset: 0x00035304
		internal void a(UICommandBar A_1, UICommandManager A_2)
		{
			this.a = true;
			this.s = A_1.s;
			this.a = A_1.VisualStyle;
			this.a = A_1.a;
			this.a = A_1.UseThemes;
			this.b = A_1.b;
			this.b = A_1.b;
			this.d = A_1.d;
			this.a = A_1.a;
			this.r = A_1.r;
			this.q = A_1.q;
			this.i = A_1.i;
			this.a = A_1.a;
			this.a(A_1.a);
			if (this.a != A_1.a)
			{
				this.au();
				for (int i = 0; i < this.a.Count; i++)
				{
					UICommand uicommand = this.a[i];
					UICommand uicommand2 = A_1.Commands.b(uicommand.Key);
					if (uicommand2 != null)
					{
						if (!uicommand2.ag())
						{
							UICommand uicommand3 = A_2.Commands.b(uicommand.Key);
							if (uicommand3 != null)
							{
								uicommand2.a(uicommand3);
							}
							else
							{
								uicommand2.a(uicommand.BaseCommand);
							}
							this.a.a(uicommand, uicommand2);
						}
						else
						{
							uicommand.a(this.CommandManager.Id, true);
						}
					}
					else if (uicommand.ag())
					{
						uicommand.a(this.CommandManager.Id, true);
					}
				}
				this.a.j();
				this.a.a = A_1.a.a;
				if (this.a.a != null)
				{
					this.a.a(null, A_2);
				}
				else
				{
					this.a.b();
				}
			}
			this.a = A_1.a;
			if (this.a != null)
			{
				this.a.a = this;
			}
			this.a = A_1.a;
			this.g = A_1.g;
			this.l = A_1.N();
			this.b = A_1.b;
			this.a = A_1.a;
			this.a = A_1.a;
			if (this.a != null)
			{
				this.a.a = this;
			}
			this.k = true;
			this.e = -1;
			this.DockStyle = A_1.a;
			this.e = A_1.e;
			this.a(A_1.aa());
			if (this.Location != A_1.aa())
			{
				this.Location = A_1.aa();
			}
			this.RowIndex = A_1.MergeRowOrder;
			if (this.CommandManager != null)
			{
				this.ae();
			}
			this.b = A_1.b;
			this.c = A_1.c;
			this.d = A_1.d;
			if (this.c != -1 && this.CommandManager != null)
			{
				switch (this.b)
				{
				case BarsDockStyle.Left:
					this.CommandManager.LeftRebar.a(this, this.c);
					break;
				case BarsDockStyle.Top:
					this.CommandManager.TopRebar.a(this, this.c);
					break;
				case BarsDockStyle.Bottom:
					this.CommandManager.BottomRebar.a(this, this.c);
					break;
				case BarsDockStyle.Right:
					this.CommandManager.RightRebar.a(this, this.c);
					break;
				}
			}
			this.e = A_1.e;
			this.a = A_1.a;
			if (this.a != null)
			{
				this.a.a = this;
			}
			this.a = A_1.a;
			this.h = A_1.h;
			this.f = A_1.f;
			this.i = A_1.i;
			this.a = false;
			base.Visible = A_1.Visible;
			this.X();
		}

		// Token: 0x06000AE7 RID: 2791 RVA: 0x000374DA File Offset: 0x000356DA
		internal int g()
		{
			return this.a;
		}

		// Token: 0x06000AE8 RID: 2792 RVA: 0x000374E4 File Offset: 0x000356E4
		protected override void Dispose(bool disposing)
		{
			if (this.CommandManager != null && this.CommandManager.CommandBars.Contains(this))
			{
				this.CommandManager.CommandBars.Remove(this);
			}
			this.U();
			this.a.f();
			for (int i = 0; i < this.a.Count; i++)
			{
				UICommand uicommand = this.a[i];
				uicommand.T();
			}
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			this.Controls.Clear();
			base.Events.Dispose();
			this.a(null);
			base.Dispose(disposing);
		}

		// Token: 0x06000AE9 RID: 2793 RVA: 0x00037591 File Offset: 0x00035791
		private void h()
		{
			this.a = new JNSCE(this);
			this.a = new UICommandCollection(this);
			this.g(26);
			this.Size = new Size(this.ak(), this.am());
		}

		// Token: 0x06000AEA RID: 2794 RVA: 0x000375CA File Offset: 0x000357CA
		private void i()
		{
		}

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x06000AEB RID: 2795 RVA: 0x000375CC File Offset: 0x000357CC
		// (set) Token: 0x06000AEC RID: 2796 RVA: 0x000375D4 File Offset: 0x000357D4
		[Browsable(false)]
		public UICommandManager CommandManager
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
						throw new InvalidOperationException();
					}
					this.a = value;
					this.a.CommandBars.Add(this);
				}
			}
		}

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x06000AED RID: 2797 RVA: 0x00037605 File Offset: 0x00035805
		// (set) Token: 0x06000AEE RID: 2798 RVA: 0x0003760D File Offset: 0x0003580D
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new AnchorStyles Anchor
		{
			get
			{
				return base.Anchor;
			}
			set
			{
				base.Anchor = value;
			}
		}

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x06000AEF RID: 2799 RVA: 0x00037616 File Offset: 0x00035816
		// (set) Token: 0x06000AF0 RID: 2800 RVA: 0x00037620 File Offset: 0x00035820
		[Description("Specifies the default appearance and behavior of this control")]
		[Localizable(false)]
		[DefaultValue(CommandBarType.ToolBar)]
		public CommandBarType CommandBarType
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
					if (this.u() && this.L() != null && this.L().a().Count > 1)
					{
						this.o = true;
						this.RowIndex = this.RowIndex;
					}
					this.aG();
					this.X();
				}
			}
		}

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x06000AF1 RID: 2801 RVA: 0x0003767F File Offset: 0x0003587F
		// (set) Token: 0x06000AF2 RID: 2802 RVA: 0x00037687 File Offset: 0x00035887
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new DockStyle Dock
		{
			get
			{
				return base.Dock;
			}
			set
			{
				base.Dock = value;
			}
		}

		// Token: 0x06000AF3 RID: 2803 RVA: 0x00037690 File Offset: 0x00035890
		internal bool j()
		{
			return this.g;
		}

		// Token: 0x06000AF4 RID: 2804 RVA: 0x00037698 File Offset: 0x00035898
		internal void a(bool A_1)
		{
			if (this.g != A_1)
			{
				this.g = A_1;
				if (this.L() != null)
				{
					this.L().c = this.g;
				}
			}
		}

		// Token: 0x06000AF5 RID: 2805 RVA: 0x000376C3 File Offset: 0x000358C3
		internal bool k()
		{
			return this.CommandManager != null && this.CommandManager.UseCompatibleTextRendering;
		}

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x06000AF6 RID: 2806 RVA: 0x000376DA File Offset: 0x000358DA
		// (set) Token: 0x06000AF7 RID: 2807 RVA: 0x000376FB File Offset: 0x000358FB
		[Description("Specifies whether the control will be drawn using Windows XP Visual Styles.")]
		public InheritableBoolean UseThemes
		{
			get
			{
				if (this.z() == null)
				{
					return this.a;
				}
				if (this.z().UseThemes)
				{
					return InheritableBoolean.True;
				}
				return InheritableBoolean.False;
			}
			set
			{
				if (!Enum.IsDefined(typeof(InheritableBoolean), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					this.X();
				}
			}
		}

		// Token: 0x06000AF8 RID: 2808 RVA: 0x00037730 File Offset: 0x00035930
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeUseThemes()
		{
			return this.a != InheritableBoolean.Default;
		}

		// Token: 0x06000AF9 RID: 2809 RVA: 0x0003773E File Offset: 0x0003593E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetUseThemes()
		{
			this.UseThemes = InheritableBoolean.Default;
		}

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x06000AFA RID: 2810 RVA: 0x00037747 File Offset: 0x00035947
		// (set) Token: 0x06000AFB RID: 2811 RVA: 0x0003774F File Offset: 0x0003594F
		[Browsable(false)]
		[DefaultValue(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new bool TabStop
		{
			get
			{
				return base.TabStop;
			}
			set
			{
				base.TabStop = value;
			}
		}

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x06000AFC RID: 2812 RVA: 0x00037758 File Offset: 0x00035958
		// (set) Token: 0x06000AFD RID: 2813 RVA: 0x00037760 File Offset: 0x00035960
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new int TabIndex
		{
			get
			{
				return base.TabIndex;
			}
			set
			{
				base.TabIndex = value;
			}
		}

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x06000AFE RID: 2814 RVA: 0x00037769 File Offset: 0x00035969
		// (set) Token: 0x06000AFF RID: 2815 RVA: 0x00037771 File Offset: 0x00035971
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new Color BackColor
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

		// Token: 0x06000B00 RID: 2816 RVA: 0x0003777A File Offset: 0x0003597A
		internal Color l()
		{
			if (this.ForeColor == SystemColors.ControlText && this.z() != null)
			{
				return this.z().ControlTextColor;
			}
			return base.ForeColor;
		}

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x06000B01 RID: 2817 RVA: 0x000377A8 File Offset: 0x000359A8
		// (set) Token: 0x06000B02 RID: 2818 RVA: 0x000377B0 File Offset: 0x000359B0
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new Image BackgroundImage
		{
			get
			{
				return base.BackgroundImage;
			}
			set
			{
				base.BackgroundImage = value;
			}
		}

		// Token: 0x06000B03 RID: 2819 RVA: 0x000377B9 File Offset: 0x000359B9
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBackColor()
		{
			return !(this.BackColor == Color.Transparent);
		}

		// Token: 0x06000B04 RID: 2820 RVA: 0x000377CE File Offset: 0x000359CE
		public new void ResetBackColor()
		{
			this.BackColor = Color.Transparent;
		}

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x06000B05 RID: 2821 RVA: 0x000377DB File Offset: 0x000359DB
		// (set) Token: 0x06000B06 RID: 2822 RVA: 0x000377E3 File Offset: 0x000359E3
		[Localizable(false)]
		[DefaultValue(InheritableBoolean.Default)]
		[Description("Specifies whether the user can customize the CommandBar.")]
		public InheritableBoolean AllowCustomize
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
					this.X();
				}
			}
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x06000B07 RID: 2823 RVA: 0x000377FB File Offset: 0x000359FB
		// (set) Token: 0x06000B08 RID: 2824 RVA: 0x00037803 File Offset: 0x00035A03
		[Localizable(false)]
		[Description("Specifies whether the user can close the CommandBar.")]
		[DefaultValue(InheritableBoolean.Default)]
		public InheritableBoolean AllowClose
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
					this.X();
				}
			}
		}

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x06000B09 RID: 2825 RVA: 0x0003781B File Offset: 0x00035A1B
		// (set) Token: 0x06000B0A RID: 2826 RVA: 0x00037823 File Offset: 0x00035A23
		[DefaultValue(InheritableBoolean.Default)]
		[Description("Inidcates whether the customize button will be shown.")]
		[Localizable(false)]
		public InheritableBoolean ShowCustomizeButton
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
					this.X();
				}
			}
		}

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x06000B0B RID: 2827 RVA: 0x0003783B File Offset: 0x00035A3B
		// (set) Token: 0x06000B0C RID: 2828 RVA: 0x00037843 File Offset: 0x00035A43
		[DefaultValue(InheritableBoolean.Default)]
		[Localizable(false)]
		[Description("Inidcates whether the 'Add or Remove Buttons' command will be displayed.")]
		public InheritableBoolean ShowAddRemoveButton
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
				}
			}
		}

		// Token: 0x06000B0D RID: 2829 RVA: 0x00037855 File Offset: 0x00035A55
		internal bool m()
		{
			if (this.e == InheritableBoolean.Default)
			{
				if (this.CommandManager.ShowAddRemoveButton == InheritableBoolean.Default)
				{
					return true;
				}
				if (this.CommandManager.ShowAddRemoveButton == InheritableBoolean.False)
				{
					return false;
				}
			}
			else if (this.e == InheritableBoolean.False)
			{
				return false;
			}
			return true;
		}

		// Token: 0x06000B0E RID: 2830 RVA: 0x0003788A File Offset: 0x00035A8A
		internal bool n()
		{
			if (this.d == InheritableBoolean.Default)
			{
				if (this.CommandManager.ShowCustomizeButton == InheritableBoolean.Default)
				{
					if (this.a == CommandBarType.ToolBar)
					{
						return true;
					}
				}
				else if (this.CommandManager.ShowCustomizeButton == InheritableBoolean.True)
				{
					return true;
				}
			}
			else if (this.d == InheritableBoolean.True)
			{
				return true;
			}
			return false;
		}

		// Token: 0x06000B0F RID: 2831 RVA: 0x000378C7 File Offset: 0x00035AC7
		internal bool o()
		{
			if (this.b == InheritableBoolean.Default)
			{
				if (this.CommandManager.AllowCustomize == InheritableBoolean.Default)
				{
					return true;
				}
				if (this.CommandManager.AllowCustomize == InheritableBoolean.True)
				{
					return true;
				}
			}
			else if (this.b == InheritableBoolean.True)
			{
				return true;
			}
			return false;
		}

		// Token: 0x06000B10 RID: 2832 RVA: 0x000378FC File Offset: 0x00035AFC
		internal bool p()
		{
			if (this.c == InheritableBoolean.Default)
			{
				if (this.CommandManager.AllowClose == InheritableBoolean.Default)
				{
					return true;
				}
				if (this.CommandManager.AllowClose == InheritableBoolean.True)
				{
					return true;
				}
			}
			else if (this.c == InheritableBoolean.True)
			{
				return true;
			}
			return false;
		}

		// Token: 0x06000B11 RID: 2833 RVA: 0x00037931 File Offset: 0x00035B31
		internal UICommand q()
		{
			if (this.a == null)
			{
				this.a = new UICommand();
			}
			if (this.CommandManager != null)
			{
				this.a.ToolTipText = this.CommandManager.BuiltInTexts[CommandsBuiltInText.CustomizeButtonToolTip];
			}
			return this.a;
		}

		// Token: 0x06000B12 RID: 2834 RVA: 0x00037970 File Offset: 0x00035B70
		private void a(JNSE A_1)
		{
			this.a = new UICommand();
			if (this.CommandManager != null)
			{
				this.a.ToolTipText = this.CommandManager.BuiltInTexts[CommandsBuiltInText.CustomizeButtonToolTip];
			}
			UICommand uicommand = new UICommand(global::a.a("ᒪᓍᓍᓘᓛᒻᓎᓖᓘᓟᓎ"), global::a.a("ᒏᒪᓍᓍᒉᓘᓛᒉᒻᓎᓖᓘᓟᓎᒉᒫᓞᓝᓝᓘᓗᓜ"));
			if (!this.m())
			{
				uicommand.IsVisible = false;
			}
			uicommand.Text = this.CommandManager.BuiltInTexts[CommandsBuiltInText.AddRemoveButtons];
			this.a.Commands.Add(uicommand);
			if (this.L() != null)
			{
				using (IEnumerator enumerator = this.L().a().GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						UICommandBar uicommandBar = (UICommandBar)obj;
						UICommand uicommand2 = new UICommand(uicommandBar.Key, uicommandBar.Text);
						uicommand2.a(true);
						this.a(uicommand2, uicommandBar);
						if (!uicommandBar.o())
						{
							uicommand2.Enabled = InheritableBoolean.False;
						}
						uicommand.Commands.Add(uicommand2);
					}
					goto IL_133;
				}
			}
			UICommand uicommand3 = new UICommand(this.Key, this.Text);
			uicommand3.a(true);
			this.a(uicommand3, this);
			uicommand.Commands.Add(uicommand3);
			IL_133:
			UICommand uicommand4 = new UICommand(global::a.a("ᒬᓞᓜᓝᓘᓖᓒᓣᓎ"), global::a.a("ᒏᒬᓞᓜᓝᓘᓖᓒᓣᓎᒗᒗᒗ"));
			uicommand4.a(global::a.a("ᒬᓞᓜᓝᓘᓖᓒᓣᓎ"));
			uicommand4.Text = this.CommandManager.BuiltInTexts[CommandsBuiltInText.Customize];
			UICommand uicommand5 = new UICommand(uicommand4);
			uicommand5.Click += this.a;
			uicommand.Commands.Add(uicommand5);
			if (!this.o() || this.CommandManager.AllowCustomize == InheritableBoolean.False)
			{
				uicommand4.Visible = InheritableBoolean.False;
			}
			A_1.a = uicommand4;
		}

		// Token: 0x06000B13 RID: 2835 RVA: 0x00037B54 File Offset: 0x00035D54
		private void a(UICommand A_1, UICommandBar A_2)
		{
			foreach (object obj in A_2.Commands)
			{
				UICommand uicommand = (UICommand)obj;
				if (!uicommand.m() && !uicommand.ag())
				{
					UICommand uicommand2 = new UICommand();
					uicommand2.Image = uicommand.Image;
					uicommand2.HotImageIndex = uicommand.HotImageIndex;
					uicommand2.HotImageKey = uicommand.HotImageKey;
					uicommand2.ImageIndex = uicommand.ImageIndex;
					uicommand2.ImageKey = uicommand.ImageKey;
					uicommand2.SelectedImageIndex = uicommand.SelectedImageIndex;
					uicommand2.SelectedImageKey = uicommand.SelectedImageKey;
					uicommand2.LargeHotImageIndex = uicommand.LargeHotImageIndex;
					uicommand2.LargeHotImageKey = uicommand.LargeHotImageKey;
					uicommand2.LargeImageIndex = uicommand.LargeImageIndex;
					uicommand2.LargeImageKey = uicommand.LargeImageKey;
					uicommand2.LargeSelectedImageIndex = uicommand.LargeSelectedImageIndex;
					uicommand2.LargeSelectedImageKey = uicommand.LargeSelectedImageKey;
					uicommand2.Icon = uicommand.Icon;
					uicommand2.Text = uicommand.Text;
					uicommand2.Shortcut = uicommand.Shortcut;
					uicommand2.IsChecked = uicommand.ah();
					uicommand2.a(global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒫᓊᓛᒲᓝᓎᓖ"));
					uicommand2.Tag = uicommand;
					uicommand2.a(uicommand.a, uicommand.l());
					uicommand2.Click += this.a;
					A_1.Commands.Add(uicommand2);
				}
			}
		}

		// Token: 0x06000B14 RID: 2836 RVA: 0x00037CE8 File Offset: 0x00035EE8
		private void a(object A_1, CommandEventArgs A_2)
		{
			if (A_2.Command.ab() == global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒫᓊᓛᒲᓝᓎᓖ"))
			{
				UICommand uicommand = (UICommand)A_2.Command.Tag;
				uicommand.f(!uicommand.ah());
				A_2.Command.IsChecked = !A_2.Command.IsChecked;
				return;
			}
			if (A_2.Command.ab() == global::a.a("ᒻᓎᓜᓎᓝ"))
			{
				this.a(null);
				return;
			}
			if (A_2.Command.ab() == global::a.a("ᒬᓞᓜᓝᓘᓖᓒᓣᓎ"))
			{
				this.a(null);
				this.CommandManager.ShowCustomizeDialog();
				return;
			}
			this.a(null);
		}

		// Token: 0x06000B15 RID: 2837 RVA: 0x00037DA5 File Offset: 0x00035FA5
		internal bool r()
		{
			return this.LockCommandBar == InheritableBoolean.False || (this.LockCommandBar != InheritableBoolean.True && !this.CommandManager.LockCommandBars);
		}

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x06000B16 RID: 2838 RVA: 0x00037DCB File Offset: 0x00035FCB
		// (set) Token: 0x06000B17 RID: 2839 RVA: 0x00037DD4 File Offset: 0x00035FD4
		[Description("Represents the key used to identify the control in a collection")]
		public string Key
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					if (value.Length <= 0)
					{
						throw new ArgumentException(global::a.a("ᒽᓑᓎᒉᒬᓘᓖᓖᓊᓗᓍᒫᓊᓛᒉᒴᓎᓢᒉᓌᓊᓗᓗᓘᓝᒉᓋᓎᒉᓋᓕᓊᓗᓔᒗ"));
					}
					if (this.CommandManager != null && !this.CommandManager.a(this, value))
					{
						throw new ArgumentException(string.Format(global::a.a("ᒪᒉᒬᓘᓖᓖᓊᓗᓍᒫᓊᓛᒉᓠᓒᓝᓑᒉᓔᓎᓢᒉᒐᓤᒙᓦᒐᒉᓊᓕᓛᓎᓊᓍᓢᒉᓎᓡᓒᓜᓝᒗ"), value));
					}
					this.a = value;
					if (this.Text.Length == 0)
					{
						this.Text = this.a;
					}
				}
			}
		}

		// Token: 0x06000B18 RID: 2840 RVA: 0x00037E55 File Offset: 0x00036055
		private bool s()
		{
			if (this.UseThemes == InheritableBoolean.Default)
			{
				return this.a == null || this.a.UseThemes;
			}
			return this.UseThemes == InheritableBoolean.True;
		}

		// Token: 0x06000B19 RID: 2841 RVA: 0x00037E81 File Offset: 0x00036081
		internal bool t()
		{
			return this.h;
		}

		// Token: 0x06000B1A RID: 2842 RVA: 0x00037E89 File Offset: 0x00036089
		internal void b(bool A_1)
		{
			if (this.h != A_1)
			{
				this.h = A_1;
				if (this.a != null)
				{
					this.a.j();
				}
				this.X();
			}
		}

		// Token: 0x06000B1B RID: 2843 RVA: 0x00037EB4 File Offset: 0x000360B4
		internal bool u()
		{
			return this.v() || this.FullRow;
		}

		// Token: 0x06000B1C RID: 2844 RVA: 0x00037EC9 File Offset: 0x000360C9
		internal bool v()
		{
			if (this.Wrappable == InheritableBoolean.Default)
			{
				if (this.a == CommandBarType.Menu)
				{
					return true;
				}
			}
			else if (this.Wrappable == InheritableBoolean.True)
			{
				return true;
			}
			return false;
		}

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x06000B1D RID: 2845 RVA: 0x00037EEA File Offset: 0x000360EA
		// (set) Token: 0x06000B1E RID: 2846 RVA: 0x00037EF4 File Offset: 0x000360F4
		[Description("Specifies whether the CommandBar should extent its size to occupy the size of its rebar control")]
		[DefaultValue(false)]
		public bool FullRow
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
					if (this.u() && this.L() != null && this.L().a().Count > 1)
					{
						this.o = true;
						this.RowIndex = this.RowIndex;
					}
					this.X();
				}
			}
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x06000B1F RID: 2847 RVA: 0x00037F4D File Offset: 0x0003614D
		// (set) Token: 0x06000B20 RID: 2848 RVA: 0x00037F58 File Offset: 0x00036158
		[DefaultValue(InheritableBoolean.Default)]
		[Localizable(false)]
		[Description("Indicates whether the toolbar commands wrap to the next line if the toolbar becomes too small to display all the commands on the same line.")]
		public InheritableBoolean Wrappable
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
					if (this.f == InheritableBoolean.True)
					{
						this.i = true;
					}
					if (this.u() && this.L() != null && this.L().a().Count > 1)
					{
						this.o = true;
						this.RowIndex = this.RowIndex;
					}
					this.X();
				}
			}
		}

		// Token: 0x06000B21 RID: 2849 RVA: 0x00037FC1 File Offset: 0x000361C1
		internal bool w()
		{
			return this.D() == VisualStyle.Office2003 || this.D() == VisualStyle.VS2005 || this.D() == VisualStyle.Office2007;
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x06000B22 RID: 2850 RVA: 0x00037FE4 File Offset: 0x000361E4
		// (set) Token: 0x06000B23 RID: 2851 RVA: 0x00038030 File Offset: 0x00036230
		[Description("Specifies after which appearance style the control will be formatted")]
		public VisualStyle VisualStyle
		{
			get
			{
				if (this.z() == null)
				{
					return this.a;
				}
				if (this.z().VisualStyle == Janus.Windows.Common.VisualStyle.Standard)
				{
					return VisualStyle.Standard;
				}
				if (this.z().VisualStyle == Janus.Windows.Common.VisualStyle.VS2005)
				{
					return VisualStyle.VS2005;
				}
				if (this.z().VisualStyle == Janus.Windows.Common.VisualStyle.Office2007)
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
				if (this.a != value)
				{
					this.a = value;
					this.X();
				}
			}
		}

		// Token: 0x06000B24 RID: 2852 RVA: 0x00038065 File Offset: 0x00036265
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeVisualStyle()
		{
			return this.a != VisualStyle.Default;
		}

		// Token: 0x06000B25 RID: 2853 RVA: 0x00038073 File Offset: 0x00036273
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetVisualStyle()
		{
			this.VisualStyle = VisualStyle.Default;
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x06000B26 RID: 2854 RVA: 0x0003807C File Offset: 0x0003627C
		// (set) Token: 0x06000B27 RID: 2855 RVA: 0x0003809D File Offset: 0x0003629D
		[Localizable(false)]
		[DefaultValue(Office2007ColorScheme.Default)]
		[Description("Specifies the color scheme used when VisualStyle of the control is Office2007.")]
		public Office2007ColorScheme Office2007ColorScheme
		{
			get
			{
				if (this.z() != null)
				{
					return JNSBD.a(this.z().Office2007ColorScheme);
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
					base.Invalidate();
				}
			}
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x06000B28 RID: 2856 RVA: 0x000380D2 File Offset: 0x000362D2
		// (set) Token: 0x06000B29 RID: 2857 RVA: 0x000380EE File Offset: 0x000362EE
		[Description("Represents the base color used to paint the control when the Office2007ColorScheme property is set to Custom.")]
		public Color Office2007CustomColor
		{
			get
			{
				if (this.z() != null)
				{
					return this.z().Office2007CustomColor;
				}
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

		// Token: 0x06000B2A RID: 2858 RVA: 0x0003810B File Offset: 0x0003630B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeOffice2007CustomColor()
		{
			return !this.a.IsEmpty;
		}

		// Token: 0x06000B2B RID: 2859 RVA: 0x0003811B File Offset: 0x0003631B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetOffice2007CustomColor()
		{
			this.Office2007CustomColor = Color.Empty;
		}

		// Token: 0x06000B2C RID: 2860 RVA: 0x00038128 File Offset: 0x00036328
		internal VisualStyleManager x()
		{
			if (this.CommandManager != null)
			{
				return this.CommandManager.VisualStyleManager;
			}
			return null;
		}

		// Token: 0x06000B2D RID: 2861 RVA: 0x0003813F File Offset: 0x0003633F
		internal void a(VisualStyleManager A_1)
		{
			if (this.CommandManager != null)
			{
				this.CommandManager.VisualStyleManager = A_1;
			}
		}

		// Token: 0x06000B2E RID: 2862 RVA: 0x00038155 File Offset: 0x00036355
		internal string y()
		{
			return this.b;
		}

		// Token: 0x06000B2F RID: 2863 RVA: 0x0003815D File Offset: 0x0003635D
		internal void a(string A_1)
		{
			if (this.b != A_1)
			{
				this.b = A_1;
				if (this.CommandManager != null)
				{
					this.CommandManager.ColorScheme = A_1;
				}
			}
		}

		// Token: 0x06000B30 RID: 2864 RVA: 0x00038188 File Offset: 0x00036388
		internal JanusColorScheme z()
		{
			if (this.a != null)
			{
				return this.a.o();
			}
			return null;
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x06000B31 RID: 2865 RVA: 0x0003819F File Offset: 0x0003639F
		// (set) Token: 0x06000B32 RID: 2866 RVA: 0x000381A7 File Offset: 0x000363A7
		[DefaultValue(TextAlign.Default)]
		[Description("Indicates how the text of the commands are aligned, relative to their area, in the control")]
		[Localizable(false)]
		public TextAlign TextAlign
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(TextAlign), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					this.X();
				}
			}
		}

		// Token: 0x06000B33 RID: 2867 RVA: 0x000381DC File Offset: 0x000363DC
		internal TextAlign A()
		{
			if (this.a != TextAlign.Default)
			{
				return this.a;
			}
			if (this.a != null)
			{
				return this.a.TextAlign;
			}
			return TextAlign.Right;
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x06000B34 RID: 2868 RVA: 0x00038202 File Offset: 0x00036402
		// (set) Token: 0x06000B35 RID: 2869 RVA: 0x0003820A File Offset: 0x0003640A
		[Localizable(false)]
		[DefaultValue(View.Default)]
		[Description("Specifies which ImageList will be used to get the images for the UICommand objects in a popup window.")]
		public View PopupView
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(View), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					this.X();
				}
			}
		}

		// Token: 0x06000B36 RID: 2870 RVA: 0x0003823F File Offset: 0x0003643F
		internal View B()
		{
			if (this.a != View.Default)
			{
				return this.a;
			}
			if (this.a != null)
			{
				return this.a.PopupView;
			}
			return this.C();
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x06000B37 RID: 2871 RVA: 0x0003826A File Offset: 0x0003646A
		// (set) Token: 0x06000B38 RID: 2872 RVA: 0x00038272 File Offset: 0x00036472
		[Description("Specifies which ImageList will be used to get the images for the UICommand objects.")]
		[Localizable(false)]
		[DefaultValue(View.Default)]
		public View View
		{
			get
			{
				return this.b;
			}
			set
			{
				if (!Enum.IsDefined(typeof(View), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.b != value)
				{
					this.b = value;
					this.X();
				}
			}
		}

		// Token: 0x06000B39 RID: 2873 RVA: 0x000382A7 File Offset: 0x000364A7
		internal View C()
		{
			if (this.b != View.Default)
			{
				return this.View;
			}
			if (this.a != null)
			{
				return this.a.View;
			}
			return View.SmallIcons;
		}

		// Token: 0x06000B3A RID: 2874 RVA: 0x000382CD File Offset: 0x000364CD
		internal VisualStyle D()
		{
			if (this.VisualStyle != VisualStyle.Default)
			{
				return this.VisualStyle;
			}
			if (this.a != null)
			{
				return this.a.VisualStyle;
			}
			return VisualStyle.Office2003;
		}

		// Token: 0x06000B3B RID: 2875 RVA: 0x000382F3 File Offset: 0x000364F3
		internal Office2007ColorScheme E()
		{
			if (this.Office2007ColorScheme != Office2007ColorScheme.Default)
			{
				return this.Office2007ColorScheme;
			}
			if (this.CommandManager != null)
			{
				return this.CommandManager.Office2007ColorScheme;
			}
			return Office2007ColorScheme.Blue;
		}

		// Token: 0x06000B3C RID: 2876 RVA: 0x0003831C File Offset: 0x0003651C
		internal Color F()
		{
			if (this.Office2007CustomColor.IsEmpty && this.CommandManager != null)
			{
				return this.CommandManager.Office2007CustomColor;
			}
			return this.Office2007CustomColor;
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x06000B3D RID: 2877 RVA: 0x00038353 File Offset: 0x00036553
		// (set) Token: 0x06000B3E RID: 2878 RVA: 0x0003835B File Offset: 0x0003655B
		[DefaultValue(DropDownAnimation.Default)]
		[Description("Specifies the animation style used to show popup menus")]
		[Localizable(false)]
		public DropDownAnimation Animation
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(DropDownAnimation), value))
				{
					throw new InvalidEnumArgumentException();
				}
				this.a = value;
			}
		}

		// Token: 0x06000B3F RID: 2879 RVA: 0x00038381 File Offset: 0x00036581
		internal bool G()
		{
			if (this.h == InheritableBoolean.Default)
			{
				if (this.a != null)
				{
					return this.a.ShowToolTips;
				}
			}
			else if (this.h == InheritableBoolean.False)
			{
				return false;
			}
			return true;
		}

		// Token: 0x06000B40 RID: 2880 RVA: 0x000383AB File Offset: 0x000365AB
		internal DropDownAnimation H()
		{
			if (this.a != DropDownAnimation.Default)
			{
				return this.a;
			}
			if (this.a == null)
			{
				return DropDownAnimation.System;
			}
			if (this.a.MenuAnimation == DropDownAnimation.Default)
			{
				return DropDownAnimation.System;
			}
			return this.a.MenuAnimation;
		}

		// Token: 0x06000B41 RID: 2881 RVA: 0x000383E0 File Offset: 0x000365E0
		internal bool I()
		{
			return this.a != null || this.j;
		}

		// Token: 0x06000B42 RID: 2882 RVA: 0x000383F4 File Offset: 0x000365F4
		internal void c(bool A_1)
		{
			if (this.j != A_1)
			{
				this.j = A_1;
				if (!this.j)
				{
					foreach (object obj in this.Commands)
					{
						UICommand uicommand = (UICommand)obj;
						if (uicommand.Y())
						{
							this.e(uicommand);
						}
					}
				}
				this.X();
			}
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x06000B43 RID: 2883 RVA: 0x00038474 File Offset: 0x00036674
		// (set) Token: 0x06000B44 RID: 2884 RVA: 0x0003847C File Offset: 0x0003667C
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		public new Size Size
		{
			get
			{
				return base.Size;
			}
			set
			{
				base.Size = value;
			}
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x06000B45 RID: 2885 RVA: 0x00038485 File Offset: 0x00036685
		// (set) Token: 0x06000B46 RID: 2886 RVA: 0x0003848D File Offset: 0x0003668D
		[Description("The position of the top-left corner of the UICommandBar when the control is floated.")]
		[Localizable(true)]
		public Point FloatingLocation
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
				if (this.K() != null)
				{
					this.a.Location = this.b;
				}
			}
		}

		// Token: 0x06000B47 RID: 2887 RVA: 0x000384AF File Offset: 0x000366AF
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeFloatingLocation()
		{
			return !this.b.IsEmpty;
		}

		// Token: 0x06000B48 RID: 2888 RVA: 0x000384BF File Offset: 0x000366BF
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetFloatingLocation()
		{
			this.FloatingLocation = Point.Empty;
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x06000B49 RID: 2889 RVA: 0x000384CC File Offset: 0x000366CC
		// (set) Token: 0x06000B4A RID: 2890 RVA: 0x0003851C File Offset: 0x0003671C
		[Localizable(true)]
		[Description("The size of the UICommandBar when the control is floated.")]
		public Size FloatingSize
		{
			get
			{
				if (!this.a.IsEmpty)
				{
					return this.a;
				}
				if (this.j)
				{
					return new Size(this.g, base.Height + 6);
				}
				return new Size(this.g, base.Width + 6);
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
				}
			}
		}

		// Token: 0x06000B4B RID: 2891 RVA: 0x00038533 File Offset: 0x00036733
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeFloatingSize()
		{
			return !this.a.IsEmpty;
		}

		// Token: 0x06000B4C RID: 2892 RVA: 0x00038543 File Offset: 0x00036743
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetFloatingSize()
		{
			this.FloatingSize = Size.Empty;
		}

		// Token: 0x06000B4D RID: 2893 RVA: 0x00038550 File Offset: 0x00036750
		internal UICommand J()
		{
			return this.b;
		}

		// Token: 0x06000B4E RID: 2894 RVA: 0x00038558 File Offset: 0x00036758
		internal void a(UICommand A_1)
		{
			UICommand uicommand = new UICommand(A_1);
			this.b = uicommand;
			this.Commands.g();
			this.a = uicommand.Commands;
		}

		// Token: 0x06000B4F RID: 2895 RVA: 0x0003858A File Offset: 0x0003678A
		internal JNSAV K()
		{
			return this.a;
		}

		// Token: 0x06000B50 RID: 2896 RVA: 0x00038594 File Offset: 0x00036794
		internal void a(JNSAV A_1)
		{
			if (this.a != A_1)
			{
				if (this.a != null)
				{
					JNSAV jnsav = this.a;
					this.a = A_1;
					jnsav.Dispose();
					return;
				}
				this.a = A_1;
			}
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x06000B51 RID: 2897 RVA: 0x000385CE File Offset: 0x000367CE
		// (set) Token: 0x06000B52 RID: 2898 RVA: 0x000385D8 File Offset: 0x000367D8
		[Description("Specifies the position and manner in which the toolbar is docked.")]
		[DefaultValue(BarsDockStyle.Top)]
		public BarsDockStyle DockStyle
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(BarsDockStyle), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value || this.k)
				{
					this.k = false;
					bool flag = this.a != value;
					BarsDockStyle prevDockStyle = this.a;
					if (flag)
					{
						DockStyleCancelEventArgs dockStyleCancelEventArgs = new DockStyleCancelEventArgs(this.a, value);
						this.OnChangingDockStyle(dockStyleCancelEventArgs);
						if (dockStyleCancelEventArgs.Cancel)
						{
							return;
						}
					}
					if (this.K() != null)
					{
						this.a(null);
					}
					else if (this.L() != null && this.a == null && value == BarsDockStyle.Floating)
					{
						this.af();
					}
					this.a = value;
					if (this.f && value != BarsDockStyle.Floating)
					{
						this.j = (this.a != BarsDockStyle.Right && this.a != BarsDockStyle.Left);
						return;
					}
					if (this.CommandManager != null && this.CommandManager.ContainerControl != null)
					{
						switch (this.a)
						{
						case BarsDockStyle.Left:
							this.c(false);
							if (!this.CommandManager.LeftRebar.CommandBars.Contains(this))
							{
								this.CommandManager.LeftRebar.CommandBars.Add(this);
							}
							break;
						case BarsDockStyle.Top:
							this.c(true);
							if (!this.CommandManager.TopRebar.CommandBars.Contains(this))
							{
								this.CommandManager.TopRebar.CommandBars.Add(this);
							}
							break;
						case BarsDockStyle.Bottom:
							this.c(true);
							if (!this.CommandManager.BottomRebar.CommandBars.Contains(this))
							{
								this.CommandManager.BottomRebar.CommandBars.Add(this);
							}
							break;
						case BarsDockStyle.Right:
							this.c(false);
							if (!this.CommandManager.RightRebar.CommandBars.Contains(this))
							{
								this.CommandManager.RightRebar.CommandBars.Add(this);
							}
							break;
						case BarsDockStyle.Floating:
							this.c(true);
							this.a(null);
							if (this.CommandManager != null && !this.N())
							{
								JNSAV jnsav = new JNSAV(this);
								this.Size = this.FloatingSize;
								jnsav.a(this.FloatingLocation);
								this.a = jnsav;
								this.Z();
							}
							break;
						}
					}
					this.X();
					DockStyleEventArgs dockStyleEventArgs = new DockStyleEventArgs(prevDockStyle, this.a);
					this.OnDockStyleChanged(dockStyleEventArgs);
				}
			}
		}

		// Token: 0x06000B53 RID: 2899 RVA: 0x00038845 File Offset: 0x00036A45
		internal JNST L()
		{
			return this.a;
		}

		// Token: 0x06000B54 RID: 2900 RVA: 0x00038850 File Offset: 0x00036A50
		internal void a(JNST A_1)
		{
			if (this.a != A_1)
			{
				if (this.g && this.a != null)
				{
					this.a.c = false;
				}
				this.a = A_1;
				if (this.g && this.a != null)
				{
					this.a.c = true;
				}
			}
		}

		// Token: 0x06000B55 RID: 2901 RVA: 0x000388A5 File Offset: 0x00036AA5
		internal UIRebar M()
		{
			return this.a;
		}

		// Token: 0x06000B56 RID: 2902 RVA: 0x000388AD File Offset: 0x00036AAD
		internal void a(UIRebar A_1)
		{
			if (this.a != A_1)
			{
				if (this.a != null)
				{
					this.a.CommandBars.Remove(this);
				}
				this.a = A_1;
			}
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x06000B57 RID: 2903 RVA: 0x000388D8 File Offset: 0x00036AD8
		// (set) Token: 0x06000B58 RID: 2904 RVA: 0x000388E0 File Offset: 0x00036AE0
		[Description("Determines whether the control is locked to its container.")]
		[Localizable(false)]
		[DefaultValue(InheritableBoolean.Default)]
		public InheritableBoolean LockCommandBar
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
					this.X();
				}
			}
		}

		// Token: 0x06000B59 RID: 2905 RVA: 0x000388F8 File Offset: 0x00036AF8
		public void Close()
		{
			this.d(true);
		}

		// Token: 0x06000B5A RID: 2906 RVA: 0x00038901 File Offset: 0x00036B01
		public void Open()
		{
			this.d(false);
		}

		// Token: 0x06000B5B RID: 2907 RVA: 0x0003890A File Offset: 0x00036B0A
		internal bool N()
		{
			return !base.Visible;
		}

		// Token: 0x06000B5C RID: 2908 RVA: 0x00038918 File Offset: 0x00036B18
		internal void d(bool A_1)
		{
			if (this.N() != A_1)
			{
				this.l = A_1;
				if (this.l)
				{
					if (this.K() != null)
					{
						this.a(null);
					}
					base.Visible = false;
					return;
				}
				base.Visible = true;
				if (this.DockStyle == BarsDockStyle.Floating && this.CommandManager != null && this.a == null)
				{
					JNSAV jnsav = new JNSAV(this);
					this.Size = this.FloatingSize;
					jnsav.a(this.FloatingLocation);
					this.a = jnsav;
					this.Z();
				}
			}
		}

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x06000B5D RID: 2909 RVA: 0x000389A0 File Offset: 0x00036BA0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Browsable(false)]
		public UICommandCollection Commands
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000B5E RID: 2910 RVA: 0x000389A8 File Offset: 0x00036BA8
		internal Guid O()
		{
			return this.a;
		}

		// Token: 0x06000B5F RID: 2911 RVA: 0x000389B0 File Offset: 0x00036BB0
		internal void a(Guid A_1)
		{
			this.a = A_1;
		}

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x06000B60 RID: 2912 RVA: 0x000389B9 File Offset: 0x00036BB9
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Represents the object that holds the format styles used to draw the commands in their different states.")]
		public UIStateStyles CommandsStateStyles
		{
			get
			{
				if (this.a == null)
				{
					this.a = new UIStateStyles(this);
				}
				return this.a;
			}
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x06000B61 RID: 2913 RVA: 0x000389D5 File Offset: 0x00036BD5
		[Description("Represents the format style properties used to draw the control.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public UIFormatStyle FormatStyle
		{
			get
			{
				if (this.a == null)
				{
					this.a = new UIFormatStyle(this);
				}
				return this.a;
			}
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x06000B62 RID: 2914 RVA: 0x000389F1 File Offset: 0x00036BF1
		// (set) Token: 0x06000B63 RID: 2915 RVA: 0x000389F9 File Offset: 0x00036BF9
		[DefaultValue(CommandStyle.Default)]
		[Description("Specifies how the control will draw its commands.")]
		public CommandStyle CommandsStyle
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(CommandStyle), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					this.X();
				}
			}
		}

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x06000B64 RID: 2916 RVA: 0x00038A2E File Offset: 0x00036C2E
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Represents the format style properties used to draw the popup windows associated with this control.")]
		public UIPopupSettings PopupSettings
		{
			get
			{
				if (this.a == null)
				{
					if (this.a != null)
					{
						this.a = new UIPopupSettings(this);
					}
					else
					{
						this.a = new UIPopupSettings(this, this.D(), false);
					}
				}
				return this.a;
			}
		}

		// Token: 0x06000B65 RID: 2917 RVA: 0x00038A67 File Offset: 0x00036C67
		public bool ShouldSerializaPopupSettings()
		{
			return this.a != null && this.a.ShouldSerialize();
		}

		// Token: 0x06000B66 RID: 2918 RVA: 0x00038A7E File Offset: 0x00036C7E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetPopupSettings()
		{
			if (this.ShouldSerializaPopupSettings())
			{
				this.a.Reset();
			}
		}

		// Token: 0x06000B67 RID: 2919 RVA: 0x00038A94 File Offset: 0x00036C94
		internal bool a(CommandCloseReason A_1)
		{
			if (this.a == null || this.a.a == null || this.a.a.a == null)
			{
				return true;
			}
			UICommand uicommand = this.a.a.a;
			if (uicommand.a(A_1))
			{
				this.a(null);
				return true;
			}
			return false;
		}

		// Token: 0x06000B68 RID: 2920 RVA: 0x00038AEE File Offset: 0x00036CEE
		internal JNSCZ P()
		{
			return this.a;
		}

		// Token: 0x06000B69 RID: 2921 RVA: 0x00038AF8 File Offset: 0x00036CF8
		internal void a(JNSCZ A_1)
		{
			if (this.a != A_1)
			{
				if (this.a != null)
				{
					Rectangle bounds = this.a.Bounds;
					this.a.Dispose();
					if (A_1 != null)
					{
						Form form = JNSBD.a(this);
						if (form != null)
						{
							form.Invalidate();
							form.Update();
						}
					}
				}
				this.a = A_1;
				this.a(null, null);
				if (this.a != null && this.CommandManager != null)
				{
					this.CommandManager.b(false);
					this.CommandManager.c(null);
					this.CommandManager.d(this);
				}
			}
		}

		// Token: 0x06000B6A RID: 2922 RVA: 0x00038B8C File Offset: 0x00036D8C
		internal bool Q()
		{
			if (!this.a.IsEmpty)
			{
				Point position = Cursor.Position;
				if (this.a.X == position.X && this.a.Y == position.Y)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x06000B6B RID: 2923 RVA: 0x00038BD7 File Offset: 0x00036DD7
		// (set) Token: 0x06000B6C RID: 2924 RVA: 0x00038BDF File Offset: 0x00036DDF
		[Localizable(false)]
		[Description("Indicates whether a ToolTip is shown when the mouse passes over a command.")]
		[DefaultValue(InheritableBoolean.Default)]
		public InheritableBoolean ShowToolTips
		{
			get
			{
				return this.h;
			}
			set
			{
				this.h = value;
			}
		}

		// Token: 0x06000B6D RID: 2925 RVA: 0x00038BE8 File Offset: 0x00036DE8
		internal bool R()
		{
			return (this.CommandManager != null && this.CommandManager.AlwaysShowFullMenus) || (this.CommandManager != null && this.CommandManager.q) || this.m;
		}

		// Token: 0x06000B6E RID: 2926 RVA: 0x00038C1E File Offset: 0x00036E1E
		internal void e(bool A_1)
		{
			if (this.m != A_1)
			{
				this.m = A_1;
			}
		}

		// Token: 0x06000B6F RID: 2927 RVA: 0x00038C30 File Offset: 0x00036E30
		internal JNSE S()
		{
			return this.a;
		}

		// Token: 0x06000B70 RID: 2928 RVA: 0x00038C38 File Offset: 0x00036E38
		internal void b(JNSE A_1)
		{
			if (this.a != A_1)
			{
				if (this.a != null)
				{
					this.a.d = false;
					this.a.d(false);
					this.a.c(false);
				}
				this.a = A_1;
				if (this.a != null)
				{
					this.a.d = true;
				}
			}
		}

		// Token: 0x06000B71 RID: 2929 RVA: 0x00038C95 File Offset: 0x00036E95
		internal JNSE T()
		{
			return this.b;
		}

		// Token: 0x06000B72 RID: 2930 RVA: 0x00038CA0 File Offset: 0x00036EA0
		internal void c(JNSE A_1)
		{
			if (this.b != A_1)
			{
				if (this.b != null)
				{
					this.b.d(false);
					this.b.e = false;
					if (this.a != null)
					{
						this.a.DestroyHandle();
						this.a = null;
					}
				}
				this.b = A_1;
				if (this.b != null)
				{
					this.b.d(false);
					this.b.c(false);
				}
				base.Invalidate();
			}
		}

		// Token: 0x06000B73 RID: 2931 RVA: 0x00038D20 File Offset: 0x00036F20
		internal void U()
		{
			this.c = global::a.a("");
			this.c = null;
			if (this.a != null)
			{
				this.a.b(new EventHandler(this.a));
				this.a.q();
				this.a = null;
			}
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
		}

		// Token: 0x06000B74 RID: 2932 RVA: 0x00038D8F File Offset: 0x00036F8F
		internal void d(JNSE A_1)
		{
			if (A_1 == null)
			{
				if (this.c.Length <= 0)
				{
					this.U();
					return;
				}
			}
			else if (!base.ContainsFocus)
			{
				this.a(A_1.a, A_1);
			}
		}

		// Token: 0x06000B75 RID: 2933 RVA: 0x00038DC0 File Offset: 0x00036FC0
		internal void b(string A_1)
		{
			if (A_1 == null || A_1.Length <= 0)
			{
				this.U();
				return;
			}
			if (string.Compare(A_1, this.c, true) != 0)
			{
				this.c = A_1;
				if (this.G())
				{
					if (JNSG.c())
					{
						if (this.a == null)
						{
							this.a = new JNSCC(this.Font, this.z(), this.k());
							this.a.a(this.c, this);
							return;
						}
						this.a.a(this.c);
						return;
					}
					else
					{
						if (this.a == null)
						{
							this.a = new ToolTip();
						}
						this.a.SetToolTip(this, this.c);
					}
				}
				return;
			}
		}

		// Token: 0x06000B76 RID: 2934 RVA: 0x00038E78 File Offset: 0x00037078
		internal void V()
		{
			if (this.c != null && this.c.a != null)
			{
				this.c = this.c.a.ToolTipText;
				if (this.CommandManager.ShowShortcutInToolTips && this.c.a.Shortcut != Shortcut.None)
				{
					this.c = this.c + global::a.a("ᒉᒑ") + JNSBD.a(this.c.a.Shortcut) + global::a.a("ᒒ");
				}
				if (this.a != null)
				{
					this.a.a(this.c);
					return;
				}
				if (this.a != null)
				{
					this.a.SetToolTip(this, this.c);
				}
			}
		}

		// Token: 0x06000B77 RID: 2935 RVA: 0x00038F44 File Offset: 0x00037144
		private void a(object A_1, EventArgs A_2)
		{
			if (this.c != null)
			{
				this.c.a(AccessibleRole.ToolTip);
				try
				{
					if (this.c == this.e)
					{
						base.AccessibilityNotifyClients(AccessibleEvents.Show, this.a.Count);
					}
					else
					{
						base.AccessibilityNotifyClients(AccessibleEvents.Show, this.c.a);
					}
				}
				catch
				{
				}
			}
		}

		// Token: 0x06000B78 RID: 2936 RVA: 0x00038FB8 File Offset: 0x000371B8
		internal void a(UICommand A_1, JNSE A_2)
		{
			if (A_2 == null || A_1 == null || (A_1.ToolTipText != null && A_1.ToolTipText.Length == 0) || this.a != null)
			{
				this.U();
				return;
			}
			if (this.G() && !A_2.Equals(this.c))
			{
				this.c = A_2;
				string text = A_1.ToolTipText;
				if (this.CommandManager.ShowShortcutInToolTips && A_1.Shortcut != Shortcut.None)
				{
					text = text + global::a.a("ᒉᒑ") + JNSBD.a(A_1.Shortcut) + global::a.a("ᒒ");
				}
				if (JNSG.c())
				{
					if (this.a == null)
					{
						this.a = new JNSCC(this.Font, this.z(), this.k());
						this.a.a(new EventHandler(this.a));
						this.a.a(text, this);
						return;
					}
					this.a.a(text);
					return;
				}
				else
				{
					if (this.a == null)
					{
						this.a = new ToolTip();
					}
					this.a.SetToolTip(this, text);
				}
			}
		}

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x06000B79 RID: 2937 RVA: 0x000390D2 File Offset: 0x000372D2
		public UICommand FocusedCommand
		{
			get
			{
				if (this.a != null && this.a.I() != null)
				{
					return this.a.I();
				}
				if (this.d != null)
				{
					return this.d.a;
				}
				return null;
			}
		}

		// Token: 0x06000B7A RID: 2938 RVA: 0x0003910A File Offset: 0x0003730A
		internal JNSE W()
		{
			return this.d;
		}

		// Token: 0x06000B7B RID: 2939 RVA: 0x00039114 File Offset: 0x00037314
		internal void e(JNSE A_1)
		{
			if (this.d != A_1)
			{
				if (this.a != null)
				{
					if (A_1 == null)
					{
						return;
					}
					if (this.d != null && this.d.a != null && A_1.a != null && A_1.a.Key == this.d.a.Key && A_1.a.Q() == this.d.a.Q())
					{
						return;
					}
				}
				if (A_1 == null && this.CommandManager != null && this.CommandManager.H() == this)
				{
					return;
				}
				if (this.d != null)
				{
					if (this.d.d)
					{
						this.g(this.d);
					}
					this.d.c(false);
					if (this.d.a != null)
					{
						this.d.a.at();
					}
				}
				this.d = A_1;
				if (this.d != null)
				{
					if (this.d.a != null && !this.d.a.e())
					{
						this.d.a.@as();
						return;
					}
					if (this.d != this.T() && this.d.a != null && (this.d.a.X() || !this.j))
					{
						this.d.c(true);
					}
					this.d.a.@as();
					if (this.c)
					{
						if (this.d.a.IsParent)
						{
							if (this.P() != null && this.P().a == this.d)
							{
								return;
							}
							this.a(this.d, false);
							return;
						}
						else
						{
							this.a(CommandCloseReason.CommandFocused);
						}
					}
				}
			}
		}

		// Token: 0x06000B7C RID: 2940 RVA: 0x000392DC File Offset: 0x000374DC
		private void a(JNSE A_1, bool A_2)
		{
			if (this.a(CommandCloseReason.CommandFocused))
			{
				UIPopupSettings baseSettings = this.c(A_1.a);
				JNSCZ jnscz = new JNSCZ(A_1.a.Commands, A_1, this, baseSettings, true);
				jnscz.d = this.j;
				jnscz.b = this.d;
				this.d = A_2;
				this.a(jnscz);
				jnscz.b(base.PointToScreen(A_1.c.Location));
			}
		}

		// Token: 0x06000B7D RID: 2941 RVA: 0x00039354 File Offset: 0x00037554
		internal ImageList a(View A_1, UICommand A_2)
		{
			if (A_1 == View.SmallIcons)
			{
				if (this.a != null)
				{
					return this.a;
				}
				if (this.a != null)
				{
					if (A_2 != null && A_2.l() && this.a.a != null)
					{
						return this.a.a;
					}
					return this.a.ImageList;
				}
			}
			else
			{
				if (this.b != null)
				{
					return this.b;
				}
				if (this.a != null)
				{
					if (A_2 != null && A_2.l() && this.a.c != null)
					{
						return this.a.c;
					}
					return this.a.LargeImageList;
				}
			}
			return null;
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x06000B7E RID: 2942 RVA: 0x000393F4 File Offset: 0x000375F4
		// (set) Token: 0x06000B7F RID: 2943 RVA: 0x000393FC File Offset: 0x000375FC
		[Description("The ImageList to use when displaying commands as small icons in the control.")]
		[DefaultValue(null)]
		[Localizable(true)]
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
					this.X();
				}
			}
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x06000B80 RID: 2944 RVA: 0x00039414 File Offset: 0x00037614
		// (set) Token: 0x06000B81 RID: 2945 RVA: 0x0003941C File Offset: 0x0003761C
		[Description("The ImageList to use when displaying commands as large icons in the control.")]
		[Localizable(true)]
		[DefaultValue(null)]
		public ImageList LargeImageList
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
					this.X();
				}
			}
		}

		// Token: 0x06000B82 RID: 2946 RVA: 0x00039434 File Offset: 0x00037634
		internal void X()
		{
			if (this.K() != null)
			{
				this.K().Invalidate();
			}
			if (this.P() != null)
			{
				this.P().R();
			}
			this.b = true;
			base.Invalidate(true);
		}

		// Token: 0x06000B83 RID: 2947 RVA: 0x0003946C File Offset: 0x0003766C
		private Image b(UICommand A_1)
		{
			if (A_1.r() != null)
			{
				return A_1.r();
			}
			ImageList imageList = this.a(View.SmallIcons, A_1);
			ImageList imageList2 = this.a(View.LargeIcons, A_1);
			if (this.C() == View.SmallIcons || imageList2 == null)
			{
				if (imageList == null)
				{
					goto IL_111;
				}
				try
				{
					if (A_1.x().Length > 0 && imageList.Images.ContainsKey(A_1.x()))
					{
						return imageList.Images[A_1.x()];
					}
					if (A_1.w() >= 0 && A_1.w() < imageList.Images.Count)
					{
						return imageList.Images[A_1.w()];
					}
					goto IL_111;
				}
				catch
				{
					return null;
				}
			}
			if (imageList2 != null)
			{
				try
				{
					if (A_1.F().Length > 0 && imageList2.Images.ContainsKey(A_1.F()))
					{
						return imageList2.Images[A_1.F()];
					}
					if (A_1.E() >= 0 && A_1.E() < imageList2.Images.Count)
					{
						return imageList2.Images[A_1.E()];
					}
				}
				catch
				{
					return null;
				}
			}
			IL_111:
			return null;
		}

		// Token: 0x06000B84 RID: 2948 RVA: 0x000395AC File Offset: 0x000377AC
		private void a(Graphics A_1, Control A_2)
		{
			if (A_2 is UIComboBase)
			{
				UIComboBase uicomboBase = (UIComboBase)A_2;
				if (uicomboBase.UseThemes != this.s() || uicomboBase.VisualStyle != this.D())
				{
					uicomboBase.UseThemes = this.s();
					uicomboBase.VisualStyle = this.D();
					uicomboBase.a(A_1);
					return;
				}
			}
			else if (A_2 is UIColorPicker)
			{
				UIColorPicker uicolorPicker = (UIColorPicker)A_2;
				uicolorPicker.UseThemes = this.s();
				uicolorPicker.VisualStyle = this.D();
				uicolorPicker.BackColor = Color.Transparent;
				uicolorPicker.f();
			}
		}

		// Token: 0x06000B85 RID: 2949 RVA: 0x0003963C File Offset: 0x0003783C
		internal Size b(View A_1, UICommand A_2)
		{
			if (A_1 == View.SmallIcons)
			{
				if (!this.CommandManager.SmallImageSize.IsEmpty)
				{
					return this.CommandManager.SmallImageSize;
				}
				if (A_2.q() != null)
				{
					return A_2.q().Size;
				}
				if (A_2.r() != null)
				{
					return A_2.r().Size;
				}
				ImageList imageList = this.a(A_1, A_2);
				if (imageList != null)
				{
					return imageList.ImageSize;
				}
				return new Size(16, 16);
			}
			else
			{
				if (!this.CommandManager.LargeImageSize.IsEmpty)
				{
					return this.CommandManager.LargeImageSize;
				}
				if (A_2.q() != null)
				{
					return A_2.q().Size;
				}
				if (A_2.r() != null)
				{
					return A_2.r().Size;
				}
				ImageList imageList2 = this.a(A_1, A_2);
				if (imageList2 != null)
				{
					return imageList2.ImageSize;
				}
				return new Size(24, 24);
			}
		}

		// Token: 0x06000B86 RID: 2950 RVA: 0x00039718 File Offset: 0x00037918
		private void a(JNSE A_1, ContentAlignment A_2, Size A_3)
		{
			int num = A_1.a.X;
			int num2 = A_1.a.Y;
			int width = A_1.a.Width;
			int height = A_1.a.Height;
			switch (A_2)
			{
			case ContentAlignment.BottomCenter:
			case ContentAlignment.MiddleCenter:
			case ContentAlignment.TopCenter:
				num += (width - A_3.Width) / 2;
				break;
			case ContentAlignment.BottomLeft:
			case ContentAlignment.MiddleLeft:
			case ContentAlignment.TopLeft:
				num += 2;
				break;
			case ContentAlignment.BottomRight:
			case ContentAlignment.MiddleRight:
			case ContentAlignment.TopRight:
				num = num + width - A_3.Width - 2;
				break;
			}
			switch (A_2)
			{
			case ContentAlignment.BottomCenter:
			case ContentAlignment.BottomLeft:
			case ContentAlignment.BottomRight:
				num2 = num2 + height - A_3.Height - 2;
				break;
			case ContentAlignment.MiddleCenter:
			case ContentAlignment.MiddleLeft:
			case ContentAlignment.MiddleRight:
				num2 += (height - A_3.Height) / 2;
				break;
			case ContentAlignment.TopCenter:
			case ContentAlignment.TopLeft:
			case ContentAlignment.TopRight:
				num2 += 2;
				break;
			}
			A_1.a = new Rectangle(num, num2, A_3.Width, A_3.Height);
		}

		// Token: 0x06000B87 RID: 2951 RVA: 0x0003981C File Offset: 0x00037A1C
		private void a(JNSE A_1, int A_2, int A_3, Size A_4, Size A_5)
		{
			UICommand uicommand = A_1.a;
			TextImageRelation textImageRelation = uicommand.L();
			if (textImageRelation == TextImageRelation.Default)
			{
				if (this.A() == TextAlign.Underneath)
				{
					textImageRelation = TextImageRelation.ImageAboveText;
				}
				else
				{
					textImageRelation = TextImageRelation.ImageBeforeText;
				}
			}
			if (!A_4.IsEmpty)
			{
				A_4 = new Size(A_4.Width + 4, A_4.Height + 4);
			}
			int num = A_4.Width;
			int num2 = A_4.Height;
			if (A_5.Height > num2)
			{
				num2 = A_5.Height;
			}
			if (A_5.Width > num)
			{
				num = A_5.Width;
			}
			num += 2;
			num2 += 2;
			switch (textImageRelation)
			{
			case TextImageRelation.ImageAboveText:
				A_1.a = new Rectangle(A_2, A_3, num, A_4.Height);
				A_1.b = new Rectangle(A_2, A_3 + A_4.Height, num, A_5.Height);
				A_1.c = new Rectangle(A_2, A_3, num, A_4.Height + A_5.Height);
				break;
			case TextImageRelation.ImageBeforeText:
				A_1.a = new Rectangle(A_2, A_3, num, A_4.Height);
				if (!A_4.IsEmpty)
				{
					A_1.b = new Rectangle(A_2, A_3 + A_4.Height - 2, num, A_5.Height);
				}
				else
				{
					A_1.b = new Rectangle(A_2, A_3, num, A_5.Height);
				}
				A_1.c = new Rectangle(A_2, A_3, num, A_4.Height + A_5.Height);
				break;
			case TextImageRelation.Overlay:
				A_1.a = new Rectangle(A_2, A_3, num, num2);
				A_1.b = new Rectangle(A_2, A_3, num, num2);
				A_1.c = new Rectangle(A_2, A_3, num, num2);
				break;
			case TextImageRelation.TextAboveImage:
				A_1.b = new Rectangle(A_2, A_3, A_5.Width, num2);
				A_1.a = new Rectangle(A_2 + A_5.Width, A_3, A_4.Width, num2);
				A_1.c = new Rectangle(A_2, A_3, A_4.Width + A_5.Width, num2);
				break;
			case TextImageRelation.TextBeforeImage:
				A_1.b = new Rectangle(A_2, A_3, num, A_5.Height);
				A_1.a = new Rectangle(A_2, A_3 + A_5.Height, num, A_4.Height);
				A_1.c = new Rectangle(A_2, A_3, num, A_4.Height + A_5.Height);
				break;
			}
			if (!A_4.IsEmpty)
			{
				this.a(A_1, uicommand.N(), new Size(A_4.Width - 4, A_4.Height - 4));
			}
		}

		// Token: 0x06000B88 RID: 2952 RVA: 0x00039A98 File Offset: 0x00037C98
		private void b(JNSE A_1, int A_2, int A_3, Size A_4, Size A_5)
		{
			UICommand uicommand = A_1.a;
			TextImageRelation textImageRelation = uicommand.L();
			if (textImageRelation == TextImageRelation.Default)
			{
				if (this.A() == TextAlign.Underneath)
				{
					textImageRelation = TextImageRelation.ImageAboveText;
				}
				else
				{
					textImageRelation = TextImageRelation.ImageBeforeText;
				}
			}
			if (!A_4.IsEmpty)
			{
				A_4 = new Size(A_4.Width + 7, A_4.Height + 4);
			}
			int num = A_4.Width;
			int num2 = A_4.Height;
			if (A_5.Height > num2)
			{
				num2 = A_5.Height;
			}
			if (A_5.Width > num)
			{
				num = A_5.Width;
			}
			num += 3;
			num2 += 2;
			switch (textImageRelation)
			{
			case TextImageRelation.ImageAboveText:
				A_1.a = new Rectangle(A_2, A_3, num, A_4.Height);
				A_1.b = new Rectangle(A_2, A_3 + A_4.Height, num, A_5.Height);
				A_1.c = new Rectangle(A_2, A_3, num, A_4.Height + A_5.Height);
				break;
			case TextImageRelation.ImageBeforeText:
				A_1.a = new Rectangle(A_2, A_3, A_4.Width, num2);
				if (!A_4.IsEmpty)
				{
					A_1.b = new Rectangle(A_2 + A_4.Width - 2, A_3, A_5.Width, num2);
				}
				else
				{
					A_1.b = new Rectangle(A_2, A_3, A_5.Width, num2);
				}
				A_1.c = new Rectangle(A_2, A_3, A_4.Width + A_5.Width, num2);
				break;
			case TextImageRelation.Overlay:
				A_1.a = new Rectangle(A_2, A_3, num, num2);
				A_1.b = new Rectangle(A_2, A_3, num, num2);
				A_1.c = new Rectangle(A_2, A_3, num, num2);
				break;
			case TextImageRelation.TextAboveImage:
				A_1.b = new Rectangle(A_2, A_3, num, A_5.Height);
				A_1.a = new Rectangle(A_2, A_3 + A_5.Height, num, A_4.Height);
				A_1.c = new Rectangle(A_2, A_3, num, A_4.Height + A_5.Height);
				break;
			case TextImageRelation.TextBeforeImage:
				A_1.b = new Rectangle(A_2, A_3, A_5.Width, num2);
				A_1.a = new Rectangle(A_2 + A_5.Width, A_3, A_4.Width, num2);
				A_1.c = new Rectangle(A_2, A_3, A_4.Width + A_5.Width, num2);
				break;
			}
			if (!A_4.IsEmpty)
			{
				this.a(A_1, uicommand.N(), new Size(A_4.Width - 7, A_4.Height - 4));
			}
		}

		// Token: 0x06000B89 RID: 2953 RVA: 0x00039D14 File Offset: 0x00037F14
		internal Size a(Graphics A_1, JNSE A_2, int A_3, int A_4, JNSBW A_5, UIFormatStyle A_6)
		{
			int num = A_3;
			return this.a(A_1, A_2, ref num, ref num, A_4, CommandAlignment.Near, A_5, A_6);
		}

		// Token: 0x06000B8A RID: 2954 RVA: 0x00039D38 File Offset: 0x00037F38
		internal Size a(Graphics A_1, JNSE A_2, ref int A_3, ref int A_4, int A_5, CommandAlignment A_6, JNSBW A_7, UIFormatStyle A_8)
		{
			UICommand uicommand = A_2.a;
			CommandStyle commandStyle = this.d(uicommand);
			bool flag = A_6 == CommandAlignment.Near;
			int num = A_3;
			if (!flag)
			{
				num = A_4;
			}
			if (uicommand.ag())
			{
				A_2.b(false);
				A_2.c = new Rectangle(A_5, num, 0, 6);
			}
			else
			{
				Size a_ = Size.Empty;
				Size a_2 = Size.Empty;
				if (commandStyle != CommandStyle.Text)
				{
					if (uicommand.q() != null)
					{
						a_ = this.b(this.C(), uicommand);
					}
					else
					{
						Image image = this.b(uicommand);
						if (image != null)
						{
							A_2.a = image;
							a_ = this.b(this.C(), uicommand);
						}
					}
				}
				if (commandStyle != CommandStyle.Image && uicommand.p().Length > 0)
				{
					Font a_3 = A_8.a(this.Font);
					a_2 = A_7.a(A_1, uicommand.p(), a_3, 0).ToSize();
					if (this.a == CommandBarType.Menu && (commandStyle == CommandStyle.Text || (a_.IsEmpty && commandStyle == CommandStyle.TextImage)))
					{
						a_2.Height += 6;
					}
					a_2.Height++;
					a_2.Width += 4;
				}
				this.a(A_2, A_5, num, a_, a_2);
			}
			int num2 = A_2.c.Width;
			int num3 = A_2.c.Height;
			if (!uicommand.ag())
			{
				int num4 = 20;
				int num5 = 20;
				if (this.t() && !this.w())
				{
					num5 = 19;
				}
				if (num2 < num4)
				{
					num2 = num4;
				}
				if (num3 < num5)
				{
					num3 = num5;
				}
			}
			if (uicommand.IsParent && this.a == CommandBarType.ToolBar)
			{
				if (this.h && !this.w())
				{
					A_2.a = new Rectangle(A_5 + num2, num, 14, num3);
					num2 += 14;
				}
				else
				{
					A_2.a = new Rectangle(A_5 + num2, num, 11, num3);
					num2 += 11;
				}
			}
			if (!uicommand.O().IsEmpty)
			{
				num2 = uicommand.Size.Width;
				num3 = uicommand.Size.Height;
			}
			A_2.c = new Rectangle(A_2.c.X, A_2.c.Y, num2, num3);
			if (flag)
			{
				A_3 += num3;
			}
			else
			{
				A_4 -= num3;
				A_2.c.Y = A_2.c.Y - num3;
				if (!A_2.b.IsEmpty)
				{
					A_2.b.Y = A_2.b.Y - num3;
				}
				if (!A_2.a.IsEmpty)
				{
					A_2.a.Y = A_2.a.Y - num3;
				}
				if (!A_2.a.IsEmpty)
				{
					A_2.a.Y = A_2.a.Y - num3;
				}
			}
			return new Size(num2, num3);
		}

		// Token: 0x06000B8B RID: 2955 RVA: 0x0003A004 File Offset: 0x00038204
		internal Size b(Graphics A_1, JNSE A_2, int A_3, int A_4, JNSBW A_5, UIFormatStyle A_6)
		{
			int num = A_3;
			return this.b(A_1, A_2, ref num, ref num, A_4, CommandAlignment.Near, A_5, A_6);
		}

		// Token: 0x06000B8C RID: 2956 RVA: 0x0003A028 File Offset: 0x00038228
		internal Size b(Graphics A_1, JNSE A_2, ref int A_3, ref int A_4, int A_5, CommandAlignment A_6, JNSBW A_7, UIFormatStyle A_8)
		{
			UICommand uicommand = A_2.a;
			CommandStyle commandStyle = this.d(uicommand);
			bool flag = A_6 == CommandAlignment.Near;
			int num = A_3;
			if (!flag)
			{
				num = A_4;
			}
			if (uicommand.ag())
			{
				A_2.b(false);
				A_2.c = new Rectangle(num, A_5, 6, 0);
			}
			else
			{
				Size a_ = Size.Empty;
				Size a_2 = Size.Empty;
				if (!uicommand.Y() || uicommand.ai())
				{
					if (commandStyle != CommandStyle.Text)
					{
						if (uicommand.q() != null)
						{
							a_ = this.b(this.C(), uicommand);
						}
						else
						{
							Image image = this.b(uicommand);
							if (image != null)
							{
								A_2.a = image;
								a_ = this.b(this.C(), uicommand);
							}
						}
					}
					if (commandStyle != CommandStyle.Image && uicommand.p().Length > 0)
					{
						Font a_3 = A_8.a(this.Font);
						a_2 = A_7.a(A_1, uicommand.p(), a_3, 0).ToSize();
						if (this.a == CommandBarType.Menu && (commandStyle == CommandStyle.Text || (a_.IsEmpty && commandStyle == CommandStyle.TextImage)))
						{
							a_2.Width += 5;
						}
						a_2.Width += 4;
						a_2.Height += 4;
					}
					this.b(A_2, num, A_5, a_, a_2);
				}
			}
			int num2 = A_2.c.Width;
			int num3 = A_2.c.Height;
			if (uicommand.Y())
			{
				A_2.d = true;
				this.a(A_1, uicommand.Control);
				if (num2 == 0)
				{
					num2 += uicommand.Control.Width + 2;
				}
				else
				{
					num2 += uicommand.Control.Width;
				}
				int num4 = uicommand.Control.Height + 2;
				if (num4 > num3)
				{
					num3 = num4;
				}
				A_2.c = new Rectangle(num, A_5, num2, num3);
			}
			if (!uicommand.ag())
			{
				int num5 = 19;
				int num6 = 19;
				if (this.t() && !this.w())
				{
					num6 = 19;
				}
				if (num2 < num5)
				{
					num2 = num5;
				}
				if (num3 < num6)
				{
					num3 = num6;
				}
			}
			if (uicommand.IsParent && this.a == CommandBarType.ToolBar)
			{
				if (this.h && !this.w())
				{
					A_2.a = new Rectangle(num + num2, A_5, 14, num3);
					num2 += 14;
				}
				else
				{
					A_2.a = new Rectangle(num + num2, A_5, 11, num3);
					num2 += 11;
				}
			}
			if (!uicommand.O().IsEmpty)
			{
				num2 = uicommand.Size.Width;
				num3 = uicommand.Size.Height;
			}
			A_2.c = new Rectangle(A_2.c.X, A_2.c.Y, num2, num3);
			if (flag)
			{
				A_3 += num2;
			}
			else
			{
				A_4 -= num2;
				A_2.c.X = A_2.c.X - num2;
				if (!A_2.b.IsEmpty)
				{
					A_2.b.X = A_2.b.X - num2;
				}
				if (!A_2.a.IsEmpty)
				{
					A_2.a.X = A_2.a.X - num2;
				}
				if (!A_2.a.IsEmpty)
				{
					A_2.a.X = A_2.a.X - num2;
				}
			}
			return new Size(num2, num3);
		}

		// Token: 0x06000B8D RID: 2957 RVA: 0x0003A378 File Offset: 0x00038578
		internal static void a(int A_0, ICollection A_1, TextAlign A_2)
		{
			foreach (object obj in A_1)
			{
				JNSE jnse = (JNSE)obj;
				if (jnse.a != null && jnse.a.ag())
				{
					jnse.c.Height = A_0 - 2;
				}
				int num = (A_0 - jnse.c.Height) / 2;
				JNSE jnse2 = jnse;
				jnse2.c.Y = jnse2.c.Y + num;
				if (jnse.d)
				{
					Control control = jnse.a.Control;
					int num2 = jnse.c.X + (jnse.c.Width - control.Width - 2);
					int y = jnse.c.Y + (jnse.c.Height - control.Height) / 2;
					Rectangle bounds = new Rectangle(num2, y, control.Width, control.Height);
					control.Bounds = bounds;
				}
				if (!jnse.a.Size.IsEmpty)
				{
					JNSE jnse3 = jnse;
					jnse3.a.Y = jnse3.a.Y + num;
				}
				if (!jnse.a.Size.IsEmpty)
				{
					JNSE jnse4 = jnse;
					jnse4.a.Y = jnse4.a.Y + num;
				}
				if (!jnse.b.Size.IsEmpty)
				{
					JNSE jnse5 = jnse;
					jnse5.b.Y = jnse5.b.Y + num;
				}
			}
		}

		// Token: 0x06000B8E RID: 2958 RVA: 0x0003A514 File Offset: 0x00038714
		private void b(int A_1, ICollection A_2, TextAlign A_3)
		{
			foreach (object obj in A_2)
			{
				JNSE jnse = (JNSE)obj;
				if (jnse.a != null && jnse.a.ag())
				{
					jnse.c.Width = A_1 - 2;
				}
				int num = (A_1 - jnse.c.Width) / 2;
				JNSE jnse2 = jnse;
				jnse2.c.X = jnse2.c.X + num;
				if (!jnse.a.Size.IsEmpty)
				{
					JNSE jnse3 = jnse;
					jnse3.a.X = jnse3.a.X + num;
				}
				if (!jnse.a.Size.IsEmpty)
				{
					JNSE jnse4 = jnse;
					jnse4.a.X = jnse4.a.X + num;
				}
				if (!jnse.b.Size.IsEmpty)
				{
					JNSE jnse5 = jnse;
					jnse5.b.X = jnse5.b.X + num;
				}
			}
		}

		// Token: 0x06000B8F RID: 2959 RVA: 0x0003A62C File Offset: 0x0003882C
		internal UIPopupSettings c(UICommand A_1)
		{
			UIPopupSettings uipopupSettings = this.CommandManager.a(this.D());
			uipopupSettings = uipopupSettings.a(this.PopupSettings, this.CommandsStateStyles);
			uipopupSettings = uipopupSettings.a(A_1.ad(), A_1.StateStyles);
			if (uipopupSettings.StateStyles.FormatStyle.ForeColor.IsEmpty)
			{
				uipopupSettings.StateStyles.FormatStyle.ForeColor = this.l();
			}
			return uipopupSettings;
		}

		// Token: 0x06000B90 RID: 2960 RVA: 0x0003A6A4 File Offset: 0x000388A4
		internal UIFormatStyle a(UIStateStyles A_1, bool A_2, bool A_3, bool A_4, bool A_5)
		{
			if (!base.Enabled)
			{
				A_4 = false;
			}
			UIFormatStyle uiformatStyle = new UIFormatStyle(A_1.FormatStyle);
			if (!A_4)
			{
				uiformatStyle = uiformatStyle.a(A_1.DisabledFormatStyle);
			}
			else if (A_3 && A_2 && A_5)
			{
				uiformatStyle = uiformatStyle.a(A_1.PressedFormatStyle);
			}
			else if (A_3)
			{
				uiformatStyle = uiformatStyle.a(A_1.SelectedFormatStyle);
			}
			else if (A_2)
			{
				uiformatStyle = uiformatStyle.a(A_1.HotFormatStyle);
			}
			if (uiformatStyle.ForeColor.IsEmpty)
			{
				uiformatStyle.ForeColor = this.l();
			}
			return uiformatStyle;
		}

		// Token: 0x06000B91 RID: 2961 RVA: 0x0003A734 File Offset: 0x00038934
		private CommandStyle d(UICommand A_1)
		{
			if (A_1.J() != CommandStyle.Default)
			{
				return A_1.J();
			}
			if (this.a != CommandStyle.Default)
			{
				return this.a;
			}
			if (this.a.CommandsStyle != CommandStyle.Default)
			{
				return this.a.CommandsStyle;
			}
			if (this.a == CommandBarType.Menu)
			{
				return CommandStyle.Text;
			}
			return CommandStyle.TextImage;
		}

		// Token: 0x06000B92 RID: 2962 RVA: 0x0003A784 File Offset: 0x00038984
		internal UIStateStyles Y()
		{
			if (this.CommandManager == null)
			{
				return new UIStateStyles(this.CommandsStateStyles);
			}
			UIStateStyles uistateStyles = this.CommandManager.b(this.D());
			uistateStyles = uistateStyles.a(this.CommandsStateStyles);
			if (this.a == CommandBarType.Menu)
			{
				Office2007ColorScheme office2007ColorScheme = this.E();
				if (office2007ColorScheme == Office2007ColorScheme.Default)
				{
					office2007ColorScheme = JNSBD.a(VisualStyleManager.DefaultOffice2007ColorScheme);
				}
				if (office2007ColorScheme == Office2007ColorScheme.Black && this.D() == VisualStyle.Office2007)
				{
					uistateStyles.FormatStyle.ForeColor = Color.White;
					uistateStyles.HotFormatStyle.ForeColor = Color.Black;
					uistateStyles.SelectedFormatStyle.ForeColor = Color.Black;
					uistateStyles.PressedFormatStyle.ForeColor = Color.Black;
				}
			}
			return uistateStyles;
		}

		// Token: 0x06000B93 RID: 2963 RVA: 0x0003A830 File Offset: 0x00038A30
		internal void Z()
		{
			this.f(false);
		}

		// Token: 0x06000B94 RID: 2964 RVA: 0x0003A83C File Offset: 0x00038A3C
		internal void f(bool A_1)
		{
			if (!base.IsHandleCreated || this.a == null)
			{
				return;
			}
			Graphics graphics = base.CreateGraphics();
			JNSBW jnsbw = this.av();
			UIStateStyles a_ = this.Y();
			this.b(graphics, jnsbw, a_, A_1);
			jnsbw.c();
			graphics.Dispose();
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06000B95 RID: 2965 RVA: 0x0003A887 File Offset: 0x00038A87
		// (set) Token: 0x06000B96 RID: 2966 RVA: 0x0003A890 File Offset: 0x00038A90
		public new Point Location
		{
			get
			{
				return base.Location;
			}
			set
			{
				if (base.Location != value)
				{
					if (this.L() != null && !this.a())
					{
						if (this.I())
						{
							this.e(value.X);
						}
						else
						{
							this.d(value.Y);
						}
						this.d(this.Location);
						return;
					}
					base.Location = value;
					if (this.a != BarsDockStyle.Floating)
					{
						this.d(this.Location);
					}
				}
			}
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x06000B97 RID: 2967 RVA: 0x0003A908 File Offset: 0x00038B08
		// (set) Token: 0x06000B98 RID: 2968 RVA: 0x0003A910 File Offset: 0x00038B10
		[DefaultValue(-1)]
		[Description("Indicates the relative row position of the toolbar when it is merged.")]
		public int MergeRowOrder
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

		// Token: 0x06000B99 RID: 2969 RVA: 0x0003A919 File Offset: 0x00038B19
		internal Point aa()
		{
			return this.c;
		}

		// Token: 0x06000B9A RID: 2970 RVA: 0x0003A921 File Offset: 0x00038B21
		internal void a(Point A_1)
		{
			this.c = A_1;
		}

		// Token: 0x06000B9B RID: 2971 RVA: 0x0003A92A File Offset: 0x00038B2A
		internal int ab()
		{
			return this.c;
		}

		// Token: 0x06000B9C RID: 2972 RVA: 0x0003A932 File Offset: 0x00038B32
		internal void a(int A_1)
		{
			this.c = A_1;
		}

		// Token: 0x06000B9D RID: 2973 RVA: 0x0003A93B File Offset: 0x00038B3B
		internal BarsDockStyle ac()
		{
			return this.b;
		}

		// Token: 0x06000B9E RID: 2974 RVA: 0x0003A943 File Offset: 0x00038B43
		internal void a(BarsDockStyle A_1)
		{
			this.b = A_1;
		}

		// Token: 0x06000B9F RID: 2975 RVA: 0x0003A94C File Offset: 0x00038B4C
		internal Point ad()
		{
			return this.d;
		}

		// Token: 0x06000BA0 RID: 2976 RVA: 0x0003A954 File Offset: 0x00038B54
		internal void b(Point A_1)
		{
			this.d = A_1;
		}

		// Token: 0x06000BA1 RID: 2977 RVA: 0x0003A960 File Offset: 0x00038B60
		internal void ae()
		{
			switch (this.ac())
			{
			case BarsDockStyle.Left:
				this.CommandManager.LeftRebar.b(this);
				return;
			case BarsDockStyle.Top:
				this.CommandManager.TopRebar.b(this);
				return;
			case BarsDockStyle.Bottom:
				this.CommandManager.BottomRebar.b(this);
				return;
			case BarsDockStyle.Right:
				this.CommandManager.RightRebar.b(this);
				return;
			default:
				return;
			}
		}

		// Token: 0x06000BA2 RID: 2978 RVA: 0x0003A9D4 File Offset: 0x00038BD4
		internal void af()
		{
			if (!this.a)
			{
				if (this.c != -1)
				{
					this.ae();
				}
				this.b = this.DockStyle;
				this.d = this.Location;
				this.c = this.M().b(this, this.L().a());
			}
		}

		// Token: 0x06000BA3 RID: 2979 RVA: 0x0003AA30 File Offset: 0x00038C30
		internal void ag()
		{
			this.n = true;
			this.DockStyle = this.b;
			if (this.a != null)
			{
				this.M().a(this.L(), this.c, this);
				this.Location = this.ad();
				this.n = false;
				this.ae();
				this.c = -1;
				this.b = BarsDockStyle.Top;
				this.d = Point.Empty;
			}
		}

		// Token: 0x06000BA4 RID: 2980 RVA: 0x0003AAA4 File Offset: 0x00038CA4
		internal void b(int A_1)
		{
			if (this.M() != null)
			{
				if (A_1 > this.M().m().Count)
				{
					A_1 = this.M().m().Count;
				}
				if (A_1 < 0)
				{
					A_1 = 0;
				}
				this.e = A_1;
				if (this.M().m().Count > A_1)
				{
					JNST jnst = (JNST)this.M().m()[A_1];
					if (!jnst.a(this))
					{
						this.M().a(this.L(), A_1);
						return;
					}
				}
				if (this.L() != null)
				{
					this.L().a().Remove(this);
				}
				if (A_1 >= this.M().m().Count)
				{
					this.M().a(this);
				}
				else
				{
					JNST jnst2 = (JNST)this.a.m()[A_1];
					jnst2.a().Add(this);
				}
			}
			if (this.L() != null && this.L().a().Count > 1)
			{
				if (this.I())
				{
					this.e(this.ai().X);
					return;
				}
				this.e(this.ai().Y);
			}
		}

		// Token: 0x06000BA5 RID: 2981 RVA: 0x0003ABDE File Offset: 0x00038DDE
		internal int ah()
		{
			return this.d;
		}

		// Token: 0x06000BA6 RID: 2982 RVA: 0x0003ABE6 File Offset: 0x00038DE6
		internal void c(int A_1)
		{
			this.d = A_1;
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x06000BA7 RID: 2983 RVA: 0x0003ABEF File Offset: 0x00038DEF
		// (set) Token: 0x06000BA8 RID: 2984 RVA: 0x0003AC0C File Offset: 0x00038E0C
		[Localizable(true)]
		[Description("Specifies the index value of the row that contains the control in UIRebar.")]
		[DefaultValue(-1)]
		public int RowIndex
		{
			get
			{
				if (this.L() != null)
				{
					return this.L().a();
				}
				return this.e;
			}
			set
			{
				if (this.RowIndex != value || this.o)
				{
					this.o = false;
					if (value < 0)
					{
						value = 0;
					}
					if (this.a != null && this.a.a())
					{
						this.a.a().Remove(this);
					}
					this.e = value;
					if (this.f)
					{
						return;
					}
					if (this.M() != null)
					{
						if (this.e > this.M().m().Count)
						{
							this.e = this.M().m().Count;
						}
						bool flag = this.L() != null && this.L().a().Count <= 1;
						if (flag)
						{
							if (this.M().m().Count > this.e)
							{
								JNST jnst = (JNST)this.M().m()[this.e];
								if (!jnst.a(this))
								{
									if (this.e > this.RowIndex)
									{
										this.M().a(this.L(), this.e);
										return;
									}
									flag = false;
								}
							}
							if (this.e > 0 && this.L() != null && this.L().a() <= this.e)
							{
								this.e--;
							}
						}
						if (this.L() != null)
						{
							this.L().a().Remove(this);
						}
						if (!flag || this.M().m().Count == 0)
						{
							this.M().a(this);
						}
						else
						{
							if (this.e >= this.M().m().Count)
							{
								this.M().a(this);
								return;
							}
							JNST jnst2 = (JNST)this.a.m()[this.e];
							jnst2.a().Add(this);
						}
					}
					if (this.L() != null && this.ai().IsEmpty)
					{
						this.c(this.Location);
						return;
					}
				}
				else if (this.f)
				{
					this.e = value;
				}
			}
		}

		// Token: 0x06000BA9 RID: 2985 RVA: 0x0003AE28 File Offset: 0x00039028
		internal void c(Point A_1)
		{
			if (A_1 == this.e || (this.CommandManager != null && this.CommandManager.q))
			{
				return;
			}
			if (this.a != null && this.a.j())
			{
				return;
			}
			if (this.L() != null)
			{
				if (this.L().a())
				{
					return;
				}
				if (this.I())
				{
					if (A_1.X < this.e.X)
					{
						using (IEnumerator enumerator = this.L().a().GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								object obj = enumerator.Current;
								UICommandBar uicommandBar = (UICommandBar)obj;
								if (uicommandBar != this && uicommandBar.e == this.e && uicommandBar.ai().X == A_1.X)
								{
									uicommandBar.e = new Point(uicommandBar.ai().X + 1, uicommandBar.ai().Y);
								}
							}
							goto IL_339;
						}
					}
					using (IEnumerator enumerator2 = this.L().a().GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							object obj2 = enumerator2.Current;
							UICommandBar uicommandBar2 = (UICommandBar)obj2;
							if (uicommandBar2 != this && uicommandBar2.e == this.e && uicommandBar2.ai().X == A_1.X)
							{
								if (uicommandBar2.ai().X == 0)
								{
									this.Location = new Point(uicommandBar2.Right, A_1.Y);
									return;
								}
								uicommandBar2.e = new Point(uicommandBar2.ai().X - 1, uicommandBar2.ai().Y);
							}
						}
						goto IL_339;
					}
				}
				if (A_1.Y < this.e.Y)
				{
					using (IEnumerator enumerator3 = this.L().a().GetEnumerator())
					{
						while (enumerator3.MoveNext())
						{
							object obj3 = enumerator3.Current;
							UICommandBar uicommandBar3 = (UICommandBar)obj3;
							if (uicommandBar3 != this && uicommandBar3.ai().Y == A_1.Y)
							{
								uicommandBar3.e = new Point(uicommandBar3.ai().X, uicommandBar3.ai().Y + 1);
							}
						}
						goto IL_339;
					}
				}
				foreach (object obj4 in this.L().a())
				{
					UICommandBar uicommandBar4 = (UICommandBar)obj4;
					if (uicommandBar4 != this && uicommandBar4.ai().Y == A_1.Y)
					{
						if (uicommandBar4.ai().Y == 0)
						{
							this.Location = new Point(A_1.X, A_1.Y + 1);
							return;
						}
						uicommandBar4.e = new Point(uicommandBar4.ai().X, uicommandBar4.ai().Y - 1);
					}
				}
			}
			IL_339:
			this.e = A_1;
		}

		// Token: 0x06000BAA RID: 2986 RVA: 0x0003B1AC File Offset: 0x000393AC
		internal Point ai()
		{
			return this.e;
		}

		// Token: 0x06000BAB RID: 2987 RVA: 0x0003B1B4 File Offset: 0x000393B4
		internal void d(Point A_1)
		{
			if (this.e != A_1)
			{
				this.c(A_1);
			}
		}

		// Token: 0x06000BAC RID: 2988 RVA: 0x0003B1CC File Offset: 0x000393CC
		internal bool aj()
		{
			if (this.j)
			{
				return this.e.X != this.Location.X;
			}
			return this.e.Y != this.Location.Y;
		}

		// Token: 0x06000BAD RID: 2989 RVA: 0x0003B220 File Offset: 0x00039420
		internal int ak()
		{
			if (this.K() != null)
			{
				if (24 > this.f)
				{
					return 24;
				}
				return this.f;
			}
			else
			{
				int num = 0;
				if (!this.u() || this.L() == null)
				{
					if (this.a != null)
					{
						if (this.j)
						{
							num += this.a.c.Width;
						}
						else
						{
							num += this.a.c.Height;
						}
					}
					if (this.a != null && this.a.Count > 0)
					{
						JNSD jnsd = this.a.a(0);
						if (this.j)
						{
							num += jnsd.c.Width;
						}
						else
						{
							num += jnsd.c.Height;
						}
					}
					else
					{
						num += 26;
					}
					if (this.e != null || this.a.Count > 1)
					{
						if (this.t() && !this.w())
						{
							num += 17;
						}
						else
						{
							num += 13;
						}
					}
					num += 2;
					if (this.L() != null)
					{
						if (this.j)
						{
							if (this.L().a.Width < num)
							{
								return this.L().a.Width;
							}
						}
						else if (this.L().a.Height < num)
						{
							return this.L().a.Height;
						}
					}
					return num;
				}
				if (this.j)
				{
					num = this.L().a.Width;
				}
				else
				{
					num = this.L().a.Height;
				}
				if (num == 0)
				{
					return 26;
				}
				return num;
			}
		}

		// Token: 0x06000BAE RID: 2990 RVA: 0x0003B3A8 File Offset: 0x000395A8
		internal void d(int A_1)
		{
			if (this.L() == null)
			{
				return;
			}
			if (A_1 < 0)
			{
				int num = base.Height + (this.Location.Y + A_1);
				if (num > this.al())
				{
					num = this.al();
				}
				if (num < this.ak())
				{
					num = this.ak();
				}
				base.Height = num;
				if (this.Location.X == 0)
				{
					return;
				}
			}
			int num2 = this.L().b(this);
			if (A_1 < num2)
			{
				A_1 = num2;
			}
			else
			{
				int num3 = this.L().c(this);
				if (A_1 > num3)
				{
					A_1 = num3;
				}
			}
			int num4 = A_1 - this.Location.Y;
			if (num4 < 0 && !this.t && this.L().h())
			{
				int num5 = base.Height - num4;
				if (num5 > this.al())
				{
					num5 = this.g;
				}
				if (num5 < this.ak())
				{
					num5 = this.ak();
				}
				if (A_1 + num5 <= this.L().a.Bottom)
				{
					base.Height = num5;
				}
			}
			int num6 = this.L().e(this);
			if (A_1 + base.Height > num6)
			{
				if (this.L().f(this) > num6 - A_1)
				{
					base.Height = this.L().f(this);
				}
				else
				{
					base.Height = num6 - A_1;
				}
			}
			base.Location = new Point(this.Location.X, A_1);
			this.L().b(this, num4);
		}

		// Token: 0x06000BAF RID: 2991 RVA: 0x0003B52C File Offset: 0x0003972C
		internal void e(int A_1)
		{
			if (this.L() == null || this.a() || this.L().a.Width <= 0)
			{
				return;
			}
			if (this.CommandManager != null && this.CommandManager.h)
			{
				base.Location = new Point(A_1, this.Location.Y);
				return;
			}
			if (A_1 < 0)
			{
				int num = base.Width + (this.Location.X + A_1);
				if (num > this.al())
				{
					num = this.al();
				}
				if (num < this.ak())
				{
					num = this.ak();
				}
				base.Width = num;
				if (this.Location.X == 0)
				{
					return;
				}
			}
			int num2 = this.L().a(this);
			if (A_1 < num2)
			{
				A_1 = num2;
			}
			else
			{
				int num3 = this.L().d(this);
				if (A_1 > num3 && num3 >= num2)
				{
					A_1 = num3;
				}
			}
			int num4 = A_1 - this.Location.X;
			if (this.p)
			{
				num4 = 0;
			}
			if (num4 < 0 && !this.t && this.L().h())
			{
				int num5 = base.Width - num4;
				if (num5 > this.al())
				{
					num5 = this.g;
				}
				if (num5 < this.ak())
				{
					num5 = this.ak();
				}
				if (A_1 + num5 <= this.L().a.Right && base.Width != num5)
				{
					base.Width = num5;
					if (this.L() != null)
					{
						this.L().a();
					}
				}
			}
			int num6 = this.L().e(this);
			if (A_1 + base.Width > num6)
			{
				int num7;
				if (this.L().f(this) > num6 - A_1)
				{
					num7 = this.L().f(this);
				}
				else
				{
					num7 = num6 - A_1;
				}
				if (num7 < this.ak())
				{
					num7 = this.ak();
				}
				if (base.Width != num7)
				{
					base.Width = num7;
					if (this.L() != null)
					{
						this.L().a();
					}
				}
			}
			base.Location = new Point(A_1, this.Location.Y);
			this.L().a(this, num4);
		}

		// Token: 0x06000BB0 RID: 2992 RVA: 0x0003B75A File Offset: 0x0003995A
		internal int al()
		{
			return this.g;
		}

		// Token: 0x06000BB1 RID: 2993 RVA: 0x0003B762 File Offset: 0x00039962
		internal void f(int A_1)
		{
			if (this.g != A_1)
			{
				this.g = A_1;
				if (this.a != null)
				{
					this.L().a();
				}
			}
		}

		// Token: 0x06000BB2 RID: 2994 RVA: 0x0003B787 File Offset: 0x00039987
		internal int am()
		{
			if (this.a != null)
			{
				return this.a.d();
			}
			return this.h;
		}

		// Token: 0x06000BB3 RID: 2995 RVA: 0x0003B7A3 File Offset: 0x000399A3
		internal void g(int A_1)
		{
			if (this.h != A_1)
			{
				this.h = A_1;
				if (this.M() != null)
				{
					this.M().u();
				}
			}
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06000BB4 RID: 2996 RVA: 0x0003B7C8 File Offset: 0x000399C8
		// (set) Token: 0x06000BB5 RID: 2997 RVA: 0x0003B7D0 File Offset: 0x000399D0
		[DefaultValue(false)]
		[Description("Indicates whether the user can rename this CommandBar using the Customize Form")]
		[Localizable(true)]
		public bool AllowRename
		{
			get
			{
				return this.q;
			}
			set
			{
				this.q = value;
			}
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06000BB6 RID: 2998 RVA: 0x0003B7D9 File Offset: 0x000399D9
		// (set) Token: 0x06000BB7 RID: 2999 RVA: 0x0003B7E1 File Offset: 0x000399E1
		[DefaultValue(false)]
		[Localizable(true)]
		[Description("Indicates whether the user can delete this CommandBar using the Customize Form")]
		public bool AllowDelete
		{
			get
			{
				return this.r;
			}
			set
			{
				this.r = value;
			}
		}

		// Token: 0x06000BB8 RID: 3000 RVA: 0x0003B7EC File Offset: 0x000399EC
		private UICommand an()
		{
			this.c = new UICommand();
			if (this.CommandManager.z().ActiveMdiChild != null)
			{
				this.c.Icon = new Icon(this.CommandManager.z().ActiveMdiChild.Icon, 16, 16);
			}
			else
			{
				this.c.Icon = new Icon(this.CommandManager.z().Icon, 16, 16);
			}
			this.c.CommandStyle = CommandStyle.Image;
			string text = this.a.BuiltInTexts[CommandsBuiltInText.Restore];
			UICommand uicommand = new UICommand(new UICommand(global::a.a("ᒻᓎᓜᓝᓘᓛᓎ"), text)
			{
				Image = JNSBD.a(JNSAC.C())
			});
			uicommand.Click += this.b;
			this.c.Commands.Add(uicommand);
			string text2 = this.a.BuiltInTexts[CommandsBuiltInText.Move];
			UICommand command = new UICommand(new UICommand(global::a.a("ᒶᓘᓟᓎ"), text2)
			{
				Enabled = InheritableBoolean.False
			});
			this.c.Commands.Add(command);
			string text3 = this.a.BuiltInTexts[CommandsBuiltInText.Size];
			UICommand command2 = new UICommand(new UICommand(global::a.a("ᒼᓒᓣᓎ"), text3)
			{
				Enabled = InheritableBoolean.False
			});
			this.c.Commands.Add(command2);
			string text4 = this.a.BuiltInTexts[CommandsBuiltInText.Minimize];
			UICommand uicommand2 = new UICommand(new UICommand(global::a.a("ᒶᓒᓗᓒᓖᓒᓣᓎ"), text4)
			{
				Image = JNSBD.a(JNSAC.y())
			});
			uicommand2.Click += this.b;
			this.c.Commands.Add(uicommand2);
			string text5 = this.a.BuiltInTexts[CommandsBuiltInText.Maximize];
			UICommand command3 = new UICommand(new UICommand(global::a.a("ᒶᓊᓡᓒᓖᓒᓣᓎ"), text5)
			{
				Enabled = InheritableBoolean.False
			});
			this.c.Commands.Add(command3);
			this.c.Commands.Add(new UICommand(global::a.a("ᒼᓎᓙᓊᓛᓊᓝᓘᓛ"), global::a.a(""), CommandType.Separator));
			string text6 = this.a.BuiltInTexts[CommandsBuiltInText.Close];
			UICommand uicommand3 = new UICommand(new UICommand(global::a.a("ᒬᓕᓘᓜᓎ"), text6, -1, Shortcut.CtrlF4)
			{
				Image = JNSBD.a(JNSAC.i())
			});
			uicommand3.Click += this.b;
			this.c.Commands.Add(uicommand3);
			return this.c;
		}

		// Token: 0x06000BB9 RID: 3001 RVA: 0x0003BA9C File Offset: 0x00039C9C
		private void b(object A_1, CommandEventArgs A_2)
		{
			this.c = false;
			this.a(null);
			string key;
			if ((key = A_2.Command.Key) != null)
			{
				if (key == global::a.a("ᒻᓎᓜᓝᓘᓛᓎ"))
				{
					this.aI();
					return;
				}
				if (key == global::a.a("ᒶᓒᓗᓒᓖᓒᓣᓎ"))
				{
					this.aJ();
					return;
				}
				if (!(key == global::a.a("ᒬᓕᓘᓜᓎ")))
				{
					return;
				}
				this.aH();
			}
		}

		// Token: 0x06000BBA RID: 3002 RVA: 0x0003BB14 File Offset: 0x00039D14
		private void a(Graphics A_1, JNSBW A_2, UIStateStyles A_3)
		{
			this.a.Clear();
			ArrayList arrayList = new ArrayList();
			this.e = null;
			this.f = 0;
			JNSCK jnsck = new JNSCK();
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5 = base.ClientRectangle.Left;
			int num6 = base.ClientRectangle.Top;
			bool flag = true;
			if (this.a == null)
			{
				if (this.a == null)
				{
					return;
				}
				if (this.I())
				{
					num5++;
				}
				else
				{
					flag = false;
					num6++;
				}
			}
			if (this.r() && this.a == null)
			{
				if (this.a == null)
				{
					this.a = new JNSD(this);
				}
				if (flag)
				{
					this.a.c = new Rectangle(num5, num6, 8, base.ClientRectangle.Height - 2);
					num5 += 8;
				}
				else
				{
					this.a.c = new Rectangle(num5, num6, base.ClientRectangle.Width - 2, 8);
					num6 += 8;
				}
			}
			else
			{
				this.a = null;
			}
			if (this.n() && this.a == null)
			{
				if (this.t() && !this.w())
				{
					num4 = 17;
				}
				else
				{
					num4 = 13;
					ImageList imageList = this.a(this.C(), null);
					if (imageList != null)
					{
						num4 = imageList.ImageSize.Width / 2 + 5;
					}
				}
				if (this.e == null)
				{
					this.e = new JNSE(this.q(), global::a.a(""));
					this.e.a = this;
				}
			}
			else
			{
				this.e = null;
			}
			UIFormatStyle formatStyle = A_3.FormatStyle;
			if (this.aK() && this.b != null && this.b.ControlBox)
			{
				num3 += 51;
				if (this.a == null)
				{
					this.a = new JNSF(this);
				}
				if (flag)
				{
					this.a.c = new Rectangle(0, 0, num3, 20);
				}
				else
				{
					this.a.c = new Rectangle(0, 0, 20, num3);
				}
				UICommand command = this.an();
				JNSE jnse = new JNSE(command, global::a.a(""));
				this.a.a(jnse);
				View view = this.b;
				this.b = View.SmallIcons;
				Size size;
				if (this.I())
				{
					size = this.b(A_1, jnse, num5, num6, A_2, formatStyle);
				}
				else
				{
					size = this.a(A_1, jnse, num6, num5, A_2, formatStyle);
				}
				this.b = view;
				JNSCK jnsck2 = new JNSCK();
				jnsck2.a().Add(jnse);
				if (flag)
				{
					jnsck.b = size.Height;
					jnsck.a = size.Width;
				}
				else
				{
					jnsck.b = size.Width;
					jnsck.a = size.Height;
				}
				arrayList.Add(jnsck2);
			}
			else
			{
				this.a = null;
			}
			if (this.a.Count > 0)
			{
				ArrayList arrayList2 = this.a.a();
				this.t = true;
				bool flag2 = false;
				foreach (object obj in arrayList2)
				{
					UICommand uicommand = (UICommand)obj;
					if (uicommand.ah())
					{
						if (uicommand.ag())
						{
							if (!flag2)
							{
								continue;
							}
							flag2 = false;
						}
						else
						{
							flag2 = true;
						}
						JNSE jnse2 = new JNSE(uicommand, uicommand.p());
						jnse2.b((uicommand.IsEnabled && base.Enabled) || this.CommandManager.q);
						UIFormatStyle uiformatStyle = formatStyle;
						if (!uicommand.ac().FormatStyle.a())
						{
							uiformatStyle = uiformatStyle.a(uicommand.ac().FormatStyle);
						}
						Size size2;
						if (flag)
						{
							size2 = this.b(A_1, jnse2, num5, num6, A_2, uiformatStyle);
							if (this.f < size2.Width)
							{
								this.f = size2.Width;
							}
						}
						else
						{
							size2 = this.a(A_1, jnse2, num6, num5, A_2, uiformatStyle);
							if (this.f < size2.Height)
							{
								this.f = size2.Height;
							}
						}
						if (uicommand.ag())
						{
							jnsck.b = num2;
							jnsck.a = num;
							arrayList.Add(jnsck);
							num = 0;
							num2 = 0;
							jnsck = new JNSCK();
						}
						if (flag)
						{
							num += size2.Width;
							num3 += size2.Width;
							if (size2.Height > num2)
							{
								num2 = size2.Height;
							}
						}
						else
						{
							num += size2.Height;
							num3 += size2.Height;
							if (size2.Width > num2)
							{
								num2 = size2.Width;
							}
						}
						jnse2.a(uicommand.IsParent);
						jnsck.a().Add(jnse2);
						this.a.a(jnse2);
						uiformatStyle.b();
					}
					else if (uicommand.Y())
					{
						this.e(uicommand);
					}
					formatStyle.b();
				}
				if (jnsck.a().Count > 0)
				{
					for (int i = jnsck.a().Count - 1; i >= 0; i--)
					{
						JNSE jnse3 = (JNSE)jnsck.a()[i];
						if (jnse3.a == null || !jnse3.a.ag())
						{
							break;
						}
						if (flag)
						{
							num3 -= jnse3.c.Width;
						}
						else
						{
							num3 -= jnse3.c.Height;
						}
						jnsck.a().Remove(jnse3);
					}
				}
				if (jnsck.a().Count > 0)
				{
					jnsck.b = num2;
					jnsck.a = num;
					arrayList.Add(jnsck);
				}
			}
			else
			{
				num3 = this.ak();
			}
			if (this.a != null)
			{
				JNSCK jnsck3 = new JNSCK();
				jnsck3.a().Add(this.a);
				jnsck3.a = 144;
				jnsck3.b = 18;
				arrayList.Add(jnsck3);
			}
			if (num3 < 63)
			{
				num3 = 63;
			}
			int num7;
			if (this.a != null)
			{
				num7 = this.FloatingSize.Width;
			}
			else
			{
				if (flag)
				{
					num7 = this.L().a.Width;
				}
				else
				{
					num7 = this.L().a.Height;
				}
				if (this.a != null)
				{
					num7 -= 9;
				}
				else
				{
					num7--;
				}
				num7 -= num4 + 1;
			}
			int num8;
			if (num7 > 0)
			{
				if (num7 < this.f)
				{
					num7 = this.f;
				}
				num8 = num3 / num7;
				if (num3 % num7 != 0 && arrayList.Count > 0 && this.Commands.Count > 0)
				{
					num8++;
				}
			}
			else
			{
				num7 = this.f;
				num8 = 1;
			}
			Size size3 = this.a(arrayList, num8, num3, num7, flag);
			if (size3.Height == 24)
			{
				size3 = this.a(arrayList, num8, num3, num7, flag);
			}
			if (this.a != null)
			{
				this.a = size3;
				this.i = num8;
			}
			if (flag)
			{
				this.g(size3.Height);
			}
			else
			{
				this.g(size3.Width);
			}
			this.Size = size3;
			if (this.a != null)
			{
				if (this.j)
				{
					this.a.c.Height = base.ClientRectangle.Height - 2;
				}
				else
				{
					this.a.c.Width = base.ClientRectangle.Width - 2;
				}
			}
			if (this.e != null)
			{
				if (flag)
				{
					if (this.w())
					{
						this.e.c = new Rectangle(base.ClientRectangle.Right - num4, num6, num4, this.am() - 2);
					}
					else
					{
						this.e.c = new Rectangle(base.ClientRectangle.Right - num4 - 2, num6 + 2, num4, this.am() - 4);
					}
				}
				else if (this.w())
				{
					this.e.c = new Rectangle(num5, base.ClientRectangle.Bottom - num4, this.am() - 2, num4);
				}
				else
				{
					this.e.c = new Rectangle(num5 + 2, base.ClientRectangle.Bottom - num4 - 2, this.am() - 4, num4);
				}
			}
			if (this.a != null)
			{
				Rectangle clientRectangle = base.ClientRectangle;
				if (this.e != null)
				{
					if (flag)
					{
						clientRectangle.Width -= num4 + 1;
					}
					else
					{
						clientRectangle.Height -= num4 + 1;
					}
				}
				if (this.a != null)
				{
					this.a.a(clientRectangle, flag, 11);
				}
				else
				{
					this.a.a(clientRectangle, flag, 2);
				}
			}
			this.f(num3);
		}

		// Token: 0x06000BBB RID: 3003 RVA: 0x0003C410 File Offset: 0x0003A610
		private bool a(int A_1, int A_2, int A_3, int A_4, int A_5)
		{
			if (A_1 >= A_3)
			{
				return true;
			}
			float num = (float)A_1 / (float)A_3;
			A_2 -= A_1 + (A_5 - A_3);
			return num >= (float)A_2 / (float)A_3 && A_4 > 1;
		}

		// Token: 0x06000BBC RID: 3004 RVA: 0x0003C444 File Offset: 0x0003A644
		private bool a(int A_1, int A_2, int A_3, int A_4)
		{
			if (A_1 >= A_4)
			{
				return true;
			}
			if (this.K() == null)
			{
				return false;
			}
			float num = (float)A_1 / (float)A_4;
			A_2 -= A_3 - A_4;
			return num >= (float)A_2 / (float)A_4;
		}

		// Token: 0x06000BBD RID: 3005 RVA: 0x0003C480 File Offset: 0x0003A680
		private bool a(JNSCK A_1, ref JNSCK A_2, int A_3, ref int A_4)
		{
			if (this.CommandBarType == CommandBarType.Menu || (this.w() && this.a != null))
			{
				return false;
			}
			if (A_1.a().Count == 0)
			{
				JNSE jnse = (JNSE)A_2.a()[0];
				bool flag = false;
				if (jnse.a != null && jnse.a.ag())
				{
					flag = true;
				}
				if (flag)
				{
					A_4 -= 6;
					A_2.a -= 6;
					A_2.a().Remove(jnse);
					JNSCK jnsck = new JNSCK();
					jnsck.a().Add(jnse);
					jnsck.b = 6;
					jnsck.a = true;
					this.a.Insert(A_3, jnsck);
					if (this.a.a(jnse))
					{
						this.a.b(jnse);
					}
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000BBE RID: 3006 RVA: 0x0003C558 File Offset: 0x0003A758
		private int a(JNSCK A_1, ref JNSCK A_2, int A_3, int A_4, ref int A_5, bool A_6, bool A_7)
		{
			int num = 0;
			for (int i = 0; i < A_2.a().Count; i++)
			{
				JNSE jnse = (JNSE)A_2.a()[i];
				bool flag = false;
				if (jnse.a != null && jnse.a.ag())
				{
					flag = true;
				}
				int num2;
				if (A_7)
				{
					num2 = jnse.c.Width;
				}
				else
				{
					num2 = jnse.c.Height;
				}
				if (i == 0 && A_1.a().Count == 0 && flag)
				{
					A_5 -= num2;
					num += num2;
					A_2.a().Remove(jnse);
					i--;
				}
				else
				{
					if (!A_6 && !this.a(A_3, A_4 - num, A_5, num2))
					{
						break;
					}
					A_1.a().Add(jnse);
					A_3 -= num2;
					A_1.a -= num2;
					A_5 -= num2;
					num += num2;
					A_2.a().Remove(jnse);
					i--;
				}
			}
			return num;
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x06000BBF RID: 3007 RVA: 0x0003C65D File Offset: 0x0003A85D
		// (set) Token: 0x06000BC0 RID: 3008 RVA: 0x0003C665 File Offset: 0x0003A865
		[Localizable(false)]
		[DefaultValue(InheritableBoolean.Default)]
		[Description("Specifies whether the control will merge its commands with the commands of a UICommandBar from a MDI Parent or MDI Child form.")]
		public InheritableBoolean AllowMerge
		{
			get
			{
				return this.i;
			}
			set
			{
				this.i = value;
			}
		}

		// Token: 0x06000BC1 RID: 3009 RVA: 0x0003C66E File Offset: 0x0003A86E
		internal bool ao()
		{
			return this.i != InheritableBoolean.False && (this.i == InheritableBoolean.True || this.a.AllowMerge);
		}

		// Token: 0x06000BC2 RID: 3010 RVA: 0x0003C691 File Offset: 0x0003A891
		internal bool ap()
		{
			return this.s;
		}

		// Token: 0x06000BC3 RID: 3011 RVA: 0x0003C699 File Offset: 0x0003A899
		internal void g(bool A_1)
		{
			this.s = A_1;
		}

		// Token: 0x06000BC4 RID: 3012 RVA: 0x0003C6A2 File Offset: 0x0003A8A2
		internal int aq()
		{
			return this.i;
		}

		// Token: 0x06000BC5 RID: 3013 RVA: 0x0003C6AC File Offset: 0x0003A8AC
		private Size a(ArrayList A_1, int A_2, int A_3, int A_4, bool A_5)
		{
			this.a = new ArrayList();
			for (int i = 0; i < A_2; i++)
			{
				JNSCK value = new JNSCK();
				this.a.Add(value);
			}
			A_2--;
			int num = 0;
			int num2 = A_4;
			int num3 = A_4 * (A_2 + 1);
			int a_ = A_3;
			for (int j = 0; j < A_1.Count; j++)
			{
				JNSCK jnsck = (JNSCK)A_1[j];
				if (num == A_2 || num2 == A_4 || this.a(num2, num3, jnsck.a, jnsck.a().Count, a_))
				{
					JNSCK a_2 = (JNSCK)this.a[num];
					if (this.a(a_2, ref jnsck, num, ref a_))
					{
						num++;
						A_2++;
						num3 = A_4 * (A_2 + 1 - num);
						num2 = A_4;
						j--;
					}
					else
					{
						int num4 = this.a(a_2, ref jnsck, num2, num3, ref a_, num == A_2 && this.a != null, A_5);
						if (jnsck.a().Count > 0)
						{
							num++;
							if (num >= A_2 + 1)
							{
								A_2++;
								JNSCK value2 = new JNSCK();
								this.a.Add(value2);
							}
							num3 = A_4 * (A_2 + 1 - num);
							num2 = A_4;
							j--;
						}
						else
						{
							num2 -= num4;
							num3 -= num4;
						}
					}
				}
				else
				{
					num++;
					num3 = A_4 * (A_2 + 1 - num);
					num2 = A_4;
					j--;
				}
			}
			if (A_5)
			{
				int num5 = 0;
				int num6 = 0;
				foreach (object obj in this.a)
				{
					JNSCK jnsck2 = (JNSCK)obj;
					Size size;
					if (jnsck2.a)
					{
						JNSE jnse = (JNSE)jnsck2.a()[0];
						jnse.c = new Rectangle(0, num5, 0, jnsck2.b);
						size = new Size(0, jnsck2.b);
					}
					else
					{
						size = this.a(jnsck2, num5);
						if (this.a == null)
						{
							size.Height += 4;
						}
					}
					jnsck2.b = size.Height;
					UICommandBar.a(size.Height, jnsck2.a(), this.A());
					num5 += size.Height;
					if (size.Width > num6)
					{
						num6 = size.Width;
					}
				}
				if (num5 == 0)
				{
					num5 = 21;
				}
				if (num6 <= 63)
				{
					num6 = 63;
				}
				return new Size(num6, num5);
			}
			int num7 = 0;
			int num8 = 0;
			foreach (object obj2 in this.a)
			{
				JNSCK jnsck3 = (JNSCK)obj2;
				Size size;
				if (jnsck3.a)
				{
					JNSE jnse2 = (JNSE)jnsck3.a()[0];
					jnse2.c = new Rectangle(num7, 0, jnsck3.b, 0);
					size = new Size(jnsck3.b, 0);
				}
				else
				{
					size = this.b(jnsck3, num7);
					if (this.CommandBarType == CommandBarType.ToolBar)
					{
						size.Width += 4;
					}
					else
					{
						size.Width += 2;
					}
				}
				this.b(size.Width, jnsck3.a(), this.A());
				num7 += size.Width;
				jnsck3.b = size.Width;
				if (size.Height > num8)
				{
					num8 = size.Height;
				}
			}
			if (num7 == 0)
			{
				num7 = 21;
			}
			if (num8 <= 63)
			{
				num8 = 63;
			}
			return new Size(num7, num8);
		}

		// Token: 0x06000BC6 RID: 3014 RVA: 0x0003CA88 File Offset: 0x0003AC88
		private Size a(JNSCK A_1, int A_2)
		{
			int num = base.ClientRectangle.Left;
			int num2 = 22;
			foreach (object obj in A_1.a())
			{
				JNSE jnse = (JNSE)obj;
				Rectangle rectangle = new Rectangle(jnse.c.X + num, A_2, jnse.c.Width, jnse.c.Height);
				jnse.c = rectangle;
				if (jnse.a() && this.a != CommandBarType.Menu)
				{
					jnse.a = new Rectangle(jnse.a.X + num, A_2, jnse.a.Width, jnse.a.Height);
				}
				Rectangle rectangle2 = new Rectangle(jnse.b.X + num, jnse.b.Y + A_2, jnse.b.Width, jnse.b.Height);
				jnse.b = rectangle2;
				Rectangle rectangle3 = new Rectangle(jnse.a.X + num, jnse.a.Top + A_2, jnse.a.Width, jnse.a.Height);
				jnse.a = rectangle3;
				if (rectangle.Height > num2)
				{
					num2 = rectangle.Height;
				}
				num += rectangle.Width;
				if (jnse.a != null && jnse.d)
				{
					Control control = jnse.a.Control;
					int num3 = jnse.c.Right - control.Width - 2;
					int y = jnse.c.Y + (jnse.c.Height - control.Height) / 2;
					this.b = false;
					Rectangle bounds = new Rectangle(num3, y, control.Width, control.Height);
					control.Bounds = bounds;
					control.Enabled = jnse.b();
					if (!this.Controls.Contains(control))
					{
						control.Resize += this.f;
						control.MouseEnter += this.b;
						control.MouseLeave += this.e;
						control.GotFocus += this.c;
						control.LostFocus += this.d;
						this.Controls.Add(control);
					}
					if (control is UIFontPicker)
					{
						((UIFontPicker)control).UseFontInFontNames = this.CommandManager.UseFontInFontNames;
					}
					this.b = false;
				}
			}
			return new Size(num, num2);
		}

		// Token: 0x06000BC7 RID: 3015 RVA: 0x0003CD50 File Offset: 0x0003AF50
		private Size b(JNSCK A_1, int A_2)
		{
			int num = base.ClientRectangle.Top;
			int num2 = 0;
			foreach (object obj in A_1.a())
			{
				JNSE jnse = (JNSE)obj;
				Rectangle rectangle = new Rectangle(A_2, num + jnse.c.Y, jnse.c.Width, jnse.c.Height);
				jnse.c = rectangle;
				if (jnse.a() && this.a != CommandBarType.Menu)
				{
					jnse.a = new Rectangle(A_2 + jnse.a.X, jnse.a.Y + num, jnse.a.Width, jnse.a.Height);
				}
				Rectangle rectangle2 = new Rectangle(jnse.b.X + A_2, jnse.b.Y + num, jnse.b.Width, jnse.b.Height);
				jnse.b = rectangle2;
				Rectangle rectangle3 = new Rectangle(jnse.a.X + A_2, jnse.a.Top + num, jnse.a.Width, jnse.a.Height);
				jnse.a = rectangle3;
				if (rectangle.Width > num2)
				{
					num2 = rectangle.Width;
				}
				num += rectangle.Height;
			}
			return new Size(num2, num);
		}

		// Token: 0x06000BC8 RID: 3016 RVA: 0x0003CEEC File Offset: 0x0003B0EC
		private void b(object A_1, EventArgs A_2)
		{
			if (A_1 is UIComboBase)
			{
				UIComboBase uicomboBase = A_1 as UIComboBase;
				if (this.CommandManager == null || !this.CommandManager.e(this) || this.CommandManager.q)
				{
					uicomboBase.b(false);
					return;
				}
			}
			if (this.CommandManager != null)
			{
				if (this.aE() != null && !this.aE().ContainsFocus)
				{
					return;
				}
				Point point = base.PointToClient(Cursor.Position);
				JNSE a_ = this.a(point.X, point.Y);
				this.d(a_);
				this.e(a_);
			}
		}

		// Token: 0x06000BC9 RID: 3017 RVA: 0x0003CF80 File Offset: 0x0003B180
		private void c(object A_1, EventArgs A_2)
		{
			this.U();
			if (this.CommandManager != null)
			{
				if (this.CommandManager.H() != this)
				{
					this.a.a(CommandCloseReason.AppClicked);
				}
				this.CommandManager.c(A_1 as Control);
			}
		}

		// Token: 0x06000BCA RID: 3018 RVA: 0x0003CFBC File Offset: 0x0003B1BC
		private void d(object A_1, EventArgs A_2)
		{
			Control control = A_1 as Control;
			if (!control.ContainsFocus && this.CommandManager != null)
			{
				this.CommandManager.c(null);
			}
		}

		// Token: 0x06000BCB RID: 3019 RVA: 0x0003CFEC File Offset: 0x0003B1EC
		private void e(object A_1, EventArgs A_2)
		{
			if (this.CommandManager == null || this.CommandManager.q)
			{
				return;
			}
			Point point = base.PointToClient(Cursor.Position);
			JNSE jnse = this.a(point.X, point.Y);
			this.d(jnse);
			if (this.CommandManager.H() == this && (jnse == null || jnse.a.Control == A_1))
			{
				if (A_1 is UIComboBase)
				{
					UIComboBase uicomboBase = A_1 as UIComboBase;
					uicomboBase.b(true);
					return;
				}
			}
			else if (this.CommandManager.e(this))
			{
				this.e(jnse);
			}
		}

		// Token: 0x06000BCC RID: 3020 RVA: 0x0003D082 File Offset: 0x0003B282
		private void f(object A_1, EventArgs A_2)
		{
			if (this.CommandManager != null)
			{
				this.X();
			}
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x06000BCD RID: 3021 RVA: 0x0003D092 File Offset: 0x0003B292
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public bool IsFullShown
		{
			get
			{
				return this.t;
			}
		}

		// Token: 0x06000BCE RID: 3022 RVA: 0x0003D09A File Offset: 0x0003B29A
		internal void ar()
		{
			this.j = this.f;
			if (this.j == -1)
			{
				this.j = this.RowIndex;
			}
		}

		// Token: 0x06000BCF RID: 3023 RVA: 0x0003D0C0 File Offset: 0x0003B2C0
		internal bool @as()
		{
			bool result = false;
			if (this.j != this.f)
			{
				this.Wrappable = this.j;
				result = true;
			}
			if (this.j >= 0)
			{
				if (this.j != this.RowIndex)
				{
					this.b(this.j);
					result = true;
				}
				this.j = -1;
			}
			return result;
		}

		// Token: 0x06000BD0 RID: 3024 RVA: 0x0003D118 File Offset: 0x0003B318
		internal void a(Graphics A_1, JNSBW A_2, UIStateStyles A_3, bool A_4)
		{
			if (this.a.a.Height <= 0)
			{
				return;
			}
			int num = base.ClientRectangle.Top + 1;
			int left = base.ClientRectangle.Left;
			int num2 = this.L().a.Height;
			int num3 = 2;
			if (A_4)
			{
				num2 = this.L().e(this);
			}
			if (base.Top + this.ak() > num2)
			{
				this.d(num2 - this.ak());
				return;
			}
			num2--;
			this.a.Clear();
			if (this.r())
			{
				if (this.a == null)
				{
					this.a = new JNSD(this);
				}
				this.a.c = new Rectangle(left, num, base.ClientRectangle.Width - 2, 8);
				num += 8;
				num3 += 8;
			}
			else
			{
				this.a = null;
			}
			int num4;
			if (this.t() && !this.w())
			{
				num4 = 17;
			}
			else
			{
				num4 = 13;
				ImageList imageList = this.a(this.C(), null);
				if (imageList != null)
				{
					num4 = imageList.ImageSize.Width / 2 + 5;
				}
			}
			if (this.n())
			{
				num2 -= num4;
				num3 += num4;
			}
			this.t = true;
			this.b(A_1, A_2, A_3, left, num, num2 - base.Top, num3, num4, A_4);
			if (this.a != null)
			{
				this.a.c.Width = this.am() - 2;
			}
			this.b = false;
			if (this.L() != null && !this.L().i())
			{
				if (base.Top + base.Height > this.L().a.Bottom)
				{
					this.d(this.L().a.Bottom - base.Height);
				}
				else if (!this.t && base.Top + this.al() > this.L().a.Bottom)
				{
					this.e(base.Top);
				}
			}
			if (this.W() != null)
			{
				this.e(this.a.a(this.W().a));
			}
		}

		// Token: 0x06000BD1 RID: 3025 RVA: 0x0003D348 File Offset: 0x0003B548
		private void at()
		{
			this.a = null;
			Control control = this.J().Control;
			this.b = false;
			if (control is UIColorPicker)
			{
				UIColorPicker uicolorPicker = (UIColorPicker)control;
				uicolorPicker.UseThemes = this.t();
				uicolorPicker.VisualStyle = this.D();
				uicolorPicker.BackColor = Color.Transparent;
				uicolorPicker.f();
			}
			if (!this.Controls.Contains(control))
			{
				this.Controls.Add(control);
				control.Resize += this.f;
			}
			control.Top = base.ClientRectangle.Top;
			control.Left = base.ClientRectangle.Left;
			this.b = true;
			this.Size = new Size(control.Width, control.Height);
			this.u = true;
		}

		// Token: 0x06000BD2 RID: 3026 RVA: 0x0003D420 File Offset: 0x0003B620
		private void f(JNSE A_1)
		{
			Control control = A_1.a.Control;
			int num = A_1.c.Right - control.Width - 2;
			int y = A_1.c.Y + (A_1.c.Height - control.Height) / 2;
			Rectangle bounds = new Rectangle(num, y, control.Width, control.Height);
			control.Enabled = A_1.b();
			control.Bounds = bounds;
			if (!this.Controls.Contains(control))
			{
				control.Resize += this.f;
				control.MouseEnter += this.b;
				control.MouseLeave += this.e;
				control.GotFocus += this.c;
				control.LostFocus += this.d;
				this.Controls.Add(control);
			}
			if (control is UIFontPicker)
			{
				((UIFontPicker)control).UseFontInFontNames = this.CommandManager.UseFontInFontNames;
			}
		}

		// Token: 0x06000BD3 RID: 3027 RVA: 0x0003D52C File Offset: 0x0003B72C
		private void a(Graphics A_1, JNSBW A_2, UIStateStyles A_3, int A_4, int A_5, int A_6, int A_7, int A_8, bool A_9)
		{
			int num = 26;
			int num2 = A_6 - A_4;
			int num3 = A_4;
			int num4 = base.Width - 1;
			if (this.n())
			{
				num4 -= A_8;
			}
			int num5 = 0;
			if (this.a.Count <= 0)
			{
				this.g(26);
				if (this.n())
				{
					if (this.e == null)
					{
						this.e = new JNSE(this.q(), global::a.a(""));
						this.e.a = this;
					}
					A_4 = this.ak() - A_8;
					if (this.w())
					{
						this.e.c = new Rectangle(A_4, A_5, A_8, this.am() - 2);
					}
					else
					{
						this.e.c = new Rectangle(A_4, A_5 + 2, A_8, this.am() - 4);
					}
				}
				else
				{
					this.e = null;
				}
				A_7 = this.ak();
				this.f(A_7);
				this.Size = new Size(A_7, this.am());
				return;
			}
			UIFormatStyle formatStyle = A_3.FormatStyle;
			bool flag = true;
			bool flag2 = false;
			foreach (object obj in this.a)
			{
				UICommand uicommand = (UICommand)obj;
				if (uicommand.ah())
				{
					if (uicommand.ag())
					{
						if (!flag2)
						{
							continue;
						}
						flag2 = false;
					}
					else
					{
						flag2 = true;
					}
					JNSE jnse = new JNSE(uicommand, uicommand.p());
					jnse.b((uicommand.IsEnabled && base.Enabled) || this.CommandManager.q);
					UIFormatStyle uiformatStyle = formatStyle;
					if (!uicommand.ac().FormatStyle.a())
					{
						uiformatStyle = uiformatStyle.a(uicommand.ac().FormatStyle);
					}
					Size size = this.b(A_1, jnse, ref num3, ref num4, A_5, jnse.a.K(), A_2, uiformatStyle);
					A_7 += size.Width;
					if (flag)
					{
						num2 -= size.Width;
						if (num2 < 0 && (this.a.Count > 0 || this.a.a.Width < size.Width))
						{
							num5 = A_6 - A_4;
							if (!jnse.a.ag())
							{
								this.b.a(jnse);
							}
							flag = false;
							if (jnse.a.Y())
							{
								this.e(jnse.a);
								continue;
							}
							continue;
						}
						else
						{
							num5 += size.Width;
							if (jnse.d)
							{
								this.f(jnse);
							}
							if (size.Height > num)
							{
								num = size.Height;
							}
							jnse.a(uicommand.IsParent);
							this.a.a(jnse);
						}
					}
					else if (!jnse.a.ag())
					{
						if (jnse.a.Y())
						{
							this.e(jnse.a);
						}
						jnse.a(uicommand.IsParent);
						this.b.a(jnse);
					}
					uiformatStyle.b();
				}
				else if (uicommand.Y())
				{
					this.e(uicommand);
				}
			}
			if (this.a.Count > 0)
			{
				JNSE jnse2 = (JNSE)this.a.a(this.a.Count - 1);
				if (jnse2.a.ag())
				{
					this.a.b(jnse2);
				}
			}
			if (this.b != null && this.b.Count > 0)
			{
				this.t = false;
			}
			if (this.Size.Height < num + 2 || this.a.Count > 0)
			{
				this.g(num + 2);
			}
			if (!this.u())
			{
				A_4 += num5;
			}
			else
			{
				A_4 = A_6;
			}
			if (this.n())
			{
				if (this.e == null)
				{
					this.e = new JNSE(this.q(), global::a.a(""));
					this.e.a = this;
				}
				if (this.a.Count > 0)
				{
					if (this.L() != null)
					{
						int num6 = this.L().f(this);
						int num7 = 2;
						if (A_4 + num + num7 < num6)
						{
							A_4 = num6 - num - num7;
						}
					}
				}
				else
				{
					A_4 = this.ak() - A_8;
				}
				if (this.w())
				{
					this.e.c = new Rectangle(A_4, A_5, A_8, this.am() - 2);
				}
				else
				{
					this.e.c = new Rectangle(A_4, A_5 + 2, A_8, this.am() - 4);
				}
				A_4 += A_8;
			}
			else
			{
				this.e = null;
			}
			int left = base.Left;
			this.f(A_7);
			this.Size = new Size(A_4 + 1, this.am());
			if (base.Left != left && this.Size.Width != A_4 + 1)
			{
				this.b(A_1, A_2, A_3, A_9);
				return;
			}
			this.b = false;
			UICommandBar.a(this.am(), this.a, this.A());
			formatStyle.b();
		}

		// Token: 0x06000BD4 RID: 3028 RVA: 0x0003DA78 File Offset: 0x0003BC78
		private void b(Graphics A_1, JNSBW A_2, UIStateStyles A_3, int A_4, int A_5, int A_6, int A_7, int A_8, bool A_9)
		{
			int num = 26;
			int num2 = A_6 - A_5;
			int num3 = A_5;
			int num4 = base.Height - 1;
			if (this.n())
			{
				num4 -= A_8;
			}
			int num5 = 0;
			if (this.a.Count > 0)
			{
				UIFormatStyle formatStyle = A_3.FormatStyle;
				bool flag = true;
				bool flag2 = false;
				foreach (object obj in this.a)
				{
					UICommand uicommand = (UICommand)obj;
					if (uicommand.ah())
					{
						if (uicommand.ag())
						{
							if (!flag2)
							{
								continue;
							}
							flag2 = false;
						}
						else
						{
							flag2 = true;
						}
						JNSE jnse = new JNSE(uicommand, uicommand.p());
						jnse.b((uicommand.IsEnabled && base.Enabled) || this.CommandManager.q);
						UIFormatStyle uiformatStyle = formatStyle;
						if (!uicommand.ac().FormatStyle.a())
						{
							uiformatStyle = uiformatStyle.a(uicommand.ac().FormatStyle);
						}
						Size size = this.a(A_1, jnse, ref num3, ref num4, A_4, uicommand.K(), A_2, uiformatStyle);
						A_7 += size.Height;
						if (flag)
						{
							num2 -= size.Height;
							if (num2 < 0 && (this.a.Count > 0 || this.a.a.Width < size.Width))
							{
								num5 = A_6 - A_5;
								if (!jnse.a.ag())
								{
									this.b.a(jnse);
								}
								flag = false;
								continue;
							}
							num5 += size.Height;
							if (size.Width > num)
							{
								num = size.Width;
							}
							jnse.a(uicommand.IsParent);
							this.a.a(jnse);
						}
						else if (!jnse.a.ag())
						{
							if (jnse.a.Y())
							{
								this.e(jnse.a);
							}
							jnse.a(uicommand.IsParent);
							this.b.a(jnse);
						}
						uiformatStyle.b();
					}
				}
				if (this.a.Count > 0)
				{
					JNSE jnse2 = (JNSE)this.a.a(this.a.Count - 1);
					if (jnse2.a.ag())
					{
						this.a.b(jnse2);
					}
				}
				if (this.b != null && this.b.Count > 0)
				{
					this.t = false;
				}
				if (this.Size.Width < num + 2 || this.a.Count > 0)
				{
					this.g(num + 2);
				}
				if (!this.u())
				{
					A_5 += num5;
				}
				else
				{
					A_5 = A_6;
				}
				this.b(this.am(), this.a, this.A());
				if (this.n())
				{
					if (this.e == null)
					{
						this.e = new JNSE(this.q(), global::a.a(""));
						this.e.a = this;
					}
					if (this.L() != null)
					{
						int num6 = this.L().f(this);
						int num7 = 2;
						if (A_5 + A_8 + num7 < num6)
						{
							A_5 = num6 - A_8 - num7;
						}
					}
					if (this.w())
					{
						this.e.c = new Rectangle(A_4, A_5, this.am() - 2, A_8);
					}
					else
					{
						this.e.c = new Rectangle(A_4 + 2, A_5, this.am() - 4, A_8);
					}
					A_5 += A_8;
				}
				else
				{
					this.e = null;
				}
				int top = base.Top;
				this.f(A_7);
				this.Size = new Size(this.am(), A_5 + 1);
				if (base.Top != top && this.Size.Height != A_5 + 1)
				{
					this.a(A_1, A_2, A_3, A_9);
				}
				formatStyle.b();
				return;
			}
			this.g(26);
			if (this.n())
			{
				if (this.e == null)
				{
					this.e = new JNSE(this.q(), global::a.a(""));
					this.e.a = this;
				}
				A_5 = this.ak() - A_8;
				if (this.w())
				{
					this.e.c = new Rectangle(A_4, A_5, this.am() - 2, A_8);
				}
				else
				{
					this.e.c = new Rectangle(A_4 + 2, A_5, this.am() - 4, A_8);
				}
			}
			else
			{
				this.e = null;
			}
			this.f(this.ak() + 2);
			this.Size = new Size(this.am(), this.ak() + 2);
		}

		// Token: 0x06000BD5 RID: 3029 RVA: 0x0003DF60 File Offset: 0x0003C160
		private void b(Graphics A_1, JNSBW A_2, UIStateStyles A_3, bool A_4)
		{
			this.b = false;
			this.a = null;
			this.b = new JNSCE(this);
			this.u = false;
			if (this.b != null && this.a == null && this.J().Control != null && (this.J().CommandType == CommandType.ColorPickerCommand || this.J().CommandType == CommandType.ControlPopup))
			{
				this.at();
				if (this.x() != null)
				{
					this.x().AddControl(this, true);
				}
				this.b = false;
				return;
			}
			if (this.L() == null || this.v())
			{
				this.a(A_1, A_2, A_3);
				if (this.x() != null)
				{
					this.x().AddControl(this, true);
				}
				this.b = false;
				return;
			}
			if (!this.I())
			{
				this.a(A_1, A_2, A_3, A_4);
				if (this.x() != null)
				{
					this.x().AddControl(this, true);
				}
				return;
			}
			if (this.a.a.Width <= 0)
			{
				return;
			}
			int num = base.ClientRectangle.Left + 1;
			int top = base.ClientRectangle.Top;
			int num2 = this.L().a.Width;
			int num3 = 2;
			if (A_4)
			{
				num2 = this.L().e(this);
			}
			else if (!this.L().f())
			{
				num2 = this.Location.X + base.Width;
			}
			if (base.Left + this.ak() > num2)
			{
				int num4 = num2 - this.ak();
				int num5 = this.L().a(this);
				if (num4 >= num5)
				{
					this.e(num2 - this.ak());
					return;
				}
			}
			num2--;
			this.a.Clear();
			if (this.r())
			{
				if (this.a == null)
				{
					this.a = new JNSD(this);
				}
				this.a.c = new Rectangle(num, top, 8, base.ClientRectangle.Height - 2);
				num += 8;
				num3 += 8;
			}
			else
			{
				this.a = null;
			}
			int num6;
			if (this.t() && !this.w())
			{
				num6 = 17;
			}
			else
			{
				num6 = 13;
				ImageList imageList = this.a(this.C(), null);
				if (imageList != null)
				{
					num6 = imageList.ImageSize.Width / 2 + 5;
				}
			}
			if (this.n())
			{
				num2 -= num6;
				num3 += num6;
			}
			this.t = true;
			this.a(A_1, A_2, A_3, num, top, num2 - base.Left, num3, num6, A_4);
			this.b = false;
			if (this.a != null)
			{
				this.a.c.Height = this.am() - 2;
			}
			if (this.L() != null && !this.L().i())
			{
				if (base.Left + base.Width > this.L().a.Right)
				{
					this.e(this.L().a.Right - base.Width);
				}
				else if (!this.t && base.Left + this.al() > this.L().a.Right)
				{
					this.e(base.Left);
				}
			}
			if (this.W() != null)
			{
				this.e(this.a.a(this.W().a));
			}
			if (this.x() != null)
			{
				this.x().AddControl(this, true);
			}
		}

		// Token: 0x06000BD6 RID: 3030 RVA: 0x0003E2C4 File Offset: 0x0003C4C4
		internal void au()
		{
			foreach (object obj in this.Controls)
			{
				Control control = (Control)obj;
				control.Resize -= this.f;
				control.MouseEnter -= this.b;
				control.MouseLeave -= this.e;
				control.GotFocus -= this.c;
				control.LostFocus -= this.d;
			}
			this.Controls.Clear();
		}

		// Token: 0x06000BD7 RID: 3031 RVA: 0x0003E37C File Offset: 0x0003C57C
		private void e(UICommand A_1)
		{
			Control control = A_1.Control;
			if (this.Controls.Contains(control))
			{
				control.Resize -= this.f;
				control.MouseEnter -= this.b;
				control.MouseLeave -= this.e;
				control.GotFocus -= this.c;
				control.LostFocus -= this.d;
				try
				{
					this.Controls.Remove(control);
				}
				catch
				{
				}
			}
		}

		// Token: 0x06000BD8 RID: 3032 RVA: 0x0003E41C File Offset: 0x0003C61C
		private void a(Graphics A_1, UIStateStyles A_2)
		{
			UIFormatStyle a_ = null;
			if (A_2 != null)
			{
				a_ = A_2.FormatStyle;
			}
			if (this.a != null && this.a.Count > 1)
			{
				foreach (object obj in this.a)
				{
					JNSCK jnsck = (JNSCK)obj;
					if (jnsck.a)
					{
						JNSE jnse = (JNSE)jnsck.a()[0];
						if (this.I())
						{
							if (this.a != null)
							{
								jnse.c = new Rectangle(base.ClientRectangle.Left + this.a.c.Width, jnse.c.Top, base.ClientRectangle.Width - this.a.c.Width - 4, jnse.c.Height);
							}
							else
							{
								jnse.c = new Rectangle(base.ClientRectangle.Left, jnse.c.Top, base.ClientRectangle.Width, jnse.c.Height);
							}
						}
						else if (this.a != null)
						{
							jnse.c = new Rectangle(jnse.c.Left, base.ClientRectangle.Top + this.a.c.Height, jnse.c.Width, base.ClientRectangle.Height - this.a.c.Height - 4);
						}
						else
						{
							jnse.c = new Rectangle(jnse.c.Left, base.ClientRectangle.Top, jnse.c.Width, base.ClientRectangle.Height);
						}
						if (this.a != null && !this.w())
						{
							Pen pen = new Pen(Color.FromArgb(216, 210, 189));
							Pen pen2 = new Pen(Color.White);
							Rectangle rectangle = jnse.c;
							if (this.I())
							{
								rectangle.Inflate(-1, 0);
								A_1.DrawLine(pen2, rectangle.Left, rectangle.Top, rectangle.Right, rectangle.Top);
								A_1.DrawLine(pen, rectangle.Left, rectangle.Top + 1, rectangle.Right, rectangle.Top + 1);
							}
							else
							{
								rectangle.Inflate(0, -1);
								A_1.DrawLine(pen2, rectangle.Left, rectangle.Top, rectangle.Left, rectangle.Bottom);
								A_1.DrawLine(pen, rectangle.Left + 1, rectangle.Top, rectangle.Left + 1, rectangle.Bottom);
							}
							pen.Dispose();
							pen2.Dispose();
						}
						else
						{
							this.a(A_1, jnse, a_, this.I());
						}
					}
				}
			}
		}

		// Token: 0x06000BD9 RID: 3033 RVA: 0x0003E750 File Offset: 0x0003C950
		private void a(Graphics A_1, UIFormatStyle A_2, Rectangle A_3)
		{
			if (A_3.Width > 0 && A_3.Height > 0)
			{
				LinearGradientMode linearGradientMode = LinearGradientMode.Vertical;
				if (!this.j)
				{
					linearGradientMode = LinearGradientMode.Horizontal;
				}
				Color color = A_2.a(A_2.d(), A_2.BackColor, A_2.b());
				Color color2 = A_2.a(A_2.d(), A_2.BackColorGradient, A_2.c());
				A_3.Inflate(1, 1);
				LinearGradientBrush linearGradientBrush = new LinearGradientBrush(A_3, color, color2, linearGradientMode);
				A_3.Inflate(-1, -1);
				Blend blend;
				if (this.j)
				{
					blend = JNSBD.a(A_3.Height);
				}
				else
				{
					blend = JNSBD.a(A_3.Width);
				}
				blend.Factors = new float[]
				{
					0f,
					0.3f,
					0.35f,
					1f,
					1f
				};
				linearGradientBrush.Blend = blend;
				if (this.K() != null)
				{
					A_1.FillRectangle(linearGradientBrush, A_3);
				}
				else
				{
					Color a_ = A_2.BackColor;
					Color color3 = JNSBD.a(ColorName.Control, this.z());
					Color a_2 = JNSBD.a(ColorName.Window, this.z());
					if (JNSBD.a(a_, JNSBD.a(color3, a_2, 0.25f)))
					{
						a_ = color3;
					}
					Pen pen = new Pen(JNSBD.a(a_, a_2, 0.84f));
					GraphicsPath graphicsPath = new GraphicsPath();
					Point[] array = new Point[8];
					graphicsPath.StartFigure();
					if (this.j)
					{
						array[0] = new Point(A_3.Left, A_3.Top + 1);
						array[1] = new Point(A_3.Left + 1, A_3.Top);
						array[2] = new Point(A_3.Right - 2, A_3.Top);
						array[3] = new Point(A_3.Right - 1, A_3.Top + 1);
						array[4] = new Point(A_3.Right - 1, A_3.Bottom - 2);
						array[5] = new Point(A_3.Right - 2, A_3.Bottom - 1);
						array[6] = new Point(A_3.Left + 1, A_3.Bottom - 1);
						array[7] = new Point(A_3.Left, A_3.Bottom - 2);
					}
					else
					{
						array[0] = new Point(A_3.Left + 1, A_3.Top);
						array[1] = new Point(A_3.Left, A_3.Top + 1);
						array[2] = new Point(A_3.Left, A_3.Bottom - 2);
						array[3] = new Point(A_3.Left + 1, A_3.Bottom - 1);
						array[4] = new Point(A_3.Right - 2, A_3.Bottom - 1);
						array[5] = new Point(A_3.Right - 1, A_3.Bottom - 2);
						array[6] = new Point(A_3.Right - 1, A_3.Top + 1);
						array[7] = new Point(A_3.Right - 2, A_3.Top);
					}
					SmoothingMode smoothingMode = A_1.SmoothingMode;
					graphicsPath.AddPolygon(array);
					graphicsPath.CloseAllFigures();
					Pen pen2 = new Pen(linearGradientBrush);
					A_1.SmoothingMode = SmoothingMode.AntiAlias;
					A_1.DrawPath(pen2, graphicsPath);
					A_1.FillPath(linearGradientBrush, graphicsPath);
					graphicsPath.Dispose();
					if (this.j)
					{
						A_1.DrawLine(pen, A_3.X + 2, A_3.Bottom, A_3.Right - 4, A_3.Bottom);
					}
					else
					{
						A_1.DrawLine(pen, A_3.Right, A_3.Y + 2, A_3.Right, A_3.Bottom - 4);
					}
					A_1.SmoothingMode = smoothingMode;
					pen2.Dispose();
					pen.Dispose();
				}
				linearGradientBrush.Dispose();
			}
		}

		// Token: 0x06000BDA RID: 3034 RVA: 0x0003EB9C File Offset: 0x0003CD9C
		private void a(Graphics A_1, Rectangle A_2, UIStateStyles A_3)
		{
			UIFormatStyle uiformatStyle;
			if (this.CommandBarType == CommandBarType.ToolBar)
			{
				uiformatStyle = this.CommandManager.a(PredefinedStyle.CommandBar);
			}
			else
			{
				uiformatStyle = new UIFormatStyle();
			}
			uiformatStyle = uiformatStyle.a(this.CommandManager.CommandBarsFormatStyle);
			if (this.M() != null)
			{
				uiformatStyle = uiformatStyle.a(this.M().CommandBarsFormatStyle);
			}
			uiformatStyle = uiformatStyle.a(this.FormatStyle, false);
			this.b = uiformatStyle.BackColor;
			Rectangle clientRectangle = base.ClientRectangle;
			if (this.K() == null)
			{
				clientRectangle.Inflate(-1, -1);
			}
			if (this.D() == VisualStyle.Standard)
			{
				JNSBD.a(A_1, uiformatStyle, A_2, clientRectangle);
				if (this.j)
				{
					clientRectangle.Inflate(0, 1);
				}
				else
				{
					clientRectangle.Inflate(1, 0);
				}
				if (this.a == null)
				{
					if (uiformatStyle.a().IsEmpty)
					{
						Color backColor = this.BackColor;
					}
					JNSBD.a(A_1, uiformatStyle.a(), clientRectangle, BorderStyle.RaisedLight3D);
				}
				this.a(A_1, A_3);
			}
			else if (this.a == CommandBarType.ToolBar)
			{
				if (this.w())
				{
					if (clientRectangle.Height > 0 && clientRectangle.Width > 0)
					{
						if (this.a != null && this.a != null && this.a.Count > 1)
						{
							Rectangle clientRectangle2 = base.ClientRectangle;
							using (IEnumerator enumerator = this.a.GetEnumerator())
							{
								while (enumerator.MoveNext())
								{
									object obj = enumerator.Current;
									JNSCK jnsck = (JNSCK)obj;
									clientRectangle2.Height = jnsck.b;
									this.a(A_1, uiformatStyle, clientRectangle2);
									clientRectangle2.Y += jnsck.b;
								}
								goto IL_1AE;
							}
						}
						this.a(A_1, uiformatStyle, clientRectangle);
						IL_1AE:
						if (uiformatStyle.BackgroundImage != null)
						{
							switch (uiformatStyle.BackgroundImageDrawMode)
							{
							case BackgroundImageDrawMode.Empty:
							case BackgroundImageDrawMode.Stretch:
								JNSBD.c(A_1, uiformatStyle.BackgroundImage, clientRectangle);
								break;
							case BackgroundImageDrawMode.Tile:
								JNSBD.d(A_1, uiformatStyle.BackgroundImage, clientRectangle);
								break;
							case BackgroundImageDrawMode.Center:
								JNSBD.b(A_1, uiformatStyle.BackgroundImage, clientRectangle);
								break;
							}
						}
						if (this.a == null)
						{
							this.a(A_1, A_3);
						}
					}
				}
				else if (this.D() == VisualStyle.OfficeXP)
				{
					if (this.I())
					{
						clientRectangle.Inflate(-1, 0);
						Brush brush = uiformatStyle.a(clientRectangle);
						JNSBD.a(A_1, uiformatStyle, A_2, clientRectangle);
						if (brush != null)
						{
							Pen pen = new Pen(brush);
							clientRectangle.Inflate(1, -1);
							A_1.DrawLine(pen, clientRectangle.Left, clientRectangle.Top, clientRectangle.Left, clientRectangle.Bottom - 1);
							A_1.DrawLine(pen, clientRectangle.Right - 1, clientRectangle.Top, clientRectangle.Right - 1, clientRectangle.Bottom - 1);
							pen.Dispose();
						}
					}
					else
					{
						clientRectangle.Inflate(0, -1);
						Brush brush = uiformatStyle.a(clientRectangle);
						JNSBD.a(A_1, uiformatStyle, A_2, clientRectangle);
						if (brush != null)
						{
							Pen pen2 = new Pen(brush);
							clientRectangle.Inflate(-1, 1);
							A_1.DrawLine(pen2, clientRectangle.Left, clientRectangle.Top, clientRectangle.Right - 1, clientRectangle.Top);
							A_1.DrawLine(pen2, clientRectangle.Left, clientRectangle.Bottom - 1, clientRectangle.Right - 1, clientRectangle.Bottom - 1);
							pen2.Dispose();
						}
					}
					this.a(A_1, A_3);
				}
			}
			else
			{
				JNSBD.a(A_1, uiformatStyle, A_2, clientRectangle);
			}
			uiformatStyle.b();
		}

		// Token: 0x06000BDB RID: 3035 RVA: 0x0003EF28 File Offset: 0x0003D128
		private JNSBW av()
		{
			JNSBW jnsbw = new JNSBW(!this.k());
			jnsbw.a(false);
			jnsbw.a(StringAlignment.Center);
			if (!this.j && this.A() != TextAlign.Underneath)
			{
				jnsbw.d(true);
			}
			jnsbw.b(StringAlignment.Center);
			if (this.CommandManager == null || this.CommandManager.UseMnemonic)
			{
				jnsbw.c(true);
			}
			return jnsbw;
		}

		// Token: 0x06000BDC RID: 3036 RVA: 0x0003EF90 File Offset: 0x0003D190
		protected override void OnPaint(PaintEventArgs e)
		{
			if (this.a == null)
			{
				base.OnPaint(e);
				return;
			}
			this.k = -1;
			this.x = false;
			JNSBW jnsbw = this.av();
			UIStateStyles uistateStyles = this.Y();
			if (this.D() == VisualStyle.Office2007 || (this.s() && JNSG.a(this.w())))
			{
				this.b(true);
			}
			else
			{
				this.b(false);
			}
			if (this.b)
			{
				this.b(e.Graphics, jnsbw, uistateStyles, true);
			}
			if (this.u)
			{
				base.OnPaint(e);
				return;
			}
			if (this.t())
			{
				if (this.a == null)
				{
					this.a = new JNSAX(global::a.a("ᒽᓘᓘᓕᒫᓊᓛ"), this.D(), this.E(), this.F());
				}
				if (this.w())
				{
					if (this.a == CommandBarType.ToolBar)
					{
						bool a_ = this.a != null && this.a != null && this.a.Count > 1;
						this.a.a(e.Graphics, base.ClientRectangle, this.I(), this.K() == null, a_, this.a, this.D());
						if (this.a == null)
						{
							this.a(e.Graphics, null);
						}
					}
				}
				else
				{
					this.a(e.Graphics, null);
				}
			}
			if (this.a == null)
			{
				this.a(e.Graphics, e.ClipRectangle, uistateStyles);
			}
			else
			{
				this.b = SystemColors.Control;
			}
			if (this.a != null)
			{
				Rectangle rectangle = Rectangle.Intersect(e.ClipRectangle, this.a.c);
				if (rectangle.Width > 0 && rectangle.Height > 0)
				{
					this.a.a(e.Graphics, this.a, uistateStyles, this.D(), this.ForeColor);
				}
			}
			Region region = null;
			Region clip = null;
			if (this.u() && this.a == null)
			{
				Rectangle clientRectangle = base.ClientRectangle;
				clientRectangle.Inflate(-1, -1);
				if (this.e != null)
				{
					if (this.j)
					{
						clientRectangle.Width = this.e.c.Left;
					}
					else
					{
						clientRectangle.Height = this.e.c.Top;
					}
				}
				region = new Region(clientRectangle);
				clip = e.Graphics.Clip;
				e.Graphics.Clip = region;
			}
			foreach (object obj in this.a)
			{
				JNSE jnse = (JNSE)obj;
				if (jnse.a())
				{
					Rectangle rectangle2 = Rectangle.Intersect(e.ClipRectangle, jnse.c);
					if (rectangle2.Width > 0 && rectangle2.Height > 0)
					{
						if (jnse.a.O().IsEmpty)
						{
							this.a(e.Graphics, this.a, jnse, uistateStyles, jnsbw, e.ClipRectangle);
						}
						else
						{
							Region region2 = new Region(jnse.c);
							Region clip2 = e.Graphics.Clip;
							e.Graphics.Clip = region2;
							this.a(e.Graphics, this.a, jnse, uistateStyles, jnsbw, e.ClipRectangle);
							e.Graphics.Clip = clip2;
							region2.Dispose();
						}
					}
				}
			}
			if (region != null)
			{
				e.Graphics.Clip = clip;
				region.Dispose();
				region = null;
			}
			if (this.a != null)
			{
				Rectangle rectangle3 = Rectangle.Intersect(e.ClipRectangle, this.a.c);
				if (rectangle3.Width > 0 && rectangle3.Height > 0)
				{
					this.a(e.Graphics, this.a, uistateStyles.FormatStyle.BackColor);
				}
			}
			if (this.e != null)
			{
				Rectangle rectangle4 = Rectangle.Intersect(e.ClipRectangle, this.e.c);
				if (rectangle4.Width > 0 && rectangle4.Height > 0)
				{
					this.a(e.Graphics, uistateStyles, this.e, this.e.c);
				}
			}
			if (this.b != null && (!this.t() || this.w()))
			{
				Rectangle rectangle5 = Rectangle.Intersect(e.ClipRectangle, this.b.c);
				if (rectangle5.Width > 0 && rectangle5.Height > 0 && this.D() != VisualStyle.Standard)
				{
					UIStateStyles a_2 = uistateStyles.a(this.b.a.ac());
					UIFormatStyle uiformatStyle = this.a(a_2, false, false, true, false);
					this.a(e.Graphics, this.b.c, uiformatStyle);
					uiformatStyle.b();
				}
			}
			if (this.aT() != null)
			{
				this.a(e.Graphics);
			}
			uistateStyles.a();
			jnsbw.c();
			if (this.a != null)
			{
				this.a.a();
				this.a = null;
			}
			base.OnPaint(e);
		}

		// Token: 0x06000BDD RID: 3037 RVA: 0x0003F49C File Offset: 0x0003D69C
		private void a(Graphics A_1, JNSD A_2, bool A_3)
		{
			Brush brush = new SolidBrush(JNSBD.a(ColorName.Window, this.z()));
			Brush brush2;
			if (this.a != null)
			{
				brush2 = new SolidBrush(this.a.J);
			}
			else
			{
				brush2 = new SolidBrush(JNSBD.a(ColorName.ControlDark, this.z()));
			}
			Rectangle rectangle = A_2.c;
			if (A_3)
			{
				rectangle.Y += 2;
				rectangle.Inflate(0, -4);
				while (rectangle.Height > 3)
				{
					Rectangle rect = new Rectangle(rectangle.Left + 4, rectangle.Y + 1, 2, 2);
					A_1.FillRectangle(brush, rect);
					rect.Offset(-1, -1);
					A_1.FillRectangle(brush2, rect);
					rectangle.Y += 4;
					rectangle.Height -= 4;
				}
			}
			else
			{
				rectangle.X += 2;
				rectangle.Inflate(-4, 0);
				while (rectangle.Width > 3)
				{
					Rectangle rect2 = new Rectangle(rectangle.Left + 1, rectangle.Y + 4, 2, 2);
					A_1.FillRectangle(brush, rect2);
					rect2.Offset(-1, -1);
					A_1.FillRectangle(brush2, rect2);
					rectangle.X += 4;
					rectangle.Width -= 4;
				}
			}
			brush.Dispose();
			brush2.Dispose();
		}

		// Token: 0x06000BDE RID: 3038 RVA: 0x0003F5F8 File Offset: 0x0003D7F8
		private void a(Graphics A_1, JNSD A_2, Color A_3)
		{
			VisualStyle visualStyle = this.D();
			if (this.w())
			{
				this.a(A_1, A_2, this.j);
				return;
			}
			Rectangle a_ = A_2.c;
			a_.Inflate(-1, -1);
			if (this.a != null)
			{
				a_.Inflate(0, -1);
				this.a.a(A_1, a_, this.j);
				return;
			}
			if (A_3.IsEmpty)
			{
				A_3 = JNSBD.a(ColorName.Control, this.z());
			}
			a_.Inflate(-2, -2);
			if (this.j)
			{
				a_.Width++;
			}
			else
			{
				a_.Height++;
			}
			if (visualStyle == VisualStyle.Standard)
			{
				JNSBD.a(A_1, A_3, a_, BorderStyle.RaisedLight3D);
				return;
			}
			int num;
			if (this.j)
			{
				a_.Inflate(0, -1);
				num = a_.Height / 2;
			}
			else
			{
				a_.Inflate(-1, 0);
				num = a_.Width / 2;
			}
			Color color = JNSBD.a(ColorName.GrayText, this.z());
			Pen pen = new Pen(color);
			for (int i = 0; i < num; i++)
			{
				if (this.j)
				{
					A_1.DrawLine(pen, a_.X, a_.Y, a_.Right - 1, a_.Y);
					a_.Y += 2;
				}
				else
				{
					A_1.DrawLine(pen, a_.X, a_.Y, a_.X, a_.Bottom - 1);
					a_.X += 2;
				}
			}
			pen.Dispose();
		}

		// Token: 0x06000BDF RID: 3039 RVA: 0x0003F788 File Offset: 0x0003D988
		private void a(Graphics A_1, UIStateStyles A_2, JNSE A_3, Rectangle A_4)
		{
			bool flag = A_3 == this.b;
			bool flag2 = A_3.c();
			Image image = null;
			Image image2;
			if (this.a != null)
			{
				if (this.a.a)
				{
					if (!this.t)
					{
						image = JNSBD.a(JNSAC.h());
					}
					image2 = JNSBD.a(JNSAC.d());
					if (A_3.c() || flag)
					{
						this.a.c(A_1, A_4, A_3.b(), A_3.c(), flag, false);
					}
				}
				else
				{
					if (!this.t)
					{
						image = JNSBD.a(JNSAC.c());
					}
					image2 = JNSBD.a(JNSAC.b());
					if (this.a == CommandBarType.ToolBar)
					{
						this.a.a(A_1, A_4, A_3.c(), flag, this.j);
					}
					else
					{
						this.a.a(A_1, A_4, A_3.c(), flag, A_3.c() || flag, true, this.j);
					}
				}
			}
			else
			{
				if (this.w())
				{
					if (!this.t)
					{
						image = JNSBD.a(JNSAC.c());
					}
					image2 = JNSBD.a(JNSAC.b());
				}
				else
				{
					if (!this.t)
					{
						image = JNSBD.a(JNSAC.h());
					}
					image2 = JNSBD.a(JNSAC.d());
				}
				if (this.D() != VisualStyle.Standard && flag)
				{
					flag2 = false;
					flag = false;
				}
				if (this.w() && this.a == CommandBarType.ToolBar)
				{
					GraphicsPath graphicsPath = new GraphicsPath();
					graphicsPath.StartFigure();
					Rectangle rectangle = A_3.c;
					Point[] array = new Point[8];
					LinearGradientMode linearGradientMode = LinearGradientMode.Vertical;
					if (this.j)
					{
						rectangle.Y++;
						array[0] = new Point(rectangle.X, rectangle.Top);
						array[1] = new Point(rectangle.Right - 3, rectangle.Top);
						array[2] = new Point(rectangle.Right - 1, rectangle.Top + 2);
						array[3] = new Point(rectangle.Right - 1, rectangle.Bottom - 2);
						array[4] = new Point(rectangle.Right - 3, rectangle.Bottom);
						array[5] = new Point(rectangle.X, rectangle.Bottom);
						array[6] = new Point(rectangle.X + 2, rectangle.Bottom - 1);
						array[7] = new Point(rectangle.X + 2, rectangle.Top + 1);
					}
					else
					{
						rectangle.X++;
						linearGradientMode = LinearGradientMode.Horizontal;
						array[0] = new Point(rectangle.X, rectangle.Top);
						array[1] = new Point(rectangle.X, rectangle.Bottom - 3);
						array[2] = new Point(rectangle.X + 2, rectangle.Bottom - 1);
						array[3] = new Point(rectangle.Right - 2, rectangle.Bottom - 1);
						array[4] = new Point(rectangle.Right, rectangle.Bottom - 3);
						array[5] = new Point(rectangle.Right, rectangle.Top);
						array[6] = new Point(rectangle.Right - 1, rectangle.Top + 2);
						array[7] = new Point(rectangle.X + 1, rectangle.Top + 2);
					}
					graphicsPath.AddPolygon(array);
					graphicsPath.CloseAllFigures();
					SmoothingMode smoothingMode = A_1.SmoothingMode;
					A_1.SmoothingMode = SmoothingMode.AntiAlias;
					Color color = JNSBD.a(JNSBD.a(ColorName.ControlDark, this.z()), JNSBD.a(ColorName.Window, this.z()), 0.75f);
					if (flag2 || flag)
					{
						UIFormatStyle uiformatStyle = this.a(A_2, flag2, flag, true, false);
						Brush brush = uiformatStyle.a(rectangle);
						if (brush != null)
						{
							Pen pen = new Pen(brush);
							A_1.DrawPath(pen, graphicsPath);
							A_1.FillPath(brush, graphicsPath);
							brush.Dispose();
							pen.Dispose();
						}
					}
					else if (rectangle.Width > 0 && rectangle.Height > 0)
					{
						LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rectangle, color, JNSBD.a(ColorName.ControlDark, this.z()), linearGradientMode);
						linearGradientBrush.Blend = new Blend(4)
						{
							Positions = new float[]
							{
								0f,
								0.53f,
								0.53f,
								1f
							},
							Factors = new float[]
							{
								0f,
								0.3f,
								0.35f,
								1f
							}
						};
						Pen pen2 = new Pen(linearGradientBrush);
						A_1.DrawPath(pen2, graphicsPath);
						A_1.FillPath(linearGradientBrush, graphicsPath);
						linearGradientBrush.Dispose();
						pen2.Dispose();
					}
					A_1.SmoothingMode = smoothingMode;
					graphicsPath.Dispose();
				}
				else
				{
					UIFormatStyle uiformatStyle2 = this.a(A_2, flag2, flag, true, false);
					if (uiformatStyle2.BackColor.IsEmpty)
					{
						uiformatStyle2.BackColor = this.b;
					}
					JNSBD.a(A_1, A_3, null, this.D(), uiformatStyle2, this.z(), flag2, flag);
					uiformatStyle2.b();
				}
			}
			if (image2 != null)
			{
				Rectangle a_ = A_4;
				if (!this.j)
				{
					image2.RotateFlip(RotateFlipType.Rotate90FlipX);
					int num = A_4.Width - image2.Width;
					a_.X += num;
					a_.Width -= num;
				}
				else
				{
					int num2 = A_4.Height - image2.Height;
					a_.Y += num2;
					a_.Height -= num2;
					a_.X++;
				}
				if (this.a != null && !this.a.a && flag && A_3.c())
				{
					JNSBD.a(A_1, image2, a_, JNSBD.a(ColorName.HighlightText, this.z()));
				}
				else
				{
					JNSBD.a(A_1, image2, a_, JNSBD.a(ColorName.ControlText, this.z()));
				}
			}
			if (image != null)
			{
				Rectangle a_2 = A_4;
				if (!this.j)
				{
					image.RotateFlip(RotateFlipType.Rotate90FlipX);
					a_2.Width = image.Width + 2;
				}
				else
				{
					a_2.Height = image.Height + 2;
				}
				if (this.a != null && !this.a.a && flag && A_3.c())
				{
					JNSBD.a(A_1, image, a_2, JNSBD.a(ColorName.HighlightText, this.z()));
					return;
				}
				JNSBD.a(A_1, image, a_2, JNSBD.a(ColorName.ControlText, this.z()));
			}
		}

		// Token: 0x06000BE0 RID: 3040 RVA: 0x0003FE64 File Offset: 0x0003E064
		private void a(Graphics A_1, JNSE A_2, Font A_3, JNSBW A_4)
		{
			using (Brush brush = new SolidBrush(JNSBD.a(ColorName.Highlight, this.z())))
			{
				A_1.FillRectangle(brush, A_2.c);
			}
			if (!A_2.a.Y())
			{
				CommandStyle commandStyle = this.d(A_2.a);
				if (commandStyle != CommandStyle.Text)
				{
					this.a(A_1, A_2, JNSBD.a(ColorName.Highlight, this.z()));
				}
				if (commandStyle != CommandStyle.Image && A_2.a.Length > 0)
				{
					A_4.a(A_1, A_2.a, A_2.b, A_3, JNSBD.a(ColorName.HighlightText, this.z()));
				}
			}
		}

		// Token: 0x06000BE1 RID: 3041 RVA: 0x0003FF14 File Offset: 0x0003E114
		private void a(Graphics A_1, JNSE A_2, Color A_3, bool A_4, bool A_5)
		{
			if (A_3.IsEmpty)
			{
				A_3 = this.b;
			}
			if (A_2.a.IsEmpty)
			{
				if (A_5)
				{
					if (!A_4 && A_2.a.IsChecked)
					{
						Brush brush = JNSBD.a(A_3);
						if (brush != null)
						{
							A_1.FillRectangle(brush, A_2.c);
							brush.Dispose();
						}
					}
					JNSBD.a(A_1, A_3, A_2.c, BorderStyle.SunkenLight3D);
					return;
				}
				if (A_4)
				{
					JNSBD.a(A_1, A_3, A_2.c, BorderStyle.RaisedLight3D);
					return;
				}
			}
			else
			{
				Rectangle rectangle = A_2.c;
				rectangle.Width -= A_2.a.Width;
				if (A_5)
				{
					if (A_2.e)
					{
						JNSBD.a(A_1, A_3, rectangle, BorderStyle.RaisedLight3D);
						JNSBD.a(A_1, A_3, A_2.a, BorderStyle.SunkenLight3D);
						return;
					}
					if (!A_4 && A_2.a.IsChecked)
					{
						Brush brush2 = JNSBD.a(A_3);
						if (brush2 != null)
						{
							A_1.FillRectangle(brush2, rectangle);
							brush2.Dispose();
						}
					}
					JNSBD.a(A_1, A_3, rectangle, BorderStyle.SunkenLight3D);
					JNSBD.a(A_1, A_3, A_2.a, BorderStyle.RaisedLight3D);
					return;
				}
				else if (A_4)
				{
					JNSBD.a(A_1, A_3, rectangle, BorderStyle.RaisedLight3D);
					JNSBD.a(A_1, A_3, A_2.a, BorderStyle.RaisedLight3D);
				}
			}
		}

		// Token: 0x06000BE2 RID: 3042 RVA: 0x00040044 File Offset: 0x0003E244
		private void a(Graphics A_1)
		{
			if (this.aU() != null)
			{
				Rectangle a_ = this.aU().c;
				Pen pen = new Pen(Color.Black, 2f);
				JNSBD.a(A_1, pen, a_);
				pen.Dispose();
			}
		}

		// Token: 0x06000BE3 RID: 3043 RVA: 0x00040088 File Offset: 0x0003E288
		private void b(Graphics A_1)
		{
			int num = 0;
			JNSE jnse = null;
			int num2 = 0;
			if (this.a.Count == 0)
			{
				if (this.a != null)
				{
					if (this.I())
					{
						num += this.a.c.Width;
						num2 = this.a.c.Height;
					}
					else
					{
						num += this.a.c.Height;
						num2 = this.a.c.Width;
					}
				}
			}
			else if (this.k >= this.a.Count)
			{
				jnse = (JNSE)this.a.a(this.a.Count - 1);
			}
			else
			{
				jnse = (JNSE)this.a.a(this.k);
			}
			if (this.x && jnse != null)
			{
				if (this.k < this.a.Count - 1)
				{
					JNSE jnse2 = (JNSE)this.a.a(this.k + 1);
					if (!jnse2.a.ag())
					{
						if (this.I())
						{
							num = jnse2.c.Left;
							num2 = jnse2.c.Height;
						}
						else
						{
							num = jnse2.c.Top;
							num2 = jnse2.c.Width;
						}
					}
					else if (this.I())
					{
						num = jnse.c.Right;
						num2 = jnse.c.Height;
					}
					else
					{
						num = jnse.c.Bottom;
						num2 = jnse.c.Width;
					}
				}
				else if (this.I())
				{
					num = jnse.c.Right - 6;
					num2 = jnse.c.Height;
				}
				else
				{
					num = jnse.c.Bottom - 6;
					num2 = jnse.c.Width;
				}
			}
			else if (jnse != null)
			{
				if (this.I())
				{
					num = jnse.c.Left;
					num2 = jnse.c.Height;
				}
				else
				{
					num = jnse.c.Top;
					num2 = jnse.c.Width;
				}
			}
			Color backColor = JNSBD.a(ColorName.Control, this.z());
			if (this.I())
			{
				int num3 = base.ClientRectangle.Top + 1;
				int num4 = base.ClientRectangle.Height - 3;
				num4 = num2;
				Point point = base.PointToScreen(new Point(num, num3));
				num = point.X;
				num3 = point.Y;
				ControlPaint.DrawReversibleLine(new Point(num, num3), new Point(num + 6, num3), backColor);
				ControlPaint.DrawReversibleLine(new Point(num + 1, num3 + 1), new Point(num + 5, num3 + 1), backColor);
				ControlPaint.DrawReversibleLine(new Point(num + 2, num3 + 2), new Point(num + 2, num3 + num4 - 1), backColor);
				ControlPaint.DrawReversibleLine(new Point(num + 3, num3 + 2), new Point(num + 3, num3 + num4 - 1), backColor);
				ControlPaint.DrawReversibleLine(new Point(num, num3 + num4), new Point(num + 6, num3 + num4), backColor);
				ControlPaint.DrawReversibleLine(new Point(num + 1, num3 + num4 - 1), new Point(num + 5, num3 + num4 - 1), backColor);
				return;
			}
			int num5 = base.ClientRectangle.Left + 1;
			int num6 = base.ClientRectangle.Width - 3;
			num6 = num2;
			Point point2 = base.PointToScreen(new Point(num5, num));
			num = point2.Y;
			num5 = point2.X;
			ControlPaint.DrawReversibleLine(new Point(num5, num), new Point(num5, num + 6), backColor);
			ControlPaint.DrawReversibleLine(new Point(num5 + 1, num + 1), new Point(num5 + 1, num + 5), backColor);
			ControlPaint.DrawReversibleLine(new Point(num5 + 2, num + 2), new Point(num5 + num6 - 1, num + 2), backColor);
			ControlPaint.DrawReversibleLine(new Point(num5 + 2, num + 3), new Point(num5 + num6 - 1, num + 3), backColor);
			ControlPaint.DrawReversibleLine(new Point(num5 + num6, num), new Point(num5 + num6, num + 6), backColor);
			ControlPaint.DrawReversibleLine(new Point(num5 + num6 - 1, num + 1), new Point(num5 + num6 - 1, num + 5), backColor);
		}

		// Token: 0x06000BE4 RID: 3044 RVA: 0x000404CC File Offset: 0x0003E6CC
		private void a(Graphics A_1, JNSE A_2, UIFormatStyle A_3, bool A_4)
		{
			if (this.a != null && !this.w())
			{
				this.a.b(A_1, A_2.c, !A_4);
				return;
			}
			Rectangle rectangle = A_2.c;
			if (this.a == null)
			{
				JNSBD.a(A_1, A_3, rectangle, rectangle);
			}
			int num;
			int num2;
			if (!A_4)
			{
				rectangle.Inflate(0, -1);
				num = rectangle.X + (rectangle.Width - 2) / 2;
				num2 = rectangle.Y;
			}
			else
			{
				rectangle.Inflate(-1, 0);
				num2 = rectangle.Y + (rectangle.Height - 2) / 2;
				num = rectangle.X;
			}
			Color color;
			if (this.a != null)
			{
				color = this.a.K;
			}
			else
			{
				color = JNSBD.a(JNSBD.a(ColorName.ControlDark, this.z()), JNSBD.a(ColorName.Window, this.z()), 0.7f);
			}
			Pen pen = null;
			Pen pen2;
			if (this.D() == VisualStyle.Standard)
			{
				color = this.b;
				Color color2 = ControlPaint.Dark(color, 0f);
				Color color3 = ControlPaint.LightLight(color);
				pen2 = new Pen(color3);
				pen = new Pen(color2);
				if (!A_4)
				{
					A_1.DrawLine(pen, num, num2, num, num2 + rectangle.Height - 1);
					A_1.DrawLine(pen2, num + 1, num2, num + 1, num2 + rectangle.Height - 1);
				}
				else
				{
					A_1.DrawLine(pen, num, num2, num + rectangle.Width - 1, num2);
					A_1.DrawLine(pen2, num, num2 + 1, num + rectangle.Width - 1, num2 + 1);
				}
			}
			else if (this.D() == VisualStyle.OfficeXP)
			{
				pen2 = new Pen(color);
				if (!A_4)
				{
					A_1.DrawLine(pen2, num, num2, num, num2 + rectangle.Height - 1);
				}
				else
				{
					A_1.DrawLine(pen2, num, num2, num + rectangle.Width - 1, num2);
				}
			}
			else
			{
				pen = new Pen(color);
				pen2 = new Pen(Color.White);
				if (!A_4)
				{
					num2 += 4;
					rectangle.Height -= 7;
					A_1.DrawLine(pen, num, num2, num, num2 + rectangle.Height - 1);
					num2++;
					A_1.DrawLine(pen2, num + 1, num2, num + 1, num2 + rectangle.Height - 1);
				}
				else
				{
					num += 4;
					rectangle.Width -= 7;
					A_1.DrawLine(pen, num, num2, num + rectangle.Width - 1, num2);
					num++;
					A_1.DrawLine(pen2, num, num2 + 1, num + rectangle.Width - 1, num2 + 1);
				}
			}
			if (pen2 != null)
			{
				pen2.Dispose();
			}
			if (pen != null)
			{
				pen.Dispose();
			}
		}

		// Token: 0x06000BE5 RID: 3045 RVA: 0x00040764 File Offset: 0x0003E964
		private void a(ref JNSBW A_1, UICommand A_2)
		{
			switch (A_2.M())
			{
			case ContentAlignment.BottomCenter:
			case ContentAlignment.BottomLeft:
			case ContentAlignment.BottomRight:
				A_1.b(StringAlignment.Far);
				break;
			case ContentAlignment.MiddleCenter:
			case ContentAlignment.MiddleLeft:
			case ContentAlignment.MiddleRight:
				A_1.b(StringAlignment.Center);
				break;
			case ContentAlignment.TopCenter:
			case ContentAlignment.TopLeft:
			case ContentAlignment.TopRight:
				A_1.b(StringAlignment.Near);
				break;
			}
			switch (A_2.M())
			{
			case ContentAlignment.BottomCenter:
			case ContentAlignment.MiddleCenter:
			case ContentAlignment.TopCenter:
				A_1.a(StringAlignment.Center);
				return;
			case ContentAlignment.BottomLeft:
			case ContentAlignment.MiddleLeft:
			case ContentAlignment.TopLeft:
				A_1.a(StringAlignment.Near);
				return;
			case ContentAlignment.BottomRight:
			case ContentAlignment.MiddleRight:
			case ContentAlignment.TopRight:
				A_1.a(StringAlignment.Far);
				return;
			default:
				return;
			}
		}

		// Token: 0x06000BE6 RID: 3046 RVA: 0x00040810 File Offset: 0x0003EA10
		internal void a(Graphics A_1, JNSAX A_2, JNSE A_3, UIStateStyles A_4, JNSBW A_5, Rectangle A_6)
		{
			bool flag = A_3.d() || A_3.a.IsChecked;
			if (!flag && this.b == A_3)
			{
				flag = true;
			}
			UIStateStyles a_ = A_4.a(A_3.a.ac());
			bool flag2 = A_3.c();
			if (flag2 && A_3.a.IsParent && this.P() != null && this.P().a == A_3)
			{
				flag2 = false;
			}
			UIFormatStyle uiformatStyle = this.a(a_, flag2, flag && (!A_3.a.IsParent || A_3.a.IsChecked), A_3.b(), !A_3.e);
			if (A_3.a.ag())
			{
				this.a(A_1, A_3, uiformatStyle, !this.j);
				return;
			}
			this.a(ref A_5, A_3.a);
			if (A_2 != null)
			{
				if (this.a == CommandBarType.Menu && A_2.a)
				{
					if (A_3.c() || flag)
					{
						this.a(A_1, A_3, uiformatStyle.a(this.Font), A_5);
						uiformatStyle.b();
						return;
					}
					goto IL_3E2;
				}
				else if (A_2.a)
				{
					bool a_2 = A_3.c() || A_3.e;
					A_2.c(A_1, A_3.c, A_3.b(), a_2, A_3.d(), A_3.a.IsChecked);
					if (!A_3.a.IsEmpty)
					{
						A_2.b(A_1, A_3.a, A_3.b(), a_2, A_3.e || A_3.d(), A_3.a.IsChecked);
						goto IL_3E2;
					}
					goto IL_3E2;
				}
				else
				{
					if (!A_3.b() || (!A_3.c() && !flag))
					{
						goto IL_3E2;
					}
					if (A_3 == this.b)
					{
						A_2.b(A_1, A_3.c);
						goto IL_3E2;
					}
					Rectangle a_3 = A_3.c;
					if (A_3.a != null && A_3.a.Control != null && A_3.a.CommandType != CommandType.ControlPopup && A_3.a.CommandType != CommandType.ColorPickerCommand)
					{
						a_3.X--;
					}
					A_2.a(A_1, a_3, A_3.c(), flag, A_3.b(), true, this.j);
					if (A_3.a.IsEmpty)
					{
						goto IL_3E2;
					}
					using (Pen pen = new Pen(A_2.c))
					{
						JNSBD.a(A_1, pen, A_3.a);
						goto IL_3E2;
					}
				}
			}
			if (this.w() && A_3 == this.b)
			{
				if (uiformatStyle.BackColor.IsEmpty)
				{
					UIFormatStyle uiformatStyle2 = new UIFormatStyle();
					if (this.z() != null)
					{
						Color a_4 = JNSBD.a(ColorName.Control, this.z());
						Color a_5 = JNSBD.a(ColorName.Window, this.z());
						uiformatStyle2.BackColor = JNSBD.a(a_4, a_5, 0.3f);
						uiformatStyle2.BackColorGradient = JNSBD.a(a_4, a_5, 0.15f);
					}
					else
					{
						uiformatStyle2.BackColor = Color.FromArgb(249, 247, 246);
						uiformatStyle2.BackColorGradient = Color.FromArgb(237, 235, 232);
					}
					uiformatStyle2.BackgroundGradientMode = BackgroundGradientMode.Vertical;
					JNSBD.a(A_1, uiformatStyle2, A_6, A_3.c);
				}
				else
				{
					JNSBD.a(A_1, uiformatStyle, A_6, A_3.c);
				}
			}
			else
			{
				JNSBD.a(A_1, uiformatStyle, A_6, A_3.c);
			}
			if (A_3.b() && (A_3.c() || flag))
			{
				if (this.D() == VisualStyle.Standard)
				{
					this.a(A_1, A_3, uiformatStyle.BackColor, A_3.c(), flag);
				}
				else
				{
					Pen pen2 = new Pen(uiformatStyle.a(A_3.c(), flag, this.z()));
					JNSBD.a(A_1, pen2, A_3.c);
					if (!A_3.a.IsEmpty)
					{
						JNSBD.a(A_1, pen2, A_3.a);
					}
					pen2.Dispose();
				}
			}
			IL_3E2:
			if (!A_3.a.Size.IsEmpty)
			{
				if (!A_3.b() && !this.t() && this.D() == VisualStyle.Standard)
				{
					Color backColor = uiformatStyle.BackColor;
					if (backColor.IsEmpty)
					{
						backColor = this.b;
					}
					JNSBD.b(A_1, 10, A_3.a, 1, backColor);
				}
				else
				{
					Color color = uiformatStyle.ForeColor;
					if (color == Color.Empty)
					{
						if (!A_3.b())
						{
							color = JNSBD.a(ColorName.GrayText, this.z());
						}
						else
						{
							color = JNSBD.a(ColorName.ControlText, this.z());
						}
					}
					Pen pen3 = new Pen(color);
					JNSBD.b(A_1, 10, A_3.a, 1, pen3);
					pen3.Dispose();
				}
			}
			this.a(A_1, A_3, uiformatStyle, A_5);
			uiformatStyle.b();
		}

		// Token: 0x06000BE7 RID: 3047 RVA: 0x00040CE0 File Offset: 0x0003EEE0
		private void a(Graphics A_1, JNSE A_2, UIFormatStyle A_3, JNSBW A_4)
		{
			CommandStyle commandStyle = this.d(A_2.a);
			if (!A_2.a.Y() || !this.j || A_2.a.ai())
			{
				Color backColor = A_3.BackColor;
				if (backColor.IsEmpty)
				{
					if (this.b.IsEmpty)
					{
						this.b = JNSBD.a(ColorName.Control, this.z());
					}
					backColor = this.b;
				}
				if (commandStyle != CommandStyle.Text)
				{
					this.a(A_1, A_2, backColor);
				}
				if (commandStyle != CommandStyle.Image && A_2.a.Length > 0)
				{
					if (!A_2.b() && this.D() == VisualStyle.Standard)
					{
						if (this.b.IsEmpty)
						{
							this.b = JNSBD.a(ColorName.Control, this.z());
						}
						ControlPaint.DrawStringDisabled(A_1, A_2.a, A_3.a(this.Font), backColor, A_2.b, A_4.a());
						return;
					}
					A_4.a(A_1, A_2.a, A_2.b, A_3.a(this.Font), A_3.c());
				}
			}
		}

		// Token: 0x06000BE8 RID: 3048 RVA: 0x00040DF4 File Offset: 0x0003EFF4
		private void a(Graphics A_1, JNSE A_2, Color A_3)
		{
			Rectangle a_ = A_2.a;
			if (A_2.a.q() == null)
			{
				View view = this.C();
				ImageList imageList = this.a(view, A_2.a);
				if (view == View.LargeIcons && imageList == null)
				{
					view = View.SmallIcons;
					imageList = this.a(view, A_2.a);
				}
				Image image = JNSBD.a(imageList, A_2, view);
				int a_2 = JNSBD.a(imageList, A_2, view);
				if (image != null)
				{
					if (!A_2.a.n().IsEmpty && A_2.a.CommandType == CommandType.ColorPickerCommand)
					{
						ImageAttributes imageAttributes = new ImageAttributes();
						imageAttributes.SetRemapTable(new ColorMap[]
						{
							new ColorMap
							{
								NewColor = (Color)A_2.a.ControlValue,
								OldColor = A_2.a.n()
							}
						}, ColorAdjustType.Bitmap);
						JNSBD.a(A_1, null, image, a_2, imageList, a_, A_2.b(), A_2.c(), A_2.d(), A_3, this.D(), this.t(), imageAttributes);
						imageAttributes.Dispose();
						return;
					}
					JNSBD.a(A_1, null, image, a_2, imageList, a_, A_2.b(), A_2.c(), A_2.d(), A_3, this.D(), this.t(), null);
				}
				return;
			}
			if (!A_2.a.n().IsEmpty && A_2.a.CommandType == CommandType.ColorPickerCommand)
			{
				ImageAttributes imageAttributes2 = new ImageAttributes();
				imageAttributes2.SetRemapTable(new ColorMap[]
				{
					new ColorMap
					{
						NewColor = (Color)A_2.a.ControlValue,
						OldColor = A_2.a.n()
					}
				}, ColorAdjustType.Bitmap);
				JNSBD.a(A_1, A_2.a.q(), null, -1, null, a_, A_2.b(), A_2.c(), A_2.d(), A_3, this.D(), this.t(), imageAttributes2);
				imageAttributes2.Dispose();
				return;
			}
			JNSBD.a(A_1, A_2.a.q(), null, -1, null, a_, A_2.b(), A_2.c(), A_2.d(), A_3, this.D(), this.t(), null);
		}

		// Token: 0x06000BE9 RID: 3049 RVA: 0x00041028 File Offset: 0x0003F228
		private void a(Graphics A_1, Rectangle A_2, UIFormatStyle A_3)
		{
			if (this.P() != null)
			{
				if (this.b != this.e || !this.w() || this.CommandBarType == CommandBarType.Menu)
				{
					bool flag = true;
					Color baseColor = A_3.BackColor;
					if (baseColor.IsEmpty)
					{
						baseColor = JNSBD.a(ColorName.Control, this.z());
					}
					Pen pen;
					if (this.a == null)
					{
						pen = new Pen(ControlPaint.Dark(baseColor, 0.4f));
					}
					else
					{
						pen = this.a.a();
						flag = false;
					}
					if (this.a.d)
					{
						if (!this.P().e)
						{
							A_1.DrawLine(pen, A_2.X, A_2.Y, A_2.Right - 1, A_2.Y);
							A_1.DrawLine(pen, A_2.X, A_2.Y, A_2.X, A_2.Bottom - 1);
							A_1.DrawLine(pen, A_2.Right - 1, A_2.Y, A_2.Right - 1, A_2.Bottom - 1);
							A_1.DrawLine(pen, A_2.X, A_2.Bottom, A_2.Right - 1, A_2.Bottom);
						}
						else
						{
							A_1.DrawLine(pen, A_2.X, A_2.Bottom - 1, A_2.Right - 1, A_2.Bottom - 1);
							A_1.DrawLine(pen, A_2.X, A_2.Y, A_2.X, A_2.Bottom - 1);
							A_1.DrawLine(pen, A_2.Right - 1, A_2.Y, A_2.Right - 1, A_2.Bottom - 1);
						}
					}
					else if (!this.P().e)
					{
						A_1.DrawLine(pen, A_2.X, A_2.Y, A_2.X, A_2.Bottom - 1);
						A_1.DrawLine(pen, A_2.X, A_2.Y, A_2.Right - 1, A_2.Y);
						A_1.DrawLine(pen, A_2.X, A_2.Bottom - 1, A_2.Right - 1, A_2.Bottom - 1);
						A_1.DrawLine(pen, A_2.Right, A_2.Y, A_2.Right, A_2.Bottom - 1);
					}
					else
					{
						A_1.DrawLine(pen, A_2.Right - 1, A_2.Y, A_2.Right - 1, A_2.Bottom - 1);
						A_1.DrawLine(pen, A_2.X, A_2.Y, A_2.Right - 1, A_2.Y);
						A_1.DrawLine(pen, A_2.X, A_2.Bottom - 1, A_2.Right - 1, A_2.Bottom - 1);
					}
					if (flag)
					{
						pen.Dispose();
					}
				}
				A_2.Location = base.PointToScreen(A_2.Location);
				A_2.Width += 4;
				A_2.Height += 4;
				if (this.a == null)
				{
					if (JNSG.b())
					{
						this.a = new JNSAR();
						this.a.b = (!this.j || this.a.e);
						if (!this.a.d && !this.a.e && !this.j)
						{
							this.a.c = false;
						}
						if (!this.j)
						{
							this.a.f = false;
						}
						else if (this.a.e)
						{
							this.a.e = false;
						}
						this.a.a = this.a.e;
						this.a.a(A_2, this.t(), this.D(), this.z());
						return;
					}
				}
				else
				{
					this.a.a(A_2);
				}
			}
		}

		// Token: 0x06000BEA RID: 3050 RVA: 0x00041424 File Offset: 0x0003F624
		public UICommand GetCommandAt(int x, int y)
		{
			JNSE jnse = this.a(x, y);
			if (jnse != null)
			{
				return jnse.a;
			}
			return null;
		}

		// Token: 0x06000BEB RID: 3051 RVA: 0x00041445 File Offset: 0x0003F645
		public UICommand GetCommandAt(Point pt)
		{
			return this.GetCommandAt(pt.X, pt.Y);
		}

		// Token: 0x06000BEC RID: 3052 RVA: 0x0004145C File Offset: 0x0003F65C
		public UICommand GetCommandAt()
		{
			Point point = base.PointToClient(Cursor.Position);
			return this.GetCommandAt(point.X, point.Y);
		}

		// Token: 0x06000BED RID: 3053 RVA: 0x0004148C File Offset: 0x0003F68C
		internal JNSE a(int A_1, int A_2)
		{
			if (this.a == null)
			{
				return null;
			}
			foreach (object obj in this.a)
			{
				JNSE jnse = (JNSE)obj;
				if (jnse.c.Contains(A_1, A_2) && jnse.a())
				{
					return jnse;
				}
			}
			if (this.a != null)
			{
				JNSCZ childMenu = this.a;
				while (childMenu != null && !childMenu.IsDisposed)
				{
					Point point = base.PointToScreen(new Point(A_1, A_2));
					Point point2 = childMenu.PointToClient(point);
					JNSE jnse2 = childMenu.a(point2.X, point2.Y);
					if (jnse2 != null)
					{
						return jnse2;
					}
					childMenu = childMenu.ChildMenu;
				}
			}
			return null;
		}

		// Token: 0x06000BEE RID: 3054 RVA: 0x00041568 File Offset: 0x0003F768
		public Rectangle GetCommandBounds(UICommand command)
		{
			if (this.b)
			{
				this.Z();
			}
			if (this.a != null)
			{
				foreach (object obj in this.a)
				{
					JNSE jnse = (JNSE)obj;
					if (jnse.a == command)
					{
						return jnse.c;
					}
				}
			}
			if (this.a != null)
			{
				return this.a.d(command);
			}
			return Rectangle.Empty;
		}

		// Token: 0x06000BEF RID: 3055 RVA: 0x00041600 File Offset: 0x0003F800
		internal void g(object A_1, EventArgs A_2)
		{
			this.X();
		}

		// Token: 0x06000BF0 RID: 3056 RVA: 0x00041608 File Offset: 0x0003F808
		private void g(JNSE A_1)
		{
			if (A_1.a.Control != null && A_1.a.Control is UIComboBase)
			{
				UIComboBase uicomboBase = A_1.a.Control as UIComboBase;
				uicomboBase.b(false);
			}
		}

		// Token: 0x06000BF1 RID: 3057 RVA: 0x0004164C File Offset: 0x0003F84C
		private void h(JNSE A_1)
		{
			if (A_1.d && A_1.a.Control != null)
			{
				if (A_1.a.Control is UIComboBase)
				{
					UIComboBase uicomboBase = A_1.a.Control as UIComboBase;
					uicomboBase.b(true);
					return;
				}
			}
			else if (base.ContainsFocus)
			{
				this.CommandManager.b(false);
			}
		}

		// Token: 0x06000BF2 RID: 3058 RVA: 0x000416AD File Offset: 0x0003F8AD
		internal void aw()
		{
			if (this.P() == null)
			{
				this.a = Cursor.Position;
				if (this.I())
				{
					this.az();
					return;
				}
				this.aA();
			}
		}

		// Token: 0x06000BF3 RID: 3059 RVA: 0x000416D8 File Offset: 0x0003F8D8
		internal void ax()
		{
			this.a(null, null);
			this.CommandManager.d(this);
			this.a = Cursor.Position;
			int num = 0;
			if (this.d != null)
			{
				num = this.d.a + 1;
			}
			if (num >= this.a.Count && this.e == null)
			{
				num = 0;
			}
			if (this.e != null && this.e.c())
			{
				this.e.c(false);
			}
			for (int i = num; i < this.a.Count; i++)
			{
				JNSE jnse = (JNSE)this.a.a(i);
				if (jnse.b() && !jnse.a.ag() && jnse.a())
				{
					if (jnse.d)
					{
						this.h(jnse);
					}
					this.d = true;
					this.e(jnse);
					return;
				}
			}
			if (this.e != null)
			{
				this.ay();
			}
		}

		// Token: 0x06000BF4 RID: 3060 RVA: 0x000417C8 File Offset: 0x0003F9C8
		private void ay()
		{
			if (this.d != null)
			{
				if (this.d.d)
				{
					this.g(this.d);
				}
				else if (this.P() != null)
				{
					this.e.c(true);
					this.aP();
					return;
				}
				if (this.a(CommandCloseReason.CommandFocused))
				{
					this.d.c(false);
					if (this.d.a != null)
					{
						this.d.a.at();
					}
					this.d = null;
					if (base.ContainsFocus)
					{
						this.CommandManager.b(false);
					}
				}
			}
			this.e.c(true);
		}

		// Token: 0x06000BF5 RID: 3061 RVA: 0x00041870 File Offset: 0x0003FA70
		internal void a(JNSE A_1, bool A_2, bool A_3)
		{
			if (this.a.a(A_1))
			{
				this.a = Cursor.Position;
				this.d = A_1;
				this.d.c(true);
			}
			else if (A_1 != null && this.e == A_1)
			{
				this.ay();
			}
			if (A_2)
			{
				this.ax();
				return;
			}
			if (A_3)
			{
				this.az();
			}
		}

		// Token: 0x06000BF6 RID: 3062 RVA: 0x000418D0 File Offset: 0x0003FAD0
		internal void az()
		{
			this.a(null, null);
			this.a = Cursor.Position;
			this.CommandManager.d(this);
			int num = 0;
			if (this.d != null)
			{
				num = this.d.a - 1;
			}
			else if (this.e != null && this.e.c())
			{
				num = this.a.Count - 1;
			}
			if (num < 0)
			{
				if (this.e != null)
				{
					num = -1;
				}
				else
				{
					num = this.a.Count - 1;
				}
			}
			if (this.e != null && this.e.c())
			{
				this.e.c(false);
			}
			for (int i = num; i >= 0; i--)
			{
				JNSE jnse = (JNSE)this.a.a(i);
				if (jnse.b() && !jnse.a.ag() && jnse.a())
				{
					this.d = true;
					this.h(jnse);
					this.e(jnse);
					return;
				}
			}
			if (this.e != null)
			{
				this.ay();
			}
		}

		// Token: 0x06000BF7 RID: 3063 RVA: 0x000419D8 File Offset: 0x0003FBD8
		private void aA()
		{
			if (this.W() != null)
			{
				UICommand uicommand = this.W().a;
				if (uicommand.IsEnabled && uicommand.Commands.Count > 0)
				{
					this.d = true;
					this.c = true;
					this.a(this.W(), true);
					return;
				}
				if (this.d.a.Control is UIComboBase)
				{
					UIComboBase uicomboBase = this.d.a.Control as UIComboBase;
					JNSBD.a(uicomboBase);
					uicomboBase.DroppedDown = true;
					return;
				}
			}
			else if (this.e != null && this.e.c())
			{
				this.a(this.e, base.PointToScreen(this.e.c.Location));
			}
		}

		// Token: 0x06000BF8 RID: 3064 RVA: 0x00041A9E File Offset: 0x0003FC9E
		internal void aB()
		{
			if (this.P() == null)
			{
				this.a = Cursor.Position;
				if (!this.I())
				{
					this.c = false;
					this.az();
					this.c = true;
					return;
				}
				this.aA();
			}
		}

		// Token: 0x06000BF9 RID: 3065 RVA: 0x00041AD6 File Offset: 0x0003FCD6
		internal void aC()
		{
			if (this.P() == null)
			{
				this.a = Cursor.Position;
				if (this.I())
				{
					this.aA();
					return;
				}
				this.c = false;
				this.ax();
				this.c = true;
			}
		}

		// Token: 0x06000BFA RID: 3066 RVA: 0x00041B0E File Offset: 0x0003FD0E
		internal void aD()
		{
			if (this.P() == null)
			{
				this.a = Cursor.Position;
				if (this.I())
				{
					this.ax();
					return;
				}
				this.aA();
			}
		}

		// Token: 0x06000BFB RID: 3067 RVA: 0x00041B38 File Offset: 0x0003FD38
		internal bool a(char A_1)
		{
			A_1 = char.ToLower(A_1);
			if (this.P() == null)
			{
				for (int i = 0; i < this.a.Count; i++)
				{
					UICommand uicommand = this.a[i];
					if (uicommand.af() && uicommand.IsEnabled && uicommand.ah() && base.Enabled && uicommand.CommandType != CommandType.Separator)
					{
						CommandStyle commandStyle = this.d(uicommand);
						if (commandStyle != CommandStyle.Image)
						{
							char c = char.ToLower(uicommand.Mnemonic);
							if (A_1 == c)
							{
								this.e(this.a.a(uicommand));
								if (!uicommand.IsParent)
								{
									base.Update();
									uicommand.ar();
									this.e(null);
									return true;
								}
								if (this.W() != null)
								{
									this.c = true;
									this.a(this.W(), true);
									this.a = Cursor.Position;
									return true;
								}
							}
						}
					}
				}
			}
			return false;
		}

		// Token: 0x06000BFC RID: 3068 RVA: 0x00041C2C File Offset: 0x0003FE2C
		internal bool a(Shortcut A_1, UICommandCollection A_2, Control A_3, Message A_4)
		{
			if (!base.Enabled || !base.Visible)
			{
				return false;
			}
			if (this.c != null)
			{
				foreach (object obj in this.c.Commands)
				{
					UICommand uicommand = (UICommand)obj;
					if (uicommand.IsEnabled && uicommand.ah() && uicommand.Shortcut == A_1)
					{
						if (A_3 == null || A_3.PreProcessControlMessage(ref A_4) == PreProcessControlState.MessageNotNeeded)
						{
							this.v = true;
							uicommand.ar();
							this.v = false;
						}
						else if (A_3 != null)
						{
							JNSBI.b b = default(JNSBI.b);
							b.a = A_4.HWnd;
							b.c = A_4.LParam;
							b.b = A_4.WParam;
							b.a = A_4.Msg;
							JNSBI.a(ref b);
							JNSBI.b(ref b);
						}
						return true;
					}
				}
			}
			foreach (object obj2 in A_2)
			{
				UICommand uicommand2 = (UICommand)obj2;
				if (uicommand2.IsEnabled && uicommand2.ah())
				{
					if (uicommand2.Shortcut == A_1)
					{
						if (A_3 == null || A_3.PreProcessControlMessage(ref A_4) == PreProcessControlState.MessageNotNeeded)
						{
							this.v = true;
							uicommand2.ar();
							this.v = false;
						}
						else if (A_3 != null)
						{
							JNSBI.b b2 = default(JNSBI.b);
							b2.a = A_4.HWnd;
							b2.c = A_4.LParam;
							b2.b = A_4.WParam;
							b2.a = A_4.Msg;
							JNSBI.a(ref b2);
							JNSBI.b(ref b2);
						}
						return true;
					}
					if (uicommand2.Commands.Count > 0 && this.a(A_1, uicommand2.Commands, A_3, A_4))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06000BFD RID: 3069 RVA: 0x00041E58 File Offset: 0x00040058
		internal Form aE()
		{
			return this.a;
		}

		// Token: 0x06000BFE RID: 3070 RVA: 0x00041E60 File Offset: 0x00040060
		internal void a(Form A_1)
		{
			if (this.a != A_1)
			{
				if (this.a != null)
				{
					this.a.MdiChildActivate -= this.i;
				}
				this.a = A_1;
				if (this.a != null)
				{
					this.a.MdiChildActivate += this.i;
				}
			}
		}

		// Token: 0x06000BFF RID: 3071 RVA: 0x00041EBB File Offset: 0x000400BB
		internal Form aF()
		{
			return this.b;
		}

		// Token: 0x06000C00 RID: 3072 RVA: 0x00041EC4 File Offset: 0x000400C4
		private void aG()
		{
			if (this.b != null)
			{
				this.b.SizeChanged -= this.h;
			}
			if (this.a != null && this.a == CommandBarType.Menu)
			{
				this.b = this.a.ActiveMdiChild;
				if (this.b != null)
				{
					this.b.SizeChanged += this.h;
					this.h(this.b.WindowState == FormWindowState.Maximized);
				}
				else
				{
					this.h(false);
				}
				this.X();
				return;
			}
			this.h(false);
		}

		// Token: 0x06000C01 RID: 3073 RVA: 0x00041F5C File Offset: 0x0004015C
		private void h(object A_1, EventArgs A_2)
		{
			if (this.b != null && this.a == CommandBarType.Menu)
			{
				this.h(this.b.WindowState == FormWindowState.Maximized);
				return;
			}
			this.h(false);
		}

		// Token: 0x06000C02 RID: 3074 RVA: 0x00041F8B File Offset: 0x0004018B
		internal void aH()
		{
			if (this.b != null)
			{
				this.b.Close();
			}
		}

		// Token: 0x06000C03 RID: 3075 RVA: 0x00041FA0 File Offset: 0x000401A0
		internal void aI()
		{
			if (this.b != null)
			{
				this.b.WindowState = FormWindowState.Normal;
			}
		}

		// Token: 0x06000C04 RID: 3076 RVA: 0x00041FB6 File Offset: 0x000401B6
		internal void aJ()
		{
			if (this.b != null)
			{
				this.b.WindowState = FormWindowState.Minimized;
			}
		}

		// Token: 0x06000C05 RID: 3077 RVA: 0x00041FCC File Offset: 0x000401CC
		internal bool aK()
		{
			if (this.b != null)
			{
				return this.b.WindowState == FormWindowState.Maximized;
			}
			return this.w;
		}

		// Token: 0x06000C06 RID: 3078 RVA: 0x00041FEB File Offset: 0x000401EB
		internal void h(bool A_1)
		{
			if (this.w != A_1)
			{
				this.w = A_1;
				if (!A_1)
				{
					this.a = null;
					this.c = null;
				}
				else
				{
					this.Wrappable = InheritableBoolean.True;
				}
				this.X();
			}
		}

		// Token: 0x06000C07 RID: 3079 RVA: 0x0004201D File Offset: 0x0004021D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetCommands()
		{
			this.Commands.c();
		}

		// Token: 0x06000C08 RID: 3080 RVA: 0x0004202C File Offset: 0x0004022C
		private UICommandBar b(Form A_1)
		{
			foreach (object obj in A_1.Controls)
			{
				Control control = (Control)obj;
				if (control is UICommandBar)
				{
					return (UICommandBar)control;
				}
			}
			foreach (Form a_ in A_1.OwnedForms)
			{
				UICommandBar uicommandBar = this.b(a_);
				if (uicommandBar != null)
				{
					return uicommandBar;
				}
			}
			return null;
		}

		// Token: 0x06000C09 RID: 3081 RVA: 0x000420CC File Offset: 0x000402CC
		internal void aL()
		{
			this.Controls.Clear();
			if (this.a.a != null)
			{
				UICommandCollection uicommandCollection = this.a.a();
				if (uicommandCollection != null)
				{
					this.a.g();
					this.a = uicommandCollection;
				}
			}
		}

		// Token: 0x06000C0A RID: 3082 RVA: 0x00042112 File Offset: 0x00040312
		private void i(object A_1, EventArgs A_2)
		{
			if (this.aE() != null && this.aE().IsMdiContainer)
			{
				this.aG();
			}
		}

		// Token: 0x06000C0B RID: 3083 RVA: 0x00042130 File Offset: 0x00040330
		internal bool aM()
		{
			for (int i = 0; i < this.a.Count; i++)
			{
				JNSE jnse = (JNSE)this.a.a(i);
				if (jnse.b() && jnse.a.X())
				{
					this.a = Cursor.Position;
					this.e(jnse);
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000C0C RID: 3084 RVA: 0x00042190 File Offset: 0x00040390
		private void f(UICommand A_1)
		{
			JNSE jnse = this.a.a(A_1);
			if (jnse != null)
			{
				this.a(jnse, false);
				return;
			}
			foreach (object obj in this.a)
			{
				JNSE jnse2 = (JNSE)obj;
				if (!jnse2.a.ag() && this.a(A_1.Key, jnse2.a))
				{
					jnse = jnse2;
					break;
				}
			}
			if (jnse != null && this.a(CommandCloseReason.CommandFocused))
			{
				UIPopupSettings baseSettings = this.c(jnse.a);
				this.a(new JNSCZ(jnse.a.Commands, jnse, this, baseSettings, true)
				{
					d = this.j
				});
				this.P().a(A_1, base.PointToScreen(jnse.c.Location));
			}
		}

		// Token: 0x06000C0D RID: 3085 RVA: 0x00042288 File Offset: 0x00040488
		internal bool a(string A_1, UICommand A_2)
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			foreach (object obj in A_2.Commands)
			{
				UICommand uicommand = (UICommand)obj;
				if (string.Compare(A_1, uicommand.Key, true, invariantCulture) == 0)
				{
					return true;
				}
				if (this.a(A_1, uicommand))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000C0E RID: 3086 RVA: 0x00042308 File Offset: 0x00040508
		internal void aN()
		{
			if (this.a != null)
			{
				this.f = Point.Empty;
				this.a = null;
			}
			if (this.a != null)
			{
				this.a.d = false;
			}
			this.f = Point.Empty;
		}

		// Token: 0x06000C0F RID: 3087 RVA: 0x00042344 File Offset: 0x00040544
		protected override void OnParentChanged(EventArgs e)
		{
			base.OnParentChanged(e);
			Control control = JNSBD.b(this);
			if (control != null && !(control is UIRebar) && !(control is JNSAV))
			{
				throw new InvalidOperationException();
			}
			Form a_ = JNSBD.a(this);
			this.a(a_);
		}

		// Token: 0x06000C10 RID: 3088 RVA: 0x00042386 File Offset: 0x00040586
		protected override void OnLocationChanged(EventArgs e)
		{
			base.OnLocationChanged(e);
			if (this.f && this.a != BarsDockStyle.Floating)
			{
				this.d(this.Location);
			}
			if (this.a != null)
			{
				this.a.l();
			}
		}

		// Token: 0x06000C11 RID: 3089 RVA: 0x000423C0 File Offset: 0x000405C0
		protected override void OnResize(EventArgs e)
		{
			base.OnResize(e);
			if (this.j)
			{
				if (base.Width < this.ak())
				{
					base.Width = this.ak();
					return;
				}
			}
			else if (base.Height < this.ak())
			{
				base.Height = this.ak();
				return;
			}
			if (this.K() != null)
			{
				this.a.j();
				return;
			}
			this.X();
		}

		// Token: 0x06000C12 RID: 3090 RVA: 0x0004242C File Offset: 0x0004062C
		protected override void OnMouseLeave(EventArgs e)
		{
			base.OnMouseLeave(e);
			this.aO();
		}

		// Token: 0x06000C13 RID: 3091 RVA: 0x0004243C File Offset: 0x0004063C
		protected override void OnBindingContextChanged(EventArgs e)
		{
			if (this.Controls.Count == 0)
			{
				foreach (object obj in this.a)
				{
					UICommand uicommand = (UICommand)obj;
					if (uicommand.Control is UIComboBox)
					{
						uicommand.Control.BindingContext = this.BindingContext;
					}
				}
			}
			base.OnBindingContextChanged(e);
		}

		// Token: 0x06000C14 RID: 3092 RVA: 0x000424C0 File Offset: 0x000406C0
		internal void aO()
		{
			if (this.a != null)
			{
				this.a.d(null);
			}
			this.e(null);
			if (!base.ClientRectangle.Contains(base.PointToClient(Cursor.Position)))
			{
				this.U();
			}
			if (this.a != null)
			{
				this.a.c(false);
			}
			if (this.e != null)
			{
				this.e.c(false);
			}
		}

		// Token: 0x06000C15 RID: 3093 RVA: 0x00042534 File Offset: 0x00040734
		protected override void OnMouseUp(MouseEventArgs e)
		{
			base.OnMouseUp(e);
			if (this.a != null)
			{
				this.a.a();
			}
			else
			{
				if (this.a != null)
				{
					this.a.a(e);
				}
				JNSE jnse = this.a(e.X, e.Y);
				if (jnse != null && jnse.d)
				{
					this.a(CommandCloseReason.CommandClicked);
					if (jnse != null && (!jnse.d || !this.j))
					{
						jnse.c(false);
						jnse.d(false);
						jnse.a.ar();
					}
				}
				if (this.a != null)
				{
					this.a.d = false;
				}
				this.f = Point.Empty;
			}
			this.b(null);
			if (this.W() != null)
			{
				if (this.d.a != null)
				{
					if (this.d.a.X())
					{
						this.d.c(true);
					}
				}
				else
				{
					this.d.c(true);
				}
			}
			if (this.P() == null)
			{
				this.c = false;
			}
		}

		// Token: 0x06000C16 RID: 3094 RVA: 0x0004263C File Offset: 0x0004083C
		internal void a(JNSE A_1, Point A_2)
		{
			this.a(A_1);
			if (this.a(CommandCloseReason.CommandFocused))
			{
				UIPopupSettings baseSettings = this.c(this.a);
				JNSCZ jnscz = new JNSCZ(this.a.Commands, A_1, this, baseSettings, true);
				jnscz.m = true;
				jnscz.d = this.j;
				this.a(jnscz);
				jnscz.b(A_2);
			}
		}

		// Token: 0x06000C17 RID: 3095 RVA: 0x0004269C File Offset: 0x0004089C
		protected override void OnMouseDown(MouseEventArgs e)
		{
			base.OnMouseDown(e);
			JNSE jnse = this.c;
			this.U();
			this.c = jnse;
			if (!this.Q())
			{
				this.a = Point.Empty;
				return;
			}
			if (this.CommandManager != null)
			{
				if (this.CommandManager.q)
				{
					return;
				}
				if (base.ContainsFocus)
				{
					this.CommandManager.b(true);
				}
			}
			if (e.Button == MouseButtons.Right)
			{
				if (this.CommandManager.ShowQuickCustomizeMenu)
				{
					this.CommandManager.b(this);
				}
				return;
			}
			JNSE jnse2 = null;
			if (this.P() != null)
			{
				jnse2 = this.P().a;
			}
			this.CommandManager.a(CommandCloseReason.AppClicked);
			if (e.Button == MouseButtons.Left)
			{
				if (this.a != null && this.a.c.Contains(e.X, e.Y))
				{
					this.f = new Point(e.X, e.Y);
					this.a.d = true;
					return;
				}
				if (this.a != null)
				{
					this.a.b(e);
				}
				if (this.e != null && this.e.c.Contains(e.X, e.Y))
				{
					this.a(this.e, base.PointToScreen(this.e.c.Location));
				}
				JNSE jnse3 = this.a(e.X, e.Y);
				if (jnse3 != null)
				{
					if (jnse3.a.d() && (this.a != CommandBarType.Menu || !jnse3.a.IsParent) && !jnse3.a.Contains(e.X, e.Y))
					{
						this.b(jnse3);
						this.e(jnse3);
						jnse3.d(true);
					}
					if (jnse3.a.IsParent && jnse3.b() && jnse3 != jnse2)
					{
						if (this.a != CommandBarType.Menu)
						{
							if (!jnse3.a.Contains(e.X, e.Y))
							{
								return;
							}
							jnse3.e = true;
						}
						else
						{
							this.c = true;
						}
						if (jnse3 != jnse2)
						{
							this.a(jnse3, false);
						}
					}
				}
			}
		}

		// Token: 0x06000C18 RID: 3096 RVA: 0x000428C4 File Offset: 0x00040AC4
		private void aP()
		{
			if (this.a == null)
			{
				this.a = new Timer();
				this.a.Tick += this.j;
			}
			this.a.Interval = 350;
			this.a.Start();
		}

		// Token: 0x06000C19 RID: 3097 RVA: 0x00042918 File Offset: 0x00040B18
		private void aQ()
		{
			if (this.a != null)
			{
				try
				{
					this.a.Stop();
					Timer timer = this.a;
					this.a = null;
					timer.Stop();
					timer.Tick -= this.j;
					if (timer != null)
					{
						timer.Dispose();
					}
				}
				catch
				{
				}
			}
		}

		// Token: 0x06000C1A RID: 3098 RVA: 0x00042980 File Offset: 0x00040B80
		private void j(object A_1, EventArgs A_2)
		{
			try
			{
				this.aQ();
				if (this.P() != null && !this.P().Bounds.Contains(Cursor.Position) && this.a(CommandCloseReason.CommandFocused))
				{
					this.CommandManager.d(null);
					this.a(null);
					Point pt = base.PointToClient(Cursor.Position);
					if (!base.ClientRectangle.Contains(pt))
					{
						this.e(null);
						if (this.e != null)
						{
							this.e.c(false);
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x06000C1B RID: 3099 RVA: 0x00042A20 File Offset: 0x00040C20
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new Control.ControlCollection Controls
		{
			get
			{
				return base.Controls;
			}
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x06000C1C RID: 3100 RVA: 0x00042A28 File Offset: 0x00040C28
		// (set) Token: 0x06000C1D RID: 3101 RVA: 0x00042AA7 File Offset: 0x00040CA7
		[Description("The cursor that is displayed when the mouse pointer is over the command.")]
		[Localizable(true)]
		[Browsable(false)]
		public override Cursor Cursor
		{
			get
			{
				Point pt = base.PointToClient(Cursor.Position);
				if (this.a != null)
				{
					if (this.a.c.Contains(pt))
					{
						return Cursors.SizeAll;
					}
				}
				else
				{
					JNSE jnse = this.a(pt.X, pt.Y);
					if (jnse != null && jnse.a != null && jnse.a.Cursor != null)
					{
						return jnse.a.Cursor;
					}
				}
				return base.Cursor;
			}
			set
			{
				base.Cursor = value;
			}
		}

		// Token: 0x06000C1E RID: 3102 RVA: 0x00042AB0 File Offset: 0x00040CB0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeCursor()
		{
			return false;
		}

		// Token: 0x06000C1F RID: 3103 RVA: 0x00042AB4 File Offset: 0x00040CB4
		internal bool b(int A_1, int A_2)
		{
			Size dragSize = SystemInformation.DragSize;
			Rectangle rectangle = new Rectangle(this.f.X - dragSize.Width, this.f.Y - dragSize.Height, dragSize.Width * 2, dragSize.Height * 2);
			return !rectangle.Contains(A_1, A_2);
		}

		// Token: 0x06000C20 RID: 3104 RVA: 0x00042B14 File Offset: 0x00040D14
		protected override void OnDoubleClick(EventArgs e)
		{
			base.OnDoubleClick(e);
			Point pt = base.PointToClient(Cursor.Position);
			JNSE jnse = this.a(pt.X, pt.Y);
			if (jnse != null && jnse.a.IsParent)
			{
				using (IEnumerator enumerator = jnse.a.Commands.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						UICommand uicommand = (UICommand)obj;
						if (uicommand.IsEnabled && uicommand.IsVisible && uicommand.P())
						{
							uicommand.ar();
						}
					}
					return;
				}
			}
			if (!this.t && this.a != null && this.a.c.Contains(pt))
			{
				if (this.j)
				{
					base.Width = this.al();
					return;
				}
				base.Height = this.al();
			}
		}

		// Token: 0x06000C21 RID: 3105 RVA: 0x00042C08 File Offset: 0x00040E08
		protected override void OnMouseMove(MouseEventArgs e)
		{
			base.OnMouseMove(e);
			if (!this.Q())
			{
				return;
			}
			if (this.a != null)
			{
				this.a.b(Cursor.Position);
				return;
			}
			if (this.a != null && this.a.d && !this.f.IsEmpty)
			{
				if (this.b(e.X, e.Y) && this.a == null)
				{
					this.af();
					this.a = new JNSCT(this.CommandManager, this, this.f);
				}
				return;
			}
			if (this.CommandManager == null)
			{
				return;
			}
			if (!this.CommandManager.e(this))
			{
				return;
			}
			if (this.a == null && this.aE() != null && !this.aE().ContainsFocus && !this.aE().IsMdiChild)
			{
				return;
			}
			if (this.CommandManager.q)
			{
				return;
			}
			if (this.a != null && this.a.a(e))
			{
				this.b(this.a.a());
			}
			if (this.e != null && (this.e.d || e.Button == MouseButtons.None))
			{
				if (this.e.c.Contains(e.X, e.Y))
				{
					this.ay();
					this.a(this.q(), this.e);
					return;
				}
				this.e.c(false);
			}
			JNSE jnse = this.a(e.X, e.Y);
			this.d(jnse);
			if (jnse != null && this.a != CommandBarType.Menu)
			{
				if (jnse != this.b && this.P() != null)
				{
					this.aP();
				}
				else
				{
					this.aQ();
				}
			}
			if (e.Button != MouseButtons.Left)
			{
				this.e(jnse);
				return;
			}
			if (jnse != null && jnse.d)
			{
				jnse.d(true);
				return;
			}
			if (this.S() != null)
			{
				this.S().d(false);
				this.S().c(true);
				return;
			}
			this.e(jnse);
		}

		// Token: 0x06000C22 RID: 3106 RVA: 0x00042E08 File Offset: 0x00041008
		protected override void OnEnabledChanged(EventArgs e)
		{
			base.OnEnabledChanged(e);
			this.X();
		}

		// Token: 0x06000C23 RID: 3107 RVA: 0x00042E17 File Offset: 0x00041017
		protected override void OnFontChanged(EventArgs e)
		{
			base.OnFontChanged(e);
			if (this.K() != null)
			{
				this.a.j();
				return;
			}
			this.X();
		}

		// Token: 0x06000C24 RID: 3108 RVA: 0x00042E3A File Offset: 0x0004103A
		protected override AccessibleObject CreateAccessibilityInstance()
		{
			return new JNSBU(this);
		}

		// Token: 0x06000C25 RID: 3109 RVA: 0x00042E44 File Offset: 0x00041044
		protected override void OnVisibleChanged(EventArgs e)
		{
			base.OnVisibleChanged(e);
			if (this.e)
			{
				return;
			}
			Control control = JNSBD.b(this);
			if (control != null && control.Visible)
			{
				this.l = !base.Visible;
			}
			else if (control == null && this.a == BarsDockStyle.Floating)
			{
				this.l = !base.Visible;
			}
			if (this.a == BarsDockStyle.Floating && !this.a)
			{
				if (base.Visible && control == null)
				{
					if (this.CommandManager != null && this.a == null)
					{
						this.e = true;
						JNSAV jnsav = new JNSAV(this);
						this.Size = this.FloatingSize;
						this.a = jnsav;
						jnsav.a(this.FloatingLocation);
						this.e = false;
						this.Z();
						return;
					}
				}
				else if (!base.Visible && control != null && control.Visible && this.K() != null)
				{
					this.a(null);
				}
			}
		}

		// Token: 0x06000C26 RID: 3110 RVA: 0x00042F2B File Offset: 0x0004112B
		protected override void OnLeave(EventArgs e)
		{
			base.OnLeave(e);
			this.e(null);
			if (this.S() != null)
			{
				this.S().d(false);
				this.S().c(false);
			}
		}

		// Token: 0x06000C27 RID: 3111 RVA: 0x00042F5B File Offset: 0x0004115B
		protected override void OnLostFocus(EventArgs e)
		{
			base.OnLostFocus(e);
			this.e(null);
			if (this.S() != null)
			{
				this.S().d(false);
				this.S().c(false);
			}
		}

		// Token: 0x06000C28 RID: 3112 RVA: 0x00042F8B File Offset: 0x0004118B
		internal int aR()
		{
			return this.k;
		}

		// Token: 0x06000C29 RID: 3113 RVA: 0x00042F94 File Offset: 0x00041194
		internal void h(int A_1)
		{
			if (this.k != A_1)
			{
				Graphics graphics = base.CreateGraphics();
				if (this.k >= 0)
				{
					this.b(graphics);
				}
				this.k = A_1;
				if (this.k >= 0)
				{
					this.b(graphics);
				}
				graphics.Dispose();
			}
		}

		// Token: 0x06000C2A RID: 3114 RVA: 0x00042FE0 File Offset: 0x000411E0
		internal bool e(Point A_1)
		{
			if (!base.Visible)
			{
				return false;
			}
			Point pt = base.PointToClient(A_1);
			return base.ClientRectangle.Contains(pt) || (this.P() != null && this.P().a(A_1) != null);
		}

		// Token: 0x06000C2B RID: 3115 RVA: 0x0004302E File Offset: 0x0004122E
		internal void aS()
		{
			this.h(-1);
			if (this.P() != null)
			{
				this.P().m();
			}
		}

		// Token: 0x06000C2C RID: 3116 RVA: 0x0004304C File Offset: 0x0004124C
		private int g(UICommand A_1)
		{
			int num = 0;
			foreach (object obj in this.a)
			{
				UICommand uicommand = (UICommand)obj;
				if (uicommand == A_1)
				{
					return num;
				}
				if (uicommand.IsVisible)
				{
					num++;
				}
			}
			return -1;
		}

		// Token: 0x06000C2D RID: 3117 RVA: 0x000430BC File Offset: 0x000412BC
		private int a(JNSE A_1, Point A_2, ref bool A_3, bool A_4)
		{
			int num = -1;
			if (A_1 != null)
			{
				if (this.j)
				{
					if (A_2.X > A_1.c.Left + A_1.c.Width / 2)
					{
						A_3 = true;
					}
					else
					{
						A_3 = false;
					}
				}
				else if (A_2.Y > A_1.c.Top + A_1.c.Height / 2)
				{
					A_3 = true;
				}
				else
				{
					A_3 = false;
				}
				if (A_1.a.ag())
				{
					num = A_1.a;
					if (A_1.a != null)
					{
						if (A_4)
						{
							num = this.Commands.IndexOf(A_1.a);
						}
						else
						{
							num = this.g(A_1.a);
						}
					}
					if (A_3)
					{
						num++;
						A_3 = false;
					}
					else
					{
						num--;
						A_3 = true;
					}
				}
				else
				{
					num = A_1.a;
					if (A_1.a != null)
					{
						if (A_4)
						{
							num = this.Commands.IndexOf(A_1.a);
						}
						else
						{
							num = this.g(A_1.a);
						}
					}
				}
			}
			else if (this.a != null)
			{
				if (this.a.c.Contains(A_2.X, A_2.Y))
				{
					num = 0;
					A_3 = false;
				}
			}
			else
			{
				Rectangle clientRectangle = base.ClientRectangle;
				if (this.j)
				{
					clientRectangle.Width = 15;
				}
				else
				{
					clientRectangle.Height = 15;
				}
				if (clientRectangle.Contains(A_2.X, A_2.Y))
				{
					num = 0;
					A_3 = false;
				}
			}
			if (this.e != null && num < 0 && this.e.c.Contains(A_2.X, A_2.Y))
			{
				num = this.Commands.Count - 1;
				A_3 = true;
			}
			return num;
		}

		// Token: 0x06000C2E RID: 3118 RVA: 0x00043274 File Offset: 0x00041474
		internal void a(UICommand A_1, Point A_2, UICommandCollection A_3, bool A_4)
		{
			try
			{
				if (this.P() != null)
				{
					JNSCZ jnscz = this.P().a(A_2);
					if (jnscz != null)
					{
						jnscz.b(A_1, A_2, A_3, A_4);
						return;
					}
				}
				bool flag = false;
				if (A_3 != null)
				{
					flag = this.Commands.Contains(A_1);
				}
				Point a_ = base.PointToClient(A_2);
				JNSE jnse = this.a(a_.X, a_.Y);
				bool flag2 = false;
				int num = this.a(jnse, a_, ref flag2, false);
				if (this.x != flag2)
				{
					if (this.k >= 0)
					{
						Graphics graphics = base.CreateGraphics();
						this.b(graphics);
						this.k = -1;
						graphics.Dispose();
					}
					this.x = flag2;
				}
				if (flag && !A_4)
				{
					JNSE jnse2 = this.a.a(A_1);
					if (jnse2 != null)
					{
						if (jnse2.a == num || (jnse2.a - 1 == num && flag2) || (jnse2.a + 1 == num && !flag2))
						{
							num = -1;
						}
						if (jnse2 == jnse)
						{
							jnse = null;
						}
					}
				}
				this.h(num);
				if (jnse != null && jnse.a.IsParent && A_1 != jnse.a.BaseCommand && A_1.BaseCommand != jnse.a.BaseCommand)
				{
					if (this.P() == null || this.P().a != jnse)
					{
						UIPopupSettings baseSettings = this.c(jnse.a);
						JNSCZ jnscz2 = new JNSCZ(jnse.a.Commands, jnse, this, baseSettings, false);
						this.a(jnscz2);
						jnscz2.b(base.PointToScreen(jnse.c.Location));
						base.Invalidate();
					}
				}
				else if (this.P() != null)
				{
					this.a(null);
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		// Token: 0x06000C2F RID: 3119 RVA: 0x00043448 File Offset: 0x00041648
		internal void b(UICommand A_1, Point A_2, UICommandCollection A_3, bool A_4)
		{
			if (this.P() != null)
			{
				JNSCZ jnscz = this.P().a(A_2);
				if (jnscz != null)
				{
					jnscz.a(A_1, A_2, A_3, A_4);
					return;
				}
			}
			UICommand uicommand = A_1;
			if (A_4)
			{
				uicommand = A_1.Clone();
				if (A_1.l())
				{
					uicommand.a = CommandMergeType.Add;
				}
			}
			Point a_ = base.PointToClient(A_2);
			JNSE a_2;
			if (this.j)
			{
				a_2 = this.a(a_.X, 4);
			}
			else
			{
				a_2 = this.a(4, a_.Y);
			}
			bool flag = false;
			int num = this.a(a_2, a_, ref flag, true);
			bool flag2 = false;
			if (A_3 != null)
			{
				flag2 = this.Commands.Contains(A_1);
			}
			int num2 = -1;
			if (flag2 && !A_4)
			{
				JNSE jnse = this.a.a(A_1);
				if (jnse != null)
				{
					if (jnse.a == num || (jnse.a - 1 == num && flag) || (jnse.a + 1 == num && !flag))
					{
						this.h(-1);
						this.a(null);
						return;
					}
					num2 = jnse.a;
				}
			}
			if (A_3 != null && !A_4)
			{
				if (A_1.l())
				{
					if (A_3 == this.a && num >= 0)
					{
						if (this.a.a != null && this.a.a.Contains(A_1))
						{
							this.a.a.Remove(A_1);
						}
						this.a.Remove(A_1);
					}
					else
					{
						uicommand = A_1.Clone();
						uicommand.a = CommandMergeType.Add;
						InheritableBoolean inheritableBoolean = A_1.d;
						A_1.Visible = InheritableBoolean.False;
						uicommand.d = inheritableBoolean;
						uicommand.b(null);
					}
				}
				if (A_3.Contains(A_1))
				{
					if (A_3.a is UICommandBar)
					{
						if (!((UICommandBar)A_3.a).ap())
						{
							A_3.Remove(A_1);
						}
					}
					else
					{
						A_3.Remove(A_1);
					}
				}
			}
			if (num >= 0)
			{
				if (flag)
				{
					num++;
				}
				if (num2 >= 0 && num2 < num)
				{
					num--;
				}
				if (uicommand.BaseCommand == null)
				{
					uicommand = new UICommand(A_1);
					if (A_1.CommandManager != null && A_1.CommandManager != this.CommandManager)
					{
						uicommand.MergeType = CommandMergeType.Add;
						uicommand.a(A_1.CommandManager.Id, true);
					}
				}
				this.Commands.Insert(num, uicommand);
				uicommand.a(num);
				this.f(true);
				this.h(uicommand);
			}
			else
			{
				this.CommandManager.a(null);
			}
			this.h(-1);
			this.a(null);
		}

		// Token: 0x06000C30 RID: 3120 RVA: 0x000436B0 File Offset: 0x000418B0
		internal void f(Point A_1)
		{
			if (this.P() != null)
			{
				JNSCZ jnscz = this.P().a(A_1);
				if (jnscz != null)
				{
					jnscz.c(A_1);
					return;
				}
				this.a(null);
			}
			Point point = base.PointToClient(A_1);
			JNSE jnse = this.a(point.X, point.Y);
			if (jnse != null && !jnse.a.ag())
			{
				bool a_ = jnse.a();
				jnse.a(false);
				this.h(jnse.a);
				jnse.a(a_);
				base.Invalidate();
				base.Update();
				this.CommandManager.a(Point.Empty, 0);
			}
		}

		// Token: 0x06000C31 RID: 3121 RVA: 0x00043750 File Offset: 0x00041950
		internal JNSE g(Point A_1)
		{
			Point ptOffset = base.PointToClient(A_1);
			if (this.a != null && this.a.c.Contains(ptOffset.X, ptOffset.Y))
			{
				this.a = new JNSCT(this.CommandManager, this, ptOffset);
				return null;
			}
			if (this.P() != null)
			{
				JNSCZ jnscz = this.P().a(A_1);
				if (jnscz != null)
				{
					return jnscz.d(A_1);
				}
			}
			JNSE jnse = this.a(ptOffset.X, ptOffset.Y);
			if (jnse != null && !jnse.a.ag())
			{
				this.CommandManager.a(this);
				this.h(jnse.a);
				Rectangle itemBounds = jnse.c;
				itemBounds.Location = base.PointToScreen(itemBounds.Location);
				base.Invalidate();
				JNSDF jnsdf = new JNSDF(this.a, jnse.a, this.Commands, itemBounds);
				jnsdf.a();
			}
			return null;
		}

		// Token: 0x06000C32 RID: 3122 RVA: 0x00043842 File Offset: 0x00041A42
		internal UICommand aT()
		{
			return this.d;
		}

		// Token: 0x06000C33 RID: 3123 RVA: 0x0004384C File Offset: 0x00041A4C
		internal void h(UICommand A_1)
		{
			this.d = A_1;
			if (this.CommandManager != null)
			{
				if (this.d != null)
				{
					this.CommandManager.a(this);
					if (this.P() == null)
					{
						JNSE jnse = this.a.a(this.d);
						if (jnse != null && jnse.a())
						{
							UIPopupSettings baseSettings = this.c(this.d);
							JNSCZ jnscz = new JNSCZ(this.d.Commands, jnse, this, baseSettings, false);
							this.a(jnscz);
							this.CommandManager.a(jnscz);
							jnscz.b(base.PointToScreen(jnse.c.Location));
						}
						else
						{
							this.a(null);
						}
					}
					else
					{
						this.a(null);
					}
				}
				else if (this.CommandManager.m() != this.P())
				{
					this.a(null);
				}
				this.CommandManager.b(A_1);
			}
			base.Invalidate();
		}

		// Token: 0x06000C34 RID: 3124 RVA: 0x00043933 File Offset: 0x00041B33
		internal JNSE aU()
		{
			if (this.d != null)
			{
				return this.a.a(this.d);
			}
			return null;
		}

		// Token: 0x1400004B RID: 75
		// (add) Token: 0x06000C35 RID: 3125 RVA: 0x00043950 File Offset: 0x00041B50
		// (remove) Token: 0x06000C36 RID: 3126 RVA: 0x00043963 File Offset: 0x00041B63
		[Description("Occurs when the mouse pointer hovers over one of the associated commands.")]
		public event CommandEventHandler CommandMouseHover
		{
			add
			{
				base.Events.AddHandler(UICommandBar.a, value);
			}
			remove
			{
				base.Events.RemoveHandler(UICommandBar.a, value);
			}
		}

		// Token: 0x06000C37 RID: 3127 RVA: 0x00043978 File Offset: 0x00041B78
		protected virtual void OnCommandMouseHover(CommandEventArgs e)
		{
			CommandEventHandler commandEventHandler = base.Events[UICommandBar.a] as CommandEventHandler;
			if (commandEventHandler != null)
			{
				commandEventHandler(this, e);
			}
		}

		// Token: 0x1400004C RID: 76
		// (add) Token: 0x06000C38 RID: 3128 RVA: 0x000439A6 File Offset: 0x00041BA6
		// (remove) Token: 0x06000C39 RID: 3129 RVA: 0x000439B9 File Offset: 0x00041BB9
		[Description("Occurs when the mouse pointer leaves one of the associated commands.")]
		public event CommandEventHandler CommandMouseLeave
		{
			add
			{
				base.Events.AddHandler(UICommandBar.b, value);
			}
			remove
			{
				base.Events.RemoveHandler(UICommandBar.b, value);
			}
		}

		// Token: 0x06000C3A RID: 3130 RVA: 0x000439CC File Offset: 0x00041BCC
		protected virtual void OnCommandMouseLeave(CommandEventArgs e)
		{
			CommandEventHandler commandEventHandler = base.Events[UICommandBar.b] as CommandEventHandler;
			if (commandEventHandler != null)
			{
				commandEventHandler(this, e);
			}
		}

		// Token: 0x1400004D RID: 77
		// (add) Token: 0x06000C3B RID: 3131 RVA: 0x000439FA File Offset: 0x00041BFA
		// (remove) Token: 0x06000C3C RID: 3132 RVA: 0x00043A0D File Offset: 0x00041C0D
		[Description("Occurs when the DockStyle property is about to change.")]
		public event DockStyleCancelEventHandler ChangingDockStyle
		{
			add
			{
				base.Events.AddHandler(UICommandBar.c, value);
			}
			remove
			{
				base.Events.RemoveHandler(UICommandBar.c, value);
			}
		}

		// Token: 0x06000C3D RID: 3133 RVA: 0x00043A20 File Offset: 0x00041C20
		protected virtual void OnChangingDockStyle(DockStyleCancelEventArgs e)
		{
			DockStyleCancelEventHandler dockStyleCancelEventHandler = base.Events[UICommandBar.c] as DockStyleCancelEventHandler;
			if (dockStyleCancelEventHandler != null)
			{
				dockStyleCancelEventHandler(this, e);
			}
		}

		// Token: 0x1400004E RID: 78
		// (add) Token: 0x06000C3E RID: 3134 RVA: 0x00043A4E File Offset: 0x00041C4E
		// (remove) Token: 0x06000C3F RID: 3135 RVA: 0x00043A61 File Offset: 0x00041C61
		[Description("Occurs when the DockStyle property has changed.")]
		public event DockStyleEventHandler DockStyleChanged
		{
			add
			{
				base.Events.AddHandler(UICommandBar.d, value);
			}
			remove
			{
				base.Events.RemoveHandler(UICommandBar.d, value);
			}
		}

		// Token: 0x06000C40 RID: 3136 RVA: 0x00043A74 File Offset: 0x00041C74
		protected virtual void OnDockStyleChanged(DockStyleEventArgs e)
		{
			DockStyleEventHandler dockStyleEventHandler = base.Events[UICommandBar.d] as DockStyleEventHandler;
			if (dockStyleEventHandler != null)
			{
				dockStyleEventHandler(this, e);
			}
		}

		// Token: 0x1400004F RID: 79
		// (add) Token: 0x06000C41 RID: 3137 RVA: 0x00043AA2 File Offset: 0x00041CA2
		// (remove) Token: 0x06000C42 RID: 3138 RVA: 0x00043AB5 File Offset: 0x00041CB5
		[Description("Occurs when the ControlValue property of one of the commands has changed.")]
		public event CommandEventHandler CommandControlValueChanged
		{
			add
			{
				base.Events.AddHandler(UICommandBar.e, value);
			}
			remove
			{
				base.Events.RemoveHandler(UICommandBar.e, value);
			}
		}

		// Token: 0x06000C43 RID: 3139 RVA: 0x00043AC8 File Offset: 0x00041CC8
		protected virtual void OnCommandControlValueChanged(CommandEventArgs e)
		{
			CommandEventHandler commandEventHandler = base.Events[UICommandBar.e] as CommandEventHandler;
			if (commandEventHandler != null)
			{
				commandEventHandler(this, e);
			}
		}

		// Token: 0x14000050 RID: 80
		// (add) Token: 0x06000C44 RID: 3140 RVA: 0x00043AF6 File Offset: 0x00041CF6
		// (remove) Token: 0x06000C45 RID: 3141 RVA: 0x00043B09 File Offset: 0x00041D09
		[Description("Occurs when the user clicks on a UICommand.")]
		public event CommandEventHandler CommandClick
		{
			add
			{
				base.Events.AddHandler(UICommandBar.f, value);
			}
			remove
			{
				base.Events.RemoveHandler(UICommandBar.f, value);
			}
		}

		// Token: 0x06000C46 RID: 3142 RVA: 0x00043B1C File Offset: 0x00041D1C
		protected virtual void OnCommandClick(CommandEventArgs e)
		{
			CommandEventHandler commandEventHandler = base.Events[UICommandBar.f] as CommandEventHandler;
			if (commandEventHandler != null)
			{
				commandEventHandler(this, e);
			}
		}

		// Token: 0x14000051 RID: 81
		// (add) Token: 0x06000C47 RID: 3143 RVA: 0x00043B4A File Offset: 0x00041D4A
		// (remove) Token: 0x06000C48 RID: 3144 RVA: 0x00043B5D File Offset: 0x00041D5D
		[Description("Occurs when the drop-down window of one of the commands is dismissed and disappears.")]
		public event CommandEventHandler CommandCloseUp
		{
			add
			{
				base.Events.AddHandler(UICommandBar.g, value);
			}
			remove
			{
				base.Events.RemoveHandler(UICommandBar.g, value);
			}
		}

		// Token: 0x06000C49 RID: 3145 RVA: 0x00043B70 File Offset: 0x00041D70
		protected virtual void OnCommandCloseUp(CommandEventArgs e)
		{
			CommandEventHandler commandEventHandler = base.Events[UICommandBar.g] as CommandEventHandler;
			if (commandEventHandler != null)
			{
				commandEventHandler(this, e);
			}
		}

		// Token: 0x14000052 RID: 82
		// (add) Token: 0x06000C4A RID: 3146 RVA: 0x00043B9E File Offset: 0x00041D9E
		// (remove) Token: 0x06000C4B RID: 3147 RVA: 0x00043BB1 File Offset: 0x00041DB1
		[Description("Occurs when the drop-down window of one of the commands is about to be closed.")]
		public event CommandClosingEventHandler CommandClosing
		{
			add
			{
				base.Events.AddHandler(UICommandBar.h, value);
			}
			remove
			{
				base.Events.AddHandler(UICommandBar.h, value);
			}
		}

		// Token: 0x06000C4C RID: 3148 RVA: 0x00043BC4 File Offset: 0x00041DC4
		protected virtual void OnCommandClosing(CommandClosingEventArgs e)
		{
			CommandClosingEventHandler commandClosingEventHandler = base.Events[UICommandBar.h] as CommandClosingEventHandler;
			if (commandClosingEventHandler != null)
			{
				commandClosingEventHandler(this, e);
			}
		}

		// Token: 0x14000053 RID: 83
		// (add) Token: 0x06000C4D RID: 3149 RVA: 0x00043BF2 File Offset: 0x00041DF2
		// (remove) Token: 0x06000C4E RID: 3150 RVA: 0x00043C05 File Offset: 0x00041E05
		[Description("Occurs before one of the commands in the CommandBar displays its list of subcommands.")]
		public event CommandEventHandler CommandPopup
		{
			add
			{
				base.Events.AddHandler(UICommandBar.i, value);
			}
			remove
			{
				base.Events.RemoveHandler(UICommandBar.i, value);
			}
		}

		// Token: 0x06000C4F RID: 3151 RVA: 0x00043C18 File Offset: 0x00041E18
		protected virtual void OnCommandPopup(CommandEventArgs e)
		{
			CommandEventHandler commandEventHandler = base.Events[UICommandBar.i] as CommandEventHandler;
			if (commandEventHandler != null)
			{
				commandEventHandler(this, e);
			}
		}

		// Token: 0x040002F9 RID: 761
		private bool a;

		// Token: 0x040002FA RID: 762
		private Container a;

		// Token: 0x040002FB RID: 763
		internal bool b = true;

		// Token: 0x040002FC RID: 764
		internal JNSCE a;

		// Token: 0x040002FD RID: 765
		internal bool c;

		// Token: 0x040002FE RID: 766
		private JNSAX a;

		// Token: 0x040002FF RID: 767
		internal Point a = Point.Empty;

		// Token: 0x04000300 RID: 768
		internal bool d;

		// Token: 0x04000301 RID: 769
		private Timer a;

		// Token: 0x04000302 RID: 770
		private bool e;

		// Token: 0x04000303 RID: 771
		private bool f;

		// Token: 0x04000304 RID: 772
		internal int a = -1;

		// Token: 0x04000305 RID: 773
		internal UICommandManager a;

		// Token: 0x04000306 RID: 774
		private CommandBarType a;

		// Token: 0x04000307 RID: 775
		private bool g;

		// Token: 0x04000308 RID: 776
		private InheritableBoolean a;

		// Token: 0x04000309 RID: 777
		private InheritableBoolean b;

		// Token: 0x0400030A RID: 778
		private InheritableBoolean c;

		// Token: 0x0400030B RID: 779
		private InheritableBoolean d;

		// Token: 0x0400030C RID: 780
		private InheritableBoolean e;

		// Token: 0x0400030D RID: 781
		private UICommand a;

		// Token: 0x0400030E RID: 782
		private string a = global::a.a("");

		// Token: 0x0400030F RID: 783
		private bool h;

		// Token: 0x04000310 RID: 784
		private bool i;

		// Token: 0x04000311 RID: 785
		private InheritableBoolean f;

		// Token: 0x04000312 RID: 786
		private VisualStyle a;

		// Token: 0x04000313 RID: 787
		private Office2007ColorScheme a;

		// Token: 0x04000314 RID: 788
		private Color a;

		// Token: 0x04000315 RID: 789
		private string b;

		// Token: 0x04000316 RID: 790
		private TextAlign a;

		// Token: 0x04000317 RID: 791
		private View a;

		// Token: 0x04000318 RID: 792
		private View b;

		// Token: 0x04000319 RID: 793
		private DropDownAnimation a;

		// Token: 0x0400031A RID: 794
		private bool j = true;

		// Token: 0x0400031B RID: 795
		private Point b = Point.Empty;

		// Token: 0x0400031C RID: 796
		private Size a = Size.Empty;

		// Token: 0x0400031D RID: 797
		private UICommand b;

		// Token: 0x0400031E RID: 798
		private JNSAV a;

		// Token: 0x0400031F RID: 799
		internal bool k = true;

		// Token: 0x04000320 RID: 800
		private BarsDockStyle a = BarsDockStyle.Top;

		// Token: 0x04000321 RID: 801
		private JNST a;

		// Token: 0x04000322 RID: 802
		internal UIRebar a;

		// Token: 0x04000323 RID: 803
		private InheritableBoolean g;

		// Token: 0x04000324 RID: 804
		private bool l;

		// Token: 0x04000325 RID: 805
		private UICommandCollection a;

		// Token: 0x04000326 RID: 806
		private Guid a = Guid.Empty;

		// Token: 0x04000327 RID: 807
		private UIStateStyles a;

		// Token: 0x04000328 RID: 808
		private UIFormatStyle a;

		// Token: 0x04000329 RID: 809
		private CommandStyle a;

		// Token: 0x0400032A RID: 810
		private UIPopupSettings a;

		// Token: 0x0400032B RID: 811
		private JNSCZ a;

		// Token: 0x0400032C RID: 812
		private InheritableBoolean h;

		// Token: 0x0400032D RID: 813
		private bool m;

		// Token: 0x0400032E RID: 814
		private JNSAR a;

		// Token: 0x0400032F RID: 815
		private JNSE a;

		// Token: 0x04000330 RID: 816
		private JNSE b;

		// Token: 0x04000331 RID: 817
		private JNSCC a;

		// Token: 0x04000332 RID: 818
		private ToolTip a;

		// Token: 0x04000333 RID: 819
		private string c = global::a.a("");

		// Token: 0x04000334 RID: 820
		private JNSE c;

		// Token: 0x04000335 RID: 821
		private JNSE d;

		// Token: 0x04000336 RID: 822
		private ImageList a;

		// Token: 0x04000337 RID: 823
		private ImageList b;

		// Token: 0x04000338 RID: 824
		private int b = -1;

		// Token: 0x04000339 RID: 825
		private Point c = Point.Empty;

		// Token: 0x0400033A RID: 826
		private int c = -1;

		// Token: 0x0400033B RID: 827
		private BarsDockStyle b = BarsDockStyle.Top;

		// Token: 0x0400033C RID: 828
		private Point d = Point.Empty;

		// Token: 0x0400033D RID: 829
		internal bool n;

		// Token: 0x0400033E RID: 830
		internal bool o;

		// Token: 0x0400033F RID: 831
		private int d = -1;

		// Token: 0x04000340 RID: 832
		internal int e = -1;

		// Token: 0x04000341 RID: 833
		internal Point e;

		// Token: 0x04000342 RID: 834
		private int f;

		// Token: 0x04000343 RID: 835
		internal bool p;

		// Token: 0x04000344 RID: 836
		private int g;

		// Token: 0x04000345 RID: 837
		internal int h;

		// Token: 0x04000346 RID: 838
		private bool q;

		// Token: 0x04000347 RID: 839
		private bool r;

		// Token: 0x04000348 RID: 840
		private InheritableBoolean i;

		// Token: 0x04000349 RID: 841
		private bool s;

		// Token: 0x0400034A RID: 842
		private int i;

		// Token: 0x0400034B RID: 843
		private ArrayList a;

		// Token: 0x0400034C RID: 844
		private bool t;

		// Token: 0x0400034D RID: 845
		private InheritableBoolean j;

		// Token: 0x0400034E RID: 846
		internal int j = -1;

		// Token: 0x0400034F RID: 847
		internal JNSCE b;

		// Token: 0x04000350 RID: 848
		internal bool u;

		// Token: 0x04000351 RID: 849
		internal Color b;

		// Token: 0x04000352 RID: 850
		internal JNSE e;

		// Token: 0x04000353 RID: 851
		internal JNSD a;

		// Token: 0x04000354 RID: 852
		private JNSF a;

		// Token: 0x04000355 RID: 853
		private UICommand c;

		// Token: 0x04000356 RID: 854
		internal JNSE f;

		// Token: 0x04000357 RID: 855
		internal bool v;

		// Token: 0x04000358 RID: 856
		private Form a;

		// Token: 0x04000359 RID: 857
		private Form b;

		// Token: 0x0400035A RID: 858
		private bool w;

		// Token: 0x0400035B RID: 859
		private Point f = Point.Empty;

		// Token: 0x0400035C RID: 860
		internal JNSCT a;

		// Token: 0x0400035D RID: 861
		private bool x;

		// Token: 0x0400035E RID: 862
		private int k = -1;

		// Token: 0x0400035F RID: 863
		private UICommand d;

		// Token: 0x04000360 RID: 864
		private static readonly object a = new object();

		// Token: 0x04000361 RID: 865
		private static readonly object b = new object();

		// Token: 0x04000362 RID: 866
		private static readonly object c = new object();

		// Token: 0x04000363 RID: 867
		private static readonly object d = new object();

		// Token: 0x04000364 RID: 868
		private static readonly object e = new object();

		// Token: 0x04000365 RID: 869
		private static readonly object f = new object();

		// Token: 0x04000366 RID: 870
		private static readonly object g = new object();

		// Token: 0x04000367 RID: 871
		private static readonly object h = new object();

		// Token: 0x04000368 RID: 872
		private static readonly object i = new object();
	}
}
