using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using System.Drawing.Design;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;
using Janus.Windows.Common;
using Janus.Windows.Common.Layouts;
using Janus.Windows.UI.Design;
using Janus.Windows.UI.Internal;

namespace Janus.Windows.UI.CommandBars
{
	// Token: 0x020000CE RID: 206
	[DefaultProperty("VisualStyle")]
	[Editor(typeof(ContextMenuEditor), typeof(UITypeEditor))]
	[DefaultEvent("CommandClick")]
	[TypeConverter(typeof(ContextMenuConverter))]
	[ToolboxItem(false)]
	public class UIContextMenu : Component, JNSA, IFormatStyleOwner, JNSY, ISupportInitialize, IJanusXmlLayoutsSupport, ISupportVisualStyles
	{
		// Token: 0x060017AE RID: 6062 RVA: 0x00098FDB File Offset: 0x000971DB
		public UIContextMenu() : this(null, global::a.a(""))
		{
		}

		// Token: 0x060017AF RID: 6063 RVA: 0x00098FEE File Offset: 0x000971EE
		public UIContextMenu(string key) : this(null, key)
		{
		}

		// Token: 0x060017B0 RID: 6064 RVA: 0x00098FF8 File Offset: 0x000971F8
		public UIContextMenu(UICommandManager commandManager, string key)
		{
			this.a();
			this.CommandManager = commandManager;
			this.Key = key;
		}

