using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.ComponentModel.Design.Serialization;
using System.Configuration;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Design;
using System.IO;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;
using Janus.Windows.Common;
using Janus.Windows.Common.Layouts;
using Janus.Windows.UI.Design;
using Janus.Windows.UI.Dock.Internal;
using Janus.Windows.UI.Internal;

namespace Janus.Windows.UI.Dock
{
	// Token: 0x02000003 RID: 3
	[Designer(typeof(UIPanelManagerDesigner))]
	[LicenseProvider(typeof(UIBarsLicenseProvider))]
	[ToolboxItem(true)]
	[DesignerSerializer(typeof(PanelManagerSerializer), typeof(CodeDomSerializer))]
	public class UIPanelManager : Component, ISupportInitialize, IFormatStyleOwner, IJanusXmlLayoutsSupport, JNSI, ISupportVisualStyles, IPersistComponentSettings
	{
		// Token: 0x0600000D RID: 13 RVA: 0x000030C0 File Offset: 0x000012C0
		public UIPanelManager(IContainer container)
		{
			this.b();
			this.f();
			if (container != null)
			{
				container.Add(this);
			}
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00003144 File Offset: 0x00001344
		internal UIBarsLicenseProvider.b a()
		{
			if (this.a != null)
			{
				return this.a.a();
			}
			return null;
		}

		// Token: 0x0600000F RID: 15 RVA: 0x0000315C File Offset: 0x0000135C
		private void b()
		{
			if (UIPanelManager.e)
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
						LicenseManager.CurrentContext = new JNSBH();
						LicenseManager.LockContext(UIPanelManager.a);
						this.a = (UIBarsLicenseProvider.a)LicenseManager.Validate(typeof(UIPanelManager), this);
						if (this.a != null)
						{
							UIPanelManager.e = true;
						}
					}
					finally
					{
						LicenseManager.UnlockContext(UIPanelManager.a);
						LicenseManager.CurrentContext = currentContext;
					}
					return;
				}
			}
			this.a = (UIBarsLicenseProvider.a)LicenseManager.Validate(typeof(UIPanelManager), this);
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00003224 File Offset: 0x00001424
		internal bool c()
		{
			return this.f;
		}

