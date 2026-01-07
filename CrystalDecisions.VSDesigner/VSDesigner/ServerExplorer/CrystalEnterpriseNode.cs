using System;
using System.Drawing;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Windows.Forms.Design;
using CrystalDecisions.Shared;
using Microsoft.VSDesigner.ServerExplorer;

namespace CrystalDecisions.VSDesigner.ServerExplorer
{
	// Token: 0x02000015 RID: 21
	[UserContext("serveritem", "crystalservices")]
	[Serializable]
	internal class CrystalEnterpriseNode : EnterpriseContainerNode
	{
		// Token: 0x060000A4 RID: 164 RVA: 0x00005B95 File Offset: 0x00004B95
		public CrystalEnterpriseNode()
		{
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00005BA0 File Offset: 0x00004BA0
		public CrystalEnterpriseNode(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00005BAD File Offset: 0x00004BAD
		protected override void Init()
		{
			base.Init();
			this.m_icon = CrystalEnterpriseNode.sm_CrystalEnterpriseIcon;
			base.Label = VSShellSys.GetString("IDS_SERVEREXPLORER_CRYSTALENTERPRISE");
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00005BD4 File Offset: 0x00004BD4
		public override void SetNodeSite(INodeSite nodeSite)
		{
			base.SetNodeSite(nodeSite);
			if (nodeSite != null)
			{
				string machineName = nodeSite.GetMachineName();
				EnterpriseReport enterpriseObjectInfo = this.EnterpriseObjectInfo;
				if (enterpriseObjectInfo.WebConnector.Length == 0)
				{
					enterpriseObjectInfo.WebConnector = machineName;
				}
				if (enterpriseObjectInfo.CmsServer.Length == 0)
				{
					enterpriseObjectInfo.CmsServer = machineName;
				}
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x060000A8 RID: 168 RVA: 0x00005C40 File Offset: 0x00004C40
		public override bool ShowFavoritesFolder
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00005C54 File Offset: 0x00004C54
		public override ContextMenuItem[] GetContextMenuItems()
		{
			return new ContextMenuItem[0];
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00005C6C File Offset: 0x00004C6C
		public override Node[] CreateChildren()
		{
			EnterpriseNoConnectivityDialog form = new EnterpriseNoConnectivityDialog();
			IUIService iuiservice = (IUIService)this.GetNodeSite().GetService(typeof(IUIService));
			iuiservice.ShowDialog(form);
			return null;
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00005CA8 File Offset: 0x00004CA8
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.GetObjectData(info, context);
		}

		// Token: 0x04000127 RID: 295
		protected static Image sm_CrystalEnterpriseIcon = new Icon(typeof(CrystalEnterpriseNode), "crystalenterprise.ico").ToBitmap();
	}
}
