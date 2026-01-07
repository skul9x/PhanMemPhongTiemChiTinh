using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace RicherTextBox.Properties
{
	// Token: 0x02000003 RID: 3
	[CompilerGenerated]
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
	[DebuggerNonUserCode]
	internal class Resources
	{
		// Token: 0x0600000C RID: 12 RVA: 0x0000263F File Offset: 0x0000083F
		internal Resources()
		{
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600000D RID: 13 RVA: 0x0000264C File Offset: 0x0000084C
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static ResourceManager ResourceManager
		{
			get
			{
				if (object.ReferenceEquals(Resources.resourceMan, null))
				{
					ResourceManager temp = new ResourceManager("RicherTextBox.Properties.Resources", typeof(Resources).Assembly);
					Resources.resourceMan = temp;
				}
				return Resources.resourceMan;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600000E RID: 14 RVA: 0x00002698 File Offset: 0x00000898
		// (set) Token: 0x0600000F RID: 15 RVA: 0x000026AF File Offset: 0x000008AF
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static CultureInfo Culture
		{
			get
			{
				return Resources.resourceCulture;
			}
			set
			{
				Resources.resourceCulture = value;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000010 RID: 16 RVA: 0x000026B8 File Offset: 0x000008B8
		internal static Bitmap AlignTableCellMiddleCenterHS
		{
			get
			{
				object obj = Resources.ResourceManager.GetObject("AlignTableCellMiddleCenterHS", Resources.resourceCulture);
				return (Bitmap)obj;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000011 RID: 17 RVA: 0x000026E8 File Offset: 0x000008E8
		internal static Bitmap AlignTableCellMiddleLeftJustHS
		{
			get
			{
				object obj = Resources.ResourceManager.GetObject("AlignTableCellMiddleLeftJustHS", Resources.resourceCulture);
				return (Bitmap)obj;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000012 RID: 18 RVA: 0x00002718 File Offset: 0x00000918
		internal static Bitmap AlignTableCellMiddleRightHS
		{
			get
			{
				object obj = Resources.ResourceManager.GetObject("AlignTableCellMiddleRightHS", Resources.resourceCulture);
				return (Bitmap)obj;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000013 RID: 19 RVA: 0x00002748 File Offset: 0x00000948
		internal static Bitmap FindHS
		{
			get
			{
				object obj = Resources.ResourceManager.GetObject("FindHS", Resources.resourceCulture);
				return (Bitmap)obj;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000014 RID: 20 RVA: 0x00002778 File Offset: 0x00000978
		internal static Bitmap FindNextHS
		{
			get
			{
				object obj = Resources.ResourceManager.GetObject("FindNextHS", Resources.resourceCulture);
				return (Bitmap)obj;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000015 RID: 21 RVA: 0x000027A8 File Offset: 0x000009A8
		internal static Bitmap IndentHS
		{
			get
			{
				object obj = Resources.ResourceManager.GetObject("IndentHS", Resources.resourceCulture);
				return (Bitmap)obj;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000016 RID: 22 RVA: 0x000027D8 File Offset: 0x000009D8
		internal static Bitmap InsertPictureHS
		{
			get
			{
				object obj = Resources.ResourceManager.GetObject("InsertPictureHS", Resources.resourceCulture);
				return (Bitmap)obj;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000017 RID: 23 RVA: 0x00002808 File Offset: 0x00000A08
		internal static Bitmap List_BulletsHS
		{
			get
			{
				object obj = Resources.ResourceManager.GetObject("List_BulletsHS", Resources.resourceCulture);
				return (Bitmap)obj;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000018 RID: 24 RVA: 0x00002838 File Offset: 0x00000A38
		internal static Bitmap OutdentHS
		{
			get
			{
				object obj = Resources.ResourceManager.GetObject("OutdentHS", Resources.resourceCulture);
				return (Bitmap)obj;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000019 RID: 25 RVA: 0x00002868 File Offset: 0x00000A68
		internal static Bitmap ZoomIn
		{
			get
			{
				object obj = Resources.ResourceManager.GetObject("ZoomIn", Resources.resourceCulture);
				return (Bitmap)obj;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600001A RID: 26 RVA: 0x00002898 File Offset: 0x00000A98
		internal static Bitmap ZoomOut
		{
			get
			{
				object obj = Resources.ResourceManager.GetObject("ZoomOut", Resources.resourceCulture);
				return (Bitmap)obj;
			}
		}

		// Token: 0x0400000A RID: 10
		private static ResourceManager resourceMan;

		// Token: 0x0400000B RID: 11
		private static CultureInfo resourceCulture;
	}
}