		// Token: 0x06000011 RID: 17 RVA: 0x0000322C File Offset: 0x0000142C
		void ISupportInitialize.BeginInit()
		{
			this.f = true;
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00003235 File Offset: 0x00001435
		void ISupportInitialize.EndInit()
		{
			if (this.a != null && !this.a.a())
			{
				return;
			}
			if (this.f)
			{
				this.N();
			}
		}

		// Token: 0x06000013 RID: 19 RVA: 0x0000325B File Offset: 0x0000145B
		JNSDL JNSI.GetPanelInfo(PanelDockState dockState)
		{
			return this.a.a(dockState);
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00003269 File Offset: 0x00001469
		bool JNSI.OnPanelAdd(UIPanelBase panel, int index)
		{
			return true;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x0000326C File Offset: 0x0000146C
		void JNSI.OnPanelAdded(UIPanelBase panel)
		{
			this.a(panel, panel.AutoHide);
			this.Y();
			this.b(true);
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00003288 File Offset: 0x00001488
		bool JNSI.OnPanelMove(UIPanelBase panel, int index)
		{
			return true;
		}

		// Token: 0x06000017 RID: 23 RVA: 0x0000328B File Offset: 0x0000148B
		void JNSI.OnPanelMoved(UIPanelBase panel)
		{
			this.Y();
			this.b(true);
		}

		// Token: 0x06000018 RID: 24 RVA: 0x0000329A File Offset: 0x0000149A
		bool JNSI.OnPanelRemove(UIPanelBase panel)
		{
			return true;
		}

		// Token: 0x06000019 RID: 25 RVA: 0x0000329D File Offset: 0x0000149D
		void JNSI.OnPanelRemoved(UIPanelBase panel)
		{
			this.d.j();
			this.a.j();
			this.b.j();
			this.c.j();
			this.b(true);
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600001A RID: 26 RVA: 0x000032D2 File Offset: 0x000014D2
		UIPanelManager JNSI.PanelManager
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600001B RID: 27 RVA: 0x000032D5 File Offset: 0x000014D5
		UIPanelCollection JNSI.Panels
		{
			get
			{
				return this.Panels;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600001C RID: 28 RVA: 0x000032DD File Offset: 0x000014DD
		Guid JNSI.Id
		{
			get
			{
				return Guid.Empty;
			}
		}

		// Token: 0x0600001D RID: 29 RVA: 0x000032E4 File Offset: 0x000014E4
		void JNSI.InvalidateLayout()
		{
			this.b(true);
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600001E RID: 30 RVA: 0x000032ED File Offset: 0x000014ED
		Control IFormatStyleOwner.Owner
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x0600001F RID: 31 RVA: 0x000032F5 File Offset: 0x000014F5
		void IFormatStyleOwner.PropertyChange()
		{
			this.a(this.a);
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000020 RID: 32 RVA: 0x00003303 File Offset: 0x00001503
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000021 RID: 33 RVA: 0x00003306 File Offset: 0x00001506
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000022 RID: 34 RVA: 0x00003309 File Offset: 0x00001509
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000023 RID: 35 RVA: 0x0000330C File Offset: 0x0000150C
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader reader)
		{
			this.a(reader, PersistMode.PanelLayout, true);
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00003318 File Offset: 0x00001518
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.a != null)
			{
				this.a.Update();
			}
			else if (this.a != PersistMode.TabbedMdiLayout)
			{
				this.a(info);
			}
			if (this.a != PersistMode.PanelLayout)
			{
				this.b(info);
			}
			if (this.a != PersistMode.TabbedMdiLayout && this.a.Count > 0)
			{
				info.AddValue(global::a.a("ᒵᓊᓢᓘᓞᓝᓜ"), this.a);
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000025 RID: 37 RVA: 0x00003387 File Offset: 0x00001587
		// (set) Token: 0x06000026 RID: 38 RVA: 0x0000338F File Offset: 0x0000158F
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

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000027 RID: 39 RVA: 0x00003398 File Offset: 0x00001598
		// (set) Token: 0x06000028 RID: 40 RVA: 0x000033A0 File Offset: 0x000015A0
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

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000029 RID: 41 RVA: 0x000033A9 File Offset: 0x000015A9
		// (set) Token: 0x0600002A RID: 42 RVA: 0x000033B4 File Offset: 0x000015B4
		[Localizable(false)]
		[Browsable(false)]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public UIPanelLayout CurrentLayout
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value != null && value.a() != this)
				{
					throw new InvalidOperationException(global::a.a("ᒽᓑᓎᒉᓕᓊᓢᓘᓞᓝᒉᓖᓞᓜᓝᒉᓋᓎᓕᓘᓗᓐᒉᓝᓘᒉᓝᓑᓎᒉᒵᓊᓢᓘᓞᓝᓜᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓘᓏᒉᓝᓑᓎᒉᓌᓘᓖᓙᓘᓗᓎᓗᓝᒗ"));
				}
				if (value != null && !value.a())
				{
					throw new InvalidOperationException(global::a.a("ᒲᓗᓌᓛᓎᓖᓎᓗᓝᓊᓕᒉᓕᓊᓢᓘᓞᓝᓜᒉᓌᓊᓗᒉᓋᓎᒉᓕᓘᓊᓍᓎᓍᒉᓘᓗᓕᓢᒉᓠᓑᓎᓗᒉᓝᓑᓎᓢᒉᓊᓛᓎᒉᓌᓘᓗᓝᓊᓒᓗᓎᓍᒉᓒᓗᒉᓝᓑᓎᒉᓕᓊᓢᓘᓞᓝᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓘᓏᒉᓊᒉᓜᓝᓊᓗᓍᓊᓕᓘᓗᓎᒉᓕᓊᓢᓘᓞᓝᒗ"));
				}
				try
				{
					if (this.a != value)
					{
						CancelEventArgs cancelEventArgs = new CancelEventArgs(false);
						this.OnCurrentLayoutChanging(cancelEventArgs);
						if (!cancelEventArgs.Cancel)
						{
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
							if (!this.f)
							{
								this.d();
							}
						}
					}
				}
				catch (Exception ex)
				{
					throw ex;
				}
			}
		}

		// Token: 0x0600002B RID: 43 RVA: 0x0000347C File Offset: 0x0000167C
		private void d()
		{
			this.b = this.a;
			UIPanelLayout uipanelLayout = null;
			if (this.a != null)
			{
				uipanelLayout = this.a.a();
			}
			if (uipanelLayout == null || uipanelLayout.LayoutString == global::a.a(""))
			{
				this.a(new JanusLayoutReader(), PersistMode.PanelLayout, true);
			}
			else
			{
				JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromLayout(uipanelLayout);
				PropertyValue propertyValue = janusLayoutReader[global::a.a("ᒾᒲᒹᓊᓗᓎᓕᒶᓊᓗᓊᓐᓎᓛ")];
				if (propertyValue != null)
				{
					propertyValue.DeserializeObject(this);
				}
				if (!this.f)
				{
					this.OnLayoutLoad(EventArgs.Empty);
				}
			}
			this.OnCurrentLayoutChanged(EventArgs.Empty);
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00003514 File Offset: 0x00001714
		public void LoadLayout(UIPanelLayout layout)
		{
			if (layout == null)
			{
				throw new ArgumentNullException();
			}
			if (!layout.a())
			{
				throw new InvalidOperationException(global::a.a("ᒲᓗᓌᓛᓎᓖᓎᓗᓝᓊᓕᒉᓕᓊᓢᓘᓞᓝᓜᒉᓌᓊᓗᒉᓋᓎᒉᓕᓘᓊᓍᓎᓍᒉᓘᓗᓕᓢᒉᓠᓑᓎᓗᒉᓝᓑᓎᓢᒉᓊᓛᓎᒉᓌᓘᓗᓝᓊᓒᓗᓎᓍᒉᓒᓗᒉᓝᓑᓎᒉᓕᓊᓢᓘᓞᓝᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓘᓏᒉᓊᒉᓜᓝᓊᓗᓍᓊᓕᓘᓗᓎᒉᓕᓊᓢᓘᓞᓝᒗ"));
			}
			layout = layout.a();
			JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromLayout(layout);
			PropertyValue propertyValue = janusLayoutReader[global::a.a("ᒾᒲᒹᓊᓗᓎᓕᒶᓊᓗᓊᓐᓎᓛ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this);
			}
		}

		// Token: 0x0600002D RID: 45 RVA: 0x0000356C File Offset: 0x0000176C
		public void LoadLayoutFile(Stream stream)
		{
			this.a(stream, PersistMode.All);
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00003578 File Offset: 0x00001778
		private void a(Stream A_1, PersistMode A_2)
		{
			long num = DateTime.Now.Ticks;
			JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromStream(A_1);
			PropertyValue propertyValue = janusLayoutReader[global::a.a("ᒹᓊᓗᓎᓕᒶᓊᓗᓊᓐᓎᓛᒵᓊᓢᓘᓞᓝᒯᓒᓕᓎ")];
			if (propertyValue != null)
			{
				JanusLayoutReader layoutReader = propertyValue.GetLayoutReader();
				this.a.Clear();
				propertyValue = layoutReader[global::a.a("ᒵᓊᓢᓘᓞᓝᓜ")];
				if (propertyValue != null)
				{
					propertyValue.DeserializeObject(this.a);
				}
				UIPanelLayout uipanelLayout = this.a.b();
				if (uipanelLayout != null)
				{
					A_2 = PersistMode.TabbedMdiLayout;
				}
				this.a(layoutReader, A_2, uipanelLayout == null);
				if (uipanelLayout != null)
				{
					this.CurrentLayout = uipanelLayout;
				}
				else
				{
					this.CurrentLayout = null;
					this.OnLayoutLoad(EventArgs.Empty);
				}
			}
			num = DateTime.Now.Ticks - num;
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00003633 File Offset: 0x00001833
		public void SaveLayoutFile(Stream stream)
		{
			this.SaveLayoutFile(stream, PersistMode.All);
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00003640 File Offset: 0x00001840
		public void SaveLayoutFile(Stream stream, PersistMode persistMode)
		{
			if (this.a != null)
			{
				this.a.Update();
			}
			this.a = persistMode;
			try
			{
				JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter(new PropertyValue(global::a.a("ᒹᓊᓗᓎᓕᒶᓊᓗᓊᓐᓎᓛᒵᓊᓢᓘᓞᓝᒯᓒᓕᓎ"), this)
				{
					LayoutType = global::a.a("ᒳᓊᓗᓞᓜᒗᓀᓒᓗᓍᓘᓠᓜᒗᒾᒲᒗᒭᓘᓌᓔᒗᒾᒲᒹᓊᓗᓎᓕᒶᓊᓗᓊᓐᓎᓛ")
				}, true);
				janusLayoutWriter.FillStream(stream);
			}
			catch (Exception ex)
			{
				throw ex;
			}
			finally
			{
				this.a = PersistMode.PanelLayout;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000031 RID: 49 RVA: 0x000036C4 File Offset: 0x000018C4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public UIPanelLayoutCollection Layouts
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000032 RID: 50 RVA: 0x000036CC File Offset: 0x000018CC
		// (set) Token: 0x06000033 RID: 51 RVA: 0x0000370C File Offset: 0x0000190C
		[DefaultValue(null)]
		[Localizable(true)]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Stream LayoutStream
		{
			get
			{
				if (this.a != null && this.a.Count == 0)
				{
					return null;
				}
				MemoryStream memoryStream = new MemoryStream();
				this.SaveLayoutFile(memoryStream);
				memoryStream.Flush();
				memoryStream.Position = 0L;
				return memoryStream;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00003718 File Offset: 0x00001918
		public UIPanelLayout GetLayout()
		{
			UIPanelLayout uipanelLayout = new UIPanelLayout();
			JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter();
			this.a(janusLayoutWriter);
			JanusLayoutWriter.StoreInLayout(global::a.a("ᒾᒲᒹᓊᓗᓎᓕᒶᓊᓗᓊᓐᓎᓛ"), janusLayoutWriter, uipanelLayout);
			return uipanelLayout;
		}

		// Token: 0x06000035 RID: 53 RVA: 0x0000374C File Offset: 0x0000194C
		internal void a(JanusLayoutWriter A_1)
		{
			if (!this.b)
			{
				A_1.AddValue(global::a.a("ᒪᓕᓕᓘᓠᒹᓊᓗᓎᓕᒭᓛᓊᓐ"), this.b);
			}
			if (!this.a)
			{
				A_1.AddValue(global::a.a("ᒪᓕᓕᓘᓠᒹᓊᓗᓎᓕᒭᓛᓘᓙ"), this.a);
			}
			if (!this.c)
			{
				A_1.AddValue(global::a.a("ᒪᓕᓕᓘᓠᒹᓊᓗᓎᓕᒻᓎᓜᓒᓣᓎ"), this.c);
			}
			if (this.a != Color.Empty)
			{
				A_1.AddValue(global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛᒪᓞᓝᓘᒱᓒᓍᓎᒼᓝᓛᓒᓙ"), this.a);
			}
			if (this.b != Color.Empty)
			{
				A_1.AddValue(global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛᒰᓛᓊᓍᓒᓎᓗᓝᒪᓞᓝᓘᒱᓒᓍᓎᒼᓝᓛᓒᓙ"), this.b);
			}
			if (this.d != Color.Empty)
			{
				A_1.AddValue(global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛᒰᓛᓊᓍᓒᓎᓗᓝᒼᓙᓕᓒᓝᓝᓎᓛ"), this.d);
			}
			if (this.c != Color.Empty)
			{
				A_1.AddValue(global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛᒼᓙᓕᓒᓝᓝᓎᓛ"), this.c);
			}
			if (this.e != Color.Empty)
			{
				A_1.AddValue(global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛᒻᓎᓜᓒᓣᓎᒫᓊᓛ"), this.e);
			}
			if (this.f != Color.Empty)
			{
				A_1.AddValue(global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛᒰᓛᓊᓍᓒᓎᓗᓝᒻᓎᓜᓒᓣᓎᒫᓊᓛ"), this.f);
			}
			if (this.a.ShouldSerialize())
			{
				A_1.AddValue(global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒹᓊᓗᓎᓕᒼᓎᓝᓝᓒᓗᓐᓜ"), this.a);
			}
			if (this.a != TabGroupStyle.Tab)
			{
				A_1.AddValue(global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒽᓊᓋᒰᓛᓘᓞᓙᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.a != DockingStyleMode.VS2005)
			{
				A_1.AddValue(global::a.a("ᒭᓘᓌᓔᓒᓗᓐᒼᓝᓢᓕᓎᒶᓘᓍᓎ"), this.a);
			}
			if (this.a != PanelVisualStyle.Office2003)
			{
				A_1.AddValue(global::a.a("ᒿᓒᓜᓞᓊᓕᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.a.ShouldSerialize())
			{
				A_1.AddValue(global::a.a("ᒹᓊᓗᓎᓕᒹᓊᓍᓍᓒᓗᓐ"), this.a);
			}
			if (this.a != 4)
			{
				A_1.AddValue(global::a.a("ᒼᓙᓕᓒᓝᓝᓎᓛᒼᓒᓣᓎ"), this.a);
			}
			if (!this.a.a())
			{
				A_1.AddValue(global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎᒽᓊᓋᒼᓝᓛᓒᓙ"), this.a);
			}
			if (!this.d)
			{
				A_1.AddValue(global::a.a("ᒾᓜᓎᒽᓑᓎᓖᓎᓜ"), this.d);
			}
			if (this.a != null)
			{
				A_1.AddValue(global::a.a("ᒾᓜᓎᒬᓘᓖᓙᓊᓝᓒᓋᓕᓎᒽᓎᓡᓝᒻᓎᓗᓍᓎᓛᓒᓗᓐ"), this.a);
			}
			if (this.BuiltInTexts.a())
			{
				A_1.AddValue(global::a.a("ᒫᓞᓒᓕᓝᒲᓗᓝᒽᓎᓡᓝᓜ"), this.a);
			}
			int num = 0;
			ArrayList arrayList = this.O();
			foreach (object obj in arrayList)
			{
				UIPanelBase value = (UIPanelBase)obj;
				A_1.AddValue(global::a.a("ᒹᓊᓗᓎᓕ") + num, value);
				num++;
			}
			if (arrayList.Count > 0)
			{
				A_1.AddValue(global::a.a("ᒭᓘᓌᓔᒲᓗᓏᓘ"), this.a);
			}
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00003AC4 File Offset: 0x00001CC4
		internal void a(JanusLayoutReader A_1, PersistMode A_2, bool A_3)
		{
			if (A_2 != PersistMode.TabbedMdiLayout)
			{
				A_2 = (PersistMode)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒹᓎᓛᓜᓒᓜᓝᒶᓘᓍᓎ"), typeof(PersistMode), PersistMode.All);
			}
			if (A_2 != PersistMode.TabbedMdiLayout)
			{
				this.SuspendPanelLayout();
				this.VisualStyle = (PanelVisualStyle)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒿᓒᓜᓞᓊᓕᒼᓝᓢᓕᓎ"), typeof(PanelVisualStyle), PanelVisualStyle.Office2003);
				this.UseThemes = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒾᓜᓎᒽᓑᓎᓖᓎᓜ"), typeof(bool), true);
				object propertyValue = JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒾᓜᓎᒬᓘᓖᓙᓊᓝᓒᓋᓕᓎᒽᓎᓡᓝᒻᓎᓗᓍᓎᓛᓒᓗᓐ"), typeof(bool), null);
				if (propertyValue != null)
				{
					this.a = new bool?((bool)propertyValue);
				}
				PropertyValue propertyValue2 = A_1[global::a.a("ᒫᓞᓒᓕᓝᒲᓗᓝᒽᓎᓡᓝᓜ")];
				if (propertyValue2 != null)
				{
					propertyValue2.DeserializeObject(this.BuiltInTexts);
				}
				this.b = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒪᓕᓕᓘᓠᒹᓊᓗᓎᓕᒭᓛᓊᓐ"), typeof(bool), true);
				this.a = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒪᓕᓕᓘᓠᒹᓊᓗᓎᓕᒭᓛᓘᓙ"), typeof(bool), true);
				this.c = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒪᓕᓕᓘᓠᒹᓊᓗᓎᓕᒻᓎᓜᓒᓣᓎ"), typeof(bool), true);
				this.a = (Color)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛᒪᓞᓝᓘᒱᓒᓍᓎᒼᓝᓛᓒᓙ"), typeof(Color), Color.Empty);
				this.b = (Color)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛᒰᓛᓊᓍᓒᓎᓗᓝᒪᓞᓝᓘᒱᓒᓍᓎᒼᓝᓛᓒᓙ"), typeof(Color), Color.Empty);
				this.c = (Color)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛᒼᓙᓕᓒᓝᓝᓎᓛ"), typeof(Color), Color.Empty);
				this.d = (Color)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛᒰᓛᓊᓍᓒᓎᓗᓝᒼᓙᓕᓒᓝᓝᓎᓛ"), typeof(Color), Color.Empty);
				this.e = (Color)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛᒻᓎᓜᓒᓣᓎᒫᓊᓛ"), typeof(Color), Color.Empty);
				this.BackColorGradientResizeBar = (Color)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛᒰᓛᓊᓍᓒᓎᓗᓝᒻᓎᓜᓒᓣᓎᒫᓊᓛ"), typeof(Color), Color.Empty);
				this.a = (DockingStyleMode)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒭᓘᓌᓔᓒᓗᓐᒼᓝᓢᓕᓎᒶᓘᓍᓎ"), typeof(DockingStyleMode), DockingStyleMode.VS2005);
				propertyValue2 = A_1[global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒹᓊᓗᓎᓕᒼᓎᓝᓝᓒᓗᓐᓜ")];
				if (propertyValue2 != null)
				{
					propertyValue2.DeserializeObject(this.a);
				}
				else
				{
					this.a.Reset();
				}
				this.a = (TabGroupStyle)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒽᓊᓋᒰᓛᓘᓞᓙᒼᓝᓢᓕᓎ"), typeof(TabGroupStyle), TabGroupStyle.Tab);
				propertyValue2 = A_1[global::a.a("ᒹᓊᓗᓎᓕᒹᓊᓍᓍᓒᓗᓐ")];
				if (propertyValue2 != null)
				{
					propertyValue2.DeserializeObject(this.a);
				}
				else
				{
					this.a.Reset();
				}
				this.a = (int)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒼᓙᓕᓒᓝᓝᓎᓛᒼᓒᓣᓎ"), typeof(int), 4);
				propertyValue2 = A_1[global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎᒽᓊᓋᒼᓝᓛᓒᓙ")];
				if (propertyValue2 != null)
				{
					propertyValue2.DeserializeObject(this.a);
				}
				else
				{
					this.a.Reset();
				}
				if (A_3)
				{
					this.a(A_1);
				}
				this.ResumePanelLayout();
				this.P();
			}
			if (A_2 != PersistMode.PanelLayout)
			{
				this.b(A_1);
			}
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00003E74 File Offset: 0x00002074
		private void a(UIAutoHideStrip A_1)
		{
			UIPanelBase[] panels = A_1.Panels;
			for (int i = panels.Length - 1; i >= 0; i--)
			{
				A_1.d(panels[i]);
			}
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00003EA4 File Offset: 0x000020A4
		private void a(JanusLayoutReader A_1)
		{
			this.a(this.d);
			this.a(this.a);
			this.a(this.c);
			this.a(this.b);
			if (this.a != null && this.a.ContainsFocus)
			{
				JNSBD.a(this.a);
			}
			ArrayList arrayList = this.O();
			foreach (object obj in arrayList)
			{
				UIPanelBase uipanelBase = (UIPanelBase)obj;
				uipanelBase.a(global::a.a("ᒻᓎᓖᓘᓟᓎ"));
				uipanelBase.a = this;
			}
			PropertyValue propertyValue = A_1[global::a.a("ᒭᓘᓌᓔᒲᓗᓏᓘ")];
			this.a = new JNSDK(this);
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.a);
			}
			ArrayList arrayList2 = new ArrayList();
			int num = 0;
			for (PropertyValue propertyValue2 = A_1[global::a.a("ᒹᓊᓗᓎᓕ") + num]; propertyValue2 != null; propertyValue2 = A_1[global::a.a("ᒹᓊᓗᓎᓕ") + num])
			{
				JanusLayoutReader layoutReader = propertyValue2.GetLayoutReader();
				Guid guid = (Guid)layoutReader[global::a.a("ᒲᓍ")].GetValue(typeof(Guid));
				UIPanelBase uipanelBase2 = this.a(guid, arrayList);
				if (uipanelBase2 != null)
				{
					uipanelBase2.a(global::a.a("ᒮᓡᓒᓜᓝᓒᓗᓐ"));
				}
				else
				{
					if (layoutReader[global::a.a("ᒰᓛᓘᓞᓙᒼᓝᓢᓕᓎ")] == null)
					{
						uipanelBase2 = new UIPanel(guid);
					}
					else
					{
						uipanelBase2 = new UIPanelGroup(guid);
					}
					uipanelBase2.a(global::a.a("ᒬᓛᓎᓊᓝᓎᓍ"));
				}
				propertyValue2.DeserializeObject(uipanelBase2);
				arrayList2.Add(uipanelBase2);
				JNSDL jnsdl = this.a.a().a(uipanelBase2.Id);
				if (jnsdl != null)
				{
					if (uipanelBase2 is UIPanelGroup)
					{
						jnsdl.a(((UIPanelGroup)uipanelBase2).StaticGroup);
					}
					uipanelBase2.a = jnsdl;
				}
				jnsdl = this.a.b().a(uipanelBase2.Id);
				if (jnsdl != null)
				{
					if (uipanelBase2 is UIPanelGroup)
					{
						jnsdl.a(((UIPanelGroup)uipanelBase2).StaticGroup);
					}
					uipanelBase2.b = jnsdl;
				}
				uipanelBase2.Visible = !uipanelBase2.Closed;
				num++;
			}
			ArrayList arrayList3 = new ArrayList();
			foreach (object obj2 in arrayList)
			{
				UIPanelBase uipanelBase3 = (UIPanelBase)obj2;
				if ((string)uipanelBase3.at() == global::a.a("ᒻᓎᓖᓘᓟᓎ"))
				{
					uipanelBase3.a = null;
					uipanelBase3.b(null);
					uipanelBase3.AutoHide = false;
					arrayList3.Add(uipanelBase3);
					try
					{
						if (base.Container != null)
						{
							base.Container.Remove(uipanelBase3);
							if (uipanelBase3 is UIPanel)
							{
								base.Container.Remove(((UIPanel)uipanelBase3).InnerContainer);
							}
							if (uipanelBase3.ContainerCaptionControl != null)
							{
								base.Container.Remove(uipanelBase3.ContainerCaptionControl);
							}
						}
					}
					catch
					{
					}
				}
			}
			arrayList = arrayList2;
			foreach (object obj3 in arrayList)
			{
				UIPanelBase uipanelBase4 = (UIPanelBase)obj3;
				if ((string)uipanelBase4.at() == global::a.a("ᒬᓛᓎᓊᓝᓎᓍ"))
				{
					string name = global::a.a("");
					string name2 = global::a.a("");
					if (base.Container != null)
					{
						if (uipanelBase4.Name.Length > 0)
						{
							try
							{
								base.Container.Add(uipanelBase4, uipanelBase4.Name);
								name = uipanelBase4.Name + global::a.a("ᒬᓘᓗᓝᓊᓒᓗᓎᓛ");
								name2 = uipanelBase4.Name + global::a.a("ᒬᓊᓙᓝᓒᓘᓗᒬᓘᓗᓝᓊᓒᓗᓎᓛ");
								goto IL_43D;
							}
							catch
							{
								base.Container.Add(uipanelBase4);
								if (uipanelBase4.Site != null && (uipanelBase4.Name == null || uipanelBase4.Name.Length == 0))
								{
									uipanelBase4.Name = uipanelBase4.Site.Name;
								}
								goto IL_43D;
							}
							goto IL_430;
						}
						goto IL_430;
						IL_43D:
						if (uipanelBase4 is UIPanel)
						{
							try
							{
								base.Container.Add(((UIPanel)uipanelBase4).InnerContainer, name);
							}
							catch
							{
								base.Container.Add(((UIPanel)uipanelBase4).InnerContainer);
								if (((UIPanel)uipanelBase4).InnerContainer.Site != null)
								{
									((UIPanel)uipanelBase4).InnerContainer.Name = ((UIPanel)uipanelBase4).InnerContainer.Site.Name;
								}
							}
						}
						if (uipanelBase4.ContainerCaptionControl != null)
						{
							try
							{
								base.Container.Add(uipanelBase4.ContainerCaptionControl, name2);
							}
							catch
							{
								base.Container.Add(uipanelBase4.ContainerCaptionControl);
								if (uipanelBase4.ContainerCaptionControl.Site != null)
								{
									uipanelBase4.ContainerCaptionControl.Name = uipanelBase4.ContainerCaptionControl.Site.Name;
								}
							}
							continue;
						}
						continue;
						IL_430:
						base.Container.Add(uipanelBase4);
						goto IL_43D;
					}
				}
			}
			this.a = arrayList;
			this.a(this.a.a(), PanelDockState.Docked);
			this.a(this.a.b(), PanelDockState.Floating);
			foreach (object obj4 in this.a)
			{
				UIPanelBase uipanelBase5 = (UIPanelBase)obj4;
				uipanelBase5.Q();
			}
			this.a = null;
			foreach (object obj5 in this.O())
			{
				UIPanelBase uipanelBase6 = (UIPanelBase)obj5;
				uipanelBase6.a = null;
			}
			foreach (object obj6 in arrayList3)
			{
				UIPanelBase uipanelBase7 = (UIPanelBase)obj6;
				uipanelBase7.Dispose();
			}
			this.RemoveRedundantGroups();
			this.P();
		}

		// Token: 0x06000039 RID: 57 RVA: 0x000045E4 File Offset: 0x000027E4
		private UIPanelBase a(Guid A_1, ArrayList A_2)
		{
			foreach (object obj in A_2)
			{
				UIPanelBase uipanelBase = (UIPanelBase)obj;
				if (uipanelBase.Id == A_1)
				{
					return uipanelBase;
				}
			}
			return null;
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00004648 File Offset: 0x00002848
		internal JanusApplicationSettings e()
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

		// Token: 0x0600003B RID: 59 RVA: 0x000046A4 File Offset: 0x000028A4
		public void LoadComponentSettings()
		{
			if (base.DesignMode)
			{
				return;
			}
			if (this.f)
			{
				this.N();
				MemoryStream memoryStream = new MemoryStream();
				this.SaveLayoutFile(memoryStream);
				byte[] defaultLayoutSettings = memoryStream.ToArray();
				this.e().DefaultLayoutSettings = defaultLayoutSettings;
				memoryStream.Close();
				memoryStream.Dispose();
			}
			byte[] layoutSettings = this.e().LayoutSettings;
			if (layoutSettings != null && layoutSettings.Length > 0)
			{
				MemoryStream memoryStream2 = new MemoryStream(layoutSettings);
				this.LoadLayoutFile(memoryStream2);
				memoryStream2.Close();
				memoryStream2.Dispose();
			}
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00004729 File Offset: 0x00002929
		public void ResetComponentSettings()
		{
			if (base.DesignMode)
			{
				return;
			}
			this.e().Reset();
			this.LoadComponentSettings();
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00004748 File Offset: 0x00002948
		public void SaveComponentSettings()
		{
			MemoryStream memoryStream = new MemoryStream();
			this.SaveLayoutFile(memoryStream);
			byte[] layoutSettings = memoryStream.ToArray();
			this.e().LayoutSettings = layoutSettings;
			this.e().Save();
			memoryStream.Close();
			memoryStream.Dispose();
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600003E RID: 62 RVA: 0x0000478E File Offset: 0x0000298E
		// (set) Token: 0x0600003F RID: 63 RVA: 0x00004796 File Offset: 0x00002996
		[DefaultValue(false)]
		[Description("Indicates whether the control should automatically persist its application settings properties.")]
		public bool SaveSettings
		{
			get
			{
				return this.g;
			}
			set
			{
				this.g = value;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000040 RID: 64 RVA: 0x000047A0 File Offset: 0x000029A0
		// (set) Token: 0x06000041 RID: 65 RVA: 0x0000480F File Offset: 0x00002A0F
		[Description("Gets or sets the value of the application settings key for the current instance of the control.")]
		public string SettingsKey
		{
			get
			{
				if ((this.a == null || this.a.Length == 0) && this.Site != null && this.Site.Name != null && this.Site.Name.Length > 0)
				{
					return this.Site.Name;
				}
				if (this.a == null)
				{
					return global::a.a("");
				}
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00004818 File Offset: 0x00002A18
		public UIPanelManager()
		{
			this.b();
			this.f();
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00004894 File Offset: 0x00002A94
		private void f()
		{
			this.a = new JNSDK(this);
			this.a = new UIPanelCollection(this, true);
			this.d = true;
			this.a = new TabbedMdiSettings(this);
			this.a = new UIPanelLayoutCollection(this);
			this.a = new UIFormatStyle(this);
			this.a = Color.Empty;
			this.b = Color.Empty;
			this.d = Color.Empty;
			this.e = Color.Empty;
			this.f = Color.Empty;
			this.c = Color.Empty;
			this.a = TabGroupStyle.Tab;
			this.a = PanelVisualStyle.Office2003;
			this.i();
			this.a = new PanelPadding(this, 3, 3, 3, 3);
			this.a = new DefaultPanelSettings(this);
			this.d = new UIAutoHideStrip(this, AutoHideStripDock.Bottom);
			this.a = new UIAutoHideStrip(this, AutoHideStripDock.Left);
			this.b = new UIAutoHideStrip(this, AutoHideStripDock.Right);
			this.c = new UIAutoHideStrip(this, AutoHideStripDock.Top);
			this.a = 4;
			this.b = true;
			this.a = true;
			this.c = true;
			VisualStyleManager.Office2007DefaultChanged += this.a;
			this.a = DockingStyleMode.VS2005;
		}

		// Token: 0x06000044 RID: 68 RVA: 0x000049BF File Offset: 0x00002BBF
		private void a(object A_1, EventArgs A_2)
		{
			this.w();
		}

		// Token: 0x06000045 RID: 69 RVA: 0x000049C7 File Offset: 0x00002BC7
		private bool g()
		{
			return this.VisualStyle == PanelVisualStyle.Office2007 || (this.UseThemes && JNSG.a(this.u()));
		}

		// Token: 0x06000046 RID: 70 RVA: 0x000049EC File Offset: 0x00002BEC
		internal void h()
		{
			this.b = null;
			if (this.a.a() != this.VisualStyle || this.g() != this.a.b())
			{
				if (this.a.a() == PanelVisualStyle.Office2003)
				{
					if (this.a.b())
					{
						this.b = new JNSCQ(this);
						return;
					}
					this.b = new JNSAI(this);
					return;
				}
				else if (this.a.a() == PanelVisualStyle.VS2005)
				{
					if (this.g())
					{
						this.b = new JNSBS(this);
						return;
					}
					this.b = new JNSBR(this);
					return;
				}
				else
				{
					if (this.a.a() == PanelVisualStyle.Office2007)
					{
						this.b = new JNSAY(this);
						return;
					}
					if (this.a.b())
					{
						this.b = new JNSDG(this);
						return;
					}
					this.b = new JNSAH(this);
				}
			}
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00004AD0 File Offset: 0x00002CD0
		private void i()
		{
			if (this.VisualStyle == PanelVisualStyle.Office2003)
			{
				if (this.g())
				{
					this.a = new JNSCQ(this);
				}
				else
				{
					this.a = new JNSAI(this);
				}
			}
			else if (this.VisualStyle == PanelVisualStyle.VS2005)
			{
				if (this.g())
				{
					this.a = new JNSBS(this);
				}
				else
				{
					this.a = new JNSBR(this);
				}
			}
			else if (this.VisualStyle == PanelVisualStyle.Office2007)
			{
				this.a = new JNSAY(this);
			}
			else if (this.g())
			{
				this.a = new JNSDG(this);
			}
			else
			{
				this.a = new JNSAH(this);
			}
			this.h();
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00004B76 File Offset: 0x00002D76
		internal JNSAH j()
		{
			return this.a;
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00004B7E File Offset: 0x00002D7E
		internal JNSAH k()
		{
			if (this.b == null)
			{
				return this.a;
			}
			return this.b;
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600004A RID: 74 RVA: 0x00004B95 File Offset: 0x00002D95
		// (set) Token: 0x0600004B RID: 75 RVA: 0x00004BB8 File Offset: 0x00002DB8
		[Description("The background color of the splitter bars.")]
		public Color BackColorSplitter
		{
			get
			{
				if (this.c.IsEmpty)
				{
					return this.o().a(PanelColors.Splitter);
				}
				return this.c;
			}
			set
			{
				if (this.c != value)
				{
					this.c = value;
					this.a(this.a);
					this.K();
				}
			}
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00004BE1 File Offset: 0x00002DE1
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBackColorSplitter()
		{
			return !this.c.IsEmpty;
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00004BF1 File Offset: 0x00002DF1
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetBackColorSplitter()
		{
			this.BackColorSplitter = Color.Empty;
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600004E RID: 78 RVA: 0x00004BFE File Offset: 0x00002DFE
		// (set) Token: 0x0600004F RID: 79 RVA: 0x00004C21 File Offset: 0x00002E21
		[Description("The gradient background color of the splitter bars.")]
		public Color BackColorGradientSplitter
		{
			get
			{
				if (this.d.IsEmpty)
				{
					return this.o().a(PanelColors.SplitterGradient);
				}
				return this.d;
			}
			set
			{
				if (this.d != value)
				{
					this.d = value;
					this.a(this.a);
					this.K();
				}
			}
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00004C4A File Offset: 0x00002E4A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBackColorGradientSplitter()
		{
			return !this.d.IsEmpty;
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00004C5A File Offset: 0x00002E5A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetBackColorGradientSplitter()
		{
			this.BackColorGradientSplitter = Color.Empty;
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00004C68 File Offset: 0x00002E68
		internal UIFormatStyle l()
		{
			JNSDH jnsdh = this.o();
			return new UIFormatStyle
			{
				BackColor = jnsdh.a(PanelColors.TabStrip),
				BackColorGradient = jnsdh.a(PanelColors.TabStripGradient)
			}.a(this.a);
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00004CAC File Offset: 0x00002EAC
		internal UIFormatStyle m()
		{
			JNSDH jnsdh = this.n();
			return new UIFormatStyle
			{
				BackColor = jnsdh.a(PanelColors.MdiTabStrip),
				BackColorGradient = jnsdh.a(PanelColors.MdiTabStripGradient)
			}.a(this.TabbedMdiSettings.TabStripFormatStyle);
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000054 RID: 84 RVA: 0x00004CF5 File Offset: 0x00002EF5
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Represents the settings used to draw the tab strip of Tab panel group.")]
		public UIFormatStyle TabStripFormatStyle
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000055 RID: 85 RVA: 0x00004CFD File Offset: 0x00002EFD
		// (set) Token: 0x06000056 RID: 86 RVA: 0x00004D20 File Offset: 0x00002F20
		[Description("The background color of the AutoHide strips.")]
		public Color BackColorAutoHideStrip
		{
			get
			{
				if (this.a.IsEmpty)
				{
					return this.o().a(PanelColors.AutoHideStrip);
				}
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.K();
				}
			}
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00004D3D File Offset: 0x00002F3D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBackColorAutoHideStrip()
		{
			return !this.a.Equals(Color.Empty);
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00004D5D File Offset: 0x00002F5D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetBackColorAutoHideStrip()
		{
			this.BackColorAutoHideStrip = Color.Empty;
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000059 RID: 89 RVA: 0x00004D6A File Offset: 0x00002F6A
		// (set) Token: 0x0600005A RID: 90 RVA: 0x00004D8D File Offset: 0x00002F8D
		[Description("Represents the gradient background color of the AutoHide strips.")]
		public Color BackColorGradientAutoHideStrip
		{
			get
			{
				if (this.b.IsEmpty)
				{
					return this.o().a(PanelColors.AutoHideStripGradient);
				}
				return this.b;
			}
			set
			{
				if (this.b != value)
				{
					this.b = value;
					this.K();
				}
			}
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00004DAA File Offset: 0x00002FAA
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBackColorGradientAutoHideStrip()
		{
			return !this.b.Equals(Color.Empty);
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00004DCA File Offset: 0x00002FCA
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetBackColorGradientAutoHideStrip()
		{
			this.BackColorGradientAutoHideStrip = Color.Empty;
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600005D RID: 93 RVA: 0x00004DD7 File Offset: 0x00002FD7
		// (set) Token: 0x0600005E RID: 94 RVA: 0x00004DFA File Offset: 0x00002FFA
		[Description("The background color of the resize bar in Outlook Navigator groups.")]
		public Color BackColorResizeBar
		{
			get
			{
				if (this.e.IsEmpty)
				{
					return this.o().a(PanelColors.OutlookResizeBar);
				}
				return this.e;
			}
			set
			{
				if (this.e != value)
				{
					this.e = value;
					this.a(this.a);
				}
			}
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00004E1D File Offset: 0x0000301D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBackColorResizeBar()
		{
			return !this.e.IsEmpty;
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00004E2D File Offset: 0x0000302D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetBackColorResizeBar()
		{
			this.BackColorResizeBar = Color.Empty;
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000061 RID: 97 RVA: 0x00004E3A File Offset: 0x0000303A
		// (set) Token: 0x06000062 RID: 98 RVA: 0x00004E5D File Offset: 0x0000305D
		[Description("Represents the gradient background color of the resize bar in Outlook Navigator groups.")]
		public Color BackColorGradientResizeBar
		{
			get
			{
				if (this.f.IsEmpty)
				{
					return this.o().a(PanelColors.OutlookResizeBarGradient);
				}
				return this.f;
			}
			set
			{
				if (this.f != value)
				{
					this.f = value;
					this.a(this.a);
				}
			}
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00004E80 File Offset: 0x00003080
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBackColorGradientResizeBar()
		{
			return !this.f.Equals(Color.Empty);
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00004EA0 File Offset: 0x000030A0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetBackColorGradientResizeBar()
		{
			this.BackColorGradientResizeBar = Color.Empty;
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00004EB0 File Offset: 0x000030B0
		internal UIFormatStyle a(ButtonState A_1)
		{
			UIFormatStyle uiformatStyle = this.a(false, false, false, false);
			bool a_ = A_1 == ButtonState.Pressed;
			bool a_2 = A_1 == ButtonState.Hot;
			bool a_3 = A_1 == ButtonState.Selected;
			return uiformatStyle.a(this.a(a_2, a_3, a_, false));
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00004EEC File Offset: 0x000030EC
		internal UIFormatStyle a(bool A_1, bool A_2, bool A_3, bool A_4)
		{
			JNSDH jnsdh = this.o();
			UIFormatStyle uiformatStyle = new UIFormatStyle();
			if (A_4)
			{
				uiformatStyle.ForeColor = jnsdh.a(PanelColors.DisabledText);
				uiformatStyle.BackColor = jnsdh.a(PanelColors.OutlookButton);
				uiformatStyle.BackColorGradient = jnsdh.a(PanelColors.OutlookButtonGradient);
				uiformatStyle = uiformatStyle.a(this.a.TabStateStyles.DisabledFormatStyle);
			}
			else if (A_3)
			{
				uiformatStyle.BackColor = jnsdh.a(PanelColors.PressedElement);
				uiformatStyle.BackColorGradient = jnsdh.a(PanelColors.PressedElementGradient);
				uiformatStyle.ForeColor = jnsdh.a(PanelColors.PressedElementText);
				uiformatStyle = uiformatStyle.a(this.a.TabStateStyles.PressedFormatStyle);
			}
			else if (A_2)
			{
				uiformatStyle.BackColor = jnsdh.a(PanelColors.SelectedElement);
				uiformatStyle.BackColorGradient = jnsdh.a(PanelColors.SelectedElementGradient);
				uiformatStyle.ForeColor = jnsdh.a(PanelColors.SelectedElementText);
				uiformatStyle = uiformatStyle.a(this.a.TabStateStyles.SelectedFormatStyle);
			}
			else if (A_1)
			{
				uiformatStyle.BackColor = jnsdh.a(PanelColors.HotElement);
				uiformatStyle.BackColorGradient = jnsdh.a(PanelColors.HotElementGradient);
				uiformatStyle.ForeColor = jnsdh.a(PanelColors.HotElementText);
				uiformatStyle = uiformatStyle.a(this.a.TabStateStyles.HotFormatStyle);
			}
			else
			{
				uiformatStyle.BackColor = jnsdh.a(PanelColors.OutlookButton);
				uiformatStyle.BackColorGradient = jnsdh.a(PanelColors.OutlookButtonGradient);
				uiformatStyle.ForeColor = jnsdh.a(PanelColors.OutlookButtonText);
				uiformatStyle = uiformatStyle.a(this.a.TabStateStyles.FormatStyle);
			}
			return uiformatStyle;
		}

		// Token: 0x06000067 RID: 103 RVA: 0x0000506C File Offset: 0x0000326C
		internal UIFormatStyle b(bool A_1, bool A_2, bool A_3, bool A_4)
		{
			JNSDH jnsdh = this.o();
			UIFormatStyle uiformatStyle = new UIFormatStyle();
			if (A_4)
			{
				uiformatStyle.BackColor = jnsdh.a(PanelColors.AutoHideTab);
				uiformatStyle.BackColorGradient = jnsdh.a(PanelColors.AutoHideTabGradient);
				uiformatStyle.ForeColor = jnsdh.a(PanelColors.DisabledText);
				uiformatStyle = uiformatStyle.a(this.a.TabStateStyles.DisabledFormatStyle);
			}
			else if (A_3)
			{
				uiformatStyle.BackColor = jnsdh.a(PanelColors.PressedElement);
				uiformatStyle.BackColorGradient = jnsdh.a(PanelColors.PressedElementGradient);
				uiformatStyle.ForeColor = jnsdh.a(PanelColors.PressedElementText);
				uiformatStyle = uiformatStyle.a(this.a.TabStateStyles.PressedFormatStyle);
			}
			else if (A_2)
			{
				uiformatStyle.BackColor = jnsdh.a(PanelColors.SelectedElement);
				uiformatStyle.BackColorGradient = jnsdh.a(PanelColors.SelectedElementGradient);
				uiformatStyle.ForeColor = jnsdh.a(PanelColors.SelectedElementText);
				uiformatStyle = uiformatStyle.a(this.a.TabStateStyles.SelectedFormatStyle);
			}
			else if (A_1)
			{
				uiformatStyle.BackColor = jnsdh.a(PanelColors.HotElement);
				uiformatStyle.BackColorGradient = jnsdh.a(PanelColors.HotElementGradient);
				uiformatStyle.ForeColor = jnsdh.a(PanelColors.HotElementText);
				uiformatStyle = uiformatStyle.a(this.a.TabStateStyles.HotFormatStyle);
			}
			else
			{
				uiformatStyle.BackColor = jnsdh.a(PanelColors.AutoHideTab);
				uiformatStyle.BackColorGradient = jnsdh.a(PanelColors.AutoHideTabGradient);
				uiformatStyle.ForeColor = jnsdh.a(PanelColors.AutoHideTabText);
				uiformatStyle = uiformatStyle.a(this.a.TabStateStyles.FormatStyle);
			}
			return uiformatStyle;
		}

		// Token: 0x06000068 RID: 104 RVA: 0x000051EC File Offset: 0x000033EC
		internal UIFormatStyle c(bool A_1, bool A_2, bool A_3, bool A_4)
		{
			UIFormatStyle uiformatStyle = new UIFormatStyle();
			JNSDH jnsdh = this.o();
			if (A_4)
			{
				uiformatStyle.ForeColor = jnsdh.a(PanelColors.DisabledText);
				uiformatStyle = uiformatStyle.a(this.a.TabStateStyles.DisabledFormatStyle);
			}
			else if (A_3)
			{
				uiformatStyle.BackColor = jnsdh.a(PanelColors.SelectedTab);
				uiformatStyle.ForeColor = jnsdh.a(PanelColors.SelectedTabText);
				uiformatStyle = uiformatStyle.a(this.a.TabStateStyles.PressedFormatStyle);
			}
			else if (A_2)
			{
				uiformatStyle.BackColor = jnsdh.a(PanelColors.SelectedTab);
				uiformatStyle.ForeColor = jnsdh.a(PanelColors.SelectedTabText);
				uiformatStyle = uiformatStyle.a(this.a.TabStateStyles.SelectedFormatStyle);
			}
			else if (A_1)
			{
				uiformatStyle = this.a.TabStateStyles.HotFormatStyle;
			}
			else
			{
				if (jnsdh.f())
				{
					uiformatStyle.ForeColor = jnsdh.a(PanelColors.DarkCaptionText);
				}
				else
				{
					uiformatStyle.ForeColor = jnsdh.a(PanelColors.TabText);
				}
				uiformatStyle = uiformatStyle.a(this.a.TabStateStyles.FormatStyle);
			}
			return uiformatStyle;
		}

		// Token: 0x06000069 RID: 105 RVA: 0x000052FC File Offset: 0x000034FC
		public void NewMdiTabGroup()
		{
			if (this.a != null && this.a.a() != null && this.a.a().MdiTabs.Length > 1)
			{
				this.a.a(this.a.a().ActiveMdiChild);
			}
		}

		// Token: 0x0600006A RID: 106 RVA: 0x0000534E File Offset: 0x0000354E
		public void NewMdiTabGroup(MdiGroupOrientation groupOrientation)
		{
			this.a.GroupOrientation = groupOrientation;
			this.NewMdiTabGroup();
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00005362 File Offset: 0x00003562
		public void NewMdiTabGroup(UIMdiChildTab tab)
		{
			if (this.a != null)
			{
				this.a.a(tab.Form);
			}
		}

		// Token: 0x0600006C RID: 108 RVA: 0x0000537D File Offset: 0x0000357D
		private JNSDH n()
		{
			return this.k().a();
		}

		// Token: 0x0600006D RID: 109 RVA: 0x0000538A File Offset: 0x0000358A
		private JNSDH o()
		{
			return this.a.a();
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00005398 File Offset: 0x00003598
		internal UIFormatStyle a(ButtonState A_1, bool A_2)
		{
			JNSDH jnsdh = this.n();
			UIFormatStyle uiformatStyle = new UIFormatStyle();
			PanelVisualStyle panelVisualStyle = this.TabbedMdiSettings.a();
			if (panelVisualStyle == PanelVisualStyle.Office2003 || panelVisualStyle == PanelVisualStyle.Office2007)
			{
				uiformatStyle = uiformatStyle.a(this.r());
				if (!uiformatStyle.BackColor.IsEmpty)
				{
					uiformatStyle.BackColor = JNSBD.a(uiformatStyle.BackColor, Color.White, 0.5f);
				}
				if (!uiformatStyle.BackColorGradient.IsEmpty)
				{
					uiformatStyle.BackColorGradient = JNSBD.a(uiformatStyle.BackColorGradient, Color.White, 0.5f);
				}
			}
			else if (panelVisualStyle == PanelVisualStyle.VS2005)
			{
				uiformatStyle = uiformatStyle.a(this.r());
			}
			else if (panelVisualStyle == PanelVisualStyle.Office2007)
			{
				uiformatStyle = uiformatStyle.a(this.r());
			}
			else
			{
				uiformatStyle.ForeColor = jnsdh.a(PanelColors.TabText);
			}
			if (A_1 == ButtonState.Disabled)
			{
				uiformatStyle.ForeColor = jnsdh.a(PanelColors.DisabledText);
			}
			else if (A_1 == ButtonState.Pressed)
			{
				if (A_2 || panelVisualStyle == PanelVisualStyle.Office2007)
				{
					uiformatStyle.BackColor = jnsdh.a(PanelColors.PressedElement);
					uiformatStyle.BackColorGradient = jnsdh.a(PanelColors.PressedElementGradient);
					uiformatStyle.ForeColor = jnsdh.a(PanelColors.PressedElementText);
				}
				else if (panelVisualStyle == PanelVisualStyle.Office2003 || panelVisualStyle == PanelVisualStyle.Office2007)
				{
					uiformatStyle.BackColor = jnsdh.a(PanelColors.HotElement);
					uiformatStyle.BackColorGradient = jnsdh.a(PanelColors.HotElementGradient);
					uiformatStyle.ForeColor = jnsdh.a(PanelColors.HotElementText);
				}
				else
				{
					uiformatStyle.BackColor = jnsdh.a(PanelColors.SelectedTab);
					uiformatStyle.BackColorGradient = Color.Empty;
					uiformatStyle.ForeColor = jnsdh.a(PanelColors.SelectedTabText);
					uiformatStyle.FontBold = TriState.True;
				}
			}
			else if (A_1 == ButtonState.Selected)
			{
				if (A_2)
				{
					uiformatStyle.BackColor = jnsdh.a(PanelColors.SelectedElement);
					uiformatStyle.BackColorGradient = jnsdh.a(PanelColors.SelectedElementGradient);
					uiformatStyle.ForeColor = jnsdh.a(PanelColors.SelectedElementText);
				}
				else if (panelVisualStyle == PanelVisualStyle.Office2003 || panelVisualStyle == PanelVisualStyle.Office2007)
				{
					uiformatStyle = uiformatStyle.a(this.a(PanelCaptionStyle.Standard, true));
				}
				else
				{
					uiformatStyle.BackColor = jnsdh.a(PanelColors.SelectedTab);
					uiformatStyle.BackColorGradient = Color.Empty;
					uiformatStyle.ForeColor = jnsdh.a(PanelColors.SelectedTabText);
					uiformatStyle.FontBold = TriState.True;
				}
			}
			else if (A_1 == ButtonState.Hot && (A_2 || panelVisualStyle == PanelVisualStyle.Office2003 || panelVisualStyle == PanelVisualStyle.Office2007))
			{
				uiformatStyle.BackColor = jnsdh.a(PanelColors.HotElement);
				uiformatStyle.BackColorGradient = jnsdh.a(PanelColors.HotElementGradient);
				uiformatStyle.ForeColor = jnsdh.a(PanelColors.HotElementText);
			}
			return uiformatStyle;
		}

		// Token: 0x0600006F RID: 111 RVA: 0x000055D8 File Offset: 0x000037D8
		internal UIFormatStyle b(ButtonState A_1)
		{
			JNSDH jnsdh = this.n();
			PanelVisualStyle panelVisualStyle = this.TabbedMdiSettings.a();
			if (A_1 == ButtonState.Disabled)
			{
				return this.a.TabStateStyles.DisabledFormatStyle;
			}
			if (A_1 == ButtonState.Pressed)
			{
				UIFormatStyle uiformatStyle = new UIFormatStyle();
				if (panelVisualStyle == PanelVisualStyle.Office2003)
				{
					uiformatStyle.BackColor = jnsdh.a(PanelColors.HotElement);
					uiformatStyle.BackColorGradient = jnsdh.a(PanelColors.HotElementGradient);
					uiformatStyle.ForeColor = jnsdh.a(PanelColors.HotElementText);
					uiformatStyle.Blend = 0f;
					uiformatStyle.BlendGradient = 0f;
				}
				return uiformatStyle.a(this.a.TabStateStyles.PressedFormatStyle);
			}
			if (A_1 == ButtonState.Selected)
			{
				return this.a.TabStateStyles.SelectedFormatStyle;
			}
			if (A_1 != ButtonState.Hot)
			{
				return this.a.TabStateStyles.FormatStyle;
			}
			if (panelVisualStyle == PanelVisualStyle.Office2003)
			{
				return new UIFormatStyle
				{
					BackColor = jnsdh.a(PanelColors.HotElement),
					BackColorGradient = jnsdh.a(PanelColors.HotElementGradient),
					ForeColor = jnsdh.a(PanelColors.HotElementText),
					Blend = 0f,
					BlendGradient = 0f
				}.a(this.a.TabStateStyles.HotFormatStyle);
			}
			return this.a.TabStateStyles.HotFormatStyle;
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00005710 File Offset: 0x00003910
		internal UIFormatStyle d(bool A_1, bool A_2, bool A_3, bool A_4)
		{
			JNSDH jnsdh = this.o();
			UIFormatStyle uiformatStyle = new UIFormatStyle();
			if (A_4)
			{
				uiformatStyle.ForeColor = jnsdh.a(PanelColors.DisabledText);
			}
			else if (A_3)
			{
				uiformatStyle.BackColor = jnsdh.a(PanelColors.PressedElement);
				uiformatStyle.BackColorGradient = jnsdh.a(PanelColors.PressedElementGradient);
				uiformatStyle.ForeColor = jnsdh.a(PanelColors.PressedElementText);
			}
			else if (A_2)
			{
				uiformatStyle.BackColor = jnsdh.a(PanelColors.SelectedElement);
				uiformatStyle.BackColorGradient = jnsdh.a(PanelColors.SelectedElementGradient);
				uiformatStyle.ForeColor = jnsdh.a(PanelColors.SelectedElementText);
			}
			else if (A_1)
			{
				uiformatStyle.BackColor = jnsdh.a(PanelColors.HotElement);
				uiformatStyle.BackColorGradient = jnsdh.a(PanelColors.HotElementGradient);
				uiformatStyle.ForeColor = jnsdh.a(PanelColors.HotElementText);
			}
			else
			{
				uiformatStyle.BackColor = jnsdh.a(PanelColors.OutlookButton);
				uiformatStyle.BackColorGradient = jnsdh.a(PanelColors.OutlookButtonGradient);
				uiformatStyle.ForeColor = jnsdh.a(PanelColors.OutlookButtonText);
			}
			return uiformatStyle;
		}

		// Token: 0x06000071 RID: 113 RVA: 0x000057FC File Offset: 0x000039FC
		internal UIFormatStyle p()
		{
			JNSDH jnsdh = this.o();
			return new UIFormatStyle
			{
				BackColor = jnsdh.a(PanelColors.ActiveCaption),
				BackColorGradient = jnsdh.a(PanelColors.ActiveCaptionGradient),
				ForeColor = jnsdh.a(PanelColors.ActiveCaptionText)
			}.a(this.a.ActiveCaptionFormatStyle);
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00005854 File Offset: 0x00003A54
		internal UIFormatStyle q()
		{
			JNSDH jnsdh = this.o();
			return new UIFormatStyle
			{
				ForeColor = jnsdh.a(PanelColors.DisabledText)
			};
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00005880 File Offset: 0x00003A80
		internal UIFormatStyle a(PanelCaptionStyle A_1, bool A_2)
		{
			JNSDH jnsdh;
			if (A_2)
			{
				jnsdh = this.n();
			}
			else
			{
				jnsdh = this.o();
			}
			UIFormatStyle uiformatStyle = new UIFormatStyle();
			switch (A_1)
			{
			case PanelCaptionStyle.Dark:
				uiformatStyle.BackColor = jnsdh.a(PanelColors.DarkCaption);
				uiformatStyle.BackColorGradient = jnsdh.a(PanelColors.DarkCaptionGradient);
				uiformatStyle.ForeColor = jnsdh.a(PanelColors.DarkCaptionText);
				uiformatStyle = uiformatStyle.a(this.a.DarkCaptionFormatStyle);
				break;
			case PanelCaptionStyle.Light:
				uiformatStyle.BackColor = jnsdh.a(PanelColors.LightCaption);
				uiformatStyle.BackColorGradient = jnsdh.a(PanelColors.LightCaptionGradient);
				uiformatStyle.ForeColor = jnsdh.a(PanelColors.LightCaptionText);
				uiformatStyle = uiformatStyle.a(this.a.LightCaptionFormatStyle);
				break;
			default:
				uiformatStyle.BackColor = jnsdh.a(PanelColors.Caption);
				uiformatStyle.BackColorGradient = jnsdh.a(PanelColors.CaptionGradient);
				uiformatStyle.ForeColor = jnsdh.a(PanelColors.CaptionText);
				uiformatStyle = uiformatStyle.a(this.a.CaptionFormatStyle);
				break;
			}
			return uiformatStyle;
		}

		// Token: 0x06000074 RID: 116 RVA: 0x0000596C File Offset: 0x00003B6C
		internal UIFormatStyle r()
		{
			JNSDH jnsdh = this.n();
			return new UIFormatStyle
			{
				BackColor = jnsdh.a(PanelColors.MdiTab),
				BackColorGradient = jnsdh.a(PanelColors.MdiTabGradient),
				ForeColor = jnsdh.a(PanelColors.MdiTabText)
			};
		}

		// Token: 0x06000075 RID: 117 RVA: 0x000059B4 File Offset: 0x00003BB4
		internal UIFormatStyle s()
		{
			return new UIFormatStyle
			{
				BackColor = JNSBD.a(ColorName.Control, this.v())
			}.a(this.a.InnerContainerFormatStyle);
		}

		// Token: 0x06000076 RID: 118 RVA: 0x000059EA File Offset: 0x00003BEA
		public Color GetDefaultColor(PanelColors panelColor)
		{
			return this.o().a(panelColor);
		}

		// Token: 0x06000077 RID: 119 RVA: 0x000059F8 File Offset: 0x00003BF8
		public static Color GetDefaultColor(PanelColors panelColor, PanelVisualStyle visualStyle, bool useThemes)
		{
			if (visualStyle == PanelVisualStyle.UseDefault)
			{
				visualStyle = PanelVisualStyle.Office2003;
			}
			JNSDH jnsdh = new JNSDH(visualStyle, useThemes, null, Office2007ColorScheme.Blue, Color.Empty);
			return jnsdh.a(panelColor);
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000078 RID: 120 RVA: 0x00005A24 File Offset: 0x00003C24
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public UIPanelBase[] DockedPanels
		{
			get
			{
				ArrayList arrayList = new ArrayList();
				for (int i = 0; i < this.a.Count; i++)
				{
					if (this.a[i].DockState == PanelDockState.Docked)
					{
						arrayList.Add(this.a[i]);
					}
				}
				UIPanelBase[] array = new UIPanelBase[arrayList.Count];
				arrayList.CopyTo(array);
				return array;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000079 RID: 121 RVA: 0x00005A88 File Offset: 0x00003C88
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public UIPanelBase[] FloatingPanels
		{
			get
			{
				ArrayList arrayList = new ArrayList();
				for (int i = 0; i < this.a.Count; i++)
				{
					if (this.a[i].DockState == PanelDockState.Floating)
					{
						arrayList.Add(this.a[i]);
					}
				}
				UIPanelBase[] array = new UIPanelBase[arrayList.Count];
				arrayList.CopyTo(array);
				return array;
			}
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00005AEC File Offset: 0x00003CEC
		private void a(Control A_1)
		{
			if (this.a != null)
			{
				Form form = JNSBD.a(this.a);
				if (form != null && form.ActiveControl != null && (form.ActiveControl == A_1 || A_1.Contains(form.ActiveControl)))
				{
					JNSBD.a(form);
				}
				this.a.Controls.Remove(A_1);
			}
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00005B48 File Offset: 0x00003D48
		internal static Image a(int A_0, DefaultPanelSettings A_1)
		{
			switch (A_0)
			{
			case 0:
				if (A_1.CloseButtonImage == null)
				{
					return JNSBD.a(JNSAC.s());
				}
				if (A_1.CloseButtonImage.Width != 16 || A_1.CloseButtonImage.Height != 16)
				{
					return new Bitmap(A_1.CloseButtonImage, new Size(16, 16));
				}
				return A_1.CloseButtonImage;
			case 1:
				if (A_1.PinButtonImage == null)
				{
					return JNSBD.a(JNSAC.w());
				}
				if (A_1.PinButtonImage.Width != 16 || A_1.PinButtonImage.Height != 16)
				{
					return new Bitmap(A_1.PinButtonImage, new Size(16, 16));
				}
				return A_1.PinButtonImage;
			case 2:
				if (A_1.UnpinButtonImage == null)
				{
					return JNSBD.a(JNSAC.x());
				}
				if (A_1.UnpinButtonImage.Width != 16 || A_1.UnpinButtonImage.Height != 16)
				{
					return new Bitmap(A_1.UnpinButtonImage, new Size(16, 16));
				}
				return A_1.UnpinButtonImage;
			case 3:
				if (A_1.PinButtonImage == null)
				{
					return JNSBD.a(JNSAC.u());
				}
				if (A_1.PinButtonImage.Width != 16 || A_1.PinButtonImage.Height != 16)
				{
					return new Bitmap(A_1.PinButtonImage, new Size(16, 16));
				}
				return A_1.PinButtonImage;
			case 4:
				if (A_1.UnpinButtonImage == null)
				{
					return JNSBD.a(JNSAC.v());
				}
				if (A_1.UnpinButtonImage.Width != 16 || A_1.UnpinButtonImage.Height != 16)
				{
					return new Bitmap(A_1.UnpinButtonImage, new Size(16, 16));
				}
				return A_1.UnpinButtonImage;
			case 5:
				return JNSBD.a(JNSAC.t());
			case 6:
				return JNSBD.a(JNSAC.a());
			default:
				return null;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600007C RID: 124 RVA: 0x00005D16 File Offset: 0x00003F16
		[Description("Dock padding settings for all edges of the container control.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public PanelPadding PanelPadding
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00005D20 File Offset: 0x00003F20
		internal bool t()
		{
			if (this.a != null && this.a is Form)
			{
				Form form = this.a as Form;
				if (form != null)
				{
					return !form.IsMdiContainer;
				}
			}
			return true;
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600007E RID: 126 RVA: 0x00005D5C File Offset: 0x00003F5C
		// (set) Token: 0x0600007F RID: 127 RVA: 0x00005D64 File Offset: 0x00003F64
		[Description("Represents the Control that will be the parent for panel controls managed by the component.")]
		[DefaultValue(null)]
		public Control ContainerControl
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value is UIPanelBase && ((UIPanelBase)value).PanelManager == this)
				{
					throw new InvalidOperationException();
				}
				if (value is UIPanelInnerContainer)
				{
					UIPanelInnerContainer uipanelInnerContainer = (UIPanelInnerContainer)value;
					if (uipanelInnerContainer.a() != null && uipanelInnerContainer.a().PanelManager == this)
					{
						throw new InvalidOperationException();
					}
				}
				if (this.a != value)
				{
					this.y();
					this.a = value;
					this.z();
					this.OnContainerControlChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000080 RID: 128 RVA: 0x00005DDF File Offset: 0x00003FDF
		// (set) Token: 0x06000081 RID: 129 RVA: 0x00005DE7 File Offset: 0x00003FE7
		[DefaultValue(true)]
		public bool AllowAutoHideAnimation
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

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000082 RID: 130 RVA: 0x00005DF0 File Offset: 0x00003FF0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public UIAutoHideStrip AutoHideLeftStrip
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000083 RID: 131 RVA: 0x00005DF8 File Offset: 0x00003FF8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public UIAutoHideStrip AutoHideTopStrip
		{
			get
			{
				return this.c;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000084 RID: 132 RVA: 0x00005E00 File Offset: 0x00004000
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public UIAutoHideStrip AutoHideRightStrip
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000085 RID: 133 RVA: 0x00005E08 File Offset: 0x00004008
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public UIAutoHideStrip AutoHideBottomStrip
		{
			get
			{
				return this.d;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000086 RID: 134 RVA: 0x00005E10 File Offset: 0x00004010
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public UIPanelCollection Panels
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000087 RID: 135 RVA: 0x00005E18 File Offset: 0x00004018
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Contains default settings for panels managed by the component.")]
		[Localizable(false)]
		public DefaultPanelSettings DefaultPanelSettings
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000088 RID: 136 RVA: 0x00005E20 File Offset: 0x00004020
		[Description("The settings that determines how TabbedMdi forms are managed.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Localizable(false)]
		public TabbedMdiSettings TabbedMdiSettings
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000089 RID: 137 RVA: 0x00005E28 File Offset: 0x00004028
		// (set) Token: 0x0600008A RID: 138 RVA: 0x00005E30 File Offset: 0x00004030
		[DefaultValue(true)]
		[Description("Determines whether panels can be dragged.")]
		public bool AllowPanelDrag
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
					this.a(this.a);
				}
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600008B RID: 139 RVA: 0x00005E4E File Offset: 0x0000404E
		// (set) Token: 0x0600008C RID: 140 RVA: 0x00005E56 File Offset: 0x00004056
		[DefaultValue(null)]
		[Editor(typeof(ObjectTypeEditor), typeof(UITypeEditor))]
		public object Tag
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

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600008D RID: 141 RVA: 0x00005E5F File Offset: 0x0000405F
		// (set) Token: 0x0600008E RID: 142 RVA: 0x00005E80 File Offset: 0x00004080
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
					this.i();
					this.a(this.a);
					this.K();
					this.A();
				}
			}
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00005ED9 File Offset: 0x000040D9
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetUseCompatibleTextRendering()
		{
			if (this.a != null)
			{
				this.a = null;
				this.i();
				this.a(this.a);
				this.K();
				this.A();
			}
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00005F12 File Offset: 0x00004112
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeUseCompatibleTextRendering()
		{
			return this.a != null;
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000091 RID: 145 RVA: 0x00005F1F File Offset: 0x0000411F
		// (set) Token: 0x06000092 RID: 146 RVA: 0x00005F3C File Offset: 0x0000413C
		[Description("Determines whether panels should be drawn using Theme colors and appearance.")]
		public bool UseThemes
		{
			get
			{
				if (this.v() != null)
				{
					return this.v().UseThemes;
				}
				return this.d;
			}
			set
			{
				if (this.d != value)
				{
					this.d = value;
					this.i();
					this.a(this.a);
					this.K();
					if (this.a != null)
					{
						this.a.d();
					}
					this.OnUseThemesChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00005F8F File Offset: 0x0000418F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeUseThemes()
		{
			return !this.d;
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00005F9A File Offset: 0x0000419A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetUseThemes()
		{
			this.UseThemes = true;
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00005FA3 File Offset: 0x000041A3
		internal bool u()
		{
			return this.VisualStyle == PanelVisualStyle.Office2003 || this.VisualStyle == PanelVisualStyle.VS2005 || this.VisualStyle == PanelVisualStyle.Office2007;
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000096 RID: 150 RVA: 0x00005FC4 File Offset: 0x000041C4
		// (set) Token: 0x06000097 RID: 151 RVA: 0x00006010 File Offset: 0x00004210
		[Description("Specifies the the appearance for controls managed by the component.")]
		public PanelVisualStyle VisualStyle
		{
			get
			{
				if (this.v() == null)
				{
					return this.a;
				}
				if (this.v().VisualStyle == Janus.Windows.Common.VisualStyle.Standard)
				{
					return PanelVisualStyle.Standard;
				}
				if (this.v().VisualStyle == Janus.Windows.Common.VisualStyle.VS2005)
				{
					return PanelVisualStyle.VS2005;
				}
				if (this.a.VisualStyle == Janus.Windows.Common.VisualStyle.Office2007)
				{
					return PanelVisualStyle.Office2007;
				}
				return PanelVisualStyle.Office2003;
			}
			set
			{
				if (!Enum.IsDefined(typeof(PanelVisualStyle), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value == PanelVisualStyle.UseDefault)
				{
					value = PanelVisualStyle.Standard;
				}
				if (this.a != value)
				{
					this.a = value;
					this.i();
					this.a(this.a);
					this.K();
					this.A();
					this.OnVisualStyleChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000098 RID: 152 RVA: 0x00006079 File Offset: 0x00004279
		// (set) Token: 0x06000099 RID: 153 RVA: 0x00006081 File Offset: 0x00004281
		[Description("Indicates the style used to drag/drop the panels")]
		[DefaultValue(DockingStyleMode.VS2005)]
		public DockingStyleMode DockingStyleMode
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

		// Token: 0x0600009A RID: 154 RVA: 0x0000608A File Offset: 0x0000428A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeVisualStyle()
		{
			return this.a != PanelVisualStyle.Office2003;
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00006098 File Offset: 0x00004298
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetVisualStyle()
		{
			this.VisualStyle = PanelVisualStyle.Office2003;
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600009C RID: 156 RVA: 0x000060A1 File Offset: 0x000042A1
		// (set) Token: 0x0600009D RID: 157 RVA: 0x000060AC File Offset: 0x000042AC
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
					this.w();
				}
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600009E RID: 158 RVA: 0x0000610D File Offset: 0x0000430D
		// (set) Token: 0x0600009F RID: 159 RVA: 0x0000612E File Offset: 0x0000432E
		[DefaultValue(Office2007ColorScheme.Default)]
		[Description("Specifies the color scheme used when VisualStyle of the control is Office2007.")]
		[Localizable(false)]
		public Office2007ColorScheme Office2007ColorScheme
		{
			get
			{
				if (this.a != null)
				{
					return JNSBD.a(this.a.Office2007ColorScheme);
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
					this.w();
				}
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000A0 RID: 160 RVA: 0x00006163 File Offset: 0x00004363
		// (set) Token: 0x060000A1 RID: 161 RVA: 0x0000617F File Offset: 0x0000437F
		[Description("Represents the base color used to paint the control when the Office2007ColorScheme property is set to Custom.")]
		public Color Office2007CustomColor
		{
			get
			{
				if (this.v() != null)
				{
					return this.v().Office2007CustomColor;
				}
				return this.g;
			}
			set
			{
				if (this.g != value)
				{
					this.g = value;
					this.w();
				}
			}
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x0000619C File Offset: 0x0000439C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeOffice2007CustomColor()
		{
			return !this.g.IsEmpty;
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x000061AC File Offset: 0x000043AC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetOffice2007CustomColor()
		{
			this.Office2007CustomColor = Color.Empty;
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000A4 RID: 164 RVA: 0x000061B9 File Offset: 0x000043B9
		// (set) Token: 0x060000A5 RID: 165 RVA: 0x000061C1 File Offset: 0x000043C1
		[Category("Appearance")]
		[Editor(typeof(ColorSchemeEditor), typeof(UITypeEditor))]
		[TypeConverter(typeof(ColorSchemeConverter))]
		[DefaultValue(null)]
		[Description("Indicates the name of the ColorScheme in the VisualStyleManager that defines the appearance of the control.")]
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
					this.w();
				}
			}
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x000061DE File Offset: 0x000043DE
		internal JanusColorScheme v()
		{
			return this.a;
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x000061E6 File Offset: 0x000043E6
		internal void a(JanusColorScheme A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x000061EF File Offset: 0x000043EF
		private void w()
		{
			this.a(this.x());
			this.i();
			this.a(this.a);
			this.K();
			this.A();
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x0000621B File Offset: 0x0000441B
		internal JanusColorScheme x()
		{
			if (this.a != null)
			{
				return this.a.ColorSchemes[this.b];
			}
			return null;
		}

		// Token: 0x060000AA RID: 170 RVA: 0x0000623D File Offset: 0x0000443D
		private void a(object A_1, ColorSchemeChangedEventArgs A_2)
		{
			if (A_2.ColorScheme == null || A_2.ColorScheme == this.x())
			{
				this.w();
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000AB RID: 171 RVA: 0x0000625B File Offset: 0x0000445B
		// (set) Token: 0x060000AC RID: 172 RVA: 0x00006263 File Offset: 0x00004463
		[DefaultValue(true)]
		[Description("Determines whether users can drop panels over other panels to create groups.")]
		public bool AllowPanelDrop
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

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000AD RID: 173 RVA: 0x00006275 File Offset: 0x00004475
		// (set) Token: 0x060000AE RID: 174 RVA: 0x0000627D File Offset: 0x0000447D
		[DefaultValue(true)]
		[Description("Determines whether panels can be resized.")]
		public bool AllowPanelResize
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

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000AF RID: 175 RVA: 0x00006286 File Offset: 0x00004486
		// (set) Token: 0x060000B0 RID: 176 RVA: 0x0000628E File Offset: 0x0000448E
		[DefaultValue(4)]
		[Description("Specifies the width in pixels of splitter bars.")]
		public int SplitterSize
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException(global::a.a("ᒐᒼᓙᓕᓒᓝᓝᓎᓛᒼᓒᓣᓎᒐᒉᓖᓞᓜᓝᒉᓋᓎᒉᓋᓒᓐᓐᓎᓛᒉᓝᓑᓊᓗᒉᓘᓛᒉᓎᓚᓞᓊᓕᒉᓝᓑᓊᓗᒉᒙ"));
				}
				if (this.a != value)
				{
					this.a = value;
					this.a(this.a);
				}
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000B1 RID: 177 RVA: 0x000062C0 File Offset: 0x000044C0
		// (set) Token: 0x060000B2 RID: 178 RVA: 0x000062C8 File Offset: 0x000044C8
		[Description("Determines which GroupStyle is used by default when a tab-like panel group is created.")]
		[Localizable(false)]
		[DefaultValue(TabGroupStyle.Tab)]
		public TabGroupStyle DefaultTabGroupStyle
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(TabGroupStyle), value))
				{
					throw new InvalidEnumArgumentException();
				}
				this.a = value;
			}
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x000062F0 File Offset: 0x000044F0
		private void y()
		{
			if (this.a != null)
			{
				this.a.VisibleChanged -= this.d;
				this.a.Layout -= this.a;
				this.a.Resize -= this.e;
				this.a.SystemColorsChanged -= this.c;
				this.a.Disposed -= this.b;
				this.a(this.a);
				this.a(this.c);
				this.a(this.b);
				this.a(this.d);
			}
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x000063AC File Offset: 0x000045AC
		private void z()
		{
			if (this.a != null)
			{
				this.a.a();
			}
			foreach (object obj in ((IEnumerable)this.a))
			{
				UIPanelBase uipanelBase = (UIPanelBase)obj;
				uipanelBase.L();
			}
			if (this.a != null)
			{
				UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
				uipermission.Assert();
				try
				{
					this.a.Parent = this.a;
					this.c.Parent = this.a;
					this.b.Parent = this.a;
					this.d.Parent = this.ContainerControl;
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
				this.K();
				this.a.VisibleChanged += this.d;
				this.a.Layout += this.a;
				this.a.Resize += this.e;
				this.a.SystemColorsChanged += this.c;
				this.a.Disposed += this.b;
				this.b(true);
				this.L();
			}
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00006510 File Offset: 0x00004710
		private void b(object A_1, EventArgs A_2)
		{
			this.ContainerControl = null;
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00006519 File Offset: 0x00004719
		private void c(object A_1, EventArgs A_2)
		{
			if (this.a != null)
			{
				this.i();
			}
			this.OnSystemColorsChanged(A_2);
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00006530 File Offset: 0x00004730
		internal void A()
		{
			if (this.a != null)
			{
				if (this.a.a() != null)
				{
					JNSBI.a(this.a.a().Handle, 134, IntPtr.Zero, IntPtr.Zero);
				}
				this.a.d();
			}
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00006584 File Offset: 0x00004784
		internal void a(string A_1)
		{
			if (A_1 == global::a.a("ᒶᓒᓗᓒᓖᓞᓖᒼᓒᓣᓎ") || A_1 == global::a.a("ᒶᓊᓡᓒᓖᓞᓖᒼᓒᓣᓎ"))
			{
				foreach (object obj in ((IEnumerable)this.a))
				{
					UIPanelBase uipanelBase = (UIPanelBase)obj;
					uipanelBase.S();
				}
			}
			foreach (object obj2 in ((IEnumerable)this.a))
			{
				UIPanelBase uipanelBase2 = (UIPanelBase)obj2;
				uipanelBase2.Invalidate(true);
			}
			this.a(this.a);
			this.K();
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00006664 File Offset: 0x00004864
		internal Rectangle B()
		{
			return this.a;
		}

		// Token: 0x060000BA RID: 186 RVA: 0x0000666C File Offset: 0x0000486C
		internal Rectangle C()
		{
			return this.b;
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00006674 File Offset: 0x00004874
		internal void a(UIPanelBase A_1, int A_2, int A_3)
		{
			if (this.a(A_1))
			{
				if (Control.MouseButtons == MouseButtons.None)
				{
					return;
				}
				foreach (object obj in this.a.Controls)
				{
					Control control = (Control)obj;
					if (control is JNSCM)
					{
						((JNSCM)control).d();
						break;
					}
				}
				if (A_2 == -1 && A_3 == -1)
				{
					A_2 = A_1.DisplayRectangle.X + A_1.DisplayRectangle.Width / 2;
					A_3 = A_1.DisplayRectangle.Y + 4;
				}
				Point offset = new Point(A_2, A_3);
				if (this.DockingStyleMode == DockingStyleMode.Standard)
				{
					this.a = new JNSAT(this, A_1, offset);
				}
				else
				{
					this.a = new JNSBO(this, A_1, offset);
				}
				this.a.StartDrag();
			}
		}

		// Token: 0x060000BC RID: 188 RVA: 0x0000676C File Offset: 0x0000496C
		internal JNSAT D()
		{
			return this.a;
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00006774 File Offset: 0x00004974
		private bool a(UIPanelBase A_1)
		{
			if (A_1.AutoHide)
			{
				return false;
			}
			PanelActionCancelEventArgs panelActionCancelEventArgs = new PanelActionCancelEventArgs(A_1, false);
			this.OnPanelStartDrag(panelActionCancelEventArgs);
			return !panelActionCancelEventArgs.Cancel;
		}

		// Token: 0x060000BE RID: 190 RVA: 0x000067A4 File Offset: 0x000049A4
		internal void a(UIPanelBase A_1, bool A_2)
		{
			if (!A_2)
			{
				this.a.d(A_1);
				this.c.d(A_1);
				this.b.d(A_1);
				this.d.d(A_1);
				return;
			}
			switch (A_1.DockStyle)
			{
			case PanelDockStyle.Left:
				this.c.d(A_1);
				this.b.d(A_1);
				this.d.d(A_1);
				this.a.e(A_1);
				return;
			case PanelDockStyle.Top:
				this.a.d(A_1);
				this.b.d(A_1);
				this.d.d(A_1);
				this.c.e(A_1);
				return;
			case PanelDockStyle.Bottom:
				this.a.d(A_1);
				this.c.d(A_1);
				this.b.d(A_1);
				this.d.e(A_1);
				return;
			case PanelDockStyle.Right:
				this.a.d(A_1);
				this.c.d(A_1);
				this.d.d(A_1);
				this.b.e(A_1);
				return;
			default:
				return;
			}
		}

		// Token: 0x060000BF RID: 191 RVA: 0x000068CC File Offset: 0x00004ACC
		internal PanelDropInfo a(UIPanelBase A_1, Point A_2)
		{
			PanelDropInfo panelDropInfo = this.c(A_1, A_2);
			PanelDragDropEventArgs panelDragDropEventArgs = this.a(A_1, panelDropInfo);
			Size size = panelDropInfo.a.Size;
			this.OnDraggingPanel(panelDragDropEventArgs);
			panelDropInfo.b = panelDragDropEventArgs.CanDrop;
			panelDropInfo = this.c(A_1, A_2);
			panelDropInfo.b = panelDragDropEventArgs.CanDrop;
			if (panelDropInfo.b)
			{
				if (size != panelDragDropEventArgs.Size && !panelDropInfo.a)
				{
					if (panelDropInfo.a == PanelDockState.Floating)
					{
						panelDropInfo.a = new Rectangle(panelDropInfo.a.Location, panelDragDropEventArgs.Size);
					}
					else
					{
						switch (panelDropInfo.a)
						{
						case PanelDockStyle.Left:
							panelDropInfo.a = new Rectangle(panelDropInfo.a.Location, new Size(panelDragDropEventArgs.Size.Width, size.Height));
							break;
						case PanelDockStyle.Top:
							panelDropInfo.a = new Rectangle(panelDropInfo.a.Location, new Size(size.Width, panelDragDropEventArgs.Size.Height));
							break;
						case PanelDockStyle.Bottom:
						{
							int num = panelDropInfo.a.Top + (size.Height - panelDragDropEventArgs.Size.Height);
							panelDropInfo.a = new Rectangle(panelDropInfo.a.Location.X, num, size.Width, panelDragDropEventArgs.Size.Height);
							break;
						}
						case PanelDockStyle.Right:
						{
							int num2 = panelDropInfo.a.Left + (size.Width - panelDragDropEventArgs.Size.Width);
							panelDropInfo.a = new Rectangle(num2, panelDropInfo.a.Location.Y, panelDragDropEventArgs.Size.Width, size.Height);
							break;
						}
						default:
							panelDropInfo.a = new Rectangle(panelDropInfo.a.Location, panelDragDropEventArgs.Size);
							break;
						}
					}
				}
				Cursor.Current = Cursors.Default;
				if (panelDragDropEventArgs.DropAction == PanelDropAction.CreateGroup)
				{
					panelDropInfo.a = panelDragDropEventArgs.GroupStyle;
					switch (panelDragDropEventArgs.GroupStyle)
					{
					case PanelGroupStyle.Tab:
					case PanelGroupStyle.OfficeTaskPane:
					case PanelGroupStyle.OutlookNavigator:
						panelDragDropEventArgs.ParentPanel.a(panelDropInfo);
						break;
					}
				}
			}
			else
			{
				Cursor.Current = Cursors.No;
			}
			return panelDropInfo;
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00006B2C File Offset: 0x00004D2C
		private PanelDragDropEventArgs a(UIPanelBase A_1, PanelDropInfo A_2)
		{
			PanelGroupStyle panelGroupStyle = A_2.a;
			if (!A_2.a && A_2.a is UIPanelGroup)
			{
				PanelGroupStyle groupStyle = ((UIPanelGroup)A_2.a).GroupStyle;
			}
			PanelDropAction dropAction;
			if (A_2.a)
			{
				dropAction = PanelDropAction.CreateGroup;
			}
			else if (A_2.a is UIPanelGroup)
			{
				dropAction = PanelDropAction.InsertInGroup;
			}
			else if (A_2.a == PanelDockState.Floating)
			{
				dropAction = PanelDropAction.FloatingReposition;
			}
			else
			{
				dropAction = PanelDropAction.DockedReposition;
			}
			return new PanelDragDropEventArgs(A_1, A_2.a, A_2.a, A_2.a, A_2.a, dropAction, A_2.a.Size);
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00006BBE File Offset: 0x00004DBE
		internal UIPanelBase E()
		{
			if (this.a != null && this.a is JNSBO)
			{
				return ((JNSBO)this.a).a();
			}
			return null;
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00006BE7 File Offset: 0x00004DE7
		internal void b(UIPanelBase A_1)
		{
			if (this.a != null && this.a is JNSBO)
			{
				((JNSBO)this.a).a(A_1);
			}
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00006C10 File Offset: 0x00004E10
		internal PanelDropInfo b(UIPanelBase A_1, Point A_2)
		{
			if ((Control.ModifierKeys & Keys.Control) != Keys.None)
			{
				return this.d(A_1, A_2);
			}
			UIPanelBase[] floatingPanels = this.FloatingPanels;
			foreach (UIPanelBase uipanelBase in floatingPanels)
			{
				if (uipanelBase != A_1 && !uipanelBase.Closed)
				{
					Rectangle clientRectangle = uipanelBase.ClientRectangle;
					clientRectangle.Location = uipanelBase.PointToScreen(clientRectangle.Location);
					if (clientRectangle.Contains(A_2))
					{
						PanelDropInfo dropInfo = ((JNSV)uipanelBase).GetDropInfo(A_1, A_2);
						if (dropInfo != null)
						{
							return dropInfo;
						}
					}
				}
			}
			UIPanelBase[] dockedPanels = this.DockedPanels;
			foreach (UIPanelBase uipanelBase2 in dockedPanels)
			{
				if (uipanelBase2 != A_1 && !uipanelBase2.Closed)
				{
					Rectangle clientRectangle2 = uipanelBase2.ClientRectangle;
					clientRectangle2.Location = uipanelBase2.PointToScreen(clientRectangle2.Location);
					if (clientRectangle2.Contains(A_2))
					{
						PanelDropInfo dropInfo2 = ((JNSV)uipanelBase2).GetDropInfo(A_1, A_2);
						if (dropInfo2 != null)
						{
							return dropInfo2;
						}
					}
				}
			}
			if (this.a == DockingStyleMode.VS2005)
			{
				this.b(null);
				return this.d(A_1, A_2);
			}
			return this.d(A_1, A_2);
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00006D30 File Offset: 0x00004F30
		internal PanelDropInfo c(UIPanelBase A_1, Point A_2)
		{
			if ((Control.ModifierKeys & Keys.Control) != Keys.None)
			{
				return this.d(A_1, A_2);
			}
			bool flag = false;
			UIPanelBase[] floatingPanels = this.FloatingPanels;
			foreach (UIPanelBase uipanelBase in floatingPanels)
			{
				if (uipanelBase != A_1 && !uipanelBase.Closed)
				{
					Rectangle clientRectangle = uipanelBase.ClientRectangle;
					clientRectangle.Location = uipanelBase.PointToScreen(clientRectangle.Location);
					if (clientRectangle.Contains(A_2))
					{
						PanelDropInfo dropInfo = ((JNSV)uipanelBase).GetDropInfo(A_1, A_2);
						if (dropInfo != null)
						{
							return dropInfo;
						}
						flag = true;
					}
				}
			}
			if (flag)
			{
				return this.d(A_1, A_2);
			}
			Rectangle a_ = this.b;
			a_.Location = this.a.PointToScreen(a_.Location);
			PanelDockStyle panelDockStyle = this.a(a_, A_2, 12);
			if (panelDockStyle != PanelDockStyle.Fill)
			{
				return this.b(A_1, panelDockStyle);
			}
			UIPanelBase[] dockedPanels = this.DockedPanels;
			foreach (UIPanelBase uipanelBase2 in dockedPanels)
			{
				if (uipanelBase2 != A_1 && !uipanelBase2.Closed)
				{
					Rectangle clientRectangle2 = uipanelBase2.ClientRectangle;
					clientRectangle2.Location = uipanelBase2.PointToScreen(clientRectangle2.Location);
					if (clientRectangle2.Contains(A_2))
					{
						PanelDropInfo dropInfo2 = ((JNSV)uipanelBase2).GetDropInfo(A_1, A_2);
						if (dropInfo2 != null)
						{
							return dropInfo2;
						}
					}
				}
			}
			if (this.a == DockingStyleMode.VS2005)
			{
				this.b(null);
				return this.d(A_1, A_2);
			}
			Rectangle a_2 = this.a;
			a_2.Location = this.a.PointToScreen(a_2.Location);
			a_2.Inflate(12, 12);
			panelDockStyle = this.a(a_2, A_2, 12);
			if (panelDockStyle != PanelDockStyle.Fill)
			{
				return this.a(A_1, panelDockStyle);
			}
			return this.d(A_1, A_2);
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00006EE8 File Offset: 0x000050E8
		internal void F()
		{
			this.a = null;
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00006EF1 File Offset: 0x000050F1
		internal void G()
		{
			this.d.f();
			this.a.f();
			this.c.f();
			this.b.f();
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x00006F20 File Offset: 0x00005120
		internal void b(UIPanelBase A_1, PanelDropInfo A_2)
		{
			UIPanelBase a_ = null;
			if (A_2.b)
			{
				PanelDragDropEventArgs panelDragDropEventArgs = this.a(A_1, A_2);
				this.OnPanelDrop(panelDragDropEventArgs);
				if (panelDragDropEventArgs.CanDrop)
				{
					A_2.a = panelDragDropEventArgs.GroupStyle;
					A_2.a = new Rectangle(A_2.a.Location, panelDragDropEventArgs.Size);
					this.c(A_1, A_2);
					A_1.Activate();
				}
			}
			this.a = null;
			if (this.a != null)
			{
				this.a.a(A_1, a_);
			}
			Cursor.Current = Cursors.Default;
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x00006FAC File Offset: 0x000051AC
		private void a(UIPanelBase A_1, PanelDockState A_2)
		{
			JNSDL jnsdl;
			if (A_2 == PanelDockState.Docked)
			{
				jnsdl = A_1.a;
			}
			else
			{
				jnsdl = A_1.b;
			}
			jnsdl.b(((JNSI)this).GetPanelInfo(A_2));
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00006FDC File Offset: 0x000051DC
		internal void c(UIPanelBase A_1, PanelDropInfo A_2)
		{
			this.J();
			if (A_2.a)
			{
				A_2.a.a(A_2.a, A_1, A_2.a);
			}
			else if (A_2.a == null)
			{
				this.a(A_1, A_2.a);
				A_1.a(null, A_2.a, A_2.a);
				if (A_2.a == PanelDockState.Floating)
				{
					A_1.FloatingLocation = A_2.a.Location;
				}
				else
				{
					int num = A_2.a;
					if (num == -1)
					{
						num = this.a.Count - 1;
					}
					this.a.SetPanelIndex(A_1, num);
				}
				A_1.Size = A_2.a.Size;
			}
			else
			{
				UIPanelGroup uipanelGroup = (UIPanelGroup)A_2.a;
				uipanelGroup.Panels.Insert(A_2.a, A_1);
			}
			this.RemoveRedundantGroups();
			this.a(true);
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000CA RID: 202 RVA: 0x000070C0 File Offset: 0x000052C0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public UIPanelBase ActivePanel
		{
			get
			{
				ArrayList arrayList = this.O();
				foreach (object obj in arrayList)
				{
					UIPanelBase uipanelBase = (UIPanelBase)obj;
					if (uipanelBase.IsActive)
					{
						return uipanelBase;
					}
				}
				return null;
			}
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00007128 File Offset: 0x00005328
		internal PanelDropInfo d(UIPanelBase A_1, Point A_2)
		{
			Rectangle rectangle = new Rectangle(0, 0, -1, -1);
			rectangle.Size = A_1.FloatingSize;
			if (rectangle.Size == new Size(-1, -1))
			{
				rectangle.Size = new Size(200, 200);
			}
			int num = this.a.a().X * rectangle.Width / A_1.Width;
			A_2.Offset(-num, -this.a.a().Y);
			rectangle.Location = A_2;
			return new PanelDropInfo
			{
				a = false,
				a = PanelDockState.Floating,
				a = rectangle,
				a = -1,
				a = null
			};
		}

		// Token: 0x060000CC RID: 204 RVA: 0x000071EB File Offset: 0x000053EB
		internal int c(UIPanelBase A_1)
		{
			if (A_1.y() && this.a != null)
			{
				return this.a.Controls.IndexOf(A_1);
			}
			return -1;
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00007210 File Offset: 0x00005410
		internal Size a(UIPanelBase A_1, PanelDockStyle A_2, Size A_3)
		{
			switch (A_2)
			{
			case PanelDockStyle.Left:
			case PanelDockStyle.Right:
				if (A_1.y())
				{
					if (!A_1.I() && (A_1.DockStyle == PanelDockStyle.Left || A_1.DockStyle == PanelDockStyle.Right))
					{
						A_3.Width = A_1.Width;
					}
					else
					{
						A_3.Width = this.b.Width / 2;
						if (A_1.a != null && (A_1.a.a() == PanelDockStyle.Left || A_1.a.a() == PanelDockStyle.Right) && A_1.a.a().Width > 0)
						{
							A_3.Width = A_1.a.a().Width;
						}
					}
				}
				else
				{
					A_3.Width = this.b.Width / 2;
				}
				break;
			case PanelDockStyle.Top:
			case PanelDockStyle.Bottom:
				if (A_1.y())
				{
					if (!A_1.I() && (A_1.DockStyle == PanelDockStyle.Top || A_1.DockStyle == PanelDockStyle.Bottom))
					{
						A_3.Height = A_1.Height;
					}
					else
					{
						A_3.Height = this.b.Height / 2;
						if (A_1.a != null && (A_1.a.a() == PanelDockStyle.Top || A_1.a.a() == PanelDockStyle.Bottom) && A_1.a.a().Height > 0)
						{
							A_3.Height = A_1.a.a().Height;
						}
					}
				}
				else
				{
					A_3.Height = this.b.Height / 2;
				}
				break;
			}
			return A_3;
		}

		// Token: 0x060000CE RID: 206 RVA: 0x000073B4 File Offset: 0x000055B4
		internal PanelDropInfo a(UIPanelBase A_1, PanelDockStyle A_2)
		{
			Rectangle rectangle = this.a;
			rectangle.Size = this.a(A_1, A_2, rectangle.Size);
			if (A_2 == PanelDockStyle.Right)
			{
				rectangle.X = this.a.Right - rectangle.Width;
			}
			else if (A_2 == PanelDockStyle.Bottom)
			{
				rectangle.Y = this.a.Bottom - rectangle.Height;
			}
			rectangle.Location = this.a.PointToScreen(rectangle.Location);
			return new PanelDropInfo
			{
				a = false,
				a = A_2,
				a = rectangle,
				a = 0,
				a = null
			};
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00007460 File Offset: 0x00005660
		internal PanelDropInfo b(UIPanelBase A_1, PanelDockStyle A_2)
		{
			if (this.E() != null)
			{
				PanelDropInfo panelDropInfo = this.E().b(A_2);
				if (this.E().ParentGroup != null)
				{
					UIPanelGroup parentGroup = this.E().ParentGroup;
					if (parentGroup.Panels.Contains(panelDropInfo.a))
					{
						parentGroup.a.ProcessChildDropInfo(panelDropInfo);
					}
				}
				return panelDropInfo;
			}
			Rectangle rectangle = this.b;
			rectangle.Size = this.a(A_1, A_2, rectangle.Size);
			if (A_2 == PanelDockStyle.Right)
			{
				rectangle.X = this.b.Right - rectangle.Width;
			}
			else if (A_2 == PanelDockStyle.Bottom)
			{
				rectangle.Y = this.b.Bottom - rectangle.Height;
			}
			rectangle.Location = this.a.PointToScreen(rectangle.Location);
			return new PanelDropInfo
			{
				a = false,
				a = A_2,
				a = rectangle,
				a = -1,
				a = null
			};
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x0000755C File Offset: 0x0000575C
		private PanelDockStyle a(Rectangle A_1, Point A_2, int A_3)
		{
			if (A_1.Contains(A_2))
			{
				if (A_2.X < A_1.X + A_3)
				{
					return PanelDockStyle.Left;
				}
				if (A_2.Y < A_1.Y + A_3)
				{
					return PanelDockStyle.Top;
				}
				if (A_2.X > A_1.Right - A_3)
				{
					return PanelDockStyle.Right;
				}
				if (A_2.Y > A_1.Bottom - A_3)
				{
					return PanelDockStyle.Bottom;
				}
			}
			return PanelDockStyle.Fill;
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x000075C4 File Offset: 0x000057C4
		internal void H()
		{
			if (this.a != null)
			{
				Form form = JNSBD.a(this.a);
				if (form != null)
				{
					form.Refresh();
					if (form.MdiParent != null)
					{
						form.MdiParent.Refresh();
					}
				}
			}
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00007604 File Offset: 0x00005804
		internal void I()
		{
			foreach (UIPanelBase uipanelBase in this.FloatingPanels)
			{
				if (uipanelBase.FloatingWindow != null)
				{
					uipanelBase.FloatingWindow.Refresh();
				}
			}
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x00007640 File Offset: 0x00005840
		private void a(UIPanelCollection A_1)
		{
			ArrayList arrayList = new ArrayList();
			foreach (object obj in ((IEnumerable)A_1))
			{
				UIPanelBase value = (UIPanelBase)obj;
				arrayList.Add(value);
			}
			foreach (object obj2 in arrayList)
			{
				UIPanelBase uipanelBase = (UIPanelBase)obj2;
				uipanelBase.X();
				uipanelBase.Invalidate();
				if (uipanelBase.FloatingWindow != null)
				{
					uipanelBase.a.Invalidate();
				}
				if (uipanelBase is UIPanelGroup)
				{
					this.a(((UIPanelGroup)uipanelBase).Panels);
				}
				else if (uipanelBase is UIPanel)
				{
					UIPanel uipanel = (UIPanel)uipanelBase;
					if (uipanel.InnerContainer != null)
					{
						uipanel.InnerContainer.Invalidate();
					}
				}
				if (uipanelBase.ContainerCaptionControl != null)
				{
					uipanelBase.ContainerCaptionControl.Invalidate();
				}
			}
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x00007758 File Offset: 0x00005958
		internal void J()
		{
			if (this.b == 0 && this.a != null)
			{
				this.a.SuspendLayout();
			}
			this.b++;
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00007783 File Offset: 0x00005983
		internal void a(bool A_1)
		{
			this.b--;
			if (this.b == 0 && this.a != null)
			{
				this.a.ResumeLayout(A_1);
			}
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x000077B0 File Offset: 0x000059B0
		private void b(bool A_1)
		{
			if (this.i)
			{
				return;
			}
			this.i = true;
			for (int i = this.a.Count - 1; i >= 0; i--)
			{
				UIPanelBase uipanelBase = this.a[i];
				if (uipanelBase.DockState != PanelDockState.Floating && uipanelBase.DockStyle == PanelDockStyle.Fill)
				{
					this.a.SetPanelIndex(uipanelBase, this.a.Count - 1);
				}
			}
			this.i = false;
			if (this.a != null)
			{
				if (A_1)
				{
					this.J();
				}
				UIPanelBase[] dockedPanels = this.DockedPanels;
				Control[] array = new Control[this.a.Controls.Count];
				int num = array.Length - 1;
				for (int j = this.a.Controls.Count - 1; j >= 0; j--)
				{
					Control control = this.a.Controls[j];
					if (control.Dock != DockStyle.Fill && control.Dock != DockStyle.None && !(control is UIPanelBase) && !(control is UIAutoHideStrip))
					{
						array[num] = control;
						num--;
					}
				}
				if (this.a.Contains(this.a))
				{
					array[num] = this.a;
					num--;
				}
				if (this.a.Contains(this.c))
				{
					array[num] = this.c;
					num--;
				}
				if (this.a.Contains(this.b))
				{
					array[num] = this.b;
					num--;
				}
				if (this.a.Contains(this.d))
				{
					array[num] = this.d;
					num--;
				}
				foreach (UIPanelBase uipanelBase2 in dockedPanels)
				{
					if (this.a.Controls.Contains(uipanelBase2))
					{
						array[num] = uipanelBase2;
						num--;
					}
				}
				for (int l = this.a.Controls.Count - 1; l >= 0; l--)
				{
					Control control = this.a.Controls[l];
					if (!(control is UIAutoHideStrip) && !(control is UIPanelBase) && (control.Dock == DockStyle.Fill || control.Dock == DockStyle.None))
					{
						array[num] = control;
						num--;
					}
				}
				try
				{
					for (int m = num + 1; m < array.Length; m++)
					{
						this.a.Controls.SetChildIndex(array[m], m);
					}
				}
				catch
				{
				}
				if (A_1)
				{
					this.a(true);
				}
			}
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00007A38 File Offset: 0x00005C38
		internal Point a(Control A_1, Point A_2)
		{
			if (this.a != null)
			{
				Point point = A_1.PointToScreen(A_2);
				return this.a.PointToClient(point);
			}
			return A_2;
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00007A63 File Offset: 0x00005C63
		internal void K()
		{
			this.d.i();
			this.a.i();
			this.b.i();
			this.c.i();
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00007A94 File Offset: 0x00005C94
		internal Rectangle a(AutoHideStripDock A_1, UIPanelBase A_2)
		{
			Rectangle result = this.a;
			switch (A_1)
			{
			case AutoHideStripDock.Left:
				result.Width = A_2.Width + 1;
				break;
			case AutoHideStripDock.Top:
				result.Height = A_2.Height + 1;
				break;
			case AutoHideStripDock.Bottom:
				result.Y = result.Bottom - (A_2.Height + 1);
				result.Height = A_2.Height + 1;
				break;
			case AutoHideStripDock.Right:
				result.X = result.Right - (A_2.Width + 1);
				result.Width = A_2.Width + 1;
				break;
			}
			return result;
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00007B34 File Offset: 0x00005D34
		private void L()
		{
			if (this.a == null || this.a.ClientRectangle.IsEmpty)
			{
				this.a = Rectangle.Empty;
				this.b = Rectangle.Empty;
				return;
			}
			this.a = this.a.DisplayRectangle;
			this.b = this.a;
			for (int i = this.a.Controls.Count - 1; i >= 0; i--)
			{
				Control control = this.a.Controls[i];
				if (control.Visible)
				{
					bool flag = !(control is UIPanelBase);
					switch (control.Dock)
					{
					case DockStyle.Top:
						this.b.Y = this.b.Y + control.Height;
						this.b.Height = this.b.Height - control.Height;
						if (flag)
						{
							this.a.Y = this.a.Y + control.Height;
							this.a.Height = this.a.Height - control.Height;
						}
						break;
					case DockStyle.Bottom:
						this.b.Height = this.b.Height - control.Height;
						if (flag)
						{
							this.a.Height = this.a.Height - control.Height;
						}
						break;
					case DockStyle.Left:
						this.b.X = this.b.X + control.Width;
						this.b.Width = this.b.Width - control.Width;
						if (flag)
						{
							this.a.X = this.a.X + control.Width;
							this.a.Width = this.a.Width - control.Width;
						}
						break;
					case DockStyle.Right:
						this.b.Width = this.b.Width - control.Width;
						if (flag)
						{
							this.a.Width = this.a.Width - control.Width;
						}
						break;
					}
				}
			}
			int width = this.b.Width;
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00007D54 File Offset: 0x00005F54
		private void d(object A_1, EventArgs A_2)
		{
			if (this.a != null)
			{
				if (this.a.Visible)
				{
					this.U();
					UIPanelBase[] floatingPanels = this.FloatingPanels;
					foreach (UIPanelBase uipanelBase in floatingPanels)
					{
						if (!uipanelBase.Closed && uipanelBase.a != null)
						{
							uipanelBase.a.Visible = true;
						}
					}
					return;
				}
				UIPanelBase[] floatingPanels2 = this.FloatingPanels;
				foreach (UIPanelBase uipanelBase2 in floatingPanels2)
				{
					if (uipanelBase2.a != null)
					{
						uipanelBase2.a.Visible = false;
					}
				}
			}
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00007DF8 File Offset: 0x00005FF8
		private void a(object A_1, LayoutEventArgs A_2)
		{
			if (this.f)
			{
				return;
			}
			try
			{
				this.b(true);
				this.L();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00007E30 File Offset: 0x00006030
		private void e(object A_1, EventArgs A_2)
		{
			this.L();
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00007E38 File Offset: 0x00006038
		internal void d(UIPanelBase A_1)
		{
			if (A_1.IsActive)
			{
				this.OnPanelActivated(new PanelActionEventArgs(A_1));
			}
			else
			{
				this.OnPanelDeactivate(new PanelActionEventArgs(A_1));
			}
			this.K();
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00007E64 File Offset: 0x00006064
		internal void a(UIMdiChildTab A_1)
		{
			MdiTabInitializeEventArgs mdiTabInitializeEventArgs = new MdiTabInitializeEventArgs(A_1);
			try
			{
				this.OnMdiTabInitialize(mdiTabInitializeEventArgs);
			}
			catch
			{
			}
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00007E94 File Offset: 0x00006094
		internal bool b(UIMdiChildTab A_1)
		{
			MdiTabClosingEventArgs mdiTabClosingEventArgs = new MdiTabClosingEventArgs(A_1);
			this.OnMdiTabClosing(mdiTabClosingEventArgs);
			return !mdiTabClosingEventArgs.Cancel;
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00007EB8 File Offset: 0x000060B8
		internal void c(UIMdiChildTab A_1)
		{
			MdiTabClosedEventArgs mdiTabClosedEventArgs = new MdiTabClosedEventArgs(A_1);
			this.OnMdiTabClosed(mdiTabClosedEventArgs);
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00007ED4 File Offset: 0x000060D4
		internal void a(UIMdiChildTab A_1, MouseEventArgs A_2)
		{
			MdiTabMouseEventArgs mdiTabMouseEventArgs = new MdiTabMouseEventArgs(A_2.Button, A_2.Clicks, A_2.X, A_2.Y, A_2.Delta, A_1);
			this.OnMdiTabMouseDown(mdiTabMouseEventArgs);
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00007F10 File Offset: 0x00006110
		internal void b(UIMdiChildTab A_1, MouseEventArgs A_2)
		{
			MdiTabMouseEventArgs mdiTabMouseEventArgs = new MdiTabMouseEventArgs(A_2.Button, A_2.Clicks, A_2.X, A_2.Y, A_2.Delta, A_1);
			this.OnMdiTabMouseUp(mdiTabMouseEventArgs);
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00007F4C File Offset: 0x0000614C
		internal void d(UIMdiChildTab A_1)
		{
			MdiTabEventArgs mdiTabEventArgs = new MdiTabEventArgs(A_1);
			this.OnMdiTabClick(mdiTabEventArgs);
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00007F68 File Offset: 0x00006168
		internal void e(UIMdiChildTab A_1)
		{
			MdiTabEventArgs mdiTabEventArgs = new MdiTabEventArgs(A_1);
			this.OnMdiTabDoubleClick(mdiTabEventArgs);
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00007F84 File Offset: 0x00006184
		internal void a(UIPanelGroup A_1)
		{
			PanelActionEventArgs panelActionEventArgs = new PanelActionEventArgs(A_1);
			this.OnPanelGroupCreated(panelActionEventArgs);
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x060000E7 RID: 231 RVA: 0x00007F9F File Offset: 0x0000619F
		// (remove) Token: 0x060000E8 RID: 232 RVA: 0x00007FB2 File Offset: 0x000061B2
		public event MdiTabGroupEventHandler MdiTabGroupDestroyed
		{
			add
			{
				base.Events.AddHandler(UIPanelManager.x, value);
			}
			remove
			{
				base.Events.RemoveHandler(UIPanelManager.x, value);
			}
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00007FC8 File Offset: 0x000061C8
		protected virtual void OnMdiTabGroupDestroyed(MdiTabGroupEventArgs e)
		{
			MdiTabGroupEventHandler mdiTabGroupEventHandler = base.Events[UIPanelManager.x] as MdiTabGroupEventHandler;
			if (mdiTabGroupEventHandler != null)
			{
				mdiTabGroupEventHandler(this, e);
			}
		}

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x060000EA RID: 234 RVA: 0x00007FF6 File Offset: 0x000061F6
		// (remove) Token: 0x060000EB RID: 235 RVA: 0x00008009 File Offset: 0x00006209
		public event MdiTabGroupCreatedEventHandler MdiTabGroupCreated
		{
			add
			{
				base.Events.AddHandler(UIPanelManager.w, value);
			}
			remove
			{
				base.Events.RemoveHandler(UIPanelManager.w, value);
			}
		}

		// Token: 0x060000EC RID: 236 RVA: 0x0000801C File Offset: 0x0000621C
		protected virtual void OnMdiTabGroupCreated(MdiTabGroupCreatedEventArgs e)
		{
			MdiTabGroupCreatedEventHandler mdiTabGroupCreatedEventHandler = base.Events[UIPanelManager.w] as MdiTabGroupCreatedEventHandler;
			if (mdiTabGroupCreatedEventHandler != null)
			{
				mdiTabGroupCreatedEventHandler(this, e);
			}
		}

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x060000ED RID: 237 RVA: 0x0000804A File Offset: 0x0000624A
		// (remove) Token: 0x060000EE RID: 238 RVA: 0x0000805D File Offset: 0x0000625D
		public event MdiTabEventHandler MdiTabCreated
		{
			add
			{
				base.Events.AddHandler(UIPanelManager.v, value);
			}
			remove
			{
				base.Events.AddHandler(UIPanelManager.v, value);
			}
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00008070 File Offset: 0x00006270
		protected virtual void OnMdiTabCreated(MdiTabEventArgs e)
		{
			MdiTabEventHandler mdiTabEventHandler = base.Events[UIPanelManager.v] as MdiTabEventHandler;
			if (mdiTabEventHandler != null)
			{
				mdiTabEventHandler(this, e);
			}
		}

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x060000F0 RID: 240 RVA: 0x0000809E File Offset: 0x0000629E
		// (remove) Token: 0x060000F1 RID: 241 RVA: 0x000080B1 File Offset: 0x000062B1
		[Description("Occurs when an Mdi tab is restored from a layout file.")]
		public event RestoreMdiChildFormEventHandler RestoreMdiChildForm
		{
			add
			{
				base.Events.AddHandler(UIPanelManager.u, value);
			}
			remove
			{
				base.Events.RemoveHandler(UIPanelManager.u, value);
			}
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x000080C4 File Offset: 0x000062C4
		protected virtual void OnRestoreMdiChildForm(RestoreMdiChildFormEventArgs e)
		{
			RestoreMdiChildFormEventHandler restoreMdiChildFormEventHandler = base.Events[UIPanelManager.u] as RestoreMdiChildFormEventHandler;
			if (restoreMdiChildFormEventHandler != null)
			{
				restoreMdiChildFormEventHandler(this, e);
			}
		}

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x060000F3 RID: 243 RVA: 0x000080F2 File Offset: 0x000062F2
		// (remove) Token: 0x060000F4 RID: 244 RVA: 0x00008105 File Offset: 0x00006305
		[Description("Occurs when a tab representing an Mdi child form in a tab group is being initialized. ")]
		public event MdiTabInitializeEventHandler MdiTabInitialize
		{
			add
			{
				base.Events.AddHandler(UIPanelManager.t, value);
			}
			remove
			{
				base.Events.RemoveHandler(UIPanelManager.t, value);
			}
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00008118 File Offset: 0x00006318
		protected virtual void OnMdiTabInitialize(MdiTabInitializeEventArgs e)
		{
			MdiTabInitializeEventHandler mdiTabInitializeEventHandler = base.Events[UIPanelManager.t] as MdiTabInitializeEventHandler;
			if (mdiTabInitializeEventHandler != null)
			{
				mdiTabInitializeEventHandler(this, e);
			}
		}

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x060000F6 RID: 246 RVA: 0x00008146 File Offset: 0x00006346
		// (remove) Token: 0x060000F7 RID: 247 RVA: 0x0000815A File Offset: 0x0000635A
		[Description("Occurs when the mouse pointer is over a tab representing an Mdi child form and a mouse button is pressed.")]
		public event MdiTabMouseEventHandler MdiTabMouseDown
		{
			add
			{
				base.Events.AddHandler(this.y, value);
			}
			remove
			{
				base.Events.RemoveHandler(this.y, value);
			}
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00008170 File Offset: 0x00006370
		protected virtual void OnMdiTabMouseDown(MdiTabMouseEventArgs e)
		{
			MdiTabMouseEventHandler mdiTabMouseEventHandler = base.Events[this.y] as MdiTabMouseEventHandler;
			if (mdiTabMouseEventHandler != null)
			{
				mdiTabMouseEventHandler(this, e);
			}
		}

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x060000F9 RID: 249 RVA: 0x0000819F File Offset: 0x0000639F
		// (remove) Token: 0x060000FA RID: 250 RVA: 0x000081B3 File Offset: 0x000063B3
		[Description("Occurs when an mdi tab is about to be closed by the user.")]
		public event MdiTabClosingEventHandler MdiTabClosing
		{
			add
			{
				base.Events.AddHandler(this.z, value);
			}
			remove
			{
				base.Events.RemoveHandler(this.z, value);
			}
		}

		// Token: 0x060000FB RID: 251 RVA: 0x000081C8 File Offset: 0x000063C8
		protected virtual void OnMdiTabClosing(MdiTabClosingEventArgs e)
		{
			MdiTabClosingEventHandler mdiTabClosingEventHandler = base.Events[this.z] as MdiTabClosingEventHandler;
			if (mdiTabClosingEventHandler != null)
			{
				mdiTabClosingEventHandler(this, e);
			}
		}

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x060000FC RID: 252 RVA: 0x000081F7 File Offset: 0x000063F7
		// (remove) Token: 0x060000FD RID: 253 RVA: 0x0000820B File Offset: 0x0000640B
		[Description("Occurs when an mdi tab was closed by the user.")]
		public event MdiTabClosedEventHandler MdiTabClosed
		{
			add
			{
				base.Events.AddHandler(this.A, value);
			}
			remove
			{
				base.Events.RemoveHandler(this.A, value);
			}
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00008220 File Offset: 0x00006420
		protected virtual void OnMdiTabClosed(MdiTabClosedEventArgs e)
		{
			MdiTabClosedEventHandler mdiTabClosedEventHandler = base.Events[this.A] as MdiTabClosedEventHandler;
			if (mdiTabClosedEventHandler != null)
			{
				mdiTabClosedEventHandler(this, e);
			}
		}

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x060000FF RID: 255 RVA: 0x0000824F File Offset: 0x0000644F
		// (remove) Token: 0x06000100 RID: 256 RVA: 0x00008263 File Offset: 0x00006463
		[Description("Occurs when the mouse pointer is over a tab representing an Mdi child form and a mouse button is released.")]
		public event MdiTabMouseEventHandler MdiTabMouseUp
		{
			add
			{
				base.Events.AddHandler(this.B, value);
			}
			remove
			{
				base.Events.RemoveHandler(this.B, value);
			}
		}

		// Token: 0x06000101 RID: 257 RVA: 0x00008278 File Offset: 0x00006478
		protected virtual void OnMdiTabMouseUp(MdiTabMouseEventArgs e)
		{
			MdiTabMouseEventHandler mdiTabMouseEventHandler = base.Events[this.B] as MdiTabMouseEventHandler;
			if (mdiTabMouseEventHandler != null)
			{
				mdiTabMouseEventHandler(this, e);
			}
		}

		// Token: 0x1400000A RID: 10
		// (add) Token: 0x06000102 RID: 258 RVA: 0x000082A7 File Offset: 0x000064A7
		// (remove) Token: 0x06000103 RID: 259 RVA: 0x000082BB File Offset: 0x000064BB
		[Description("Occurs when a tab representing an Mdi child form is clicked.")]
		public event MdiTabEventHandler MdiTabClick
		{
			add
			{
				base.Events.AddHandler(this.C, value);
			}
			remove
			{
				base.Events.RemoveHandler(this.C, value);
			}
		}

		// Token: 0x06000104 RID: 260 RVA: 0x000082D0 File Offset: 0x000064D0
		protected virtual void OnMdiTabClick(MdiTabEventArgs e)
		{
			MdiTabEventHandler mdiTabEventHandler = base.Events[this.C] as MdiTabEventHandler;
			if (mdiTabEventHandler != null)
			{
				mdiTabEventHandler(this, e);
			}
		}

		// Token: 0x1400000B RID: 11
		// (add) Token: 0x06000105 RID: 261 RVA: 0x000082FF File Offset: 0x000064FF
		// (remove) Token: 0x06000106 RID: 262 RVA: 0x00008313 File Offset: 0x00006513
		[Description("Occurs when a tab representing an Mdi child form is double-clicked.")]
		public event MdiTabEventHandler MdiTabDoubleClick
		{
			add
			{
				base.Events.AddHandler(this.D, value);
			}
			remove
			{
				base.Events.RemoveHandler(this.D, value);
			}
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00008328 File Offset: 0x00006528
		protected virtual void OnMdiTabDoubleClick(MdiTabEventArgs e)
		{
			MdiTabEventHandler mdiTabEventHandler = base.Events[this.D] as MdiTabEventHandler;
			if (mdiTabEventHandler != null)
			{
				mdiTabEventHandler(this, e);
			}
		}

		// Token: 0x1400000C RID: 12
		// (add) Token: 0x06000108 RID: 264 RVA: 0x00008357 File Offset: 0x00006557
		// (remove) Token: 0x06000109 RID: 265 RVA: 0x0000836B File Offset: 0x0000656B
		public event PanelActionEventHandler PanelGroupCreated
		{
			add
			{
				base.Events.AddHandler(this.E, value);
			}
			remove
			{
				base.Events.AddHandler(this.E, value);
			}
		}

		// Token: 0x0600010A RID: 266 RVA: 0x00008380 File Offset: 0x00006580
		protected virtual void OnPanelGroupCreated(PanelActionEventArgs e)
		{
			PanelActionEventHandler panelActionEventHandler = base.Events[this.E] as PanelActionEventHandler;
			if (panelActionEventHandler != null)
			{
				panelActionEventHandler(this, e);
			}
		}

		// Token: 0x1400000D RID: 13
		// (add) Token: 0x0600010B RID: 267 RVA: 0x000083AF File Offset: 0x000065AF
		// (remove) Token: 0x0600010C RID: 268 RVA: 0x000083C2 File Offset: 0x000065C2
		[Description("Occurs after a layout is loaded.")]
		public event EventHandler LayoutLoad
		{
			add
			{
				base.Events.AddHandler(UIPanelManager.q, value);
			}
			remove
			{
				base.Events.AddHandler(UIPanelManager.q, value);
			}
		}

		// Token: 0x0600010D RID: 269 RVA: 0x000083D8 File Offset: 0x000065D8
		protected virtual void OnLayoutLoad(EventArgs e)
		{
			EventHandler eventHandler = base.Events[UIPanelManager.q] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x1400000E RID: 14
		// (add) Token: 0x0600010E RID: 270 RVA: 0x00008406 File Offset: 0x00006606
		// (remove) Token: 0x0600010F RID: 271 RVA: 0x00008419 File Offset: 0x00006619
		[Description("Occurs after the CurrentLayout property has changed.")]
		public event EventHandler CurrentLayoutChanged
		{
			add
			{
				base.Events.AddHandler(UIPanelManager.s, value);
			}
			remove
			{
				base.Events.AddHandler(UIPanelManager.s, value);
			}
		}

		// Token: 0x06000110 RID: 272 RVA: 0x0000842C File Offset: 0x0000662C
		protected virtual void OnCurrentLayoutChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[UIPanelManager.s] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x1400000F RID: 15
		// (add) Token: 0x06000111 RID: 273 RVA: 0x0000845A File Offset: 0x0000665A
		// (remove) Token: 0x06000112 RID: 274 RVA: 0x0000846D File Offset: 0x0000666D
		[Description("Event fired when the ContainerControl property changes.")]
		public event EventHandler ContainerControlChanged
		{
			add
			{
				base.Events.AddHandler(UIPanelManager.F, value);
			}
			remove
			{
				base.Events.RemoveHandler(UIPanelManager.F, value);
			}
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00008480 File Offset: 0x00006680
		protected virtual void OnContainerControlChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[UIPanelManager.F] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x14000010 RID: 16
		// (add) Token: 0x06000114 RID: 276 RVA: 0x000084AE File Offset: 0x000066AE
		// (remove) Token: 0x06000115 RID: 277 RVA: 0x000084C1 File Offset: 0x000066C1
		[Description("Event fired when the system colors change.")]
		public event EventHandler SystemColorsChanged
		{
			add
			{
				base.Events.AddHandler(UIPanelManager.G, value);
			}
			remove
			{
				base.Events.RemoveHandler(UIPanelManager.G, value);
			}
		}

		// Token: 0x06000116 RID: 278 RVA: 0x000084D4 File Offset: 0x000066D4
		protected virtual void OnSystemColorsChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[UIPanelManager.G] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x14000011 RID: 17
		// (add) Token: 0x06000117 RID: 279 RVA: 0x00008502 File Offset: 0x00006702
		// (remove) Token: 0x06000118 RID: 280 RVA: 0x00008515 File Offset: 0x00006715
		[Description("Event fired when the VisualStyle property changes.")]
		public event EventHandler VisualStyleChanged
		{
			add
			{
				base.Events.AddHandler(UIPanelManager.H, value);
			}
			remove
			{
				base.Events.RemoveHandler(UIPanelManager.H, value);
			}
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00008528 File Offset: 0x00006728
		protected virtual void OnVisualStyleChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[UIPanelManager.H] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x14000012 RID: 18
		// (add) Token: 0x0600011A RID: 282 RVA: 0x00008556 File Offset: 0x00006756
		// (remove) Token: 0x0600011B RID: 283 RVA: 0x00008569 File Offset: 0x00006769
		[Description("Event fired when the UseThemes property changes.")]
		public event EventHandler UseThemesChanged
		{
			add
			{
				base.Events.AddHandler(UIPanelManager.I, value);
			}
			remove
			{
				base.Events.RemoveHandler(UIPanelManager.I, value);
			}
		}

		// Token: 0x0600011C RID: 284 RVA: 0x0000857C File Offset: 0x0000677C
		protected virtual void OnUseThemesChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[UIPanelManager.I] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x14000013 RID: 19
		// (add) Token: 0x0600011D RID: 285 RVA: 0x000085AA File Offset: 0x000067AA
		// (remove) Token: 0x0600011E RID: 286 RVA: 0x000085BD File Offset: 0x000067BD
		[Description("Occurs before the CurrentLayout property changes")]
		public event CancelEventHandler CurrentLayoutChanging
		{
			add
			{
				base.Events.AddHandler(UIPanelManager.r, value);
			}
			remove
			{
				base.Events.AddHandler(UIPanelManager.r, value);
			}
		}

		// Token: 0x0600011F RID: 287 RVA: 0x000085D0 File Offset: 0x000067D0
		protected virtual void OnCurrentLayoutChanging(CancelEventArgs e)
		{
			CancelEventHandler cancelEventHandler = base.Events[UIPanelManager.r] as CancelEventHandler;
			if (cancelEventHandler != null)
			{
				cancelEventHandler(this, e);
			}
		}

		// Token: 0x14000014 RID: 20
		// (add) Token: 0x06000120 RID: 288 RVA: 0x000085FE File Offset: 0x000067FE
		// (remove) Token: 0x06000121 RID: 289 RVA: 0x00008611 File Offset: 0x00006811
		[Description("Occurs when the SelectedPanel property is about to change in a tab-like panel group.")]
		public event GroupSelectedPanelChangingEventHandler GroupSelectedPanelChanging
		{
			add
			{
				base.Events.AddHandler(UIPanelManager.o, value);
			}
			remove
			{
				base.Events.RemoveHandler(UIPanelManager.o, value);
			}
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00008624 File Offset: 0x00006824
		protected virtual void OnGroupSelectedPanelChanging(GroupSelectedPanelChangingEventArgs e)
		{
			GroupSelectedPanelChangingEventHandler groupSelectedPanelChangingEventHandler = base.Events[UIPanelManager.o] as GroupSelectedPanelChangingEventHandler;
			if (groupSelectedPanelChangingEventHandler != null)
			{
				groupSelectedPanelChangingEventHandler(this, e);
			}
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00008652 File Offset: 0x00006852
		internal void a(GroupSelectedPanelChangingEventArgs A_1)
		{
			if (this.a != null)
			{
				this.OnGroupSelectedPanelChanging(A_1);
			}
		}

		// Token: 0x14000015 RID: 21
		// (add) Token: 0x06000124 RID: 292 RVA: 0x00008663 File Offset: 0x00006863
		// (remove) Token: 0x06000125 RID: 293 RVA: 0x00008676 File Offset: 0x00006876
		[Description("Occurs when the SelectedPanel property changes in a tab-like panel group.")]
		public event GroupSelectedPanelChangedEventHandler GroupSelectedPanelChanged
		{
			add
			{
				base.Events.AddHandler(UIPanelManager.p, value);
			}
			remove
			{
				base.Events.RemoveHandler(UIPanelManager.p, value);
			}
		}

		// Token: 0x06000126 RID: 294 RVA: 0x0000868C File Offset: 0x0000688C
		protected virtual void OnGroupSelectedPanelChanged(GroupSelectedPanelChangedEventArgs e)
		{
			GroupSelectedPanelChangedEventHandler groupSelectedPanelChangedEventHandler = base.Events[UIPanelManager.p] as GroupSelectedPanelChangedEventHandler;
			if (groupSelectedPanelChangedEventHandler != null)
			{
				groupSelectedPanelChangedEventHandler(this, e);
			}
		}

		// Token: 0x06000127 RID: 295 RVA: 0x000086BA File Offset: 0x000068BA
		internal void a(GroupSelectedPanelChangedEventArgs A_1)
		{
			if (this.a != null)
			{
				this.K();
				this.OnGroupSelectedPanelChanged(A_1);
			}
		}

		// Token: 0x14000016 RID: 22
		// (add) Token: 0x06000128 RID: 296 RVA: 0x000086D1 File Offset: 0x000068D1
		// (remove) Token: 0x06000129 RID: 297 RVA: 0x000086E4 File Offset: 0x000068E4
		[Description("Occurs when a panel drag operation ends.")]
		public event PanelDragDropEventHandler PanelDrop
		{
			add
			{
				base.Events.AddHandler(UIPanelManager.i, value);
			}
			remove
			{
				base.Events.RemoveHandler(UIPanelManager.i, value);
			}
		}

		// Token: 0x0600012A RID: 298 RVA: 0x000086F8 File Offset: 0x000068F8
		protected virtual void OnPanelDrop(PanelDragDropEventArgs e)
		{
			PanelDragDropEventHandler panelDragDropEventHandler = base.Events[UIPanelManager.i] as PanelDragDropEventHandler;
			if (panelDragDropEventHandler != null)
			{
				panelDragDropEventHandler(this, e);
			}
		}

		// Token: 0x14000017 RID: 23
		// (add) Token: 0x0600012B RID: 299 RVA: 0x00008726 File Offset: 0x00006926
		// (remove) Token: 0x0600012C RID: 300 RVA: 0x00008739 File Offset: 0x00006939
		[Description("Occurs when the user is dragging a panel.")]
		public event PanelDragDropEventHandler DraggingPanel
		{
			add
			{
				base.Events.AddHandler(UIPanelManager.h, value);
			}
			remove
			{
				base.Events.RemoveHandler(UIPanelManager.h, value);
			}
		}

		// Token: 0x0600012D RID: 301 RVA: 0x0000874C File Offset: 0x0000694C
		protected virtual void OnDraggingPanel(PanelDragDropEventArgs e)
		{
			PanelDragDropEventHandler panelDragDropEventHandler = base.Events[UIPanelManager.h] as PanelDragDropEventHandler;
			if (panelDragDropEventHandler != null)
			{
				panelDragDropEventHandler(this, e);
			}
		}

		// Token: 0x14000018 RID: 24
		// (add) Token: 0x0600012E RID: 302 RVA: 0x0000877A File Offset: 0x0000697A
		// (remove) Token: 0x0600012F RID: 303 RVA: 0x0000878D File Offset: 0x0000698D
		[Description("Occurs when the user is about to drag a panel or a panel group.")]
		public event PanelActionCancelEventHandler PanelStartDrag
		{
			add
			{
				base.Events.AddHandler(UIPanelManager.e, value);
			}
			remove
			{
				base.Events.RemoveHandler(UIPanelManager.e, value);
			}
		}

		// Token: 0x06000130 RID: 304 RVA: 0x000087A0 File Offset: 0x000069A0
		protected virtual void OnPanelStartDrag(PanelActionCancelEventArgs e)
		{
			PanelActionCancelEventHandler panelActionCancelEventHandler = base.Events[UIPanelManager.e] as PanelActionCancelEventHandler;
			if (panelActionCancelEventHandler != null)
			{
				panelActionCancelEventHandler(this, e);
			}
		}

		// Token: 0x14000019 RID: 25
		// (add) Token: 0x06000131 RID: 305 RVA: 0x000087CE File Offset: 0x000069CE
		// (remove) Token: 0x06000132 RID: 306 RVA: 0x000087E1 File Offset: 0x000069E1
		[Description("Occurs when the Closed property is about to change in a panel or a panel group.")]
		public event PanelActionCancelEventHandler PanelClosedChanging
		{
			add
			{
				base.Events.AddHandler(UIPanelManager.f, value);
			}
			remove
			{
				base.Events.RemoveHandler(UIPanelManager.f, value);
			}
		}

		// Token: 0x06000133 RID: 307 RVA: 0x000087F4 File Offset: 0x000069F4
		protected virtual void OnPanelClosedChanging(PanelActionCancelEventArgs e)
		{
			PanelActionCancelEventHandler panelActionCancelEventHandler = base.Events[UIPanelManager.f] as PanelActionCancelEventHandler;
			if (panelActionCancelEventHandler != null)
			{
				panelActionCancelEventHandler(this, e);
			}
		}

		// Token: 0x1400001A RID: 26
		// (add) Token: 0x06000134 RID: 308 RVA: 0x00008822 File Offset: 0x00006A22
		// (remove) Token: 0x06000135 RID: 309 RVA: 0x00008835 File Offset: 0x00006A35
		[Description("Occurs when the DockStyle property in a panel or a panel group changes.")]
		public event PanelActionEventHandler PanelDockStyleChanged
		{
			add
			{
				base.Events.AddHandler(UIPanelManager.d, value);
			}
			remove
			{
				base.Events.RemoveHandler(UIPanelManager.d, value);
			}
		}

		// Token: 0x06000136 RID: 310 RVA: 0x00008848 File Offset: 0x00006A48
		protected virtual void OnPanelDockStyleChanged(PanelActionEventArgs e)
		{
			PanelActionEventHandler panelActionEventHandler = base.Events[UIPanelManager.d] as PanelActionEventHandler;
			if (panelActionEventHandler != null)
			{
				panelActionEventHandler(this, e);
			}
		}

		// Token: 0x1400001B RID: 27
		// (add) Token: 0x06000137 RID: 311 RVA: 0x00008876 File Offset: 0x00006A76
		// (remove) Token: 0x06000138 RID: 312 RVA: 0x00008889 File Offset: 0x00006A89
		[Description("Occurs when the DockState property in a panel or a panel group changes.")]
		public event PanelActionEventHandler PanelDockStateChanged
		{
			add
			{
				base.Events.AddHandler(UIPanelManager.c, value);
			}
			remove
			{
				base.Events.RemoveHandler(UIPanelManager.c, value);
			}
		}

		// Token: 0x06000139 RID: 313 RVA: 0x0000889C File Offset: 0x00006A9C
		protected virtual void OnPanelDockStateChanged(PanelActionEventArgs e)
		{
			PanelActionEventHandler panelActionEventHandler = base.Events[UIPanelManager.c] as PanelActionEventHandler;
			if (panelActionEventHandler != null)
			{
				panelActionEventHandler(this, e);
			}
		}

		// Token: 0x1400001C RID: 28
		// (add) Token: 0x0600013A RID: 314 RVA: 0x000088CA File Offset: 0x00006ACA
		// (remove) Token: 0x0600013B RID: 315 RVA: 0x000088DD File Offset: 0x00006ADD
		[Description("Occurs when the Closed property in a panel or a panel group changes.")]
		public event PanelActionEventHandler PanelClosedChanged
		{
			add
			{
				base.Events.AddHandler(UIPanelManager.g, value);
			}
			remove
			{
				base.Events.RemoveHandler(UIPanelManager.g, value);
			}
		}

		// Token: 0x0600013C RID: 316 RVA: 0x000088F0 File Offset: 0x00006AF0
		protected virtual void OnPanelClosedChanged(PanelActionEventArgs e)
		{
			PanelActionEventHandler panelActionEventHandler = base.Events[UIPanelManager.g] as PanelActionEventHandler;
			if (panelActionEventHandler != null)
			{
				panelActionEventHandler(this, e);
			}
		}

		// Token: 0x1400001D RID: 29
		// (add) Token: 0x0600013D RID: 317 RVA: 0x0000891E File Offset: 0x00006B1E
		// (remove) Token: 0x0600013E RID: 318 RVA: 0x00008931 File Offset: 0x00006B31
		[Description("Occurs when a new panel becomes active.")]
		public event PanelActionEventHandler PanelActivated
		{
			add
			{
				base.Events.AddHandler(UIPanelManager.j, value);
			}
			remove
			{
				base.Events.RemoveHandler(UIPanelManager.j, value);
			}
		}

		// Token: 0x0600013F RID: 319 RVA: 0x00008944 File Offset: 0x00006B44
		protected virtual void OnPanelActivated(PanelActionEventArgs e)
		{
			PanelActionEventHandler panelActionEventHandler = base.Events[UIPanelManager.j] as PanelActionEventHandler;
			if (panelActionEventHandler != null)
			{
				panelActionEventHandler(this, e);
			}
		}

		// Token: 0x1400001E RID: 30
		// (add) Token: 0x06000140 RID: 320 RVA: 0x00008972 File Offset: 0x00006B72
		// (remove) Token: 0x06000141 RID: 321 RVA: 0x00008985 File Offset: 0x00006B85
		[Description("Occurs when the user has closed a panel or a panel group.")]
		public event PanelActionEventHandler PanelDeactivate
		{
			add
			{
				base.Events.AddHandler(UIPanelManager.k, value);
			}
			remove
			{
				base.Events.RemoveHandler(UIPanelManager.k, value);
			}
		}

		// Token: 0x06000142 RID: 322 RVA: 0x00008998 File Offset: 0x00006B98
		protected virtual void OnPanelDeactivate(PanelActionEventArgs e)
		{
			PanelActionEventHandler panelActionEventHandler = base.Events[UIPanelManager.k] as PanelActionEventHandler;
			if (panelActionEventHandler != null)
			{
				panelActionEventHandler(this, e);
			}
		}

		// Token: 0x1400001F RID: 31
		// (add) Token: 0x06000143 RID: 323 RVA: 0x000089C6 File Offset: 0x00006BC6
		// (remove) Token: 0x06000144 RID: 324 RVA: 0x000089D9 File Offset: 0x00006BD9
		[Description("Occurs when the user is about to set a panel or a panel group as an autohide panel.")]
		public event PanelActionCancelEventHandler PanelAutoHideChanging
		{
			add
			{
				base.Events.AddHandler(UIPanelManager.l, value);
			}
			remove
			{
				base.Events.RemoveHandler(UIPanelManager.l, value);
			}
		}

		// Token: 0x06000145 RID: 325 RVA: 0x000089EC File Offset: 0x00006BEC
		protected virtual void OnPanelAutoHideChanging(PanelActionCancelEventArgs e)
		{
			PanelActionCancelEventHandler panelActionCancelEventHandler = base.Events[UIPanelManager.l] as PanelActionCancelEventHandler;
			if (panelActionCancelEventHandler != null)
			{
				panelActionCancelEventHandler(this, e);
			}
		}

		// Token: 0x14000020 RID: 32
		// (add) Token: 0x06000146 RID: 326 RVA: 0x00008A1A File Offset: 0x00006C1A
		// (remove) Token: 0x06000147 RID: 327 RVA: 0x00008A2D File Offset: 0x00006C2D
		[Description("Occurs when the user set a panel or a panel group as AutoHide.")]
		public event PanelActionEventHandler PanelAutoHideChanged
		{
			add
			{
				base.Events.AddHandler(UIPanelManager.m, value);
			}
			remove
			{
				base.Events.RemoveHandler(UIPanelManager.m, value);
			}
		}

		// Token: 0x06000148 RID: 328 RVA: 0x00008A40 File Offset: 0x00006C40
		protected virtual void OnPanelAutoHideChanged(PanelActionEventArgs e)
		{
			PanelActionEventHandler panelActionEventHandler = base.Events[UIPanelManager.m] as PanelActionEventHandler;
			if (panelActionEventHandler != null)
			{
				panelActionEventHandler(this, e);
			}
		}

		// Token: 0x14000021 RID: 33
		// (add) Token: 0x06000149 RID: 329 RVA: 0x00008A6E File Offset: 0x00006C6E
		// (remove) Token: 0x0600014A RID: 330 RVA: 0x00008A81 File Offset: 0x00006C81
		[Description("Occurs when the user shows or hides an auto hide panel.")]
		public event PanelActionEventHandler PanelAutoHideActiveChanged
		{
			add
			{
				base.Events.AddHandler(UIPanelManager.n, value);
			}
			remove
			{
				base.Events.RemoveHandler(UIPanelManager.n, value);
			}
		}

		// Token: 0x0600014B RID: 331 RVA: 0x00008A94 File Offset: 0x00006C94
		protected virtual void OnPanelAutoHideActiveChanged(PanelActionEventArgs e)
		{
			PanelActionEventHandler panelActionEventHandler = base.Events[UIPanelManager.n] as PanelActionEventHandler;
			if (panelActionEventHandler != null)
			{
				panelActionEventHandler(this, e);
			}
		}

		// Token: 0x0600014C RID: 332 RVA: 0x00008AC2 File Offset: 0x00006CC2
		public void SuspendPanelLayout()
		{
			this.i = true;
			this.J();
		}

		// Token: 0x0600014D RID: 333 RVA: 0x00008AD4 File Offset: 0x00006CD4
		public void ResumePanelLayout()
		{
			if (this.i)
			{
				this.i = false;
				foreach (object obj in ((IEnumerable)this.a))
				{
					UIPanelBase uipanelBase = (UIPanelBase)obj;
					uipanelBase.X();
				}
				this.Y();
				this.b(false);
				this.a(true);
				this.K();
			}
		}

		// Token: 0x0600014E RID: 334 RVA: 0x00008B58 File Offset: 0x00006D58
		internal bool e(UIPanelBase A_1)
		{
			PanelActionCancelEventArgs panelActionCancelEventArgs = new PanelActionCancelEventArgs(A_1, false);
			this.OnPanelAutoHideChanging(panelActionCancelEventArgs);
			return !panelActionCancelEventArgs.Cancel;
		}

		// Token: 0x0600014F RID: 335 RVA: 0x00008B80 File Offset: 0x00006D80
		internal bool f(UIPanelBase A_1)
		{
			PanelActionCancelEventArgs panelActionCancelEventArgs = new PanelActionCancelEventArgs(A_1, false);
			this.OnPanelClosedChanging(panelActionCancelEventArgs);
			return !panelActionCancelEventArgs.Cancel;
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00008BA7 File Offset: 0x00006DA7
		internal void g(UIPanelBase A_1)
		{
			this.OnPanelClosedChanged(new PanelActionEventArgs(A_1));
		}

		// Token: 0x06000151 RID: 337 RVA: 0x00008BB5 File Offset: 0x00006DB5
		internal void h(UIPanelBase A_1)
		{
			this.OnPanelAutoHideChanged(new PanelActionEventArgs(A_1));
		}

		// Token: 0x06000152 RID: 338 RVA: 0x00008BC3 File Offset: 0x00006DC3
		internal void i(UIPanelBase A_1)
		{
			this.OnPanelAutoHideActiveChanged(new PanelActionEventArgs(A_1));
		}

		// Token: 0x06000153 RID: 339 RVA: 0x00008BD1 File Offset: 0x00006DD1
		internal void j(UIPanelBase A_1)
		{
			this.OnPanelDockStyleChanged(new PanelActionEventArgs(A_1));
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00008BDF File Offset: 0x00006DDF
		internal void k(UIPanelBase A_1)
		{
			this.OnPanelDockStateChanged(new PanelActionEventArgs(A_1));
		}

		// Token: 0x06000155 RID: 341 RVA: 0x00008BF0 File Offset: 0x00006DF0
		internal PanelDropInfo d(UIPanelBase A_1, PanelDropInfo A_2)
		{
			PanelDragDropEventArgs panelDragDropEventArgs = this.a(A_1, A_2);
			Size size = A_2.a.Size;
			this.OnDraggingPanel(panelDragDropEventArgs);
			A_2.b = panelDragDropEventArgs.CanDrop;
			if (size != panelDragDropEventArgs.Size && !A_2.a)
			{
				if (A_2.a == PanelDockState.Floating)
				{
					A_2.a = new Rectangle(A_2.a.Location, panelDragDropEventArgs.Size);
				}
				else
				{
					switch (A_2.a)
					{
					case PanelDockStyle.Left:
						A_2.a = new Rectangle(A_2.a.Location, new Size(panelDragDropEventArgs.Size.Width, size.Height));
						break;
					case PanelDockStyle.Top:
						A_2.a = new Rectangle(A_2.a.Location, new Size(size.Width, panelDragDropEventArgs.Size.Height));
						break;
					case PanelDockStyle.Bottom:
					{
						int num = A_2.a.Top + (size.Height - panelDragDropEventArgs.Size.Height);
						A_2.a = new Rectangle(A_2.a.Location.X, num, size.Width, panelDragDropEventArgs.Size.Height);
						break;
					}
					case PanelDockStyle.Right:
					{
						int num2 = A_2.a.Left + (size.Width - panelDragDropEventArgs.Size.Width);
						A_2.a = new Rectangle(num2, A_2.a.Location.Y, panelDragDropEventArgs.Size.Width, size.Height);
						break;
					}
					default:
						A_2.a = new Rectangle(A_2.a.Location, panelDragDropEventArgs.Size);
						break;
					}
				}
			}
			return A_2;
		}

		// Token: 0x06000156 RID: 342 RVA: 0x00008DD0 File Offset: 0x00006FD0
		private void M()
		{
			ArrayList a_ = this.O();
			this.a(a_, this.b.a().a());
			this.a(a_, this.b.b().a());
			this.b.a().b();
			this.b.b().b();
		}

		// Token: 0x06000157 RID: 343 RVA: 0x00008E34 File Offset: 0x00007034
		private void a(ArrayList A_1, JNSDM A_2)
		{
			int i = A_2.a() - 1;
			while (i >= 0)
			{
				JNSDL jnsdl = A_2.a(i);
				bool flag = false;
				if (jnsdl.b())
				{
					using (IEnumerator enumerator = A_1.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							object obj = enumerator.Current;
							UIPanelBase uipanelBase = (UIPanelBase)obj;
							if (uipanelBase.Id == jnsdl.a())
							{
								flag = true;
								break;
							}
						}
						goto IL_6D;
					}
					goto IL_6B;
				}
				goto IL_6B;
				IL_6D:
				if (!flag)
				{
					A_2.b(jnsdl);
				}
				else
				{
					this.a(A_1, jnsdl.a());
				}
				i--;
				continue;
				IL_6B:
				flag = true;
				goto IL_6D;
			}
		}

		// Token: 0x06000158 RID: 344 RVA: 0x00008EE4 File Offset: 0x000070E4
		internal void b(UIPanelCollection A_1)
		{
			foreach (object obj in ((IEnumerable)A_1))
			{
				UIPanelBase uipanelBase = (UIPanelBase)obj;
				if (uipanelBase is UIPanelGroup)
				{
					UIPanelGroup uipanelGroup = (UIPanelGroup)uipanelBase;
					this.b(uipanelGroup.Panels);
				}
				((ISupportInitialize)uipanelBase).EndInit();
			}
		}

		// Token: 0x06000159 RID: 345 RVA: 0x00008F54 File Offset: 0x00007154
		internal void N()
		{
			if (!this.f)
			{
				return;
			}
			this.f = false;
			if (this.b != null)
			{
				this.M();
				this.EndPanelInfo();
			}
			this.b(this.a);
			foreach (object obj in ((IEnumerable)this.a))
			{
				UIPanelBase uipanelBase = (UIPanelBase)obj;
				uipanelBase.X();
			}
			this.P();
			this.U();
			if (this.j)
			{
				this.X();
			}
			if (this.a != null)
			{
				this.LoadLayoutFile(this.a);
				this.a = null;
			}
		}

		// Token: 0x0600015A RID: 346 RVA: 0x00009014 File Offset: 0x00007214
		internal void c(bool A_1)
		{
		}

		// Token: 0x0600015B RID: 347 RVA: 0x00009018 File Offset: 0x00007218
		internal ArrayList O()
		{
			if (this.a != null)
			{
				return this.a;
			}
			ArrayList arrayList = new ArrayList();
			this.a(arrayList, this.a);
			return arrayList;
		}

		// Token: 0x0600015C RID: 348 RVA: 0x00009048 File Offset: 0x00007248
		private void a(ArrayList A_1, UIPanelCollection A_2)
		{
			foreach (object obj in ((IEnumerable)A_2))
			{
				UIPanelBase uipanelBase = (UIPanelBase)obj;
				A_1.Add(uipanelBase);
				if (uipanelBase is UIPanelGroup)
				{
					this.a(A_1, ((UIPanelGroup)uipanelBase).Panels);
				}
			}
		}

		// Token: 0x0600015D RID: 349 RVA: 0x000090B8 File Offset: 0x000072B8
		private void P()
		{
			ArrayList arrayList = this.O();
			foreach (object obj in arrayList)
			{
				UIPanelBase uipanelBase = (UIPanelBase)obj;
				if (UIPanelManager.l(uipanelBase))
				{
					this.a(uipanelBase, uipanelBase.AutoHide);
				}
			}
			this.K();
		}

		// Token: 0x0600015E RID: 350 RVA: 0x00009128 File Offset: 0x00007328
		internal static bool l(UIPanelBase A_0)
		{
			return A_0 is UIPanel || ((UIPanelGroup)A_0).StaticGroup;
		}

		// Token: 0x0600015F RID: 351 RVA: 0x00009140 File Offset: 0x00007340
		public UIPanelBase FindPanel(string name)
		{
			ArrayList arrayList = this.O();
			foreach (object obj in arrayList)
			{
				UIPanelBase uipanelBase = (UIPanelBase)obj;
				if (string.Compare(uipanelBase.Name, name, true) == 0)
				{
					return uipanelBase;
				}
			}
			return null;
		}

		// Token: 0x06000160 RID: 352 RVA: 0x000091B0 File Offset: 0x000073B0
		public UIMdiChildTab FindMdiTab(Form childForm)
		{
			foreach (UIMdiTabGroup uimdiTabGroup in this.MdiTabGroups)
			{
				foreach (UIMdiChildTab uimdiChildTab in uimdiTabGroup.MdiTabs)
				{
					if (uimdiChildTab.Form == childForm)
					{
						return uimdiChildTab;
					}
				}
			}
			return null;
		}

		// Token: 0x06000161 RID: 353 RVA: 0x0000920C File Offset: 0x0000740C
		public UIMdiTabGroup FindMdiTabGroup(string key)
		{
			if (key == null || key.Length == 0)
			{
				return null;
			}
			foreach (UIMdiTabGroup uimdiTabGroup in this.MdiTabGroups)
			{
				if (string.Compare(uimdiTabGroup.Key, key, true) == 0)
				{
					return uimdiTabGroup;
				}
			}
			return null;
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000162 RID: 354 RVA: 0x00009255 File Offset: 0x00007455
		// (set) Token: 0x06000163 RID: 355 RVA: 0x0000925D File Offset: 0x0000745D
		[DefaultValue(null)]
		[Description("Represents the ImageList that contains the images used in the 'OutlookNavigator' buttons.")]
		[Localizable(true)]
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
					this.a(this.a);
				}
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000164 RID: 356 RVA: 0x0000927B File Offset: 0x0000747B
		// (set) Token: 0x06000165 RID: 357 RVA: 0x00009283 File Offset: 0x00007483
		[Localizable(true)]
		[Description("Represents the ImageList that contains the images used in the panels managed by the component.")]
		[DefaultValue(null)]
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
					this.a(this.a);
				}
			}
		}

		// Token: 0x06000166 RID: 358 RVA: 0x000092A1 File Offset: 0x000074A1
		internal Image a(int A_1)
		{
			if (this.a == null)
			{
				return null;
			}
			if (A_1 >= 0 && A_1 < this.a.Images.Count)
			{
				return this.a.Images[A_1];
			}
			return null;
		}

		// Token: 0x06000167 RID: 359 RVA: 0x000092D7 File Offset: 0x000074D7
		internal Image b(int A_1)
		{
			if (this.b == null)
			{
				return null;
			}
			if (A_1 >= 0 && A_1 < this.b.Images.Count)
			{
				return this.b.Images[A_1];
			}
			return null;
		}

		// Token: 0x06000168 RID: 360 RVA: 0x00009310 File Offset: 0x00007510
		internal Size a(JNSH A_1)
		{
			if (!this.a.ImageSize.IsEmpty)
			{
				return this.a.ImageSize;
			}
			if (A_1.a() || A_1.a().IsEmpty)
			{
				return new Size(16, 16);
			}
			return A_1.a();
		}

		// Token: 0x06000169 RID: 361 RVA: 0x00009366 File Offset: 0x00007566
		internal Size Q()
		{
			if (this.a != null)
			{
				return this.a.ImageSize;
			}
			return new Size(16, 16);
		}

		// Token: 0x0600016A RID: 362 RVA: 0x00009388 File Offset: 0x00007588
		internal Size a(object A_1)
		{
			if (!this.a.LargeImageSize.IsEmpty)
			{
				return this.a.LargeImageSize;
			}
			if (A_1 is Image)
			{
				return ((Image)A_1).Size;
			}
			if (A_1 is Icon)
			{
				return ((Icon)A_1).Size;
			}
			return this.R();
		}

		// Token: 0x0600016B RID: 363 RVA: 0x000093E4 File Offset: 0x000075E4
		internal Size R()
		{
			if (this.b != null)
			{
				return this.b.ImageSize;
			}
			return new Size(24, 24);
		}

		// Token: 0x0600016C RID: 364 RVA: 0x00009404 File Offset: 0x00007604
		private void m(UIPanelBase A_1)
		{
			if (A_1 is UIPanelGroup)
			{
				foreach (object obj in ((IEnumerable)((UIPanelGroup)A_1).Panels))
				{
					UIPanelBase a_ = (UIPanelBase)obj;
					this.m(a_);
				}
			}
			A_1.a(PanelDockState.Docked);
		}

		// Token: 0x0600016D RID: 365 RVA: 0x00009474 File Offset: 0x00007674
		private void n(UIPanelBase A_1)
		{
			if (A_1 is UIPanelGroup)
			{
				foreach (object obj in ((IEnumerable)((UIPanelGroup)A_1).Panels))
				{
					UIPanelBase a_ = (UIPanelBase)obj;
					this.n(a_);
				}
			}
			A_1.a(PanelDockState.Floating);
		}

		// Token: 0x0600016E RID: 366 RVA: 0x000094E4 File Offset: 0x000076E4
		internal void S()
		{
			if (this.a != null)
			{
				Form form = JNSBD.a(this.a);
				if (form != null)
				{
					UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
					uipermission.Assert();
					try
					{
						form.Activate();
					}
					finally
					{
						CodeAccessPermission.RevertAssert();
					}
				}
			}
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00009534 File Offset: 0x00007734
		internal UIPanelManagerDesigner T()
		{
			return this.a;
		}

		// Token: 0x06000170 RID: 368 RVA: 0x0000953C File Offset: 0x0000773C
		internal void a(UIPanelManagerDesigner A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000171 RID: 369 RVA: 0x00009548 File Offset: 0x00007748
		internal void U()
		{
			if (!this.f && !this.i)
			{
				if (this.a != null)
				{
					this.a.a();
				}
				long ticks = DateTime.Now.Ticks;
				this.SuspendPanelLayout();
				this.a(this.a.b(), PanelDockState.Floating);
				this.a(this.a.a(), PanelDockState.Docked);
				this.RemoveRedundantGroups();
				this.P();
				this.b(false);
				this.ResumePanelLayout();
			}
		}

		// Token: 0x06000172 RID: 370 RVA: 0x000095CC File Offset: 0x000077CC
		private void a(JNSDL A_1, PanelDockState A_2)
		{
			int num = 0;
			foreach (object obj in ((IEnumerable)A_1.a()))
			{
				JNSDL jnsdl = (JNSDL)obj;
				UIPanelBase uipanelBase = this.b(jnsdl, A_2);
				if (uipanelBase != null)
				{
					uipanelBase.k = true;
					uipanelBase.a(null, A_2, jnsdl.a());
					uipanelBase.Size = uipanelBase.aw().a().a();
					uipanelBase.Visible = !uipanelBase.Closed;
					this.a.Insert(num, uipanelBase);
					uipanelBase.a = null;
					uipanelBase.k = false;
					num++;
				}
			}
		}

		// Token: 0x06000173 RID: 371 RVA: 0x00009688 File Offset: 0x00007888
		[UIPermission(SecurityAction.LinkDemand, Window = UIPermissionWindow.AllWindows)]
		public void RemoveRedundantGroups()
		{
			Control control = null;
			if (this.a != null && this.a.TopLevelControl is Form)
			{
				control = ((Form)this.a.TopLevelControl).ActiveControl;
			}
			if (this.a != null && this.a.ContainsFocus)
			{
				JNSBD.a(this.a);
			}
			this.a.a().b();
			this.a.b().b();
			this.O();
			for (int i = this.a.Count - 1; i >= 0; i--)
			{
				UIPanelBase uipanelBase = this.a[i];
				if (uipanelBase is UIPanelGroup)
				{
					this.b((UIPanelGroup)uipanelBase);
				}
			}
			UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
			uipermission.Assert();
			try
			{
				if (control != null && control.TopLevelControl == this.a.TopLevelControl && control.IsHandleCreated)
				{
					control.Focus();
				}
				else
				{
					this.V();
				}
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
		}

		// Token: 0x06000174 RID: 372 RVA: 0x0000979C File Offset: 0x0000799C
		private void b(UIPanelGroup A_1)
		{
			for (int i = A_1.Panels.Count - 1; i >= 0; i--)
			{
				UIPanelBase uipanelBase = A_1.Panels[i];
				if (uipanelBase is UIPanelGroup)
				{
					this.b((UIPanelGroup)uipanelBase);
				}
			}
			if (!A_1.StaticGroup)
			{
				if (A_1.Panels.Count == 0)
				{
					A_1.k = true;
					A_1.au().Panels.Remove(A_1);
					A_1.k = false;
					if (A_1.Container != null)
					{
						A_1.Container.Remove(A_1);
						return;
					}
				}
				else if (A_1.Panels.Count == 1)
				{
					UIPanelBase uipanelBase2 = A_1.Panels[0];
					uipanelBase2.k = true;
					A_1.k = true;
					uipanelBase2.b(this);
					A_1.au().Panels.a(A_1, uipanelBase2);
					uipanelBase2.Size = A_1.Size;
					if (A_1.Container != null)
					{
						A_1.Container.Remove(A_1);
					}
					A_1.k = false;
					uipanelBase2.k = false;
				}
			}
		}

		// Token: 0x06000175 RID: 373 RVA: 0x000098A0 File Offset: 0x00007AA0
		internal void V()
		{
			if (this.a != null)
			{
				Control control = null;
				foreach (object obj in this.a.Controls)
				{
					Control control2 = (Control)obj;
					if (control2.Dock == DockStyle.Fill)
					{
						control = control2;
						break;
					}
					if (!(control2 is UIPanelBase) && !(control2 is UIAutoHideStrip) && !(control2 is JNSCM) && control2.CanSelect && control2.TabStop && (control == null || control.TabIndex < control.TabIndex))
					{
						control = control2;
					}
				}
				if (control == null)
				{
					JNSBD.a(this.a);
					return;
				}
				JNSBD.a(control);
			}
		}

		// Token: 0x06000176 RID: 374 RVA: 0x00009964 File Offset: 0x00007B64
		private UIPanelBase b(JNSDL A_1, PanelDockState A_2)
		{
			UIPanelBase uipanelBase = this.a(A_1.a(), A_2);
			if (!A_1.c())
			{
				return uipanelBase;
			}
			ArrayList arrayList = new ArrayList();
			foreach (object obj in ((IEnumerable)A_1.a()))
			{
				JNSDL a_ = (JNSDL)obj;
				UIPanelBase uipanelBase2 = this.b(a_, A_2);
				if (uipanelBase2 != null)
				{
					arrayList.Add(uipanelBase2);
				}
			}
			if (arrayList.Count > 1 || (A_1.a() && A_1.b()))
			{
				UIPanelGroup uipanelGroup;
				if (uipanelBase == null)
				{
					uipanelGroup = new UIPanelGroup(A_1.a());
					uipanelGroup.a = this;
					if (A_2 == PanelDockState.Docked)
					{
						uipanelGroup.a = A_1;
						JNSDL jnsdl = this.a.b().a().a(A_1.a());
						if (jnsdl != null)
						{
							uipanelGroup.b = jnsdl;
						}
					}
					else
					{
						uipanelGroup.b = A_1;
						JNSDL jnsdl2 = this.a.a().a().a(A_1.a());
						if (jnsdl2 != null)
						{
							uipanelGroup.a = jnsdl2;
						}
					}
					uipanelGroup.b(A_2);
				}
				else
				{
					uipanelGroup = (UIPanelGroup)uipanelBase;
				}
				uipanelGroup.SuspendGroupLayout();
				uipanelGroup.GroupStyle = A_1.a();
				for (int i = 0; i < arrayList.Count; i++)
				{
					UIPanelBase uipanelBase3 = (UIPanelBase)arrayList[i];
					uipanelBase3.k = true;
					uipanelGroup.Panels.Insert(i, uipanelBase3);
					uipanelBase3.k = false;
				}
				uipanelGroup.ResumeGroupLayout();
				return uipanelGroup;
			}
			if (A_1.a())
			{
				return uipanelBase;
			}
			if (arrayList.Count == 1)
			{
				return (UIPanelBase)arrayList[0];
			}
			return null;
		}

		// Token: 0x06000177 RID: 375 RVA: 0x00009B2C File Offset: 0x00007D2C
		private UIPanelBase a(Guid A_1, PanelDockState A_2)
		{
			ArrayList arrayList = this.O();
			foreach (object obj in arrayList)
			{
				UIPanelBase uipanelBase = (UIPanelBase)obj;
				if (uipanelBase.Id == A_1 && uipanelBase.j() == A_2)
				{
					return uipanelBase;
				}
			}
			return null;
		}

		// Token: 0x06000178 RID: 376 RVA: 0x00009BA4 File Offset: 0x00007DA4
		private UIPanelBase a(Guid A_1)
		{
			ArrayList arrayList = this.O();
			foreach (object obj in arrayList)
			{
				UIPanelBase uipanelBase = (UIPanelBase)obj;
				if (uipanelBase.Id == A_1)
				{
					return uipanelBase;
				}
			}
			return null;
		}

		// Token: 0x06000179 RID: 377 RVA: 0x00009C10 File Offset: 0x00007E10
		public static string GetUIVersionString()
		{
			string localPath = new Uri(typeof(UIPanelManager).Assembly.EscapedCodeBase).LocalPath;
			FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(localPath);
			return versionInfo.FileVersion;
		}

		// Token: 0x0600017A RID: 378 RVA: 0x00009C4C File Offset: 0x00007E4C
		private void b(JanusLayoutWriter A_1)
		{
			if (this.j)
			{
				A_1.AddValue(global::a.a("ᒽᓊᓋᓋᓎᓍᒶᓍᓒ"), this.j);
			}
			if (this.a.ShouldSerialize())
			{
				A_1.AddValue(global::a.a("ᒽᓊᓋᓋᓎᓍᒶᓍᓒᒼᓎᓝᓝᓒᓗᓐᓜ"), this.a);
			}
			if (this.a != null && this.a.a().Count > 0)
			{
				A_1.AddValue(global::a.a("ᒶᓍᓒᒽᓊᓋᒰᓛᓘᓞᓙᓜ"), this.a);
			}
			A_1.AddValue(global::a.a("ᒹᓎᓛᓜᓒᓜᓝᒶᓘᓍᓎ"), this.a);
		}

		// Token: 0x0600017B RID: 379 RVA: 0x00009CEC File Offset: 0x00007EEC
		private void b(JanusLayoutReader A_1)
		{
			this.TabbedMdi = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒽᓊᓋᓋᓎᓍᒶᓍᓒ"), typeof(bool), false);
			PropertyValue propertyValue = A_1[global::a.a("ᒽᓊᓋᓋᓎᓍᒶᓍᓒᒼᓎᓝᓝᓒᓗᓐᓜ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.a);
			}
			else
			{
				this.a.Reset();
			}
			if (this.a != null)
			{
				propertyValue = A_1[global::a.a("ᒶᓍᓒᒽᓊᓋᒰᓛᓘᓞᓙᓜ")];
				if (propertyValue != null)
				{
					propertyValue.DeserializeObject(this.a);
				}
			}
		}

		// Token: 0x0600017C RID: 380 RVA: 0x00009D7C File Offset: 0x00007F7C
		internal void a(string A_1, UIPanelBase A_2)
		{
			if (this.a != null)
			{
				try
				{
					this.a.a(A_1, A_2);
				}
				catch (Exception ex)
				{
					MessageBox.Show(ex.Message);
				}
			}
		}

		// Token: 0x0600017D RID: 381 RVA: 0x00009DC0 File Offset: 0x00007FC0
		internal void b(string A_1, UIPanelBase A_2)
		{
			if (this.a != null)
			{
				try
				{
					this.a.b(A_1, A_2);
				}
				catch (Exception ex)
				{
					MessageBox.Show(ex.Message);
				}
			}
		}

		// Token: 0x0600017E RID: 382 RVA: 0x00009E04 File Offset: 0x00008004
		internal bool f(UIMdiChildTab A_1)
		{
			RestoreMdiChildFormEventArgs restoreMdiChildFormEventArgs = new RestoreMdiChildFormEventArgs(A_1);
			this.OnRestoreMdiChildForm(restoreMdiChildFormEventArgs);
			if (restoreMdiChildFormEventArgs.Form != null && this.a.a().Contains(restoreMdiChildFormEventArgs.Form))
			{
				A_1.a(restoreMdiChildFormEventArgs.Form);
				return true;
			}
			return false;
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600017F RID: 383 RVA: 0x00009E4E File Offset: 0x0000804E
		// (set) Token: 0x06000180 RID: 384 RVA: 0x00009E58 File Offset: 0x00008058
		[DefaultValue(false)]
		[Localizable(true)]
		[Description("Determines whether Mdi child form should be presented as tabs in one or more groups.")]
		public bool TabbedMdi
		{
			get
			{
				return this.j;
			}
			set
			{
				try
				{
					bool flag = false;
					if (this.a != null && !(this.a is Form))
					{
						flag = true;
					}
					if (flag && value)
					{
						throw new InvalidOperationException(global::a.a("ᒽᓊᓋᓋᓎᓍᒶᓍᓒᒉᓙᓛᓘᓙᓎᓛᓝᓢᒉᓌᓊᓗᒉᓋᓎᒉᓝᓛᓞᓎᒉᓘᓗᓕᓢᒉᓠᓑᓎᓗᒉᒬᓘᓗᓝᓊᓒᓗᓎᓛᒬᓘᓗᓝᓛᓘᓕᒉᓒᓜᒉᓊᓗᒉᒶᓍᓒᒉᒬᓘᓗᓝᓊᓒᓗᓎᓛ"));
					}
					if (this.j != value)
					{
						this.j = value;
						if (!this.f)
						{
							this.X();
						}
					}
				}
				catch (Exception ex)
				{
					throw ex;
				}
			}
		}

		// Token: 0x06000181 RID: 385 RVA: 0x00009EC8 File Offset: 0x000080C8
		private JNSBA W()
		{
			return this.a;
		}

		// Token: 0x06000182 RID: 386 RVA: 0x00009ED0 File Offset: 0x000080D0
		private void a(JNSBA A_1)
		{
			if (this.a != A_1)
			{
				if (this.a != null)
				{
					this.a.b();
				}
				this.a = A_1;
			}
		}

		// Token: 0x06000183 RID: 387 RVA: 0x00009EF8 File Offset: 0x000080F8
		private void X()
		{
			if (this.j && this.a is Form && !base.DesignMode)
			{
				Form form = (Form)this.a;
				this.a(null);
				this.a(new JNSBA(this, form));
				return;
			}
			this.a(null);
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000184 RID: 388 RVA: 0x00009F4C File Offset: 0x0000814C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public UIMdiTabGroup[] MdiTabGroups
		{
			get
			{
				int num = 0;
				if (this.a != null)
				{
					num = this.a.a().Count;
				}
				UIMdiTabGroup[] array = new UIMdiTabGroup[num];
				if (this.a != null)
				{
					this.a.a().CopyTo(array, 0);
				}
				return array;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000185 RID: 389 RVA: 0x00009F96 File Offset: 0x00008196
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		[Localizable(true)]
		public BuiltInTextList BuiltInTexts
		{
			get
			{
				if (this.a == null)
				{
					this.a = new BuiltInTextList(this);
				}
				return this.a;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000186 RID: 390 RVA: 0x00009FB2 File Offset: 0x000081B2
		// (set) Token: 0x06000187 RID: 391 RVA: 0x00009FBF File Offset: 0x000081BF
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

		// Token: 0x06000188 RID: 392 RVA: 0x00009FCD File Offset: 0x000081CD
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBuiltInTextsData()
		{
			return this.BuiltInTexts.a();
		}

		// Token: 0x06000189 RID: 393 RVA: 0x00009FDA File Offset: 0x000081DA
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetBuiltInTextsData()
		{
			this.BuiltInTexts.Reset();
		}

		// Token: 0x0600018A RID: 394 RVA: 0x00009FE8 File Offset: 0x000081E8
		private void Y()
		{
			if (!this.i)
			{
				UIPanelBase[] dockedPanels = this.DockedPanels;
				for (int i = 0; i < dockedPanels.Length; i++)
				{
					this.a.a().a().a(dockedPanels[i].Id, i);
				}
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x0600018B RID: 395 RVA: 0x0000A030 File Offset: 0x00008230
		// (set) Token: 0x0600018C RID: 396 RVA: 0x0000A038 File Offset: 0x00008238
		public override ISite Site
		{
			get
			{
				return base.Site;
			}
			set
			{
				base.Site = value;
				if (value != null)
				{
					IComponentChangeService componentChangeService = (IComponentChangeService)value.GetService(typeof(IComponentChangeService));
					if (componentChangeService != null)
					{
						componentChangeService.ComponentRemoving += this.a;
						componentChangeService.ComponentRemoved += this.b;
						componentChangeService.ComponentRename += this.a;
					}
				}
			}
		}

		// Token: 0x0600018D RID: 397 RVA: 0x0000A0A0 File Offset: 0x000082A0
		private void a(object A_1, ComponentEventArgs A_2)
		{
			if (A_2.Component is UIPanelBase)
			{
				if (this.a != null && !this.a.a())
				{
					return;
				}
				UIPanelBase uipanelBase = (UIPanelBase)A_2.Component;
				if (uipanelBase.PanelManager == this && this.ContainerControl != null && !this.ContainerControl.Disposing && !this.ContainerControl.IsDisposed && uipanelBase.au() != null && this.a != null)
				{
					this.a.a(false);
				}
			}
		}

		// Token: 0x0600018E RID: 398 RVA: 0x0000A124 File Offset: 0x00008324
		protected override void Dispose(bool disposing)
		{
			this.k = true;
			if (this.g && !base.DesignMode)
			{
				this.SaveComponentSettings();
			}
			VisualStyleManager.Office2007DefaultChanged -= this.a;
			if (disposing)
			{
				if (this.d != null)
				{
					this.d.Dispose();
				}
				if (this.a != null)
				{
					this.a.Dispose();
				}
				if (this.b != null)
				{
					this.b.Dispose();
				}
				if (this.c != null)
				{
					this.c.Dispose();
				}
			}
			if (this.a != null)
			{
				this.a.VisibleChanged -= this.d;
				this.a.Layout -= this.a;
				this.a.Resize -= this.e;
				this.a.SystemColorsChanged -= this.c;
			}
			this.a = null;
			this.y();
			if (this.a != null)
			{
				this.a.ColorSchemeChanged -= this.a;
				this.a = null;
			}
			base.Events.Dispose();
			this.k = false;
			base.Dispose(disposing);
		}

		// Token: 0x0600018F RID: 399 RVA: 0x0000A260 File Offset: 0x00008460
		private void b(object A_1, ComponentEventArgs A_2)
		{
			if (A_2.Component is UIPanelBase)
			{
				if (this.a != null && !this.a.a())
				{
					return;
				}
				try
				{
					this.b((UIPanelBase)A_2.Component, false);
					return;
				}
				catch (Exception ex)
				{
					throw ex;
				}
			}
			if (A_2.Component == this)
			{
				if (this.a != null && !this.a.a())
				{
					IDesignerHost designerHost = (IDesignerHost)this.Site.GetService(typeof(IDesignerHost));
					if (designerHost != null)
					{
						Control control = designerHost.RootComponent as Control;
						if (control == null || control.Disposing)
						{
							return;
						}
					}
				}
				while (this.a.Count > 0)
				{
					UIPanelBase uipanelBase = this.a[0];
					this.b(uipanelBase, true);
					uipanelBase.Dispose();
				}
				this.ContainerControl = null;
			}
		}

		// Token: 0x06000190 RID: 400 RVA: 0x0000A340 File Offset: 0x00008540
		private void b(UIPanelBase A_1, bool A_2)
		{
			if (A_2 && base.Container != null)
			{
				base.Container.Remove(A_1);
			}
			if (A_1.ContainerCaptionControl != null && A_1.ContainerCaptionControl.Container != null)
			{
				A_1.ContainerCaptionControl.Container.Remove(A_1.ContainerCaptionControl);
			}
			if (A_1.PanelManager == this && A_1.au() != null)
			{
				if (A_1 is UIPanel)
				{
					base.Container.Remove(((UIPanel)A_1).InnerContainer);
				}
				A_1.au().Panels.Remove(A_1);
				this.J();
				this.RemoveRedundantGroups();
				this.a(true);
				if (this.a != null)
				{
					this.a.a(true);
				}
				foreach (object obj in ((IEnumerable)this.a))
				{
					UIPanelBase uipanelBase = (UIPanelBase)obj;
					uipanelBase.X();
				}
			}
		}

		// Token: 0x06000191 RID: 401 RVA: 0x0000A448 File Offset: 0x00008648
		private void a(object A_1, ComponentRenameEventArgs A_2)
		{
		}

		// Token: 0x06000192 RID: 402 RVA: 0x0000A44C File Offset: 0x0000864C
		internal void a(Guid A_1, PanelDockState A_2, PanelDockState A_3)
		{
			JNSDL jnsdl = this.a.a(A_2).a(A_1);
			JNSDL a_ = this.a.a(A_3);
			if (jnsdl != null)
			{
				this.a(jnsdl, a_, A_3, false);
			}
		}

		// Token: 0x06000193 RID: 403 RVA: 0x0000A488 File Offset: 0x00008688
		internal JNSDL a(JNSDL A_1, JNSDL A_2, PanelDockState A_3, bool A_4)
		{
			JNSDL jnsdl = A_2.a(A_1.a());
			if (jnsdl == null)
			{
				jnsdl = new JNSDL(A_1.a());
			}
			if (A_4)
			{
				A_1.a(jnsdl);
				A_1.b(false);
				jnsdl.b(true);
			}
			foreach (object obj in ((IEnumerable)A_1.a()))
			{
				JNSDL a_ = (JNSDL)obj;
				JNSDL jnsdl2 = this.a(a_, A_2, A_3, true);
				jnsdl2.b(jnsdl);
			}
			return jnsdl;
		}

		// Token: 0x06000194 RID: 404 RVA: 0x0000A528 File Offset: 0x00008728
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public int GetTileSize(UIPanelBase pnl)
		{
			if (pnl == null)
			{
				new ArgumentNullException();
			}
			return pnl.av();
		}

		// Token: 0x06000195 RID: 405 RVA: 0x0000A539 File Offset: 0x00008739
		public void BeginPanelInfo()
		{
			this.l = true;
			this.b = new JNSDK(this);
		}

		// Token: 0x06000196 RID: 406 RVA: 0x0000A550 File Offset: 0x00008750
		public void AddDockPanelInfo(Guid id, PanelDockStyle dockStyle, Size size, bool isCurrent)
		{
			if (!this.l)
			{
				throw new InvalidOperationException();
			}
			JNSDL jnsdl = new JNSDL(id);
			jnsdl.a(dockStyle);
			jnsdl.a(size);
			jnsdl.b(isCurrent);
			jnsdl.b(this.b.a());
		}

		// Token: 0x06000197 RID: 407 RVA: 0x0000A59C File Offset: 0x0000879C
		public void AddDockPanelInfo(Guid id, Guid parentId, int tileSize, bool isCurrent)
		{
			if (!this.l)
			{
				throw new InvalidOperationException();
			}
			JNSDL jnsdl = this.b.a().a(parentId);
			if (jnsdl == null)
			{
				jnsdl = this.b.a();
			}
			JNSDL jnsdl2 = new JNSDL(id);
			jnsdl2.b(isCurrent);
			jnsdl2.a(tileSize);
			jnsdl2.b(jnsdl);
		}

		// Token: 0x06000198 RID: 408 RVA: 0x0000A5F8 File Offset: 0x000087F8
		public void AddDockPanelInfo(Guid id, PanelGroupStyle groupStyle, PanelDockStyle dockStyle, bool isStaticGroup, Size size, bool isCurrent)
		{
			if (!this.l)
			{
				throw new InvalidOperationException();
			}
			JNSDL jnsdl = new JNSDL(id);
			jnsdl.a(dockStyle);
			jnsdl.a(size);
			jnsdl.c(true);
			jnsdl.a(isStaticGroup);
			jnsdl.a(groupStyle);
			jnsdl.b(isCurrent);
			jnsdl.b(this.b.a());
		}

		// Token: 0x06000199 RID: 409 RVA: 0x0000A658 File Offset: 0x00008858
		public void AddDockPanelInfo(Guid id, Guid parentId, PanelGroupStyle groupStyle, bool isStaticGroup, int tileSize, bool isCurrent)
		{
			if (!this.l)
			{
				throw new InvalidOperationException();
			}
			JNSDL jnsdl = this.b.a().a(parentId);
			if (jnsdl == null)
			{
				jnsdl = this.b.a();
			}
			JNSDL jnsdl2 = new JNSDL(id);
			jnsdl2.c(true);
			jnsdl2.b(isCurrent);
			jnsdl2.a(groupStyle);
			jnsdl2.a(tileSize);
			jnsdl2.a(isStaticGroup);
			jnsdl2.b(jnsdl);
		}

		// Token: 0x0600019A RID: 410 RVA: 0x0000A6C8 File Offset: 0x000088C8
		public void AddFloatingPanelInfo(Guid id, Point location, Size size, bool isCurrent)
		{
			if (!this.l)
			{
				throw new InvalidOperationException();
			}
			JNSDL jnsdl = new JNSDL(id);
			jnsdl.a(size);
			jnsdl.a(location);
			jnsdl.b(isCurrent);
			jnsdl.b(this.b.b());
		}

		// Token: 0x0600019B RID: 411 RVA: 0x0000A714 File Offset: 0x00008914
		public void AddFloatingPanelInfo(Guid id, Guid parentId, int tileSize, bool isCurrent)
		{
			if (!this.l)
			{
				throw new InvalidOperationException();
			}
			JNSDL jnsdl = this.b.b().a(parentId);
			if (jnsdl == null)
			{
				jnsdl = this.b.b();
			}
			JNSDL jnsdl2 = new JNSDL(id);
			jnsdl2.a(tileSize);
			jnsdl2.b(isCurrent);
			jnsdl2.b(jnsdl);
		}

		// Token: 0x0600019C RID: 412 RVA: 0x0000A770 File Offset: 0x00008970
		public void AddFloatingPanelInfo(Guid id, PanelGroupStyle groupStyle, bool isStaticGroup, Point location, Size size, bool isCurrent)
		{
			if (!this.l)
			{
				throw new InvalidOperationException();
			}
			JNSDL jnsdl = new JNSDL(id);
			jnsdl.a(size);
			jnsdl.a(location);
			jnsdl.c(true);
			jnsdl.a(isStaticGroup);
			jnsdl.a(groupStyle);
			jnsdl.b(isCurrent);
			jnsdl.b(this.b.b());
		}

		// Token: 0x0600019D RID: 413 RVA: 0x0000A7D0 File Offset: 0x000089D0
		public void AddFloatingPanelInfo(Guid id, Guid parentId, PanelGroupStyle groupStyle, bool isStaticGroup, int tileSize, bool isCurrent)
		{
			if (!this.l)
			{
				throw new InvalidOperationException();
			}
			JNSDL jnsdl = this.b.b().a(parentId);
			if (jnsdl == null)
			{
				jnsdl = this.b.b();
			}
			JNSDL jnsdl2 = new JNSDL(id);
			jnsdl2.c(true);
			jnsdl2.a(isStaticGroup);
			jnsdl2.a(groupStyle);
			jnsdl2.a(tileSize);
			jnsdl2.b(isCurrent);
			jnsdl2.b(jnsdl);
		}

		// Token: 0x0600019E RID: 414 RVA: 0x0000A840 File Offset: 0x00008A40
		public void EndPanelInfo()
		{
			if (this.f)
			{
				return;
			}
			this.l = false;
			this.a = this.O();
			this.a = this.b;
			foreach (object obj in this.a)
			{
				UIPanelBase uipanelBase = (UIPanelBase)obj;
				JNSDL jnsdl = this.a.a().a(uipanelBase.Id);
				if (jnsdl != null)
				{
					uipanelBase.a = jnsdl;
				}
				else
				{
					uipanelBase.a.b(this.a.a());
					uipanelBase.a.b(false);
				}
				jnsdl = this.a.b().a(uipanelBase.Id);
				if (jnsdl != null)
				{
					uipanelBase.b = jnsdl;
				}
				else
				{
					uipanelBase.b.b(this.a.b());
				}
				if (!uipanelBase.a.b() && !uipanelBase.b.b())
				{
					uipanelBase.a.b(true);
				}
				if (uipanelBase.a.b())
				{
					uipanelBase.b(PanelDockState.Docked);
					if (uipanelBase is UIPanelGroup)
					{
						((UIPanelGroup)uipanelBase).StaticGroup = uipanelBase.a.a();
					}
				}
				else
				{
					uipanelBase.b(PanelDockState.Floating);
					if (uipanelBase is UIPanelGroup)
					{
						((UIPanelGroup)uipanelBase).StaticGroup = uipanelBase.b.a();
					}
				}
			}
			if (this.a != null)
			{
				this.a.a();
			}
			this.SuspendPanelLayout();
			this.a = this.O();
			this.a(this.a.b(), PanelDockState.Floating);
			this.a(this.a.a(), PanelDockState.Docked);
			this.RemoveRedundantGroups();
			this.a = null;
			this.P();
			this.b(false);
			this.ResumePanelLayout();
			this.b = null;
		}

		// Token: 0x0600019F RID: 415 RVA: 0x0000AA3C File Offset: 0x00008C3C
		internal JNSDK Z()
		{
			return this.a;
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x0000AA44 File Offset: 0x00008C44
		internal void aa()
		{
			if (this.a != null)
			{
				this.a = this.a.a(global::a.a("ᒼᓒᓣᓎᒉᒹᓊᓗᓎᓕ"));
				this.a.a(false);
			}
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x0000AA75 File Offset: 0x00008C75
		internal void ab()
		{
			if (this.a != null && this.a != null)
			{
				this.a.a(true);
				this.a.Commit();
				this.a = null;
			}
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x0000AAA8 File Offset: 0x00008CA8
		internal void a(UIMdiTabGroup A_1, UIMdiChildTab A_2)
		{
			MdiTabGroupCreatedEventArgs mdiTabGroupCreatedEventArgs = new MdiTabGroupCreatedEventArgs(A_1, A_2);
			this.OnMdiTabGroupCreated(mdiTabGroupCreatedEventArgs);
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x0000AAC4 File Offset: 0x00008CC4
		internal void a(UIMdiTabGroup A_1)
		{
			MdiTabGroupEventArgs mdiTabGroupEventArgs = new MdiTabGroupEventArgs(A_1);
			this.OnMdiTabGroupDestroyed(mdiTabGroupEventArgs);
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x0000AAE0 File Offset: 0x00008CE0
		internal void g(UIMdiChildTab A_1)
		{
			MdiTabEventArgs mdiTabEventArgs = new MdiTabEventArgs(A_1);
			this.OnMdiTabCreated(mdiTabEventArgs);
		}

		// Token: 0x04000002 RID: 2
		internal const string _Deleted;

		// Token: 0x04000003 RID: 3
		internal const int _Deleted;

		// Token: 0x04000004 RID: 4
		internal const int $FD$91;

		// Token: 0x04000005 RID: 5
		internal const int $FD$92;

		// Token: 0x04000006 RID: 6
		internal const int $FD$93;

		// Token: 0x04000007 RID: 7
		internal const int $FD$94;

		// Token: 0x04000008 RID: 8
		internal const int $FD$95;

		// Token: 0x04000009 RID: 9
		internal const int $FD$96;

		// Token: 0x0400000A RID: 10
		internal const int $FD$97;

		// Token: 0x0400000B RID: 11
		private JNSDK a;

		// Token: 0x0400000C RID: 12
		private bool a;

		// Token: 0x0400000D RID: 13
		private bool b;

		// Token: 0x0400000E RID: 14
		private bool c;

		// Token: 0x0400000F RID: 15
		private UIPanelCollection a;

		// Token: 0x04000010 RID: 16
		private bool d;

		// Token: 0x04000011 RID: 17
		private UIFormatStyle a;

		// Token: 0x04000012 RID: 18
		private PanelPadding a;

		// Token: 0x04000013 RID: 19
		private UIAutoHideStrip a;

		// Token: 0x04000014 RID: 20
		private UIAutoHideStrip b;

		// Token: 0x04000015 RID: 21
		private UIAutoHideStrip c;

		// Token: 0x04000016 RID: 22
		private UIAutoHideStrip d;

		// Token: 0x04000017 RID: 23
		private PanelVisualStyle a;

		// Token: 0x04000018 RID: 24
		private JNSAH a;

		// Token: 0x04000019 RID: 25
		private TabGroupStyle a;

		// Token: 0x0400001A RID: 26
		private ImageList a;

		// Token: 0x0400001B RID: 27
		private ImageList b;

		// Token: 0x0400001C RID: 28
		private TabbedMdiSettings a;

		// Token: 0x0400001D RID: 29
		private DockingStyleMode a;

		// Token: 0x0400001E RID: 30
		private UIBarsLicenseProvider.a a;

		// Token: 0x0400001F RID: 31
		private static readonly object a = new object();

		// Token: 0x04000020 RID: 32
		private static bool e;

		// Token: 0x04000021 RID: 33
		private bool f;

		// Token: 0x04000022 RID: 34
		private UIPanelLayout a;

		// Token: 0x04000023 RID: 35
		private UIPanelLayout b;

		// Token: 0x04000024 RID: 36
		private PersistMode a = PersistMode.PanelLayout;

		// Token: 0x04000025 RID: 37
		private UIPanelLayoutCollection a;

		// Token: 0x04000026 RID: 38
		private Stream a;

		// Token: 0x04000027 RID: 39
		private JanusApplicationSettings a;

		// Token: 0x04000028 RID: 40
		private bool g;

		// Token: 0x04000029 RID: 41
		private string a;

		// Token: 0x0400002A RID: 42
		private JNSAT a;

		// Token: 0x0400002B RID: 43
		private Rectangle a;

		// Token: 0x0400002C RID: 44
		private Rectangle b;

		// Token: 0x0400002D RID: 45
		private int a;

		// Token: 0x0400002E RID: 46
		private Control a;

		// Token: 0x0400002F RID: 47
		private DefaultPanelSettings a;

		// Token: 0x04000030 RID: 48
		private Color a;

		// Token: 0x04000031 RID: 49
		private Color b;

		// Token: 0x04000032 RID: 50
		private Color c;

		// Token: 0x04000033 RID: 51
		private Color d;

		// Token: 0x04000034 RID: 52
		private Color e;

		// Token: 0x04000035 RID: 53
		private Color f;

		// Token: 0x04000036 RID: 54
		private JNSAH b;

		// Token: 0x04000037 RID: 55
		private bool h = true;

		// Token: 0x04000038 RID: 56
		private object b;

		// Token: 0x04000039 RID: 57
		private bool? a;

		// Token: 0x0400003A RID: 58
		private VisualStyleManager a;

		// Token: 0x0400003B RID: 59
		private Office2007ColorScheme a;

		// Token: 0x0400003C RID: 60
		private Color g;

		// Token: 0x0400003D RID: 61
		private string b;

		// Token: 0x0400003E RID: 62
		private JanusColorScheme a;

		// Token: 0x0400003F RID: 63
		private int b;

		// Token: 0x04000040 RID: 64
		private static readonly object c = new object();

		// Token: 0x04000041 RID: 65
		private static readonly object d = new object();

		// Token: 0x04000042 RID: 66
		private static readonly object e = new object();

		// Token: 0x04000043 RID: 67
		private static readonly object f = new object();

		// Token: 0x04000044 RID: 68
		private static readonly object g = new object();

		// Token: 0x04000045 RID: 69
		private static readonly object h = new object();

		// Token: 0x04000046 RID: 70
		private static readonly object i = new object();

		// Token: 0x04000047 RID: 71
		private static readonly object j = new object();

		// Token: 0x04000048 RID: 72
		private static readonly object k = new object();

		// Token: 0x04000049 RID: 73
		private static readonly object l = new object();

		// Token: 0x0400004A RID: 74
		private static readonly object m = new object();

		// Token: 0x0400004B RID: 75
		private static readonly object n = new object();

		// Token: 0x0400004C RID: 76
		private static readonly object o = new object();

		// Token: 0x0400004D RID: 77
		private static readonly object p = new object();

		// Token: 0x0400004E RID: 78
		private static readonly object q = new object();

		// Token: 0x0400004F RID: 79
		private static readonly object r = new object();

		// Token: 0x04000050 RID: 80
		private static readonly object s = new object();

		// Token: 0x04000051 RID: 81
		private static readonly object t = new object();

		// Token: 0x04000052 RID: 82
		private static readonly object u = new object();

		// Token: 0x04000053 RID: 83
		private static readonly object v = new object();

		// Token: 0x04000054 RID: 84
		private static readonly object w = new object();

		// Token: 0x04000055 RID: 85
		private static readonly object x = new object();

		// Token: 0x04000056 RID: 86
		private readonly object y = new object();

		// Token: 0x04000057 RID: 87
		private readonly object z = new object();

		// Token: 0x04000058 RID: 88
		private readonly object A = new object();

		// Token: 0x04000059 RID: 89
		private readonly object B = new object();

		// Token: 0x0400005A RID: 90
		private readonly object C = new object();

		// Token: 0x0400005B RID: 91
		private readonly object D = new object();

		// Token: 0x0400005C RID: 92
		private readonly object E = new object();

		// Token: 0x0400005D RID: 93
		private static readonly object F = new object();

		// Token: 0x0400005E RID: 94
		private static readonly object G = new object();

		// Token: 0x0400005F RID: 95
		private static readonly object H = new object();

		// Token: 0x04000060 RID: 96
		private static readonly object I = new object();

		// Token: 0x04000061 RID: 97
		internal bool i;

		// Token: 0x04000062 RID: 98
		private ArrayList a;

		// Token: 0x04000063 RID: 99
		private UIPanelManagerDesigner a;

		// Token: 0x04000064 RID: 100
		private bool j;

		// Token: 0x04000065 RID: 101
		private JNSBA a;

		// Token: 0x04000066 RID: 102
		private BuiltInTextList a;

		// Token: 0x04000067 RID: 103
		internal bool k;

		// Token: 0x04000068 RID: 104
		private bool l;

		// Token: 0x04000069 RID: 105
		private JNSDK b;

		// Token: 0x0400006A RID: 106
		private DesignerTransaction a;
	}
}
