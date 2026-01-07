using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Reflection;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CrystalDecisions.Shared;
using Microsoft.Win32;

namespace CrystalDecisions.Web
{
	// Token: 0x02000003 RID: 3
	public class ViewerGlobal
	{
		// Token: 0x06000009 RID: 9 RVA: 0x000021C4 File Offset: 0x000011C4
		public static string GetPostBackPrefix(Control control)
		{
			string text = string.Empty;
			string result;
			if (!ViewerGlobal.ClientSupportsJavascript)
			{
				result = "VIEW-CONTEXT";
			}
			else
			{
				string postBackEventReference = control.Page.ClientScript.GetPostBackEventReference(control, "VIEW-CONTEXT");
				int num = postBackEventReference.IndexOf("VIEW-CONTEXT");
				if (num != -1)
				{
					text = "javascript:" + postBackEventReference.Substring(0, num - 1);
				}
				result = text;
			}
			return result;
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002234 File Offset: 0x00001234
		public static int[] ConvertStringToIntArray(string sValue)
		{
			int[] array = null;
			if (sValue != null && sValue.Length > 0)
			{
				string[] array2 = sValue.Split(ViewerGlobal.DASH_SPLIT_CHAR);
				array = new int[array2.Length];
				for (int i = 0; i < array2.Length; i++)
				{
					array[i] = int.Parse(array2[i]);
				}
			}
			return array;
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002298 File Offset: 0x00001298
		public static string ConvertGroupPathToString(int[] groupPath)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < groupPath.Length; i++)
			{
				if (i == 0)
				{
					stringBuilder.Append(groupPath[0]);
				}
				else
				{
					stringBuilder.Append("-");
					stringBuilder.Append(groupPath[i]);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000022FC File Offset: 0x000012FC
		public static Hashtable ParseArgument(HttpContext context, string argument)
		{
			Hashtable hashtable = new Hashtable();
			Hashtable result;
			if (context == null)
			{
				result = hashtable;
			}
			else
			{
				result = ViewerGlobal.ParseArgument(context.Server, argument);
			}
			return result;
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002330 File Offset: 0x00001330
		public static Hashtable ParseArgument(HttpServerUtility server, string argument)
		{
			Hashtable result;
			if (server == null || argument == null)
			{
				result = new Hashtable();
			}
			else
			{
				string encodedArguments = HttpUtility.UrlDecode(argument);
				Hashtable hashtable = SharedUtils.UrlDecodeDictionary(encodedArguments);
				result = hashtable;
			}
			return result;
		}

		// Token: 0x0600000E RID: 14 RVA: 0x0000236C File Offset: 0x0000136C
		public static string EncodeEventArg(string argument)
		{
			string empty = string.Empty;
			return Regex.Replace(argument, "'", "\\'");
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002398 File Offset: 0x00001398
		[DummyPermission(SecurityAction.Demand)]
		public static Size Twips2Pixels(Size sizeInTwips)
		{
			PointF[] array = new PointF[1];
			array[0].X = (float)sizeInTwips.Width;
			array[0].Y = (float)sizeInTwips.Height;
			SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
			securityPermission.Assert();
			IntPtr hwnd = new IntPtr(0);
			Graphics graphics = Graphics.FromHwnd(hwnd);
			graphics.PageUnit = GraphicsUnit.Inch;
			graphics.PageScale = (float)(1.0 / (double)ViewerGlobal.TWIPS_PER_INCH);
			graphics.TransformPoints(CoordinateSpace.Device, CoordinateSpace.World, array);
			return new Size((int)((double)array[0].X + 0.5), (int)((double)array[0].Y + 0.5));
		}

		// Token: 0x06000010 RID: 16 RVA: 0x0000245C File Offset: 0x0000145C
		internal static bool IsValidTempImageFileName(string dynamicImage)
		{
			int length = ViewerGlobal.TEMP_IMAGE_PREFIX.Length;
			try
			{
				if (dynamicImage.IndexOfAny(ViewerGlobal.INVALID_DYNAMIC_IMAGE_FILENAME_CHARS) >= 0)
				{
					return false;
				}
				string text = Path.GetExtension(dynamicImage).ToLower();
				if (!text.Equals(".png"))
				{
					return false;
				}
				string text2 = Path.GetFileNameWithoutExtension(dynamicImage);
				if (text2.Length != 36 + length)
				{
					return false;
				}
				if (!text2.StartsWith(ViewerGlobal.TEMP_IMAGE_PREFIX))
				{
					return false;
				}
				text2 = text2.Substring(length);
				Guid guid = new Guid(text2);
			}
			catch
			{
				return false;
			}
			return true;
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002520 File Offset: 0x00001520
		private static string CreateTempImageDirPath(string sImageDirRoot)
		{
			string text = "";
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null)
			{
				text = httpContext.Request.ApplicationPath + httpContext.Request.Url.Host + httpContext.Request.Url.Port.ToString();
				text = text.Replace(Path.AltDirectorySeparatorChar, '_');
			}
			string path = ViewerGlobal.TEMP_IMAGE_PREFIX + text;
			string text2 = Path.Combine(sImageDirRoot, path);
			if (text2[text2.Length - 1] != Path.DirectorySeparatorChar)
			{
				text2 += Path.DirectorySeparatorChar;
			}
			return text2;
		}

		// Token: 0x06000012 RID: 18 RVA: 0x000025D8 File Offset: 0x000015D8
		[EnvironmentPermission(SecurityAction.LinkDemand)]
		internal static string GetDefaultTempImageDir()
		{
			EnvironmentPermission environmentPermission = new EnvironmentPermission(PermissionState.Unrestricted);
			environmentPermission.Assert();
			string tempPath = Path.GetTempPath();
			return ViewerGlobal.CreateTempImageDirPath(tempPath);
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002608 File Offset: 0x00001608
		[RegistryPermission(SecurityAction.LinkDemand)]
		public static string GetImageDirectory()
		{
			string result;
			if (ViewerGlobal.sm_sImageDir != null)
			{
				result = ViewerGlobal.sm_sImageDir;
			}
			else
			{
				string text = "SOFTWARE\\Business Objects\\10.5\\Report Application Server\\Viewer";
				string pathList = "HKEY_LOCAL_MACHINE\\" + text;
				RegistryPermission registryPermission = new RegistryPermission(RegistryPermissionAccess.Read, pathList);
				registryPermission.Assert();
				RegistryKey localMachine = Registry.LocalMachine;
				RegistryKey registryKey = localMachine.OpenSubKey(text, false);
				if (registryKey == null)
				{
					ViewerGlobal.sm_sImageDir = ViewerGlobal.GetDefaultTempImageDir();
					result = ViewerGlobal.sm_sImageDir;
				}
				else
				{
					object value = registryKey.GetValue("CrystalImageDir");
					CodeAccessPermission.RevertAssert();
					string text2 = value as string;
					if (text2 == null)
					{
						ViewerGlobal.sm_sImageDir = ViewerGlobal.GetDefaultTempImageDir();
						result = ViewerGlobal.sm_sImageDir;
					}
					else
					{
						if (text2[text2.Length - 1] != Path.DirectorySeparatorChar)
						{
							text2 += Path.DirectorySeparatorChar;
						}
						ViewerGlobal.sm_sImageDir = text2;
						result = ViewerGlobal.sm_sImageDir;
					}
				}
			}
			return result;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002710 File Offset: 0x00001710
		internal static string GetNoReportSourceHTML(string sMessage, ISite controlSite, string sControlID, Unit width, Unit height, Type controlType)
		{
			string text = string.Empty;
			if (controlSite != null)
			{
				text = controlSite.Name;
			}
			else if (sControlID != null)
			{
				text = sControlID;
			}
			string text2 = string.Empty;
			if (!width.IsEmpty)
			{
				text2 = "width:" + width.ToString() + ";";
			}
			string text3 = string.Empty;
			if (!height.IsEmpty)
			{
				text3 = "height:" + height.ToString() + ";";
			}
			return string.Format("\r\n            <table cellpadding=4 cellspacing=0 style=\"{3}{4}font-family:Tahoma;font-size:8pt;color:buttontext;background-color:buttonface;border:solid;border-width:1px;border-top-color:buttonhighlight;border-left-color:buttonhighlight;border-bottom-color:buttonshadow;border-right-color:buttonshadow\">\r\n              <tr><td><span style=\"font-weight:bold\">{0}</span> - {1}</td></tr>\r\n              <tr><td>{2}</td></tr>\r\n            </table>\r\n         ", new object[]
			{
				ViewerGlobal.GetTypeDisplayName(controlType),
				text,
				sMessage,
				text2,
				text3
			});
		}

		// Token: 0x06000015 RID: 21 RVA: 0x000027DC File Offset: 0x000017DC
		internal static string GetErrorDisplayHTML(Exception e, ISite controlSite, string sControlID, Unit width, Unit height, Type controlType)
		{
			string text = string.Empty;
			if (controlSite != null)
			{
				text = controlSite.Name;
			}
			else if (sControlID != null)
			{
				text = sControlID;
			}
			string text2 = string.Empty;
			if (!width.IsEmpty)
			{
				text2 = "width:" + width.ToString() + ";";
			}
			string text3 = string.Empty;
			if (!height.IsEmpty)
			{
				text3 = "height:" + height.ToString() + ";";
			}
			return string.Format("\r\n            <table cellpadding=4 cellspacing=0 style=\"{3}{4}font-family:Tahoma;font-size:8pt;color:red;background-color:infobackground;border:solid;border-width:1px;border-top-color:buttonhighlight;border-left-color:buttonhighlight;border-bottom-color:buttonshadow;border-right-color:buttonshadow\">\r\n              <tr><td><span style=\"font-weight:bold\">{0}</span> - {1}</td></tr>\r\n              <tr><td>Error: {2}</td></tr>\r\n            </table>\r\n         ", new object[]
			{
				ViewerGlobal.GetTypeDisplayName(controlType),
				text,
				e.Message,
				text2,
				text3
			});
		}

		// Token: 0x06000016 RID: 22 RVA: 0x000028AC File Offset: 0x000018AC
		internal static string GetTypeDisplayName(Type type)
		{
			string text = type.ToString();
			int num = text.LastIndexOf('.');
			string result;
			if (num >= 0)
			{
				result = text.Substring(num + 1);
			}
			else
			{
				result = string.Empty;
			}
			return result;
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000017 RID: 23 RVA: 0x000028E8 File Offset: 0x000018E8
		internal static bool IsNetscape7
		{
			get
			{
				return HttpContext.Current != null && HttpContext.Current.Request.UserAgent.IndexOf("Netscape/7") > -1;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000018 RID: 24 RVA: 0x00002928 File Offset: 0x00001928
		private static string GetApplicationPath
		{
			get
			{
				string text = string.Empty;
				if (HttpContext.Current != null)
				{
					text = HttpContext.Current.Request.ApplicationPath;
					if (text != null && text.Equals("/"))
					{
						text = string.Empty;
					}
				}
				return text;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000019 RID: 25 RVA: 0x00002980 File Offset: 0x00001980
		internal static string RuntimeImageHandlerService
		{
			get
			{
				return ViewerGlobal.GetApplicationPath + "/CrystalImageHandler.aspx?dynamicimage=";
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600001A RID: 26 RVA: 0x000029A4 File Offset: 0x000019A4
		internal static bool IsNetscape6Up
		{
			get
			{
				bool result;
				if (HttpContext.Current != null)
				{
					HttpBrowserCapabilities browser = HttpContext.Current.Request.Browser;
					result = (browser.Browsers.IndexOf("gecko") >= 0);
				}
				else
				{
					result = false;
				}
				return result;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600001B RID: 27 RVA: 0x000029F0 File Offset: 0x000019F0
		internal static bool IsSafari
		{
			get
			{
				bool result;
				if (HttpContext.Current != null)
				{
					string userAgent = HttpContext.Current.Request.UserAgent;
					result = (userAgent.IndexOf("AppleWebKit", 0) >= 0);
				}
				else
				{
					result = false;
				}
				return result;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600001C RID: 28 RVA: 0x00002A38 File Offset: 0x00001A38
		internal static bool IsHTMLClient
		{
			get
			{
				bool result;
				if (HttpContext.Current != null)
				{
					HttpBrowserCapabilities browser = HttpContext.Current.Request.Browser;
					string preferredRenderingMime = browser.PreferredRenderingMime;
					result = (preferredRenderingMime != null && preferredRenderingMime.ToLower().Equals("text/html"));
				}
				else
				{
					result = true;
				}
				return result;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600001D RID: 29 RVA: 0x00002A88 File Offset: 0x00001A88
		internal static bool IsWMLClient
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600001E RID: 30 RVA: 0x00002A9C File Offset: 0x00001A9C
		internal static bool IsCHTMLClient
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600001F RID: 31 RVA: 0x00002AB0 File Offset: 0x00001AB0
		internal static bool IsXHTMLClient
		{
			get
			{
				if (HttpContext.Current != null)
				{
					HttpBrowserCapabilities browser = HttpContext.Current.Request.Browser;
					if (browser != null)
					{
						string preferredRenderingType = browser.PreferredRenderingType;
						if (preferredRenderingType != null && preferredRenderingType.ToLower().IndexOf("xhtml") != -1)
						{
							return true;
						}
					}
				}
				return false;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000020 RID: 32 RVA: 0x00002B14 File Offset: 0x00001B14
		internal static bool IsMobileDevice
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000021 RID: 33 RVA: 0x00002B28 File Offset: 0x00001B28
		internal static bool ClientSupportsJavascript
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002B3C File Offset: 0x00001B3C
		public static Control FindControlInNamingContainers(Control startControl, string targetID)
		{
			Control result;
			if (startControl == null)
			{
				result = null;
			}
			else
			{
				for (Control control = startControl; control != null; control = control.NamingContainer)
				{
					Control control2 = control.FindControl(targetID);
					if (control2 != null)
					{
						return control2;
					}
					if (control == startControl.Page)
					{
						break;
					}
				}
				result = null;
			}
			return result;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002B9C File Offset: 0x00001B9C
		public static Control FindControlAtDesignTime(Control startControl, string targetID)
		{
			Control result;
			if (startControl == null)
			{
				result = null;
			}
			else
			{
				for (Control control = startControl; control != null; control = control.NamingContainer)
				{
					if (control.Site == null || control.Site.Container == null)
					{
						return null;
					}
					IComponent component = control.Site.Container.Components[targetID];
					if (component != null)
					{
						return component as Control;
					}
					if (control == startControl.Page)
					{
						break;
					}
				}
				IServiceProvider site = startControl.Site;
				if (site != null)
				{
					IDesignerHost designerHost = (IDesignerHost)site.GetService(typeof(IDesignerHost));
					if (designerHost != null)
					{
						IContainer container = designerHost.Container;
						if (container != null)
						{
							return container.Components[targetID] as Control;
						}
					}
				}
				result = null;
			}
			return result;
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000024 RID: 36 RVA: 0x00002CB0 File Offset: 0x00001CB0
		public static string ASPNETClientFolderURL
		{
			[DummyPermission(SecurityAction.Demand)]
			get
			{
				Assembly assembly = typeof(HttpRequest).Assembly;
				object[] customAttributes = assembly.GetCustomAttributes(typeof(AssemblyFileVersionAttribute), false);
				AssemblyFileVersionAttribute assemblyFileVersionAttribute = (AssemblyFileVersionAttribute)customAttributes[0];
				int length = assemblyFileVersionAttribute.Version.LastIndexOf('.');
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("/aspnet_client/");
				FileIOPermission fileIOPermission = new FileIOPermission(PermissionState.Unrestricted);
				fileIOPermission.Assert();
				stringBuilder.Append(assembly.GetName().Name.Replace('.', '_'));
				CodeAccessPermission.RevertAssert();
				stringBuilder.Append("/");
				stringBuilder.Append(assemblyFileVersionAttribute.Version.Substring(0, length).Replace('.', '_'));
				return stringBuilder.ToString();
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000025 RID: 37 RVA: 0x00002D78 File Offset: 0x00001D78
		internal static string CrystalTempStaticWebFilesFolder
		{
			get
			{
				return ViewerGlobal.GetCrystalWebFilesDesignTimePath();
			}
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002D90 File Offset: 0x00001D90
		internal static void CopyDirectory(string source, string destination)
		{
			if (source == null || source.Length == 0 || destination == null || destination.Length == 0)
			{
				throw new ArgumentException("The source or destination path is empty");
			}
			string arguments = string.Concat(new string[]
			{
				"/c xcopy /s /i /y /r \"",
				source,
				"\" \"",
				destination,
				"\""
			});
			Process process = Process.Start(new ProcessStartInfo("cmd.exe", arguments)
			{
				CreateNoWindow = true,
				ErrorDialog = false,
				WindowStyle = ProcessWindowStyle.Hidden
			});
			process.WaitForExit(120000);
			process.Close();
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002E40 File Offset: 0x00001E40
		internal static void CopyDirectoryEx(string source, string destination)
		{
			if (source == null || source.Length == 0 || destination == null || destination.Length == 0)
			{
				throw new ArgumentException("The source or destination path is empty");
			}
			string[] files = Directory.GetFiles(source);
			string[] directories = Directory.GetDirectories(source);
			Directory.CreateDirectory(destination);
			foreach (string text in files)
			{
				File.Copy(text, Path.Combine(destination, Path.GetFileName(text)), true);
			}
			foreach (string text2 in directories)
			{
				ViewerGlobal.CopyDirectoryEx(text2, Path.Combine(destination, Path.GetFileName(text2)));
			}
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002F04 File Offset: 0x00001F04
		internal static string GetCrystalWebFilesInstallPath()
		{
			string name = "SOFTWARE\\Microsoft\\VisualStudio\\9.0\\Setup\\VS";
			RegistryKey localMachine = Registry.LocalMachine;
			RegistryKey registryKey = localMachine.OpenSubKey(name, false);
			string result;
			if (registryKey == null)
			{
				result = string.Empty;
			}
			else
			{
				object value = registryKey.GetValue("ProductDir");
				string text = value as string;
				if (text == null || text.Length == 0)
				{
					result = string.Empty;
				}
				else
				{
					result = Path.Combine(text, "Crystal Reports\\Viewers\\");
				}
			}
			return result;
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000029 RID: 41 RVA: 0x00002F88 File Offset: 0x00001F88
		internal static string DotNetVersion
		{
			get
			{
				Assembly assembly = typeof(HttpRequest).Assembly;
				object[] customAttributes = assembly.GetCustomAttributes(typeof(AssemblyFileVersionAttribute), false);
				AssemblyFileVersionAttribute assemblyFileVersionAttribute = (AssemblyFileVersionAttribute)customAttributes[0];
				return assemblyFileVersionAttribute.Version;
			}
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002FCC File Offset: 0x00001FCC
		internal static string GetCrystalWebFilesDesignTimePath()
		{
			string name = "SOFTWARE\\Microsoft\\.NetFramework";
			RegistryKey localMachine = Registry.LocalMachine;
			RegistryKey registryKey = localMachine.OpenSubKey(name, false);
			string result;
			if (registryKey == null)
			{
				result = string.Empty;
			}
			else
			{
				object value = registryKey.GetValue("InstallRoot");
				string text = value as string;
				if (text == null || text.Length == 0)
				{
					result = string.Empty;
				}
				else
				{
					int length = ViewerGlobal.DotNetVersion.LastIndexOf('.');
					string path = "v" + ViewerGlobal.DotNetVersion.Substring(0, length);
					result = Path.Combine(text, Path.Combine(path, "ASP.NETClientFiles\\CrystalReportWebFormViewer4\\"));
				}
			}
			return result;
		}

		// Token: 0x0600002B RID: 43 RVA: 0x0000307C File Offset: 0x0000207C
		internal static bool InUpdatePanel(Control control)
		{
			bool result = false;
			Type updatePanelType = SharedUtils.UpdatePanelType;
			if (updatePanelType != null)
			{
				Control parent = control.Parent;
				while (parent != null && parent != control.Page)
				{
					if (parent.GetType().Equals(updatePanelType))
					{
						result = true;
						break;
					}
					parent = parent.Parent;
				}
			}
			return result;
		}

		// Token: 0x04000004 RID: 4
		public const int DEF_NOREPORTSOURCE_TABLEWIDTH = 350;

		// Token: 0x04000005 RID: 5
		public const int DEF_NOREPORTSOURCE_TABLEHEIGHT = 50;

		// Token: 0x04000006 RID: 6
		public const double DEF_VIEWER_WIDTH = 600.0;

		// Token: 0x04000007 RID: 7
		public const double DEF_VIEWER_HEIGHT = 800.0;

		// Token: 0x04000008 RID: 8
		public const double DEF_TREEVIEWER_WIDTH = 125.0;

		// Token: 0x04000009 RID: 9
		public const double DEF_TOOLBAR_HEIGHT = 26.0;

		// Token: 0x0400000A RID: 10
		public const double DEF_TOOLBAR_PAGEVIEW_SEPARATOR_HEIGHT = 8.0;

		// Token: 0x0400000B RID: 11
		public const double DEF_TOOLBAR_PAGEVIEW_SEPARATOR_WIDTH = 8.0;

		// Token: 0x0400000C RID: 12
		public const double DEF_PAGETOTREE_RATIO = 6.0;

		// Token: 0x0400000D RID: 13
		public const int DEF_ZOOM_FACTOR = 100;

		// Token: 0x0400000E RID: 14
		public const int MAX_PRINTABLE_ZOOM_FACTOR = 100;

		// Token: 0x0400000F RID: 15
		public const int DEF_RECORD_NUMBER = 10;

		// Token: 0x04000010 RID: 16
		public const int DEF_PAGERANGETEXT_WIDTH = 60;

		// Token: 0x04000011 RID: 17
		public const int DEF_PAGERANGETEXT_HEIGHT = 22;

		// Token: 0x04000012 RID: 18
		public const int DEF_SEARCHBOX_WIDTH = 95;

		// Token: 0x04000013 RID: 19
		public const int DEF_SEARCHBOX_HEIGHT = 16;

		// Token: 0x04000014 RID: 20
		public const int DEF_ZOOMBOX_HEIGHT = 22;

		// Token: 0x04000015 RID: 21
		public const int DEF_GOTOBOX_WIDTH = 40;

		// Token: 0x04000016 RID: 22
		public const int DEF_GOTOBOX_HEIGHT = 16;

		// Token: 0x04000017 RID: 23
		public const int DEF_TINY_SEPARATOR_DIM = 1;

		// Token: 0x04000018 RID: 24
		public const int DEF_PAGENAVSEPARATOR_DIM = 4;

		// Token: 0x04000019 RID: 25
		public const int DEF_SEPARATOR_DIM = 8;

		// Token: 0x0400001A RID: 26
		public const int DEF_TOOLBAR_BUTTON_WIDTH = 22;

		// Token: 0x0400001B RID: 27
		public const int DEF_TOOLBAR_BUTTON_HEIGHT = 22;

		// Token: 0x0400001C RID: 28
		public const int DEF_TOOLBAR_NAV_BUTTON_WIDTH = 22;

		// Token: 0x0400001D RID: 29
		public const int DEF_TOOLBAR_NAV_BUTTON_HEIGHT = 22;

		// Token: 0x0400001E RID: 30
		public const int DEF_TOOLBAR_LOGO_WIDTH = 78;

		// Token: 0x0400001F RID: 31
		public const int DEF_TOOLBAR_LOGO_HEIGHT = 22;

		// Token: 0x04000020 RID: 32
		public const string HOME_URL = "http://www.businessobjects.com/";

		// Token: 0x04000021 RID: 33
		private const string ASPNETClient = "ASP.NETClientFiles";

		// Token: 0x04000022 RID: 34
		public const string PRINT_CTRL_WHIDBEY_URL = "http://support.businessobjects.com/CRforVS2008/PrintControl.cab";

		// Token: 0x04000023 RID: 35
		public const string JS_PREFIX = "/CrystalReportWebFormViewer4/js/";

		// Token: 0x04000024 RID: 36
		public const string PRINT_HOST_PAGE = "/CrystalReportWebFormViewer4/html/crystalprinthost.html";

		// Token: 0x04000025 RID: 37
		public const string PRINT_CTRL_CAB = "/CrystalReportWebFormViewer4/ActiveXControls/PrintControl.cab";

		// Token: 0x04000026 RID: 38
		public const string PRINT_CTRL_VERSION_KEY = "SOFTWARE\\Crystal Decisions\\10.0\\Report Application Server\\Viewer";

		// Token: 0x04000027 RID: 39
		public const string PRINT_CTRL_VERSION_VALUE = "PrintControlVersion";

		// Token: 0x04000028 RID: 40
		public const string EXPORT_DIALOG_PAGE = "/CrystalReportWebFormViewer4/html/crystalexportdialog.htm";

		// Token: 0x04000029 RID: 41
		public const string ACTIVEX_DIRECTORY = "/CrystalReportWebFormViewer4/ActiveXControls/";

		// Token: 0x0400002A RID: 42
		public const string DEF_TOOLBAR_IMAGE_PREFIX = "/CrystalReportWebFormViewer4/images/toolbar/";

		// Token: 0x0400002B RID: 43
		public const string DEF_VIEWER_CSS = "/CrystalReportWebFormViewer4/css/default.css";

		// Token: 0x0400002C RID: 44
		public const string CRYSTL_HTML_LOCATION_PREFIX = "/CrystalReportWebFormViewer4/html/";

		// Token: 0x0400002D RID: 45
		public const string DEF_TREE_IMAGE_PREFIX = "/CrystalReportWebFormViewer4/images/tree/";

		// Token: 0x0400002E RID: 46
		public const string DYNAMIC_IMAGE_PREFIX = "/CrystalImageHandler.aspx?dynamicimage=";

		// Token: 0x0400002F RID: 47
		public const string DEF_TEMP_IMAGE_SUB_DIR = "dynamic_images";

		// Token: 0x04000030 RID: 48
		public const string VIEW_CONTEXT_PARAM = "VIEW-CONTEXT";

		// Token: 0x04000031 RID: 49
		public const string DRILLDOWN_PREFIX = "'";

		// Token: 0x04000032 RID: 50
		public const string DRILLDOWN_SUFFIX = "')";

		// Token: 0x04000033 RID: 51
		public const string GRAPH_DRILLDOWN_SUFFIX = ")";

		// Token: 0x04000034 RID: 52
		public const string PROMPT = "crprompt";

		// Token: 0x04000035 RID: 53
		public const string PARAM = "param";

		// Token: 0x04000036 RID: 54
		public const string LOGON = "logon";

		// Token: 0x04000037 RID: 55
		public const string BRCH_PREFIX = "brch";

		// Token: 0x04000038 RID: 56
		public const string GROUP_PREFIX = "grp";

		// Token: 0x04000039 RID: 57
		public const string GROW_PREFIX = "grow";

		// Token: 0x0400003A RID: 58
		public const string COORD_PREFIX = "coord";

		// Token: 0x0400003B RID: 59
		public const string SUBRPT_PREFIX = "subrpt";

		// Token: 0x0400003C RID: 60
		public const string DRILLNAME_PREFIX = "drillname";

		// Token: 0x0400003D RID: 61
		public const string PART_NAME = "name";

		// Token: 0x0400003E RID: 62
		public const string DATACONTEXT = "datacontext";

		// Token: 0x0400003F RID: 63
		public const string PAGENUMBER_PREFIX = "pagenumber";

		// Token: 0x04000040 RID: 64
		public const string NAVIGATE_TO_BOOKMARK = "navbookmark";

		// Token: 0x04000041 RID: 65
		public const string URI = "uri";

		// Token: 0x04000042 RID: 66
		public const string NEXTPART = "nextpart";

		// Token: 0x04000043 RID: 67
		public const string GROUPNAMEPATH = "gnpath";

		// Token: 0x04000044 RID: 68
		public const string EXPORT_PREFIX = "text";

		// Token: 0x04000045 RID: 69
		public const string PAGE_RANGE_PREFIX = "range";

		// Token: 0x04000046 RID: 70
		public const string START_PAGE_PREFIX = "from";

		// Token: 0x04000047 RID: 71
		public const string END_PAGE_PREFIX = "to";

		// Token: 0x04000048 RID: 72
		public const string FORMAT_RPT = "CrystalReports";

		// Token: 0x04000049 RID: 73
		public const string FORMAT_PDF = "PDF";

		// Token: 0x0400004A RID: 74
		public const string FORMAT_MSWORD = "MSWord";

		// Token: 0x0400004B RID: 75
		public const string FORMAT_MSEXCEL = "MSExcel";

		// Token: 0x0400004C RID: 76
		public const string FORMAT_RTF = "RTF";

		// Token: 0x0400004D RID: 77
		public const string FORMAT_RECORDTOMSEXCEL = "RecordToMSExcel";

		// Token: 0x0400004E RID: 78
		public const string FORMAT_TEXT = "Text";

		// Token: 0x0400004F RID: 79
		public const char DASH_CHAR = '-';

		// Token: 0x04000050 RID: 80
		public const char AMPERSAND_CHAR = '&';

		// Token: 0x04000051 RID: 81
		public const char BACKSLASH_CHAR = '\\';

		// Token: 0x04000052 RID: 82
		public const char NAMEPATH_CHAR = '/';

		// Token: 0x04000053 RID: 83
		public const char EQUAL_CHAR = '=';

		// Token: 0x04000054 RID: 84
		public const char REPORTPART_SEPARATOR_CHAR = ';';

		// Token: 0x04000055 RID: 85
		public const string PAGE_COMMAND = "Page";

		// Token: 0x04000056 RID: 86
		public const string SEARCH_COMMAND = "Search";

		// Token: 0x04000057 RID: 87
		public const string UP_COMMAND = "Up";

		// Token: 0x04000058 RID: 88
		public const string REFRESH_COMMAND = "Refresh";

		// Token: 0x04000059 RID: 89
		public const string ZOOM_COMMAND = "Zoom";

		// Token: 0x0400005A RID: 90
		public const string CHANGEVIEW_COMMAND = "ChangeView";

		// Token: 0x0400005B RID: 91
		public const string SHOWGROUPTREE_COMMAND = "ShowGroupTree";

		// Token: 0x0400005C RID: 92
		public const string PRINT_COMMAND = "Print";

		// Token: 0x0400005D RID: 93
		public const string EXPORT_COMMAND = "Export";

		// Token: 0x0400005E RID: 94
		public const string FIRSTPAGE_ARG = "First";

		// Token: 0x0400005F RID: 95
		public const string PREVPAGE_ARG = "Prev";

		// Token: 0x04000060 RID: 96
		public const string NEXTPAGE_ARG = "Next";

		// Token: 0x04000061 RID: 97
		public const string LASTPAGE_ARG = "Last";

		// Token: 0x04000062 RID: 98
		public const string GOTOPAGE_ARG = "Goto";

		// Token: 0x04000063 RID: 99
		public const string PART_NAVIGATENEXT = "navnext";

		// Token: 0x04000064 RID: 100
		public const string PART_NAVIGATEPREV = "navprev";

		// Token: 0x04000065 RID: 101
		public const string HTML_SCRIPT_BEGIN_TAG = "<script>";

		// Token: 0x04000066 RID: 102
		public const string HTML_SCRIPT_END_TAG = "</script>";

		// Token: 0x04000067 RID: 103
		public const string DYNAMIC_IMAGE = "dynamicimage";

		// Token: 0x04000068 RID: 104
		public const string CACHED_CLIENTDOC = "crystal_print_clientdoc";

		// Token: 0x04000069 RID: 105
		public const string CACHED_VIEWSTATE = "crystal_print_viewstate";

		// Token: 0x0400006A RID: 106
		public const string CACHED_LOCALE = "crystal_print_locale";

		// Token: 0x0400006B RID: 107
		public const int BORDER_WIDTH = 4;

		// Token: 0x0400006C RID: 108
		public const int RPT_CONTENT_MARGIN = 5;

		// Token: 0x0400006D RID: 109
		protected const string noReportSourceHTML = "\r\n            <table cellpadding=4 cellspacing=0 style=\"{3}{4}font-family:Tahoma;font-size:8pt;color:buttontext;background-color:buttonface;border:solid;border-width:1px;border-top-color:buttonhighlight;border-left-color:buttonhighlight;border-bottom-color:buttonshadow;border-right-color:buttonshadow\">\r\n              <tr><td><span style=\"font-weight:bold\">{0}</span> - {1}</td></tr>\r\n              <tr><td>{2}</td></tr>\r\n            </table>\r\n         ";

		// Token: 0x0400006E RID: 110
		private const string errorDisplayHTML = "\r\n            <table cellpadding=4 cellspacing=0 style=\"{3}{4}font-family:Tahoma;font-size:8pt;color:red;background-color:infobackground;border:solid;border-width:1px;border-top-color:buttonhighlight;border-left-color:buttonhighlight;border-bottom-color:buttonshadow;border-right-color:buttonshadow\">\r\n              <tr><td><span style=\"font-weight:bold\">{0}</span> - {1}</td></tr>\r\n              <tr><td>Error: {2}</td></tr>\r\n            </table>\r\n         ";

		// Token: 0x0400006F RID: 111
		private static char[] AMPERSAND_SPLIT_CHAR = new char[]
		{
			'&'
		};

		// Token: 0x04000070 RID: 112
		internal static char[] DASH_SPLIT_CHAR = new char[]
		{
			'-'
		};

		// Token: 0x04000071 RID: 113
		internal static char[] ESCAPE_CHAR = new char[]
		{
			'\\'
		};

		// Token: 0x04000072 RID: 114
		internal static char[] COLON_SPLIT_CHAR = new char[]
		{
			':'
		};

		// Token: 0x04000073 RID: 115
		private static char[] SEMICOLON_SPLIT_CHAR = new char[]
		{
			';'
		};

		// Token: 0x04000074 RID: 116
		private static char[] COMMA_SPLIT_CHAR = new char[]
		{
			','
		};

		// Token: 0x04000075 RID: 117
		public static readonly int TWIPS_PER_INCH = 1440;

		// Token: 0x04000076 RID: 118
		public static readonly TimeSpan FILE_CLEANUPTIME = new TimeSpan(0, 2, 0);

		// Token: 0x04000077 RID: 119
		public static readonly string HTTP_FILE_TAG = "file:///";

		// Token: 0x04000078 RID: 120
		public static string sm_sImageDir = null;

		// Token: 0x04000079 RID: 121
		public static string HTML_MIME_TYPE = "text/html; charset=UTF-8";

		// Token: 0x0400007A RID: 122
		internal static string TEMP_IMAGE_PREFIX = "cr_tmp_image_";

		// Token: 0x0400007B RID: 123
		private static char[] INVALID_DYNAMIC_IMAGE_FILENAME_CHARS = new char[]
		{
			Path.VolumeSeparatorChar,
			Path.DirectorySeparatorChar,
			Path.AltDirectorySeparatorChar
		};
	}
}
