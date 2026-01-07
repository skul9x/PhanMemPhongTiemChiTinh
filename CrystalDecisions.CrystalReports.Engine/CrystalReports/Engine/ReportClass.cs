using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Text;
using System.Web;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000049 RID: 73
	[ToolboxBitmap(typeof(ReportDocument), "ReportDocument.bmp")]
	[CLSCompliant(true)]
	public class ReportClass : ReportDocument
	{
		// Token: 0x060002B7 RID: 695 RVA: 0x0000D7DE File Offset: 0x0000C7DE
		public ReportClass()
		{
			this.m_sTempFilenameArray = new ArrayList();
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x0000D7FC File Offset: 0x0000C7FC
		~ReportClass()
		{
			this.Dispose(false);
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x060002B9 RID: 697 RVA: 0x0000D830 File Offset: 0x0000C830
		// (set) Token: 0x060002BA RID: 698 RVA: 0x0000D843 File Offset: 0x0000C843
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual string ResourceName
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x060002BB RID: 699 RVA: 0x0000D848 File Offset: 0x0000C848
		// (set) Token: 0x060002BC RID: 700 RVA: 0x0000D85B File Offset: 0x0000C85B
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual bool NewGenerator
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x060002BD RID: 701 RVA: 0x0000D860 File Offset: 0x0000C860
		// (set) Token: 0x060002BE RID: 702 RVA: 0x0000D873 File Offset: 0x0000C873
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual string FullResourceName
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x060002BF RID: 703 RVA: 0x0000D878 File Offset: 0x0000C878
		private Stream GetManifestResourceStreamHelper()
		{
			Type type = base.GetType();
			Stream manifestResourceStream;
			if (this.NewGenerator)
			{
				manifestResourceStream = type.Module.Assembly.GetManifestResourceStream(this.FullResourceName);
			}
			else
			{
				manifestResourceStream = type.Module.Assembly.GetManifestResourceStream(type, this.ResourceName);
			}
			return manifestResourceStream;
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x0000D8D0 File Offset: 0x0000C8D0
		private string GetPhysicalMappedPath(string mappath)
		{
			string text = string.Empty;
			try
			{
				text = HttpContext.Current.Server.MapPath(mappath);
				if (!File.Exists(text))
				{
					text = string.Empty;
				}
			}
			catch
			{
			}
			if (text.Length == 0)
			{
				if (File.Exists(mappath))
				{
					text = mappath;
				}
			}
			return text;
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x0000D948 File Offset: 0x0000C948
		public virtual void Load()
		{
			this.Load(null, OpenReportMethod.OpenReportByTempCopy, 0);
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x0000D958 File Offset: 0x0000C958
		protected override void Load(string reportName, OpenReportMethod openMethod, short parentJob)
		{
			if (this.FileName != null && this.FileName.Length > 0)
			{
				base.Load(this.FileName, openMethod, parentJob);
			}
			else
			{
				Type type = base.GetType();
				Stream stream = this.GetManifestResourceStreamHelper();
				if (stream == null && HttpContext.Current != null)
				{
					string path = HttpContext.Current.Server.MapPath(null);
					string text = string.Empty;
					if (ReportDocument.ReportMapping != null)
					{
						string text2 = ReportDocument.ReportMapping[type.ToString()] as string;
						if (text2 != null && text2.Length > 0)
						{
							text = this.GetPhysicalMappedPath(text2);
						}
						else
						{
							text2 = (ReportDocument.ReportMapping[this.ResourceName] as string);
							if (text2 != null && text2.Length > 0)
							{
								text = this.GetPhysicalMappedPath(text2);
							}
						}
					}
					if (text.Length == 0)
					{
						stream = this.GetManifestResourceStreamHelper();
					}
					if (stream == null)
					{
						if (text.Length == 0)
						{
							string path2 = string.Empty;
							if (type.Namespace != null)
							{
								path2 = type.Namespace.Replace('.', Path.DirectorySeparatorChar);
							}
							text = Path.Combine(path2, this.ResourceName);
							while (text.Length > 0 && !File.Exists(Path.Combine(path, text)))
							{
								int num = text.IndexOf(Path.DirectorySeparatorChar);
								if (num < 0)
								{
									text = string.Empty;
								}
								else
								{
									text = text.Substring(num + 1);
								}
							}
							if (text.Length > 0)
							{
								text = Path.Combine(path, text);
							}
						}
						if (text.Length > 0)
						{
							stream = new FileStream(text, FileMode.Open, FileAccess.Read, FileShare.Read);
						}
					}
				}
				if (stream == null)
				{
					ExceptionThrower.ThrowEngineException("IDS_ERROR_REPORTNOTINMANIFESTRESOURCES", EngineExceptionErrorID.LoadingReportFailed);
				}
				string tempPath = Path.GetTempPath();
				Guid guid = Guid.NewGuid();
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("temp_");
				stringBuilder.Append(guid.ToString());
				stringBuilder.Append(".rpt");
				this.TempFilename = Path.Combine(tempPath, stringBuilder.ToString());
				this.m_sTempFilenameArray.Add(this.TempFilename);
				FileStream fileStream = new FileStream(this.TempFilename, FileMode.Create, FileAccess.Write, FileShare.None);
				byte[] array = new byte[4096];
				int num2;
				do
				{
					num2 = stream.Read(array, 0, 4096);
					if (num2 <= 0)
					{
						break;
					}
					fileStream.Write(array, 0, array.Length);
				}
				while (num2 > 0);
				stream.Close();
				fileStream.Close();
				base.Load(this.TempFilename, openMethod, parentJob);
			}
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x060002C3 RID: 707 RVA: 0x0000DC74 File Offset: 0x0000CC74
		// (set) Token: 0x060002C4 RID: 708 RVA: 0x0000DC8C File Offset: 0x0000CC8C
		[DefaultValue("")]
		protected string TempFilename
		{
			get
			{
				return this.m_sTempFilename;
			}
			set
			{
				this.m_sTempFilename = value;
			}
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x0000DC98 File Offset: 0x0000CC98
		protected override void Dispose(bool bDisposeManaged)
		{
			try
			{
				base.Dispose(bDisposeManaged);
			}
			catch
			{
			}
			for (int i = 0; i < this.m_sTempFilenameArray.Count; i++)
			{
				string path = this.m_sTempFilenameArray[i].ToString();
				if (File.Exists(path))
				{
					File.Delete(path);
				}
			}
			this.m_sTempFilenameArray.Clear();
			this.TempFilename = string.Empty;
			GC.SuppressFinalize(this);
		}

		// Token: 0x040000DC RID: 220
		protected string m_sTempFilename;

		// Token: 0x040000DD RID: 221
		private ArrayList m_sTempFilenameArray = null;
	}
}
