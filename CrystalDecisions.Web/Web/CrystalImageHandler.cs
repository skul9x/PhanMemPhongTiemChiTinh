using System;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web;

namespace CrystalDecisions.Web
{
	// Token: 0x0200003B RID: 59
	public class CrystalImageHandler : IHttpHandler
	{
		// Token: 0x060003CB RID: 971 RVA: 0x00018674 File Offset: 0x00017674
		private string GetContentType(string uri)
		{
			int num = uri.LastIndexOf('.');
			string result;
			if (num == -1)
			{
				result = "image/gif";
			}
			else
			{
				result = "image/" + uri.Substring(num + 1);
			}
			return result;
		}

		// Token: 0x060003CC RID: 972 RVA: 0x000186B8 File Offset: 0x000176B8
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		public void ProcessRequest(HttpContext Context)
		{
			try
			{
				string text = Context.Request.QueryString.Get("dynamicimage");
				if (!ViewerGlobal.IsValidTempImageFileName(text))
				{
					throw new NotSupportedException();
				}
				string value = ".png";
				string text2 = Path.GetFileNameWithoutExtension(text);
				text2 = text2.Substring(ViewerGlobal.TEMP_IMAGE_PREFIX.Length);
				Guid guid = new Guid(text2);
				if (this.tmpdir == null)
				{
					this.tmpdir = ViewerGlobal.GetImageDirectory();
				}
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(ViewerGlobal.TEMP_IMAGE_PREFIX);
				stringBuilder.Append(guid.ToString());
				stringBuilder.Append(value);
				string path = Path.Combine(this.tmpdir, stringBuilder.ToString());
				FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read);
				Context.Response.Clear();
				Context.Response.ContentType = this.GetContentType(text);
				DateTime dateTime = DateTime.Today.AddYears(1);
				Context.Response.AppendHeader("Expires", dateTime.ToString("r"));
				Stream outputStream = Context.Response.OutputStream;
				byte[] buffer = new byte[CrystalImageHandler.buffer_size];
				int count;
				while ((count = fileStream.Read(buffer, 0, CrystalImageHandler.buffer_size)) > 0)
				{
					outputStream.Write(buffer, 0, count);
				}
				fileStream.Close();
				File.Delete(path);
			}
			catch
			{
				HttpResponse response = Context.Response;
				response.Clear();
				response.StatusCode = 404;
				response.End();
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x060003CD RID: 973 RVA: 0x00018874 File Offset: 0x00017874
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400025A RID: 602
		private const string PNG_EXT = ".png";

		// Token: 0x0400025B RID: 603
		private string tmpdir = null;

		// Token: 0x0400025C RID: 604
		private static int buffer_size = 2024;
	}
}
