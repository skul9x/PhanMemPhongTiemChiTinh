using System;
using System.Collections;
using System.Drawing;
using System.Runtime.Serialization;
using System.Security.Permissions;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportAppServer;
using CrystalDecisions.Shared;
using Microsoft.VSDesigner.ServerExplorer;

namespace CrystalDecisions.VSDesigner.ServerExplorer
{
	// Token: 0x02000012 RID: 18
	[UserContext("serveritem", "crystalservices")]
	[Serializable]
	internal class EnterpriseContainerNode : ReportAppServerNodeBase, ISerializable, IEnterpriseNode, IReportAppServerNodeBase, ICloneable
	{
		// Token: 0x06000089 RID: 137 RVA: 0x000054D4 File Offset: 0x000044D4
		public EnterpriseContainerNode()
		{
			this.Init();
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00005550 File Offset: 0x00004550
		public EnterpriseContainerNode(SerializationInfo info, StreamingContext context)
		{
			this.Init();
			this.EnterpriseObjectInfo = new EnterpriseReport(info, context);
			this.EnterpriseUri = info.GetString(EnterpriseContainerNode.TAG_URI);
			this.IsInstance = info.GetBoolean(EnterpriseContainerNode.TAG_ISINSTANCE);
			this.UpBookmark = info.GetString(EnterpriseContainerNode.TAG_UPBOOKMARK);
			this.DownBookmark = info.GetString(EnterpriseContainerNode.TAG_DOWNBOOKMARK);
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00005620 File Offset: 0x00004620
		public virtual object Clone()
		{
			EnterpriseContainerNode enterpriseContainerNode = (EnterpriseContainerNode)Activator.CreateInstance(base.GetType());
			enterpriseContainerNode.m_icon = this.m_icon;
			enterpriseContainerNode.m_enterpriseObjectInfo = this.m_enterpriseObjectInfo;
			enterpriseContainerNode.m_sUri = this.m_sUri;
			enterpriseContainerNode.m_ReportDoc = this.m_ReportDoc;
			enterpriseContainerNode.m_bIsInstance = this.m_bIsInstance;
			enterpriseContainerNode.m_sUpBookmark = this.m_sUpBookmark;
			enterpriseContainerNode.m_sDownBookmark = this.m_sDownBookmark;
			enterpriseContainerNode.m_ePagingState = this.m_ePagingState;
			enterpriseContainerNode.m_PreviousBatchMenuItem = this.m_PreviousBatchMenuItem;
			enterpriseContainerNode.m_NextBatchMenuItem = this.m_NextBatchMenuItem;
			enterpriseContainerNode.m_CopyCUIDMenuItem = this.m_CopyCUIDMenuItem;
			return enterpriseContainerNode;
		}

		// Token: 0x0600008C RID: 140 RVA: 0x000056C8 File Offset: 0x000046C8
		protected virtual void Init()
		{
			this.m_icon = EnterpriseContainerNode.sm_ContainerIcon;
			this.EnterpriseObjectInfo.WebConnector = string.Empty;
			this.EnterpriseObjectInfo.Username = "Administrator";
			this.EnterpriseObjectInfo.Password = string.Empty;
			this.EnterpriseObjectInfo.AuthenticationType = "secEnterprise";
			this.EnterpriseObjectInfo.ObjectID = "0";
			this.EnterpriseObjectInfo.ObjectCUID = string.Empty;
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600008D RID: 141 RVA: 0x00005748 File Offset: 0x00004748
		public override Image Icon
		{
			get
			{
				return this.m_icon;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600008E RID: 142 RVA: 0x00005760 File Offset: 0x00004760
		// (set) Token: 0x0600008F RID: 143 RVA: 0x00005778 File Offset: 0x00004778
		public string UpBookmark
		{
			get
			{
				return this.m_sUpBookmark;
			}
			set
			{
				this.m_sUpBookmark = value;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000090 RID: 144 RVA: 0x00005784 File Offset: 0x00004784
		// (set) Token: 0x06000091 RID: 145 RVA: 0x0000579C File Offset: 0x0000479C
		public string DownBookmark
		{
			get
			{
				return this.m_sDownBookmark;
			}
			set
			{
				this.m_sDownBookmark = value;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000092 RID: 146 RVA: 0x000057A8 File Offset: 0x000047A8
		// (set) Token: 0x06000093 RID: 147 RVA: 0x000057C0 File Offset: 0x000047C0
		protected EnterpriseContainerNode.PagingState CurrentPagingState
		{
			get
			{
				return this.m_ePagingState;
			}
			set
			{
				this.m_ePagingState = value;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000094 RID: 148 RVA: 0x000057CC File Offset: 0x000047CC
		// (set) Token: 0x06000095 RID: 149 RVA: 0x000057E9 File Offset: 0x000047E9
		public override string Label
		{
			get
			{
				return this.EnterpriseObjectInfo.ObjectName;
			}
			set
			{
				this.EnterpriseObjectInfo.ObjectName = value;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000096 RID: 150 RVA: 0x000057FC File Offset: 0x000047FC
		// (set) Token: 0x06000097 RID: 151 RVA: 0x00005834 File Offset: 0x00004834
		public virtual EnterpriseReport EnterpriseObjectInfo
		{
			get
			{
				if (this.m_enterpriseObjectInfo == null)
				{
					this.m_enterpriseObjectInfo = new EnterpriseReport();
				}
				return this.m_enterpriseObjectInfo;
			}
			set
			{
				this.m_enterpriseObjectInfo = value;
				ReportDocument reportDocument = this.ReportDocument;
				reportDocument.EnterpriseLogonInfo = InternalEnterpriseLogonInfo.FromEnterpriseReport(this.m_enterpriseObjectInfo);
				reportDocument.EnterpriseLogonInfo.LogonToken = null;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000098 RID: 152 RVA: 0x00005870 File Offset: 0x00004870
		// (set) Token: 0x06000099 RID: 153 RVA: 0x00005888 File Offset: 0x00004888
		public virtual string EnterpriseUri
		{
			get
			{
				return this.m_sUri;
			}
			set
			{
				this.m_sUri = value;
				ReportDocument reportDocument = this.ReportDocument;
				reportDocument.FileName = this.EnterpriseUri;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600009A RID: 154 RVA: 0x000058B4 File Offset: 0x000048B4
		// (set) Token: 0x0600009B RID: 155 RVA: 0x000058CC File Offset: 0x000048CC
		public virtual bool IsInstance
		{
			get
			{
				return this.m_bIsInstance;
			}
			set
			{
				this.m_bIsInstance = value;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600009C RID: 156 RVA: 0x000058D8 File Offset: 0x000048D8
		public virtual bool ShowFavoritesFolder
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600009D RID: 157 RVA: 0x000058EC File Offset: 0x000048EC
		public override bool Equals(object obj)
		{
			EnterpriseContainerNode enterpriseContainerNode = obj as EnterpriseContainerNode;
			return enterpriseContainerNode != null && this.EnterpriseObjectInfo.Equals(enterpriseContainerNode.EnterpriseObjectInfo);
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00005928 File Offset: 0x00004928
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00005940 File Offset: 0x00004940
		public override int CompareUnique(Node node)
		{
			int result;
			if (this.Equals(node))
			{
				result = 0;
			}
			else
			{
				result = -1;
			}
			return result;
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00005968 File Offset: 0x00004968
		public override Node[] CreateChildren()
		{
			return null;
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x0000597C File Offset: 0x0000497C
		public override object GetBrowseComponent()
		{
			return null;
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00005990 File Offset: 0x00004990
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			this.EnterpriseObjectInfo.GetObjectData(info, context);
			info.AddValue(EnterpriseContainerNode.TAG_URI, this.EnterpriseUri);
			info.AddValue(EnterpriseContainerNode.TAG_ISINSTANCE, this.IsInstance);
			info.AddValue(EnterpriseContainerNode.TAG_UPBOOKMARK, this.UpBookmark);
			info.AddValue(EnterpriseContainerNode.TAG_DOWNBOOKMARK, this.DownBookmark);
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x000059F4 File Offset: 0x000049F4
		// Note: this type is marked as 'beforefieldinit'.
		static EnterpriseContainerNode()
		{
			string[,] array = new string[11, 2];
			array[0, 0] = "CrystalEnterprise.Folder";
			array[0, 1] = "CrystalDecisions.VSDesigner.ServerExplorer.EnterpriseFolderNode";
			array[1, 0] = "CrystalEnterprise.Report";
			array[1, 1] = "CrystalDecisions.VSDesigner.ServerExplorer.EnterpriseReportNode";
			array[2, 0] = "CrystalEnterprise.FavoritesFolder";
			array[2, 1] = "CrystalDecisions.VSDesigner.ServerExplorer.EnterpriseFavoritesFolderNode";
			array[3, 0] = "CrystalEnterprise.Excel";
			array[3, 1] = "CrystalDecisions.VSDesigner.ServerExplorer.EnterpriseExcelNode";
			array[4, 0] = "CrystalEnterprise.ObjectPackage";
			array[4, 1] = "CrystalDecisions.VSDesigner.ServerExplorer.EnterpriseObjectPackageNode";
			array[5, 0] = "CrystalEnterprise.Pdf";
			array[5, 1] = "CrystalDecisions.VSDesigner.ServerExplorer.EnterprisePdfNode";
			array[6, 0] = "CrystalEnterprise.Powerpoint";
			array[6, 1] = "CrystalDecisions.VSDesigner.ServerExplorer.EnterprisePowerpointNode";
			array[7, 0] = "CrystalEnterprise.Program";
			array[7, 1] = "CrystalDecisions.VSDesigner.ServerExplorer.EnterpriseProgramNode";
			array[8, 0] = "CrystalEnterprise.Rtf";
			array[8, 1] = "CrystalDecisions.VSDesigner.ServerExplorer.EnterpriseRtfNode";
			array[9, 0] = "CrystalEnterprise.Txt";
			array[9, 1] = "CrystalDecisions.VSDesigner.ServerExplorer.EnterpriseTxtNode";
			array[10, 0] = "CrystalEnterprise.Word";
			array[10, 1] = "CrystalDecisions.VSDesigner.ServerExplorer.EnterpriseWordNode";
			EnterpriseContainerNode.DefaultNodeTypes = array;
		}

		// Token: 0x040000FB RID: 251
		private const string RegistryKey = "Software\\Business Objects\\10.5\\VisualStudio\\Server Explorer";

		// Token: 0x040000FC RID: 252
		protected static readonly int ENTERPRISE_OBJECT_BATCH_SIZE = 100;

		// Token: 0x040000FD RID: 253
		protected static readonly string TAG_URI = "ENTERPRISE_URI";

		// Token: 0x040000FE RID: 254
		protected static readonly string TAG_ISINSTANCE = "IS_INSTANCE";

		// Token: 0x040000FF RID: 255
		protected static readonly string TAG_UPBOOKMARK = "ENT_UP_BOOKMARK";

		// Token: 0x04000100 RID: 256
		protected static readonly string TAG_DOWNBOOKMARK = "ENT_DOWN_BOOKMARK";

		// Token: 0x04000101 RID: 257
		protected static readonly string CEPROGID_FAVORITESFOLDER = "CrystalEnterprise.FavoritesFolder";

		// Token: 0x04000102 RID: 258
		protected static Hashtable sm_NodeInfo = null;

		// Token: 0x04000103 RID: 259
		protected static Hashtable sm_InstanceStatus = null;

		// Token: 0x04000104 RID: 260
		protected static Image sm_ContainerIcon = new Icon(typeof(EnterpriseContainerNode), "container.ico").ToBitmap();

		// Token: 0x04000105 RID: 261
		protected Image m_icon = null;

		// Token: 0x04000106 RID: 262
		protected EnterpriseReport m_enterpriseObjectInfo = null;

		// Token: 0x04000107 RID: 263
		protected string m_sUri = string.Empty;

		// Token: 0x04000108 RID: 264
		protected bool m_bIsInstance = false;

		// Token: 0x04000109 RID: 265
		protected string m_sUpBookmark = string.Empty;

		// Token: 0x0400010A RID: 266
		protected string m_sDownBookmark = string.Empty;

		// Token: 0x0400010B RID: 267
		protected EnterpriseContainerNode.PagingState m_ePagingState = EnterpriseContainerNode.PagingState.FirstBatch;

		// Token: 0x0400010C RID: 268
		protected ContextMenuItem m_PreviousBatchMenuItem = null;

		// Token: 0x0400010D RID: 269
		protected ContextMenuItem m_NextBatchMenuItem = null;

		// Token: 0x0400010E RID: 270
		protected ContextMenuItem m_CopyCUIDMenuItem = null;

		// Token: 0x0400010F RID: 271
		protected string m_sFindText = string.Empty;

		// Token: 0x04000110 RID: 272
		private static string[,] DefaultNodeTypes;

		// Token: 0x02000013 RID: 19
		private enum InstanceStatus
		{
			// Token: 0x04000112 RID: 274
			Active,
			// Token: 0x04000113 RID: 275
			Complete,
			// Token: 0x04000114 RID: 276
			Failed = 3,
			// Token: 0x04000115 RID: 277
			Loaded,
			// Token: 0x04000116 RID: 278
			Loading,
			// Token: 0x04000117 RID: 279
			NotResponding,
			// Token: 0x04000118 RID: 280
			OnHold,
			// Token: 0x04000119 RID: 281
			Paused,
			// Token: 0x0400011A RID: 282
			Scheduled,
			// Token: 0x0400011B RID: 283
			Error,
			// Token: 0x0400011C RID: 284
			Queued,
			// Token: 0x0400011D RID: 285
			RunToday,
			// Token: 0x0400011E RID: 286
			Terminated = 14,
			// Token: 0x0400011F RID: 287
			Terminating
		}

		// Token: 0x02000014 RID: 20
		protected enum PagingState
		{
			// Token: 0x04000121 RID: 289
			CurrentBatch,
			// Token: 0x04000122 RID: 290
			FirstBatch,
			// Token: 0x04000123 RID: 291
			PreviousBatch,
			// Token: 0x04000124 RID: 292
			NextBatch,
			// Token: 0x04000125 RID: 293
			LastBatch,
			// Token: 0x04000126 RID: 294
			Find
		}
	}
}
