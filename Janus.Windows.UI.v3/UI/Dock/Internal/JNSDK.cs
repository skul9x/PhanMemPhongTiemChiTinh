using System;
using System.IO;
using System.Reflection;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.UI.Dock.Internal
{
	// Token: 0x02000006 RID: 6
	[DefaultMember("Item")]
	internal class JNSDK : IJanusXmlLayoutsSupport
	{
		// Token: 0x060001C1 RID: 449 RVA: 0x0000B6D4 File Offset: 0x000098D4
		internal JNSDK(UIPanelManager manager)
		{
			this.a = manager;
			this.a = new JNSDL(Guid.Empty);
			this.a.a = PanelDockState.Docked;
			this.b = new JNSDL(Guid.Empty);
			this.b.a = PanelDockState.Floating;
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x0000B726 File Offset: 0x00009926
		internal JNSDL a(PanelDockState A_1)
		{
			if (A_1 == PanelDockState.Docked)
			{
				return this.a;
			}
			return this.b;
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x0000B738 File Offset: 0x00009938
		internal JNSDL a()
		{
			return this.a;
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x0000B740 File Offset: 0x00009940
		internal JNSDL b()
		{
			return this.b;
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x0000B748 File Offset: 0x00009948
		internal Stream a()
		{
			if (this.a.a().a() == 0 && this.b.a().a() == 0)
			{
				return null;
			}
			PropertyValue root = new PropertyValue(global::a.a("ᒭᓘᓌᓔᒼᓝᓊᓝᓎ"), this);
			JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter(root, false);
			MemoryStream memoryStream = new MemoryStream();
			janusLayoutWriter.FillStream(memoryStream);
			memoryStream.Position = 0L;
			return memoryStream;
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x0000B7AC File Offset: 0x000099AC
		internal void a(Stream A_1)
		{
			if (A_1 == null)
			{
				this.a = new JNSDL(Guid.Empty);
				this.a.a = PanelDockState.Docked;
				this.b = new JNSDL(Guid.Empty);
				this.b.a = PanelDockState.Floating;
				return;
			}
			JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromStream(A_1);
			janusLayoutReader[global::a.a("ᒭᓘᓌᓔᒼᓝᓊᓝᓎ")].DeserializeObject(this);
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060001C7 RID: 455 RVA: 0x0000B812 File Offset: 0x00009A12
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060001C8 RID: 456 RVA: 0x0000B815 File Offset: 0x00009A15
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060001C9 RID: 457 RVA: 0x0000B818 File Offset: 0x00009A18
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060001CA RID: 458 RVA: 0x0000B81C File Offset: 0x00009A1C
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader reader)
		{
			this.a = new JNSDL(Guid.Empty);
			this.a.a = PanelDockState.Docked;
			this.b = new JNSDL(Guid.Empty);
			this.b.a = PanelDockState.Floating;
			PropertyValue propertyValue = reader[global::a.a("ᒭᓘᓌᓔᓎᓍᒹᓊᓗᓎᓕᓜ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.a.a());
			}
			propertyValue = reader[global::a.a("ᒯᓕᓘᓊᓝᓒᓗᓐᒹᓊᓗᓎᓕᓜ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.b.a());
			}
		}

		// Token: 0x060001CB RID: 459 RVA: 0x0000B8AC File Offset: 0x00009AAC
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.a.a().a() > 0)
			{
				info.AddValue(global::a.a("ᒭᓘᓌᓔᓎᓍᒹᓊᓗᓎᓕᓜ"), this.a.a());
			}
			if (this.b.a().a() > 0)
			{
				info.AddValue(global::a.a("ᒯᓕᓘᓊᓝᓒᓗᓐᒹᓊᓗᓎᓕᓜ"), this.b.a());
			}
		}

		// Token: 0x04000070 RID: 112
		private UIPanelManager a;

		// Token: 0x04000071 RID: 113
		private JNSDL a;

		// Token: 0x04000072 RID: 114
		private JNSDL b;
	}
}
