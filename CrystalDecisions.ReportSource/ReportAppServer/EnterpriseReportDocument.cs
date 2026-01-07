using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Runtime.Serialization;
using System.Security.Permissions;
using CrystalDecisions.ReportAppServer.ClientDoc;
using CrystalDecisions.ReportAppServer.CommLayer;
using CrystalDecisions.ReportAppServer.Controllers;
using CrystalDecisions.ReportAppServer.DataDefModel;
using CrystalDecisions.ReportAppServer.ReportDefModel;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace CrystalDecisions.ReportAppServer
{
	// Token: 0x02000018 RID: 24
	[ToolboxBitmap(typeof(ServerFileReport), "report.bmp")]
	[TypeConverter(typeof(ExpandableObjectConverter))]
	[DesignerCategory("Component")]
	[Serializable]
	public class EnterpriseReportDocument : Component, ReportClientDocument, ISCDReportClientDocument, ISCDClientDocument, _ISCDClientDocumentEvents_Event, ISerializable, ICustomTypeDescriptor, ICloneable
	{
		// Token: 0x060000D8 RID: 216 RVA: 0x00006624 File Offset: 0x00005624
		public static ReportClientDocument CreateRptDoc()
		{
			throw new NotSupportedException();
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00006638 File Offset: 0x00005638
		public static string GetDefaultReportAppServer()
		{
			throw new NotSupportedException();
		}

		// Token: 0x060000DA RID: 218 RVA: 0x0000664B File Offset: 0x0000564B
		public EnterpriseReportDocument()
		{
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00006664 File Offset: 0x00005664
		public EnterpriseReportDocument(EnterpriseReportDocument entRptDoc)
		{
			if (entRptDoc == null)
			{
			}
			throw new NotSupportedException();
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00006696 File Offset: 0x00005696
		public EnterpriseReportDocument(SerializationInfo info, StreamingContext context) : this()
		{
			throw new NotSupportedException();
		}

		// Token: 0x060000DD RID: 221 RVA: 0x000066A5 File Offset: 0x000056A5
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void EnsureDocumentIsOpened()
		{
			throw new NotSupportedException();
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x060000DE RID: 222 RVA: 0x000066B0 File Offset: 0x000056B0
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public bool IsEnterpriseManagedDoc
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x060000DF RID: 223 RVA: 0x000066C3 File Offset: 0x000056C3
		protected void DoEnterpriseLogon()
		{
			throw new NotSupportedException();
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x060000E0 RID: 224 RVA: 0x000066CC File Offset: 0x000056CC
		// (set) Token: 0x060000E1 RID: 225 RVA: 0x000066DF File Offset: 0x000056DF
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[ReportSourceSysDescription("IDS_ENTRPT_LOGONINFO")]
		[Browsable(true)]
		[ReportSourceSysCategory("IDS_CATEGORY_REPORT")]
		public virtual EnterpriseLogonInfo LogonInfo
		{
			get
			{
				throw new NotSupportedException();
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x060000E2 RID: 226 RVA: 0x000066E8 File Offset: 0x000056E8
		// (set) Token: 0x060000E3 RID: 227 RVA: 0x000066FB File Offset: 0x000056FB
		[Browsable(true)]
		[ReportSourceSysCategory("IDS_CATEGORY_REPORT")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[Editor(typeof(DocumentUriEditor), typeof(UITypeEditor))]
		[ReportSourceSysDescription("IDS_ENTRPT_DOCUMENTURI")]
		public virtual string DocumentUri
		{
			get
			{
				throw new NotSupportedException();
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x060000E4 RID: 228 RVA: 0x00006704 File Offset: 0x00005704
		// (set) Token: 0x060000E5 RID: 229 RVA: 0x00006717 File Offset: 0x00005717
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		public virtual bool UriIsUserEditable
		{
			get
			{
				throw new NotSupportedException();
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x060000E6 RID: 230 RVA: 0x00006720 File Offset: 0x00005720
		// (set) Token: 0x060000E7 RID: 231 RVA: 0x00006733 File Offset: 0x00005733
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual bool AutoClose
		{
			get
			{
				throw new NotSupportedException();
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x060000E8 RID: 232 RVA: 0x0000673C File Offset: 0x0000573C
		// (set) Token: 0x060000E9 RID: 233 RVA: 0x0000674F File Offset: 0x0000574F
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual int CubeBuilderType
		{
			get
			{
				throw new NotSupportedException();
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x060000EA RID: 234 RVA: 0x00006758 File Offset: 0x00005758
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual object CubeDefController
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060000EB RID: 235 RVA: 0x0000676C File Offset: 0x0000576C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual CustomFunctionController CustomFunctionController
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060000EC RID: 236 RVA: 0x00006780 File Offset: 0x00005780
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual Database Database
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060000ED RID: 237 RVA: 0x00006794 File Offset: 0x00005794
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual DatabaseController DatabaseController
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060000EE RID: 238 RVA: 0x000067A8 File Offset: 0x000057A8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual DataDefController DataDefController
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060000EF RID: 239 RVA: 0x000067BC File Offset: 0x000057BC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual DataDefinition DataDefinition
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060000F0 RID: 240 RVA: 0x000067D0 File Offset: 0x000057D0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual string DisplayName
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060000F1 RID: 241 RVA: 0x000067E4 File Offset: 0x000057E4
		// (set) Token: 0x060000F2 RID: 242 RVA: 0x000067F7 File Offset: 0x000057F7
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual int DocumentWindow
		{
			get
			{
				throw new NotSupportedException();
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x00006800 File Offset: 0x00005800
		// (set) Token: 0x060000F4 RID: 244 RVA: 0x00006813 File Offset: 0x00005813
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual object EnterpriseSession
		{
			get
			{
				throw new NotSupportedException();
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000F5 RID: 245 RVA: 0x0000681C File Offset: 0x0000581C
		// (set) Token: 0x060000F6 RID: 246 RVA: 0x0000682F File Offset: 0x0000582F
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual ErrorReporter ErrorReporter
		{
			get
			{
				throw new NotSupportedException();
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000F7 RID: 247 RVA: 0x00006838 File Offset: 0x00005838
		// (set) Token: 0x060000F8 RID: 248 RVA: 0x0000684B File Offset: 0x0000584B
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual bool HasUI
		{
			get
			{
				throw new NotSupportedException();
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000F9 RID: 249 RVA: 0x00006854 File Offset: 0x00005854
		// (set) Token: 0x060000FA RID: 250 RVA: 0x00006867 File Offset: 0x00005867
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual bool IsModified
		{
			get
			{
				throw new NotSupportedException();
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000FB RID: 251 RVA: 0x00006870 File Offset: 0x00005870
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual bool IsOpen
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000FC RID: 252 RVA: 0x00006884 File Offset: 0x00005884
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual bool IsReadOnly
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000FD RID: 253 RVA: 0x00006898 File Offset: 0x00005898
		// (set) Token: 0x060000FE RID: 254 RVA: 0x000068AB File Offset: 0x000058AB
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual CeLocale LocaleID
		{
			get
			{
				throw new NotSupportedException();
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000FF RID: 255 RVA: 0x000068B4 File Offset: 0x000058B4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual int MajorVersion
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000100 RID: 256 RVA: 0x000068C8 File Offset: 0x000058C8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual int MinorVersion
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000101 RID: 257 RVA: 0x000068DC File Offset: 0x000058DC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual string Path
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000102 RID: 258 RVA: 0x000068F0 File Offset: 0x000058F0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual PrintOutputController PrintOutputController
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000103 RID: 259 RVA: 0x00006904 File Offset: 0x00005904
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual CdProcessingStateEnum ProcessingState
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000104 RID: 260 RVA: 0x00006918 File Offset: 0x00005918
		// (set) Token: 0x06000105 RID: 261 RVA: 0x0000692B File Offset: 0x0000592B
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual ISTextWriter RecordingOutputFile
		{
			get
			{
				throw new NotSupportedException();
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000106 RID: 262 RVA: 0x00006934 File Offset: 0x00005934
		// (set) Token: 0x06000107 RID: 263 RVA: 0x00006947 File Offset: 0x00005947
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[ReportSourceSysDescription("IDS_ENTRPT_RPTAPPSERVER")]
		[Browsable(true)]
		[ReportSourceSysCategory("IDS_CATEGORY_REPORT")]
		public virtual string ReportAppServer
		{
			get
			{
				throw new NotSupportedException();
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000108 RID: 264 RVA: 0x00006950 File Offset: 0x00005950
		// (set) Token: 0x06000109 RID: 265 RVA: 0x00006963 File Offset: 0x00005963
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual ReportAppSession ReportAppSession
		{
			get
			{
				throw new NotSupportedException();
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x0600010A RID: 266 RVA: 0x0000696C File Offset: 0x0000596C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual ReportDefController2 ReportDefController
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x0600010B RID: 267 RVA: 0x00006980 File Offset: 0x00005980
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual ReportDefinition ReportDefinition
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x0600010C RID: 268 RVA: 0x00006994 File Offset: 0x00005994
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual ReportDocument ReportDocument
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x0600010D RID: 269 RVA: 0x000069A8 File Offset: 0x000059A8
		// (set) Token: 0x0600010E RID: 270 RVA: 0x000069BB File Offset: 0x000059BB
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual ReportOptions ReportOptions
		{
			get
			{
				throw new NotSupportedException();
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x0600010F RID: 271 RVA: 0x000069C4 File Offset: 0x000059C4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual ReportSource ReportSource
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000110 RID: 272 RVA: 0x000069D8 File Offset: 0x000059D8
		// (set) Token: 0x06000111 RID: 273 RVA: 0x000069EB File Offset: 0x000059EB
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual RepositoryLogonInfo RepositoryLogonInfo
		{
			get
			{
				throw new NotSupportedException();
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000112 RID: 274 RVA: 0x000069F4 File Offset: 0x000059F4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual RowsetController RowsetController
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000113 RID: 275 RVA: 0x00006A08 File Offset: 0x00005A08
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual SearchController SearchController
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000114 RID: 276 RVA: 0x00006A1C File Offset: 0x00005A1C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual SubreportController SubreportController
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000115 RID: 277 RVA: 0x00006A30 File Offset: 0x00005A30
		// (set) Token: 0x06000116 RID: 278 RVA: 0x00006A43 File Offset: 0x00005A43
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual SummaryInfo SummaryInfo
		{
			get
			{
				throw new NotSupportedException();
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000117 RID: 279 RVA: 0x00006A4C File Offset: 0x00005A4C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual PropertyBag UID
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000118 RID: 280 RVA: 0x00006A60 File Offset: 0x00005A60
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual object UndoManager
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00006A73 File Offset: 0x00005A73
		public virtual void BuildCube()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600011A RID: 282 RVA: 0x00006A7B File Offset: 0x00005A7B
		public virtual void CancelProcessing()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00006A83 File Offset: 0x00005A83
		[DummyPermission(SecurityAction.Demand)]
		public virtual void Close()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00006A8B File Offset: 0x00005A8B
		public virtual void FlushRequests()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600011D RID: 285 RVA: 0x00006A94 File Offset: 0x00005A94
		public virtual FormulaFunctionCatalog GetFormulaFunctionCatalog()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600011E RID: 286 RVA: 0x00006AA8 File Offset: 0x00005AA8
		public virtual SQLFunctionCatalog GetSQLFunctionCatalog()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600011F RID: 287 RVA: 0x00006ABB File Offset: 0x00005ABB
		public virtual void New()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000120 RID: 288 RVA: 0x00006AC3 File Offset: 0x00005AC3
		[EditorBrowsable(EditorBrowsableState.Never)]
		public virtual void Open(ref object DocumentPath, int Options)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000121 RID: 289 RVA: 0x00006ACC File Offset: 0x00005ACC
		public void Open(string sDocumentPath, int Options)
		{
			if (sDocumentPath == null)
			{
			}
			if (Options == 0)
			{
			}
			throw new NotSupportedException();
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00006AF9 File Offset: 0x00005AF9
		public virtual void PlayBackRequests(string bsFilePath, string bsLogFilePath)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00006B01 File Offset: 0x00005B01
		public virtual void Redo()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000124 RID: 292 RVA: 0x00006B09 File Offset: 0x00005B09
		public virtual void reserved1()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00006B11 File Offset: 0x00005B11
		public virtual void reserved2()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000126 RID: 294 RVA: 0x00006B19 File Offset: 0x00005B19
		public virtual void reserved3()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00006B21 File Offset: 0x00005B21
		public virtual void reserved4()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000128 RID: 296 RVA: 0x00006B29 File Offset: 0x00005B29
		public virtual void reserved5()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00006B31 File Offset: 0x00005B31
		public virtual void reserved6()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600012A RID: 298 RVA: 0x00006B39 File Offset: 0x00005B39
		public virtual void reserved7()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600012B RID: 299 RVA: 0x00006B41 File Offset: 0x00005B41
		public virtual void reserved8()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600012C RID: 300 RVA: 0x00006B49 File Offset: 0x00005B49
		public virtual void reserved9()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600012D RID: 301 RVA: 0x00006B51 File Offset: 0x00005B51
		public virtual void Save()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600012E RID: 302 RVA: 0x00006B59 File Offset: 0x00005B59
		[EditorBrowsable(EditorBrowsableState.Never)]
		public virtual void SaveAs(string DisplayName, ref object ParentFolderPath, int Options)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600012F RID: 303 RVA: 0x00006B64 File Offset: 0x00005B64
		public void SaveAs(string DisplayName, string ParentFolderPath, int Options)
		{
			if (DisplayName == null)
			{
			}
			if (ParentFolderPath == null)
			{
			}
			if (Options == 0)
			{
			}
			throw new NotSupportedException();
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00006B9E File Offset: 0x00005B9E
		public virtual void Undo()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00006BA6 File Offset: 0x00005BA6
		public virtual void VerifyDatabase()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00006BAE File Offset: 0x00005BAE
		public virtual void RefreshReportDocument()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00006BB8 File Offset: 0x00005BB8
		public virtual void ModifyReportOptions(ReportOptions newVal)
		{
			if (newVal == null)
			{
			}
			throw new NotSupportedException();
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00006BD8 File Offset: 0x00005BD8
		public virtual void ModifySummaryInfo(SummaryInfo newVal)
		{
			if (newVal == null)
			{
			}
			throw new NotSupportedException();
		}

		// Token: 0x06000135 RID: 309 RVA: 0x00006BF8 File Offset: 0x00005BF8
		public virtual Strings QuerySubreportNames()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000136 RID: 310 RVA: 0x00006C0C File Offset: 0x00005C0C
		public virtual Subreport get_Subreport(string name)
		{
			if (name == null)
			{
			}
			throw new NotSupportedException();
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000137 RID: 311 RVA: 0x00006C2C File Offset: 0x00005C2C
		// (remove) Token: 0x06000138 RID: 312 RVA: 0x00006C34 File Offset: 0x00005C34
		public virtual event _ISCDClientDocumentEvents_OnClosedEventHandler OnClosed
		{
			add
			{
				throw new NotSupportedException();
			}
			remove
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000139 RID: 313 RVA: 0x00006C3C File Offset: 0x00005C3C
		// (remove) Token: 0x0600013A RID: 314 RVA: 0x00006C44 File Offset: 0x00005C44
		public virtual event _ISCDClientDocumentEvents_OnClosingEventHandler OnClosing
		{
			add
			{
				throw new NotSupportedException();
			}
			remove
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x0600013B RID: 315 RVA: 0x00006C4C File Offset: 0x00005C4C
		// (remove) Token: 0x0600013C RID: 316 RVA: 0x00006C54 File Offset: 0x00005C54
		public virtual event _ISCDClientDocumentEvents_OnPropertyChangedEventHandler OnPropertyChanged
		{
			add
			{
				throw new NotSupportedException();
			}
			remove
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x0600013D RID: 317 RVA: 0x00006C5C File Offset: 0x00005C5C
		// (remove) Token: 0x0600013E RID: 318 RVA: 0x00006C64 File Offset: 0x00005C64
		public virtual event _ISCDClientDocumentEvents_OnPropertyChangingEventHandler OnPropertyChanging
		{
			add
			{
				throw new NotSupportedException();
			}
			remove
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x0600013F RID: 319 RVA: 0x00006C6C File Offset: 0x00005C6C
		// (remove) Token: 0x06000140 RID: 320 RVA: 0x00006C74 File Offset: 0x00005C74
		public virtual event _ISCDClientDocumentEvents_OnSavedEventHandler OnSaved
		{
			add
			{
				throw new NotSupportedException();
			}
			remove
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x06000141 RID: 321 RVA: 0x00006C7C File Offset: 0x00005C7C
		// (remove) Token: 0x06000142 RID: 322 RVA: 0x00006C84 File Offset: 0x00005C84
		public virtual event _ISCDClientDocumentEvents_OnSavingEventHandler OnSaving
		{
			add
			{
				throw new NotSupportedException();
			}
			remove
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x06000143 RID: 323 RVA: 0x00006C8C File Offset: 0x00005C8C
		// (remove) Token: 0x06000144 RID: 324 RVA: 0x00006C94 File Offset: 0x00005C94
		public virtual event _ISCDClientDocumentEvents_PreClosingEventHandler PreClosing
		{
			add
			{
				throw new NotSupportedException();
			}
			remove
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x06000145 RID: 325 RVA: 0x00006C9C File Offset: 0x00005C9C
		// (remove) Token: 0x06000146 RID: 326 RVA: 0x00006CA4 File Offset: 0x00005CA4
		public virtual event _ISCDClientDocumentEvents_PreSavingEventHandler PreSaving
		{
			add
			{
				throw new NotSupportedException();
			}
			remove
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x06000147 RID: 327 RVA: 0x00006CAC File Offset: 0x00005CAC
		protected void ConnectEventRelay()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000148 RID: 328 RVA: 0x00006CB4 File Offset: 0x00005CB4
		protected void DisconnectEventRelay()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000149 RID: 329 RVA: 0x00006CBC File Offset: 0x00005CBC
		public virtual AttributeCollection GetAttributes()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600014A RID: 330 RVA: 0x00006CD0 File Offset: 0x00005CD0
		public virtual string GetClassName()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600014B RID: 331 RVA: 0x00006CE4 File Offset: 0x00005CE4
		public virtual string GetComponentName()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600014C RID: 332 RVA: 0x00006CF8 File Offset: 0x00005CF8
		public virtual TypeConverter GetConverter()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600014D RID: 333 RVA: 0x00006D0C File Offset: 0x00005D0C
		public virtual EventDescriptor GetDefaultEvent()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600014E RID: 334 RVA: 0x00006D20 File Offset: 0x00005D20
		public virtual PropertyDescriptor GetDefaultProperty()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600014F RID: 335 RVA: 0x00006D34 File Offset: 0x00005D34
		public virtual object GetEditor(Type editorBaseType)
		{
			if (editorBaseType == null)
			{
			}
			throw new NotSupportedException();
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00006D54 File Offset: 0x00005D54
		public virtual EventDescriptorCollection GetEvents()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000151 RID: 337 RVA: 0x00006D68 File Offset: 0x00005D68
		public virtual EventDescriptorCollection GetEvents(Attribute[] attributes)
		{
			if (attributes == null)
			{
			}
			throw new NotSupportedException();
		}

		// Token: 0x06000152 RID: 338 RVA: 0x00006D88 File Offset: 0x00005D88
		public virtual PropertyDescriptorCollection GetProperties()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000153 RID: 339 RVA: 0x00006D9C File Offset: 0x00005D9C
		public virtual PropertyDescriptorCollection GetProperties(Attribute[] attributes)
		{
			if (attributes == null)
			{
			}
			throw new NotSupportedException();
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00006DBC File Offset: 0x00005DBC
		public virtual object GetPropertyOwner(PropertyDescriptor pd)
		{
			if (pd == null)
			{
			}
			throw new NotSupportedException();
		}

		// Token: 0x06000155 RID: 341 RVA: 0x00006DDC File Offset: 0x00005DDC
		public virtual object Clone()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000156 RID: 342 RVA: 0x00006DF0 File Offset: 0x00005DF0
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
			}
			context.GetType();
			throw new NotSupportedException();
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000157 RID: 343 RVA: 0x00006E1C File Offset: 0x00005E1C
		// (set) Token: 0x06000158 RID: 344 RVA: 0x00006E30 File Offset: 0x00005E30
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public ReportClientDocument InnerClientDocument
		{
			get
			{
				throw new NotSupportedException();
			}
			set
			{
				if (value == null)
				{
				}
				throw new NotSupportedException();
			}
		}

		// Token: 0x06000159 RID: 345 RVA: 0x00006E50 File Offset: 0x00005E50
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		protected void Serialize(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
			}
			context.GetType();
			throw new NotSupportedException();
		}

		// Token: 0x0600015A RID: 346 RVA: 0x00006E7C File Offset: 0x00005E7C
		protected void Deserialize(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
			}
			context.GetType();
			throw new NotSupportedException();
		}

		// Token: 0x04000052 RID: 82
		protected const string TAG_ENTRPTDOC_RPTCLIENTDOC = "ENTRPTDOC_RPTCLIENTDOC";

		// Token: 0x04000053 RID: 83
		protected static readonly string TAG_ENTRPTDOC_DOCUMENTURI = "ENTRPTDOC_DOCUMENTURI";

		// Token: 0x04000054 RID: 84
		protected static readonly string TAG_ENTRPTDOC_REPORTAPPSERVER = "ENTRPTDOC_REPORTAPPSERVER";

		// Token: 0x04000055 RID: 85
		protected static readonly string TAG_ENTRPTDOC_LOGONINFO = "ENTRPTDOC_LOGONINFO";

		// Token: 0x04000056 RID: 86
		protected static readonly string TAG_ENTRPTDOC_URIISUSEREDITABLE = "ENTRPTDOC_URIISUSEREDITABLE";

		// Token: 0x04000057 RID: 87
		protected static readonly object EventOnClosed = new object();

		// Token: 0x04000058 RID: 88
		protected static readonly object EventOnClosing = new object();

		// Token: 0x04000059 RID: 89
		protected static readonly object EventOnPropertyChanged = new object();

		// Token: 0x0400005A RID: 90
		protected static readonly object EventOnPropertyChanging = new object();

		// Token: 0x0400005B RID: 91
		protected static readonly object EventOnSaved = new object();

		// Token: 0x0400005C RID: 92
		protected static readonly object EventOnSaving = new object();

		// Token: 0x0400005D RID: 93
		protected static readonly object EventPreClosing = new object();

		// Token: 0x0400005E RID: 94
		protected static readonly object EventPreSaving = new object();

		// Token: 0x0400005F RID: 95
		protected EventHandlerList m_Events = new EventHandlerList();
	}
}
