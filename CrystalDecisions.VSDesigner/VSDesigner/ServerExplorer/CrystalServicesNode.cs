using System;
using System.Drawing;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.VSDesigner.ServerExplorer;

namespace CrystalDecisions.VSDesigner.ServerExplorer
{
	// Token: 0x02000016 RID: 22
	[UserContext("serveritem", "crystalservices")]
	[Serializable]
	internal class CrystalServicesNode : Node, ISerializable
	{
		// Token: 0x060000AD RID: 173 RVA: 0x00005CD4 File Offset: 0x00004CD4
		public CrystalServicesNode()
		{
			this.Init();
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00005CFB File Offset: 0x00004CFB
		public CrystalServicesNode(SerializationInfo info, StreamingContext context)
		{
			this.Init();
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00005D22 File Offset: 0x00004D22
		protected void Init()
		{
			this.m_icon = new Icon(base.GetType(), "crpe.ico").ToBitmap();
			this.m_sLabel = VSShellSys.GetString("IDS_SERVEREXPLORER_ROOT_WHIDBEY");
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x060000B0 RID: 176 RVA: 0x00005D50 File Offset: 0x00004D50
		public override Image Icon
		{
			get
			{
				return this.m_icon;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x060000B1 RID: 177 RVA: 0x00005D68 File Offset: 0x00004D68
		// (set) Token: 0x060000B2 RID: 178 RVA: 0x00005D80 File Offset: 0x00004D80
		public override string Label
		{
			get
			{
				return this.m_sLabel;
			}
			set
			{
				this.m_sLabel = value;
			}
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00005D8C File Offset: 0x00004D8C
		public override int CompareUnique(Node node)
		{
			int result;
			if (node.GetType() == base.GetType())
			{
				result = 0;
			}
			else
			{
				result = -1;
			}
			return result;
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00005DBC File Offset: 0x00004DBC
		public override Node[] CreateChildren()
		{
			if (this.m_childNodes == null)
			{
				this.m_childNodes = new Node[]
				{
					new CrystalEnterpriseNode()
				};
			}
			return this.m_childNodes;
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00005DFC File Offset: 0x00004DFC
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x04000128 RID: 296
		public static readonly Type parentType = typeof(ServerNode);

		// Token: 0x04000129 RID: 297
		protected Image m_icon = null;

		// Token: 0x0400012A RID: 298
		protected string m_sLabel = null;

		// Token: 0x0400012B RID: 299
		protected Node[] m_childNodes = null;
	}
}