		// Token: 0x17000400 RID: 1024
		// (get) Token: 0x060017B1 RID: 6065 RVA: 0x00099061 File Offset: 0x00097261
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x060017B2 RID: 6066 RVA: 0x00099069 File Offset: 0x00097269
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000402 RID: 1026
		// (get) Token: 0x060017B3 RID: 6067 RVA: 0x0009906C File Offset: 0x0009726C
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060017B4 RID: 6068 RVA: 0x00099070 File Offset: 0x00097270
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader reader)
		{
			this.a = (DropDownAnimation)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒪᓗᓒᓖᓊᓝᓒᓘᓗ"), typeof(DropDownAnimation), DropDownAnimation.Default);
			PropertyValue propertyValue = reader[global::a.a("ᒬᓘᓖᓖᓊᓗᓍᓜ")];
			UICommandCollection uicommandCollection = new UICommandCollection(this);
			if (propertyValue != null)
			{
				JanusLayoutReader layoutReader = propertyValue.GetLayoutReader();
				if (layoutReader != null)
				{
					int num = 0;
					PropertyValue a_ = layoutReader[global::a.a("ᒬᓘᓖᓖᓊᓗᓍ") + num];
					while (a_ != null)
					{
						PropertyValue propertyValue2 = layoutReader[num];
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
					this.a.g();
					this.a = uicommandCollection;
					this.a.b(propertyValue);
					this.a.a(propertyValue);
				}
				this.a.a(propertyValue);
			}
			else
			{
				this.a.g();
				this.a = uicommandCollection;
			}
			this.Key = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.a = (UIPopupSettings)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒹᓘᓙᓞᓙᒼᓎᓝᓝᓒᓗᓐᓜ"), typeof(UIPopupSettings), null);
			if (this.a != null)
			{
				this.a.a = this;
			}
			this.a = (VisualStyle)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒿᓒᓜᓞᓊᓕᒼᓝᓢᓕᓎ"), typeof(VisualStyle), VisualStyle.Default);
			this.c = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒾᓜᓎᒽᓑᓎᓖᓎᓜ"), typeof(InheritableBoolean), InheritableBoolean.Default);
			this.a = (View)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒿᓒᓎᓠ"), typeof(View), View.Default);
			this.b = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒼᓑᓘᓠᒼᓑᓊᓍᓘᓠᒾᓗᓍᓎᓛᒶᓎᓗᓞᓜ"), typeof(InheritableBoolean), InheritableBoolean.Default);
			this.a = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒼᓑᓘᓠᒽᓘᓘᓕᒽᓒᓙᓜ"), typeof(InheritableBoolean), InheritableBoolean.Default);
			if (this.a != null)
			{
				this.a.a(this.m());
			}
		}

		// Token: 0x060017B5 RID: 6069 RVA: 0x0009934C File Offset: 0x0009754C
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.a != DropDownAnimation.Default)
			{
				info.AddValue(global::a.a("ᒪᓗᓒᓖᓊᓝᓒᓘᓗ"), this.a);
			}
			if (this.a != null && this.a.Count > 0)
			{
				info.AddValue(global::a.a("ᒬᓘᓖᓖᓊᓗᓍᓜ"), this.a);
			}
			if (this.a.Length > 0)
			{
				info.AddValue(global::a.a("ᒴᓎᓢ"), this.a);
			}
			if (this.a != null && this.a.ShouldSerialize())
			{
				info.AddValue(global::a.a("ᒹᓘᓙᓞᓙᒼᓎᓝᓝᓒᓗᓐᓜ"), this.a);
			}
			if (this.b != InheritableBoolean.Default)
			{
				info.AddValue(global::a.a("ᒼᓑᓘᓠᒼᓑᓊᓍᓘᓠᒾᓗᓍᓎᓛᒶᓎᓗᓞᓜ"), this.b);
			}
			if (this.a != InheritableBoolean.Default)
			{
				info.AddValue(global::a.a("ᒼᓑᓘᓠᒽᓘᓘᓕᒽᓒᓙᓜ"), this.a);
			}
			if (this.a != VisualStyle.Default)
			{
				info.AddValue(global::a.a("ᒿᓒᓜᓞᓊᓕᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.c != InheritableBoolean.Default)
			{
				info.AddValue(global::a.a("ᒾᓜᓎᒽᓑᓎᓖᓎᓜ"), this.c);
			}
			if (this.a != View.Default)
			{
				info.AddValue(global::a.a("ᒿᓒᓎᓠ"), this.a);
			}
		}

		// Token: 0x060017B6 RID: 6070 RVA: 0x000994A6 File Offset: 0x000976A6
		ImageList JNSA.GetImageList(bool smallIcons, UICommand cmd)
		{
			if (smallIcons)
			{
				return this.a(View.SmallIcons, cmd);
			}
			return this.a(View.LargeIcons, cmd);
		}

		// Token: 0x17000403 RID: 1027
		// (get) Token: 0x060017B7 RID: 6071 RVA: 0x000994BC File Offset: 0x000976BC
		ISite JNSA.OwnerSite
		{
			get
			{
				if (this.Site != null)
				{
					return this.Site;
				}
				if (this.CommandManager != null)
				{
					return this.CommandManager.Site;
				}
				return this.Site;
			}
		}

		// Token: 0x060017B8 RID: 6072 RVA: 0x000994E7 File Offset: 0x000976E7
		void JNSA.OnInvalidateCommand()
		{
			this.u();
		}

		// Token: 0x060017B9 RID: 6073 RVA: 0x000994EF File Offset: 0x000976EF
		void JNSA.OnCommandPopUp(CommandEventArgs e)
		{
			if (!e.Command.l())
			{
				this.OnCommandPopup(e);
			}
		}

		// Token: 0x060017BA RID: 6074 RVA: 0x00099505 File Offset: 0x00097705
		void JNSA.OnCommandCloseUp(CommandEventArgs e)
		{
			if (!e.Command.l())
			{
				this.OnCommandCloseUp(e);
			}
		}

		// Token: 0x060017BB RID: 6075 RVA: 0x0009951B File Offset: 0x0009771B
		void JNSA.OnCommandClosing(CommandClosingEventArgs e)
		{
			if (!e.Command.l())
			{
				this.OnCommandClosing(e);
			}
		}

		// Token: 0x060017BC RID: 6076 RVA: 0x00099531 File Offset: 0x00097731
		UICommandManager JNSA.GetCommandManager()
		{
			return this.CommandManager;
		}

		// Token: 0x060017BD RID: 6077 RVA: 0x00099539 File Offset: 0x00097739
		void JNSA.OnCommandExpanded(CommandEventArgs e)
		{
			this.a(this.a, Cursor.Position, 0);
		}

		// Token: 0x060017BE RID: 6078 RVA: 0x0009954D File Offset: 0x0009774D
		void JNSA.OnCommandAdded(JNSCI e)
		{
			this.u();
		}

		// Token: 0x060017BF RID: 6079 RVA: 0x00099555 File Offset: 0x00097755
		void JNSA.OnCommandRemoved(JNSCI e)
		{
			this.u();
		}

		// Token: 0x060017C0 RID: 6080 RVA: 0x0009955D File Offset: 0x0009775D
		void JNSA.OnCommandHover(CommandEventArgs e)
		{
			if (!e.Command.l())
			{
				this.OnCommandMouseHover(e);
			}
		}

		// Token: 0x060017C1 RID: 6081 RVA: 0x00099573 File Offset: 0x00097773
		void JNSA.OnCommandMouseLeave(CommandEventArgs e)
		{
			if (!e.Command.l())
			{
				this.OnCommandMouseLeave(e);
			}
		}

		// Token: 0x060017C2 RID: 6082 RVA: 0x00099589 File Offset: 0x00097789
		void JNSA.OnCommandControlValueChanged(CommandEventArgs e)
		{
			if (!e.Command.l())
			{
				this.OnCommandControlValueChanged(e);
			}
		}

		// Token: 0x060017C3 RID: 6083 RVA: 0x000995A0 File Offset: 0x000977A0
		void JNSA.OnCommandClicked(CommandEventArgs e)
		{
			if (!this.a && this.s() == null && !e.Command.h)
			{
				return;
			}
			if (!e.Command.IsParent)
			{
				if (e.Command.Control != null && e.Command.R())
				{
					this.OnCommandClick(e);
					return;
				}
				this.a(CommandCloseReason.CommandClicked);
			}
			this.OnCommandClick(e);
		}

		// Token: 0x17000404 RID: 1028
		// (get) Token: 0x060017C4 RID: 6084 RVA: 0x00099609 File Offset: 0x00097809
		bool JNSA.IsInitializing
		{
			get
			{
				return this.f();
			}
		}

		// Token: 0x060017C5 RID: 6085 RVA: 0x00099611 File Offset: 0x00097811
		void JNSA.OnCommandCollapsed(CommandEventArgs e)
		{
			if (this.s() != null)
			{
				this.s().c(e.Command);
			}
		}

		// Token: 0x060017C6 RID: 6086 RVA: 0x0009962C File Offset: 0x0009782C
		void IFormatStyleOwner.PropertyChange()
		{
			this.u();
		}

		// Token: 0x17000405 RID: 1029
		// (get) Token: 0x060017C7 RID: 6087 RVA: 0x00099634 File Offset: 0x00097834
		Control IFormatStyleOwner.Owner
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000406 RID: 1030
		// (get) Token: 0x060017C8 RID: 6088 RVA: 0x00099637 File Offset: 0x00097837
		Form JNSY.FindForm
		{
			get
			{
				if (this.SourceControl != null)
				{
					return JNSBD.a(this.a);
				}
				if (this.a != null)
				{
					return this.a.z();
				}
				return null;
			}
		}

		// Token: 0x17000407 RID: 1031
		// (get) Token: 0x060017C9 RID: 6089 RVA: 0x00099664 File Offset: 0x00097864
		Font JNSY.Font
		{
			get
			{
				if (this.a == null)
				{
					return Control.DefaultFont;
				}
				Form form = JNSBD.a(this.a);
				if (form != null)
				{
					return form.Font;
				}
				return this.a.Font;
			}
		}

		// Token: 0x17000408 RID: 1032
		// (get) Token: 0x060017CA RID: 6090 RVA: 0x000996A0 File Offset: 0x000978A0
		// (set) Token: 0x060017CB RID: 6091 RVA: 0x000996A7 File Offset: 0x000978A7
		Point JNSY.MousePoint
		{
			get
			{
				return Point.Empty;
			}
			set
			{
			}
		}

		// Token: 0x17000409 RID: 1033
		// (get) Token: 0x060017CC RID: 6092 RVA: 0x000996AC File Offset: 0x000978AC
		bool JNSY.CanUseThemes
		{
			get
			{
				if (this.m() == VisualStyle.Office2007)
				{
					return true;
				}
				if (JNSG.a(this.m() == VisualStyle.Office2003 || this.m() == VisualStyle.VS2005))
				{
					if (this.UseThemes == InheritableBoolean.Default)
					{
						return this.a == null || this.a.UseThemes;
					}
					if (this.UseThemes == InheritableBoolean.True)
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x1700040A RID: 1034
		// (get) Token: 0x060017CD RID: 6093 RVA: 0x0009970A File Offset: 0x0009790A
		UICommandManager JNSY.CommandManagerOwner
		{
			get
			{
				return this.CommandManager;
			}
		}

		// Token: 0x1700040B RID: 1035
		// (get) Token: 0x060017CE RID: 6094 RVA: 0x00099712 File Offset: 0x00097912
		bool JNSY.UseSmallImages
		{
			get
			{
				return this.p() != View.LargeIcons || this.a(View.LargeIcons, null) == null;
			}
		}

		// Token: 0x1700040C RID: 1036
		// (get) Token: 0x060017CF RID: 6095 RVA: 0x0009972A File Offset: 0x0009792A
		UICommandCollection JNSY.Commands
		{
			get
			{
				return this.Commands;
			}
		}

		// Token: 0x1700040D RID: 1037
		// (get) Token: 0x060017D0 RID: 6096 RVA: 0x00099732 File Offset: 0x00097932
		Size JNSY.LargeImageSize
		{
			get
			{
				if (this.b.IsEmpty && this.CommandManager != null)
				{
					return this.CommandManager.LargeImageSize;
				}
				return this.b;
			}
		}

		// Token: 0x1700040E RID: 1038
		// (get) Token: 0x060017D1 RID: 6097 RVA: 0x0009975B File Offset: 0x0009795B
		Size JNSY.SmallImageSize
		{
			get
			{
				if (this.a.IsEmpty && this.CommandManager != null)
				{
					return this.CommandManager.SmallImageSize;
				}
				return this.a;
			}
		}

		// Token: 0x1700040F RID: 1039
		// (get) Token: 0x060017D2 RID: 6098 RVA: 0x00099784 File Offset: 0x00097984
		VisualStyle JNSY.RealStyle
		{
			get
			{
				return this.m();
			}
		}

		// Token: 0x17000410 RID: 1040
		// (get) Token: 0x060017D3 RID: 6099 RVA: 0x0009978C File Offset: 0x0009798C
		Office2007ColorScheme JNSY.Office2007ColorScheme
		{
			get
			{
				return this.n();
			}
		}

		// Token: 0x17000411 RID: 1041
		// (get) Token: 0x060017D4 RID: 6100 RVA: 0x00099794 File Offset: 0x00097994
		Color JNSY.Office2007CustomColor
		{
			get
			{
				return this.o();
			}
		}

		// Token: 0x17000412 RID: 1042
		// (get) Token: 0x060017D5 RID: 6101 RVA: 0x0009979C File Offset: 0x0009799C
		DropDownAnimation JNSY.RealAnimation
		{
			get
			{
				return this.r();
			}
		}

		// Token: 0x060017D6 RID: 6102 RVA: 0x000997A4 File Offset: 0x000979A4
		ImageList JNSY.ImageList(UICommand cmd)
		{
			return this.a(this.p(), cmd);
		}

		// Token: 0x17000413 RID: 1043
		// (get) Token: 0x060017D7 RID: 6103 RVA: 0x000997B3 File Offset: 0x000979B3
		// (set) Token: 0x060017D8 RID: 6104 RVA: 0x000997B6 File Offset: 0x000979B6
		UICommand JNSY.SelectedCommand
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x17000414 RID: 1044
		// (get) Token: 0x060017D9 RID: 6105 RVA: 0x000997B8 File Offset: 0x000979B8
		// (set) Token: 0x060017DA RID: 6106 RVA: 0x000997C0 File Offset: 0x000979C0
		JNSCZ JNSY.ChildMenu
		{
			get
			{
				return this.s();
			}
			set
			{
				this.a(value);
			}
		}

		// Token: 0x17000415 RID: 1045
		// (get) Token: 0x060017DB RID: 6107 RVA: 0x000997C9 File Offset: 0x000979C9
		// (set) Token: 0x060017DC RID: 6108 RVA: 0x000997D1 File Offset: 0x000979D1
		bool JNSY.ShowInfrequentItems
		{
			get
			{
				return this.d();
			}
			set
			{
				this.b(value);
			}
		}

		// Token: 0x17000416 RID: 1046
		// (get) Token: 0x060017DD RID: 6109 RVA: 0x000997DA File Offset: 0x000979DA
		bool JNSY.ShowToolTips
		{
			get
			{
				return this.h();
			}
		}

		// Token: 0x060017DE RID: 6110 RVA: 0x000997E2 File Offset: 0x000979E2
		private void a()
		{
			this.a = new Container();
			this.a = new UICommandCollection(this);
			this.b = InheritableBoolean.Default;
		}

		// Token: 0x17000417 RID: 1047
		// (get) Token: 0x060017DF RID: 6111 RVA: 0x00099802 File Offset: 0x00097A02
		// (set) Token: 0x060017E0 RID: 6112 RVA: 0x0009980A File Offset: 0x00097A0A
		string ISupportVisualStyles.ColorScheme
		{
			get
			{
				return this.k();
			}
			set
			{
				this.a(value);
			}
		}

		// Token: 0x17000418 RID: 1048
		// (get) Token: 0x060017E1 RID: 6113 RVA: 0x00099813 File Offset: 0x00097A13
		// (set) Token: 0x060017E2 RID: 6114 RVA: 0x0009981B File Offset: 0x00097A1B
		VisualStyleManager ISupportVisualStyles.VisualStyleManager
		{
			get
			{
				return this.j();
			}
			set
			{
				this.a(value);
			}
		}

		// Token: 0x060017E3 RID: 6115 RVA: 0x00099824 File Offset: 0x00097A24
		internal bool b()
		{
			if (base.Container == null)
			{
				return true;
			}
			IInheritanceService inheritanceService = (IInheritanceService)this.GetService(typeof(IInheritanceService));
			return inheritanceService != null && inheritanceService.GetInheritanceAttribute(this) != InheritanceAttribute.InheritedReadOnly;
		}

		// Token: 0x060017E4 RID: 6116 RVA: 0x00099867 File Offset: 0x00097A67
		internal bool c()
		{
			return this.b;
		}

		// Token: 0x060017E5 RID: 6117 RVA: 0x0009986F File Offset: 0x00097A6F
		internal void a(bool A_1)
		{
			this.b = A_1;
		}

		// Token: 0x060017E6 RID: 6118 RVA: 0x00099878 File Offset: 0x00097A78
		internal bool d()
		{
			return (this.a != null && this.CommandManager.AlwaysShowFullMenus) || (this.CommandManager != null && this.CommandManager.q) || this.c;
		}

		// Token: 0x060017E7 RID: 6119 RVA: 0x000998AE File Offset: 0x00097AAE
		internal void b(bool A_1)
		{
			if (this.c != A_1)
			{
				this.c = A_1;
			}
		}

		// Token: 0x060017E8 RID: 6120 RVA: 0x000998C0 File Offset: 0x00097AC0
		internal bool e()
		{
			if (base.Container == null)
			{
				return true;
			}
			IInheritanceService inheritanceService = (IInheritanceService)this.GetService(typeof(IInheritanceService));
			return inheritanceService != null && inheritanceService.GetInheritanceAttribute(this) == InheritanceAttribute.NotInherited;
		}

		// Token: 0x060017E9 RID: 6121 RVA: 0x00099904 File Offset: 0x00097B04
		protected override void Dispose(bool disposing)
		{
			if (this.CommandManager != null && this.CommandManager.ContextMenus.Contains(this))
			{
				this.CommandManager.ContextMenus.Remove(this);
			}
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			this.a.f();
			for (int i = 0; i < this.a.Count; i++)
			{
				UICommand uicommand = this.a[i];
				uicommand.T();
			}
			base.Events.Dispose();
			base.Dispose(disposing);
		}

		// Token: 0x060017EA RID: 6122 RVA: 0x00099999 File Offset: 0x00097B99
		internal bool f()
		{
			return this.d;
		}

		// Token: 0x060017EB RID: 6123 RVA: 0x000999A1 File Offset: 0x00097BA1
		void ISupportInitialize.BeginInit()
		{
			this.d = true;
		}

		// Token: 0x060017EC RID: 6124 RVA: 0x000999AC File Offset: 0x00097BAC
		void ISupportInitialize.EndInit()
		{
			try
			{
				if (this.d && (this.a == null || !this.a.f()))
				{
					this.d = false;
				}
				this.u();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		// Token: 0x060017ED RID: 6125 RVA: 0x000999F8 File Offset: 0x00097BF8
		internal void g()
		{
			this.d = false;
			this.i();
			this.u();
		}

		// Token: 0x17000419 RID: 1049
		// (get) Token: 0x060017EE RID: 6126 RVA: 0x00099A0D File Offset: 0x00097C0D
		// (set) Token: 0x060017EF RID: 6127 RVA: 0x00099A15 File Offset: 0x00097C15
		[Description("Determines the size that images will have when drawing a command in small icons view.")]
		[Localizable(true)]
		public Size SmallImageSize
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
					this.u();
				}
			}
		}

		// Token: 0x060017F0 RID: 6128 RVA: 0x00099A32 File Offset: 0x00097C32
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeSmallImageSize()
		{
			return !this.a.Equals(Size.Empty);
		}

		// Token: 0x060017F1 RID: 6129 RVA: 0x00099A52 File Offset: 0x00097C52
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetSmallImageSize()
		{
			this.SmallImageSize = Size.Empty;
		}

		// Token: 0x1700041A RID: 1050
		// (get) Token: 0x060017F2 RID: 6130 RVA: 0x00099A5F File Offset: 0x00097C5F
		// (set) Token: 0x060017F3 RID: 6131 RVA: 0x00099A67 File Offset: 0x00097C67
		[Description("Determines the size that images will have when drawing a command in large icons view.")]
		[Localizable(true)]
		public Size LargeImageSize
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
					this.u();
				}
			}
		}

		// Token: 0x060017F4 RID: 6132 RVA: 0x00099A84 File Offset: 0x00097C84
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeLargeImageSize()
		{
			return !this.b.Equals(Size.Empty);
		}

		// Token: 0x060017F5 RID: 6133 RVA: 0x00099AA4 File Offset: 0x00097CA4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetLargeImageSize()
		{
			this.LargeImageSize = Size.Empty;
		}

		// Token: 0x1700041B RID: 1051
		// (get) Token: 0x060017F6 RID: 6134 RVA: 0x00099AB1 File Offset: 0x00097CB1
		// (set) Token: 0x060017F7 RID: 6135 RVA: 0x00099AB9 File Offset: 0x00097CB9
		[Localizable(false)]
		[DefaultValue(InheritableBoolean.Default)]
		[Description("Indicates whether a ToolTip is shown when the mouse passes over a command.")]
		public InheritableBoolean ShowToolTips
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

		// Token: 0x060017F8 RID: 6136 RVA: 0x00099AC2 File Offset: 0x00097CC2
		internal bool h()
		{
			if (this.a == InheritableBoolean.Default)
			{
				if (this.CommandManager != null)
				{
					return this.CommandManager.ShowToolTipOnMenus;
				}
			}
			else if (this.a == InheritableBoolean.True)
			{
				return true;
			}
			return false;
		}

		// Token: 0x060017F9 RID: 6137 RVA: 0x00099AEC File Offset: 0x00097CEC
		internal void i()
		{
			if (this.d)
			{
				return;
			}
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
					try
					{
						UICommand uicommand2 = this.CommandManager.Commands[uicommand.Key];
						if (uicommand2 != null)
						{
							uicommand.a(uicommand2);
						}
					}
					catch
					{
					}
				}
			}
			if (this.a != null)
			{
				foreach (object obj in this.a)
				{
					UICommand uicommand3 = (UICommand)obj;
					if (uicommand3.BaseCommand == null)
					{
						throw new InvalidOperationException(global::a.a("ᒽᓑᓎᒉᓌᓘᓖᓖᓊᓗᓍᓜᒉᓒᓗᒉᓝᓑᓎᒉᒬᓘᓖᓖᓊᓗᓍᒬᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓖᓞᓜᓝᒉᓑᓊᓟᓎᒉᓊᒉᒫᓊᓜᓎᒬᓘᓖᓖᓊᓗᓍᒉᓕᓘᓌᓊᓝᓎᓍᒉᓒᓗᒉᓝᓑᓎᒉᒾᒲᒬᓘᓖᓖᓊᓗᓍᒶᓊᓗᓊᓐᓎᓛ"));
					}
				}
			}
		}

		// Token: 0x1700041C RID: 1052
		// (get) Token: 0x060017FA RID: 6138 RVA: 0x00099C3C File Offset: 0x00097E3C
		[DefaultValue(null)]
		[Browsable(false)]
		public Control SourceControl
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x060017FB RID: 6139 RVA: 0x00099C44 File Offset: 0x00097E44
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

		// Token: 0x1700041D RID: 1053
		// (get) Token: 0x060017FC RID: 6140 RVA: 0x00099CE4 File Offset: 0x00097EE4
		[Browsable(false)]
		public int Index
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700041E RID: 1054
		// (get) Token: 0x060017FD RID: 6141 RVA: 0x00099CEC File Offset: 0x00097EEC
		[Browsable(false)]
		public bool IsVisible
		{
			get
			{
				return this.a != null;
			}
		}

		// Token: 0x1700041F RID: 1055
		// (get) Token: 0x060017FE RID: 6142 RVA: 0x00099CFA File Offset: 0x00097EFA
		// (set) Token: 0x060017FF RID: 6143 RVA: 0x00099D04 File Offset: 0x00097F04
		[DefaultValue("")]
		[Description("Represents the key used to identify the UIContextMenu in a collection")]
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
						throw new ArgumentException(global::a.a("ᒽᓑᓎᒉᒾᒲᒬᓘᓗᓝᓎᓡᓝᒶᓎᓗᓞᒉᒴᓎᓢᒉᓌᓊᓗᓗᓘᓝᒉᓋᓎᒉᓋᓕᓊᓗᓔᒗ"));
					}
					if (this.CommandManager != null && !this.CommandManager.a(this, value))
					{
						throw new ArgumentException(string.Format(global::a.a("ᒪᒉᒾᒲᒬᓘᓗᓝᓎᓡᓝᒶᓎᓗᓞᒉᓠᓒᓝᓑᒉᓔᓎᓢᒉᒐᓤᒙᓦᒐᒉᓊᓕᓛᓎᓊᓍᓢᒉᓎᓡᓒᓜᓝᒗ"), value));
					}
					this.a = value;
				}
			}
		}

		// Token: 0x17000420 RID: 1056
		// (get) Token: 0x06001800 RID: 6144 RVA: 0x00099D6C File Offset: 0x00097F6C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public UICommandCollection Commands
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06001801 RID: 6145 RVA: 0x00099D74 File Offset: 0x00097F74
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeCommands()
		{
			return this.a.Count > 0;
		}

		// Token: 0x17000421 RID: 1057
		// (get) Token: 0x06001802 RID: 6146 RVA: 0x00099D84 File Offset: 0x00097F84
		// (set) Token: 0x06001803 RID: 6147 RVA: 0x00099D8C File Offset: 0x00097F8C
		[Localizable(true)]
		[DefaultValue(null)]
		[Description("Represents the ImageList to use when displaying commands as small icons in the control.")]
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
					this.u();
				}
			}
		}

		// Token: 0x17000422 RID: 1058
		// (get) Token: 0x06001804 RID: 6148 RVA: 0x00099DA4 File Offset: 0x00097FA4
		// (set) Token: 0x06001805 RID: 6149 RVA: 0x00099DAC File Offset: 0x00097FAC
		[DefaultValue(null)]
		[Localizable(true)]
		[Description("Represents the ImageList to use when displaying items as large icons in the control.")]
		public ImageList LargeImageList
		{
			get
			{
				return this.b;
			}
			set
			{
				if (this.b != null)
				{
					this.b = value;
					this.u();
				}
			}
		}

		// Token: 0x17000423 RID: 1059
		// (get) Token: 0x06001806 RID: 6150 RVA: 0x00099DC3 File Offset: 0x00097FC3
		// (set) Token: 0x06001807 RID: 6151 RVA: 0x00099DCB File Offset: 0x00097FCB
		[Browsable(false)]
		[DefaultValue(null)]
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
					this.a.ContextMenus.Add(this);
				}
			}
		}

		// Token: 0x17000424 RID: 1060
		// (get) Token: 0x06001808 RID: 6152 RVA: 0x00099DFC File Offset: 0x00097FFC
		[Description("Represents the format style properties used to draw the popup windows associated with this component.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public UIPopupSettings PopupSettings
		{
			get
			{
				if (this.a == null)
				{
					this.a = new UIPopupSettings(this, this.m(), false);
				}
				return this.a;
			}
		}

		// Token: 0x17000425 RID: 1061
		// (get) Token: 0x06001809 RID: 6153 RVA: 0x00099E1F File Offset: 0x0009801F
		// (set) Token: 0x0600180A RID: 6154 RVA: 0x00099E27 File Offset: 0x00098027
		[Description("Specifies whether a shadow is painted under the drop down menus")]
		[DefaultValue(InheritableBoolean.Default)]
		public InheritableBoolean ShowShadowUnderMenus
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

		// Token: 0x17000426 RID: 1062
		// (get) Token: 0x0600180B RID: 6155 RVA: 0x00099E3C File Offset: 0x0009803C
		// (set) Token: 0x0600180C RID: 6156 RVA: 0x00099E88 File Offset: 0x00098088
		[Description("Specifies after which appearance style the context menu will be formatted")]
		public VisualStyle VisualStyle
		{
			get
			{
				if (this.l() == null)
				{
					return this.a;
				}
				if (this.l().VisualStyle == Janus.Windows.Common.VisualStyle.Standard)
				{
					return VisualStyle.Standard;
				}
				if (this.l().VisualStyle == Janus.Windows.Common.VisualStyle.VS2005)
				{
					return VisualStyle.VS2005;
				}
				if (this.l().VisualStyle == Janus.Windows.Common.VisualStyle.Office2007)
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
					if (this.a != null)
					{
						this.a.a(this.m());
					}
					this.u();
				}
			}
		}

		// Token: 0x0600180D RID: 6157 RVA: 0x00099EE1 File Offset: 0x000980E1
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeVisualStyle()
		{
			return this.a != VisualStyle.Default;
		}

		// Token: 0x0600180E RID: 6158 RVA: 0x00099EEF File Offset: 0x000980EF
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetVisualStyle()
		{
			this.VisualStyle = VisualStyle.Default;
		}

		// Token: 0x17000427 RID: 1063
		// (get) Token: 0x0600180F RID: 6159 RVA: 0x00099EF8 File Offset: 0x000980F8
		// (set) Token: 0x06001810 RID: 6160 RVA: 0x00099F19 File Offset: 0x00098119
		[Localizable(false)]
		[Description("Specifies the color scheme used when VisualStyle of the control is Office2007.")]
		[DefaultValue(Office2007ColorScheme.Default)]
		public Office2007ColorScheme Office2007ColorScheme
		{
			get
			{
				if (this.l() != null)
				{
					return JNSBD.a(this.l().Office2007ColorScheme);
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
					this.u();
				}
			}
		}

		// Token: 0x17000428 RID: 1064
		// (get) Token: 0x06001811 RID: 6161 RVA: 0x00099F4E File Offset: 0x0009814E
		// (set) Token: 0x06001812 RID: 6162 RVA: 0x00099F6A File Offset: 0x0009816A
		[Description("Represents the base color used to paint the control when the Office2007ColorScheme property is set to Custom.")]
		public Color Office2007CustomColor
		{
			get
			{
				if (this.l() != null)
				{
					return this.l().Office2007CustomColor;
				}
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.u();
				}
			}
		}

		// Token: 0x06001813 RID: 6163 RVA: 0x00099F87 File Offset: 0x00098187
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeOffice2007CustomColor()
		{
			return !this.a.IsEmpty;
		}

		// Token: 0x06001814 RID: 6164 RVA: 0x00099F97 File Offset: 0x00098197
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetOffice2007CustomColor()
		{
			this.Office2007CustomColor = Color.Empty;
		}

		// Token: 0x06001815 RID: 6165 RVA: 0x00099FA4 File Offset: 0x000981A4
		internal VisualStyleManager j()
		{
			if (this.CommandManager != null)
			{
				return this.CommandManager.VisualStyleManager;
			}
			return null;
		}

		// Token: 0x06001816 RID: 6166 RVA: 0x00099FBB File Offset: 0x000981BB
		internal void a(VisualStyleManager A_1)
		{
			if (this.CommandManager != null)
			{
				this.CommandManager.VisualStyleManager = A_1;
			}
		}

		// Token: 0x06001817 RID: 6167 RVA: 0x00099FD1 File Offset: 0x000981D1
		internal string k()
		{
			return this.b;
		}

		// Token: 0x06001818 RID: 6168 RVA: 0x00099FD9 File Offset: 0x000981D9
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

		// Token: 0x06001819 RID: 6169 RVA: 0x0009A004 File Offset: 0x00098204
		internal JanusColorScheme l()
		{
			if (this.CommandManager != null)
			{
				return this.CommandManager.o();
			}
			return null;
		}

		// Token: 0x0600181A RID: 6170 RVA: 0x0009A01B File Offset: 0x0009821B
		internal VisualStyle m()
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

		// Token: 0x0600181B RID: 6171 RVA: 0x0009A041 File Offset: 0x00098241
		internal Office2007ColorScheme n()
		{
			if (this.Office2007ColorScheme != Office2007ColorScheme.Default)
			{
				return this.Office2007ColorScheme;
			}
			if (this.a != null)
			{
				return this.a.Office2007ColorScheme;
			}
			return Office2007ColorScheme.Blue;
		}

		// Token: 0x0600181C RID: 6172 RVA: 0x0009A068 File Offset: 0x00098268
		internal Color o()
		{
			if (this.Office2007CustomColor.IsEmpty && this.a != null)
			{
				return this.a.Office2007CustomColor;
			}
			return this.Office2007CustomColor;
		}

		// Token: 0x17000429 RID: 1065
		// (get) Token: 0x0600181D RID: 6173 RVA: 0x0009A09F File Offset: 0x0009829F
		// (set) Token: 0x0600181E RID: 6174 RVA: 0x0009A0A7 File Offset: 0x000982A7
		[Description("Specifies which ImageList will be used to get the images for the UICommand objects.")]
		[Localizable(false)]
		[DefaultValue(View.Default)]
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
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					this.u();
				}
			}
		}

		// Token: 0x0600181F RID: 6175 RVA: 0x0009A0DC File Offset: 0x000982DC
		internal View p()
		{
			if (this.a != View.Default)
			{
				return this.View;
			}
			if (this.a != null)
			{
				return this.a.View;
			}
			return View.SmallIcons;
		}

		// Token: 0x06001820 RID: 6176 RVA: 0x0009A102 File Offset: 0x00098302
		internal bool q()
		{
			return this.b == InheritableBoolean.True || (this.b != InheritableBoolean.False && (this.CommandManager == null || this.CommandManager.ShowShadowUnderMenus));
		}

		// Token: 0x1700042A RID: 1066
		// (get) Token: 0x06001821 RID: 6177 RVA: 0x0009A12F File Offset: 0x0009832F
		// (set) Token: 0x06001822 RID: 6178 RVA: 0x0009A137 File Offset: 0x00098337
		[Description("If True the first character preceded by an ampersand (&) will be used as the command's mnemonic key")]
		[DefaultValue(true)]
		public bool UseMnemonic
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
					this.u();
				}
			}
		}

		// Token: 0x1700042B RID: 1067
		// (get) Token: 0x06001823 RID: 6179 RVA: 0x0009A14F File Offset: 0x0009834F
		// (set) Token: 0x06001824 RID: 6180 RVA: 0x0009A170 File Offset: 0x00098370
		[Description("Specifies whether the control will be drawn using Windows XP Visual Styles.")]
		public InheritableBoolean UseThemes
		{
			get
			{
				if (this.l() == null)
				{
					return this.c;
				}
				if (this.l().UseThemes)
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
				if (this.c != value)
				{
					this.c = value;
					this.u();
				}
			}
		}

		// Token: 0x06001825 RID: 6181 RVA: 0x0009A1A5 File Offset: 0x000983A5
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeUseThemes()
		{
			return this.c != InheritableBoolean.Default;
		}

		// Token: 0x06001826 RID: 6182 RVA: 0x0009A1B3 File Offset: 0x000983B3
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetUseThemes()
		{
			this.UseThemes = InheritableBoolean.Default;
		}

		// Token: 0x1700042C RID: 1068
		// (get) Token: 0x06001827 RID: 6183 RVA: 0x0009A1BC File Offset: 0x000983BC
		// (set) Token: 0x06001828 RID: 6184 RVA: 0x0009A1C4 File Offset: 0x000983C4
		[Localizable(false)]
		[Description("Specifies the animation style used to show popup menus")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[DefaultValue(DropDownAnimation.Default)]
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

		// Token: 0x06001829 RID: 6185 RVA: 0x0009A1EA File Offset: 0x000983EA
		internal DropDownAnimation r()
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

		// Token: 0x0600182A RID: 6186 RVA: 0x0009A21F File Offset: 0x0009841F
		internal JNSCZ s()
		{
			return this.a;
		}

		// Token: 0x0600182B RID: 6187 RVA: 0x0009A227 File Offset: 0x00098427
		internal void a(JNSCZ A_1)
		{
			if (this.a != A_1)
			{
				if (this.a != null)
				{
					this.a.Dispose();
					this.OnClosed(EventArgs.Empty);
				}
				this.a = A_1;
			}
		}

		// Token: 0x0600182C RID: 6188 RVA: 0x0009A258 File Offset: 0x00098458
		internal bool a(CommandCloseReason A_1)
		{
			if (this.a == null)
			{
				return true;
			}
			if (this.a.a == null || this.a.a.a == null)
			{
				CommandClosingEventArgs commandClosingEventArgs = new CommandClosingEventArgs(null, A_1);
				this.OnClosing(commandClosingEventArgs);
				if (!commandClosingEventArgs.Cancel)
				{
					this.a(null);
				}
				return !commandClosingEventArgs.Cancel;
			}
			UICommand uicommand = this.a.a.a;
			if (uicommand.a(A_1))
			{
				this.a(null);
				return true;
			}
			return false;
		}

		// Token: 0x0600182D RID: 6189 RVA: 0x0009A2DC File Offset: 0x000984DC
		public UICommand GetDefaultCommand()
		{
			foreach (object obj in this.Commands)
			{
				UICommand uicommand = (UICommand)obj;
				if (uicommand.P())
				{
					return uicommand;
				}
			}
			return null;
		}

		// Token: 0x0600182E RID: 6190 RVA: 0x0009A340 File Offset: 0x00098540
		public Rectangle GetCommandBounds(UICommand command)
		{
			if (this.a != null)
			{
				return this.a.d(command);
			}
			return Rectangle.Empty;
		}

		// Token: 0x0600182F RID: 6191 RVA: 0x0009A35C File Offset: 0x0009855C
		internal UIPopupSettings t()
		{
			UIPopupSettings uipopupSettings;
			if (this.a != null)
			{
				uipopupSettings = this.CommandManager.a(this.m());
				uipopupSettings = uipopupSettings.a(this.PopupSettings, null);
			}
			else
			{
				uipopupSettings = new UIPopupSettings();
				JNSAP jnsap = new JNSAP();
				jnsap.a(this.m());
				uipopupSettings.StateStyles.FormatStyle.BackColor = jnsap.i;
				uipopupSettings.ImageAreaFormatStyle.BackColor = jnsap.e;
				uipopupSettings.ImageAreaFormatStyle.BackColorGradient = jnsap.f;
				uipopupSettings.InfrequentItemsFormatStyle.BackColor = jnsap.g;
				uipopupSettings.InfrequentItemsFormatStyle.BackColorGradient = jnsap.h;
				uipopupSettings = uipopupSettings.a(this.PopupSettings, this.a(jnsap));
				if (this.m() == VisualStyle.Standard)
				{
					uipopupSettings.StateStyles.HotFormatStyle.BackColor = JNSBD.a(ColorName.Highlight, this.l());
					uipopupSettings.StateStyles.HotFormatStyle.ForeColor = JNSBD.a(ColorName.HighlightText, this.l());
				}
			}
			return uipopupSettings;
		}

		// Token: 0x06001830 RID: 6192 RVA: 0x0009A460 File Offset: 0x00098660
		internal UIStateStyles a(JNSAP A_1)
		{
			return new UIStateStyles
			{
				DisabledFormatStyle = 
				{
					ForeColor = JNSBD.a(ColorName.GrayText, this.l())
				},
				HotFormatStyle = 
				{
					BackColor = A_1.m
				},
				PressedFormatStyle = 
				{
					BackColor = A_1.n
				},
				SelectedFormatStyle = 
				{
					BackColor = A_1.o
				}
			};
		}

		// Token: 0x06001831 RID: 6193 RVA: 0x0009A4BF File Offset: 0x000986BF
		public void Show()
		{
			this.a(null, Cursor.Position, 0);
		}

		// Token: 0x06001832 RID: 6194 RVA: 0x0009A4CE File Offset: 0x000986CE
		public void Show(Control control)
		{
			this.a(control, Cursor.Position, 0);
		}

		// Token: 0x06001833 RID: 6195 RVA: 0x0009A4E0 File Offset: 0x000986E0
		internal void a(Control A_1, Point A_2, int A_3)
		{
			this.a = A_1;
			if (this.a.Count == 0)
			{
				return;
			}
			UIPopupSettings baseSettings = this.t();
			JNSCZ jnscz = null;
			if (this.a.Count == 1)
			{
				UICommand uicommand = this.a[0];
				if (uicommand.CommandType == CommandType.ColorPickerCommand || uicommand.CommandType == CommandType.ControlPopup)
				{
					JNSE parentItem = new JNSE(uicommand, global::a.a(""));
					jnscz = new JNSCZ(uicommand.Commands, parentItem, this, baseSettings, true);
				}
			}
			if (jnscz == null)
			{
				jnscz = new JNSCZ(this.a, null, this, baseSettings, true);
			}
			if (this.c != -1)
			{
				jnscz.c = new Size(this.c, 0);
			}
			jnscz.h = this.b;
			jnscz.i = A_3;
			if (this.f)
			{
				jnscz.u = true;
			}
			this.a(jnscz);
			UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
			uipermission.Assert();
			try
			{
				if (Form.ActiveForm == null)
				{
					this.s().a = true;
				}
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			jnscz.b(A_2);
		}

		// Token: 0x06001834 RID: 6196 RVA: 0x0009A5F4 File Offset: 0x000987F4
		public void Show(Control control, Point pos)
		{
			pos = control.PointToScreen(pos);
			this.a(control, pos, 0);
		}

		// Token: 0x06001835 RID: 6197 RVA: 0x0009A608 File Offset: 0x00098808
		public void Show(Point pos)
		{
			this.a(null, pos, 0);
		}

		// Token: 0x06001836 RID: 6198 RVA: 0x0009A614 File Offset: 0x00098814
		public void Show(Control control, int x, int y)
		{
			Point point = new Point(x, y);
			point = control.PointToScreen(point);
			this.Show(control, point);
		}

		// Token: 0x06001837 RID: 6199 RVA: 0x0009A63A File Offset: 0x0009883A
		public void Close()
		{
			this.a(CommandCloseReason.CloseCalled);
		}

		// Token: 0x06001838 RID: 6200 RVA: 0x0009A644 File Offset: 0x00098844
		internal bool a(Shortcut A_1, UICommandCollection A_2, Control A_3, Message A_4)
		{
			foreach (object obj in A_2)
			{
				UICommand uicommand = (UICommand)obj;
				if (uicommand.IsEnabled && uicommand.ah())
				{
					if (uicommand.Shortcut == A_1)
					{
						if (A_3 == null || A_3.PreProcessControlMessage(ref A_4) == PreProcessControlState.MessageNotNeeded)
						{
							this.a = true;
							uicommand.ar();
							this.a = false;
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
					if (uicommand.Commands.Count > 0 && this.a(A_1, uicommand.Commands, A_3, A_4))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06001839 RID: 6201 RVA: 0x0009A75C File Offset: 0x0009895C
		internal void u()
		{
			if (this.s() != null)
			{
				this.s().R();
			}
		}

		// Token: 0x0600183A RID: 6202 RVA: 0x0009A771 File Offset: 0x00098971
		internal void v()
		{
			this.OnPopup(EventArgs.Empty);
		}

		// Token: 0x1400006C RID: 108
		// (add) Token: 0x0600183B RID: 6203 RVA: 0x0009A77E File Offset: 0x0009897E
		// (remove) Token: 0x0600183C RID: 6204 RVA: 0x0009A791 File Offset: 0x00098991
		[Description("Occurs when the mouse pointer hovers over one of the command.")]
		public event CommandEventHandler CommandMouseHover
		{
			add
			{
				base.Events.AddHandler(UIContextMenu.a, value);
			}
			remove
			{
				base.Events.RemoveHandler(UIContextMenu.a, value);
			}
		}

		// Token: 0x0600183D RID: 6205 RVA: 0x0009A7A4 File Offset: 0x000989A4
		protected virtual void OnCommandMouseHover(CommandEventArgs e)
		{
			CommandEventHandler commandEventHandler = base.Events[UIContextMenu.a] as CommandEventHandler;
			if (commandEventHandler != null)
			{
				commandEventHandler(this, e);
			}
		}

		// Token: 0x1400006D RID: 109
		// (add) Token: 0x0600183E RID: 6206 RVA: 0x0009A7D2 File Offset: 0x000989D2
		// (remove) Token: 0x0600183F RID: 6207 RVA: 0x0009A7E5 File Offset: 0x000989E5
		[Description("Occurs when the mouse pointer leaves one of the associated commands.")]
		public event CommandEventHandler CommandMouseLeave
		{
			add
			{
				base.Events.AddHandler(UIContextMenu.b, value);
			}
			remove
			{
				base.Events.RemoveHandler(UIContextMenu.b, value);
			}
		}

		// Token: 0x06001840 RID: 6208 RVA: 0x0009A7F8 File Offset: 0x000989F8
		protected virtual void OnCommandMouseLeave(CommandEventArgs e)
		{
			CommandEventHandler commandEventHandler = base.Events[UIContextMenu.b] as CommandEventHandler;
			if (commandEventHandler != null)
			{
				commandEventHandler(this, e);
			}
		}

		// Token: 0x1400006E RID: 110
		// (add) Token: 0x06001841 RID: 6209 RVA: 0x0009A826 File Offset: 0x00098A26
		// (remove) Token: 0x06001842 RID: 6210 RVA: 0x0009A839 File Offset: 0x00098A39
		[Description("Occurs when the user clicks on a UICommand.")]
		public event CommandEventHandler CommandClick
		{
			add
			{
				base.Events.AddHandler(UIContextMenu.c, value);
			}
			remove
			{
				base.Events.RemoveHandler(UIContextMenu.c, value);
			}
		}

		// Token: 0x06001843 RID: 6211 RVA: 0x0009A84C File Offset: 0x00098A4C
		protected virtual void OnCommandClick(CommandEventArgs e)
		{
			CommandEventHandler commandEventHandler = base.Events[UIContextMenu.c] as CommandEventHandler;
			if (commandEventHandler != null)
			{
				commandEventHandler(this, e);
			}
		}

		// Token: 0x1400006F RID: 111
		// (add) Token: 0x06001844 RID: 6212 RVA: 0x0009A87A File Offset: 0x00098A7A
		// (remove) Token: 0x06001845 RID: 6213 RVA: 0x0009A88D File Offset: 0x00098A8D
		[Description("Event fired when the ControlValue property of one of the commands has changed.")]
		public event CommandEventHandler CommandControlValueChanged
		{
			add
			{
				base.Events.AddHandler(UIContextMenu.d, value);
			}
			remove
			{
				base.Events.RemoveHandler(UIContextMenu.d, value);
			}
		}

		// Token: 0x06001846 RID: 6214 RVA: 0x0009A8A0 File Offset: 0x00098AA0
		protected virtual void OnCommandControlValueChanged(CommandEventArgs e)
		{
			CommandEventHandler commandEventHandler = base.Events[UIContextMenu.d] as CommandEventHandler;
			if (commandEventHandler != null)
			{
				commandEventHandler(this, e);
			}
		}

		// Token: 0x14000070 RID: 112
		// (add) Token: 0x06001847 RID: 6215 RVA: 0x0009A8CE File Offset: 0x00098ACE
		// (remove) Token: 0x06001848 RID: 6216 RVA: 0x0009A8E1 File Offset: 0x00098AE1
		[Description("Occurs before the context menu is displayed.")]
		public event EventHandler Popup
		{
			add
			{
				base.Events.AddHandler(UIContextMenu.e, value);
			}
			remove
			{
				base.Events.RemoveHandler(UIContextMenu.e, value);
			}
		}

		// Token: 0x06001849 RID: 6217 RVA: 0x0009A8F4 File Offset: 0x00098AF4
		protected virtual void OnPopup(EventArgs e)
		{
			EventHandler eventHandler = base.Events[UIContextMenu.e] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x14000071 RID: 113
		// (add) Token: 0x0600184A RID: 6218 RVA: 0x0009A922 File Offset: 0x00098B22
		// (remove) Token: 0x0600184B RID: 6219 RVA: 0x0009A935 File Offset: 0x00098B35
		[Description("Occurs before the context menu is closed.")]
		public event EventHandler Closed
		{
			add
			{
				base.Events.AddHandler(UIContextMenu.f, value);
			}
			remove
			{
				base.Events.RemoveHandler(UIContextMenu.f, value);
			}
		}

		// Token: 0x0600184C RID: 6220 RVA: 0x0009A948 File Offset: 0x00098B48
		protected virtual void OnClosed(EventArgs e)
		{
			EventHandler eventHandler = base.Events[UIContextMenu.f] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x14000072 RID: 114
		// (add) Token: 0x0600184D RID: 6221 RVA: 0x0009A976 File Offset: 0x00098B76
		// (remove) Token: 0x0600184E RID: 6222 RVA: 0x0009A989 File Offset: 0x00098B89
		[Description("Occurs when the context menu is about to be closed.")]
		public event CommandClosingEventHandler Closing
		{
			add
			{
				base.Events.AddHandler(UIContextMenu.g, value);
			}
			remove
			{
				base.Events.RemoveHandler(UIContextMenu.g, value);
			}
		}

		// Token: 0x0600184F RID: 6223 RVA: 0x0009A99C File Offset: 0x00098B9C
		protected virtual void OnClosing(CommandClosingEventArgs e)
		{
			CommandClosingEventHandler commandClosingEventHandler = base.Events[UIContextMenu.g] as CommandClosingEventHandler;
			if (commandClosingEventHandler != null)
			{
				commandClosingEventHandler(this, e);
			}
		}

		// Token: 0x14000073 RID: 115
		// (add) Token: 0x06001850 RID: 6224 RVA: 0x0009A9CA File Offset: 0x00098BCA
		// (remove) Token: 0x06001851 RID: 6225 RVA: 0x0009A9DD File Offset: 0x00098BDD
		[Description("Occurs when the drop-down window of one of the commands is dismissed and disappears.")]
		public event CommandEventHandler CommandCloseUp
		{
			add
			{
				base.Events.AddHandler(UIContextMenu.h, value);
			}
			remove
			{
				base.Events.AddHandler(UIContextMenu.h, value);
			}
		}

		// Token: 0x06001852 RID: 6226 RVA: 0x0009A9F0 File Offset: 0x00098BF0
		protected virtual void OnCommandCloseUp(CommandEventArgs e)
		{
			CommandEventHandler commandEventHandler = base.Events[UIContextMenu.h] as CommandEventHandler;
			if (commandEventHandler != null)
			{
				commandEventHandler(this, e);
			}
		}

		// Token: 0x14000074 RID: 116
		// (add) Token: 0x06001853 RID: 6227 RVA: 0x0009AA1E File Offset: 0x00098C1E
		// (remove) Token: 0x06001854 RID: 6228 RVA: 0x0009AA31 File Offset: 0x00098C31
		[Description("Occurs when the drop-down window of one of the commands is about to be closed.")]
		public event CommandClosingEventHandler CommandClosing
		{
			add
			{
				base.Events.AddHandler(UIContextMenu.i, value);
			}
			remove
			{
				base.Events.AddHandler(UIContextMenu.i, value);
			}
		}

		// Token: 0x06001855 RID: 6229 RVA: 0x0009AA44 File Offset: 0x00098C44
		protected virtual void OnCommandClosing(CommandClosingEventArgs e)
		{
			CommandClosingEventHandler commandClosingEventHandler = base.Events[UIContextMenu.i] as CommandClosingEventHandler;
			if (commandClosingEventHandler != null)
			{
				commandClosingEventHandler(this, e);
			}
		}

		// Token: 0x14000075 RID: 117
		// (add) Token: 0x06001856 RID: 6230 RVA: 0x0009AA72 File Offset: 0x00098C72
		// (remove) Token: 0x06001857 RID: 6231 RVA: 0x0009AA85 File Offset: 0x00098C85
		[Description("Occurs before one of the commands in the UIContextMenu displays its list of subcommands.")]
		public event CommandEventHandler CommandPopup
		{
			add
			{
				base.Events.AddHandler(UIContextMenu.j, value);
			}
			remove
			{
				base.Events.RemoveHandler(UIContextMenu.j, value);
			}
		}

		// Token: 0x06001858 RID: 6232 RVA: 0x0009AA98 File Offset: 0x00098C98
		protected virtual void OnCommandPopup(CommandEventArgs e)
		{
			CommandEventHandler commandEventHandler = base.Events[UIContextMenu.j] as CommandEventHandler;
			if (commandEventHandler != null)
			{
				commandEventHandler(this, e);
			}
		}

		// Token: 0x04000943 RID: 2371
		private Container a;

		// Token: 0x04000944 RID: 2372
		private bool a;

		// Token: 0x04000945 RID: 2373
		private bool b;

		// Token: 0x04000946 RID: 2374
		private bool c;

		// Token: 0x04000947 RID: 2375
		private bool d;

		// Token: 0x04000948 RID: 2376
		private Size a = Size.Empty;

		// Token: 0x04000949 RID: 2377
		private Size b = Size.Empty;

		// Token: 0x0400094A RID: 2378
		private InheritableBoolean a;

		// Token: 0x0400094B RID: 2379
		internal Control a;

		// Token: 0x0400094C RID: 2380
		internal int a = -1;

		// Token: 0x0400094D RID: 2381
		private string a = global::a.a("");

		// Token: 0x0400094E RID: 2382
		private UICommandCollection a;

		// Token: 0x0400094F RID: 2383
		private ImageList a;

		// Token: 0x04000950 RID: 2384
		private ImageList b;

		// Token: 0x04000951 RID: 2385
		internal UICommandManager a;

		// Token: 0x04000952 RID: 2386
		private UIPopupSettings a;

		// Token: 0x04000953 RID: 2387
		private InheritableBoolean b;

		// Token: 0x04000954 RID: 2388
		private VisualStyle a;

		// Token: 0x04000955 RID: 2389
		private Office2007ColorScheme a;

		// Token: 0x04000956 RID: 2390
		private Color a;

		// Token: 0x04000957 RID: 2391
		private string b;

		// Token: 0x04000958 RID: 2392
		private View a;

		// Token: 0x04000959 RID: 2393
		private bool e = true;

		// Token: 0x0400095A RID: 2394
		private InheritableBoolean c;

		// Token: 0x0400095B RID: 2395
		private DropDownAnimation a;

		// Token: 0x0400095C RID: 2396
		private JNSCZ a;

		// Token: 0x0400095D RID: 2397
		internal bool f;

		// Token: 0x0400095E RID: 2398
		internal int b = -1;

		// Token: 0x0400095F RID: 2399
		internal int c = -1;

		// Token: 0x04000960 RID: 2400
		private static readonly object a = new object();

		// Token: 0x04000961 RID: 2401
		private static readonly object b = new object();

		// Token: 0x04000962 RID: 2402
		private static readonly object c = new object();

		// Token: 0x04000963 RID: 2403
		private static readonly object d = new object();

		// Token: 0x04000964 RID: 2404
		private static readonly object e = new object();

		// Token: 0x04000965 RID: 2405
		private static readonly object f = new object();

		// Token: 0x04000966 RID: 2406
		private static readonly object g = new object();

		// Token: 0x04000967 RID: 2407
		private static readonly object h = new object();

		// Token: 0x04000968 RID: 2408
		private static readonly object i = new object();

		// Token: 0x04000969 RID: 2409
		private static readonly object j = new object();

		// Token: 0x020000D1 RID: 209
		// (Invoke) Token: 0x06001897 RID: 6295
		private delegate void a(Point pos);
	}
}
