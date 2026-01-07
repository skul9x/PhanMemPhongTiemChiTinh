using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;

namespace System.Data.SQLite
{
	// Token: 0x0200002A RID: 42
	[DebuggerNonUserCode]
	internal class SR
	{
		// Token: 0x060002A1 RID: 673 RVA: 0x000B1E4A File Offset: 0x000AD24A
		internal SR()
		{
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060002A2 RID: 674 RVA: 0x000B1E54 File Offset: 0x000AD254
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static ResourceManager ResourceManager
		{
			get
			{
				if (object.ReferenceEquals(SR.resourceMan, null))
				{
					ResourceManager resourceManager = new ResourceManager("System.Data.SQLite.SR", typeof(SR).Assembly);
					SR.resourceMan = resourceManager;
				}
				return SR.resourceMan;
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060002A3 RID: 675 RVA: 0x000B1E93 File Offset: 0x000AD293
		// (set) Token: 0x060002A4 RID: 676 RVA: 0x000B1E9A File Offset: 0x000AD29A
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static CultureInfo Culture
		{
			get
			{
				return SR.resourceCulture;
			}
			set
			{
				SR.resourceCulture = value;
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060002A5 RID: 677 RVA: 0x000B1EA2 File Offset: 0x000AD2A2
		internal static string DataTypes
		{
			get
			{
				return SR.ResourceManager.GetString("DataTypes", SR.resourceCulture);
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060002A6 RID: 678 RVA: 0x000B1EB8 File Offset: 0x000AD2B8
		internal static string Keywords
		{
			get
			{
				return SR.ResourceManager.GetString("Keywords", SR.resourceCulture);
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060002A7 RID: 679 RVA: 0x000B1ECE File Offset: 0x000AD2CE
		internal static string MetaDataCollections
		{
			get
			{
				return SR.ResourceManager.GetString("MetaDataCollections", SR.resourceCulture);
			}
		}

		// Token: 0x040000AA RID: 170
		private static ResourceManager resourceMan;

		// Token: 0x040000AB RID: 171
		private static CultureInfo resourceCulture;
	}
}
