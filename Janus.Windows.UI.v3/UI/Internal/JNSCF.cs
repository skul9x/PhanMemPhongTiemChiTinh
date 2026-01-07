using System;
using System.Drawing;
using Janus.Windows.Common.Layouts;
using Janus.Windows.UI.CommandBars;

namespace Janus.Windows.UI.Internal
{
	// Token: 0x0200012C RID: 300
	internal class JNSCF : IJanusXmlLayoutsSupport
	{
		// Token: 0x06001C82 RID: 7298 RVA: 0x000B5680 File Offset: 0x000B3880
		public JNSCF(UICommandBar commandBar)
		{
			this.a = commandBar;
		}

		// Token: 0x170004D6 RID: 1238
		// (get) Token: 0x06001C83 RID: 7299 RVA: 0x000B568F File Offset: 0x000B388F
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170004D7 RID: 1239
		// (get) Token: 0x06001C84 RID: 7300 RVA: 0x000B5692 File Offset: 0x000B3892
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170004D8 RID: 1240
		// (get) Token: 0x06001C85 RID: 7301 RVA: 0x000B5695 File Offset: 0x000B3895
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06001C86 RID: 7302 RVA: 0x000B5698 File Offset: 0x000B3898
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader reader)
		{
			Point location = this.a.Location;
			this.a.b((int)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒻᓘᓠᒲᓗᓍᓎᓡ"), typeof(int), -1));
		}

		// Token: 0x06001C87 RID: 7303 RVA: 0x000B56D6 File Offset: 0x000B38D6
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			info.AddValue(global::a.a("ᒻᓘᓠᒲᓗᓍᓎᓡ"), this.a.RowIndex);
		}

		// Token: 0x04000BEF RID: 3055
		private UICommandBar a;
	}
}
