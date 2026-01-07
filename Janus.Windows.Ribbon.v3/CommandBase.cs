using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.Common;
using Janus.Windows.Common.Layouts;
using Janus.Windows.Ribbon.Design;

namespace Janus.Windows.Ribbon
{
	// Token: 0x02000002 RID: 2
	[ToolboxItem(false)]
	[Designer(typeof(JNSBG))]
	[DesignTimeVisible(false)]
	[DefaultEvent("Click")]
	public class CommandBase : Component, IJanusXmlLayoutsSupport, IImageListProvider
	{
		// Token: 0x06000001 RID: 1 RVA: 0x0000227C File Offset: 0x0000047C
		internal CommandBase()
		{
			this.m();
			this.InitializeFields();
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000022A7 File Offset: 0x000004A7
		internal CommandBase(string key) : this()
		{
			this.a = key;
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000022B8 File Offset: 0x000004B8
		internal virtual void InitializeFields()
		{
			this.a = true;
			this.b = true;
			this.c = -1;
			this.a = CommandMergeType.Replace;
			this.b = CommandMergeType.Replace;
			this.a = QuickAccessVisibility.Visible;
			this.a = -1;
			this.b = -1;
			this.a = global::a.a("");
			this.e = true;
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000004 RID: 4 RVA: 0x00002314 File Offset: 0x00000514
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000005 RID: 5 RVA: 0x0000231C File Offset: 0x0000051C
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000006 RID: 6 RVA: 0x0000231F File Offset: 0x0000051F
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002322 File Offset: 0x00000522
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader reader)
		{
			this.Deserialize(reader);
		}

		// Token: 0x06000008 RID: 8 RVA: 0x0000232B File Offset: 0x0000052B
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter writer)
		{
			this.Serialize(writer);
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002334 File Offset: 0x00000534
		internal bool a()
		{
			if (base.Container == null)
			{
				return true;
			}
			IInheritanceService inheritanceService = (IInheritanceService)this.GetService(typeof(IInheritanceService));
			return inheritanceService != null && inheritanceService.GetInheritanceAttribute(this) == InheritanceAttribute.NotInherited;
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002378 File Offset: 0x00000578
		internal bool b()
		{
			if (base.Container == null)
			{
				return true;
			}
			IInheritanceService inheritanceService = (IInheritanceService)this.GetService(typeof(IInheritanceService));
			return inheritanceService != null && inheritanceService.GetInheritanceAttribute(this) != InheritanceAttribute.InheritedReadOnly;
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600000B RID: 11 RVA: 0x000023BB File Offset: 0x000005BB
		[Browsable(false)]
		public Ribbon Ribbon
		{
			get
			{
				if (this.j() != null)
				{
					return this.j().Ribbon;
				}
				if (this.b != null)
				{
					return this.b;
				}
				return null;
			}
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000023E4 File Offset: 0x000005E4
		internal RibbonStatusBar c()
		{
			if (this.j() != null)
			{
				if (this.j() is RibbonStatusBar)
				{
					return this.j() as RibbonStatusBar;
				}
				if (this.j() is CommandBase)
				{
					return ((CommandBase)this.j()).c();
				}
			}
			return null;
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002434 File Offset: 0x00000634
		internal RibbonContextMenu d()
		{
			if (this.j() != null)
			{
				if (this.j() is RibbonContextMenu)
				{
					return this.j() as RibbonContextMenu;
				}
				if (this.j() is CommandBase)
				{
					return ((CommandBase)this.j()).d();
				}
			}
			return null;
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000E RID: 14 RVA: 0x00002481 File Offset: 0x00000681
		// (set) Token: 0x0600000F RID: 15 RVA: 0x00002493 File Offset: 0x00000693
		[DefaultValue(true)]
		[Description("Indicates whether the command is visible or hidded.")]
		public bool Visible
		{
			get
			{
				return !this.c && this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.a(global::a.a("ᒿᓒᓜᓒᓋᓕᓎ"));
				}
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000010 RID: 16 RVA: 0x000024B5 File Offset: 0x000006B5
		// (set) Token: 0x06000011 RID: 17 RVA: 0x000024BD File Offset: 0x000006BD
		[DefaultValue(true)]
		public bool AllowAddToQuickAccessBar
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

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000012 RID: 18 RVA: 0x000024CF File Offset: 0x000006CF
		// (set) Token: 0x06000013 RID: 19 RVA: 0x000024D7 File Offset: 0x000006D7
		[DefaultValue(QuickAccessVisibility.Visible)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		[Obsolete("This property is obsolete, use the QuickAccessCustomizeList collection of the Ribbon to add the command to the customize menu.")]
		[Description("Specifies whether the command will be visible when it is added to the QuickAccessCommands collection of the Ribbon.")]
		public QuickAccessVisibility QuickAccessVisibility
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
					this.a(global::a.a("ᒺᓞᓒᓌᓔᒪᓌᓌᓎᓜᓜᒿᓒᓜᓒᓋᓒᓕᓒᓝᓢ"));
				}
			}
		}

		// Token: 0x06000014 RID: 20 RVA: 0x000024F9 File Offset: 0x000006F9
		internal bool e()
		{
			return this.c;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002501 File Offset: 0x00000701
		internal void a(bool A_1)
		{
			this.c = A_1;
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000016 RID: 22 RVA: 0x0000250A File Offset: 0x0000070A
		// (set) Token: 0x06000017 RID: 23 RVA: 0x00002512 File Offset: 0x00000712
		[Description("Indicates whether the Command is enabled.")]
		[DefaultValue(true)]
		public virtual bool Enabled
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
					this.l();
				}
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000018 RID: 24 RVA: 0x0000252A File Offset: 0x0000072A
		// (set) Token: 0x06000019 RID: 25 RVA: 0x00002532 File Offset: 0x00000732
		[DefaultValue("")]
		[Description("Represents the key used to identify an object in a collection")]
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
					if (value != null && value.Length <= 0)
					{
						throw new ArgumentException(global::a.a("ᒽᓑᓎᒉᒴᓎᓢᒉᓌᓊᓗᓗᓘᓝᒉᓋᓎᒉᓋᓕᓊᓗᓔᒗ"));
					}
					this.a = value;
				}
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600001A RID: 26 RVA: 0x00002565 File Offset: 0x00000765
		// (set) Token: 0x0600001B RID: 27 RVA: 0x0000256D File Offset: 0x0000076D
		[Browsable(false)]
		[DefaultValue("")]
		public string Name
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
				}
			}
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002584 File Offset: 0x00000784
		internal void f()
		{
			if (this.Site != null && this.Site.Name != null)
			{
				this.Name = this.Site.Name;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600001D RID: 29 RVA: 0x000025AC File Offset: 0x000007AC
		// (set) Token: 0x0600001E RID: 30 RVA: 0x000025B4 File Offset: 0x000007B4
		[DefaultValue(-1)]
		[Localizable(true)]
		[Description("Determines the relative position of the Command when the Ribbon is merged.")]
		public int MergeOrder
		{
			get
			{
				return this.c;
			}
			set
			{
				this.c = value;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600001F RID: 31 RVA: 0x000025BD File Offset: 0x000007BD
		// (set) Token: 0x06000020 RID: 32 RVA: 0x000025C5 File Offset: 0x000007C5
		[Description("Determines how the command is handled when merging the Ribbon control")]
		public CommandMergeType MergeType
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(CommandMergeType), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
				}
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000021 RID: 33 RVA: 0x000025F4 File Offset: 0x000007F4
		// (set) Token: 0x06000022 RID: 34 RVA: 0x000025FC File Offset: 0x000007FC
		public override ISite Site
		{
			get
			{
				return base.Site;
			}
			set
			{
				base.Site = value;
				if (this.Site != null)
				{
					if (this.a == null)
					{
						this.a = this.Site.Name;
					}
					if (base.Site.Name != null)
					{
						this.Name = base.Site.Name;
					}
				}
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000023 RID: 35 RVA: 0x0000264F File Offset: 0x0000084F
		// (set) Token: 0x06000024 RID: 36 RVA: 0x00002657 File Offset: 0x00000857
		[Browsable(false)]
		[DefaultValue(null)]
		public object Tag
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

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000025 RID: 37 RVA: 0x00002660 File Offset: 0x00000860
		[Browsable(false)]
		public Rectangle Bounds
		{
			get
			{
				if (this.Ribbon != null)
				{
					return this.Ribbon.a(this);
				}
				if (this.c() != null)
				{
					return this.c().a(this);
				}
				return Rectangle.Empty;
			}
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002691 File Offset: 0x00000891
		internal void b(bool A_1)
		{
			this.a = new bool?(A_1);
		}

		// Token: 0x06000027 RID: 39 RVA: 0x000026A0 File Offset: 0x000008A0
		internal void a(Ribbon A_1, bool A_2)
		{
			if (this.a != A_2 && this.a != null)
			{
				if (!A_2)
				{
					if (this.c != A_1)
					{
						return;
					}
				}
				else
				{
					this.c = A_1;
				}
				this.a = new bool?(A_2);
			}
		}

		// Token: 0x06000028 RID: 40 RVA: 0x000026FC File Offset: 0x000008FC
		internal bool g()
		{
			if (this.a == null)
			{
				if (this.a != null)
				{
					if (this.a is CommandBase)
					{
						return ((CommandBase)this.a).g();
					}
					if (this.a is RibbonTab)
					{
						return ((RibbonTab)this.a).a();
					}
				}
				return false;
			}
			return this.a.Value;
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002767 File Offset: 0x00000967
		internal int h()
		{
			return this.a;
		}

		// Token: 0x0600002A RID: 42 RVA: 0x0000276F File Offset: 0x0000096F
		internal void a(int A_1)
		{
			this.a = A_1;
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002778 File Offset: 0x00000978
		internal int i()
		{
			return this.b;
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00002780 File Offset: 0x00000980
		internal void b(int A_1)
		{
			this.b = A_1;
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002789 File Offset: 0x00000989
		internal JNSQ j()
		{
			return this.a;
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002791 File Offset: 0x00000991
		internal void a(JNSQ A_1)
		{
			this.a = A_1;
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600002F RID: 47 RVA: 0x0000279A File Offset: 0x0000099A
		internal virtual bool IsEnabled
		{
			get
			{
				return this.Enabled && (this.j() == null || this.j().IsEnabled);
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000030 RID: 48 RVA: 0x000027BB File Offset: 0x000009BB
		// (set) Token: 0x06000031 RID: 49 RVA: 0x000027C3 File Offset: 0x000009C3
		internal virtual bool HasMnemonic
		{
			get
			{
				return this.d;
			}
			set
			{
				this.d = value;
			}
		}

		// Token: 0x06000032 RID: 50 RVA: 0x000027CC File Offset: 0x000009CC
		internal string k()
		{
			if (this.c == null || this.c.Length <= 0)
			{
				return base.GetType().FullName;
			}
			return this.c;
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000033 RID: 51 RVA: 0x000027F6 File Offset: 0x000009F6
		internal virtual CommandType CommandType
		{
			get
			{
				return CommandType.CommandBase;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000034 RID: 52 RVA: 0x000027F9 File Offset: 0x000009F9
		internal virtual bool CanBeClicked
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000035 RID: 53 RVA: 0x000027FC File Offset: 0x000009FC
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		public bool ShouldSerializeMergeType()
		{
			return this.a != this.b;
		}

		// Token: 0x06000036 RID: 54 RVA: 0x0000280F File Offset: 0x00000A0F
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetMergeType()
		{
			this.MergeType = this.b;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00002820 File Offset: 0x00000A20
		public virtual object Clone()
		{
			return new CommandBase
			{
				b = this.b,
				a = this.a,
				a = this.a,
				a = this.a,
				e = this.e
			};
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00002870 File Offset: 0x00000A70
		internal virtual bool SearchShortcut(Shortcut shortcut)
		{
			return false;
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00002874 File Offset: 0x00000A74
		internal virtual void Serialize(JanusLayoutWriter writer)
		{
			writer.AddValue(global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒽᓢᓙᓎ"), base.GetType().FullName);
			if (!this.e)
			{
				writer.AddValue(global::a.a("ᒪᓕᓕᓘᓠᒪᓍᓍᒽᓘᒺᓞᓒᓌᓔᒪᓌᓌᓎᓜᓜᒫᓊᓛ"), this.e);
			}
			if (!this.b)
			{
				writer.AddValue(global::a.a("ᒮᓗᓊᓋᓕᓎᓍ"), this.b);
			}
			if (this.a != null)
			{
				writer.AddValue(global::a.a("ᒴᓎᓢ"), this.a);
			}
			if (this.c != -1)
			{
				writer.AddValue(global::a.a("ᒶᓎᓛᓐᓎᒸᓛᓍᓎᓛ"), this.c);
			}
			if (this.a != this.b)
			{
				writer.AddValue(global::a.a("ᒶᓎᓛᓐᓎᒽᓢᓙᓎ"), this.b);
			}
			if (this.Name != null && this.Name.Length > 0)
			{
				writer.AddValue(global::a.a("ᒷᓊᓖᓎ"), this.b);
			}
			if (this.a != QuickAccessVisibility.Visible)
			{
				writer.AddValue(global::a.a("ᒺᓞᓒᓌᓔᒪᓌᓌᓎᓜᓜᒿᓒᓜᓒᓋᓒᓕᓒᓝᓢ"), this.a);
			}
			if (this.a != null)
			{
				if (this.a.GetType() != typeof(string))
				{
					writer.AddValue(global::a.a("ᒽᓊᓐᒽᓢᓙᓎᒷᓊᓖᓎ"), this.a.GetType().FullName);
				}
				writer.AddValue(global::a.a("ᒽᓊᓐ"), this.a);
			}
			if (!this.a)
			{
				writer.AddValue(global::a.a("ᒿᓒᓜᓒᓋᓕᓎ"), this.a);
			}
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00002A14 File Offset: 0x00000C14
		internal virtual void Deserialize(JanusLayoutReader reader)
		{
			this.c = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒽᓢᓙᓎ"), typeof(string), base.GetType().FullName);
			this.b = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒷᓊᓖᓎ"), typeof(string), global::a.a(""));
			this.b = (bool)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒮᓗᓊᓋᓕᓎᓍ"), typeof(bool), true);
			this.e = (bool)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒪᓕᓕᓘᓠᒪᓍᓍᒽᓘᒺᓞᓒᓌᓔᒪᓌᓌᓎᓜᓜᒫᓊᓛ"), typeof(bool), true);
			this.a = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒴᓎᓢ"), typeof(string), null);
			this.c = (int)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒶᓎᓛᓐᓎᒸᓛᓍᓎᓛ"), typeof(int), -1);
			this.a = (CommandMergeType)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒶᓎᓛᓐᓎᒽᓢᓙᓎ"), typeof(CommandMergeType), this.b);
			this.a = (bool)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒿᓒᓜᓒᓋᓕᓎ"), typeof(bool), true);
			this.a = (QuickAccessVisibility)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒺᓞᓒᓌᓔᒪᓌᓌᓎᓜᓜᒿᓒᓜᓒᓋᓒᓕᓒᓝᓢ"), typeof(QuickAccessVisibility), QuickAccessVisibility.Visible);
			string text = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒽᓊᓐ"), typeof(string), null);
			if (text != null)
			{
				string text2 = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒽᓊᓐᒽᓢᓙᓎᒷᓊᓖᓎ"), typeof(string), null);
				if (text2 != null)
				{
					try
					{
						Type type = Type.GetType(text2);
						if (type != null)
						{
							this.a = PropertyValue.ConvertValue(text, type);
						}
						else
						{
							this.a = text;
						}
						return;
					}
					catch
					{
						this.a = text;
						return;
					}
				}
				this.a = text;
				return;
			}
			this.a = null;
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00002C40 File Offset: 0x00000E40
		internal void a(string A_1)
		{
			if (this.Ribbon != null)
			{
				this.Ribbon.a(this, A_1);
			}
			if (this.g() && this.Ribbon != null && this.Ribbon.b != null)
			{
				this.Ribbon.b.a(this, A_1);
			}
			if (this.a != null)
			{
				this.a.a(this, A_1);
			}
			if (this.c() != null)
			{
				this.c().f();
			}
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00002CBC File Offset: 0x00000EBC
		internal void l()
		{
			if (this.Ribbon != null)
			{
				this.Ribbon.M();
			}
			if (this.a != null)
			{
				this.a.M();
			}
			else if (this.a != null && this.a.a is CommandBase)
			{
				((CommandBase)this.a.a).l();
			}
			if (this.c() != null)
			{
				this.c().Invalidate();
			}
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00002D34 File Offset: 0x00000F34
		public virtual void InvokeOnClick()
		{
			if (!this.IsEnabled)
			{
				return;
			}
			CommandEventArgs commandEventArgs = new CommandEventArgs(this);
			if (this.j() != null)
			{
				this.j().CommandClicked(commandEventArgs);
			}
			this.OnClick(commandEventArgs);
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x0600003E RID: 62 RVA: 0x00002D6C File Offset: 0x00000F6C
		// (remove) Token: 0x0600003F RID: 63 RVA: 0x00002D7F File Offset: 0x00000F7F
		[Description("Occurs when the Command is clicked.")]
		public event CommandEventHandler Click
		{
			add
			{
				base.Events.AddHandler(CommandBase.b, value);
			}
			remove
			{
				base.Events.RemoveHandler(CommandBase.b, value);
			}
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00002D94 File Offset: 0x00000F94
		protected virtual void OnClick(CommandEventArgs e)
		{
			CommandEventHandler commandEventHandler = base.Events[CommandBase.b] as CommandEventHandler;
			if (commandEventHandler != null)
			{
				commandEventHandler(this, e);
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000041 RID: 65 RVA: 0x00002DC2 File Offset: 0x00000FC2
		ImageList IImageListProvider.ImageList
		{
			get
			{
				if (this.Ribbon != null)
				{
					return this.Ribbon.ImageList;
				}
				return null;
			}
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00002DDC File Offset: 0x00000FDC
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			if (disposing)
			{
				if (this.a != null)
				{
					this.a.CommandDisposed(new CommandEventArgs(this));
				}
				base.Events.Dispose();
			}
			this.a = null;
			base.Dispose(disposing);
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00002E34 File Offset: 0x00001034
		private void m()
		{
			this.a = new Container();
		}

		// Token: 0x04000001 RID: 1
		private bool a;

		// Token: 0x04000002 RID: 2
		private string a;

		// Token: 0x04000003 RID: 3
		private bool b;

		// Token: 0x04000004 RID: 4
		private int a;

		// Token: 0x04000005 RID: 5
		private int b;

		// Token: 0x04000006 RID: 6
		private object a;

		// Token: 0x04000007 RID: 7
		private JNSQ a;

		// Token: 0x04000008 RID: 8
		private int c = -1;

		// Token: 0x04000009 RID: 9
		private CommandMergeType a;

		// Token: 0x0400000A RID: 10
		private bool c;

		// Token: 0x0400000B RID: 11
		private bool? a;

		// Token: 0x0400000C RID: 12
		internal CommandBase a;

		// Token: 0x0400000D RID: 13
		internal CommandMergeType b;

		// Token: 0x0400000E RID: 14
		private string b = global::a.a("");

		// Token: 0x0400000F RID: 15
		private string c;

		// Token: 0x04000010 RID: 16
		private bool d;

		// Token: 0x04000011 RID: 17
		private QuickAccessVisibility a;

		// Token: 0x04000012 RID: 18
		internal CommandCollection a;

		// Token: 0x04000013 RID: 19
		internal Ribbon a;

		// Token: 0x04000014 RID: 20
		private bool e;

		// Token: 0x04000015 RID: 21
		internal Ribbon b;

		// Token: 0x04000016 RID: 22
		private Ribbon c;

		// Token: 0x04000017 RID: 23
		private static readonly object b = new object();

		// Token: 0x04000018 RID: 24
		private IContainer a;
	}
}
