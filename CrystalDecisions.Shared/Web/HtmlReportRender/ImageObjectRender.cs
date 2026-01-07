using System;
using System.Configuration;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x02000215 RID: 533
	internal class ImageObjectRender : ReportObjectRender
	{
		// Token: 0x06000C8D RID: 3213
		[DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
		private static extern IntPtr GetDC(IntPtr hWnd);

		// Token: 0x06000C8E RID: 3214
		[DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
		private static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);

		// Token: 0x06000C8F RID: 3215
		[DllImport("gdi32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
		private static extern IntPtr CreateCompatibleDC(IntPtr hDC);

		// Token: 0x06000C90 RID: 3216
		[DllImport("gdi32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
		private static extern int DeleteDC(IntPtr hDC);

		// Token: 0x06000C91 RID: 3217
		[DllImport("gdi32", CharSet = CharSet.Auto, ExactSpelling = true)]
		private static extern IntPtr CreateCompatibleBitmap(IntPtr hDC, int nWidth, int nHeight);

		// Token: 0x06000C92 RID: 3218
		[DllImport("gdi32", CharSet = CharSet.Auto, ExactSpelling = true)]
		private static extern int DeleteObject(IntPtr hObject);

		// Token: 0x06000C93 RID: 3219
		[DllImport("gdi32", CharSet = CharSet.Auto, ExactSpelling = true)]
		private static extern IntPtr SelectObject(IntPtr hdc, IntPtr hObject);

		// Token: 0x06000C94 RID: 3220
		[DllImport("gdi32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
		private static extern int GetDeviceCaps(IntPtr hDC, int nIndex);

		// Token: 0x06000C95 RID: 3221
		[DllImport("gdi32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
		private static extern int PlayEnhMetaFile(IntPtr hdc, IntPtr hemf, ref Rectangle lpRect);

		// Token: 0x06000C96 RID: 3222
		[DllImport("gdi32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
		private static extern int DeleteEnhMetaFile(IntPtr hemf);

		// Token: 0x06000C97 RID: 3223 RVA: 0x0002E7A8 File Offset: 0x0002D7A8
		static ImageObjectRender()
		{
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null)
			{
				try
				{
					if (ConfigurationManager.AppSettings["CrystalImageCleaner-AutoStart"] != null)
					{
						ImageObjectRender.imageCleanerAutoStart = bool.Parse(ConfigurationManager.AppSettings["CrystalImageCleaner-AutoStart"]);
					}
				}
				catch
				{
				}
				try
				{
					if (ConfigurationManager.AppSettings["CrystalImageCleaner-Sleep"] != null)
					{
						ImageObjectRender.imageCleanerSleepInterval = int.Parse(ConfigurationManager.AppSettings["CrystalImageCleaner-Sleep"]);
					}
				}
				catch
				{
				}
				try
				{
					if (ConfigurationManager.AppSettings["CrystalImageCleaner-Age"] != null)
					{
						ImageObjectRender.imageCleanerFileAgeLimit = int.Parse(ConfigurationManager.AppSettings["CrystalImageCleaner-Age"]);
					}
				}
				catch
				{
				}
			}
			else
			{
				ImageObjectRender.imageCleanerAutoStart = false;
			}
		}

		// Token: 0x06000C99 RID: 3225 RVA: 0x0002E8E8 File Offset: 0x0002D8E8
		protected override void RenderContent(ReportObjectInstance reportObject, ReportContentRender topRender, CrystalHtmlTextWriter writer)
		{
			if (!(reportObject is ImageObjectInstance))
			{
				throw new ArgumentException(SharedSys.GetString("ID_InvalidReportObject"));
			}
			ImageObjectInstance imageObject = (ImageObjectInstance)reportObject;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(topRender.ImageFilePrefix);
			stringBuilder.Append(Guid.NewGuid().ToString());
			stringBuilder.Append(".png");
			this.SaveImage(imageObject, topRender, stringBuilder.ToString());
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.Append(topRender.ImagePrefix);
			stringBuilder2.Append(stringBuilder.ToString());
			stringBuilder2.Append(topRender.ImageSuffix);
			string imageName = stringBuilder2.ToString();
			this.RenderContent(imageObject, topRender, writer, imageName);
		}

		// Token: 0x06000C9A RID: 3226 RVA: 0x0002E9AC File Offset: 0x0002D9AC
		private string StripTrailingBackslash(string path)
		{
			string result;
			if (path != null && path.EndsWith(new string(Path.DirectorySeparatorChar, 1)))
			{
				result = path.Remove(path.Length - 1);
			}
			else
			{
				result = path;
			}
			return result;
		}

		// Token: 0x06000C9B RID: 3227 RVA: 0x0002E9F0 File Offset: 0x0002D9F0
		protected void SaveImage(ImageObjectInstance imageObject, ReportContentRender topRender, string fileName)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(topRender.ImageOutputDirectory);
			string directoryName = Path.GetDirectoryName(this.StripTrailingBackslash(topRender.ImageOutputDirectory));
			if (directoryName != null)
			{
				FileIOPermission fileIOPermission = new FileIOPermission(FileIOPermissionAccess.AllAccess, directoryName);
				fileIOPermission.Assert();
				if (!Directory.Exists(topRender.ImageOutputDirectory))
				{
					Directory.CreateDirectory(topRender.ImageOutputDirectory);
				}
				CodeAccessPermission.RevertAssert();
			}
			if (!topRender.ImageOutputDirectory.EndsWith(new string(Path.DirectorySeparatorChar, 1)))
			{
				stringBuilder.Append(Path.DirectorySeparatorChar);
			}
			stringBuilder.Append(fileName);
			string text = stringBuilder.ToString();
			Color backgroundColor = Color.White;
			if (imageObject != null && imageObject.Adornment != null)
			{
				backgroundColor = imageObject.Adornment.BackColor;
			}
			if (imageObject.ImageFormatType == CrystalDecisions.Shared.ImageFormat.DIBImage || imageObject.ImageFormatType == CrystalDecisions.Shared.ImageFormat.JPEGImage)
			{
				if (imageObject.bitmap != null)
				{
					directoryName = Path.GetDirectoryName(text);
					FileIOPermission fileIOPermission2 = new FileIOPermission(FileIOPermissionAccess.AllAccess, directoryName);
					fileIOPermission2.Assert();
					imageObject.bitmap.Save(text, System.Drawing.Imaging.ImageFormat.Png);
					CodeAccessPermission.RevertAssert();
				}
			}
			else if (imageObject.ImageFormatType == CrystalDecisions.Shared.ImageFormat.EmfImage)
			{
				Metafile metafile = (Metafile)imageObject.PictureData;
				this.SaveEmfImage(text, topRender.ZoomFactor, metafile, backgroundColor, topRender.DesignTimeRender);
			}
			if (ImageObjectRender.imageCleanerAutoStart && topRender.EnableImageCleanerStartupSettings)
			{
				try
				{
					HttpContext httpContext = HttpContext.Current;
					if (httpContext != null)
					{
						Type type = Type.GetType(ImageObjectRender.ImageCleanerTypeName);
						if (type != null)
						{
							object[] parameters = new object[]
							{
								ImageObjectRender.imageCleanerSleepInterval,
								ImageObjectRender.imageCleanerFileAgeLimit,
								httpContext.Application
							};
							MethodInfo method = type.GetMethod("Start");
							method.Invoke(null, parameters);
						}
					}
				}
				catch
				{
				}
			}
		}

		// Token: 0x06000C9C RID: 3228 RVA: 0x0002EC18 File Offset: 0x0002DC18
		protected void SaveEmfImage(string sFilePath, double zoomFactor, Metafile metafile, Color backgroundColor, bool designTime)
		{
			if (designTime)
			{
			}
			int width = metafile.Width;
			int height = metafile.Height;
			double num = (double)width * zoomFactor;
			double num2 = (double)height * zoomFactor;
			Graphics graphics = null;
			try
			{
				int num3 = 96;
				int width2 = (int)(num * (double)num3 / (double)metafile.HorizontalResolution);
				int height2 = (int)(num2 * (double)num3 / (double)metafile.VerticalResolution);
				Bitmap bitmap = new Bitmap(width2, height2);
				graphics = Graphics.FromImage(bitmap);
				graphics.Clear(Color.White);
				Color color = Color.FromArgb((int)backgroundColor.R, (int)backgroundColor.G, (int)backgroundColor.B);
				graphics.Clear(color);
				graphics.DrawImage(metafile, 0, 0, width2, height2);
				string directoryName = Path.GetDirectoryName(sFilePath);
				FileIOPermission fileIOPermission = new FileIOPermission(FileIOPermissionAccess.AllAccess, directoryName);
				fileIOPermission.Assert();
				bitmap.Save(sFilePath, System.Drawing.Imaging.ImageFormat.Png);
				CodeAccessPermission.RevertAssert();
				GC.KeepAlive(metafile);
			}
			finally
			{
				if (graphics != null)
				{
					graphics.Dispose();
					graphics = null;
				}
			}
		}

		// Token: 0x06000C9D RID: 3229 RVA: 0x0002ED30 File Offset: 0x0002DD30
		protected virtual void RenderContent(ImageObjectInstance imageObject, ReportContentRender topRender, CrystalHtmlTextWriter writer, string imageName)
		{
			bool flag = base.HasHyperLink(imageObject);
			RenderDetailTagEvent ev = new RenderDetailTagEvent(writer, false);
			base.OnBeforeRenderDetailTag(ev);
			if (flag)
			{
				string hyperLinkUrl = this.GetHyperLinkUrl(topRender, imageObject);
				string hyperlinkTarget = topRender.HyperlinkTarget;
				string value;
				if (hyperlinkTarget != null && hyperlinkTarget.Length > 0 && !imageObject.HasReportPartBookmark())
				{
					value = hyperlinkTarget;
				}
				else
				{
					value = "_self";
				}
				writer.AddAttribute(HtmlTextWriterAttribute.Href, hyperLinkUrl);
				writer.AddAttribute(HtmlTextWriterAttribute.Target, value);
				writer.RenderBeginTag(HtmlTextWriterTag.A);
			}
			if (topRender.DesignTimeRender)
			{
				writer.AddAttribute("src", imageName, false);
			}
			else
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Src, imageName);
			}
			writer.AddAttribute(HtmlTextWriterAttribute.Alt, SharedSys.GetString("IDS_Image"));
			writer.AddAttribute(HtmlTextWriterAttribute.Border, "0");
			writer.writeAttributeInPixels(HtmlTextWriterAttribute.Width, imageObject.Size.Width);
			writer.writeAttributeInPixels(HtmlTextWriterAttribute.Height, imageObject.Size.Height);
			writer.RenderBeginTag(HtmlTextWriterTag.Img);
			writer.RenderEndTag();
			if (flag)
			{
				writer.RenderEndTag();
			}
			RenderDetailTagEvent ev2 = new RenderDetailTagEvent(writer, false);
			base.OnAfterRenderDetailTag(ev2);
		}

		// Token: 0x04001293 RID: 4755
		protected const string IMAGE_FILE_EXT = ".png";

		// Token: 0x04001294 RID: 4756
		private static readonly string ImageCleanerTypeName = "CrystalDecisions.Web.CrystalImageCleaner, CrystalDecisions.Web, Version=10.5.3700.0, Culture=neutral, PublicKeyToken=692fbea5521e1304";

		// Token: 0x04001295 RID: 4757
		protected static int imageCleanerSleepInterval = 60000;

		// Token: 0x04001296 RID: 4758
		protected static int imageCleanerFileAgeLimit = 120000;

		// Token: 0x04001297 RID: 4759
		protected static bool imageCleanerAutoStart = true;

		// Token: 0x04001298 RID: 4760
		protected static readonly int LOGPIXELSX = 88;

		// Token: 0x04001299 RID: 4761
		protected static readonly int LOGPIXELSY = 90;
	}
}
